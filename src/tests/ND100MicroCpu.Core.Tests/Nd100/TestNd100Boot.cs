//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.Nd100
{
    /// <summary>
    /// The ND-100 from master clear: the self test in the micro code, then the stopped machine that listens to the operator.
    /// </summary>
    public class TestNd100Boot
    {
        [TestCase(CPUType.ND100)]
        [TestCase(CPUType.ND100CX)]
        public void SelfTestPasses(CPUType type)
        {
            Nd100Machine machine = new(type);
            machine.RunTo(machine.Label("SELFT"), 1000);
            machine.RunTo(machine.Label("MACL2"), 200000);
        }

        [TestCase(CPUType.ND100)]
        [TestCase(CPUType.ND100CX)]
        public void ExamineMemory(CPUType type)
        {
            Nd100Machine machine = new(type);
            machine.Boot();
            Assert.That(machine.Cpu.hw.cpu_regs.STOP, Is.True);
            machine.Cpu.memory.WritePhysicalMemory(0x200, 0xA72E); // 1000: 123456
            machine.ClearConsole();
            machine.Type("1000/");
            machine.Run(1000000);
            Assert.That(machine.Console, Does.Contain("1000/123456"), machine.History());
        }
    }
}
