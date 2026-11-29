using System.Collections.Generic;

namespace PKHeX.Core;

/// <summary>
/// Interface for a Poké Transporter / Pokémon Bank storage facade that resolves Virtual Console transfer metadata.
/// </summary>
public interface IBankStorage
{
    /// <summary>
    /// Default Generation 1 Virtual Console source game to use when no configured trainer matches.
    /// </summary>
    GameVersion FallbackSourceGen1 { get; set; }

    /// <summary>
    /// Default Generation 2 Virtual Console source game to use when no configured trainer matches.
    /// </summary>
    GameVersion FallbackSourceGen2 { get; set; }

    /// <summary>
    /// List of user-configured Generation 1 and 2 Virtual Console trainers used to detect transfer origin.
    /// </summary>
    List<VirtualTrainer12> Trainers { get; }

    /// <summary>
    /// Resolves the Virtual Console source version and language to apply when transferring a <see cref="PK1"/> to Generation 7.
    /// </summary>
    /// <param name="pk">Generation 1 entity to transfer.</param>
    /// <returns>Resolved source <see cref="GameVersion"/> and <see cref="LanguageID"/> value.</returns>
    (GameVersion Version, int Language) StartTransfer(PK1 pk);

    /// <summary>
    /// Resolves the Virtual Console source version and language to apply when transferring a <see cref="PK2"/> to Generation 7.
    /// </summary>
    /// <param name="pk">Generation 2 entity to transfer.</param>
    /// <returns>Resolved source <see cref="GameVersion"/> and <see cref="LanguageID"/> value.</returns>
    (GameVersion Version, int Language) StartTransfer(PK2 pk);
}
