namespace PKHeX.Core;

public sealed class SlotWriteSettings
{
    [LocalizedDescription("Master override: write all slot data verbatim with zero automatic modifications (disables adaptation, slot conditioning, checksum recalculation, Pokédex, and record updates).")]
    public bool WriteVerbatim { get; set; }

    [LocalizedDescription("Automatically modify the Save File's Pokédex when injecting a PKM.")]
    public bool SetUpdateDex { get; set; } = true;

    [LocalizedDescription("Automatically adapt entity ownership/transfer metadata to the Save File (Handling Trainer, GameCube region glyphs).")]
    public bool SetUpdatePKM { get; set; } = true;

    [LocalizedDescription("Automatically apply in-game storage slot conditioning when writing a PKM (heal PP on box deposit in applicable games, revert box-incompatible forms/moods, calculate missing party stats, adjust Gen 1 box level / Gen 3 mail ID).")]
    public bool SetConditionSlot { get; set; } = true;

    [LocalizedDescription("Automatically recalculate the entity checksum when writing a PKM to a slot. Disable to preserve existing checksum bytes verbatim.")]
    public bool SetRefreshChecksum { get; set; } = true;

    [LocalizedDescription("Automatically increment the Save File's counters for obtained Pokémon (eggs/captures) when injecting a PKM.")]
    public bool SetUpdateRecords { get; set; } = true;

    [LocalizedDescription("When enabled and closing/loading a save file, the program will alert if the current save file has been modified without saving.")]
    public bool ModifyUnset { get; set; } = true;

    /// <summary>
    /// Converts these user settings into concrete <see cref="EntityImportFlags"/>.
    /// </summary>
    public EntityImportFlags GetImportFlags()
    {
        if (WriteVerbatim)
            return EntityImportFlags.None;

        var flags = EntityImportFlags.None;
        if (SetUpdatePKM)
            flags |= EntityImportFlags.Adapt;
        if (SetConditionSlot)
            flags |= EntityImportFlags.Condition;
        if (SetRefreshChecksum)
            flags |= EntityImportFlags.Checksum;
        if (SetUpdateDex)
            flags |= EntityImportFlags.Dex;
        if (SetUpdateRecords)
            flags |= EntityImportFlags.Records;
        return flags;
    }

    /// <summary>
    /// Converts these user settings into an explicit <see cref="EntityImportSettings"/> configuration.
    /// </summary>
    public EntityImportSettings GetImportSettings() => EntityImportSettings.FromFlags(GetImportFlags());
}
