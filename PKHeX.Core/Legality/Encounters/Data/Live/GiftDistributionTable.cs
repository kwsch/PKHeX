using System;

namespace PKHeX.Core;

/// <summary>
/// Binary-packed distribution window table and lookup helpers for Gen 5–7 Mystery Gifts.
/// </summary>
public sealed class GiftDistributionTable(GiftDistributionEntry[] entries, GameVersion baseVersion)
{
    public static readonly GiftDistributionTable PGF = Load("pgf_dates.pkl", GameVersion.W);
    public static readonly GiftDistributionTable WC6 = Load("wc6_dates.pkl", GameVersion.X);
    public static readonly GiftDistributionTable WC7 = Load("wc7_dates.pkl", GameVersion.SN);

    public ReadOnlySpan<GiftDistributionEntry> Entries => entries;

    private static GiftDistributionTable Load(string fileName, GameVersion baseVersion) =>
        new(GiftDistributionEntry.GetArray(Util.GetBinaryResource(fileName)), baseVersion);

    public bool TryGetWindow(MysteryGift card, GameVersion version, int language, out DistributionWindow window) =>
        TryGetWindow((ushort)card.CardID, card.Species, version, language, out window);

    public bool TryGetWindow(ushort cardId, ushort species, GameVersion version, int language, out DistributionWindow window)
    {
        var range = FindCardRange(cardId);
        if (range.IsEmpty)
        {
            window = default;
            return false;
        }

        bool foundWildcard = false;
        DistributionWindow wildcardWindow = default;
        foreach (ref readonly var entry in range)
        {
            if (!entry.IsSpeciesMatch(species))
                continue;
            if (!entry.IsVersionValid(version, baseVersion))
                continue;
            if (!entry.IsLanguageValid(language))
                continue;

            if (entry.Species == species && species != 0)
            {
                window = entry.Window;
                return true;
            }
            if (!foundWildcard)
            {
                wildcardWindow = entry.Window;
                foundWildcard = true;
            }
        }

        window = wildcardWindow;
        return foundWildcard;
    }

    public bool IsWithinWindow(MysteryGift card, GameVersion version, int language, DateOnly obtained) =>
        IsWithinWindow((ushort)card.CardID, card.Species, version, language, obtained);

    public bool IsWithinWindow(ushort cardId, ushort species, GameVersion version, int language, DateOnly obtained)
    {
        var range = FindCardRange(cardId);
        if (range.IsEmpty)
            return false;

        bool hasExactSpeciesMatch = false;
        bool exactContains = false;
        bool wildcardContains = false;
        foreach (ref readonly var entry in range)
        {
            if (!entry.IsSpeciesMatch(species))
                continue;
            if (!entry.IsVersionValid(version, baseVersion))
                continue;
            if (!entry.IsLanguageValid(language))
                continue;

            if (entry.Species == species && species != 0)
            {
                hasExactSpeciesMatch = true;
                if (entry.Window.Contains(obtained))
                    exactContains = true;
            }
            else if (!hasExactSpeciesMatch && entry.Window.Contains(obtained))
            {
                wildcardContains = true;
            }
        }

        return hasExactSpeciesMatch ? exactContains : wildcardContains;
    }

    private ReadOnlySpan<GiftDistributionEntry> FindCardRange(ushort cardId)
    {
        int lo = 0;
        int hi = entries.Length;
        while (lo < hi)
        {
            int mid = lo + ((hi - lo) >> 1);
            if (entries[mid].CardID < cardId)
                lo = mid + 1;
            else
                hi = mid;
        }

        if (lo >= entries.Length || entries[lo].CardID != cardId)
            return [];

        int end = lo + 1;
        while (end < entries.Length && entries[end].CardID == cardId)
            end++;

        return entries.AsSpan(lo, end - lo);
    }
}
