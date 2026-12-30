//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;
using ND100MicroCpu.Core.Common;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.Nd100
{
    /// <summary>
    /// The 48 bit floating point instructions, with operands whose products and quotients are exact.
    /// </summary>
    [Parallelizable(ParallelScope.Children)]
    public class TestNd100Floating
    {
        const ushort Fmu = 0x9000; // 110000
        const ushort Fdv = 0x9800; // 114000

        // A number is sign (bit 47), exponent with bias 40000 octal (bits 32-46) and a mantissa of 32 bits in [0.5, 1).
        [TestCase(Fmu, 0x4001_8000_0000L, 0x4001_8000_0000L, 0x4001_8000_0000L)] // 1 * 1 = 1
        [TestCase(Fmu, 0x4002_C000_0000L, 0x4003_A000_0000L, 0x4004_F000_0000L)] // 3 * 5 = 15
        [TestCase(Fmu, 0x4002_C000_0000L, 0xC002_C000_0000L, 0xC004_9000_0000L)] // 3 * -3 = -9
        [TestCase(Fmu, 0x4010_FFFF_0000L, 0x4010_FFFF_0000L, 0x4020_FFFE_0001L)] // 65535 * 65535
        [TestCase(Fmu, 0x4011_8000_8000L, 0x4002_C000_0000L, 0x4012_C000_C000L)] // 65537 * 3
        [TestCase(Fdv, 0x4004_F000_0000L, 0x4002_C000_0000L, 0x4003_A000_0000L)] // 15 / 3 = 5
        public void ExactResult(int instruction, long left, long right, long expected)
        {
            for (int card = 0; card < 2; card++)
            {
                CPUType type = card == 0 ? CPUType.ND100 : CPUType.ND100CX;
                Nd100Machine machine = new(type);
                machine.Boot();
                Memory memory = machine.Cpu.memory;
                memory.WritePhysicalMemory(0x200, 0x3810);                         // 1000: LDF *+20
                memory.WritePhysicalMemory(0x201, (ushort)(instruction | 0x12));   // 1001: FMU or FDV *+22
                memory.WritePhysicalMemory(0x202, 0x3014);                         // 1002: STF *+24
                memory.WritePhysicalMemory(0x203, 0xA800);                         // 1003: JMP *
                Store(memory, 0x210, left);
                Store(memory, 0x213, right);
                machine.Type("1000!");
                long result = (long)memory.ReadPhysicalMemory(0x216) << 32 | (long)memory.ReadPhysicalMemory(0x217) << 16 | memory.ReadPhysicalMemory(0x218);
                Assert.That(result.ToString("X12"), Is.EqualTo(expected.ToString("X12")), $"{type}: {machine.Console} {machine.History()}");
            }
        }

        static void Store(Memory memory, uint address, long value)
        {
            memory.WritePhysicalMemory(address, (ushort)(value >> 32));
            memory.WritePhysicalMemory(address + 1, (ushort)(value >> 16));
            memory.WritePhysicalMemory(address + 2, (ushort)value);
        }
    }
}
