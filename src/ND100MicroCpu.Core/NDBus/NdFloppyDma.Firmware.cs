//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;
using System.Numerics;

namespace ND100MicroCpu.Core.NDBus
{
    public sealed partial class NdFloppyDma
    {
        // ---- Autoload / boot error image (native ND-100 print routine + message text) ----
        //
        // When an autoload/boot fails, the 3112 firmware DMAs a small self-contained native
        // ND-100 program into the ND-100 first page and runs it from word 0 to print the failure
        // on the console. Doc: NDInsight, SINTRAN floppy DMA notes, boot and autoload, section 4.4.
        //
        // The firmware ALWAYS copies the 0x3A-byte LOAD-ERROR image first, then either patches
        // the two octal error digits into it, OR (for wrong-bootstrap = 51 oct) overlays the
        // "** WRONG BOOTSTTRAP ! **" text at byte offset 0x39. Verified in Ghidra @1f2f-1f6f.
        // These are the EXACT Z80 ROM bytes (@1a92 and @1acc), so it prints identically to HW.
        // Captures: the "Load_error" and "wrong_bootstrap" listings of the card PROM.

        /// <summary>The 0x3A-byte LOAD-ERROR image (ND-100 code + "  ** LOAD-ERROR:    00 **") — Z80 ROM @1a92.</summary>
        private static readonly byte[] LoadErrorImage =
        {
            // -- ND-100 code (13 words) --
            0x50, 0x0D, 0xF1, 0x27, 0xCC, 0x69, 0xF3, 0x00, 0xE8, 0xC6, 0xFA, 0x9D, 0xA8, 0xFE,
            0xC4, 0x80, 0xC4, 0x29, 0xD2, 0x00, 0xE8, 0xC5, 0xF7, 0x01, 0xA8, 0xF8,
            // -- message text: FF SI CR LF "  ** LOAD-ERROR:    00 **" CR LF ' --
            0x0C, 0x0F, 0x0D, 0x0A, 0x20, 0x20, 0x2A, 0x2A, 0x20, 0x4C, 0x4F, 0x41, 0x44, 0x2D,
            0x45, 0x52, 0x52, 0x4F, 0x52, 0x3A, 0x20, 0x20, 0x20, 0x20, 0x30, 0x30, 0x20, 0x2A,
            0x2A, 0x0D, 0x0A, 0x27
        };

        /// <summary>The 0x1C-byte "** WRONG BOOTSTTRAP ! **" text — Z80 ROM @1acc (firmware's "BOOTSTTRAP" typo preserved).</summary>
        private static readonly byte[] WrongBootstrapText =
        {
            0x20, 0x2A, 0x2A, 0x20, 0x57, 0x52, 0x4F, 0x4E, 0x47, 0x20, 0x42, 0x4F, 0x4F, 0x54,
            0x53, 0x54, 0x54, 0x52, 0x41, 0x50, 0x20, 0x21, 0x20, 0x2A, 0x2A, 0x0D, 0x0A, 0x27
        };

        private const int WrongBootstrapOverlayOffset = 0x39; // byte offset the WRONG text overlays at (@1f49: DE=2239)
        private const int ErrorDigitLowOffset = 0x33;         // byte offset of the low octal digit (@1f54: HL=2233)
        private const int WrongBootstrapCodeOctal = 0x29;     // 51 octal = WRONG_BOOTSTRAP (@1f3f: CP 0x29)
        private const int LoadErrorImageEntry = 0;            // ND-100 word the image is executed from

