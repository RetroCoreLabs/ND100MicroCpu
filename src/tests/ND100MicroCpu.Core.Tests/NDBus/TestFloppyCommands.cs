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
        private int Command(int function, int format, int drive = 0, int sector = 0, int sectors = 1, int copyTo = 0)
        {
            Put(0, function | (drive << 6) | (format << 8) | (copyTo << 14));
            Put(1, sector);
            Put(2, 0);
            Put(3, (int)Buffer);
            Put(4, 0); // the count is a number of sectors
            Put(5, sectors);
            _card.Write(Base + 5, 0);
            _card.Write(Base + 7, (ushort)Block);
            _card.Write(Base + 3, 1 << 8);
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

        [Test]
        public void UnknownCommand_IsIllegal()
        {
            _drives.Insert(0, new byte[DoubleDensityBytes]);
            Assert.That(Command(0x3A, DoubleDensity), Is.EqualTo(35), "43 octal");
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
