using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PKHeX.Core;

namespace PKHeX.WinForms;

public partial class SAV_HallOfFame : Form
{
    private readonly IHallOfFameAdapter Adapter;
    private readonly PKM? ActivePKM;
    private readonly IReadOnlyList<string> GenderSymbols = Main.GenderSymbols;
    private readonly HallOfFameSlotData SlotData = new();

    private int EntryIndex = -1;
    private int Slot = -1;
    private bool LoadingFields;

    public SAV_HallOfFame(SaveFile sav, IPKMView? editor = null)
    {
        Adapter = IHallOfFameAdapter.Create(sav);
        var pk = editor is { EditsComplete: true } ? editor.PreparePKM(false) : editor?.Data;
        ActivePKM = pk is { Species: > 0, IsEgg: false } && pk.Species <= Adapter.SAV.MaxSpeciesID ? pk : null;
        InitializeComponent();
        WinFormsUtil.TranslateInterface(this, Main.CurrentLanguage);
        ConfigureForGeneration();
        SetupDataSources();

        if (Adapter.HasTotalClears)
        {
            LoadingFields = true;
            NUD_TotalClears.Value = Math.Clamp(Adapter.TotalClears, 0u, Adapter.MaxTotalClears);
            LoadingFields = false;
        }

        if (LB_DataEntry.Items.Count > 0)
            LB_DataEntry.SelectedIndex = 0;
    }

    private void ConfigureForGeneration()
    {
        // Meta rows (middle column)
        L_TotalClears.Visible = NUD_TotalClears.Visible = Adapter.HasTotalClears;
        if (Adapter.HasTotalClears)
            NUD_TotalClears.Maximum = Adapter.MaxTotalClears;

        P_EntryNumLabel.Visible = NUD_EntryNumber.Visible = Adapter.HasEntryNumber;
        L_WinCount.Visible = Adapter.HasEntryNumber && Adapter.IsWinCountLabel;
        L_Victory.Visible = Adapter.HasEntryNumber && !Adapter.IsWinCountLabel;
        if (Adapter.HasEntryNumber)
            NUD_EntryNumber.Maximum = Adapter.MaxEntryNumber;

        L_Date.Visible = CAL_Date.Visible = Adapter.HasDate;
        TLP_Meta.Visible = Adapter.HasTotalClears || Adapter.HasEntryNumber || Adapter.HasDate;

        // Action buttons
        B_SetParty.Visible = Adapter.CanRegisterParty;
        B_ClearAll.Visible = Adapter.CanClearAll;
        B_DumpTeam.Visible = Adapter.HasShowdownExport;
        B_DumpPKM.Visible = Adapter.HasShowdownExport;

        // Slot fields (right column)
        Label_Gender.Visible = Adapter.HasGender;
        CB_Species.Width = Adapter.HasGender ? 138 : 162;

        L_Form.Visible = CB_Form.Visible = Adapter.HasForm;
        L_HeldItem.Visible = CB_HeldItem.Visible = Adapter.HasHeldItem;

        CHK_Nicknamed.Visible = Adapter.HasNicknamedFlag;
        L_Nickname.Visible = !Adapter.HasNicknamedFlag;
        TB_Nickname.MaxLength = Adapter.MaxNicknameLength;
        TB_Nickname.DisplayContext = Adapter.SAV.Context;
        if (!Main.Unicode)
            TB_Nickname.DisableInGameFont = true;

        L_OT.Visible = P_OT.Visible = Adapter.HasOT;
        if (Adapter.HasOT)
        {
            TB_OT.MaxLength = Adapter.MaxOTLength;
            TB_OT.DisplayContext = Adapter.SAV.Context;
            if (!Main.Unicode)
                TB_OT.DisableInGameFont = true;
            Label_OTGender.Visible = Adapter.HasOTGender;
            TB_OT.Width = Adapter.HasOTGender ? 138 : 162;
        }

        bool hasHexId = Adapter.HasDV16 || Adapter.HasPID || Adapter.HasEC;
        P_IdLabel.Visible = P_IdShiny.Visible = hasHexId || Adapter.HasShiny;
        TB_HexId.Visible = hasHexId;
        L_DV16.Visible = Adapter.HasDV16;
        L_PID.Visible = Adapter.HasPID;
        L_EC.Visible = Adapter.HasEC;
        if (hasHexId)
            TB_HexId.MaxLength = Adapter.HasDV16 ? 4 : 8;

        CHK_Shiny.Visible = Adapter.HasShiny;
        CHK_Shiny.Enabled = Adapter.IsShinyEditable;

        bool hasAnyTid = Adapter.HasTID || Adapter.HasSID;
        P_TidLabel.Visible = P_TidSid.Visible = hasAnyTid;
        L_TID.Visible = Adapter.HasTID && !Adapter.HasSID;
        L_TIDSID.Visible = Adapter.HasTID && Adapter.HasSID;
        TB_TID.Visible = Adapter.HasTID;
        L_SIDSlash.Visible = TB_SID.Visible = Adapter.HasSID;

        GB_Moves.Visible = Adapter.HasMoves;

        // Calculate optimal height for this generation (reserve space for Form row when HasForm).
        TLP_Fields.PerformLayout();
        P_TopFields.PerformLayout();
        TLP_Entry.PerformLayout();
        TLP_Meta.PerformLayout();
        FLP_Actions.PerformLayout();

        int topHeight = Math.Max(P_TopFields.MinimumSize.Height, P_TopFields.PreferredSize.Height);
        int movesHeight = Adapter.HasMoves ? GB_Moves.Height + 10 : 0;
        int targetGbHeight = Math.Max(250, 24 + topHeight + movesHeight + P_SlotButtons.Height + 12);
        int targetClientHeight = 10 + targetGbHeight + 8 + B_Close.Height + 10;
        ClientSize = new Size(ClientSize.Width, targetClientHeight);
    }

