//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;
using System.IO;
using ND100MicroCpu.Core.Common;
using ND100MicroCpu.Core.Support;
using ND100MicroCpu.Core.Support.FileLoader;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.Nd100
{
    /// <summary>
    /// Runs Norsk Data's own paging test program on the two ND-100 cards.
    /// </summary>
    [Parallelizable(ParallelScope.Children)]
    public class TestNd100Paging
    {
        const int TickPr20Ms = 10550 * 4;

        [TestCase(CPUType.ND100)]
        [TestCase(CPUType.ND100CX)]
        public void PagingProgramRunsWithoutErrors(CPUType type)
        {
            string file = Path.Combine(TestPaths.BpunDir(), "paging-b.bpun");
            BPUN program = new();
            Assert.That(program.LoadBPUN(File.ReadAllBytes(file)), Is.True);

            Nd100Machine machine = new(type);
            machine.Boot();
            FileHelper.LoadBPUN(file, machine.Cpu.memory.Raw);
            machine.Type(Utils.Int2Oct((ushort)program.Start) + "!");
            machine.Run(TickPr20Ms * 60);
            Assert.That(machine.Console, Does.Contain("PAGING TEST PROGRAM"), machine.Console + machine.History());

            machine.Type("RUN\r");
            machine.Run(TickPr20Ms * 20);
            machine.Type("\r");
            string text = machine.Console;
            for (int i = 0; i < 6000 && !IsFinished(text) && !text.Contains("E R R O R", StringComparison.Ordinal); i++)
            {
                machine.Run(TickPr20Ms);
                text = machine.Console;
            }
            Assert.That(text, Does.Not.Contain("E R R O R").And.Not.Contain("ABORTED"));
            Assert.That(IsFinished(text), Is.True, text + machine.History());
        }

        // The program says so when every test has been through without an error, and then goes on for ever.
        static bool IsFinished(string text) =>
            text.Contains("THE TESTS ARE NOW LOOPING", StringComparison.Ordinal) || text.Contains("ABORTED", StringComparison.Ordinal);
    }
}
