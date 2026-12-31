//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core
{
    // Memory requests on the bus of the machine. No memory card answers an address that is not there: the bus
    // arbiter sees that the cycle hangs and gives a memory out of range interrupt, internal interrupt code 11 octal
    // on level 14. PEA and PES keep the address (ND-06.026.1 "Memory Out of Range Interrupt", "Parity Error Status
    // Registers PEA, PES" and "DMA output cycle"; ND-06.015.02 section 5.8.2). A program finds the size of the
    // memory this way.
    public partial class CPU
    {
        private const ushort PesFetch = 1 << 15; // an instruction fetch, an examine or a deposit
        private const ushort PesDma = 1 << 14;   // a device had the bus

        private ushort BusRead(uint address, bool privileged = false, ushort status = 0)
        {
            if (address >= Memory.MemorySize) MemoryOutOfRange(address, status);
            return memory.ReadPhysicalMemory(address, privileged);
        }

        private void BusWrite(uint address, ushort value, bool privileged = false, ushort status = 0)
        {
            if (address >= Memory.MemorySize) MemoryOutOfRange(address, status);
            memory.WritePhysicalMemory(address, value, privileged);
        }

        // A read of the micro code through the page tables. A trap breaks it off: DBR keeps its value.
        private void VirtualRead(ushort address, AccessMode access, PageTable table)
        {
            if (!memory.TryTranslate(address, access, table, out uint physicalAddress)) return;
            hw.cpu_regs.lastPhysicalAddress = physicalAddress;
            hw.cpu_regs.DBR = BusRead(physicalAddress);
        }

        // A write of the micro code through the page tables. A trap breaks it off: nothing is written.
        private void VirtualWrite(ushort address, ushort value, PageTable table)
        {
            if (!memory.TryTranslate(address, AccessMode.WRITE, table, out uint physicalAddress)) return;
            hw.cpu_regs.lastPhysicalAddress = physicalAddress;
            BusWrite(physicalAddress, value);
        }

        /// <summary>
        /// A device has asked for an address where there is no memory.
        /// </summary>
        /// <param name="address">
        /// The word address.
        /// </param>
        internal void DmaOutOfRange(uint address) => MemoryOutOfRange(address, PesDma);

        private void MemoryOutOfRange(uint address, ushort status)
        {
            // The two registers are locked from the first error until TRA PEA.
            if (!hw.cpu_regs.MemoryErrorLocked)
            {
                hw.cpu_regs.PEA = (ushort)address;
                hw.cpu_regs.PES = (ushort)(status | ((address >> 16) & 0xFF));
                hw.cpu_regs.MemoryErrorLocked = true;
            }

            hw.SetInternalInterrupt(InterruptPin.MOR);
        }
    }
}