        /// <summary>
        /// Build and DMA the on-card boot error image into ND-100 memory (first page), byte-for-byte
        /// as the 3112 firmware does (@1f2f-1f6f), so the ND-100 prints the failure on the console
        /// when run from word 0. For wrong-bootstrap (51 oct) the "** WRONG BOOTSTTRAP ! **" text is
        /// overlaid after the LOAD-ERROR text; otherwise the two octal error digits are patched in.
        /// Returns the ND-100 word entry point.
        /// </summary>
        internal int DmaAutoloadErrorImage(ErrorCode code, uint address = LoadErrorImageEntry)
        {
            int c = (int)code & 0x3F;

            byte[] buf;
            if (c == WrongBootstrapCodeOctal)
            {
                // Wrong-bootstrap: LOAD-ERROR image up to the overlay point, then the WRONG text.
                buf = new byte[WrongBootstrapOverlayOffset + WrongBootstrapText.Length];
                Array.Copy(LoadErrorImage, 0, buf, 0, WrongBootstrapOverlayOffset);
                Array.Copy(WrongBootstrapText, 0, buf, WrongBootstrapOverlayOffset, WrongBootstrapText.Length);
            }
            else
            {
                // Everything else: LOAD-ERROR image with the two octal digits patched in.
                buf = (byte[])LoadErrorImage.Clone();
                buf[ErrorDigitLowOffset - 1] = (byte)('0' + ((c >> 3) & 7)); // high octal digit
                buf[ErrorDigitLowOffset] = (byte)('0' + (c & 7));            // low octal digit
            }

            // DMA the byte buffer to ND-100 memory as big-endian 16-bit words (the byte->word
            // conversion the card's PAL performs), starting at the first page (word 0).
            for (int i = 0; i < buf.Length; i += 2)
            {
                ushort w = (ushort)((buf[i] << 8) | (i + 1 < buf.Length ? buf[i + 1] : 0));
                DMAWrite(address + (uint)(i >> 1), w);
            }
            return LoadErrorImageEntry;
        }

        // ---- Z80 RAM model helpers (test mode) ----

        /// <summary>
        /// The first 128 bytes of the Z80 firmware ROM 34300G (0000H-007FH: RST vectors and the
        /// interrupt vector table at 0076H), served to test 5 so that a program reading the ROM
        /// through the controller gets the real bytes. The TPE FLOPPY-STREA-C03 program reads
        /// 0060H and 0061H to name the card and its micro program. The rest of the 8 KB ROM is
        /// not held here; a test 5 read elsewhere in 0000H-1FFFH returns 0.
        /// </summary>
        private static readonly byte[] Z80RomHead =
        {
            0xDB, 0x61, 0x3E, 0x01, 0xD3, 0x74, 0x18, 0x33, 0xD7, 0x21, 0x00, 0x00, 0x39, 0xC3, 0xF8, 0x1E,
            0xE3, 0xD5, 0xC5, 0xF5, 0xDD, 0xE5, 0xE5, 0xC9, 0xE1, 0xDD, 0xE1, 0xF1, 0xC1, 0xD1, 0xE3, 0xC9,
            0xF3, 0xD5, 0x1E, 0x01, 0x16, 0x03, 0x18, 0x38, 0xF3, 0xD5, 0x1E, 0xC5, 0x16, 0x01, 0x18, 0x30,
            0xE5, 0x21, 0x10, 0x00, 0xE3, 0xED, 0x4D, 0x9B, 0xC3, 0xAE, 0x1E, 0x3E, 0x02, 0xD3, 0x70, 0x3E,
            0x08, 0xD3, 0x54, 0xAF, 0x67, 0xD3, 0x55, 0xD3, 0x56, 0x18, 0x3B, 0xF5, 0x78, 0x06, 0x00, 0xCD,
            0x57, 0x00, 0x3D, 0x20, 0xFA, 0xF1, 0xC9, 0xED, 0x4F, 0xED, 0x4F, 0x00, 0x00, 0x10, 0xF8, 0xC9,
            0xED, 0x59, 0xED, 0x51, 0xD1, 0xC9, 0xF5, 0xE5, 0x21, 0xAA, 0x20, 0x35, 0xE1, 0x28, 0x03, 0xF1,
            0xED, 0x45, 0xF1, 0xC3, 0xB0, 0x1E, 0x0C, 0x03, 0xBD, 0x18, 0x0F, 0x0D, 0x88, 0x05, 0x4A, 0x0C,
        };

