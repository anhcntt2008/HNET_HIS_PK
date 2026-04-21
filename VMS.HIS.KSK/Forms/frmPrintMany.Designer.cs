namespace VMS.HIS.KSK.Forms
{
    partial class frmPrintMany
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
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel1 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel2 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel3 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel4 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrintMany));
            Janus.Windows.GridEX.GridEXLayout grdPatients_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            Janus.Windows.GridEX.GridEXLayout grdPrintingStatus_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dtpngayin = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.cmdPreview = new Janus.Windows.EditControls.UIButton();
            this.cmdPath = new Janus.Windows.EditControls.UIButton();
            this.label4 = new System.Windows.Forms.Label();
            this.cboPrinter = new System.Windows.Forms.ComboBox();
            this.cmdPrint = new Janus.Windows.EditControls.UIButton();
            this.btnSearchModification = new Janus.Windows.EditControls.UIButton();
            this.txtDoanhNghiep = new VNS.HIS.UCs.AutoCompleteTextbox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtsolo = new VNS.HIS.UCs.AutoCompleteTextbox();
            this.label1 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.dtpDateTo = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.label10 = new System.Windows.Forms.Label();
            this.dtpDateFrom = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPath = new Janus.Windows.GridEX.EditControls.EditBox();
            this.chkPdf = new Janus.Windows.EditControls.UICheckBox();
            this.uiGroupBox2 = new Janus.Windows.EditControls.UIGroupBox();
            this.grdPatients = new Janus.Windows.GridEX.GridEX();
            this.grbPrinting = new System.Windows.Forms.GroupBox();
            this.grdPrintingStatus = new Janus.Windows.GridEX.GridEX();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.chktachbophan = new Janus.Windows.EditControls.UICheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).BeginInit();
            this.uiGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdPatients)).BeginInit();
            this.grbPrinting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdPrintingStatus)).BeginInit();
            this.SuspendLayout();
            // 
            // uiStatusBar1
            // 
            this.uiStatusBar1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiStatusBar1.Location = new System.Drawing.Point(0, 599);
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel1.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel1.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel1.Key = "";
            uiStatusBarPanel1.ProgressBarValue = 0;
            uiStatusBarPanel1.Text = "Ctrl + X : Hủy hết lệnh in";
            uiStatusBarPanel1.Width = 171;
            uiStatusBarPanel2.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel2.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel2.Key = "";
            uiStatusBarPanel2.ProgressBarValue = 0;
            uiStatusBarPanel2.Text = "Ctrl + Y : Xem tất cả kết quả";
            uiStatusBarPanel2.Width = 193;
            uiStatusBarPanel3.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel3.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel3.Key = "";
            uiStatusBarPanel3.ProgressBarValue = 0;
            uiStatusBarPanel3.Text = "Ctrl + A : Chọn tất cả bệnh nhân trên lưới";
            uiStatusBarPanel3.Width = 278;
            uiStatusBarPanel4.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel4.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel4.Key = "";
            uiStatusBarPanel4.ProgressBarValue = 0;
            uiStatusBarPanel4.Text = "Ctrl + U : Bỏ chọn tất cả bệnh nhân trên lưới";
            uiStatusBarPanel4.Width = 297;
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel1,
            uiStatusBarPanel2,
            uiStatusBarPanel3,
            uiStatusBarPanel4});
            this.uiStatusBar1.Size = new System.Drawing.Size(1051, 25);
            this.uiStatusBar1.TabIndex = 41;
            this.uiStatusBar1.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.chktachbophan);
            this.splitContainer1.Panel1.Controls.Add(this.dtpngayin);
            this.splitContainer1.Panel1.Controls.Add(this.cmdPreview);
            this.splitContainer1.Panel1.Controls.Add(this.cmdPath);
            this.splitContainer1.Panel1.Controls.Add(this.label4);
            this.splitContainer1.Panel1.Controls.Add(this.cboPrinter);
            this.splitContainer1.Panel1.Controls.Add(this.cmdPrint);
            this.splitContainer1.Panel1.Controls.Add(this.btnSearchModification);
            this.splitContainer1.Panel1.Controls.Add(this.txtDoanhNghiep);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.txtsolo);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.label12);
            this.splitContainer1.Panel1.Controls.Add(this.dtpDateTo);
            this.splitContainer1.Panel1.Controls.Add(this.label10);
            this.splitContainer1.Panel1.Controls.Add(this.dtpDateFrom);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.txtPath);
            this.splitContainer1.Panel1.Controls.Add(this.chkPdf);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.uiGroupBox2);
            this.splitContainer1.Panel2.Controls.Add(this.grbPrinting);
            this.splitContainer1.Size = new System.Drawing.Size(1051, 599);
            this.splitContainer1.SplitterDistance = 99;
            this.splitContainer1.TabIndex = 42;
            // 
            // dtpngayin
            // 
            this.dtpngayin.CustomFormat = "dd/MM/yyyy";
            this.dtpngayin.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtpngayin.DropDownCalendar.Name = "";
            this.dtpngayin.Location = new System.Drawing.Point(665, 41);
            this.dtpngayin.Name = "dtpngayin";
            this.dtpngayin.ShowUpDown = true;
            this.dtpngayin.Size = new System.Drawing.Size(118, 22);
            this.dtpngayin.TabIndex = 386;
            this.dtpngayin.Value = new System.DateTime(2021, 4, 26, 0, 0, 0, 0);
            // 
            // cmdPreview
            // 
            this.cmdPreview.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPreview.ImageSize = new System.Drawing.Size(23, 23);
            this.cmdPreview.Location = new System.Drawing.Point(789, 41);
            this.cmdPreview.Name = "cmdPreview";
            this.cmdPreview.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
            this.cmdPreview.Office2007CustomColor = System.Drawing.Color.DodgerBlue;
            this.cmdPreview.Size = new System.Drawing.Size(48, 22);
            this.cmdPreview.TabIndex = 385;
            this.cmdPreview.Text = "..........";
            this.cmdPreview.ToolTipText = "Preview (in xem trước)";
            this.cmdPreview.Click += new System.EventHandler(this.cmdPreview_Click);
            // 
            // cmdPath
            // 
            this.cmdPath.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPath.ImageSize = new System.Drawing.Size(23, 23);
            this.cmdPath.Location = new System.Drawing.Point(543, 69);
            this.cmdPath.Name = "cmdPath";
            this.cmdPath.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
            this.cmdPath.Office2007CustomColor = System.Drawing.Color.DodgerBlue;
            this.cmdPath.Size = new System.Drawing.Size(31, 22);
            this.cmdPath.TabIndex = 384;
            this.cmdPath.Text = "..........";
            this.cmdPath.ToolTipText = "Chọn đường dẫn File Pdf";
            this.cmdPath.Visible = false;
            this.cmdPath.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdPath.Click += new System.EventHandler(this.cmdPath_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(601, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 16);
            this.label4.TabIndex = 300;
            this.label4.Text = "Ngày in:";
            // 
            // cboPrinter
            // 
            this.cboPrinter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPrinter.FormattingEnabled = true;
            this.cboPrinter.Location = new System.Drawing.Point(665, 15);
            this.cboPrinter.Name = "cboPrinter";
            this.cboPrinter.Size = new System.Drawing.Size(220, 23);
            this.cboPrinter.TabIndex = 297;
            // 
            // cmdPrint
            // 
            this.cmdPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdPrint.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPrint.Image = ((System.Drawing.Image)(resources.GetObject("cmdPrint.Image")));
            this.cmdPrint.ImageSize = new System.Drawing.Size(32, 32);
            this.cmdPrint.Location = new System.Drawing.Point(909, 54);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(130, 40);
            this.cmdPrint.TabIndex = 296;
            this.cmdPrint.Text = "In chọn";
            this.cmdPrint.ToolTipText = "Tìm kiếm thông tin bệnh nhân hoặc nhấn phím tắt F3";
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // btnSearchModification
            // 
            this.btnSearchModification.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearchModification.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearchModification.Image = ((System.Drawing.Image)(resources.GetObject("btnSearchModification.Image")));
            this.btnSearchModification.Location = new System.Drawing.Point(909, 13);
            this.btnSearchModification.Name = "btnSearchModification";
            this.btnSearchModification.Size = new System.Drawing.Size(130, 40);
            this.btnSearchModification.TabIndex = 295;
            this.btnSearchModification.Text = "Tìm kiếm";
            this.btnSearchModification.ToolTipText = "Tìm kiếm thông tin bệnh nhân hoặc nhấn phím tắt F3";
            this.btnSearchModification.Click += new System.EventHandler(this.btnSearchModification_Click);
            // 
            // txtDoanhNghiep
            // 
            this.txtDoanhNghiep._backcolor = System.Drawing.SystemColors.Control;
            this.txtDoanhNghiep._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDoanhNghiep._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtDoanhNghiep.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtDoanhNghiep.AutoCompleteList")));
            this.txtDoanhNghiep.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDoanhNghiep.CaseSensitive = true;
            this.txtDoanhNghiep.CompareNoID = true;
            this.txtDoanhNghiep.DefaultCode = "-1";
            this.txtDoanhNghiep.DefaultID = "-1";
            this.txtDoanhNghiep.Drug_ID = null;
            this.txtDoanhNghiep.ExtraWidth = 0;
            this.txtDoanhNghiep.FillValueAfterSelect = false;
            this.txtDoanhNghiep.Location = new System.Drawing.Point(282, 13);
            this.txtDoanhNghiep.MaxHeight = 289;
            this.txtDoanhNghiep.MinTypedCharacters = 2;
            this.txtDoanhNghiep.Multiline = true;
            this.txtDoanhNghiep.MyCode = "-1";
            this.txtDoanhNghiep.MyID = "-1";
            this.txtDoanhNghiep.MyText = "";
            this.txtDoanhNghiep.Name = "txtDoanhNghiep";
            this.txtDoanhNghiep.RaiseEvent = true;
            this.txtDoanhNghiep.RaiseEventEnter = true;
            this.txtDoanhNghiep.RaiseEventEnterWhenEmpty = true;
            this.txtDoanhNghiep.SelectedIndex = -1;
            this.txtDoanhNghiep.Size = new System.Drawing.Size(292, 23);
            this.txtDoanhNghiep.splitChar = '@';
            this.txtDoanhNghiep.splitCharIDAndCode = '#';
            this.txtDoanhNghiep.TabIndex = 293;
            this.txtDoanhNghiep.TakeCode = false;
            this.txtDoanhNghiep.txtMyCode = null;
            this.txtDoanhNghiep.txtMyCode_Edit = null;
            this.txtDoanhNghiep.txtMyID = null;
            this.txtDoanhNghiep.txtMyID_Edit = null;
            this.txtDoanhNghiep.txtMyName = null;
            this.txtDoanhNghiep.txtMyName_Edit = null;
            this.txtDoanhNghiep.txtNext = null;
            this.txtDoanhNghiep._OnEnterMe += new VNS.HIS.UCs.AutoCompleteTextbox.OnEnterMe(this.txtDoanhNghiep__OnEnterMe);
            this.txtDoanhNghiep.Leave += new System.EventHandler(this.txtDoanhNghiep_Leave);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(224, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 23);
            this.label3.TabIndex = 292;
            this.label3.Text = "Công ty:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtsolo
            // 
            this.txtsolo._backcolor = System.Drawing.SystemColors.Control;
            this.txtsolo._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsolo._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtsolo.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtsolo.AutoCompleteList")));
            this.txtsolo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsolo.CaseSensitive = true;
            this.txtsolo.CompareNoID = true;
            this.txtsolo.DefaultCode = "-1";
            this.txtsolo.DefaultID = "-1";
            this.txtsolo.Drug_ID = null;
            this.txtsolo.ExtraWidth = 0;
            this.txtsolo.FillValueAfterSelect = false;
            this.txtsolo.Location = new System.Drawing.Point(282, 43);
            this.txtsolo.MaxHeight = 289;
            this.txtsolo.MinTypedCharacters = 2;
            this.txtsolo.Multiline = true;
            this.txtsolo.MyCode = "-1";
            this.txtsolo.MyID = "-1";
            this.txtsolo.MyText = "";
            this.txtsolo.Name = "txtsolo";
            this.txtsolo.RaiseEvent = true;
            this.txtsolo.RaiseEventEnter = true;
            this.txtsolo.RaiseEventEnterWhenEmpty = true;
            this.txtsolo.SelectedIndex = -1;
            this.txtsolo.Size = new System.Drawing.Size(292, 23);
            this.txtsolo.splitChar = '@';
            this.txtsolo.splitCharIDAndCode = '#';
            this.txtsolo.TabIndex = 294;
            this.txtsolo.TakeCode = false;
            this.txtsolo.txtMyCode = null;
            this.txtsolo.txtMyCode_Edit = null;
            this.txtsolo.txtMyID = null;
            this.txtsolo.txtMyID_Edit = null;
            this.txtsolo.txtMyName = null;
            this.txtsolo.txtMyName_Edit = null;
            this.txtsolo.txtNext = null;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(224, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 23);
            this.label1.TabIndex = 291;
            this.label1.Text = "Số lô:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Navy;
            this.label12.Location = new System.Drawing.Point(21, 46);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(71, 20);
            this.label12.TabIndex = 47;
            this.label12.Text = "Đến ngày";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "dd/MM/yyyy";
            this.dtpDateTo.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtpDateTo.DropDownCalendar.Name = "";
            this.dtpDateTo.Location = new System.Drawing.Point(96, 45);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.ShowUpDown = true;
            this.dtpDateTo.Size = new System.Drawing.Size(118, 22);
            this.dtpDateTo.TabIndex = 46;
            this.dtpDateTo.Value = new System.DateTime(2021, 4, 26, 0, 0, 0, 0);
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Navy;
            this.label10.Location = new System.Drawing.Point(21, 12);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(71, 20);
            this.label10.TabIndex = 45;
            this.label10.Text = "Từ ngày";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpDateFrom.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtpDateFrom.DropDownCalendar.Name = "";
            this.dtpDateFrom.Location = new System.Drawing.Point(96, 12);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.ShowUpDown = true;
            this.dtpDateFrom.Size = new System.Drawing.Size(118, 22);
            this.dtpDateFrom.TabIndex = 44;
            this.dtpDateFrom.Value = new System.DateTime(2021, 4, 26, 0, 0, 0, 0);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(580, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 16);
            this.label2.TabIndex = 298;
            this.label2.Text = "Chọn máy in";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPath
            // 
            this.txtPath.Location = new System.Drawing.Point(96, 69);
            this.txtPath.Name = "txtPath";
            this.txtPath.Size = new System.Drawing.Size(478, 22);
            this.txtPath.TabIndex = 383;
            this.txtPath.Visible = false;
            this.txtPath.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // chkPdf
            // 
            this.chkPdf.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPdf.Location = new System.Drawing.Point(17, 69);
            this.chkPdf.Name = "chkPdf";
            this.chkPdf.Size = new System.Drawing.Size(104, 23);
            this.chkPdf.TabIndex = 382;
            this.chkPdf.Text = "Xuất PDF";
            this.chkPdf.CheckedChanged += new System.EventHandler(this.chkpdf_CheckedChanged);
            // 
            // uiGroupBox2
            // 
            this.uiGroupBox2.Controls.Add(this.grdPatients);
            this.uiGroupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiGroupBox2.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox2.Name = "uiGroupBox2";
            this.uiGroupBox2.Size = new System.Drawing.Size(583, 496);
            this.uiGroupBox2.TabIndex = 53;
            this.uiGroupBox2.Text = "Danh Sách Kết Quả";
            // 
            // grdPatients
            // 
            this.grdPatients.AllowDrop = true;
            this.grdPatients.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><RecordNavigator>Số lư" +
    "ợng: | Of</RecordNavigator><FilterRowInfoText>Lọc thông tin bệnh nhân</FilterRow" +
    "InfoText></LocalizableData>";
            this.grdPatients.ControlStyle.HoverBaseColor = System.Drawing.SystemColors.InactiveCaptionText;
            grdPatients_DesignTimeLayout.LayoutString = resources.GetString("grdPatients_DesignTimeLayout.LayoutString");
            this.grdPatients.DesignTimeLayout = grdPatients_DesignTimeLayout;
            this.grdPatients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdPatients.DynamicFiltering = true;
            this.grdPatients.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdPatients.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdPatients.FilterRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grdPatients.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdPatients.FocusCellFormatStyle.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.grdPatients.FocusCellFormatStyle.BackColorGradient = System.Drawing.SystemColors.GradientActiveCaption;
            this.grdPatients.FocusCellFormatStyle.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.grdPatients.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grdPatients.GridLineColor = System.Drawing.SystemColors.ControlText;
            this.grdPatients.GroupByBoxVisible = false;
            this.grdPatients.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdPatients.LinkFormatStyle.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.grdPatients.Location = new System.Drawing.Point(3, 18);
            this.grdPatients.Name = "grdPatients";
            this.grdPatients.PreviewRowFormatStyle.ForeColor = System.Drawing.Color.SkyBlue;
            this.grdPatients.RecordNavigator = true;
            this.grdPatients.RowHeaderContent = Janus.Windows.GridEX.RowHeaderContent.RowPosition;
            this.grdPatients.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdPatients.SelectedFormatStyle.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.grdPatients.SelectedFormatStyle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.grdPatients.Size = new System.Drawing.Size(577, 475);
            this.grdPatients.TabIndex = 40;
            this.grdPatients.ColumnButtonClick += new Janus.Windows.GridEX.ColumnActionEventHandler(this.grdPatientList_ColumnButtonClick);
            // 
            // grbPrinting
            // 
            this.grbPrinting.Controls.Add(this.grdPrintingStatus);
            this.grbPrinting.Dock = System.Windows.Forms.DockStyle.Right;
            this.grbPrinting.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbPrinting.Location = new System.Drawing.Point(583, 0);
            this.grbPrinting.Name = "grbPrinting";
            this.grbPrinting.Size = new System.Drawing.Size(468, 496);
            this.grbPrinting.TabIndex = 41;
            this.grbPrinting.TabStop = false;
            this.grbPrinting.Text = "Đang in";
            // 
            // grdPrintingStatus
            // 
            grdPrintingStatus_DesignTimeLayout.LayoutString = resources.GetString("grdPrintingStatus_DesignTimeLayout.LayoutString");
            this.grdPrintingStatus.DesignTimeLayout = grdPrintingStatus_DesignTimeLayout;
            this.grdPrintingStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdPrintingStatus.DynamicFiltering = true;
            this.grdPrintingStatus.FilterMode = Janus.Windows.GridEX.FilterMode.Manual;
            this.grdPrintingStatus.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdPrintingStatus.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdPrintingStatus.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grdPrintingStatus.GroupByBoxVisible = false;
            this.grdPrintingStatus.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdPrintingStatus.Location = new System.Drawing.Point(3, 18);
            this.grdPrintingStatus.Name = "grdPrintingStatus";
            this.grdPrintingStatus.RecordNavigator = true;
            this.grdPrintingStatus.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdPrintingStatus.Size = new System.Drawing.Size(462, 475);
            this.grdPrintingStatus.TabIndex = 0;
            this.grdPrintingStatus.ColumnButtonClick += new Janus.Windows.GridEX.ColumnActionEventHandler(this.grdPrintingStatus_ColumnButtonClick);
            // 
            // chktachbophan
            // 
            this.chktachbophan.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chktachbophan.Location = new System.Drawing.Point(665, 67);
            this.chktachbophan.Name = "chktachbophan";
            this.chktachbophan.Size = new System.Drawing.Size(220, 23);
            this.chktachbophan.TabIndex = 387;
            this.chktachbophan.Text = "Tách theo bộ phận";
            // 
            // frmPrintMany
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1051, 624);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.uiStatusBar1);
            this.Font = new System.Drawing.Font("Arial", 9.25F);
            this.Name = "frmPrintMany";
            this.Text = "frmPrintMany";
            this.Load += new System.EventHandler(this.frmPrintMany_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).EndInit();
            this.uiGroupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdPatients)).EndInit();
            this.grbPrinting.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdPrintingStatus)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        internal System.Windows.Forms.Label label12;
        internal Janus.Windows.CalendarCombo.CalendarCombo dtpDateTo;
        internal System.Windows.Forms.Label label10;
        internal Janus.Windows.CalendarCombo.CalendarCombo dtpDateFrom;
        private VNS.HIS.UCs.AutoCompleteTextbox txtDoanhNghiep;
        private System.Windows.Forms.Label label3;
        private VNS.HIS.UCs.AutoCompleteTextbox txtsolo;
        private System.Windows.Forms.Label label1;
        internal Janus.Windows.EditControls.UIButton btnSearchModification;
        internal Janus.Windows.EditControls.UIButton cmdPrint;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboPrinter;
        private System.Windows.Forms.Label label4;
        private Janus.Windows.GridEX.EditControls.EditBox txtPath;
        private Janus.Windows.EditControls.UIButton cmdPath;
        private Janus.Windows.EditControls.UICheckBox chkPdf;
        private Janus.Windows.EditControls.UIButton cmdPreview;
        internal Janus.Windows.CalendarCombo.CalendarCombo dtpngayin;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox2;
        internal Janus.Windows.GridEX.GridEX grdPatients;
        private System.Windows.Forms.GroupBox grbPrinting;
        private Janus.Windows.GridEX.GridEX grdPrintingStatus;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private Janus.Windows.EditControls.UICheckBox chktachbophan;


    }
}