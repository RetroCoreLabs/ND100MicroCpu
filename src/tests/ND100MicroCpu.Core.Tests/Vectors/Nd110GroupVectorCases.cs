//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

namespace ND100MicroCpu.Core.Tests.Vectors
{
    /// <summary>
    /// The test vectors for the ND-110/ND-120 instruction group: the SINTRAN III segment helpers
    /// (1403xx and 1405xx), the bit and byte instructions (14051x) and the bank group (14070x).
    /// Every case is a state the micro code is run from; what comes out is recorded by
    /// <see cref="VectorRunner"/>, never written here. The cases are chosen from the micro code
    /// routines (RASK listing 004056-004200 and 004440-004706): every conditional branch gets a case
    /// for each arm, every list or chain shape the loops can see gets one, bank numbers other than
    /// zero are used so the LDSEG bank selects are exercised, and addresses sit at the top of the
    /// 64K word bank so the 16-bit address arithmetic wraps.
    ///
    /// Memory is 2M words on the micro code CPU (banks 0-31); RetroCore's test machine has 1M words
    /// and nd100x's 256K, so banks stay at 0-3.
    /// </summary>
    internal static class Nd110GroupVectorCases
    {
        static ushort O(string octal) => (ushort)Convert.ToUInt32(octal, 8);
        static uint Bank(ushort bank, ushort addr) => ((uint)bank << 16) | addr;

        /// <summary>Every instruction with its cases, in opcode order.</summary>
        public static List<VectorSet> All()
        {
            List<VectorSet> all = new List<VectorSet>();
            all.Add(Setpt());
            all.Add(Clept());
            all.Add(Clnreent());
            all.Add(Chreentpages());
            all.Add(Clepu());
            all.Add(Wglob());
            all.Add(Rglob());
            all.Add(Inspl());
            all.Add(Rempl());
            all.Add(Cnrek());
            all.Add(Clpt());
            all.Add(EnptRept("ENPT", "140506"));
            all.Add(EnptRept("REPT", "140507"));
            all.Add(Bit("LBIT", "140510", physical: false, store: false));
            all.Add(Bit("LBITP", "140511", physical: true, store: false));
            all.Add(Bit("SBIT", "140512", physical: false, store: true));
            all.Add(Bit("SBITP", "140513", physical: true, store: true));
            all.Add(Byte("LBYTP", "140514", store: false));
            all.Add(Byte("SBYTP", "140515", store: true));
            all.Add(TsetpRdusp("TSETP", "140516"));
            all.Add(TsetpRdusp("RDUSP", "140517"));
            all.Add(BankGroup("LASB", "140700", useB: true));
            all.Add(BankGroup("SASB", "140701", useB: true));
            all.Add(BankGroup("LACB", "140702", useB: false));
            all.Add(BankGroup("SACB", "140703", useB: false));
            all.Add(BankGroup("LXSB", "140704", useB: true));
            all.Add(BankGroup("LXCB", "140705", useB: false));
            all.Add(BankGroup("SZSB", "140706", useB: true));
            all.Add(BankGroup("SZCB", "140707", useB: false));
            return all;
        }

        static VectorSet New(string name, string opcodeOctal)
        {
            return new VectorSet { Instruction = name, Opcode = O(opcodeOctal) };
        }

        // ------------------------------------------------------------------------------------------
        // 1403xx - SINTRAN III page table helpers (CLPT1/CLPU1 004071, SEPT1 004056, CLNR1 004132,
        // CHRE1 004157). All walk a chain in bank T: [X] = next node, [X+1] = page table index,
        // [X+2] (+3) = data. The page table entry is at 0177000 | 2*index through the alternative
        // page table, which with paging off is physical bank 0.
        // ------------------------------------------------------------------------------------------

        static VectorSet Setpt()
        {
            VectorSet s = New("SETPT", "140300");
            // JXZ: X = 0 does nothing but count.
            s.Add("empty_chain").Before.X = 0;

            // One node: entry index 1 -> APT[0177002] := [X+2] with bit 11 cleared, APT[0177003] := [X+3].
            VectorCase c = s.Add("one_node");
            c.Before.X = 0x100; c.Before.T = 0;
            c.Seed(0x100, 0).Seed(0x101, 1).Seed(0x102, 0x8ABC).Seed(0x103, 0x1234).Seed(0xFE02, 0xFFFF).Seed(0xFE03, 0xFFFF);

            // Two nodes, the first with the PGU bit (bit 11) set in word 0 so the clear is visible.
            c = s.Add("two_nodes_pgu_set");
            c.Before.X = 0x100;
            c.Seed(0x100, 0x110).Seed(0x101, 1).Seed(0x102, 0x0800).Seed(0x103, 0x0001)
             .Seed(0x110, 0).Seed(0x111, 2).Seed(0x112, 0xFFFF).Seed(0x113, 0x0002)
             .Seed(0xFE02, 0).Seed(0xFE03, 0).Seed(0xFE04, 0).Seed(0xFE05, 0);

            // Index 0377 (the last page table entry pair) and a chain in bank 1.
            c = s.Add("last_entry_bank1");
            c.Before.X = 0x100; c.Before.T = 1;
            c.Seed(Bank(1, 0x100), 0).Seed(Bank(1, 0x101), 0xFF).Seed(Bank(1, 0x102), 0x4321).Seed(Bank(1, 0x103), 0x5678)
             .Seed(0xFFFE, 0).Seed(0xFFFF, 0);

            // Node at the top of the bank: X+1..X+3 wrap to 0, 1, 2.
            c = s.Add("node_wraps_bank");
            c.Before.X = 0xFFFF;
            c.Seed(0xFFFF, 0).Seed(0x0000, 3).Seed(0x0001, 0x0F0F).Seed(0x0002, 0xF0F0).Seed(0xFE06, 0).Seed(0xFE07, 0);
            return s;
        }

