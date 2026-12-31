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
    byte GenerateDaysAfterStart,
    ushort StartYear,
    byte StartMonth,
    byte StartDay,
    ushort EndYear,
    byte EndMonth,
    byte EndDay)
{
    public const int SerializedSize = 16;

    public DistributionWindow Window => EndYear == 0
        ? new DistributionWindow(StartYear, StartMonth, StartDay, GenerateDaysAfterStart)
        : new DistributionWindow(StartYear, StartMonth, StartDay, EndYear, EndMonth, EndDay, GenerateDaysAfterStart);

    public bool IsSpeciesMatch(ushort species) => Species == 0 || Species == species;

    public bool IsLanguageValid(int language) =>
        LanguageFlags == 0 || ((uint)language < 16 && ((LanguageFlags >> language) & 1) != 0);

    public bool IsVersionValid(GameVersion version, GameVersion baseVersion)
    {
        if (VersionFlags == 0)
            return true;
        var bit = (uint)(version - baseVersion);
        return bit < 4 && (VersionFlags & (1 << (int)bit)) != 0;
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
        return new(cardId, species, languageFlags, versionFlags, generateDaysAfterStart, startYear, startMonth, startDay, endYear, endMonth, endDay);
    }

    public void Write(Span<byte> data)
    {
        WriteUInt16LittleEndian(data, CardID);
        WriteUInt16LittleEndian(data[2..], Species);
        WriteUInt16LittleEndian(data[4..], LanguageFlags);
        data[6] = VersionFlags;
        data[7] = GenerateDaysAfterStart;
        WriteUInt16LittleEndian(data[8..], StartYear);
        data[10] = StartMonth;
        data[11] = StartDay;
        WriteUInt16LittleEndian(data[12..], EndYear);
        data[14] = EndMonth;
        data[15] = EndDay;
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

