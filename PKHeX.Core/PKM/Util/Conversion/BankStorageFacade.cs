using System;
using System.Collections.Generic;
using System.Numerics;
using static PKHeX.Core.LanguageID;

namespace PKHeX.Core;

/// <summary>
/// Resolves the Virtual Console source <see cref="GameVersion"/> and <see cref="LanguageID"/>
/// used when transferring <see cref="PK1"/> and <see cref="PK2"/> entities into Generation 7 via Poke Transporter.
/// </summary>
/// <remarks>
/// Gen 1/2 entities do not store their origin game version or language directly, and can move between
/// Gen 1 and Gen 2 via the Time Capsule before being transferred up.
/// This facade evaluates both Gen 1 (<see cref="TryFindTrainer1"/>) and Gen 2 (<see cref="TryFindTrainer2"/>)
/// trainer candidates (subject to Time Capsule exclusions), tie-breaks between them using encounter and
/// language rules, and falls back to <see cref="FallbackSourceGen1"/> / <see cref="FallbackSourceGen2"/>.
/// </remarks>
public class BankStorageFacade : IBankStorage
{
    public List<VirtualTrainer12> Trainers { get; } = [];

    /// <summary>
    /// Default source game for transferring from <see cref="PK1"/> to <see cref="PK7"/> when no trainer matches.
    /// </summary>
    public GameVersion FallbackSourceGen1
    {
        get;
        set => field = value.IsGen1() ? value : GameVersion.RD;
    } = GameVersion.RD;

    /// <summary>
    /// Default source game for transferring from <see cref="PK2"/> to <see cref="PK7"/> when no trainer matches.
    /// </summary>
    public GameVersion FallbackSourceGen2
    {
        get;
        set => field = value.IsGen2() ? value : GameVersion.SI;
    } = GameVersion.SI;

    /// <inheritdoc />
    public (GameVersion Version, int Language) StartTransfer(PK1 pk)
    {
        // Every PK1 can legally stay in Gen 1 or trade forward to Gen 2 before transferring to Gen 7.
        if (TryStartTransfer(pk, allowGen1: true, isKorean: false, out var result))
            return result;

        // No configured trainer matched; fall back to the Gen 1 default (clamping non-JP Blue to Red).
        var version = FallbackSourceGen1 == GameVersion.BU && !pk.Japanese ? GameVersion.RD : FallbackSourceGen1;
        return (version, GetFallbackLanguage(pk, isKorean: false));
    }

    /// <inheritdoc />
    public (GameVersion Version, int Language) StartTransfer(PK2 pk)
    {
        bool isKorean = IsKoreanData(pk);
        bool allowGen1 = CanTransferGen1(pk, isKorean);

        // Evaluate Gen 1 (if Time Capsule eligible) and Gen 2 trainers, then tie-break across generations.
        if (TryStartTransfer(pk, allowGen1, isKorean, out var result))
            return result;

        // No configured trainer matched; fall back to Crystal (if CaughtData present) or the Gen 2 default.
        return (GetFallbackVersionGen2(pk, isKorean), GetFallbackLanguage(pk, isKorean));
    }

    /// <summary>
    /// Shared entry point that evaluates Gen 1 and Gen 2 trainers in sequence and tie-breaks the winners.
    /// </summary>
    private bool TryStartTransfer(GBPKM pk, bool allowGen1, bool isKorean, out (GameVersion Version, int Language) result)
    {
        if (Trainers.Count == 0)
        {
            result = default;
            return false;
        }

        // Step 1: Find the best Gen 1 trainer (if the entity can legally transfer from a Gen 1 game).
        TrainerCandidate gen1 = default;
        bool has1 = allowGen1 && TryFindTrainer1(pk, out gen1);
        // Step 2: Find the best Gen 2 trainer.
        bool has2 = TryFindTrainer2(pk, isKorean, out var gen2);

        // Step 3: Pick the single match or tie-break between Gen 1 and Gen 2.
        var winner = (has1, has2) switch
        {
            (true, true) => TieBreakCrossGen(pk, gen1, gen2),
            (true, false) => gen1.Trainer,
            (false, true) => gen2.Trainer,
            _ => null,
        };

        if (winner is null)
        {
            result = default;
            return false;
        }

        var lang = winner.Language != 0 ? winner.Language : GetFallbackLanguage(pk, isKorean);
        result = (winner.Version, lang);
        return true;
    }

