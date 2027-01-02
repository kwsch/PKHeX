using System;
using FluentAssertions;
using Xunit;
using static System.Buffers.Binary.BinaryPrimitives;

namespace PKHeX.Core.Tests.Saves;

public static class SlotOperationTests
{
    private static PK5 CreateDamagedPK5()
    {
        var pk = new PK5
        {
            Species = (ushort)Species.Snivy,
            Move1 = (ushort)Move.Tackle,
            Move2 = (ushort)Move.Leer,
            Move1_PP = 5,
            Move2_PP = 3,
            CurrentLevel = 10,
            TID16 = 12345,
            SID16 = 54321,
            OriginalTrainerName = "OT",
        };
        pk.RefreshChecksum();
        return pk;
    }

    [Fact]
    public static void Gen5BoxWriteHealsPPByDefault()
    {
        var sav = new SAV5BW();
        var pk = CreateDamagedPK5();

        var changes = sav.SetBoxSlotAtIndex(pk, 0, 0, EntityImportSettings.All);

        changes.Should().HaveFlag(EntityWriteChanges.PPHealed);
        changes.Should().HaveFlag(EntityWriteChanges.AdaptedToSave);
        changes.Should().HaveFlag(EntityWriteChanges.PokeDexUpdated);

        var read = sav.GetBoxSlotAtIndex(0, 0);
        read.Move1_PP.Should().Be(read.GetMovePP(read.Move1, read.Move1_PPUps));
        read.Move2_PP.Should().Be(read.GetMovePP(read.Move2, read.Move2_PPUps));
    }

    [Fact]
    public static void Gen5BoxWriteVerbatimPreservesUnhealedPPAndBadChecksum()
    {
        var sav = new SAV5BW();
        var pk = CreateDamagedPK5();
        ushort badChecksum = (ushort)(pk.Checksum ^ 0xBEEF);
        pk.Checksum = badChecksum;

        var changes = sav.SetBoxSlotAtIndex(pk, 0, 0, EntityImportSettings.Verbatim);

        changes.Should().Be(EntityWriteChanges.None);

        var read = (PK5)sav.GetBoxSlotAtIndex(0, 0);
        read.Move1_PP.Should().Be(5);
        read.Move2_PP.Should().Be(3);
        read.Checksum.Should().Be(badChecksum);
        sav.GetCaught((ushort)Species.Snivy).Should().BeFalse();
    }

    [Fact]
    public static void Gen5PartyToBoxSwapHealsPPWithoutUpdatingDexOrHandler()
    {
        var sav = new SAV5BW { OT = "SaveOT", TID16 = 9999 };
        var pk = CreateDamagedPK5();
        sav.SetPartySlotAtIndex(pk, 0, EntityImportSettings.Verbatim);

        var editor = new SlotEditor<object>(sav);
        var partySlot = new SlotInfoParty(0);
        var boxSlot = new SlotInfoBox(0, 0, sav);

        var result = editor.Swap(partySlot, boxSlot, out var changes);

        result.Should().Be(SlotTouchResult.Success);
        changes.Should().HaveFlag(EntityWriteChanges.PPHealed);
        changes.Should().NotHaveFlag(EntityWriteChanges.AdaptedToSave);
        changes.Should().NotHaveFlag(EntityWriteChanges.PokeDexUpdated);
        changes.Should().NotHaveFlag(EntityWriteChanges.RecordsUpdated);

        var boxed = sav.GetBoxSlotAtIndex(0, 0);
        boxed.Move1_PP.Should().Be(boxed.GetMovePP(boxed.Move1, boxed.Move1_PPUps));
        boxed.Move2_PP.Should().Be(boxed.GetMovePP(boxed.Move2, boxed.Move2_PPUps));
        sav.GetCaught((ushort)Species.Snivy).Should().BeFalse();
        sav.PartyCount.Should().Be(0);
    }

    [Fact]
    public static void Gen5PartyToBoxSwapVerbatimPreservesUnhealedPP()
    {
        var sav = new SAV5BW();
        var pk = CreateDamagedPK5();
        sav.SetPartySlotAtIndex(pk, 0, EntityImportSettings.Verbatim);

        var editor = new SlotEditor<object>(sav);
        var result = editor.Swap(new SlotInfoParty(0), new SlotInfoBox(0, 0, sav), out var changes, verbatim: true);

        result.Should().Be(SlotTouchResult.Success);
        changes.Should().Be(EntityWriteChanges.None);

        var boxed = sav.GetBoxSlotAtIndex(0, 0);
        boxed.Move1_PP.Should().Be(5);
        boxed.Move2_PP.Should().Be(3);
    }

