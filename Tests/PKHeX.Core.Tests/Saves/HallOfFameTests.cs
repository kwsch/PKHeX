using System;
using FluentAssertions;
using Xunit;

namespace PKHeX.Core.Tests.Saves;

public class HallOfFameTests
{
    [Theory]
    [InlineData(LanguageID.English, GameVersion.GS, 0x321A, 0x24EB, 0x3D96)]
    [InlineData(LanguageID.English, GameVersion.C, 0x32C0, 0x24EC, 0x3E3C)]
    [InlineData(LanguageID.Japanese, GameVersion.GS, 0x32B0, 0x24CC, 0x3AA8)]
    [InlineData(LanguageID.Japanese, GameVersion.C, 0x32B0, 0x24CE, 0x3AA8)]
    [InlineData(LanguageID.Korean, GameVersion.GS, 0x325C, 0x24E3, 0x3DD8)]
    public void Gen2OffsetsMatchAllLocalizations(LanguageID language, GameVersion version, int expectedHof, int expectedCount, int expectedEnd)
    {
        var sav = new SAV2(language, version);
        var offsets = new SAV2Offsets(sav);

        offsets.HallOfFame.Should().Be(expectedHof);
        offsets.HallOfFameCount.Should().Be(expectedCount);
        (offsets.HallOfFame + HallOfFameReader2.GetSize(sav.Japanese)).Should().Be(expectedEnd);
    }

    [Theory]
    [InlineData(LanguageID.English, GameVersion.GS)]
    [InlineData(LanguageID.Japanese, GameVersion.GS)]
    public void Gen2RegisterShiftDeleteAndTerminator(LanguageID language, GameVersion version)
    {
        var sav = new SAV2(language, version);
        var hof = sav.HallOfFame;

        var first = new PK2(jp: sav.Japanese)
        {
            Species = (ushort)Species.Typhlosion,
            CurrentLevel = 65,
            TID16 = 12345,
            DV16 = 0x2AAA,
            Nickname = sav.Japanese ? "バクフーン" : "BLAST",
        };
        sav.SetPartySlotAtIndex(first, 0);
        sav.HallOfFameCount = hof.RegisterParty(sav, sav.HallOfFameCount);
        sav.HallOfFameCount.Should().Be(1);
        hof.GetWinCount(0).Should().Be(1);
        hof.GetTeamMemberCount(0).Should().Be(1);
        hof.GetEntity(0, 0).IsShiny.Should().BeTrue();
        hof.GetEntity(0, 1).SpeciesRaw.Should().Be(PokeList2.SlotEmpty);

        var second = new PK2(jp: sav.Japanese)
        {
            Species = (ushort)Species.Unown,
            CurrentLevel = 25,
            TID16 = 54321,
            DV16 = 0x0000,
            Nickname = sav.Japanese ? "アンノーン" : "UNOWN",
        };
        sav.SetPartySlotAtIndex(second, 0);
        sav.HallOfFameCount = hof.RegisterParty(sav, sav.HallOfFameCount);
        sav.HallOfFameCount.Should().Be(2);
        hof.GetWinCount(0).Should().Be(2);
        hof.GetEntity(0, 0).Species.Should().Be((ushort)Species.Unown);
        hof.GetEntity(0, 0).DisplayForm.Should().Be(0);
        hof.GetWinCount(1).Should().Be(1);
        hof.GetEntity(1, 0).Species.Should().Be((ushort)Species.Typhlosion);

        hof.Delete(0);
        hof.GetWinCount(0).Should().Be(1);
        hof.GetEntity(0, 0).Species.Should().Be((ushort)Species.Typhlosion);
        hof.GetWinCount(1).Should().Be(0);
    }