        static VectorSet Clept()
        {
            VectorSet s = New("CLEPT", "140301");
            s.Add("empty_chain").Before.X = 0;

            // Used entry: saved to [X+2] and cleared. Unused (zero) entry: skipped.
            VectorCase c = s.Add("one_node_used");
            c.Before.X = 0x100;
            c.Seed(0x100, 0).Seed(0x101, 1).Seed(0x102, 0).Seed(0xFE02, 0xAAAA);

            c = s.Add("one_node_unused");
            c.Before.X = 0x100;
            c.Seed(0x100, 0).Seed(0x101, 1).Seed(0x102, 0x7777).Seed(0xFE02, 0);

            c = s.Add("two_nodes_used_then_unused");
            c.Before.X = 0x100;
            c.Seed(0x100, 0x110).Seed(0x101, 1).Seed(0x102, 0).Seed(0xFE02, 0xAAAA)
             .Seed(0x110, 0).Seed(0x111, 2).Seed(0x112, 0).Seed(0xFE04, 0);

            c = s.Add("three_nodes_bank1");
            c.Before.X = 0x100; c.Before.T = 1;
            c.Seed(Bank(1, 0x100), 0x110).Seed(Bank(1, 0x101), 0x10).Seed(Bank(1, 0x102), 0).Seed(0xFE20, 0x1111)
             .Seed(Bank(1, 0x110), 0x120).Seed(Bank(1, 0x111), 0x11).Seed(Bank(1, 0x112), 0).Seed(0xFE22, 0)
             .Seed(Bank(1, 0x120), 0).Seed(Bank(1, 0x121), 0xFF).Seed(Bank(1, 0x122), 0).Seed(0xFFFE, 0x3333);

            c = s.Add("node_wraps_bank");
            c.Before.X = 0xFFFE;
            c.Seed(0xFFFE, 0).Seed(0xFFFF, 5).Seed(0x0000, 0).Seed(0xFE0A, 0xBBBB);
            return s;
        }

        static VectorSet Clnreent()
        {
            VectorSet s = New("CLNREENT", "140302");
            const ushort ptBase = 0xFE00;   // 0177000

            // A + 2 == 0 ends the instruction at once.
            VectorCase c = s.Add("a_plus_2_is_zero");
            c.Before.A = 0xFFFE; c.Before.X = 0x200; c.Before.T = 0x15;

            // One bitmap word at X+025: bits 0 and 2 -> entries 0 and 2 cleared.
            c = s.Add("one_word_bits_0_2");
            c.Before.A = 0x100; c.Before.X = 0x200; c.Before.T = 0x15;
            c.Seed(0x102, 0x1234).Seed(0x215, 0x0005);
            for (int i = 0; i < 16; i++) c.Seed((uint)(ptBase + 2 * i), (ushort)(0xE000 + i));

            // Bit 15 of the first word and bit 0 of the second (entries 15 and 16); T = 026.
            c = s.Add("two_words_bits_15_16");
            c.Before.A = 0x100; c.Before.X = 0x200; c.Before.T = 0x16;
            c.Seed(0x102, 0x1234).Seed(0x215, 0x8000).Seed(0x216, 0x0001);
            for (int i = 0; i < 32; i++) c.Seed((uint)(ptBase + 2 * i), (ushort)(0xE000 + i));

            // All ones in one word: every one of the 16 entries cleared.
            c = s.Add("one_word_all_bits");
            c.Before.A = 0x100; c.Before.X = 0x200; c.Before.T = 0x15;
            c.Seed(0x102, 0x1234).Seed(0x215, 0xFFFF);
            for (int i = 0; i < 16; i++) c.Seed((uint)(ptBase + 2 * i), (ushort)(0xE000 + i));

            // Empty bitmap: nothing cleared.
            c = s.Add("one_word_no_bits");
            c.Before.A = 0x100; c.Before.X = 0x200; c.Before.T = 0x15;
            c.Seed(0x102, 0x1234).Seed(0x215, 0);
            for (int i = 0; i < 16; i++) c.Seed((uint)(ptBase + 2 * i), (ushort)(0xE000 + i));

            // Four bitmap words (T = 030), a bit in the last one -> entry 63.
            c = s.Add("four_words_last_bit");
            c.Before.A = 0x100; c.Before.X = 0x200; c.Before.T = 0x18;
            c.Seed(0x102, 0x1234).Seed(0x215, 0).Seed(0x216, 0).Seed(0x217, 0).Seed(0x218, 0x8000);
            for (int i = 0; i < 64; i++) c.Seed((uint)(ptBase + 2 * i), (ushort)(0xE000 + i));
            return s;
        }

