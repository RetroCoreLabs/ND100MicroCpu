//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;

namespace ND100MicroCpu.Core.NDBus
{
    public sealed partial class NdFloppyDma
    {
        internal enum FloppyFunction
        {

            /// <summary>
            /// Read Data
            /// Data is read from the floppy disk to the ND-100 memory. The start address is given as the logical sector address,
            /// and a choice can be made between the wordecount and the number of sectors to indicate the length of the transfer.
            ///
            /// NOTE: The transfer will always start at the beginning of a sector, but the number of words to be read may be preset to any number of words.
            /// </summary>
            ReadData = 0x00,

            /// <summary>
            /// Write Data
            /// Same procedure as READ DATA, except that transfer is now from ND-100 to the diskette.
            /// </summary>
            WriteData = 0x01,

            /// <summary>
            /// FindEOF - Read Without datatransfer
            /// Same procedure as READ DATA, except that data is only read to the 1local buffer. There is no transfer to ND-100, except for the status.
            /// Bit 5 in status word 1 indicates if it is an EOF (deleted record).
            /// </summary>
            FindEOF = 0x02,

            /// <summary>
            /// Write EOF (Write Deleted Record)
            /// The sector given in the command block is read to the local memory and written back as a deleted record.
            /// </summary>
            WriteEOF = 0x05,

            /// <summary>
            /// Read extended status (036 octal, ND-11.021.1 section 4.1.7).
            /// Board number, micro program version, buffer start and size, Z80 registers, status
            /// words and streamer status bytes are written to the ND-100 memory as if a READ DATA
            /// were performed. The firmware (34300G 03F8H-0462H) clamps the word count to 23.
            /// </summary>
            ReadExtendedStatus = 0x1E,

            /// <summary>
            /// Format Floppy
            /// The floppy disk placed in the specified drive is formatted to the format given in the command word.
            /// </summary>
            FormatFloppy = 0x21,

            /// <summary>
            /// Read format
            /// The format is read from the floppy disk and returned to status word two. The disk address and the format of the command field indicates where the format should be read.
            /// </summary>
            ReadFormat = 0x22,

            /// <summary>
            /// Read deleted record
            /// Reads data from a record marked as a deleted record, and transfers them to ND-100.
            /// </summary>
            ReadDeletedRecord = 0x23,

            /// <summary>
            /// Write deleted record
            /// Writes a record from ND-100 and marks it as a deleted record.
            /// </summary>
            WriteDeletedRecord = 0x24,

            /// <summary>
            /// Copy floppy
            /// Copies from one drive to another. The entire floppy is copied.
            /// </summary>
            CopyFloppy = 0x2C,

            /// <summary>
            /// Format Track
            /// One track on one side is formatted. This command can be used to make IBM compatible diskettes.
            /// NOTE: The track address must be given as logical address to the first sector of the track. ——
            /// </summary>
            FormatTrack = 0x2D,

            /// <summary>
            /// Check Floppy
            /// Data is read to the controllers 1local memory to test for CRC-errors.
            /// The test halts with the first discovered error. The address of the erroneous sector is held in LAST MEMADR. in the status field.
            /// </summary>
            CheckFloppy = 0x2E,

            /// <summary>
            /// Identify Floppy
            /// </summary>
            IdentifyFloppy = 0x38
        }

        internal enum ErrorCode
        {
            TRANSFER_OK = 0,
            CRC_ERROR = 5,
            SECTOR_NOT_FOUND = 6,
            TRACK_NOT_FOUND = 7,
            FORMAT_NOT_FOUND = 8,      // oct 10
            DISKETTE_DEFECT = 9,       // oct 11 (impossible to format)
            FORMAT_MISMATCH = 10,      // oct 12
            ILLEGAL_FORMAT = 11,       // oct 13
            SINGLE_SIDED_DISKETTE = 12, // oct 14, double sided asked for
            DOUBLE_SIDED_DISKETTE = 13, // oct 15, single sided asked for
            DELETED_RECORD = 15,       // oct 17
            WRITE_PROTECTED = 14,      // oct 16 (value 14 dec; at RSR1 bits 9-14 reads back as octal 016)
            DRIVE_NOT_READY = 0x10, // oct 20

            /*
            FORMAT NOT FOUND = oct 10
            DISKETTE DEFECT (IMPOSSIBLE TO FORMAT) = oct 11
            FORMAT MISMATCH = oct 12
            ILLEGAL FORMAT SPECIFIED oct 13
            SINGLE SIDED DISKETTE INSERTED oct 14
            DOUBLE SIDED DISKETTE INSERTED oct 15
            wRITE PROTECTED DISKETTE/CARTRIGE oct 16
            DELETED RECORD = oct 17 
            DRIVE NOT READV = oct 20
            CONTROLLER Busv ON START = oct 21
            LOST DATA(OVER 0R UNDERRUN) = oct 22
            TRACK ZERO NOT DETECTED = oct 23
            vco FREQUENCV OUT OF RANGE = oct 24
            MICROPROGRAM OUT OF RANGE = oct 25
            TIMEOUT = oct 26
            UNDEFINED ERROR = oct 27
            */

