using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using PKHeX.Core;
using PKHeX.Drawing.PokeSprite;

namespace PKHeX.WinForms;

internal sealed class HallOfFameSlotData
{
    public ushort Species { get; set; }
    public byte Form { get; set; }
    public byte Gender { get; set; }
    public byte Level { get; set; }
    public ushort HeldItem { get; set; }
    public uint HexId { get; set; } // DV16 (Gen2), PID (Gen3-5), EC (Gen6)
    public ushort TID16 { get; set; }
    public ushort SID16 { get; set; }
    public bool IsShiny { get; set; }
    public bool IsNicknamed { get; set; }
    public string Nickname { get; set; } = string.Empty;
    public string OriginalTrainerName { get; set; } = string.Empty;
    public byte OriginalTrainerGender { get; set; }
    public ushort Move1 { get; set; }
    public ushort Move2 { get; set; }
    public ushort Move3 { get; set; }
    public ushort Move4 { get; set; }
}

internal interface IHallOfFameAdapter
{
    SaveFile SAV { get; }
    int EntryCount { get; }

    // Header / entry capabilities
    bool HasTotalClears { get; }
    uint MaxTotalClears { get; }
    uint TotalClears { get; set; }
    bool HasEntryNumber { get; }
    bool IsWinCountLabel { get; }
    uint MaxEntryNumber { get; }
    bool HasDate { get; }
    bool CanRegisterParty { get; }
    bool CanClearAll { get; }
    bool HasShowdownExport { get; }

    // Slot capabilities
    bool HasGender { get; }
    bool HasForm { get; }
    bool HasHeldItem { get; }
    bool HasNicknamedFlag { get; }
    int MaxNicknameLength { get; }
    bool HasOT { get; }
    int MaxOTLength { get; }
    bool HasOTGender { get; }
    bool HasDV16 { get; }
    bool HasPID { get; }
    bool HasEC { get; }
    bool HasShiny { get; }
    bool IsShinyEditable { get; }
    bool HasTID { get; }
    bool HasSID { get; }
    bool HasMoves { get; }

    static IHallOfFameAdapter Create(SaveFile sav) => sav switch
    {
        SAV1 s1 => new HallOfFameAdapter1(s1),
        SAV2 s2 => new HallOfFameAdapter2(s2),
        SAV3 s3 => new HallOfFameAdapter3(s3),
        SAV4 s4 => new HallOfFameAdapter4(s4),
        SAV5 s5 => new HallOfFameAdapter5(s5),
        SAV6 s6 => new HallOfFameAdapter6(s6),
        _ => throw new ArgumentOutOfRangeException(nameof(sav), sav.GetType(), "Unsupported save type for unified Hall of Fame editor."),
    };

    string GetEntryLabel(int entry);
    string GetEntrySummary(int entry);
    bool IsEntryEditable(int entry);
    bool CanDeleteEntry(int entry);
    bool CanClearSlot(int entry, int slot);
    bool HasEntity(int entry, int slot);
    bool HasAnyEntity(int entry);

    uint GetEntryNumber(int entry);
    void SetEntryNumber(int entry, uint value);
    DateTime GetEntryDate(int entry);
    void SetEntryDate(int entry, DateTime date);

    void LoadSlot(int entry, int slot, HallOfFameSlotData dst);
    void SaveSlot(int entry, int slot, HallOfFameSlotData src);
    void ImportPKM(int entry, int slot, PKM pk);
    void ClearSlot(int entry, int slot);
    Bitmap GetSprite(int entry, int slot);
    bool IsDefaultNickname(ushort species, string nickname);

    void OpenNicknameTrash(TextBox tb, int entry, int slot);
    void OpenOTTrash(TextBox tb, int entry, int slot);

    string GetShowdownText(int entry, int slot, in BattleTemplateExportSettings settings);
    string GetTeamShowdownText(int entry, in BattleTemplateExportSettings settings);

    int RegisterParty(int currentEntry, DateTime date, bool shiftHeld);
    bool ConfirmDeleteEntry(int entry) => true;
    int DeleteEntry(int entry);
    void ClearAll();
    void Commit();

    static DateTime ToSafeDate(int yearOffset, int month, int day)
    {
        int year = 2000 + yearOffset;
        if (year is < 2000 or > 2099 || month is < 1 or > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
            return new DateTime(2000, 1, 1);
        return new DateTime(year, month, day);
    }

    static string GetTeamState(int count) => count switch
    {
        0 => "✕",
        6 => "✓",
        _ => $"{count}/6",
    };
}

internal sealed class HallOfFameAdapter1 : IHallOfFameAdapter
{
    private readonly SAV1 Origin;
    private readonly SAV1 Save;
    private readonly HallOfFameReader1 Fame;

    public HallOfFameAdapter1(SAV1 sav)
    {
        Save = (SAV1)(Origin = sav).Clone();
        Fame = Save.HallOfFame;
    }

    public SaveFile SAV => Save;
    public int EntryCount => HallOfFameReader1.TeamCount;

    public bool HasTotalClears => true;
    public uint MaxTotalClears => byte.MaxValue;
    public uint TotalClears
    {
        get => Save.HallOfFameCount;
        set => Save.HallOfFameCount = (byte)Math.Min(value, byte.MaxValue);
    }
    public bool HasEntryNumber => false;
    public bool IsWinCountLabel => false;
    public uint MaxEntryNumber => 0;
    public bool HasDate => false;
    public bool CanRegisterParty => true;
    public bool CanClearAll => true;
    public bool HasShowdownExport => false;

    public bool HasGender => false;
    public bool HasForm => false;
    public bool HasHeldItem => false;
    public bool HasNicknamedFlag => true;
    public int MaxNicknameLength => Save.Japanese ? 5 : 10;
    public bool HasOT => false;
    public int MaxOTLength => 0;
    public bool HasOTGender => false;
    public bool HasDV16 => false;
    public bool HasPID => false;
    public bool HasEC => false;
    public bool HasShiny => false;
    public bool IsShinyEditable => false;
    public bool HasTID => false;
    public bool HasSID => false;
    public bool HasMoves => false;

    public string GetEntryLabel(int entry)
        => $"{entry + 1:00} ({IHallOfFameAdapter.GetTeamState(Fame.GetTeamMemberCount(entry))})";

    public string GetEntrySummary(int entry)
        => Fame.GetTeamSummary(entry, GameInfo.Strings.specieslist);

    public bool IsEntryEditable(int entry) => (uint)entry < (uint)EntryCount;
    public bool CanDeleteEntry(int entry) => entry > 0;
    public bool CanClearSlot(int entry, int slot) => slot > 0;
    public bool HasEntity(int entry, int slot) => !Fame.GetEntity(entry, slot).IsEmpty;
    public bool HasAnyEntity(int entry) => Fame.GetTeamMemberCount(entry) > 0;

    public uint GetEntryNumber(int entry) => 0;
    public void SetEntryNumber(int entry, uint value) { }
    public DateTime GetEntryDate(int entry) => new(2000, 1, 1);
    public void SetEntryDate(int entry, DateTime date) { }