    private void SetupDataSources()
    {
        var filtered = GameInfo.FilteredSources;
        CB_Species.InitializeBinding();
        CB_Species.DataSource = new BindingSource(filtered.Species, string.Empty);

        if (Adapter.HasHeldItem)
        {
            CB_HeldItem.InitializeBinding();
            CB_HeldItem.DataSource = new BindingSource(filtered.Items, string.Empty);
        }

        if (Adapter.HasMoves)
        {
            var moves = filtered.Moves;
            CB_Move1.InitializeBinding();
            CB_Move2.InitializeBinding();
            CB_Move3.InitializeBinding();
            CB_Move4.InitializeBinding();
            CB_Move1.DataSource = new BindingSource(moves, string.Empty);
            CB_Move2.DataSource = new BindingSource(moves, string.Empty);
            CB_Move3.DataSource = new BindingSource(moves, string.Empty);
            CB_Move4.DataSource = new BindingSource(moves, string.Empty);
        }

        LB_DataEntry.BeginUpdate();
        for (int i = 0; i < Adapter.EntryCount; i++)
            LB_DataEntry.Items.Add(Adapter.GetEntryLabel(i));
        LB_DataEntry.EndUpdate();
    }

    private void ResetListBox()
    {
        bool prev = LoadingFields;
        LoadingFields = true;
        for (int i = 0; i < Adapter.EntryCount; i++)
            LB_DataEntry.Items[i] = Adapter.GetEntryLabel(i);
        LoadingFields = prev;
    }

    private void ResetListBox(int index)
    {
        if ((uint)index >= (uint)LB_DataEntry.Items.Count)
            return;
        bool prev = LoadingFields;
        LoadingFields = true;
        LB_DataEntry.Items[index] = Adapter.GetEntryLabel(index);
        LoadingFields = prev;
    }

