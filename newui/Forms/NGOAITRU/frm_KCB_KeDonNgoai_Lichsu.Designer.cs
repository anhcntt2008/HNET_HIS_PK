namespace VNS.HIS.UI.Forms.NGOAITRU
{
    partial class frm_KCB_KeDonNgoai_Lichsu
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
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel5 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel6 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_KCB_KeDonNgoai_Lichsu));
            Janus.Windows.GridEX.GridEXLayout grdPresDetail_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.StatusBar = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.txtketluan = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label46 = new System.Windows.Forms.Label();
            this.txtChanDoan = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.lblketluan = new System.Windows.Forms.Label();
            this.txtCannang = new MaskedTextBox.MaskedTextBox();
            this.label35 = new System.Windows.Forms.Label();
            this.txtYearBirth = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label27 = new System.Windows.Forms.Label();
            this.txtSex = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtPatientName = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtAddress = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtPatientCode = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPatientID = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label28 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.grdPresDetail = new Janus.Windows.GridEX.GridEX();
            this.cmdDelete = new Janus.Windows.EditControls.UIButton();
            this.cmdPrintPres = new Janus.Windows.EditControls.UIButton();
            this.cmdSavePres = new Janus.Windows.EditControls.UIButton();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdPresDetail)).BeginInit();
            this.SuspendLayout();
            // 
            // StatusBar
            // 
            this.StatusBar.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StatusBar.Location = new System.Drawing.Point(0, 625);
            this.StatusBar.Name = "StatusBar";
            uiStatusBarPanel1.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel1.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel1.FormatStyle.FontBold = Janus.Windows.UI.TriState.True;
            uiStatusBarPanel1.FormatStyle.ForeColor = System.Drawing.Color.Navy;
            uiStatusBarPanel1.Key = "Tongtien";
            uiStatusBarPanel1.ProgressBarValue = 0;
            uiStatusBarPanel1.Text = "Tổng tiền BN:";
            uiStatusBarPanel1.Width = 102;
            uiStatusBarPanel2.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel2.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel2.Key = "";
            uiStatusBarPanel2.ProgressBarValue = 0;
            uiStatusBarPanel2.Text = "Ctrl+A: Thêm thuốc";
            uiStatusBarPanel2.Width = 129;
            uiStatusBarPanel3.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel3.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel3.Key = "";
            uiStatusBarPanel3.ProgressBarValue = 0;
            uiStatusBarPanel3.Text = "Ctrl+S: Lưu đơn thuốc";
            uiStatusBarPanel3.Width = 147;
            uiStatusBarPanel4.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel4.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel4.Key = "";
            uiStatusBarPanel4.ProgressBarValue = 0;
            uiStatusBarPanel4.Text = "F4: In đơn thuốc";
            uiStatusBarPanel4.Width = 112;
            uiStatusBarPanel5.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel5.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel5.Key = "";
            uiStatusBarPanel5.ProgressBarValue = 0;
            uiStatusBarPanel5.Text = "F3: Quay lại ô tìm kiếm thuốc";
            uiStatusBarPanel5.Width = 188;
            uiStatusBarPanel6.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel6.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel6.Key = "";
            uiStatusBarPanel6.ProgressBarValue = 0;
            uiStatusBarPanel6.Text = "Esc: Thoát Form";
            uiStatusBarPanel6.Width = 113;
            this.StatusBar.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel1,
            uiStatusBarPanel2,
            uiStatusBarPanel3,
            uiStatusBarPanel4,
            uiStatusBarPanel5,
            uiStatusBarPanel6});
            this.StatusBar.Size = new System.Drawing.Size(947, 23);
            this.StatusBar.TabIndex = 520;
            this.StatusBar.TabStop = false;
            this.StatusBar.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(947, 625);
            this.panel1.TabIndex = 521;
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
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(947, 625);
            this.splitContainer1.SplitterDistance = 146;
            this.splitContainer1.TabIndex = 0;
            this.splitContainer1.TabStop = false;
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.txtketluan);
            this.uiGroupBox1.Controls.Add(this.label46);
            this.uiGroupBox1.Controls.Add(this.txtChanDoan);
            this.uiGroupBox1.Controls.Add(this.lblketluan);
            this.uiGroupBox1.Controls.Add(this.txtCannang);
            this.uiGroupBox1.Controls.Add(this.label35);
            this.uiGroupBox1.Controls.Add(this.txtYearBirth);
            this.uiGroupBox1.Controls.Add(this.label27);
            this.uiGroupBox1.Controls.Add(this.txtSex);
            this.uiGroupBox1.Controls.Add(this.txtPatientName);
            this.uiGroupBox1.Controls.Add(this.txtAddress);
            this.uiGroupBox1.Controls.Add(this.txtPatientCode);
            this.uiGroupBox1.Controls.Add(this.label4);
            this.uiGroupBox1.Controls.Add(this.txtPatientID);
            this.uiGroupBox1.Controls.Add(this.label28);
            this.uiGroupBox1.Controls.Add(this.label1);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiGroupBox1.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Size = new System.Drawing.Size(947, 146);
            this.uiGroupBox1.TabIndex = 0;
            this.uiGroupBox1.Text = "Thông tin người bệnh";
            // 
            // txtketluan
            // 
            this.txtketluan._backcolor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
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
            this.txtketluan.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtketluan.LOAI_DANHMUC = "CHANDOAN";
            this.txtketluan.Location = new System.Drawing.Point(106, 94);
            this.txtketluan.MaxHeight = -1;
            this.txtketluan.MinTypedCharacters = 2;
            this.txtketluan.MyCode = "-1";
            this.txtketluan.MyID = "-1";
            this.txtketluan.Name = "txtketluan";
            this.txtketluan.RaiseEvent = false;
            this.txtketluan.RaiseEventEnter = false;
            this.txtketluan.RaiseEventEnterWhenEmpty = false;
            this.txtketluan.SelectedIndex = -1;
            this.txtketluan.Size = new System.Drawing.Size(486, 21);
            this.txtketluan.splitChar = '@';
            this.txtketluan.splitCharIDAndCode = '#';
            this.txtketluan.TabIndex = 622;
            this.txtketluan.TakeCode = false;
            this.txtketluan.txtMyCode = null;
            this.txtketluan.txtMyCode_Edit = null;
            this.txtketluan.txtMyID = null;
            this.txtketluan.txtMyID_Edit = null;
            this.txtketluan.txtMyName = null;
            this.txtketluan.txtMyName_Edit = null;
            this.txtketluan.txtNext = null;
            // 
            // label46
            // 
            this.label46.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label46.Location = new System.Drawing.Point(31, 118);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(73, 21);
            this.label46.TabIndex = 621;
            this.label46.Text = "Chẩn đoán:";
            this.label46.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtChanDoan
            // 
            this.txtChanDoan._backcolor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtChanDoan._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChanDoan._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtChanDoan.AddValues = true;
            this.txtChanDoan.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtChanDoan.AutoCompleteList")));
            this.txtChanDoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtChanDoan.CaseSensitive = false;
            this.txtChanDoan.CompareNoID = true;
            this.txtChanDoan.DefaultCode = "-1";
            this.txtChanDoan.DefaultID = "-1";
            this.txtChanDoan.Drug_ID = null;
            this.txtChanDoan.ExtraWidth = 0;
            this.txtChanDoan.FillValueAfterSelect = false;
            this.txtChanDoan.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChanDoan.LOAI_DANHMUC = "CHANDOAN";
            this.txtChanDoan.Location = new System.Drawing.Point(106, 119);
            this.txtChanDoan.MaxHeight = -1;
            this.txtChanDoan.MinTypedCharacters = 2;
            this.txtChanDoan.MyCode = "-1";
            this.txtChanDoan.MyID = "-1";
            this.txtChanDoan.Name = "txtChanDoan";
            this.txtChanDoan.RaiseEvent = false;
            this.txtChanDoan.RaiseEventEnter = false;
            this.txtChanDoan.RaiseEventEnterWhenEmpty = false;
            this.txtChanDoan.SelectedIndex = -1;
            this.txtChanDoan.Size = new System.Drawing.Size(486, 21);
            this.txtChanDoan.splitChar = '@';
            this.txtChanDoan.splitCharIDAndCode = '#';
            this.txtChanDoan.TabIndex = 620;
            this.txtChanDoan.TakeCode = false;
            this.txtChanDoan.txtMyCode = null;
            this.txtChanDoan.txtMyCode_Edit = null;
            this.txtChanDoan.txtMyID = null;
            this.txtChanDoan.txtMyID_Edit = null;
            this.txtChanDoan.txtMyName = null;
            this.txtChanDoan.txtMyName_Edit = null;
            this.txtChanDoan.txtNext = null;
            // 
            // lblketluan
            // 
            this.lblketluan.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblketluan.Location = new System.Drawing.Point(22, 94);
            this.lblketluan.Name = "lblketluan";
            this.lblketluan.Size = new System.Drawing.Size(84, 21);
            this.lblketluan.TabIndex = 623;
            this.lblketluan.Text = "Kết luận TMH:";
            this.lblketluan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCannang
            // 
            this.txtCannang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCannang.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCannang.Location = new System.Drawing.Point(456, 46);
            this.txtCannang.Masked = MaskedTextBox.Mask.Decimal;
            this.txtCannang.MaxLength = 4;
            this.txtCannang.Name = "txtCannang";
            this.txtCannang.Size = new System.Drawing.Size(136, 21);
            this.txtCannang.TabIndex = 619;
            this.txtCannang.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label35
            // 
            this.label35.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label35.Location = new System.Drawing.Point(382, 47);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(74, 17);
            this.label35.TabIndex = 618;
            this.label35.Text = "Cân nặng:";
            this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtYearBirth
            // 
            this.txtYearBirth.ButtonFont = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtYearBirth.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtYearBirth.Location = new System.Drawing.Point(325, 44);
            this.txtYearBirth.Name = "txtYearBirth";
            this.txtYearBirth.ReadOnly = true;
            this.txtYearBirth.Size = new System.Drawing.Size(57, 23);
            this.txtYearBirth.TabIndex = 586;
            this.txtYearBirth.TabStop = false;
            this.txtYearBirth.Text = "15 tháng";
            this.txtYearBirth.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtYearBirth.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label27
            // 
            this.label27.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.Location = new System.Drawing.Point(30, 71);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(74, 17);
            this.label27.TabIndex = 589;
            this.label27.Text = "Địa chỉ:";
            this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtSex
            // 
            this.txtSex.ButtonFont = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSex.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSex.Location = new System.Drawing.Point(292, 44);
            this.txtSex.Name = "txtSex";
            this.txtSex.ReadOnly = true;
            this.txtSex.Size = new System.Drawing.Size(31, 23);
            this.txtSex.TabIndex = 585;
            this.txtSex.TabStop = false;
            this.txtSex.Text = "Nam";
            this.txtSex.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtSex.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txtPatientName
            // 
            this.txtPatientName.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientName.Location = new System.Drawing.Point(106, 44);
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.ReadOnly = true;
            this.txtPatientName.Size = new System.Drawing.Size(186, 23);
            this.txtPatientName.TabIndex = 584;
            this.txtPatientName.TabStop = false;
            this.txtPatientName.Text = "Nguyễn thị phương thanh";
            this.txtPatientName.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtPatientName.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(106, 69);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ReadOnly = true;
            this.txtAddress.Size = new System.Drawing.Size(486, 21);
            this.txtAddress.TabIndex = 587;
            this.txtAddress.TabStop = false;
            this.txtAddress.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txtPatientCode
            // 
            this.txtPatientCode.BackColor = System.Drawing.Color.Honeydew;
            this.txtPatientCode.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientCode.Location = new System.Drawing.Point(259, 20);
            this.txtPatientCode.Name = "txtPatientCode";
            this.txtPatientCode.ReadOnly = true;
            this.txtPatientCode.Size = new System.Drawing.Size(123, 23);
            this.txtPatientCode.TabIndex = 583;
            this.txtPatientCode.TabStop = false;
            this.txtPatientCode.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtPatientCode.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(30, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 17);
            this.label4.TabIndex = 590;
            this.label4.Text = "Họ và tên:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPatientID
            // 
            this.txtPatientID.BackColor = System.Drawing.Color.Honeydew;
            this.txtPatientID.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientID.Location = new System.Drawing.Point(106, 20);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.ReadOnly = true;
            this.txtPatientID.Size = new System.Drawing.Size(69, 21);
            this.txtPatientID.TabIndex = 582;
            this.txtPatientID.TabStop = false;
            this.txtPatientID.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtPatientID.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label28
            // 
            this.label28.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.ForeColor = System.Drawing.Color.Black;
            this.label28.Location = new System.Drawing.Point(30, 26);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(74, 17);
            this.label28.TabIndex = 588;
            this.label28.Text = "Mã BN :";
            this.label28.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(179, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 15);
            this.label1.TabIndex = 591;
            this.label1.Text = "Mã lần khám :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            this.splitContainer2.Panel1.Controls.Add(this.grdPresDetail);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.cmdDelete);
            this.splitContainer2.Panel2.Controls.Add(this.cmdPrintPres);
            this.splitContainer2.Panel2.Controls.Add(this.cmdSavePres);
            this.splitContainer2.Panel2.Controls.Add(this.cmdExit);
            this.splitContainer2.Size = new System.Drawing.Size(947, 475);
            this.splitContainer2.SplitterDistance = 401;
            this.splitContainer2.TabIndex = 0;
            this.splitContainer2.TabStop = false;
            // 
            // grdPresDetail
            // 
            grdPresDetail_DesignTimeLayout.LayoutString = resources.GetString("grdPresDetail_DesignTimeLayout.LayoutString");
            this.grdPresDetail.DesignTimeLayout = grdPresDetail_DesignTimeLayout;
            this.grdPresDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdPresDetail.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
            this.grdPresDetail.Font = new System.Drawing.Font("Arial", 9F);
            this.grdPresDetail.FrozenColumns = 2;
            this.grdPresDetail.GroupByBoxVisible = false;
            this.grdPresDetail.GroupRowFormatStyle.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grdPresDetail.GroupTotalRowFormatStyle.BackColor = System.Drawing.Color.White;
            this.grdPresDetail.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdPresDetail.Location = new System.Drawing.Point(0, 0);
            this.grdPresDetail.Name = "grdPresDetail";
            this.grdPresDetail.RowFormatStyle.Font = new System.Drawing.Font("Arial", 9F);
            this.grdPresDetail.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdPresDetail.SelectedFormatStyle.BackColor = System.Drawing.Color.SteelBlue;
            this.grdPresDetail.Size = new System.Drawing.Size(947, 401);
            this.grdPresDetail.TabIndex = 21;
            this.grdPresDetail.TabStop = false;
            this.grdPresDetail.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdPresDetail.TotalRowFormatStyle.BackColor = System.Drawing.Color.White;
            this.grdPresDetail.TotalRowFormatStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.grdPresDetail.TotalRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdPresDetail.TotalRowPosition = Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
            this.grdPresDetail.UpdateMode = Janus.Windows.GridEX.UpdateMode.CellUpdate;
            this.grdPresDetail.UseGroupRowSelector = true;
            this.grdPresDetail.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            this.grdPresDetail.CellUpdated += new Janus.Windows.GridEX.ColumnActionEventHandler(this.grdPresDetail_CellUpdated);
            this.grdPresDetail.UpdatingCell += new Janus.Windows.GridEX.UpdatingCellEventHandler(this.grdPresDetail_UpdatingCell);
            // 
            // cmdDelete
            // 
            this.cmdDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdDelete.Image = ((System.Drawing.Image)(resources.GetObject("cmdDelete.Image")));
            this.cmdDelete.Location = new System.Drawing.Point(379, 22);
            this.cmdDelete.Name = "cmdDelete";
            this.cmdDelete.Size = new System.Drawing.Size(104, 40);
            this.cmdDelete.TabIndex = 3;
            this.cmdDelete.TabStop = false;
            this.cmdDelete.Text = "Xóa thuốc";
            this.cmdDelete.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdDelete.Click += new System.EventHandler(this.cmdDelete_Click);
            // 
            // cmdPrintPres
            // 
            this.cmdPrintPres.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdPrintPres.Image = ((System.Drawing.Image)(resources.GetObject("cmdPrintPres.Image")));
            this.cmdPrintPres.Location = new System.Drawing.Point(270, 22);
            this.cmdPrintPres.Name = "cmdPrintPres";
            this.cmdPrintPres.Size = new System.Drawing.Size(104, 40);
            this.cmdPrintPres.TabIndex = 1;
            this.cmdPrintPres.Text = "In đơn";
            this.cmdPrintPres.ToolTipText = "In thông tin đơn thuốc";
            this.cmdPrintPres.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdPrintPres.Click += new System.EventHandler(this.cmdPrintPres_Click);
            // 
            // cmdSavePres
            // 
            this.cmdSavePres.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdSavePres.Image = ((System.Drawing.Image)(resources.GetObject("cmdSavePres.Image")));
            this.cmdSavePres.Location = new System.Drawing.Point(488, 22);
            this.cmdSavePres.Name = "cmdSavePres";
            this.cmdSavePres.Size = new System.Drawing.Size(104, 40);
            this.cmdSavePres.TabIndex = 0;
            this.cmdSavePres.Text = "Cập nhật";
            this.cmdSavePres.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdSavePres.Click += new System.EventHandler(this.cmdSavePres_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdExit.Image = ((System.Drawing.Image)(resources.GetObject("cmdExit.Image")));
            this.cmdExit.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdExit.Location = new System.Drawing.Point(596, 22);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(104, 40);
            this.cmdExit.TabIndex = 2;
            this.cmdExit.Text = "Thoát";
            this.cmdExit.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // frm_KCB_KeDonNgoai_Lichsu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(947, 648);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.StatusBar);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "frm_KCB_KeDonNgoai_Lichsu";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kê đơn ngoài";
            this.Load += new System.EventHandler(this.frm_KCB_KeDonNgoai_Lichsu_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_KCB_KeDonNgoai_Lichsu_KeyDown);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox1.PerformLayout();
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdPresDetail)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.UI.StatusBar.UIStatusBar StatusBar;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private Janus.Windows.GridEX.GridEX grdPresDetail;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private Janus.Windows.EditControls.UIButton cmdDelete;
        internal Janus.Windows.EditControls.UIButton cmdPrintPres;
        internal Janus.Windows.EditControls.UIButton cmdSavePres;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        public Janus.Windows.GridEX.EditControls.EditBox txtYearBirth;
        internal System.Windows.Forms.Label label27;
        public Janus.Windows.GridEX.EditControls.EditBox txtSex;
        public Janus.Windows.GridEX.EditControls.EditBox txtPatientName;
        private Janus.Windows.GridEX.EditControls.EditBox txtAddress;
        internal Janus.Windows.GridEX.EditControls.EditBox txtPatientCode;
        internal System.Windows.Forms.Label label4;
        internal Janus.Windows.GridEX.EditControls.EditBox txtPatientID;
        internal System.Windows.Forms.Label label28;
        internal System.Windows.Forms.Label label1;
        private MaskedTextBox.MaskedTextBox txtCannang;
        internal System.Windows.Forms.Label label35;
        private UCs.AutoCompleteTextbox_Danhmucchung txtketluan;
        private System.Windows.Forms.Label label46;
        private UCs.AutoCompleteTextbox_Danhmucchung txtChanDoan;
        private System.Windows.Forms.Label lblketluan;
    }
}