        static VectorSet Chreentpages()
        {
            VectorSet s = New("CHREENTPAGES", "140303");
            // Pages in bank D: [p] = next link, [p+2] = status, bit 12 = WIP. X = head slot.
            VectorCase c = s.Add("first_page_is_wip");
            c.Before.D = 0; c.Before.X = 0x100; c.Before.T = 0;
            c.Seed(0x100, 0x200).Seed(0x200, 0x300).Seed(0x202, 0x1000);

            c = s.Add("empty_list_skips");
            c.Before.D = 0; c.Before.X = 0x100;
            c.Seed(0x100, 0);

            c = s.Add("second_page_is_wip");
            c.Before.D = 0; c.Before.X = 0x100;
            c.Seed(0x100, 0x200).Seed(0x200, 0x400).Seed(0x202, 0)
             .Seed(0x400, 0x500).Seed(0x402, 0x1000);

            c = s.Add("third_page_is_wip_bank1");
            c.Before.D = 1; c.Before.X = 0x100; c.Before.T = 1;
            c.Seed(Bank(1, 0x100), 0x200).Seed(Bank(1, 0x200), 0x300).Seed(Bank(1, 0x202), 0x0FFF)
             .Seed(Bank(1, 0x300), 0x400).Seed(Bank(1, 0x302), 0xEFFF)
             .Seed(Bank(1, 0x400), 0).Seed(Bank(1, 0x402), 0x1000);

            // No page is WIP: the walk runs off the end of the list.
            c = s.Add("no_wip_page");
            c.Before.D = 0; c.Before.X = 0x100;
            c.Seed(0x100, 0x200).Seed(0x200, 0x300).Seed(0x202, 0).Seed(0x300, 0).Seed(0x302, 0);

            c = s.Add("wip_page_at_top_of_bank");
            c.Before.D = 0; c.Before.X = 0x100;
            c.Seed(0x100, 0xFFFE).Seed(0xFFFE, 0).Seed(0x0000, 0x1000);
            return s;
        }

        static VectorSet Clepu()
        {
            VectorSet s = New("CLEPU", "140304");
            // As CLEPT, and for a used entry with the PGU bit (bit 11) set the page is marked in the
            // page-map table at L: bit (entry & 036) in word L + ((entry & 0740) >> 5) - see 004101-004114.
            s.Add("empty_chain").Before.X = 0;

            VectorCase c = s.Add("used_pgu_set");
            c.Before.X = 0x100; c.Before.L = 0x300;
            c.Seed(0x100, 0).Seed(0x101, 1).Seed(0x102, 0).Seed(0xFE02, 0x0801).Seed(0x300, 0);

            c = s.Add("used_pgu_clear");
            c.Before.X = 0x100; c.Before.L = 0x300;
            c.Seed(0x100, 0).Seed(0x101, 1).Seed(0x102, 0).Seed(0xFE02, 0x0001).Seed(0x300, 0);

            c = s.Add("unused_entry");
            c.Before.X = 0x100; c.Before.L = 0x300;
            c.Seed(0x100, 0).Seed(0x101, 1).Seed(0x102, 0x5555).Seed(0xFE02, 0).Seed(0x300, 0);

            // Entry 0x0BFF: bit field 036 -> bit 15, word field 0740 -> word 31 of the map.
            c = s.Add("pgu_high_bit_and_word");
            c.Before.X = 0x100; c.Before.L = 0x300;
            c.Seed(0x100, 0).Seed(0x101, 2).Seed(0x102, 0).Seed(0xFE04, 0x0BFF).Seed(0x31F, 0);

            c = s.Add("two_nodes_pgu_then_unused_bank1");
            c.Before.X = 0x100; c.Before.L = 0x1000; c.Before.T = 1;
            c.Seed(Bank(1, 0x100), 0x110).Seed(Bank(1, 0x101), 3).Seed(Bank(1, 0x102), 0).Seed(0xFE06, 0x0841).Seed(0x1002, 0x0100)
             .Seed(Bank(1, 0x110), 0).Seed(Bank(1, 0x111), 4).Seed(Bank(1, 0x112), 0).Seed(0xFE08, 0);
            return s;
        }

