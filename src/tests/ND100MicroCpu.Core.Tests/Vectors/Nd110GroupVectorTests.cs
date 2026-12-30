//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System.Text;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.Vectors
{
    /// <summary>
    /// The ND-110/ND-120 instruction group test vectors (<see cref="Nd110GroupVectorCases"/>).
    ///
    /// <c>GenerateVectors</c> is the generator: it runs every case on the RASK micro code, checks the
    /// DELILAH-L micro code gives the same answer, and writes one <c>.vec</c> file per instruction into
    /// <c>docs/traces/vectors</c>. RetroCore and nd100x read those files and must reproduce them.
    /// The two ordinary tests keep the files honest: the micro code still produces them, and together
    /// they execute every micro word of the group.
    /// </summary>
    [TestFixture]
    public class Nd110GroupVectorTests
    {
        static string VectorDir() => Path.Combine(TestPaths.TracesDir(), "vectors");

        /// <summary>
        /// The group's micro code, RASK addresses (ND100MicroCpu docs/ND110-GROUP-RASK-VS-DELILAH.md):
        /// SETPT body, CLPT1/CLPU1 and PATA*, CLNR*/CHRE*, S3K1..SZCB1, the 1405xx/1407xx entries and
        /// the 14030x entries. End addresses are exclusive.
        /// </summary>
        static readonly (int lo, int hi)[] GroupWindows =
        {
            // 004056-004071, 004071-004131, 004131-004201, 004440-004707, 005700-005730, 005760-005765 (C# has no octal literal)
            (0x82E, 0x839), (0x839, 0x859), (0x859, 0x881), (0x920, 0x9C7), (0xBC0, 0xBD8), (0xBF0, 0xBF5),
        };

        /// <summary>
        /// The COND,IRQ exits of SEPT1 (004070), CLPT1/CLPU1 (004117) and CLPK3 (004601): they back P up
        /// by one and leave the instruction when an interrupt is pending. A vector runs with no
        /// interrupt source, so these three words cannot be reached here. Uncovered by name.
        /// </summary>
        static readonly int[] InterruptExits = { 0x838, 0x84F, 0x981 };   // 004070, 004117, 004601

        [Test]
        [Explicit("Writes docs/traces/vectors/*.vec from the micro code. Run after a CPU change meant to change the group's behaviour, and say so in the commit.")]
        public void GenerateVectors()
        {
            Directory.CreateDirectory(VectorDir());
            List<VectorSet> all = Nd110GroupVectorCases.All();
            StringBuilder report = new StringBuilder();
            for (int s = 0; s < all.Count; s++)
            {
                VectorSet set = all[s];
                for (int i = 0; i < set.Cases.Count; i++)
                {
                    VectorCase rask = set.Cases[i];
                    VectorRunner.Run(CPUType.ND110, rask);

                    // The ND-120 must agree on everything but the micro addresses.
                    VectorCase delilah = CloneInputs(rask);
                    VectorRunner.Run(CPUType.ND120, delilah);
                    if (!VectorRunner.SameResult(rask, delilah, out string diff))
                        report.Append($"{set.Instruction}/{rask.Name}: RASK and DELILAH-L differ\n{diff}");
                }
                File.WriteAllText(Path.Combine(VectorDir(), set.Instruction + ".vec"), VectorFile.Write(set, "ND-110 RASK"));
            }
            Assert.That(report.ToString(), Is.Empty, "the two micro codes disagree on these vectors");
            TestContext.Out.WriteLine($"wrote {all.Count} vector files to {VectorDir()}");
        }

        [Test]
        public void VectorFilesMatchTheMicroCode()
        {
            List<VectorSet> all = ReadAll();
            StringBuilder report = new StringBuilder();
            int cases = 0;
            for (int s = 0; s < all.Count; s++)
            {
                for (int i = 0; i < all[s].Cases.Count; i++)
                {
                    VectorCase expected = all[s].Cases[i];
                    cases++;
                    VectorCase rask = CloneInputs(expected);
                    VectorRunner.Run(CPUType.ND110, rask);
                    if (!VectorRunner.SameResult(expected, rask, out string diff))
                        report.Append($"{all[s].Instruction}/{expected.Name} on RASK:\n{diff}");
                    VectorCase delilah = CloneInputs(expected);
                    VectorRunner.Run(CPUType.ND120, delilah);
                    if (!VectorRunner.SameResult(expected, delilah, out diff))
                        report.Append($"{all[s].Instruction}/{expected.Name} on DELILAH-L:\n{diff}");
                }
            }
            Assert.That(cases, Is.GreaterThan(0), "no vectors read");
            Assert.That(report.ToString(), Is.Empty, "the vector files no longer describe what the micro code does - regenerate them on purpose or fix the CPU");
        }

        [Test]
        public void VectorsExecuteEveryMicroWordOfTheGroup()
        {
            List<VectorSet> all = ReadAll();
            bool[] hit = new bool[64 * 1024];
            for (int s = 0; s < all.Count; s++)
                for (int i = 0; i < all[s].Cases.Count; i++)
                    for (int k = 0; k < all[s].Cases[i].MicroHits.Count; k++)
                        hit[all[s].Cases[i].MicroHits[k]] = true;

            // Which addresses hold a micro word is read off the RASK listing: the ones with text.
            HashSet<int> words = ListingWords(Path.Combine(TestPaths.MicrocodeDir(), "ND-110-RASK.LISTING.TXT"));
            StringBuilder missed = new StringBuilder();
            int total = 0, covered = 0;
            for (int w = 0; w < GroupWindows.Length; w++)
            {
                for (int a = GroupWindows[w].lo; a < GroupWindows[w].hi; a++)
                {
                    if (!words.Contains(a) || Array.IndexOf(InterruptExits, a) >= 0) continue;
                    total++;
                    if (hit[a]) covered++;
                    else missed.Append(Convert.ToString(a, 8).PadLeft(6, '0')).Append(' ');
                }
            }
            TestContext.Out.WriteLine($"group micro words {total}, executed by the vectors {covered}");
            Assert.That(missed.ToString(), Is.Empty, "micro words of the group no vector executes");
        }

        static List<VectorSet> ReadAll()
        {
            string[] files = Directory.GetFiles(VectorDir(), "*.vec");
            Array.Sort(files, StringComparer.Ordinal);
            List<VectorSet> all = new List<VectorSet>(files.Length);
            for (int i = 0; i < files.Length; i++) all.Add(VectorFile.Read(File.ReadAllText(files[i])));
            return all;
        }

        static VectorCase CloneInputs(VectorCase c)
        {
            VectorCase k = new VectorCase { Name = c.Name, Before = c.Before, Stbnk = c.Stbnk, Stsrt = c.Stsrt, Cmbuk = c.Cmbuk };
            k.Words = (ushort[])c.Words.Clone();
            for (int i = 0; i < c.Seeds.Count; i++) k.Seeds.Add(c.Seeds[i]);
            return k;
        }

        static HashSet<int> ListingWords(string listing)
        {
            HashSet<int> set = new HashSet<int>();
            string[] lines = File.ReadAllLines(listing);
            for (int i = 0; i < lines.Length; i++)
            {
                // "<line>  <addr>  <text>"; a word exists where the text is not blank, a comment or an origin.
                string l = lines[i];
                if (l.Length < 16) continue;
                int sp = l.IndexOf("  ", StringComparison.Ordinal);
                if (sp < 0 || sp + 8 > l.Length) continue;
                string addr = l.Substring(sp + 2, 6);
                string rest = l.Length > sp + 8 ? l.Substring(sp + 8).Trim() : "";
                int pct = rest.IndexOf('%');
                if (pct >= 0) rest = rest.Substring(0, pct).Trim();
                if (rest.Length == 0 || rest.EndsWith("/", StringComparison.Ordinal)) continue;
                bool octal = true;
                for (int k = 0; k < 6; k++) if (addr[k] < '0' || addr[k] > '7') octal = false;
                if (octal) set.Add(Convert.ToInt32(addr, 8));
            }
            return set;
        }
    }
}
