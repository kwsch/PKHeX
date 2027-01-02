using System;
using System.Text;
using static System.Buffers.Binary.BinaryPrimitives;

namespace PKHeX.Core;

public ref struct HallFame5Entity(Span<byte> data, int Language)
{
    public const int SIZE = 0x3C;

    public Span<byte> Data { get; } = data;

    public ushort Species
    {
        readonly get => ReadUInt16LittleEndian(Data);
        set => WriteUInt16LittleEndian(Data, value);
    }

    public byte Level { readonly get => Data[0x02]; set => Data[0x02] = value; }

    public byte Form
    {
        readonly get => (byte)(Data[0x03] & 0x3F);
        set => Data[0x03] = (byte)((Data[0x03] & 0xC0) | (value & 0x3F));
    }

    public byte Gender
    {
        readonly get => (byte)((Data[0x03] >> 6) & 0x03);
        set => Data[0x03] = (byte)((Data[0x03] & 0x3F) | ((value & 0x03) << 6));
    }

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
        readonly get => StringConverter5.GetString(NicknameTrash);
        set => StringConverter5.SetString(NicknameTrash, value, 10, Language, StringConverterOption.ClearZero);
    }

    public string OriginalTrainerName
    {
        readonly get => StringConverter5.GetString(OriginalTrainerTrash);
        set => StringConverter5.SetString(OriginalTrainerTrash, value, 7, Language, StringConverterOption.ClearZero);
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

    public void Register(PK5 pk)
    {
        Species = pk.Species;
        Level = pk.CurrentLevel;
        Form = pk.Form;
        Gender = pk.Gender;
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
        var nature = (Nature)(PID % 25);
        ReadOnlySpan<ushort> moves = [Move1, Move2, Move3, Move4];
        var set = new ShowdownSet(EntityContext.Gen5, Species, Form, Level, Gender, IsShiny, moves, Nickname,
            nature: nature, localization: settings.Localization);
        return set.GetText(settings);
    }
}

