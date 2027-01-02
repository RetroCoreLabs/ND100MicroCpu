//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;

namespace ND100MicroCpu.Core.NDBus
{
    /// <summary>
    /// The older floppy card, where the CPU moves every word itself (programmed input and output). It reads single
    /// density diskettes only, into a buffer of 1024 words. At 1560 octal (ident 21) or 1570 octal (ident 22),
    /// level 11; it takes the place of the DMA card, which has the same addresses.
    /// </summary>
    /// <remarks>
    /// Sources: ND-11.012.01 "Floppy Disk System", and for the start PROM the test program FLOPPY-FU-1986F. Its test
    /// 3B (5106 to 5136 octal) clears the card, writes 4 to the control word once, and then reads the PROM one byte
    /// for each read of the data buffer, without looking at "ready" in between.
    /// </remarks>
    public sealed class NdFloppyPio : INDBusDevice
    {
        // Registers (section I.4.1), from the base address.
        private const int ReadBuffer = 0;
        private const int WriteBuffer = 1;
        private const int ReadStatus1 = 2;
        private const int WriteControl = 3;
        private const int ReadStatus2 = 4;
        private const int WriteDriveOrDifference = 5;
        private const int ReadTest = 6;
        private const int WriteSectorOrTestByte = 7;

        // Status register 1 (section I.4.2.3).
        private const int InterruptEnabled = 1 << 1;
        private const int Busy = 1 << 2;
        private const int Ready = 1 << 3;
        private const int UnitCheck = 1 << 4;
        private const int DeletedRecord = 1 << 5;
        private const int ReadWriteComplete = 1 << 6;
        private const int SeekComplete = 1 << 7;
        private const int TimeOut = 1 << 8;

        // Status register 2 (section I.4.2.5).
        private const int DriveNotReady = 1 << 8;
        private const int WriteProtected = 1 << 9;
        private const int SectorMissing = 1 << 11;
        private const int CrcError = 1 << 12;

        // Control word (section I.4.2.4). Bit 2 is in chapter II.7: only the micro code's load uses it.
        private const int EnableInterrupt = 1 << 1;
        private const int Autoload = 1 << 2;
        private const int TestMode = 1 << 3;
        private const int DeviceClear = 1 << 4;
        private const int ClearBufferAddress = 1 << 5;
        private const int StartTimeOut = 1 << 6;       // section II.3.1 and the drawing of card 1111
        private const int FormatTrack = 1 << 8;
        private const int WriteData = 1 << 9;
        private const int WriteDeletedData = 1 << 10;
        private const int ReadId = 1 << 11;
        private const int ReadData = 1 << 12;
        private const int Seek = 1 << 13;
        private const int Recalibrate = 1 << 14;
        private const int ControlReset = 1 << 15;
        private const int CommandMask = 0xFF00;

        private const int BufferMask = 0x3FF;
        private const int Tracks = 77;
        private const int IdBytes = 4;

        /// <summary>Clocks for a seek, a read or a write; the same short time as on the DMA card.</summary>
        private const int CommandTime = 300;

        /// <summary>Clocks for one word on the diskette: 16 bits at 250 000 bits a second, 64 microseconds.</summary>
        private const int WordTime = 135;

        /// <summary>Clocks until the time-out: about 1.5 seconds (section I.4.2.3), 2.11 clocks a microsecond.</summary>
        private const int TimeOutTime = 3_164_000;

        /// <summary>
        /// How many drives one card has.
        /// </summary>
        public const int DriveCount = 3;