            MICROPROGRAM_OUT_OF_RANGE = 0x15, // oct 25: the Z80 ran into FFH = RST 38H (ROM 0038H -> 1EAEH)
            TIMEOUT = 0x16,                   // oct 26: the NMI watchdog (ROM 0066H-0075H -> 1EB0H)
            TRACK_OUT_OF_RANGE = 0x18, // oct 30
            BUS_ERROR_COMMAND_FETCH = 0x20,   // oct 40, ROM 1EBAH
            BUS_ERROR_STATUS_TRANSFER = 0x21, // oct 41, ROM 0703H-070AH
            BUS_ERROR_DATA_TRANSFER = 0x22,   // oct 42, ROM 1EBEH
            ILLEGAL_COMMAND = 0x23,    // oct 43: a function code the firmware does not know (ND-11.021.1 section 3.9)
            /*
            COMPARE ERROR(DURING COMPARE OF DATA) = oct 32
            INTERNAL DMA ERRORS = oct 33
            ILLEGAL COMMAND = oct 43
            WORDCOUNT NOT ZERO = oct 44
            ILLEGAL COMPETION(CONT.TRANSF) = oct 45
            ADR-REG ERROR = 46
            */

            NO_BOOTSTRAP_FOUND_ON_DISKETTE = 0x28, // Oct 50
            WRONG_BOOTSTRAP = 0x29,                // Oct 51 (TOO OLD FLO—MON VERSION)
            NO_CARTRIDGE = 0x33,                   // oct 63: no tape in the streamer
            RAM_ERROR = 0x39,                      // oct 71 (57 dec)
            /*
            STREAMER HANDSHAKE ERROR = 60
            STREAMER STATUS TRANSFER ERROR = 61
            BAD CARTRIGE = 62
            NO CARTRIGE INSTALLED = 63
            END OF TAPE, CARTRIGE FULL = 64
            STREAMER DRIVE ERROR = 65
            UNIDENTIFIED EXCEPTION = 66
            ILLEGAL COMMAND TO STREAMER = 67
            PROM CHECKSUM ERROR = oct 70
            RAM ERROR = oct 71
            CTC ERROR = oct 72
            DMACTRL ERROR = oct 73 (selftest error)
            VCO ERROR = oct 74
            FLOPPv CONTROLLER ERROR = oct 75
            STREAMER DATA REGISTER ERROR = 76
            ND-100 REGISTER ERRROR = 77
            */
        }

        /// <summary>
        /// Status Register 1 bits (IOX +2, Read)
        /// Read by CPU to check state of the floppy DMA controller.
        /// </summary>
        [Flags]
        internal enum StatusRegister1Bits : ushort
        {
            /// <summary>Bit 1: Interrupt enabled on ready for transfer</summary>
            InterruptEnabled = 1 << 1,
            /// <summary>Bit 2: Device active (controller busy)</summary>
            DeviceActive = 1 << 2,
            /// <summary>Bit 3: Device ready for transfer</summary>
            ReadyForTransfer = 1 << 3,
            /// <summary>Bit 4: Inclusive OR of bits in status register 2 (error indicator)</summary>
            InclusiveOrReg2 = 1 << 4,
            /// <summary>Bit 5: Deleted record / EOF</summary>
            DeletedRecord = 1 << 5,
            /// <summary>Bit 6: Internal retries on controller (no error)</summary>
            RetryOnController = 1 << 6,
            /// <summary>Bit 7: Hard error, no memory contact (serious error)</summary>
            HardError = 1 << 7,
            // Bits 8: Not used
            // Bits 9-14: Error code from controller (Listed in Section 4.4.20)
            /// <summary>Bit 15: Always 1 = Dual density controller (DMA, not PIO)</summary>
            DualDensityController = 1 << 15,
        }

        /// <summary>
        /// Control Word bits (IOX +3, Write)
        /// Written by CPU to configure the floppy DMA controller.
        /// </summary>
        [Flags]
        internal enum ControlWordBits : ushort
        {
            /// <summary>Bit 1: Enable interrupt on ready for transfer</summary>
            EnableInterrupt = 1 << 1,
            /// <summary>Bit 2: Activate autoload (boot from floppy)</summary>
            ActivateAutoload = 1 << 2,
            /// <summary>Bit 3: Test mode</summary>
            TestMode = 1 << 3,
            /// <summary>Bit 4: Device clear (deselects drive)</summary>
            DeviceClear = 1 << 4,
            /// <summary>Bit 5: Enable streamer (ND-11.021.1)</summary>
            EnableStreamer = 1 << 5,
            /// <summary>Bit 8: Fetch command and execute</summary>
            ExecuteCommand = 1 << 8,
            // Bits 9-13: Used when Bit 3 = 1 (Test mode), see page 16 of 3027 manual
        }

