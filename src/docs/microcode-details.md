# Microcode Technical Details

How this emulator reads and executes a micro word. The page describes the ND-110 (RASK) and the ND-120
(DELILAH-L); the ND-100 shares the word layout and most of the hardware, and what differs is in
[The ND-100 in this emulator](ND100-Hardware.md). The full description of every field is in the
ND-110 and ND-120 Microprogrammer's Guide (ND-06.031.1 EN), in `src/docs/manuals` of the repository.

## The parts

```mermaid
graph TB
    subgraph "Built elsewhere"
        UC[".uc source files"]
        COMP["NDMicroAsm assembler"]
        CODE[".CODE control store images"]
    end

    subgraph "Sequence"
        CS["Control store<br/>64-bit words"]
        MIC["MIC<br/>sequencer, 4-level stack, loop counter"]
        DEC["Micro word decoder"]
    end

    subgraph "Data"
        IDB["Internal data bus"]
        ALU["ALU and work registers<br/>(BUFALU, Am2901 functions)"]
        RF["Register file<br/>16 levels"]
        MAC["MAC<br/>memory address"]
        MEM["Memory and page tables"]
    end

    subgraph "Outside the micro program"
        PIC["Interrupt controller<br/>two Am2914"]
        PANEL["Panel and 20 ms clock"]
        UART["Console UART"]
        BUS["I/O bus devices"]
    end

    UC --> COMP
    COMP --> CODE
    CODE --> CS
    MIC --> CS
    CS --> DEC
    DEC --> IDB
    DEC --> ALU
    DEC --> MIC
    IDB --> ALU
    ALU --> IDB
    RF --> IDB
    MAC --> MEM
    MEM --> IDB
    PIC --> MIC
    PANEL --> MIC
    UART --> PIC
    BUS --> PIC

    classDef development fill:#2196F3,stroke:#1565C0,stroke-width:2px,color:#fff
    classDef cpu fill:#FFA726,stroke:#F57C00,stroke-width:2px,color:#000

    class UC,COMP,CODE development
    class CS,MIC,DEC,IDB,ALU,RF,MAC,MEM,PIC,PANEL,UART,BUS cpu
```

| Part | Class in `ND100MicroCpu.Core` |
|---|---|
| The main loop | `CPU` (`Cpu.cs`; the ND-100 part is `Cpu.Nd100.cs`) |
| Control store | `ControlStore` |
| Decoded micro word | `MicroCode` |
| Sequencer | `MIC` |
| Memory address | `MAC` |
| ALU, work registers, status register | `BUFALU` |
| Interrupt controller | `InterruptSubSystem`, with two `Am2914` |
| Trap vectors | `TrapController` |

## The micro word

| Bits | Field |
|---|---|
| 0-11 | Jump address, low 12 bits. Without a jump: a constant for the data bus (bits 0-15), or the false sequence (0-3) and the test object (4-7) that bit 24 stores |
| 12-15 | A operand: a register or a bit number |
| 16-19 | B operand: a register |
| 20 | Top bit of the 13-bit jump address |
| 21 | Extra length of the micro cycle. Not used by the emulator |
| 22 | LOOP: count the loop counter one step towards zero |
| 23 | ECOND: test the condition that was stored earlier; when it is false, take the stored false sequence |
| 24 | SCOND: store the test object and the false sequence for a later test |
| 25 | In the images used here, 0: jump to the address in the word. 1: replace its low four bits, by the instruction register or the A operand as bit 42 selects |
| 26-27 | Extra length of the micro cycle. Not used by the emulator |
| 28-31 | The sequence when the condition is true or not tested: stack operation (28-29) and next address (30-31) |
| 32-36 | Command: what the word does besides its ALU work, such as a memory access or loading a register |
| 37-41 | Source of the internal data bus |
| 42-43 | MIS: an extension of the command field, and the shift linkage of the ALU |
| 44-45 | ALU mode: micro controlled, multiply, divide, or shift as the machine instruction says |
| 46-47 | Carry in: 0, 1, the C flag, or bit 0 of GPR |
| 48-49 | Where the B operand comes from |
| 50-52 | Where the A operand comes from |
| 53-54 | What happens to the low half of the status register |
| 55-57 | ALU source (Am2901) |
| 58-60 | ALU function (Am2901) |
| 61-63 | ALU destination (Am2901) |

