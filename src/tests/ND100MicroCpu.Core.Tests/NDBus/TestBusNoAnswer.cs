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
    /// What a machine program sees when nobody answers on the bus, and what IDENT brings from a device. Every value
    /// goes through the micro code: EXAM and DEPO, TRA PES, TRA PEA, TRA IIC and IDENT.
    /// Sources: ND-06.015.02 sections 2.9.2.4 (internal interrupts), 5.8.2 (PEA and PES) and 6.7.4 (IDENT), and
    /// ND-06.026.1 "DMA output cycle".
    /// </summary>
    [TestFixture(CPUType.ND100)]
    [TestFixture(CPUType.ND100CX)]
    [TestFixture(CPUType.ND110)]
    [TestFixture(CPUType.ND120)]
    public class TestBusNoAnswer
    {
        private const ushort TraIic = 0xD005;   // 150005 octal
        private const ushort TraPes = 0xD00B;   // 150013
        private const ushort TraPea = 0xD00D;   // 150015
        private const ushort TrrIie = 0xD045;   // 150105
        private const ushort Exam = 0xD10E;     // 150416
        private const ushort Depo = 0xD10F;     // 150417
        private const ushort IdentPl10 = 0xC784; // 143604
        private const ushort IdentPl11 = 0xC789; // 143611
        private const ushort IdentPl12 = 0xC792; // 143622
        private const ushort IdentPl13 = 0xC7A3; // 143643

        private const ushort AllInternal = 0x07FE;   // IIE: every internal interrupt
        private const int CodeIoxError = 7;
        private const int CodeMemoryOutOfRange = 9;  // 11 octal
        private const uint NoMemory = Memory.MemorySize + 0x12345;

        private readonly CPUType _type;
        private CPU _cpu = null!;
        private ushort _program;

        public TestBusNoAnswer(CPUType type)
        {
            _type = type;
        }

        // Answers IDENT on one level with a fixed code.
        private sealed class InterruptingCard : INDBusDevice
        {
            private readonly int _level;
            private bool _waiting = true;

            public InterruptingCard(int level)
            {
                _level = level;
            }

            public const int Code = 0x2A;
            public const int Address = 0x380; // 1600 octal
            public int InterruptBits => 0;
            public ushort Written { get; private set; }
            public bool Claims(int ioxAddress) => ioxAddress >> 1 == Address >> 1;
            public ushort Read(int ioxAddress) => 0;
            public void Write(int ioxAddress, ushort data) => Written = data;
            public void Clock() { }

            public int Ident(int level)
            {
                if (level != _level || !_waiting) return -1;
                _waiting = false;
                return Code;
            }
        }

        [SetUp]
        public void SetUp()
        {
            Logger.SetDestination(Logger.LogDestination.Disabled);
            Utils.DisableLog = true;
            _cpu = new CPU(null, _type);
            // The micro code sets the interrupt chips up in master clear, before the operator console starts.
            for (int i = 0; i < 700_000; i++) _cpu.TickCpu();
            _program = 0x100;
            Run(TrrIie, AllInternal);
            Run(TraIic, 0); // whatever the start left behind
        }

        private int Run(ushort instruction, ushort a, ushort d = 0, ushort t = 0)
        {
            _cpu.memory.WritePhysicalMemory(_program, instruction);
            _cpu.WriteALURegister(RegisterEnum.A, a);
            _cpu.WriteALURegister(RegisterEnum.D, d);
            _cpu.WriteALURegister(RegisterEnum.T, t);
            _cpu.UnitTest_FetchAndExecute(_program++);
            return _cpu.ReadALURegister(RegisterEnum.A) & 0xFFFF;
        }

        [Test]
        public void MemoryThatIsNotThere_GivesMemoryOutOfRange([Values(Exam, Depo)] ushort instruction)
        {
            Run(instruction, (ushort)(NoMemory >> 16), unchecked((ushort)NoMemory));

            Assert.That(Run(TraIic, 0), Is.EqualTo(CodeMemoryOutOfRange));
            Assert.That(Run(TraPes, 0), Is.EqualTo(0x8000 | (int)(NoMemory >> 16)), "examine and deposit count as a fetch");
            Assert.That(Run(TraPea, 0), Is.EqualTo((int)(NoMemory & 0xFFFF)));
        }

        [Test]
        public void FirstWordPastTheEnd_GivesMemoryOutOfRange_TheLastWordDoesNot()
        {
            const uint Last = Memory.MemorySize - 1;
            Run(Depo, (ushort)(Last >> 16), unchecked((ushort)Last), 0x1234);
            Assert.That(Run(TraIic, 0), Is.EqualTo(0));
            Assert.That(_cpu.memory.ReadPhysicalMemory(Last), Is.EqualTo(0x1234));

            Run(Depo, (ushort)(Memory.MemorySize >> 16), unchecked((ushort)Memory.MemorySize), 0x1234);
            Assert.That(Run(TraIic, 0), Is.EqualTo(CodeMemoryOutOfRange));
        }

        [Test]
        public void ErrorRegisters_KeepTheFirstAddress_UntilPeaIsRead()
        {
            Run(Exam, (ushort)(NoMemory >> 16), 1);
            Run(Exam, (ushort)(NoMemory >> 16), 2);
            Assert.That(Run(TraPea, 0), Is.EqualTo(1), "locked by the first error");

            Run(Exam, (ushort)(NoMemory >> 16), 3);
            Assert.That(Run(TraPea, 0), Is.EqualTo(3), "free again after TRA PEA");
        }

        [Test]
        public void CardThatAsksForMemoryThatIsNotThere_ShowsAsDma()
        {
            _cpu.iobus.Dma.WriteMemory16(NoMemory << 1, 1);

            Assert.That(Run(TraIic, 0), Is.EqualTo(CodeMemoryOutOfRange));
            Assert.That(Run(TraPes, 0), Is.EqualTo(0x4000 | (int)(NoMemory >> 16)));
            Assert.That(Run(TraPea, 0), Is.EqualTo((int)(NoMemory & 0xFFFF)));
        }

        [Test]
        public void CardWritesMemory_BehindThePageTableWindow()
        {
            const uint Address = 0xFF10; // 177420 octal, where the CPU sees the page tables
            _cpu.iobus.Dma.WriteMemory16(Address << 1, 0x5A5A);
            Assert.That(_cpu.memory.Raw[Address], Is.EqualTo(0x5A5A));
            Assert.That(_cpu.iobus.Dma.ReadMemory16(Address << 1), Is.EqualTo(0x5A5A));
        }

        /// <summary>
        /// The micro code loads A from the bus data register after a write too. The register holds the word that
        /// was on the bus, which is A, and not what an earlier read left in it.
        /// </summary>
        [Test]
        public void IoxWrite_LeavesAAsItIs()
        {
            InterruptingCard card = new InterruptingCard(10);
            _cpu.iobus.Attach(card);
            _cpu.memory.WritePhysicalMemory(_program + 0x10u, 0x5555);

            Run(0x4810, 0); // LDA 20: another word goes through the register
            Assert.That(Run(0xE800 | InterruptingCard.Address | 1, 0x1234), Is.EqualTo(0x1234));
            Assert.That(card.Written, Is.EqualTo(0x1234));
            Assert.That(Run(0xE800 | InterruptingCard.Address, 0x1234), Is.Zero, "a read brings the word of the card");
        }

        [TestCase(IdentPl10, 10)]
        [TestCase(IdentPl11, 11)]
        [TestCase(IdentPl12, 12)]
        [TestCase(IdentPl13, 13)]
        public void Ident_BringsTheCodeOfTheCard_ThenZeroAndAnIoxError(ushort ident, int level)
        {
            _cpu.iobus.Attach(new InterruptingCard(level));

            Assert.That(Run(ident, ident), Is.EqualTo(InterruptingCard.Code), "the card answers");
            Assert.That(Run(TraIic, 0), Is.EqualTo(0), "no error with an answer");

            Assert.That(Run(ident, ident), Is.EqualTo(0), "nobody answers");
            Assert.That(Run(TraIic, 0), Is.EqualTo(CodeIoxError));
        }
    }
}
