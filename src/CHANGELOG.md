# Changelog

All notable changes to ND100MicroCpu are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the version numbers follow
[Semantic Versioning](https://semver.org/).

## [Unreleased]

### Fixed

- The interrupt controller follows the gates of the Am2914 datasheet. The group flip-flop is loaded by Master Clear, Load
  Status and Read Vector only, Read Vector moves the fence in both chips, Read Status gives back the word that was loaded,
  and the vector word is the number of the request. A vector read took place twice in one micro word before.
- ND-100: the paging status tells a page fault from a ring violation (bit 14), as ND's test program PAGING expects.
- The floppy card with DMA: formatting a diskette or a single track in any of the formats, error codes in the order the
  card looks for them, the status of the last command in the extended status, bus errors for memory that is not there, and "drive
  not ready" for the tape side, which has no drive. ND's test program FLOPPY-STREAM passes all its tests on all four CPUs.
- The floppy card without DMA: the time-out after 1.5 seconds, and formatting with another sector size.
- A track of a diskette can have another format than the rest. Such a track lives until the diskette is taken out; an image
  that is saved holds the tracks in the format of the image only, or the whole diskette once every track has the new format.
- The floppy page of the web emulator inserts the floppy named by `?disk=` also when the address changes while the page is open.
- The reference traces in `docs/traces` are made again. The interrupt traces of the ND-120 show the IOX errors now, and the direct
  `TRA IIC` trace has the interrupts enabled; it gave 0 for everything before.
- ND-110 and ND-120: a stopped CPU goes through the STOP routine of the micro code, as the panel request of the stop
  flip-flop makes it do. The first `WAIT` after a master clear did not stop the program before.
- ND-100 and ND-110: the automatic start and lock lines were read upside down in the console status register, so
  the RESTART button started from the load switch.
- ND-110 and ND-120: the panel takes commands of every length, says that it has room for a command, and keeps its
  answer over a clock tick. The calendar runs, and reading it gives one moment in time. TPE no longer says "The
  clock is not updated".
- ND-110 and ND-120: page faults, protect violations, the "page used" and "written in page" traps and the ring-down trap
  now work as in the trap circuit of the ND-120 gate array, and the micro code does the rest. Instructions are fetched
  through the page tables. `MOVEW` between page tables works, and ND's test program PAGING passes all its tests.
- Two ND-120 emulators in one program disturbed each other during a master clear.
- Programs that send characters with a parity bit, such as MACM, showed wrong letters. The console interface now
  uses the word length the program sets, 5 to 8 bits, and the screens show seven bits, as the terminals did.
- ND-110 and ND-120: `IOX` to an output register changed the A register to the last word read from memory. ND's
  test program FLOPPY-FU found it.
- All CPUs: log texts are only built when the log is on. A running program takes about a seventh of the time it did.
- ND-110 and ND-120: a master clear of a stopped CPU did not run the master clear routine, so the reset button and
  a second start in the web emulator led nowhere.
- `IDENT` with no interrupting device gives 0 in A and an IOX error on every CPU; TPE counts on it when it starts.
- An access to memory that is not there gives a memory-out-of-range interrupt with PEA and PES.

### Changed

- The terminal page of the web emulator is new: the console follows the size of the window with room for 80 by 24
  characters, scrolls back a few hundred lines, and takes pasted text. Lamps and operator commands are beside it.
- Renamed from NDMicroCpu to ND100MicroCpu, after the CPU family it belongs to: the repository, the
  projects and namespaces, the console machine's program file and the documentation site. The gRPC
  service keeps its old name on the wire, so existing clients still connect.

### Added

- The error correction register of the memory (`TRR ECCR`) with simulated errors, correction of one wrong bit on the
  cards of the ND-100 and ND-110, the parity bits of the ND-120, and the parity error interrupt with PEA and PES. ND's
  test program INSTRUCTION now runs to its end on all four CPUs.
- Floppies. The card with DMA reads and writes floppy images and starts them with `1560$` or `21560&`. The
  older card without DMA has its start program in a PROM and starts the first versions of FLO-MON.
- The floppy page of the web emulator: search the Norsk Data software archive, put a floppy in unit 0 or 1 of the controller,
  start it, run a single program from it, or use an image of your own.
- `--floppy <file>` and `--pio` in the console machine.
- The ND-100 (card 3033S) and the ND-100/CX (card 3033E), running the micro code of their own PROM
  chips: `--nd100` and `--nd100cx` in the console machine, `ndmicrocli` and `ndmicrodebug`, and the CPU box of the web emulator. See
  `docs/ND100-Hardware.md`.
- `ndmicrodebug --port <n>` and the same for `ndmicrodebug-client`. Several servers can run at once; a
  second one writes its log to a file with its process number in the name.
- `CPU.NextInstructionAddress`, `CPU.FetchInstructionAt` and `CPU.StartIfStopped`, for a debugger that steps the
  CPU. On the ND-100 the P register is one ahead between two instructions.
- Tests for the debugger server on all four CPU types.
- The micro debugger in the web emulator has its own CPU box. A switch goes back to micro address 0, shows and
  decodes the micro code of the new CPU, and clears the breakpoints of the old one.
- The web emulator is published at https://retrocorelabs.github.io/ND100MicroCpu/emulator/.
- `ndmicrodebug --nd120`: the gRPC debugger server can run the ND-120 with the DELILAH-L micro
  code instead of the ND-110 with RASK, so another emulator can be compared against both.
- `ndmicrodebug --cover <file>`: micro code coverage of the stepped instructions, one control
  store address per line, rewritten after every `Step`. `CPU.MicroCoverage` is the hook.
- `docs/traces/vectors/*.vec`: 609 test vectors for the 29 ND-110/ND-120 group instructions
  (SETPT..CLEPU, WGLOB..REPT, LBIT..RDUSP, LASB..SZCB), written by the micro code and checked
  equal on RASK and DELILAH-L. Two tests keep them honest: the files still match the micro code,
  and together they execute every micro word of the group but the three interrupt exits.
  RetroCore and nd100x replay the copies they hold; the first replay found three RetroCore
  defects (CLEPU bank, CLPT save-mode clear, SETPT read order and final X).
- `docs/ND110-GROUP-RASK-VS-DELILAH.md`: the ND-110 instruction group (WGLOB..SZCB, CLEPU) and
  every micro routine it calls compared word by word between RASK and DELILAH-L.

### Fixed

- A double right shift shifted in 0 at the top instead of the carry of the adder. The ND-100 multiply
  gave wrong answers with it. In 770,000 shifts of random multiplications on each of the ND-110 and
  the ND-120 the carry was never set, so no wrong answer is known there.
- "Power on & boot" in the web emulator waits for the operator prompt before it types the load command.
- The gRPC service name is pinned (`NDMicroCpu.Debugger.IDebuggerService`). It used to follow
  the contract's C# namespace, so the move to this repository silently renamed the service and
  every call from the RetroCore comparison tests failed with "Service is unimplemented".
- Repository created from the ND-110 emulator repository: the micro code level CPU emulator
  (`ND100MicroCpu.Core`), the console machine, the micro code command line, the web emulator, the
  gRPC debugger, the CPU test suite, the INSTRUCTION-VERIFY reference traces and the two
  microprogrammer's manuals.

### Removed

- The web emulator's "Assembly file" panel and the prebuilt ND-100 macro assembler it used.
- The NATS log destination.
