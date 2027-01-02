//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using ND100MicroCpu.Core.Common;
using ND100MicroCpu.Core.NDBus;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.NDBusTests
{
    /// <summary>
    /// Starts a machine from a floppy the way an operator does: power on, wait for the "#", type "1560$". The LOAD
    /// micro code asks the floppy card for one byte at a time, and the card finds the start program on the diskette.
    /// Sources: the micro code listings (BINARY LOADER) and the card's own program, ROM 34300G, 1AE8H to 1C04H and
    /// 1F1CH to 1F7FH.
    /// </summary>
    public class TestFloppyBoot
    {
        private const int DoubleDensityBytes = 77 * 2 * 8 * 1024;
        private const int SingleDensityBytes = 77 * 8 * 512;
        private const ushort LoadAddress = 0x400;    // 2000 octal
        private const ushort JumpToSelf = 0xA800;    // 124000 octal: JMP * + 0

        /// <summary>
        /// Folder with images from the Norsk Data software archive (.img or .img.gz), for the tests that need real
        /// diskettes. Images are not kept in this repository.
        /// </summary>
        private const string ImageFolderVariable = "ND_FLOPPY_IMAGES";

        private readonly StringBuilder _console = new StringBuilder();
        private CPU _cpu = null!;
        private FloppyDrives _drives = null!;

        private void PowerOn(CPUType type)
        {
            Logger.SetDestination(Logger.LogDestination.Disabled);
            Utils.DisableLog = true;
            _console.Clear();
            _cpu = new CPU(null, type);
            if (type == CPUType.ND120) _cpu.hw.uart2661!.OnTextOutput += Print;
            else _cpu.hw.uart!.OnTextOutput += Print;

            _drives = new FloppyDrives();
            NdFloppyDma card = new NdFloppyDma(0, _cpu.iobus.Dma, _drives);
            _drives.OnDisketteChanged += card.DisketteChanged;
            _cpu.iobus.Attach(card);
        }

        // As the terminal shows it: seven bits. Programs that set the line to eight bits put the parity bit in bit 7
        // themselves. What the interface sends is in TestConsoleParity.
        private void Print(char c) => _console.Append((char)(c & 0x7F));

        private bool RunUntilConsoleHas(string text, long clocks, int from = 0)
        {
            for (long i = 0; i < clocks; i += 10_000)
            {
                for (int j = 0; j < 10_000; j++) _cpu.TickCpu();
                string shown = _console.ToString();
                if (shown.IndexOf(text, from, StringComparison.Ordinal) >= 0) return true;
                // The card's own message ends the start; nothing more comes.
                if (shown.Contains("BOOTSTTRAP", StringComparison.Ordinal)) return false;
            }

            return false;
        }

        private void Type(string keys)
        {
            for (int i = 0; i < keys.Length; i++)
            {
                _cpu.hw.AddConsoleChar(keys[i]);
                for (int j = 0; j < 150_000; j++) _cpu.TickCpu();
            }
        }

        private void PressLoad(string keys)
        {
            Assert.That(RunUntilConsoleHas("#", 8_000_000), Is.True, "the operator console came up; it says: " + _console);
            Type(keys);
        }

        private static ushort ProgramWord(int i) => i == 0 ? JumpToSelf : (ushort)(0x5000 ^ i);

        // The start program of a diskette: start address, "!", load address, word count, data, checksum, action 0.
        // bytesForEach is 1 for a byte in each byte, 2 for a character in each word; the card knows both.
        private static byte[] Diskette(int size, int words, int bytesForEach)
        {
            MemoryStream program = new MemoryStream();
            program.Write(Encoding.ASCII.GetBytes("2000\r\n0!"));
            WriteWord(program, LoadAddress);
            WriteWord(program, (ushort)words);
            ushort sum = 0;
            for (int i = 0; i < words; i++)
            {
                WriteWord(program, ProgramWord(i));
                sum += ProgramWord(i);
            }

            WriteWord(program, sum);
            program.WriteByte(0);

            byte[] bytes = program.ToArray();
            byte[] image = new byte[size];
            for (int i = 0; i < bytes.Length; i++) image[(i * bytesForEach) + bytesForEach - 1] = bytes[i];
            return image;
        }

        private static void WriteWord(Stream stream, ushort word)
        {
            stream.WriteByte((byte)(word >> 8));
            stream.WriteByte((byte)word);
        }

        // 100 words fit in the first 2048 bytes of the diskette; 3000 words need more reads.
        [Test]
        public void Load_PutsTheProgramInMemory_AndStartsIt(
            [Values(CPUType.ND100, CPUType.ND100CX, CPUType.ND110, CPUType.ND120)] CPUType type,
            [Values(100, 3000)] int words,
            [Values(1, 2)] int bytesForEach)
        {
            PowerOn(type);
            _drives.Insert(0, Diskette(DoubleDensityBytes, words, bytesForEach));
            PressLoad("1560$");
            for (int i = 0; i < 20_000_000 && _cpu.hw.cpu_regs.STOP; i++) _cpu.TickCpu();

            Assert.That(_cpu.hw.cpu_regs.STOP, Is.False, "the machine runs after the load; the console says: " + _console);
            for (int i = 0; i < words; i++)
            {
                Assert.That(_cpu.memory.ReadPhysicalMemory((uint)(LoadAddress + i)), Is.EqualTo(ProgramWord(i)), "word " + i);
            }
        }

        [Test]
        public void Load_AnotherDiskette_IsTheOneThatStarts()
        {
            PowerOn(CPUType.ND110);
            _drives.Insert(0, Diskette(DoubleDensityBytes, 100, 1));
            _drives.Insert(0, Diskette(SingleDensityBytes, 200, 1));
            PressLoad("1560$");
            for (int i = 0; i < 20_000_000 && _cpu.hw.cpu_regs.STOP; i++) _cpu.TickCpu();

            Assert.That(_cpu.memory.ReadPhysicalMemory(LoadAddress + 199), Is.EqualTo(ProgramWord(199)));
        }

        [Test]
        public void Load_EmptyDrive_PrintsLoadError20([Values(CPUType.ND100, CPUType.ND110, CPUType.ND120)] CPUType type)
        {
            PowerOn(type);
            PressLoad("1560$");
            Assert.That(RunUntilConsoleHas("** LOAD-ERROR:    20 **", 40_000_000), Is.True, "the console says: " + _console);
        }

        [Test]
        public void Load_DisketteWithNoStartProgram_PrintsLoadError50()
        {
            PowerOn(CPUType.ND110);
            _drives.Insert(0, new byte[DoubleDensityBytes]);
            PressLoad("1560$");
            Assert.That(RunUntilConsoleHas("** LOAD-ERROR:    50 **", 40_000_000), Is.True, "the console says: " + _console);
        }

        /// <summary>
        /// Every diskette in the folder starts on every CPU type; prints what each one shows on the console.
        /// </summary>
        [Test]
        [Explicit("needs images from the software archive, in the folder named by ND_FLOPPY_IMAGES")]
        public void Load_RealDiskettes([Values(CPUType.ND100, CPUType.ND100CX, CPUType.ND110, CPUType.ND120)] CPUType type)
        {
            string? folder = Environment.GetEnvironmentVariable(ImageFolderVariable);
            Assert.That(folder, Is.Not.Null.And.Not.Empty, ImageFolderVariable + " names the folder with the images");
            string[] files = Directory.GetFiles(folder!, "*.img*");
            Array.Sort(files, StringComparer.Ordinal);
            StringBuilder failed = new StringBuilder();
            for (int i = 0; i < files.Length; i++)
            {
                PowerOn(type);
                _drives.Insert(0, ReadImage(files[i]));
                PressLoad("1560$");
                bool prompt = RunUntilConsoleHas("TPE>", 30_000_000) || EndsWithMonitorPrompt();
                TestContext.Out.WriteLine("=== " + type + " " + Path.GetFileName(files[i]) + (prompt ? " OK" : " NO PROMPT") + ", console control " + Utils.Int2Oct(_cpu.hw.cpu_regs.IOControl) + "\n" + _console + "\n");
                if (!prompt) failed.Append(Path.GetFileName(files[i])).Append(' ');
            }

            Assert.That(failed.ToString(), Is.Empty, "diskettes that did not come to a prompt");
        }

        /// <summary>
        /// Starts the test monitor (TPE) from a real diskette, types commands, and waits for the answer. The folder
        /// must hold one image: a diskette with TPE and its test programs.
        /// </summary>
        [Test]
        [Explicit("needs a TPE diskette from the software archive, in the folder named by ND_FLOPPY_IMAGES")]
        [TestCase("LIST-FILE\r|File name|\r|All-file-names|\r|TPE>", 60)]
        [TestCase("INSTR\r|TPE>|SET-PARA,N,N,Y,N,Y\r|TPE>|RUN\r|=== End of run ===", 400)]
        // The ND-100/CX needs twice as long as the others: it tests the extended page tables too.
        [TestCase("PAGING\r|TPE>|RUN\r|Test number(s)|\r|All-tests|\r|Test finished", 3000)]
        [TestCase("PAGING\r|TPE>|RUN\r|Test number(s)|9\r|Run mode|\r|Test finished", 1500, TestName = "Run_Paging_Part09")]
        [TestCase("PAGING\r|TPE>|RUN\r|Test number(s)|10\r|Run mode|\r|Test finished", 1500, TestName = "Run_Paging_Part10")]
        [TestCase("PAGING\r|TPE>|RUN\r|Test number(s)|11\r|Run mode|\r|Test finished", 1500, TestName = "Run_Paging_Part11")]
        [TestCase("FLOPPY-STREA\r|TPE>|SELECT-DEVICE\r|Device name|FLOPPY-DISC-1\r|Unit|1\r|TPE>|FUNCTION\r|FUNC>|RUN\r|FUNC>", 400, TestName = "Run_FloppyStreamer")]
        public void Run_TestProgram(string dialogue, int millionClocks)
        {
            CPUType type = Enum.Parse<CPUType>(Environment.GetEnvironmentVariable("ND_CPU") ?? nameof(CPUType.ND110));
            string[] files = Directory.GetFiles(Environment.GetEnvironmentVariable(ImageFolderVariable)!, "*.img*");
            PowerOn(type);
            _drives.Insert(0, ReadImage(files[0]));
            _drives.Insert(1, new byte[77 * 2 * 8 * 1024]);
            PressLoad("1560$");
            Assert.That(RunUntilConsoleHas("TPE>", 30_000_000), Is.True, "the console says: " + _console);

            string[] steps = dialogue.Split('|');
            try
            {
                for (int i = 0; i < steps.Length; i += 2)
                {
                    int before = _console.Length;
                    Type(steps[i]);
                    Assert.That(RunUntilConsoleHas(steps[i + 1], millionClocks * 1_000_000L, before), Is.True, "no " + steps[i + 1]);
                }
            }
            finally
            {
                TestContext.Out.WriteLine("=== " + type + "\n" + _console);
            }

            Assert.That(_console.ToString(), Does.Not.Contain("***"), "the test program reports an error");
        }

        /// <summary>
        /// Types other commands to TPE: the environment variable ND_TPE_DIALOGUE holds what to type and what to wait for,
        /// in turn, with "|" between and "\r" for the return key. Drive 1 has an empty diskette for the test to write on.
        /// </summary>
        [Test]
        [Explicit("needs a TPE diskette in the folder named by ND_FLOPPY_IMAGES, and ND_TPE_DIALOGUE")]
        public void Run_Dialogue() =>
            Run_TestProgram(Environment.GetEnvironmentVariable("ND_TPE_DIALOGUE")!.Replace("\\r", "\r", StringComparison.Ordinal), 150);

        // FLO-MON, the older floppy monitor, asks with a "*".
        private bool EndsWithMonitorPrompt() => _console.ToString().TrimEnd().EndsWith('*');

        private static byte[] ReadImage(string file)
        {
            byte[] bytes = File.ReadAllBytes(file);
            if (!file.EndsWith(".gz", StringComparison.OrdinalIgnoreCase)) return bytes;
            using GZipStream unpack = new GZipStream(new MemoryStream(bytes), CompressionMode.Decompress);
            using MemoryStream all = new MemoryStream();
            unpack.CopyTo(all);
            return all.ToArray();
        }
    }
}