    private void DisplayEntry(object? sender, EventArgs e)
    {
        if (LoadingFields)
            return;

        int index = LB_DataEntry.SelectedIndex;
        if (index < 0)
            return;

        SaveCurrent();

        EntryIndex = index;
        Slot = (int)NUP_PartyIndex.Value - 1;
        bool editable = Adapter.IsEntryEditable(index);
        GB_Entry.Enabled = editable;
        B_Delete.Enabled = Adapter.CanDeleteEntry(index);
        B_ClearSlot.Enabled = editable && Adapter.CanClearSlot(index, Slot);
        B_ImportPKM.Enabled = editable && ActivePKM is not null;

        if (Adapter.HasEntryNumber)
        {
            NUD_EntryNumber.Enabled = editable;
            LoadingFields = true;
            NUD_EntryNumber.Value = editable ? Math.Clamp(Adapter.GetEntryNumber(index), 0u, Adapter.MaxEntryNumber) : 0;
            LoadingFields = false;
        }

        if (Adapter.HasDate)
        {
            CAL_Date.Enabled = editable;
            LoadingFields = true;
            CAL_Date.Value = editable ? Adapter.GetEntryDate(index) : new DateTime(2000, 1, 1);
            LoadingFields = false;
        }

        if (editable)
            LoadSlot(index, Slot);
        else
            ClearFields();

        UpdateSummary(index);
        UpdateExportButtons();
    }

    private void NUP_PartyIndex_ValueChanged(object? sender, EventArgs e)
    {
        if (LoadingFields || EntryIndex < 0)
            return;

        SaveCurrent();
        Slot = (int)NUP_PartyIndex.Value - 1;
        bool editable = Adapter.IsEntryEditable(EntryIndex);
        B_ClearSlot.Enabled = editable && Adapter.CanClearSlot(EntryIndex, Slot);

        if (editable)
            LoadSlot(EntryIndex, Slot);
        else
            ClearFields();

        UpdateExportButtons();
    }

    private void ClearFields()
    {
        LoadingFields = true;
        CB_Species.SelectedValue = 0;
        SetForms(0);
        if (Adapter.HasGender)
            Label_Gender.Text = GenderSymbols[2];
        NUD_Level.Value = 0;
        if (Adapter.HasHeldItem)
            CB_HeldItem.SelectedValue = 0;
        TB_Nickname.Text = string.Empty;
        TB_Nickname.ReadOnly = Adapter.HasNicknamedFlag;
        if (Adapter.HasNicknamedFlag)
            CHK_Nicknamed.Checked = false;
        if (Adapter.HasOT)
        {
            TB_OT.Text = string.Empty;
            if (Adapter.HasOTGender)
                Label_OTGender.Text = GenderSymbols[0];
        }
        TB_HexId.Text = Adapter.HasDV16 ? "0000" : "00000000";
        TB_TID.Text = "00000";
        TB_SID.Text = "00000";
        CHK_Shiny.Checked = false;
        if (Adapter.HasMoves)
        {
            CB_Move1.SelectedValue = 0;
            CB_Move2.SelectedValue = 0;
            CB_Move3.SelectedValue = 0;
            CB_Move4.SelectedValue = 0;
        }
        PB_Sprite.Image = null;
        LoadingFields = false;
    }

    private void LoadSlot(int entry, int slot)
    {
        Adapter.LoadSlot(entry, slot, SlotData);
        LoadingFields = true;
        CB_Species.SelectedValue = (int)SlotData.Species;
        SetForms(SlotData.Species);
        if (Adapter.HasForm)
            CB_Form.SelectedIndex = SlotData.Form < CB_Form.Items.Count ? SlotData.Form : 0;
        if (Adapter.HasGender)
            Label_Gender.Text = GenderSymbols[Math.Min(SlotData.Gender, (byte)2)];
        NUD_Level.Value = Math.Clamp(SlotData.Level, (byte)0, (byte)100);
        if (Adapter.HasHeldItem)
            CB_HeldItem.SelectedValue = (int)SlotData.HeldItem;

        TB_Nickname.Text = SlotData.Nickname;
        if (Adapter.HasNicknamedFlag)
        {
            CHK_Nicknamed.Checked = SlotData.IsNicknamed;
            TB_Nickname.ReadOnly = !SlotData.IsNicknamed;
        }
        else
        {
            TB_Nickname.ReadOnly = false;
        }

        if (Adapter.HasOT)
        {
            TB_OT.Text = SlotData.OriginalTrainerName;
            if (Adapter.HasOTGender)
                Label_OTGender.Text = GenderSymbols[Math.Min(SlotData.OriginalTrainerGender, (byte)1)];
        }

        if (Adapter.HasDV16)
            TB_HexId.Text = (SlotData.HexId & 0xFFFF).ToString("X4");
        else if (Adapter.HasPID || Adapter.HasEC)
            TB_HexId.Text = SlotData.HexId.ToString("X8");

        if (Adapter.HasTID)
            TB_TID.Text = SlotData.TID16.ToString("00000");
        if (Adapter.HasSID)
            TB_SID.Text = SlotData.SID16.ToString("00000");
        if (Adapter.HasShiny)
            CHK_Shiny.Checked = SlotData.IsShiny;

        if (Adapter.HasMoves)
        {
            CB_Move1.SelectedValue = (int)SlotData.Move1;
            CB_Move2.SelectedValue = (int)SlotData.Move2;
            CB_Move3.SelectedValue = (int)SlotData.Move3;
            CB_Move4.SelectedValue = (int)SlotData.Move4;
        }

        PB_Sprite.Image = Adapter.GetSprite(entry, slot);
        LoadingFields = false;
    }

