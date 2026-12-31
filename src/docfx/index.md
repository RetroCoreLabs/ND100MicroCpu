# ND100MicroCpu

A micro code level emulator of the Norsk Data ND-100, ND-110 and ND-120 CPUs: it runs the real
control store images of two ND-100 cards, of RASK (ND-110) and of DELILAH-L (ND-120) one 64-bit micro word at a time, with the ALU, register file, memory
management, interrupt system, UART and operator panel modelled from the schematics and the
microprogramming manuals. The macro instruction set is whatever the micro code makes it, which is
what makes this emulator the reference other ND-100 emulators are checked against. The source,
the issues and the releases are on [GitHub](https://github.com/RetroCoreLabs/ND100MicroCpu).

- **[Run it in the browser](https://retrocorelabs.github.io/ND100MicroCpu/emulator/)** - the web emulator with all four CPUs.
- **[Micro code debugger](https://retrocorelabs.github.io/ND100MicroCpu/emulator/Debugger)** - pick a CPU, and step through its own micro code with the
  listing beside it.
- **[Guides](../docs/ND110-Boot-Process.md)** - the boot process, the OPCOM console, single step,
  the micro word, the back-wiring PROM, the INSTRUCTION-B test campaign and the reference traces.
- **[The ND-100 in this emulator](../docs/ND100-Hardware.md)** - what is different on the ND-100 and the
  ND-100/CX, and what is not modelled.
- **[API reference](api/index.md)** - the Core library, the command line engine and the debugger
  contract, from the XML documentation.

The repository holds:

- **ND100MicroCpu.Core** - the CPU and its hardware blocks, the memory, the control store loader and
  the BPUN program loader.
- **ND100MicroCpu** (the Machine project) - the console emulator: boots INSTRUCTION-B over the bus and
  runs it with the keyboard as the console.
- **ndmicrocli** - a command line for exploring the micro code on the running CPU: single-step micro
  code, run one macro instruction, render control store words as pseudo code.
- **ND100MicroCpu.Web** - the same CPU in the browser (Blazor WebAssembly) with register, ALU, interrupt
  and memory views.
- **ndmicrodebug** and **ndmicrodebug-client** - a gRPC server and a sample client so another emulator
  can step this CPU and compare registers and memory; the contract is in ND100MicroCpu.Debugger.Contracts.

The two microprogrammer's manuals are PDFs; they are not on this site but in the repository under
`src/docs/manuals`.
