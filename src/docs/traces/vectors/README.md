# ND-110/ND-120 instruction group test vectors

One `.vec` file per instruction of the ND-110/ND-120 group: the SINTRAN III page table helpers
(SETPT, CLEPT, CLNREENT, CHREENTPAGES, CLEPU at 14030x), the segment page list helpers (WGLOB,
RGLOB, INSPL, REMPL, CNREK, CLPT, ENPT, REPT at 14050x), the bit and byte instructions (LBIT,
LBITP, SBIT, SBITP, LBYTP, SBYTP, TSETP, RDUSP at 14051x) and the bank group (LASB, SASB, LACB,
SACB, LXSB, LXCB, SZSB, SZCB at 14070x). 29 files, 609 cases.

Every file is written by the micro code CPU - `Nd110GroupVectorTests.GenerateVectors` in
`tests/ND100MicroCpu.Core.Tests/Vectors` - from the case tables in `Nd110GroupVectorCases.cs`. The
generator runs each case on the RASK micro code and again on DELILAH-L and refuses to write a file
on which the two disagree. Nothing in these files is typed by hand.

## What a case holds

```
case NAME
regs D P B L A T X STS      the registers before (octal)
glob STBNK STSRT CMBUK      the WGLOB globals in force
mem ADDR VALUE              the physical words seeded before the run (bank << 16 | word)
words W0 [W1 ..]            the instruction, placed at P
after D P B L A T X STS     the registers after
trace R|W ADDR VALUE        every memory access the micro code made, in order
memafter ADDR VALUE         every seeded or touched word after the run
ucode ADDR ..               the control store addresses executed
end
```

Everything is octal so a C program reads it with `strtoul(.., 8)` and nothing else. Memory is
zero before the seeds are written, the alternative page table is the identity (paging off), and
the instruction runs at program level 0.

## Who reads them

- `tests/ND100MicroCpu.Core.Tests/Vectors/Nd110GroupVectorTests.cs` here: `VectorFilesMatchTheMicroCode`
  re-runs every case on both micro codes and fails if a file no longer describes what the micro
  code does; `VectorsExecuteEveryMicroWordOfTheGroup` fails if any micro word of the group is no
  longer reached. The three `COND,IRQ` exits (RASK 004070, 004117, 004601) are excluded by name:
  they need an interrupt pending during the instruction, which a vector cannot provide.
- RetroCore `Emulated.Tests/ND110/ND110_GroupVectorTests.cs`: replays the copies in its
  `ND110/Vectors` folder against the RetroCore ND-100 CPU - registers, the ordered memory trace,
  memory after.
- nd100x `tests/test_nd110_vectors.c`: replays the copies in its `tests/vectors` folder -
  registers and memory after (nd100x has no per-instruction memory trace).

## How the cases were chosen

From the micro code routines, not from the manuals: every conditional branch has a case for each
arm, every chain or list shape the loops can see (empty, one node, first, middle, last, three
nodes) has one, bank numbers other than zero are used so the LDSEG bank selects are exercised, and
addresses sit at the top of the 64K word bank so the 16-bit address arithmetic wraps. Banks stay at
0-3 because nd100x's test machine has 256K words.

## Regenerating

After a CPU change that is meant to change the group's behaviour, from `src`:

```powershell
dotnet test tests\ND100MicroCpu.Core.Tests -nodeReuse:false --filter "FullyQualifiedName~GenerateVectors"
```

then copy the files to the two consumers and say so in the commit. If the two micro codes
disagree the generator stops and names the case.
