# Changelog

All notable changes to ND100MicroCpu are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the version numbers follow
[Semantic Versioning](https://semver.org/).

## [Unreleased]

### Changed

- Renamed from NDMicroCpu to ND100MicroCpu, after the CPU family it belongs to: the repository, the
  projects and namespaces, the console machine's program file and the documentation site. The gRPC
  service keeps its old name on the wire, so existing clients still connect.

### Added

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
