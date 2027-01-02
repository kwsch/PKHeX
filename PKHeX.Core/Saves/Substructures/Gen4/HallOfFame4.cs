using System;
using System.Text;
using static System.Buffers.Binary.BinaryPrimitives;

namespace PKHeX.Core;

public ref struct HallFame4Entity(Span<byte> data, int Language)
{
    public const int SIZE = 0x3C;

    public Span<byte> Data { get; } = data;

    public ushort Species
    {
        readonly get => ReadUInt16LittleEndian(Data);
        set => WriteUInt16LittleEndian(Data, value);
    }

    public byte Level { readonly get => Data[0x02]; set => Data[0x02] = value; }
    public byte Form { readonly get => Data[0x03]; set => Data[0x03] = value; }

    public uint PID
    {
        readonly get => ReadUInt32LittleEndian(Data[0x04..]);
        set => WriteUInt32LittleEndian(Data[0x04..], value);
    }

    public uint ID32
    {
        readonly get => ReadUInt32LittleEndian(Data[0x08..]);
        set => WriteUInt32LittleEndian(Data[0x08..], value);
    }

    public ushort TID16
    {
        readonly get => ReadUInt16LittleEndian(Data[0x08..]);
        set => WriteUInt16LittleEndian(Data[0x08..], value);
    }

    public ushort SID16
    {
        readonly get => ReadUInt16LittleEndian(Data[0x0A..]);
        set => WriteUInt16LittleEndian(Data[0x0A..], value);
    }

    public readonly Span<byte> NicknameTrash => Data.Slice(0x0C, 22);
    public readonly Span<byte> OriginalTrainerTrash => Data.Slice(0x22, 16);

    public string Nickname
    {
        readonly get => StringConverter4.GetString(NicknameTrash);
        set => StringConverter4.SetString(NicknameTrash, value, 10, Language, StringConverterOption.ClearZero);
    }

    public string OriginalTrainerName
    {
        readonly get => StringConverter4.GetString(OriginalTrainerTrash);
        set => StringConverter4.SetString(OriginalTrainerTrash, value, 7, Language, StringConverterOption.ClearZero);
    }

    public ushort Move1
    {
        readonly get => ReadUInt16LittleEndian(Data[0x32..]);
        set => WriteUInt16LittleEndian(Data[0x32..], value);
    }

    public ushort Move2
    {
        readonly get => ReadUInt16LittleEndian(Data[0x34..]);
        set => WriteUInt16LittleEndian(Data[0x34..], value);
    }

    public ushort Move3
    {
        readonly get => ReadUInt16LittleEndian(Data[0x36..]);
        set => WriteUInt16LittleEndian(Data[0x36..], value);
    }

    public ushort Move4
    {
        readonly get => ReadUInt16LittleEndian(Data[0x38..]);
        set => WriteUInt16LittleEndian(Data[0x38..], value);
    }

    public readonly bool IsShiny => ShinyUtil.GetIsShiny3(ID32, PID);
    public readonly bool IsEmpty => Species == 0;

    public void Clear() => Data.Clear();

    public void Register(PK4 pk)
    {
        Species = pk.Species;
        Level = pk.CurrentLevel;
        Form = pk.Form;
        PID = pk.PID;
        ID32 = pk.ID32;
        Move1 = pk.Move1;
        Move2 = pk.Move2;
        Move3 = pk.Move3;
        Move4 = pk.Move4;
        Nickname = pk.Nickname;
        OriginalTrainerName = pk.OriginalTrainerName;
    }

    public readonly string GetShowdownText(in BattleTemplateExportSettings settings)
    {
        if (IsEmpty)
            return string.Empty;
        var pi = PersonalTable.HGSS.GetFormEntry(Species, Form);
        var ability = pi.GetAbilityAtIndex((int)(PID & 1));
        var gender = EntityGender.GetFromPID(Species, PID);
        var nature = (Nature)(PID % 25);
        ReadOnlySpan<ushort> moves = [Move1, Move2, Move3, Move4];
        var set = new ShowdownSet(EntityContext.Gen4, Species, Form, Level, gender, IsShiny, moves, Nickname,
            ability: ability, nature: nature, localization: settings.Localization);
        return set.GetText(settings);
    }
}

