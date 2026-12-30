# The ND-110 instruction group: RASK versus DELILAH-L

**Date:** 2026-10-28
**Question:** does the ND-120 (DELILAH-L micro code) run the ND-110 instruction group the same
way as the ND-110 (RASK micro code)? The group is the SINTRAN III segment helpers and the bit,
byte and bank instructions at opcodes 1405xx and 1407xx:

| Entry | Micro address | Entry | Micro address |
|---|---|---|---|
| WGLOB | 005700 | LBIT | 005710 |
| RGLOB | 005701 | LBITP | 005711 |
| INSPL | 005702 | SBIT | 005712 |
| REMPL | 005703 | SBITP | 005713 |
| CNREK | 005704 | LBYTP | 005714 |
| CLPT | 005705 | SBYTP | 005715 |
| ENPT | 005706 | TSETP | 005716 |
| REPT | 005707 | RDUSP | 005717 |
| LASB, SASB, LACB, SACB | 005720-005723 | LXSB, LXCB, SZSB, SZCB | 005724-005727 |
| CLEPU | 005764 | | |

The earlier claim in the RetroCore validation plan ("ND-120 has no new macro instructions") came
from comparing the dispatch maps at 006000-007750 only. This note compares the routine bodies.

## Method

The comparison is on the binary control store words in `ND100MicroCpu.Core/microcode/*.CODE`, not
on the listing text (the two listings are formatted differently and leave out field defaults in
different places, so a text diff is noise).

1. Both `.CODE` images were loaded the way `ControlStore.LoadFromByteArray` does it: ten bytes
   per record, two of address, eight of word, little endian, and bits 22-27 inverted for the
   ND-110 image.
2. Routines were aligned by **label**, not by address. The shared subroutines sit one address
   apart in the two stores (`WGB1` is 004442 in RASK and 004443 in DELILAH-L), so a raw address
   compare would report everything as different.
3. The labels compared are every label in the RASK symbol file in the address windows
   004071-004710 (the routine bodies, `CLPT1`/`CLPU1` through `SZCB1`), 005700-005727 (the
   entries) and 005764 (`CLEPU`): 132 labels, 472 micro words. The length of each routine was
   taken from the listing (the words from a label up to the next label).
4. For each word the 13-bit jump address field (bits 0-11 and bit 20, `MicroCode.cs`) was
   compared by the label it points at. When the word's IDB source is `ARG` (bits 37-41 = 4)
   those bits are a constant, not an address, and were compared as a constant.
5. Three bits were masked out: bit 21 (the "+25 ns" slow cycle) and bits 26-27 (branch delay).
   `MicroCode.cs` decodes them, nothing in `Cpu.cs` or `MIC.cs` reads them, and on the hardware
   they only stretch the clock.

## Result

**Every word of the group and of every routine it calls is the same in RASK and DELILAH-L**,
apart from the three timing bits. The jump targets resolve to the same labels on both sides.
There is no instruction in this group that the ND-120 executes differently from the ND-110, so
one oracle is enough for it, and a vector set generated on either micro code is valid for both.

Words that first looked different and were not:

- `IDBS,ALU` written in one listing and left out in the other: `ALU` is encoding 0 of the IDB
  source field, so the words are the same.
- `A,0` in RASK versus `B,Z` in DELILAH-L: the same register select.
- Words with an address field that is not a jump (`COND,RESTR F,NEXT` words in `MVW2`..`MVW8`,
  and `IDBS,ARG` constants such as `600`, `740`, `1700` in `CLPT1` and `CNRE1`): the raw field
  is identical; it only resolves to a different label because the low address region is laid out
  differently in the two stores.
- Label spelling: the DELILAH-L symbols use the letter O where RASK has the digit 0 (`MVWO`
  versus `MVW0`, `BSETO` versus `BSET0`). Same routines.

## A real difference that is NOT in the group

The address window also holds the **IDENT** routine (`IDNT1`, `ID10`, `ID12`, `ID13`, `IDX`),
and that one does differ: DELILAH-L has an extra label `ID12B`, `ID12+3` is a different word
(xor `0A00002F89001000` after masking) and the `ARG` constants at `ID12+0` and `ID10+1` are
000340 in DELILAH-L against 000350 in RASK. IDENT is how SINTRAN finds which device
interrupted, so this is worth its own comparison before the ND-120 is used for interrupt work.
Not analysed further here.

## Reproducing it

The comparison was done with a throw-away script against the two `.CODE`, `.SYMBOLS.TXT` and
`.LISTING.TXT` files in `ND100MicroCpu.Core/microcode`. The rules above are the whole method; a
unit test that locks the result in belongs in `tests/ND100MicroCpu.Core.Tests` and is listed as
future work in the instruction verification plan.