    public void LoadSlot(int entry, int slot, HallOfFameSlotData dst)
    {
        var pk = Fame.GetEntity(entry, slot);
        var nick = pk.IsEmpty ? string.Empty : pk.Nickname;
        dst.Species = pk.Species;
        dst.Form = 0;
        dst.Gender = 0;
        dst.Level = Math.Clamp(pk.Level, (byte)0, (byte)100);
        dst.HeldItem = 0;
        dst.HexId = 0;
        dst.TID16 = 0;
        dst.SID16 = 0;
        dst.IsShiny = false;
        dst.Nickname = nick;
        dst.IsNicknamed = !pk.IsEmpty && !IsDefaultNickname(pk.Species, nick);
        dst.OriginalTrainerName = string.Empty;
        dst.OriginalTrainerGender = 0;
        dst.Move1 = dst.Move2 = dst.Move3 = dst.Move4 = 0;
    }

    public void SaveSlot(int entry, int slot, HallOfFameSlotData src)
    {
        var pk = Fame.GetEntity(entry, slot);
        if (src.Species == 0 || src.Species > Save.MaxSpeciesID)
        {
            pk.Clear();
            return;
        }
        pk.Species = src.Species;
        pk.Level = src.Level;
        if (pk.Nickname != src.Nickname)
            pk.Nickname = src.Nickname;
    }

    public void ClearSlot(int entry, int slot) => Fame.GetEntity(entry, slot).Clear();

    public void ImportPKM(int entry, int slot, PKM pk)
    {
        var ent = Fame.GetEntity(entry, slot);
        if (pk is PK1 pk1)
        {
            ent.Register(pk1);
            return;
        }
        ent.Clear();
        ent.Species = pk.Species;
        ent.Level = pk.CurrentLevel;
        ent.Nickname = pk.Nickname;
    }

    public Bitmap GetSprite(int entry, int slot)
    {
        var pk = Fame.GetEntity(entry, slot);
        return SpriteUtil.GetSprite(pk.Species, 0, 0, 0, 0, false, Shiny.Never, EntityContext.Gen1);
    }

    public bool IsDefaultNickname(ushort species, string nickname)
    {
        if (species == 0 || species > Save.MaxSpeciesID)
            return true;
        return nickname == SpeciesName.GetSpeciesNameGeneration(species, Save.Language, 1);
    }

    public void OpenNicknameTrash(TextBox tb, int entry, int slot)
    {
        var pk = Fame.GetEntity(entry, slot);
        if (tb.Text != pk.Nickname)
            pk.Nickname = tb.Text;
        TrashEditor.Show(tb, Save, pk.NicknameTrash);
    }

    public void OpenOTTrash(TextBox tb, int entry, int slot) { }
    public string GetShowdownText(int entry, int slot, in BattleTemplateExportSettings settings) => string.Empty;
    public string GetTeamShowdownText(int entry, in BattleTemplateExportSettings settings) => string.Empty;

    public int RegisterParty(int currentEntry, DateTime date, bool shiftHeld)
    {
        var count = Fame.RegisterParty(Save, Save.HallOfFameCount);
        Save.HallOfFameCount = count;
        return count - 1;
    }

    public int DeleteEntry(int entry)
    {
        Fame.Delete(entry);
        return entry;
    }

    public void ClearAll()
    {
        Fame.Clear();
        Save.HallOfFameCount = 0;
    }

    public void Commit() => Origin.CopyChangesFrom(Save);
}

internal sealed class HallOfFameAdapter2 : IHallOfFameAdapter
{
    private readonly SAV2 Origin;
    private readonly SAV2 Save;
    private readonly HallOfFameReader2 Fame;

    public HallOfFameAdapter2(SAV2 sav)
    {
        Save = (SAV2)(Origin = sav).Clone();
        Fame = Save.HallOfFame;
    }

    public SaveFile SAV => Save;
    public int EntryCount => HallOfFameReader2.TeamCount;

    public bool HasTotalClears => true;
    public uint MaxTotalClears => HallOfFameReader2.MaxClears;
    public uint TotalClears
    {
        get => Save.HallOfFameCount;
        set => Save.HallOfFameCount = (byte)Math.Min(value, HallOfFameReader2.MaxClears);
    }
    public bool HasEntryNumber => true;
    public bool IsWinCountLabel => true;
    public uint MaxEntryNumber => byte.MaxValue;
    public bool HasDate => false;
    public bool CanRegisterParty => true;
    public bool CanClearAll => true;
    public bool HasShowdownExport => false;

    public bool HasGender => false;
    public bool HasForm => false;
    public bool HasHeldItem => false;
    public bool HasNicknamedFlag => true;
    public int MaxNicknameLength => Save.MaxStringLengthNickname;
    public bool HasOT => false;
    public int MaxOTLength => 0;
    public bool HasOTGender => false;
    public bool HasDV16 => true;
    public bool HasPID => false;
    public bool HasEC => false;
    public bool HasShiny => true;
    public bool IsShinyEditable => false;
    public bool HasTID => true;
    public bool HasSID => false;
    public bool HasMoves => false;

    public string GetEntryLabel(int entry)
        => $"{entry + 1:00} ({IHallOfFameAdapter.GetTeamState(Fame.GetTeamMemberCount(entry))})";

    public string GetEntrySummary(int entry)
        => Fame.GetTeamSummary(entry, GameInfo.Strings.specieslist);

    public bool IsEntryEditable(int entry) => (uint)entry < (uint)EntryCount;
    public bool CanDeleteEntry(int entry) => (uint)entry < (uint)EntryCount;
    public bool CanClearSlot(int entry, int slot) => (uint)entry < (uint)EntryCount && (uint)slot < HallOfFameReader2.SlotsPerTeam;
    public bool HasEntity(int entry, int slot) => !Fame.GetEntity(entry, slot).IsEmpty;
    public bool HasAnyEntity(int entry) => Fame.GetTeamMemberCount(entry) > 0;

    public uint GetEntryNumber(int entry) => Fame.GetWinCount(entry);

    public void SetEntryNumber(int entry, uint value)
    {
        Fame.SetWinCount(entry, (byte)Math.Min(value, byte.MaxValue));
        Fame.EnsureTeamTerminator(entry);
    }

    public DateTime GetEntryDate(int entry) => new(2000, 1, 1);
    public void SetEntryDate(int entry, DateTime date) { }

    public void LoadSlot(int entry, int slot, HallOfFameSlotData dst)
    {
        var pk = Fame.GetEntity(entry, slot);
        var nick = pk.IsEmpty ? string.Empty : pk.Nickname;
        dst.Species = pk.Species;
        dst.Form = 0;
        dst.Gender = 0;
        dst.Level = Math.Clamp(pk.Level, (byte)0, (byte)100);
        dst.HeldItem = 0;
        dst.HexId = pk.DV16;
        dst.TID16 = pk.TID16;
        dst.SID16 = 0;
        dst.IsShiny = pk.IsShiny;
        dst.Nickname = nick;
        dst.IsNicknamed = !pk.IsEmpty && !IsDefaultNickname(pk.Species, nick);
        dst.OriginalTrainerName = string.Empty;
        dst.OriginalTrainerGender = 0;
        dst.Move1 = dst.Move2 = dst.Move3 = dst.Move4 = 0;
    }

