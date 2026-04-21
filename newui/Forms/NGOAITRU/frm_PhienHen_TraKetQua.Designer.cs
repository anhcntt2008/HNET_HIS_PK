namespace VNS.HIS.UI.Forms.NGOAITRU
{
    partial class frm_PhienHen_TraKetQua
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
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel1 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel2 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel3 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel4 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_PhienHen_TraKetQua));
            this.lblthongbao = new System.Windows.Forms.Label();
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.txtid = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.cmdinphieu = new Janus.Windows.EditControls.UIButton();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.txthovaten = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label17 = new System.Windows.Forms.Label();
            this.txtdiachi = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label1 = new System.Windows.Forms.Label();
            this.txtcmtnd = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtdienthoai = new Janus.Windows.GridEX.EditControls.EditBox();
            this.dtpngayguimau = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpngayhentra = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.label2 = new System.Windows.Forms.Label();
            this.txtphuongthuctra = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtghichu = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label8 = new System.Windows.Forms.Label();
            this.txtBacsi = new VNS.HIS.UCs.AutoCompleteTextbox();
            this.label9 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblthongbao
            // 
            this.lblthongbao.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblthongbao.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.lblthongbao.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lblthongbao.Location = new System.Drawing.Point(0, 0);
            this.lblthongbao.Name = "lblthongbao";
            this.lblthongbao.Size = new System.Drawing.Size(718, 42);
            this.lblthongbao.TabIndex = 426;
            this.lblthongbao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiStatusBar1
            // 
            this.uiStatusBar1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiStatusBar1.Location = new System.Drawing.Point(0, 275);
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel1.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel1.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel1.FormatStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            uiStatusBarPanel1.Key = "";
            uiStatusBarPanel1.ProgressBarValue = 0;
            uiStatusBarPanel1.Text = "F4: In phiếu";
            uiStatusBarPanel1.Width = 79;
            uiStatusBarPanel2.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel2.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel2.FormatStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            uiStatusBarPanel2.Key = "";
            uiStatusBarPanel2.ProgressBarValue = 0;
            uiStatusBarPanel2.Text = "Ctrl+S: Lưu lại";
            uiStatusBarPanel2.Width = 93;
            uiStatusBarPanel3.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel3.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel3.FormatStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            uiStatusBarPanel3.Key = "";
            uiStatusBarPanel3.ProgressBarValue = 0;
            uiStatusBarPanel3.Text = "Esc: Thoát Form";
            uiStatusBarPanel3.Width = 105;
            uiStatusBarPanel4.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel4.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel4.FormatStyle.FontBold = Janus.Windows.UI.TriState.True;
            uiStatusBarPanel4.FormatStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            uiStatusBarPanel4.Key = "MSG";
            uiStatusBarPanel4.ProgressBarValue = 0;
            uiStatusBarPanel4.Text = "Thông báo:";
            uiStatusBarPanel4.Width = 77;
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel1,
            uiStatusBarPanel2,
            uiStatusBarPanel3,
            uiStatusBarPanel4});
            this.uiStatusBar1.Size = new System.Drawing.Size(718, 23);
            this.uiStatusBar1.TabIndex = 427;
            this.uiStatusBar1.TabStop = false;
            // 
            // txtid
            // 
            this.txtid.BackColor = System.Drawing.Color.White;
            this.txtid.Enabled = false;
            this.txtid.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtid.Location = new System.Drawing.Point(598, 223);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(89, 21);
            this.txtid.TabIndex = 613;
            this.txtid.TabStop = false;
            this.txtid.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtid.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // cmdinphieu
            // 
            this.cmdinphieu.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdinphieu.Image = ((System.Drawing.Image)(resources.GetObject("cmdinphieu.Image")));
            this.cmdinphieu.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdinphieu.Location = new System.Drawing.Point(263, 225);
            this.cmdinphieu.Name = "cmdinphieu";
            this.cmdinphieu.Size = new System.Drawing.Size(120, 31);
            this.cmdinphieu.TabIndex = 612;
            this.cmdinphieu.TabStop = false;
            this.cmdinphieu.Text = " In phiếu";
            this.cmdinphieu.ToolTipText = "Nhấn vào đây để thêm mới Bệnh nhân";
            this.cmdinphieu.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdinphieu.Click += new System.EventHandler(this.cmdinphieu_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSave.Image = ((System.Drawing.Image)(resources.GetObject("cmdSave.Image")));
            this.cmdSave.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdSave.Location = new System.Drawing.Point(389, 225);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(129, 31);
            this.cmdSave.TabIndex = 611;
            this.cmdSave.Text = "Cập Nhật";
            this.cmdSave.ToolTipText = "Nhấn vào đây để lưu thông tin bệnh nhân";
            this.cmdSave.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // txthovaten
            // 
            this.txthovaten._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txthovaten._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txthovaten._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txthovaten.AddValues = true;
            this.txthovaten.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txthovaten.AutoCompleteList")));
            this.txthovaten.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txthovaten.CaseSensitive = false;
            this.txthovaten.CompareNoID = true;
            this.txthovaten.DefaultCode = "-1";
            this.txthovaten.DefaultID = "-1";
            this.txthovaten.Drug_ID = null;
            this.txthovaten.ExtraWidth = 0;
            this.txthovaten.FillValueAfterSelect = false;
            this.txthovaten.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txthovaten.LOAI_DANHMUC = "";
            this.txthovaten.Location = new System.Drawing.Point(134, 56);
            this.txthovaten.MaxHeight = 279;
            this.txthovaten.MinTypedCharacters = 2;
            this.txthovaten.MyCode = "-1";
            this.txthovaten.MyID = "-1";
            this.txthovaten.Name = "txthovaten";
            this.txthovaten.RaiseEvent = false;
            this.txthovaten.RaiseEventEnter = false;
            this.txthovaten.RaiseEventEnterWhenEmpty = false;
            this.txthovaten.SelectedIndex = -1;
            this.txthovaten.Size = new System.Drawing.Size(553, 21);
            this.txthovaten.splitChar = '@';
            this.txthovaten.splitCharIDAndCode = '#';
            this.txthovaten.TabIndex = 615;
            this.txthovaten.TakeCode = false;
            this.txthovaten.txtMyCode = null;
            this.txthovaten.txtMyCode_Edit = null;
            this.txthovaten.txtMyID = null;
            this.txthovaten.txtMyID_Edit = null;
            this.txthovaten.txtMyName = null;
            this.txthovaten.txtMyName_Edit = null;
            this.txthovaten.txtNext = null;
            // 
            // label17
            // 
            this.label17.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label17.Location = new System.Drawing.Point(34, 58);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(97, 21);
            this.label17.TabIndex = 614;
            this.label17.Text = "Họ và tên";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtdiachi
            // 
            this.txtdiachi._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtdiachi._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdiachi._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtdiachi.AddValues = true;
            this.txtdiachi.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtdiachi.AutoCompleteList")));
            this.txtdiachi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdiachi.CaseSensitive = false;
            this.txtdiachi.CompareNoID = true;
            this.txtdiachi.DefaultCode = "-1";
            this.txtdiachi.DefaultID = "-1";
            this.txtdiachi.Drug_ID = null;
            this.txtdiachi.ExtraWidth = 0;
            this.txtdiachi.FillValueAfterSelect = false;
            this.txtdiachi.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdiachi.LOAI_DANHMUC = "";
            this.txtdiachi.Location = new System.Drawing.Point(134, 82);
            this.txtdiachi.MaxHeight = 279;
            this.txtdiachi.MinTypedCharacters = 2;
            this.txtdiachi.MyCode = "-1";
            this.txtdiachi.MyID = "-1";
            this.txtdiachi.Name = "txtdiachi";
            this.txtdiachi.RaiseEvent = false;
            this.txtdiachi.RaiseEventEnter = false;
            this.txtdiachi.RaiseEventEnterWhenEmpty = false;
            this.txtdiachi.SelectedIndex = -1;
            this.txtdiachi.Size = new System.Drawing.Size(553, 21);
            this.txtdiachi.splitChar = '@';
            this.txtdiachi.splitCharIDAndCode = '#';
            this.txtdiachi.TabIndex = 617;
            this.txtdiachi.TakeCode = false;
            this.txtdiachi.txtMyCode = null;
            this.txtdiachi.txtMyCode_Edit = null;
            this.txtdiachi.txtMyID = null;
            this.txtdiachi.txtMyID_Edit = null;
            this.txtdiachi.txtMyName = null;
            this.txtdiachi.txtMyName_Edit = null;
            this.txtdiachi.txtNext = null;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label1.Location = new System.Drawing.Point(34, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 21);
            this.label1.TabIndex = 616;
            this.label1.Text = "Địa chỉ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtcmtnd
            // 
            this.txtcmtnd.Font = new System.Drawing.Font("Arial", 10F);
            this.txtcmtnd.Location = new System.Drawing.Point(134, 109);
            this.txtcmtnd.Name = "txtcmtnd";
            this.txtcmtnd.Size = new System.Drawing.Size(151, 23);
            this.txtcmtnd.TabIndex = 618;
            this.txtcmtnd.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txtdienthoai
            // 
            this.txtdienthoai.Font = new System.Drawing.Font("Arial", 10F);
            this.txtdienthoai.Location = new System.Drawing.Point(478, 109);
            this.txtdienthoai.Name = "txtdienthoai";
            this.txtdienthoai.Size = new System.Drawing.Size(209, 23);
            this.txtdienthoai.TabIndex = 619;
            this.txtdienthoai.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // dtpngayguimau
            // 
            this.dtpngayguimau.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpngayguimau.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtpngayguimau.DropDownCalendar.Name = "";
            this.dtpngayguimau.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            this.dtpngayguimau.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpngayguimau.Location = new System.Drawing.Point(134, 138);
            this.dtpngayguimau.Name = "dtpngayguimau";
            this.dtpngayguimau.ShowUpDown = true;
            this.dtpngayguimau.Size = new System.Drawing.Size(151, 21);
            this.dtpngayguimau.TabIndex = 620;
            this.dtpngayguimau.TabStop = false;
            this.dtpngayguimau.Value = new System.DateTime(2013, 9, 23, 0, 0, 0, 0);
            this.dtpngayguimau.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label4.Location = new System.Drawing.Point(34, 138);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 21);
            this.label4.TabIndex = 621;
            this.label4.Text = "Ngày gửi mẫu";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpngayhentra
            // 
            this.dtpngayhentra.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpngayhentra.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtpngayhentra.DropDownCalendar.Name = "";
            this.dtpngayhentra.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            this.dtpngayhentra.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpngayhentra.Location = new System.Drawing.Point(478, 138);
            this.dtpngayhentra.Name = "dtpngayhentra";
            this.dtpngayhentra.ShowUpDown = true;
            this.dtpngayhentra.Size = new System.Drawing.Size(154, 21);
            this.dtpngayhentra.TabIndex = 622;
            this.dtpngayhentra.TabStop = false;
            this.dtpngayhentra.Value = new System.DateTime(2013, 9, 23, 0, 0, 0, 0);
            this.dtpngayhentra.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label2.Location = new System.Drawing.Point(384, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 21);
            this.label2.TabIndex = 623;
            this.label2.Text = "Ngày hẹn trả:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtphuongthuctra
            // 
            this.txtphuongthuctra._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtphuongthuctra._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtphuongthuctra._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtphuongthuctra.AddValues = true;
            this.txtphuongthuctra.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtphuongthuctra.AutoCompleteList")));
            this.txtphuongthuctra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtphuongthuctra.CaseSensitive = false;
            this.txtphuongthuctra.CompareNoID = true;
            this.txtphuongthuctra.DefaultCode = "-1";
            this.txtphuongthuctra.DefaultID = "-1";
            this.txtphuongthuctra.Drug_ID = null;
            this.txtphuongthuctra.ExtraWidth = 0;
            this.txtphuongthuctra.FillValueAfterSelect = false;
            this.txtphuongthuctra.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtphuongthuctra.LOAI_DANHMUC = "MAU_PHUONGTHUC_TRAKETQUA";
            this.txtphuongthuctra.Location = new System.Drawing.Point(134, 165);
            this.txtphuongthuctra.MaxHeight = 279;
            this.txtphuongthuctra.MinTypedCharacters = 2;
            this.txtphuongthuctra.MyCode = "-1";
            this.txtphuongthuctra.MyID = "-1";
            this.txtphuongthuctra.Name = "txtphuongthuctra";
            this.txtphuongthuctra.RaiseEvent = false;
            this.txtphuongthuctra.RaiseEventEnter = false;
            this.txtphuongthuctra.RaiseEventEnterWhenEmpty = false;
            this.txtphuongthuctra.SelectedIndex = -1;
            this.txtphuongthuctra.Size = new System.Drawing.Size(151, 21);
            this.txtphuongthuctra.splitChar = '@';
            this.txtphuongthuctra.splitCharIDAndCode = '#';
            this.txtphuongthuctra.TabIndex = 624;
            this.txtphuongthuctra.TakeCode = false;
            this.txtphuongthuctra.txtMyCode = null;
            this.txtphuongthuctra.txtMyCode_Edit = null;
            this.txtphuongthuctra.txtMyID = null;
            this.txtphuongthuctra.txtMyID_Edit = null;
            this.txtphuongthuctra.txtMyName = null;
            this.txtphuongthuctra.txtMyName_Edit = null;
            this.txtphuongthuctra.txtNext = null;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label5.Location = new System.Drawing.Point(381, 111);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 21);
            this.label5.TabIndex = 625;
            this.label5.Text = "Điện thoại";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label6.Location = new System.Drawing.Point(34, 111);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 21);
            this.label6.TabIndex = 626;
            this.label6.Text = "Số CMTND";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label7.Location = new System.Drawing.Point(34, 165);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(97, 21);
            this.label7.TabIndex = 627;
            this.label7.Text = "Phương thức trả";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            this.txtghichu.LOAI_DANHMUC = "MAU_GHICHU";
            this.txtghichu.Location = new System.Drawing.Point(134, 192);
            this.txtghichu.MaxHeight = 279;
            this.txtghichu.MinTypedCharacters = 2;
            this.txtghichu.MyCode = "-1";
            this.txtghichu.MyID = "-1";
            this.txtghichu.Name = "txtghichu";
            this.txtghichu.RaiseEvent = false;
            this.txtghichu.RaiseEventEnter = false;
            this.txtghichu.RaiseEventEnterWhenEmpty = false;
            this.txtghichu.SelectedIndex = -1;
            this.txtghichu.Size = new System.Drawing.Size(553, 21);
            this.txtghichu.splitChar = '@';
            this.txtghichu.splitCharIDAndCode = '#';
            this.txtghichu.TabIndex = 628;
            this.txtghichu.TakeCode = false;
            this.txtghichu.txtMyCode = null;
            this.txtghichu.txtMyCode_Edit = null;
            this.txtghichu.txtMyID = null;
            this.txtghichu.txtMyID_Edit = null;
            this.txtghichu.txtMyName = null;
            this.txtghichu.txtMyName_Edit = null;
            this.txtghichu.txtNext = null;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label8.Location = new System.Drawing.Point(34, 192);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(97, 21);
            this.label8.TabIndex = 629;
            this.label8.Text = "Ghi chú";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            this.txtBacsi.Location = new System.Drawing.Point(478, 162);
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
            this.txtBacsi.TabIndex = 631;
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
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label9.Location = new System.Drawing.Point(313, 164);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(165, 18);
            this.label9.TabIndex = 630;
            this.label9.Text = "Nhân viên hẹn trả";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // frm_PhienHen_TraKetQua
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(718, 298);
            this.Controls.Add(this.txtBacsi);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtghichu);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtphuongthuctra);
            this.Controls.Add(this.dtpngayhentra);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpngayguimau);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtdienthoai);
            this.Controls.Add(this.txtcmtnd);
            this.Controls.Add(this.txtdiachi);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txthovaten);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.cmdinphieu);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.uiStatusBar1);
            this.Controls.Add(this.lblthongbao);
            this.KeyPreview = true;
            this.Name = "frm_PhienHen_TraKetQua";
            this.ShowIcon = false;
            this.Text = "PHIẾU HẸN TRẢ KẾT QUẢ";
            this.Load += new System.EventHandler(this.frm_PhienHen_TraKetQua_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblthongbao;
        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        public Janus.Windows.GridEX.EditControls.MaskedEditBox txtid;
        private Janus.Windows.EditControls.UIButton cmdinphieu;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private UCs.AutoCompleteTextbox_Danhmucchung txthovaten;
        private System.Windows.Forms.Label label17;
        private UCs.AutoCompleteTextbox_Danhmucchung txtdiachi;
        private System.Windows.Forms.Label label1;
        private Janus.Windows.GridEX.EditControls.EditBox txtcmtnd;
        private Janus.Windows.GridEX.EditControls.EditBox txtdienthoai;
        private Janus.Windows.CalendarCombo.CalendarCombo dtpngayguimau;
        private System.Windows.Forms.Label label4;
        private Janus.Windows.CalendarCombo.CalendarCombo dtpngayhentra;
        private System.Windows.Forms.Label label2;
        private UCs.AutoCompleteTextbox_Danhmucchung txtphuongthuctra;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private UCs.AutoCompleteTextbox_Danhmucchung txtghichu;
        private System.Windows.Forms.Label label8;
        private UCs.AutoCompleteTextbox txtBacsi;
        private System.Windows.Forms.Label label9;
    }
}