# The ND-100 in this emulator

The emulator runs the micro code of two ND-100 CPU cards:

| CPU | Card | Micro code | Start with |
|---|---|---|---|
| ND-100 | 3033S | `ND-100-3033S`, 48 bit floating point | `--nd100` |
| ND-100/CX | 3033E | `ND-100-3033E-CX`, 48 bit floating point, with the commercial, SINTRAN and stack instructions | `--nd100cx` |

The images are the contents of the PROM chips on the cards. The ALU, the register file, the loop
counter, the interrupt controller and the terminal circuit are the same code as for the ND-110.
This page describes what is different.

## The micro word

64 bits, as on the ND-110, with these differences (ND-100 Microprogramming Description, ND-06.018.01):

| Bits | On the ND-100 |
|---|---|
| 0-11 | Jump address, 12 bits |
| 20-21 | Length of the micro cycle. 3 is WAIT: wait for the end of the memory or device request |
| 25 | Jump with the low four address bits from the instruction, the load switch or the A field |
| 26 | Load the writable control store |
| 27 | Take the machine instruction from the bus; the next jump goes through the mapping PROM |

## From machine instruction to micro code

The upper ten bits of the instruction, and one bit that says whether privileged instructions are
allowed, address a PROM of 2048 words that holds the micro address. The `.MAP` file next to each
control store image is that PROM. When an interrupt or a panel request waits, the jump goes to a
table instead: 3740-3757 octal for the interrupt levels, 3760-3767 for the panel.

Micro address 0 is entered by a master clear, a page fault, a protect violation and a jump to a
control store address that holds nothing (ROM out of range).

Between two instructions P is one ahead, because the next instruction has been fetched already. An
interrupt is taken at that fetch.

## Memory

The micro program sends out each request itself, for a fetch, an operand, an indirect address or a
physical address, and collects the answer in a WAIT word. The memory management card checks the
permit bits and the ring of the page, and keeps the paging status register. The micro program
reaches the registers of that card with a select, a write and a read command.

## The writable control store

The machine instruction LWCS (143500 octal) copies memory addresses 36000-37777 to 256 micro words. Customer
instructions executed before that give an illegal instruction interrupt.

## In the programs

| Program | On the ND-100 |
|---|---|
| `ND100MicroCpu`, `ndmicrocli`, `ndmicrodebug` | `--nd100` or `--nd100cx` picks the card |
| `ndmicrocli` | `runit` also shows the micro words that fetch the next instruction. The register list shows P one ahead and says so |
| `ndmicrodebug` | `Step` returns the address of the next instruction, as on the other CPUs, and fetches it again when a client has changed P or the memory |
| Web emulator | The CPU box in the menu picks the card |

## What is not there

- No display panel. The panel status register reads 0, and the micro code runs the operator
  communication on the terminal. TPE says so when it starts: "The clock is not updated (display panel wrong or
  unexisting)".
- No cache card. The cache status register says so.
- The 3033S also existed with micro code for 32 bit floating point. It is not included.

## Not read from an ND-100 drawing

No drawing of the 3033 card has been read. Three details come from the gates of the ND-120:

- the order in which the panel requests are served, and what clears them;
- the flip-flops behind the two rounding tests of the floating point routines;
- the bit that is shifted in at the top of a double right shift, which is the carry of the adder.

Three more are worked out from the PROM contents, the micro code and the manual:

- the top address bit of the mapping PROM is "privileged instructions allowed";
- on the 3033S every control store address from 4000 octal up reaches the writable control store, by its
  low eight bits;
- a page fault on a read is taken in the micro word that uses the data.

The codes of the memory error check are those of ND-06.015.02 sections 5.7 and 5.8. Two details are not in that text: the
test bits of `TRR ECCR` also act when a word is read, and PES shows the error code when the check is disabled.

The micro code of the ND-100 passes its own self-test, all areas of INSTRUCTION-B that apply to the
card, and the paging test program with them.
