namespace VMS.HIS.Share
{
    partial class frm_VnptSms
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
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel3 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel4 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.GridEX.GridEXLayout grdList_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_VnptSms));
            Janus.Windows.GridEX.GridEXLayout grdSendSMS_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.cboloai = new Janus.Windows.EditControls.UIComboBox();
            this.label42 = new System.Windows.Forms.Label();
            this.cmdSearch = new Janus.Windows.EditControls.UIButton();
            this.txtTenBN = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.label3 = new System.Windows.Forms.Label();
            this.chkByDate = new Janus.Windows.EditControls.UICheckBox();
            this.dtToDate = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.dtFromDate = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.label14 = new System.Windows.Forms.Label();
            this.uiTab1 = new Janus.Windows.UI.Tab.UITab();
            this.uiTabPage1 = new Janus.Windows.UI.Tab.UITabPage();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.grdList = new Janus.Windows.GridEX.GridEX();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.uiGroupBox2 = new Janus.Windows.EditControls.UIGroupBox();
            this.txtNoidung = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.cmdChapnhan = new Janus.Windows.EditControls.UIButton();
            this.label1 = new System.Windows.Forms.Label();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.grdSendSMS = new Janus.Windows.GridEX.GridEX();
            this.cmdXoabanghi = new Janus.Windows.EditControls.UIButton();
            this.cmdsendSMS = new Janus.Windows.EditControls.UIButton();
            this.uiTabPage2 = new Janus.Windows.UI.Tab.UITabPage();
            this.rtxtLogs = new System.Windows.Forms.RichTextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiTab1)).BeginInit();
            this.uiTab1.SuspendLayout();
            this.uiTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).BeginInit();
            this.uiGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSendSMS)).BeginInit();
            this.uiTabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiStatusBar1
            // 
            this.uiStatusBar1.Font = new System.Drawing.Font("Arial", 9F);
            this.uiStatusBar1.Location = new System.Drawing.Point(0, 654);
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel3.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel3.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel3.Key = "";
            uiStatusBarPanel3.ProgressBarValue = 0;
            uiStatusBarPanel3.Text = "Crtl + S: Cập nhật";
            uiStatusBarPanel3.Width = 111;
            uiStatusBarPanel4.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel4.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel4.Key = "";
            uiStatusBarPanel4.ProgressBarValue = 0;
            uiStatusBarPanel4.Text = "ESC: Thoát";
            uiStatusBarPanel4.Width = 77;
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel3,
            uiStatusBarPanel4});
            this.uiStatusBar1.Size = new System.Drawing.Size(1395, 23);
            this.uiStatusBar1.TabIndex = 2;
            this.uiStatusBar1.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1395, 654);
            this.panel1.TabIndex = 3;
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
            this.splitContainer1.Panel1.Controls.Add(this.uiGroupBox1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.uiTab1);
            this.splitContainer1.Size = new System.Drawing.Size(1395, 654);
            this.splitContainer1.SplitterDistance = 99;
            this.splitContainer1.TabIndex = 0;
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.cboloai);
            this.uiGroupBox1.Controls.Add(this.label42);
            this.uiGroupBox1.Controls.Add(this.cmdSearch);
            this.uiGroupBox1.Controls.Add(this.txtTenBN);
            this.uiGroupBox1.Controls.Add(this.label3);
            this.uiGroupBox1.Controls.Add(this.chkByDate);
            this.uiGroupBox1.Controls.Add(this.dtToDate);
            this.uiGroupBox1.Controls.Add(this.dtFromDate);
            this.uiGroupBox1.Controls.Add(this.label14);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiGroupBox1.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Size = new System.Drawing.Size(1395, 99);
            this.uiGroupBox1.TabIndex = 0;
            this.uiGroupBox1.Text = "Thông tin tìm kiếm";
            // 
            // cboloai
            // 
            this.cboloai.BackColor = System.Drawing.Color.White;
            this.cboloai.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.cboloai.Location = new System.Drawing.Point(112, 72);
            this.cboloai.Name = "cboloai";
            this.cboloai.Size = new System.Drawing.Size(303, 21);
            this.cboloai.TabIndex = 621;
            this.cboloai.Text = "Tất  cả";
            this.cboloai.Visible = false;
            this.cboloai.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            // 
            // label42
            // 
            this.label42.Font = new System.Drawing.Font("Arial", 9F);
            this.label42.Location = new System.Drawing.Point(7, 74);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(101, 19);
            this.label42.TabIndex = 620;
            this.label42.Text = "Loại tìm kiếm:";
            this.label42.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label42.Visible = false;
            // 
            // cmdSearch
            // 
            this.cmdSearch.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSearch.Image = ((System.Drawing.Image)(resources.GetObject("cmdSearch.Image")));
            this.cmdSearch.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdSearch.Location = new System.Drawing.Point(436, 20);
            this.cmdSearch.Name = "cmdSearch";
            this.cmdSearch.Size = new System.Drawing.Size(110, 48);
            this.cmdSearch.TabIndex = 83;
            this.cmdSearch.Text = "Tìm kiếm";
            this.cmdSearch.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.cmdSearch.Click += new System.EventHandler(this.cmdSearch_Click);
            // 
            // txtTenBN
            // 
            this.txtTenBN.BackColor = System.Drawing.Color.White;
            this.txtTenBN.Font = new System.Drawing.Font("Arial", 9F);
            this.txtTenBN.Location = new System.Drawing.Point(112, 47);
            this.txtTenBN.Name = "txtTenBN";
            this.txtTenBN.Size = new System.Drawing.Size(303, 21);
            this.txtTenBN.TabIndex = 82;
            this.txtTenBN.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtTenBN.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Arial", 9F);
            this.label3.Location = new System.Drawing.Point(42, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 23);
            this.label3.TabIndex = 81;
            this.label3.Text = "Họ và tên:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkByDate
            // 
            this.chkByDate.Checked = true;
            this.chkByDate.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkByDate.Font = new System.Drawing.Font("Arial", 9F);
            this.chkByDate.Location = new System.Drawing.Point(41, 20);
            this.chkByDate.Name = "chkByDate";
            this.chkByDate.Size = new System.Drawing.Size(71, 23);
            this.chkByDate.TabIndex = 75;
            this.chkByDate.TabStop = false;
            this.chkByDate.Text = "Từ ngày:";
            // 
            // dtToDate
            // 
            this.dtToDate.CustomFormat = "dd/MM/yyyy";
            this.dtToDate.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtToDate.DropDownCalendar.FirstMonth = new System.DateTime(2022, 9, 1, 0, 0, 0, 0);
            this.dtToDate.DropDownCalendar.Name = "";
            this.dtToDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            this.dtToDate.Font = new System.Drawing.Font("Arial", 9F);
            this.dtToDate.Location = new System.Drawing.Point(305, 20);
            this.dtToDate.Name = "dtToDate";
            this.dtToDate.ShowUpDown = true;
            this.dtToDate.Size = new System.Drawing.Size(110, 21);
            this.dtToDate.TabIndex = 77;
            this.dtToDate.Value = new System.DateTime(2013, 8, 10, 0, 0, 0, 0);
            this.dtToDate.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            // 
            // dtFromDate
            // 
            this.dtFromDate.CustomFormat = "dd/MM/yyyy";
            this.dtFromDate.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtFromDate.DropDownCalendar.FirstMonth = new System.DateTime(2022, 9, 1, 0, 0, 0, 0);
            this.dtFromDate.DropDownCalendar.Name = "";
            this.dtFromDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            this.dtFromDate.Font = new System.Drawing.Font("Arial", 9F);
            this.dtFromDate.Location = new System.Drawing.Point(112, 20);
            this.dtFromDate.Name = "dtFromDate";
            this.dtFromDate.ShowUpDown = true;
            this.dtFromDate.Size = new System.Drawing.Size(114, 21);
            this.dtFromDate.TabIndex = 76;
            this.dtFromDate.Value = new System.DateTime(2013, 8, 10, 0, 0, 0, 0);
            this.dtFromDate.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("Arial", 9F);
            this.label14.Location = new System.Drawing.Point(224, 23);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(75, 15);
            this.label14.TabIndex = 78;
            this.label14.Text = "đến ngày:";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // uiTab1
            // 
            this.uiTab1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTab1.Location = new System.Drawing.Point(0, 0);
            this.uiTab1.Name = "uiTab1";
            this.uiTab1.Size = new System.Drawing.Size(1395, 551);
            this.uiTab1.TabIndex = 0;
            this.uiTab1.TabPages.AddRange(new Janus.Windows.UI.Tab.UITabPage[] {
            this.uiTabPage1,
            this.uiTabPage2});
            // 
            // uiTabPage1
            // 
            this.uiTabPage1.Controls.Add(this.splitContainer2);
            this.uiTabPage1.Location = new System.Drawing.Point(1, 23);
            this.uiTabPage1.Name = "uiTabPage1";
            this.uiTabPage1.Size = new System.Drawing.Size(1391, 525);
            this.uiTabPage1.TabStop = true;
            this.uiTabPage1.Text = "Danh sách khách hàng";
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.grdList);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.splitContainer3);
            this.splitContainer2.Size = new System.Drawing.Size(1391, 525);
            this.splitContainer2.SplitterDistance = 398;
            this.splitContainer2.TabIndex = 0;
            // 
            // grdList
            // 
            this.grdList.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            this.grdList.BackColor = System.Drawing.Color.Silver;
            this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc" +
    " thông tin bệnh nhân đưa vào phòng khám</FilterRowInfoText></LocalizableData>";
            grdList_DesignTimeLayout.LayoutString = resources.GetString("grdList_DesignTimeLayout.LayoutString");
            this.grdList.DesignTimeLayout = grdList_DesignTimeLayout;
            this.grdList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdList.DynamicFiltering = true;
            this.grdList.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
            this.grdList.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdList.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdList.FilterRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grdList.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdList.FocusCellFormatStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.grdList.FocusCellFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdList.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdList.FrozenColumns = -1;
            this.grdList.GroupByBoxVisible = false;
            this.grdList.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdList.LinkFormatStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.grdList.Location = new System.Drawing.Point(0, 0);
            this.grdList.Name = "grdList";
            this.grdList.RecordNavigator = true;
            this.grdList.RowHeaderContent = Janus.Windows.GridEX.RowHeaderContent.RowIndex;
            this.grdList.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdList.SelectedFormatStyle.Alpha = 2;
            this.grdList.SelectedFormatStyle.BackColor = System.Drawing.Color.SteelBlue;
            this.grdList.SelectedFormatStyle.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.grdList.SelectedFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdList.SelectedFormatStyle.ForeColor = System.Drawing.Color.White;
            this.grdList.SelectedInactiveFormatStyle.ForeColor = System.Drawing.Color.Black;
            this.grdList.Size = new System.Drawing.Size(398, 525);
            this.grdList.TabIndex = 11;
            this.grdList.TabStop = false;
            this.grdList.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.uiGroupBox2);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.splitContainer4);
            this.splitContainer3.Size = new System.Drawing.Size(989, 525);
            this.splitContainer3.SplitterDistance = 81;
            this.splitContainer3.TabIndex = 0;
            // 
            // uiGroupBox2
            // 
            this.uiGroupBox2.Controls.Add(this.txtNoidung);
            this.uiGroupBox2.Controls.Add(this.cmdChapnhan);
            this.uiGroupBox2.Controls.Add(this.label1);
            this.uiGroupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiGroupBox2.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox2.Name = "uiGroupBox2";
            this.uiGroupBox2.Size = new System.Drawing.Size(989, 81);
            this.uiGroupBox2.TabIndex = 1;
            this.uiGroupBox2.Text = "Nội dung tin nhắn";
            // 
            // txtNoidung
            // 
            this.txtNoidung._backcolor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtNoidung._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoidung._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNoidung.AddValues = true;
            this.txtNoidung.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNoidung.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtNoidung.AutoCompleteList")));
            this.txtNoidung.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNoidung.CaseSensitive = false;
            this.txtNoidung.CompareNoID = true;
            this.txtNoidung.DefaultCode = "-1";
            this.txtNoidung.DefaultID = "-1";
            this.txtNoidung.Drug_ID = null;
            this.txtNoidung.ExtraWidth = 0;
            this.txtNoidung.FillValueAfterSelect = false;
            this.txtNoidung.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoidung.LOAI_DANHMUC = "SMS_NOIDUNG";
            this.txtNoidung.Location = new System.Drawing.Point(65, 37);
            this.txtNoidung.MaxHeight = 200;
            this.txtNoidung.MinTypedCharacters = 2;
            this.txtNoidung.MyCode = "-1";
            this.txtNoidung.MyID = "-1";
            this.txtNoidung.Name = "txtNoidung";
            this.txtNoidung.RaiseEvent = false;
            this.txtNoidung.RaiseEventEnter = false;
            this.txtNoidung.RaiseEventEnterWhenEmpty = false;
            this.txtNoidung.SelectedIndex = -1;
            this.txtNoidung.Size = new System.Drawing.Size(833, 21);
            this.txtNoidung.splitChar = '@';
            this.txtNoidung.splitCharIDAndCode = '#';
            this.txtNoidung.TabIndex = 26;
            this.txtNoidung.TakeCode = false;
            this.txtNoidung.txtMyCode = null;
            this.txtNoidung.txtMyCode_Edit = null;
            this.txtNoidung.txtMyID = null;
            this.txtNoidung.txtMyID_Edit = null;
            this.txtNoidung.txtMyName = null;
            this.txtNoidung.txtMyName_Edit = null;
            this.txtNoidung.txtNext = null;
            // 
            // cmdChapnhan
            // 
            this.cmdChapnhan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdChapnhan.Location = new System.Drawing.Point(904, 32);
            this.cmdChapnhan.Name = "cmdChapnhan";
            this.cmdChapnhan.Size = new System.Drawing.Size(76, 31);
            this.cmdChapnhan.TabIndex = 2;
            this.cmdChapnhan.Text = "Chấp nhận";
            this.cmdChapnhan.Click += new System.EventHandler(this.cmdChapnhan_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(6, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 21);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nội dung: ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.Location = new System.Drawing.Point(0, 0);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.grdSendSMS);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.cmdXoabanghi);
            this.splitContainer4.Panel2.Controls.Add(this.cmdsendSMS);
            this.splitContainer4.Size = new System.Drawing.Size(989, 440);
            this.splitContainer4.SplitterDistance = 386;
            this.splitContainer4.TabIndex = 13;
            // 
            // grdSendSMS
            // 
            this.grdSendSMS.BackColor = System.Drawing.Color.Silver;
            this.grdSendSMS.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc" +
    " thông tin bệnh nhân đưa vào phòng khám</FilterRowInfoText></LocalizableData>";
            grdSendSMS_DesignTimeLayout.LayoutString = resources.GetString("grdSendSMS_DesignTimeLayout.LayoutString");
            this.grdSendSMS.DesignTimeLayout = grdSendSMS_DesignTimeLayout;
            this.grdSendSMS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSendSMS.DynamicFiltering = true;
            this.grdSendSMS.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
            this.grdSendSMS.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdSendSMS.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdSendSMS.FilterRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grdSendSMS.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdSendSMS.FocusCellFormatStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.grdSendSMS.FocusCellFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdSendSMS.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdSendSMS.FrozenColumns = -1;
            this.grdSendSMS.GroupByBoxVisible = false;
            this.grdSendSMS.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdSendSMS.LinkFormatStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.grdSendSMS.Location = new System.Drawing.Point(0, 0);
            this.grdSendSMS.Name = "grdSendSMS";
            this.grdSendSMS.RecordNavigator = true;
            this.grdSendSMS.RowHeaderContent = Janus.Windows.GridEX.RowHeaderContent.RowIndex;
            this.grdSendSMS.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdSendSMS.SelectedFormatStyle.Alpha = 2;
            this.grdSendSMS.SelectedFormatStyle.BackColor = System.Drawing.Color.SteelBlue;
            this.grdSendSMS.SelectedFormatStyle.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.grdSendSMS.SelectedFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdSendSMS.SelectedFormatStyle.ForeColor = System.Drawing.Color.White;
            this.grdSendSMS.SelectedInactiveFormatStyle.ForeColor = System.Drawing.Color.Black;
            this.grdSendSMS.Size = new System.Drawing.Size(989, 386);
            this.grdSendSMS.TabIndex = 12;
            this.grdSendSMS.TabStop = false;
            this.grdSendSMS.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // cmdXoabanghi
            // 
            this.cmdXoabanghi.Location = new System.Drawing.Point(37, 0);
            this.cmdXoabanghi.Name = "cmdXoabanghi";
            this.cmdXoabanghi.Size = new System.Drawing.Size(279, 50);
            this.cmdXoabanghi.TabIndex = 4;
            this.cmdXoabanghi.Text = "Xóa bản ghi";
            this.cmdXoabanghi.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.cmdXoabanghi.Click += new System.EventHandler(this.cmdXoabanghi_Click);
            // 
            // cmdsendSMS
            // 
            this.cmdsendSMS.Location = new System.Drawing.Point(343, 0);
            this.cmdsendSMS.Name = "cmdsendSMS";
            this.cmdsendSMS.Size = new System.Drawing.Size(279, 50);
            this.cmdsendSMS.TabIndex = 3;
            this.cmdsendSMS.Text = "Gửi tin nhắn";
            this.cmdsendSMS.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.cmdsendSMS.Click += new System.EventHandler(this.cmdsendSMS_Click);
            // 
            // uiTabPage2
            // 
            this.uiTabPage2.Controls.Add(this.rtxtLogs);
            this.uiTabPage2.Location = new System.Drawing.Point(1, 23);
            this.uiTabPage2.Name = "uiTabPage2";
            this.uiTabPage2.Size = new System.Drawing.Size(940, 525);
            this.uiTabPage2.TabStop = true;
            this.uiTabPage2.Text = "Tab log";
            // 
            // rtxtLogs
            // 
            this.rtxtLogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtxtLogs.Location = new System.Drawing.Point(0, 0);
            this.rtxtLogs.Name = "rtxtLogs";
            this.rtxtLogs.Size = new System.Drawing.Size(940, 525);
            this.rtxtLogs.TabIndex = 0;
            this.rtxtLogs.Text = "";
            // 
            // frm_VnptSms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1395, 677);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.uiStatusBar1);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.Name = "frm_VnptSms";
            this.Text = "frm_VnptSms";
            this.Load += new System.EventHandler(this.frm_VnptSms_Load);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiTab1)).EndInit();
            this.uiTab1.ResumeLayout(false);
            this.uiTabPage1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdList)).EndInit();
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).EndInit();
            this.uiGroupBox2.ResumeLayout(false);
            this.uiGroupBox2.PerformLayout();
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSendSMS)).EndInit();
            this.uiTabPage2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        private Janus.Windows.UI.Tab.UITab uiTab1;
        private Janus.Windows.UI.Tab.UITabPage uiTabPage1;
        private Janus.Windows.UI.Tab.UITabPage uiTabPage2;
        private System.Windows.Forms.RichTextBox rtxtLogs;
        private Janus.Windows.GridEX.GridEX grdList;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox2;
        private Janus.Windows.EditControls.UIButton cmdChapnhan;
        private System.Windows.Forms.Label label1;
        private Janus.Windows.GridEX.GridEX grdSendSMS;
        private VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung txtNoidung;
        private Janus.Windows.EditControls.UICheckBox chkByDate;
        private Janus.Windows.CalendarCombo.CalendarCombo dtToDate;
        private Janus.Windows.CalendarCombo.CalendarCombo dtFromDate;
        private System.Windows.Forms.Label label14;
        private Janus.Windows.GridEX.EditControls.MaskedEditBox txtTenBN;
        private System.Windows.Forms.Label label3;
        private Janus.Windows.EditControls.UIButton cmdSearch;
        private Janus.Windows.EditControls.UIComboBox cboloai;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private Janus.Windows.EditControls.UIButton cmdsendSMS;
        private Janus.Windows.EditControls.UIButton cmdXoabanghi;
    }
}

