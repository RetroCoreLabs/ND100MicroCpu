# ndmicrodebug - a gRPC server in front of the micro code CPU

Another emulator can drive this CPU one macro instruction at a time and compare itself against
it: load a register set, step, and read, write or clear memory. That is how the RetroCore ND-100
emulator's instruction tests are checked against the micro code, which is the ground truth.

The contract is code-first gRPC (protobuf-net): the messages and the service interface are in
the `ND100MicroCpu.Debugger.Contracts` project, and a client references that project or copies the
file. Every `[DataMember(Order = n)]` number is part of the wire format; change a field and the
other side must change too.

## Run it

```powershell
# from the repository root
dotnet run --project src\ND100MicroCpu.Debugger            # ND-110, RASK micro code (default)
dotnet run --project src\ND100MicroCpu.Debugger -- --nd120 # ND-120, DELILAH-L micro code
dotnet run --project src\ND100MicroCpu.Debugger -- --nd100 # ND-100, card 3033S (--nd100cx: card 3033E)
```

The server boots the CPU through its self-test with INSTRUCTION-B loaded, then listens for gRPC
on port 9000 (HTTP/2); `--port <n>` picks another port. `--nd100`, `--nd100cx`, `--nd110` and `--nd120` pick the CPU and with it the micro code; a
comparison run against several tells whether an instruction behaves the same on those machines. Start one
server per CPU, each on its own port, to compare them side by side.

The ND-100 fetches the next instruction before the current one is done. The server hides that: `Step`
returns the address of the instruction that runs next, as on the other CPUs, and an instruction that a client
changed with `Sync`, `WriteMemory` or `ClearMemory` is fetched again. The memory trace shows what the bus did,
so on the ND-100 the last read in it is the fetch of the next instruction.

`--cover <file>` records micro code coverage: after every `Step` the file is rewritten with the
control store address (octal, one per line) of every micro word the stepped instructions have
executed since the server started. The self-test is not counted. Hold the file against the
listing to see which micro words a test run never reached - that is how "every path of this
instruction is tested" becomes a number instead of an opinion.

The gRPC service name is pinned to `NDMicroCpu.Debugger.IDebuggerService` with
`[ServiceContract(Name = ...)]` on the interface. A client whose copy of the contract lacks that
name gets `Service is unimplemented` on every call, because protobuf-net.Grpc would otherwise
derive the name from the client's own namespace. With no client connected the keyboard still goes to the emulated console:
PageUp and PageDown switch the micro code log on and off, Home clears the screen.

The server listens on all network addresses of the computer, without a password. It logs to
`%LOCALAPPDATA%/trace/file-trace.txt`, or to `file-trace.<process number>.txt` when another program holds that
file. The log has no size limit.

If a serial port named COM11 can be opened the server opens it at 9600 bps, for the OPCOM console of a
real ND-110/CX; without the port it says so and carries on. The keys F1 and F2, which switched
between the real machine and the emulator, only print a line in this version: every operation is
answered by the emulator.

## The operations

| Operation | What it does |
|---|---|
| `Sync` | Loads D, P, B, L, A, T, X and STS into the current program level |
| `Step` | Runs a number of macro instructions and returns the registers, with P as the address of the next instruction; can also return every memory access the instructions made |
| `ReadMemory`, `WriteMemory` | One word, physical or through a page table |
| `ClearMemory` | Zeroes a range of physical memory, so a comparison starts from a clean image |

`ndmicrodebug-client` (the `ND100MicroCpu.Debugger.Client` project) is the smallest possible client:
it connects, steps once and prints the address of the next instruction.
