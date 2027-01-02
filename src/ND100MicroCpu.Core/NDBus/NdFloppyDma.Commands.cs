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
        private const int FormatDoubleDensity = 1 << 3;
        private const int FormatSingleDensity512 = 0;   // format 0, IBM SYS-32-II: 77 tracks of 8 sectors, one side
        private const int FormatIbm128 = 2;             // format 2, IBM 3740: 77 tracks of 26 sectors, one side
        private const int FormatDoubleDensity1024 = 15; // format 17 octal: 77 tracks of 8 sectors, two sides

        private const int SmallestSector = 128;
        private const int Tracks = 77;

        // What the card writes in the data of the sectors when it formats (the track images at ROM 12B4H and 12E9H).
        private const byte FillingSingleDensity = 0xE5;
        private const byte FillingDoubleDensity = 0x40;
        private const int Ibm3740Bytes = 77 * 26 * 128;            // 256256
        private const int SingleDensityBytes = 77 * 8 * 512;       // 315392
        private const int DoubleDensityBytes = 77 * 2 * 8 * 1024;  // 1261568

        // Images hold up to three tracks more than the format has, and copies of damaged diskettes end early.
        private const int LargestSingleDensity = 80 * 8 * 512;
        private const int SmallestDoubleDensity = 72 * 2 * 8 * 1024;
        private const int LargestDoubleDensity = 80 * 2 * 8 * 1024;

        private const int MarksPerTrack = 32;  // places for the sectors of one side of one track; 26 is the most

        /// <summary>
        /// Deleted-record marks for each drive, one for each sector of each side of each track. An image has no room
        /// for them, so they live here until another diskette is put in.
        /// </summary>
        private readonly bool[]?[] deletedSectors = new bool[]?[DriveCount];

        /// <summary>
        /// The format a program has given the diskette in each drive, or -1 when the size of the image has to tell.
        /// Several formats have the same size, so the card remembers the one it made until the diskette is changed.
        /// </summary>
        private readonly int[] formatGiven = [FormatUnknown, FormatUnknown, FormatUnknown, FormatUnknown];

        /// <summary>
        /// Tracks that were formatted in another way than the diskette they are on.
        /// </summary>
        private readonly FloppyTracks ownTracks = new FloppyTracks(DriveCount);

        /// <summary>
        /// Words 0 to 5 of the status block of the last command; "read extended status" gives them (ROM 085FH).
        /// </summary>
        private readonly ushort[] lastStatusBlock = new ushort[6];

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

        private int FormatInDrive(byte unit) =>
            formatGiven[unit] != FormatUnknown ? formatGiven[unit] : FormatOfImage(GetDeviceFileLength(unit));

        // The format of the track under the head. The firmware reads it from the track it stands on, when a program asks for
        // it (ROM 0F49H) and when it does not find a sector (0E89H-0EA2H).
        private int FormatOfTrack(byte unit, byte track, byte side)
        {
            int own = ownTracks.FormatOf(unit, track, side);
            return own != FloppyTracks.InImage ? own : FormatInDrive(unit);
        }

        // No diskette is written in single density with 1024 bytes in a sector or in double density with 128.
        private static bool IsIllegalFormat(int format) => format == 3 || format == 7 || format == 10 || format == 14;

        /// <summary>
        /// Compares the format in the command with the one on the diskette (ND-11.021.1 section 3.10).
        /// </summary>
        private static ErrorCode CheckFormat(int asked, int found)
        {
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
            _busError = false;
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

            // Bit 15 off: the count is a number of sectors.
            if ((options & 0x8000) == 0) wordsLeft *= bytesPerSector >> 1;
            uint sectorCount = ((wordsLeft * 2) + bytesPerSector - 1) / bytesPerSector;

            errorCode = ErrorCode.TRANSFER_OK;
            rsr1 &= ~(StatusRegister1Bits.ReadyForTransfer | StatusRegister1Bits.DeletedRecord | StatusRegister1Bits.HardError);
            RefreshInterrupt();

            ushort status2 = (ushort)(unit << 8);
            LogicalToPhysical(diskAddress, askedFormat, out byte startTrack, out byte startSide, out _);
            int foundFormat = startTrack < TrackLimit ? FormatOfTrack(unit, startTrack, startSide) : FormatInDrive(unit);
            errorCode = _busError ? ErrorCode.BUS_ERROR_COMMAND_FETCH : CheckCommand(unit, askedFormat, foundFormat, diskAddress);
            if (errorCode == ErrorCode.FORMAT_MISMATCH) status2 |= (ushort)foundFormat;

            if (errorCode == ErrorCode.TRANSFER_OK)
            {
                switch (command)
                {
                    case FloppyFunction.ReadData:
                    case FloppyFunction.ReadDeletedRecord:
                        ReadSectors(unit, diskAddress, sectorCount, bytesPerSector, askedFormat, ref memAddress, ref wordsLeft);
                        break;

                    case FloppyFunction.WriteData:
                    case FloppyFunction.WriteDeletedRecord:
                        WriteSectors(unit, diskAddress, sectorCount, bytesPerSector, askedFormat, ref memAddress, ref wordsLeft);
                        break;

                    case FloppyFunction.FindEOF:
                        // Reads into the card only; bit 5 of status word 1 tells whether a deleted record was hit.
                        CheckSectors(unit, diskAddress, sectorCount, askedFormat, ref memAddress);
                        if (AnyDeleted(unit, diskAddress, sectorCount, askedFormat)) rsr1 |= StatusRegister1Bits.DeletedRecord;
                        break;

                    case FloppyFunction.WriteEOF:
                        // The sector is read into the card and written back as a deleted record.
                        CheckSectors(unit, diskAddress, 1, askedFormat, ref memAddress);
                        if (errorCode == ErrorCode.TRANSFER_OK) MarkDeleted(unit, diskAddress, 1, askedFormat, true);
                        break;

                    case FloppyFunction.CheckFloppy:
                        CheckSectors(unit, diskAddress, sectorCount, askedFormat, ref memAddress);
                        break;

                    case FloppyFunction.ReadFormat:
                        // Status word 2: bits 0-1 bytes in a sector (512, 256, 128, 1024), bit 2 double
                        // sided, bit 3 double density.
                        if (foundFormat == FormatUnknown) errorCode = ErrorCode.FORMAT_NOT_FOUND;
                        else status2 |= (ushort)foundFormat;
                        break;

                    case FloppyFunction.ReadExtendedStatus:
                        ReadExtendedStatus(memAddress, wordsLeft);
                        break;

                    case FloppyFunction.CopyFloppy:
                        CopyDiskette(unit, (byte)((commandWord >> 14) & 3));
                        break;

                    case FloppyFunction.FormatFloppy:
                        FormatDiskette(unit, askedFormat);
                        break;

                    case FloppyFunction.FormatTrack:
                        FormatOneTrack(unit, askedFormat, diskAddress);
                        break;
                }
            }

            WriteStatusBlock(blockAddress, status2, memAddress, wordsLeft);
            QueueIODelay(IODELAY_FLOPPY, CommandEnd, (int)blockAddress);
        }

        private void WriteStatusBlock(uint blockAddress, ushort status2, uint memAddress, uint wordsLeft)
        {
            lastStatusBlock[0] = CalculateStatusWord1();
            lastStatusBlock[1] = status2;
            lastStatusBlock[2] = (ushort)((memAddress >> 16) & 0xFF);
            lastStatusBlock[3] = (ushort)memAddress;
            lastStatusBlock[4] = (ushort)((wordsLeft >> 16) & 0xFF);
            lastStatusBlock[5] = (ushort)wordsLeft;
            _busError = false;
            for (int i = 0; i < lastStatusBlock.Length; i++) DMAWrite(blockAddress + 6 + (uint)i, lastStatusBlock[i]);
            if (_busError)
            {
                // Only the data register can tell this one: error 41 with bits 7 and 4 (ROM 06FFH-070AH).
                errorCode = ErrorCode.BUS_ERROR_STATUS_TRANSFER;
                rsr1 |= StatusRegister1Bits.HardError;
            }
        }

        /// <summary>
        /// Looks for what is wrong with a command before anything moves, in the order of the firmware: format and start
        /// track (ROM 0A92H and 0B4BH), function (0ADCH), drive (11A7H), and then the diskette.
        /// </summary>
        private ErrorCode CheckCommand(byte unit, int asked, int found, uint diskAddress)
        {
            // Read extended status is taken out before all of this (03D0H); it needs no diskette.
            if (command == FloppyFunction.ReadExtendedStatus) return ErrorCode.TRANSFER_OK;

            // Copy floppy does not use the format and the address in the command (0A37H-0A6AH).
            if (command != FloppyFunction.CopyFloppy)
            {
                if (IsIllegalFormat(asked)) return ErrorCode.ILLEGAL_FORMAT;
                LogicalToPhysical(diskAddress, asked, out byte startTrack, out _, out _);
                if (startTrack >= TrackLimit) return ErrorCode.TRACK_OUT_OF_RANGE;
            }

            // Error 43 is for a function that is not in the table at 0AF9H. "Identify floppy", 70 octal, is not there
            // either, although the manual names it.
            if (!IsKnown(command)) return ErrorCode.ILLEGAL_COMMAND;
            if (!IsDeviceAttached(unit)) return ErrorCode.DRIVE_NOT_READY;

            if (command == FloppyFunction.FormatFloppy || command == FloppyFunction.FormatTrack)
            {
                // The number of sides belongs to the diskette, whatever is written on it (1211H).
                found = FormatInDrive(unit);
                if (found != FormatUnknown && ((asked ^ found) & FormatDoubleSided) != 0)
                    return (asked & FormatDoubleSided) != 0 ? ErrorCode.SINGLE_SIDED_DISKETTE : ErrorCode.DOUBLE_SIDED_DISKETTE;
            }

            // A write to a protected diskette ends before any data is written: the firmware reads
            // FD1797 status bit 6 and reports through 1EA2H.
            if (IsWriteCommand(command) && IsDeviceReadOnly(unit)) return ErrorCode.WRITE_PROTECTED;
            return NeedsFormat(command) ? CheckFormat(asked, found) : ErrorCode.TRANSFER_OK;
        }

        // Control word bit 12 is for drives with 96 tracks an inch.
        private int TrackLimit => (lastControlWord & (1 << 12)) != 0 ? 153 : Tracks;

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

        private static bool IsKnown(FloppyFunction function) =>
            NeedsFormat(function) || IsWriteCommand(function) || function == FloppyFunction.ReadFormat
            || function == FloppyFunction.CopyFloppy;

        // Commands that look for sectors on the diskette; the format in the command must be the one it has.
        private static bool NeedsFormat(FloppyFunction function) =>
            function == FloppyFunction.ReadData || function == FloppyFunction.WriteData
            || function == FloppyFunction.FindEOF || function == FloppyFunction.WriteEOF
            || function == FloppyFunction.ReadDeletedRecord || function == FloppyFunction.WriteDeletedRecord
            || function == FloppyFunction.CheckFloppy;

        /// <summary>
        /// Looks for sectors on the diskette before the data moves. The real card stops at the first bad one and has
        /// moved the ones before it; the model moves nothing.
        /// </summary>
        /// <returns>
        /// The logical number of the first sector that cannot be found, or -1.
        /// </returns>
        private int FirstMissing(byte unit, uint first, uint count, int format, out ErrorCode error)
        {
            error = ErrorCode.TRANSFER_OK;
            uint bytesPerSector = BytesPerSector(format);
            for (uint logical = first; logical < first + count; logical++)
            {
                LogicalToPhysical(logical, format, out byte track, out byte side, out _);
                if (track >= TrackLimit)
                {
                    error = ErrorCode.TRACK_OUT_OF_RANGE; // the last track is done and sectors are left (ROM 0E46H-0E5BH)
                    return (int)logical;
                }

                if (ownTracks.FormatOf(unit, track, side) == format) continue;
                error = CheckFormat(format, FormatOfTrack(unit, track, side));
                if (error == ErrorCode.TRANSFER_OK && (logical + 1) * bytesPerSector > GetDeviceFileLength(unit))
                {
                    error = ErrorCode.SECTOR_NOT_FOUND; // the image ends before this sector
                }

                if (error != ErrorCode.TRANSFER_OK) return (int)logical;
            }

            return -1;
        }

        private void ReadSectors(byte unit, uint first, uint count, uint bytesPerSector, int format, ref uint memAddress, ref uint wordsLeft)
        {
            // A sector damaged by test 16, 17 or 18 fails with the code of its mark.
            if (DamageFirst(unit, first, count, format, out ErrorCode error) >= 0
                || FirstMissing(unit, first, count, format, out error) >= 0)
            {
                errorCode = error;
                return;
            }

            for (uint logical = first; wordsLeft > 0; logical++)
            {
                byte[]? sector = ReadOneSector(unit, logical, format);
                if (sector == null)
                {
                    errorCode = ErrorCode.SECTOR_NOT_FOUND;
                    return;
                }

                for (int i = 0; i < bytesPerSector && wordsLeft > 0; i += 2)
                {
                    if (_busError)
                    {
                        // The firmware tries twice and gives up (ROM 05E0H-05F3H).
                        errorCode = ErrorCode.BUS_ERROR_DATA_TRANSFER;
                        return;
                    }

                    DMAWrite(memAddress++, (ushort)((sector[i] << 8) | sector[i + 1])); // big-endian on disk
                    wordsLeft--;
                }
            }

            if (_busError)
            {
                errorCode = ErrorCode.BUS_ERROR_DATA_TRANSFER;
            }
            else if (AnyDeleted(unit, first, count, format))
            {
                rsr1 |= StatusRegister1Bits.DeletedRecord;
                // Error 17 is for a deleted record nobody asked for.
                if (command != FloppyFunction.ReadDeletedRecord) errorCode = ErrorCode.DELETED_RECORD;
            }
        }

        private void WriteSectors(byte unit, uint first, uint count, uint bytesPerSector, int format, ref uint memAddress, ref uint wordsLeft)
        {
            if (FirstMissing(unit, first, count, format, out ErrorCode error) >= 0)
            {
                errorCode = error;
                return;
            }

            for (uint logical = first; wordsLeft > 0; logical++)
            {
                byte[] sector = new byte[Math.Min(bytesPerSector, wordsLeft * 2)];
                for (int i = 0; i < sector.Length; i += 2)
                {
                    int data = DMARead(memAddress++);
                    sector[i] = (byte)(data >> 8);
                    sector[i + 1] = (byte)data;
                    wordsLeft--;
                }

                if (_busError)
                {
                    errorCode = ErrorCode.BUS_ERROR_DATA_TRANSFER;
                    return;
                }

                WriteOneSector(unit, logical, format, sector);
            }

            // Rewritten sectors get a fresh CRC: test 16-18 marks are gone.
            DamageClear(unit, first, count, format);
            MarkDeleted(unit, first, count, format, command == FloppyFunction.WriteDeletedRecord);
        }

        private byte[]? ReadOneSector(byte unit, uint logical, int format)
        {
            int size = (int)BytesPerSector(format);
            LogicalToPhysical(logical, format, out byte track, out byte side, out byte sector);
            if (ownTracks.FormatOf(unit, track, side) != format) return ReadBlockFromStorage(unit, (long)logical * size, size);
            OnDriveUsed?.Invoke(unit);
            return ownTracks.DataOf(unit, track, side).Slice((sector - 1) * size, size).ToArray();
        }

        /// <summary>
        /// Reads bytes of the start program, in the format of track 0.
        /// </summary>
        private byte[]? ReadStartProgram(byte unit, long position, int byteCount)
        {
            int format = FormatOfTrack(unit, 0, 0);
            if (format == FormatUnknown) return ReadBlockFromStorage(unit, position, byteCount);

            uint size = BytesPerSector(format);
            uint first = (uint)(position / size);
            uint count = (uint)byteCount / size;
            if (FirstMissing(unit, first, count, format, out _) >= 0) return null;
            byte[] bytes = new byte[byteCount];
            for (uint i = 0; i < count; i++) ReadOneSector(unit, first + i, format)!.CopyTo(bytes, i * size);
            return bytes;
        }

        private void WriteOneSector(byte unit, uint logical, int format, byte[] data)
        {
            int size = (int)BytesPerSector(format);
            LogicalToPhysical(logical, format, out byte track, out byte side, out byte sector);
            if (ownTracks.FormatOf(unit, track, side) != format)
            {
                WriteBlockToStorage(unit, (long)logical * size, data);
                return;
            }

            OnDriveUsed?.Invoke(unit);
            data.CopyTo(ownTracks.DataOf(unit, track, side)[((sector - 1) * size)..]);
        }

        /// <summary>
        /// Reads sectors into the card only. The first bad one ends the command, and LAST MEMADDR tells where it is:
        /// bit 15 side, bits 14-8 track, bits 7-0 sector.
        /// </summary>
        private void CheckSectors(byte unit, uint first, uint count, int format, ref uint memAddress)
        {
            int bad = DamageFirst(unit, first, count, format, out ErrorCode error);
            int missing = FirstMissing(unit, first, count, format, out ErrorCode missingError);
            if (missing >= 0 && (bad < 0 || missing < bad))
            {
                bad = missing;
                error = missingError;
            }

            OnDriveUsed?.Invoke(unit);
            if (bad < 0) return;

            LogicalToPhysical((uint)bad, format, out byte track, out byte side, out byte sector);
            errorCode = error;
            memAddress = ((uint)side << 15) | ((uint)track << 8) | sector;
        }

        /// <summary>
        /// Firmware 03F8H-0462H builds this block at Z80 2200H and moves it to memory like a read:
        ///  +0 board number (0C28H = 3112 when port 77H bit 7 is set, else 0C22H = 3106)
        ///  +1 sub version : micro program version = 0006H (version 6 = "G" in 34300G)
        ///  +2 buffer start 2200H, +3 (20B1H) = RAM size found by the probe (top - 2000H)
        ///  +4..+11 Z80 IX, AF, BC, DE, HL, SP, PC, IY at the last error the firmware reported (1EF8H)
        ///  +12..+17 status block of the command before this one (copied at 085FH, before the new one is made)
        ///  +18..+20 streamer status bytes 0-5, +21..+22 a count of streamer stops; 0 as no streamer has answered
        /// The word count is the command block count; 0 or more than 22 becomes 23 (044BH-045EH). There is no Z80 here, so
        /// its registers are 0, as they are on the card until the first error. The TPE FLOPPY-STREA program names the
        /// card from the board number.
        /// </summary>
        private void ReadExtendedStatus(uint memAddress, uint wordsLeft)
        {
            Span<ushort> words = stackalloc ushort[ExtStatusWords];
            words.Clear();
            words[0] = BoardNumber;
            words[1] = MicroprogramVersion;
            words[2] = Z80StagingBuffer;
            words[3] = Z80RamSize;
            lastStatusBlock.CopyTo(words[12..]);
            int count = wordsLeft == 0 || wordsLeft >= ExtStatusWords ? ExtStatusWords : (int)wordsLeft;
            // The firmware does not count these words off the address and the count in the status block.
            for (int i = 0; i < count; i++) DMAWrite(memAddress++, words[i]);
            if (_busError) errorCode = ErrorCode.BUS_ERROR_DATA_TRANSFER;
        }

        /// <summary>
        /// Writes every track again: new sectors, all with the same filling (ROM 10D9H).
        /// </summary>
        private void FormatDiskette(byte unit, int asked)
        {
            byte[] image = new byte[Tracks * SidesOf(asked) * SectorsPerTrack(asked) * BytesPerSector(asked)];
            Array.Fill(image, Filling(asked));

            // An image in the same format can have tracks after number 76, which the card does not reach.
            if (asked == FormatInDrive(unit) && GetDeviceFileLength(unit) >= image.Length)
            {
                WriteBlockToStorage(unit, 0, image);
                ownTracks.Clear(unit);
            }
            else
            {
                ReplaceDiskette(unit, asked, image);
            }

            DamageClearUnit(unit);
            deletedSectors[unit] = null;
        }

        private void ReplaceDiskette(byte unit, int format, byte[] image)
        {
            OnDriveUsed?.Invoke(unit);
            _media.Format(unit, image);
            formatGiven[unit] = format;
            ownTracks.Clear(unit);
        }

        /// <summary>
        /// Writes one side of one track again (ROM 109AH). It can get another format than the rest of the diskette.
        /// </summary>
        private void FormatOneTrack(byte unit, int asked, uint diskAddress)
        {
            uint sectors = SectorsPerTrack(asked);
            uint first = diskAddress - (diskAddress % sectors);
            byte[] data = new byte[sectors * BytesPerSector(asked)];
            Array.Fill(data, Filling(asked));
            long position = (long)first * BytesPerSector(asked);
            LogicalToPhysical(first, asked, out byte track, out byte side, out _);

            if (asked == FormatInDrive(unit) && position + data.Length <= GetDeviceFileLength(unit))
            {
                ownTracks.Remove(unit, track, side);
                WriteBlockToStorage(unit, position, data);
            }
            else
            {
                OnDriveUsed?.Invoke(unit);
                ownTracks.Put(unit, track, side, asked, data);
                byte[]? image = ownTracks.WholeDiskette(unit, asked, Tracks, SidesOf(asked));
                if (image != null) ReplaceDiskette(unit, asked, image);
            }

            // Every old mark of the track goes, also of sector numbers the new format does not have.
            DamageClear(unit, first, sectors, asked);
            deletedSectors[unit]?.AsSpan(MarkIndex(track, side, 0), MarksPerTrack).Clear();
        }

        private static int SidesOf(int format) => (format & FormatDoubleSided) != 0 ? 2 : 1;

        private static byte Filling(int format) =>
            (format & FormatDoubleDensity) != 0 ? FillingDoubleDensity : FillingSingleDensity;

        /// <summary>
        /// Copies the whole diskette to another drive, one side of one track at a time. The format is the one of the first
        /// track (ROM 0A3BH-0A47H); a track with another one ends the copy, as it ends a read or a write.
        /// </summary>
        private void CopyDiskette(byte from, byte to)
        {
            int format = FormatOfTrack(from, 0, 0);
            if (!IsDeviceAttached(to)) errorCode = ErrorCode.DRIVE_NOT_READY;
            else if (IsDeviceReadOnly(to)) errorCode = ErrorCode.WRITE_PROTECTED;
            else if (format == FormatUnknown) errorCode = ErrorCode.FORMAT_NOT_FOUND;
            else if (FormatOfTrack(to, 0, 0) != format) errorCode = ErrorCode.FORMAT_MISMATCH;
            if (errorCode != ErrorCode.TRANSFER_OK) return;

            uint sectors = SectorsPerTrack(format);
            for (uint first = 0; first < Tracks * SidesOf(format) * sectors; first += sectors)
            {
                if (FirstMissing(from, first, sectors, format, out ErrorCode error) >= 0
                    || FirstMissing(to, first, sectors, format, out error) >= 0)
                {
                    errorCode = error;
                    return;
                }

                for (uint logical = first; logical < first + sectors; logical++)
                {
                    WriteOneSector(to, logical, format, ReadOneSector(from, logical, format)!);
                    MarkDeleted(to, logical, 1, format, AnyDeleted(from, logical, 1, format));
                }

                DamageClear(to, first, sectors, format);
            }
        }

        private static int MarkIndex(byte track, byte side, byte sector) => (((track * 2) + side) * MarksPerTrack) + sector;

        private bool AnyDeleted(byte unit, uint first, uint count, int format)
        {
            bool[]? marks = deletedSectors[unit];
            if (marks == null) return false;
            for (uint logical = first; logical < first + count; logical++)
            {
                LogicalToPhysical(logical, format, out byte track, out byte side, out byte sector);
                if (marks[MarkIndex(track, side, sector)]) return true;
            }

            return false;
        }

        private void MarkDeleted(byte unit, uint first, uint count, int format, bool deleted)
        {
            bool[]? marks = deletedSectors[unit];
            if (marks == null)
            {
                if (!deleted) return;
                marks = new bool[256 * 2 * MarksPerTrack]; // for every track number LogicalToPhysical can give
                deletedSectors[unit] = marks;
            }

            for (uint logical = first; logical < first + count; logical++)
            {
                LogicalToPhysical(logical, format, out byte track, out byte side, out byte sector);
                marks[MarkIndex(track, side, sector)] = deleted;
            }
        }

        /// <summary>
        /// The tape side of the card. No tape drive is connected, so a command ends as it does on a card without one: the
        /// firmware waits for the drive's ready line and gives up with error 20, "drive not ready" (ROM 1629H-1638H;
        /// ND-11.021.1: the code for a drive that does not exist).
        /// </summary>
        private void ExecuteStreamerGo()
        {
            uint blockAddress = Pointer24;
            _busError = false;
            if ((FloppyFunction)(DMARead(blockAddress) & 0x3F) == FloppyFunction.ReadExtendedStatus)
            {
                ExecuteFloppyGo(); // the card answers this one itself, for both kinds of drive
                return;
            }

            rsr1 &= ~(StatusRegister1Bits.ReadyForTransfer | StatusRegister1Bits.DeletedRecord | StatusRegister1Bits.HardError);
            RefreshInterrupt();
            errorCode = _busError ? ErrorCode.BUS_ERROR_COMMAND_FETCH : ErrorCode.DRIVE_NOT_READY;
            uint memAddress = (uint)(((DMARead(blockAddress + 2) & 0xFF) << 16) | DMARead(blockAddress + 3));
            uint count = (uint)(((DMARead(blockAddress + 4) & 0xFF) << 16) | DMARead(blockAddress + 5));
            WriteStatusBlock(blockAddress, 0, memAddress, count);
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
            lastStatusBlock[0] = dataOut;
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
