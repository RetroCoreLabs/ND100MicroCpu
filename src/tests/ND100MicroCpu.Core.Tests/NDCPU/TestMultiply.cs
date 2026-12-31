//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;
using System.Numerics;
using ND100MicroCpu.Core.Common;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.NDCPU
{
    /// <summary>
    /// The multiply instructions of the ND-110 and the ND-120 over many operands. The expected value is
    /// worked out with whole numbers, so it does not come from the emulator or from another one.
    /// </summary>
    [Parallelizable(ParallelScope.Children)]
    public class TestMultiply
    {
        const ushort Start = 0x40;    // 100 octal
        const ushort Rmpy = 0xC2AF;   // 141257: RMPY SA DX
        const ushort Fmu = 0x9001;    // 110001: FMU *1
        const int Rounds = 5000;

        static readonly ushort[] Edges = { 0, 1, 2, 0x7F, 0x1FFF, 0x5555, 0x7FFE, 0x7FFF, 0x8001, 0xAAAA, 0xFFFE, 0xFFFF };

        /// <summary>RMPY: 16 by 16 bits with sign, 32 bit product in A and D.</summary>
        [TestCase(CPUType.ND110)]
        [TestCase(CPUType.ND120)]
        public void RegisterMultiply(CPUType type)
        {
            CPU cpu = new(null, type);
            cpu.memory.WritePhysicalMemory(Start, Rmpy);
            Random random = new(100);
            for (int i = 0; i < Edges.Length * Edges.Length + Rounds; i++)
            {
                bool edge = i < Edges.Length * Edges.Length;
                ushort a = edge ? Edges[i / Edges.Length] : (ushort)random.Next(0x10000);
                ushort x = edge ? Edges[i % Edges.Length] : (ushort)random.Next(0x10000);
                cpu.WriteALURegister(RegisterEnum.A, a);
                cpu.WriteALURegister(RegisterEnum.X, x);
                cpu.WriteALURegister(RegisterEnum.D, 0);
                cpu.UnitTest_FetchAndExecute(Start);
                uint result = (uint)cpu.ReadALURegister(RegisterEnum.A) << 16 | cpu.ReadALURegister(RegisterEnum.D);
                uint expected = (uint)((short)a * (short)x);
                if (result != expected) Assert.Fail($"{type}: {(short)a} * {(short)x} = {(int)result}, expected {(int)expected}");
            }
        }

        /// <summary>FMU in the 32 bit format, with whole numbers whose product fits the 23 bit mantissa.</summary>
        [TestCase(CPUType.ND110)]
        [TestCase(CPUType.ND120)]
        public void FloatingMultiplyExact(CPUType type)
        {
            CPU cpu = new(null, type);
            Random random = new(110);
            for (int i = 0; i < Rounds; i++)
            {
                int left = i == 0 ? 2047 : random.Next(1, 2048);
                int right = i == 0 ? 2047 : random.Next(1, 4096);
                uint result = Multiply(cpu, ToFloat(left), ToFloat(right));
                uint expected = ToFloat(left * right);
                if (result != expected) Assert.Fail($"{type}: {left} * {right} = {result:X8}, expected {expected:X8}");
            }
        }

        static uint Multiply(CPU cpu, uint left, uint right)
        {
            cpu.memory.WritePhysicalMemory(Start, Fmu);
            cpu.memory.WritePhysicalMemory(Start + 1, (ushort)(right >> 16));
            cpu.memory.WritePhysicalMemory(Start + 2, (ushort)right);
            cpu.WriteALURegister(RegisterEnum.T, 0);
            cpu.WriteALURegister(RegisterEnum.A, (ushort)(left >> 16));
            cpu.WriteALURegister(RegisterEnum.D, (ushort)left);
            cpu.UnitTest_FetchAndExecute(Start);
            return (uint)cpu.ReadALURegister(RegisterEnum.A) << 16 | cpu.ReadALURegister(RegisterEnum.D);
        }

        /// <summary>
        /// Sign (bit 31), exponent with bias 400 octal (bits 22-30), and a mantissa in [0.5, 1) whose
        /// always-set top bit is not stored (bits 0-21).
        /// </summary>
        static uint ToFloat(int value)
        {
            int bits = 32 - BitOperations.LeadingZeroCount((uint)value);
            uint mantissa = (uint)value << (23 - bits);
            return (uint)(256 + bits) << 22 | mantissa & 0x3FFFFF;
        }
    }
}