    /// <summary>
    /// Checks whether a <see cref="GBPKM"/> can legally trade back to Gen 1 via the Time Capsule
    /// in order to transfer up from a Gen 1 cartridge.
    /// </summary>
    private static bool CanTransferGen1(GBPKM pk, bool isKorean)
    {
        if (isKorean || pk.IsEgg || pk is ICaughtData2 { CaughtData: not 0 })
            return false; // Korean GS has no Gen 1 link; eggs cannot trade back; CaughtData indicates Crystal origin.
        if (pk.Species > Legal.MaxSpeciesID_1)
            return false; // Gen 2 species cannot exist in Gen 1.
        return pk is // Gen 2 moves block Time Capsule entry.
        {
            Move1: <= Legal.MaxMoveID_1,
            Move2: <= Legal.MaxMoveID_1,
            Move3: <= Legal.MaxMoveID_1,
            Move4: <= Legal.MaxMoveID_1,
        };
    }

    private GameVersion GetFallbackVersionGen2(GBPKM pk, bool isKorean)
    {
        if (isKorean)
            return FallbackSourceGen2 is GameVersion.GD or GameVersion.SI ? FallbackSourceGen2 : GameVersion.SI;
        if (pk is ICaughtData2 { CaughtData: not 0 })
            return GameVersion.C;
        return FallbackSourceGen2;
    }

    #region Match Models

    /// <summary>
    /// Specificity tier of a trainer match. Higher values always beat lower values.
    /// </summary>
    private enum MatchQuality : byte
    {
        None = 0,
        TrainerIDOnly = 1,          // TID matched; OT was wildcard or Gen 1 trade code; Language unspecified.
        TrainerIDWithLanguage = 2,  // TID matched; OT was wildcard or Gen 1 trade code; explicit Language compatible.
        ExactOT = 3,                // TID + OT matched; Language unspecified.
        ExactOTWithLanguage = 4,    // TID + OT matched; explicit Language compatible.
    }

    private static MatchQuality GetQuality(bool exactOT, bool hasLanguage) => (exactOT, hasLanguage) switch
    {
        (true, true) => MatchQuality.ExactOTWithLanguage,
        (true, false) => MatchQuality.ExactOT,
        (false, true) => MatchQuality.TrainerIDWithLanguage,
        (false, false) => MatchQuality.TrainerIDOnly,
    };

    /// <summary>
    /// Best trainer candidate chosen for one generation (Gen 1 or Gen 2).
    /// <see cref="EncounterMatched"/> is null until encounter validation is needed for tie-breaking.
    /// </summary>
    private readonly record struct TrainerCandidate(VirtualTrainer12 Trainer, MatchQuality Quality, bool? EncounterMatched = null);

    // VC1/VC2 GameVersion values are contiguous (RD=35 .. C=41), so a 7-bit mask represents any subset.
    private static int VersionBit(GameVersion version) => 1 << (version - GameVersion.RD);
    private static GameVersion VersionFromBitOffset(int offset) => (GameVersion)((byte)GameVersion.RD + offset);

    /// <summary>
    /// Accumulates the highest-tier trainer match(es) encountered while scanning <see cref="Trainers"/>.
    /// </summary>
    private struct MatchTracker
    {
        public MatchQuality BestQuality;
        public VirtualTrainer12? First;
        public int TieCount;
        public int VersionMask;

        public readonly bool HasMultipleVersions => (VersionMask & (VersionMask - 1)) != 0;

        public void Consider(VirtualTrainer12 trainer, MatchQuality quality)
        {
            if (quality == MatchQuality.None || quality < BestQuality)
                return;

            var bit = VersionBit(trainer.Version);
            if (quality > BestQuality)
            {
                BestQuality = quality;
                First = trainer;
                TieCount = 1;
                VersionMask = bit;
            }
            else
            {
                TieCount++;
                VersionMask |= bit;
            }
        }
    }

    #endregion

    #region Gen 1 Trainer Matching