    public void SaveSlot(int entry, int slot, HallOfFameSlotData src)
    {
        var pk = Fame.GetEntity(entry, slot);
        if (src.Species == 0 || src.Species > Save.MaxSpeciesID)
        {
            pk.Clear();
            Fame.EnsureTeamTerminator(entry);
            return;
        }

        if (Fame.GetWinCount(entry) == 0)
            Fame.SetWinCount(entry, (byte)Math.Max(1, (int)Save.HallOfFameCount));

        pk.Species = src.Species;
        pk.Level = src.Level;
        pk.TID16 = src.TID16;
        pk.DV16 = (ushort)(src.HexId & 0xFFFF);
        if (pk.Nickname != src.Nickname)
            pk.Nickname = src.Nickname;
        Fame.EnsureTeamTerminator(entry);
    }

    public void ClearSlot(int entry, int slot)
    {
        Fame.GetEntity(entry, slot).Clear();
        Fame.EnsureTeamTerminator(entry);
    }

    public void ImportPKM(int entry, int slot, PKM pk)
    {
        if (Fame.GetWinCount(entry) == 0)
            Fame.SetWinCount(entry, (byte)Math.Max(1, (int)Save.HallOfFameCount));

        var ent = Fame.GetEntity(entry, slot);
        if (pk is PK2 pk2)
        {
            ent.Register(pk2);
        }
        else
        {
            ent.Clear();
            ent.Species = pk.Species;
            ent.TID16 = pk.TID16;
            ent.DV16 = (ushort)((pk.IV_ATK << 12) | (pk.IV_DEF << 8) | (pk.IV_SPE << 4) | pk.IV_SPA);
            ent.Level = pk.CurrentLevel;
            ent.Nickname = pk.Nickname;
        }
        Fame.EnsureTeamTerminator(entry);
    }

    public Bitmap GetSprite(int entry, int slot)
    {
        var pk = Fame.GetEntity(entry, slot);
        return SpriteUtil.GetSprite(pk.Species, pk.DisplayForm, 0, 0, 0, false, pk.IsShiny ? Shiny.Always : Shiny.Never, EntityContext.Gen2);
    }

    public bool IsDefaultNickname(ushort species, string nickname)
    {
        if (species == 0 || species > Save.MaxSpeciesID)
            return true;
        return nickname == SpeciesName.GetSpeciesNameGeneration(species, Save.Language, 2);
    }

    public void OpenNicknameTrash(TextBox tb, int entry, int slot)
    {
        var pk = Fame.GetEntity(entry, slot);
        if (tb.Text != pk.Nickname)
            pk.Nickname = tb.Text;
        TrashEditor.Show(tb, Save, pk.NicknameTrash);
    }

    public void OpenOTTrash(TextBox tb, int entry, int slot) { }
    public string GetShowdownText(int entry, int slot, in BattleTemplateExportSettings settings) => string.Empty;
    public string GetTeamShowdownText(int entry, in BattleTemplateExportSettings settings) => string.Empty;

    public int RegisterParty(int currentEntry, DateTime date, bool shiftHeld)
    {
        Save.HallOfFameCount = Fame.RegisterParty(Save, Save.HallOfFameCount);
        return 0;
    }

    public int DeleteEntry(int entry)
    {
        Fame.Delete(entry);
        return entry;
    }

    public void ClearAll()
    {
        Fame.Clear();
        Save.HallOfFameCount = 0;
    }

    public void Commit() => Origin.CopyChangesFrom(Save);
}

internal sealed class HallOfFameAdapter3 : IHallOfFameAdapter
{
    private const int SlotsPerTeam = 6;
    private readonly SAV3 Origin;
    private readonly SAV3 Save;
    private readonly HallFame3Entry[] Fame;

    public HallOfFameAdapter3(SAV3 sav)
    {
        Save = (SAV3)(Origin = sav).Clone();
        Fame = HallFame3Entry.GetEntries(Save);
    }

    public SaveFile SAV => Save;
    public int EntryCount => Fame.Length;

    public bool HasTotalClears => false;
    public uint MaxTotalClears => 0;
    public uint TotalClears { get => 0; set { } }
    public bool HasEntryNumber => false;
    public bool IsWinCountLabel => false;
    public uint MaxEntryNumber => 0;
    public bool HasDate => false;
    public bool CanRegisterParty => true;
    public bool CanClearAll => true;
    public bool HasShowdownExport => false;

    public bool HasGender => false;
    public bool HasForm => false;
    public bool HasHeldItem => false;
    public bool HasNicknamedFlag => false;
    public int MaxNicknameLength => 10;
    public bool HasOT => false;
    public int MaxOTLength => 0;
    public bool HasOTGender => false;
    public bool HasDV16 => false;
    public bool HasPID => true;
    public bool HasEC => false;
    public bool HasShiny => true;
    public bool IsShinyEditable => false;
    public bool HasTID => true;
    public bool HasSID => true;
    public bool HasMoves => false;

    private int GetMemberCount(int entry)
    {
        int count = 0;
        for (int i = 0; i < SlotsPerTeam; i++)
        {
            if (Fame[entry].GetMember(i).Species != 0)
                count++;
        }
        return count;
    }

    public string GetEntryLabel(int entry)
        => $"{entry + 1:00} ({IHallOfFameAdapter.GetTeamState(GetMemberCount(entry))})";

    public string GetEntrySummary(int entry)
    {
        var sb = new StringBuilder();
        var speciesNames = GameInfo.Strings.specieslist;
        for (int i = 0; i < SlotsPerTeam; i++)
        {
            var pk = Fame[entry].GetMember(i);
            if (pk.Species == 0)
            {
                sb.AppendLine($"{i + 1}: ✕");
                continue;
            }
            var speciesName = pk.Species < speciesNames.Length ? speciesNames[pk.Species] : $"{pk.Species}";
            var shiny = pk.IsShiny ? " ★" : string.Empty;
            sb.AppendLine($"{i + 1}: {pk.Nickname} ({speciesName} Lv.{pk.Level}){shiny}");
        }
        return sb.ToString();
    }

    public bool IsEntryEditable(int entry) => (uint)entry < (uint)EntryCount;
    public bool CanDeleteEntry(int entry) => (uint)entry < (uint)EntryCount;
    public bool CanClearSlot(int entry, int slot) => (uint)entry < (uint)EntryCount && (uint)slot < SlotsPerTeam;
    public bool HasEntity(int entry, int slot) => Fame[entry].GetMember(slot).Species != 0;
    public bool HasAnyEntity(int entry) => GetMemberCount(entry) > 0;

    public uint GetEntryNumber(int entry) => 0;
    public void SetEntryNumber(int entry, uint value) { }
    public DateTime GetEntryDate(int entry) => new(2000, 1, 1);
    public void SetEntryDate(int entry, DateTime date) { }

