using System;
using static System.Buffers.Binary.BinaryPrimitives;

namespace PKHeX.Core;

/// <summary>
/// Overworld records for the player, party slots 1-6 and other entities, in that order.
/// </summary>
/// <remarks>
/// Records vary in length and have no padding.
/// <code>
/// 0x00 u8      kind (0 = empty, 1 = player, 2 = Pokémon)
/// 0x01 f32[8]  placement (Pokémon only)
/// 0x21 u8[14]  identity (Pokémon only, first u16 is the internal species)
/// 0x2F u8[14]  repeated identity (Pokémon only)
/// ...  u64     size of the data that follows
/// </code>
/// </remarks>
public sealed class Overworld9a(SAV9ZA sav, SCBlock block) : SaveBlock<SAV9ZA>(sav, block.Raw)
{
    private const byte Version = 3; // 2.0.2
    private const int PartyCount = 6;

    /// <summary>
    /// Clears a party slot's overworld record if the species no longer matches.
    /// </summary>
    /// <remarks>
    /// An empty record makes the game spawn the Pokémon from party data.
    /// </remarks>
    public void ClearMismatchedParty()
    {
        if (SAV.GetValue<byte>(SaveBlockAccessor9ZA.KOverworldVersion) != Version)
            return;
        if (Data is not [1, ..] || !TryGetLength(Data, 0x01, out var offset))
            return;

        Span<(int Offset, int Length)> mismatches = stackalloc (int, int)[PartyCount];
        int count = 0;
        for (int i = 0; i < PartyCount; i++)
        {
            var record = Data[offset..];
            if (record is [0, ..])
            {
                offset++;
                continue;
            }
            if (record is not [2, ..] || !TryGetLength(record, 0x3D, out var length))
                return;

            var species = ReadUInt16LittleEndian(record[0x21..]);
            if (species != ((PA9)SAV.GetPartySlotAtIndex(i)).SpeciesInternal)
                mismatches[count++] = (offset, length);
            offset += length;
        }

        // Clear from the end so earlier offsets stay valid.
        for (int i = count - 1; i >= 0; i--)
        {
            var (start, length) = mismatches[i];
            var record = Data[start..];
            // An empty record is a single zero byte.
            record[length..].CopyTo(record[1..]);
            record[^(length - 1)..].Clear();
            record[0] = 0;
        }
    }

    private static bool TryGetLength(ReadOnlySpan<byte> record, int sizeOffset, out int length)
    {
        length = sizeOffset + sizeof(ulong);
        if (record.Length < length)
            return false;
        var size = ReadUInt64LittleEndian(record[sizeOffset..]);
        if (size > (ulong)(record.Length - length))
            return false;
        length += (int)size;
        return true;
    }
}