    [Fact]
    public static void SameKindBoxSwapIsRawAndLosslessWithAtomicUndo()
    {
        var sav = new SAV5BW();
        var pk1 = CreateDamagedPK5();
        ushort badChecksum = (ushort)(pk1.Checksum ^ 0x1234);
        pk1.Checksum = badChecksum;

        var pk2 = CreateDamagedPK5();
        pk2.Species = (ushort)Species.Tepig;
        pk2.Move1_PP = 2;
        pk2.RefreshChecksum();

        sav.SetBoxSlotAtIndex(pk1, 0, 0, EntityImportSettings.Verbatim);
        sav.SetBoxSlotAtIndex(pk2, 0, 1, EntityImportSettings.Verbatim);

        Span<byte> raw0Before = stackalloc byte[sav.SIZE_BOXSLOT];
        Span<byte> raw1Before = stackalloc byte[sav.SIZE_BOXSLOT];
        sav.GetBoxSlotRaw(0, 0, raw0Before);
        sav.GetBoxSlotRaw(0, 1, raw1Before);

        var editor = new SlotEditor<object>(sav);
        var result = editor.Swap(new SlotInfoBox(0, 0, sav), new SlotInfoBox(0, 1, sav), out var changes);

        result.Should().Be(SlotTouchResult.Success);
        changes.Should().Be(EntityWriteChanges.None);

        Span<byte> raw0After = stackalloc byte[sav.SIZE_BOXSLOT];
        Span<byte> raw1After = stackalloc byte[sav.SIZE_BOXSLOT];
        sav.GetBoxSlotRaw(0, 0, raw0After);
        sav.GetBoxSlotRaw(0, 1, raw1After);

        raw0After.SequenceEqual(raw1Before).Should().BeTrue();
        raw1After.SequenceEqual(raw0Before).Should().BeTrue();

        var moved1 = (PK5)sav.GetBoxSlotAtIndex(0, 1);
        moved1.Move1_PP.Should().Be(5);
        moved1.Checksum.Should().Be(badChecksum);

        // Single undo reverts the entire swap bit-exactly.
        editor.Undo();
        editor.Changelog.CanUndo.Should().BeFalse();

        sav.GetBoxSlotRaw(0, 0, raw0After);
        sav.GetBoxSlotRaw(0, 1, raw1After);
        raw0After.SequenceEqual(raw0Before).Should().BeTrue();
        raw1After.SequenceEqual(raw1Before).Should().BeTrue();
    }

    [Fact]
    public static void SameKindPartySwapAndDeletePreserveRawData()
    {
        var sav = new SAV5BW();
        var pk1 = CreateDamagedPK5();
        pk1.Stat_HPCurrent = 7;
        pk1.Status_Condition = 1;
        ushort badChecksum = (ushort)(pk1.Checksum ^ 0x5555);
        pk1.Checksum = badChecksum;

        var pk2 = CreateDamagedPK5();
        pk2.Species = (ushort)Species.Oshawott;
        pk2.Stat_HPCurrent = 11;
        pk2.Move1_PP = 4;
        pk2.RefreshChecksum();

        sav.SetPartySlotAtIndex(pk1, 0, EntityImportSettings.Verbatim);
        sav.SetPartySlotAtIndex(pk2, 1, EntityImportSettings.Verbatim);

        var editor = new SlotEditor<object>(sav);
        var res = editor.Swap(new SlotInfoParty(0), new SlotInfoParty(1), out var changes);
        res.Should().Be(SlotTouchResult.Success);
        changes.Should().Be(EntityWriteChanges.None);

        var s0 = (PK5)sav.GetPartySlotAtIndex(0);
        var s1 = (PK5)sav.GetPartySlotAtIndex(1);
        s0.Species.Should().Be((ushort)Species.Oshawott);
        s0.Stat_HPCurrent.Should().Be(11);
        s1.Species.Should().Be((ushort)Species.Snivy);
        s1.Stat_HPCurrent.Should().Be(7);
        s1.Status_Condition.Should().Be(1);
        s1.Checksum.Should().Be(badChecksum);

        // Delete slot 0 should shift slot 1 down verbatim without altering its bad checksum or spent PP.
        editor.Delete(new SlotInfoParty(0)).Should().Be(SlotTouchResult.Success);
        sav.PartyCount.Should().Be(1);
        var shifted = (PK5)sav.GetPartySlotAtIndex(0);
        shifted.Species.Should().Be((ushort)Species.Snivy);
        shifted.Checksum.Should().Be(badChecksum);
        shifted.Move1_PP.Should().Be(5);

        // Undo restores both party members bit-exactly without updating Dex.
        editor.Undo();
        sav.PartyCount.Should().Be(2);
        ((PK5)sav.GetPartySlotAtIndex(1)).Checksum.Should().Be(badChecksum);
        sav.GetCaught((ushort)Species.Snivy).Should().BeFalse();
    }