    public void LoadSlot(int entry, int slot, HallOfFameSlotData dst)
    {
        var pk = Fame[entry].GetMember(slot);
        dst.Species = pk.Species;
        dst.Form = 0;
        dst.Gender = 0;
        dst.Level = (byte)Math.Clamp(pk.Level, 0, 100);
        dst.HeldItem = 0;
        dst.HexId = pk.PID;
        dst.TID16 = pk.TID16;
        dst.SID16 = pk.SID16;
        dst.IsShiny = pk.IsShiny;
        dst.IsNicknamed = true;
        dst.Nickname = pk.Species == 0 ? string.Empty : pk.Nickname;
        dst.OriginalTrainerName = string.Empty;
        dst.OriginalTrainerGender = 0;
        dst.Move1 = dst.Move2 = dst.Move3 = dst.Move4 = 0;
    }

    public void SaveSlot(int entry, int slot, HallOfFameSlotData src)
    {
        var pk = Fame[entry].GetMember(slot);
        if (src.Species == 0)
        {
            pk.Data.Clear();
            return;
        }
        pk.Species = src.Species;
        pk.Level = src.Level;
        pk.PID = src.HexId;
        pk.TID16 = src.TID16;
        pk.SID16 = src.SID16;
        if (pk.Nickname != src.Nickname)
            pk.Nickname = src.Nickname;
    }

    public void ClearSlot(int entry, int slot) => Fame[entry].GetMember(slot).Data.Clear();

    public void ImportPKM(int entry, int slot, PKM pk)
    {
        var ent = Fame[entry].GetMember(slot);
        if (pk is PK3)
        {
            ent.CopyFrom(pk);
            return;
        }
        ent.Data.Clear();
        ent.Species = pk.Species;
        ent.Level = pk.CurrentLevel;
        ent.PID = pk.PID;
        ent.ID32 = pk.ID32;
        ent.Nickname = pk.Nickname;
    }

    public Bitmap GetSprite(int entry, int slot)
    {
        var pk = Fame[entry].GetMember(slot);
        var shiny = pk.IsShiny ? Shiny.Always : Shiny.Never;
        return SpriteUtil.GetSprite(pk.Species, pk.DisplayForm(Save.Version), 0, 0, 0, false, shiny, EntityContext.Gen3);
    }

    public bool IsDefaultNickname(ushort species, string nickname)
    {
        if (species == 0 || species > Save.MaxSpeciesID)
            return true;
        return nickname == SpeciesName.GetSpeciesNameGeneration(species, Save.Language, 3);
    }

    public void OpenNicknameTrash(TextBox tb, int entry, int slot)
    {
        var pk = Fame[entry].GetMember(slot);
        if (tb.Text != pk.Nickname)
            pk.Nickname = tb.Text;
        TrashEditor.Show(tb, Save, pk.NicknameTrash);
    }

    public void OpenOTTrash(TextBox tb, int entry, int slot) { }
    public string GetShowdownText(int entry, int slot, in BattleTemplateExportSettings settings) => string.Empty;
    public string GetTeamShowdownText(int entry, in BattleTemplateExportSettings settings) => string.Empty;

    public int RegisterParty(int currentEntry, DateTime date, bool shiftHeld)
    {
        var party = new PK3[SlotsPerTeam];
        var partyCount = Save.PartyCount;
        for (int i = 0; i < partyCount; i++)
            party[i] = (PK3)Save.GetPartySlotAtIndex(i);
        for (int i = partyCount; i < party.Length; i++)
            party[i] = new PK3();

        if (currentEntry < 0)
            currentEntry = 0;
        Fame[currentEntry].CopyFrom(party);

        if (shiftHeld)
        {
            for (int i = 0; i < Fame.Length; i++)
            {
                if (i != currentEntry)
                    Fame[i].CopyFrom(party);
            }
        }

        WinFormsUtil.Asterisk();
        return currentEntry;
    }

    public int DeleteEntry(int entry)
    {
        Fame[entry].Data.Clear();
        return entry;
    }

    public void ClearAll()
    {
        foreach (var entry in Fame)
            entry.Data.Clear();
    }

    public void Commit()
    {
        HallFame3Entry.SetEntries(Save, Fame);
        Origin.CopyChangesFrom(Save);
    }
}

internal sealed class HallOfFameAdapter4 : IHallOfFameAdapter
{
    private readonly SAV4 Origin;
    private readonly SAV4 Save;
    private readonly HallOfFame4 Fame;

    public HallOfFameAdapter4(SAV4 sav)
    {
        Save = (SAV4)(Origin = sav).Clone();
        Fame = Save.GetHallOfFame();
    }

    public SaveFile SAV => Save;
    public int EntryCount => HallOfFame4.EntryCount;

    public bool HasTotalClears => true;
    public uint MaxTotalClears => HallOfFame4.MaxTotalEntries;
    public uint TotalClears
    {
        get => Math.Min(Fame.TotalEntriesCount, MaxTotalClears);
        set => Fame.TotalEntriesCount = Math.Min(value, MaxTotalClears);
    }
    public bool HasEntryNumber => false;
    public bool IsWinCountLabel => false;
    public uint MaxEntryNumber => 0;
    public bool HasDate => true;
    public bool CanRegisterParty => true;
    public bool CanClearAll => true;
    public bool HasShowdownExport => true;

    public bool HasGender => false;
    public bool HasForm => true;
    public bool HasHeldItem => false;
    public bool HasNicknamedFlag => false;
    public int MaxNicknameLength => 10;
    public bool HasOT => true;
    public int MaxOTLength => 7;
    public bool HasOTGender => false;
    public bool HasDV16 => false;
    public bool HasPID => true;
    public bool HasEC => false;
    public bool HasShiny => true;
    public bool IsShinyEditable => false;
    public bool HasTID => true;
    public bool HasSID => true;
    public bool HasMoves => true;

    public string GetEntryLabel(int entry)
    {
        if (entry >= Fame.StoredCount)
            return $"{entry + 1:00} (✕)";
        var clearNum = Fame.GetClearNumber(entry);
        var count = Fame.GetDisplayEntry(entry).MemberCount;
        return $"#{clearNum:0000} ({count}/6)";
    }

    public string GetEntrySummary(int entry)
        => Fame.GetEntrySummary(entry, GameInfo.Strings.specieslist, GameInfo.Strings.movelist);

    public bool IsEntryEditable(int entry) => entry >= 0 && entry < Fame.StoredCount;
    public bool CanDeleteEntry(int entry) => IsEntryEditable(entry);
    public bool CanClearSlot(int entry, int slot) => IsEntryEditable(entry) && (uint)slot < HallFame4Entry.SlotsPerTeam;
    public bool HasEntity(int entry, int slot) => IsEntryEditable(entry) && !Fame.GetDisplayEntry(entry).GetEntity(slot).IsEmpty;

    public bool HasAnyEntity(int entry)
    {
        if (!IsEntryEditable(entry))
            return false;
        var team = Fame.GetDisplayEntry(entry);
        for (int i = 0; i < HallFame4Entry.SlotsPerTeam; i++)
        {
            if (!team.GetEntity(i).IsEmpty)
                return true;
        }
        return false;
    }

    public uint GetEntryNumber(int entry) => 0;
    public void SetEntryNumber(int entry, uint value) { }

    public DateTime GetEntryDate(int entry)
    {
        if (!IsEntryEditable(entry))
            return new DateTime(2000, 1, 1);
        var e = Fame.GetDisplayEntry(entry);
        return IHallOfFameAdapter.ToSafeDate(e.Year, e.Month, e.Day);
    }