    /// <summary>
    /// Scans <see cref="Trainers"/> for the best Gen 1 (RBY) trainer compatible with <paramref name="pk"/>.
    /// </summary>
    private bool TryFindTrainer1(GBPKM pk, out TrainerCandidate candidate)
    {
        bool isTradeOT = IsTradeOT(pk);
        MatchTracker tracker = default;
        foreach (var trainer in Trainers)
            tracker.Consider(trainer, EvaluateTrainer1(pk, trainer, isTradeOT));

        if (tracker.First is null)
        {
            candidate = default;
            return false;
        }

        // Single clear winner: defer encounter lookup unless cross-gen tie-breaking needs it.
        candidate = tracker.TieCount == 1
            ? new TrainerCandidate(tracker.First, tracker.BestQuality)
            : BreakTie1(pk, tracker, isTradeOT);
        return true;
    }

    private static MatchQuality EvaluateTrainer1(GBPKM pk, VirtualTrainer12 trainer, bool isTradeOT)
    {
        if (trainer.TID16 != pk.TID16)
            return MatchQuality.None;
        if (!IsVersionCompatible1(pk, trainer))
            return MatchQuality.None;
        if (trainer.Language != 0 && !IsLanguageCompatible1(pk, trainer.Language))
            return MatchQuality.None;
        if (!TryMatchTrainerName1(pk, trainer, isTradeOT, out bool exactOT))
            return MatchQuality.None;

        return GetQuality(exactOT, trainer.Language != 0);
    }

    private static bool IsVersionCompatible1(GBPKM pk, VirtualTrainer12 trainer)
    {
        var version = trainer.Version;
        if (!version.IsGen1())
            return false;
        // Japanese Blue (BU) only exists in Japanese.
        if (version == GameVersion.BU && (!pk.Japanese || trainer.Language is not (0 or (int)Japanese)))
            return false;
        return true;
    }

    private static bool TryMatchTrainerName1(GBPKM pk, VirtualTrainer12 trainer, bool isTradeOT, out bool exactOT)
    {
        // Gen 1 in-game trades retain the player's TID16 while replacing OT with 0x5D (TradeOTCode).
        // Empty trainer OT acts as a lower-priority TID-only wildcard.
        if (isTradeOT || trainer.OriginalTrainerName.Length == 0)
        {
            exactOT = false;
            return true;
        }

        exactOT = IsOriginalTrainerMatch1(pk, trainer.OriginalTrainerName);
        return exactOT;
    }

    /// <summary>
    /// Breaks ties among equally scored Gen 1 trainers using RBY encounters, trade nicknames,
    /// <see cref="RecentTrainerCache.Language"/>, and configured list order.
    /// </summary>
    private TrainerCandidate BreakTie1(GBPKM pk, in MatchTracker tracker, bool isTradeOT)
    {
        bool? encounterMatched = null;
        int allowedVersions = tracker.VersionMask;
        if (tracker.HasMultipleVersions)
        {
            allowedVersions = NarrowVersions(EncounterGenerator1.Instance.GetEncounters(pk), tracker.VersionMask, out bool anyMatched);
            encounterMatched = anyMatched;
        }

        int tradeLangMask = isTradeOT && !pk.Japanese
            ? GetCompatibleTradeLanguageMask(pk, allowedVersions)
            : 0;

        var winner = SelectBestTiedGen1(pk, tracker, isTradeOT, allowedVersions, tradeLangMask);
        return new TrainerCandidate(winner, tracker.BestQuality, encounterMatched);
    }

    private VirtualTrainer12 SelectBestTiedGen1(GBPKM pk, in MatchTracker tracker, bool isTradeOT, int allowedVersions, int tradeLangMask)
    {
        var preferLang = RecentTrainerCache.Language;
        VirtualTrainer12? firstInVersion = null;
        VirtualTrainer12? firstTradeLang = null;
        VirtualTrainer12? preferredInVersion = null;

        foreach (var trainer in Trainers)
        {
            if (EvaluateTrainer1(pk, trainer, isTradeOT) != tracker.BestQuality)
                continue;
            if ((allowedVersions & VersionBit(trainer.Version)) == 0)
                continue;

            firstInVersion ??= trainer;
            if (IsInLanguageMask(tradeLangMask, trainer.Language))
            {
                firstTradeLang ??= trainer;
                if (trainer.Language == preferLang)
                    return trainer;
            }
            else if (preferLang != 0 && trainer.Language == preferLang)
            {
                preferredInVersion ??= trainer;
            }
        }

        return firstTradeLang ?? preferredInVersion ?? firstInVersion ?? tracker.First!;
    }

