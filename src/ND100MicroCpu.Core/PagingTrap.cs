//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core
{
    /// <summary>
    /// The trap circuit of the memory management system in the ND-110 and ND-120: looks at the page table entry of
    /// every translated access and decides which micro code vector the access traps to, if any.
    /// </summary>
    /// <remarks>
    /// The structure is the one of the ND-120 gate array, sheets /CGA/TRAP/TVGEN 1 and 2 (CGA_TRAP_TVGEN.v in the
    /// nd-120 repository). The hardware only detects. Setting the "page used" and "written in page" bits, lowering
    /// the ring and raising the page fault interrupt are done by the micro code at the vector, which then runs the
    /// instruction again.
    /// </remarks>
    public static class PagingTrap
    {
        /// <summary>
        /// The value for an access that goes through.
        /// </summary>
        public const int None = -1;

        // The protect bits of a page table entry, in the 32 bit form of PagingTables.
        private const uint WritePermit = 1u << 31;
        private const uint ReadPermit = 1u << 30;
        private const uint FetchPermit = 1u << 29;
        private const uint WrittenInPage = 1u << 28;
        private const uint PageUsed = 1u << 27;

        /// <summary>
        /// Decides if an access traps.
        /// </summary>
        /// <param name="entry">
        /// The page table entry in its 32 bit form.
        /// </param>
        /// <param name="ring">
        /// The ring in the paging control register of the running level.
        /// </param>
        /// <param name="access">
        /// What the access is for.
        /// </param>
        /// <param name="permitViolation">
        /// True when the page is missing or its permits refuse the access. This is bit 14 of PGS; it stays 0 for a
        /// ring violation.
        /// </param>
        /// <returns>
        /// The micro code vector, or <see cref="None"/>.
        /// </returns>
        public static int Vector(uint entry, int ring, AccessMode access, out bool permitViolation)
        {
            bool write = access == AccessMode.WRITE;
            bool fetch = access is AccessMode.FETCH or AccessMode.READ_FETCH;
            bool indirect = access == AccessMode.INDIRECT;
            bool read = !write && !fetch && !indirect;

            bool writePermit = (entry & WritePermit) != 0;
            bool readPermit = (entry & ReadPermit) != 0;
            bool fetchPermit = (entry & FetchPermit) != 0;
            int pageRing = (int)(entry >> 25) & 0x03;

            // Level 1: the access is refused. An address may be picked up from a page with either read or fetch permit.
            bool pageFault = !writePermit && !readPermit && !fetchPermit;
            permitViolation = pageFault
                || (write && !writePermit)
                || (indirect && !readPermit && !fetchPermit)
                || (fetch && !fetchPermit)
                || (read && !readPermit);
            if (pageFault) return TrapController.TrapVectors.PAGE_FAULT;
            // Ring 3 is the most powerful, ring 0 the least. The ring in the paging control register must be greater than
            // or equal to the ring of the page. The permit violation is reported when both conditions occur.
            if (permitViolation || pageRing > ring) return TrapController.TrapVectors.MEMORY_PROTECT;

            // Level 2: the micro code has something to do before the access can go through.
            if (write && (entry & WrittenInPage) == 0) return TrapController.TrapVectors.WRITTEN_IN_PAGE;
            if ((entry & PageUsed) == 0) return TrapController.TrapVectors.PAGE_USED;
            // A program in ring 3 that executes instructions in a page of ring 0, 1 or 2 is moved down to that ring. This
            // only happens when the instructions are executed, not when data is accessed.
            if (fetch && pageRing < ring) return TrapController.TrapVectors.RING_DOWN;

            return None;
        }
    }
}
