//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;

namespace ND100MicroCpu.Core.NDBus
{
    // The commands of the card (ND-11.021.1 chapters 3 and 4). The command block, by word:
    //
    //   +0 command word: bits 0-5 function, 6-7 drive, 8-13 format, 14-15 drive to copy to
    //   +1 disk address: logical sector number, track 0 / side 0 / sector 1 is 0
    //   +2 memory address bits 23-16        +3 memory address bits 15-0
    //   +4 bit 15: 1 = word count, 0 = sector count; bits 7-0: count bits 23-16
    //   +5 count bits 15-0
    // written back by the card when the command ends:
    //   +6 status word 1, with the error code in bits 9-14
    //   +7 status word 2: bits 0-3 format found on the diskette, bits 8-9 the drive
    //   +8, +9 last memory address          +10, +11 remaining words
    public sealed partial class NdFloppyDma
    {
        // ---- Formats: the four low bits of the format field ----
        private const int FormatUnknown = -1;
        private const int FormatDoubleSided = 1 << 2;
        private const int FormatSingleDensity512 = 0;   // format 0, IBM SYS-32-II: 77 tracks of 8 sectors, one side
        private const int FormatIbm128 = 2;             // format 2, IBM 3740: 77 tracks of 26 sectors, one side
        private const int FormatDoubleDensity1024 = 15; // format 17 octal: 77 tracks of 8 sectors, two sides

        private const int SmallestSector = 128;
        private const int Ibm3740Bytes = 77 * 26 * 128;            // 256256
        private const int SingleDensityBytes = 77 * 8 * 512;       // 315392
        private const int DoubleDensityBytes = 77 * 2 * 8 * 1024;  // 1261568

        // Images hold up to three tracks more than the format has, and copies of damaged diskettes end early.
        private const int LargestSingleDensity = 80 * 8 * 512;
        private const int SmallestDoubleDensity = 72 * 2 * 8 * 1024;
        private const int LargestDoubleDensity = 80 * 2 * 8 * 1024;

        /// <summary>
        /// Deleted-record marks for each drive, one for each sector. An image has no room for them, so they live
        /// here until another diskette is put in.
        /// </summary>
        private readonly bool[]?[] deletedSectors = new bool[]?[DriveCount];

        /// <summary>
        /// The format of a diskette. An image holds only the data of the sectors, so its size has to tell.
        /// </summary>
        /// <param name="bytes">
        /// Size of the image.
        /// </param>
        /// <returns>
        /// The four format bits, or -1 for a size that fits none of the formats known here.
        /// </returns>
        internal static int FormatOfImage(long bytes)
        {
            if (bytes == Ibm3740Bytes) return FormatIbm128;
            if (bytes > 0 && bytes <= LargestSingleDensity) return FormatSingleDensity512;
            if (bytes >= SmallestDoubleDensity && bytes <= LargestDoubleDensity) return FormatDoubleDensity1024;
            return FormatUnknown;
        }

        /// <summary>
        /// Whether the card can read an image of this size.
        /// </summary>
        /// <param name="bytes">
        /// Size of the image.
        /// </param>
        /// <returns>
        /// False when the size fits none of the formats of the card.
        /// </returns>
        public static bool CanReadImage(long bytes) => bytes % SmallestSector == 0 && FormatOfImage(bytes) != FormatUnknown;

        /// <summary>
        /// Compares the format in the command with the one on the diskette (ND-11.021.1 section 3.10).
        /// </summary>
        private static ErrorCode CheckFormat(int asked, int found)
        {
            if (asked == 3 || asked == 7 || asked == 10 || asked == 14) return ErrorCode.ILLEGAL_FORMAT;
            if (found == FormatUnknown) return ErrorCode.FORMAT_NOT_FOUND;
            if (asked == found) return ErrorCode.TRANSFER_OK;
            if ((asked & ~FormatDoubleSided) != (found & ~FormatDoubleSided)) return ErrorCode.FORMAT_MISMATCH;
            return (asked & FormatDoubleSided) != 0 ? ErrorCode.SINGLE_SIDED_DISKETTE : ErrorCode.DOUBLE_SIDED_DISKETTE;
        }

