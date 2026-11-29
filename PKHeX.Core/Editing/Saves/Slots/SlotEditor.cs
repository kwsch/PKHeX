using System;
using System.Collections.Generic;
using System.Linq;

namespace PKHeX.Core;

/// <summary>
/// Facilitates interaction with a <see cref="SaveFile"/> or other data location's slot data.
/// </summary>
public sealed class SlotEditor<T>(SaveFile SAV)
{
    public readonly SlotChangelog Changelog = new(SAV);
    public readonly SlotPublisher<T> Publisher = new();

    private void NotifySlotChanged(ISlotInfo slot, SlotTouchType type, PKM pk) => Publisher.NotifySlotChanged(slot, type, pk);

    /// <summary>
    /// Notifies subscribers that a slot was modified externally.
    /// </summary>
    public void UpdateSlot(ISlotInfo slot)
    {
        var pk = slot.Read(SAV);
        NotifySlotChanged(slot, SlotTouchType.Set, pk);
    }

    /// <summary>
    /// Gets data from a slot.
    /// </summary>
    /// <param name="slot">Slot to retrieve from.</param>
    /// <returns>Operation succeeded or not via enum value.</returns>
    public PKM Get(ISlotInfo slot)
    {
        // Reading from a slot is always allowed.
        var pk = slot.Read(SAV);
        NotifySlotChanged(slot, SlotTouchType.Get, pk);
        return pk;
    }

    /// <summary>
    /// Sets data to a slot using the default import settings for <see cref="SlotTouchType.Set"/>,
    /// or <see cref="EntityImportSettings.Verbatim"/> for non-Set touch types.
    /// </summary>
    public SlotTouchResult Set(ISlotInfo slot, PKM pk, SlotTouchType type = SlotTouchType.Set)
    {
        var settings = type != SlotTouchType.Set ? EntityImportSettings.Verbatim : default;
        return Set(slot, pk, settings, out _, type);
    }

    /// <summary>
    /// Sets data to a slot using explicit <see cref="EntityImportSettings"/> (for example, <see cref="EntityImportSettings.Verbatim"/>).
    /// </summary>
    public SlotTouchResult Set(ISlotInfo slot, PKM pk, EntityImportSettings settings, SlotTouchType type = SlotTouchType.Set)
        => Set(slot, pk, settings, out _, type);

    /// <summary>
    /// Sets data to a slot using explicit <see cref="EntityImportSettings"/>, reporting automatic modifications in <paramref name="changes"/>.
    /// </summary>
    public SlotTouchResult Set(ISlotInfo slot, PKM pk, EntityImportSettings settings, out EntityWriteChanges changes, SlotTouchType type = SlotTouchType.Set)
    {
        changes = EntityWriteChanges.None;
        if (!slot.CanWriteTo(SAV))
            return SlotTouchResult.FailWrite;

        using var change = Changelog.Begin(slot);
        if (!slot.WriteTo(SAV, pk, settings, out changes))
            return SlotTouchResult.FailWrite;

        change.Commit();
        NotifySlotChanged(slot, type, pk);
        return SlotTouchResult.Success;
    }

    /// <summary>
    /// Deletes a slot.
    /// </summary>
    public SlotTouchResult Delete(ISlotInfo slot)
    {
        if (!slot.CanWriteTo(SAV))
            return SlotTouchResult.FailDelete;

        var pk = SAV.BlankPKM;
        using var change = Changelog.Begin(slot);
        if (!slot.WriteTo(SAV, pk, EntityImportSettings.Verbatim, out _))
            return SlotTouchResult.FailDelete;

        change.Commit();
        NotifySlotChanged(slot, SlotTouchType.Delete, pk);
        return SlotTouchResult.Success;
    }

    /// <summary>
    /// Swaps two slots as a single undoable operation.
    /// Same-kind slots are swapped verbatim at the raw byte level; cross-kind swaps apply
    /// <see cref="EntityImportSettings.SlotTransition"/> unless <paramref name="verbatim"/> is true.
    /// </summary>
    public SlotTouchResult Swap(ISlotInfo source, ISlotInfo dest, bool verbatim = false)
        => Swap(source, dest, out _, verbatim);