## The sequencer

The next address is one of four:

| Value | Next address |
|---|---|
| 0 | Jump to the address in the word |
| 1 | Return: the top of the stack, plus one |
| 2 | Next: the current address plus one |
| 3 | Repeat: the same address |

The stack operation is hold (0), pop (1), load (2) or push (3). The stack is four deep.

The loop counter has six bits with a sign, counts towards zero from either side, and stops there. A new
value can be used as an operand or tested one micro instruction later; the emulator models that delay.

A test sees the result of the micro instruction before it. The sixteen test objects are:

| | | | |
|---|---|---|---|
| 0 double zero | 4 last access was a fetch | 8 reserved | 12 ALU bit 11 |
| 1 loop counter is zero | 5 one out | 9 reserved | 13 ALU bit 15, the sign |
| 2 interrupt request | 6 spare | 10 overflow | 14 ALU result is zero |
| 3 restricted mode | 7 earlier result | 11 carry | 15 machine is stopped |

## One micro instruction

`CPU.TickCpu()` runs one micro instruction, or reads the next machine instruction. A stopped ND-110 or ND-120 does
neither. A micro instruction works through the word in four steps:

1. The A and B operands are selected and the source is put on the internal data bus.
2. The ALU computes.
3. The command is carried out.
4. The condition is tested and the sequencer finds the next address.

## From a machine instruction to its micro code

When a machine instruction has ended, the next one is read from the address in P. Its top ten bits plus 6000
octal are the micro address where its micro code starts, so there are 1024 entry points from 6000 to
7777. The ND-100 uses a PROM instead.

## Interrupts and traps

Sixteen trap vectors lead to micro addresses 0-17 octal. Vectors 0-15 octal, for example page fault and
protect violation, are taken at once. Vector 16, the panel and the 20 ms clock, and vector 17, an
interrupt to a higher program level, wait until the current machine instruction has ended.

### Paging traps of the ND-110 and ND-120

Every memory access of a program goes through a page table entry, and the trap circuit looks at the permits, the ring and
the two history bits of the entry. When something is wrong the access is broken off: a read leaves DBR as it was, a write
does not reach the memory, and the next micro instruction comes from one of these vectors.

| Vector | Reason | What the micro code does |
|---|---|---|
| 1 | page fault: no read, write or fetch permit at all | copies PGS, corrects P, internal interrupt 3 on level 14 |
| 2 | protect violation: the permit is missing, or the page has a higher ring | the same with internal interrupt 2 |
| 5 | first write to a page | sets WIP and PGU in the entry (the ND-120 also the read permit), runs the instruction again |
| 4 | first use of a page | sets PGU, runs the instruction again |
| 3 | instruction fetched from a page with a lower ring | lowers the ring in PCR, runs the instruction again |

When several apply, the first in the table wins. The address word of an indirect reference may be read with a read permit or
a fetch permit. The register PGS holds the page table and page number of the last access, bit 15 for an instruction
fetch and bit 14 when a permit was missing. A program finds P one past the instruction for a data access, and at the
instruction itself for a fetch.

The interrupt controller is two Am2914 chips, modelled with their own instruction set, which the micro code
reaches with the command `EPIC`.

## Making micro code

The assembler is not in this repository. The `.uc` sources, the assembler and the token definitions are in
the [NDMicroAsm](https://github.com/RetroCoreLabs/NDMicroAsm) repository. This repository holds copies of
what it makes: a `.CODE` image, a `.LISTING.TXT` and a `.SYMBOLS.TXT` for each CPU in
`src/ND100MicroCpu.Core/microcode`.

## Looking at it while it runs

- [`ndmicrocli`](https://github.com/RetroCoreLabs/ND100MicroCpu/blob/main/src/ND100MicroCpu.Cli/README.md)
  steps micro instructions, stops at a micro address, traces one machine instruction and prints micro words
  as readable pseudo code.
- The Micro Debugger page of the
  [web emulator](https://github.com/RetroCoreLabs/ND100MicroCpu/blob/main/src/ND100MicroCpu.Web/README.md)
  steps through the listing.
- [`ndmicrodebug`](https://github.com/RetroCoreLabs/ND100MicroCpu/blob/main/src/ND100MicroCpu.Debugger/README.md)
  lets another program step machine instructions, read and write memory, and record which micro words
  were run. It has no breakpoints.