        /// <summary>
        /// Fetches the command block and carries the command out. The data moves at once; the status block, READY
        /// and the interrupt follow when the delay is over.
        /// </summary>
        private void ExecuteFloppyGo()
        {
            uint blockAddress = Pointer24;
            int commandWord = DMARead(blockAddress);
            uint diskAddress = (uint)DMARead(blockAddress + 1);
            uint memAddress = (uint)(((DMARead(blockAddress + 2) & 0xFF) << 16) | DMARead(blockAddress + 3));
            int options = DMARead(blockAddress + 4);
            uint wordsLeft = (uint)(((options & 0xFF) << 16) | DMARead(blockAddress + 5));

            command = (FloppyFunction)(commandWord & 0x3F);
            selectedDrive = (commandWord >> 6) & 3;
            byte unit = (byte)selectedDrive;
            int askedFormat = (commandWord >> 8) & 0x0F;
            uint bytesPerSector = BytesPerSector(askedFormat);
            bool doubleSided = (askedFormat & FormatDoubleSided) != 0;

            // Bit 15 off: the count is a number of sectors.
            if ((options & 0x8000) == 0) wordsLeft *= bytesPerSector >> 1;
            uint sectorCount = ((wordsLeft * 2) + bytesPerSector - 1) / bytesPerSector;
            uint position = diskAddress * bytesPerSector;

            errorCode = ErrorCode.TRANSFER_OK;
            rsr1 &= ~(StatusRegister1Bits.ReadyForTransfer | StatusRegister1Bits.DeletedRecord);
            RefreshInterrupt();

            ushort status2 = (ushort)(unit << 8);
            int foundFormat = FormatOfImage(GetDeviceFileLength(unit));

            if (!IsDeviceAttached(unit))
            {
                errorCode = ErrorCode.DRIVE_NOT_READY;
            }
            else if (IsWriteCommand(command) && IsDeviceReadOnly(unit))
            {
                // A write to a protected diskette ends before any data is written: the firmware reads
                // FD1797 status bit 6 and reports through 1EA2H.
                errorCode = ErrorCode.WRITE_PROTECTED;
            }
            else if (NeedsFormat(command))
            {
                errorCode = CheckFormat(askedFormat, foundFormat);
                // Start track check (ROM 0B4BH-0B85H): the logical sector is split into track/side
                // and a track >= 77 (>= 153 with control word bit 12, 96 TPI) is error 030.
                LogicalToPhysical(diskAddress, bytesPerSector, doubleSided, out byte startTrack, out _, out _);
                int trackLimit = (lastControlWord & (1 << 12)) != 0 ? 153 : 77;
                if (errorCode == ErrorCode.FORMAT_MISMATCH) status2 |= (ushort)foundFormat;
                else if (errorCode == ErrorCode.TRANSFER_OK && startTrack >= trackLimit) errorCode = ErrorCode.TRACK_OUT_OF_RANGE;
            }

            if (errorCode == ErrorCode.TRANSFER_OK)
            {
                switch (command)
                {
                    case FloppyFunction.ReadData:
                    case FloppyFunction.ReadDeletedRecord:
                        ReadSectors(unit, position, diskAddress, sectorCount, bytesPerSector, doubleSided, ref memAddress, ref wordsLeft);
                        break;

                    case FloppyFunction.WriteData:
                    case FloppyFunction.WriteDeletedRecord:
                        WriteSectors(unit, position, diskAddress, sectorCount, bytesPerSector, doubleSided, ref memAddress, ref wordsLeft);
                        break;

                    case FloppyFunction.FindEOF:
                        // Reads into the card only; bit 5 of status word 1 tells whether a deleted record was hit.
                        CheckSectors(unit, position, diskAddress, sectorCount, bytesPerSector, doubleSided, ref memAddress);
                        if (AnyDeleted(unit, diskAddress, sectorCount)) rsr1 |= StatusRegister1Bits.DeletedRecord;
                        break;

                    case FloppyFunction.WriteEOF:
                        // The sector is read into the card and written back as a deleted record.
                        CheckSectors(unit, position, diskAddress, 1, bytesPerSector, doubleSided, ref memAddress);
                        if (errorCode == ErrorCode.TRANSFER_OK) MarkDeleted(unit, diskAddress, 1, true);
                        break;

                    case FloppyFunction.CheckFloppy:
                        CheckSectors(unit, position, diskAddress, sectorCount, bytesPerSector, doubleSided, ref memAddress);
                        break;

                    case FloppyFunction.ReadFormat:
                        // Status word 2: bits 0-1 bytes in a sector (512, 256, 128, 1024), bit 2 double
                        // sided, bit 3 double density.
                        if (foundFormat == FormatUnknown) errorCode = ErrorCode.FORMAT_NOT_FOUND;
                        else status2 |= (ushort)foundFormat;
                        break;

                    case FloppyFunction.ReadExtendedStatus:
                        ReadExtendedStatus(status2, ref memAddress, ref wordsLeft);
                        break;

                    case FloppyFunction.CopyFloppy:
                        CopyDiskette(unit, (byte)((commandWord >> 14) & 3), foundFormat);
                        break;

                    case FloppyFunction.FormatFloppy:
                    case FloppyFunction.FormatTrack:
                        // What the card writes into the sectors it makes is in the ROM and is not known here.
                        // Saying "done" with the old files still there would be a lie, so the command fails
                        // with the code for a diskette that cannot be formatted. The marks of the tests 16-18
                        // go, because the tracks would have been written again.
                        if (command == FloppyFunction.FormatFloppy) DamageClearUnit(unit);
                        else DamageClear(unit, diskAddress, SectorsPerTrack(bytesPerSector), bytesPerSector, doubleSided);
                        errorCode = ErrorCode.DISKETTE_DEFECT;
                        break;

                    case FloppyFunction.IdentifyFloppy:
                        // Ends with READY like any other command; what it reports is not known here.
                        break;

                    default:
                        // A function code the firmware does not know is answered with error 043
                        // "illegal command" (ND-11.021.1 section 3.9; TPE PROVOKE-ERRORS code 43
                        // sends 072 octal). The firmware acknowledges even rejected commands (03E3H).
                        errorCode = ErrorCode.ILLEGAL_COMMAND;
                        break;
                }
            }

            DMAWrite(blockAddress + 6, CalculateStatusWord1());
            DMAWrite(blockAddress + 7, status2);
            DMAWrite(blockAddress + 8, (ushort)((memAddress >> 16) & 0xFF));
            DMAWrite(blockAddress + 9, (ushort)memAddress);
            DMAWrite(blockAddress + 10, (ushort)((wordsLeft >> 16) & 0xFF));
            DMAWrite(blockAddress + 11, (ushort)wordsLeft);
            QueueIODelay(IODELAY_FLOPPY, CommandEnd, (int)blockAddress);
        }

