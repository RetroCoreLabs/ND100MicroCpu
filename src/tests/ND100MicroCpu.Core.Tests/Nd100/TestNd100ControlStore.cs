//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System.IO;
using ND100MicroCpu.Core.NDBus;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.Nd100
{
    /// <summary>
    /// The writable control store of the ND-100, and the load of a program over the bus.
    /// </summary>
    [Parallelizable(ParallelScope.Children)]
    public class TestNd100ControlStore
    {
        const ushort Lwcs = 0xC740;                 // 143500
        const ushort JumpToItself = 0xA800;         // 124000
        const ushort CustomerInstruction = 0xC5C5;  // 142705: goes to word 13 octal of the writable control store
        const uint WcsImage = 0x3C00;               // 36000

        [TestCase(CPUType.ND100)]
        public void CustomerInstructionRunsAfterLwcs(CPUType type)
        {
            Nd100Machine machine = new(type);
            machine.Boot();
            Memory memory = machine.Cpu.memory;

            // The customer instruction gets the micro word of SAA: load A with the low byte of the instruction, sign extended.
            ulong word = machine.Cpu.hw.cs.Read(machine.Label("SAA")) ^ 0x0FC0_0000UL;
            for (int part = 0; part < 4; part++)
            {
                memory.WritePhysicalMemory(WcsImage + 11 * 4 + (uint)part, (ushort)(word >> (16 * part)));
            }
            memory.WritePhysicalMemory(0x200, Lwcs);
            memory.WritePhysicalMemory(0x201, CustomerInstruction);
            memory.WritePhysicalMemory(0x202, JumpToItself);
            machine.Type("1000!");
            Assert.That(machine.Cpu.hw.alu.ReadRegisterE(RegisterEnum.A) & 0xFFFF, Is.EqualTo(0xFFC5), machine.History());
            Assert.That(machine.Cpu.hw.alu.ReadRegisterE(RegisterEnum.P), Is.InRange(0x202, 0x204));
        }

        [TestCase(CPUType.ND100)]
        public void CustomerInstructionBeforeLwcsIsRomOutOfRange(CPUType type)
        {
            Nd100Machine machine = new(type);
            machine.Boot();
            Memory memory = machine.Cpu.memory;
            ushort[] program =
            [
                0xF110,               // 1000: SAA 20, the illegal instruction bit
                0xD045,               // 1001: TRR IIE
                0x4807,               // 1002: LDA *+7, level 14
                0xD0C7,               // 1003: MST PIE
                0x4806,               // 1004: LDA *+6, start address of level 14
                0xD772,               // 1005: IRW 160 DP
                0xD102,               // 1006: ION
                CustomerInstruction,  // 1007
                JumpToItself,         // 1010
                0x4000,               // 1011
                0x0240                // 1012: 1100
            ];
            for (int i = 0; i < program.Length; i++) memory.WritePhysicalMemory(0x200 + (uint)i, program[i]);
            memory.WritePhysicalMemory(0x240, 0xD005); // 1100: TRA IIC
            memory.WritePhysicalMemory(0x241, JumpToItself);
            machine.Type("1000!");
            Assert.That(machine.Cpu.hw.alu.PIL, Is.EqualTo(14), machine.History());
            Assert.That(machine.Cpu.hw.alu.ReadRegisterE(RegisterEnum.A), Is.EqualTo(4), "Internal interrupt code 4 is illegal instruction. " + machine.History());
        }

        [Test]
        public void ProgramLoadsFromFloppy([Values(CPUType.ND100, CPUType.ND100CX)] CPUType type, [Values] bool loadButton)
        {
            byte[] image = File.ReadAllBytes(Path.Combine(TestPaths.BpunDir(), "INSTRUCTION-B.BPUN"));
            Nd100Machine machine = new(type);
            machine.Boot();
            // Take away the copy that every new memory starts with, so that only the load can bring the program in.
            for (uint address = 0; address < 0x10000; address++) machine.Cpu.memory.WritePhysicalMemory(address, 0, true);

            if (loadButton)
            {
                machine.Cpu.PanelBinaryLoad(image);
            }
            else
            {
                machine.Cpu.iobus.Attach(new NdBinaryLoadDevice(image));
                machine.Type("1560$");
            }
            for (int i = 0; i < 200 && !machine.Console.Contains('>'); i++) machine.Run(100000);
            Assert.That(machine.Console, Does.Contain("INSTRUCTION  VERIFY").And.Contain(">"), machine.History());
        }
    }
}
