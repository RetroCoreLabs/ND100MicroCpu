//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System.Diagnostics;
using ND100MicroCpu.Core;
using ND100MicroCpu.Core.Common;
using ND100MicroCpu.Core.Support;
using static ND100MicroCpu.Core.Enums;




namespace ND100MicroCpu.Debugger
{
    /// <summary>
    /// The machine the debugger server exposes: one CPU booted through its micro code self-test with the INSTRUCTION-B program loaded over the bus.
    /// </summary>
    public class Machine
    {
        /// <summary>
        /// The CPU the server steps and inspects.
        /// </summary>
        public CPU cpu;

        /// <summary>
        /// Which CPU this server runs: ND-110 with the RASK micro code or ND-120 with DELILAH-L.
        /// </summary>
        public CPUType CpuType { get; }

        /// <summary>
        /// Creates the machine around one CPU of the given type. The CPU loads its own control
        /// store image in its constructor (RASK for ND-110, DELILAH-L for ND-120).
        /// </summary>
        /// <param name="cpuType">
        /// ND-110 (the default, what the RetroCore comparison tests were written against) or ND-120.
        /// </param>
        public Machine(CPUType cpuType = CPUType.ND110)
        {
            CpuType = cpuType;
            cpu = new CPU(null, cpuType);
        }

        /// <summary>
        /// Where the micro code coverage is written after every Step, one octal control store
        /// address per line. Null (the default) switches coverage recording off. Set from the
        /// command line with <c>--cover &lt;file&gt;</c>; the file is rewritten in full each time,
        /// so it always holds every micro word executed since the server started.
        /// </summary>
        public string? CoverageFile
        {
            get => _coverageFile;
            set
            {
                _coverageFile = value;
                cpu.MicroCoverage = value is null ? null : new bool[64 * 1024];
            }
        }

        string? _coverageFile;

        /// <summary>
        /// Set when a client has changed P or the memory since the last step: where the next instruction is
        /// to be read from. The ND-100 has fetched it already and must read it again; the ND-110 and the
        /// ND-120 read it when they start on it.
        /// </summary>
        public ushort? FetchFrom { get; set; }

        /// <summary>
        /// Reads the next instruction again when a client has changed something under it.
        /// </summary>
        public void FetchAgainWhenChanged()
        {
            if (FetchFrom is ushort address && cpu.IsNd100) cpu.FetchInstructionAt(address);
            FetchFrom = null;
        }

        /// <summary>
        /// Writes the coverage file when coverage is on; does nothing otherwise.
        /// </summary>
        public void DumpCoverage()
        {
            bool[]? hits = cpu.MicroCoverage;
            if (_coverageFile is null || hits is null) return;

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int a = 0; a < hits.Length; a++)
            {
                if (hits[a]) sb.Append(Convert.ToString(a, 8).PadLeft(6, '0')).Append('\n');
            }
            File.WriteAllText(_coverageFile, sb.ToString());
        }

        /// <summary>
        /// Boots the CPU: master clear, self-test, then loads and starts INSTRUCTION-B over the bus.
        /// </summary>
        public void Initialize()
        {

            Numeric.currentNumericPresentation = Numeric.NumericPresentation.Octal;


            Console.WriteLine($"Initializing {CPU.DescribeType(CpuType)} for remote-debugging...");

            // CPU already loaded its own microcode in its constructor; re-verify here.
            if (cpu.LoadCS())
                Console.WriteLine("uCode loaded");
            else
            {

                throw new Exception("uCode failed to load");
            }

            // Dont log microcode execution to Console
            ND100MicroCpu.Core.Utils.DisableLog = true;

            // BPUN images are copied next to the exe by ND100MicroCpu.Debugger.csproj (sourced from the
            // ND100MicroCpu.Machine project), so this resolves on any clone. It previously pointed at a
            // hardcoded folder that only existed on one machine.
            string bpunDir = System.IO.Path.Combine(AppContext.BaseDirectory, "BPUN");

            string bpun = System.IO.Path.Combine(bpunDir, "INSTRUCTION-B.BPUN");
            //bpun = System.IO.Path.Combine(bpunDir, "FILSYS-INV-Q04.BPUN");
            //bpun = System.IO.Path.Combine(bpunDir, "RTC.BPUN");


            if (!string.IsNullOrEmpty(bpun))
            {
                if (FileHelper.LoadBPUN(bpun, cpu.memory.Raw))
                {
                    Console.WriteLine($"Loaded [{bpun}]");
                }
                else
                {
                    // Fail loudly: a silently un-loaded test program would make every opcode
                    // comparison against this server meaningless.
                    throw new Exception($"BPUN LOAD FAILED for [{bpun}]");
                }
            }



            //cpu.hw.cpu_regs.ALD = 12; // Bootstrap load from SMD disk 1540 and run (=21540)
            cpu.hw.cpu_regs.ALD = 14; // BPUN load from floppy (1560) and run 



            // Initialize CPU. The ND-120 self-test runs far longer than the ND-110 one (the
            // master-clear wait is the big part), so it gets the same budget TheMachine gives it.

            int i = CpuType != CPUType.ND120 ? 100000 : 7000000;

            while (cpu.hw.mac.FETCH == false)
            {
                cpu.TickCpu();
                i--;
                if (i < 0)
                {
                    throw new Exception("CPU never finised initialization");
                }
            }

            //cpu.hw.cpu_regs.STOP = false;
            // The console UART is a different chip on each board: Uart on the ND-100 and ND-110, 2661 on the ND-120.
            if (CpuType != CPUType.ND120)
                cpu.hw.uart.OnTextOutput += Uart_OnTextOutput;
            else
                cpu.hw.uart2661.OnTextOutput += Uart_OnTextOutput;

        }

        void Uart_OnTextOutput(char out_char)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            // The console terminal has seven data bits and takes bit 7 for the parity bit. Programs that set the line to
            // eight bits (MACM does) put the parity bit there themselves.
            Console.Write((char)(out_char & 0x7F));
            Console.ResetColor();

            //totalText += out_char;
            //totalText = TruncateTotalText(totalText);
        }
        /// <summary>
        /// Switches the micro code log on or off.
        /// </summary>
        /// <param name="enableLog">
        /// True writes the log.
        /// </param>
        public void SetLog(bool enableLog)
        {
            ND100MicroCpu.Core.Utils.DisableLog = !enableLog;

            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Console logging = {enableLog}");
            Console.ResetColor();
        }

        /// <summary>
        /// Keeps only the last lines of the console text.
        /// </summary>
        /// <param name="totalText">
        /// The whole console text.
        /// </param>
        /// <returns>
        /// The text with the oldest lines dropped.
        /// </returns>
        public string TruncateTotalText(string totalText)
        {
            // Define the maximum number of "\r\n" occurrences allowed
            int maxNewLines = 24;

            // Split the string into an array of lines using "\r\n" as the delimiter
            string[] lines = totalText.Split(new[] { "\r\n" }, StringSplitOptions.None);

            // Check if the number of lines exceeds the maximum allowed
            if (lines.Length > maxNewLines)
            {
                // Remove excess lines from the beginning of the array
                int linesToRemove = lines.Length - maxNewLines;
                string[] kept = new string[maxNewLines];
                Array.Copy(lines, linesToRemove, kept, 0, maxNewLines);
                lines = kept;
            }

            // Join the remaining lines back together with "\r\n" as the separator
            string truncatedText = string.Join("\r\n", lines);

            return truncatedText;
        }
    }
}