        private static uint BytesPerSector(int format)
        {
            switch (format & 3)
            {
                case 1: return 256;
                case 2: return 128;
                case 3: return 1024;
                default: return 512;
            }
        }

        private static bool IsWriteCommand(FloppyFunction function) =>
            function == FloppyFunction.WriteData || function == FloppyFunction.WriteEOF
            || function == FloppyFunction.WriteDeletedRecord || function == FloppyFunction.FormatFloppy
            || function == FloppyFunction.FormatTrack;

        // Commands that look for sectors on the diskette; the format in the command must be the one it has.
        private static bool NeedsFormat(FloppyFunction function) =>
            function == FloppyFunction.ReadData || function == FloppyFunction.WriteData
            || function == FloppyFunction.FindEOF || function == FloppyFunction.WriteEOF
            || function == FloppyFunction.ReadDeletedRecord || function == FloppyFunction.WriteDeletedRecord
            || function == FloppyFunction.CheckFloppy;

        private void ReadSectors(byte unit, uint position, uint first, uint count, uint bytesPerSector, bool doubleSided, ref uint memAddress, ref uint wordsLeft)
        {
            // A sector damaged by test 16, 17 or 18 fails with the code of its mark. The real controller stops
            // at the failing sector; the model transfers nothing.
            if (DamageFirst(unit, first, count, bytesPerSector, doubleSided, out ErrorCode damage) >= 0)
            {
                errorCode = damage;
                return;
            }

            byte[]? block = ReadBlockFromStorage(unit, position, (int)(wordsLeft * 2));
            if (block == null)
            {
                errorCode = ErrorCode.SECTOR_NOT_FOUND; // the image ends before these sectors
                return;
            }

            for (int i = 0; wordsLeft > 0; i += 2)
            {
                DMAWrite(memAddress++, (ushort)((block[i] << 8) | block[i + 1])); // big-endian on disk
                wordsLeft--;
            }

            if (AnyDeleted(unit, first, count))
            {
                rsr1 |= StatusRegister1Bits.DeletedRecord;
                // Error 17 is for a deleted record nobody asked for.
                if (command != FloppyFunction.ReadDeletedRecord) errorCode = ErrorCode.DELETED_RECORD;
            }
        }