public ref struct HallFame4Entry(Span<byte> data, int Language)
{
    public const int SlotsPerTeam = 6;
    public const int SIZE = (SlotsPerTeam * HallFame4Entity.SIZE) + 4; // 0x16C

    public Span<byte> Data { get; } = data;

    public HallFame4Entity GetEntity(int slot)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual<uint>((uint)slot, SlotsPerTeam, nameof(slot));
        return new HallFame4Entity(Data.Slice(slot * HallFame4Entity.SIZE, HallFame4Entity.SIZE), Language);
    }

    public ushort Year
    {
        readonly get => ReadUInt16LittleEndian(Data[0x168..]);
        set => WriteUInt16LittleEndian(Data[0x168..], value);
    }

    public byte Month { readonly get => Data[0x16A]; set => Data[0x16A] = value; }
    public byte Day { readonly get => Data[0x16B]; set => Data[0x16B] = value; }

    public readonly int MemberCount
    {
        get
        {
            for (int i = 0; i < SlotsPerTeam; i++)
            {
                var entity = new HallFame4Entity(Data.Slice(i * HallFame4Entity.SIZE, HallFame4Entity.SIZE), Language);
                if (entity.IsEmpty)
                    return i;
            }
            return SlotsPerTeam;
        }
    }

    public void Clear() => Data.Clear();
}

/// <summary>
/// Extra-data block for Hall of Fame entries in Generation 4 (DP/Pt/HGSS).
/// </summary>
public sealed class HallOfFame4(Memory<byte> Raw, int Language)
{
    public const int EntryCount = 30;
    public const int MaxTotalEntries = 9999;
    public const int SIZE_PAYLOAD = (EntryCount * HallFame4Entry.SIZE) + 8; // 0x2AB0
    public const int SIZE_FOOTER = 0x10;
    public const int SIZE_BLOCK = SIZE_PAYLOAD + SIZE_FOOTER; // 0x2AC0

    public Span<byte> Data => Raw.Span[..SIZE_BLOCK];
    public ReadOnlySpan<byte> RawData => Raw.Span[..SIZE_BLOCK];

    private Span<byte> Footer => Data.Slice(SIZE_PAYLOAD, SIZE_FOOTER);

    public uint NextEntryIndex
    {
        get => ReadUInt32LittleEndian(Data[0x2AA8..]);
        set => WriteUInt32LittleEndian(Data[0x2AA8..], value);
    }

    public uint TotalEntriesCount
    {
        get => ReadUInt32LittleEndian(Data[0x2AAC..]);
        set => WriteUInt32LittleEndian(Data[0x2AAC..], value);
    }

    public uint Magic
    {
        get => ReadUInt32LittleEndian(Footer);
        set => WriteUInt32LittleEndian(Footer, value);
    }

    public uint Revision
    {
        get => ReadUInt32LittleEndian(Footer[0x4..]);
        set => WriteUInt32LittleEndian(Footer[0x4..], value);
    }

    public int BlockSize
    {
        get => ReadInt32LittleEndian(Footer[0x8..]);
        set => WriteInt32LittleEndian(Footer[0x8..], value);
    }

    public ushort BlockID
    {
        get => ReadUInt16LittleEndian(Footer[0xC..]);
        set => WriteUInt16LittleEndian(Footer[0xC..], value);
    }

    public ushort Checksum
    {
        get => ReadUInt16LittleEndian(Footer[0xE..]);
        set => WriteUInt16LittleEndian(Footer[0xE..], value);
    }

    public bool IsInitialized => Revision != 0xFFFFFFFF && BlockSize == SIZE_PAYLOAD;

    public void InitializeFooter(uint magic, uint revision = 1)
    {
        Magic = magic;
        Revision = revision;
        BlockSize = SIZE_PAYLOAD;
        BlockID = 0;
        RefreshChecksum();
    }

    public void RefreshChecksum() => Checksum = Checksums.CRC16_CCITT(Data[..^2]);

    public int StoredCount => (int)Math.Min(TotalEntriesCount, EntryCount);