    #endregion

    #region Gen 2 Trainer Matching

    /// <summary>
    /// Scans <see cref="Trainers"/> for the best Gen 2 (GSC) trainer compatible with <paramref name="pk"/>.
    /// </summary>
    private bool TryFindTrainer2(GBPKM pk, bool isKorean, out TrainerCandidate candidate)
    {
        MatchTracker tracker = default;
        foreach (var trainer in Trainers)
            tracker.Consider(trainer, EvaluateTrainer2(pk, trainer, isKorean));

        if (tracker.First is null)
        {
            candidate = default;
            return false;
        }

        // Single clear winner: defer encounter lookup unless cross-gen tie-breaking needs it.
        candidate = tracker.TieCount == 1
            ? new TrainerCandidate(tracker.First, tracker.BestQuality)
            : BreakTie2(pk, isKorean, tracker);
        return true;
    }

    private static MatchQuality EvaluateTrainer2(GBPKM pk, VirtualTrainer12 trainer, bool isKorean)
    {
        if (trainer.TID16 != pk.TID16)
            return MatchQuality.None;
        if (!IsVersionCompatible2(pk, trainer, isKorean))
            return MatchQuality.None;
        if (trainer.Language != 0 && !IsLanguageCompatible2(pk, trainer.Language, isKorean))
            return MatchQuality.None;
        if (!TryMatchTrainerName2(pk, trainer, isKorean, out bool exactOT))
            return MatchQuality.None;

        return GetQuality(exactOT, trainer.Language != 0);
    }

    private static bool IsVersionCompatible2(GBPKM pk, VirtualTrainer12 trainer, bool isKorean)
    {
        var version = trainer.Version;
        if (!version.IsGen2())
            return false;
        // CaughtData (MetLocation/Time/OTGender) is only populated by Crystal.
        if (pk is ICaughtData2 { CaughtData: not 0 } && version != GameVersion.C)
            return false;
        // Crystal was never released in Korean.
        if (version == GameVersion.C && (isKorean || trainer.Language == (int)Korean))
            return false;
        return true;
    }

    private static bool TryMatchTrainerName2(GBPKM pk, VirtualTrainer12 trainer, bool isKorean, out bool exactOT)
    {
        if (trainer.OriginalTrainerName.Length == 0)
        {
            // Gen 1 in-game trades (0x5D) carry a Gen 1 player's TID, so don't wildcard-match them to a Gen 2 trainer.
            exactOT = false;
            return !IsTradeOT(pk);
        }

        exactOT = IsOriginalTrainerMatch2(pk, trainer.OriginalTrainerName, trainer.Language, isKorean);
        return exactOT;
    }

    /// <summary>
    /// Breaks ties among equally scored Gen 2 trainers using GSC encounters,
    /// <see cref="RecentTrainerCache.Language"/>, and configured list order.
    /// </summary>
    private TrainerCandidate BreakTie2(GBPKM pk, bool isKorean, in MatchTracker tracker)
    {
        bool? encounterMatched = null;
        int allowedVersions = tracker.VersionMask;
        if (tracker.HasMultipleVersions)
        {
            allowedVersions = NarrowVersions(EncounterGenerator2.Instance.GetEncounters(pk), tracker.VersionMask, out bool anyMatched);
            encounterMatched = anyMatched;
        }

        var winner = SelectBestTiedGen2(pk, isKorean, tracker, allowedVersions);
        return new TrainerCandidate(winner, tracker.BestQuality, encounterMatched);
    }

    private VirtualTrainer12 SelectBestTiedGen2(GBPKM pk, bool isKorean, in MatchTracker tracker, int allowedVersions)
    {
        var preferLang = RecentTrainerCache.Language;
        VirtualTrainer12? firstInVersion = null;
        foreach (var trainer in Trainers)
        {
            if (EvaluateTrainer2(pk, trainer, isKorean) != tracker.BestQuality)
                continue;
            if ((allowedVersions & VersionBit(trainer.Version)) == 0)
                continue;

            firstInVersion ??= trainer;
            if (preferLang != 0 && trainer.Language == preferLang)
                return trainer;
        }

        return firstInVersion ?? tracker.First!;
    }

