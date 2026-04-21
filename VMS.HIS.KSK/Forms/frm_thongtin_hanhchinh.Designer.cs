namespace VMS.HIS.KSK.Forms
{
    partial class frm_thongtin_hanhchinh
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel5 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel6 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel7 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel8 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_thongtin_hanhchinh));
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.uiGroupBox5 = new Janus.Windows.EditControls.UIGroupBox();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.dtpngaylamviec = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.label8 = new System.Windows.Forms.Label();
            this.txtnghenghiep = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpngaycap = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.label5 = new System.Windows.Forms.Label();
            this.txtcccd = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtcongtac = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txtnghenghieptruoc = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txttiensu_giadinh = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txttiensu_banthan = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label44 = new System.Windows.Forms.Label();
            this.txtdonvicongtac = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtdiachi = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label43 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txttuoi = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtgioitinh = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txthovaten = new Janus.Windows.GridEX.EditControls.EditBox();
            this.imgAnhThe = new System.Windows.Forms.PictureBox();
            this.ctxImge = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuTimAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuXoaAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuLuuAnh = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuLammoianh = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripSeparator();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtImgFile = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.txtstt_rec = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label47 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox5)).BeginInit();
            this.uiGroupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgAnhThe)).BeginInit();
            this.ctxImge.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiStatusBar1
            // 
            this.uiStatusBar1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiStatusBar1.Location = new System.Drawing.Point(0, 642);
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel5.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel5.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel5.Key = "0";
            uiStatusBarPanel5.ProgressBarValue = 0;
            uiStatusBarPanel5.Text = "Ctrl+S: Lưu thông tin";
            uiStatusBarPanel5.Width = 125;
            uiStatusBarPanel6.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel6.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel6.Key = "3";
            uiStatusBarPanel6.ProgressBarValue = 0;
            uiStatusBarPanel6.Text = "Ctrl + L: Khóa dữ liệu";
            uiStatusBarPanel6.Width = 128;
            uiStatusBarPanel7.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel7.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel7.Key = "4";
            uiStatusBarPanel7.ProgressBarValue = 0;
            uiStatusBarPanel7.Text = "F4: In phiếu theo thông tư 14";
            uiStatusBarPanel7.Width = 170;
            uiStatusBarPanel8.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel8.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel8.Key = "2";
            uiStatusBarPanel8.ProgressBarValue = 0;
            uiStatusBarPanel8.Text = "Esc:Thoát";
            uiStatusBarPanel8.Width = 69;
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel5,
            uiStatusBarPanel6,
            uiStatusBarPanel7,
            uiStatusBarPanel8});
            this.uiStatusBar1.PanelsFormatStyle.ForeColor = System.Drawing.Color.Black;
            this.uiStatusBar1.Size = new System.Drawing.Size(669, 23);
            this.uiStatusBar1.TabIndex = 3;
            // 
            // uiGroupBox5
            // 
            this.uiGroupBox5.Controls.Add(this.cmdSave);
            this.uiGroupBox5.Controls.Add(this.cmdExit);
            this.uiGroupBox5.Controls.Add(this.dtpngaylamviec);
            this.uiGroupBox5.Controls.Add(this.label8);
            this.uiGroupBox5.Controls.Add(this.txtnghenghiep);
            this.uiGroupBox5.Controls.Add(this.label6);
            this.uiGroupBox5.Controls.Add(this.dtpngaycap);
            this.uiGroupBox5.Controls.Add(this.label5);
            this.uiGroupBox5.Controls.Add(this.txtcccd);
            this.uiGroupBox5.Controls.Add(this.label7);
            this.uiGroupBox5.Controls.Add(this.txtcongtac);
            this.uiGroupBox5.Controls.Add(this.txtnghenghieptruoc);
            this.uiGroupBox5.Controls.Add(this.txttiensu_giadinh);
            this.uiGroupBox5.Controls.Add(this.txttiensu_banthan);
            this.uiGroupBox5.Controls.Add(this.label44);
            this.uiGroupBox5.Controls.Add(this.txtdonvicongtac);
            this.uiGroupBox5.Controls.Add(this.txtdiachi);
            this.uiGroupBox5.Controls.Add(this.label43);
            this.uiGroupBox5.Controls.Add(this.label3);
            this.uiGroupBox5.Controls.Add(this.label2);
            this.uiGroupBox5.Controls.Add(this.txttuoi);
            this.uiGroupBox5.Controls.Add(this.txtgioitinh);
            this.uiGroupBox5.Controls.Add(this.txthovaten);
            this.uiGroupBox5.Controls.Add(this.imgAnhThe);
            this.uiGroupBox5.Controls.Add(this.label4);
            this.uiGroupBox5.Controls.Add(this.label1);
            this.uiGroupBox5.Controls.Add(this.txtImgFile);
            this.uiGroupBox5.Controls.Add(this.txtstt_rec);
            this.uiGroupBox5.Controls.Add(this.label47);
            this.uiGroupBox5.Controls.Add(this.label46);
            this.uiGroupBox5.Controls.Add(this.label9);
            this.uiGroupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiGroupBox5.FormatStyle.FontBold = Janus.Windows.UI.TriState.True;
            this.uiGroupBox5.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox5.Name = "uiGroupBox5";
            this.uiGroupBox5.Size = new System.Drawing.Size(669, 642);
            this.uiGroupBox5.TabIndex = 4;
            this.uiGroupBox5.Text = "Thông tin hành chính";
            this.uiGroupBox5.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
            // 
            // cmdSave
            // 
            this.cmdSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSave.Image = ((System.Drawing.Image)(resources.GetObject("cmdSave.Image")));
            this.cmdSave.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdSave.Location = new System.Drawing.Point(191, 604);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(138, 35);
            this.cmdSave.TabIndex = 388;
            this.cmdSave.Text = "Ghi (Ctrl+S)";
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExit.Image = ((System.Drawing.Image)(resources.GetObject("cmdExit.Image")));
            this.cmdExit.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdExit.Location = new System.Drawing.Point(336, 604);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(138, 35);
            this.cmdExit.TabIndex = 389;
            this.cmdExit.TabStop = false;
            this.cmdExit.Text = "Thoát(Esc)";
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // dtpngaylamviec
            // 
            this.dtpngaylamviec.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpngaylamviec.CustomFormat = "dd/MM/yyyy";
            this.dtpngaylamviec.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtpngaylamviec.DropDownCalendar.FirstMonth = new System.DateTime(2013, 12, 1, 0, 0, 0, 0);
            this.dtpngaylamviec.DropDownCalendar.Name = "";
            this.dtpngaylamviec.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpngaylamviec.ForeColor = System.Drawing.Color.Red;
            this.dtpngaylamviec.Location = new System.Drawing.Point(477, 264);
            this.dtpngaylamviec.Name = "dtpngaylamviec";
            this.dtpngaylamviec.Size = new System.Drawing.Size(165, 22);
            this.dtpngaylamviec.TabIndex = 387;
            this.dtpngaylamviec.Value = new System.DateTime(2013, 9, 23, 0, 0, 0, 0);
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.MediumBlue;
            this.label8.Location = new System.Drawing.Point(474, 226);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(171, 34);
            this.label8.TabIndex = 386;
            this.label8.Text = "8. Ngày bắt đầu vào học, làm việc";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtnghenghiep
            // 
            this.txtnghenghiep._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtnghenghiep._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnghenghiep._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtnghenghiep.AddValues = true;
            this.txtnghenghiep.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtnghenghiep.AutoCompleteList")));
            this.txtnghenghiep.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnghenghiep.CaseSensitive = false;
            this.txtnghenghiep.CompareNoID = true;
            this.txtnghenghiep.DefaultCode = "-1";
            this.txtnghenghiep.DefaultID = "-1";
            this.txtnghenghiep.Drug_ID = null;
            this.txtnghenghiep.ExtraWidth = 0;
            this.txtnghenghiep.FillValueAfterSelect = false;
            this.txtnghenghiep.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnghenghiep.ForeColor = System.Drawing.Color.Red;
            this.txtnghenghiep.LOAI_DANHMUC = "NGHE_NGHIEP";
            this.txtnghenghiep.Location = new System.Drawing.Point(9, 221);
            this.txtnghenghiep.MaxHeight = 150;
            this.txtnghenghiep.MinTypedCharacters = 2;
            this.txtnghenghiep.MyCode = "-1";
            this.txtnghenghiep.MyID = "-1";
            this.txtnghenghiep.Name = "txtnghenghiep";
            this.txtnghenghiep.RaiseEvent = false;
            this.txtnghenghiep.RaiseEventEnter = false;
            this.txtnghenghiep.RaiseEventEnterWhenEmpty = false;
            this.txtnghenghiep.SelectedIndex = -1;
            this.txtnghenghiep.Size = new System.Drawing.Size(452, 22);
            this.txtnghenghiep.splitChar = '@';
            this.txtnghenghiep.splitCharIDAndCode = '#';
            this.txtnghenghiep.TabIndex = 385;
            this.txtnghenghiep.TakeCode = false;
            this.txtnghenghiep.txtMyCode = null;
            this.txtnghenghiep.txtMyCode_Edit = null;
            this.txtnghenghiep.txtMyID = null;
            this.txtnghenghiep.txtMyID_Edit = null;
            this.txtnghenghiep.txtMyName = null;
            this.txtnghenghiep.txtMyName_Edit = null;
            this.txtnghenghiep.txtNext = null;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.MediumBlue;
            this.label6.Location = new System.Drawing.Point(9, 201);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(182, 17);
            this.label6.TabIndex = 384;
            this.label6.Text = "6. Nghề nghiệp";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpngaycap
            // 
            this.dtpngaycap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.dtpngaycap.CustomFormat = "dd/MM/yyyy";
            this.dtpngaycap.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtpngaycap.DropDownCalendar.FirstMonth = new System.DateTime(2013, 12, 1, 0, 0, 0, 0);
            this.dtpngaycap.DropDownCalendar.Name = "";
            this.dtpngaycap.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpngaycap.ForeColor = System.Drawing.Color.Red;
            this.dtpngaycap.Location = new System.Drawing.Point(292, 92);
            this.dtpngaycap.Name = "dtpngaycap";
            this.dtpngaycap.Size = new System.Drawing.Size(169, 22);
            this.dtpngaycap.TabIndex = 382;
            this.dtpngaycap.Value = new System.DateTime(2013, 9, 23, 0, 0, 0, 0);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.MediumBlue;
            this.label5.Location = new System.Drawing.Point(292, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(166, 17);
            this.label5.TabIndex = 381;
            this.label5.Text = "cấp ngày";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtcccd
            // 
            this.txtcccd.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcccd.ForeColor = System.Drawing.Color.Red;
            this.txtcccd.Location = new System.Drawing.Point(9, 92);
            this.txtcccd.Name = "txtcccd";
            this.txtcccd.Size = new System.Drawing.Size(263, 22);
            this.txtcccd.TabIndex = 380;
            this.txtcccd.Text = "Nam";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.MediumBlue;
            this.label7.Location = new System.Drawing.Point(9, 245);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(182, 17);
            this.label7.TabIndex = 378;
            this.label7.Text = "7. Nơi công tác, học tập";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtcongtac
            // 
            this.txtcongtac._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtcongtac._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcongtac._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtcongtac.AddValues = true;
            this.txtcongtac.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtcongtac.AutoCompleteList")));
            this.txtcongtac.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcongtac.CaseSensitive = false;
            this.txtcongtac.CompareNoID = true;
            this.txtcongtac.DefaultCode = "-1";
            this.txtcongtac.DefaultID = "-1";
            this.txtcongtac.Drug_ID = null;
            this.txtcongtac.ExtraWidth = 0;
            this.txtcongtac.FillValueAfterSelect = false;
            this.txtcongtac.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcongtac.ForeColor = System.Drawing.Color.Red;
            this.txtcongtac.LOAI_DANHMUC = "NOI_CONGTAC";
            this.txtcongtac.Location = new System.Drawing.Point(9, 263);
            this.txtcongtac.MaxHeight = 150;
            this.txtcongtac.MinTypedCharacters = 2;
            this.txtcongtac.MyCode = "-1";
            this.txtcongtac.MyID = "-1";
            this.txtcongtac.Name = "txtcongtac";
            this.txtcongtac.RaiseEvent = false;
            this.txtcongtac.RaiseEventEnter = false;
            this.txtcongtac.RaiseEventEnterWhenEmpty = false;
            this.txtcongtac.SelectedIndex = -1;
            this.txtcongtac.Size = new System.Drawing.Size(452, 22);
            this.txtcongtac.splitChar = '@';
            this.txtcongtac.splitCharIDAndCode = '#';
            this.txtcongtac.TabIndex = 377;
            this.txtcongtac.TakeCode = false;
            this.txtcongtac.txtMyCode = null;
            this.txtcongtac.txtMyCode_Edit = null;
            this.txtcongtac.txtMyID = null;
            this.txtcongtac.txtMyID_Edit = null;
            this.txtcongtac.txtMyName = null;
            this.txtcongtac.txtMyName_Edit = null;
            this.txtcongtac.txtNext = null;
            // 
            // txtnghenghieptruoc
            // 
            this.txtnghenghieptruoc._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtnghenghieptruoc._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnghenghieptruoc._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtnghenghieptruoc.AddValues = true;
            this.txtnghenghieptruoc.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtnghenghieptruoc.AutoCompleteList")));
            this.txtnghenghieptruoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnghenghieptruoc.CaseSensitive = false;
            this.txtnghenghieptruoc.CompareNoID = true;
            this.txtnghenghieptruoc.DefaultCode = "-1";
            this.txtnghenghieptruoc.DefaultID = "-1";
            this.txtnghenghieptruoc.Drug_ID = null;
            this.txtnghenghieptruoc.ExtraWidth = 0;
            this.txtnghenghieptruoc.FillValueAfterSelect = false;
            this.txtnghenghieptruoc.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnghenghieptruoc.ForeColor = System.Drawing.Color.Red;
            this.txtnghenghieptruoc.LOAI_DANHMUC = "NGHE_NGHIEP_TRUOC";
            this.txtnghenghieptruoc.Location = new System.Drawing.Point(9, 328);
            this.txtnghenghieptruoc.MaxHeight = 150;
            this.txtnghenghieptruoc.MinTypedCharacters = 2;
            this.txtnghenghieptruoc.Multiline = true;
            this.txtnghenghieptruoc.MyCode = "-1";
            this.txtnghenghieptruoc.MyID = "-1";
            this.txtnghenghieptruoc.Name = "txtnghenghieptruoc";
            this.txtnghenghieptruoc.RaiseEvent = false;
            this.txtnghenghieptruoc.RaiseEventEnter = false;
            this.txtnghenghieptruoc.RaiseEventEnterWhenEmpty = false;
            this.txtnghenghieptruoc.SelectedIndex = -1;
            this.txtnghenghieptruoc.Size = new System.Drawing.Size(633, 77);
            this.txtnghenghieptruoc.splitChar = '@';
            this.txtnghenghieptruoc.splitCharIDAndCode = '#';
            this.txtnghenghieptruoc.TabIndex = 377;
            this.txtnghenghieptruoc.TakeCode = false;
            this.txtnghenghieptruoc.txtMyCode = null;
            this.txtnghenghieptruoc.txtMyCode_Edit = null;
            this.txtnghenghieptruoc.txtMyID = null;
            this.txtnghenghieptruoc.txtMyID_Edit = null;
            this.txtnghenghieptruoc.txtMyName = null;
            this.txtnghenghieptruoc.txtMyName_Edit = null;
            this.txtnghenghieptruoc.txtNext = null;
            // 
            // txttiensu_giadinh
            // 
            this.txttiensu_giadinh._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txttiensu_giadinh._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttiensu_giadinh._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txttiensu_giadinh.AddValues = true;
            this.txttiensu_giadinh.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txttiensu_giadinh.AutoCompleteList")));
            this.txttiensu_giadinh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttiensu_giadinh.CaseSensitive = false;
            this.txttiensu_giadinh.CompareNoID = true;
            this.txttiensu_giadinh.DefaultCode = "-1";
            this.txttiensu_giadinh.DefaultID = "-1";
            this.txttiensu_giadinh.Drug_ID = null;
            this.txttiensu_giadinh.ExtraWidth = 0;
            this.txttiensu_giadinh.FillValueAfterSelect = false;
            this.txttiensu_giadinh.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttiensu_giadinh.ForeColor = System.Drawing.Color.Red;
            this.txttiensu_giadinh.LOAI_DANHMUC = "KSK_TIENSUBENH";
            this.txttiensu_giadinh.Location = new System.Drawing.Point(9, 426);
            this.txttiensu_giadinh.MaxHeight = 150;
            this.txttiensu_giadinh.MinTypedCharacters = 2;
            this.txttiensu_giadinh.Multiline = true;
            this.txttiensu_giadinh.MyCode = "-1";
            this.txttiensu_giadinh.MyID = "-1";
            this.txttiensu_giadinh.Name = "txttiensu_giadinh";
            this.txttiensu_giadinh.RaiseEvent = false;
            this.txttiensu_giadinh.RaiseEventEnter = false;
            this.txttiensu_giadinh.RaiseEventEnterWhenEmpty = false;
            this.txttiensu_giadinh.SelectedIndex = -1;
            this.txttiensu_giadinh.Size = new System.Drawing.Size(633, 77);
            this.txttiensu_giadinh.splitChar = '@';
            this.txttiensu_giadinh.splitCharIDAndCode = '#';
            this.txttiensu_giadinh.TabIndex = 377;
            this.txttiensu_giadinh.TakeCode = false;
            this.txttiensu_giadinh.txtMyCode = null;
            this.txttiensu_giadinh.txtMyCode_Edit = null;
            this.txttiensu_giadinh.txtMyID = null;
            this.txttiensu_giadinh.txtMyID_Edit = null;
            this.txttiensu_giadinh.txtMyName = null;
            this.txttiensu_giadinh.txtMyName_Edit = null;
            this.txttiensu_giadinh.txtNext = null;
            // 
            // txttiensu_banthan
            // 
            this.txttiensu_banthan._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txttiensu_banthan._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttiensu_banthan._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txttiensu_banthan.AddValues = true;
            this.txttiensu_banthan.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txttiensu_banthan.AutoCompleteList")));
            this.txttiensu_banthan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttiensu_banthan.CaseSensitive = false;
            this.txttiensu_banthan.CompareNoID = true;
            this.txttiensu_banthan.DefaultCode = "-1";
            this.txttiensu_banthan.DefaultID = "-1";
            this.txttiensu_banthan.Drug_ID = null;
            this.txttiensu_banthan.ExtraWidth = 0;
            this.txttiensu_banthan.FillValueAfterSelect = false;
            this.txttiensu_banthan.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttiensu_banthan.ForeColor = System.Drawing.Color.Red;
            this.txttiensu_banthan.LOAI_DANHMUC = "KSK_TIENSUBENH";
            this.txttiensu_banthan.Location = new System.Drawing.Point(9, 523);
            this.txttiensu_banthan.MaxHeight = 150;
            this.txttiensu_banthan.MinTypedCharacters = 2;
            this.txttiensu_banthan.Multiline = true;
            this.txttiensu_banthan.MyCode = "-1";
            this.txttiensu_banthan.MyID = "-1";
            this.txttiensu_banthan.Name = "txttiensu_banthan";
            this.txttiensu_banthan.RaiseEvent = false;
            this.txttiensu_banthan.RaiseEventEnter = false;
            this.txttiensu_banthan.RaiseEventEnterWhenEmpty = false;
            this.txttiensu_banthan.SelectedIndex = -1;
            this.txttiensu_banthan.Size = new System.Drawing.Size(633, 77);
            this.txttiensu_banthan.splitChar = '@';
            this.txttiensu_banthan.splitCharIDAndCode = '#';
            this.txttiensu_banthan.TabIndex = 2;
            this.txttiensu_banthan.TakeCode = false;
            this.txttiensu_banthan.txtMyCode = null;
            this.txttiensu_banthan.txtMyCode_Edit = null;
            this.txttiensu_banthan.txtMyID = null;
            this.txttiensu_banthan.txtMyID_Edit = null;
            this.txttiensu_banthan.txtMyName = null;
            this.txttiensu_banthan.txtMyName_Edit = null;
            this.txttiensu_banthan.txtNext = null;
            // 
            // label44
            // 
            this.label44.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.ForeColor = System.Drawing.Color.MediumBlue;
            this.label44.Location = new System.Drawing.Point(9, 158);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(182, 17);
            this.label44.TabIndex = 376;
            this.label44.Text = "5. Chỗ ở hiện tại";
            this.label44.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtdonvicongtac
            // 
            this.txtdonvicongtac.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdonvicongtac.ForeColor = System.Drawing.Color.Red;
            this.txtdonvicongtac.Location = new System.Drawing.Point(9, 177);
            this.txtdonvicongtac.Name = "txtdonvicongtac";
            this.txtdonvicongtac.Size = new System.Drawing.Size(452, 22);
            this.txtdonvicongtac.TabIndex = 375;
            this.txtdonvicongtac.Text = "Công ty Sam Sung Việt Nam";
            // 
            // txtdiachi
            // 
            this.txtdiachi.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdiachi.ForeColor = System.Drawing.Color.Red;
            this.txtdiachi.Location = new System.Drawing.Point(9, 134);
            this.txtdiachi.Name = "txtdiachi";
            this.txtdiachi.Size = new System.Drawing.Size(452, 22);
            this.txtdiachi.TabIndex = 374;
            this.txtdiachi.Text = "Nghĩa lâm - Nghĩa Hưng - Nam Định";
            // 
            // label43
            // 
            this.label43.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label43.ForeColor = System.Drawing.Color.MediumBlue;
            this.label43.Location = new System.Drawing.Point(9, 116);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(446, 17);
            this.label43.TabIndex = 373;
            this.label43.Text = "4. Hộ khẩu thường trú";
            this.label43.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.MediumBlue;
            this.label3.Location = new System.Drawing.Point(391, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 17);
            this.label3.TabIndex = 372;
            this.label3.Text = "Tuổi";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.MediumBlue;
            this.label2.Location = new System.Drawing.Point(292, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 17);
            this.label2.TabIndex = 371;
            this.label2.Text = "2. Giới tính";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txttuoi
            // 
            this.txttuoi.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttuoi.ForeColor = System.Drawing.Color.Red;
            this.txttuoi.Location = new System.Drawing.Point(391, 44);
            this.txttuoi.Name = "txttuoi";
            this.txttuoi.Size = new System.Drawing.Size(70, 22);
            this.txttuoi.TabIndex = 370;
            this.txttuoi.Text = "1990";
            // 
            // txtgioitinh
            // 
            this.txtgioitinh.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtgioitinh.ForeColor = System.Drawing.Color.Red;
            this.txtgioitinh.Location = new System.Drawing.Point(292, 44);
            this.txtgioitinh.Name = "txtgioitinh";
            this.txtgioitinh.Size = new System.Drawing.Size(67, 22);
            this.txtgioitinh.TabIndex = 369;
            this.txtgioitinh.Text = "Nam";
            // 
            // txthovaten
            // 
            this.txthovaten.BackColor = System.Drawing.Color.LemonChiffon;
            this.txthovaten.ButtonFont = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txthovaten.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.txthovaten.ForeColor = System.Drawing.Color.Red;
            this.txthovaten.Location = new System.Drawing.Point(9, 41);
            this.txthovaten.Multiline = true;
            this.txthovaten.Name = "txthovaten";
            this.txthovaten.Size = new System.Drawing.Size(263, 25);
            this.txthovaten.TabIndex = 367;
            this.txthovaten.Text = "NGUYỄN THÀNH TUẤN HƯNG";
            this.txthovaten.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txthovaten.UseCompatibleTextRendering = true;
            // 
            // imgAnhThe
            // 
            this.imgAnhThe.BackColor = System.Drawing.Color.LemonChiffon;
            this.imgAnhThe.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.imgAnhThe.ContextMenuStrip = this.ctxImge;
            this.imgAnhThe.Location = new System.Drawing.Point(477, 23);
            this.imgAnhThe.Name = "imgAnhThe";
            this.imgAnhThe.Size = new System.Drawing.Size(168, 195);
            this.imgAnhThe.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgAnhThe.TabIndex = 0;
            this.imgAnhThe.TabStop = false;
            // 
            // ctxImge
            // 
            this.ctxImge.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTimAnh,
            this.toolStripMenuItem4,
            this.mnuXoaAnh,
            this.toolStripMenuItem5,
            this.mnuLuuAnh,
            this.toolStripMenuItem6,
            this.mnuLammoianh,
            this.toolStripMenuItem7});
            this.ctxImge.Name = "ctxImge";
            this.ctxImge.Size = new System.Drawing.Size(122, 116);
            // 
            // mnuTimAnh
            // 
            this.mnuTimAnh.Name = "mnuTimAnh";
            this.mnuTimAnh.Size = new System.Drawing.Size(121, 22);
            this.mnuTimAnh.Text = "Tìm ảnh";
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(118, 6);
            // 
            // mnuXoaAnh
            // 
            this.mnuXoaAnh.Name = "mnuXoaAnh";
            this.mnuXoaAnh.Size = new System.Drawing.Size(121, 22);
            this.mnuXoaAnh.Text = "Xóa ảnh";
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(118, 6);
            // 
            // mnuLuuAnh
            // 
            this.mnuLuuAnh.Name = "mnuLuuAnh";
            this.mnuLuuAnh.Size = new System.Drawing.Size(121, 22);
            this.mnuLuuAnh.Text = "Lưu ảnh";
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(118, 6);
            // 
            // mnuLammoianh
            // 
            this.mnuLammoianh.Name = "mnuLammoianh";
            this.mnuLammoianh.Size = new System.Drawing.Size(121, 22);
            this.mnuLammoianh.Text = "Làm mới";
            // 
            // toolStripMenuItem7
            // 
            this.toolStripMenuItem7.Name = "toolStripMenuItem7";
            this.toolStripMenuItem7.Size = new System.Drawing.Size(118, 6);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.MediumBlue;
            this.label4.Location = new System.Drawing.Point(9, 72);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(220, 17);
            this.label4.TabIndex = 368;
            this.label4.Text = "3. Số CMND hoặc hộ chiếu";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.MediumBlue;
            this.label1.Location = new System.Drawing.Point(9, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(220, 17);
            this.label1.TabIndex = 368;
            this.label1.Text = "1. Họ và tên (chữ in hoa)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtImgFile
            // 
            this.txtImgFile.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtImgFile.Location = new System.Drawing.Point(490, 72);
            this.txtImgFile.Name = "txtImgFile";
            this.txtImgFile.Size = new System.Drawing.Size(123, 22);
            this.txtImgFile.TabIndex = 379;
            this.txtImgFile.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtImgFile.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            // 
            // txtstt_rec
            // 
            this.txtstt_rec.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtstt_rec.Location = new System.Drawing.Point(520, 73);
            this.txtstt_rec.Name = "txtstt_rec";
            this.txtstt_rec.ReadOnly = true;
            this.txtstt_rec.Size = new System.Drawing.Size(68, 22);
            this.txtstt_rec.TabIndex = 370;
            // 
            // label47
            // 
            this.label47.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label47.ForeColor = System.Drawing.Color.MediumBlue;
            this.label47.Location = new System.Drawing.Point(9, 505);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(633, 19);
            this.label47.TabIndex = 378;
            this.label47.Text = "11. Tiền sử bệnh, tật bản thân";
            this.label47.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label46
            // 
            this.label46.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label46.ForeColor = System.Drawing.Color.MediumBlue;
            this.label46.Location = new System.Drawing.Point(9, 408);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(633, 17);
            this.label46.TabIndex = 378;
            this.label46.Text = "10. Tiền sử bệnh, tật của gia đình";
            this.label46.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.MediumBlue;
            this.label9.Location = new System.Drawing.Point(9, 287);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(633, 40);
            this.label9.TabIndex = 378;
            this.label9.Text = "9. Nghề, công việc trước đây (Liệt kê các công việc đã làm trong 10 năm gần đây, " +
    "tính từ thời điểm gần nhất)";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frm_thongtin_hanhchinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(669, 665);
            this.Controls.Add(this.uiGroupBox5);
            this.Controls.Add(this.uiStatusBar1);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_thongtin_hanhchinh";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin hành chính";
            this.Load += new System.EventHandler(this.frm_thongtin_hanhchinh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox5)).EndInit();
            this.uiGroupBox5.ResumeLayout(false);
            this.uiGroupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgAnhThe)).EndInit();
            this.ctxImge.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox5;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Label label46;
        private VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txttiensu_giadinh;
        private VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txttiensu_banthan;
        private System.Windows.Forms.Label label44;
        private Janus.Windows.GridEX.EditControls.EditBox txtdonvicongtac;
        private Janus.Windows.GridEX.EditControls.EditBox txtdiachi;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Janus.Windows.GridEX.EditControls.EditBox txttuoi;
        private Janus.Windows.GridEX.EditControls.EditBox txtgioitinh;
        public Janus.Windows.GridEX.EditControls.EditBox txthovaten;
        private System.Windows.Forms.PictureBox imgAnhThe;
        private System.Windows.Forms.Label label1;
        private Janus.Windows.GridEX.EditControls.MaskedEditBox txtImgFile;
        private Janus.Windows.GridEX.EditControls.EditBox txtstt_rec;
        private System.Windows.Forms.Label label5;
        private Janus.Windows.GridEX.EditControls.EditBox txtcccd;
        private System.Windows.Forms.Label label4;
        private Janus.Windows.CalendarCombo.CalendarCombo dtpngaycap;
        private Janus.Windows.CalendarCombo.CalendarCombo dtpngaylamviec;
        private System.Windows.Forms.Label label8;
        private VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtnghenghiep;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtcongtac;
        private System.Windows.Forms.Label label9;
        private VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtnghenghieptruoc;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private System.Windows.Forms.ContextMenuStrip ctxImge;
        private System.Windows.Forms.ToolStripMenuItem mnuTimAnh;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem mnuXoaAnh;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem mnuLuuAnh;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem mnuLammoianh;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem7;
    }
}