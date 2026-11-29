using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using PKHeX.Core;
using PKHeX.Drawing.PokeSprite;

namespace PKHeX.WinForms.Controls;

/// <summary>
/// Orchestrates the movement of slots within the GUI.
/// </summary>
public sealed class SlotChangeManager(SAVEditor se) : IDisposable
{
    public readonly SAVEditor SE = se;
    public readonly SlotTrackerImage LastSlot = new();
    public PictureBox? Hovered { get; private set; }
    public readonly DragManager Drag = new();
    public SaveDataEditor<PictureBox> Env { get; set; } = null!;

    public readonly List<BoxEditor> Boxes = [];
    public readonly SlotHoverHandler Hover = new();

    public void Reset()
    {
        Drag.Initialize();
        LastSlot.Reset();
    }

    public void MouseEnter(object? sender, EventArgs e)
    {
        if (sender is not PictureBox pb)
            return;
        MouseRestart(pb);
    }

    public void MouseRestart()
    {
        if (Hovered is { } pb)
            MouseRestart(pb);
    }

    private void MouseRestart(PictureBox pb)
    {
        bool dataPresent = pb.Image is not null;
        if (dataPresent)
            Hover.Start(pb, LastSlot);
        Hovered = pb;
        pb.Cursor = dataPresent ? Cursors.Hand : Cursors.Default;
    }

    public void MouseLeave(object? sender, EventArgs e)
    {
        Hover.Stop();
        Hovered = null;
    }

    public void MouseClick(object? sender, MouseEventArgs e)
    {
        if (sender is null)
            return;
        if (!Drag.Info.IsDragDropInProgress)
            SE.ClickSlot(sender, e);
    }

    public void MouseUp(object? sender, MouseEventArgs e)
    {
        if (sender is null)
            return;
        if (e.Button == MouseButtons.Left)
            Drag.Info.IsLeftMouseDown = false;
        Drag.Info.Source = null;
    }

    public void MouseDown(object? sender, MouseEventArgs e)
    {
        if (sender is null)
            return;
        if (e.Button == MouseButtons.Left)
        {
            Drag.Info.IsLeftMouseDown = true;
            Drag.MouseDownPosition = Cursor.Position;
        }
    }

    public void QueryContinueDrag(object? sender, QueryContinueDragEventArgs e)
    {
        if (sender is null)
            return;
        if (e.Action != DragAction.Cancel && e.Action != DragAction.Drop)
            return;
        Drag.Info.IsLeftMouseDown = false;
        Drag.Info.IsDragDropInProgress = false;
    }

    public void DragEnter(object? sender, DragEventArgs e)
    {
        if (sender is not Control c)
            return;
        if ((e.AllowedEffect & DragDropEffects.Copy) != 0) // external file
            e.Effect = DragDropEffects.Copy;
        else if (e.Data is not null) // within
            e.Effect = DragDropEffects.Move;

        if (Drag.Info.IsDragDropInProgress)
            Drag.SetCursor(c, Drag.Info.Cursor);
    }

    private static SlotViewInfo<T> GetSlotInfo<T>(T pb) where T : Control
    {
        if (!WinFormsUtil.TryFindFirstControlOfType<ISlotViewer<T>>(pb, out var view))
            ArgumentNullException.ThrowIfNull(view);
        var src = view.GetSlotData(pb);
        return new SlotViewInfo<T>(src, view);
    }

    public void MouseMove(object? sender, MouseEventArgs e)
    {
        if (!Drag.CanStartDrag)
        {
            Hover.UpdateMousePosition(e.Location);
            return;
        }
        if (sender is not PictureBox pb)
            return;

        // Abort if there is no Pokémon in the given slot.
        if (pb.Image is null)
            return;
        bool encrypt = Control.ModifierKeys == Keys.Control;
        HandleMovePKM(pb, encrypt);
    }

    public void DragDrop(object? sender, DragEventArgs e)
    {
        if (sender is not PictureBox pb)
            return;
        var info = GetSlotInfo(pb);
        if (!info.CanWriteTo() || Drag.Info.Source?.CanWriteTo() == false)
        {
            WinFormsUtil.Asterisk();
            e.Effect = DragDropEffects.Copy;
            Drag.Reset();
            return;
        }

        var mod = SlotUtil.GetDropModifier();
        bool verbatim = SlotUtil.IsDropVerbatim();
        Drag.Info.Destination = info;
        HandleDropPKM(pb, e, mod, verbatim);
    }