    #endregion

    #region Encounter & Cross-Gen Tie-Breaking

    /// <summary>
    /// Chooses between a Gen 1 candidate and a Gen 2 candidate in priority order:
    /// 1) Higher match specificity (<see cref="MatchQuality"/>).
    /// 2) Valid encounter presence in that generation for the candidate's version.
    /// 3) Match against <see cref="RecentTrainerCache.Language"/>.
    /// 4) The entity's current format (avoiding an unnecessary Time Capsule hop).
    /// </summary>
    private static VirtualTrainer12 TieBreakCrossGen(GBPKM pk, in TrainerCandidate gen1, in TrainerCandidate gen2)
    {
        if (gen1.Quality != gen2.Quality)
            return gen1.Quality > gen2.Quality ? gen1.Trainer : gen2.Trainer;

        bool enc1 = gen1.EncounterMatched ?? HasEncounterForVersion(EncounterGenerator1.Instance.GetEncounters(pk), gen1.Trainer.Version);
        bool enc2 = gen2.EncounterMatched ?? HasEncounterForVersion(EncounterGenerator2.Instance.GetEncounters(pk), gen2.Trainer.Version);
        if (enc1 != enc2)
            return enc1 ? gen1.Trainer : gen2.Trainer;

        var preferLang = RecentTrainerCache.Language;
        if (preferLang != 0 && (gen1.Trainer.Language == preferLang) != (gen2.Trainer.Language == preferLang))
            return gen1.Trainer.Language == preferLang ? gen1.Trainer : gen2.Trainer;

        return pk.Format == 1 ? gen1.Trainer : gen2.Trainer;
    }

