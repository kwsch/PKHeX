using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace PKHeX.Core;

/// <summary>
/// Base Class for Save Files
/// </summary>
public abstract class SaveFile : ITrainerInfo, IGameValueLimit, IStringConverter, ITrainerID32
{
    public readonly Memory<byte> Buffer;
    public Span<byte> Data => Buffer.Span;

    public SaveFileState State { get; }
    public SaveFileMetadata Metadata { get; private set; }

    protected SaveFile(Memory<byte> data, bool exportable = true)
    {
        Buffer = data;
        State = new SaveFileState(exportable);
        Metadata = new SaveFileMetadata(this);
    }

    protected SaveFile([ConstantExpected] int size = 0) : this(size == 0 ? [] : new byte[size], false) { }

    protected internal abstract string ShortSummary { get; }
    public abstract string Extension { get; }

    protected abstract SaveFile CloneInternal();

    public SaveFile Clone()
    {
        var sav = CloneInternal();
        sav.Metadata = Metadata.CloneInternal(sav);
        return sav;
    }

    public virtual string PlayTimeString => $"{PlayedHours}ː{PlayedMinutes:00}ː{PlayedSeconds:00}"; // not :

    public virtual IReadOnlyList<string> PKMExtensions => EntityFileExtension.GetExtensionsAtOrBelow(Generation);

    // General SAV Properties
    public Memory<byte> Write(BinaryExportSetting setting = BinaryExportSetting.None)
    {
        var data = GetFinalData();
        return Metadata.Finalize(data, setting);
    }

    protected virtual Memory<byte> GetFinalData()
    {
        SetChecksums();
        return Data.ToArray();
    }

    #region Metadata & Limits
    public virtual string MiscSaveInfo() => string.Empty;
    public virtual bool IsVersionValid() => true;
    public abstract GameVersion Version { get; set; }
    public abstract bool ChecksumsValid { get; }
    public abstract string ChecksumInfo { get; }
    public abstract byte Generation { get; }
    public abstract EntityContext Context { get; }
    #endregion

    #region Savedata Container Handling
    public void SetData(ReadOnlySpan<byte> input, int offset) => SetData(Data[offset..], input);

    public void SetData(Span<byte> dest, ReadOnlySpan<byte> input)
    {
        input.CopyTo(dest);
        State.Edited = true;
    }

    public abstract string GetString(ReadOnlySpan<byte> data);
    public abstract int LoadString(ReadOnlySpan<byte> data, Span<char> text);
    public abstract int SetString(Span<byte> destBuffer, ReadOnlySpan<char> value, int maxLength, StringConverterOption option);
    #endregion

    public virtual void CopyChangesFrom(SaveFile sav) => SetData(sav.Data, 0);

    // Offsets

    #region Stored PKM Limits
    public abstract IPersonalTable Personal { get; }
    public abstract int MaxStringLengthTrainer { get; }
    public abstract int MaxStringLengthNickname { get; }
    public abstract ushort MaxMoveID { get; }
    public abstract ushort MaxSpeciesID { get; }
    public abstract int MaxAbilityID { get; }
    public abstract int MaxItemID { get; }
    public abstract int MaxBallID { get; }
    public abstract GameVersion MaxGameID { get; }
    public virtual GameVersion MinGameID => 0;
    #endregion

    /// <summary>
    /// Gets the <see cref="bool"/> status of the Flag at the specified offset and index.
    /// </summary>
    /// <param name="offset">Offset to read from</param>
    /// <param name="bitIndex">Bit index to read</param>
    /// <returns>Flag is Set (true) or not Set (false)</returns>
    public virtual bool GetFlag(int offset, int bitIndex) => GetFlag(Data, offset, bitIndex);

    /// <summary>
    /// Sets the <see cref="bool"/> status of the Flag at the specified offset and index.
    /// </summary>
    /// <param name="offset">Offset to read from</param>
    /// <param name="bitIndex">Bit index to read</param>
    /// <param name="value">Flag status to set</param>
    /// <remarks>Flag is Set (true) or not Set (false)</remarks>
    public virtual void SetFlag(int offset, int bitIndex, bool value) => SetFlag(Data, offset, bitIndex, value);

    public bool GetFlag(Span<byte> data, int offset, int bitIndex) => FlagUtil.GetFlag(data, offset, bitIndex);
    public void SetFlag(Span<byte> data, int offset, int bitIndex, bool value)
    {
        FlagUtil.SetFlag(data, offset, bitIndex, value);
        State.Edited = true;
    }

    public virtual PlayerBag Inventory => new EmptyPlayerBag();

    #region Player Info
    public virtual byte Gender { get; set; }
    public virtual int Language { get => -1; set { } }
    public virtual uint ID32 { get; set; }
    public virtual ushort TID16 { get; set; }
    public virtual ushort SID16 { get; set; }
    public virtual string OT { get; set; } = TrainerName.ProgramINT;
    public virtual int PlayedHours { get; set; }
    public virtual int PlayedMinutes { get; set; }
    public virtual int PlayedSeconds { get; set; }
    public virtual uint SecondsToStart { get; set; }
    public virtual uint SecondsToFame { get; set; }
    public virtual uint Money { get; set; }
    public abstract int BoxCount { get; }
    public virtual int SlotCount => BoxCount * BoxSlotCount;
    public virtual int MaxMoney => 9999999;
    public virtual int MaxCoins => 9999;

    public TrainerIDFormat TrainerIDDisplayFormat => this.GetTrainerIDFormat();
    public uint TrainerTID7 { get => this.GetTrainerTID7(); set => this.SetTrainerTID7(value); }
    public uint TrainerSID7 { get => this.GetTrainerSID7(); set => this.SetTrainerSID7(value); }
    public uint DisplayTID { get => this.GetDisplayTID(); set => this.SetDisplayTID(value); }
    public uint DisplaySID { get => this.GetDisplaySID(); set => this.SetDisplaySID(value); }

    #endregion

    #region Party
    public virtual int PartyCount { get; protected set; }
    protected int Party { get; set; } = int.MinValue;
    public virtual bool HasParty => Party > -1;
    public abstract int GetPartyOffset(int slot);

