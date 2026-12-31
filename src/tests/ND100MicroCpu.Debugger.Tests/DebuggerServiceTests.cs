//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System.Threading.Tasks;
using ND100MicroCpu.Core.Common;
using ND100MicroCpu.Debugger.Contracts;
using NUnit.Framework;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Debugger.Tests
{
    /// <summary>
    /// The operations of the debugger server, called the way a client calls them, on all four CPU types.
    /// </summary>
    [Parallelizable(ParallelScope.Children)]
    public class DebuggerServiceTests
    {
        const ushort Start = 0x200;   // 1000 octal
        const ushort Saa5 = 0xF105;   // 170405: A := 5
        const ushort Saa7 = 0xF107;   // 170407: A := 7
        const ushort Aaa3 = 0xF503;   // 172403: A := A + 3
        const ushort Sta = 0x0808;    // 004010: store A eight words ahead

        [OneTimeSetUp]
        public void NoLogFile()
        {
            Logger.SetDestination(Logger.LogDestination.Disabled);
        }

        static DebuggerService Create(CPUType type)
        {
            Machine machine = new(type);
            machine.cpu.DisableInternalRTC();
            machine.Initialize();
            return new DebuggerService(machine);
        }

        static async Task Write(DebuggerService service, int address, params ushort[] words)
        {
            for (int i = 0; i < words.Length; i++)
                await service.WriteMemory(new WriteMemRequest { Address = address + i, Value = words[i], PhysicalMem = true });
        }

        [Test]
        public async Task StepRunsTheProgramAndReportsTheNextAddress(
            [Values(CPUType.ND100, CPUType.ND100CX, CPUType.ND110, CPUType.ND120)] CPUType type, [Values] bool syncFirst)
        {
            DebuggerService service = Create(type);
            if (!syncFirst) await Write(service, Start, Saa5, Aaa3, Sta);
            await service.Sync(new SyncRequest { P = Start, T = 0x1234, X = 0x4321 });
            if (syncFirst) await Write(service, Start, Saa5, Aaa3, Sta);

            StepResponse one = await service.Step(new StepRequest { Steps = 1 });
            Assert.That((one.Steps, one.P, one.A), Is.EqualTo(((ushort)1, (ushort)(Start + 1), (ushort)5)));
            StepResponse two = await service.Step(new StepRequest { Steps = 1 });
            Assert.That((two.P, two.A, two.T, two.X), Is.EqualTo(((ushort)(Start + 2), (ushort)8, (ushort)0x1234, (ushort)0x4321)));
            StepResponse three = await service.Step(new StepRequest { Steps = 1, TraceMemory = true });
            Assert.That(three.P, Is.EqualTo(Start + 3));

            bool stored = false;
            for (int i = 0; i < three.MemAccesses!.Count; i++)
            {
                MemAccess access = three.MemAccesses[i];
                if (access.IsWrite) stored = access.Address == Start + 10 && access.Value == 8;
            }
            Assert.That(stored, Is.True, "The trace holds the write of the store instruction.");
            ReadMemResponse word = await service.ReadMemory(new ReadMemRequest { Address = Start + 10, PhysicalMem = true });
            Assert.That(word.Data, Is.EqualTo(8));
        }

        [Test]
        public async Task TheFirstStepAfterStartRunsAnInstruction(
            [Values(CPUType.ND100, CPUType.ND100CX, CPUType.ND110, CPUType.ND120)] CPUType type)
        {
            Machine machine = new(type);
            machine.cpu.DisableInternalRTC();
            machine.Initialize();
            ushort start = machine.cpu.NextInstructionAddress;
            machine.cpu.memory.WritePhysicalMemory(start, Saa5);

            StepResponse step = await new DebuggerService(machine).Step(new StepRequest { Steps = 1 });
            Assert.That((step.P, step.A), Is.EqualTo(((ushort)(start + 1), (ushort)5)));
        }

        [Test]
        public async Task StepSeesAnInstructionWrittenAfterTheLastStep(
            [Values(CPUType.ND100, CPUType.ND100CX, CPUType.ND110, CPUType.ND120)] CPUType type)
        {
            DebuggerService service = Create(type);
            await Write(service, Start, Saa5, Aaa3);
            await service.Sync(new SyncRequest { P = Start });
            await service.Step(new StepRequest { Steps = 1 });
            await Write(service, Start + 1, Saa7);
            StepResponse step = await service.Step(new StepRequest { Steps = 1 });
            Assert.That((step.P, step.A), Is.EqualTo(((ushort)(Start + 2), (ushort)7)));
        }

        [Test]
        public async Task ClockInterruptStartsLevel13(
            [Values(CPUType.ND100, CPUType.ND100CX, CPUType.ND110, CPUType.ND120)] CPUType type)
        {
            const ushort handler = 0x280;
            DebuggerService service = Create(type);
            await Write(service, Start,
                0xF101,    // SAA 1
                0xE80B,    // IOX 13: let the clock interrupt
                0x4806,    // LDA *+6: level 13
                0xD0C7,    // MST PIE
                0x4805,    // LDA *+5: the handler
                0xD76A,    // IRW 150 DP
                0xD102,    // ION
                0xA800,    // JMP *
                0x2000,
                handler);
            await Write(service, handler, Saa5, 0xA800);
            await service.Sync(new SyncRequest { P = Start });
            StepResponse before = await service.Step(new StepRequest { Steps = 9 });
            Assert.That(before.P, Is.EqualTo(Start + 7), "No clock interrupt was asked for yet.");
            StepResponse after = await service.Step(new StepRequest { Steps = 1, RTCInterrupt = true });
            Assert.That((after.P, after.A), Is.EqualTo(((ushort)(handler + 1), (ushort)5)));
        }
    }
}
