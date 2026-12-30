//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System.Text;
using ND100MicroCpu.Core;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.Vectors
{
    /// <summary>
    /// Runs one <see cref="VectorCase"/> on a fresh CPU of the given type and fills in what the micro
    /// code did: registers after, the ordered memory trace, every seeded or touched word after, and
    /// the control store addresses executed. Paging is off on a fresh CPU, so the alternative page
    /// table is the identity and every address in a case is a physical word address.
    /// </summary>
    internal static class VectorRunner
    {
        /// <summary>Where the WGLOB that loads the globals is placed; never inside a case's own data.</summary>
        const ushort GlobalsSetupAddress = 0x17F;   // 0577 octal, just below the 0600 the cases use
        const ushort WglobOpcode = 0xC140;          // 140500 octal

        public static void Run(CPUType cpuType, VectorCase c)
        {
            CPU cpu = new CPU(null, cpuType);
            Memory mem = cpu.memory;

            // A fresh CPU's RAM is not blank (the embedded test program sits in it). Every consumer
            // replays the vectors from zeroed memory, so zero it here too: an unseeded word a routine
            // reads - the chain terminator at word 0, say - must read as 0 on both sides.
            mem.ClearRAM(0, 0);

            // The globals live in the register file and only WGLOB writes them: T -> STBNK,
            // A -> STSRT, D -> CMBUK. Run it as a setup instruction, then load the case's registers.
            mem.WritePhysicalMemory((uint)GlobalsSetupAddress, WglobOpcode);
            cpu.WriteALURegister(RegisterEnum.T, c.Stbnk);
            cpu.WriteALURegister(RegisterEnum.A, c.Stsrt);
            cpu.WriteALURegister(RegisterEnum.D, c.Cmbuk);
            int rc = cpu.UnitTest_FetchAndExecute(GlobalsSetupAddress);
            if (rc < 0) throw new InvalidOperationException($"{c.Name}: WGLOB setup did not finish");

            for (int i = 0; i < c.Seeds.Count; i++)
                mem.WritePhysicalMemory(c.Seeds[i].Address, c.Seeds[i].Value);
            for (int i = 0; i < c.Words.Length; i++)
                mem.WritePhysicalMemory((uint)(c.Before.P + i), c.Words[i]);

            cpu.WriteALURegister(RegisterEnum.D, c.Before.D);
            cpu.WriteALURegister(RegisterEnum.B, c.Before.B);
            cpu.WriteALURegister(RegisterEnum.L, c.Before.L);
            cpu.WriteALURegister(RegisterEnum.A, c.Before.A);
            cpu.WriteALURegister(RegisterEnum.T, c.Before.T);
            cpu.WriteALURegister(RegisterEnum.X, c.Before.X);
            cpu.hw.alu.LoadSTS(c.Before.STS);

            bool[] hits = new bool[64 * 1024];
            cpu.MicroCoverage = hits;
            mem.ClearMemoryTrace();
            mem.TraceMemoryEnabled = true;
            int newP = cpu.UnitTest_FetchAndExecute(c.Before.P);
            mem.TraceMemoryEnabled = false;
            cpu.MicroCoverage = null;
            if (newP < 0) throw new InvalidOperationException($"{c.Name}: the instruction did not reach FETCH within the micro step budget");

            c.After.D = cpu.ReadALURegister(RegisterEnum.D, false);
            c.After.P = cpu.ReadALURegister(RegisterEnum.P, false);
            c.After.B = cpu.ReadALURegister(RegisterEnum.B, false);
            c.After.L = cpu.ReadALURegister(RegisterEnum.L, false);
            c.After.A = cpu.ReadALURegister(RegisterEnum.A, false);
            c.After.T = cpu.ReadALURegister(RegisterEnum.T, false);
            c.After.X = cpu.ReadALURegister(RegisterEnum.X, false);
            c.After.STS = cpu.hw.alu.STS;

            c.Trace.Clear();
            List<MemoryTraceEntry> recorded = mem.MemoryTrace;
            for (int i = 0; i < recorded.Count; i++)
                c.Trace.Add(new TraceWord { IsWrite = recorded[i].IsWrite, Address = recorded[i].Address, Value = recorded[i].Value });

            c.MemAfter.Clear();
            List<uint> touched = c.TouchedAddresses();
            for (int i = 0; i < touched.Count; i++)
                c.MemAfter.Add(new MemWord(touched[i], mem.ReadPhysicalMemory(touched[i])));

            c.MicroHits.Clear();
            for (int a = 0; a < hits.Length; a++)
                if (hits[a]) c.MicroHits.Add((ushort)a);
        }

        /// <summary>
        /// Compares what two runs produced (registers, trace, memory after). Micro addresses are left
        /// out: they differ between RASK and DELILAH-L although the behaviour is the same.
        /// </summary>
        public static bool SameResult(VectorCase expected, VectorCase actual, out string diff)
        {
            StringBuilder sb = new StringBuilder();
            if (!RegSet.Same(expected.After, actual.After))
                sb.Append("  registers after differ: ").Append(RegsText(expected.After)).Append(" vs ").Append(RegsText(actual.After)).Append('\n');
            if (expected.Trace.Count != actual.Trace.Count)
                sb.Append($"  trace length {expected.Trace.Count} vs {actual.Trace.Count}\n");
            int n = Math.Min(expected.Trace.Count, actual.Trace.Count);
            for (int i = 0; i < n; i++)
            {
                TraceWord e = expected.Trace[i], a = actual.Trace[i];
                if (e.IsWrite != a.IsWrite || e.Address != a.Address || e.Value != a.Value)
                    sb.Append($"  trace[{i}] {(e.IsWrite ? 'W' : 'R')} {e.Address:X5}={e.Value:X4} vs {(a.IsWrite ? 'W' : 'R')} {a.Address:X5}={a.Value:X4}\n");
            }
            if (expected.MemAfter.Count != actual.MemAfter.Count)
                sb.Append($"  memafter length {expected.MemAfter.Count} vs {actual.MemAfter.Count}\n");
            n = Math.Min(expected.MemAfter.Count, actual.MemAfter.Count);
            for (int i = 0; i < n; i++)
            {
                MemWord e = expected.MemAfter[i], a = actual.MemAfter[i];
                if (e.Address != a.Address || e.Value != a.Value)
                    sb.Append($"  memafter[{i}] {e.Address:X5}={e.Value:X4} vs {a.Address:X5}={a.Value:X4}\n");
            }
            diff = sb.ToString();
            return diff.Length == 0;
        }

        static string RegsText(RegSet r)
        {
            return $"D={r.D:X4} P={r.P:X4} B={r.B:X4} L={r.L:X4} A={r.A:X4} T={r.T:X4} X={r.X:X4} STS={r.STS:X4}";
        }
    }
}