    public bool IsPartyAllEggs(int except = -1)
    {
        if (!HasParty)
            return false;

        for (int i = 0; i < MaxPartyCount; i++)
        {
            if (i == except)
                continue;

            if (IsPartySlotNotEggOrEmpty(i))
                return false;
        }

        return true;
    }

    private bool IsPartySlotNotEggOrEmpty(int index)
    {
        var slot = GetPartySlotAtIndex(index);
        return !slot.IsEgg && slot.Species != 0;
    }

    private const int MaxPartyCount = 6;

    public IList<PKM> PartyData
    {
        get
        {
            var count = PartyCount;
            if ((uint)count > MaxPartyCount)
                count = MaxPartyCount;

            PKM[] data = new PKM[count];
            for (int i = 0; i < data.Length; i++)
                data[i] = GetPartySlotAtIndex(i);
            return data;
        }
        set => SetPartyData(value);
    }

    /// <summary>
    /// Overwrites the party with <paramref name="value"/> using the specified <paramref name="settings"/>.
    /// </summary>
    /// <param name="value">Party entities to write (0 to 6).</param>
    /// <param name="settings">Settings controlling automatic adaptation, slot conditioning, and save bookkeeping.</param>
    public void SetPartyData(IList<PKM> value, EntityImportSettings settings = default)
    {
        if (value.Count > MaxPartyCount)
            throw new ArgumentOutOfRangeException(nameof(value), $"Expected 0-6, got {value.Count}");

        int ctr = 0;
        foreach (var exist in value.Where(pk => pk.Species != 0))
            SetPartySlotAtIndex(exist, ctr++, settings);
        PartyCount = ctr;
        for (int i = ctr; i < MaxPartyCount; i++)
            SetPartySlotAtIndex(BlankPKM, i, EntityImportSettings.Verbatim);
    }
    #endregion

    // Varied Methods
    protected abstract void SetChecksums();

    private Span<byte> GetPartySpan(int index) => PartyBuffer[GetPartyOffset(index)..];

    /// <summary>
    /// Gets the exact raw byte slice for the party slot at <paramref name="index"/>, including any slot-adjacent footer bytes.
    /// </summary>
    protected Span<byte> GetPartySlotSpan(int index) => PartyBuffer.Slice(GetPartyOffset(index), SIZE_PARTYSLOT);

    public PKM GetPartySlotAtIndex(int index) => GetPartySlot(GetPartySpan(index));

    /// <summary>
    /// Copies the raw at-rest bytes for the party slot at <paramref name="index"/> into <paramref name="dest"/> without decrypting or modifying them.
    /// </summary>
    public void GetPartySlotRaw(int index, Span<byte> dest)
    {
        if ((uint)index >= MaxPartyCount)
            throw new ArgumentOutOfRangeException(nameof(index));
        GetPartySlotSpan(index).CopyTo(dest);
    }

    /// <summary>
    /// Writes raw at-rest bytes directly into the party slot at <paramref name="index"/> without entity adaptation, conditioning, or re-encryption.
    /// </summary>
    /// <param name="data">Raw slot bytes (must be at least <see cref="SIZE_PARTYSLOT"/> bytes).</param>
    /// <param name="index">Zero-based party slot index (0-5).</param>
    /// <param name="updatePartyCount">When true, adjusts <see cref="PartyCount"/> to reflect slot presence.</param>
    public virtual void SetPartySlotRaw(ReadOnlySpan<byte> data, int index, bool updatePartyCount = true)
    {
        if ((uint)index >= MaxPartyCount)
            throw new ArgumentOutOfRangeException(nameof(index));

        var slice = data[..SIZE_PARTYSLOT];
        slice.CopyTo(GetPartySlotSpan(index));
        if (updatePartyCount)
        {
            bool present = IsPKMPresent(slice);
            int currentCount = PartyCount;
            if (present)
            {
                if (currentCount <= index)
                    PartyCount = index + 1;
            }
            else if (currentCount > index)
            {
                PartyCount = index;
            }
        }
        State.Edited = true;
    }

    /// <summary>
    /// Captures a lossless raw snapshot of all 6 party slots and the current <see cref="PartyCount"/>.
    /// </summary>
    internal byte[] CapturePartyRaw(out int partyCount)
    {
        partyCount = PartyCount;
        int slotSize = SIZE_PARTYSLOT;
        var buffer = new byte[MaxPartyCount * slotSize];
        for (int i = 0; i < MaxPartyCount; i++)
            GetPartySlotSpan(i).CopyTo(buffer.AsSpan(i * slotSize, slotSize));
        return buffer;
    }

    /// <summary>
    /// Restores a raw snapshot previously captured by <see cref="CapturePartyRaw"/> without running adaptation, conditioning, or bookkeeping.
    /// </summary>
    internal void RestorePartyRaw(ReadOnlySpan<byte> rawSlots, int partyCount)
    {
        int slotSize = SIZE_PARTYSLOT;
        ArgumentOutOfRangeException.ThrowIfLessThan(rawSlots.Length, MaxPartyCount * slotSize);
        for (int i = 0; i < MaxPartyCount; i++)
            rawSlots.Slice(i * slotSize, slotSize).CopyTo(GetPartySlotSpan(i));
        PartyCount = partyCount;
        State.Edited = true;
    }

    /// <summary>
    /// Swaps two occupied party slots verbatim at the raw byte level without decrypting, healing, or modifying their contents.
    /// </summary>
    /// <param name="slot1">First zero-based party slot index.</param>
    /// <param name="slot2">Second zero-based party slot index.</param>
    /// <returns>True if the swap succeeded (or was a no-op because both indices match); false if out of range or unoccupied.</returns>
    public virtual bool SwapPartySlots(int slot1, int slot2)
    {
        if (!HasParty)
            return false;
        int count = PartyCount;
        if ((uint)slot1 >= (uint)count || (uint)slot2 >= (uint)count)
            return false;
        if (slot1 == slot2)
            return true;

        int size = SIZE_PARTYSLOT;
        Span<byte> temp = stackalloc byte[size];
        var s1 = GetPartySlotSpan(slot1);
        var s2 = GetPartySlotSpan(slot2);
        s1.CopyTo(temp);
        s2.CopyTo(s1);
        temp.CopyTo(s2);
        State.Edited = true;
        return true;
    }