    private void SaveCurrent()
    {
        if (!Adapter.IsEntryEditable(EntryIndex) || Slot < 0)
            return;

        if (Adapter.HasEntryNumber)
            Adapter.SetEntryNumber(EntryIndex, (uint)NUD_EntryNumber.Value);
        if (Adapter.HasDate)
            Adapter.SetEntryDate(EntryIndex, CAL_Date.Value);

        SlotData.Species = (ushort)Math.Max(0, WinFormsUtil.GetIndex(CB_Species));
        SlotData.Form = Adapter.HasForm ? (byte)Math.Max(0, CB_Form.SelectedIndex) : (byte)0;
        SlotData.Gender = Adapter.HasGender ? (byte)(EntityGender.GetFromString(Label_Gender.Text) & 0x3) : (byte)0;
        SlotData.Level = (byte)NUD_Level.Value;
        SlotData.HeldItem = Adapter.HasHeldItem ? (ushort)Math.Max(0, WinFormsUtil.GetIndex(CB_HeldItem)) : (ushort)0;
        SlotData.HexId = (Adapter.HasDV16 || Adapter.HasPID || Adapter.HasEC) ? Util.GetHexValue(TB_HexId.Text) : 0u;
        SlotData.TID16 = Adapter.HasTID ? (ushort)Math.Clamp(Util.ToUInt32(TB_TID.Text), 0, ushort.MaxValue) : (ushort)0;
        SlotData.SID16 = Adapter.HasSID ? (ushort)Math.Clamp(Util.ToUInt32(TB_SID.Text), 0, ushort.MaxValue) : (ushort)0;
        SlotData.IsShiny = Adapter.HasShiny && CHK_Shiny.Checked;
        SlotData.IsNicknamed = Adapter.HasNicknamedFlag && CHK_Nicknamed.Checked;
        SlotData.Nickname = TB_Nickname.Text;
        SlotData.OriginalTrainerName = Adapter.HasOT ? TB_OT.Text : string.Empty;
        SlotData.OriginalTrainerGender = Adapter.HasOTGender ? (byte)(EntityGender.GetFromString(Label_OTGender.Text) & 1) : (byte)0;
        if (Adapter.HasMoves)
        {
            SlotData.Move1 = (ushort)Math.Max(0, WinFormsUtil.GetIndex(CB_Move1));
            SlotData.Move2 = (ushort)Math.Max(0, WinFormsUtil.GetIndex(CB_Move2));
            SlotData.Move3 = (ushort)Math.Max(0, WinFormsUtil.GetIndex(CB_Move3));
            SlotData.Move4 = (ushort)Math.Max(0, WinFormsUtil.GetIndex(CB_Move4));
        }

        Adapter.SaveSlot(EntryIndex, Slot, SlotData);
    }

    private void SetForms(ushort species)
    {
        if (!Adapter.HasForm)
        {
            CB_Form.Enabled = CB_Form.Visible = L_Form.Visible = false;
            return;
        }

        var pi = Adapter.SAV.Personal[species];
        bool hasForms = FormInfo.HasFormSelection(pi, species, Adapter.SAV.Generation);
        CB_Form.Enabled = CB_Form.Visible = L_Form.Visible = hasForms;

        CB_Form.InitializeBinding();
        CB_Form.DataSource = FormConverter.GetFormList(species, GameInfo.Strings.types, GameInfo.Strings.forms, GenderSymbols, Adapter.SAV.Context);
    }

