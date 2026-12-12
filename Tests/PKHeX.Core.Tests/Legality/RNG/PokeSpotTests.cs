using System;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace PKHeX.Core.Tests.Legality;

public static class PokeSpotTests
{
    [Theory]
    [InlineData(0x7B2D9DA7, 0)] // Zubat (Cave) (Common)
    [InlineData(0x3EE9AF66, 1)] // Gligar (Rock) (Uncommon)
    [InlineData(0x9B667F3C, 2)] // Surskit (Oasis) (Rare)
    // Slot boundary checks (0-50, 51-85, 86-99)
    [InlineData(0x4291FEB3, 0)] // Zubat (Cave), roll 50
    [InlineData(0xDD848D07, 0)] // Sandshrew (Rock, PP #299488), roll 50
    [InlineData(0x7FF3E90B, 1)] // Aron (Cave), roll 51
    [InlineData(0x5553A927, 1)] // Phanpy (Oasis), roll 85
    [InlineData(0xE3CF46FE, 2)] // Surskit (Oasis), roll 86
    // Bonsly-available routine (activation 3 calls before slot roll)
    [InlineData(0x47751638, 1)] // Phanpy (Oasis), roll 61
    [InlineData(0x3FB9EDF2, 1)] // Gligar (Rock, #1359), roll 66
    [InlineData(0xAF3A2C6B, 2)] // Surskit (Oasis, PP #299488), roll 97
    [InlineData(0x6211A13F, 1)] // Aron (Cave, PP #300999), roll 52
    // 3000-step limit spawns (no activation roll)
    [InlineData(0x860E5F70, 0, 2)] // Sandshrew (Rock), roll 2 (second XDRNG seed has roll 94 -> slot 2)
    [InlineData(0x6DF258F7, 2)] // Trapinch (Rock), roll 99
    [InlineData(0x3E9CAB0C, 1)] // Gligar (Rock, #4860), roll 59
    [InlineData(0x95882C3A, 0)] // Zubat (Cave, PP #299488), roll 19
    [InlineData(0x3F9EEFF6, 1)] // Aron (Cave, PP #300999), roll 64
    public static void PIDIVPokeSpotTest(uint pid, byte expectedSlot, byte altSlot = byte.MaxValue)
    {
        for (byte slot = 0; slot <= 2; slot++)
        {
            bool expect = slot == expectedSlot || slot == altSlot;
            var matched = MethodPokeSpot.TryGetOriginSeedPID(pid, slot, out var origin);
            matched.Should().Be(expect);
            if (!expect)
            {
                origin.Should().Be(0);
                continue;
            }
            var seed = origin;
            var esv = XDRNG.Next16(ref seed) % 100;
            MethodPokeSpot.IsSlotValid(slot, esv).Should().BeTrue();
            var hi = XDRNG.Next16(ref seed);
            var lo = XDRNG.Next16(ref seed);
            ((hi << 16) | lo).Should().Be(pid);
        }
    }

    [Theory]
    [InlineData(0u, 0)]
    [InlineData(49u, 0)]
    [InlineData(50u, 0)]
    [InlineData(51u, 1)]
    [InlineData(84u, 1)]
    [InlineData(85u, 1)]
    [InlineData(86u, 2)]
    [InlineData(99u, 2)]
    public static void PokeSpotGetSlotTest(uint esv, byte expectedSlot)
    {
        MethodPokeSpot.GetSlot(esv).Should().Be(expectedSlot);
    }