        /// <summary>
        /// Status Register 2 bits (IOX +4, Read)
        /// Format information read from diskette.
        /// </summary>
        [Flags]
        internal enum StatusRegister2Bits : ushort
        {
            /// <summary>Bit 0: Bytes per sector bit 0</summary>
            BytesPrSector0 = 1 << 0,
            /// <summary>Bit 1: Bytes per sector bit 1</summary>
            BytesPrSector1 = 1 << 1,
            /// <summary>Bit 2: Double sided</summary>
            DoubleSided = 1 << 2,
            /// <summary>Bit 3: Double density</summary>
            DoubleDensity = 1 << 3,
            // Bits 8-9: Selected unit, the rest is unused
        }

        private int selectedDrive; // -1 means no drive selected
        private StatusRegister1Bits rsr1;
        private ErrorCode errorCode = ErrorCode.TRANSFER_OK;

        private FloppyFunction command;

        private uint pointerHI = 0;
        private uint pointerLO = 0;

        // ---- Z80 firmware model used by the test mode (ND-11.021.1 chapter 7, ROM 34300G) ----

        /// <summary>Z80 RAM window modelled for the test mode: 2000H-5FFFH. RAM 1 is 2000H-27FFH
        /// (floppy card digest 07); the staging buffer at 2200H is 2048 bytes long, so the
        /// window is kept generously large. Test 6 reports the first address above it (6000H).</summary>
        internal const int Z80RamBase = 0x2000;
        internal const int Z80RamSize = 0x4000;
        /// <summary>sector_data_staging_buf (digest 07): the autoload reads the diskette's first
        /// 2048 bytes here before it scans for the '!' bootstrap signature (digest 04 steps 1-2).</summary>
        internal const int Z80StagingBuffer = 0x2200;
        internal const int BootBlockBytes = 2048;
        /// <summary>Block size of tests 9, 10 and 11.</summary>
        internal const int TestBlockBytes = 128;
        /// <summary>ND-100 words in the test 13/14 parameter field (ROM 1E1AH).</summary>
        private const int ParamFieldWords = 3;
        /// <summary>Sectors/tracks the tests 16, 17 and 18 can damage at the same time.</summary>
        private const int MaxDamaged = 8;
        /// <summary>Read extended status (036 octal), firmware 03F8H-0462H: board number 3112 =
        /// 0C28H (port 77H bit 7 set; 0C22H = 3106 otherwise), word 1 = sub version (bits 15-8) and
        /// micro program version (bits 7-0) = 0006H (version 6 = "G"), at most 23 words (17H).</summary>
        internal const ushort BoardNumber = 0x0C28;
        internal const ushort MicroprogramVersion = 0x0006;
        internal const int ExtStatusWords = 23;
        /// <summary>Test 1 watchdog: the NMI handler (ROM 0066H-0075H) counts (20AAH) down and
        /// raises error 026 when it reaches 0; the manual (section 3.10) calls it a ~10 s watchdog.
        /// 10 s at 2.11 bus clocks a microsecond.</summary>
        internal const int WatchdogTicks = 21_100_000;

        /// <summary>The controller's local Z80 RAM. Z80 address A is z80Ram[A - Z80RamBase]. The floppy
        /// monitor that SINTRAN boot floppies carry copies the rest of itself out of the staging
        /// buffer at 2200H with test 14 "Load Z80 to ND-100".</summary>
        private readonly byte[] z80Ram = new byte[Z80RamSize];
        private bool z80BootBlockStaged;   // z80Ram at 2200H holds the diskette's first 2048 bytes
        private ushort z80StackPointer;    // value loaded by test 22 and returned by test 23
        private bool watchdogActive;       // test 1 is running
        /// <summary>Data-out register, read with IOX +0 (DLO = bits 0-7, DHI = bits 8-15).</summary>
        private ushort dataOut;
        /// <summary>FD1797 track register as test 24 moves it (restore, seek, step).</summary>
        private byte fdcTrack;
        /// <summary>The last control word written (bit 12 widens the track limit to 153).</summary>
        private ushort lastControlWord;

        /// <summary>
        /// One sector (or one whole track when Sector == 0) damaged by test 16, 17 or 18, and the
        /// error code a later read or check of it reports: 05 CRC error after test 16 (the data CRC
        /// is wrong), 06 sector not found after test 18 (the write track stopped after one sector,
        /// its ID field is gone), 07 track not found after test 17 (the whole track was rewritten
        /// with no ID fields). The codes are what the TPE FLOPPY-STREA PROVOKE-ERRORS command
        /// expects for codes 5, 6 and 7 after those tests. The image file is never written for
        /// these; the marks live here only. The side is not modelled (always side 0).
        /// </summary>
        private struct DamagedMark
        {
            public bool Used;
            public byte Unit;   // drive 0-3, from the one-hot FDVSEL bits 0-3 in POH
            public byte Track;  // FD1797 track register value (POM)
            public byte Sector; // FD1797 sector register value (POL), 1-based; 0 = whole track
            public ErrorCode Error;
        }
        private readonly DamagedMark[] damaged = new DamagedMark[MaxDamaged];
    }
}