    /// <summary>
    /// Reorders an occupied party slot to <paramref name="destSlot"/> (clamped to the occupied party range) by shifting raw slot bytes verbatim.
    /// </summary>
    public virtual bool MovePartySlot(int sourceSlot, int destSlot)
    {
        if (!HasParty)
            return false;
        int count = PartyCount;
        if ((uint)sourceSlot >= (uint)count || (uint)destSlot >= MaxPartyCount)
            return false;

        int target = Math.Min(destSlot, count - 1);
        if (sourceSlot == target)
            return true;

        int size = SIZE_PARTYSLOT;
        Span<byte> moved = stackalloc byte[size];
        GetPartySlotSpan(sourceSlot).CopyTo(moved);

        if (sourceSlot < target)
        {
            for (int i = sourceSlot; i < target; i++)
                GetPartySlotSpan(i + 1).CopyTo(GetPartySlotSpan(i));
        }
        else
        {
            for (int i = sourceSlot; i > target; i--)
                GetPartySlotSpan(i - 1).CopyTo(GetPartySlotSpan(i));
        }

        moved.CopyTo(GetPartySlotSpan(target));
        State.Edited = true;
        return true;
    }

    /// <summary>
    /// Writes <paramref name="pk"/> to the party slot at <paramref name="index"/> according to <paramref name="settings"/>,
    /// returning bitflags describing any automatic modifications applied.
    /// </summary>
    public virtual EntityWriteChanges SetPartySlotAtIndex(PKM pk, int index, EntityImportSettings settings = default)
    {
        // update party count
        if ((uint)index > 5)
            throw new ArgumentOutOfRangeException(nameof(index));

        int currentCount = PartyCount;
        if (pk.Species != 0)
        {
            if (currentCount <= index)
                PartyCount = index + 1;
        }
        else if (currentCount > index)
        {
            PartyCount = index;
        }

        return SetPartySlot(pk, GetPartySpan(index), settings);
    }

    private enum SlotWriteKind : byte { Stored, Party, Box }

    private EntityWriteChanges WriteEntityToSlot(PKM pk, Span<byte> data, SlotWriteKind kind, bool isParty, EntityImportSettings settings)
    {
        if (pk.GetType() != PKMType)
            throw new ArgumentException($"PKM Format needs to be {PKMType} when setting to this Save File.");

        var flags = settings.Resolve();
        var changes = ApplyWriteFlags(pk, isParty, flags);
        bool refreshChecksum = (flags & EntityImportFlags.Checksum) != 0;
        bool wasInvalid = refreshChecksum && !pk.ChecksumValid;

        switch (kind)
        {
            case SlotWriteKind.Party: WriteSlotParty(pk, data, raw: !refreshChecksum); break;
            case SlotWriteKind.Box:   WriteSlotBox(pk, data, raw: !refreshChecksum); break;
            default:                  WriteSlotStored(pk, data, raw: !refreshChecksum); break;
        }

        if (wasInvalid)
            changes |= EntityWriteChanges.ChecksumRefreshed;
        State.Edited = true;
        return changes;
    }

    /// <summary>
    /// Writes <paramref name="pk"/> in party format to <paramref name="data"/> according to <paramref name="settings"/>.
    /// </summary>
    public EntityWriteChanges SetSlotFormatParty(PKM pk, Span<byte> data, EntityImportSettings settings = default)
        => WriteEntityToSlot(pk, data, SlotWriteKind.Party, isParty: true, settings);

    /// <summary>
    /// Writes <paramref name="pk"/> in stored format to <paramref name="data"/> according to <paramref name="settings"/>.
    /// </summary>
    public EntityWriteChanges SetSlotFormatStored(PKM pk, Span<byte> data, EntityImportSettings settings = default)
        => WriteEntityToSlot(pk, data, SlotWriteKind.Stored, isParty: false, settings);

    public EntityWriteChanges SetPartySlot(PKM pk, Span<byte> data, EntityImportSettings settings = default)
        => SetSlotFormatParty(pk, data, settings);

    public EntityWriteChanges SetBoxSlot(PKM pk, Span<byte> data, EntityImportSettings settings = default)
        => WriteEntityToSlot(pk, data, SlotWriteKind.Box, isParty: false, settings);

    public void DeletePartySlot(int slot)
    {
        int newEmpty = PartyCount - 1;
        if ((uint)slot > newEmpty) // beyond party range (or empty data already present)
            return;

        // Shift remaining party slots down verbatim so other party members are never modified or re-encrypted.
        for (int i = slot + 1; i <= newEmpty; i++)
            GetPartySlotSpan(i).CopyTo(GetPartySlotSpan(i - 1));

        SetPartySlotAtIndex(BlankPKM, newEmpty, EntityImportSettings.Verbatim);
        // PartyCount will automatically update via above call. Do not adjust.
    }

    #region Slot Storing
    /// <summary>
    /// Default import flags applied whenever a slot write uses <c>default</c> <see cref="EntityImportSettings"/>.
    /// </summary>
    public static EntityImportFlags DefaultImportFlags { get; set; } = EntityImportFlags.All;

    /// <summary>
    /// Snapshot of <see cref="DefaultImportFlags"/> expressed as explicit <see cref="EntityImportSettings"/>.
    /// </summary>
    public static EntityImportSettings SetUpdateSettings => EntityImportSettings.FromFlags(DefaultImportFlags);

    public abstract Type PKMType { get; }
    protected abstract PKM GetPKM(Memory<byte> data);
    protected abstract void DecryptPKM(Span<byte> data);
    public abstract PKM BlankPKM { get; }
    public abstract int SIZE_STORED { get; }
    public abstract int SIZE_PARTY { get; }
    public virtual int SIZE_BOXSLOT => SIZE_STORED;

    /// <summary>
    /// Full stride in bytes of a single party slot inside <see cref="PartyBuffer"/>, including any per-slot footer bytes.
    /// </summary>
    public virtual int SIZE_PARTYSLOT => SIZE_PARTY;