    [Fact]
    public static void Gen3RSBoxSwapPreservesDepositorTrailer()
    {
        var sav = new SAV3RSBox();
        var pk1 = new PK3 { Species = (ushort)Species.Treecko, TID16 = 111, SID16 = 222 };
        var pk2 = new PK3 { Species = (ushort)Species.Torchic, TID16 = 333, SID16 = 444 };
        sav.SetBoxSlotAtIndex(pk1, 0, 0, EntityImportSettings.All);
        sav.SetBoxSlotAtIndex(pk2, 0, 1, EntityImportSettings.All);

        // Stamp a distinct custom depositor ID32 into slot 0's 4-byte trailer.
        Span<byte> raw0 = stackalloc byte[sav.SIZE_BOXSLOT];
        sav.GetBoxSlotRaw(0, 0, raw0);
        const uint customDepositor = 0xDEADBEEF;
        WriteUInt32LittleEndian(raw0[sav.SIZE_STORED..], customDepositor);
        sav.SetBoxSlotRaw(raw0, 0, 0);

        sav.SwapBoxSlots(0, 0, 0, 1).Should().BeTrue();

        Span<byte> swapped1 = stackalloc byte[sav.SIZE_BOXSLOT];
        sav.GetBoxSlotRaw(0, 1, swapped1);
        ReadUInt32LittleEndian(swapped1[sav.SIZE_STORED..]).Should().Be(customDepositor);
    }

    [Fact]
    public static void Gen6ConditionRevertsHoopaWithoutHealingPP()
    {
        var sav = new SAV6AO();
        var hoopa = new PK6
        {
            Species = (ushort)Species.Hoopa,
            Form = 1,
            Move1 = (ushort)Move.HyperspaceFury,
            Move1_PP = 2,
        };
        hoopa.RefreshChecksum();

        sav.SetPartySlotAtIndex(hoopa, 0, EntityImportSettings.Verbatim);

        var editor = new SlotEditor<object>(sav);
        editor.Swap(new SlotInfoParty(0), new SlotInfoBox(0, 0, sav), out var changes).Should().Be(SlotTouchResult.Success);

        changes.Should().HaveFlag(EntityWriteChanges.FormOrMoodReset);
        changes.Should().NotHaveFlag(EntityWriteChanges.PPHealed);

        var boxed = sav.GetBoxSlotAtIndex(0, 0);
        boxed.Form.Should().Be(0);
        boxed.Move1.Should().Be((ushort)Move.HyperspaceHole);
        boxed.Move1_PP.Should().Be(2); // Gen 6 boxes do not heal PP.
    }

