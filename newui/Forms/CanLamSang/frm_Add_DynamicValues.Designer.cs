namespace VNS.HIS.UI.Forms.CanLamSang
{
    partial class frm_Add_DynamicValues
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
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel4 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel5 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel6 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Add_DynamicValues));
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.grpControl = new Janus.Windows.EditControls.UIGroupBox();
            this.txtmauketqua = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label4 = new System.Windows.Forms.Label();
            this.txtketluan = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.chktrangthai = new Janus.Windows.EditControls.UICheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtmaketqua = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txttenketqua = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtid = new Janus.Windows.GridEX.EditControls.EditBox();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.uiTab1 = new Janus.Windows.UI.Tab.UITab();
            this.tabcontentrtf = new Janus.Windows.UI.Tab.UITabPage();
            this.rtf = new RicherTextBox.RicherTextBox();
            this.tabcontenthtml = new Janus.Windows.UI.Tab.UITabPage();
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.uiGroupBox3 = new Janus.Windows.EditControls.UIGroupBox();
            this.cmdThemMoi = new Janus.Windows.EditControls.UIButton();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpControl)).BeginInit();
            this.grpControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiTab1)).BeginInit();
            this.uiTab1.SuspendLayout();
            this.tabcontentrtf.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox3)).BeginInit();
            this.uiGroupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiStatusBar1
            // 
            this.uiStatusBar1.Font = new System.Drawing.Font("Arial", 9.75F);
            this.uiStatusBar1.Location = new System.Drawing.Point(0, 708);
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel4.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel4.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel4.Key = "";
            uiStatusBarPanel4.ProgressBarValue = 0;
            uiStatusBarPanel4.Text = "Ctrl+N: thêm mới";
            uiStatusBarPanel4.Width = 117;
            uiStatusBarPanel5.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel5.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel5.Key = "";
            uiStatusBarPanel5.ProgressBarValue = 0;
            uiStatusBarPanel5.Text = "Ctrl+S: Cập nhật";
            uiStatusBarPanel5.Width = 113;
            uiStatusBarPanel6.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel6.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel6.Key = "";
            uiStatusBarPanel6.ProgressBarValue = 0;
            uiStatusBarPanel6.Text = "Esc:Thoát Form hiện tại";
            uiStatusBarPanel6.Width = 155;
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel4,
            uiStatusBarPanel5,
            uiStatusBarPanel6});
            this.uiStatusBar1.Size = new System.Drawing.Size(1008, 23);
            this.uiStatusBar1.TabIndex = 13;
            this.uiStatusBar1.VisualStyle = Janus.Windows.UI.VisualStyle.OfficeXP;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 708);
            this.panel1.TabIndex = 14;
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
            this.splitContainer1.Panel1.Controls.Add(this.grpControl);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1008, 708);
            this.splitContainer1.SplitterDistance = 155;
            this.splitContainer1.TabIndex = 0;
            // 
            // grpControl
            // 
            this.grpControl.Controls.Add(this.txtmauketqua);
            this.grpControl.Controls.Add(this.label4);
            this.grpControl.Controls.Add(this.txtketluan);
            this.grpControl.Controls.Add(this.txtNoiDung);
            this.grpControl.Controls.Add(this.label3);
            this.grpControl.Controls.Add(this.chktrangthai);
            this.grpControl.Controls.Add(this.label2);
            this.grpControl.Controls.Add(this.label1);
            this.grpControl.Controls.Add(this.label8);
            this.grpControl.Controls.Add(this.txtmaketqua);
            this.grpControl.Controls.Add(this.txttenketqua);
            this.grpControl.Controls.Add(this.txtid);
            this.grpControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpControl.Location = new System.Drawing.Point(0, 0);
            this.grpControl.Name = "grpControl";
            this.grpControl.Size = new System.Drawing.Size(1008, 155);
            this.grpControl.TabIndex = 0;
            this.grpControl.Text = "Thông tin";
            // 
            // txtmauketqua
            // 
            this.txtmauketqua._backcolor = System.Drawing.SystemColors.Control;
            this.txtmauketqua._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtmauketqua._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtmauketqua.AddValues = true;
            this.txtmauketqua.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtmauketqua.AutoCompleteList")));
            this.txtmauketqua.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmauketqua.CaseSensitive = false;
            this.txtmauketqua.CompareNoID = true;
            this.txtmauketqua.DefaultCode = "-1";
            this.txtmauketqua.DefaultID = "-1";
            this.txtmauketqua.Drug_ID = null;
            this.txtmauketqua.ExtraWidth = 0;
            this.txtmauketqua.FillValueAfterSelect = false;
            this.txtmauketqua.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txtmauketqua.LOAI_DANHMUC = "HA_MAUKETQUA";
            this.txtmauketqua.Location = new System.Drawing.Point(148, 77);
            this.txtmauketqua.MaxHeight = 200;
            this.txtmauketqua.MinTypedCharacters = 2;
            this.txtmauketqua.MyCode = "-1";
            this.txtmauketqua.MyID = "-1";
            this.txtmauketqua.Name = "txtmauketqua";
            this.txtmauketqua.RaiseEvent = false;
            this.txtmauketqua.RaiseEventEnter = false;
            this.txtmauketqua.RaiseEventEnterWhenEmpty = false;
            this.txtmauketqua.SelectedIndex = -1;
            this.txtmauketqua.Size = new System.Drawing.Size(614, 26);
            this.txtmauketqua.splitChar = '@';
            this.txtmauketqua.splitCharIDAndCode = '#';
            this.txtmauketqua.TabIndex = 532;
            this.txtmauketqua.TakeCode = false;
            this.txtmauketqua.txtMyCode = null;
            this.txtmauketqua.txtMyCode_Edit = null;
            this.txtmauketqua.txtMyID = null;
            this.txtmauketqua.txtMyID_Edit = null;
            this.txtmauketqua.txtMyName = null;
            this.txtmauketqua.txtMyName_Edit = null;
            this.txtmauketqua.txtNext = null;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(35, 111);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 17);
            this.label4.TabIndex = 531;
            this.label4.Text = "Kết luận:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtketluan
            // 
            this.txtketluan._backcolor = System.Drawing.SystemColors.Control;
            this.txtketluan._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtketluan._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtketluan.AddValues = true;
            this.txtketluan.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtketluan.AutoCompleteList")));
            this.txtketluan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtketluan.CaseSensitive = false;
            this.txtketluan.CompareNoID = true;
            this.txtketluan.DefaultCode = "-1";
            this.txtketluan.DefaultID = "-1";
            this.txtketluan.Drug_ID = null;
            this.txtketluan.ExtraWidth = 0;
            this.txtketluan.FillValueAfterSelect = false;
            this.txtketluan.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txtketluan.LOAI_DANHMUC = "HA_KETLUAN";
            this.txtketluan.Location = new System.Drawing.Point(149, 107);
            this.txtketluan.MaxHeight = 200;
            this.txtketluan.MinTypedCharacters = 2;
            this.txtketluan.Multiline = true;
            this.txtketluan.MyCode = "-1";
            this.txtketluan.MyID = "-1";
            this.txtketluan.Name = "txtketluan";
            this.txtketluan.RaiseEvent = false;
            this.txtketluan.RaiseEventEnter = false;
            this.txtketluan.RaiseEventEnterWhenEmpty = false;
            this.txtketluan.SelectedIndex = -1;
            this.txtketluan.Size = new System.Drawing.Size(614, 41);
            this.txtketluan.splitChar = '@';
            this.txtketluan.splitCharIDAndCode = '#';
            this.txtketluan.TabIndex = 530;
            this.txtketluan.TakeCode = false;
            this.txtketluan.txtMyCode = null;
            this.txtketluan.txtMyCode_Edit = null;
            this.txtketluan.txtMyID = null;
            this.txtketluan.txtMyID_Edit = null;
            this.txtketluan.txtMyName = null;
            this.txtketluan.txtMyName_Edit = null;
            this.txtketluan.txtNext = null;
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Location = new System.Drawing.Point(785, 79);
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.Size = new System.Drawing.Size(168, 21);
            this.txtNoiDung.TabIndex = 529;
            this.txtNoiDung.TextChanged += new System.EventHandler(this.txtNoiDung_TextChanged);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(34, 82);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 17);
            this.label3.TabIndex = 513;
            this.label3.Text = "Tên File kết quả:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chktrangthai
            // 
            this.chktrangthai.Checked = true;
            this.chktrangthai.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chktrangthai.Location = new System.Drawing.Point(682, 25);
            this.chktrangthai.Name = "chktrangthai";
            this.chktrangthai.Size = new System.Drawing.Size(80, 23);
            this.chktrangthai.TabIndex = 511;
            this.chktrangthai.Text = "Trạng thái";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(34, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 17);
            this.label2.TabIndex = 510;
            this.label2.Text = "Tên kết quả:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 17);
            this.label1.TabIndex = 509;
            this.label1.Text = "ID:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(273, 28);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(108, 17);
            this.label8.TabIndex = 508;
            this.label8.Text = "Mã kết quả:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtmaketqua
            // 
            this.txtmaketqua.Location = new System.Drawing.Point(387, 25);
            this.txtmaketqua.Name = "txtmaketqua";
            this.txtmaketqua.Size = new System.Drawing.Size(289, 21);
            this.txtmaketqua.TabIndex = 2;
            // 
            // txttenketqua
            // 
            this.txttenketqua.Location = new System.Drawing.Point(148, 52);
            this.txttenketqua.Name = "txttenketqua";
            this.txttenketqua.Size = new System.Drawing.Size(614, 21);
            this.txttenketqua.TabIndex = 1;
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(148, 25);
            this.txtid.Name = "txtid";
            this.txtid.ReadOnly = true;
            this.txtid.Size = new System.Drawing.Size(119, 21);
            this.txtid.TabIndex = 0;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.uiTab1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.uiGroupBox3);
            this.splitContainer2.Size = new System.Drawing.Size(1008, 549);
            this.splitContainer2.SplitterDistance = 476;
            this.splitContainer2.TabIndex = 0;
            // 
            // uiTab1
            // 
            this.uiTab1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTab1.Location = new System.Drawing.Point(0, 0);
            this.uiTab1.Name = "uiTab1";
            this.uiTab1.Size = new System.Drawing.Size(1008, 476);
            this.uiTab1.TabIndex = 3;
            this.uiTab1.TabPages.AddRange(new Janus.Windows.UI.Tab.UITabPage[] {
            this.tabcontentrtf,
            this.tabcontenthtml});
            this.uiTab1.SelectedTabChanged += new Janus.Windows.UI.Tab.TabEventHandler(this.uiTab1_SelectedTabChanged);
            // 
            // tabcontentrtf
            // 
            this.tabcontentrtf.Controls.Add(this.rtf);
            this.tabcontentrtf.Location = new System.Drawing.Point(1, 23);
            this.tabcontentrtf.Name = "tabcontentrtf";
            this.tabcontentrtf.Size = new System.Drawing.Size(1004, 450);
            this.tabcontentrtf.TabStop = true;
            this.tabcontentrtf.Text = "Nội dung rtf";
            // 
            // rtf
            // 
            this.rtf._AcceptsTab = true;
            this.rtf._Multiline = true;
            this.rtf._Readonly = false;
            this.rtf.AlignCenterVisible = false;
            this.rtf.AlignLeftVisible = false;
            this.rtf.AlignRightVisible = false;
            this.rtf.BoldVisible = false;
            this.rtf.BulletsVisible = false;
            this.rtf.ChooseFontVisible = false;
            this.rtf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtf.FindReplaceVisible = false;
            this.rtf.FontColorVisible = false;
            this.rtf.FontFamilyVisible = false;
            this.rtf.FontSizeVisible = false;
            this.rtf.GroupAlignmentVisible = false;
            this.rtf.GroupBoldUnderlineItalicVisible = false;
            this.rtf.GroupFontColorVisible = false;
            this.rtf.GroupFontNameAndSizeVisible = false;
            this.rtf.GroupIndentationAndBulletsVisible = false;
            this.rtf.GroupInsertVisible = false;
            this.rtf.GroupSaveAndLoadVisible = false;
            this.rtf.GroupZoomVisible = false;
            this.rtf.INDENT = 10;
            this.rtf.IndentVisible = false;
            this.rtf.InsertPictureVisible = false;
            this.rtf.ItalicVisible = false;
            this.rtf.LoadVisible = false;
            this.rtf.Location = new System.Drawing.Point(0, 0);
            this.rtf.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rtf.Name = "rtf";
            this.rtf.OutdentVisible = false;
            this.rtf.Rtf = "{\\rtf1\\ansi\\ansicpg1252\\deff0\\nouicompat\\deflang2057{\\fonttbl{\\f0\\fnil\\fcharset20" +
    "4 Microsoft Sans Serif;}}\r\n{\\*\\generator Riched20 10.0.19041}\\viewkind4\\uc1 \r\n\\p" +
    "ard\\f0\\fs18\\lang1049\\par\r\n}\r\n";
            this.rtf.SaveVisible = false;
            this.rtf.SelectionLength = 0;
            this.rtf.SeparatorAlignVisible = false;
            this.rtf.SeparatorBoldUnderlineItalicVisible = false;
            this.rtf.SeparatorFontColorVisible = false;
            this.rtf.SeparatorFontVisible = false;
            this.rtf.SeparatorIndentAndBulletsVisible = false;
            this.rtf.SeparatorInsertVisible = false;
            this.rtf.SeparatorSaveLoadVisible = false;
            this.rtf.Size = new System.Drawing.Size(1004, 450);
            this.rtf.TabIndex = 1;
            this.rtf.ToolStripVisible = false;
            this.rtf.UnderlineVisible = false;
            this.rtf.WordWrapVisible = false;
            this.rtf.ZoomFactorTextVisible = false;
            this.rtf.ZoomInVisible = false;
            this.rtf.ZoomOutVisible = false;
            // 
            // tabcontenthtml
            // 
            this.tabcontenthtml.Location = new System.Drawing.Point(1, 23);
            this.tabcontenthtml.Name = "tabcontenthtml";
            this.tabcontenthtml.Size = new System.Drawing.Size(1004, 450);
            this.tabcontenthtml.TabStop = true;
            this.tabcontenthtml.Text = "Nội dung html";
            // 
            // webBrowser1
            // 
            this.webBrowser1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webBrowser1.Location = new System.Drawing.Point(0, 181);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(1004, 450);
            this.webBrowser1.TabIndex = 1;
            // 
            // uiGroupBox3
            // 
            this.uiGroupBox3.Controls.Add(this.cmdThemMoi);
            this.uiGroupBox3.Controls.Add(this.cmdExit);
            this.uiGroupBox3.Controls.Add(this.cmdSave);
            this.uiGroupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiGroupBox3.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox3.Name = "uiGroupBox3";
            this.uiGroupBox3.Size = new System.Drawing.Size(1008, 69);
            this.uiGroupBox3.TabIndex = 1;
            this.uiGroupBox3.Text = "Chức năng";
            // 
            // cmdThemMoi
            // 
            this.cmdThemMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdThemMoi.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdThemMoi.Image = ((System.Drawing.Image)(resources.GetObject("cmdThemMoi.Image")));
            this.cmdThemMoi.ImageSize = new System.Drawing.Size(20, 20);
            this.cmdThemMoi.Location = new System.Drawing.Point(281, 29);
            this.cmdThemMoi.Name = "cmdThemMoi";
            this.cmdThemMoi.Size = new System.Drawing.Size(121, 34);
            this.cmdThemMoi.TabIndex = 15;
            this.cmdThemMoi.Text = "Thêm(Ctrl+N)";
            this.cmdThemMoi.ToolTipText = "Lưu lại thông tin trên lưới thông tin dịch vụ";
            this.cmdThemMoi.Click += new System.EventHandler(this.uiButton1_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdExit.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExit.Image = ((System.Drawing.Image)(resources.GetObject("cmdExit.Image")));
            this.cmdExit.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdExit.Location = new System.Drawing.Point(555, 29);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(121, 34);
            this.cmdExit.TabIndex = 14;
            this.cmdExit.Text = "Thoát(Esc)";
            this.cmdExit.ToolTipText = "Thoát Form hiện tại";
            // 
            // cmdSave
            // 
            this.cmdSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSave.Image = ((System.Drawing.Image)(resources.GetObject("cmdSave.Image")));
            this.cmdSave.ImageSize = new System.Drawing.Size(20, 20);
            this.cmdSave.Location = new System.Drawing.Point(418, 29);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(121, 34);
            this.cmdSave.TabIndex = 12;
            this.cmdSave.Text = "Ghi(Ctrl+S)";
            this.cmdSave.ToolTipText = "Lưu lại thông tin trên lưới thông tin dịch vụ";
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // frm_Add_DynamicValues
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 731);
            this.Controls.Add(this.webBrowser1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.uiStatusBar1);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.Name = "frm_Add_DynamicValues";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin mẫu kết quả";
            this.Load += new System.EventHandler(this.frm_Add_DynamicValues_Load);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpControl)).EndInit();
            this.grpControl.ResumeLayout(false);
            this.grpControl.PerformLayout();
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiTab1)).EndInit();
            this.uiTab1.ResumeLayout(false);
            this.tabcontentrtf.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox3)).EndInit();
            this.uiGroupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private Janus.Windows.EditControls.UIGroupBox grpControl;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox3;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private Janus.Windows.EditControls.UIButton cmdThemMoi;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private Janus.Windows.GridEX.EditControls.EditBox txtmaketqua;
        private Janus.Windows.GridEX.EditControls.EditBox txttenketqua;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private Janus.Windows.EditControls.UICheckBox chktrangthai;
        public Janus.Windows.GridEX.EditControls.EditBox txtid;
        private System.Windows.Forms.Label label3;
        private Janus.Windows.UI.Tab.UITab uiTab1;
        private Janus.Windows.UI.Tab.UITabPage tabcontentrtf;
        private RicherTextBox.RicherTextBox rtf;
        private Janus.Windows.UI.Tab.UITabPage tabcontenthtml;
        private System.Windows.Forms.WebBrowser webBrowser1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TextBox txtNoiDung;
        private UCs.AutoCompleteTextbox_Danhmucchung txtketluan;
        private UCs.AutoCompleteTextbox_Danhmucchung txtmauketqua;
        private System.Windows.Forms.Label label4;
    }
}