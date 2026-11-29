using System;

namespace PKHeX.Core;

/// <summary>
/// Box Data <see cref="ISlotInfo"/>
/// </summary>
public sealed record SlotInfoBox : ISlotInfo
{
    public int Box { get; init; }
    public int Slot { get; init; }

    public SlotInfoBox(int box, int slot, SaveFile sav)
    {
        Box = box;
        Slot = slot;
        if (sav is SAV7b s7b)
        {
            var index = s7b.GetBoxSlotFlags(box, slot);
            if (index.IsParty() >= 0)
                Type = StorageSlotType.Party;
        }
    }

    public StorageSlotType Type { get; private set; } = StorageSlotType.Box;

    public bool CanWriteTo(SaveFile sav) => sav.HasBox && !sav.IsBoxSlotLocked(Box, Slot);
    public WriteBlockedMessage CanWriteTo(SaveFile sav, PKM pk) => WriteBlockedMessage.None;

    public bool WriteTo(SaveFile sav, PKM pk, EntityImportSettings settings = default)
        => WriteTo(sav, pk, settings, out _);

    public bool WriteTo(SaveFile sav, PKM pk, EntityImportSettings settings, out EntityWriteChanges changes)
    {
        changes = sav.SetBoxSlotAtIndex(pk, Box, Slot, settings);
        return true;
    }

    public PKM Read(SaveFile sav) => sav.GetBoxSlotAtIndex(Box, Slot);

    public bool IsSameRawKind(ISlotInfo other) => other is SlotInfoBox;

    public bool TrySwapRaw(SaveFile sav, ISlotInfo other)
        => other is SlotInfoBox dst && sav.SwapBoxSlots(Box, Slot, dst.Box, dst.Slot);

    public bool TryCopyRawTo(SaveFile sav, ISlotInfo dest)
    {
        if (dest is not SlotInfoBox dst)
            return false;
        Span<byte> raw = stackalloc byte[sav.SIZE_BOXSLOT];
        sav.GetBoxSlotRaw(Box, Slot, raw);
        sav.SetBoxSlotRaw(raw, dst.Box, dst.Slot);
        return true;
    }

    public bool TryMoveOverwriteRaw(SaveFile sav, ISlotInfo dest)
    {
        if (!TryCopyRawTo(sav, dest))
            return false;
        sav.SetBoxSlotAtIndex(sav.BlankPKM, Box, Slot, EntityImportSettings.Verbatim);
        return true;
    }

    public ISlotInfo Refresh(SaveFile sav) => new SlotInfoBox(Box, Slot, sav);

    public SlotChangelog.ISlotReversion CreateReversion(SaveFile sav) => new SlotChangelog.BoxSlotReversion(this, sav);

    public SlotChangelog.ISlotReversion? CreateSwapReversion(SaveFile sav, ISlotInfo other)
        => other is SlotInfoBox dst ? new SlotChangelog.BoxSwapReversion(this, dst) : null;
}
