# Changelog

All notable changes to NDMicroCpu are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the version numbers follow
[Semantic Versioning](https://semver.org/).

## [Unreleased]

### Added

- `ndmicrodebug --nd120`: the gRPC debugger server can run the ND-120 with the DELILAH-L micro
  code instead of the ND-110 with RASK, so another emulator can be compared against both.
- `ndmicrodebug --cover <file>`: micro code coverage of the stepped instructions, one control
  store address per line, rewritten after every `Step`. `CPU.MicroCoverage` is the hook.
- `docs/ND110-GROUP-RASK-VS-DELILAH.md`: the ND-110 instruction group (WGLOB..SZCB, CLEPU) and
  every micro routine it calls compared word by word between RASK and DELILAH-L.

### Fixed

- The gRPC service name is pinned (`NDMicroCpu.Debugger.IDebuggerService`). It used to follow
  the contract's C# namespace, so the move to this repository silently renamed the service and
  every call from the RetroCore comparison tests failed with "Service is unimplemented".
- Repository created from the ND-110 emulator repository: the micro code level CPU emulator
  (`NDMicroCpu.Core`), the console machine, the micro code command line, the web emulator, the
  gRPC debugger, the CPU test suite, the INSTRUCTION-VERIFY reference traces and the two
  microprogrammer's manuals.

### Removed

- The web emulator's "Assembly file" panel and the prebuilt ND-100 macro assembler it used.
- The NATS log destination.
