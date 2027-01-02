//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using ND100MicroCpu.Core.Common;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.NDBusTests
{
    /// <summary>
    /// The error check of the memory, as a program sees it through TRR ECCR, TRA IIC, TRA PES and TRA PEA. The expected
    /// codes are those of ND-06.015.02 section 5.8.1, and for the ND-120 those of drawing 3202D sheets 46 and 47.
    /// </summary>
    [TestFixture(CPUType.ND100)]
    [TestFixture(CPUType.ND100CX)]
    [TestFixture(CPUType.ND110)]
    [TestFixture(CPUType.ND120)]
    public class TestMemoryErrors
    {
        private const ushort TraIic = 0xD005;   // 150005 octal
        private const ushort TraPes = 0xD00B;   // 150013
        private const ushort TraPea = 0xD00D;   // 150015
        private const ushort TrrIie = 0xD045;   // 150105
        private const ushort TrrEccr = 0xD04D;  // 150115
        private const ushort Exam = 0xD10E;     // 150416
        private const ushort Depo = 0xD10F;     // 150417

        private const ushort AllInternal = 0x07FE;
        private const int CodeParity = 8;       // 10 octal
        private const ushort Test0 = 1, Test15 = 2, Any = 4, Disable = 8, Test6 = 16;
        private const uint Address = 0x12345;
        private const ushort Fetch = 0x8000;    // examine counts as a fetch

        private readonly CPUType _type;
        private CPU _cpu = null!;
        private ushort _program;

        public TestMemoryErrors(CPUType type)
        {
            _type = type;
        }

        private bool OnCpuBoard => _type == CPUType.ND120;

        [SetUp]
        public void SetUp()
        {
            Logger.SetDestination(Logger.LogDestination.Disabled);
            Utils.DisableLog = true;
            _cpu = new CPU(null, _type);
            for (int i = 0; i < 700_000; i++) _cpu.TickCpu();
            _program = 0x100;
            Run(TrrIie, AllInternal);
            Run(TraIic, 0);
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

        // Correction is off while the word is written, as the manual says.
        private void WriteWithError(int test, ushort value)
        {
            Run(TrrEccr, (ushort)(test | Disable));
            Run(Depo, (ushort)(Address >> 16), unchecked((ushort)Address), value);
        }

        private int ReadWith(ushort control)
        {
            Run(TrrEccr, control);
            Run(Exam, (ushort)(Address >> 16), unchecked((ushort)Address));
            return _cpu.ReadALURegister(RegisterEnum.T) & 0xFFFF;
        }

        private void AssertNoError() => Assert.That(Run(TraIic, 0), Is.Zero, "no internal interrupt");

        private void AssertParityError(int code)
        {
            Assert.That(Run(TraIic, 0), Is.EqualTo(CodeParity), "internal interrupt code");
            Assert.That(Utils.Int2Oct((ushort)Run(TraPes, 0)), Is.EqualTo(Utils.Int2Oct((ushort)(Fetch | (code << 8) | (int)(Address >> 16)))), "PES");
            Assert.That(Run(TraPea, 0), Is.EqualTo((int)(Address & 0xFFFF)), "PEA");
        }

        [Test]
        public void TheRegister_Answers()
        {
            Run(TrrEccr, Any);
            AssertNoError();
        }

        // The table of section 5.8.1. A wrong code for one bit makes the card turn that bit over, also for the three
        // errors together, which it takes for an error in bit 9.
        [TestCase(Test0, 0x03, 0x0001)]
        [TestCase(Test6, 0x0D, 0x0040)]
        [TestCase(Test6 | Test0, 0x2E, 0)]
        [TestCase(Test15, 0x1C, 0x8000)]
        [TestCase(Test15 | Test0, 0x3F, 0)]
        [TestCase(Test15 | Test6, 0x31, 0)]
        [TestCase(Test15 | Test6 | Test0, 0x12, 0x0200)]
        public void TestBits_GiveTheCodesOfTheManual(int test, int code, int word)
        {
            WriteWithError(test, 0);
            int read = ReadWith(Any);
            AssertParityError(OnCpuBoard ? 0x3F : code);
            Assert.That(read, Is.EqualTo(OnCpuBoard ? 0 : word));
            Assert.That(_cpu.memory.Raw[Address], Is.Zero, "the word in memory is not touched");
        }

        [Test]
        public void OneWrongBit_GivesNoInterrupt_WithoutTheAnyBit()
        {
            WriteWithError(Test0, 0);
            ReadWith(0);
            if (OnCpuBoard) AssertParityError(0x3F); // a wrong parity bit can not be corrected
            else AssertNoError();
        }

        [Test]
        public void TwoWrongBits_GiveAnInterrupt_WithoutTheAnyBit()
        {
            WriteWithError(Test0 | Test6, 0);
            ReadWith(0);
            AssertParityError(OnCpuBoard ? 0x3F : 0x2E);
        }

        [Test]
        public void Disable_StopsInterruptAndCorrection()
        {
            WriteWithError(Test0 | Test6, 0);
            Assert.That(ReadWith(Disable | Any), Is.Zero);
            AssertNoError();
        }

        // "a data bit which is already '1' will not have an erroneous code generated"
        [Test]
        public void BitsThatAreOne_StayRight()
        {
            WriteWithError(Test0 | Test6 | Test15, 0x8041);
            ReadWith(Any);
            if (OnCpuBoard) AssertParityError(0x3F); // the parity bits are inverted, whatever the word is
            else AssertNoError();
        }

        [Test]
        public void WritingAgain_RemovesTheError()
        {
            WriteWithError(Test0 | Test6, 0);
            Run(TrrEccr, Any);
            Run(Depo, (ushort)(Address >> 16), unchecked((ushort)Address), 0x1234);
            Assert.That(ReadWith(Any), Is.EqualTo(0x1234));
            AssertNoError();
        }

        [Test]
        public void DeviceThatReadsTheWord_ShowsAsDma()
        {
            WriteWithError(Test0 | Test6, 0);
            Run(TrrEccr, 0);
            _cpu.iobus.Dma.ReadMemory16(Address << 1);
            Assert.That(Run(TraIic, 0), Is.EqualTo(CodeParity));
            Assert.That(Run(TraPes, 0), Is.EqualTo(0x4000 | ((OnCpuBoard ? 0x3F : 0x2E) << 8) | (int)(Address >> 16)));
            Assert.That(Run(TraPea, 0), Is.EqualTo((int)(Address & 0xFFFF)));
        }
    }
}