        /// <summary>Z80 address to index into z80Ram, or -1 when outside the modelled window.</summary>
        private static int Z80RamIndex(int z80Address)
        {
            if (z80Address < Z80RamBase || z80Address >= Z80RamBase + Z80RamSize)
                return -1;
            return z80Address - Z80RamBase;
        }

        /// <summary>Byte at a Z80 address for test 5: ROM head, RAM window, else 0.</summary>
        private byte Z80ReadByte(int z80Address)
        {
            if (z80Address >= 0 && z80Address < Z80RomHead.Length)
                return Z80RomHead[z80Address];
            int idx = Z80RamIndex(z80Address);
            return idx >= 0 ? z80Ram[idx] : (byte)0;
        }

        /// <summary>Test-only view of the Z80 RAM byte at a Z80 address (0 outside the window).</summary>
        internal byte DbgZ80Ram(int z80Address)
        {
            int idx = Z80RamIndex(z80Address);
            return idx >= 0 ? z80Ram[idx] : (byte)0;
        }

        /// <summary>Test-only write of a Z80 RAM byte (ignored outside the window).</summary>
        internal void DbgSetZ80Ram(int z80Address, byte value)
        {
            int idx = Z80RamIndex(z80Address);
            if (idx >= 0) z80Ram[idx] = value;
        }

        /// <summary>24-bit pointer POH:POM:POL (IOX +5 = bits 16-23, IOX +7 = bits 0-15).</summary>
        private uint Pointer24 => ((pointerHI & 0xFF) << 16) | (pointerLO & 0xFFFF);

        /// <summary>The unit the staging read and test 24 use when no command has selected one:
        /// drive 0 (the self-test selects and restores drive 0, ND-11.021.1 section 6.1).</summary>
        private byte CurrentUnit => (byte)(selectedDrive >= 0 && selectedDrive < 4 ? selectedDrive : 0);

        /// <summary>
        /// Fill the Z80 staging buffer at 2200H with the first 2048 bytes of the diskette, which
        /// is what the firmware's autoload does before it scans for the '!' bootstrap signature
        /// (digest 04, steps 1-2). The host's boot path (LoadBootStrapperFromFloppy) bypasses the
        /// autoload and loads the bootstrap itself, so the buffer is filled here, on the first
        /// test that needs it or on an autoload. Returns true when the buffer holds the data.
        /// </summary>
        private bool StageBootBlock(byte unit)
        {
            if (z80BootBlockStaged)
                return true;

            int idx = Z80RamIndex(Z80StagingBuffer);
            if (idx < 0 || idx + BootBlockBytes > Z80RamSize)
                return false;

            byte[]? block = ReadStartProgram(unit, 0, BootBlockBytes);
            if (block == null || block.Length < BootBlockBytes)
            {
                return false;
            }

            Array.Copy(block, 0, z80Ram, idx, BootBlockBytes);
            z80BootBlockStaged = true;
            return true;
        }

        /// <summary>
        /// Copy byteCount bytes between Z80 RAM and ND-100 memory, the way the card's AM9517
        /// channel 2 and byte/word packer do it for tests 9, 10, 13 and 14 (firmware 0474H/047AH).
        /// ND-100 words are big-endian on that path: the byte at the even Z80 address is the high
        /// byte of the word (firmware 043CH-0449H byte-swaps its own stores before a Z80 to ND-100
        /// DMA, and the command parser takes the command code from the odd byte 2081H). The
        /// ND-100 side moves floor(byteCount/2) words (DMA-end check at 05B5H: SRL D / RR E); what
        /// the hardware does with the last byte of an odd count is not in the ROM, so an odd last
        /// byte is not moved here. Returns false when the Z80 range is outside the modelled window.
        /// </summary>
        private bool CopyZ80Nd100(uint ndAddress, int z80Address, int byteCount, bool toNd100)
        {
            int idx = Z80RamIndex(z80Address);
            if (idx < 0 || byteCount > Z80RamSize || idx + byteCount > Z80RamSize)
            {
                return false;
            }

            int words = byteCount / 2;
            for (int w = 0; w < words; w++)
            {
                int i = idx + 2 * w;
                if (toNd100)
                {
                    DMAWrite(ndAddress + (uint)w, (ushort)((z80Ram[i] << 8) | z80Ram[i + 1]));
                }
                else
                {
                    ushort word = (ushort)DMARead(ndAddress + (uint)w);
                    z80Ram[i] = (byte)(word >> 8);
                    z80Ram[i + 1] = (byte)(word & 0xFF);
                }
            }
            return true;
        }