    public abstract int MaxEV { get; }
    public virtual int MaxIV => 31;
    public abstract ReadOnlySpan<ushort> HeldItems { get; }
    protected virtual Span<byte> BoxBuffer => Data;
    protected virtual Span<byte> PartyBuffer => Data;
    public virtual bool IsPKMPresent(ReadOnlySpan<byte> data) => EntityDetection.IsPresent(data);
    public virtual PKM GetDecryptedPKM(Memory<byte> data)
    {
        DecryptPKM(data.Span);
        return GetPKM(data);
    }

    public virtual PKM GetPartySlot(ReadOnlySpan<byte> data) => GetDecryptedPKM(data[..SIZE_PARTY].ToArray());
    public virtual PKM GetStoredSlot(ReadOnlySpan<byte> data) => GetDecryptedPKM(data[..SIZE_STORED].ToArray());
    protected virtual PKM GetBoxSlot(int offset) => GetStoredSlot(BoxBuffer[offset..]);

    /// <summary>
    /// Serializes <paramref name="pk"/> into a stored slot span. When <paramref name="raw"/> is true, writes verbatim without refreshing the checksum.
    /// </summary>
    protected virtual void WriteSlotStored(PKM pk, Span<byte> data, bool raw = false)
    {
        if (raw)
            pk.WriteEncryptedDataStoredRaw(data);
        else
            pk.WriteEncryptedDataStored(data);
    }

    /// <summary>
    /// Serializes <paramref name="pk"/> into a party slot span. When <paramref name="raw"/> is true, writes verbatim without refreshing the checksum.
    /// </summary>
    protected virtual void WriteSlotParty(PKM pk, Span<byte> data, bool raw = false)
    {
        if (raw)
            pk.WriteEncryptedDataPartyRaw(data);
        else
            pk.WriteEncryptedDataParty(data);
    }

    /// <summary>
    /// Serializes <paramref name="pk"/> into a box slot span. When <paramref name="raw"/> is true, writes verbatim without refreshing the checksum.
    /// </summary>
    protected virtual void WriteSlotBox(PKM pk, Span<byte> data, bool raw = false) => WriteSlotStored(pk, data, raw);

    /// <summary>
    /// Applies in-game storage slot conditioning rules for <paramref name="pk"/> entering a party or box slot
    /// (such as healing PP on box deposit in applicable games, reverting box-incompatible forms/moods, or calculating missing party stats).
    /// </summary>
    /// <remarks>
    /// Only invoked when <see cref="EntityImportFlags.Condition"/> is active. Verbatim writes and same-kind raw swaps bypass this hook.
    /// </remarks>
    protected virtual EntityWriteChanges ConditionForSlot(PKM pk, bool isParty)
    {
        if (!isParty || pk.PartyStatsPresent)
            return EntityWriteChanges.None;

        pk.ResetPartyStats();
        return EntityWriteChanges.PartyStatsReset;
    }

    /// <summary>
    /// Restores move PP to maximum for non-egg, non-empty entities, reporting <see cref="EntityWriteChanges.PPHealed"/> only if any move PP changed.
    /// </summary>
    protected static EntityWriteChanges HealPPForBox(PKM pk)
    {
        if (pk.Species == 0 || pk.IsEgg)
            return EntityWriteChanges.None;

        int pp1 = pk.Move1_PP;
        int pp2 = pk.Move2_PP;
        int pp3 = pk.Move3_PP;
        int pp4 = pk.Move4_PP;
        pk.HealPP();
        if (pk.Move1_PP != pp1 || pk.Move2_PP != pp2 || pk.Move3_PP != pp3 || pk.Move4_PP != pp4)
            return EntityWriteChanges.PPHealed;
        return EntityWriteChanges.None;
    }

    protected void UpdatePKM(PKM pk, bool isParty, EntityImportSettings settings = default)
        => ApplyWriteFlags(pk, isParty, settings.Resolve());

    private EntityWriteChanges ApplyWriteFlags(PKM pk, bool isParty, EntityImportFlags flags)
    {
        if (pk.Species == 0 || flags == EntityImportFlags.None)
            return EntityWriteChanges.None;

        var changes = EntityWriteChanges.None;
        if ((flags & EntityImportFlags.Adapt) != 0)
        {
            SetPKM(pk, isParty);
            changes |= EntityWriteChanges.AdaptedToSave;
        }
        if ((flags & EntityImportFlags.Condition) != 0)
            changes |= ConditionForSlot(pk, isParty);
        if ((flags & EntityImportFlags.Dex) != 0)
        {
            SetDex(pk);
            changes |= EntityWriteChanges.PokeDexUpdated;
        }
        if ((flags & EntityImportFlags.Records) != 0)
        {
            SetRecord(pk);
            changes |= EntityWriteChanges.RecordsUpdated;
        }
        return changes;
    }

    /// <summary>
    /// Conditions a <see cref="pk"/> for this save file as if it was traded to it.
    /// </summary>
    /// <param name="pk">Entity to adapt</param>
    /// <param name="isParty">Entity exists in party format</param>
    /// <param name="option">Setting on whether to adapt</param>
    public void AdaptToSaveFile(PKM pk, bool isParty = true, EntityImportOption option = EntityImportOption.UseDefault)
    {
        bool adapt = option switch
        {
            EntityImportOption.Enable => true,
            EntityImportOption.Disable => false,
            _ => (DefaultImportFlags & EntityImportFlags.Adapt) != 0,
        };
        if (adapt)
            SetPKM(pk, isParty);
    }

    protected virtual void SetPKM(PKM pk, bool isParty = false) { }
    protected virtual void SetDex(PKM pk) { }
    protected virtual void SetRecord(PKM pk) { }
    #endregion

    #region Pokédex
    public virtual bool HasPokeDex => false;
    public virtual bool GetSeen(ushort species) => false;
    public virtual void SetSeen(ushort species, bool seen) { }
    public virtual bool GetCaught(ushort species) => false;
    public virtual void SetCaught(ushort species, bool caught) { }
    public int SeenCount
    {
        get
        {
            int ctr = 0;
            for (ushort i = 1; i <= MaxSpeciesID; i++)
            {
                if (GetSeen(i))
                    ctr++;
            }
            return ctr;
        }
    }