    public void SetEntryDate(int entry, DateTime date)
    {
        if (!IsEntryEditable(entry))
            return;
        var e = Fame.GetDisplayEntry(entry);
        e.Year = (ushort)Math.Clamp(date.Year - 2000, 0, 99);
        e.Month = (byte)date.Month;
        e.Day = (byte)date.Day;
    }

    public void LoadSlot(int entry, int slot, HallOfFameSlotData dst)
    {
        var pk = Fame.GetDisplayEntry(entry).GetEntity(slot);
        dst.Species = pk.Species;
        dst.Form = pk.Form;
        dst.Gender = EntityGender.GetFromPID(pk.Species, pk.PID);
        dst.Level = Math.Clamp(pk.Level, (byte)0, (byte)100);
        dst.HeldItem = 0;
        dst.HexId = pk.PID;
        dst.TID16 = pk.TID16;
        dst.SID16 = pk.SID16;
        dst.IsShiny = pk.IsShiny;
        dst.IsNicknamed = true;
        dst.Nickname = pk.IsEmpty ? string.Empty : pk.Nickname;
        dst.OriginalTrainerName = pk.IsEmpty ? string.Empty : pk.OriginalTrainerName;
        dst.OriginalTrainerGender = 0;
        dst.Move1 = pk.Move1;
        dst.Move2 = pk.Move2;
        dst.Move3 = pk.Move3;
        dst.Move4 = pk.Move4;
    }

    public void SaveSlot(int entry, int slot, HallOfFameSlotData src)
    {
        var pk = Fame.GetDisplayEntry(entry).GetEntity(slot);
        if (src.Species == 0 || src.Species > Save.MaxSpeciesID)
        {
            pk.Clear();
            return;
        }
        pk.Species = src.Species;
        pk.Form = src.Form;
        pk.Level = src.Level;
        pk.PID = src.HexId;
        pk.TID16 = src.TID16;
        pk.SID16 = src.SID16;
        if (pk.Nickname != src.Nickname)
            pk.Nickname = src.Nickname;
        if (pk.OriginalTrainerName != src.OriginalTrainerName)
            pk.OriginalTrainerName = src.OriginalTrainerName;
        pk.Move1 = src.Move1;
        pk.Move2 = src.Move2;
        pk.Move3 = src.Move3;
        pk.Move4 = src.Move4;
    }

    public void ClearSlot(int entry, int slot) => Fame.GetDisplayEntry(entry).GetEntity(slot).Clear();

    public void ImportPKM(int entry, int slot, PKM pk)
    {
        var ent = Fame.GetDisplayEntry(entry).GetEntity(slot);
        if (pk is PK4 pk4)
        {
            ent.Register(pk4);
            return;
        }
        ent.Clear();
        ent.Species = pk.Species;
        ent.Level = pk.CurrentLevel;
        ent.Form = pk.Form;
        ent.PID = pk.PID;
        ent.ID32 = pk.ID32;
        ent.Move1 = pk.Move1;
        ent.Move2 = pk.Move2;
        ent.Move3 = pk.Move3;
        ent.Move4 = pk.Move4;
        ent.Nickname = pk.Nickname;
        ent.OriginalTrainerName = pk.OriginalTrainerName;
    }

    public Bitmap GetSprite(int entry, int slot)
    {
        var pk = Fame.GetDisplayEntry(entry).GetEntity(slot);
        var gender = EntityGender.GetFromPID(pk.Species, pk.PID);
        return SpriteUtil.GetSprite(pk.Species, pk.Form, gender, 0, 0, false, pk.IsShiny ? Shiny.Always : Shiny.Never, EntityContext.Gen4);
    }

    public bool IsDefaultNickname(ushort species, string nickname) => false;

    public void OpenNicknameTrash(TextBox tb, int entry, int slot)
    {
        var pk = Fame.GetDisplayEntry(entry).GetEntity(slot);
        if (tb.Text != pk.Nickname)
            pk.Nickname = tb.Text;
        TrashEditor.Show(tb, Save, pk.NicknameTrash);
    }

    public void OpenOTTrash(TextBox tb, int entry, int slot)
    {
        var pk = Fame.GetDisplayEntry(entry).GetEntity(slot);
        if (tb.Text != pk.OriginalTrainerName)
            pk.OriginalTrainerName = tb.Text;
        TrashEditor.Show(tb, Save, pk.OriginalTrainerTrash);
    }

    public string GetShowdownText(int entry, int slot, in BattleTemplateExportSettings settings)
    {
        var ent = Fame.GetDisplayEntry(entry).GetEntity(slot);
        return ent.IsEmpty ? string.Empty : ent.GetShowdownText(settings);
    }

    public string GetTeamShowdownText(int entry, in BattleTemplateExportSettings settings)
    {
        var team = Fame.GetDisplayEntry(entry);
        var list = new List<string>(HallFame4Entry.SlotsPerTeam);
        for (int i = 0; i < HallFame4Entry.SlotsPerTeam; i++)
        {
            var ent = team.GetEntity(i);
            if (!ent.IsEmpty)
                list.Add(ent.GetShowdownText(settings));
        }
        return list.Count == 0 ? string.Empty : string.Join(Environment.NewLine + Environment.NewLine, list);
    }

    public int RegisterParty(int currentEntry, DateTime date, bool shiftHeld)
    {
        Fame.RegisterParty(Save, date);
        return 0;
    }

    public int DeleteEntry(int entry)
    {
        Fame.DeleteDisplayEntry(entry);
        return Math.Clamp(entry, 0, EntryCount - 1);
    }

    public void ClearAll()
    {
        Fame.ClearPayload();
        Fame.Revision = 0;
    }

    public void Commit()
    {
        Save.SetHallOfFame(Fame);
        Origin.CopyChangesFrom(Save);
    }
}

internal sealed class HallOfFameAdapter5 : IHallOfFameAdapter
{
    private readonly SAV5 Origin;
    private readonly SAV5 Save;
    private readonly HallFame5First First;
    private readonly HallOfFame5 Fame;

    public HallOfFameAdapter5(SAV5 sav)
    {
        Save = (SAV5)(Origin = sav).Clone();
        First = Save.HallOfFameFirst;
        Fame = Save.GetHallOfFame();
    }

    private HallFame5Entry GetEntry(int index)
        => index == 0 ? First.Entry : Fame.GetDisplayEntry(index - 1);

    public SaveFile SAV => Save;
    public int EntryCount => HallOfFame5.EntryCount + 1; // 0 = First, 1..15 = recent

    public bool HasTotalClears => true;
    public uint MaxTotalClears => HallOfFame5.MaxTotalEntries;
    public uint TotalClears
    {
        get => Math.Min(Fame.RecordCount, MaxTotalClears);
        set => Fame.RecordCount = Math.Min(value, MaxTotalClears);
    }
    public bool HasEntryNumber => false;
    public bool IsWinCountLabel => false;
    public uint MaxEntryNumber => 0;
    public bool HasDate => true;
    public bool CanRegisterParty => true;
    public bool CanClearAll => true;
    public bool HasShowdownExport => true;