        // ---- Diskette damage marks (tests 16, 17, 18) ----
        // Nothing is written to the image file; the marks are checked by the read and check
        // commands and cleared by the write and format commands.

        /// <summary>Drive number from a FDVSEL byte: bits 0-3 are the one-hot drive selects
        /// (firmware 0B2CH-0B30H builds 1 &lt;&lt; drive, 1193H-119DH turns it back into a number).
        /// No bit set: drive 0.</summary>
        private static byte FdvselToUnit(byte fdvsel)
        {
            for (byte unit = 0; unit < 4; unit++)
                if ((fdvsel & (1 << unit)) != 0)
                    return unit;
            return 0;
        }

        private void DamageMark(byte unit, byte track, byte sector, ErrorCode error)
        {
            for (int i = 0; i < MaxDamaged; i++)
            {
                if (!damaged[i].Used)
                {
                    damaged[i].Used = true;
                    damaged[i].Unit = unit;
                    damaged[i].Track = track;
                    damaged[i].Sector = sector;
                    damaged[i].Error = error;
                    return;
                }
            }
        }

        // ROM 0B1BH: sectors on a track for 128, 256 and 512 bytes in single density, and for 256, 512 and 1024 in double.
        private static ReadOnlySpan<byte> TrackSectors => [26, 15, 8];

        /// <summary>
        /// Sectors on a track, from the table the firmware uses (0A8DH-0AABH).
        /// </summary>
        private static uint SectorsPerTrack(int format)
        {
            int size = BitOperations.Log2(BytesPerSector(format) / SmallestSector);
            if ((format & FormatDoubleDensity) != 0) size--;
            return TrackSectors[Math.Clamp(size, 0, TrackSectors.Length - 1)]; // the two illegal formats are out of range
        }

        /// <summary>
        /// Logical sector to track, side, sector the way the firmware does it (0B4BH-0B72H): the
        /// logical number is divided by the sectors per track; with a double-sided format the
        /// quotient is halved and the bit shifted out is the side. So
        /// logical = (track * sides + side) * spt + (sector - 1).
        /// </summary>
        private static void LogicalToPhysical(uint logical, int format,
                                              out byte track, out byte side, out byte sector)
        {
            bool doubleSided = (format & FormatDoubleSided) != 0;
            uint spt = SectorsPerTrack(format);
            uint q = logical / spt;
            sector = (byte)(logical % spt + 1);
            side = doubleSided ? (byte)(q & 1) : (byte)0;
            track = (byte)(doubleSided ? (q >> 1) : q);
        }

        /// <summary>First logical sector in [first, first + count) of this unit that carries a
        /// damage mark, or -1; error gets the mark's code. Marks are recorded for side 0 only
        /// (the side a test 16/17/18 write lands on is not modelled).</summary>
        private int DamageFirst(byte unit, uint first, uint count, int format,
                                out ErrorCode error)
        {
            error = ErrorCode.TRANSFER_OK;
            for (uint logical = first; logical < first + count; logical++)
            {
                LogicalToPhysical(logical, format, out byte track, out byte side, out byte sector);
                if (side != 0)
                    continue;
                for (int i = 0; i < MaxDamaged; i++)
                {
                    if (damaged[i].Used && damaged[i].Unit == unit && damaged[i].Track == track &&
                        (damaged[i].Sector == 0 || damaged[i].Sector == sector))
                    {
                        error = damaged[i].Error;
                        return (int)logical;
                    }
                }
            }
            return -1;
        }