        private void WriteSectors(byte unit, uint position, uint first, uint count, uint bytesPerSector, bool doubleSided, ref uint memAddress, ref uint wordsLeft)
        {
            uint byteCount = wordsLeft * 2;
            if (position + byteCount > GetDeviceFileLength(unit))
            {
                errorCode = ErrorCode.SECTOR_NOT_FOUND;
                return;
            }

            byte[] block = new byte[byteCount];
            for (int i = 0; wordsLeft > 0; i += 2)
            {
                int data = DMARead(memAddress++);
                block[i] = (byte)(data >> 8);
                block[i + 1] = (byte)data;
                wordsLeft--;
            }

            WriteBlockToStorage(unit, position, block);
            // Rewritten sectors get a fresh CRC: test 16-18 marks are gone.
            DamageClear(unit, first, count, bytesPerSector, doubleSided);
            MarkDeleted(unit, first, count, command == FloppyFunction.WriteDeletedRecord);
        }

        /// <summary>
        /// Reads sectors into the card only. The first bad one ends the command, and LAST MEMADDR tells where it is:
        /// bit 15 side, bits 14-8 track, bits 7-0 sector.
        /// </summary>
        private void CheckSectors(byte unit, uint position, uint first, uint count, uint bytesPerSector, bool doubleSided, ref uint memAddress)
        {
            int bad = DamageFirst(unit, first, count, bytesPerSector, doubleSided, out ErrorCode damage);
            if (bad < 0 && position + (count * bytesPerSector) > GetDeviceFileLength(unit))
            {
                bad = (int)Math.Max(first, GetDeviceFileLength(unit) / bytesPerSector);
                damage = ErrorCode.SECTOR_NOT_FOUND;
            }

            OnDriveUsed?.Invoke(unit);
            if (bad < 0) return;

            LogicalToPhysical((uint)bad, bytesPerSector, doubleSided, out byte track, out byte side, out byte sector);
            errorCode = damage;
            memAddress = ((uint)side << 15) | ((uint)track << 8) | sector;
        }

        /// <summary>
        /// Firmware 03F8H-0462H builds this block at Z80 2200H and moves it to memory like a read:
        ///  +0 board number (0C28H = 3112 when port 77H bit 7 is set, else 0C22H = 3106)
        ///  +1 sub version : micro program version = 0006H (version 6 = "G" in 34300G)
        ///  +2 buffer start 2200H, +3 (20B1H) = RAM size found by the probe (top - 2000H)
        ///  +4..+11 Z80 IX, AF, BC, DE, HL, SP, PC, IY copied from the save area 2184H
        ///  +12..+17 status 1, status 2, last address hi/lo, remaining words hi/lo (2178H)
        ///  +18..+20 streamer status bytes 0-5 (2164H), +21..+22 two words from 2174H
        /// The word count is the command block count; 0 or more than 22 becomes 23 (044BH-045EH). The register and
        /// status save areas are not known here: those words are 0 except status 1 and 2. The TPE FLOPPY-STREA
        /// program names the card from it.
        /// </summary>
        private void ReadExtendedStatus(ushort status2, ref uint memAddress, ref uint wordsLeft)
        {
            Span<ushort> words = stackalloc ushort[ExtStatusWords];
            words[0] = BoardNumber;
            words[1] = MicroprogramVersion;
            words[2] = Z80StagingBuffer;
            words[3] = Z80RamSize;
            words[12] = CalculateStatusWord1();
            words[13] = status2;
            int count = wordsLeft == 0 || wordsLeft >= ExtStatusWords ? ExtStatusWords : (int)wordsLeft;
            for (int i = 0; i < count; i++) DMAWrite(memAddress++, words[i]);
            wordsLeft = 0;
        }