    [Theory]
    [InlineData(1, 0x80D95E3Bu, PokeSpotSetup.Neither, 2)] // Phanpy roll 85, pre1 % 3 == 0
    [InlineData(0, 0x29FE6490u, PokeSpotSetup.Munchlax, 3)] // Zubat roll 50, pre1 % 100 == 99, pre2 % 3 == 0
    [InlineData(1, 0x2D2947E6u, PokeSpotSetup.Bonsly, 4)] // Phanpy roll 61, pre1 % 100 == 98, pre3 % 3 == 0
    [InlineData(1, 0xB7760446u, PokeSpotSetup.Bonsly, 4)] // Gligar (#1359) roll 66, pre1 % 100 == 35, pre3 % 3 == 0
    [InlineData(1, 0x29FE6490u, PokeSpotSetup.Invalid, 0)] // Wrong slot for roll 50
    [InlineData(2, 0xCE3F08BDu, PokeSpotSetup.Invalid, 0)] // Trapinch limit spawn, no activation roll
    [InlineData(1, 0xC7D7C224u, PokeSpotSetup.Invalid, 0)] // Gligar (#4860) limit spawn, no activation roll
    public static void PokeSpotActivationTest(byte slot, uint seed, PokeSpotSetup expected, int framesBeforeSlot)
    {
        var result = MethodPokeSpot.IsValidActivation(slot, seed, out var origin);
        result.Should().Be(expected);
        if (expected == PokeSpotSetup.Invalid)
            origin.Should().Be(0);
        else
            XDRNG.Advance(origin, framesBeforeSlot).Should().Be(seed);
    }

    [Theory]
    [InlineData(10, 00, 28, 16, 02, 09, 10, 20, 17, true,  0x574077ACu)] // Gligar (#1359)
    [InlineData(05, 03, 31, 18, 00, 01, 10, 20, 12, true,  0x2831CF68u)] // Phanpy (#1359)
    [InlineData(30, 20, 05, 04, 16, 29, 10, 21, 18, true,  0x5360C386u)] // Zubat (PP #299488)
    [InlineData(25, 26, 16, 24, 02, 02, 10, 20, 11, true,  0x79AC9738u)] // Surskit (PP #299488)
    [InlineData(19, 27, 20, 19, 12, 25, 10, 23, 23, true,  0x675F1A83u)] // Sandshrew (PP #299488)
    [InlineData(06, 24, 11, 16, 14, 02, 10, 21, 10, false, 0x95AC9F15u)] // Aron (PP #300999, PK4)
    [InlineData(16, 10, 18, 04, 30, 06, 10, 21, 12, false, 0xDB67179Du)] // Aron (PP #300999, PK4)
    public static void PokeSpotIVSeedTest(uint hp, uint atk, uint def, uint spa, uint spd, uint spe, byte levelMin, byte levelMax, byte metLevel, bool hasOriginalMetLevel, uint expectedOrigin)
    {
        var iv1 = (hp | (atk << 5) | (def << 10)) << 16;
        var iv2 = (spe | (spa << 5) | (spd << 10)) << 16;
        MethodPokeSpot.TryGetOriginSeedIVs(iv1, iv2, levelMin, levelMax, metLevel, hasOriginalMetLevel, out var origin).Should().BeTrue();
        origin.Should().Be(expectedOrigin);
    }

    [Fact]
    public static void PokeSpotLegalityTest()
    {
        var tr = new SimpleTrainerInfo(GameVersion.CXD)
        {
            TID16 = 62714,
            SID16 = 62938,
            OT = "PKHeX",
        };

        for (byte slot = 0; slot <= 2; slot++)
        {
            var pid = MethodPokeSpot.GetRandomPID(tr.ID32, EncounterCriteria.Unrestricted, EntityGender.HH, slot, 0x12345678u, out _);
            MethodPokeSpot.TryGetOriginSeedPID(pid, slot, out _).Should().BeTrue();
        }

        (Species species, uint pid)[] cases =
        [
            (Species.Zubat, 0x4291FEB3u),
            (Species.Phanpy, 0x47751638u),
            (Species.Sandshrew, 0x860E5F70u),
        ];

        foreach (var (species, pid) in cases)
        {
            var template = new XK3 { Species = (ushort)species };
            var enc = EncounterMovesetGenerator.GenerateEncounters(template, ReadOnlyMemory<ushort>.Empty, GameVersion.CXD)
                .OfType<EncounterSlot3XD>()
                .First();
            var pk = enc.ConvertToPKM(tr);
            new LegalityAnalysis(pk).Valid.Should().BeTrue();

            pk.PID = pid;
            // IVs can be anything.
            var la = new LegalityAnalysis(pk);
            la.Valid.Should().BeTrue(la.Report());
            la.Info.PIDIV.Type.Should().Be(PIDType.PokeSpot);
        }
    }
}