    private void HandleMovePKM(PictureBox pb, bool encrypt)
    {
        // Create a temporary PKM file to perform a drag drop operation.

        // Set flag to prevent re-entering.
        Drag.Info.IsDragDropInProgress = true;

        // Prepare Data
        Drag.Info.Source = GetSlotInfo(pb);
        Drag.Info.Destination = null;

        // Make a new file name based off the PID
        string newfile = CreateDragDropPKM(pb, encrypt, out bool external);

        // drop finished, clean up
        Drag.Info.Source = null;
        Drag.Reset();
        Drag.ResetCursor(pb);

        // Browser apps need time to load data since the file isn't moved to a location on the user's local storage.
        // Tested 10ms -> too quick, 100ms was fine. 500ms should be safe?
        // Keep it to 20 seconds; Discord upload only stores the file path until you click Upload.
        int delay = external ? 20_000 : 0;
        DeleteAsync(newfile, delay);
        if (Drag.Info.IsDragParty)
            SE.SetParty();
    }

    private async void DeleteAsync(string path, int delay)
    {
        try
        {
            await Task.Delay(delay).ConfigureAwait(true);
            if (!File.Exists(path) || Drag.Info.CurrentPath == path)
                return;

            try { File.Delete(path); }
            catch (Exception ex) { Debug.WriteLine(ex.Message); }
        }
        catch
        {
            // Ignore.
        }
    }

    private string CreateDragDropPKM(PictureBox pb, bool encrypt, out bool external)
    {
        // Make File
        var pk = Drag.Info.Source!.ReadCurrent();
        string newfile = FileUtil.GetPKMTempFileName(pk, encrypt);
        try
        {
            pk.ForcePartyData();
            Span<byte> data = stackalloc byte[pk.SIZE_PARTY];
            if (!encrypt)
                pk.WriteDecryptedDataParty(data);
            else
                pk.WriteEncryptedDataParty(data);
            external = TryMakeDragDropPKM(pb, data, newfile);
        }
        // Tons of things can happen with drag & drop; don't try to handle things, just indicate failure.
        catch (Exception x)
        {
            WinFormsUtil.Error("Drag && Drop Error", x);
            external = false;
        }

        return newfile;
    }

    private bool TryMakeDragDropPKM(PictureBox pb, ReadOnlySpan<byte> data, string newfile)
    {
        var img = pb.Image as Bitmap;
        ArgumentNullException.ThrowIfNull(img);
        File.WriteAllBytes(newfile, data);

        Drag.SetOwnedCursor(pb, img);
        Hover.Stop();
        pb.Image = null;
        pb.BackgroundImage = SpriteUtil.Spriter.Drag;

        // Thread Blocks on DoDragDrop
        Drag.Info.CurrentPath = newfile;
        var result = pb.DoDragDrop(new DataObject(DataFormats.FileDrop, new[] { newfile }), DragDropEffects.Copy);
        var external = Drag.Info.Destination is null || result != DragDropEffects.Link;
        if (external || Drag.Info.IsDragSameLocation) // not dropped to another box slot, restore img
        {
            pb.Image = img;
            pb.BackgroundImage = LastSlot.OriginalBackground;
            Drag.ResetCursor(pb);
            return external;
        }

        if (result == DragDropEffects.Copy) // viewed in tabs or cloned
        {
            if (Drag.Info.Destination is null) // apply 'view' highlight
                Env.Slots.Get(Drag.Info.Source!.Slot);
            return false;
        }
        return true;
    }

    private void HandleDropPKM(PictureBox pb, DragEventArgs? e, DropModifier mod, bool verbatim)
    {
        if (e?.Data?.GetData(DataFormats.FileDrop) is not string[] {Length: not 0} files)
        {
            Drag.Reset();
            return;
        }

        if (Directory.Exists(files[0])) // folder
        {
            SE.LoadBoxes(out _, files[0]);
            Drag.Reset();
            return;
        }

        e.Effect = mod == DropModifier.Clone ? DragDropEffects.Copy : DragDropEffects.Link;

        // file
        if (Drag.Info.IsDragSameLocation)
        {
            e.Effect = DragDropEffects.Link;
            return;
        }

        var dest = Drag.Info.Destination;

        if (Drag.Info.Source is null) // external source
        {
            bool badDest = !dest!.CanWriteTo();
            if (!TryLoadFiles(files, e, badDest, verbatim))
                WinFormsUtil.Alert(MessageStrings.MsgSaveSlotBadData);
        }
        else if (!TrySetPKMDestination(pb, mod, verbatim))
        {
            e.Effect = DragDropEffects.None;
            WinFormsUtil.Alert(MessageStrings.MsgSaveSlotEmpty);
        }
        Drag.Reset();
    }

