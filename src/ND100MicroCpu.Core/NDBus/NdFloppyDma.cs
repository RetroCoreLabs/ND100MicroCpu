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
    /// Norsk Data floppy-disk DMA controller (the 3112 dual-density DMA card), ported from the RetroCore
    /// NDBusFloppyDMA onto the bus of this emulator (<see cref="INDBusDevice"/>). Register-accurate to
    /// ND-11.021.1, and the start of a floppy follows the card's own Z80 program (ROM 34300G), so the LOAD
    /// micro code of the ND-100, ND-110 and ND-120 and SINTRAN's BFDIS driver drive it unchanged.
    ///
    /// Device numbers (thumbwheel): 0 -> 1560-1567 (ident 21), 1 -> 1570-1577 (ident 22);
    /// interrupt level 11 (mass storage). IOX registers (offset from base):
    ///   +0 ReadData   +2 ReadStatus1   +3 LoadControlWord   +4 ReadStatus2
    ///   +5 LoadPointerHi   +7 LoadPointerLo
    ///
    /// The card does three kinds of work, each in its own file:
    ///   * NdFloppyDma.Load.cs      the start of a floppy. "1560$" makes the micro code ask for one byte at a
    ///                              time, "21560$" makes the card copy the first 2048 bytes to address 0.
    ///   * NdFloppyDma.Commands.cs  a transfer. The pointer (hi/lo) points at a 12-word command block in ND-100
    ///                              memory; the card fetches it, moves the data, writes a status block at offset
    ///                              +6..+11 and raises READY-FOR-TRANSFER (and level 11 if enabled).
    ///   * NdFloppyDma.Firmware.cs  the test mode and the pieces of the card's Z80 program that others need.
    ///
    /// Completion is deferred some Clock() ticks after the IOX GO, like the real card, so the driver sees BUSY
    /// and then the interrupt - not an instantaneous result.
    /// </summary>
    public sealed partial class NdFloppyDma : INDBusDevice
    {
        // ---- Register offsets (from base) ----
        private const int RegReadData = 0;
        private const int RegReadStatus1 = 2;
        private const int RegLoadControlWord = 3;
        private const int RegReadStatus2 = 4;
        private const int RegLoadPointerHigh = 5;
        private const int RegLoadPointerLow = 7;

        /// <summary>
        /// Drives one card can select: two bits of the command word.
        /// </summary>
        public const int DriveCount = 4;

        // ---- Time ----
        // The bus is clocked once for every micro instruction. The panel clock of this emulator counts 42200 of
        // them in 20 ms (RealTimeClock.TICK_PR_20MS), so 2.11 clocks are one microsecond.

        /// <summary>Clocks between the GO and READY-FOR-TRANSFER of a transfer.</summary>
        private const int IODELAY_FLOPPY = 300;

        /// <summary>
        /// Clocks for a number of Z80 clocks of the card's program (4 MHz, drawing 3112 sheet 3).
        /// </summary>
        /// <param name="z80Clocks">
        /// The Z80 clocks.
        /// </param>
        /// <returns>
        /// The bus clocks, at least one.
        /// </returns>
        private static int Z80Time(int z80Clocks) => Math.Max(1, (z80Clocks * 211) / 400);

        private readonly int _base;
        private readonly ushort _identCode;
        private readonly int _level;
        private readonly ISystemBus _dma;
        private readonly IFloppyMedia _media;

        private int _interruptBits;
        private bool _busError;             // a DMA transfer since this was cleared got no answer

        // ---- Work that ends later ----
        private struct DelayedWork
        {
            public int Clocks;          // left until it runs; -1 means that the place is free
            public Action<int>? Work;
            public int Argument;
        }

        private readonly DelayedWork[] _delayed = new DelayedWork[8];
        private int _delayedCount;

        /// <summary>
        /// Lets the program around the emulator start the floppy itself instead of the card: it reads the
        /// diskette, puts the start program in memory and returns the start address, or -1 when the diskette has
        /// no start program. Leave it null, and the card does the work as its own program does it.
        /// </summary>
        public Func<byte, int>? OnAutoloadRequest;

        /// <summary>
        /// Raised with the drive number each time the card reads or writes a diskette, for a lamp on the screen.
        /// </summary>
        public event Action<int>? OnDriveUsed;

        /// <summary>
        /// Creates the floppy controller.
        /// </summary>
        /// <param name="thumbwheel">
        /// The thumbwheel setting that selects the device number and interrupt level.
        /// </param>
        /// <param name="dma">
        /// The bus the controller reads and writes memory through.
        /// </param>
        /// <param name="media">
        /// The diskette images in the drives.
        /// </param>
        public NdFloppyDma(byte thumbwheel, ISystemBus dma, IFloppyMedia media)
        {
            _dma = dma;
            _media = media;
            switch (thumbwheel)
            {
                case 0: _base = Convert.ToInt32("1560", 8); _identCode = (ushort)Convert.ToInt32("21", 8); _level = 11; break;
                case 1: _base = Convert.ToInt32("1570", 8); _identCode = (ushort)Convert.ToInt32("22", 8); _level = 11; break;
                default: throw new ArgumentOutOfRangeException(nameof(thumbwheel), "floppy thumbwheel must be 0 or 1");
            }

            Reset();
        }

        /// <summary>
        /// The IOX device number the thumbwheel selects.
        /// </summary>
        public int DeviceBaseAddress => _base;
        /// <summary>
        /// The interrupt level the controller requests on.
        /// </summary>
        public int InterruptLevel => _level;

        /// <summary>
        /// Master clear of the machine: everything the card was doing is gone, the diskettes stay in the drives.
        /// </summary>
        public void Reset()
        {
            CancelDelayed();
            selectedDrive = -1;
            errorCode = ErrorCode.TRANSFER_OK;

            // Master clear leaves the controller NOT ready for transfer: RSR1 (including bit 3) is cleared
            // outright. The driver gets RFT set by issuing a Device Clear, or by completing a command.
            // If reset left RFT set, then writing EnableInterrupt to the control word straight after a master
            // clear would immediately raise a level-11 interrupt that real hardware would not.
            rsr1 = 0;

            pointerHI = 0;
            pointerLO = 0;

            // Firmware reset (ROM 34300G 003FH-0045H): DLO = 8, DHI = 0. The self-test writes
            // DLO/DHI only when it fails (01CAH/01D0H), so this is what IOX +0 reads until a
            // test or a command runs.
            dataOut = 0x0008;
            fdcTrack = 0;
            z80BootBlockStaged = false;
            z80StackPointer = 0;
            watchdogActive = false;
            lastControlWord = 0;
            lastStatusBlock.AsSpan().Clear();
            _interruptBits = 0;
            StopByteLoad();
        }

        /// <summary>
        /// Tells the card that another diskette, or none, is in a drive: what it remembered of the old one is gone.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        public void DisketteChanged(int unit)
        {
            if (unit < 0 || unit >= DriveCount) return;
            DamageClearUnit((byte)unit);
            deletedSectors[unit] = null;
            formatGiven[unit] = FormatUnknown;
            ownTracks.Clear(unit);
            if (unit == CurrentUnit && _loadStep == LoadStep.None) z80BootBlockStaged = false;
        }

        // ---- INDBusDevice ----

        /// <summary>
        /// Whether an IOX address belongs to this device: its eight registers from the base address.
        /// </summary>
        /// <param name="ioxAddress">
        /// The IOX address.
        /// </param>
        /// <returns>
        /// True for the eight addresses of the device.
        /// </returns>
        public bool Claims(int ioxAddress) => ioxAddress >= _base && ioxAddress < _base + 8;

        /// <summary>
        /// Reads a device register.
        /// </summary>
        /// <param name="ioxAddress">
        /// The IOX address.
        /// </param>
        /// <returns>
        /// The register value.
        /// </returns>
        public ushort Read(int ioxAddress)
        {
            switch (ioxAddress - _base)
            {
                case RegReadData:
                    // Data-out register (DLO/DHI). 0008H after a reset or device clear, cleared at
                    // the start of every test, written by tests 2, 3, 5, 6, 8, 11, 23 and 24, and
                    // holding status word 1 after every command completion (ROM 071CH/0721H). While a
                    // floppy starts it holds the byte the micro code asked for.
                    return dataOut;

                case RegReadStatus1:
                case RegReadStatus2:
                    // Reading either status gives the same result. They are duplicated to make it possible for
                    // the micro program to do both binary format load (1560) and mass storage load (21560).
                    return CalculateHardwareStatusWord();

                default:
                    return 0;
            }
        }

        /// <summary>
        /// Hardware Status Word (IOX +2 / +4 read). Carries the handshake/summary flags and
        /// bit 15 "dual density controller" (always 1 on the DMA card - how SINTRAN detects the
        /// 3112), but NO numeric error code. ND-11.021.1 section 3.7 and section 3.1 note 1 (+2 == +4).
        /// </summary>
        private ushort CalculateHardwareStatusWord()
        {
            StatusRegister1Bits s = rsr1 | StatusRegister1Bits.DualDensityController;
            // Bit 4 = "OR of errors": set whenever a non-zero error code is present (firmware
            // 06BCH sets bit 4 if code != 0).
            if (errorCode != ErrorCode.TRANSFER_OK)
                s |= StatusRegister1Bits.InclusiveOrReg2;
            // Bit 14 "streamer interface present" (ND-11.021.1 section 3.7): a hardware strap,
            // set on a 3106/3112 floppy-and-streamer card. The TPE FLOPPY-STREA-C03 program uses
            // it to tell a 3112 from a 3027.
            return (ushort)((ushort)s | (1 << 14));
        }

        /// <summary>
        /// Status Word 1 (command block +6 memory writeback). Carries the flags and the numeric
        /// error code in bits 9-14, with bit 15 CLEAR (dual-density belongs only on the IOX
        /// hardware status word, not here). ND-11.021.1 section 3.4.
        /// </summary>
        private ushort CalculateStatusWord1()
        {
            StatusRegister1Bits s = rsr1;
            if (errorCode != ErrorCode.TRANSFER_OK)
                s |= StatusRegister1Bits.InclusiveOrReg2;
            return (ushort)((ushort)s | ((int)errorCode << 9));
        }

        /// <summary>
        /// Writes a device register; the control word starts a command.
        /// </summary>
        /// <param name="ioxAddress">
        /// The IOX address.
        /// </param>
        /// <param name="value">
        /// The word written.
        /// </param>
        public void Write(int ioxAddress, ushort value)
        {
            switch (ioxAddress - _base)
            {
                case RegLoadControlWord:
                    WriteControlWord(value);
                    break;
                case RegLoadPointerHigh: // bits 16-23
                    pointerHI = value;
                    break;
                case RegLoadPointerLow: // bits 0-15, or data for the test mode
                    pointerLO = value;
                    break;
            }
        }

        private void WriteControlWord(ushort value)
        {
            ControlWordBits control = (ControlWordBits)value;
            lastControlWord = value;

            // Set IE bit in status from control
            if ((control & ControlWordBits.EnableInterrupt) != 0)
                rsr1 |= StatusRegister1Bits.InterruptEnabled;
            else
                rsr1 &= ~StatusRegister1Bits.InterruptEnabled;

            bool activates = (control & (ControlWordBits.ActivateAutoload | ControlWordBits.ExecuteCommand)) != 0;

            if ((control & ControlWordBits.DeviceClear) != 0 || activates)
            {
                // A clear restarts the Z80; a new command's ISR runs on top of a test 1
                // loop and ends with its own NFINI. Either way the test 1 watchdog is
                // off. (In the ROM the new command's RET lands back in the test 1 loop,
                // 1D15H, and the watchdog keeps counting; that later error 026 is not
                // modelled.)
                watchdogActive = false;
                CancelDelayed(TestWatchdog);
            }

            if ((control & ControlWordBits.DeviceClear) != 0)
            {
                // Bit 4 restarts the Z80 (the TPE ACTIVATE-SELFTEST command is this bit
                // followed by a wait for the self-test). The firmware reset (ROM
                // 003BH-0049H) writes DLO = 8, DHI = 0 and NSTAT = 0 before the
                // self-test, and a passed self-test writes nothing more (01CAH/01D0H
                // are the failure path), so IOX +0 reads 0008H and the error bits are
                // gone. The Z80 RAM is not cleared by the reset. Work the Z80 had started is gone with it.
                CancelDelayed();
                selectedDrive = -1;
                dataOut = 0x0008;
                errorCode = ErrorCode.TRANSFER_OK;
                rsr1 &= ~(StatusRegister1Bits.HardError | StatusRegister1Bits.DeletedRecord
                          | StatusRegister1Bits.RetryOnController | StatusRegister1Bits.DeviceActive);
                rsr1 |= StatusRegister1Bits.ReadyForTransfer;
                z80StackPointer = 0;
                StopByteLoad();
            }

            if (activates)
            {
                // Loading a control word with bit 2 or bit 8 activates the controller
                // (ND-11.021.1 section 3.6): RFT drops and device active rises with the
                // IOX, so the interrupt enable in the same word cannot fire on the OLD
                // RFT. Otherwise that early interrupt is taken and IDENTed by the program and
                // the completion interrupt is lost (TPE FLOPPY-STREA-C03: "Interrupt expected
                // but not detected after transfer").
                rsr1 &= ~StatusRegister1Bits.ReadyForTransfer;
                rsr1 |= StatusRegister1Bits.DeviceActive;
            }

            // While the card sends a start program byte by byte, a control word only asks for
            // the next byte (NdFloppyDma.Load.cs).
            if (ByteLoadTakesControlWord()) return;
            LookAtControlWord(control);
            RefreshInterrupt();

            if ((control & ControlWordBits.ActivateAutoload) != 0)
            {
                if (OnAutoloadRequest != null) StartHostLoad();
                else StartByteLoad();
            }
            else if ((control & ControlWordBits.ExecuteCommand) != 0)
            {
                // Test number = bits 9-15 (ROM 1CDDH-1CDFH: port 54H >> 1), not only
                // bits 9-13 as the 3027 manual says.
                if ((control & ControlWordBits.TestMode) != 0) ExecuteTest((value >> 9) & 0x7F);
                else if ((control & ControlWordBits.EnableStreamer) != 0) ExecuteStreamerGo();
                else ExecuteFloppyGo();
            }
        }

        // The start of a floppy when the program around the emulator does it (OnAutoloadRequest).
        private void StartHostLoad()
        {
            byte unit = CurrentUnit;
            int bootAddress = OnAutoloadRequest!(unit);
            errorCode = bootAddress < 0 ? ErrorCode.NO_BOOTSTRAP_FOUND_ON_DISKETTE : ErrorCode.TRANSFER_OK;
            selectedDrive = bootAddress < 0 ? -1 : unit;
            QueueIODelay(IODELAY_FLOPPY, AutoLoadEnd, unit);
        }

        /// <summary>
        /// The interrupt levels the controller is requesting, one bit per level.
        /// </summary>
        public int InterruptBits => _interruptBits;

        /// <summary>
        /// Answers an IDENT on a level the controller is interrupting on.
        /// </summary>
        /// <param name="level">
        /// The program level being identified.
        /// </param>
        /// <returns>
        /// The ident code, or -1 when the controller is not interrupting on that level.
        /// </returns>
        public int Ident(int level)
        {
            if (level == _level && _interruptBits != 0)
            {
                // The answer takes the interrupt away and turns the enable bit off.
                rsr1 &= ~StatusRegister1Bits.InterruptEnabled;
                _interruptBits &= ~(1 << _level);
                return _identCode;
            }
            return -1;
        }

        /// <summary>
        /// Advances the work in progress by one clock; a command completes after its delay.
        /// </summary>
        public void Clock()
        {
            if (_delayedCount == 0) return;

            for (int i = 0; i < _delayed.Length; i++)
            {
                if (_delayed[i].Work == null) continue;
                if (_delayed[i].Clocks > 0)
                {
                    _delayed[i].Clocks--;
                    continue;
                }

                // Free the place first: the work often queues the next step.
                Action<int> work = _delayed[i].Work!;
                int argument = _delayed[i].Argument;
                _delayed[i].Work = null;
                _delayedCount--;
                work(argument);
            }
        }

        private void QueueIODelay(int clocks, Action<int> work, int argument)
        {
            for (int i = 0; i < _delayed.Length; i++)
            {
                if (_delayed[i].Work != null) continue;
                _delayed[i].Work = work;
                _delayed[i].Argument = argument;
                _delayed[i].Clocks = clocks;
                _delayedCount++;
                return;
            }

            throw new InvalidOperationException("the floppy card has more work waiting than the real one can have");
        }

        private void CancelDelayed()
        {
            for (int i = 0; i < _delayed.Length; i++) _delayed[i].Work = null;
            _delayedCount = 0;
        }

        private void CancelDelayed(Action<int> work)
        {
            for (int i = 0; i < _delayed.Length; i++)
            {
                if (_delayed[i].Work != work) continue;
                _delayed[i].Work = null;
                _delayedCount--;
            }
        }

        // ---- interrupt ----

        private void SetInterruptBit(bool on)
        {
            if (on) _interruptBits |= 1 << _level;
            else _interruptBits &= ~(1 << _level);
        }

        /// <summary>The interrupt is up when the enable bit and READY-FOR-TRANSFER are both on.</summary>
        private void RefreshInterrupt()
        {
            SetInterruptBit((rsr1 & StatusRegister1Bits.InterruptEnabled) != 0
                && (rsr1 & StatusRegister1Bits.ReadyForTransfer) != 0);
        }

        // ---- memory and diskette ----

        // DMA: word address -> byte address = word << 1, matching the card.
        // No memory answers: the card sees a bus error (port 50H bit 0, ROM 05E0H).
        private int DMARead(uint wordAddress)
        {
            if (!_dma.HasMemory(wordAddress << 1)) _busError = true;
            return _dma.ReadMemory16(wordAddress << 1);
        }

        private void DMAWrite(uint wordAddress, ushort data)
        {
            if (!_dma.HasMemory(wordAddress << 1)) _busError = true;
            _dma.WriteMemory16(wordAddress << 1, data);
        }

        private bool IsDeviceAttached(byte unit) => _media.IsAttached(unit);
        private bool IsDeviceReadOnly(byte unit) => _media.IsReadOnly(unit);
        private long GetDeviceFileLength(byte unit) => _media.IsAttached(unit) ? _media.Length(unit) : 0;

        private byte[]? ReadBlockFromStorage(byte unit, long position, int byteCount)
        {
            OnDriveUsed?.Invoke(unit);
            return _media.ReadBlock(unit, position, byteCount);
        }

        private void WriteBlockToStorage(byte unit, long position, byte[] data)
        {
            OnDriveUsed?.Invoke(unit);
            _media.WriteBlock(unit, position, data);
        }
    }
}
