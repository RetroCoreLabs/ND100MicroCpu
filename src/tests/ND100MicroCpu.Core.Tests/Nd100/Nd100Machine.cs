//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ND100MicroCpu.Core.Common;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.Nd100
{
    /// <summary>
    /// An ND-100 for the tests: the CPU, the labels of its micro code, the console text, and the last micro addresses.
    /// </summary>
    internal sealed class Nd100Machine
    {
        const int TickPr20Ms = 10550 * 4;

        readonly Dictionary<string, ushort> _labels = [];
        readonly ushort[] _history = new ushort[64];
        readonly StringBuilder _console = new();
        int _historyNext;

        public CPU Cpu { get; }

        public string Console => _console.ToString().Replace("\0", "");

        public Nd100Machine(CPUType type)
        {
            Logger.SetDestination(Logger.LogDestination.Disabled);
            Utils.DisableLog = true;
            Cpu = new CPU(null, type);
            Cpu.hw.uart.OnTextOutput += c => _console.Append((char)(c & 0x7F));

            string name = type == CPUType.ND100 ? "ND-100-3033S" : "ND-100-3033E-CX";
            string[] lines = File.ReadAllLines(Path.Combine(TestPaths.MicrocodeDir(), name + ".SYMBOLS.TXT"));
            for (int i = 0; i < lines.Length; i++)
            {
                int equals = lines[i].IndexOf('=');
                if (equals == 6) _labels[lines[i][(equals + 1)..].Trim()] = Convert.ToUInt16(lines[i][..equals].Trim(), 8);
            }
        }

        public ushort Label(string name) => _labels[name];

        public void ClearConsole() => _console.Clear();

        public void Tick()
        {
            _history[_historyNext++ & 63] = Cpu.hw.mic.map;
            Cpu.TickCpu();
        }

        /// <summary>
        /// Runs until the given micro address is next, and fails with the way it went when it does not get there.
        /// </summary>
        public void RunTo(ushort address, int maxCycles)
        {
            ushort error = Label("STERR");
            for (int i = 0; i < maxCycles; i++)
            {
                if (Cpu.hw.mic.map == address) return;
                if (Cpu.hw.mic.map == error)
                    Assert.Fail($"Self test error, R2={Utils.Int2Oct(Cpu.hw.alu.ReadRegisterE(RegisterEnum.R2))} after {i} micro instructions. {History()}");
                Tick();
            }
            Assert.Fail($"Micro address {Utils.Int2Oct(address)} not reached in {maxCycles} micro instructions. {History()}");
        }

        public void Run(int cycles)
        {
            for (int i = 0; i < cycles; i++) Tick();
        }

        /// <summary>
        /// Runs through master clear and the self test to the stopped machine with the operator communication active.
        /// </summary>
        public void Boot()
        {
            RunTo(Label("MACL2"), 200000);
            Run(TickPr20Ms * 10);
        }

        public void Type(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                Cpu.hw.AddConsoleChar(text[i]);
                Run(TickPr20Ms * 5);
            }
        }

        public string History()
        {
            StringBuilder text = new("Last micro addresses:");
            for (int i = 0; i < 64; i++) text.Append(' ').Append(Convert.ToString(_history[(_historyNext + i) & 63], 8));
            int programCounter = Cpu.hw.alu.ReadRegisterE(RegisterEnum.P);
            text.Append(" P=").Append(Utils.Int2Oct(programCounter)).Append(" memory from P-3:");
            for (int i = -3; i < 2; i++) text.Append(' ').Append(Utils.Int2Oct(Cpu.memory.ReadPhysicalMemory((uint)(programCounter + i) & 0xFFFF)));
            return text.ToString();
        }
    }
}