        /// <summary>Clear the marks of the sectors in [first, first + count) of this unit (a write
        /// rewrites the CRC). A whole-track mark is cleared when any sector of the track is
        /// written (simplification).</summary>
        private void DamageClear(byte unit, uint first, uint count, int format)
        {
            for (uint logical = first; logical < first + count; logical++)
            {
                LogicalToPhysical(logical, format, out byte track, out byte side, out byte sector);
                if (side != 0)
                    continue;
                for (int i = 0; i < MaxDamaged; i++)
                {
                    if (damaged[i].Used && damaged[i].Unit == unit && damaged[i].Track == track &&
                        (damaged[i].Sector == 0 || damaged[i].Sector == sector))
                    {
                        damaged[i].Used = false;
                    }
                }
            }
        }

        private void DamageClearUnit(byte unit)
        {
            for (int i = 0; i < MaxDamaged; i++)
                if (damaged[i].Unit == unit)
                    damaged[i].Used = false;
        }

        /// <summary>
        /// Test mode, modelled on the Z80 firmware ROM 34300G (test dispatcher at 1CDCH, jump
        /// table at 1CFBH, handlers 1D15H-1E0CH). The manual (ND-11.021.1 chapter 7) is used only
        /// where the ROM does the same thing; where they differ the ROM wins and the case says so.
        ///
        /// Entry (1CDCH-1CFAH): the test number is control word bits 9-15 ((CW &gt;&gt; 9) &amp; 7FH,
        /// port 54H shifted right once), DLO/DHI are cleared for EVERY test (1CE3H-1CE6H), then
        /// C = POL, B = POM, A = POH and the handler is jumped to. There is no range check in the
        /// ROM: numbers 26-127 index past the table into code bytes; the model logs them and finishes.
        ///
        /// Exit: every handler except test 1 (loops forever) and test 15 (jumps away) ends at
        /// 1D94H, OUT (57H),0 = NFINI: RFT set, no error bits. The firmware never looks at the
        /// interrupt enable bit; the interrupt on RFT with control word bit 1 set is card hardware
        /// (TestEnd).
        ///
        /// The data-out register (IOX +0) is written by tests 2, 3, 5, 6, 8, 11, 23 and 24 only
        /// (the complete list of OUT (54H)/(55H) in the ROM is at 0041H, 0045H, 01CAH, 01D0H,
        /// 071CH, 0721H, 1BF9H, 1BFBH, 1BFFH, 1CE4H, 1CE6H, 1D2BH, 1D2EH, 1D3DH, 1D40H). Tests 13,
        /// 14, 16, 17 and 18 do NOT write status word 1 there, although the manual (section 7.2)
        /// says they do.
        /// </summary>
        private void ExecuteTest(int test)
        {

            // Busy while the test runs; TestEnd clears it after the usual floppy delay.
            rsr1 |= StatusRegister1Bits.DeviceActive;
            rsr1 &= ~StatusRegister1Bits.ReadyForTransfer;
            SetInterruptBit(false);

            // 030EH-030FH: the host-command ISR clears the error code (2194H) for every control word.
            errorCode = ErrorCode.TRANSFER_OK;
            // 1CE3H-1CE6H: DHI = DLO = 0 before any test runs.
            dataOut = 0;

            uint pointer = Pointer24;
            int polPom = (int)(pointer & 0xFFFF);        // BC in the firmware
            byte poh = (byte)((pointer >> 16) & 0xFF);   // A in the firmware
            byte pol = (byte)(polPom & 0xFF);
            byte pom = (byte)(polPom >> 8);
            bool finishes = true;
            int idx;

            switch (test)
            {
                case 0: // 1D94H: NFINI only ("do nothing, set RFT")
                    break;

                case 1: // 1D15H: JR to itself with interrupts on; no NFINI, so RFT never comes from
                        // the handler. The NMI watchdog (0066H-0075H) ends it: (20AAH) counts down
                        // to 0 and the stub 1EB0H raises error 026 (hard class -> re-init, status
                        // word 1 to DLO/DHI and NFINI with the OR-of-errors bit, 1FA7H -> 06B3H).
                        // Until then the card is busy; a new control word or a device clear
                        // cancels the wait (see the write handler). TPE PROVOKE-ERRORS code 26
                        // relies on this.
                    finishes = false;
                    watchdogActive = true;
                    QueueIODelay(WatchdogTicks, TestWatchdog, 0);
                    break;

                case 2: // 1D2AH: DHI = POM, DLO = POL
                    dataOut = (ushort)polPom;
                    break;

                case 3: // 1D2EH: DLO = POH (DHI stays 0)
                    dataOut = poh;
                    break;

                case 4: // 1D32H: Z80 memory[POM:POL] = POH
                    idx = Z80RamIndex(polPom);
                    if (idx >= 0)
                        z80Ram[idx] = poh;
                    break;

                case 5: // 1D35H: DLO = Z80 memory[POM:POL] (ROM head, RAM window, else 0)
                    StageBootBlock(CurrentUnit);
                    dataOut = Z80ReadByte(polPom);
                    break;

                case 6: // 1D38H: DLO/DHI = (20AFH), set by the RAM probe at 02DCH-02E8H: it walks up
                        // from 2000H writing 55H and stops at the first byte that does not hold it,
                        // so the value is the first address ABOVE the RAM. ROM: data-out register,
                        // not POL/POM as the manual says (those are input ports). The real card's
                        // RAM size is not known here; the modelled window gives 6000H.
                    dataOut = Z80RamBase + Z80RamSize;
                    break;

                case 7: // 1D44H: OUT (POL),POM. The Z80 I/O ports (CTC, AM9517, FD1797, display,
                        // ...) are not modelled, so the write has no effect here.
                    break;

                case 8: // 1D48H: DLO = IN (POL). No Z80 ports in the model: reads as 0.
                    dataOut = 0;
                    break;

                case 9:  // 1D4CH: Z80 -> ND-100, 128 bytes (047AH)
                case 10: // 1D54H: ND-100 -> Z80, 128 bytes (0474H)
                {
                    // Block address from 1E78H-1E83H: 2000H + (POH >> 1) * 100H + (POH even ? 80H : 0).
                    // That is the manual's 2000H + 80H * (POH - 1) for odd POH only; for even POH
                    // the ROM address is 100H higher. ND-100 word address = POM:POL, bits 16-23
                    // forced 0 (1E84H). The DMA flag is not checked afterwards (1D52H/1D5AH): a
                    // failure is silent.
                    StageBootBlock(CurrentUnit);
                    int z80Address = Z80RamBase + ((poh >> 1) << 8) + ((poh & 1) != 0 ? 0 : 0x80);
                    CopyZ80Nd100((uint)polPom, z80Address, TestBlockBytes, test == 9);
                    break;
                }

                case 11: // 1D5CH: compare the 128 bytes at POM:POL with the 128 bytes at POM:POL + 80H.
                {
                    // The firmware feeds the second block to the compare hardware by AM9517
                    // channel 3 and LDIRs the first block to F000H; on a mismatch the LDIR is
                    // interrupted and DHI:DLO = BC = the LDIR count left (1D79H -> 1D2AH), 0 when
                    // all 128 bytes matched. LDIR decrements BC after each byte, so the earliest
                    // the interrupt can be taken is after the mismatching byte itself has gone
                    // through: count left = 127 - index of the first mismatch (inferred from the
                    // LDIR semantics; the ROM's abort path is an open point in the firmware
                    // report). A mismatch only in the last byte therefore reads 0.
                    StageBootBlock(CurrentUnit);
                    idx = Z80RamIndex(polPom);
                    dataOut = 0;
                    if (idx >= 0 && idx + 2 * TestBlockBytes <= Z80RamSize)
                    {
                        for (int i = 0; i < TestBlockBytes; i++)
                        {
                            if (z80Ram[idx + i] != z80Ram[idx + TestBlockBytes + i])
                            {
                                dataOut = (ushort)(TestBlockBytes - 1 - i);
                                break;
                            }
                        }
                    }
                    break;
                }

                case 12: // 1D7BH: display counts 0-9. No display in this model.
                    break;

                case 13: // 1D9AH: ND-100 -> Z80 (0474H) with the parameter field from 1E1AH
                case 14: // 1DA2H: Z80 -> ND-100 (047AH), same field
                {
                    // 1E1AH: 3 ND-100 words are DMAed from the full 24-bit pointer POH:POM:POL (a
                    // word address) to Z80 209EH-20A3H: +0 ND-100 address (bits 16-23 forced 0 at
                    // 1E2BH), +1 Z80 address, +2 byte count; each word high byte first. The data
                    // then goes directly between that Z80 address and ND-100 memory; the 2200H
                    // buffer is not involved unless the field points into it. A count of 0 is
                    // 65536 bytes (DEC DE wraps at 07DBH). A DMA failure is recorded in Z80 RAM
                    // only (error 040/042, class 0) and the test still ends with NFINI = 0:
                    // silent for the ND-100.
                    StageBootBlock(CurrentUnit);
                    ushort ndAddress = (ushort)DMARead(pointer);
                    ushort z80Address = (ushort)DMARead(pointer + 1);
                    int byteCount = (ushort)DMARead(pointer + 2);
                    if (byteCount == 0)
                        byteCount = 0x10000;
                    CopyZ80Nd100(ndAddress, z80Address, byteCount, test == 14);
                    break; // DLO/DHI stay 0 (ROM); the manual's "status word 1 to data-out" is not done
                }

                case 15: // 1DAFH: PUSH BC / RET = jump to Z80 address POM:POL. No Z80 CPU in the model.
                {
                    // One case is known from the ROM: an FFH opcode is RST 38H, and 0038H jumps
                    // to the stub 1EAEH = error 025 "microprogram out of range" (hard class:
                    // re-init, status word 1 to DLO/DHI, NFINI with the OR-of-errors bit). Memory
                    // that does not exist reads FFH on the Z80 bus (manual section 3.10), so a
                    // jump outside the modelled RAM and ROM head is treated the same. TPE
                    // PROVOKE-ERRORS code 25 writes FFH at 2A00H with test 4 and then starts it
                    // with test 15. Any other target cannot be run here.
                    bool outside = polPom >= Z80RomHead.Length && Z80RamIndex(polPom) < 0;
                    if (outside || Z80ReadByte(polPom) == 0xFF)
                    {
                        finishes = false;
                        QueueIODelay(IODELAY_FLOPPY, TestErrorEnd, (int)ErrorCode.MICROPROGRAM_OUT_OF_RANGE);
                    }
                    else
                    {
                    }
                    break;
                }

                case 16: // 1DB1H: select drive POH (1E4EH), seek track POM, sector register = POL,
                         // write sector (ACH) and clear the FD1797 in the middle of it -> CRC error
                         // on that sector.
                    DamageMark(FdvselToUnit(poh), pom, pol, ErrorCode.CRC_ERROR);
                    break;

                case 17: // 1DC0H: write track (F0H) on track POM, run to completion -> whole track
                         // destroyed; a later read or check reports 07 track not found.
                    DamageMark(FdvselToUnit(poh), pom, 0, ErrorCode.TRACK_NOT_FOUND);
                    break;

                case 18: // 1DCDH: write track (F0H) on track POM, delay (004BH, B = 14H), then clear
                         // the FD1797 -> the write stops after about one sector. Which physical
                         // sector that is depends on the index hole and the delay; the first
                         // sector of the track is marked (inferred). A later read or check
                         // reports 06 sector not found.
                    DamageMark(FdvselToUnit(poh), pom, 1, ErrorCode.SECTOR_NOT_FOUND);
                    break;

                case 19: // 1DDEH: POH times OUT (74H),0FH / delay / OUT (74H),0 (tap-tap on the
                         // drive selects). Nothing to observe from the ND-100.
                case 20: // 1DF6H: RST 20H with C = 17H, stops CTC channel 7 (display timer).
                case 21: // 1DFBH: I = 0, OUT (10H),76H: interrupt vector base to the PROM table at 0076H.
                    break;

                case 22: // 1E07H: SP = POM:POL, then 1D94H pops the saved registers from the new stack.
                    z80StackPointer = (ushort)polPom;
                    break;

                case 23: // 1D24H: HL = SP; DHI = high byte, DLO = low byte of SP. ROM: data-out
                         // register, the manual does not say where it goes.
                    dataOut = z80StackPointer;
                    break;

                case 24: // 1D17H: OUT (73H) = POH (FD1797 data register), OUT (70H) = POL (command),
                         // wait for the chip (1075H), then DHI = track register (IN 71H), DLO = status.
                {
                    // There is no FD1797 in the model. The type I commands that change the track
                    // register are applied to the track the device keeps (fdcTrack); the status
                    // byte is built from that (type I layout: bit 2 track 0, bit 6 write protect,
                    // bit 7 not ready; inferred from the WD1797 data sheet, not from the ROM).
                    // Other commands: status 0.
                    byte fdcStatus = 0;
                    if ((pol & 0x80) == 0)
                    {
                        switch (pol >> 4)
                        {
                            case 0x0: // restore
                                fdcTrack = 0;
                                break;
                            case 0x1: // seek: track register = data register
                                fdcTrack = poh;
                                break;
                            case 0x4: // step in, bit 4 = update track register
                            case 0x5:
                                if ((pol & 0x10) != 0 && fdcTrack < 0xFF)
                                    fdcTrack++;
                                break;
                            case 0x6: // step out
                            case 0x7:
                                if ((pol & 0x10) != 0 && fdcTrack > 0)
                                    fdcTrack--;
                                break;
                            default: // step (0x2X/0x3X): direction not kept, no change
                                break;
                        }
                        if (fdcTrack == 0)
                            fdcStatus |= 0x04;
                        byte unit = CurrentUnit;
                        if (IsDeviceReadOnly(unit))
                            fdcStatus |= 0x40;
                        if (GetDeviceFileLength(unit) == 0)
                            fdcStatus |= 0x80;
                    }
                    dataOut = (ushort)((fdcTrack << 8) | fdcStatus);
                    break;
                }

                case 25: // 1E0CH: (20AEH) = FFH, disables the idle RAM self-test. Not modelled.
                    break;

                default: // No range check in the ROM (1CF0H-1CFAH): the jump goes into code bytes.
                    break;
            }

            if (finishes)
                QueueIODelay(IODELAY_FLOPPY, TestEnd, test);
        }