        // ------------------------------------------------------------------------------------------
        // 1405xx - WGLOB/RGLOB and the segment page lists (S3K1 004440, WGB1 004442 .. REPK2 004560).
        // ------------------------------------------------------------------------------------------

        static VectorSet Wglob()
        {
            VectorSet s = New("WGLOB", "140500");
            VectorCase c = s.Add("zeros");
            c.Before.T = 0; c.Before.A = 0; c.Before.D = 0;
            c = s.Add("small_banks");
            c.Before.T = 1; c.Before.A = 0x40; c.Before.D = 2;
            c = s.Add("all_bits");
            c.Before.T = 0xFFFF; c.Before.A = 0xFFF8; c.Before.D = 0xFFFF;
            return s;
        }

        static VectorSet Rglob()
        {
            VectorSet s = New("RGLOB", "140501");
            VectorCase c = s.Add("zeros");
            c.Before.T = 0x1111; c.Before.A = 0x2222; c.Before.D = 0x3333;   // must be replaced
            c = s.Add("small_banks");
            c.Stbnk = 1; c.Stsrt = 0x40; c.Cmbuk = 2;
            c = s.Add("all_bits");
            c.Stbnk = 0xFFFF; c.Stsrt = 0xFFF8; c.Cmbuk = 0xFFFF;
            c = s.Add("mixed");
            c.Stbnk = 0x0101; c.Stsrt = 0x8000; c.Cmbuk = 0x0303;
            return s;
        }

        static VectorSet Inspl()
        {
            VectorSet s = New("INSPL", "140502");
            // B = segment descriptor (head at STBNK:[B+7]), X = page entry in CMBUK, T = tag word.
            VectorCase c = s.Add("empty_list");
            c.Before.B = 0x40; c.Before.X = 0x80; c.Before.T = 0x53;
            c.Seed(0x47, 0).Seed(0x80, 0).Seed(0x81, 0).Seed(0x83, 0);

            c = s.Add("non_empty_list");
            c.Before.B = 0x40; c.Before.X = 0x80; c.Before.T = 0x55;
            c.Seed(0x47, 0x90).Seed(0x90, 0).Seed(0x91, 0x23).Seed(0x93, 0x11).Seed(0x80, 0).Seed(0x81, 0).Seed(0x83, 0);

            // Banks 1 and 2, STSRT 0x40: segment index (B - STSRT) >> 1 = 4, marker 7.
            c = s.Add("empty_list_banks_stsrt");
            c.Stbnk = 1; c.Stsrt = 0x40; c.Cmbuk = 2;
            c.Before.B = 0x48; c.Before.X = 0x80; c.Before.T = 0x1234;
            c.Seed(Bank(1, 0x4F), 0).Seed(Bank(2, 0x80), 0).Seed(Bank(2, 0x81), 0).Seed(Bank(2, 0x83), 0);

            c = s.Add("non_empty_list_banks");
            c.Stbnk = 1; c.Stsrt = 0x40; c.Cmbuk = 2;
            c.Before.B = 0x48; c.Before.X = 0x80; c.Before.T = 0xFFFF;
            c.Seed(Bank(1, 0x4F), 0x90).Seed(Bank(2, 0x90), 0).Seed(Bank(2, 0x91), 7).Seed(Bank(2, 0x93), 0x11)
             .Seed(Bank(2, 0x80), 0).Seed(Bank(2, 0x81), 0).Seed(Bank(2, 0x83), 0);

            // B below STSRT: the index subtraction goes negative.
            c = s.Add("b_below_stsrt");
            c.Stsrt = 0x1000;
            c.Before.B = 0x40; c.Before.X = 0x80; c.Before.T = 1;
            c.Seed(0x47, 0).Seed(0x80, 0).Seed(0x81, 0).Seed(0x83, 0);

            // X at the top of the bank: X+1 and X+3 wrap to 0 and 2. B+7 wraps too.
            c = s.Add("x_and_b_wrap");
            c.Before.B = 0xFFFC; c.Before.X = 0xFFFE; c.Before.T = 0x7E;
            c.Seed(0x0003, 0).Seed(0xFFFE, 0).Seed(0xFFFF, 0).Seed(0x0001, 0);
            return s;
        }