    [Fact]
    public static void Gen4HGSSConditionHealsPPAndResetsWalkingMood()
    {
        var sav = new SAV4HGSS();
        var pk = new PK4
        {
            Species = (ushort)Species.Cyndaquil,
            Move1 = (ushort)Move.Tackle,
            Move1_PP = 4,
            WalkingMood = 42,
        };
        pk.RefreshChecksum();

        // Verbatim write preserves both.
        var rawChanges = sav.SetBoxSlotAtIndex(pk.Clone(), 0, 0, EntityImportSettings.Verbatim);
        rawChanges.Should().Be(EntityWriteChanges.None);
        var rawRead = (PK4)sav.GetBoxSlotAtIndex(0, 0);
        rawRead.Move1_PP.Should().Be(4);
        rawRead.WalkingMood.Should().Be(42);

        // Conditioned write heals PP and resets WalkingMood.
        var condChanges = sav.SetBoxSlotAtIndex(pk.Clone(), 0, 1, EntityImportSettings.SlotTransition);
        condChanges.Should().HaveFlag(EntityWriteChanges.PPHealed);
        condChanges.Should().HaveFlag(EntityWriteChanges.FormOrMoodReset);
        var condRead = (PK4)sav.GetBoxSlotAtIndex(0, 1);
        condRead.Move1_PP.Should().Be(condRead.GetMovePP(condRead.Move1, condRead.Move1_PPUps));
        condRead.WalkingMood.Should().Be(0);
    }

    [Fact]
    public static void Gen7bPartySlotInBoxPreservesSpiritMoodAndSwapUpdatesPointers()
    {
        var template = new SAV7b();
        // Set Party1 pointer in raw storage header to box slot 0, then reload as an exportable save so PokeListHeader reads it.
        var rawData = template.Data.ToArray();
        var zukanOffset = template.Blocks.BlockInfo[(int)BelugaBlockIndex.Zukan].Offset;
        WriteUInt32LittleEndian(rawData.AsSpan(zukanOffset), 0x2F120F17); // Zukan7.MAGIC
        var headerOffset = template.Blocks.BlockInfo[(int)BelugaBlockIndex.PokeListHeader].Offset;
        WriteUInt16LittleEndian(rawData.AsSpan(headerOffset), 0);
        for (int i = 1; i < 7; i++)
            WriteUInt16LittleEndian(rawData.AsSpan(headerOffset + (i * 2)), 1001);
        var sav = new SAV7b(rawData);

        var pb = new PB7
        {
            Species = (ushort)Species.Bulbasaur,
            Spirit = 123,
            Mood = 45,
        };
        pb.ResetPartyStats();
        pb.RefreshChecksum();

        sav.GetBoxSlotFlags(0, 0).IsParty().Should().Be(0);

        // Writing to slot 0 (which is in Party) should preserve SpiritMood.
        var partyChanges = sav.SetBoxSlotAtIndex(pb.Clone(), 0, 0, EntityImportSettings.SlotTransition);
        partyChanges.Should().NotHaveFlag(EntityWriteChanges.FormOrMoodReset);
        var inParty = (PB7)sav.GetBoxSlotAtIndex(0, 0);
        inParty.Spirit.Should().Be(123);
        inParty.Mood.Should().Be(45);

        // Writing to slot 1 (not in Party) should reset SpiritMood.
        var boxChanges = sav.SetBoxSlotAtIndex(pb.Clone(), 0, 1, EntityImportSettings.SlotTransition);
        boxChanges.Should().HaveFlag(EntityWriteChanges.FormOrMoodReset);
        var inBox = (PB7)sav.GetBoxSlotAtIndex(0, 1);
        inBox.Spirit.Should().NotBe(123);

        // Swapping slot 0 and slot 2 via SlotEditor updates Party1 pointer to slot 2, and Undo restores it to 0.
        var editor = new SlotEditor<object>(sav);
        editor.Swap(new SlotInfoBox(0, 0, sav), new SlotInfoBox(0, 2, sav)).Should().Be(SlotTouchResult.Success);
        sav.GetBoxSlotFlags(0, 0).IsParty().Should().Be(-1);
        sav.GetBoxSlotFlags(0, 2).IsParty().Should().Be(0);

        editor.Undo();
        sav.GetBoxSlotFlags(0, 0).IsParty().Should().Be(0);
        sav.GetBoxSlotFlags(0, 2).IsParty().Should().Be(-1);
    }

    [Fact]
    public static void SlotWriteSettingsAndFlagMasks()
    {
        var cfg = new SlotWriteSettings { WriteVerbatim = true };
        cfg.GetImportFlags().Should().Be(EntityImportFlags.None);
        cfg.GetImportSettings().Should().Be(EntityImportSettings.Verbatim);

        EntityImportSettings.Verbatim.ToString().Should().Be("Verbatim (None)");
        EntityImportSettings.All.ToString().Should().Be("Adapt, Condition, Checksum, Dex, Records");

        var noRecords = default(EntityImportSettings).Without(EntityImportFlags.Records);
        noRecords.Resolve(EntityImportFlags.All).Should().Be(EntityImportFlags.All & ~EntityImportFlags.Records);

        var onlyPP = EntityImportSettings.Verbatim.With(EntityImportFlags.Condition | EntityImportFlags.Checksum);
        onlyPP.Resolve(EntityImportFlags.All).Should().Be(EntityImportFlags.SlotTransition);
    }