    private static bool HasEncounterForVersion(IEnumerable<IEncounterable> encounters, GameVersion version)
    {
        foreach (var enc in encounters)
        {
            if (enc.Version.Contains(version))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Intersects <paramref name="candidateMask"/> with versions present in <paramref name="encounters"/>.
    /// If no encounter matches any candidate version, preserves <paramref name="candidateMask"/> and sets <paramref name="anyMatched"/> to false.
    /// </summary>
    private static int NarrowVersions(IEnumerable<IEncounterable> encounters, int candidateMask, out bool anyMatched)
    {
        int matched = 0;
        foreach (var enc in encounters)
        {
            matched |= GetMatchingVersionBits(enc.Version, candidateMask & ~matched);
            if (matched == candidateMask)
                break; // All tied candidate versions are valid; stop scanning early.
        }

        anyMatched = matched != 0;
        return anyMatched ? matched : candidateMask;
    }

    private static int GetMatchingVersionBits(GameVersion encounterVersion, int versionMask)
    {
        int matched = 0;
        while (versionMask != 0)
        {
            int bit = versionMask & -versionMask;
            var candidate = VersionFromBitOffset(BitOperations.TrailingZeroCount(bit));
            if (encounterVersion.Contains(candidate))
                matched |= bit;
            versionMask ^= bit;
        }
        return matched;
    }

    private static int GetCompatibleTradeLanguageMask(GBPKM pk, int allowedVersions)
    {
        Span<char> nick = stackalloc char[pk.TrashCharCountNickname];
        int nickLen = StringConverter1.LoadString(pk.NicknameTrash, nick, false);
        nick = nick[..nickLen];

        int langMask = 0;
        foreach (var enc in EncounterGenerator1.Instance.GetEncounters(pk))
        {
            if (enc is EncounterTrade1 trade && GetMatchingVersionBits(trade.Version, allowedVersions) != 0)
                langMask |= GetTradeNicknameLanguageMask(trade, nick);
        }
        return langMask;
    }

    private static int GetTradeNicknameLanguageMask(EncounterTrade1 trade, ReadOnlySpan<char> nick)
    {
        int langMask = 0;
        foreach (var lang in Language.GetAvailableGameLanguages(EntityContext.Gen1))
        {
            if (lang != (byte)Japanese && nick.SequenceEqual(trade.GetNickname(lang)))
                langMask |= 1 << lang;
        }
        return langMask;
    }

    private static bool IsInLanguageMask(int langMask, int language)
        => langMask != 0 && language != 0 && (langMask & (1 << language)) != 0;

    #endregion

    #region OT & Language Compatibility

    private static bool IsTradeOT(GBPKM pk)
        => pk.OriginalTrainerTrash is [StringConverter1.TradeOTCode, ..];

    private static bool IsKoreanData(GBPKM pk)
        => !pk.Japanese && (pk.Korean || StringConverter2KOR.IsHangul(pk.NicknameTrash));

    private static bool IsValidInternationalLanguage(int language) => language is
        (int)English or (int)French or (int)Italian or (int)German or (int)Spanish;

    private static bool IsValidGen1Language(int language)
        => language == (int)Japanese || IsValidInternationalLanguage(language);

    private static bool IsValidGen2Language(int language)
        => language is (int)Japanese or (int)Korean || IsValidInternationalLanguage(language);

    private static bool IsOriginalTrainerMatch1(GBPKM pk, ReadOnlySpan<char> expected)
    {
        var trash = pk.OriginalTrainerTrash;
        Span<char> ot = stackalloc char[trash.Length];
        int len = StringConverter1.LoadString(trash, ot, pk.Japanese);
        if (ot[..len].SequenceEqual(expected))
            return true;

        // Also accept Transporter-decoded form (e.g. Japanese hiragana remaps or gender symbols).
        return IsTransporterOTMatch(trash, expected, pk.Japanese);
    }

    private static bool IsOriginalTrainerMatch2(GBPKM pk, ReadOnlySpan<char> expected, int language, bool isKorean)
    {
        var trash = pk.OriginalTrainerTrash;
        bool matched = language != 0
            ? IsGen2OTMatch(trash, expected, language)
            : IsGen2OTMatchAnyTable(trash, expected, pk.Language, pk.Japanese, isKorean);
        if (matched)
            return true;

        if (isKorean || language == (int)Korean)
            return false;
        return IsTransporterOTMatch(trash, expected, pk.Japanese);
    }

    private static bool IsGen2OTMatch(ReadOnlySpan<byte> trash, ReadOnlySpan<char> expected, int language)
    {
        Span<char> ot = stackalloc char[trash.Length];
        int len = StringConverter2.LoadString(trash, ot, language);
        return ot[..len].SequenceEqual(expected);
    }

    private static bool IsGen2OTMatchAnyTable(ReadOnlySpan<byte> trash, ReadOnlySpan<char> expected, int detectedLang, bool jp, bool isKorean)
    {
        if (IsGen2OTMatch(trash, expected, detectedLang))
            return true;
        if (jp || isKorean)
            return false;

        // International Gen 2 uses three character tables (EN, FRE/GER, ITA/SPA).
        // When the trainer did not specify a language, check the remaining international tables.
        return IsGen2OTMatch(trash, expected, (int)French)
            || IsGen2OTMatch(trash, expected, (int)Italian);
    }

    private static bool IsTransporterOTMatch(ReadOnlySpan<byte> trash, ReadOnlySpan<char> expected, bool jp)
    {
        if (trash is [StringConverter1.TradeOTCode, ..])
            return false;
        Span<char> ot = stackalloc char[trash.Length];
        int len = StringConverter12Transporter.LoadString(trash, ot, jp);
        return ot[..len].SequenceEqual(expected);
    }

    private static bool IsLanguageCompatible1(GBPKM pk, int language)
    {
        if (!IsValidGen1Language(language))
            return false;
        if ((language == (int)Japanese) != pk.Japanese)
            return false;
        if (pk.Japanese)
            return true;

        Span<char> ot = stackalloc char[pk.TrashCharCountTrainer];
        int otLen = StringConverter1.LoadString(pk.OriginalTrainerTrash, ot, false);

        Span<char> nick = stackalloc char[pk.TrashCharCountNickname];
        int nickLen = StringConverter1.LoadString(pk.NicknameTrash, nick, false);

        return AreInternationalStringsCompatible(pk.Species, ot[..otLen], nick[..nickLen], language, EntityContext.Gen1);
    }

    private static bool IsLanguageCompatible2(GBPKM pk, int language, bool isKorean)
    {
        if (!IsValidGen2Language(language))
            return false;
        if ((language == (int)Japanese) != pk.Japanese)
            return false;
        if (pk.Japanese)
            return true;
        if (isKorean)
            return language == (int)Korean;

        if (language == (int)Korean)
        {
            // Korean Gen 2 cannot link with Gen 1, and ASCII-only strings must use only valid Korean Table0 bytes.
            if (pk.Format == 1 || !IsValidKoreanEntityStrings(pk))
                return false;
        }

        Span<char> ot = stackalloc char[pk.TrashCharCountTrainer];
        int otLen = StringConverter2.LoadString(pk.OriginalTrainerTrash, ot, language);

        Span<char> nick = stackalloc char[pk.TrashCharCountNickname];
        int nickLen = StringConverter2.LoadString(pk.NicknameTrash, nick, language);

        ushort species = pk.IsEgg ? (ushort)0 : pk.Species;
        return AreInternationalStringsCompatible(species, ot[..otLen], nick[..nickLen], language, EntityContext.Gen2);
    }

    private static bool IsValidKoreanEntityStrings(GBPKM pk)
        => IsValidKoreanString(pk.OriginalTrainerTrash) && IsValidKoreanString(pk.NicknameTrash);

    private static bool IsValidKoreanString(ReadOnlySpan<byte> data)
    {
        if (data is [StringConverter1.TradeOTCode, ..])
            return false;
        Span<char> tmp = stackalloc char[data.Length];
        // LoadString stops early on invalid Table0 bytes, whereas GetStringLength counts up to 0x50/0x00.
        int loaded = StringConverter2KOR.LoadString(data, tmp);
        return loaded == StringConverter2KOR.GetStringLength(data);
    }

    private static bool AreInternationalStringsCompatible(ushort species, ReadOnlySpan<char> ot, ReadOnlySpan<char> nick, int language, EntityContext context)
    {
        // German umlauts are only available on German Gen 1/2 keyboards.
        if (language != (int)German && (StringConverter1.IsG12German(ot) || StringConverter1.IsG12German(nick)))
            return false;

        return IsNicknameLanguageCompatible(species, nick, language, context);
    }

    private static bool IsNicknameLanguageCompatible(ushort species, ReadOnlySpan<char> nickname, int language, EntityContext context)
    {
        // Un-nicknamed species name matches this language directly (handles shared names like "PIKACHU" across EN/FR/IT/DE/ES).
        var expect = SpeciesName.GetSpeciesNameGeneration(species, language, context.Generation);
        if (nickname.SequenceEqual(expect))
            return true;

        // If the nickname matches another language's default species name (e.g. "GLUMANDA" for English), reject this language.
        // Otherwise it is a custom nickname (or in-game trade nickname), which is compatible with this language.
        return SpeciesName.GetSpeciesNameLanguage(species, nickname, context) <= 0;
    }

    #endregion

    #region Fallback Language Inference

    private static int GetFallbackLanguage(GBPKM pk, bool isKorean)
    {
        if (pk.Japanese)
            return (int)Japanese;
        if (isKorean)
            return (int)Korean;

        // prefer the active destination language if it matches the species name,
        // unless German-exclusive glyphs force German.
        var dest = RecentTrainerCache.Language;
        if (IsValidInternationalLanguage(dest) && pk.IsSpeciesNameMatch(dest) && !HasGermanGlyphs(pk))
            return dest;

        var lang = pk.GuessedLanguage(dest);
        if (!IsValidInternationalLanguage(lang))
            return (int)English;

        // GBPKM.Language checks German glyphs on OT but not on custom nicknames; catch German nicknames here.
        if (pk.Language == 0 && HasGermanNickname(pk))
            return (int)German;
        return lang;
    }

    private static bool HasGermanGlyphs(GBPKM pk)
    {
        Span<char> ot = stackalloc char[pk.TrashCharCountTrainer];
        int otLen = pk.LoadString(pk.OriginalTrainerTrash, ot);
        return StringConverter1.IsG12German(ot[..otLen]) || HasGermanNickname(pk);
    }

    private static bool HasGermanNickname(GBPKM pk)
    {
        Span<char> nick = stackalloc char[pk.TrashCharCountNickname];
        int nickLen = pk.LoadString(pk.NicknameTrash, nick);
        return StringConverter1.IsG12German(nick[..nickLen]);
    }

    #endregion
}