public ref struct HallFame5Entry(Span<byte> data, int Language)
{
    public const int SlotsPerTeam = 6;
    public const int SIZE = (SlotsPerTeam * HallFame5Entity.SIZE) + 4; // 0x16C

    public Span<byte> Data { get; } = data;

    public HallFame5Entity GetEntity(int slot)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual<uint>((uint)slot, SlotsPerTeam, nameof(slot));
        return new HallFame5Entity(Data.Slice(slot * HallFame5Entity.SIZE, HallFame5Entity.SIZE), Language);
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
                var entity = new HallFame5Entity(Data.Slice(i * HallFame5Entity.SIZE, HallFame5Entity.SIZE), Language);
                if (entity.IsEmpty)
                    return i;
            }
            return SlotsPerTeam;
        }
    }

    public void Clear() => Data.Clear();

    public void RegisterParty(SAV5 sav, DateTime date)
    {
        Clear();
        int n = 0;
        var party = sav.PartyData;
        for (int i = 0; i < party.Count && n < SlotsPerTeam; i++)
        {
            if (party[i] is not PK5 pk5 || pk5.IsEgg || pk5.Species == 0)
                continue;
            GetEntity(n++).Register(pk5);
        }

        Year = (ushort)Math.Clamp(date.Year - 2000, 0, 99);
        Month = (byte)date.Month;
        Day = (byte)date.Day;
    }

    public readonly string GetSummary(string title, ReadOnlySpan<string> speciesNames, ReadOnlySpan<string> moveNames)
    {
        var sb = new StringBuilder();
        int count = MemberCount;
        if (count == 0)
        {
            sb.AppendLine("(Empty)");
            return sb.ToString();
        }

        sb.AppendLine(title);
        sb.AppendLine($"Date: {2000 + Year:0000}/{Month:00}/{Day:00}");
        sb.AppendLine();

        for (int i = 0; i < count; i++)
        {
            var pk = new HallFame5Entity(Data.Slice(i * HallFame5Entity.SIZE, HallFame5Entity.SIZE), Language);
            var speciesName = pk.Species <= Legal.MaxSpeciesID_5 ? speciesNames[pk.Species] : $"{pk.Species}";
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

/// <summary>
/// Main-save block storing the player's first Hall of Fame clear in Generation 5 (BW/B2W2).
/// </summary>
public sealed class HallFame5First(SAV5 sav, Memory<byte> raw) : SaveBlock<SAV5>(sav, raw)
{
    public const int SIZE = HallFame5Entry.SIZE; // 0x16C

    public HallFame5Entry Entry => new(Data[..SIZE], SAV.Language);
    public bool HasData => Entry.MemberCount > 0;
    public void Clear() => Data[..SIZE].Clear();
}

/// <summary>
/// Extra-data ring buffer for the 15 most recent Hall of Fame entries in Generation 5 (BW/B2W2).
/// </summary>
public sealed class HallOfFame5(Memory<byte> Raw, int Language)
{
    public const int EntryCount = 15;
    public const int MaxTotalEntries = 9999;
    public const int SIZE = (EntryCount * HallFame5Entry.SIZE) + 8; // 0x155C

    public Span<byte> Data => Raw.Span[..SIZE];
    public ReadOnlySpan<byte> RawData => Raw.Span[..SIZE];

    public uint WriteIndex
    {
        get => ReadUInt32LittleEndian(Data[0x1554..]);
        set => WriteUInt32LittleEndian(Data[0x1554..], value);
    }

    public uint RecordCount
    {
        get => ReadUInt32LittleEndian(Data[0x1558..]);
        set => WriteUInt32LittleEndian(Data[0x1558..], value);
    }

    public int StoredCount => (int)Math.Min(RecordCount, EntryCount);

    public int GetRingSlot(int displayIndex)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual<uint>((uint)displayIndex, EntryCount, nameof(displayIndex));
        int next = (int)(WriteIndex % EntryCount);
        int slot = next - 1 - displayIndex;
        if (slot < 0)
            slot += EntryCount;
        return slot;
    }

    public uint GetClearNumber(int displayIndex)
        => RecordCount > (uint)displayIndex ? RecordCount - (uint)displayIndex : 0;

    public HallFame5Entry GetRawEntry(int rawIndex)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual<uint>((uint)rawIndex, EntryCount, nameof(rawIndex));
        return new HallFame5Entry(Data.Slice(rawIndex * HallFame5Entry.SIZE, HallFame5Entry.SIZE), Language);
    }

    public HallFame5Entry GetDisplayEntry(int displayIndex) => GetRawEntry(GetRingSlot(displayIndex));

    public void RegisterParty(SAV5 sav, DateTime date)
    {
        if (RecordCount >= MaxTotalEntries)
            return;

        int rawIndex = (int)(WriteIndex % EntryCount);
        var entry = GetRawEntry(rawIndex);
        entry.RegisterParty(sav, date);

        WriteIndex = (uint)((rawIndex + 1) % EntryCount);
        RecordCount++;
    }

    public void DeleteDisplayEntry(int displayIndex)
    {
        int stored = StoredCount;
        if ((uint)displayIndex >= (uint)stored)
            return;

        int keepCount = stored - 1;
        var temp = new byte[keepCount * HallFame5Entry.SIZE];

        int outIdx = 0;
        for (int i = stored - 1; i >= 0; i--)
        {
            if (i == displayIndex)
                continue;
            var src = GetDisplayEntry(i).Data;
            src.CopyTo(temp.AsSpan(outIdx * HallFame5Entry.SIZE, HallFame5Entry.SIZE));
            outIdx++;
        }

        Data[..(EntryCount * HallFame5Entry.SIZE)].Clear();
        if (keepCount > 0)
            temp.CopyTo(Data);

        WriteIndex = (uint)(keepCount % EntryCount);
        RecordCount = RecordCount <= EntryCount ? (uint)keepCount : RecordCount - 1;
    }

    public void Clear() => Data.Clear();

    public string GetEntrySummary(int displayIndex, ReadOnlySpan<string> speciesNames, ReadOnlySpan<string> moveNames)
    {
        var clearNum = GetClearNumber(displayIndex);
        if (clearNum == 0 || displayIndex >= StoredCount)
            return "(Empty)" + Environment.NewLine;

        return GetDisplayEntry(displayIndex).GetSummary($"Clear #{clearNum}", speciesNames, moveNames);
    }
}