        /// <summary>
        /// The start program in the PROM, in the format of a paper tape: start address 6000 octal, "!", load address
        /// 6000, 179 words, checksum, action 0. It selects drive 0, waits until it is ready, goes to track 0 and
        /// loads the program that begins in sector 1. The bytes are the ones FLOPPY-FU-1986F expects (5643 octal);
        /// the checksum in them is right. What the PROM holds after them is not known; a load does not read it.
        /// </summary>
        private static readonly byte[] StartProm =
        {
            0xB1, 0x8D, 0x0A, 0x30, 0x30, 0x36, 0x30, 0x30, 0x30, 0x8D, 0x0A, 0xB1, 0x36, 0xB4, 0x33, 0xB1,
            0x36, 0x21, 0x0C, 0x00, 0x00, 0xB3, 0xF1, 0x00, 0xB2, 0x03, 0xD2, 0x40, 0xA8, 0x00, 0xF1, 0xFF,
            0x08, 0x1B, 0x40, 0x1A, 0xA8, 0x02, 0xA8, 0x03, 0xF3, 0x31, 0xA8, 0x1A, 0x48, 0x16, 0xCC, 0x69,
            0xF1, 0x00, 0xF2, 0x03, 0xC3, 0xB0, 0x68, 0x12, 0xB2, 0x03, 0xF3, 0x32, 0xA8, 0x11, 0xCC, 0x4D,
            0x68, 0x0E, 0xB3, 0xFC, 0xF3, 0x00, 0x4C, 0x00, 0x0C, 0x00, 0xCD, 0x07, 0xCC, 0x7D, 0xB3, 0xFC,
            0xD0, 0x05, 0xD0, 0x0D, 0xA8, 0x23, 0x00, 0x00, 0x00, 0x11, 0x00, 0x05, 0x00, 0x02, 0x48, 0x1D,
            0xE8, 0xC3, 0xF2, 0x0D, 0xB8, 0x14, 0xF2, 0x0A, 0xB8, 0x12, 0xF2, 0x45, 0xB8, 0x10, 0xF2, 0x52,
            0xB8, 0x0E, 0xB8, 0x0D, 0xF2, 0x4F, 0xB8, 0x0B, 0xF2, 0x52, 0xB8, 0x09, 0xF2, 0x20, 0xB8, 0x07,
            0xCC, 0x7E, 0xB8, 0x05, 0xF2, 0x20, 0xB8, 0x03, 0xD2, 0x08, 0xA8, 0xC6, 0xE8, 0xC6, 0xFA, 0x9D,
            0xA8, 0xFE, 0xCC, 0x75, 0xE8, 0xC5, 0xCC, 0x62, 0x48, 0x04, 0xF1, 0xFB, 0x08, 0x49, 0xF1, 0x30,
            0xEB, 0x73, 0x48, 0x4E, 0xEB, 0x75, 0x00, 0x00, 0x00, 0x00, 0xEB, 0x72, 0xFA, 0x9D, 0xA8, 0xFE,
            0xFA, 0xA5, 0xA8, 0x0A, 0x08, 0x07, 0xEB, 0x74, 0xFA, 0x45, 0xA8, 0xF2, 0x08, 0x04, 0xF3, 0x33,
            0xA8, 0xCF, 0x00, 0x00, 0x00, 0x00, 0x48, 0x3D, 0xEB, 0x73, 0xEB, 0x72, 0xFA, 0x9D, 0xA8, 0xFE,
            0x48, 0x39, 0xEB, 0x77, 0x48, 0x38, 0xEB, 0x73, 0xEB, 0x72, 0xFA, 0x15, 0xA8, 0xFE, 0xFA, 0x25,
            0xA8, 0x20, 0xF1, 0x20, 0xEB, 0x73, 0xB8, 0x32, 0xF2, 0x21, 0x70, 0x2E, 0xC4, 0x2E, 0xA8, 0x04,
            0xCC, 0x4D, 0x08, 0x16, 0xA8, 0xF9, 0xB8, 0x1D, 0xCC, 0x6B, 0xB8, 0x1B, 0xCC, 0x6F, 0xCC, 0x41,
            0xB8, 0x18, 0xCC, 0x29, 0x09, 0x00, 0xCD, 0x03, 0xCC, 0x87, 0xC0, 0x07, 0xA8, 0xFA, 0xB8, 0x11,
            0xCD, 0x8D, 0xB3, 0x07, 0xEB, 0x70, 0x70, 0x19, 0xC0, 0x05, 0xD2, 0x00, 0xAA, 0x01, 0x00, 0x00,
            0x08, 0xD1, 0xEB, 0x74, 0x08, 0xD0, 0x40, 0x04, 0xA8, 0xBB, 0xF3, 0x34, 0xA8, 0x99, 0x00, 0x00,
            0xEB, 0x70, 0xDD, 0x08, 0xCC, 0x6E, 0xEB, 0x70, 0x70, 0x08, 0xCB, 0x35, 0xCC, 0x62, 0xC0, 0x01,
            0x40, 0x00, 0x01, 0x00, 0x10, 0x00, 0x00, 0x7F, 0x00, 0xFF, 0x10, 0x14, 0xCC, 0x41, 0x50, 0x13,
            0xEB, 0x70, 0x70, 0x12, 0xC4, 0x35, 0xA8, 0xFD, 0x08, 0x0C, 0x68, 0x0F, 0xB1, 0x07, 0x68, 0x0E,
            0xB0, 0x05, 0x60, 0x0C, 0xDC, 0x83, 0xCB, 0x29, 0xA8, 0xF4, 0x48, 0x03, 0x50, 0x02, 0xCC, 0x62,
            0x00, 0x00, 0x00, 0x00, 0x00, 0x0A, 0x00, 0x7F, 0x00, 0x30, 0x00, 0x08, 0x54, 0xD4, 0x00, 0x00,
        };

