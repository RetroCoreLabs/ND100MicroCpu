//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System.IO.Compression;
using System.Text;
using ND100MicroCpu.Core.Common;
using ND100MicroCpu.Core.NDBus;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.NDBusTests
{
    /// <summary>
    /// The floppy card without DMA against ND-11.012.01 and the test program FLOPPY-FU-1986F.
    /// </summary>
    public class TestFloppyPio
    {
        private const int Base = 0x370;                     // 1560 octal
        private const int DeviceClear = 1 << 4;
        private const int ClearAddress = 1 << 5;
        private const int SingleDensityBytes = 77 * 8 * 512;
        private const int SelectDrive0 = 0xC001;            // 140001 octal: format 3, drive 0
        private const int TimeOutTime = 3_164_000;          // 1.5 seconds
        private const string ImageFolderVariable = "ND_FLOPPY_IMAGES";
        private const string TestProgramVariable = "ND_FLOPPY_FU";

        private readonly StringBuilder _console = new StringBuilder();
        private FloppyDrives _drives = null!;
        private NdFloppyPio _card = null!;
        private CPU _cpu = null!;

        [SetUp]
        public void SetUp()
        {
            Logger.SetDestination(Logger.LogDestination.Disabled);
            Utils.DisableLog = true;
            _drives = new FloppyDrives();
            _card = new NdFloppyPio(0, _drives);
            _drives.OnDisketteChanged += _card.DisketteChanged;
        }

        private static byte[] Diskette()
        {
            byte[] image = new byte[SingleDensityBytes];
            for (int i = 0; i < image.Length; i++) image[i] = (byte)(i + (i >> 8) + (i >> 16));
            return image;
        }

        private void Control(int word) => _card.Write(Base + 3, (ushort)word);
        private int Status() => _card.Read(Base + 2);

        private void RunCommand()
        {
            for (int i = 0; i < 400_000 && (Status() & (1 << 2)) != 0; i++) _card.Clock();
            Assert.That(Status() & 0x0C, Is.EqualTo(1 << 3), "ready, not busy");
        }

        private void Command(int word)
        {
            Control(word);
            Assert.That(Status() & 0x0C, Is.EqualTo(1 << 2), "busy, not ready");
            RunCommand();
        }

        [Test]
        public void StartProm_ComesByteByByte_WhateverIsWrittenInBetween()
        {
            Control(DeviceClear);
            int[] once = new int[384];
            Control(4);
            for (int i = 0; i < once.Length; i++) once[i] = _card.Read(Base);

            Control(DeviceClear);
            for (int i = 0; i < once.Length; i++)
            {
                Control(0x805); // 4005 octal, as the micro code does
                Assert.That(Status() & (1 << 3), Is.Not.Zero);
                Assert.That(_card.Read(Base), Is.EqualTo(once[i]), "byte " + i);
            }

            // Start address, "!", load address 6000 octal, 179 words, and a checksum that fits.
            Assert.That(once[17], Is.EqualTo((int)'!'));
            Assert.That((once[18] << 8) | once[19], Is.EqualTo(0xC00));
            int words = (once[20] << 8) | once[21];
            int sum = 0;
            for (int i = 0; i < words; i++) sum += (once[22 + (i * 2)] << 8) | once[23 + (i * 2)];
            Assert.That(sum & 0xFFFF, Is.EqualTo((once[22 + (words * 2)] << 8) | once[23 + (words * 2)]));
        }

        [Test]
        public void SeekAndRead_BringTheSector()
        {
            byte[] image = Diskette();
            _drives.Insert(0, image);
            Control(DeviceClear);
            _card.Write(Base + 5, SelectDrive0);
            Command(1 << 14);
            Assert.That(Status() & (1 << 7), Is.Not.Zero, "seek complete");
            _card.Write(Base + 5, 0x8000 | (10 << 8));  // ten tracks in
            Command(1 << 13);
            _card.Write(Base + 7, 3 << 8);
            Command(1 << 12);
            Assert.That(Status() & (1 << 6), Is.Not.Zero, "read complete");

            Control(ClearAddress);
            for (int i = 0; i < 256; i++)
            {
                int at = (((10 * 8) + 2) * 512) + (i * 2);
                Assert.That(_card.Read(Base), Is.EqualTo((image[at] << 8) | image[at + 1]), "word " + i);
            }
        }

        [Test]
        public void Write_PutsTheBufferOnTheDiskette()
        {
            _drives.Insert(0, Diskette());
            _card.Write(Base + 5, SelectDrive0);
            _card.Write(Base + 7, 2 << 8);
            Control(ClearAddress);
            for (int i = 0; i < 256; i++) _card.Write(Base + 1, (ushort)(0x4000 + i));
            Control(ClearAddress);
            Command(1 << 9);
            byte[] now = _drives.GetImage(0)!;
            Assert.That((now[512] << 8) | now[513], Is.EqualTo(0x4000));
            Assert.That((now[1022] << 8) | now[1023], Is.EqualTo(0x40FF));
        }

        [Test]
        public void EmptyDrive_IsNotReady_UntilTheErrorIsRead()
        {
            _card.Write(Base + 5, SelectDrive0);
            Assert.That(Status() & (1 << 4), Is.Not.Zero, "error");
            Assert.That(_card.Read(Base + 4), Is.EqualTo(1 << 8));
            Assert.That(_card.Read(Base + 4), Is.Zero);
        }

        [Test]
        public void ProtectedDiskette_IsNotWritten()
        {
            _drives.Insert(0, Diskette(), readOnly: true);
            _card.Write(Base + 5, SelectDrive0);
            _card.Write(Base + 7, 1 << 8);
            Command(1 << 9);
            Assert.That(_card.Read(Base + 4), Is.EqualTo(1 << 9));
            Assert.That(_drives.IsModified(0), Is.False);
        }

        [Test]
        public void DeletedRecord_IsWrittenAndSeen()
        {
            _drives.Insert(0, Diskette());
            _card.Write(Base + 5, SelectDrive0);
            _card.Write(Base + 7, 1 << 8);
            Command(1 << 10);
            Command(1 << 12);
            Assert.That(Status() & (1 << 5), Is.Not.Zero);
        }

        [Test]
        public void DoubleDensityDiskette_HasNoSectorsForThisCard()
        {
            _drives.Insert(0, new byte[77 * 2 * 8 * 1024]);
            _card.Write(Base + 5, SelectDrive0);
            _card.Write(Base + 7, 1 << 8);
            Command(1 << 12);
            Assert.That(_card.Read(Base + 4), Is.EqualTo(1 << 11));
        }

        /// <summary>
        /// One word in the buffer passes the diskette every 64 microseconds, so a program can fill in the rest of the
        /// track, which is twice as long as the buffer. Every record here has the same data, and 1024 words is no
        /// whole number of records, so the ID bytes are written again before their turn.
        /// </summary>
        [Test]
        public void FormatTrack_WritesTheDataOfTheProgram()
        {
            _drives.Insert(0, Diskette());
            _card.Write(Base + 5, SelectDrive0);
            Control(ClearAddress);
            const int RecordWords = 258;
            int written = 0;
            for (; written < 1024; written++) _card.Write(Base + 1, FormatWord(written, RecordWords));

            Control(1 << 8);
            _card.Clock();
            Assert.That(Status() & (1 << 2), Is.Not.Zero, "busy");
            RunCommand();

            byte[] now = _drives.GetImage(0)!;
            Assert.That(now[0], Is.EqualTo(0xE5));
            Assert.That(now[511], Is.EqualTo(0xE5));
            Assert.That(now[8 * 512], Is.EqualTo(Diskette()[8 * 512]), "the next track is as it was");
        }

        private static ushort FormatWord(int i, int recordWords) => (i % recordWords) switch
        {
            0 => 0,
            1 => (ushort)((((i / recordWords) + 1) << 8) | 2),
            _ => 0xE5E5
        };

        // Formats the track under the head; each word is put in the buffer just before the card takes it.
        private void FormatTrackWith(int sectorBytes, int sectors, byte filling)
        {
            int recordWords = 2 + (sectorBytes / 2);
            Control(1 << 8);
            for (int i = 0; i < recordWords * sectors; i++)
            {
                Control(ClearAddress);
                int word = i % recordWords;
                _card.Write(Base + 1, (ushort)(word == 0 ? 0 : word == 1 ? ((i / recordWords) + 1) << 8 : filling * 0x101));
                Control(ClearAddress);
                for (int clock = i == 0 ? 300 : 135; clock > 0; clock--) _card.Clock();
            }

            Assert.That(Status() & 0x0C, Is.EqualTo(1 << 3), "the track is written");
            Assert.That(_card.Read(Base + 4), Is.Zero, "no error");
        }

        private byte FirstByteOfSector(int sector)
        {
            _card.Write(Base + 7, (ushort)(sector << 8));
            Control(ClearAddress);
            Command(1 << 12);
            Assert.That(_card.Read(Base + 4), Is.Zero, "no error");
            Control(ClearAddress);
            return (byte)_card.Read(Base);
        }

        /// <summary>
        /// A diskette with 512 bytes in a sector gets 256. Half way the tracks differ, as they do on a real diskette; the
        /// image changes when the last track is written.
        /// </summary>
        [Test]
        public void FormatTrack_WithAnotherSectorSize_MakesAnotherDiskette()
        {
            byte[] before = Diskette();
            _drives.Insert(0, before);
            _card.Write(Base + 5, 1 | (2 << 14)); // drive 0, 256 bytes in a sector
            FormatTrackWith(256, 15, 1);
            Assert.That(FirstByteOfSector(15), Is.EqualTo(1));
            Assert.That(_drives.GetImage(0), Is.EqualTo(before));

            for (int track = 1; track < 77; track++)
            {
                _card.Write(Base + 5, (1 << 15) | (1 << 8)); // one track inwards
                Command(1 << 13);
                FormatTrackWith(256, 15, (byte)(track + 1));
            }

            byte[] image = _drives.GetImage(0)!;
            Assert.That(image, Has.Length.EqualTo(77 * 15 * 256));
            for (int i = 0; i < image.Length; i++)
                if (image[i] != (i / (15 * 256)) + 1) Assert.Fail("byte " + i + " is " + image[i]);
            Assert.That(FirstByteOfSector(3), Is.EqualTo(77));
        }

        /// <summary>
        /// Control word bit 6 starts the time-out (drawing of card 1111). It gives status bit 8 and an interrupt after
        /// about 1.5 seconds, and not when a command ends before that.
        /// </summary>
        [Test]
        public void TimeOut_Interrupts_UnlessACommandEndsFirst()
        {
            _drives.Insert(0, Diskette());
            _card.Write(Base + 5, SelectDrive0);

            Control(1 << 6);
            for (int i = 1; i < TimeOutTime; i++) _card.Clock();
            Assert.That(Status() & (1 << 8), Is.Zero);
            _card.Clock();
            Assert.That(Status() & (1 << 8), Is.Not.Zero);

            Control((1 << 6) | (1 << 14));
            Assert.That(Status() & (1 << 8), Is.Zero, "starts again");
            for (int i = 0; i <= TimeOutTime; i++) _card.Clock();
            Assert.That(Status() & (1 << 8), Is.Zero, "the command ended in time");

            Control(1 << 6);
            Control(1 << 4);
            for (int i = 0; i <= TimeOutTime; i++) _card.Clock();
            Assert.That(Status() & (1 << 8), Is.Zero, "device clear");
        }

        [Test]
        public void Interrupt_ComesWhenTheCommandEnds_AndIdentTakesIt()
        {
            _drives.Insert(0, Diskette());
            _card.Write(Base + 5, SelectDrive0);
            Control((1 << 14) | (1 << 1));
            Assert.That(_card.InterruptBits, Is.Zero);
            for (int i = 0; i < 1000; i++) _card.Clock();
            Assert.That(_card.InterruptBits, Is.EqualTo(1 << 11));
            Assert.That(_card.Ident(11), Is.EqualTo(17), "21 octal");
            Assert.That(_card.InterruptBits, Is.Zero);
        }

        #region With the whole machine

        private void PowerOn(CPUType type)
        {
            _console.Clear();
            _cpu = new CPU(null, type);
            if (type == CPUType.ND120) _cpu.hw.uart2661!.OnTextOutput += Print;
            else _cpu.hw.uart!.OnTextOutput += Print;
            _cpu.iobus.Attach(_card);
            Assert.That(RunUntil("#", 8), Is.True, "the operator console came up");
        }

        private void Print(char c) => _console.Append((char)(c & 0x7F));

        private void Run(int clocks)
        {
            for (int i = 0; i < clocks; i++) _cpu.TickCpu();
        }

        private bool RunUntil(string text, int millionClocks, int from = 0)
        {
            for (int i = 0; i < millionClocks * 100; i++)
            {
                Run(10_000);
                if (_console.ToString().IndexOf(text, from, StringComparison.Ordinal) >= 0) return true;
            }

            return false;
        }

        private void Type(string keys)
        {
            for (int i = 0; i < keys.Length; i++)
            {
                _cpu.hw.AddConsoleChar(keys[i]);
                Run(150_000);
            }
        }

        // A diskette with a program that jumps to itself.
        private static byte[] StartDiskette()
        {
            // Start address 2000 octal, "!", load address, two words, checksum, action 0.
            int[] program = ['2', '0', '0', '0', 13, 10, '0', '!', 4, 0, 0, 2, 0xA8, 0, 0x12, 0x34, 0xBA, 0x34, 0];
            byte[] image = new byte[SingleDensityBytes];
            for (int i = 0; i < program.Length; i++) image[(i * 2) + 1] = (byte)program[i];
            return image;
        }

        /// <summary>
        /// The start PROM gets a program from the diskette into memory on every CPU: one character in each word, as
        /// the program in the PROM reads it (6215 and 6232 octal).
        /// </summary>
        [Test]
        public void Load_FromThePromAndTheDiskette_StartsTheProgram([Values(CPUType.ND100, CPUType.ND100CX, CPUType.ND110, CPUType.ND120)] CPUType type)
        {
            _drives.Insert(0, StartDiskette());
            PowerOn(type);
            Type("1560$");
            for (int i = 0; i < 2000 && _cpu.memory.Raw[0x401] != 0x1234; i++) Run(10_000);
            Assert.That(_cpu.memory.Raw[0x401], Is.EqualTo(0x1234), "the console says: " + _console);
            Assert.That(_cpu.memory.Raw[0x400], Is.EqualTo(0xA800));
        }

        /// <summary>
        /// A machine that has run a program from a diskette comes back to the operator console after a master clear,
        /// and starts the same diskette again.
        /// </summary>
        [Test]
        public void MasterClear_AfterAProgram_AndTheDisketteStartsAgain(
            [Values(CPUType.ND100, CPUType.ND100CX, CPUType.ND110, CPUType.ND120)] CPUType type, [Values] bool dma)
        {
            // Nothing on the diskette starts with the DMA card, so its error program runs.
            _drives.Insert(0, dma ? new byte[SingleDensityBytes] : StartDiskette());
            PowerOn(type);
            if (dma)
            {
                _cpu.iobus.Detach(_card);
                _cpu.iobus.Attach(new NdFloppyDma(0, _cpu.iobus.Dma, _drives));
            }

            for (int turn = 0; turn < 2; turn++)
            {
                Type("1560$");
                Run(4_000_000);
                _console.Clear();
                _cpu.ResetCpu();
                Assert.That(RunUntil("#", 8), Is.True, "no prompt after master clear " + turn);
            }
        }

        /// <summary>
        /// Starts each diskette in the folder and prints the console.
        /// </summary>
        [Test]
        [Explicit("needs single density images from the software archive, in the folder named by ND_FLOPPY_IMAGES")]
        public void Load_RealDiskettes([Values(CPUType.ND100, CPUType.ND110, CPUType.ND120)] CPUType type)
        {
            string[] files = Directory.GetFiles(Environment.GetEnvironmentVariable(ImageFolderVariable)!, "*.img.gz");
            StringBuilder failed = new StringBuilder();
            for (int i = 0; i < files.Length; i++)
            {
                using GZipStream unpack = new GZipStream(File.OpenRead(files[i]), CompressionMode.Decompress);
                using MemoryStream all = new MemoryStream();
                unpack.CopyTo(all);
                _drives.Insert(0, all.ToArray());
                PowerOn(type);
                Type("1560$");
                bool prompt = RunUntil("*", 15);
                TestContext.Out.WriteLine("=== " + type + " " + Path.GetFileName(files[i]) + (prompt ? " OK" : " NO PROMPT") + "\n" + _console);
                if (!prompt) failed.Append(Path.GetFileName(files[i])).Append(' ');
            }

            Assert.That(failed.ToString(), Is.Empty);
        }

        /// <summary>
        /// Norsk Data's own test of this card, FLOPPY-FU-1986F, with a diskette of each format. The program numbers the
        /// formats the other way round than the control word: 0 is 512 bytes a sector, 1 is 256 and 2 is 128.
        /// It does not format, so the diskette must have the format that is asked for.
        /// </summary>
        [TestCase('0', 77 * 8 * 512)]
        [TestCase('1', 77 * 15 * 256)]
        [TestCase('2', 77 * 26 * 128)]
        [Explicit("needs the program FLOPPY-FU-1986F.BPUN, in the file named by ND_FLOPPY_FU")]
        public void Run_FloppyFu(char format, int disketteBytes)
        {
            _drives.Insert(0, new byte[disketteBytes]);
            PowerOn(CPUType.ND110);
            _cpu.iobus.Attach(NdBinaryLoadDevice.PaperTapeReader(File.ReadAllBytes(Environment.GetEnvironmentVariable(TestProgramVariable)!)));
            Type("400$");
            string[] dialogue =
            [
                "N-100 SYSTEM", "Y", "DEVICE NO", "1560\r", "FORMAT  NUMBERS", "Y", "FORMAT (0", format + "\r", "UNIT NO", "0\r",
                "TESTS IN LOOP", ""
            ];
            try
            {
                int from = 0;
                for (int i = 0; i < dialogue.Length; i += 2)
                {
                    Assert.That(RunUntil(dialogue[i], 1500, from), Is.True, "no " + dialogue[i]);
                    from = _console.Length;
                    Type(dialogue[i + 1]);
                }
            }
            finally
            {
                TestContext.Out.WriteLine(_console);
            }

            Assert.That(_console.ToString(), Does.Not.Contain("ERROR").And.Not.Contain("EXPECTED"));
        }

        #endregion With the whole machine
    }
}