        static VectorSet Rempl()
        {
            VectorSet s = New("REMPL", "140503");
            // Page entries in CMBUK: [X] = next, [X+1] = previous page, or the anchor marker
            // (segment index with low bits set) for the first page. Head slot at STBNK:(STSRT + 2*marker)|7.
            VectorCase c = s.Add("only_page");
            c.Before.X = 0x80;
            c.Seed(0x47, 0x80).Seed(0x80, 0).Seed(0x81, 0x23);

            c = s.Add("last_of_two");
            c.Before.X = 0x90;
            c.Seed(0x47, 0x80).Seed(0x80, 0x90).Seed(0x81, 0x23).Seed(0x90, 0).Seed(0x91, 0x80);

            c = s.Add("first_of_two");
            c.Before.X = 0x80;
            c.Seed(0x47, 0x80).Seed(0x80, 0x90).Seed(0x81, 0x23).Seed(0x90, 0).Seed(0x91, 0x80);

            c = s.Add("middle_of_three");
            c.Before.X = 0x90;
            c.Seed(0x47, 0x80).Seed(0x80, 0x90).Seed(0x81, 0x23).Seed(0x90, 0xA0).Seed(0x91, 0x80).Seed(0xA0, 0).Seed(0xA1, 0x90);

            // Marker low bits 1 and 2 (not only 3) must count as "first page".
            c = s.Add("only_page_marker_bits_01");
            c.Before.X = 0x80;
            c.Seed(0x45, 0x80).Seed(0x80, 0).Seed(0x81, 0x21);
            c = s.Add("only_page_marker_bits_10");
            c.Before.X = 0x80;
            c.Seed(0x47, 0x80).Seed(0x80, 0).Seed(0x81, 0x22);

            // Banks 1/2 and STSRT 0x40, marker 7: head slot (0x40 + 14) | 7 = 0x4F.
            c = s.Add("first_of_two_banks_stsrt");
            c.Stbnk = 1; c.Stsrt = 0x40; c.Cmbuk = 2;
            c.Before.X = 0x80;
            c.Seed(Bank(1, 0x4F), 0x80).Seed(Bank(2, 0x80), 0x90).Seed(Bank(2, 0x81), 7).Seed(Bank(2, 0x90), 0).Seed(Bank(2, 0x91), 0x80);

            c = s.Add("middle_of_three_banks");
            c.Stbnk = 1; c.Stsrt = 0x40; c.Cmbuk = 2;
            c.Before.X = 0x90;
            c.Seed(Bank(1, 0x4F), 0x80).Seed(Bank(2, 0x80), 0x90).Seed(Bank(2, 0x81), 7).Seed(Bank(2, 0x90), 0xA0)
             .Seed(Bank(2, 0x91), 0x80).Seed(Bank(2, 0xA0), 0).Seed(Bank(2, 0xA1), 0x90);

            // A previous pointer of 0 with no marker bits: the "predecessor" is word 0.
            c = s.Add("prev_is_zero_no_marker");
            c.Before.X = 0x90;
            c.Seed(0x0000, 0x90).Seed(0x90, 0).Seed(0x91, 0);

            c = s.Add("page_at_top_of_bank");
            c.Before.X = 0xFFFF;
            c.Seed(0x47, 0xFFFF).Seed(0xFFFF, 0).Seed(0x0000, 0x23);
            return s;
        }

        static VectorSet Cnrek()
        {
            VectorSet s = New("CNREK", "140504");
            // Bitmap of 8 words at STBNK:X, page table entries at T:(0174000 + 2*bit).
            VectorCase c = s.Add("bit_0");
            c.Before.A = 0x10; c.Before.X = 0x20;
            c.Seed(0x12, 0).Seed(0x20, 1).Seed(0xF800, 0xDEAD);
            for (uint k = 0x21; k <= 0x27; k++) c.Seed(k, 0);

            c = s.Add("no_bits");
            c.Before.A = 0x10; c.Before.X = 0x20;
            c.Seed(0x12, 0).Seed(0xF800, 0xDEAD);
            for (uint k = 0x20; k <= 0x27; k++) c.Seed(k, 0);

            c = s.Add("bits_0_and_15_word0");
            c.Before.A = 0x10; c.Before.X = 0x20;
            c.Seed(0x12, 0).Seed(0x20, 0x8001).Seed(0xF800, 0x1111).Seed(0xF81E, 0x2222);
            for (uint k = 0x21; k <= 0x27; k++) c.Seed(k, 0);

            c = s.Add("last_word_bit_127");
            c.Before.A = 0x10; c.Before.X = 0x20;
            c.Seed(0x12, 0);
            for (uint k = 0x20; k <= 0x26; k++) c.Seed(k, 0);
            c.Seed(0x27, 0x8000).Seed(0xF8FE, 0x3333);

            c = s.Add("all_bits_word3");
            c.Before.A = 0x10; c.Before.X = 0x20;
            c.Seed(0x12, 0);
            for (uint k = 0x20; k <= 0x27; k++) c.Seed(k, (ushort)(k == 0x23 ? 0xFFFF : 0));
            for (int i = 48; i < 64; i++) c.Seed((uint)(0xF800 + 2 * i), (ushort)(0x4000 + i));

            // The segment's logical address (STBNK[A+2]) is not 0: SINTRAN L segment 90 has
            // LOGAD 000100. The micro code reads that word at 004531 and masks it with 1700 at
            // 004533; this case shows whether the page-table walk starts at 0174000 or at the
            // segment's own first page. Both candidate entries hold a value so either write shows.
            c = s.Add("bit_0_logad_100");
            c.Before.A = 0x10; c.Before.X = 0x20;
            c.Seed(0x12, 0x40).Seed(0x20, 1).Seed(0xF800, 0x1111).Seed(0xF880, 0x2222);
            for (uint k = 0x21; k <= 0x27; k++) c.Seed(k, 0);

            c = s.Add("bit_0_bitmap_bank1_pt_bank2");
            c.Stbnk = 1;
            c.Before.A = 0x10; c.Before.X = 0x20; c.Before.T = 2;
            c.Seed(Bank(1, 0x12), 0).Seed(Bank(1, 0x20), 1).Seed(Bank(2, 0xF800), 0xDEAD);
            for (uint k = 0x21; k <= 0x27; k++) c.Seed(Bank(1, (ushort)k), 0);
            return s;
        }

