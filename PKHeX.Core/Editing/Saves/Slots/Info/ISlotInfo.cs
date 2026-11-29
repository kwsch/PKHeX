namespace PKHeX.Core;

/// <summary>
/// Data representing info for an individual slot.
/// </summary>
public interface ISlotInfo
{
    /// <summary>
    /// Indicates the type of format the slot originates. Useful for legality purposes.
    /// </summary>
    StorageSlotType Type { get; }

    /// <summary>
    /// Differentiating slot number from other infos of the same type.
    /// </summary>
    int Slot { get; }

    /// <summary>
    /// Indicates if this slot can write to the requested <see cref="sav"/>.
    /// </summary>
    /// <param name="sav">Save file to try writing to.</param>
    /// <returns>True if the slot can be written to</returns>
    bool CanWriteTo(SaveFile sav);

    /// <summary>
    /// Checks if the <see cref="pk"/> can be written to the <see cref="sav"/> for this slot.
    /// </summary>
    /// <param name="sav">Save file to try writing to.</param>
    /// <param name="pk">Entity data to try writing.</param>
    /// <returns>True if the slot can be written to</returns>
    WriteBlockedMessage CanWriteTo(SaveFile sav, PKM pk);

    /// <summary>
    /// Tries writing the <see cref="pk"/> to the <see cref="sav"/>.
    /// </summary>
    /// <param name="sav">Save file to try writing to.</param>
    /// <param name="pk">Entity data to try writing.</param>
    /// <param name="settings">Setting to use when importing the <see cref="pk"/> data</param>
    /// <returns>Returns false if it did not succeed.</returns>
    bool WriteTo(SaveFile sav, PKM pk, EntityImportSettings settings = default);

    /// <summary>
    /// Tries writing the <see cref="pk"/> to the <see cref="sav"/>, reporting any automatic modifications in <paramref name="changes"/>.
    /// </summary>
    /// <param name="sav">Save file to try writing to.</param>
    /// <param name="pk">Entity data to try writing.</param>
    /// <param name="settings">Setting to use when importing the <see cref="pk"/> data.</param>
    /// <param name="changes">Bitflags describing which automatic modifications were applied.</param>
    /// <returns>Returns false if it did not succeed.</returns>
    bool WriteTo(SaveFile sav, PKM pk, EntityImportSettings settings, out EntityWriteChanges changes)
    {
        changes = EntityWriteChanges.None;
        return WriteTo(sav, pk, settings);
    }

    /// <summary>
    /// Indicates whether <paramref name="other"/> shares the same raw binary storage format as this slot,
    /// allowing lossless byte-level swap/copy without deserializing or conditioning entity contents.
    /// </summary>
    bool IsSameRawKind(ISlotInfo other) => false;

    /// <summary>
    /// Attempts a lossless raw-byte swap between this slot and <paramref name="other"/>.
    /// Only valid when <see cref="IsSameRawKind"/> returns true.
    /// </summary>
    bool TrySwapRaw(SaveFile sav, ISlotInfo other) => false;

    /// <summary>
    /// Attempts a lossless raw-byte copy from this slot into <paramref name="dest"/> without modifying this slot.
    /// Only valid when <see cref="IsSameRawKind"/> returns true.
    /// </summary>
    bool TryCopyRawTo(SaveFile sav, ISlotInfo dest) => false;

    /// <summary>
    /// Attempts a lossless raw-byte move from this slot onto <paramref name="dest"/> (overwriting <paramref name="dest"/> and clearing this slot).
    /// Only valid when <see cref="IsSameRawKind"/> returns true.
    /// </summary>
    bool TryMoveOverwriteRaw(SaveFile sav, ISlotInfo dest) => false;

    /// <summary>
    /// Returns an updated slot descriptor if storage pointers or metadata affecting this slot changed (e.g. LGPE party flags after a swap).
    /// </summary>
    ISlotInfo Refresh(SaveFile sav) => this;

    /// <summary>
    /// Captures a lossless undo/redo reversion snapshot for this slot.
    /// </summary>
    SlotChangelog.ISlotReversion CreateReversion(SaveFile sav) => new SlotChangelog.SlotSlotReversion(this, sav);

    /// <summary>
    /// Optionally creates a specialized atomic swap reversion (e.g. self-inverse box swap preserving slot pointers).
    /// Returns null to fall back to a composite reversion of both slots.
    /// </summary>
    SlotChangelog.ISlotReversion? CreateSwapReversion(SaveFile sav, ISlotInfo other) => null;

    /// <summary>
    /// Reads a <see cref="PKM"/> from the <see cref="sav"/>.
    /// </summary>
    /// <param name="sav">Save file to read from.</param>
    PKM Read(SaveFile sav);

    /// <summary>
    /// Indicates if the slot is empty.
    /// </summary>
    bool IsEmpty(SaveFile sav) => Read(sav).Species == 0;
}
