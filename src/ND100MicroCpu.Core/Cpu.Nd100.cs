//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using ND100MicroCpu.Core.Common;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core
{
    // The ND-100 (cards 3033S and 3033E-CX).
    //
    // The ND-100 shares the ALU, the register file, the loop counter, the sequencer stack, the
    // interrupt controller and the terminal circuit with the ND-110, and those parts are the same
    // code here. What differs is done in this file: the micro word (ND-100 Microprogramming
    // Description ND-06.018.01, pages 19-28), the jump through the instruction mapping PROM, the
    // interrupt entry, and the memory requests, which the ND-100 micro program sends out itself and
    // waits for itself.
    //
    // Micro addresses in comments are octal, from the listing of the 3033S card.
    public partial class CPU
    {
        #region ND-100 state

        const int WcsStart = 0xF00;              // 7400
        const int InterruptTable = 0x7E0;        // 3740
        const int PanelTable = 0x7F0;            // 3760
        const int ReadVectorInstruction = 5;     // PIC,RVECT in the A field

        // Commands of the ND-100 with another meaning than on the ND-110.
        const int CommandEqualToP = 8;           // 10
        const int CommandSelectRegister = 16;    // 20
        const int CommandWriteRegister = 17;     // 21
        const int CommandExamineOrIndirect = 24; // 30
        const int CommandDeposit = 25;           // 31
        const int CommandRead = 28;              // 34
        const int CommandWrite = 29;             // 35
        const int CommandIdent = 30;             // 36
        const int CommandIox = 31;               // 37

        const int BusSourceMemoryManagement = 7;
        const int BusSourceGprSignExtended = 18; // 22

        enum BusCycle
        {
            Idle,
            Read,
            Write,
            DeviceData,     // the word after IOX or IDENT: A is on the bus
            DeviceAnswer    // the word after that: the answer is in DBR
        }

        Nd100MemoryManagement? mmm;
        ushort[] mappingProm = [];

        BusCycle busCycle;
        uint busAddress;
        ushort busVirtualAddress;
        Nd100Access busAccess;
        bool busExamine;
        bool busAlternative;
        ushort readData;
        int deviceAddress;
        bool deviceIsIdent;

        bool lastTableAlternative;
        bool lastRequestWasFetch;

        ushort instruction100;
        bool mapArmed;                           // the word before this one had bit 27 set
        int interruptEntry = -1;                 // micro address the interrupt hardware puts in place of the PROM
        bool wcsLoaded;                          // LWCS has been executed since the last master clear
        bool storedAtP;                          // R=P flip-flop
        bool oneOutDetected;                     // OOD flip-flop
        bool doubleZeroDetected;                 // DZD flip-flop
        bool lastResultZero;

        /// <summary>
        /// True when this CPU is one of the two ND-100 cards.
        /// </summary>
        public bool IsNd100 => cpuType is CPUType.ND100 or CPUType.ND100CX;

        /// <summary>
        /// The memory management card. Only the ND-100 has it as a card of its own.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// The CPU is an ND-110 or an ND-120.
        /// </exception>
        public Nd100MemoryManagement MemoryManagement => mmm ?? throw new InvalidOperationException("Only the ND-100 has a memory management card.");

        /// <summary>
        /// The panel requests of the ND-100.
        /// </summary>
        public Nd100Panel PanelRequests { get; } = new Nd100Panel();

        #endregion ND-100 state

        #region Names

        /// <summary>
        /// Finds the CPU type a command line flag asks for: --nd100, --nd100cx, --nd110 or --nd120.
        /// </summary>
        /// <param name="argument">
        /// The command line argument.
        /// </param>
        /// <param name="type">
        /// The CPU type, when the argument is one of the flags.
        /// </param>
        /// <returns>
        /// True when the argument is one of the flags.
        /// </returns>
        public static bool TryGetTypeFromArgument(string argument, out CPUType type)
        {
            switch (argument.ToLowerInvariant())
            {
                case "--nd100":
                    type = CPUType.ND100;
                    return true;
                case "--nd100cx":
                    type = CPUType.ND100CX;
                    return true;
                case "--nd110":
                    type = CPUType.ND110;
                    return true;
                case "--nd120":
                    type = CPUType.ND120;
                    return true;
                default:
                    type = CPUType.ND110;
                    return false;
            }
        }

        /// <summary>
        /// The name of a CPU type and its micro code, for people to read.
        /// </summary>
        /// <param name="type">
        /// The CPU type.
        /// </param>
        /// <returns>
        /// For example "ND-110 (RASK)".
        /// </returns>
        public static string DescribeType(CPUType type) => type switch
        {
            CPUType.ND100 => "ND-100 (3033S)",
            CPUType.ND100CX => "ND-100/CX (3033E)",
            CPUType.ND120 => "ND-120 (DELILAH-L)",
            _ => "ND-110 (RASK)"
        };

        #endregion Names

        #region Start and reset

        void InitializeNd100()
        {
            mmm = new Nd100MemoryManagement(hw, memory);
            hw.panel.OnPanelInterruptEvent += Nd100PanelEvent;
            ResetNd100();
        }

        void ResetNd100()
        {
            mmm?.Clear();
            busCycle = BusCycle.Idle;
            mapArmed = wcsLoaded = false;
            interruptEntry = -1;
            storedAtP = oneOutDetected = doubleZeroDetected = lastResultZero = false;
            lastTableAlternative = lastRequestWasFetch = false;
            hw.mic.LatchMap(0);
            // Address 0 is entered by a master clear, a page fault and a protect violation. What makes
            // it a master clear is the panel request that is waiting when the first jump through the
            // mapping PROM comes (000015-000016, 003767).
            PanelRequests.MasterClear();
        }

        /// <summary>
        /// True when the last micro instruction ended a machine instruction and the next one is about to start.
        /// </summary>
        /// <remarks>
        /// On the ND-100 an interrupt entry between two instructions is not a start, unless the machine is stopped.
        /// </remarks>
        public bool AtInstructionStart => hw.mac.FETCH && (!IsNd100 || interruptEntry < 0 || hw.cpu_regs.STOP);

        /// <summary>
        /// The address of the machine instruction that is about to start. Valid between two instructions.
        /// </summary>
        /// <remarks>
        /// The P register itself is one ahead on the ND-100: the instruction has been fetched already.
        /// </remarks>
        public ushort NextInstructionAddress => IsNd100 ? hw.mac.fetch_address : (ushort)hw.alu.ReadRegisterE(RegisterEnum.P);

        /// <summary>
        /// Makes the instruction at an address the next one, for a debugger that has changed P or the memory.
        /// </summary>
        /// <param name="address">
        /// The address of the instruction.
        /// </param>
        /// <remarks>
        /// The ND-100 reads the instruction here, with its own micro code, and throws away the one it had
        /// fetched. The others read it when they start on it. The CPU is started if it was stopped.
        /// </remarks>
        public void FetchInstructionAt(ushort address)
        {
            hw.cpu_regs.STOP = false;
            hw.alu.WriteRegisterE(RegisterEnum.P, address);
            hw.mac.LatchMacAddress(address);
            if (IsNd100) FetchNd100Instruction();
        }

        /// <summary>
        /// Fetches the instruction P points at with the micro code's own routine, up to the jump into its micro code.
        /// </summary>
        void FetchNd100Instruction()
        {
            const int fetchRoutine = 0x10; // INIT, 000020: "return whenever new fetch of instruction has to be done"
            busCycle = BusCycle.Idle;
            mapArmed = false;
            hw.mic.LatchMap(fetchRoutine);
            int budget = 100000;
            do
            {
                TickCpu();
            } while (!AtInstructionStart && --budget > 0);
        }

        void Nd100PanelEvent()
        {
            switch (hw.panel.InterruptVector)
            {
                case PanelVector.MS20:
                    PanelRequests.ClockTick();
                    break;
                case PanelVector.LOAD:
                    PanelRequests.Load(hw.cpu_regs.STOP);
                    break;
                case PanelVector.STOP:
                    // The stop button sets the stop flip-flop, and that is the request.
                    hw.cpu_regs.STOP = true;
                    break;
            }
        }

        /// <summary>
        /// Loads the instruction mapping PROM of an ND-100 card.
        /// </summary>
        /// <param name="chips">
        /// The dumps of the chips b20 (address bits 0-3), b19 (bits 4-7) and b18 (bits 8-11), one
        /// after the other, 2048 bytes each with the data in the low four bits.
        /// </param>
        /// <exception cref="ArgumentException">
        /// The data is not three dumps of 2048 bytes.
        /// </exception>
        public void LoadMappingProm(byte[] chips)
        {
            const int entries = 2048;
            if (chips.Length != entries * 3)
                throw new ArgumentException($"The mapping PROM is three dumps of {entries} bytes, not {chips.Length} bytes.", nameof(chips));

            ushort[] prom = new ushort[entries];
            for (int i = 0; i < entries; i++)
            {
                prom[i] = (ushort)((chips[i] & 0x0F) | (chips[entries + i] & 0x0F) << 4 | (chips[2 * entries + i] & 0x0F) << 8);
            }
            mappingProm = prom;
        }

        #endregion Start and reset

        #region The micro instruction

        /// <summary>
        /// Executes one micro instruction of the ND-100.
        /// </summary>
        void ExecuteNd100MicroInstruction()
        {
            ushort address = ControlStoreAddress(hw.mic.map);
            hw.mac.FETCH = false;
            ulong word = hw.cs.Read(address);
            if (word == 0 || (address >= WcsStart && !wcsLoaded))
            {
                // ROM out of range: the address is in no PROM, or in the writable control store before
                // LWCS has filled it. The program gets an internal interrupt (ND-06.018.01, chapter 3).
                hw.SetInternalInterrupt(InterruptPin.ROR_II);
                mapArmed = false;
                hw.mic.LatchMap(0);
                return;
            }

            lastAddress = hw.mic.map;
            if (MicroCoverage != null) MicroCoverage[address] = true;

            microCode.DecodeNd100MicroCode(word);
            hw.cpu_regs.ARG = (ushort)word;

            bool wait = microCode.Wait;
            int command = (int)microCode.command;
            int lcAtInstructionStart = hw.mic.loopCounter;
            Nd100Fault fault = Nd100Fault.None;

            if (wait) fault = FinishRead();

            LatchNd100InternalBus();
            Execute_2_LatchALU();
            UpdateFloatingFlipFlops(command);

            if (wait)
            {
                Nd100Fault writeFault = FinishDataOut();
                if (writeFault != Nd100Fault.None) fault = writeFault;
            }

            ExecuteNd100Command(command);
            Execute_4_ConditionControl();
            hw.mic.LatchLCOperand(lcAtInstructionStart);

            ArmMappedJump();
            LoadWritableControlStore();

            if (fault != Nd100Fault.None)
            {
                // Page fault and protect violation break into the micro program: the instruction is
                // left and address 0 is entered. The word that found the fault has done its work,
                // which is what 000002 and the level change at 001476 count on for P.
                hw.SetInternalInterrupt(fault == Nd100Fault.PageFault ? InterruptPin.PAGEF : InterruptPin.PROTV);
                mapArmed = false;
                hw.mic.LatchMap(0);
            }
        }

        /// <summary>
        /// The control store cell an address reaches.
        /// </summary>
        /// <remarks>
        /// The 3033S has 2048 words of PROM and 256 words of writable control store. The mapping PROM
        /// sends the customer instructions to 7400-7413, the manual writes the same words as
        /// 4000-4013: only bit 11 and the low 8 bits pick a word. Inferred from those two facts, the
        /// address decoder on the card has not been read.
        /// </remarks>
        ushort ControlStoreAddress(ushort address)
        {
            if (cpuType == CPUType.ND100 && address >= 0x800) return (ushort)(0xF00 | address & 0xFF);
            return address;
        }

        void LatchNd100InternalBus()
        {
            Execute_1_LatchInternalBus();
            int source = (int)microCode.IDBsource;
            switch (source)
            {
                case BusSourceMemoryManagement:
                    hw.idb.Latch(MemoryManagement.Read(), "MMR");
                    break;
                case (int)IDBSource.STS:
                    // Bit 12 says that this is an ND-100. It is wired to 1: the self test writes 0 to the
                    // status register and expects to read 010000 (001640-001643).
                    hw.idb.Latch((ushort)(hw.idb.ReadWord() | 0x1000), "STS");
                    break;
                case (int)IDBSource.PEA:
                case (int)IDBSource.PES:
                    // The parity error registers come out inverted on the ND-100.
                    hw.idb.Latch((ushort)~hw.idb.ReadWord(), "PEA/PES inverted");
                    break;
                default:
                    if (source > (int)IDBSource.none && source != BusSourceGprSignExtended)
                        throw new NotSupportedException($"ND-100 bus source {Utils.Int2Oct(source)} at micro address {Utils.Int2Oct(hw.mic.map)} is not known.");
                    break;
            }
        }

        /// <summary>
        /// Clocks the flip-flops behind the floating point rounding tests.
        /// </summary>
        /// <remarks>
        /// Read from the ND-120 gate array CGA_MIC, not from the ND-100 card: both hold their value
        /// except in a shift micro instruction. "One out" is set when the bit that falls out is 1,
        /// "double zero" when the ALU result is zero twice in a row. COMM,CLFF clears them.
        /// </remarks>
        void UpdateFloatingFlipFlops(int command)
        {
            bool zero = hw.alu.ZF;
            if (command == (int)Commands.CLFF)
            {
                oneOutDetected = doubleZeroDetected = lastResultZero = false;
                return;
            }
            if (((int)hw.alu.aluDestination & 0x04) != 0)
            {
                if (shiftedOutBit != 0) oneOutDetected = true;
                if (zero && lastResultZero) doubleZeroDetected = true;
            }
            lastResultZero = zero;
        }

        void ExecuteNd100Command(int command)
        {
            ushort bus = hw.idb.ReadWord();
            switch (command)
            {
                case CommandEqualToP:
                    if (hw.alu.ZF) storedAtP = true;
                    break;
                case CommandSelectRegister:
                    MemoryManagement.Select(bus);
                    break;
                case CommandWriteRegister:
                    MemoryManagement.Write(bus);
                    break;
                case CommandExamineOrIndirect:
                    if (microCode.MIS == 0) StartExamine(BusCycle.Read, bus);
                    else StartRequest(Nd100Access.IndirectRead, bus);
                    break;
                case CommandDeposit:
                    StartExamine(BusCycle.Write, bus);
                    break;
                case CommandRead:
                    StartRequest(microCode.MIS == 0 ? Nd100Access.Fetch : Nd100Access.Read, bus);
                    break;
                case CommandWrite:
                    StartRequest(Nd100Access.Write, bus);
                    break;
                case CommandIdent:
                case CommandIox:
                    deviceAddress = bus;
                    deviceIsIdent = command == CommandIdent;
                    busCycle = BusCycle.DeviceData;
                    lastRequestWasFetch = false;
                    break;
                case (int)Commands.CLRTC:
                    hw.panel.ClearRTC();
                    PanelRequests.ClearClock();
                    break;
                default:
                    if (command > (int)Commands.LDLC)
                        throw new NotSupportedException($"ND-100 command {Utils.Int2Oct(command)} at micro address {Utils.Int2Oct(hw.mic.map)} is not known.");
                    Execute_3_Commands();
                    break;
            }
        }

        #endregion The micro instruction

        #region Memory and device requests

        void StartRequest(Nd100Access access, ushort address)
        {
            // MIS 1 page table, 2 alternative page table, 3 the one used last. A fetch always uses the page table.
            switch (microCode.MIS)
            {
                case 0:
                case 1:
                    lastTableAlternative = false;
                    break;
                case 2:
                    lastTableAlternative = true;
                    break;
            }
            busAlternative = lastTableAlternative;
            busAccess = access;
            busVirtualAddress = address;
            busExamine = false;
            busCycle = access == Nd100Access.Write ? BusCycle.Write : BusCycle.Read;
            lastRequestWasFetch = access == Nd100Access.Fetch;
        }

        void StartExamine(BusCycle cycle, ushort address)
        {
            busExamine = true;
            busAddress = MemoryManagement.TranslateExamine(address);
            busCycle = cycle;
            lastRequestWasFetch = false;
        }

        /// <summary>
        /// Ends a read in the micro instruction that waits for it: the word is clocked into DBR.
        /// </summary>
        /// <returns>
        /// The fault the read has run into.
        /// </returns>
        /// <remarks>
        /// A jump waits for the prefetch that is under way without using it (003700 against the jump
        /// table MREFJ), and the manual says a prefetch behind a jump gives no page fault. So the fault
        /// belongs to the word that reads DBR. Inferred from the micro code and the manual.
        /// </remarks>
        Nd100Fault FinishRead()
        {
            if (busCycle == BusCycle.DeviceAnswer)
            {
                hw.cpu_regs.DBR = readData;
                busCycle = BusCycle.Idle;
                return Nd100Fault.None;
            }
            if (busCycle != BusCycle.Read) return Nd100Fault.None;

            busCycle = BusCycle.Idle;
            if (busExamine)
            {
                hw.cpu_regs.DBR = BusRead(busAddress, true, PesFetch);
                return Nd100Fault.None;
            }

            if (microCode.IDBsource != IDBSource.DBR) return Nd100Fault.None;

            uint physical = MemoryManagement.Translate(busVirtualAddress, busAccess, busAlternative, out Nd100Fault fault);
            if (fault == Nd100Fault.None) hw.cpu_regs.DBR = BusRead(physical, false, busAccess == Nd100Access.Fetch ? PesFetch : (ushort)0);
            return fault;
        }

        /// <summary>
        /// Takes the word that is on the bus in the micro instruction after a write request, an IOX or an IDENT.
        /// </summary>
        /// <returns>
        /// The fault the write has run into.
        /// </returns>
        Nd100Fault FinishDataOut()
        {
            ushort data = hw.idb.ReadWord();
            if (busCycle == BusCycle.Write)
            {
                busCycle = BusCycle.Idle;
                if (busExamine)
                {
                    BusWrite(busAddress, data, true, PesFetch);
                    return Nd100Fault.None;
                }
                uint physical = MemoryManagement.Translate(busVirtualAddress, Nd100Access.Write, busAlternative, out Nd100Fault fault);
                if (fault == Nd100Fault.None) BusWrite(physical, data);
                return fault;
            }

            if (busCycle == BusCycle.DeviceData)
            {
                busCycle = BusCycle.DeviceAnswer;
                // The same word goes out on the bus and into DBR, so A keeps its value when no device
                // puts anything else there (001124-001126, 001236-001240).
                readData = data;
                if (deviceIsIdent)
                {
                    // The low two bits of the code tell the level: 4, 11, 22 and 43 octal for 10 to 13.
                    int code = iobus.Ident(10 + (deviceAddress & 0x03));
                    // Nobody answers: nothing drives the bus and A becomes 0. TPE-MON-100 B00 and B01 count on
                    // it when they start; section 6.7.4 of ND-06.015.02 only describes what an answer looks like.
                    readData = (ushort)Math.Max(code, 0);
                    if (code < 0) hw.SetInternalInterrupt(InterruptPin.IOXERR);
                }
                else
                {
                    bool isWrite = (deviceAddress & 1) != 0;
                    bool answered = iobus.Iox(deviceAddress, isWrite, data, out ushort answer);
                    if (!answered) hw.SetInternalInterrupt(InterruptPin.IOXERR);
                    else if (!isWrite) readData = answer;
                }
            }
            return Nd100Fault.None;
        }

        #endregion Memory and device requests

        #region Sequence

        /// <summary>
        /// Works out where a jump goes: the address in the word, a vectored jump, the mapping PROM or the interrupt hardware.
        /// </summary>
        ushort Nd100JumpAddress()
        {
            if (mapArmed)
            {
                // The boundary between two machine instructions, also when an interrupt or the operator
                // communication of the stopped machine comes in between. A master clear is not one:
                // the self test has yet to run.
                hw.mac.FETCH = interruptEntry != PanelTable + (int)PanelVector.MACL;
                hw.mac.fetch_address = (ushort)(hw.alu.ReadRegisterE(RegisterEnum.P) - 1);
                if (interruptEntry >= 0) return (ushort)interruptEntry;
                if (internalRtcDisabled)
                {
                    // The debugger server lets the clock and the console run once per machine instruction.
                    hw.panel.Tick(hw.cpu_regs.STOP);
                    hw.uart?.Tick();
                }
                return MappedAddress();
            }

            if (microCode.Vectored) return microCode.jmpAddress; // the property is true for a plain jump

            int low = microCode.MIS switch
            {
                0 => hw.cpu_regs.IR & 0x0F,
                1 => (hw.cpu_regs.IR >> 8) & 0x07,
                2 => hw.cpu_regs.ALD & 0x0F,
                _ => hw.alu.A_Operand & 0x0F
            };
            return (ushort)((microCode.jmpAddress & 0xFF0) | low);
        }

        /// <summary>
        /// The micro address the mapping PROM gives for the machine instruction in the instruction register.
        /// </summary>
        ushort MappedAddress()
        {
            int index = instruction100 >> 6;
            if (MemoryManagement.PrivilegedAllowed) index |= 0x400;
            return mappingProm[index];
        }

        /// <summary>
        /// Puts a machine instruction in the instruction register.
        /// </summary>
        void TakeInstruction(ushort instruction)
        {
            instruction100 = instruction;
            hw.cpu_regs.IR = instruction & 0x7FF;
            hw.cpu_regs.Operand = instruction & 0x7FF;
            storedAtP = false;
            hw.cpu_regs.COND_AddressSelect = NextAddressSelect.Jump;
            hw.cpu_regs.COND_StackControl = StackControl.Pop;
            hw.cpu_regs.COND_TestObjects = (TestObjects)0; // the destination register is P
        }

        /// <summary>
        /// Goes to the micro code of a machine instruction a debugger gives, as if it had come from memory.
        /// </summary>
        void EnterNd100Instruction(ushort instruction)
        {
            TakeInstruction(instruction);
            mapArmed = false;
            interruptEntry = -1;
            hw.mic.LatchMap(MappedAddress());
        }

        /// <summary>
        /// Bit 27: takes the machine instruction from the bus, and lets the next micro instruction jump through the mapping PROM.
        /// </summary>
        void ArmMappedJump()
        {
            mapArmed = microCode.MapJump;
            if (!mapArmed) return;

            TakeInstruction(hw.idb.ReadWord());

            interruptEntry = -1;
            if (microCode.command == Commands.CLIRQ) return;

            // The panel table is there twice, at 3760 and 3770: with a panel request the low three bits
            // are the panel number whatever the interrupt controller says, so the panel goes first.
            if (PanelRequests.TryGetRequest(hw.cpu_regs.STOP, out PanelVector vector))
            {
                interruptEntry = PanelTable + (int)vector;
                if (vector == PanelVector.MACL) PanelRequests.MasterClearTaken();
            }
            else if (microCode.bits12_15 == ReadVectorInstruction && !hw.pic.ReadInterruptRequestPin)
            {
                // Bits 0-3 of the vector are the number of the request: 0-3 for levels 10-13, 4-14 for level 14, 15 for level 15.
                interruptEntry = InterruptTable + (hw.pic.ExecuteReadVector() & 0x0F);
            }
        }

        /// <summary>
        /// Bit 26: the hardware copies addresses 36000-37777 of memory to the writable control store and goes on at address 0.
        /// </summary>
        void LoadWritableControlStore()
        {
            if (!microCode.LoadWcs) return;

            const uint firstWord = 0x3C00; // 36000
            for (int i = 0; i < 256; i++)
            {
                // Four words of memory for each micro word, the low 16 bits first (Appendix F of ND-06.018.01).
                ulong value = 0;
                for (int part = 3; part >= 0; part--)
                {
                    value = (value << 16) | memory.ReadPhysicalMemory(firstWord + (uint)(i * 4 + part));
                }
                hw.cs.Write((ushort)(0xF00 + i), value ^ 0x0FC0_0000UL); // bits 22-27 are stored inverted
            }
            wcsLoaded = true;
            hw.mic.LatchMap(0);
        }

        bool ExecuteNd100TestCondition(int testObject)
        {
            switch (testObject)
            {
                case 0: // the destination register of the machine instruction is P
                    return (hw.cpu_regs.IR & 0x07) == (int)RegisterEnum.P;
                case 2: // interrupt request. COMM,CLIRQ takes the panel out of the test.
                    if (!hw.pic.ReadInterruptRequestPin) return true;
                    return microCode.command != Commands.CLIRQ && PanelRequests.TryGetRequest(hw.cpu_regs.STOP, out _);
                case 3: // restricted mode, ring 0-1
                    return !MemoryManagement.PrivilegedAllowed;
                case 4: // the last memory request was a fetch
                    return lastRequestWasFetch;
                case 5:
                    return oneOutDetected;
                case 6:
                    return doubleZeroDetected;
                case 8: // a store has hit the word that was already fetched
                    return storedAtP || hw.alu.ZF;
                case 9: // device 300-307: the comparison of the device number, let through by the strap for a terminal on the CPU card
                    return hw.alu.ZF;
                default:
                    return ExecuteSharedTestCondition((TestObjects)testObject);
            }
        }

        #endregion Sequence
    }
}
