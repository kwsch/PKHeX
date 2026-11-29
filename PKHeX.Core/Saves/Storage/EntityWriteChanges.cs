using System;

namespace PKHeX.Core;

/// <summary>
/// Bitflags describing automatic modifications applied while writing a <see cref="PKM"/> to a <see cref="SaveFile"/> slot.
/// </summary>
[Flags]
public enum EntityWriteChanges : ushort
{
    /// <summary>
    /// No automatic modifications were performed (verbatim write or no changes were necessary).
    /// </summary>
    None = 0,

    /// <summary>
    /// Entity ownership or transfer metadata was adapted to the target save file (e.g., Handling Trainer, GameCube region glyphs).
    /// </summary>
    AdaptedToSave = 1 << 0,

    /// <summary>
    /// Move PP was restored to full when depositing into a storage slot that heals PP in-game.
    /// </summary>
    PPHealed = 1 << 1,

    /// <summary>
    /// Form, held item, or mood state was reset because the destination storage slot does not retain it
    /// (e.g., Furfrou/Hoopa in Gen 6 boxes, HGSS WalkingMood, LGPE SpiritMood, Pokémon Bank held item).
    /// </summary>
    FormOrMoodReset = 1 << 2,

    /// <summary>
    /// Missing party stats were calculated for a party-format slot.
    /// </summary>
    PartyStatsReset = 1 << 3,

    /// <summary>
    /// Slot-specific format metadata was adjusted (e.g., Gen 1 box level, Gen 3 mail ID, Ranch ownership, XD shadow sync).
    /// </summary>
    SlotFormatAdjusted = 1 << 4,

    /// <summary>
    /// The entity checksum was recalculated during serialization because it differed from the stored value.
    /// </summary>
    ChecksumRefreshed = 1 << 5,

    /// <summary>
    /// Save file Pokédex entries were updated for the entity.
    /// </summary>
    PokeDexUpdated = 1 << 6,

    /// <summary>
    /// Save file acquisition or trade record counters were incremented for the entity.
    /// </summary>
    RecordsUpdated = 1 << 7,
}

