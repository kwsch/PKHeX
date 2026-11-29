using System;
using System.Collections.Generic;

namespace PKHeX.Core;

/// <summary>
/// Bitflags controlling automatic modifications applied when writing or adapting a <see cref="PKM"/> to a <see cref="SaveFile"/>.
/// </summary>
[Flags]
public enum EntityImportFlags : byte
{
    /// <summary>
    /// No automatic modifications (verbatim write).
    /// </summary>
    None = 0,

    /// <summary>
    /// Adapt entity ownership/transfer metadata to the save file (e.g., Handling Trainer, GameCube region glyphs).
    /// </summary>
    Adapt = 1 << 0,

    /// <summary>
    /// Apply in-game storage slot conditioning (e.g., heal PP on box deposit in applicable games, revert box-incompatible
    /// forms/moods, calculate missing party stats, adjust Gen 1 box level / Gen 3 mail ID).
    /// </summary>
    Condition = 1 << 1,

    /// <summary>
    /// Recalculate the entity checksum during serialization. Omit for verbatim raw writes.
    /// </summary>
    Checksum = 1 << 2,

    /// <summary>
    /// Register the entity in the save file's Pokédex.
    /// </summary>
    Dex = 1 << 3,

    /// <summary>
    /// Increment save file acquisition or trade record counters for the entity.
    /// </summary>
    Records = 1 << 4,

    /// <summary>
    /// In-save storage transition rules (slot conditioning + checksum refresh, without changing Handler, Pokédex, or Records).
    /// </summary>
    SlotTransition = Condition | Checksum,

    /// <summary>
    /// All automatic adaptation, conditioning, checksum refresh, Pokédex, and record updates enabled.
    /// </summary>
    All = Adapt | Condition | Checksum | Dex | Records,
}

/// <summary>
/// Per-operation override mask over <see cref="SaveFile.DefaultImportFlags"/> when adapting or writing a <see cref="PKM"/> to a save slot.
/// The <c>default</c> value defers every flag to <see cref="SaveFile.DefaultImportFlags"/>.
/// </summary>
public readonly record struct EntityImportSettings
{
    private readonly EntityImportFlags _enable;
    private readonly EntityImportFlags _disable;

    private EntityImportSettings(EntityImportFlags enable, EntityImportFlags disable)
    {
        _enable = enable;
        _disable = disable;
    }

    /// <summary>
    /// Creates settings explicitly forcing every flag to match <paramref name="flags"/> (disabling any flag not set).
    /// </summary>
    public static EntityImportSettings FromFlags(EntityImportFlags flags)
        => new(flags, EntityImportFlags.All & ~flags);

    /// <summary>
    /// Writes entity data verbatim with zero automatic modifications (no save adaptation, slot conditioning,
    /// checksum recalculation, Pokédex registration, or record updates).
    /// </summary>
    public static EntityImportSettings Verbatim => new(EntityImportFlags.None, EntityImportFlags.All);

    /// <summary>
    /// Disables all automatic entity and save updates. Equivalent to <see cref="Verbatim"/>.
    /// </summary>
    public static EntityImportSettings None => Verbatim;

    /// <summary>
    /// Applies only in-game slot-storage conditioning and checksum refresh (resolved from defaults), without modifying
    /// save ownership, Pokédex, or record counters. Intended for in-save moves across different slot types (e.g., Party &lt;-&gt; Box).
    /// </summary>
    public static EntityImportSettings SlotTransition => new(
        EntityImportFlags.None,
        EntityImportFlags.Adapt | EntityImportFlags.Dex | EntityImportFlags.Records);

    /// <summary>
    /// Enables all automatic entity adaptation, slot conditioning, checksum refresh, Pokédex, and record updates.
    /// </summary>
    public static EntityImportSettings All => new(EntityImportFlags.All, EntityImportFlags.None);

    /// <summary>
    /// Returns a copy with the specified <paramref name="flags"/> explicitly enabled.
    /// </summary>
    public EntityImportSettings With(EntityImportFlags flags) => new(_enable | flags, _disable & ~flags);

    /// <summary>
    /// Returns a copy with the specified <paramref name="flags"/> explicitly disabled.
    /// </summary>
    public EntityImportSettings Without(EntityImportFlags flags) => new(_enable & ~flags, _disable | flags);

    /// <summary>
    /// Resolves this override mask against <paramref name="defaults"/> into concrete <see cref="EntityImportFlags"/>.
    /// </summary>
    public EntityImportFlags Resolve(EntityImportFlags defaults) => (defaults & ~_disable) | _enable;

    /// <summary>
    /// Resolves this override mask against <see cref="SaveFile.DefaultImportFlags"/>.
    /// </summary>
    public EntityImportFlags Resolve() => Resolve(SaveFile.DefaultImportFlags);

    /// <summary>
    /// Formats a concise, human-readable summary of the resolved active flags.
    /// </summary>
    public override string ToString()
    {
        var flags = Resolve();
        if (flags == EntityImportFlags.None)
            return "Verbatim (None)";

        var enabled = new List<string>(5);
        if ((flags & EntityImportFlags.Adapt) != 0)
            enabled.Add("Adapt");
        if ((flags & EntityImportFlags.Condition) != 0)
            enabled.Add("Condition");
        if ((flags & EntityImportFlags.Checksum) != 0)
            enabled.Add("Checksum");
        if ((flags & EntityImportFlags.Dex) != 0)
            enabled.Add("Dex");
        if ((flags & EntityImportFlags.Records) != 0)
            enabled.Add("Records");
        return string.Join(", ", enabled);
    }
}

/// <summary>
/// Option to enable/disable conditional updates when adapting an entity to a save file.
/// </summary>
public enum EntityImportOption : byte
{
    /// <summary>
    /// Use whatever the global setting is.
    /// </summary>
    UseDefault,
    Enable,
    Disable,
}