    /// <summary>
    /// Tries to load the input <see cref="files"/>
    /// </summary>
    /// <param name="files">Files to load</param>
    /// <param name="e">Args</param>
    /// <param name="badDest">Destination slot disallows eggs/blanks</param>
    /// <param name="verbatim">When true, writes the loaded entity verbatim without adaptation or slot conditioning.</param>
    /// <returns>True if loaded</returns>
    private bool TryLoadFiles(ReadOnlySpan<string> files, DragEventArgs e, bool badDest, bool verbatim)
    {
        if (files.Length == 0)
            return false;

        var sav = Drag.Info.Destination!.View.SAV;
        var path = files[0];
        var temp = FileUtil.GetSingleFromPath(path, sav);
        if (temp is null)
        {
            Drag.RequestDD(this, e); // pass through
            return true; // treat as handled
        }

        var pk = EntityConverter.ConvertToType(temp, sav.PKMType, out var result);
        if (pk is null)
        {
            var c = result.GetDisplayString(temp, sav.PKMType);
            WinFormsUtil.Error(c);
            Debug.WriteLine(c);
            return false;
        }

        if (badDest && (pk.Species == 0 || pk.IsEgg))
            return false;

        if (sav is ILangDeviantSave il && !EntityConverter.IsCompatibleGB(temp, il.Japanese, pk.Japanese))
        {
            var str = EntityConverterResult.IncompatibleLanguageGB.GetIncompatibleGBMessage(pk, il.Japanese);
            WinFormsUtil.Error(str);
            Debug.WriteLine(str);
            return false;
        }

        var errata = sav.EvaluateCompatibility(pk);
        if (errata.Count > 0)
        {
            string concat = string.Join(Environment.NewLine, errata);
            if (DialogResult.Yes != WinFormsUtil.Prompt(MessageBoxButtons.YesNo, concat, MessageStrings.MsgContinue))
            {
                Debug.WriteLine(result.GetDisplayString(temp, sav.PKMType));
                Debug.WriteLine(concat);
                return false;
            }
        }

        var settings = verbatim ? EntityImportSettings.Verbatim : default;
        Env.Slots.Set(Drag.Info.Destination!.Slot, pk, settings);
        SE.UpdateUndoRedo();
        Debug.WriteLine(result.GetDisplayString(temp, sav.PKMType));
        return true;
    }

    private bool TrySetPKMDestination(PictureBox pb, DropModifier mod, bool verbatim)
    {
        var info = Drag.Info;
        var source = info.Source!;
        var dest = info.Destination!;

        // Route all in-save drag/drop through atomic SlotEditor operations:
        // - Same-kind swaps/clones operate on raw slot bytes (lossless, zero entity updates).
        // - Cross-kind moves (e.g. Party <-> Box) apply SlotTransition unless verbatim is requested.
        var result = mod switch
        {
            DropModifier.Clone => Env.Slots.Clone(source.Slot, dest.Slot, verbatim),
            DropModifier.Overwrite => Env.Slots.MoveOverwrite(source.Slot, dest.Slot, verbatim),
            _ => Env.Slots.Swap(source.Slot, dest.Slot, verbatim),
        };

        Drag.ResetCursor(pb);
        if (result != SlotTouchResult.Success)
            return false;

        SE.UpdateUndoRedo();
        return true;
    }

    // Utility
    public void SwapBoxes(int index, int other, SaveFile SAV)
    {
        if (index == other)
            return;
        SAV.SwapBox(index, other);
        UpdateBoxViewAtBoxIndexes(index, other);
    }

    public void Dispose()
    {
        Drag.Dispose();
        Hover.Dispose();
        SE.Dispose();
        LastSlot.OriginalBackground?.Dispose();
        LastSlot.CurrentBackground?.Dispose();
    }

    private void UpdateBoxViewAtBoxIndexes(params ReadOnlySpan<int> boxIndexes)
    {
        foreach (var box in Boxes)
        {
            var current = box.CurrentBox;
            if (!boxIndexes.Contains(current))
                continue;
            box.ResetSlots();
            box.ResetBoxNames(current);
        }
    }
}