    /// <summary>
    /// Swaps two slots as a single undoable operation, reporting any automatic modifications in <paramref name="changes"/>.
    /// </summary>
    public SlotTouchResult Swap(ISlotInfo source, ISlotInfo dest, out EntityWriteChanges changes, bool verbatim = false)
    {
        changes = EntityWriteChanges.None;
        if (!source.CanWriteTo(SAV))
            return SlotTouchResult.FailSource;
        if (!dest.CanWriteTo(SAV))
            return SlotTouchResult.FailDestination;

        // Same-kind slots: lossless raw byte swap (polymorphically handled by ISlotInfo).
        if (source.IsSameRawKind(dest))
        {
            using var rawChange = Changelog.BeginSwap(source, dest);
            if (!source.TrySwapRaw(SAV, dest))
                return SlotTouchResult.FailDestination;

            rawChange.Commit();
            var updatedSrc = source.Refresh(SAV);
            var updatedDst = dest.Refresh(SAV);
            NotifySlotChanged(updatedSrc, SlotTouchType.Swap, updatedSrc.Read(SAV));
            NotifySlotChanged(updatedDst, SlotTouchType.Swap, updatedDst.Read(SAV));
            return SlotTouchResult.Success;
        }

        // Cross-kind swap/move (e.g. Party <-> Box): apply storage transition rules without Dex/Records/Handler pollution.
        var sourcePK = source.Read(SAV);
        var destPK = dest.Read(SAV);

        if (dest.CanWriteTo(SAV, sourcePK) != WriteBlockedMessage.None)
            return SlotTouchResult.FailDestination;
        if (source.CanWriteTo(SAV, destPK) != WriteBlockedMessage.None)
            return SlotTouchResult.FailSource;

        var settings = verbatim ? EntityImportSettings.Verbatim : EntityImportSettings.SlotTransition;

        using var change = Changelog.Begin(source, dest);

        var srcSettings = destPK.Species == 0 ? EntityImportSettings.Verbatim : settings;
        if (!source.WriteTo(SAV, destPK, srcSettings, out var srcChanges))
            return SlotTouchResult.FailSource;

        var dstSettings = sourcePK.Species == 0 ? EntityImportSettings.Verbatim : settings;
        if (!dest.WriteTo(SAV, sourcePK, dstSettings, out var dstChanges))
            return SlotTouchResult.FailDestination;

        changes = srcChanges | dstChanges;
        change.Commit();

        NotifySlotChanged(source, SlotTouchType.Swap, destPK);
        NotifySlotChanged(dest, SlotTouchType.Swap, sourcePK);
        return SlotTouchResult.Success;
    }

    /// <summary>
    /// Clones the contents of <paramref name="source"/> into <paramref name="dest"/> without modifying <paramref name="source"/>.
    /// Same-kind clones copy raw slot bytes verbatim; cross-kind clones apply <see cref="EntityImportSettings.SlotTransition"/> unless <paramref name="verbatim"/> is true.
    /// </summary>
    public SlotTouchResult Clone(ISlotInfo source, ISlotInfo dest, bool verbatim = false)
    {
        if (!dest.CanWriteTo(SAV))
            return SlotTouchResult.FailDestination;

        if (source.IsSameRawKind(dest))
        {
            using var rawChange = Changelog.Begin(dest);
            if (!source.TryCopyRawTo(SAV, dest))
                return SlotTouchResult.FailDestination;

            rawChange.Commit();
            var updatedDst = dest.Refresh(SAV);
            NotifySlotChanged(updatedDst, SlotTouchType.Set, updatedDst.Read(SAV));
            return SlotTouchResult.Success;
        }

        var pk = source.Read(SAV);
        if (dest.CanWriteTo(SAV, pk) != WriteBlockedMessage.None)
            return SlotTouchResult.FailDestination;

        var settings = verbatim ? EntityImportSettings.Verbatim : EntityImportSettings.SlotTransition;
        return Set(dest, pk, settings, SlotTouchType.Set);
    }