    [Fact]
    public void Gen4RingBufferChecksumAndDelete()
    {
        var sav = new SAV4Pt(new byte[SaveUtil.SIZE_G4RAW]);
        var hof = sav.GetHallOfFame();

        var pk1 = new PK4
        {
            Species = (ushort)Species.Garchomp,
            CurrentLevel = 70,
            TID16 = 11111,
            SID16 = 22222,
            Nickname = "CHOMP",
            OriginalTrainerName = "RED",
            Move1 = (ushort)Move.Earthquake,
        };
        sav.SetPartySlotAtIndex(pk1, 0);
        hof.RegisterParty(sav, new DateTime(2026, 5, 1));

        var pk2 = new PK4
        {
            Species = (ushort)Species.Rotom,
            Form = 2,
            CurrentLevel = 78,
            TID16 = 11111,
            SID16 = 22222,
            Nickname = "WASH",
            OriginalTrainerName = "RED",
            Move1 = (ushort)Move.HydroPump,
        };
        sav.SetPartySlotAtIndex(pk2, 0);
        hof.RegisterParty(sav, new DateTime(2026, 5, 2));

        sav.SetHallOfFame(hof);

        var reloaded = sav.GetHallOfFame();
        reloaded.TotalEntriesCount.Should().Be(2);
        reloaded.StoredCount.Should().Be(2);
        reloaded.Checksum.Should().Be(Checksums.CRC16_CCITT(reloaded.Data[..^2]));
        reloaded.GetDisplayEntry(0).GetEntity(0).Species.Should().Be((ushort)Species.Rotom);
        reloaded.GetDisplayEntry(0).GetEntity(0).Form.Should().Be(2);
        reloaded.GetDisplayEntry(1).GetEntity(0).Species.Should().Be((ushort)Species.Garchomp);

        reloaded.DeleteDisplayEntry(0);
        reloaded.TotalEntriesCount.Should().Be(1);
        reloaded.StoredCount.Should().Be(1);
        reloaded.GetDisplayEntry(0).GetEntity(0).Species.Should().Be((ushort)Species.Garchomp);

        sav.SetHallOfFame(reloaded);
        var afterDelete = sav.GetHallOfFame();
        afterDelete.TotalEntriesCount.Should().Be(1);
        afterDelete.Checksum.Should().Be(Checksums.CRC16_CCITT(afterDelete.Data[..^2]));
        afterDelete.GetDisplayEntry(0).GetEntity(0).Species.Should().Be((ushort)Species.Garchomp);
    }