        /// <summary>
        /// A test ended in a hard-class error (RST 08H with class 80H -> 1EF8H -> 1FA7H: re-init and
        /// the completion routine 06B3H): status word 1 with the error code goes to DLO/DHI, NFINI
        /// sets RFT with the OR-of-errors bit. Used for error 025 (test 15 into FFH) and 026 (test
        /// 1 watchdog). The interrupt is raised here.
        /// </summary>
        private void TestErrorEnd(int error)
        {
            errorCode = (ErrorCode)error;
            rsr1 &= ~StatusRegister1Bits.DeviceActive;
            rsr1 |= StatusRegister1Bits.ReadyForTransfer;
            dataOut = CalculateStatusWord1();
            RefreshInterrupt();
        }

        /// <summary>The watchdog of test 1 has run out.</summary>
        private void TestWatchdog(int unused)
        {
            if (!watchdogActive) return; // cancelled by a later control word or a device clear
            watchdogActive = false;
            TestErrorEnd((int)ErrorCode.TIMEOUT);
        }

        /// <summary>
        /// A test has finished (1D94H NFINI): controller idle, ready for transfer, interrupt if
        /// control word bit 1 is set. Nothing is written to the data-out register here (see
        /// ExecuteTest: the ROM does not write status word 1 for tests 13, 14, 16, 17, 18).
        /// </summary>
        private void TestEnd(int test)
        {
            rsr1 &= ~StatusRegister1Bits.DeviceActive;
            rsr1 |= StatusRegister1Bits.ReadyForTransfer;
            RefreshInterrupt();
        }
    }
}
