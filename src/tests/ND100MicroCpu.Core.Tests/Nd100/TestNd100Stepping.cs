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
    /// The calls a debugger uses to walk through the micro code of the ND-100.
    /// </summary>
    [Parallelizable(ParallelScope.Children)]
    public class TestNd100Stepping
    {
        const ushort Start = 0x200;
        const ushort Saa5 = 0xF105; // 170405

        [Test]
        public void MicroStepsGoThroughTheInstruction([Values(CPUType.ND100, CPUType.ND100CX)] CPUType type)
        {
            Nd100Machine machine = new(type);
            machine.Boot();
            CPU cpu = machine.Cpu;
            cpu.memory.WritePhysicalMemory(Start, Saa5);
            cpu.FetchInstructionAt(Start);
            Assert.That(cpu.NextInstructionAddress, Is.EqualTo(Start));
            Assert.That(cpu.hw.mic.map, Is.EqualTo(machine.Label("SAA")));

            int steps = 0;
            do
            {
                cpu.StepMicroCode();
            } while (!cpu.AtInstructionStart && ++steps < 100);
            Assert.That(cpu.NextInstructionAddress, Is.EqualTo(Start + 1), machine.History());
            Assert.That(cpu.hw.alu.ReadRegisterE(RegisterEnum.A), Is.EqualTo(5));
        }

        [Test]
        public void LoadedOpcodeEntersThroughTheMappingProm([Values(CPUType.ND100, CPUType.ND100CX)] CPUType type)
        {
            Nd100Machine machine = new(type);
            machine.Boot();
            Assert.That(machine.Cpu.Fetch(Saa5), Is.True);
            Assert.That(machine.Cpu.hw.mic.map, Is.EqualTo(machine.Label("SAA")));
        }

        [Test]
        public void LoadedMicroWordIsDecodedAsAnNd100Word([Values(CPUType.ND100, CPUType.ND100CX)] CPUType type)
        {
            CPU cpu = new Nd100Machine(type).Cpu;
            cpu.hw.mic.LatchMap(0x11); // 000021, USDBR: waits for the bus and takes the instruction from it
            Assert.That(cpu.LoadMicroCode(), Is.True);
            Assert.That(cpu.microCode.IsNd100Word && cpu.microCode.Wait && cpu.microCode.MapJump, Is.True);
        }
    }
}
