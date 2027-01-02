//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using ND100MicroCpu.Core.Common;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core
{
    /// <summary>
    /// What a memory request of the ND-100 micro code is for. Decides which permit bit of the page is checked.
    /// </summary>
    public enum Nd100Access
    {
        /// <summary>
        /// Fetch of a machine instruction. Needs the fetch permit bit.
        /// </summary>
        Fetch,
        /// <summary>
        /// Read of an operand. Needs the read permit bit.
        /// </summary>
        Read,
        /// <summary>
        /// Read of an indirect address. Allowed when the page may be fetched from or read.
        /// </summary>
        IndirectRead,
        /// <summary>
        /// Write of an operand. Needs the write permit bit.
        /// </summary>
        Write
    }

    /// <summary>
    /// The outcome of a translation on the memory management card.
    /// </summary>
    public enum Nd100Fault
    {
        /// <summary>
        /// The access is allowed.
        /// </summary>
        None,
        /// <summary>
        /// The page is not in memory (no permit bit is set in its page table entry).
        /// </summary>
        PageFault,
        /// <summary>
        /// The permit bits or the ring of the page forbid the access.
        /// </summary>
        ProtectViolation
    }

    /// <summary>
    /// The memory management card (MMM) of the ND-100: the sixteen paging control registers, the
    /// paging status register, the address translation, and the registers the micro code reaches
    /// with "select register", "write register" and "memory management read".
    /// </summary>
    /// <remarks>
    /// Sources: ND-100 Functional Description ND-06.015.02, sections 3.3 to 3.6 (protection, PCR and
    /// PGS formats), and the ND-100 micro code of the 3033S card, which shows how each register is
    /// selected and written. The register number is the low seven bits of the selected word: the
    /// micro code selects with the TRA or TRR instruction itself, or with a constant of that form.
    /// The page tables are the ones of <see cref="PagingTables"/>, in the shadow memory.
    /// </remarks>
    public class Nd100MemoryManagement
    {
        #region Register numbers
        // Register numbers, octal, as the micro code selects them (low 7 bits of 1500xx / 1501xx).
        const int PagingStatus = 3;          // 0o003 TRA PGS
        const int CacheStatus = 8;           // 0o010 TRA CSR
        const int PagingControlRead = 12;    // 0o014 TRA PGC
        const int BusExamineLow = 18;        // 0o022 display processor bus watch
        const int BusExamineHigh = 19;       // 0o023 display processor bus watch
        const int PanelCommand = 64;         // 0o100 TRR PANC and display data
        const int PagingControlWrite = 67;   // 0o103 TRR PCR
        const int ExamineModeRegister = 81;  // 0o121 E command
        const int SegmentRegister = 82;      // 0o122 physical address bits 16-23
        const int BusExamineAddress = 83;    // 0o123 display processor bus watch
        #endregion Register numbers

        const ushort PcrBits = 0x0783;       // page table 9-10, alternative page table 7-8, ring 0-1

        readonly CpuInternals hw;
        readonly Memory memory;
        readonly ushort[] pcr = new ushort[16];

        ushort selected;
        ushort pgs;
        bool pgsLocked;
        ushort examineMode;
        ushort segment;

        /// <summary>
        /// Creates the card for one CPU.
        /// </summary>
        /// <param name="hw">
        /// The hardware blocks of the CPU: the card needs the status register and the program level.
        /// </param>
        /// <param name="memory">
        /// The memory, which also holds the page tables.
        /// </param>
        public Nd100MemoryManagement(CpuInternals hw, Memory memory)
        {
            this.hw = hw;
            this.memory = memory;
        }

        /// <summary>
        /// The paging status register: bit 15 fault during fetch, bit 14 permit violation, bits 6-7 page table, bits 0-5 page.
        /// </summary>
        public ushort Pgs => pgs;

        /// <summary>
        /// The segment register: bits 16-23 of the physical address in an examine or deposit.
        /// </summary>
        public ushort Segment => segment;

        /// <summary>
        /// Reads the paging control register of a program level.
        /// </summary>
        /// <param name="level">
        /// Program level 0-15.
        /// </param>
        /// <returns>
        /// Page table in bits 9-10, alternative page table in bits 7-8, ring in bits 0-1.
        /// </returns>
        public ushort ReadPcr(int level) => pcr[level & 0x0F];

        /// <summary>
        /// Clears all registers of the card.
        /// </summary>
        public void Clear()
        {
            Array.Clear(pcr);
            selected = pgs = examineMode = segment = 0;
            pgsLocked = false;
        }

        /// <summary>
        /// True when the running program may execute privileged instructions: paging is off, or the ring is 2 or 3.
        /// </summary>
        public bool PrivilegedAllowed => !hw.alu.STS_PONI || (pcr[hw.alu.PIL] & 0x02) != 0;

        /// <summary>
        /// Selects the register the next write or read works on (micro command 20 octal).
        /// </summary>
        /// <param name="word">
        /// The word on the internal bus.
        /// </param>
        public void Select(ushort word)
        {
            selected = word;
        }

        /// <summary>
        /// Writes the selected register (micro command 21 octal).
        /// </summary>
        /// <param name="value">
        /// The word on the internal bus.
        /// </param>
        public void Write(ushort value)
        {
            switch (selected & 0x7F)
            {
                case PagingControlWrite:
                    // The micro code first loads the program level the register belongs to, so the
                    // level of the status register picks the register (TRR PCR, 001373-001374).
                    pcr[hw.alu.PIL] = (ushort)(value & PcrBits);
                    memory.FlushTLB();
                    break;
                case ExamineModeRegister:
                    examineMode = value;
                    break;
                case SegmentRegister:
                    segment = (ushort)(value & 0xFF);
                    break;
                case PanelCommand:
                case BusExamineAddress:
                    // Bytes for the display processor. This machine has no display panel, so nobody takes them.
                    break;
                default:
                    // Cache clear and cache limit registers: this machine has no cache card.
                    if (Logger.IsLogEnabled(Logger.LogLevel.Machine)) Logger.Log($"MMM write to register {Utils.Int2Oct(selected & 0x7F)}: {Utils.Int2Oct(value)}", Logger.LogLevel.Machine);
                    break;
            }
        }

        /// <summary>
        /// Reads the selected register (bus source 7).
        /// </summary>
        /// <returns>
        /// The word the card puts on the internal bus.
        /// </returns>
        public ushort Read()
        {
            switch (selected & 0x7F)
            {
                case PagingStatus:
                    // Errors lock the register, reading it unlocks it again.
                    pgsLocked = false;
                    return pgs;
                case PagingControlRead:
                    return pcr[hw.alu.PIL];
                case CacheStatus:
                    // Bit 2 is 1 when no cache is installed (ND-06.014.2A, 2.4.6.3.2).
                    return 0x0004;
                case BusExamineLow:
                case BusExamineHigh:
                default:
                    // Panel status (000 and 040) included: no display panel, so bit 15 is 0 and the
                    // operator communication is run by the micro code on every clock interrupt (002026-002035).
                    return 0;
            }
        }

        /// <summary>
        /// Translates an address of the running program.
        /// </summary>
        /// <param name="address">
        /// The 16 bit address on the internal bus.
        /// </param>
        /// <param name="access">
        /// What the request is for.
        /// </param>
        /// <param name="alternative">
        /// True when the micro instruction asks for the alternative page table.
        /// </param>
        /// <param name="fault">
        /// The reason the access is refused, or <see cref="Nd100Fault.None"/>.
        /// </param>
        /// <returns>
        /// The physical address. Not usable when the access is refused.
        /// </returns>
        public uint Translate(ushort address, Nd100Access access, bool alternative, out Nd100Fault fault)
        {
            fault = Nd100Fault.None;
            int level = hw.alu.PIL;
            ushort control = pcr[level];
            int ring = control & 0x03;

            // The shadow memory test in Memory reads the ring of the current level from here.
            hw.cpu_regs.PCR = control;

            if (!hw.alu.STS_PONI) return address;

            bool sexi = hw.alu.STS_SEXI;
            // Ring 3 sees the page tables themselves at the top of its address space.
            if (ring == 3 && address >= (sexi ? 0xFE00 : 0xFF00)) return address;

            // The alternative page table is only used by programs that run with the PTM bit set.
            int table = (alternative && hw.alu.STS_P) ? (control >> 7) & 0x03 : (control >> 9) & 0x03;
            uint page = (uint)(address >> 10);
            uint entry = memory.pagingTables.GetPageTableEntry((uint)table, page, sexi, PageTableMode.Four);

            bool writePermit = (entry & 0x8000_0000) != 0;
            bool readPermit = (entry & 0x4000_0000) != 0;
            bool fetchPermit = (entry & 0x2000_0000) != 0;
            int pageRing = (int)(entry >> 25) & 0x03;

            if (!writePermit && !readPermit && !fetchPermit)
            {
                // A page without any permit bit refuses the access like a missing permit does, so bit 14 is set here too; it is
                // 0 for a ring violation only (ND-06.015.02, PSR format). ND's test program PAGING looks at it in test 6.
                fault = Nd100Fault.PageFault;
                LockStatus(table, page, access, true);
                return address;
            }

            bool permitted = access switch
            {
                Nd100Access.Fetch => fetchPermit,
                Nd100Access.Read => readPermit,
                Nd100Access.IndirectRead => fetchPermit || readPermit,
                _ => writePermit
            };
            if (!permitted || ring < pageRing)
            {
                // The permit violation is reported when both conditions occur.
                fault = Nd100Fault.ProtectViolation;
                LockStatus(table, page, access, !permitted);
                return address;
            }

            // A program that executes code of a lower ring is moved down to that ring.
            if (access == Nd100Access.Fetch && pageRing < ring)
            {
                pcr[level] = (ushort)((control & ~0x03) | pageRing);
                hw.cpu_regs.PCR = pcr[level];
            }

            entry = memory.pagingTables.SetPageUsed((uint)table, page, sexi, PageTableMode.Four, entry);
            if (access == Nd100Access.Write)
                entry = memory.pagingTables.SetPageWritten((uint)table, page, sexi, PageTableMode.Four, entry);

            uint physicalPage = entry & (sexi ? 0x3FFFu : 0x1FFu);
            return (physicalPage << 10) | (uint)(address & 0x3FF);
        }

        /// <summary>
        /// Gives the physical address of an examine or deposit.
        /// </summary>
        /// <param name="address">
        /// The 16 bit address on the internal bus.
        /// </param>
        /// <returns>
        /// The physical address: the segment register on top of the address, or, in virtual examine
        /// mode, the address mapped through the page table the operator chose, with page 0 for a page
        /// that is not in memory.
        /// </returns>
        public uint TranslateExamine(ushort address)
        {
            // Examine mode: bit 2 virtual, bits 0-1 page table (E command, 002436-002440).
            if ((examineMode & 0x04) == 0) return ((uint)segment << 16) | address;

            bool sexi = hw.alu.STS_SEXI;
            uint entry = memory.pagingTables.GetPageTableEntry((uint)(examineMode & 0x03), (uint)(address >> 10), sexi, PageTableMode.Four);
            uint physicalPage = (entry & 0xE000_0000) == 0 ? 0 : entry & (sexi ? 0x3FFFu : 0x1FFu);
            return (physicalPage << 10) | (uint)(address & 0x3FF);
        }

        void LockStatus(int table, uint page, Nd100Access access, bool permitViolation)
        {
            if (pgsLocked) return;
            pgs = (ushort)((table << 6) | (int)page);
            if (access == Nd100Access.Fetch) pgs |= 0x8000;
            if (permitViolation) pgs |= 0x4000;
            pgsLocked = true;
        }
    }
}