        private readonly ushort[] _buffer = new ushort[BufferMask + 1];
        private readonly bool[]?[] _deleted = new bool[DriveCount][];
        private readonly IFloppyMedia _media;
        private readonly int _base;
        private readonly int _identCode;

        private int _address;            // of the next word in the buffer, or of the next byte in the PROM
        private bool _secondByte;        // the test byte goes in the low half of the word
        private bool _promSelected;
        private bool _testMode;
        private byte _testByte;
        private int _status;
        private int _sense;              // status register 2
        private int _drive;              // -1 when none is selected
        private int _sectorBytes;
        private int _sectorsOnTrack;
        private int _track;
        private int _difference;
        private int _sector;
        private bool _nextSector;        // the sector number goes up after each read or write

        // The command under way.
        private int _command;
        private int _clocksLeft;
        private int _formatWord;
        private byte[] _formatRecord = [];

        private int _timeOutClocks;      // left until the time-out; 0 when the counter is not running

        // Tracks written with another sector size than the image has; the format number here is the sector size.
        private readonly FloppyTracks _ownTracks = new FloppyTracks(DriveCount);

        /// <summary>
        /// Creates the card.
        /// </summary>
        /// <param name="thumbwheel">
        /// The switch on the card: 0 for 1560 octal, 1 for 1570 octal.
        /// </param>
        /// <param name="media">
        /// The drives with their diskettes.
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The switch is neither 0 nor 1.
        /// </exception>
        public NdFloppyPio(byte thumbwheel, IFloppyMedia media)
        {
            if (thumbwheel > 1) throw new ArgumentOutOfRangeException(nameof(thumbwheel), "floppy thumbwheel must be 0 or 1");
            _base = 0x370 + (thumbwheel * 8);
            _identCode = 0x11 + thumbwheel;
            _media = media;
            Reset();
        }

        /// <summary>
        /// Raised with the drive number when the card reads or writes a diskette.
        /// </summary>
        public event Action<int>? OnDriveUsed;

        /// <inheritdoc/>
        public int InterruptBits => (_status & InterruptEnabled) != 0 && (_status & (Ready | TimeOut)) != 0 ? 1 << 11 : 0;

        /// <summary>
        /// Master clear.
        /// </summary>
        public void Reset()
        {
            _testMode = false;
            _status = 0;
            _track = 0;
            SelectFormat(0);
            ClearDevice();
        }

        /// <summary>
        /// Must be called when a diskette is put in or taken out: the marks of deleted records belong to the diskette.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        public void DisketteChanged(int unit)
        {
            if (unit < 0 || unit >= DriveCount) return;
            _deleted[unit] = null;
            _ownTracks.Clear(unit);
        }

        /// <inheritdoc/>
        public bool Claims(int ioxAddress) => ioxAddress >= _base && ioxAddress < _base + 8;

        /// <inheritdoc/>
        public ushort Read(int ioxAddress)
        {
            switch (ioxAddress - _base)
            {
                case ReadBuffer:
                    int address = _address;
                    _address = (_address + 1) & BufferMask;
                    if (_promSelected) return address < StartProm.Length ? StartProm[address] : (ushort)0;
                    return _buffer[address];

                case ReadStatus1:
                    return (ushort)(_status | (_sense != 0 ? UnitCheck : 0) | AddressBits());

                case ReadStatus2:
                    // Reading takes the errors away (section II.1.3.2).
                    int sense = _sense;
                    _sense = 0;
                    return (ushort)sense;

                case ReadTest:
                    if (_testMode) StoreTestByte();
                    return 0;

                default:
                    return 0;
            }
        }

