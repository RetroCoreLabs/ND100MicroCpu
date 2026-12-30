//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.Nd100
{
    /// <summary>
    /// Runs Norsk Data's own INSTRUCTION-VERIFY program on the two ND-100 cards, one test area at a time.
    /// </summary>
    [Parallelizable(ParallelScope.Children)]
    public class TestNd100InstructionVerify
    {
        const int TickPr20Ms = 10550 * 4;

        static readonly string[] Areas =
        [
            "ARGUMENT", "MEMORY-REFERENCE", "SEQUENCE", "REGISTER-OPERATIONS", "BIT-OPERATIONS",
            "SHIFT-INSTRUCTIONS", "48-BITS-FLOATING", "PRIVILEGED", "BYTE-STRING", "ND100-24BIT"
        ];

        [Test]
        public void Area([Values(CPUType.ND100, CPUType.ND100CX)] CPUType type, [ValueSource(nameof(Areas))] string area)
        {
            RunArea(type, area);
        }

        /// <summary>
        /// The commercial, SINTRAN and stack instructions, which only the CX card has.
        /// </summary>
        [TestCase("BCD")]
        [TestCase("ND100-CX")]
        [TestCase("STACK")]
        public void AreaOfTheExtendedCard(string area)
        {
            RunArea(CPUType.ND100CX, area);
        }

        static void RunArea(CPUType type, string area)
        {
            Nd100Machine machine = Start(type);
            string banner = machine.Console;
            Assert.That(banner, Does.Contain("INSTRUCTION"), machine.History());
            Assert.That(banner, Does.Contain(">"), banner + machine.History());

            machine.ClearConsole();
            machine.Type(area + "\r");
            // Level 1 is the unit that is checked: the program repeats the same tests on the next levels for ever.
            for (int i = 0; i < 6000; i++)
            {
                machine.Run(TickPr20Ms);
                string sofar = machine.Console;
                if (sofar.Contains("LEVEL 2", StringComparison.Ordinal) || sofar.Contains("*** ERROR", StringComparison.Ordinal)
                    || sofar.Contains("FAILED", StringComparison.Ordinal) || sofar.Contains("FATAL", StringComparison.Ordinal)) break;
            }

            string text = machine.Console;
            Assert.That(text, Does.Not.Contain("*** ERROR").And.Not.Contain("FAILED").And.Not.Contain("FATAL"), banner + text);
            Assert.That(text, Does.Contain("== END OF TEST =="), $"{area} did not finish. {banner}{text}{machine.History()}");
            Assert.That(text, Does.Contain("LEVEL 2"), banner + text + machine.History());
        }

        static Nd100Machine Start(CPUType type)
        {
            Nd100Machine machine = new(type);
            machine.Boot();
            machine.ClearConsole();
            machine.Type("0!");
            machine.Run(TickPr20Ms * 40);
            return machine;
        }
    }
}