    /// <summary> Count of unique Species Caught (Owned) </summary>
    public int CaughtCount
    {
        get
        {
            int ctr = 0;
            for (ushort i = 1; i <= MaxSpeciesID; i++)
            {
                if (GetCaught(i))
                    ctr++;
            }
            return ctr;
        }
    }
    public decimal PercentSeen => (decimal) SeenCount / MaxSpeciesID;
    public decimal PercentCaught => (decimal)CaughtCount / MaxSpeciesID;
    #endregion

    public virtual bool HasBox => Box > -1;
    public virtual int BoxSlotCount => 30;
    public virtual int BoxesUnlocked { get => -1; set { } }
    public virtual byte[] BoxFlags { get => []; set { } }
    public virtual int CurrentBox { get; set; }

    #region BoxData
    protected int Box { get; set; } = int.MinValue;

    public IList<PKM> BoxData
    {
        get
        {
            PKM[] data = new PKM[BoxCount * BoxSlotCount];
            for (int box = 0; box < BoxCount; box++)
                GetBoxData(data, box, box * BoxSlotCount);
            return data;
        }
        set
        {
            ArgumentOutOfRangeException.ThrowIfNotEqual(value.Count, BoxCount * BoxSlotCount);

            for (int b = 0; b < BoxCount; b++)
                SetBoxData(value, b, b * BoxSlotCount);
        }
    }

    public int SetBoxData(IList<PKM> value, int box, int index = 0, EntityImportSettings settings = default)
    {
        int skipped = 0;
        for (int slot = 0; slot < BoxSlotCount; slot++)
        {
            var flags = GetBoxSlotFlags(box, slot);
            if (!flags.IsOverwriteProtected())
                SetBoxSlotAtIndex(value[index + slot], box, slot, settings);
            else
                ++skipped;
        }

        return skipped;
    }

    public PKM[] GetBoxData(int box)
    {
        var data = new PKM[BoxSlotCount];
        GetBoxData(data, box, 0);
        return data;
    }

    /// <summary>
    /// Populates the specified list with data from a specific box starting at the given index.
    /// </summary>
    /// <param name="data">The list to populate with box data. The list must have sufficient capacity to hold the data.</param>
    /// <param name="box">The zero-based index of the box to retrieve data from.</param>
    /// <param name="index">The starting index in the <paramref name="data"/> list where the box data will be placed.</param>
    public void GetBoxData(IList<PKM> data, int box, int index)
    {
        for (int slot = 0; slot < BoxSlotCount; slot++)
        {
            int i = slot + index;
            data[i] = GetBoxSlotAtIndex(box, slot);
        }
    }
    #endregion

    #region Storage Health & Metadata
    protected int[] TeamSlots = [];

    /// <summary>
    /// Slot indexes that are protected from overwriting.
    /// </summary>
    protected virtual IList<int>[] SlotPointers => [ TeamSlots ];
    public virtual StorageSlotSource GetBoxSlotFlags(int index) => StorageSlotSource.None;
    public StorageSlotSource GetBoxSlotFlags(int box, int slot) => GetBoxSlotFlags((box * BoxSlotCount) + slot);
    public bool IsBoxSlotLocked(int box, int slot) => GetBoxSlotFlags(box, slot).HasFlag(StorageSlotSource.Locked);
    public bool IsBoxSlotLocked(int index) => GetBoxSlotFlags(index).HasFlag(StorageSlotSource.Locked);
    public bool IsBoxSlotOverwriteProtected(int box, int slot) => GetBoxSlotFlags(box, slot).IsOverwriteProtected();
    public bool IsBoxSlotOverwriteProtected(int index) => GetBoxSlotFlags(index).IsOverwriteProtected();

    private const int StorageFullValue = -1;
    public bool IsStorageFull => NextOpenBoxSlot() == StorageFullValue;

    public int NextOpenBoxSlot(int lastKnownOccupied = -1)
    {
        var storage = BoxBuffer;
        int count = SlotCount;
        for (int i = lastKnownOccupied + 1; i < count; i++)
        {
            int offset = GetBoxSlotOffset(i);
            // overwrite protect is only true if there is already data in slot
            if (IsPKMPresent(storage[offset..]))
                continue;
            return i;
        }
        return StorageFullValue;
    }

    protected virtual bool IsSlotSwapProtected(int box, int slot) => false;

    private bool IsRegionOverwriteProtected(int min, int max)
    {
        var ptrs = SlotPointers;
        if (ptrs.Length == 0)
            return false;

        foreach (var arrays in ptrs)
        {
            foreach (int slotIndex in arrays)
            {
                if (!GetBoxSlotFlags(slotIndex).IsOverwriteProtected())
                    continue;
                if (min <= slotIndex && slotIndex < max)
                    return true;
            }
        }

        return false;
    }

    public bool IsAnySlotLockedInBox(int BoxStart, int BoxEnd)
    {
        var ptrs = SlotPointers;
        if (ptrs.Length == 0)
            return false;

        var min = BoxStart * BoxSlotCount;
        var max = (BoxEnd + 1) * BoxSlotCount;

        foreach (var arrays in ptrs)
        {
            foreach (int slotIndex in arrays)
            {
                if (!GetBoxSlotFlags(slotIndex).HasFlag(StorageSlotSource.Locked))
                    continue;
                if (min <= slotIndex && slotIndex < max)
                    return true;
            }
        }
        return false;
    }
    #endregion

    #region Storage Offsets and Indexing
    public abstract int GetBoxOffset(int box);
    public virtual int GetBoxSlotOffset(int box, int slot) => GetBoxOffset(box) + (slot * SIZE_BOXSLOT);

    /// <summary>
    /// Gets the exact raw byte slice for the box slot at (<paramref name="box"/>, <paramref name="slot"/>), including any slot-adjacent footer bytes.
    /// </summary>
    protected Span<byte> GetBoxSlotSpan(int box, int slot) => BoxBuffer.Slice(GetBoxSlotOffset(box, slot), SIZE_BOXSLOT);

    /// <summary>
    /// Gets the exact raw byte slice for the flat box slot <paramref name="index"/>, including any slot-adjacent footer bytes.
    /// </summary>
    protected Span<byte> GetBoxSlotSpan(int index) => BoxBuffer.Slice(GetBoxSlotOffset(index), SIZE_BOXSLOT);

