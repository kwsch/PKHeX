using System;
using System.Drawing;
using System.Windows.Forms;
using PKHeX.Core;
using PKHeX.Drawing.PokeSprite;

namespace PKHeX.WinForms.Controls;

/// <summary>
/// Utility logic for drawing individual Slot views that represent underlying <see cref="PKM"/> data.
/// </summary>
public static class SlotUtil
{
    /// <summary>
    /// Gets the background image for a slot based on the provided <see cref="type"/>.
    /// </summary>
    public static Bitmap? GetTouchTypeBackground(SlotTouchType type) => type switch
    {
        SlotTouchType.None => null,
        SlotTouchType.Get => SpriteUtil.Spriter.View,
        SlotTouchType.Set => SpriteUtil.Spriter.Set,
        SlotTouchType.Delete => SpriteUtil.Spriter.Delete,
        SlotTouchType.Swap => SpriteUtil.Spriter.Set,
        SlotTouchType.Undo => SpriteUtil.Spriter.Delete,
        SlotTouchType.Redo => SpriteUtil.Spriter.Set,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
    };

    /// <summary>
    /// Gets the type of action that should be performed for a Drag &amp; Drop request.
    /// </summary>
    /// <remarks>
    /// <see cref="Keys.Control"/> may be combined with any modifier to force a verbatim (raw) drop.
    /// </remarks>
    public static DropModifier GetDropModifier()
    {
        var keys = Control.ModifierKeys;
        if ((keys & Keys.Shift) != 0)
            return DropModifier.Clone;
        if ((keys & Keys.Alt) != 0)
            return DropModifier.Overwrite;
        return DropModifier.None;
    }

    /// <summary>
    /// Indicates whether the user is holding <see cref="Keys.Control"/> on drop to force a verbatim (unmodified) write.
    /// </summary>
    public static bool IsDropVerbatim() => (Control.ModifierKeys & Keys.Control) != 0;

    public static readonly Color GoodDataColor = Color.Transparent;
    public static Color BadDataColor => WinFormsUtil.ColorWarn;

    /// <summary>
    /// Refreshes a <see cref="PictureBox"/> with the appropriate display content.
    /// </summary>
    public static void UpdateSlot(PictureBox pb, ISlotInfo info, PKM pk, SaveFile sav, SlotVisibilityType flags, SlotTouchType t = SlotTouchType.None)
    {
        pb.BackgroundImage = GetTouchTypeBackground(t);
        if (pk.Species == 0) // Nothing in slot
        {
            pb.Image = null;
            pb.BackColor = GoodDataColor;
            pb.AccessibleDescription = null;
            return;
        }
        if (!pk.Valid) // Invalid
        {
            // Bad Egg present in slot.
            pb.Image = null;
            pb.BackColor = BadDataColor;
            pb.AccessibleDescription = null;
            return;
        }

        pb.Image = GetImage(info, pk, sav, flags);
        pb.BackColor = GoodDataColor;

        // Get an accessible description for the slot (for screen readers)
        var x = Main.Settings;
        var programLanguage = Language.GetLanguageValue(x.Startup.Language);
        var cfg = x.BattleTemplate;
        var settings = cfg.Hover.GetSettings(programLanguage, pk.Context);
        pb.AccessibleDescription = ShowdownParsing.GetLocalizedPreviewText(pk, settings);
    }

    private static Bitmap GetImage(ISlotInfo info, PKM pk, SaveFile sav, SlotVisibilityType flags) => info switch
    {
        SlotInfoBox b => pk.Sprite(sav, b.Box, b.Slot, flags, b.Type),
        SlotInfoParty ps => pk.Sprite(sav, -1, ps.Slot, flags, ps.Type),
        _ => pk.Sprite(sav, -1, -1, flags, info.Type),
    };
}