        static VectorSet Clpt()
        {
            VectorSet s = New("CLPT", "140505");
            // Chain in CMBUK from X: [X] = next, [X+3] = descriptor -> APT entry B = (desc | 0176000) << 1.
            // Bit 15 of A: clear the entry; clear: save a non-zero entry to [X+2] first.
            VectorCase c = s.Add("empty_chain_clear_mode");
            c.Before.X = 0; c.Before.A = 0x8000;

            c = s.Add("one_node_clear_mode");
            c.Before.X = 0x40; c.Before.A = 0x8000;
            c.Seed(0x40, 0).Seed(0x43, 1).Seed(0xF802, 0x1234);

            c = s.Add("two_nodes_clear_mode");
            c.Before.X = 0x40; c.Before.A = 0x8000;
            c.Seed(0x40, 0x50).Seed(0x43, 1).Seed(0xF802, 0x1234).Seed(0x50, 0).Seed(0x53, 2).Seed(0xF804, 0x5678);

            c = s.Add("save_mode_used_then_unused");
            c.Before.X = 0x40; c.Before.A = 0;
            c.Seed(0x40, 0x50).Seed(0x42, 0).Seed(0x43, 1).Seed(0xF802, 0x1234).Seed(0x50, 0).Seed(0x52, 0).Seed(0x53, 2).Seed(0xF804, 0);

            c = s.Add("save_mode_three_nodes");
            c.Before.X = 0x40; c.Before.A = 0x7FFF;   // bit 15 clear with every other bit set
            c.Seed(0x40, 0x50).Seed(0x42, 0).Seed(0x43, 0x10).Seed(0xF820, 0xAAAA)
             .Seed(0x50, 0x60).Seed(0x52, 0).Seed(0x53, 0x11).Seed(0xF822, 0xBBBB)
             .Seed(0x60, 0).Seed(0x62, 0).Seed(0x63, 0x12).Seed(0xF824, 0xCCCC);

            // Descriptor 01777 -> B = 0177776, the top entry; descriptor 02000 -> aliases entry 0.
            c = s.Add("descriptor_top_and_alias");
            c.Before.X = 0x40; c.Before.A = 0x8000;
            c.Seed(0x40, 0x50).Seed(0x43, 0x3FF).Seed(0xFFFE, 0x1111).Seed(0x50, 0).Seed(0x53, 0x400).Seed(0xF800, 0x2222);

            c = s.Add("chain_in_bank2_save_mode");
            c.Cmbuk = 2;
            c.Before.X = 0x40; c.Before.A = 0;
            c.Seed(Bank(2, 0x40), 0).Seed(Bank(2, 0x42), 0).Seed(Bank(2, 0x43), 3).Seed(0xF806, 0x4444);

            c = s.Add("node_at_top_of_bank");
            c.Before.X = 0xFFFD; c.Before.A = 0x8000;
            c.Seed(0xFFFD, 0).Seed(0x0000, 4).Seed(0xF808, 0x5555);
            return s;
        }

