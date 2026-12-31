//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System.IO;
using System.Text;
using ND100MicroCpu.Core.Common;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.Traps
{
    /// <summary>
    /// The paging traps of the ND-110 and ND-120: page fault, protect violation, "page used", "written in page" and ring
    /// down. The circuit is compared with the recorded answers of the ND-120 gate array model; the micro code
    /// behind the vectors is tested with small ND-100 programs that run with paging and interrupts on.
    /// </summary>
    [Parallelizable(ParallelScope.Children)]
    public class TestPagingTraps
    {
        private const int Start = 0x400;     // 2000 octal, virtual page 1 = physical page 1 in both page tables
        private const int Handler = 0x440;   // the program of level 14
        private const int Pool = 0x460;      // constants
        private const int Pgs = 0x470;       // what the handler saw
        private const int Iic = 0x471;
        private const int SavedP = 0x472;
        private const int Marker = 0x473;    // written by the program when it gets past the instruction
        private const int DataPage = 0x800;  // virtual page 2, physical page 5
        private const int DataMemory = 5 * 0x400;
        private const ushort Data = 0x5A5A;

        // Page table entries, bits 15 to 9
        private const ushort Wpm = 1 << 15;
        private const ushort Rpm = 1 << 14;
        private const ushort Fpm = 1 << 13;
        private const ushort Wip = 1 << 12;
        private const ushort Pgu = 1 << 11;
        private const ushort Full = Wpm | Rpm | Fpm | Wip | Pgu;

        // Instructions
        private const ushort Lda = 0x4800;         // 044000 octal: P relative
        private const ushort Sta = 0x0800;         // 004000
        private const ushort LdaX = 0x4C00;        // LDA ,X
        private const ushort LdaIB = 0x4B00;       // LDA I ,B
        private const ushort StaX = 0x0C00;        // STA ,X
        private const ushort LddX = 0x2C00;        // LDD ,X
        private const ushort MinX = 0x4400;        // MIN ,X
        private const ushort JmpX = 0xAC00;        // JMP ,X
        private const ushort JumpToSelf = 0xA800;  // JMP * + 0
        private const ushort CopyAToB = 0xCC6B;
        private const ushort CopyAToX = 0xCC6F;
        private const ushort TrrPcr = 0xD043;
        private const ushort TrrIie = 0xD045;
        private const ushort TrrPie = 0xD047;
        private const ushort TraPgs = 0xD003;
        private const ushort TraIic = 0xD005;
        private const ushort Pion = 0xD10A;
        private const ushort Sex = 0xD106;
        private const ushort WriteP14 = 0xD772;    // IRW 160 DP
        private const ushort ReadP0 = 0xD782;      // IRR 0 DP

        private const int PageFault = 3;           // internal interrupt codes
        private const int ProtectViolation = 2;

        /// <summary>
        /// The page table layouts: 4 tables with 16 bit entries, and after SEX with 32 bit entries 4 or 16 tables.
        /// </summary>
        public enum Layout
        {
            /// <summary>Four tables, 16 bit entries.</summary>
            Normal,
            /// <summary>Four tables, 32 bit entries.</summary>
            Extended,
            /// <summary>Sixteen tables, 32 bit entries.</summary>
            Sixteen
        }

        private sealed class Machine
        {
            private readonly StringBuilder _console = new StringBuilder();
            private readonly Layout _layout;
            private int _at = Start;
            private int _pool = Pool;

            public Machine(CPUType type, MmuMode mode, Layout layout, int ring)
            {
                Logger.SetDestination(Logger.LogDestination.Disabled);
                Utils.DisableLog = true;
                _layout = layout;
                Cpu = new CPU(null, type) { MmuMode = mode };
                if (type == CPUType.ND120) Cpu.hw.uart2661!.OnTextOutput += c => _console.Append(c);
                else Cpu.hw.uart!.OnTextOutput += c => _console.Append(c);
                for (int i = 0; i < 8_000_000 && _console.ToString().IndexOf('#') < 0; i++) Cpu.TickCpu();
                Assert.That(_console.ToString(), Does.Contain("#"), "the operator console came up");

                Array.Clear(Cpu.memory.Raw, Start, 0x400);

                // Level 14 uses table 0 in ring 3, the program on level 0 uses table 1.
                if (layout != Layout.Normal) Emit(Sex);
                LoadA(Handler);
                Emit(WriteP14);
                LoadA((14 << 3) | 3);
                Emit(TrrPcr);
                LoadA(layout == Layout.Sixteen ? (1 << 11) | 4 | ring : (1 << 9) | ring);
                Emit(TrrPcr);
                LoadA(1 << 14);
                Emit(TrrPie);
                LoadA((1 << ProtectViolation) | (1 << PageFault));
                Emit(TrrIie);
                LoadA(DataPage);
                Emit(CopyAToX);
                Emit(CopyAToB);

                SetEntry(0, 1, Full | (3 << 9), 1); // a lower ring would take the privileges from the handler
                SetEntry(1, 1, (ushort)(Full | (ring << 9)), 1);

                Put(Handler, TraPgs, Relative(Sta, Handler + 1, Pgs), TraIic, Relative(Sta, Handler + 3, Iic),
                    ReadP0, Relative(Sta, Handler + 5, SavedP), JumpToSelf);
            }

            public CPU Cpu { get; }

            public int Instruction { get; private set; }

            public ushort A => Cpu.hw.alu.ReadRegisterE(RegisterEnum.A);

            public ushort this[int address] => Cpu.memory.Raw[address];

            public void Put(int address, params ushort[] words)
            {
                for (int i = 0; i < words.Length; i++) Cpu.memory.Raw[address + i] = words[i];
            }

            private void Emit(ushort instruction) => Cpu.memory.Raw[_at++] = instruction;

            private static ushort Relative(ushort instruction, int from, int to) => (ushort)(instruction | ((to - from) & 0xFF));

            private void LoadA(int constant)
            {
                Cpu.memory.Raw[_pool] = (ushort)constant;
                Emit(Relative(Lda, _at, _pool));
                _pool++;
            }

            private uint EntryAddress(int table, int page)
            {
                int entry = (table << 6) | page;
                if (_layout == Layout.Normal) return (uint)(0xFF00 + entry);
                // With 16 tables, a level that uses only 4 sees the last four of them.
                return (uint)(_layout == Layout.Sixteen && table != 0 ? 0xF800 + entry * 2 : 0xFE00 + entry * 2);
            }

            public void SetEntry(int table, int page, ushort bits, int physicalPage)
            {
                uint address = EntryAddress(table, page);
                if (_layout == Layout.Normal)
                {
                    Cpu.memory.pagingTables.Write(address, (ushort)(bits | physicalPage), false);
                    return;
                }
                Cpu.memory.pagingTables.Write(address, bits, true);
                Cpu.memory.pagingTables.Write(address + 1, (ushort)physicalPage, true);
            }

            public ushort Entry(int table, int page) =>
                (ushort)(Cpu.memory.pagingTables.Read(EntryAddress(table, page), _layout != Layout.Normal) & 0xFE00);

            // Switches on paging and interrupts, runs the instruction and stops in the loop after it or in the handler.
            public Machine Run(ushort instruction)
            {
                Emit(Pion);
                Instruction = _at;
                Emit(instruction);
                Emit(Relative(Sta, _at, Marker));
                int loop = _at;
                Emit(JumpToSelf);

                for (int i = 0; i < "2000!".Length; i++)
                {
                    Cpu.hw.AddConsoleChar("2000!"[i]);
                    for (int j = 0; j < 150_000; j++) Cpu.TickCpu();
                }
                int address = Cpu.hw.mac.fetch_address;
                Assert.That(address, Is.EqualTo(loop).Or.EqualTo(Handler + 6).Or.EqualTo(DataPage),
                    $"the program came to an end; PIL {Cpu.hw.alu.PIL}, console: {_console}");
                Trapped = address == Handler + 6;
                return this;
            }

            public bool Trapped { get; private set; }
        }

        private static readonly CPUType[] Types = { CPUType.ND110, CPUType.ND120 };

        private static void AssertInterrupt(Machine m, int code, int pgs, int savedP)
        {
            Assert.That(m.Trapped, Is.True, "the interrupt came");
            Assert.Multiple(() =>
            {
                Assert.That(m[Iic], Is.EqualTo(code), "internal interrupt code");
                Assert.That(Utils.Int2Oct(m[Pgs]), Is.EqualTo(Utils.Int2Oct((ushort)pgs)), "PGS");
                Assert.That(Utils.Int2Oct(m[SavedP]), Is.EqualTo(Utils.Int2Oct((ushort)savedP)), "P of the program");
                Assert.That(m[Marker], Is.Zero, "the program did not go on");
            });
        }

        [Test]
        public void Circuit_AnswersAsTheGateArray()
        {
            string[] lines = File.ReadAllLines(Path.Combine(TestPaths.TestsDir("Traps"), "TrapCircuitAnswers.txt"));
            AccessMode[] kinds = { AccessMode.READ, AccessMode.INDIRECT, AccessMode.WRITE, AccessMode.FETCH };
            int number = 0;
            for (int l = 0; l < lines.Length; l++)
            {
                if (lines[l].StartsWith('#')) continue;
                for (int c = 0; c < lines[l].Length; c += 2, number++)
                {
                    uint entry = (uint)(number & 0x7F) << 25;
                    int vector = PagingTrap.Vector(entry, (number >> 7) & 3, kinds[number >> 9], out bool violation);
                    string answer = (violation ? "1" : "0") + (vector == PagingTrap.None ? "F" : vector.ToString("X"));
                    Assert.That(answer, Is.EqualTo(lines[l].Substring(c, 2)), $"case {number}");
                }
            }
            Assert.That(number, Is.EqualTo(2048));
        }

        // "If bit 15 is zero ... the P register points to the instruction after the instruction causing the internal hardware
        // status interrupt" (ND-06.014, Paging Status Register).
        [Test]
        public void Data_PageNotInMemory_GivesPageFault([ValueSource(nameof(Types))] CPUType type, [Values] MmuMode mode,
            [Values(LdaX, StaX, LdaIB, MinX)] ushort instruction)
        {
            Machine m = new Machine(type, mode, Layout.Normal, 2);
            m.SetEntry(1, 2, 0, 5);
            m.Put(DataMemory, Data);
            m.Run(instruction);
            AssertInterrupt(m, PageFault, 0x4000 | (1 << 6) | 2, m.Instruction + 1);
            Assert.That(m[DataMemory], Is.EqualTo(Data), "nothing is written");
            Assert.That(m.Entry(1, 2), Is.Zero, "the entry is not touched");
        }

        // "If bit 15 is a one ... the P register has not been incremented"
        [Test]
        public void Fetch_PageNotInMemory_GivesPageFault([ValueSource(nameof(Types))] CPUType type, [Values] MmuMode mode)
        {
            Machine m = new Machine(type, mode, Layout.Normal, 2);
            m.SetEntry(1, 2, 0, 5);
            AssertInterrupt(m.Run(JmpX), PageFault, 0xC000 | (1 << 6) | 2, DataPage);
        }

        [Test]
        [TestCase(LdaX, (ushort)(Wpm | Fpm))]
        [TestCase(StaX, (ushort)(Rpm | Fpm))]
        [TestCase(MinX, (ushort)(Rpm | Fpm))]
        [TestCase(LdaIB, Wpm)]
        public void Data_WithoutPermit_GivesProtectViolation(ushort instruction, ushort permits)
        {
            for (int i = 0; i < Types.Length; i++)
            {
                Machine m = new Machine(Types[i], MmuMode.Legacy, Layout.Normal, 2);
                m.SetEntry(1, 2, (ushort)(permits | Wip | Pgu), 5);
                m.Put(DataMemory, Data);
                m.Run(instruction);
                AssertInterrupt(m, ProtectViolation, 0x4000 | (1 << 6) | 2, m.Instruction + 1);
                Assert.That(m[DataMemory], Is.EqualTo(Data), "nothing is written");
            }
        }

        [Test]
        public void Fetch_WithoutPermit_GivesProtectViolation([ValueSource(nameof(Types))] CPUType type)
        {
            Machine m = new Machine(type, MmuMode.Legacy, Layout.Normal, 2);
            m.SetEntry(1, 2, Wpm | Rpm | Wip | Pgu, 5);
            AssertInterrupt(m.Run(JmpX), ProtectViolation, 0xC000 | (1 << 6) | 2, DataPage);
        }

        // Bit 14 is only set for the permits.
        [Test]
        public void Data_InHigherRing_GivesProtectViolation([ValueSource(nameof(Types))] CPUType type, [Values] MmuMode mode)
        {
            Machine m = new Machine(type, mode, Layout.Normal, 2);
            m.SetEntry(1, 2, Full | (3 << 9), 5);
            m.Run(LdaX);
            AssertInterrupt(m, ProtectViolation, (1 << 6) | 2, m.Instruction + 1);
        }

        // The second word of a double word is on the next page.
        [Test]
        public void SecondWord_PageNotInMemory_GivesPageFaultForThatPage([ValueSource(nameof(Types))] CPUType type)
        {
            Machine m = new Machine(type, MmuMode.Legacy, Layout.Normal, 2);
            m.SetEntry(1, 2, Full, 5);
            m.SetEntry(1, 3, 0, 6);
            ReplaceConstant(m, DataPage, DataPage + 0x3FF); // X points at the last word of page 2
            m.Run(LddX);
            AssertInterrupt(m, PageFault, 0x4000 | (1 << 6) | 3, m.Instruction + 1);
        }

        private static void ReplaceConstant(Machine m, ushort from, int to)
        {
            for (int i = Pool; i < Pool + 16; i++)
            {
                if (m[i] != from) continue;
                m.Put(i, (ushort)to);
                return;
            }
            Assert.Fail("the constant is in the program");
        }

        // The micro code sets the bits and runs the instruction again; the program sees nothing of it.
        [Test]
        public void Read_SetsPageUsed([ValueSource(nameof(Types))] CPUType type, [Values] MmuMode mode, [Values] Layout layout)
        {
            Machine m = new Machine(type, mode, layout, 2);
            m.SetEntry(1, 2, Rpm, 5);
            m.Put(DataMemory, Data);
            Assert.That(m.Run(LdaX).Trapped, Is.False);
            Assert.That(m[Marker], Is.EqualTo(Data));
            Assert.That(Utils.Int2Oct(m.Entry(1, 2)), Is.EqualTo(Utils.Int2Oct(Rpm | Pgu)));
        }

        [Test]
        public void Write_SetsWrittenInPageAndPageUsed([ValueSource(nameof(Types))] CPUType type, [Values] MmuMode mode, [Values] Layout layout)
        {
            Machine m = new Machine(type, mode, layout, 2);
            m.SetEntry(1, 2, Wpm, 5);
            Assert.That(m.Run(StaX).Trapped, Is.False);
            Assert.That(m[DataMemory], Is.EqualTo(DataPage), "A is written");
            // The ND-120 sets the read permit as well: "SET READ PERMIT ALSO" (ND-120-DELILAH-L.LISTING.TXT, CS 000070).
            ushort expected = type == CPUType.ND120 ? (ushort)(Wpm | Rpm | Wip | Pgu) : (ushort)(Wpm | Wip | Pgu);
            Assert.That(Utils.Int2Oct(m.Entry(1, 2)), Is.EqualTo(Utils.Int2Oct(expected)));
        }

        // MIN reads, adds one and writes to the same address: two traps, and still it counts once.
        [Test]
        public void ReadThenWrite_CountsOnce([ValueSource(nameof(Types))] CPUType type, [Values] MmuMode mode)
        {
            Machine m = new Machine(type, mode, Layout.Normal, 2);
            m.SetEntry(1, 2, Wpm | Rpm, 5);
            m.Put(DataMemory, Data);
            Assert.That(m.Run(MinX).Trapped, Is.False);
            Assert.That(m[DataMemory], Is.EqualTo(Data + 1));
            Assert.That(Utils.Int2Oct(m.Entry(1, 2)), Is.EqualTo(Utils.Int2Oct(Wpm | Rpm | Wip | Pgu)));
        }

        // An indirect address may come from a page that can only be executed.
        [Test]
        public void IndirectAddress_FromFetchOnlyPage_IsRead([ValueSource(nameof(Types))] CPUType type)
        {
            Machine m = new Machine(type, MmuMode.Legacy, Layout.Normal, 2);
            m.SetEntry(1, 2, Fpm, 5);
            m.SetEntry(1, 3, Rpm, 6);
            m.Put(DataMemory, 0xC07);
            m.Put(6 * 0x400 + 7, Data);
            Assert.That(m.Run(LdaIB).Trapped, Is.False);
            Assert.That(m[Marker], Is.EqualTo(Data));
            Assert.That(m.Entry(1, 2), Is.EqualTo(Fpm | Pgu));
            Assert.That(m.Entry(1, 3), Is.EqualTo(Rpm | Pgu));
        }

        [Test]
        public void Fetch_FromLowerRing_LowersTheRing([ValueSource(nameof(Types))] CPUType type, [Values] MmuMode mode)
        {
            Machine m = new Machine(type, mode, Layout.Normal, 2);
            m.SetEntry(1, 2, Fpm | (1 << 9), 5);
            m.Put(DataMemory, JumpToSelf);
            Assert.That(m.Run(JmpX).Trapped, Is.False);
            Assert.That(m.Cpu.hw.mac.fetch_address, Is.EqualTo(DataPage), "the program runs in the page");
            Assert.That(m.Cpu.hw.cpu_regs.PCR & 3, Is.EqualTo(1), "ring");
            Assert.That(m.Entry(1, 2), Is.EqualTo(Fpm | Pgu | (1 << 9)), "page used is set before the ring is lowered");
        }
    }
}
