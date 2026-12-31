# ND100MicroCpu.Web - the emulator in the browser

The same micro code CPU compiled to WebAssembly, with pages that show what the hardware is doing:
the register file, the ALU internals, the interrupt controller, the memory, a micro code debugger
that steps the control store one word at a time with the listing beside it, and a terminal page
that boots a program and talks to it.

## Run it

The current version is at <https://retrocorelabs.github.io/ND100MicroCpu/emulator/>. To run it from the source:

```powershell
# from the repository root
dotnet run --project src\ND100MicroCpu.Web
```

Then open the address the development server prints (https://localhost:5001 by default). The
browser fetches the control store image and its listing from `wwwroot\Assets`; those files are
copies of `ND100MicroCpu.Core\microcode` and a test fails when they drift apart. Refresh them with
`src\eng\sync-web-assets.ps1`.

Publishing (`dotnet publish -c Release`) ahead-of-time compiles the WebAssembly, which needs the
`wasm-tools` workload (`dotnet workload install wasm-tools`) and takes several minutes. The published
version is much faster: an ND-100 at the prompt ran at 140 kHz in it, against 5 kHz with `dotnet run`.

The browser must support WebAssembly exception handling; an older one stops at the loading circle.

## Pages

| Page | What it shows |
|---|---|
| Micro Debugger | A box to pick the CPU, which loads its micro code. The control store listing with the current micro address, single step, breakpoints on micro addresses, and the decoded fields of the current micro word |
| View MicroCode | The listing on its own |
| Registerfile, ALU, Interrupts | The register file per program level, the ALU internals and the two Am2914 chips, live |
| RAM | The physical memory |
| ND-110 Debugger | The registers. A mock-up on every CPU type: its Step, Run, Reset and breakpoint buttons only move a marker in a text and do not reach the CPU |
| Terminal | The console of the running machine, 80 characters by 24 lines or more, with power, reset, lamps and the usual operator commands |
| Floppy | Floppy controller 1 with unit 0 and unit 1, and the Norsk Data software archive. Search the archive, insert a floppy and start it, run one program from it, or use an image of your own (floppy image or BPUN). Choose the floppy card with DMA or the older one without. A floppy that was written to can be saved. `?disk=<id>` opens the page with a floppy of the archive |

The CPU type (ND-100, ND-100/CX, ND-110 or ND-120) is chosen in the preferences panel of the navigation menu and
remembered in the browser. The program title and some headings say ND-110 whichever CPU is picked.

The speed shown on the Terminal page counts micro cycles. An ND-110 or ND-120 that is stopped at the prompt
does nothing in a cycle, so its number is much higher there than when it works; an ND-100 keeps running
micro code that polls the console.