        static VectorSet EnptRept(string name, string opcodeOctal)
        {
            VectorSet s = New(name, opcodeOctal);
            // Chain in CMBUK: [X] = next, [X+2] = descriptor word 0, [X+3] = word 1 -> B. Writes APT[B]
            // := word0 & mask, APT[B+1] := X >> 2. ENPT masks bit 11, REPT bits 15 and 11.
            VectorCase c = s.Add("empty_chain");
            c.Before.X = 0;

            c = s.Add("one_node_bits_15_11_set");
            c.Before.X = 0x40;
            c.Seed(0x40, 0).Seed(0x42, 0x8A5A).Seed(0x43, 3).Seed(0xF806, 0xFFFF).Seed(0xF807, 0xFFFF);

            c = s.Add("one_node_all_ones");
            c.Before.X = 0x40;
            c.Seed(0x40, 0).Seed(0x42, 0xFFFF).Seed(0x43, 3).Seed(0xF806, 0).Seed(0xF807, 0);

            c = s.Add("one_node_zero_word");
            c.Before.X = 0x40;
            c.Seed(0x40, 0).Seed(0x42, 0).Seed(0x43, 3).Seed(0xF806, 0xFFFF).Seed(0xF807, 0xFFFF);

            c = s.Add("two_nodes");
            c.Before.X = 0x40;
            c.Seed(0x40, 0x80).Seed(0x42, 0x0800).Seed(0x43, 1).Seed(0xF802, 0).Seed(0xF803, 0)
             .Seed(0x80, 0).Seed(0x82, 0x8000).Seed(0x83, 2).Seed(0xF804, 0).Seed(0xF805, 0);

            c = s.Add("chain_in_bank1_descriptor_top");
            c.Cmbuk = 1;
            c.Before.X = 0x40;
            c.Seed(Bank(1, 0x40), 0).Seed(Bank(1, 0x42), 0x1234).Seed(Bank(1, 0x43), 0x3FF).Seed(0xFFFE, 0).Seed(0xFFFF, 0);

            // X >> 2 of a high X, and a node at the top of the bank.
            c = s.Add("node_at_top_of_bank");
            c.Before.X = 0xFFFC;
            c.Seed(0xFFFC, 0).Seed(0xFFFE, 0x5A5A).Seed(0xFFFF, 5).Seed(0xF80A, 0).Seed(0xF80B, 0);
            return s;
        }

        // ------------------------------------------------------------------------------------------
        // 14051x - bit and byte instructions (LBT1 004636 .. SBT4 004671, LBYP1 004602 .. SBYPU 004617,
        // TSTP1 004622, RDUP1 004627).
        // ------------------------------------------------------------------------------------------

        static VectorSet Bit(string name, string opcodeOctal, bool physical, bool store)
        {
            VectorSet s = New(name, opcodeOctal);
            // X = bit array start, A = bit index (word = A >> 4, bit = A & 017), K = the bit.
            // Physical variants take the bank from T.
            int[] bits = { 0, 1, 7, 8, 14, 15, 16, 17, 31, 32, 255 };
            ushort[] words = { 0x5A5A, 0xA5A5, 0xFFFF, 0x0000 };
            for (int w = 0; w < words.Length; w++)
            {
                for (int i = 0; i < bits.Length; i++)
                {
                    int kMax = store ? 2 : 1;
                    for (int k = 0; k < kMax; k++)
                    {
                        VectorCase c = s.Add($"word_{words[w]:X4}_bit_{bits[i]}" + (store ? $"_k{k}" : ""));
                        c.Before.X = 0x1C0; c.Before.A = (ushort)bits[i]; c.Before.T = 0;
                        c.Before.STS = (ushort)(k == 1 ? 0x0004 : 0);   // K is STS bit 2
                        for (int n = 0; n < 16; n++) c.Seed((uint)(0x1C0 + n), (ushort)(n % 2 == 0 ? words[w] : (ushort)~words[w]));
                    }
                }
            }
            // Bank 3 and an array at the top of the bank: X + (A >> 4) wraps.
            VectorCase t = s.Add("bank3_wraps" + (store ? "_k1" : ""));
            t.Before.X = 0xFFFE; t.Before.A = 0x25; t.Before.T = (ushort)(physical ? 3 : 0);
            t.Before.STS = (ushort)(store ? 0x0004 : 0);
            ushort bank = (ushort)(physical ? 3 : 0);
            t.Seed(Bank(bank, 0xFFFE), 0x1234).Seed(Bank(bank, 0xFFFF), 0x5678).Seed(Bank(bank, 0x0000), 0x9ABC);
            if (physical)
            {
                VectorCase b1 = s.Add("bank1_bit_5" + (store ? "_k0" : ""));
                b1.Before.X = 0x200; b1.Before.A = 5; b1.Before.T = 1; b1.Before.STS = 0;
                b1.Seed(Bank(1, 0x200), 0xFFFF).Seed(Bank(1, 0x201), 0);
            }
            return s;
        }

