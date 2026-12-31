//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using ND100MicroCpu.Cli;
using NUnit.Framework;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Cli.Tests
{
    /// <summary>
    /// Phase 1 validation: the CLI attaches to the working ND100MicroCpu.Core and the CPU boots ND-120
    /// through self-test (the exact thing the old ND120CPUEMU core could not do), plus basic
    /// command plumbing (step, registers, micro-address).
    /// </summary>
    public class CliEngineTests
    {
        [TestCase(CPUType.ND120)]
        [TestCase(CPUType.ND100)]
        [TestCase(CPUType.ND100CX)]
        [TestCase(CPUType.ND110)]
        public void Boot_ReachesFetch_NoSelfTestError(CPUType cpuType)
        {
            var engine = new CliEngine(cpuType);
            string report = engine.Boot();

            Assert.That(report, Does.StartWith("Boot OK"),
                $"Expected a clean boot to FETCH, got: {report}");
            Assert.That(report, Does.Not.Contain("SELF-TEST FAILED"));
        }

        // SAA 5, AAA 3 with A=2, COPY SA DD with A=1234, and a jump three words ahead.
        [TestCase("170405", "A=0", "A=000005", "P=002001")]
        [TestCase("172403", "A=2", "A=000005", "P=002001")]
        [TestCase("146151", "A=1234", "D=001234", "P=002001")]
        [TestCase("124003", "A=0", "A=000000", "P=002003")]
        public void RunInstruction_OnTheNd100(string opcode, string preset, string expectedRegister, string expectedNext)
        {
            for (int card = 0; card < 2; card++)
            {
                var engine = new CliEngine(card == 0 ? CPUType.ND100 : CPUType.ND100CX);
                engine.Boot();
                for (int run = 0; run < 2; run++)
                {
                    string report = engine.RunInstruction(["runi", opcode, "P=2000", preset], trace: run == 1);
                    Assert.That(report, Does.Contain("next FETCH at " + expectedNext), report);
                    Assert.That(report.Substring(report.IndexOf("regs:", System.StringComparison.Ordinal)), Does.Contain(expectedRegister), report);
                }
            }
        }

        [Test]
        public void PseudoCode_KnowsTheNd100Commands()
        {
            var engine = new CliEngine(CPUType.ND100);
            Assert.That(engine.PseudoAt("16"), Does.Contain("READ(PageTable, IDB)")); // FETCH: COMM,RDRQ
            Assert.That(engine.PseudoAt("21"), Does.Contain("WAIT;").And.Contain("IR = IDB;")); // USDBR: MAPJ and WAIT
        }

        [TestCase(CPUType.ND100)]
        [TestCase(CPUType.ND100CX)]
        [TestCase(CPUType.ND110)]
        public void StepMacro_RunsAnInstructionRightAfterBoot(CPUType cpuType)
        {
            var engine = new CliEngine(cpuType);
            engine.Boot();
            ushort start = engine.Cpu.NextInstructionAddress;
            engine.Cpu.memory.WritePhysicalMemory(start, 0xF105); // 170405: A := 5
            string report = engine.StepMacro();
            Assert.That(engine.Cpu.ReadALURegister(RegisterEnum.A, false), Is.EqualTo(5), report);
            Assert.That(engine.Cpu.NextInstructionAddress, Is.EqualTo(start + 1), report);
        }

        [Test]
        public void StepMicro_AdvancesAndReports()
        {
            var engine = new CliEngine(CPUType.ND120);
            string r = engine.StepMicro();
            Assert.That(r, Does.Contain("micro"));
            Assert.That(r, Does.Contain("->"));
        }

        [Test]
        public void SetMicroAddress_ThenStatusShowsIt()
        {
            var engine = new CliEngine(CPUType.ND120);
            engine.SetMicroAddress("725"); // 000725 octal (TRA IIC routine entry, arbitrary probe)
            Assert.That(engine.CurrentMicroAddressOctal, Is.EqualTo("000725"));
        }

        [Test]
        public void RegDump_AfterBoot_Runs()
        {
            var engine = new CliEngine(CPUType.ND120);
            engine.Boot();
            string dump = engine.RegDump();
            Assert.That(dump, Does.StartWith("regs:"));
            Assert.That(dump, Does.Contain("P="));
            Assert.That(dump, Does.Contain("A="));
        }

        [Test]
        public void ReadRegister_UnknownName_ReportsError()
        {
            var engine = new CliEngine(CPUType.ND120);
            Assert.That(engine.ReadRegister("QQ"), Does.Contain("Unknown register"));
        }

        [Test]
        public void FieldsCurrent_ShowsCommand()
        {
            var engine = new CliEngine(CPUType.ND120);
            engine.Boot();
            string f = engine.FieldsCurrent();
            Assert.That(f, Does.Contain("command="));
        }
    }
}
