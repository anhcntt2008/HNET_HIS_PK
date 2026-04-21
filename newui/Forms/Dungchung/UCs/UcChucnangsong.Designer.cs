namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
    partial class UcChucnangsong
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcChucnangsong));
            Janus.Windows.GridEX.GridEXLayout grdList_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.txtidsinhton = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txttheodoi_them = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txttheodoi_nuoctieu = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.grdList = new Janus.Windows.GridEX.GridEX();
            this.label8 = new System.Windows.Forms.Label();
            this.txtChieucao = new MaskedTextBox.MaskedTextBox();
            this.txtCannang = new MaskedTextBox.MaskedTextBox();
            this.label50 = new System.Windows.Forms.Label();
            this.txtbmi = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.txtNhommau = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label9 = new System.Windows.Forms.Label();
            this.txtHa = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtNhietDo = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.txtNhipTho = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.txtNhipTim = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.txtMach = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label35 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.cmdxoa = new Janus.Windows.EditControls.UIButton();
            this.cmdThemMoiBN = new Janus.Windows.EditControls.UIButton();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdList)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.txtidsinhton);
            this.splitContainer1.Panel1.Controls.Add(this.txttheodoi_them);
            this.splitContainer1.Panel1.Controls.Add(this.txttheodoi_nuoctieu);
            this.splitContainer1.Panel1.Controls.Add(this.grdList);
            this.splitContainer1.Panel1.Controls.Add(this.label8);
            this.splitContainer1.Panel1.Controls.Add(this.txtChieucao);
            this.splitContainer1.Panel1.Controls.Add(this.txtCannang);
            this.splitContainer1.Panel1.Controls.Add(this.label50);
            this.splitContainer1.Panel1.Controls.Add(this.txtbmi);
            this.splitContainer1.Panel1.Controls.Add(this.txtNhommau);
            this.splitContainer1.Panel1.Controls.Add(this.label9);
            this.splitContainer1.Panel1.Controls.Add(this.txtHa);
            this.splitContainer1.Panel1.Controls.Add(this.txtNhietDo);
            this.splitContainer1.Panel1.Controls.Add(this.txtNhipTho);
            this.splitContainer1.Panel1.Controls.Add(this.txtNhipTim);
            this.splitContainer1.Panel1.Controls.Add(this.txtMach);
            this.splitContainer1.Panel1.Controls.Add(this.label35);
            this.splitContainer1.Panel1.Controls.Add(this.label32);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.label36);
            this.splitContainer1.Panel1.Controls.Add(this.label37);
            this.splitContainer1.Panel1.Controls.Add(this.label39);
            this.splitContainer1.Panel1.Controls.Add(this.label10);
            this.splitContainer1.Panel1.Controls.Add(this.label31);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.cmdxoa);
            this.splitContainer1.Panel2.Controls.Add(this.cmdThemMoiBN);
            this.splitContainer1.Panel2.Controls.Add(this.cmdSave);
            this.splitContainer1.Size = new System.Drawing.Size(660, 454);
            this.splitContainer1.SplitterDistance = 379;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 0;
            // 
            // txtidsinhton
            // 
            this.txtidsinhton.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.txtidsinhton.Location = new System.Drawing.Point(18, 15);
            this.txtidsinhton.MaxLength = 10;
            this.txtidsinhton.Name = "txtidsinhton";
            this.txtidsinhton.Size = new System.Drawing.Size(36, 21);
            this.txtidsinhton.TabIndex = 511;
            this.txtidsinhton.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtidsinhton.Visible = false;
            this.txtidsinhton.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txttheodoi_them
            // 
            this.txttheodoi_them._backcolor = System.Drawing.SystemColors.Control;
            this.txttheodoi_them._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttheodoi_them._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txttheodoi_them.AddValues = true;
            this.txttheodoi_them.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txttheodoi_them.AutoCompleteList")));
            this.txttheodoi_them.CaseSensitive = false;
            this.txttheodoi_them.CompareNoID = true;
            this.txttheodoi_them.DefaultCode = "-1";
            this.txttheodoi_them.DefaultID = "-1";
            this.txttheodoi_them.Drug_ID = null;
            this.txttheodoi_them.ExtraWidth = 0;
            this.txttheodoi_them.FillValueAfterSelect = false;
            this.txttheodoi_them.LOAI_DANHMUC = null;
            this.txttheodoi_them.Location = new System.Drawing.Point(103, 164);
            this.txttheodoi_them.MaxHeight = -1;
            this.txttheodoi_them.MinTypedCharacters = 2;
            this.txttheodoi_them.MyCode = "-1";
            this.txttheodoi_them.MyID = "-1";
            this.txttheodoi_them.Name = "txttheodoi_them";
            this.txttheodoi_them.RaiseEvent = false;
            this.txttheodoi_them.RaiseEventEnter = false;
            this.txttheodoi_them.RaiseEventEnterWhenEmpty = false;
            this.txttheodoi_them.SelectedIndex = -1;
            this.txttheodoi_them.Size = new System.Drawing.Size(535, 21);
            this.txttheodoi_them.splitChar = '@';
            this.txttheodoi_them.splitCharIDAndCode = '#';
            this.txttheodoi_them.TabIndex = 10;
            this.txttheodoi_them.TakeCode = false;
            this.txttheodoi_them.txtMyCode = null;
            this.txttheodoi_them.txtMyCode_Edit = null;
            this.txttheodoi_them.txtMyID = null;
            this.txttheodoi_them.txtMyID_Edit = null;
            this.txttheodoi_them.txtMyName = null;
            this.txttheodoi_them.txtMyName_Edit = null;
            this.txttheodoi_them.txtNext = null;
            // 
            // txttheodoi_nuoctieu
            // 
            this.txttheodoi_nuoctieu._backcolor = System.Drawing.SystemColors.Control;
            this.txttheodoi_nuoctieu._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttheodoi_nuoctieu._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txttheodoi_nuoctieu.AddValues = true;
            this.txttheodoi_nuoctieu.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txttheodoi_nuoctieu.AutoCompleteList")));
            this.txttheodoi_nuoctieu.CaseSensitive = false;
            this.txttheodoi_nuoctieu.CompareNoID = true;
            this.txttheodoi_nuoctieu.DefaultCode = "-1";
            this.txttheodoi_nuoctieu.DefaultID = "-1";
            this.txttheodoi_nuoctieu.Drug_ID = null;
            this.txttheodoi_nuoctieu.ExtraWidth = 0;
            this.txttheodoi_nuoctieu.FillValueAfterSelect = false;
            this.txttheodoi_nuoctieu.LOAI_DANHMUC = null;
            this.txttheodoi_nuoctieu.Location = new System.Drawing.Point(103, 137);
            this.txttheodoi_nuoctieu.MaxHeight = -1;
            this.txttheodoi_nuoctieu.MinTypedCharacters = 2;
            this.txttheodoi_nuoctieu.MyCode = "-1";
            this.txttheodoi_nuoctieu.MyID = "-1";
            this.txttheodoi_nuoctieu.Name = "txttheodoi_nuoctieu";
            this.txttheodoi_nuoctieu.RaiseEvent = false;
            this.txttheodoi_nuoctieu.RaiseEventEnter = false;
            this.txttheodoi_nuoctieu.RaiseEventEnterWhenEmpty = false;
            this.txttheodoi_nuoctieu.SelectedIndex = -1;
            this.txttheodoi_nuoctieu.Size = new System.Drawing.Size(535, 21);
            this.txttheodoi_nuoctieu.splitChar = '@';
            this.txttheodoi_nuoctieu.splitCharIDAndCode = '#';
            this.txttheodoi_nuoctieu.TabIndex = 9;
            this.txttheodoi_nuoctieu.TakeCode = false;
            this.txttheodoi_nuoctieu.txtMyCode = null;
            this.txttheodoi_nuoctieu.txtMyCode_Edit = null;
            this.txttheodoi_nuoctieu.txtMyID = null;
            this.txttheodoi_nuoctieu.txtMyID_Edit = null;
            this.txttheodoi_nuoctieu.txtMyName = null;
            this.txttheodoi_nuoctieu.txtMyName_Edit = null;
            this.txttheodoi_nuoctieu.txtNext = null;
            // 
            // grdList
            // 
            this.grdList.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            this.grdList.AlternatingColors = true;
            grdList_DesignTimeLayout.LayoutString = resources.GetString("grdList_DesignTimeLayout.LayoutString");
            this.grdList.DesignTimeLayout = grdList_DesignTimeLayout;
            this.grdList.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grdList.DynamicFiltering = true;
            this.grdList.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
            this.grdList.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdList.FilterRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grdList.Font = new System.Drawing.Font("Arial", 10F);
            this.grdList.GroupByBoxVisible = false;
            this.grdList.GroupRowFormatStyle.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grdList.GroupRowFormatStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.grdList.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdList.Location = new System.Drawing.Point(0, 191);
            this.grdList.Name = "grdList";
            this.grdList.RowFormatStyle.BackColor = System.Drawing.SystemColors.Control;
            this.grdList.RowHeaderContent = Janus.Windows.GridEX.RowHeaderContent.RowIndex;
            this.grdList.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdList.SelectedFormatStyle.BackColor = System.Drawing.SystemColors.Control;
            this.grdList.Size = new System.Drawing.Size(660, 188);
            this.grdList.TabIndex = 508;
            this.grdList.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
            this.grdList.TotalRowFormatStyle.BackColor = System.Drawing.SystemColors.Info;
            this.grdList.TotalRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdList.TotalRowFormatStyle.ForeColor = System.Drawing.Color.Black;
            this.grdList.UseGroupRowSelector = true;
            this.grdList.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            this.grdList.DoubleClick += new System.EventHandler(this.grdList_DoubleClick);
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label8.Location = new System.Drawing.Point(85, 5);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(538, 41);
            this.label8.TabIndex = 507;
            this.label8.Text = "Chỉ số sinh tồn";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtChieucao
            // 
            this.txtChieucao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtChieucao.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChieucao.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.txtChieucao.Location = new System.Drawing.Point(531, 80);
            this.txtChieucao.Masked = MaskedTextBox.Mask.Decimal;
            this.txtChieucao.Name = "txtChieucao";
            this.txtChieucao.Size = new System.Drawing.Size(107, 21);
            this.txtChieucao.TabIndex = 5;
            this.txtChieucao.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtChieucao.Leave += new System.EventHandler(this.txtChieucao_Leave);
            // 
            // txtCannang
            // 
            this.txtCannang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCannang.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCannang.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.txtCannang.Location = new System.Drawing.Point(318, 80);
            this.txtCannang.Masked = MaskedTextBox.Mask.Decimal;
            this.txtCannang.MaxLength = 4;
            this.txtCannang.Name = "txtCannang";
            this.txtCannang.Size = new System.Drawing.Size(113, 21);
            this.txtCannang.TabIndex = 4;
            this.txtCannang.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCannang.Leave += new System.EventHandler(this.txtCannang_Leave);
            // 
            // label50
            // 
            this.label50.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label50.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label50.Location = new System.Drawing.Point(446, 108);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(80, 24);
            this.label50.TabIndex = 485;
            this.label50.Text = "Chỉ số BMI:";
            this.label50.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtbmi
            // 
            this.txtbmi.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.txtbmi.Location = new System.Drawing.Point(531, 109);
            this.txtbmi.MaxLength = 5;
            this.txtbmi.Name = "txtbmi";
            this.txtbmi.Numeric = true;
            this.txtbmi.ReadOnly = true;
            this.txtbmi.Size = new System.Drawing.Size(107, 21);
            this.txtbmi.TabIndex = 8;
            this.txtbmi.TabStop = false;
            this.txtbmi.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtbmi.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txtNhommau
            // 
            this.txtNhommau._backcolor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtNhommau._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNhommau._TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNhommau.AddValues = true;
            this.txtNhommau.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtNhommau.AutoCompleteList")));
            this.txtNhommau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNhommau.CaseSensitive = false;
            this.txtNhommau.CompareNoID = true;
            this.txtNhommau.DefaultCode = "-1";
            this.txtNhommau.DefaultID = "-1";
            this.txtNhommau.Drug_ID = null;
            this.txtNhommau.ExtraWidth = 0;
            this.txtNhommau.FillValueAfterSelect = false;
            this.txtNhommau.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNhommau.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.txtNhommau.LOAI_DANHMUC = "NHOMMAU";
            this.txtNhommau.Location = new System.Drawing.Point(318, 109);
            this.txtNhommau.MaxHeight = 200;
            this.txtNhommau.MinTypedCharacters = 2;
            this.txtNhommau.MyCode = "-1";
            this.txtNhommau.MyID = "-1";
            this.txtNhommau.Name = "txtNhommau";
            this.txtNhommau.RaiseEvent = false;
            this.txtNhommau.RaiseEventEnter = false;
            this.txtNhommau.RaiseEventEnterWhenEmpty = false;
            this.txtNhommau.SelectedIndex = -1;
            this.txtNhommau.Size = new System.Drawing.Size(113, 21);
            this.txtNhommau.splitChar = '@';
            this.txtNhommau.splitCharIDAndCode = '#';
            this.txtNhommau.TabIndex = 7;
            this.txtNhommau.TakeCode = false;
            this.txtNhommau.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtNhommau.txtMyCode = null;
            this.txtNhommau.txtMyCode_Edit = null;
            this.txtNhommau.txtMyID = null;
            this.txtNhommau.txtMyID_Edit = null;
            this.txtNhommau.txtMyName = null;
            this.txtNhommau.txtMyName_Edit = null;
            this.txtNhommau.txtNext = null;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label9.Location = new System.Drawing.Point(33, 51);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(63, 24);
            this.label9.TabIndex = 481;
            this.label9.Text = "Mạch:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtHa
            // 
            this.txtHa.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.txtHa.Location = new System.Drawing.Point(531, 51);
            this.txtHa.MaxLength = 10;
            this.txtHa.Name = "txtHa";
            this.txtHa.Size = new System.Drawing.Size(107, 21);
            this.txtHa.TabIndex = 2;
            this.txtHa.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtHa.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txtNhietDo
            // 
            this.txtNhietDo.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.txtNhietDo.Location = new System.Drawing.Point(318, 51);
            this.txtNhietDo.MaxLength = 4;
            this.txtNhietDo.Name = "txtNhietDo";
            this.txtNhietDo.Size = new System.Drawing.Size(113, 21);
            this.txtNhietDo.TabIndex = 1;
            this.txtNhietDo.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtNhietDo.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txtNhipTho
            // 
            this.txtNhipTho.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.txtNhipTho.Location = new System.Drawing.Point(103, 80);
            this.txtNhipTho.MaxLength = 3;
            this.txtNhipTho.Name = "txtNhipTho";
            this.txtNhipTho.Numeric = true;
            this.txtNhipTho.Size = new System.Drawing.Size(108, 21);
            this.txtNhipTho.TabIndex = 3;
            this.txtNhipTho.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtNhipTho.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txtNhipTim
            // 
            this.txtNhipTim.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.txtNhipTim.Location = new System.Drawing.Point(103, 109);
            this.txtNhipTim.MaxLength = 3;
            this.txtNhipTim.Name = "txtNhipTim";
            this.txtNhipTim.Numeric = true;
            this.txtNhipTim.Size = new System.Drawing.Size(108, 21);
            this.txtNhipTim.TabIndex = 6;
            this.txtNhipTim.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtNhipTim.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txtMach
            // 
            this.txtMach.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.txtMach.Location = new System.Drawing.Point(103, 51);
            this.txtMach.MaxLength = 10;
            this.txtMach.Name = "txtMach";
            this.txtMach.Size = new System.Drawing.Size(108, 21);
            this.txtMach.TabIndex = 0;
            this.txtMach.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtMach.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label35
            // 
            this.label35.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label35.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label35.Location = new System.Drawing.Point(33, 80);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(63, 24);
            this.label35.TabIndex = 471;
            this.label35.Text = "Nhịp thở:";
            this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label32
            // 
            this.label32.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label32.Location = new System.Drawing.Point(438, 80);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(89, 24);
            this.label32.TabIndex = 483;
            this.label32.Text = "Chiều cao:";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(6, 164);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 24);
            this.label2.TabIndex = 470;
            this.label2.Text = "Theo dõi thêm:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(5, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 24);
            this.label1.TabIndex = 470;
            this.label1.Text = "Theo dõi NT:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label36
            // 
            this.label36.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label36.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label36.Location = new System.Drawing.Point(33, 109);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(63, 24);
            this.label36.TabIndex = 470;
            this.label36.Text = "Nhịp tim:";
            this.label36.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label37
            // 
            this.label37.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label37.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label37.Location = new System.Drawing.Point(240, 51);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(72, 24);
            this.label37.TabIndex = 469;
            this.label37.Text = "Nhiệt độ:";
            this.label37.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label39
            // 
            this.label39.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label39.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label39.Location = new System.Drawing.Point(443, 51);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(84, 24);
            this.label39.TabIndex = 468;
            this.label39.Text = "Huyết áp:";
            this.label39.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label10.Location = new System.Drawing.Point(231, 80);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(80, 24);
            this.label10.TabIndex = 482;
            this.label10.Text = "Cân nặng:";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label31
            // 
            this.label31.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label31.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label31.Location = new System.Drawing.Point(215, 109);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(97, 24);
            this.label31.TabIndex = 480;
            this.label31.Text = "Nhóm máu:";
            this.label31.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmdxoa
            // 
            this.cmdxoa.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdxoa.Image = ((System.Drawing.Image)(resources.GetObject("cmdxoa.Image")));
            this.cmdxoa.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdxoa.Location = new System.Drawing.Point(404, 13);
            this.cmdxoa.Name = "cmdxoa";
            this.cmdxoa.Size = new System.Drawing.Size(113, 43);
            this.cmdxoa.TabIndex = 2;
            this.cmdxoa.Text = "Xóa";
            this.cmdxoa.ToolTipText = "Nhấn vào đây để lưu thông tin bệnh nhân";
            this.cmdxoa.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            // 
            // cmdThemMoiBN
            // 
            this.cmdThemMoiBN.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdThemMoiBN.Image = ((System.Drawing.Image)(resources.GetObject("cmdThemMoiBN.Image")));
            this.cmdThemMoiBN.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdThemMoiBN.Location = new System.Drawing.Point(176, 13);
            this.cmdThemMoiBN.Name = "cmdThemMoiBN";
            this.cmdThemMoiBN.Size = new System.Drawing.Size(103, 43);
            this.cmdThemMoiBN.TabIndex = 1;
            this.cmdThemMoiBN.TabStop = false;
            this.cmdThemMoiBN.Text = "&Thêm mới";
            this.cmdThemMoiBN.ToolTipText = "Nhấn vào đây để thêm mới Bệnh nhân";
            this.cmdThemMoiBN.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdThemMoiBN.Click += new System.EventHandler(this.cmdThemMoiBN_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSave.Image = ((System.Drawing.Image)(resources.GetObject("cmdSave.Image")));
            this.cmdSave.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdSave.Location = new System.Drawing.Point(285, 13);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(113, 43);
            this.cmdSave.TabIndex = 0;
            this.cmdSave.Text = "Lưu ";
            this.cmdSave.ToolTipText = "Nhấn vào đây để lưu thông tin bệnh nhân";
            this.cmdSave.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // UcChucnangsong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.Name = "UcChucnangsong";
            this.Size = new System.Drawing.Size(660, 454);
            this.Load += new System.EventHandler(this.UcChucnangsong_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private MaskedTextBox.MaskedTextBox txtChieucao;
        private MaskedTextBox.MaskedTextBox txtCannang;
        private System.Windows.Forms.Label label50;
        private Janus.Windows.GridEX.EditControls.MaskedEditBox txtbmi;
        private HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNhommau;
        private System.Windows.Forms.Label label9;
        private Janus.Windows.GridEX.EditControls.EditBox txtHa;
        private Janus.Windows.GridEX.EditControls.MaskedEditBox txtNhietDo;
        private Janus.Windows.GridEX.EditControls.MaskedEditBox txtNhipTho;
        private Janus.Windows.GridEX.EditControls.MaskedEditBox txtNhipTim;
        private Janus.Windows.GridEX.EditControls.EditBox txtMach;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label31;
        private Janus.Windows.EditControls.UIButton cmdThemMoiBN;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private System.Windows.Forms.Label label8;
        private Janus.Windows.GridEX.GridEX grdList;
        private HIS.UCs.AutoCompleteTextbox_Danhmucchung txttheodoi_them;
        private HIS.UCs.AutoCompleteTextbox_Danhmucchung txttheodoi_nuoctieu;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private Janus.Windows.GridEX.EditControls.EditBox txtidsinhton;
        private Janus.Windows.EditControls.UIButton cmdxoa;
    }
}
