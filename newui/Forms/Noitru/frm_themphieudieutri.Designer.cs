namespace VNS.HIS.UI.NOITRU
{
    partial class frm_themphieudieutri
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_themphieudieutri));
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem1 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem2 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem3 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem4 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem5 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem6 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel1 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel2 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            this.grpThongTinDieuTri = new Janus.Windows.EditControls.UIGroupBox();
            this.txtDieuduongtheodoi = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txtBstheodoi = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.cboBacSy = new Janus.Windows.EditControls.UIComboBox();
            this.cboKhoaNoiTru = new Janus.Windows.EditControls.UIComboBox();
            this.chkPhieuBoSung = new Janus.Windows.EditControls.UICheckBox();
            this.dtNgayLapPhieu = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.lblMsg = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTreat_ID = new Janus.Windows.GridEX.EditControls.EditBox();
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.grpThongTinDieuTri)).BeginInit();
            this.grpThongTinDieuTri.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpThongTinDieuTri
            // 
            resources.ApplyResources(this.grpThongTinDieuTri, "grpThongTinDieuTri");
            this.grpThongTinDieuTri.Controls.Add(this.txtDieuduongtheodoi);
            this.grpThongTinDieuTri.Controls.Add(this.txtBstheodoi);
            this.grpThongTinDieuTri.Controls.Add(this.cboBacSy);
            this.grpThongTinDieuTri.Controls.Add(this.cboKhoaNoiTru);
            this.grpThongTinDieuTri.Controls.Add(this.chkPhieuBoSung);
            this.grpThongTinDieuTri.Controls.Add(this.dtNgayLapPhieu);
            this.grpThongTinDieuTri.Controls.Add(this.lblMsg);
            this.grpThongTinDieuTri.Controls.Add(this.label7);
            this.grpThongTinDieuTri.Controls.Add(this.label6);
            this.grpThongTinDieuTri.Controls.Add(this.label5);
            this.grpThongTinDieuTri.Controls.Add(this.label4);
            this.grpThongTinDieuTri.Controls.Add(this.label2);
            this.grpThongTinDieuTri.Controls.Add(this.label1);
            this.grpThongTinDieuTri.Controls.Add(this.txtTreat_ID);
            this.grpThongTinDieuTri.Name = "grpThongTinDieuTri";
            this.grpThongTinDieuTri.VisualStyle = Janus.Windows.UI.Dock.PanelVisualStyle.Office2003;
            // 
            // txtDieuduongtheodoi
            // 
            this.txtDieuduongtheodoi._backcolor = System.Drawing.SystemColors.Control;
            this.txtDieuduongtheodoi._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDieuduongtheodoi._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtDieuduongtheodoi.AddValues = true;
            this.txtDieuduongtheodoi.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtDieuduongtheodoi.AutoCompleteList")));
            this.txtDieuduongtheodoi.CaseSensitive = false;
            this.txtDieuduongtheodoi.CompareNoID = true;
            this.txtDieuduongtheodoi.DefaultCode = "-1";
            this.txtDieuduongtheodoi.DefaultID = "-1";
            this.txtDieuduongtheodoi.Drug_ID = null;
            this.txtDieuduongtheodoi.ExtraWidth = 0;
            this.txtDieuduongtheodoi.FillValueAfterSelect = false;
            this.txtDieuduongtheodoi.LOAI_DANHMUC = "NOITRU_DIEUDUONGTHEODOI";
            resources.ApplyResources(this.txtDieuduongtheodoi, "txtDieuduongtheodoi");
            this.txtDieuduongtheodoi.MaxHeight = 100;
            this.txtDieuduongtheodoi.MinTypedCharacters = 2;
            this.txtDieuduongtheodoi.MyCode = "-1";
            this.txtDieuduongtheodoi.MyID = "-1";
            this.txtDieuduongtheodoi.Name = "txtDieuduongtheodoi";
            this.txtDieuduongtheodoi.RaiseEvent = false;
            this.txtDieuduongtheodoi.RaiseEventEnter = false;
            this.txtDieuduongtheodoi.RaiseEventEnterWhenEmpty = false;
            this.txtDieuduongtheodoi.SelectedIndex = -1;
            this.txtDieuduongtheodoi.splitChar = '@';
            this.txtDieuduongtheodoi.splitCharIDAndCode = '#';
            this.txtDieuduongtheodoi.TakeCode = false;
            this.txtDieuduongtheodoi.txtMyCode = null;
            this.txtDieuduongtheodoi.txtMyCode_Edit = null;
            this.txtDieuduongtheodoi.txtMyID = null;
            this.txtDieuduongtheodoi.txtMyID_Edit = null;
            this.txtDieuduongtheodoi.txtMyName = null;
            this.txtDieuduongtheodoi.txtMyName_Edit = null;
            this.txtDieuduongtheodoi.txtNext = null;
            // 
            // txtBstheodoi
            // 
            this.txtBstheodoi._backcolor = System.Drawing.SystemColors.Control;
            this.txtBstheodoi._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBstheodoi._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtBstheodoi.AddValues = true;
            this.txtBstheodoi.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtBstheodoi.AutoCompleteList")));
            this.txtBstheodoi.CaseSensitive = false;
            this.txtBstheodoi.CompareNoID = true;
            this.txtBstheodoi.DefaultCode = "-1";
            this.txtBstheodoi.DefaultID = "-1";
            this.txtBstheodoi.Drug_ID = null;
            this.txtBstheodoi.ExtraWidth = 0;
            this.txtBstheodoi.FillValueAfterSelect = false;
            this.txtBstheodoi.LOAI_DANHMUC = "NOITRU_BACSYTHEODOI";
            resources.ApplyResources(this.txtBstheodoi, "txtBstheodoi");
            this.txtBstheodoi.MaxHeight = 100;
            this.txtBstheodoi.MinTypedCharacters = 2;
            this.txtBstheodoi.MyCode = "-1";
            this.txtBstheodoi.MyID = "-1";
            this.txtBstheodoi.Name = "txtBstheodoi";
            this.txtBstheodoi.RaiseEvent = false;
            this.txtBstheodoi.RaiseEventEnter = false;
            this.txtBstheodoi.RaiseEventEnterWhenEmpty = false;
            this.txtBstheodoi.SelectedIndex = -1;
            this.txtBstheodoi.splitChar = '@';
            this.txtBstheodoi.splitCharIDAndCode = '#';
            this.txtBstheodoi.TakeCode = false;
            this.txtBstheodoi.txtMyCode = null;
            this.txtBstheodoi.txtMyCode_Edit = null;
            this.txtBstheodoi.txtMyID = null;
            this.txtBstheodoi.txtMyID_Edit = null;
            this.txtBstheodoi.txtMyName = null;
            this.txtBstheodoi.txtMyName_Edit = null;
            this.txtBstheodoi.txtNext = null;
            // 
            // cboBacSy
            // 
            this.cboBacSy.BorderStyle = Janus.Windows.UI.BorderStyle.Flat;
            this.cboBacSy.ComboStyle = Janus.Windows.EditControls.ComboStyle.DropDownList;
            resources.ApplyResources(this.cboBacSy, "cboBacSy");
            uiComboBoxItem1.FormatStyle.Alpha = 0;
            uiComboBoxItem1.IsSeparator = false;
            resources.ApplyResources(uiComboBoxItem1, "uiComboBoxItem1");
            uiComboBoxItem2.FormatStyle.Alpha = 0;
            uiComboBoxItem2.IsSeparator = false;
            resources.ApplyResources(uiComboBoxItem2, "uiComboBoxItem2");
            uiComboBoxItem3.FormatStyle.Alpha = 0;
            uiComboBoxItem3.IsSeparator = false;
            resources.ApplyResources(uiComboBoxItem3, "uiComboBoxItem3");
            this.cboBacSy.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem1,
            uiComboBoxItem2,
            uiComboBoxItem3});
            this.cboBacSy.Name = "cboBacSy";
            this.cboBacSy.TabStop = false;
            this.cboBacSy.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            // 
            // cboKhoaNoiTru
            // 
            this.cboKhoaNoiTru.BorderStyle = Janus.Windows.UI.BorderStyle.Flat;
            this.cboKhoaNoiTru.ComboStyle = Janus.Windows.EditControls.ComboStyle.DropDownList;
            resources.ApplyResources(this.cboKhoaNoiTru, "cboKhoaNoiTru");
            uiComboBoxItem4.FormatStyle.Alpha = 0;
            uiComboBoxItem4.IsSeparator = false;
            resources.ApplyResources(uiComboBoxItem4, "uiComboBoxItem4");
            uiComboBoxItem5.FormatStyle.Alpha = 0;
            uiComboBoxItem5.IsSeparator = false;
            resources.ApplyResources(uiComboBoxItem5, "uiComboBoxItem5");
            uiComboBoxItem6.FormatStyle.Alpha = 0;
            uiComboBoxItem6.IsSeparator = false;
            resources.ApplyResources(uiComboBoxItem6, "uiComboBoxItem6");
            this.cboKhoaNoiTru.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem4,
            uiComboBoxItem5,
            uiComboBoxItem6});
            this.cboKhoaNoiTru.Name = "cboKhoaNoiTru";
            this.cboKhoaNoiTru.TabStop = false;
            this.cboKhoaNoiTru.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            // 
            // chkPhieuBoSung
            // 
            resources.ApplyResources(this.chkPhieuBoSung, "chkPhieuBoSung");
            this.chkPhieuBoSung.ForeColor = System.Drawing.SystemColors.WindowText;
            this.chkPhieuBoSung.Name = "chkPhieuBoSung";
            // 
            // dtNgayLapPhieu
            // 
            resources.ApplyResources(this.dtNgayLapPhieu, "dtNgayLapPhieu");
            // 
            // 
            // 
            this.dtNgayLapPhieu.DropDownCalendar.Name = "";
            this.dtNgayLapPhieu.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            this.dtNgayLapPhieu.Name = "dtNgayLapPhieu";
            this.dtNgayLapPhieu.ShowUpDown = true;
            this.dtNgayLapPhieu.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            // 
            // lblMsg
            // 
            this.lblMsg.BackColor = System.Drawing.SystemColors.Control;
            resources.ApplyResources(this.lblMsg, "lblMsg");
            this.lblMsg.ForeColor = System.Drawing.Color.Black;
            this.lblMsg.Name = "lblMsg";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // txtTreat_ID
            // 
            resources.ApplyResources(this.txtTreat_ID, "txtTreat_ID");
            this.txtTreat_ID.Name = "txtTreat_ID";
            this.txtTreat_ID.ReadOnly = true;
            this.txtTreat_ID.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // uiStatusBar1
            // 
            resources.ApplyResources(this.uiStatusBar1, "uiStatusBar1");
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel1.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel1.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel1.Key = "";
            resources.ApplyResources(uiStatusBarPanel1, "uiStatusBarPanel1");
            uiStatusBarPanel2.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel2.Key = "";
            resources.ApplyResources(uiStatusBarPanel2, "uiStatusBarPanel2");
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel1,
            uiStatusBarPanel2});
            this.uiStatusBar1.TabStop = false;
            this.uiStatusBar1.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            // 
            // cmdSave
            // 
            resources.ApplyResources(this.cmdSave, "cmdSave");
            this.cmdSave.Image = ((System.Drawing.Image)(resources.GetObject("cmdSave.Image")));
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // cmdExit
            // 
            resources.ApplyResources(this.cmdExit, "cmdExit");
            this.cmdExit.Image = ((System.Drawing.Image)(resources.GetObject("cmdExit.Image")));
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // frm_themphieudieutri
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.uiStatusBar1);
            this.Controls.Add(this.grpThongTinDieuTri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_themphieudieutri";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Load += new System.EventHandler(this.frm_themphieudieutri_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_themphieudieutri_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.grpThongTinDieuTri)).EndInit();
            this.grpThongTinDieuTri.ResumeLayout(false);
            this.grpThongTinDieuTri.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.EditControls.UIGroupBox grpThongTinDieuTri;
        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        internal Janus.Windows.GridEX.EditControls.EditBox txtTreat_ID;
        private System.Windows.Forms.Label lblMsg;
        private Janus.Windows.CalendarCombo.CalendarCombo dtNgayLapPhieu;
        private System.Windows.Forms.ToolTip toolTip1;
        private Janus.Windows.EditControls.UICheckBox chkPhieuBoSung;
        private Janus.Windows.EditControls.UIComboBox cboBacSy;
        private Janus.Windows.EditControls.UIComboBox cboKhoaNoiTru;
        private UCs.AutoCompleteTextbox_Danhmucchung txtDieuduongtheodoi;
        private UCs.AutoCompleteTextbox_Danhmucchung txtBstheodoi;
    }
}