    [Fact]
    public static void BlankEntitiesHaveValidChecksumsOnConstruction()
    {
        PKM[] blanks =
        [
            new PK1(),
            new PK2(),
            new SK2(),
            new PK3(),
            new CK3(),
            new XK3(),
            new PK4(),
            new BK4(),
            new RK4(),
            new PK5(),
            new PK6(),
            new PK7(),
            new PB7(),
            new PK8(),
            new PB8(),
            new PA8(),
            new PK9(),
            new PA9(),
        ];

        foreach (var pk in blanks)
        {
            pk.ChecksumValid.Should().BeTrue($"{pk.GetType().Name} blank should have a valid checksum");
            pk.Valid.Should().BeTrue($"{pk.GetType().Name} blank should be valid");
        }
    }

    [Fact]
    public static void Gen8AndGen9DeleteMoveAndSwapLeaveValidChecksums()
    {
        SaveFile[] saves =
        [
            new SAV8SWSH(),
            new SAV8BS(),
            new SAV8LA(),
            new SAV9SV(),
            new SAV9ZA(),
        ];

        foreach (var sav in saves)
        {
            var name = sav.GetType().Name;
            var pk = sav.BlankPKM;
            pk.Species = (ushort)Species.Pikachu;
            pk.CurrentLevel = 10;
            pk.RefreshChecksum();

            var editor = new SlotEditor<object>(sav);

            // Box delete via SlotEditor.Delete
            var box0 = new SlotInfoBox(0, 0, sav);
            var box1 = new SlotInfoBox(0, 1, sav);
            sav.SetBoxSlotAtIndex(pk.Clone(), 0, 0, EntityImportSettings.Verbatim);
            editor.Delete(box0).Should().Be(SlotTouchResult.Success, name);
            var clearedBox0 = sav.GetBoxSlotAtIndex(0, 0);
            clearedBox0.Species.Should().Be(0, name);
            clearedBox0.ChecksumValid.Should().BeTrue(name);
            clearedBox0.Valid.Should().BeTrue(name);

            // Box MoveOverwrite
            sav.SetBoxSlotAtIndex(pk.Clone(), 0, 0, EntityImportSettings.Verbatim);
            editor.MoveOverwrite(box0, box1).Should().Be(SlotTouchResult.Success, name);
            var vacatedBox0 = sav.GetBoxSlotAtIndex(0, 0);
            vacatedBox0.Species.Should().Be(0, name);
            vacatedBox0.ChecksumValid.Should().BeTrue(name);
            vacatedBox0.Valid.Should().BeTrue(name);

            // Party delete via SlotEditor.Delete
            var party0 = new SlotInfoParty(0);
            sav.SetPartySlotAtIndex(pk.Clone(), 0, EntityImportSettings.Verbatim);
            editor.Delete(party0).Should().Be(SlotTouchResult.Success, name);
            var clearedParty0 = sav.GetPartySlotAtIndex(0);
            clearedParty0.Species.Should().Be(0, name);
            clearedParty0.ChecksumValid.Should().BeTrue(name);
            clearedParty0.Valid.Should().BeTrue(name);

            // Party delete via SaveFile.DeletePartySlot
            sav.SetPartySlotAtIndex(pk.Clone(), 0, EntityImportSettings.Verbatim);
            sav.DeletePartySlot(0);
            var deletedParty0 = sav.GetPartySlotAtIndex(0);
            deletedParty0.Species.Should().Be(0, name);
            deletedParty0.ChecksumValid.Should().BeTrue(name);
            deletedParty0.Valid.Should().BeTrue(name);

            // Cross-kind Party -> empty Box Swap
            sav.SetPartySlotAtIndex(pk.Clone(), 0, EntityImportSettings.Verbatim);
            sav.SetBoxSlotAtIndex(sav.BlankPKM, 0, 2, EntityImportSettings.Verbatim);
            editor.Swap(new SlotInfoParty(0), new SlotInfoBox(0, 2, sav)).Should().Be(SlotTouchResult.Success, name);
            var swappedParty0 = sav.GetPartySlotAtIndex(0);
            swappedParty0.Species.Should().Be(0, name);
            swappedParty0.ChecksumValid.Should().BeTrue(name);
            swappedParty0.Valid.Should().BeTrue(name);
        }
    }