        // Bits 9 to 11 follow the buffer address; a program that formats a track sees from them when to fill in more.
        private int AddressBits()
        {
            if ((_address & (1 << 1)) == 0) return 0;
            return ((_address >> 6) & 7) << 9;
        }

        // Test mode: the byte takes the way of a byte from the drive (section I.4.2.7).
        private void StoreTestByte()
        {
            if (_secondByte)
            {
                _buffer[_address] = (ushort)((_buffer[_address] & 0xFF00) | _testByte);
                _address = (_address + 1) & BufferMask;
            }
            else
            {
                _buffer[_address] = (ushort)((_buffer[_address] & 0x00FF) | (_testByte << 8));
            }

            _secondByte = !_secondByte;
        }

        /// <inheritdoc/>
        public void Write(int ioxAddress, ushort data)
        {
            switch (ioxAddress - _base)
            {
                case WriteBuffer:
                    _buffer[_address] = data;
                    _address = (_address + 1) & BufferMask;
                    break;

                case WriteControl:
                    WriteControlWord(data);
                    break;

                case WriteDriveOrDifference:
                    if ((data & 1) != 0) SelectDrive(data);
                    else _difference = (data & 0x8000) != 0 ? (data >> 8) & 0x7F : -((data >> 8) & 0x7F);
                    break;

                case WriteSectorOrTestByte:
                    if (_testMode)
                    {
                        _testByte = (byte)(data >> 8);
                    }
                    else
                    {
                        _sector = (data >> 8) & 0x7F;
                        _nextSector = (data & 0x8000) != 0;
                    }

                    break;
            }
        }

        private void WriteControlWord(int control)
        {
            _status = (control & EnableInterrupt) != 0 ? _status | InterruptEnabled : _status & ~InterruptEnabled;
            _testMode = (control & TestMode) != 0;

            if ((control & DeviceClear) != 0) ClearDevice();
            if ((control & ClearBufferAddress) != 0) ClearAddress();
            if ((control & StartTimeOut) != 0)
            {
                // The counter begins again from 0, and its output with it (1111: 4D into 2E, 2D and 4C).
                _status &= ~TimeOut;
                _timeOutClocks = TimeOutTime;
            }

            if ((control & Autoload) != 0)
            {
                // The micro code writes 4005 octal before every byte, so only the first one starts from the beginning.
                // Its bit 11 is "read ID" for this card. No source tells what the card does with it; the address
                // cannot move, or the load would lose bytes, so no command is started.
                if (!_promSelected) ClearAddress();
                _promSelected = true;
                _status |= Ready;
            }
            else if ((control & ControlReset) != 0)
            {
                StopCommand();
                _sense = 0;
            }
            else if ((control & CommandMask) != 0)
            {
                StartCommand(control & CommandMask);
            }
        }

        private void ClearDevice()
        {
            StopCommand();
            _drive = -1;
            _sense = 0;
            StopTimeOut();
            ClearAddress();
        }

        private void ClearAddress()
        {
            _address = 0;
            _secondByte = false;
            _promSelected = false;
        }

        private void StopCommand()
        {
            _command = 0;
            _clocksLeft = 0;
            _status &= ~(Busy | DeletedRecord | ReadWriteComplete | SeekComplete);
            _status |= Ready;
        }

        // The interrupt of the formatter, or a reset, ends the watch over a command (1111: 4D into the clear of 4C).
        private void StopTimeOut()
        {
            _timeOutClocks = 0;
            _status &= ~TimeOut;
        }

        private void SelectDrive(int data)
        {
            _drive = (data & (1 << 11)) != 0 ? -1 : (data >> 8) & 7;
            SelectFormat(data >> 14);
            // The formatter answers within 2 microseconds when the drive is not ready (section II.7.3).
            if (_drive >= 0 && !IsReady(_drive))
            {
                _sense |= DriveNotReady;
                StopTimeOut();
            }
        }

        private void SelectFormat(int format)
        {
            _sectorBytes = format == 3 ? 512 : format == 2 ? 256 : 128;
            _sectorsOnTrack = SectorsFor(_sectorBytes);
        }

        // IBM 3740, IBM 3600 and IBM System 32-II.
        private static int SectorsFor(int sectorBytes) => sectorBytes == 512 ? 8 : sectorBytes == 256 ? 15 : 26;