    public bool HasGender => true;
    public bool HasForm => true;
    public bool HasHeldItem => false;
    public bool HasNicknamedFlag => false;
    public int MaxNicknameLength => 10;
    public bool HasOT => true;
    public int MaxOTLength => 7;
    public bool HasOTGender => false;
    public bool HasDV16 => false;
    public bool HasPID => true;
    public bool HasEC => false;
    public bool HasShiny => true;
    public bool IsShinyEditable => false;
    public bool HasTID => true;
    public bool HasSID => true;
    public bool HasMoves => true;

    public string GetEntryLabel(int entry)
    {
        if (entry == 0)
            return First.HasData ? $"First ({First.Entry.MemberCount}/6)" : "First (✕)";

        int recentIdx = entry - 1;
        if (recentIdx >= Fame.StoredCount)
            return $"{entry:00} (✕)";
        var clearNum = Fame.GetClearNumber(recentIdx);
        var count = Fame.GetDisplayEntry(recentIdx).MemberCount;
        return $"#{clearNum:0000} ({count}/6)";
    }

    public string GetEntrySummary(int entry)
        => entry == 0
            ? First.Entry.GetSummary("First Clear", GameInfo.Strings.specieslist, GameInfo.Strings.movelist)
            : Fame.GetEntrySummary(entry - 1, GameInfo.Strings.specieslist, GameInfo.Strings.movelist);

    public bool IsEntryEditable(int entry) => entry == 0 || (entry > 0 && entry - 1 < Fame.StoredCount);
    public bool CanDeleteEntry(int entry) => entry == 0 ? First.HasData : IsEntryEditable(entry);
    public bool CanClearSlot(int entry, int slot) => IsEntryEditable(entry) && (uint)slot < HallFame5Entry.SlotsPerTeam;
    public bool HasEntity(int entry, int slot) => IsEntryEditable(entry) && !GetEntry(entry).GetEntity(slot).IsEmpty;

    public bool HasAnyEntity(int entry)
    {
        if (!IsEntryEditable(entry))
            return false;
        var team = GetEntry(entry);
        for (int i = 0; i < HallFame5Entry.SlotsPerTeam; i++)
        {
            if (!team.GetEntity(i).IsEmpty)
                return true;
        }
        return false;
    }

    public uint GetEntryNumber(int entry) => 0;
    public void SetEntryNumber(int entry, uint value) { }

    public DateTime GetEntryDate(int entry)
    {
        if (!IsEntryEditable(entry))
            return new DateTime(2000, 1, 1);
        var e = GetEntry(entry);
        return IHallOfFameAdapter.ToSafeDate(e.Year, e.Month, e.Day);
    }

    public void SetEntryDate(int entry, DateTime date)
    {
        if (!IsEntryEditable(entry))
            return;
        var e = GetEntry(entry);
        e.Year = (ushort)Math.Clamp(date.Year - 2000, 0, 99);
        e.Month = (byte)date.Month;
        e.Day = (byte)date.Day;
    }

    public void LoadSlot(int entry, int slot, HallOfFameSlotData dst)
    {
        var pk = GetEntry(entry).GetEntity(slot);
        dst.Species = pk.Species;
        dst.Form = pk.Form;
        dst.Gender = pk.Gender;
        dst.Level = Math.Clamp(pk.Level, (byte)0, (byte)100);
        dst.HeldItem = 0;
        dst.HexId = pk.PID;
        dst.TID16 = pk.TID16;
        dst.SID16 = pk.SID16;
        dst.IsShiny = pk.IsShiny;
        dst.IsNicknamed = true;
        dst.Nickname = pk.IsEmpty ? string.Empty : pk.Nickname;
        dst.OriginalTrainerName = pk.IsEmpty ? string.Empty : pk.OriginalTrainerName;
        dst.OriginalTrainerGender = 0;
        dst.Move1 = pk.Move1;
        dst.Move2 = pk.Move2;
        dst.Move3 = pk.Move3;
        dst.Move4 = pk.Move4;
    }

    public void SaveSlot(int entry, int slot, HallOfFameSlotData src)
    {
        var pk = GetEntry(entry).GetEntity(slot);
        if (src.Species == 0 || src.Species > Save.MaxSpeciesID)
        {
            pk.Clear();
            return;
        }
        pk.Species = src.Species;
        pk.Form = src.Form;
        pk.Gender = (byte)(src.Gender & 0x3);
        pk.Level = src.Level;
        pk.PID = src.HexId;
        pk.TID16 = src.TID16;
        pk.SID16 = src.SID16;
        if (pk.Nickname != src.Nickname)
            pk.Nickname = src.Nickname;
        if (pk.OriginalTrainerName != src.OriginalTrainerName)
            pk.OriginalTrainerName = src.OriginalTrainerName;
        pk.Move1 = src.Move1;
        pk.Move2 = src.Move2;
        pk.Move3 = src.Move3;
        pk.Move4 = src.Move4;
    }

    public void ClearSlot(int entry, int slot) => GetEntry(entry).GetEntity(slot).Clear();

    public void ImportPKM(int entry, int slot, PKM pk)
    {
        var ent = GetEntry(entry).GetEntity(slot);
        if (pk is PK5 pk5)
        {
            ent.Register(pk5);
            return;
        }
        ent.Clear();
        ent.Species = pk.Species;
        ent.Level = pk.CurrentLevel;
        ent.Form = pk.Form;
        ent.Gender = pk.Gender;
        ent.PID = pk.PID;
        ent.ID32 = pk.ID32;
        ent.Move1 = pk.Move1;
        ent.Move2 = pk.Move2;
        ent.Move3 = pk.Move3;
        ent.Move4 = pk.Move4;
        ent.Nickname = pk.Nickname;
        ent.OriginalTrainerName = pk.OriginalTrainerName;
    }

    public Bitmap GetSprite(int entry, int slot)
    {
        var pk = GetEntry(entry).GetEntity(slot);
        return SpriteUtil.GetSprite(pk.Species, pk.Form, pk.Gender, 0, 0, false, pk.IsShiny ? Shiny.Always : Shiny.Never, EntityContext.Gen5);
    }

    public bool IsDefaultNickname(ushort species, string nickname) => false;

    public void OpenNicknameTrash(TextBox tb, int entry, int slot)
    {
        var pk = GetEntry(entry).GetEntity(slot);
        if (tb.Text != pk.Nickname)
            pk.Nickname = tb.Text;
        TrashEditor.Show(tb, Save, pk.NicknameTrash);
    }

    public void OpenOTTrash(TextBox tb, int entry, int slot)
    {
        var pk = GetEntry(entry).GetEntity(slot);
        if (tb.Text != pk.OriginalTrainerName)
            pk.OriginalTrainerName = tb.Text;
        TrashEditor.Show(tb, Save, pk.OriginalTrainerTrash);
    }

    public string GetShowdownText(int entry, int slot, in BattleTemplateExportSettings settings)
    {
        var ent = GetEntry(entry).GetEntity(slot);
        return ent.IsEmpty ? string.Empty : ent.GetShowdownText(settings);
    }

