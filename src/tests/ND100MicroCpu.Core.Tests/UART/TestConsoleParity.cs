//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System.Text;
using ND100MicroCpu.Core.Common;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.UART
{
    /// <summary>
    /// The word length and the parity bit of the console line, seen by small ND-100 programs. After a master clear the
    /// line has seven data bits and even parity (the micro code writes 30120 octal; ND-06.018.01, "SIOC Details").
    /// Programs often put the parity bit in bit 7 themselves; the terminal must get the character without it.
    /// </summary>
    public class TestConsoleParity
    {
        private const ushort Start = 0x400;         // 2000 octal
        private const ushort LoadA = 0x4800;        // 044000 octal: LDA * + displacement
        private const ushort StoreA = 0x0800;       // 004000 octal: STA * + displacement
        private const ushort ReadData = 0xE8C0;     // 164300 octal: IOX 300
        private const ushort ReadStatus = 0xE8C2;   // 164302 octal: IOX 302
        private const ushort WriteControl = 0xE8C3; // 164303 octal: IOX 303
        private const ushort WriteData = 0xE8C5;    // 164305 octal: IOX 305
        private const ushort SkipIfReady = 0xFA9D;  // 175235 octal: BSKP ONE 30 DA
        private const ushort JumpBackTwo = 0xA8FE;  // 124376 octal: JMP * - 2
        private const ushort JumpToSelf = 0xA800;   // 124000 octal: JMP * + 0

        private readonly StringBuilder _console = new StringBuilder();

        private CPU Run(CPUType type, params ushort[] program)
        {
            Logger.SetDestination(Logger.LogDestination.Disabled);
            Utils.DisableLog = true;
            _console.Clear();
            CPU cpu = new CPU(null, type);
            if (type == CPUType.ND120) cpu.hw.uart2661!.OnTextOutput += c => _console.Append(c);
            else cpu.hw.uart!.OnTextOutput += c => _console.Append(c);

            for (int i = 0; i < 8_000_000 && _console.ToString().IndexOf('#') < 0; i++) cpu.TickCpu();
            Assert.That(_console.ToString(), Does.Contain("#"), "the operator console came up");

            for (int i = 0; i < program.Length; i++) cpu.memory.WritePhysicalMemory(Start + i, program[i]);
            Type(cpu, "2000!");
            Assert.That(cpu.hw.cpu_regs.STOP, Is.False, "the program runs; the console says: " + _console);
            return cpu;
        }

        private static void Type(CPU cpu, string keys)
        {
            for (int i = 0; i < keys.Length; i++)
            {
                cpu.hw.AddConsoleChar(keys[i]);
                for (int j = 0; j < 150_000; j++) cpu.TickCpu();
            }
        }

        [Test]
        public void Character_SentWithParityBit_ArrivesWithoutIt(
            [Values(CPUType.ND100, CPUType.ND100CX, CPUType.ND110, CPUType.ND120)] CPUType type,
            [Values('I', 'G')] char character)
        {
            ushort withParity = (ushort)(byte.PopCount((byte)character) % 2 == 0 ? character : character | 0x80);
            Run(type, LoadA | 3, WriteData, JumpToSelf, withParity);
            Assert.That(_console[^1], Is.EqualTo(character), "the console says: " + _console);
        }

        // The table for IOX 303 in ND-06.026.1 EN: bits 11 and 12 as 1,1 = 5 bits, 0,1 = 6, 1,0 = 7, 0,0 = 8. The
        // ND-120 has another console chip, which this control word does not set.
        [Test]
        [TestCase((ushort)0x1800, (ushort)0xFF, 0x1F)]
        [TestCase((ushort)0x1000, (ushort)0xFF, 0x3F)]
        [TestCase((ushort)0x0800, (ushort)0xFF, 0x7F)]
        [TestCase((ushort)0x0000, (ushort)0xFF, 0xFF)]
        public void ReadControl_SetsTheWordLength(ushort control, ushort sent, int arrives)
        {
            Run(CPUType.ND110, LoadA | 5, WriteControl, LoadA | 4, WriteData, JumpToSelf, control, sent);
            Assert.That((int)_console[^1], Is.EqualTo(arrives));
        }

        // Status bit 6 is the parity error (IOX 302).
        [Test]
        public void Key_ArrivesAsTyped_WithoutParityError(
            [Values(CPUType.ND100, CPUType.ND100CX, CPUType.ND110, CPUType.ND120)] CPUType type,
            [Values('I', 'G')] char key)
        {
            CPU cpu = Run(type, ReadStatus, SkipIfReady, JumpBackTwo, StoreA | 4, ReadData, StoreA | 3, JumpToSelf);
            Type(cpu, key.ToString());
            ushort status = cpu.memory.ReadPhysicalMemory(Start + 7);
            Assert.That(cpu.memory.ReadPhysicalMemory(Start + 8), Is.EqualTo((ushort)key), "status " + Utils.Int2Oct(status));
            Assert.That(status & (1 << 6), Is.Zero, "status " + Utils.Int2Oct(status));
        }
    }
}
