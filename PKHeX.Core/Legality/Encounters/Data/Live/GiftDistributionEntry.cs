using System;
using static System.Buffers.Binary.BinaryPrimitives;

namespace PKHeX.Core;

/// <summary>
/// Compact 16-byte serialized distribution window entry for Gen 5–7 Mystery Gift cards.
/// </summary>
public readonly record struct GiftDistributionEntry(
    ushort CardID,
    ushort Species,
    ushort LanguageFlags,
    byte VersionFlags,
    DistributionWindow Window)
{
    public const int SerializedSize = 16;

    public bool IsMatch(ushort species, GameVersion version, GameVersion baseVersion, int language) =>
        IsSpeciesMatch(species) && IsVersionValid(version, baseVersion) && IsLanguageValid(language);

    public bool IsSpeciesMatch(ushort species) => Species == 0 || Species == species;

    public bool IsLanguageValid(int language) =>
        LanguageFlags == 0 || ((uint)language < 16 && ((LanguageFlags >> language) & 1) != 0);

    public bool IsVersionValid(GameVersion version, GameVersion baseVersion)
    {
        if (VersionFlags == 0)
            return true;
        var bit = (uint)(version - baseVersion);
        return bit < 8 && (VersionFlags & (1 << (int)bit)) != 0;
    }

    public static GiftDistributionEntry Read(ReadOnlySpan<byte> data)
    {
        ushort cardId = ReadUInt16LittleEndian(data);
        ushort species = ReadUInt16LittleEndian(data[2..]);
        ushort languageFlags = ReadUInt16LittleEndian(data[4..]);
        byte versionFlags = data[6];
        byte generateDaysAfterStart = data[7];
        ushort startYear = ReadUInt16LittleEndian(data[8..]);
        byte startMonth = data[10];
        byte startDay = data[11];
        ushort endYear = ReadUInt16LittleEndian(data[12..]);
        byte endMonth = data[14];
        byte endDay = data[15];
        var window = endYear == 0
            ? new DistributionWindow(startYear, startMonth, startDay, generateDaysAfterStart)
            : new DistributionWindow(startYear, startMonth, startDay, endYear, endMonth, endDay, generateDaysAfterStart);
        return new(cardId, species, languageFlags, versionFlags, window);
    }

    public static GiftDistributionEntry[] GetArray(ReadOnlySpan<byte> data)
    {
        if (data.Length == 0)
            return [];

        var count = data.Length / SerializedSize;
        var result = new GiftDistributionEntry[count];
        for (int i = 0; i < result.Length; i++)
            result[i] = Read(data.Slice(i * SerializedSize, SerializedSize));
        return result;
    }
}

