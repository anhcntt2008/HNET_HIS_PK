namespace VNS.HIS.UI.Forms.NGOAITRU
{
    partial class frm_BienBan_TuChoi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_BienBan_TuChoi));
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.label17 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtbengiaomau = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txtbennhanmau = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txtlydotuchoi = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label2 = new System.Windows.Forms.Label();
            this.lblthongbao = new System.Windows.Forms.Label();
            this.dtpngaytuchoi = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.label4 = new System.Windows.Forms.Label();
            this.cmdinphieu = new Janus.Windows.EditControls.UIButton();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.txtghichu = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label5 = new System.Windows.Forms.Label();
            this.txtid = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtBacsi = new VNS.HIS.UCs.AutoCompleteTextbox();
            this.SuspendLayout();
            // 
            // uiStatusBar1
            // 
            this.uiStatusBar1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiStatusBar1.Location = new System.Drawing.Point(0, 260);
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel5.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel5.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel5.FormatStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            uiStatusBarPanel5.Key = "";
            uiStatusBarPanel5.ProgressBarValue = 0;
            uiStatusBarPanel5.Text = "F4: In phiếu";
            uiStatusBarPanel5.Width = 79;
            uiStatusBarPanel6.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel6.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel6.FormatStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            uiStatusBarPanel6.Key = "";
            uiStatusBarPanel6.ProgressBarValue = 0;
            uiStatusBarPanel6.Text = "Ctrl+S: Lưu lại";
            uiStatusBarPanel6.Width = 93;
            uiStatusBarPanel7.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel7.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel7.FormatStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            uiStatusBarPanel7.Key = "";
            uiStatusBarPanel7.ProgressBarValue = 0;
            uiStatusBarPanel7.Text = "Esc: Thoát Form";
            uiStatusBarPanel7.Width = 105;
            uiStatusBarPanel8.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel8.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel8.FormatStyle.FontBold = Janus.Windows.UI.TriState.True;
            uiStatusBarPanel8.FormatStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            uiStatusBarPanel8.Key = "MSG";
            uiStatusBarPanel8.ProgressBarValue = 0;
            uiStatusBarPanel8.Text = "Thông báo:";
            uiStatusBarPanel8.Width = 77;
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel5,
            uiStatusBarPanel6,
            uiStatusBarPanel7,
            uiStatusBarPanel8});
            this.uiStatusBar1.Size = new System.Drawing.Size(712, 23);
            this.uiStatusBar1.TabIndex = 1;
            this.uiStatusBar1.TabStop = false;
            // 
            // label17
            // 
            this.label17.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label17.Location = new System.Drawing.Point(15, 48);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(90, 37);
            this.label17.TabIndex = 419;
            this.label17.Text = "Đại diện bên giao mẫu:";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label1.Location = new System.Drawing.Point(15, 93);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 37);
            this.label1.TabIndex = 420;
            this.label1.Text = "Đại diện bên nhận mẫu:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtbengiaomau
            // 
            this.txtbengiaomau._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtbengiaomau._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbengiaomau._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtbengiaomau.AddValues = true;
            this.txtbengiaomau.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtbengiaomau.AutoCompleteList")));
            this.txtbengiaomau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbengiaomau.CaseSensitive = false;
            this.txtbengiaomau.CompareNoID = true;
            this.txtbengiaomau.DefaultCode = "-1";
            this.txtbengiaomau.DefaultID = "-1";
            this.txtbengiaomau.Drug_ID = null;
            this.txtbengiaomau.ExtraWidth = 0;
            this.txtbengiaomau.FillValueAfterSelect = false;
            this.txtbengiaomau.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbengiaomau.LOAI_DANHMUC = "MAU_DAIDIEN";
            this.txtbengiaomau.Location = new System.Drawing.Point(108, 46);
            this.txtbengiaomau.MaxHeight = 279;
            this.txtbengiaomau.MinTypedCharacters = 2;
            this.txtbengiaomau.Multiline = true;
            this.txtbengiaomau.MyCode = "-1";
            this.txtbengiaomau.MyID = "-1";
            this.txtbengiaomau.Name = "txtbengiaomau";
            this.txtbengiaomau.RaiseEvent = false;
            this.txtbengiaomau.RaiseEventEnter = false;
            this.txtbengiaomau.RaiseEventEnterWhenEmpty = false;
            this.txtbengiaomau.SelectedIndex = -1;
            this.txtbengiaomau.Size = new System.Drawing.Size(556, 41);
            this.txtbengiaomau.splitChar = '@';
            this.txtbengiaomau.splitCharIDAndCode = '#';
            this.txtbengiaomau.TabIndex = 421;
            this.txtbengiaomau.TakeCode = false;
            this.txtbengiaomau.txtMyCode = null;
            this.txtbengiaomau.txtMyCode_Edit = null;
            this.txtbengiaomau.txtMyID = null;
            this.txtbengiaomau.txtMyID_Edit = null;
            this.txtbengiaomau.txtMyName = null;
            this.txtbengiaomau.txtMyName_Edit = null;
            this.txtbengiaomau.txtNext = null;
            // 
            // txtbennhanmau
            // 
            this.txtbennhanmau._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtbennhanmau._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbennhanmau._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtbennhanmau.AddValues = true;
            this.txtbennhanmau.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtbennhanmau.AutoCompleteList")));
            this.txtbennhanmau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbennhanmau.CaseSensitive = false;
            this.txtbennhanmau.CompareNoID = true;
            this.txtbennhanmau.DefaultCode = "-1";
            this.txtbennhanmau.DefaultID = "-1";
            this.txtbennhanmau.Drug_ID = null;
            this.txtbennhanmau.ExtraWidth = 0;
            this.txtbennhanmau.FillValueAfterSelect = false;
            this.txtbennhanmau.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbennhanmau.LOAI_DANHMUC = "MAU_BENNHAN";
            this.txtbennhanmau.Location = new System.Drawing.Point(108, 90);
            this.txtbennhanmau.MaxHeight = 279;
            this.txtbennhanmau.MinTypedCharacters = 2;
            this.txtbennhanmau.Multiline = true;
            this.txtbennhanmau.MyCode = "-1";
            this.txtbennhanmau.MyID = "-1";
            this.txtbennhanmau.Name = "txtbennhanmau";
            this.txtbennhanmau.RaiseEvent = false;
            this.txtbennhanmau.RaiseEventEnter = false;
            this.txtbennhanmau.RaiseEventEnterWhenEmpty = false;
            this.txtbennhanmau.SelectedIndex = -1;
            this.txtbennhanmau.Size = new System.Drawing.Size(556, 41);
            this.txtbennhanmau.splitChar = '@';
            this.txtbennhanmau.splitCharIDAndCode = '#';
            this.txtbennhanmau.TabIndex = 422;
            this.txtbennhanmau.TakeCode = false;
            this.txtbennhanmau.txtMyCode = null;
            this.txtbennhanmau.txtMyCode_Edit = null;
            this.txtbennhanmau.txtMyID = null;
            this.txtbennhanmau.txtMyID_Edit = null;
            this.txtbennhanmau.txtMyName = null;
            this.txtbennhanmau.txtMyName_Edit = null;
            this.txtbennhanmau.txtNext = null;
            // 
            // txtlydotuchoi
            // 
            this.txtlydotuchoi._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtlydotuchoi._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtlydotuchoi._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtlydotuchoi.AddValues = true;
            this.txtlydotuchoi.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtlydotuchoi.AutoCompleteList")));
            this.txtlydotuchoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtlydotuchoi.CaseSensitive = false;
            this.txtlydotuchoi.CompareNoID = true;
            this.txtlydotuchoi.DefaultCode = "-1";
            this.txtlydotuchoi.DefaultID = "-1";
            this.txtlydotuchoi.Drug_ID = null;
            this.txtlydotuchoi.ExtraWidth = 0;
            this.txtlydotuchoi.FillValueAfterSelect = false;
            this.txtlydotuchoi.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtlydotuchoi.LOAI_DANHMUC = "MAU_LYDOTUCHOI";
            this.txtlydotuchoi.Location = new System.Drawing.Point(108, 134);
            this.txtlydotuchoi.MaxHeight = 279;
            this.txtlydotuchoi.MinTypedCharacters = 2;
            this.txtlydotuchoi.MyCode = "-1";
            this.txtlydotuchoi.MyID = "-1";
            this.txtlydotuchoi.Name = "txtlydotuchoi";
            this.txtlydotuchoi.RaiseEvent = false;
            this.txtlydotuchoi.RaiseEventEnter = false;
            this.txtlydotuchoi.RaiseEventEnterWhenEmpty = false;
            this.txtlydotuchoi.SelectedIndex = -1;
            this.txtlydotuchoi.Size = new System.Drawing.Size(556, 21);
            this.txtlydotuchoi.splitChar = '@';
            this.txtlydotuchoi.splitCharIDAndCode = '#';
            this.txtlydotuchoi.TabIndex = 423;
            this.txtlydotuchoi.TakeCode = false;
            this.txtlydotuchoi.txtMyCode = null;
            this.txtlydotuchoi.txtMyCode_Edit = null;
            this.txtlydotuchoi.txtMyID = null;
            this.txtlydotuchoi.txtMyID_Edit = null;
            this.txtlydotuchoi.txtMyName = null;
            this.txtlydotuchoi.txtMyName_Edit = null;
            this.txtlydotuchoi.txtNext = null;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label2.Location = new System.Drawing.Point(15, 135);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 21);
            this.label2.TabIndex = 424;
            this.label2.Text = "Lý do từ chối:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblthongbao
            // 
            this.lblthongbao.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.lblthongbao.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lblthongbao.Location = new System.Drawing.Point(105, 4);
            this.lblthongbao.Name = "lblthongbao";
            this.lblthongbao.Size = new System.Drawing.Size(559, 42);
            this.lblthongbao.TabIndex = 425;
            this.lblthongbao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpngaytuchoi
            // 
            this.dtpngaytuchoi.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpngaytuchoi.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtpngaytuchoi.DropDownCalendar.Name = "";
            this.dtpngaytuchoi.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            this.dtpngaytuchoi.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpngaytuchoi.Location = new System.Drawing.Point(108, 161);
            this.dtpngaytuchoi.Name = "dtpngaytuchoi";
            this.dtpngaytuchoi.ShowUpDown = true;
            this.dtpngaytuchoi.Size = new System.Drawing.Size(151, 21);
            this.dtpngaytuchoi.TabIndex = 426;
            this.dtpngaytuchoi.TabStop = false;
            this.dtpngaytuchoi.Value = new System.DateTime(2013, 9, 23, 0, 0, 0, 0);
            this.dtpngaytuchoi.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label4.Location = new System.Drawing.Point(8, 161);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 21);
            this.label4.TabIndex = 427;
            this.label4.Text = "Ngày khám:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmdinphieu
            // 
            this.cmdinphieu.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdinphieu.Image = ((System.Drawing.Image)(resources.GetObject("cmdinphieu.Image")));
            this.cmdinphieu.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdinphieu.Location = new System.Drawing.Point(240, 223);
            this.cmdinphieu.Name = "cmdinphieu";
            this.cmdinphieu.Size = new System.Drawing.Size(120, 31);
            this.cmdinphieu.TabIndex = 429;
            this.cmdinphieu.TabStop = false;
            this.cmdinphieu.Text = "In phiếu";
            this.cmdinphieu.ToolTipText = "Nhấn vào đây để thêm mới Bệnh nhân";
            this.cmdinphieu.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdinphieu.Click += new System.EventHandler(this.cmdinphieu_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSave.Image = ((System.Drawing.Image)(resources.GetObject("cmdSave.Image")));
            this.cmdSave.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdSave.Location = new System.Drawing.Point(366, 223);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(129, 31);
            this.cmdSave.TabIndex = 428;
            this.cmdSave.Text = "Cập Nhật";
            this.cmdSave.ToolTipText = "Nhấn vào đây để lưu thông tin bệnh nhân";
            this.cmdSave.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // txtghichu
            // 
            this.txtghichu._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtghichu._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtghichu._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtghichu.AddValues = true;
            this.txtghichu.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtghichu.AutoCompleteList")));
            this.txtghichu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtghichu.CaseSensitive = false;
            this.txtghichu.CompareNoID = true;
            this.txtghichu.DefaultCode = "-1";
            this.txtghichu.DefaultID = "-1";
            this.txtghichu.Drug_ID = null;
            this.txtghichu.ExtraWidth = 0;
            this.txtghichu.FillValueAfterSelect = false;
            this.txtghichu.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtghichu.LOAI_DANHMUC = "MAU_BENNHAN";
            this.txtghichu.Location = new System.Drawing.Point(108, 186);
            this.txtghichu.MaxHeight = 279;
            this.txtghichu.MinTypedCharacters = 2;
            this.txtghichu.Multiline = true;
            this.txtghichu.MyCode = "-1";
            this.txtghichu.MyID = "-1";
            this.txtghichu.Name = "txtghichu";
            this.txtghichu.RaiseEvent = false;
            this.txtghichu.RaiseEventEnter = false;
            this.txtghichu.RaiseEventEnterWhenEmpty = false;
            this.txtghichu.SelectedIndex = -1;
            this.txtghichu.Size = new System.Drawing.Size(556, 29);
            this.txtghichu.splitChar = '@';
            this.txtghichu.splitCharIDAndCode = '#';
            this.txtghichu.TabIndex = 430;
            this.txtghichu.TakeCode = false;
            this.txtghichu.txtMyCode = null;
            this.txtghichu.txtMyCode_Edit = null;
            this.txtghichu.txtMyID = null;
            this.txtghichu.txtMyID_Edit = null;
            this.txtghichu.txtMyName = null;
            this.txtghichu.txtMyName_Edit = null;
            this.txtghichu.txtNext = null;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label5.Location = new System.Drawing.Point(8, 191);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 21);
            this.label5.TabIndex = 431;
            this.label5.Text = "Ghi chú:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtid
            // 
            this.txtid.BackColor = System.Drawing.Color.White;
            this.txtid.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtid.Location = new System.Drawing.Point(575, 221);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(89, 21);
            this.txtid.TabIndex = 610;
            this.txtid.TabStop = false;
            this.txtid.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtid.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label6.Location = new System.Drawing.Point(290, 162);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(165, 18);
            this.label6.TabIndex = 612;
            this.label6.Text = "Nhân viên từ chối:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtBacsi
            // 
            this.txtBacsi._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtBacsi._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBacsi._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtBacsi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBacsi.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtBacsi.AutoCompleteList")));
            this.txtBacsi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBacsi.CaseSensitive = false;
            this.txtBacsi.CompareNoID = true;
            this.txtBacsi.DefaultCode = "-1";
            this.txtBacsi.DefaultID = "-1";
            this.txtBacsi.Drug_ID = null;
            this.txtBacsi.ExtraWidth = 0;
            this.txtBacsi.FillValueAfterSelect = false;
            this.txtBacsi.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBacsi.Location = new System.Drawing.Point(455, 160);
            this.txtBacsi.MaxHeight = 289;
            this.txtBacsi.MinTypedCharacters = 2;
            this.txtBacsi.MyCode = "-1";
            this.txtBacsi.MyID = "-1";
            this.txtBacsi.MyText = "";
            this.txtBacsi.Name = "txtBacsi";
            this.txtBacsi.RaiseEvent = true;
            this.txtBacsi.RaiseEventEnter = true;
            this.txtBacsi.RaiseEventEnterWhenEmpty = true;
            this.txtBacsi.SelectedIndex = -1;
            this.txtBacsi.Size = new System.Drawing.Size(209, 21);
            this.txtBacsi.splitChar = '@';
            this.txtBacsi.splitCharIDAndCode = '#';
            this.txtBacsi.TabIndex = 613;
            this.txtBacsi.TabStop = false;
            this.txtBacsi.TakeCode = false;
            this.txtBacsi.txtMyCode = null;
            this.txtBacsi.txtMyCode_Edit = null;
            this.txtBacsi.txtMyID = null;
            this.txtBacsi.txtMyID_Edit = null;
            this.txtBacsi.txtMyName = null;
            this.txtBacsi.txtMyName_Edit = null;
            this.txtBacsi.txtNext = null;
            // 
            // frm_BienBan_TuChoi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(712, 283);
            this.Controls.Add(this.txtBacsi);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtghichu);
            this.Controls.Add(this.cmdinphieu);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.dtpngaytuchoi);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblthongbao);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtlydotuchoi);
            this.Controls.Add(this.txtbennhanmau);
            this.Controls.Add(this.txtbengiaomau);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.uiStatusBar1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_BienBan_TuChoi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Biên bản từ chối";
            this.Load += new System.EventHandler(this.frm_BienBan_TuChoi_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label1;
        private UCs.AutoCompleteTextbox_Danhmucchung txtbengiaomau;
        private UCs.AutoCompleteTextbox_Danhmucchung txtbennhanmau;
        private UCs.AutoCompleteTextbox_Danhmucchung txtlydotuchoi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblthongbao;
        private Janus.Windows.CalendarCombo.CalendarCombo dtpngaytuchoi;
        private System.Windows.Forms.Label label4;
        private Janus.Windows.EditControls.UIButton cmdinphieu;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private UCs.AutoCompleteTextbox_Danhmucchung txtghichu;
        private System.Windows.Forms.Label label5;
        public Janus.Windows.GridEX.EditControls.MaskedEditBox txtid;
        private System.Windows.Forms.Label label6;
        private UCs.AutoCompleteTextbox txtBacsi;
    }
}