    private void UpdateSummary(int index)
    {
        if (index < 0)
            return;
        ResetListBox(index);
        RTB_Team.Text = Adapter.GetEntrySummary(index);
    }

    private void UpdateExportButtons()
    {
        if (!Adapter.HasShowdownExport || !Adapter.IsEntryEditable(EntryIndex) || Slot < 0)
        {
            B_DumpPKM.Enabled = B_DumpTeam.Enabled = false;
            return;
        }

        B_DumpPKM.Enabled = Adapter.HasEntity(EntryIndex, Slot);
        B_DumpTeam.Enabled = Adapter.HasAnyEntity(EntryIndex);
    }

    private void FieldChanged(object? sender, EventArgs e)
    {
        if (LoadingFields || !Adapter.IsEntryEditable(EntryIndex) || Slot < 0)
            return;

        if (sender == CB_Species)
        {
            var species = (ushort)Math.Max(0, WinFormsUtil.GetIndex(CB_Species));
            LoadingFields = true;
            SetForms(species);
            if (Adapter.HasGender)
            {
                var pi = Adapter.SAV.Personal[species];
                if (!pi.IsDualGender)
                    Label_Gender.Text = GenderSymbols[pi.FixedGender()];
            }
            if (Adapter.HasNicknamedFlag && !CHK_Nicknamed.Checked)
            {
                TB_Nickname.Text = species == 0 || species > Adapter.SAV.MaxSpeciesID
                    ? string.Empty
                    : SpeciesName.GetSpeciesNameGeneration(species, Adapter.SAV.Language, Adapter.SAV.Generation);
            }
            LoadingFields = false;
        }

        SaveCurrent();

        if (sender == TB_Nickname && Adapter.HasNicknamedFlag && !Adapter.IsShinyEditable)
        {
            var species = (ushort)Math.Max(0, WinFormsUtil.GetIndex(CB_Species));
            LoadingFields = true;
            bool isNick = species != 0 && !Adapter.IsDefaultNickname(species, TB_Nickname.Text);
            CHK_Nicknamed.Checked = isNick;
            TB_Nickname.ReadOnly = !isNick;
            LoadingFields = false;
        }

        if (Adapter.HasShiny && !Adapter.IsShinyEditable)
        {
            Adapter.LoadSlot(EntryIndex, Slot, SlotData);
            LoadingFields = true;
            CHK_Shiny.Checked = SlotData.IsShiny;
            LoadingFields = false;
        }

        if (Adapter.HasEntryNumber && Adapter.IsWinCountLabel)
        {
            LoadingFields = true;
            NUD_EntryNumber.Value = Math.Clamp(Adapter.GetEntryNumber(EntryIndex), 0u, Adapter.MaxEntryNumber);
            LoadingFields = false;
        }

        PB_Sprite.Image = Adapter.GetSprite(EntryIndex, Slot);
        UpdateSummary(EntryIndex);
        UpdateExportButtons();
    }

    private void UpdateNickname(object? sender, EventArgs e)
    {
        if (LoadingFields || !Adapter.HasNicknamedFlag || !Adapter.IsEntryEditable(EntryIndex) || Slot < 0)
            return;

        if (!CHK_Nicknamed.Checked)
        {
            var species = (ushort)Math.Max(0, WinFormsUtil.GetIndex(CB_Species));
            bool isNone = species == 0 || species > Adapter.SAV.MaxSpeciesID;
            var name = isNone ? string.Empty : SpeciesName.GetSpeciesNameGeneration(species, Adapter.SAV.Language, Adapter.SAV.Generation);
            LoadingFields = true;
            TB_Nickname.Text = name;
            LoadingFields = false;
        }

        TB_Nickname.ReadOnly = !CHK_Nicknamed.Checked;
        SaveCurrent();
        UpdateSummary(EntryIndex);
    }

