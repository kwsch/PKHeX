using System;

namespace PKHeX.Core;

/// <summary>
/// Party Data <see cref="ISlotInfo"/>
/// </summary>
public sealed record SlotInfoParty(int Slot) : ISlotInfo
{
    public int Slot { get; private set; } = Slot;
    public StorageSlotType Type => StorageSlotType.Party;
    public bool CanWriteTo(SaveFile sav) => sav.HasParty;

    public WriteBlockedMessage CanWriteTo(SaveFile sav, PKM pk) => pk.IsEgg && sav.IsPartyAllEggs(Slot)
        ? WriteBlockedMessage.InvalidPartyConfiguration
        : WriteBlockedMessage.None;

    public bool WriteTo(SaveFile sav, PKM pk, EntityImportSettings settings = default)
        => WriteTo(sav, pk, settings, out _);

    public bool WriteTo(SaveFile sav, PKM pk, EntityImportSettings settings, out EntityWriteChanges changes)
    {
        if (pk.Species == 0)
        {
            sav.DeletePartySlot(Slot);
            Slot = Math.Max(0, sav.PartyCount - 1);
            changes = EntityWriteChanges.None;
            return true;
        }
        Slot = Math.Min(Slot, sav.PartyCount); // realign if necessary
        changes = sav.SetPartySlotAtIndex(pk, Slot, settings);
        return true;
    }

    public PKM Read(SaveFile sav) => sav.GetPartySlotAtIndex(Slot);

    public bool IsSameRawKind(ISlotInfo other) => other is SlotInfoParty;

    public bool TrySwapRaw(SaveFile sav, ISlotInfo other)
    {
        if (other is not SlotInfoParty dst)
            return false;
        return dst.Slot < sav.PartyCount
            ? sav.SwapPartySlots(Slot, dst.Slot)
            : sav.MovePartySlot(Slot, dst.Slot);
    }

    public bool TryCopyRawTo(SaveFile sav, ISlotInfo dest)
    {
        if (dest is not SlotInfoParty dst || Slot >= sav.PartyCount)
            return false;

        var sourceEntity = Read(sav);
        if (dst.CanWriteTo(sav, sourceEntity) != WriteBlockedMessage.None)
            return false;

        int targetSlot = Math.Min(dst.Slot, sav.PartyCount);
        if (targetSlot >= 6)
            return false;

        Span<byte> raw = stackalloc byte[sav.SIZE_PARTYSLOT];
        sav.GetPartySlotRaw(Slot, raw);
        sav.SetPartySlotRaw(raw, targetSlot);
        dst.Slot = targetSlot;
        return true;
    }

    public bool TryMoveOverwriteRaw(SaveFile sav, ISlotInfo dest)
    {
        if (dest is not SlotInfoParty dst || Slot >= sav.PartyCount)
            return false;
        if (Slot == dst.Slot)
            return true;

        if (dst.Slot < sav.PartyCount)
        {
            if (dst.CanWriteTo(sav, Read(sav)) != WriteBlockedMessage.None)
                return false;

            Span<byte> raw = stackalloc byte[sav.SIZE_PARTYSLOT];
            sav.GetPartySlotRaw(Slot, raw);
            sav.SetPartySlotRaw(raw, dst.Slot, updatePartyCount: false);
            sav.DeletePartySlot(Slot);
            return true;
        }
        return sav.MovePartySlot(Slot, dst.Slot);
    }

    public SlotChangelog.ISlotReversion CreateReversion(SaveFile sav) => new SlotChangelog.PartySlotReversion(this, sav);
}