    /// <summary>
    /// Moves <paramref name="source"/> onto <paramref name="dest"/> (overwriting <paramref name="dest"/> and clearing <paramref name="source"/>)
    /// as a single undoable operation.
    /// </summary>
    public SlotTouchResult MoveOverwrite(ISlotInfo source, ISlotInfo dest, bool verbatim = false)
    {
        if (!source.CanWriteTo(SAV))
            return SlotTouchResult.FailSource;
        if (!dest.CanWriteTo(SAV))
            return SlotTouchResult.FailDestination;

        if (source.IsSameRawKind(dest))
        {
            using var rawChange = Changelog.Begin(source, dest);
            if (!source.TryMoveOverwriteRaw(SAV, dest))
                return SlotTouchResult.FailDestination;

            rawChange.Commit();
            var updatedSrc = source.Refresh(SAV);
            var updatedDst = dest.Refresh(SAV);
            NotifySlotChanged(updatedSrc, SlotTouchType.Delete, updatedSrc.Read(SAV));
            NotifySlotChanged(updatedDst, SlotTouchType.Swap, updatedDst.Read(SAV));
            return SlotTouchResult.Success;
        }

        var pk = source.Read(SAV);
        if (dest.CanWriteTo(SAV, pk) != WriteBlockedMessage.None)
            return SlotTouchResult.FailDestination;

        var settings = verbatim ? EntityImportSettings.Verbatim : EntityImportSettings.SlotTransition;
        var blankPK = SAV.BlankPKM;

        using var change = Changelog.Begin(source, dest);
        if (!source.WriteTo(SAV, blankPK, EntityImportSettings.Verbatim, out _))
            return SlotTouchResult.FailSource;
        if (!dest.WriteTo(SAV, pk, settings, out _))
            return SlotTouchResult.FailDestination;

        change.Commit();
        NotifySlotChanged(source, SlotTouchType.Delete, blankPK);
        NotifySlotChanged(dest, SlotTouchType.Set, pk);
        return SlotTouchResult.Success;
    }

    /// <summary>
    /// Performs a batch operation against multiple slots as one undoable operation.
    /// </summary>
    /// <param name="slots">Slots affected by the operation.</param>
    /// <param name="action">
    /// Action which performs the actual modifications. The slots have already
    /// been captured by the changelog when this action executes.
    /// </param>
    public bool Batch(IEnumerable<ISlotInfo> slots, Action<IReadOnlyList<ISlotInfo>> action)
    {
        var affected = slots.ToArray();

        if (affected.Length == 0)
            return false;

        foreach (var slot in affected)
        {
            if (!slot.CanWriteTo(SAV))
                return false;
        }

        using var change = Changelog.Begin(affected);

        action(affected);
        // Disposing `change` rolls back the captured state, even if the action throws.

        change.Commit();
        foreach (var slot in affected)
        {
            var pk = slot.Read(SAV);
            NotifySlotChanged(slot, SlotTouchType.Set, pk);
        }

        return true;
    }

    /// <summary>
    /// Undoes the last change and notifies every affected slot.
    /// </summary>
    public void Undo()
    {
        if (!Changelog.CanUndo)
            return;

        var slots = Changelog.Undo();

        foreach (var slot in slots)
        {
            var pk = slot.Read(SAV);
            NotifySlotChanged(slot, SlotTouchType.Undo, pk);
        }
    }

    /// <summary>
    /// Redoes the last undone change and notifies every affected slot.
    /// </summary>
    public void Redo()
    {
        if (!Changelog.CanRedo)
            return;

        var slots = Changelog.Redo();

        foreach (var slot in slots)
        {
            var pk = slot.Read(SAV);
            NotifySlotChanged(slot, SlotTouchType.Redo, pk);
        }
    }
}