    private void UpdateGender(object? sender, EventArgs e)
    {
        if (LoadingFields || !Adapter.HasGender || !Adapter.IsEntryEditable(EntryIndex))
            return;

        var species = (ushort)Math.Max(0, WinFormsUtil.GetIndex(CB_Species));
        var pi = Adapter.SAV.Personal[species];
        if (pi.IsDualGender)
        {
            var fg = EntityGender.GetFromString(Label_Gender.Text);
            Label_Gender.Text = GenderSymbols[(fg ^ 1) & 1];
        }
        else
        {
            Label_Gender.Text = GenderSymbols[pi.FixedGender()];
            return;
        }

        if (Adapter.HasForm)
        {
            var g = EntityGender.GetFromString(CB_Form.Text);
            if (g == 0 && Label_Gender.Text != GenderSymbols[0] && CB_Form.Items.Count > 1)
                CB_Form.SelectedIndex = 1;
            else if (g == 1 && Label_Gender.Text != GenderSymbols[1] && CB_Form.Items.Count > 0)
                CB_Form.SelectedIndex = 0;

            if (species == (int)Species.Pyroar)
            {
                var pyroarForm = EntityGender.GetFromString(Label_Gender.Text);
                if (pyroarForm < CB_Form.Items.Count)
                    CB_Form.SelectedIndex = pyroarForm;
            }
        }

        FieldChanged(sender, e);
    }

    private void UpdateOTGender(object? sender, EventArgs e)
    {
        if (LoadingFields || !Adapter.HasOTGender || !Adapter.IsEntryEditable(EntryIndex))
            return;

        var g = EntityGender.GetFromString(Label_OTGender.Text);
        Label_OTGender.Text = GenderSymbols[(g ^ 1) & 1];
        FieldChanged(sender, e);
    }

    private void NUD_TotalClears_ValueChanged(object? sender, EventArgs e)
    {
        if (LoadingFields || !Adapter.HasTotalClears)
            return;

        Adapter.TotalClears = (uint)NUD_TotalClears.Value;
        ResetListBox();
        DisplayEntry(sender, e);
    }

    private void NUD_EntryNumber_ValueChanged(object? sender, EventArgs e)
    {
        if (LoadingFields || !Adapter.HasEntryNumber || !Adapter.IsEntryEditable(EntryIndex))
            return;

        Adapter.SetEntryNumber(EntryIndex, (uint)NUD_EntryNumber.Value);
        UpdateSummary(EntryIndex);
    }

    private void CAL_Date_ValueChanged(object? sender, EventArgs e)
    {
        if (LoadingFields || !Adapter.HasDate || !Adapter.IsEntryEditable(EntryIndex))
            return;

        Adapter.SetEntryDate(EntryIndex, CAL_Date.Value);
        UpdateSummary(EntryIndex);
    }

    private void ClickNicknameTrash(object? sender, MouseEventArgs e)
    {
        if (sender is not TextBox tb || !Adapter.IsEntryEditable(EntryIndex) || Slot < 0 || ModifierKeys != Keys.Control)
            return;
        Adapter.OpenNicknameTrash(tb, EntryIndex, Slot);
    }

    private void ClickOTTrash(object? sender, MouseEventArgs e)
    {
        if (sender is not TextBox tb || !Adapter.HasOT || !Adapter.IsEntryEditable(EntryIndex) || Slot < 0 || ModifierKeys != Keys.Control)
            return;
        Adapter.OpenOTTrash(tb, EntryIndex, Slot);
    }

    private void B_ClearSlot_Click(object? sender, EventArgs e)
    {
        if (!Adapter.IsEntryEditable(EntryIndex) || Slot < 0 || !Adapter.CanClearSlot(EntryIndex, Slot))
            return;
        Adapter.ClearSlot(EntryIndex, Slot);
        LoadSlot(EntryIndex, Slot);
        UpdateSummary(EntryIndex);
        UpdateExportButtons();
    }

    private void B_ImportPKM_Click(object? sender, EventArgs e)
    {
        if (ActivePKM is null || !Adapter.IsEntryEditable(EntryIndex) || Slot < 0)
            return;

        Adapter.ImportPKM(EntryIndex, Slot, ActivePKM);
        if (Adapter.HasEntryNumber && Adapter.IsWinCountLabel)
        {
            LoadingFields = true;
            NUD_EntryNumber.Value = Math.Clamp(Adapter.GetEntryNumber(EntryIndex), 0u, Adapter.MaxEntryNumber);
            LoadingFields = false;
        }

        LoadSlot(EntryIndex, Slot);
        UpdateSummary(EntryIndex);
        UpdateExportButtons();
    }

