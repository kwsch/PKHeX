using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace PKHeX.Core.Tests.Legality;

public static class BerryFixTests
{
    [Theory]
    [InlineData("RUBY", LanguageID.English)]
    [InlineData("SAPHIRE", LanguageID.English)]
    [InlineData("ルビー", LanguageID.Japanese)]
    [InlineData("サファイア", LanguageID.Japanese)]
    public static void BerryFixGeneratesLegal(string ot, LanguageID language)
    {
        var tr = new SimpleTrainerInfo(GameVersion.S) { Language = (byte)language };
        var template = new PK3 { Species = (ushort)Species.Zigzagoon };
        var enc = EncounterMovesetGenerator.GenerateEncounters(template, tr, ReadOnlyMemory<ushort>.Empty)
            .OfType<EncounterGift3>()
            .Single(z => z.OriginalTrainerName == ot);

        var seeds = new HashSet<uint>();
        for (int i = 0; i < 200; i++)
        {
            var pk = enc.ConvertToPKM(tr);
            var la = new LegalityAnalysis(pk);
            la.Valid.Should().BeTrue(la.Report());
            la.Info.PIDIV.OriginSeed.Should().BeLessThanOrEqualTo(213);
            seeds.Add(la.Info.PIDIV.OriginSeed);
        }
        seeds.Count.Should().BeGreaterThan(1);
    }

    [Fact]
    public static void BerryFixUnsatisfiableCriteriaDoesNotHang()
    {
        var tr = new SimpleTrainerInfo(GameVersion.S) { Language = (byte)LanguageID.Japanese };
        var template = new PK3 { Species = (ushort)Species.Zigzagoon };
        var enc = EncounterMovesetGenerator.GenerateEncounters(template, tr, ReadOnlyMemory<ushort>.Empty)
            .OfType<EncounterGift3>()
            .Single(z => z.OriginalTrainerName == "ルビー");

        var pk = enc.ConvertToPKM(tr, EncounterCriteria.Unrestricted with { Nature = Nature.Bashful });
        new LegalityAnalysis(pk).Valid.Should().BeTrue();
    }
}