        static VectorSet Byte(string name, string opcodeOctal, bool store)
        {
            VectorSet s = New(name, opcodeOctal);
            // D = bank, T = word address of the byte array, X = byte index; even byte is the high half.
            // SBYTP stores the low byte of A.
            int[] idx = { 0, 1, 2, 3, 0x10, 0x11, 0xFFFF };
            ushort[] vals = { 0x00, 0xFF, 0x5A, 0x1A5 };   // 0x1A5: only the low byte goes to memory
            for (int i = 0; i < idx.Length; i++)
            {
                int vMax = store ? vals.Length : 1;
                for (int v = 0; v < vMax; v++)
                {
                    VectorCase c = s.Add($"byte_{idx[i]:X}" + (store ? $"_val_{vals[v]:X}" : ""));
                    c.Before.D = 0; c.Before.T = 0x300; c.Before.X = (ushort)idx[i]; c.Before.A = store ? vals[v] : (ushort)0xEEEE;
                    for (int n = 0; n < 12; n++) c.Seed((uint)(0x300 + n), (ushort)(0xABCD + n));
                    c.Seed(0x300 + 0x7FFF, 0x1122);   // for byte index 0xFFFF
                }
            }
            VectorCase b = s.Add("bank3_wraps" + (store ? "_val_7E" : ""));
            b.Before.D = 3; b.Before.T = 0xFFFF; b.Before.X = 3; b.Before.A = 0x7E;
            b.Seed(Bank(3, 0xFFFF), 0x1234).Seed(Bank(3, 0x0000), 0x5678).Seed(Bank(3, 0x0001), 0x9ABC);
            VectorCase b1 = s.Add("bank1_byte_1" + (store ? "_val_81" : ""));
            b1.Before.D = 1; b1.Before.T = 0x300; b1.Before.X = 1; b1.Before.A = 0x81;
            b1.Seed(Bank(1, 0x300), 0xCAFE);
            return s;
        }

        static VectorSet TsetpRdusp(string name, string opcodeOctal)
        {
            VectorSet s = New(name, opcodeOctal);
            // T = bank, X = word address. TSETP: A := old word, word := -1. RDUSP: A := word, cache bypassed.
            ushort[] vals = { 0x0000, 0xFFFF, 0x1234, 0x8000 };
            for (int v = 0; v < vals.Length; v++)
            {
                VectorCase c = s.Add($"bank0_val_{vals[v]:X4}");
                c.Before.T = 0; c.Before.X = 0x400; c.Before.A = 0x7777;
                c.Seed(0x400, vals[v]);
            }
            VectorCase b = s.Add("bank3_top_word");
            b.Before.T = 3; b.Before.X = 0xFFFF; b.Before.A = 0;
            b.Seed(Bank(3, 0xFFFF), 0x0001);
            VectorCase b1 = s.Add("bank1_word0");
            b1.Before.T = 1; b1.Before.X = 0; b1.Before.A = 0xFFFF;
            b1.Seed(Bank(1, 0), 0x4321);
            return s;
        }

        // ------------------------------------------------------------------------------------------
        // 14070x - the bank group (S3K2 004672 .. SZCB1 004706). Opcode bits 3-5 hold a displacement
        // 0-7 added to the address. Segment-bank forms use STBNK:B, core-map forms CMBUK:X.
        // ------------------------------------------------------------------------------------------

        static VectorSet BankGroup(string name, string baseOctal, bool useB)
        {
            VectorSet s = New(name, baseOctal);
            ushort baseOp = O(baseOctal);
            ushort[] banks = { 0, 1, 3 };
            for (int bi = 0; bi < banks.Length; bi++)
            {
                for (int disp = 0; disp < 8; disp++)
                {
                    VectorCase c = s.Add($"bank{banks[bi]}_disp{disp}", (ushort)(baseOp | (disp << 3)));
                    if (useB) c.Stbnk = banks[bi]; else c.Cmbuk = banks[bi];
                    c.Before.B = (ushort)(useB ? 0x1C8 : 0x7777);
                    c.Before.X = (ushort)(useB ? 0x7777 : 0x1C8);
                    c.Before.A = (ushort)(0x1000 + disp);
                    for (int n = 0; n < 8; n++) c.Seed(Bank(banks[bi], (ushort)(0x1C8 + n)), (ushort)(0x1100 + n));
                }
            }
            // Address 0177777 with displacement 7: wraps to 6 inside the same bank.
            VectorCase w = s.Add("bank1_top_wraps", (ushort)(baseOp | (7 << 3)));
            if (useB) w.Stbnk = 1; else w.Cmbuk = 1;
            w.Before.B = (ushort)(useB ? 0xFFFF : 0); w.Before.X = (ushort)(useB ? 0 : 0xFFFF); w.Before.A = 0x5A5A;
            w.Seed(Bank(1, 0xFFFF), 0x1111).Seed(Bank(1, 0x0006), 0x2222);
            // The other global set to a different bank must not matter.
            VectorCase o = s.Add("other_global_differs", baseOp);
            if (useB) { o.Stbnk = 2; o.Cmbuk = 3; } else { o.Cmbuk = 2; o.Stbnk = 3; }
            o.Before.B = 0x1C8; o.Before.X = 0x1C8; o.Before.A = 0xA5A5;
            o.Seed(Bank(2, 0x1C8), 0x3333).Seed(Bank(3, 0x1C8), 0x4444);
            return s;
        }
    }
}
