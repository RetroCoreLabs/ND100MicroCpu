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
    /// The first stop after a master clear goes through a part of the STOP routine of its own: it starts the machine from
    /// the automatic load switch when the automatic start line is active.
    /// </summary>
    [TestFixture(CPUType.ND100)]
    [TestFixture(CPUType.ND100CX)]
    [TestFixture(CPUType.ND110)]
    [TestFixture(CPUType.ND120)]
    public class TestFirstWait
    {
        private const ushort Wait = 0xD200;       // 151000 octal: WAIT
        private const ushort JumpToSelf = 0xA800; // 124000 octal

        private readonly CPUType _type;

        public TestFirstWait(CPUType type)
        {
            _type = type;
        }

        [Test]
        public void Wait_StopsAProgram_AlsoTheFirstTimeAfterMasterClear()
        {
            Logger.SetDestination(Logger.LogDestination.Disabled);
            Utils.DisableLog = true;
            CPU cpu = new CPU(null, _type);
            for (int i = 0; i < 700_000; i++) cpu.TickCpu();
            Assert.That(cpu.hw.cpu_regs.STOP, Is.True, "stopped after the master clear");

            cpu.memory.WritePhysicalMemory(0x200, Wait);
            cpu.memory.WritePhysicalMemory(0x201, JumpToSelf);
            string keys = "1000!";
            for (int i = 0; i < keys.Length; i++)
            {
                cpu.hw.AddConsoleChar(keys[i]);
                for (int j = 0; j < 150_000; j++) cpu.TickCpu();
            }

            Assert.That(cpu.hw.cpu_regs.STOP, Is.True, "stopped by WAIT");

            // The jump to itself: one step leaves P where it is.
            cpu.StepMacroCode();
            Assert.That(cpu.NextInstructionAddress, Is.EqualTo(0x201), "the instruction after WAIT is the next one");
            Assert.That(cpu.hw.cpu_regs.STOP, Is.False);
        }
    }
}