    public string GetTeamShowdownText(int entry, in BattleTemplateExportSettings settings)
    {
        var team = GetEntry(entry);
        var list = new List<string>(HallFame5Entry.SlotsPerTeam);
        for (int i = 0; i < HallFame5Entry.SlotsPerTeam; i++)
        {
            var ent = team.GetEntity(i);
            if (!ent.IsEmpty)
                list.Add(ent.GetShowdownText(settings));
        }
        return list.Count == 0 ? string.Empty : string.Join(Environment.NewLine + Environment.NewLine, list);
    }

    public int RegisterParty(int currentEntry, DateTime date, bool shiftHeld)
    {
        if (currentEntry == 0)
        {
            First.Entry.RegisterParty(Save, date);
            if (Fame.RecordCount == 0)
                Fame.RegisterParty(Save, date);
            return 0;
        }

        if (!First.HasData)
            First.Entry.RegisterParty(Save, date);
        Fame.RegisterParty(Save, date);
        return 1;
    }

    public int DeleteEntry(int entry)
    {
        if (entry == 0)
        {
            First.Clear();
            return 0;
        }

        Fame.DeleteDisplayEntry(entry - 1);
        return Math.Clamp(entry, 1, HallOfFame5.EntryCount);
    }

    public void ClearAll()
    {
        First.Clear();
        Fame.Clear();
    }

    public void Commit()
    {
        Save.SetHallOfFame(Fame);
        if (First.HasData)
            Save.EventWork.SetEventFlag(EventWork5.FlagGameClear, true);
        Origin.CopyChangesFrom(Save);
    }
}

internal sealed class HallOfFameAdapter6 : IHallOfFameAdapter
{
    private readonly SAV6 Origin;
    private readonly SAV6 Save;
    private readonly HallOfFame6 Fame;

    public HallOfFameAdapter6(SAV6 sav)
    {
        Save = (SAV6)(Origin = sav).Clone();
        Fame = ((ISaveBlock6Main)Save).HallOfFame;
    }

    public SaveFile SAV => Save;
    public int EntryCount => HallOfFame6.Entries;

    public bool HasTotalClears => false;
    public uint MaxTotalClears => 0;
    public uint TotalClears { get => 0; set { } }
    public bool HasEntryNumber => true;
    public bool IsWinCountLabel => false;
    public uint MaxEntryNumber => HallOfFame6.MaxComplete;
    public bool HasDate => true;
    public bool CanRegisterParty => false;
    public bool CanClearAll => false;
    public bool HasShowdownExport => true;

    public bool HasGender => true;
    public bool HasForm => true;
    public bool HasHeldItem => true;
    public bool HasNicknamedFlag => true;
    public int MaxNicknameLength => 12;
    public bool HasOT => true;
    public int MaxOTLength => 12;
    public bool HasOTGender => true;
    public bool HasDV16 => false;
    public bool HasPID => false;
    public bool HasEC => true;
    public bool HasShiny => true;
    public bool IsShinyEditable => true;
    public bool HasTID => true;
    public bool HasSID => true;
    public bool HasMoves => true;

    private int GetMemberCount(int entry)
    {
        int count = 0;
        for (int i = 0; i < HallOfFame6.PokeCount; i++)
        {
            if (new HallFame6Entity(Fame.GetEntity(entry, i), Save.Language).Species != 0)
                count++;
        }
        return count;
    }

    private HallFame6Index GetIndex(int entry) => new(Fame.GetEntry(entry)[^4..]);

    public string GetEntryLabel(int entry)
    {
        var vnd = GetIndex(entry);
        if (!vnd.HasData)
            return entry == 0 ? "First (✕)" : $"{entry:00} (✕)";
        var count = GetMemberCount(entry);
        return entry == 0 ? $"First ({count}/6)" : $"#{vnd.ClearIndex:0000} ({count}/6)";
    }

    public string GetEntrySummary(int entry)
    {
        var span = Fame.GetEntry(entry);
        var vnd = new HallFame6Index(span[^4..]);
        var sb = new StringBuilder();
        sb.AppendLine($"Entry #{vnd.ClearIndex}");
        if (!vnd.HasData)
        {
            sb.AppendLine("No records in this slot.");
            return sb.ToString();
        }

        sb.AppendLine($"Date: {2000 + vnd.Year:0000}/{vnd.Month:00}/{vnd.Day:00}");
        sb.AppendLine();

        var str = GameInfo.Strings;
        var genders = Main.GenderSymbols;
        for (int i = 0; i < HallOfFame6.PokeCount; i++)
        {
            var mon = new HallFame6Entity(span[(i * HallFame6Entity.SIZE)..], Save.Language);
            if (mon.Species == 0)
                continue;
            var genderStr = genders[(int)Math.Min(mon.Gender, 2u)];
            var shinyStr = mon.IsShiny ? "Yes" : "No";
            var otGender = genders[(int)Math.Min(mon.OriginalTrainerGender, 1u)];
            sb.AppendLine($"Name: {mon.Nickname} ({str.Species[mon.Species]} - {genderStr})");
            sb.AppendLine($"Level: {mon.Level}");
            sb.AppendLine($"Shiny: {shinyStr}");
            sb.AppendLine($"Held Item: {str.Item[mon.HeldItem]}");
            sb.AppendLine($"Move 1: {str.Move[mon.Move1]}");
            sb.AppendLine($"Move 2: {str.Move[mon.Move2]}");
            sb.AppendLine($"Move 3: {str.Move[mon.Move3]}");
            sb.AppendLine($"Move 4: {str.Move[mon.Move4]}");
            sb.AppendLine($"OT: {mon.OriginalTrainerName} ({otGender}) ({mon.TID16:00000}/{mon.SID16:00000})");
            sb.AppendLine();
        }
        return sb.ToString();
    }

    public bool IsEntryEditable(int entry) => (uint)entry < (uint)EntryCount && GetIndex(entry).HasData;
    public bool CanDeleteEntry(int entry) => entry > 0 && IsEntryEditable(entry);
    public bool CanClearSlot(int entry, int slot) => IsEntryEditable(entry) && (uint)slot < HallOfFame6.PokeCount;
    public bool HasEntity(int entry, int slot) => IsEntryEditable(entry) && new HallFame6Entity(Fame.GetEntity(entry, slot), Save.Language).Species != 0;

    public bool HasAnyEntity(int entry)
    {
        if (!IsEntryEditable(entry))
            return false;
        for (int i = 0; i < HallOfFame6.PokeCount; i++)
        {
            if (new HallFame6Entity(Fame.GetEntity(entry, i), Save.Language).Species != 0)
                return true;
        }
        return false;
    }

    public uint GetEntryNumber(int entry) => Math.Min(GetIndex(entry).ClearIndex, MaxEntryNumber);

    public void SetEntryNumber(int entry, uint value)
    {
        var span = Fame.GetEntry(entry);
        var vnd = new HallFame6Index(span[^4..]);
        if (!vnd.HasData)
            return;
        vnd.ClearIndex = value;
    }

    public DateTime GetEntryDate(int entry)
    {
        var vnd = GetIndex(entry);
        return IHallOfFameAdapter.ToSafeDate((int)vnd.Year, (int)vnd.Month, (int)vnd.Day);
    }