    [Fact]
    public static void Gen3RSBoxDeleteAndMoveOverwriteClearDepositorTrailer()
    {
        var sav = new SAV3RSBox();
        var pk = new PK3 { Species = (ushort)Species.Treecko, TID16 = 111, SID16 = 222 };
        const uint customDepositor = 0xDEADBEEF;

        // Delete clears depositor trailer.
        sav.SetBoxSlotAtIndex(pk.Clone(), 0, 0, EntityImportSettings.All);
        Span<byte> raw = stackalloc byte[sav.SIZE_BOXSLOT];
        sav.GetBoxSlotRaw(0, 0, raw);
        WriteUInt32LittleEndian(raw[sav.SIZE_STORED..], customDepositor);
        sav.SetBoxSlotRaw(raw, 0, 0);

        var editor = new SlotEditor<object>(sav);
        editor.Delete(new SlotInfoBox(0, 0, sav)).Should().Be(SlotTouchResult.Success);
        sav.GetBoxSlotRaw(0, 0, raw);
        ReadUInt32LittleEndian(raw[sav.SIZE_STORED..]).Should().Be(0);

        // MoveOverwrite clears vacated source depositor trailer.
        sav.SetBoxSlotAtIndex(pk.Clone(), 0, 0, EntityImportSettings.All);
        sav.GetBoxSlotRaw(0, 0, raw);
        WriteUInt32LittleEndian(raw[sav.SIZE_STORED..], customDepositor);
        sav.SetBoxSlotRaw(raw, 0, 0);

        editor.MoveOverwrite(new SlotInfoBox(0, 0, sav), new SlotInfoBox(0, 1, sav)).Should().Be(SlotTouchResult.Success);
        sav.GetBoxSlotRaw(0, 0, raw);
        ReadUInt32LittleEndian(raw[sav.SIZE_STORED..]).Should().Be(0);
    }

    [Fact]
    public static void ModifyBoxesRefreshesChecksumWithoutDexOrHandlerUpdates()
    {
        var sav9 = new SAV9SV { OT = "SaveOT", TID16 = 1234 };
        var pk9 = new PK9
        {
            Species = (ushort)Species.Sprigatito,
            CurrentLevel = 5,
            TID16 = 9999,
            OriginalTrainerName = "OtherOT",
            HandlingTrainerName = "OtherHT",
        };
        pk9.RefreshChecksum();
        sav9.SetBoxSlotAtIndex(pk9, 0, 0, EntityImportSettings.Verbatim);

        sav9.ModifyBoxes(pk => pk.HeldItem = 17, 0, 0).Should().Be(1);
        var modified9 = (PK9)sav9.GetBoxSlotAtIndex(0, 0);
        modified9.HeldItem.Should().Be(17);
        modified9.ChecksumValid.Should().BeTrue();
        modified9.Valid.Should().BeTrue();
        modified9.HandlingTrainerName.Should().Be("OtherHT");
        sav9.GetCaught((ushort)Species.Sprigatito).Should().BeFalse();

        var sav5 = new SAV5BW { OT = "SaveOT", TID16 = 1234 };
        var pk5 = CreateDamagedPK5();
        sav5.SetBoxSlotAtIndex(pk5, 0, 0, EntityImportSettings.Verbatim);

        sav5.ModifyBoxes(pk => pk.HeldItem = 17, 0, 0).Should().Be(1);
        var modified5 = (PK5)sav5.GetBoxSlotAtIndex(0, 0);
        modified5.HeldItem.Should().Be(17);
        modified5.ChecksumValid.Should().BeTrue();
        modified5.Valid.Should().BeTrue();
        modified5.OriginalTrainerName.Should().Be("OT");
        sav5.GetCaught((ushort)Species.Snivy).Should().BeFalse();
    }
}