    public int GetRingSlot(int displayIndex)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual<uint>((uint)displayIndex, EntryCount, nameof(displayIndex));
        int next = (int)(NextEntryIndex % EntryCount);
        int slot = next - 1 - displayIndex;
        if (slot < 0)
            slot += EntryCount;
        return slot;
    }

    public uint GetClearNumber(int displayIndex)
        => TotalEntriesCount > (uint)displayIndex ? TotalEntriesCount - (uint)displayIndex : 0;

    public HallFame4Entry GetRawEntry(int rawIndex)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual<uint>((uint)rawIndex, EntryCount, nameof(rawIndex));
        return new HallFame4Entry(Data.Slice(rawIndex * HallFame4Entry.SIZE, HallFame4Entry.SIZE), Language);
    }

    public HallFame4Entry GetDisplayEntry(int displayIndex) => GetRawEntry(GetRingSlot(displayIndex));

    public void RegisterParty(SAV4 sav, DateTime date)
    {
        if (TotalEntriesCount >= MaxTotalEntries)
            return;

        int rawIndex = (int)(NextEntryIndex % EntryCount);
        var entry = GetRawEntry(rawIndex);
        entry.Clear();

        int n = 0;
        var party = sav.PartyData;
        for (int i = 0; i < party.Count && n < HallFame4Entry.SlotsPerTeam; i++)
        {
            if (party[i] is not PK4 pk4 || pk4.IsEgg || pk4.Species == 0)
                continue;
            entry.GetEntity(n++).Register(pk4);
        }

        entry.Year = (ushort)Math.Clamp(date.Year - 2000, 0, 99);
        entry.Month = (byte)date.Month;
        entry.Day = (byte)date.Day;

        NextEntryIndex = (uint)((rawIndex + 1) % EntryCount);
        TotalEntriesCount++;
    }

    public void DeleteDisplayEntry(int displayIndex)
    {
        int stored = StoredCount;
        if ((uint)displayIndex >= (uint)stored)
            return;

        int keepCount = stored - 1;
        var temp = new byte[keepCount * HallFame4Entry.SIZE];

        // Pack remaining entries oldest-to-newest.
        int outIdx = 0;
        for (int i = stored - 1; i >= 0; i--)
        {
            if (i == displayIndex)
                continue;
            var src = GetDisplayEntry(i).Data;
            src.CopyTo(temp.AsSpan(outIdx * HallFame4Entry.SIZE, HallFame4Entry.SIZE));
            outIdx++;
        }

        Data[..(EntryCount * HallFame4Entry.SIZE)].Clear();
        if (keepCount > 0)
            temp.CopyTo(Data);

        NextEntryIndex = (uint)(keepCount % EntryCount);
        TotalEntriesCount = TotalEntriesCount <= EntryCount ? (uint)keepCount : TotalEntriesCount - 1;
    }

    public void ClearPayload() => Data[..SIZE_PAYLOAD].Clear();

    public string GetEntrySummary(int displayIndex, ReadOnlySpan<string> speciesNames, ReadOnlySpan<string> moveNames)
    {
        var sb = new StringBuilder();
        var clearNum = GetClearNumber(displayIndex);
        var entry = GetDisplayEntry(displayIndex);
        int count = entry.MemberCount;

        if (clearNum == 0 || displayIndex >= StoredCount)
        {
            sb.AppendLine("(Empty)");
            return sb.ToString();
        }

        sb.AppendLine($"Clear #{clearNum}");
        sb.AppendLine($"Date: {2000 + entry.Year:0000}/{entry.Month:00}/{entry.Day:00}");
        sb.AppendLine();

        for (int i = 0; i < count; i++)
        {
            var pk = entry.GetEntity(i);
            var speciesName = pk.Species <= Legal.MaxSpeciesID_4 ? speciesNames[pk.Species] : $"{pk.Species}";
            var shiny = pk.IsShiny ? " ★" : string.Empty;
            sb.AppendLine($"{i + 1}: {pk.Nickname} ({speciesName} Lv.{pk.Level}){shiny}");
            sb.AppendLine($"   OT: {pk.OriginalTrainerName} ({pk.TID16:00000}/{pk.SID16:00000})");
            sb.AppendLine($"   Moves: {GetMoveName(pk.Move1, moveNames)}, {GetMoveName(pk.Move2, moveNames)}, {GetMoveName(pk.Move3, moveNames)}, {GetMoveName(pk.Move4, moveNames)}");
        }
        return sb.ToString();
    }

    private static string GetMoveName(ushort move, ReadOnlySpan<string> moveNames)
        => move < moveNames.Length ? moveNames[move] : $"{move}";
}