    public void SetEntryDate(int entry, DateTime date)
    {
        var span = Fame.GetEntry(entry);
        var vnd = new HallFame6Index(span[^4..]);
        if (!vnd.HasData)
            return;
        vnd.Year = (uint)Math.Clamp(date.Year - 2000, 0, 99);
        vnd.Month = (uint)date.Month;
        vnd.Day = (uint)date.Day;
    }

    public void LoadSlot(int entry, int slot, HallOfFameSlotData dst)
    {
        var pk = new HallFame6Entity(Fame.GetEntity(entry, slot), Save.Language);
        dst.Species = pk.Species;
        dst.Form = pk.Form;
        dst.Gender = (byte)Math.Min(pk.Gender, 2u);
        dst.Level = (byte)Math.Clamp(pk.Level, 0u, 100u);
        dst.HeldItem = pk.HeldItem;
        dst.HexId = pk.EncryptionConstant;
        dst.TID16 = pk.TID16;
        dst.SID16 = pk.SID16;
        dst.IsShiny = pk.IsShiny;
        dst.IsNicknamed = pk.IsNicknamed;
        dst.Nickname = pk.Species == 0 ? string.Empty : pk.Nickname;
        dst.OriginalTrainerName = pk.Species == 0 ? string.Empty : pk.OriginalTrainerName;
        dst.OriginalTrainerGender = (byte)(pk.OriginalTrainerGender & 1);
        dst.Move1 = pk.Move1;
        dst.Move2 = pk.Move2;
        dst.Move3 = pk.Move3;
        dst.Move4 = pk.Move4;
    }

    public void SaveSlot(int entry, int slot, HallOfFameSlotData src)
    {
        var pk = new HallFame6Entity(Fame.GetEntity(entry, slot), Save.Language);
        if (src.Species == 0)
        {
            pk.Species = 0;
            pk.HeldItem = 0;
            pk.Move1 = pk.Move2 = pk.Move3 = pk.Move4 = 0;
            pk.EncryptionConstant = 0;
            pk.TID16 = pk.SID16 = 0;
            pk.Form = 0;
            pk.Gender = 0;
            pk.Level = 0;
            pk.IsShiny = false;
            pk.IsNicknamed = false;
            pk.OriginalTrainerGender = 0;
            pk.ClearTrash();
            return;
        }

        pk.Species = src.Species;
        pk.HeldItem = src.HeldItem;
        pk.Move1 = src.Move1;
        pk.Move2 = src.Move2;
        pk.Move3 = src.Move3;
        pk.Move4 = src.Move4;
        pk.EncryptionConstant = src.HexId;
        pk.TID16 = src.TID16;
        pk.SID16 = src.SID16;
        pk.Form = src.Form;
        pk.Gender = (uint)src.Gender & 0x3;
        pk.Level = src.Level;
        pk.IsShiny = src.IsShiny;
        pk.IsNicknamed = src.IsNicknamed;
        if (pk.Nickname != src.Nickname)
            pk.Nickname = src.Nickname;
        if (pk.OriginalTrainerName != src.OriginalTrainerName)
            pk.OriginalTrainerName = src.OriginalTrainerName;
        pk.OriginalTrainerGender = (uint)src.OriginalTrainerGender & 1;
    }

    public void ClearSlot(int entry, int slot) => Fame.GetEntity(entry, slot).Clear();

    public void ImportPKM(int entry, int slot, PKM pk)
    {
        var ent = new HallFame6Entity(Fame.GetEntity(entry, slot), Save.Language);
        ent.ClearTrash();
        ent.Species = pk.Species;
        ent.HeldItem = (ushort)(pk.HeldItem > 0 && pk.HeldItem <= Save.MaxItemID ? pk.HeldItem : 0);
        ent.Move1 = pk.Move1;
        ent.Move2 = pk.Move2;
        ent.Move3 = pk.Move3;
        ent.Move4 = pk.Move4;
        ent.EncryptionConstant = pk.EncryptionConstant;
        ent.TID16 = pk.TID16;
        ent.SID16 = pk.SID16;
        ent.Form = pk.Form;
        ent.Gender = pk.Gender;
        ent.Level = pk.CurrentLevel;
        ent.IsShiny = pk.IsShiny;
        ent.IsNicknamed = pk.IsNicknamed;
        ent.OriginalTrainerGender = pk.OriginalTrainerGender;
        ent.Nickname = pk.Nickname;
        ent.OriginalTrainerName = pk.OriginalTrainerName;
    }

    public Bitmap GetSprite(int entry, int slot)
    {
        var pk = new HallFame6Entity(Fame.GetEntity(entry, slot), Save.Language);
        var shiny = pk.IsShiny ? Shiny.Always : Shiny.Never;
        return SpriteUtil.GetSprite(pk.Species, pk.Form, (byte)pk.Gender, 0, pk.HeldItem, false, shiny, EntityContext.Gen6);
    }

    public bool IsDefaultNickname(ushort species, string nickname)
    {
        if (species is 0 or > (int)Species.Volcanion)
            return true;
        return nickname == SpeciesName.GetSpeciesNameGeneration(species, Save.Language, 6);
    }

    public void OpenNicknameTrash(TextBox tb, int entry, int slot)
    {
        var pk = new HallFame6Entity(Fame.GetEntity(entry, slot), Save.Language);
        if (tb.Text != pk.Nickname)
            pk.Nickname = tb.Text;
        TrashEditor.Show(tb, Save, pk.NicknameTrash);
    }

    public void OpenOTTrash(TextBox tb, int entry, int slot)
    {
        var pk = new HallFame6Entity(Fame.GetEntity(entry, slot), Save.Language);
        if (tb.Text != pk.OriginalTrainerName)
            pk.OriginalTrainerName = tb.Text;
        TrashEditor.Show(tb, Save, pk.OriginalTrainerTrash);
    }

    public string GetShowdownText(int entry, int slot, in BattleTemplateExportSettings settings)
    {
        var mon = new HallFame6Entity(Fame.GetEntity(entry, slot), Save.Language);
        return mon.Species == 0 ? string.Empty : mon.GetShowdownText(settings);
    }

    public string GetTeamShowdownText(int entry, in BattleTemplateExportSettings settings)
    {
        var list = new List<string>(HallOfFame6.PokeCount);
        for (int i = 0; i < HallOfFame6.PokeCount; i++)
        {
            var mon = new HallFame6Entity(Fame.GetEntity(entry, i), Save.Language);
            if (mon.Species != 0)
                list.Add(mon.GetShowdownText(settings));
        }
        return list.Count == 0 ? string.Empty : string.Join(Environment.NewLine + Environment.NewLine, list);
    }

    public int RegisterParty(int currentEntry, DateTime date, bool shiftHeld) => currentEntry;

    public bool ConfirmDeleteEntry(int entry)
        => WinFormsUtil.Prompt(MessageBoxButtons.YesNo, $"Delete Entry {entry} from your records?") == DialogResult.Yes;

    public int DeleteEntry(int entry)
    {
        if (entry < 1)
            return entry;
        Fame.ClearEntry(entry);
        return Math.Clamp(entry, 0, EntryCount - 1);
    }

    public void ClearAll() { }

    public void Commit() => Origin.CopyChangesFrom(Save);
}