    public PKM GetBoxSlotAtIndex(int box, int slot) => GetBoxSlot(GetBoxSlotOffset(box, slot));

    public void GetBoxSlotFromIndex(int index, out int box, out int slot)
    {
        box = index / BoxSlotCount;
        if ((uint)box >= BoxCount)
            throw new ArgumentOutOfRangeException(nameof(index));
        slot = index % BoxSlotCount;
    }

    public PKM GetBoxSlotAtIndex(int index)
    {
        GetBoxSlotFromIndex(index, out int box, out int slot);
        return GetBoxSlotAtIndex(box, slot);
    }

    public int GetBoxSlotOffset(int index)
    {
        GetBoxSlotFromIndex(index, out int box, out int slot);
        return GetBoxSlotOffset(box, slot);
    }

    /// <summary>
    /// Copies the raw at-rest bytes for the box slot at (<paramref name="box"/>, <paramref name="slot"/>) into <paramref name="dest"/> without decrypting or modifying them.
    /// </summary>
    public void GetBoxSlotRaw(int box, int slot, Span<byte> dest)
        => GetBoxSlotSpan(box, slot).CopyTo(dest);

    /// <summary>
    /// Copies the raw at-rest bytes for the flat box slot <paramref name="index"/> into <paramref name="dest"/> without decrypting or modifying them.
    /// </summary>
    public void GetBoxSlotRaw(int index, Span<byte> dest)
        => GetBoxSlotSpan(index).CopyTo(dest);

    /// <summary>
    /// Writes raw at-rest bytes directly into the box slot at (<paramref name="box"/>, <paramref name="slot"/>) without entity adaptation, conditioning, or re-encryption.
    /// </summary>
    public void SetBoxSlotRaw(ReadOnlySpan<byte> data, int box, int slot)
    {
        data[..SIZE_BOXSLOT].CopyTo(GetBoxSlotSpan(box, slot));
        State.Edited = true;
    }

    /// <summary>
    /// Writes raw at-rest bytes directly into the flat box slot <paramref name="index"/> without entity adaptation, conditioning, or re-encryption.
    /// </summary>
    public void SetBoxSlotRaw(ReadOnlySpan<byte> data, int index)
    {
        data[..SIZE_BOXSLOT].CopyTo(GetBoxSlotSpan(index));
        State.Edited = true;
    }

    /// <summary>
    /// Writes <paramref name="pk"/> to the box slot at (<paramref name="box"/>, <paramref name="slot"/>) according to <paramref name="settings"/>,
    /// returning bitflags describing any automatic modifications applied.
    /// </summary>
    public EntityWriteChanges SetBoxSlotAtIndex(PKM pk, int box, int slot, EntityImportSettings settings = default)
    {
        // In unified storage saves (e.g. LGPE), party members live inside BoxBuffer and are flagged with StorageSlotSource.Party1..6.
        bool isParty = GetBoxSlotFlags(box, slot).IsParty() >= 0;
        return WriteEntityToSlot(pk, BoxBuffer[GetBoxSlotOffset(box, slot)..], SlotWriteKind.Box, isParty, settings);
    }

    /// <summary>
    /// Writes <paramref name="pk"/> to the flat box slot <paramref name="index"/> according to <paramref name="settings"/>,
    /// returning bitflags describing any automatic modifications applied.
    /// </summary>
    public EntityWriteChanges SetBoxSlotAtIndex(PKM pk, int index, EntityImportSettings settings = default)
    {
        GetBoxSlotFromIndex(index, out int box, out int slot);
        return SetBoxSlotAtIndex(pk, box, slot, settings);
    }
    #endregion

    #region Storage Manipulations

    /// <summary>
    /// Swaps two box slots verbatim at the raw byte level without decrypting, healing, or modifying their contents,
    /// while updating any <see cref="SlotPointers"/> (such as Battle Teams or LGPE party pointers) that reference either slot.
    /// </summary>
    /// <returns>True if the swap succeeded (or was a no-op because both coordinates match); false if out of range or swap-protected/locked.</returns>
    public virtual bool SwapBoxSlots(int box1, int slot1, int box2, int slot2)
    {
        if (!HasBox)
            return false;
        if ((uint)box1 >= BoxCount || (uint)box2 >= BoxCount)
            return false;
        if ((uint)slot1 >= BoxSlotCount || (uint)slot2 >= BoxSlotCount)
            return false;

        int index1 = (box1 * BoxSlotCount) + slot1;
        int index2 = (box2 * BoxSlotCount) + slot2;
        if (index1 == index2)
            return true;

        if (IsBoxSlotLocked(box1, slot1) || IsBoxSlotLocked(box2, slot2))
            return false;
        if (IsSlotSwapProtected(box1, slot1) || IsSlotSwapProtected(box2, slot2))
            return false;

        int size = SIZE_BOXSLOT;
        Span<byte> temp = stackalloc byte[size];
        var s1 = GetBoxSlotSpan(box1, slot1);
        var s2 = GetBoxSlotSpan(box2, slot2);
        s1.CopyTo(temp);
        s2.CopyTo(s1);
        temp.CopyTo(s2);

        SlotPointerUtil.UpdateSwapSlot(index1, index2, SlotPointers);
        State.Edited = true;
        return true;
    }

    /// <summary>
    /// Swaps two box slots by flat storage index verbatim at the raw byte level.
    /// </summary>
    public bool SwapBoxSlots(int index1, int index2)
    {
        if ((uint)index1 >= SlotCount || (uint)index2 >= SlotCount)
            return false;
        GetBoxSlotFromIndex(index1, out int b1, out int s1);
        GetBoxSlotFromIndex(index2, out int b2, out int s2);
        return SwapBoxSlots(b1, s1, b2, s2);
    }

    public bool MoveBox(int box, int insertBeforeBox)
    {
        if (box == insertBeforeBox) // no movement required
            return true;
        if ((uint)box >= BoxCount || (uint)insertBeforeBox >= BoxCount) // invalid box positions
            return false;

        MoveBox(box, insertBeforeBox, BoxBuffer);
        return true;
    }

