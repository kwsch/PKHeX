using System;

namespace PKHeX.Core;

/// <summary>
/// Miscellaneous origination <see cref="ISlotInfo"/>
/// </summary>
public sealed record SlotInfoMisc(Memory<byte> Data, int Slot, bool PartyFormat = false, bool Mutable = false, bool HideLegality = false) : ISlotInfo
{
    public required StorageSlotType Type { get; init; }
    public bool CanWriteTo(SaveFile sav) => Mutable;
    public WriteBlockedMessage CanWriteTo(SaveFile sav, PKM pk) => Mutable ? WriteBlockedMessage.None : WriteBlockedMessage.InvalidDestination;

    public bool WriteTo(SaveFile sav, PKM pk, EntityImportSettings settings = default)
        => WriteTo(sav, pk, settings, out _);

    public bool WriteTo(SaveFile sav, PKM pk, EntityImportSettings settings, out EntityWriteChanges changes)
    {
        var span = Data.Span;
        changes = PartyFormat
            ? sav.SetSlotFormatParty(pk, span, settings)
            : sav.SetSlotFormatStored(pk, span, settings);
        return true;
    }

    public PKM Read(SaveFile sav)
    {
        var span = Data.Span;
        return PartyFormat ? sav.GetPartySlot(span) : sav.GetStoredSlot(span);
    }

    public bool IsSameRawKind(ISlotInfo other)
        => other is SlotInfoMisc dst && PartyFormat == dst.PartyFormat && Data.Length == dst.Data.Length;

    public bool TrySwapRaw(SaveFile sav, ISlotInfo other)
    {
        if (other is not SlotInfoMisc dst || !IsSameRawKind(dst))
            return false;

        int len = Data.Length;
        Span<byte> temp = len <= 1024 ? stackalloc byte[len] : new byte[len];
        Data.Span.CopyTo(temp);
        dst.Data.Span.CopyTo(Data.Span);
        temp.CopyTo(dst.Data.Span);
        sav.State.Edited = true;
        return true;
    }

    public bool TryCopyRawTo(SaveFile sav, ISlotInfo dest)
    {
        if (dest is not SlotInfoMisc dst || !IsSameRawKind(dst))
            return false;

        Data.Span.CopyTo(dst.Data.Span);
        sav.State.Edited = true;
        return true;
    }

    public bool TryMoveOverwriteRaw(SaveFile sav, ISlotInfo dest)
    {
        if (!TryCopyRawTo(sav, dest))
            return false;
        WriteTo(sav, sav.BlankPKM, EntityImportSettings.Verbatim);
        return true;
    }

    public SlotChangelog.ISlotReversion CreateReversion(SaveFile sav) => new SlotChangelog.MiscSlotReversion(this);
}
