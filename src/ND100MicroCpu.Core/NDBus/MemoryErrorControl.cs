//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System.Numerics;

namespace ND100MicroCpu.Core.NDBus
{
    /// <summary>
    /// What the memory puts on the bus beside the word in a read: the error code, and if it pulls the parity error line.
    /// </summary>
    /// <param name="ErrorCode">
    /// Bits 13-8 of PES: bit 5 is "fatal", bits 4-0 the code of table 5.7.1 in ND-06.015.02.
    /// </param>
    /// <param name="ParityError">
    /// True when the memory asks for the parity error interrupt.
    /// </param>
    public readonly record struct MemoryCheck(int ErrorCode, bool ParityError);

    /// <summary>
    /// The error check of the memory and its control register ECCR, which the micro code of TRR ECCR loads with a
    /// device write to address 100115 octal.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The memory cards of the ND-100 and the ND-110 keep six check bits with every word, correct an error in one bit
    /// and report the rest (ND-06.015.02 sections 5.7 and 5.8.1, ND-06.026.1 section 5.7.3). The test bits of ECCR
    /// force data bit 0, 6 or 15 to 1 on the way into the parity trees; the word itself is not touched. The same trees
    /// make the check bits in a write and check them in a read.
    /// </para>
    /// <para>
    /// The ND-120 has its memory on the CPU card, with one parity bit for each byte (drawing 3202D sheets 46 and 47,
    /// PAL 45008B, Am29833A). Any test bit makes it write both parity bits inverted. It corrects nothing, and does not
    /// look at the ANY bit.
    /// </para>
    /// <para>
    /// The memory of the emulator never fails by itself, so it is enough to keep, for each word, which of the forced bits
    /// its check bits are wrong for. The check bits and everything that follows from them come out of that.
    /// </para>
    /// </remarks>
    public sealed class MemoryErrorControl : INDBusDevice
    {
        /// <summary>
        /// The device address of ECCR, 100115 octal.
        /// </summary>
        public const int DeviceAddress = 0x804D;

        private const ushort TestBit0 = 1 << 0;
        private const ushort TestBit15 = 1 << 1;
        private const ushort AnyError = 1 << 2;
        private const ushort Disable = 1 << 3;
        private const ushort TestBit6 = 1 << 4;
        private const int Fatal = 0x20;
        private const int CheckBit5Failed = 0x1F; // 37 octal

        // PES bits 13-10 of the ND-120 are wired high on the way into the register (sheet 47).
        private const int OnBoardCode = 0x3C;

        // The check bits that data bit 0 to 15 takes part in: the error codes of table 5.7.1, 3 to 34 octal.
        private static readonly byte[] DataBitCode = [3, 5, 7, 9, 11, 12, 13, 14, 17, 18, 19, 20, 22, 24, 26, 28];

        private readonly bool _onCpuBoard;
        private readonly ushort[] _wrongFor = new ushort[Memory.MemorySize]; // data bits the check bits are wrong for
        private int _wrongWords;

        /// <summary>
        /// Creates the error check for the memory of one machine.
        /// </summary>
        /// <param name="onCpuBoard">
        /// True for the memory on the CPU card of the ND-120, false for the memory cards of the ND-100 and ND-110.
        /// </param>
        public MemoryErrorControl(bool onCpuBoard)
        {
            _onCpuBoard = onCpuBoard;
        }

        /// <summary>
        /// The contents of ECCR.
        /// </summary>
        public ushort Control { get; private set; }

        /// <summary>
        /// A master clear: the register becomes zero. The memory keeps its words and their check bits.
        /// </summary>
        public void Clear() => Control = 0;

        /// <summary>
        /// Makes the check bits of a word that is written over the bus.
        /// </summary>
        /// <param name="address">
        /// The word address.
        /// </param>
        /// <param name="value">
        /// The word.
        /// </param>
        public void Written(uint address, ushort value) => SetWrongFor(address, ForcedBits(value));

        /// <summary>
        /// A debugger or a loader has put a word in memory without the bus: the check bits are right.
        /// </summary>
        /// <param name="address">
        /// The word address.
        /// </param>
        public void Placed(uint address) => SetWrongFor(address, 0);

        /// <summary>
        /// Checks a word that is read over the bus, and corrects it when the card can.
        /// </summary>
        /// <param name="address">
        /// The word address.
        /// </param>
        /// <param name="value">
        /// The word in memory; the word on the bus afterwards.
        /// </param>
        /// <returns>
        /// The error code and the parity error line.
        /// </returns>
        public MemoryCheck Check(uint address, ref ushort value)
        {
            if (_onCpuBoard)
            {
                // DIS holds the two error flip-flops cleared. Both parity bits are wrong, or none.
                bool error = (Control & Disable) == 0 && _wrongFor[address] != 0;
                return new MemoryCheck(error ? OnBoardCode | 3 : OnBoardCode, error);
            }

            if (_wrongWords == 0 && (Control & (TestBit0 | TestBit6 | TestBit15)) == 0) return default;

            int wrong = _wrongFor[address] ^ ForcedBits(value);
            if (wrong == 0) return default;

            int syndrome = 0;
            for (int bit = 0; bit < 16; bit++)
            {
                if ((wrong & (1 << bit)) != 0) syndrome ^= DataBitCode[bit];
            }

            // An odd number of wrong bits is taken for one wrong bit if the code is that of one bit.
            bool odd = (BitOperations.PopCount((uint)wrong) & 1) != 0;
            int dataBit = System.Array.IndexOf(DataBitCode, (byte)syndrome);
            bool single = odd && (dataBit >= 0 || BitOperations.PopCount((uint)syndrome) <= 1);
            int code = syndrome;
            if (single && syndrome == 0) code = CheckBit5Failed;
            if (!single) code |= Fatal;

            if ((Control & Disable) != 0) return new MemoryCheck(code, false);
            if (single && dataBit >= 0) value ^= (ushort)(1 << dataBit);
            return new MemoryCheck(code, !single || (Control & AnyError) != 0);
        }

        /// <inheritdoc/>
        public bool Claims(int ioxAddress) => ioxAddress == DeviceAddress;

        /// <inheritdoc/>
        public ushort Read(int ioxAddress) => 0; // the address is odd, so it is never read

        /// <inheritdoc/>
        public void Write(int ioxAddress, ushort data) => Control = data;

        /// <inheritdoc/>
        public int Ident(int level) => -1;

        /// <inheritdoc/>
        public void Clock()
        {
        }

        /// <inheritdoc/>
        public int InterruptBits => 0;

        // The data bits that the test bits change on the way into the parity trees. A bit that is 1 already stays right.
        private ushort ForcedBits(ushort value)
        {
            int test = Control & (TestBit0 | TestBit6 | TestBit15);
            if (test == 0) return 0;
            if (_onCpuBoard) return 0xFFFF; // both parity bits inverted, whatever the word is

            int forced = 0;
            if ((test & TestBit0) != 0) forced |= 1 << 0;
            if ((test & TestBit6) != 0) forced |= 1 << 6;
            if ((test & TestBit15) != 0) forced |= 1 << 15;
            return (ushort)(forced & ~value);
        }

        private void SetWrongFor(uint address, ushort bits)
        {
            ushort before = _wrongFor[address];
            if (before == bits) return;
            if (before == 0) _wrongWords++;
            if (bits == 0) _wrongWords--;
            _wrongFor[address] = bits;
        }
    }
}