        private bool IsReady(int drive) => drive >= 0 && drive < DriveCount && _media.IsAttached(drive);

        // The sector size the track under the head was written with, or 0 for double density, which this card cannot read.
        private int SectorBytesOnDiskette()
        {
            int own = _ownTracks.FormatOf(_drive, _track, 0);
            return own != FloppyTracks.InImage ? own : SectorBytesOfImage();
        }

        private int SectorBytesOfImage()
        {
            long length = _media.Length(_drive);
            if (length > 77 * 26 * 256) return 0;
            if (length == 77 * 26 * 128) return 128;
            return length == 77 * 15 * 256 ? 256 : 512;
        }

        /// <inheritdoc/>
        public int Ident(int level)
        {
            if (level != 11 || InterruptBits == 0) return -1;
            _status &= ~InterruptEnabled;
            return _identCode;
        }

        #region Commands

        private void StartCommand(int command)
        {
            _status &= ~(Ready | DeletedRecord | ReadWriteComplete | SeekComplete);
            _status |= Busy;
            _sense = 0;
            _promSelected = false;
            _command = command;
            _clocksLeft = CommandTime;
            _formatWord = 0;
        }

        /// <inheritdoc/>
        public void Clock()
        {
            if (_timeOutClocks != 0 && --_timeOutClocks == 0) _status |= TimeOut;
            if (_clocksLeft == 0 || --_clocksLeft > 0) return;

            int done = RunCommand();
            if (_clocksLeft > 0) return; // a track is being formatted
            _command = 0;
            _status &= ~Busy;
            _status |= Ready | (_sense == 0 ? done : 0);
            StopTimeOut();
        }

        // Returns the status bit of the command.
        private int RunCommand()
        {
            if (!IsReady(_drive))
            {
                _sense |= DriveNotReady;
                return 0;
            }

            switch (_command)
            {
                case Recalibrate:
                    _track = 0;
                    return SeekComplete;

                case Seek:
                    // The head stops at the ends (section II.1.2.4.2.2).
                    _track = Math.Clamp(_track + _difference, 0, Tracks - 1);
                    return SeekComplete;

                case ReadData:
                    ReadSector();
                    return ReadWriteComplete;

                case WriteData:
                case WriteDeletedData:
                    WriteSector(_command == WriteDeletedData);
                    return ReadWriteComplete;

                case ReadId:
                    ReadIdField();
                    return ReadWriteComplete;

                case FormatTrack:
                    FormatNextWord();
                    return ReadWriteComplete;

                default:
                    // Two commands at once: the manual calls what the formatter does then "indeterminate" and promises
                    // only a unit check (section II.1.2.4), so any error bit is as right as this one.
                    _sense |= SectorMissing;
                    return 0;
            }
        }

        private int SectorPosition(int sector, int sectorBytes) =>
            ((_track * SectorsFor(sectorBytes)) + sector - 1) * sectorBytes;

        private ref bool DeletedMark(int sector)
        {
            bool[] marks = _deleted[_drive] ??= new bool[Tracks * 32];
            return ref marks[(_track * 32) + sector];
        }

        // Looks for the sector number in the ID fields, as the formatter does; the sector size is not compared.
        private bool FindSector(out int sectorBytes)
        {
            sectorBytes = SectorBytesOnDiskette();
            if (sectorBytes != 0 && _sector >= 1 && _sector <= SectorsFor(sectorBytes)) return true;
            _sense |= SectorMissing;
            return false;
        }

        private void AfterSector()
        {
            if (_nextSector && _sector < _sectorsOnTrack) _sector++;
        }

        private void ReadSector()
        {
            if (!FindSector(out int sectorBytes)) return;
            byte[]? data = _ownTracks.FormatOf(_drive, _track, 0) != FloppyTracks.InImage
                ? _ownTracks.DataOf(_drive, _track, 0).Slice((_sector - 1) * sectorBytes, sectorBytes).ToArray()
                : _media.ReadBlock(_drive, SectorPosition(_sector, sectorBytes), sectorBytes);
            if (data == null)
            {
                _sense |= SectorMissing;
                return;
            }

            OnDriveUsed?.Invoke(_drive);
            int bytes = Math.Min(sectorBytes, _sectorBytes);
            for (int i = 0; i < bytes; i += 2) StoreWord((ushort)((data[i] << 8) | data[i + 1]));

            // The check bytes are looked for after as many bytes as the selected format has.
            if (sectorBytes != _sectorBytes) _sense |= CrcError;
            if (DeletedMark(_sector)) _status |= DeletedRecord;
            AfterSector();
        }

