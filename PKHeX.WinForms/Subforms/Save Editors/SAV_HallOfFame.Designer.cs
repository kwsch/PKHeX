namespace PKHeX.WinForms
{
    partial class SAV_HallOfFame
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            LB_DataEntry = new System.Windows.Forms.ListBox();
            TLP_Middle = new System.Windows.Forms.TableLayoutPanel();
            RTB_Team = new System.Windows.Forms.RichTextBox();
            TLP_Meta = new System.Windows.Forms.TableLayoutPanel();
            L_TotalClears = new System.Windows.Forms.Label();
            NUD_TotalClears = new System.Windows.Forms.NumericUpDown();
            P_EntryNumLabel = new System.Windows.Forms.Panel();
            L_WinCount = new System.Windows.Forms.Label();
            L_Victory = new System.Windows.Forms.Label();
            NUD_EntryNumber = new System.Windows.Forms.NumericUpDown();
            L_Date = new System.Windows.Forms.Label();
            CAL_Date = new System.Windows.Forms.DateTimePicker();
            FLP_Actions = new System.Windows.Forms.FlowLayoutPanel();
            B_SetParty = new System.Windows.Forms.Button();
            B_Delete = new System.Windows.Forms.Button();
            B_ClearAll = new System.Windows.Forms.Button();
            B_DumpTeam = new System.Windows.Forms.Button();
            B_CopyText = new System.Windows.Forms.Button();
            GB_Entry = new System.Windows.Forms.GroupBox();
            TLP_Entry = new System.Windows.Forms.TableLayoutPanel();
            P_TopFields = new System.Windows.Forms.Panel();
            TLP_Fields = new System.Windows.Forms.TableLayoutPanel();
            L_PartyNum = new System.Windows.Forms.Label();
            P_SlotLevel = new System.Windows.Forms.Panel();
            NUP_PartyIndex = new System.Windows.Forms.NumericUpDown();
            L_Level = new System.Windows.Forms.Label();
            NUD_Level = new System.Windows.Forms.NumericUpDown();
            Label_Species = new System.Windows.Forms.Label();
            P_Species = new System.Windows.Forms.Panel();
            CB_Species = new System.Windows.Forms.ComboBox();
            Label_Gender = new System.Windows.Forms.Label();
            L_Form = new System.Windows.Forms.Label();
            CB_Form = new System.Windows.Forms.ComboBox();
            L_HeldItem = new System.Windows.Forms.Label();
            CB_HeldItem = new System.Windows.Forms.ComboBox();
            P_NickLabel = new System.Windows.Forms.Panel();
            L_Nickname = new System.Windows.Forms.Label();
            CHK_Nicknamed = new System.Windows.Forms.CheckBox();
            TB_Nickname = new PKHeX.WinForms.Controls.RenderedString();
            L_OT = new System.Windows.Forms.Label();
            P_OT = new System.Windows.Forms.Panel();
            TB_OT = new PKHeX.WinForms.Controls.RenderedString();
            Label_OTGender = new System.Windows.Forms.Label();
            P_IdLabel = new System.Windows.Forms.Panel();
            L_DV16 = new System.Windows.Forms.Label();
            L_PID = new System.Windows.Forms.Label();
            L_EC = new System.Windows.Forms.Label();
            P_IdShiny = new System.Windows.Forms.Panel();
            TB_HexId = new System.Windows.Forms.TextBox();
            CHK_Shiny = new System.Windows.Forms.CheckBox();
            P_TidLabel = new System.Windows.Forms.Panel();
            L_TID = new System.Windows.Forms.Label();
            L_TIDSID = new System.Windows.Forms.Label();
            P_TidSid = new System.Windows.Forms.Panel();
            TB_TID = new System.Windows.Forms.MaskedTextBox();
            L_SIDSlash = new System.Windows.Forms.Label();
            TB_SID = new System.Windows.Forms.MaskedTextBox();
            PB_Sprite = new System.Windows.Forms.PictureBox();
            GB_Moves = new System.Windows.Forms.GroupBox();
            CB_Move1 = new System.Windows.Forms.ComboBox();
            CB_Move2 = new System.Windows.Forms.ComboBox();
            CB_Move3 = new System.Windows.Forms.ComboBox();
            CB_Move4 = new System.Windows.Forms.ComboBox();
            P_SlotButtons = new System.Windows.Forms.Panel();
            B_ClearSlot = new System.Windows.Forms.Button();
            B_ImportPKM = new System.Windows.Forms.Button();
            B_DumpPKM = new System.Windows.Forms.Button();
            B_Cancel = new System.Windows.Forms.Button();
            B_Close = new System.Windows.Forms.Button();
            TLP_Middle.SuspendLayout();
            TLP_Meta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUD_TotalClears).BeginInit();
            P_EntryNumLabel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUD_EntryNumber).BeginInit();
            FLP_Actions.SuspendLayout();
            GB_Entry.SuspendLayout();
            TLP_Entry.SuspendLayout();
            P_TopFields.SuspendLayout();
            TLP_Fields.SuspendLayout();
            P_SlotLevel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUP_PartyIndex).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NUD_Level).BeginInit();
            P_Species.SuspendLayout();
            P_NickLabel.SuspendLayout();
            P_OT.SuspendLayout();
            P_IdLabel.SuspendLayout();
            P_IdShiny.SuspendLayout();
            P_TidLabel.SuspendLayout();
            P_TidSid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)PB_Sprite).BeginInit();
            GB_Moves.SuspendLayout();
            P_SlotButtons.SuspendLayout();
            SuspendLayout();
            //
            // LB_DataEntry
            //
            LB_DataEntry.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            LB_DataEntry.FormattingEnabled = true;
            LB_DataEntry.IntegralHeight = false;
            LB_DataEntry.Location = new System.Drawing.Point(8, 12);
            LB_DataEntry.Name = "LB_DataEntry";
            LB_DataEntry.Size = new System.Drawing.Size(120, 412);
            LB_DataEntry.TabIndex = 0;
            LB_DataEntry.SelectedIndexChanged += DisplayEntry;
            //
            // TLP_Middle
            //
            TLP_Middle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            TLP_Middle.ColumnCount = 1;
            TLP_Middle.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            TLP_Middle.Controls.Add(RTB_Team, 0, 0);
            TLP_Middle.Controls.Add(TLP_Meta, 0, 1);
            TLP_Middle.Controls.Add(FLP_Actions, 0, 2);
            TLP_Middle.Location = new System.Drawing.Point(136, 12);
            TLP_Middle.Name = "TLP_Middle";
            TLP_Middle.RowCount = 3;
            TLP_Middle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            TLP_Middle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Middle.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Middle.Size = new System.Drawing.Size(306, 412);
            TLP_Middle.TabIndex = 1;
            //
            // RTB_Team
            //
            RTB_Team.Dock = System.Windows.Forms.DockStyle.Fill;
            RTB_Team.Font = new System.Drawing.Font("Courier New", 8.25F);
            RTB_Team.LanguageOption = System.Windows.Forms.RichTextBoxLanguageOptions.DualFont;
            RTB_Team.Location = new System.Drawing.Point(0, 0);
            RTB_Team.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            RTB_Team.Name = "RTB_Team";
            RTB_Team.ReadOnly = true;
            RTB_Team.Size = new System.Drawing.Size(306, 229);
            RTB_Team.TabIndex = 0;
            RTB_Team.Text = "";
            RTB_Team.WordWrap = false;
            //
            // TLP_Meta
            //
            TLP_Meta.AutoSize = true;
            TLP_Meta.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            TLP_Meta.ColumnCount = 2;
            TLP_Meta.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            TLP_Meta.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            TLP_Meta.Controls.Add(L_TotalClears, 0, 0);
            TLP_Meta.Controls.Add(NUD_TotalClears, 1, 0);
            TLP_Meta.Controls.Add(P_EntryNumLabel, 0, 1);
            TLP_Meta.Controls.Add(NUD_EntryNumber, 1, 1);
            TLP_Meta.Controls.Add(L_Date, 0, 2);
            TLP_Meta.Controls.Add(CAL_Date, 1, 2);
            TLP_Meta.Dock = System.Windows.Forms.DockStyle.Top;
            TLP_Meta.Location = new System.Drawing.Point(0, 235);
            TLP_Meta.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            TLP_Meta.Name = "TLP_Meta";
            TLP_Meta.RowCount = 3;
            TLP_Meta.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Meta.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Meta.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Meta.Size = new System.Drawing.Size(306, 81);
            TLP_Meta.TabIndex = 1;
            //
            // L_TotalClears
            //
            L_TotalClears.Dock = System.Windows.Forms.DockStyle.Fill;
            L_TotalClears.Location = new System.Drawing.Point(0, 2);
            L_TotalClears.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            L_TotalClears.Name = "L_TotalClears";
            L_TotalClears.Size = new System.Drawing.Size(92, 23);
            L_TotalClears.TabIndex = 0;
            L_TotalClears.Text = "Total Clears:";
            L_TotalClears.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // NUD_TotalClears
            //
            NUD_TotalClears.Location = new System.Drawing.Point(96, 2);
            NUD_TotalClears.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            NUD_TotalClears.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            NUD_TotalClears.Name = "NUD_TotalClears";
            NUD_TotalClears.Size = new System.Drawing.Size(70, 23);
            NUD_TotalClears.TabIndex = 1;
            NUD_TotalClears.ValueChanged += NUD_TotalClears_ValueChanged;
            //
            // P_EntryNumLabel
            //
            P_EntryNumLabel.Controls.Add(L_WinCount);
            P_EntryNumLabel.Controls.Add(L_Victory);
            P_EntryNumLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            P_EntryNumLabel.Location = new System.Drawing.Point(0, 29);
            P_EntryNumLabel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            P_EntryNumLabel.Name = "P_EntryNumLabel";
            P_EntryNumLabel.Size = new System.Drawing.Size(92, 23);
            P_EntryNumLabel.TabIndex = 2;
            //
            // L_WinCount
            //
            L_WinCount.Dock = System.Windows.Forms.DockStyle.Fill;
            L_WinCount.Location = new System.Drawing.Point(0, 0);
            L_WinCount.Name = "L_WinCount";
            L_WinCount.Size = new System.Drawing.Size(92, 23);
            L_WinCount.TabIndex = 0;
            L_WinCount.Text = "Win Count:";
            L_WinCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // L_Victory
            //
            L_Victory.Dock = System.Windows.Forms.DockStyle.Fill;
            L_Victory.Location = new System.Drawing.Point(0, 0);
            L_Victory.Name = "L_Victory";
            L_Victory.Size = new System.Drawing.Size(92, 23);
            L_Victory.TabIndex = 1;
            L_Victory.Text = "Victory Number:";
            L_Victory.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // NUD_EntryNumber
            //
            NUD_EntryNumber.Location = new System.Drawing.Point(96, 29);
            NUD_EntryNumber.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            NUD_EntryNumber.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            NUD_EntryNumber.Name = "NUD_EntryNumber";
            NUD_EntryNumber.Size = new System.Drawing.Size(70, 23);
            NUD_EntryNumber.TabIndex = 3;
            NUD_EntryNumber.ValueChanged += NUD_EntryNumber_ValueChanged;
            //
            // L_Date
            //
            L_Date.Dock = System.Windows.Forms.DockStyle.Fill;
            L_Date.Location = new System.Drawing.Point(0, 56);
            L_Date.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            L_Date.Name = "L_Date";
            L_Date.Size = new System.Drawing.Size(92, 23);
            L_Date.TabIndex = 4;
            L_Date.Text = "Date:";
            L_Date.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // CAL_Date
            //
            CAL_Date.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            CAL_Date.Location = new System.Drawing.Point(96, 56);
            CAL_Date.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            CAL_Date.MaxDate = new System.DateTime(2099, 12, 31, 0, 0, 0, 0);
            CAL_Date.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            CAL_Date.Name = "CAL_Date";
            CAL_Date.Size = new System.Drawing.Size(112, 23);
            CAL_Date.TabIndex = 5;
            CAL_Date.ValueChanged += CAL_Date_ValueChanged;
            //
            // FLP_Actions
            //
            FLP_Actions.AutoSize = true;
            FLP_Actions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            FLP_Actions.Controls.Add(B_SetParty);
            FLP_Actions.Controls.Add(B_Delete);
            FLP_Actions.Controls.Add(B_ClearAll);
            FLP_Actions.Controls.Add(B_DumpTeam);
            FLP_Actions.Controls.Add(B_CopyText);
            FLP_Actions.Dock = System.Windows.Forms.DockStyle.Top;
            FLP_Actions.Location = new System.Drawing.Point(0, 322);
            FLP_Actions.Margin = new System.Windows.Forms.Padding(0);
            FLP_Actions.Name = "FLP_Actions";
            FLP_Actions.Size = new System.Drawing.Size(306, 90);
            FLP_Actions.TabIndex = 2;
            //
            // B_SetParty
            //
            B_SetParty.Location = new System.Drawing.Point(0, 0);
            B_SetParty.Margin = new System.Windows.Forms.Padding(0, 0, 5, 4);
            B_SetParty.Name = "B_SetParty";
            B_SetParty.Size = new System.Drawing.Size(148, 28);
            B_SetParty.TabIndex = 0;
            B_SetParty.Text = "Register Party";
            B_SetParty.UseVisualStyleBackColor = true;
            B_SetParty.Click += B_SetParty_Click;
            //
            // B_Delete
            //
            B_Delete.Location = new System.Drawing.Point(153, 0);
            B_Delete.Margin = new System.Windows.Forms.Padding(0, 0, 5, 4);
            B_Delete.Name = "B_Delete";
            B_Delete.Size = new System.Drawing.Size(148, 28);
            B_Delete.TabIndex = 1;
            B_Delete.Text = "Delete Entry";
            B_Delete.UseVisualStyleBackColor = true;
            B_Delete.Click += B_Delete_Click;
            //
            // B_ClearAll
            //
            B_ClearAll.Location = new System.Drawing.Point(0, 32);
            B_ClearAll.Margin = new System.Windows.Forms.Padding(0, 0, 5, 4);
            B_ClearAll.Name = "B_ClearAll";
            B_ClearAll.Size = new System.Drawing.Size(148, 28);
            B_ClearAll.TabIndex = 2;
            B_ClearAll.Text = "Clear All";
            B_ClearAll.UseVisualStyleBackColor = true;
            B_ClearAll.Click += B_ClearAll_Click;
            //
            // B_DumpTeam
            //
            B_DumpTeam.Location = new System.Drawing.Point(153, 32);
            B_DumpTeam.Margin = new System.Windows.Forms.Padding(0, 0, 5, 4);
            B_DumpTeam.Name = "B_DumpTeam";
            B_DumpTeam.Size = new System.Drawing.Size(148, 28);
            B_DumpTeam.TabIndex = 3;
            B_DumpTeam.Text = "Export Team";
            B_DumpTeam.UseVisualStyleBackColor = true;
            B_DumpTeam.Click += B_DumpTeam_Click;
            //
            // B_CopyText
            //
            B_CopyText.Location = new System.Drawing.Point(0, 64);
            B_CopyText.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            B_CopyText.Name = "B_CopyText";
            B_CopyText.Size = new System.Drawing.Size(148, 28);
            B_CopyText.TabIndex = 4;
            B_CopyText.Text = "Copy txt";
            B_CopyText.UseVisualStyleBackColor = true;
            B_CopyText.Click += B_CopyText_Click;
            //
            // GB_Entry
            //
            GB_Entry.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            GB_Entry.Controls.Add(TLP_Entry);
            GB_Entry.Location = new System.Drawing.Point(450, 10);
            GB_Entry.Name = "GB_Entry";
            GB_Entry.Size = new System.Drawing.Size(356, 376);
            GB_Entry.TabIndex = 2;
            GB_Entry.TabStop = false;
            GB_Entry.Text = "Entry";
            //
            // TLP_Entry
            //
            TLP_Entry.ColumnCount = 1;
            TLP_Entry.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            TLP_Entry.Controls.Add(P_TopFields, 0, 0);
            TLP_Entry.Controls.Add(GB_Moves, 0, 1);
            TLP_Entry.Controls.Add(P_SlotButtons, 0, 3);
            TLP_Entry.Dock = System.Windows.Forms.DockStyle.Fill;
            TLP_Entry.Location = new System.Drawing.Point(3, 19);
            TLP_Entry.Name = "TLP_Entry";
            TLP_Entry.Padding = new System.Windows.Forms.Padding(6, 2, 6, 4);
            TLP_Entry.RowCount = 4;
            TLP_Entry.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Entry.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Entry.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            TLP_Entry.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Entry.Size = new System.Drawing.Size(350, 354);
            TLP_Entry.TabIndex = 0;
            //
            // P_TopFields
            //
            P_TopFields.AutoSize = true;
            P_TopFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            P_TopFields.Controls.Add(TLP_Fields);
            P_TopFields.Controls.Add(PB_Sprite);
            P_TopFields.Dock = System.Windows.Forms.DockStyle.Fill;
            P_TopFields.Location = new System.Drawing.Point(6, 2);
            P_TopFields.Margin = new System.Windows.Forms.Padding(0);
            P_TopFields.MinimumSize = new System.Drawing.Size(338, 100);
            P_TopFields.Name = "P_TopFields";
            P_TopFields.Size = new System.Drawing.Size(338, 214);
            P_TopFields.TabIndex = 0;
            //
            // TLP_Fields
            //
            TLP_Fields.AutoSize = true;
            TLP_Fields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            TLP_Fields.ColumnCount = 2;
            TLP_Fields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            TLP_Fields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 166F));
            TLP_Fields.Controls.Add(L_PartyNum, 0, 0);
            TLP_Fields.Controls.Add(P_SlotLevel, 1, 0);
            TLP_Fields.Controls.Add(Label_Species, 0, 1);
            TLP_Fields.Controls.Add(P_Species, 1, 1);
            TLP_Fields.Controls.Add(L_Form, 0, 2);
            TLP_Fields.Controls.Add(CB_Form, 1, 2);
            TLP_Fields.Controls.Add(L_HeldItem, 0, 3);
            TLP_Fields.Controls.Add(CB_HeldItem, 1, 3);
            TLP_Fields.Controls.Add(P_NickLabel, 0, 4);
            TLP_Fields.Controls.Add(TB_Nickname, 1, 4);
            TLP_Fields.Controls.Add(L_OT, 0, 5);
            TLP_Fields.Controls.Add(P_OT, 1, 5);
            TLP_Fields.Controls.Add(P_IdLabel, 0, 6);
            TLP_Fields.Controls.Add(P_IdShiny, 1, 6);
            TLP_Fields.Controls.Add(P_TidLabel, 0, 7);
            TLP_Fields.Controls.Add(P_TidSid, 1, 7);
            TLP_Fields.Location = new System.Drawing.Point(0, 0);
            TLP_Fields.Margin = new System.Windows.Forms.Padding(0);
            TLP_Fields.Name = "TLP_Fields";
            TLP_Fields.RowCount = 8;
            TLP_Fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Fields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            TLP_Fields.Size = new System.Drawing.Size(248, 214);
            TLP_Fields.TabIndex = 0;
            //
            // L_PartyNum
            //
            L_PartyNum.Dock = System.Windows.Forms.DockStyle.Fill;
            L_PartyNum.Location = new System.Drawing.Point(0, 2);
            L_PartyNum.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            L_PartyNum.Name = "L_PartyNum";
            L_PartyNum.Size = new System.Drawing.Size(82, 23);
            L_PartyNum.TabIndex = 0;
            L_PartyNum.Text = "Slot:";
            L_PartyNum.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // P_SlotLevel
            //
            P_SlotLevel.Controls.Add(NUP_PartyIndex);
            P_SlotLevel.Controls.Add(L_Level);
            P_SlotLevel.Controls.Add(NUD_Level);
            P_SlotLevel.Location = new System.Drawing.Point(86, 2);
            P_SlotLevel.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            P_SlotLevel.Name = "P_SlotLevel";
            P_SlotLevel.Size = new System.Drawing.Size(162, 23);
            P_SlotLevel.TabIndex = 1;
            //
            // NUP_PartyIndex
            //
            NUP_PartyIndex.Location = new System.Drawing.Point(0, 0);
            NUP_PartyIndex.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            NUP_PartyIndex.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NUP_PartyIndex.Name = "NUP_PartyIndex";
            NUP_PartyIndex.Size = new System.Drawing.Size(44, 23);
            NUP_PartyIndex.TabIndex = 0;
            NUP_PartyIndex.Value = new decimal(new int[] { 1, 0, 0, 0 });
            NUP_PartyIndex.ValueChanged += NUP_PartyIndex_ValueChanged;
            //
            // L_Level
            //
            L_Level.Location = new System.Drawing.Point(48, 0);
            L_Level.Name = "L_Level";
            L_Level.Size = new System.Drawing.Size(56, 23);
            L_Level.TabIndex = 1;
            L_Level.Text = "Level:";
            L_Level.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // NUD_Level
            //
            NUD_Level.Location = new System.Drawing.Point(108, 0);
            NUD_Level.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            NUD_Level.Name = "NUD_Level";
            NUD_Level.Size = new System.Drawing.Size(52, 23);
            NUD_Level.TabIndex = 2;
            NUD_Level.ValueChanged += FieldChanged;
            //
            // Label_Species
            //
            Label_Species.Dock = System.Windows.Forms.DockStyle.Fill;
            Label_Species.Location = new System.Drawing.Point(0, 29);
            Label_Species.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            Label_Species.Name = "Label_Species";
            Label_Species.Size = new System.Drawing.Size(82, 23);
            Label_Species.TabIndex = 2;
            Label_Species.Text = "Species:";
            Label_Species.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // P_Species
            //
            P_Species.Controls.Add(CB_Species);
            P_Species.Controls.Add(Label_Gender);
            P_Species.Location = new System.Drawing.Point(86, 29);
            P_Species.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            P_Species.Name = "P_Species";
            P_Species.Size = new System.Drawing.Size(162, 23);
            P_Species.TabIndex = 3;
            //
            // CB_Species
            //
            CB_Species.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            CB_Species.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            CB_Species.FormattingEnabled = true;
            CB_Species.Location = new System.Drawing.Point(0, 0);
            CB_Species.Name = "CB_Species";
            CB_Species.Size = new System.Drawing.Size(138, 23);
            CB_Species.TabIndex = 0;
            CB_Species.SelectedIndexChanged += FieldChanged;
            //
            // Label_Gender
            //
            Label_Gender.Cursor = System.Windows.Forms.Cursors.Hand;
            Label_Gender.Location = new System.Drawing.Point(140, 0);
            Label_Gender.Name = "Label_Gender";
            Label_Gender.Size = new System.Drawing.Size(22, 23);
            Label_Gender.TabIndex = 1;
            Label_Gender.Text = "-";
            Label_Gender.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            Label_Gender.Click += UpdateGender;
            //
            // L_Form
            //
            L_Form.Dock = System.Windows.Forms.DockStyle.Fill;
            L_Form.Location = new System.Drawing.Point(0, 56);
            L_Form.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            L_Form.Name = "L_Form";
            L_Form.Size = new System.Drawing.Size(82, 23);
            L_Form.TabIndex = 4;
            L_Form.Text = "Form:";
            L_Form.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // CB_Form
            //
            CB_Form.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            CB_Form.FormattingEnabled = true;
            CB_Form.Location = new System.Drawing.Point(86, 56);
            CB_Form.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            CB_Form.Name = "CB_Form";
            CB_Form.Size = new System.Drawing.Size(162, 23);
            CB_Form.TabIndex = 5;
            CB_Form.SelectedIndexChanged += FieldChanged;
            //
            // L_HeldItem
            //
            L_HeldItem.Dock = System.Windows.Forms.DockStyle.Fill;
            L_HeldItem.Location = new System.Drawing.Point(0, 83);
            L_HeldItem.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            L_HeldItem.Name = "L_HeldItem";
            L_HeldItem.Size = new System.Drawing.Size(82, 23);
            L_HeldItem.TabIndex = 6;
            L_HeldItem.Text = "Held Item:";
            L_HeldItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // CB_HeldItem
            //
            CB_HeldItem.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            CB_HeldItem.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            CB_HeldItem.FormattingEnabled = true;
            CB_HeldItem.Location = new System.Drawing.Point(86, 83);
            CB_HeldItem.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            CB_HeldItem.Name = "CB_HeldItem";
            CB_HeldItem.Size = new System.Drawing.Size(162, 23);
            CB_HeldItem.TabIndex = 7;
            CB_HeldItem.SelectedIndexChanged += FieldChanged;
            //
            // P_NickLabel
            //
            P_NickLabel.Controls.Add(L_Nickname);
            P_NickLabel.Controls.Add(CHK_Nicknamed);
            P_NickLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            P_NickLabel.Location = new System.Drawing.Point(0, 110);
            P_NickLabel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            P_NickLabel.Name = "P_NickLabel";
            P_NickLabel.Size = new System.Drawing.Size(82, 22);
            P_NickLabel.TabIndex = 8;
            //
            // L_Nickname
            //
            L_Nickname.Dock = System.Windows.Forms.DockStyle.Fill;
            L_Nickname.Location = new System.Drawing.Point(0, 0);
            L_Nickname.Name = "L_Nickname";
            L_Nickname.Size = new System.Drawing.Size(82, 22);
            L_Nickname.TabIndex = 0;
            L_Nickname.Text = "Nickname:";
            L_Nickname.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // CHK_Nicknamed
            //
            CHK_Nicknamed.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            CHK_Nicknamed.Dock = System.Windows.Forms.DockStyle.Fill;
            CHK_Nicknamed.Location = new System.Drawing.Point(0, 0);
            CHK_Nicknamed.Name = "CHK_Nicknamed";
            CHK_Nicknamed.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            CHK_Nicknamed.Size = new System.Drawing.Size(82, 22);
            CHK_Nicknamed.TabIndex = 1;
            CHK_Nicknamed.Text = "Nickname:";
            CHK_Nicknamed.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            CHK_Nicknamed.UseVisualStyleBackColor = true;
            CHK_Nicknamed.CheckedChanged += UpdateNickname;
            //
            // TB_Nickname
            //
            TB_Nickname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            TB_Nickname.DisplayContext = PKHeX.Core.EntityContext.Gen6;
            TB_Nickname.Location = new System.Drawing.Point(86, 111);
            TB_Nickname.Margin = new System.Windows.Forms.Padding(4, 3, 0, 2);
            TB_Nickname.MaxLength = 12;
            TB_Nickname.Name = "TB_Nickname";
            TB_Nickname.Size = new System.Drawing.Size(162, 20);
            TB_Nickname.TabIndex = 9;
            TB_Nickname.TextChanged += FieldChanged;
            TB_Nickname.MouseDown += ClickNicknameTrash;
            //
            // L_OT
            //
            L_OT.Dock = System.Windows.Forms.DockStyle.Fill;
            L_OT.Location = new System.Drawing.Point(0, 136);
            L_OT.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            L_OT.Name = "L_OT";
            L_OT.Size = new System.Drawing.Size(82, 22);
            L_OT.TabIndex = 10;
            L_OT.Text = "OT:";
            L_OT.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // P_OT
            //
            P_OT.Controls.Add(TB_OT);
            P_OT.Controls.Add(Label_OTGender);
            P_OT.Location = new System.Drawing.Point(86, 136);
            P_OT.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            P_OT.Name = "P_OT";
            P_OT.Size = new System.Drawing.Size(162, 22);
            P_OT.TabIndex = 11;
            //
            // TB_OT
            //
            TB_OT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            TB_OT.DisplayContext = PKHeX.Core.EntityContext.Gen6;
            TB_OT.Location = new System.Drawing.Point(0, 1);
            TB_OT.MaxLength = 12;
            TB_OT.Name = "TB_OT";
            TB_OT.Size = new System.Drawing.Size(138, 20);
            TB_OT.TabIndex = 0;
            TB_OT.TextChanged += FieldChanged;
            TB_OT.MouseDown += ClickOTTrash;
            //
            // Label_OTGender
            //
            Label_OTGender.Cursor = System.Windows.Forms.Cursors.Hand;
            Label_OTGender.Location = new System.Drawing.Point(140, 1);
            Label_OTGender.Name = "Label_OTGender";
            Label_OTGender.Size = new System.Drawing.Size(22, 20);
            Label_OTGender.TabIndex = 1;
            Label_OTGender.Text = "-";
            Label_OTGender.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            Label_OTGender.Click += UpdateOTGender;
            //
            // P_IdLabel
            //
            P_IdLabel.Controls.Add(L_DV16);
            P_IdLabel.Controls.Add(L_PID);
            P_IdLabel.Controls.Add(L_EC);
            P_IdLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            P_IdLabel.Location = new System.Drawing.Point(0, 162);
            P_IdLabel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            P_IdLabel.Name = "P_IdLabel";
            P_IdLabel.Size = new System.Drawing.Size(82, 23);
            P_IdLabel.TabIndex = 12;
            //
            // L_DV16
            //
            L_DV16.Dock = System.Windows.Forms.DockStyle.Fill;
            L_DV16.Location = new System.Drawing.Point(0, 0);
            L_DV16.Name = "L_DV16";
            L_DV16.Size = new System.Drawing.Size(82, 23);
            L_DV16.TabIndex = 0;
            L_DV16.Text = "DVs (Hex):";
            L_DV16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // L_PID
            //
            L_PID.Dock = System.Windows.Forms.DockStyle.Fill;
            L_PID.Location = new System.Drawing.Point(0, 0);
            L_PID.Name = "L_PID";
            L_PID.Size = new System.Drawing.Size(82, 23);
            L_PID.TabIndex = 1;
            L_PID.Text = "PID:";
            L_PID.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // L_EC
            //
            L_EC.Dock = System.Windows.Forms.DockStyle.Fill;
            L_EC.Location = new System.Drawing.Point(0, 0);
            L_EC.Name = "L_EC";
            L_EC.Size = new System.Drawing.Size(82, 23);
            L_EC.TabIndex = 2;
            L_EC.Text = "EC:";
            L_EC.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // P_IdShiny
            //
            P_IdShiny.Controls.Add(TB_HexId);
            P_IdShiny.Controls.Add(CHK_Shiny);
            P_IdShiny.Location = new System.Drawing.Point(86, 162);
            P_IdShiny.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            P_IdShiny.Name = "P_IdShiny";
            P_IdShiny.Size = new System.Drawing.Size(162, 23);
            P_IdShiny.TabIndex = 13;
            //
            // TB_HexId
            //
            TB_HexId.Location = new System.Drawing.Point(0, 0);
            TB_HexId.MaxLength = 8;
            TB_HexId.Name = "TB_HexId";
            TB_HexId.Size = new System.Drawing.Size(82, 23);
            TB_HexId.TabIndex = 0;
            TB_HexId.TextChanged += FieldChanged;
            //
            // CHK_Shiny
            //
            CHK_Shiny.AutoSize = true;
            CHK_Shiny.Location = new System.Drawing.Point(88, 2);
            CHK_Shiny.Name = "CHK_Shiny";
            CHK_Shiny.Size = new System.Drawing.Size(55, 19);
            CHK_Shiny.TabIndex = 1;
            CHK_Shiny.Text = "Shiny";
            CHK_Shiny.UseVisualStyleBackColor = true;
            CHK_Shiny.CheckedChanged += FieldChanged;
            //
            // P_TidLabel
            //
            P_TidLabel.Controls.Add(L_TID);
            P_TidLabel.Controls.Add(L_TIDSID);
            P_TidLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            P_TidLabel.Location = new System.Drawing.Point(0, 189);
            P_TidLabel.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            P_TidLabel.Name = "P_TidLabel";
            P_TidLabel.Size = new System.Drawing.Size(82, 23);
            P_TidLabel.TabIndex = 14;
            //
            // L_TID
            //
            L_TID.Dock = System.Windows.Forms.DockStyle.Fill;
            L_TID.Location = new System.Drawing.Point(0, 0);
            L_TID.Name = "L_TID";
            L_TID.Size = new System.Drawing.Size(82, 23);
            L_TID.TabIndex = 0;
            L_TID.Text = "TID:";
            L_TID.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // L_TIDSID
            //
            L_TIDSID.Dock = System.Windows.Forms.DockStyle.Fill;
            L_TIDSID.Location = new System.Drawing.Point(0, 0);
            L_TIDSID.Name = "L_TIDSID";
            L_TIDSID.Size = new System.Drawing.Size(82, 23);
            L_TIDSID.TabIndex = 1;
            L_TIDSID.Text = "TID / SID:";
            L_TIDSID.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // P_TidSid
            //
            P_TidSid.Controls.Add(TB_TID);
            P_TidSid.Controls.Add(L_SIDSlash);
            P_TidSid.Controls.Add(TB_SID);
            P_TidSid.Location = new System.Drawing.Point(86, 189);
            P_TidSid.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            P_TidSid.Name = "P_TidSid";
            P_TidSid.Size = new System.Drawing.Size(162, 23);
            P_TidSid.TabIndex = 15;
            //
            // TB_TID
            //
            TB_TID.Location = new System.Drawing.Point(0, 0);
            TB_TID.Mask = "00000";
            TB_TID.Name = "TB_TID";
            TB_TID.Size = new System.Drawing.Size(56, 23);
            TB_TID.TabIndex = 0;
            TB_TID.TextChanged += FieldChanged;
            //
            // L_SIDSlash
            //
            L_SIDSlash.Location = new System.Drawing.Point(58, 0);
            L_SIDSlash.Name = "L_SIDSlash";
            L_SIDSlash.Size = new System.Drawing.Size(14, 23);
            L_SIDSlash.TabIndex = 1;
            L_SIDSlash.Text = "/";
            L_SIDSlash.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // TB_SID
            //
            TB_SID.Location = new System.Drawing.Point(74, 0);
            TB_SID.Mask = "00000";
            TB_SID.Name = "TB_SID";
            TB_SID.Size = new System.Drawing.Size(56, 23);
            TB_SID.TabIndex = 2;
            TB_SID.TextChanged += FieldChanged;
            //
            // PB_Sprite
            //
            PB_Sprite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            PB_Sprite.Location = new System.Drawing.Point(256, 24);
            PB_Sprite.Name = "PB_Sprite";
            PB_Sprite.Size = new System.Drawing.Size(80, 68);
            PB_Sprite.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            PB_Sprite.TabIndex = 1;
            PB_Sprite.TabStop = false;
            //
            // GB_Moves
            //
            GB_Moves.Controls.Add(CB_Move4);
            GB_Moves.Controls.Add(CB_Move3);
            GB_Moves.Controls.Add(CB_Move2);
            GB_Moves.Controls.Add(CB_Move1);
            GB_Moves.Dock = System.Windows.Forms.DockStyle.Top;
            GB_Moves.Location = new System.Drawing.Point(6, 222);
            GB_Moves.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            GB_Moves.Name = "GB_Moves";
            GB_Moves.Size = new System.Drawing.Size(338, 94);
            GB_Moves.TabIndex = 1;
            GB_Moves.TabStop = false;
            GB_Moves.Text = "Moves";
            //
            // CB_Move1
            //
            CB_Move1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            CB_Move1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            CB_Move1.FormattingEnabled = true;
            CB_Move1.Location = new System.Drawing.Point(10, 22);
            CB_Move1.Name = "CB_Move1";
            CB_Move1.Size = new System.Drawing.Size(152, 23);
            CB_Move1.TabIndex = 0;
            CB_Move1.SelectedIndexChanged += FieldChanged;
            //
            // CB_Move2
            //
            CB_Move2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            CB_Move2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            CB_Move2.FormattingEnabled = true;
            CB_Move2.Location = new System.Drawing.Point(176, 22);
            CB_Move2.Name = "CB_Move2";
            CB_Move2.Size = new System.Drawing.Size(152, 23);
            CB_Move2.TabIndex = 1;
            CB_Move2.SelectedIndexChanged += FieldChanged;
            //
            // CB_Move3
            //
            CB_Move3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            CB_Move3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            CB_Move3.FormattingEnabled = true;
            CB_Move3.Location = new System.Drawing.Point(10, 56);
            CB_Move3.Name = "CB_Move3";
            CB_Move3.Size = new System.Drawing.Size(152, 23);
            CB_Move3.TabIndex = 2;
            CB_Move3.SelectedIndexChanged += FieldChanged;
            //
            // CB_Move4
            //
            CB_Move4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            CB_Move4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            CB_Move4.FormattingEnabled = true;
            CB_Move4.Location = new System.Drawing.Point(176, 56);
            CB_Move4.Name = "CB_Move4";
            CB_Move4.Size = new System.Drawing.Size(152, 23);
            CB_Move4.TabIndex = 3;
            CB_Move4.SelectedIndexChanged += FieldChanged;
            //
            // P_SlotButtons
            //
            P_SlotButtons.Controls.Add(B_ClearSlot);
            P_SlotButtons.Controls.Add(B_ImportPKM);
            P_SlotButtons.Controls.Add(B_DumpPKM);
            P_SlotButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            P_SlotButtons.Location = new System.Drawing.Point(6, 318);
            P_SlotButtons.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            P_SlotButtons.Name = "P_SlotButtons";
            P_SlotButtons.Size = new System.Drawing.Size(338, 32);
            P_SlotButtons.TabIndex = 2;
            //
            // B_ClearSlot
            //
            B_ClearSlot.Location = new System.Drawing.Point(0, 2);
            B_ClearSlot.Name = "B_ClearSlot";
            B_ClearSlot.Size = new System.Drawing.Size(110, 28);
            B_ClearSlot.TabIndex = 0;
            B_ClearSlot.Text = "Clear Slot";
            B_ClearSlot.UseVisualStyleBackColor = true;
            B_ClearSlot.Click += B_ClearSlot_Click;
            //
            // B_ImportPKM
            //
            B_ImportPKM.Location = new System.Drawing.Point(114, 2);
            B_ImportPKM.Name = "B_ImportPKM";
            B_ImportPKM.Size = new System.Drawing.Size(110, 28);
            B_ImportPKM.TabIndex = 1;
            B_ImportPKM.Text = "Import PKM";
            B_ImportPKM.UseVisualStyleBackColor = true;
            B_ImportPKM.Click += B_ImportPKM_Click;
            //
            // B_DumpPKM
            //
            B_DumpPKM.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            B_DumpPKM.Location = new System.Drawing.Point(228, 2);
            B_DumpPKM.Name = "B_DumpPKM";
            B_DumpPKM.Size = new System.Drawing.Size(110, 28);
            B_DumpPKM.TabIndex = 2;
            B_DumpPKM.Text = "Export Set";
            B_DumpPKM.UseVisualStyleBackColor = true;
            B_DumpPKM.Click += B_DumpPKM_Click;
            //
            // B_Cancel
            //
            B_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            B_Cancel.Location = new System.Drawing.Point(624, 396);
            B_Cancel.Name = "B_Cancel";
            B_Cancel.Size = new System.Drawing.Size(88, 28);
            B_Cancel.TabIndex = 3;
            B_Cancel.Text = "Cancel";
            B_Cancel.UseVisualStyleBackColor = true;
            B_Cancel.Click += B_Cancel_Click;
            //
            // B_Close
            //
            B_Close.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            B_Close.Location = new System.Drawing.Point(718, 396);
            B_Close.Name = "B_Close";
            B_Close.Size = new System.Drawing.Size(88, 28);
            B_Close.TabIndex = 4;
            B_Close.Text = "Save";
            B_Close.UseVisualStyleBackColor = true;
            B_Close.Click += B_Close_Click;
            //
            // SAV_HallOfFame
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            ClientSize = new System.Drawing.Size(816, 434);
            Controls.Add(B_Close);
            Controls.Add(B_Cancel);
            Controls.Add(GB_Entry);
            Controls.Add(TLP_Middle);
            Controls.Add(LB_DataEntry);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Icon = Properties.Resources.Icon;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SAV_HallOfFame";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Hall of Fame Editor";
            TLP_Middle.ResumeLayout(false);
            TLP_Middle.PerformLayout();
            TLP_Meta.ResumeLayout(false);
            TLP_Meta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUD_TotalClears).EndInit();
            P_EntryNumLabel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)NUD_EntryNumber).EndInit();
            FLP_Actions.ResumeLayout(false);
            GB_Entry.ResumeLayout(false);
            TLP_Entry.ResumeLayout(false);
            TLP_Entry.PerformLayout();
            P_TopFields.ResumeLayout(false);
            P_TopFields.PerformLayout();
            TLP_Fields.ResumeLayout(false);
            TLP_Fields.PerformLayout();
            P_SlotLevel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)NUP_PartyIndex).EndInit();
            ((System.ComponentModel.ISupportInitialize)NUD_Level).EndInit();
            P_Species.ResumeLayout(false);
            P_NickLabel.ResumeLayout(false);
            P_OT.ResumeLayout(false);
            P_OT.PerformLayout();
            P_IdLabel.ResumeLayout(false);
            P_IdShiny.ResumeLayout(false);
            P_IdShiny.PerformLayout();
            P_TidLabel.ResumeLayout(false);
            P_TidSid.ResumeLayout(false);
            P_TidSid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)PB_Sprite).EndInit();
            GB_Moves.ResumeLayout(false);
            P_SlotButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ListBox LB_DataEntry;
        private System.Windows.Forms.TableLayoutPanel TLP_Middle;
        private System.Windows.Forms.RichTextBox RTB_Team;
        private System.Windows.Forms.TableLayoutPanel TLP_Meta;
        private System.Windows.Forms.Label L_TotalClears;
        private System.Windows.Forms.NumericUpDown NUD_TotalClears;
        private System.Windows.Forms.Panel P_EntryNumLabel;
        private System.Windows.Forms.Label L_WinCount;
        private System.Windows.Forms.Label L_Victory;
        private System.Windows.Forms.NumericUpDown NUD_EntryNumber;
        private System.Windows.Forms.Label L_Date;
        private System.Windows.Forms.DateTimePicker CAL_Date;
        private System.Windows.Forms.FlowLayoutPanel FLP_Actions;
        private System.Windows.Forms.Button B_SetParty;
        private System.Windows.Forms.Button B_Delete;
        private System.Windows.Forms.Button B_ClearAll;
        private System.Windows.Forms.Button B_DumpTeam;
        private System.Windows.Forms.Button B_CopyText;
        private System.Windows.Forms.GroupBox GB_Entry;
        private System.Windows.Forms.TableLayoutPanel TLP_Entry;
        private System.Windows.Forms.Panel P_TopFields;
        private System.Windows.Forms.TableLayoutPanel TLP_Fields;
        private System.Windows.Forms.Label L_PartyNum;
        private System.Windows.Forms.Panel P_SlotLevel;
        private System.Windows.Forms.NumericUpDown NUP_PartyIndex;
        private System.Windows.Forms.Label L_Level;
        private System.Windows.Forms.NumericUpDown NUD_Level;
        private System.Windows.Forms.Label Label_Species;
        private System.Windows.Forms.Panel P_Species;
        public System.Windows.Forms.ComboBox CB_Species;
        private System.Windows.Forms.Label Label_Gender;
        private System.Windows.Forms.Label L_Form;
        private System.Windows.Forms.ComboBox CB_Form;
        private System.Windows.Forms.Label L_HeldItem;
        private System.Windows.Forms.ComboBox CB_HeldItem;
        private System.Windows.Forms.Panel P_NickLabel;
        private System.Windows.Forms.Label L_Nickname;
        private System.Windows.Forms.CheckBox CHK_Nicknamed;
        public PKHeX.WinForms.Controls.RenderedString TB_Nickname;
        private System.Windows.Forms.Label L_OT;
        private System.Windows.Forms.Panel P_OT;
        public PKHeX.WinForms.Controls.RenderedString TB_OT;
        private System.Windows.Forms.Label Label_OTGender;
        private System.Windows.Forms.Panel P_IdLabel;
        private System.Windows.Forms.Label L_DV16;
        private System.Windows.Forms.Label L_PID;
        private System.Windows.Forms.Label L_EC;
        private System.Windows.Forms.Panel P_IdShiny;
        private System.Windows.Forms.TextBox TB_HexId;
        private System.Windows.Forms.CheckBox CHK_Shiny;
        private System.Windows.Forms.Panel P_TidLabel;
        private System.Windows.Forms.Label L_TID;
        private System.Windows.Forms.Label L_TIDSID;
        private System.Windows.Forms.Panel P_TidSid;
        private System.Windows.Forms.MaskedTextBox TB_TID;
        private System.Windows.Forms.Label L_SIDSlash;
        private System.Windows.Forms.MaskedTextBox TB_SID;
        private System.Windows.Forms.PictureBox PB_Sprite;
        private System.Windows.Forms.GroupBox GB_Moves;
        private System.Windows.Forms.ComboBox CB_Move1;
        private System.Windows.Forms.ComboBox CB_Move2;
        private System.Windows.Forms.ComboBox CB_Move3;
        private System.Windows.Forms.ComboBox CB_Move4;
        private System.Windows.Forms.Panel P_SlotButtons;
        private System.Windows.Forms.Button B_ClearSlot;
        private System.Windows.Forms.Button B_ImportPKM;
        private System.Windows.Forms.Button B_DumpPKM;
        private System.Windows.Forms.Button B_Cancel;
        private System.Windows.Forms.Button B_Close;
    }
}
