using System;
using System.Text;
using static System.Buffers.Binary.BinaryPrimitives;

namespace PKHeX.Core;

public ref struct HallOfFameEntity2(Span<byte> data, int Language, bool Japanese, bool Korean)
{
    public const int SIZE_INT = 0x10; // 1 + 2 + 2 + 1 + 10
    public const int SIZE_JP = 0x0B;  // 1 + 2 + 2 + 1 + 5

    public static int GetSize(bool jp) => jp ? SIZE_JP : SIZE_INT;

    public Span<byte> Data { get; } = data;

    public byte SpeciesRaw { readonly get => Data[0]; set => Data[0] = value; }

    public ushort Species
    {
        readonly get => SpeciesRaw is 0 or PokeList2.SlotEmpty or > Legal.MaxSpeciesID_2 ? (ushort)0 : SpeciesRaw;
        set => SpeciesRaw = value is 0 or > Legal.MaxSpeciesID_2 ? PokeList2.SlotEmpty : (byte)value;
    }

    public ushort TID16
    {
        readonly get => ReadUInt16BigEndian(Data[1..]);
        set => WriteUInt16BigEndian(Data[1..], value);
    }

    public ushort DV16
    {
        readonly get => ReadUInt16BigEndian(Data[3..]);
        set => WriteUInt16BigEndian(Data[3..], value);
    }

    public readonly int IV_ATK => (DV16 >> 12) & 0xF;
    public readonly int IV_DEF => (DV16 >> 8) & 0xF;
    public readonly int IV_SPE => (DV16 >> 4) & 0xF;
    public readonly int IV_SPC => DV16 & 0xF;

    public readonly bool IsShiny => ShinyUtil.GetIsShinyGB(DV16);

    public readonly byte DisplayForm
    {
        get
        {
            if (Species != (ushort)Core.Species.Unown)
                return 0;
            ushort formeVal = 0;
            formeVal |= (ushort)((IV_ATK & 0x6) << 5);
            formeVal |= (ushort)((IV_DEF & 0x6) << 3);
            formeVal |= (ushort)((IV_SPE & 0x6) << 1);
            formeVal |= (ushort)((IV_SPC & 0x6) >> 1);
            return (byte)(formeVal / 10);
        }
    }

    public byte Level { readonly get => Data[5]; set => Data[5] = value; }

    public readonly Span<byte> NicknameTrash => Data.Slice(6, Japanese ? 5 : 10);

    public string Nickname
    {
        readonly get => StringConverter2.GetString(NicknameTrash, Language);
        set => StringConverter2.SetString(NicknameTrash, value, (Japanese || Korean) ? 5 : 10, Language, StringConverterOption.Clear50);
    }

    public readonly bool IsEmpty => SpeciesRaw is 0 or PokeList2.SlotEmpty;

    public void Clear()
    {
        Data.Clear();
        NicknameTrash.Fill(StringConverter1.TerminatorCode);
        SpeciesRaw = PokeList2.SlotEmpty;
    }

    public void Register(PK2 pk)
    {
        SpeciesRaw = (byte)pk.Species;
        TID16 = pk.TID16;
        DV16 = pk.DV16;
        Level = pk.CurrentLevel;
        NicknameTrash.Fill(StringConverter1.TerminatorCode);
        var src = pk.NicknameTrash;
        var len = Math.Min(src.Length, NicknameTrash.Length);
        src[..len].CopyTo(NicknameTrash);
    }
}

public sealed class HallOfFameReader2(Memory<byte> Raw, int Language, bool Japanese, bool Korean)
{
    public const int TeamCount = 30;
    public const int SlotsPerTeam = 6;
    public const byte MaxClears = 200; // HOF_MASTER_COUNT

    public static int GetMonSize(bool jp) => HallOfFameEntity2.GetSize(jp);
    public static int GetTeamSize(bool jp) => 1 + (SlotsPerTeam * GetMonSize(jp)) + 1;
    public static int GetSize(bool jp) => TeamCount * GetTeamSize(jp);