    [Fact]
    public void Gen5FirstRingBufferAndUnlockFlags()
    {
        // BW: sets both FlagGameClear (0x960) and FlagHallOfFame (0x97B)
        var bw = new SAV5BW(new byte[SaveUtil.SIZE_G5RAW]);
        var firstPk = new PK5
        {
            Species = (ushort)Species.Serperior,
            CurrentLevel = 55,
            TID16 = 12345,
            SID16 = 54321,
            Nickname = "SERP",
            OriginalTrainerName = "HILBERT",
            Move1 = (ushort)Move.LeafBlade,
        };
        bw.SetPartySlotAtIndex(firstPk, 0);
        bw.HallOfFameFirst.Entry.RegisterParty(bw, new DateTime(2026, 5, 1));
        var hofBw = bw.GetHallOfFame();
        hofBw.RegisterParty(bw, new DateTime(2026, 5, 1));

        var secondPk = new PK5
        {
            Species = (ushort)Species.Volcarona,
            CurrentLevel = 80,
            TID16 = 12345,
            SID16 = 54321,
            Nickname = "MOTH",
            OriginalTrainerName = "HILBERT",
            Move1 = (ushort)Move.QuiverDance,
        };
        bw.SetPartySlotAtIndex(secondPk, 0);
        hofBw.RegisterParty(bw, new DateTime(2026, 5, 2));
        bw.SetHallOfFame(hofBw);

        bw.EventWork.GetEventFlag(EventWork5.FlagGameClear).Should().BeTrue();
        bw.EventWork.GetEventFlag(EventWork5BW.FlagHallOfFame).Should().BeTrue();
        bw.HallOfFameFirst.HasData.Should().BeTrue();
        bw.HallOfFameFirst.Entry.GetEntity(0).Species.Should().Be((ushort)Species.Serperior);

        var reloadedBw = bw.GetHallOfFame();
        reloadedBw.RecordCount.Should().Be(2);
        reloadedBw.GetDisplayEntry(0).GetEntity(0).Species.Should().Be((ushort)Species.Volcarona);
        reloadedBw.GetDisplayEntry(1).GetEntity(0).Species.Should().Be((ushort)Species.Serperior);

        reloadedBw.DeleteDisplayEntry(0);
        reloadedBw.RecordCount.Should().Be(1);
        reloadedBw.GetDisplayEntry(0).GetEntity(0).Species.Should().Be((ushort)Species.Serperior);

        // B2W2: sets FlagGameClear (0x960)
        var b2 = new SAV5B2W2(new byte[SaveUtil.SIZE_G5RAW]);
        b2.SetPartySlotAtIndex(firstPk, 0);
        var hofB2 = b2.GetHallOfFame();
        hofB2.RegisterParty(b2, new DateTime(2026, 5, 3));
        b2.SetHallOfFame(hofB2);

        b2.EventWork.GetEventFlag(EventWork5.FlagGameClear).Should().BeTrue();
        b2.GetHallOfFame().RecordCount.Should().Be(1);
        b2.GetHallOfFame().GetDisplayEntry(0).GetEntity(0).Species.Should().Be((ushort)Species.Serperior);
    }

    [Fact]
    public void ShowdownExportGen456RoundTrip()
    {
        var settings = BattleTemplateExportSettings.Showdown;

        var buf4 = new byte[HallFame4Entity.SIZE];
        var e4 = new HallFame4Entity(buf4, (int)LanguageID.English)
        {
            Species = (ushort)Species.Rotom,
            Form = 2,
            Level = 78,
            PID = 0x12345678,
            ID32 = 12345,
            Nickname = "WASH",
            Move1 = (ushort)Move.HydroPump,
            Move2 = (ushort)Move.Thunderbolt,
            Move3 = (ushort)Move.WillOWisp,
            Move4 = (ushort)Move.ShadowBall,
        };
        var t4 = e4.GetShowdownText(settings);
        new ShowdownSet(t4).InvalidLines.Should().BeEmpty();

        var buf5 = new byte[HallFame5Entity.SIZE];
        var e5 = new HallFame5Entity(buf5, (int)LanguageID.English)
        {
            Species = (ushort)Species.Deerling,
            Form = 2,
            Gender = 1,
            Level = 60,
            PID = 0xAABBCCDD,
            ID32 = 22222,
            Nickname = "Deerling",
            Move1 = (ushort)Move.HornLeech,
            Move2 = (ushort)Move.Return,
            Move3 = (ushort)Move.HighJumpKick,
            Move4 = (ushort)Move.LeechSeed,
        };
        var t5 = e5.GetShowdownText(settings);
        new ShowdownSet(t5).InvalidLines.Should().BeEmpty();

        var buf6 = new byte[HallFame6Entity.SIZE];
        var e6 = new HallFame6Entity(buf6, (int)LanguageID.English)
        {
            Species = (ushort)Species.Greninja,
            Level = 60,
            Gender = 0,
            HeldItem = 270, // Life Orb
            IsShiny = true,
            IsNicknamed = true,
            Nickname = "Kermit",
            Move1 = (ushort)Move.Surf,
            Move2 = (ushort)Move.NightSlash,
            Move3 = (ushort)Move.IceBeam,
            Move4 = (ushort)Move.Uturn,
        };
        var t6 = e6.GetShowdownText(settings);
        new ShowdownSet(t6).InvalidLines.Should().BeEmpty();
    }
}