        /// <summary>
        /// Copies the whole diskette to another drive.
        /// </summary>
        private void CopyDiskette(byte from, byte to, int format)
        {
            if (!IsDeviceAttached(to)) errorCode = ErrorCode.DRIVE_NOT_READY;
            else if (IsDeviceReadOnly(to)) errorCode = ErrorCode.WRITE_PROTECTED;
            else if (format == FormatUnknown) errorCode = ErrorCode.FORMAT_NOT_FOUND;
            else if (FormatOfImage(GetDeviceFileLength(to)) != format) errorCode = ErrorCode.FORMAT_MISMATCH;
            if (errorCode != ErrorCode.TRANSFER_OK) return;

            int length = (int)Math.Min(GetDeviceFileLength(from), GetDeviceFileLength(to));
            byte[]? all = ReadBlockFromStorage(from, 0, length);
            if (all == null)
            {
                errorCode = ErrorCode.SECTOR_NOT_FOUND;
                return;
            }

            WriteBlockToStorage(to, 0, all);
            DamageClearUnit(to);
            deletedSectors[to] = (bool[]?)deletedSectors[from]?.Clone();
        }

        private bool AnyDeleted(byte unit, uint first, uint count)
        {
            bool[]? marks = deletedSectors[unit];
            if (marks == null) return false;
            for (uint i = first; i < first + count && i < marks.Length; i++)
            {
                if (marks[i]) return true;
            }

            return false;
        }

        private void MarkDeleted(byte unit, uint first, uint count, bool deleted)
        {
            bool[]? marks = deletedSectors[unit];
            if (marks == null)
            {
                if (!deleted) return;
                marks = new bool[77 * 26 * 2]; // the most sectors a format has
                deletedSectors[unit] = marks;
            }

            for (uint i = first; i < first + count && i < marks.Length; i++) marks[i] = deleted;
        }

        /// <summary>
        /// The tape side of the card. No tape drive is modelled, so every command ends with "no cartridge".
        /// </summary>
        private void ExecuteStreamerGo()
        {
            uint blockAddress = Pointer24;
            errorCode = ErrorCode.NO_CARTRIDGE;
            DMAWrite(blockAddress + 6, CalculateStatusWord1());
            DMAWrite(blockAddress + 7, 0);
            QueueIODelay(IODELAY_FLOPPY, CommandEnd, (int)blockAddress);
        }

        private void CommandEnd(int blockAddress)
        {
            rsr1 &= ~StatusRegister1Bits.DeviceActive;
            rsr1 |= StatusRegister1Bits.ReadyForTransfer;

            // Command completion (ROM 06B3H): after the status block the firmware writes the error code to DHI
            // (071CH) and the low status byte to DLO (0721H), so IOX +0 reads status word 1 after every command.
            // TPE FLOPPY-STREA reads it there.
            dataOut = CalculateStatusWord1();
            DMAWrite((uint)blockAddress + 6, dataOut);
            RefreshInterrupt();
        }

        private void AutoLoadEnd(int drive)
        {
            rsr1 &= ~StatusRegister1Bits.DeviceActive;
            rsr1 |= StatusRegister1Bits.ReadyForTransfer;

            // A failed load shows in the hardware status word so the LOAD micro code sees it: bit 4 (OR of
            // errors) and bit 7 (hard error). The number itself goes to the data register only.
            if (errorCode != ErrorCode.TRANSFER_OK) rsr1 |= StatusRegister1Bits.InclusiveOrReg2 | StatusRegister1Bits.HardError;

            dataOut = CalculateStatusWord1();
            RefreshInterrupt();
        }
    }
}