    private void MoveBox(int box, int insertBeforeBox, Span<byte> storage)
    {
        int pos1 = BoxSlotCount * box;
        int pos2 = BoxSlotCount * insertBeforeBox;
        int min = Math.Min(pos1, pos2);
        int max = Math.Max(pos1, pos2);

        int len = BoxSlotCount * SIZE_BOXSLOT;
        byte[] boxdata = storage.Slice(GetBoxOffset(0), len * BoxCount).ToArray(); // get all boxes

        if (this is IBoxDetailWallpaper w)
            w.MoveWallpaper(box, insertBeforeBox);
        if (this is IBoxDetailName n)
            n.MoveBoxName(box, insertBeforeBox);

        min /= BoxSlotCount;
        max /= BoxSlotCount;

        // move all boxes within range to final spot
        for (int i = min, ctr = min; i < max; i++)
        {
            int b = insertBeforeBox; // if box is the moved box, move to insertion point, else move to unused box.
            if (i != box)
            {
                if (insertBeforeBox == ctr)
                    ++ctr;
                b = ctr++;
            }

            boxdata.AsSpan(len * i, len).CopyTo(storage[GetBoxOffset(b)..]);
        }

        SlotPointerUtil.UpdateMove(box, insertBeforeBox, BoxSlotCount, SlotPointers);
    }

    public bool SwapBox(int box1, int box2)
    {
        if (box1 == box2) // no movement required
            return true;
        if ((uint)box1 >= BoxCount || (uint)box2 >= BoxCount) // invalid box positions
            return false;

        if (!IsBoxAbleToMove(box1) || !IsBoxAbleToMove(box2))
            return false;

        SwapBox(box1, box2, BoxBuffer);
        return true;
    }

    private void SwapBox(int box1, int box2, Span<byte> boxData)
    {
        int b1o = GetBoxOffset(box1);
        int b2o = GetBoxOffset(box2);
        int len = BoxSlotCount * SIZE_BOXSLOT;
        Span<byte> b1 = stackalloc byte[len];
        boxData.Slice(b1o, len).CopyTo(b1);
        boxData.Slice(b2o, len).CopyTo(boxData[b1o..]);
        b1.CopyTo(boxData[b2o..]);

        // Name
        if (this is IBoxDetailName n)
            n.SwapBoxName(box1, box2);

        // Wallpaper
        if (this is IBoxDetailWallpaper w)
            w.SwapWallpaper(box1, box2);

        // Pointers
        SlotPointerUtil.UpdateSwap(box1, box2, BoxSlotCount, SlotPointers);
    }

    private bool IsBoxAbleToMove(int box)
    {
        int min = BoxSlotCount * box;
        int max = min + BoxSlotCount;
        return !IsRegionOverwriteProtected(min, max);
    }

    /// <summary>
    /// Sorts all <see cref="PKM"/> present within the range specified by <see cref="BoxStart"/> and <see cref="BoxEnd"/> with the provied <see cref="sortMethod"/>.
    /// </summary>
    /// <param name="BoxStart">Starting box; if not provided, will iterate from the first box.</param>
    /// <param name="BoxEnd">Ending box; if not provided, will iterate to the end.</param>
    /// <param name="sortMethod">Sorting logic required to order a <see cref="PKM"/> with respect to its peers; if not provided, will use a default sorting method.</param>
    /// <param name="reverse">Reverse the sorting order</param>
    /// <returns>Count of repositioned <see cref="PKM"/> slots.</returns>
    public int SortBoxes(int BoxStart = 0, int BoxEnd = -1, Func<IEnumerable<PKM>, int, IEnumerable<PKM>>? sortMethod = null, bool reverse = false)
    {
        var BD = BoxData;
        int start = BoxSlotCount * BoxStart;
        var Section = BD.Skip(start);
        if (BoxEnd >= BoxStart)
            Section = Section.Take(BoxSlotCount * (BoxEnd - BoxStart + 1));

        Func<int, bool> skip = IsBoxSlotOverwriteProtected;
        Section = Section.Where((_, i) => !skip(start + i));
        var method = sortMethod ?? ((z, _) => z.OrderBySpecies());
        var Sorted = method(Section, start);
        if (reverse)
            Sorted = Sorted.ReverseSort();

        var result = Sorted.ToArray();
        var boxclone = new PKM[BD.Count];
        BD.CopyTo(boxclone, 0);
        int count = result.CopyTo(boxclone, skip, start);

        SlotPointerUtil.UpdateRepointFrom(boxclone, BD, 0, SlotPointers);

        // Permute raw box slot bytes verbatim so sorting never alters checksums, PP, depositor IDs, or slot footers.
        int slotSize = SIZE_BOXSLOT;
        var rawSnapshot = new byte[BD.Count * slotSize];
        var originalIndex = new Dictionary<PKM, int>(BD.Count, ReferenceEqualityComparer.Instance);
        for (int i = 0; i < BD.Count; i++)
        {
            GetBoxSlotRaw(i, rawSnapshot.AsSpan(i * slotSize, slotSize));
            originalIndex[BD[i]] = i;
        }

        for (int i = 0; i < boxclone.Length; i++)
        {
            var pk = boxclone[i];
            if (originalIndex.TryGetValue(pk, out int srcIndex))
            {
                if (srcIndex != i)
                    SetBoxSlotRaw(rawSnapshot.AsSpan(srcIndex * slotSize, slotSize), i);
            }
            else
            {
                SetBoxSlotAtIndex(pk, i, EntityImportSettings.Verbatim);
            }
        }
        return count;
    }

    /// <summary>
    /// Compresses the <see cref="BoxData"/> by pulling out the empty storage slots and putting them at the end, retaining all existing data.
    /// </summary>
    /// <param name="storedCount">Count of actual <see cref="PKM"/> stored.</param>
    /// <param name="slotPointers">Important slot pointers that need to be re-pointed if a slot moves.</param>
    /// <returns>True if <see cref="BoxData"/> was updated, false if no update done.</returns>
    public bool CompressStorage(out int storedCount, Span<int> slotPointers) => this.CompressStorage(BoxBuffer, out storedCount, slotPointers);

