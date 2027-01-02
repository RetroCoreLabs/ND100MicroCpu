//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using ND100MicroCpu.Core.NDBus;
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

        // The error check of the memory, with the register ECCR.
        private readonly MemoryErrorControl memoryErrors;

        private ushort BusRead(uint address, bool privileged = false, ushort status = 0)
        {
            if (address >= Memory.MemorySize) MemoryOutOfRange(address, status);
            ushort value = memory.ReadPhysicalMemory(address, privileged);
            return memory.IsOnCard(address, privileged) ? MemoryRead(address, value, status) : value;
        }

        private void BusWrite(uint address, ushort value, bool privileged = false, ushort status = 0)
        {
            if (address >= Memory.MemorySize) MemoryOutOfRange(address, status);
            memory.WritePhysicalMemory(address, value, privileged);
            if (memory.IsOnCard(address, privileged)) MemoryWritten(address, value, status);
        }

        /// <summary>
        /// The memory has answered a read: it checks the word, and PEA and PES follow the bus.
        /// </summary>
        /// <param name="address">
        /// The word address.
        /// </param>
        /// <param name="value">
        /// The word in memory.
        /// </param>
        /// <param name="status">
        /// Bit 15 or 14 of PES: a fetch, or a device that had the bus.
        /// </param>
        /// <returns>
        /// The word on the bus, corrected if the card could.
        /// </returns>
        private ushort MemoryRead(uint address, ushort value, ushort status)
        {
            MemoryCheck check = memoryErrors.Check(address, ref value);
            LoadMemoryStatus(address, (ushort)(status | (check.ErrorCode << 8)));
            if (check.ParityError)
            {
                hw.cpu_regs.MemoryErrorLocked = true;
                hw.SetInternalInterrupt(InterruptPin.PARERR);
            }
            return value;
        }

        private void MemoryWritten(uint address, ushort value, ushort status)
        {
            memoryErrors.Written(address, value);
            LoadMemoryStatus(address, status);
        }

        /// <summary>
        /// A device has read a word of memory.
        /// </summary>
        /// <param name="address">
        /// The word address.
        /// </param>
        /// <param name="value">
        /// The word in memory.
        /// </param>
        /// <returns>
        /// The word on the bus.
        /// </returns>
        internal ushort DmaRead(uint address, ushort value) => MemoryRead(address, value, PesDma);

        /// <summary>
        /// A device has written a word of memory.
        /// </summary>
        /// <param name="address">
        /// The word address.
        /// </param>
        /// <param name="value">
        /// The word.
        /// </param>
        internal void DmaWritten(uint address, ushort value) => MemoryWritten(address, value, PesDma);

        // Every memory cycle loads the two registers, until an error locks them. TRA PEA opens them again.
        private void LoadMemoryStatus(uint address, ushort status)
        {
            if (hw.cpu_regs.MemoryErrorLocked) return;
            hw.cpu_regs.PEA = (ushort)address;
            hw.cpu_regs.PES = (ushort)(status | ((address >> 16) & 0xFF));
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
            LoadMemoryStatus(address, status);
            hw.cpu_regs.MemoryErrorLocked = true;
            hw.SetInternalInterrupt(InterruptPin.MOR);
        }
    }
}