    private readonly int MonSize = GetMonSize(Japanese);
    private readonly int TeamSize = GetTeamSize(Japanese);
    private Span<byte> Data => Raw.Span[..GetSize(Japanese)];

    public Span<byte> GetTeamSpan(int team)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual<uint>((uint)team, TeamCount, nameof(team));
        return Data.Slice(team * TeamSize, TeamSize);
    }

    public byte GetWinCount(int team) => GetTeamSpan(team)[0];
    public void SetWinCount(int team, byte value) => GetTeamSpan(team)[0] = value;

    public HallOfFameEntity2 GetEntity(int team, int slot)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual<uint>((uint)slot, SlotsPerTeam, nameof(slot));
        var span = GetTeamSpan(team).Slice(1 + (slot * MonSize), MonSize);
        return new HallOfFameEntity2(span, Language, Japanese, Korean);
    }

    public int GetTeamMemberCount(int team)
    {
        if (GetWinCount(team) == 0)
            return 0;

        for (int i = 0; i < SlotsPerTeam; i++)
        {
            var entity = GetEntity(team, i);
            if (entity.IsEmpty)
                return i;
        }
        return SlotsPerTeam;
    }

    public void EnsureTeamTerminator(int team)
    {
        if (GetWinCount(team) == 0)
            return;

        var teamSpan = GetTeamSpan(team);
        for (int i = 0; i < SlotsPerTeam; i++)
        {
            var entity = GetEntity(team, i);
            if (entity.IsEmpty)
            {
                entity.SpeciesRaw = PokeList2.SlotEmpty;
                return;
            }
        }
        teamSpan[^1] = PokeList2.SlotEmpty;
    }

    public void Clear() => Data.Clear();

    public void Delete(int team)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual<uint>((uint)team, TeamCount, nameof(team));
        int offset = team * TeamSize;
        int remaining = (TeamCount - 1 - team) * TeamSize;
        if (remaining > 0)
            Data.Slice(offset + TeamSize, remaining).CopyTo(Data[offset..]);
        GetTeamSpan(TeamCount - 1).Clear();
    }

    public byte RegisterParty(SAV2 sav, byte currentCount)
    {
        byte nextCount = currentCount < MaxClears ? (byte)(currentCount + 1) : MaxClears;

        // Shift existing teams down so newest is at index 0 (matching AddHallOfFameEntry).
        int total = GetSize(Japanese);
        Data[..(total - TeamSize)].CopyTo(Data[TeamSize..]);

        var team0 = GetTeamSpan(0);
        team0.Clear();
        team0[0] = nextCount;

        int n = 0;
        var partyCount = Math.Min(sav.PartyCount, SlotsPerTeam);
        for (int i = 0; i < partyCount; i++)
        {
            var pk = (PK2)sav.GetPartySlotAtIndex(i);
            if (pk.IsEgg || pk.Species == 0)
                continue;
            GetEntity(0, n++).Register(pk);
        }

        // Write 0xFF terminator right after the last written member (team0[^1] when n == 6).
        team0[1 + (n * MonSize)] = PokeList2.SlotEmpty;
        return nextCount;
    }

    public string GetTeamSummary(int team, ReadOnlySpan<string> speciesNames)
    {
        var sb = new StringBuilder();
        var winCount = GetWinCount(team);
        if (winCount > 0)
            sb.AppendLine($"Win #{winCount}");
        else
            sb.AppendLine("(Empty)");

        for (int i = 0; i < SlotsPerTeam; i++)
        {
            var entity = GetEntity(team, i);
            if (entity.IsEmpty)
            {
                sb.AppendLine($"{i + 1}: ✕");
                continue;
            }
            var speciesName = entity.Species is 0 or > Legal.MaxSpeciesID_2
                ? $"{entity.SpeciesRaw}"
                : speciesNames[entity.Species];
            var shiny = entity.IsShiny ? " ★" : string.Empty;
            sb.AppendLine($"{i + 1}: {entity.Nickname} ({speciesName} Lv.{entity.Level}){shiny}");
        }
        return sb.ToString();
    }
}