    /// <summary>
    /// Removes all <see cref="PKM"/> present within the range specified by <see cref="BoxStart"/> and <see cref="BoxEnd"/> if the provided <see cref="deleteCriteria"/> is satisfied.
    /// </summary>
    /// <param name="BoxStart">Starting box; if not provided, will iterate from the first box.</param>
    /// <param name="BoxEnd">Ending box; if not provided, will iterate to the end.</param>
    /// <param name="deleteCriteria">Criteria required to be satisfied for a <see cref="PKM"/> to be deleted; if not provided, will clear if possible.</param>
    /// <returns>Count of deleted <see cref="PKM"/> slots.</returns>
    public int ClearBoxes(int BoxStart = 0, int BoxEnd = -1, Func<PKM, bool>? deleteCriteria = null)
    {
        var storage = BoxBuffer;

        if ((uint)BoxEnd >= BoxCount)
            BoxEnd = BoxCount - 1;

        // Get the at-rest data for a blank slot in the box. Only need to do this once rather than every slot.
        var fake = BlankPKM;
        Span<byte> blank = stackalloc byte[SIZE_BOXSLOT];
        WriteSlotBox(fake, blank);

        int deleted = 0;
        for (int i = BoxStart; i <= BoxEnd; i++)
        {
            for (int p = 0; p < BoxSlotCount; p++)
            {
                if (IsBoxSlotOverwriteProtected(i, p))
                    continue;
                var ofs = GetBoxSlotOffset(i, p);
                if (!IsPKMPresent(storage[ofs..]))
                    continue;
                if (deleteCriteria is not null)
                {
                    var pk = GetBoxSlotAtIndex(i, p);
                    if (!deleteCriteria(pk))
                        continue;
                }

                SetData(storage[ofs..], blank);
                ++deleted;
            }
        }
        return deleted;
    }

    /// <summary>
    /// Modifies all <see cref="PKM"/> present within the range specified by <see cref="BoxStart"/> and <see cref="BoxEnd"/> with the modification routine provided by <see cref="action"/>.
    /// </summary>
    /// <param name="action">Modification to perform on a <see cref="PKM"/></param>
    /// <param name="BoxStart">Starting box; if not provided, will iterate from the first box.</param>
    /// <param name="BoxEnd">Ending box (inclusive); if not provided, will iterate to the end.</param>
    /// <returns>Count of modified <see cref="PKM"/> slots.</returns>
    public int ModifyBoxes(Action<PKM> action, int BoxStart = 0, int BoxEnd = -1)
    {
        if ((uint)BoxEnd >= BoxCount)
            BoxEnd = BoxCount - 1;

        var storage = BoxBuffer;
        int modified = 0;
        var settings = EntityImportSettings.FromFlags(EntityImportFlags.Checksum);
        for (int b = BoxStart; b <= BoxEnd; b++)
        {
            for (int s = 0; s < BoxSlotCount; s++)
            {
                if (IsBoxSlotOverwriteProtected(b, s))
                    continue;
                var ofs = GetBoxSlotOffset(b, s);
                var dest = storage[ofs..];
                if (!IsPKMPresent(dest))
                    continue;
                var pk = GetBoxSlotAtIndex(b, s);
                action(pk);
                ++modified;
                SetBoxSlot(pk, dest, settings);
            }
        }
        return modified;
    }
    #endregion

    #region Box Binaries
    public byte[] GetPCBinary()
    {
        var size = SIZE_BOXSLOT;
        var result = new byte[size * SlotCount];
        for (int i = 0; i < SlotCount; i++)
        {
            var data = GetBoxSlotAtIndex(i);
            var dest = result.AsSpan(i * size, size);
            WriteSlotBox(data, dest);
        }
        return result;
    }

    public byte[] GetBoxBinary(int box)
    {
        var size = SIZE_BOXSLOT;
        var result = new byte[size * BoxSlotCount];
        for (int i = 0; i < BoxSlotCount; i++)
        {
            var data = GetBoxSlotAtIndex(box, i);
            var dest = result.AsSpan(i * size, size);
            WriteSlotBox(data, dest);
        }
        return result;
    }

    public bool SetPCBinary(ReadOnlySpan<byte> data, EntityImportSettings settings = default)
    {
        int expectCount = SlotCount;

        // every slot
        const int start = 0;
        if (IsRegionOverwriteProtected(start, expectCount))
            return false;

        return SetConcatenatedBinary(data, expectCount, start, settings);
    }

    public bool SetBoxBinary(ReadOnlySpan<byte> data, int box, EntityImportSettings settings = default)
    {
        int expectCount = BoxSlotCount;

        int start = box * expectCount;
        int end = start + expectCount;
        if (IsRegionOverwriteProtected(start, end))
            return false;

        return SetConcatenatedBinary(data, expectCount, start, settings);
    }

    private bool SetConcatenatedBinary(ReadOnlySpan<byte> data, int expectCount, int start = 0, EntityImportSettings settings = default)
    {
        var entryLength = SIZE_BOXSLOT;
        var expectLength = expectCount * entryLength;
        if (data.Length != expectLength)
            return false;

        var partyLength = SIZE_PARTY;
        for (int i = 0, ctr = start; i < data.Length; i += entryLength)
        {
            // Region overwrite protection should have already been checked, but double check here to avoid overwriting sensitive slots.
            // If any future update removed the upstream checks/called separately...
            // Any blocked slot will have the corresponding import slot data skipped.
            if (IsBoxSlotOverwriteProtected(ctr))
                continue;

            var src = data.Slice(i, entryLength);
            if (settings.Resolve() == EntityImportFlags.None)
            {
                SetBoxSlotRaw(src, ctr++);
                continue;
            }

            // Rather than directly overwrite bytes, read and set.
            // This ensures Pokédex and other related data is properly updated, and also ensures checksums are properly set.
            var arr = src.ToArray().AsMemory();

            // Prepare each slot to be interpreted as a PKM object; decrypt if needed.
            if (arr.Length > partyLength)
                arr = arr[..partyLength];
            DecryptPKM(arr.Span);

            var pk = GetPKM(arr);
            SetBoxSlotAtIndex(pk, ctr++, settings);
        }
        return true;
    }
    #endregion
}