        private void StoreWord(ushort word)
        {
            _buffer[_address] = word;
            _address = (_address + 1) & BufferMask;
        }

        private ushort TakeWord()
        {
            ushort word = _buffer[_address];
            _address = (_address + 1) & BufferMask;
            return word;
        }

        private void WriteSector(bool deleted)
        {
            if (_media.IsReadOnly(_drive))
            {
                _sense |= WriteProtected;
                return;
            }

            if (!FindSector(out int sectorBytes)) return;
            if (sectorBytes != _sectorBytes)
            {
                // A sector of another size would run into the next one; an image cannot hold that.
                _sense |= CrcError;
                return;
            }

            byte[] data = new byte[sectorBytes];
            for (int i = 0; i < sectorBytes; i += 2)
            {
                ushort word = TakeWord();
                data[i] = (byte)(word >> 8);
                data[i + 1] = (byte)word;
            }

            OnDriveUsed?.Invoke(_drive);
            StoreSector(_sector, data);
            DeletedMark(_sector) = deleted;
            AfterSector();
        }

        // The first ID field that comes by (section III.6). An image does not tell where the diskette stands, so it is
        // the one of the sector register, or the first on the track.
        private void ReadIdField()
        {
            int sectorBytes = SectorBytesOnDiskette();
            if (sectorBytes == 0)
            {
                _sense |= SectorMissing;
                return;
            }

            int sector = _sector >= 1 && _sector <= SectorsFor(sectorBytes) ? _sector : 1;
            OnDriveUsed?.Invoke(_drive);
            StoreWord((ushort)(_track << 8));
            StoreWord((ushort)((sector << 8) | (sectorBytes >> 8)));
        }

        // The program gives four ID bytes and the data for each sector, and fills the buffer while the track is written
        // (section II.1.2.4.4.3).
        private void FormatNextWord()
        {
            if (_media.IsReadOnly(_drive))
            {
                _sense |= WriteProtected;
                return;
            }

            if (_formatWord == 0) BeginTrack();

            int recordBytes = IdBytes + _sectorBytes;
            int at = (_formatWord * 2) % recordBytes;
            if (at == 0) _formatRecord = new byte[recordBytes];
            ushort word = TakeWord();
            _formatRecord[at] = (byte)(word >> 8);
            _formatRecord[at + 1] = (byte)word;
            _formatWord++;

            if (at + 2 == recordBytes)
            {
                int sector = _formatRecord[2];
                if (sector >= 1 && sector <= _sectorsOnTrack)
                {
                    OnDriveUsed?.Invoke(_drive);
                    StoreSector(sector, _formatRecord[IdBytes..]);
                    DeletedMark(sector) = false;
                }
            }

            if (_formatWord * 2 < recordBytes * _sectorsOnTrack) _clocksLeft = WordTime;
            else FinishDiskette();
        }

        // The track gets the sector size of the command, whatever the rest of the diskette has.
        private void BeginTrack()
        {
            if (SectorBytesOfImage() == _sectorBytes) _ownTracks.Remove(_drive, _track, 0);
            else _ownTracks.Put(_drive, _track, 0, _sectorBytes, new byte[_sectorsOnTrack * _sectorBytes]);
        }

        private void StoreSector(int sector, byte[] data)
        {
            if (_ownTracks.FormatOf(_drive, _track, 0) != FloppyTracks.InImage)
                data.CopyTo(_ownTracks.DataOf(_drive, _track, 0)[((sector - 1) * data.Length)..]);
            else _media.WriteBlock(_drive, SectorPosition(sector, data.Length), data);
        }

        // When the last track has the new sector size the diskette can be an image again.
        private void FinishDiskette()
        {
            byte[]? image = _ownTracks.WholeDiskette(_drive, _sectorBytes, Tracks, 1);
            if (image == null) return;
            _ownTracks.Clear(_drive);
            _media.Format(_drive, image);
        }

        #endregion Commands
    }
}