    private BattleTemplateExportSettings GetExportSettings()
    {
        var programLanguage = Language.GetLanguageValue(Main.Settings.Startup.Language);
        return Main.Settings.BattleTemplate.Export.GetSettings(programLanguage, Adapter.SAV.Context);
    }

    private void B_DumpPKM_Click(object? sender, EventArgs e)
    {
        if (!Adapter.HasShowdownExport || !Adapter.IsEntryEditable(EntryIndex) || Slot < 0)
            return;
        SaveCurrent();
        var text = Adapter.GetShowdownText(EntryIndex, Slot, GetExportSettings());
        if (text.Length == 0)
            return;
        bool success = WinFormsUtil.SetClipboardText(text);
        if (!success || !Clipboard.GetText().Equals(text))
            WinFormsUtil.Alert(MessageStrings.MsgClipboardFailWrite, MessageStrings.MsgSimulatorExportFail);
        else
            WinFormsUtil.Alert(MessageStrings.MsgSimulatorExportSuccess, text);
    }

    private void B_DumpTeam_Click(object? sender, EventArgs e)
    {
        if (!Adapter.HasShowdownExport || !Adapter.IsEntryEditable(EntryIndex))
            return;
        SaveCurrent();
        var result = Adapter.GetTeamShowdownText(EntryIndex, GetExportSettings());
        if (result.Length == 0)
            return;
        if (!WinFormsUtil.SetClipboardText(result))
            WinFormsUtil.Alert(MessageStrings.MsgClipboardFailWrite, MessageStrings.MsgSimulatorExportFail);
        else
            WinFormsUtil.Alert(MessageStrings.MsgSimulatorExportParty);
    }

    private void B_CopyText_Click(object? sender, EventArgs e)
        => WinFormsUtil.SetClipboardText(RTB_Team.Text);

    private void B_SetParty_Click(object? sender, EventArgs e)
    {
        if (!Adapter.CanRegisterParty)
            return;

        SaveCurrent();
        int selectIndex = Adapter.RegisterParty(EntryIndex, CAL_Date.Value, ModifierKeys == Keys.Shift);

        LoadingFields = true;
        if (Adapter.HasTotalClears)
            NUD_TotalClears.Value = Math.Clamp(Adapter.TotalClears, 0u, Adapter.MaxTotalClears);
        EntryIndex = -1;
        ResetListBox();
        LoadingFields = false;

        LB_DataEntry.SelectedIndex = Math.Clamp(selectIndex, 0, Adapter.EntryCount - 1);
        DisplayEntry(sender, e);
    }

    private void B_Delete_Click(object? sender, EventArgs e)
    {
        if (!Adapter.CanDeleteEntry(EntryIndex))
            return;
        if (!Adapter.ConfirmDeleteEntry(EntryIndex))
            return;

        int nextIndex = Adapter.DeleteEntry(EntryIndex);
        LoadingFields = true;
        if (Adapter.HasTotalClears)
            NUD_TotalClears.Value = Math.Clamp(Adapter.TotalClears, 0u, Adapter.MaxTotalClears);
        EntryIndex = -1;
        ResetListBox();
        LoadingFields = false;

        LB_DataEntry.SelectedIndex = Math.Clamp(nextIndex, 0, Adapter.EntryCount - 1);
        DisplayEntry(sender, e);
    }

    private void B_ClearAll_Click(object? sender, EventArgs e)
    {
        if (!Adapter.CanClearAll)
            return;
        Adapter.ClearAll();
        Adapter.Commit();
        Close();
    }

    private void B_Cancel_Click(object? sender, EventArgs e) => Close();

    private void B_Close_Click(object? sender, EventArgs e)
    {
        SaveCurrent();
        if (Adapter.HasTotalClears)
            Adapter.TotalClears = (uint)NUD_TotalClears.Value;
        Adapter.Commit();
        Close();
    }
}

