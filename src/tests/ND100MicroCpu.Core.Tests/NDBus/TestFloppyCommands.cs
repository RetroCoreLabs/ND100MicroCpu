//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using ND100MicroCpu.Core.Common;
using ND100MicroCpu.Core.NDBus;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.NDBusTests
{
    /// <summary>
    /// The commands of the floppy DMA card against ND-11.021.1 chapters 3 and 4, and the drives that diskettes go in
    /// and out of. The registers are driven directly; no micro code is involved.
    /// </summary>
    public class TestFloppyCommands
    {
        private const int Base = 0x370;          // 1560 octal
        private const uint Block = 0x200;        // word address of the command block
        private const uint Buffer = 0x1000;
        private const int ReadData = 0;
        private const int WriteData = 1;
        private const int FindEof = 2;
        private const int WriteEof = 5;
        private const int CheckFloppy = 0x2E;    // 56 octal
        private const int ReadFormat = 0x22;     // 42 octal
        private const int CopyFloppy = 0x2C;     // 54 octal
        private const int FormatFloppy = 0x21;   // 41 octal
        private const int FormatTrack = 0x2D;    // 55 octal
        private const int ExtendedStatus = 0x1E; // 36 octal
        private const int DoubleDensity = 0x0F;  // format 17 octal
        private const int DoubleDensityBytes = 77 * 2 * 8 * 1024;
        private const int SingleDensityBytes = 77 * 8 * 512;

        private CPU _cpu = null!;
        private FloppyDrives _drives = null!;
        private NdFloppyDma _card = null!;

        [SetUp]
        public void SetUp()
        {
            Logger.SetDestination(Logger.LogDestination.Disabled);
            Utils.DisableLog = true;
            _cpu = new CPU(null, CPUType.ND110);
            _drives = new FloppyDrives();
            _card = new NdFloppyDma(0, _cpu.iobus.Dma, _drives);
            _drives.OnDisketteChanged += _card.DisketteChanged;
        }

        private static byte[] Diskette(int size, byte seed)
        {
            byte[] image = new byte[size];
            for (int i = 0; i < size; i++) image[i] = (byte)(seed + i + (i >> 8));
            return image;
        }

        // Gives the command to the card and returns the error code of status word 1.
        private int Command(int function, int format, int drive = 0, int sector = 0, int sectors = 1, int copyTo = 0, int control = 1 << 8)
        {
            Put(0, function | (drive << 6) | (format << 8) | (copyTo << 14));
            Put(1, sector);
            Put(2, 0);
            Put(3, (int)Buffer);
            Put(4, 0); // the count is a number of sectors
            Put(5, sectors);
            _card.Write(Base + 5, 0);
            _card.Write(Base + 7, (ushort)Block);
            _card.Write(Base + 3, (ushort)control);
            Assert.That(Status() & (1 << 2), Is.Not.Zero, "busy after the start");
            for (int i = 0; i < 1000 && (Status() & (1 << 3)) == 0; i++) _card.Clock();
            Assert.That(Status() & (1 << 3), Is.Not.Zero, "ready in the end");
            return (Get(6) >> 9) & 0x3F;
        }

        private int Status() => _card.Read(Base + 2);
        private void Put(uint offset, int word) => _cpu.memory.Raw[Block + offset] = (ushort)word;
        private int Get(uint offset) => _cpu.memory.Raw[Block + offset];
        private int RemainingWords() => (Get(10) << 16) | Get(11);

        /// <summary>
        /// The sizes in the software archive can be read; a file that is not whole sectors is no diskette.
        /// </summary>
        [TestCase(256256, true)]
        [TestCase(242688, true)]
        [TestCase(315392, true)]
        [TestCase(1261568, true)]
        [TestCase(1310720, true)]
        [TestCase(630784, false)]
        [TestCase(1000, false)]
        [TestCase(0, false)]
        public void CanReadImage_TellsADisketteFromAnotherFile(long bytes, bool expected) =>
            Assert.That(NdFloppyDma.CanReadImage(bytes), Is.EqualTo(expected));

        [Test]
        public void Read_BringsTheSectors_AndLeavesNoWords()
        {
            byte[] image = Diskette(DoubleDensityBytes, 7);
            _drives.Insert(0, image);

            Assert.That(Command(ReadData, DoubleDensity, sector: 5, sectors: 2), Is.Zero);

            for (int i = 0; i < 1024; i++)
            {
                int at = (5 * 1024) + (i * 2);
                Assert.That(_cpu.memory.Raw[Buffer + i], Is.EqualTo((image[at] << 8) | image[at + 1]), "word " + i);
            }

            Assert.That(RemainingWords(), Is.Zero);
            Assert.That(Get(9), Is.EqualTo((int)Buffer + 1024), "last memory address");
        }

        [Test]
        public void Write_ChangesTheDisketteOnly_NotTheImageOfTheCaller()
        {
            byte[] mine = Diskette(DoubleDensityBytes, 7);
            byte before = mine[1024];
            _drives.Insert(0, mine);
            _cpu.memory.Raw[Buffer] = 0xCAFE;

            Assert.That(Command(WriteData, DoubleDensity, sector: 1), Is.Zero);

            byte[] now = _drives.GetImage(0)!;
            Assert.That((now[1024] << 8) | now[1025], Is.EqualTo(0xCAFE));
            Assert.That(mine[1024], Is.EqualTo(before));
            Assert.That(_drives.IsModified(0), Is.True);
        }

        [Test]
        public void Write_OnAProtectedDiskette_IsRefused()
        {
            _drives.Insert(0, Diskette(DoubleDensityBytes, 7), readOnly: true);
            Assert.That(Command(WriteData, DoubleDensity), Is.EqualTo(14), "16 octal, write protected");
            Assert.That(RemainingWords(), Is.EqualTo(512), "nothing was written");
            Assert.That(_drives.IsModified(0), Is.False);
        }

        [TestCase(2, DoubleDensityBytes, 10, TestName = "WrongDensity_IsFormatMismatch")]
        [TestCase(3, DoubleDensityBytes, 11, TestName = "SingleDensityWith1024Bytes_IsIllegal")]
        [TestCase(4, SingleDensityBytes, 12, TestName = "DoubleSidedAskedOnOneSide")]
        [TestCase(11, DoubleDensityBytes, 13, TestName = "SingleSidedAskedOnTwoSides")]
        [TestCase(DoubleDensity, 630784, 8, TestName = "SizeOfNoFormat_IsFormatNotFound")]
        public void WrongFormat_IsReported(int format, int size, int error)
        {
            _drives.Insert(0, new byte[size]);
            Assert.That(Command(ReadData, format), Is.EqualTo(error));
        }

        [TestCase(256256, 2)]
        [TestCase(SingleDensityBytes, 0)]
        [TestCase(319488, 0)]
        [TestCase(DoubleDensityBytes, DoubleDensity)]
        [TestCase(1310720, DoubleDensity)]
        public void ReadFormat_TellsWhatIsInTheDrive(int size, int format)
        {
            _drives.Insert(1, new byte[size]);
            Assert.That(Command(ReadFormat, 0, drive: 1), Is.Zero);
            Assert.That(Get(7), Is.EqualTo(format | (1 << 8)), "format, and drive 1");
        }

        [Test]
        public void EjectedDrive_IsNotReady_AndTheNextDisketteIsRead()
        {
            _drives.Insert(0, Diskette(DoubleDensityBytes, 1));
            Assert.That(Command(ReadData, DoubleDensity), Is.Zero);
            _drives.Eject(0);
            Assert.That(Command(ReadData, DoubleDensity), Is.EqualTo(16), "20 octal, drive not ready");

            byte[] second = Diskette(DoubleDensityBytes, 99);
            _drives.Insert(0, second);
            Assert.That(Command(ReadData, DoubleDensity), Is.Zero);
            Assert.That(_cpu.memory.Raw[Buffer], Is.EqualTo((second[0] << 8) | second[1]));
        }

        [Test]
        public void DeletedRecord_IsFoundAndReported_UntilTheDisketteIsChanged()
        {
            _drives.Insert(0, Diskette(DoubleDensityBytes, 1));
            Assert.That(Command(WriteEof, DoubleDensity, sector: 3), Is.Zero);

            Assert.That(Command(FindEof, DoubleDensity, sector: 0, sectors: 5), Is.Zero);
            Assert.That(Get(6) & (1 << 5), Is.Not.Zero, "deleted record");
            Assert.That(Command(ReadData, DoubleDensity, sector: 3), Is.EqualTo(15), "17 octal");

            _drives.Insert(0, Diskette(DoubleDensityBytes, 1));
            Assert.That(Command(ReadData, DoubleDensity, sector: 3), Is.Zero);
        }

        [Test]
        public void Copy_MakesTheOtherDisketteTheSame()
        {
            byte[] from = Diskette(DoubleDensityBytes, 5);
            _drives.Insert(0, from);
            _drives.Insert(2, new byte[DoubleDensityBytes]);

            Assert.That(Command(CopyFloppy, DoubleDensity, copyTo: 2), Is.Zero);
            Assert.That(_drives.GetImage(2), Is.EqualTo(from));
        }

        [Test]
        public void Check_BeyondTheDiskette_TellsTheFirstBadSector()
        {
            _drives.Insert(0, new byte[1200 * 1024]);
            Assert.That(Command(CheckFloppy, DoubleDensity, sector: 1199, sectors: 4), Is.EqualTo(6), "sector not found");
            Assert.That(Get(9), Is.EqualTo((75 << 8) | 1), "sector 1200 is track 75, side 0, sector 1");
        }

        // The sizes come from the card's table of sectors on a track (ROM 0B1BH); the filling from its track images.
        [TestCase(2, SingleDensityBytes, 77 * 26 * 128, 0xE5)]
        [TestCase(1, SingleDensityBytes, 77 * 15 * 256, 0xE5)]
        [TestCase(0, 256256, SingleDensityBytes, 0xE5)]
        [TestCase(8, SingleDensityBytes, 77 * 15 * 512, 0x40)]
        [TestCase(9, SingleDensityBytes, 77 * 26 * 256, 0x40)]
        [TestCase(13, DoubleDensityBytes, 77 * 2 * 26 * 256, 0x40)]
        [TestCase(DoubleDensity, DoubleDensityBytes, DoubleDensityBytes, 0x40)]
        public void Format_MakesTheDisketteNew(int format, int sizeBefore, int sizeAfter, int filling)
        {
            _drives.Insert(0, Diskette(sizeBefore, 1));
            Assert.That(Command(FormatFloppy, format), Is.Zero);

            byte[] image = _drives.GetImage(0)!;
            Assert.That(image, Has.Length.EqualTo(sizeAfter));
            Assert.That(image, Is.All.EqualTo((byte)filling));
            Assert.That(_drives.IsModified(0), Is.True);
            Assert.That(Command(ReadFormat, 0), Is.Zero);
            Assert.That(Get(7) & 0x0F, Is.EqualTo(format), "the card knows the format it made");
            Assert.That(Command(ReadData, format, sector: 20), Is.Zero);
        }

        // The number of sides is a hole in the diskette; formatting cannot change it.
        [TestCase(DoubleDensity, SingleDensityBytes, 12)]
        [TestCase(0, DoubleDensityBytes, 13)]
        [TestCase(3, SingleDensityBytes, 11)]
        public void Format_ThatDoesNotFitTheDiskette_LeavesItAlone(int format, int size, int error)
        {
            byte[] before = Diskette(size, 1);
            _drives.Insert(0, before);
            Assert.That(Command(FormatFloppy, format), Is.EqualTo(error));
            Assert.That(_drives.GetImage(0), Is.EqualTo(before));
        }

        [Test]
        public void FormatTrack_WritesOneSideOfOneTrack()
        {
            byte[] expected = Diskette(DoubleDensityBytes, 1);
            _drives.Insert(0, expected);
            Assert.That(Command(FormatTrack, DoubleDensity, sector: 8 + 3), Is.Zero);
            Array.Fill(expected, (byte)0x40, 8 * 1024, 8 * 1024);
            Assert.That(_drives.GetImage(0), Is.EqualTo(expected), "track 0, side 1");
        }

        // ND's test TEST-FORMATS does this: the last track in every format, and back again.
        [Test]
        public void FormatTrack_GivesOneTrackAnotherFormat([Values(4, 5, 6, 12, 13)] int format)
        {
            int sectors = format == 4 ? 8 : format == 5 || format == 12 ? 15 : 26;
            int track76 = 76 * 2 * sectors;
            byte[] before = Diskette(DoubleDensityBytes, 1);
            _drives.Insert(0, before);

            Assert.That(Command(FormatTrack, format, sector: track76), Is.Zero);
            Assert.That(Command(WriteData, format, sector: track76 + 2, sectors: 3), Is.Zero);
            Assert.That(Command(ReadData, format, sector: track76, sectors: sectors), Is.Zero);
            Assert.That(Command(CheckFloppy, format, sector: track76, sectors: sectors), Is.Zero);
            Assert.That(_drives.GetImage(0), Is.EqualTo(before), "the rest of the diskette, side 1 of the track too");

            Assert.That(Command(ReadFormat, format, sector: track76), Is.Zero);
            Assert.That(Get(7) & 0x0F, Is.EqualTo(format));
            Assert.That(Command(ReadData, DoubleDensity, sector: 76 * 2 * 8), Is.EqualTo(10), "12 octal, format mismatch");
            Assert.That(Get(7) & 0x0F, Is.EqualTo(format), "the card tells what it found");
            Assert.That(Command(ReadData, DoubleDensity, sector: (76 * 2 * 8) - 1, sectors: 2), Is.EqualTo(10), "on the way into the track");
            Assert.That(Command(ReadData, DoubleDensity, sector: (76 * 2 * 8) - 1), Is.Zero);
            Assert.That(Command(ReadData, DoubleDensity, sector: (76 * 2 * 8) + 8), Is.Zero, "side 1");

            Assert.That(Command(FormatTrack, DoubleDensity, sector: 76 * 2 * 8), Is.Zero);
            Assert.That(Command(ReadData, DoubleDensity, sector: 76 * 2 * 8, sectors: 8), Is.Zero);
            Array.Fill(before, (byte)0x40, 76 * 2 * 8 * 1024, 8 * 1024);
            Assert.That(_drives.GetImage(0), Is.EqualTo(before));
        }

        [Test]
        public void FormatTrack_OfEveryTrack_MakesAnotherDiskette()
        {
            _drives.Insert(0, Diskette(SingleDensityBytes, 1));
            for (int track = 0; track < 77; track++)
            {
                Assert.That(_drives.Length(0), Is.EqualTo(SingleDensityBytes));
                Assert.That(Command(FormatTrack, 1, sector: track * 15), Is.Zero);
            }

            Assert.That(_drives.GetImage(0), Has.Length.EqualTo(77 * 15 * 256).And.All.EqualTo((byte)0xE5));
            Assert.That(Command(ReadData, 1, sector: 76 * 15), Is.Zero);
        }

        [Test]
        public void Copy_StopsAtATrackInAnotherFormat()
        {
            _drives.Insert(0, Diskette(DoubleDensityBytes, 5));
            _drives.Insert(1, new byte[DoubleDensityBytes]);
            Assert.That(Command(FormatTrack, 13, sector: 40 * 2 * 26), Is.Zero);
            Assert.That(Command(CopyFloppy, DoubleDensity, copyTo: 1), Is.EqualTo(10), "12 octal, format mismatch");
        }

        [Test]
        public void Read_AfterTheLastTrack_IsOutOfRange()
        {
            _drives.Insert(0, Diskette(DoubleDensityBytes, 5));
            Assert.That(Command(ReadData, DoubleDensity, sector: (77 * 2 * 8) - 1, sectors: 2), Is.EqualTo(24), "30 octal");
        }

        // The memory ends at 10000000 octal words; the card asks for an address above it.
        [TestCase(ReadData)]
        [TestCase(WriteData)]
        public void Transfer_WithMemoryThatIsNotThere_IsABusError(int function)
        {
            byte[] before = Diskette(DoubleDensityBytes, 1);
            _drives.Insert(0, before);
            Put(0, function | (DoubleDensity << 8));
            Put(1, 3);
            Put(2, 0x80);
            Put(3, 0);
            Put(4, 0);
            Put(5, 1);
            _card.Write(Base + 5, 0);
            _card.Write(Base + 7, (ushort)Block);
            _card.Write(Base + 3, 1 << 8);
            for (int i = 0; i < 1000; i++) _card.Clock();
            Assert.That(Get(6) >> 9, Is.EqualTo(34), "42 octal, bus error data transfer");
            Assert.That(_drives.GetImage(0), Is.EqualTo(before));
        }

        [Test]
        public void CommandBlock_InMemoryThatIsNotThere_ShowsInTheDataRegister()
        {
            _drives.Insert(0, Diskette(DoubleDensityBytes, 1));
            _card.Write(Base + 5, 0x80);
            _card.Write(Base + 7, 0);
            _card.Write(Base + 3, 1 << 8);
            for (int i = 0; i < 1000; i++) _card.Clock();
            int data = _card.Read(Base);
            Assert.That(data >> 9, Is.EqualTo(33), "41 octal, bus error status transfer");
            Assert.That(data & 0x90, Is.EqualTo(0x90), "hard error, and the or of errors");
            Assert.That(Command(ReadData, DoubleDensity), Is.Zero);
            Assert.That(Status() & 0x90, Is.Zero);
        }

        [Test]
        public void Format_OfAProtectedDiskette_IsRefused()
        {
            _drives.Insert(0, new byte[DoubleDensityBytes], readOnly: true);
            Assert.That(Command(FormatFloppy, DoubleDensity), Is.EqualTo(14));
        }

        [TestCase(1 << 8)]
        [TestCase((1 << 8) | (1 << 5))]
        public void ExtendedStatus_NeedsNoDiskette_AndTellsHowTheLastCommandEnded(int control)
        {
            Assert.That(Command(ReadData, DoubleDensity, sectors: 2), Is.EqualTo(16), "20 octal, drive not ready");
            int[] last = [Get(6), Get(7), Get(8), Get(9), Get(10), Get(11)];

            Assert.That(Command(ExtendedStatus, 0, control: control), Is.Zero);
            Assert.That(_cpu.memory.Raw[Buffer], Is.EqualTo(0x0C28), "the number of the card, 3112");
            for (uint i = 0; i < last.Length; i++)
                Assert.That(_cpu.memory.Raw[Buffer + 12 + i], Is.EqualTo(last[i]), "status word " + i);
        }

        [Test]
        public void Streamer_ThatIsNotThere_IsNotReady() =>
            Assert.That(Command(ReadData, 0, control: (1 << 8) | (1 << 5)), Is.EqualTo(16), "20 octal");

        // 70 octal is "identify floppy" in the manual, but it is not in the command table of the card.
        [TestCase(0x38)]
        [TestCase(0x3A)]
        public void UnknownCommand_IsIllegal(int function)
        {
            _drives.Insert(0, new byte[DoubleDensityBytes]);
            Assert.That(Command(function, DoubleDensity), Is.EqualTo(35), "43 octal");
        }

        [Test]
        public void DeviceClear_StopsTheCommandUnderWay()
        {
            _drives.Insert(0, new byte[DoubleDensityBytes]);
            Put(0, ReadData | (DoubleDensity << 8));
            _card.Write(Base + 7, (ushort)Block);
            _card.Write(Base + 3, (1 << 8) | (1 << 1));
            _card.Write(Base + 3, 1 << 4);
            for (int i = 0; i < 2000; i++) _card.Clock();
            Assert.That(_card.InterruptBits, Is.Zero, "no interrupt from a command that was cleared");
        }

        [Test]
        public void Detach_FreesTheAddressForAnotherDevice()
        {
            _cpu.iobus.Attach(_card);
            Assert.That(_cpu.iobus.Iox(Base + 2, false, 0, out _), Is.True);
            Assert.That(_cpu.iobus.Detach(_card), Is.True);
            Assert.That(_cpu.iobus.Iox(Base + 2, false, 0, out _), Is.False);
        }
    }
}
