namespace VNS.HIS.UI.Forms.NGOAITRU
{
    partial class frm_KCB_KeDonNgoai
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_KCB_KeDonNgoai));
            Janus.Windows.GridEX.GridEXLayout grdPresDetail_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.StatusBar = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.chkthuoctheodanhmuc = new Janus.Windows.EditControls.UICheckBox();
            this.txtthuoc = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txtloidan = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.cmddonngoaicu = new Janus.Windows.EditControls.UIButton();
            this.txtdonvitinh = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label6 = new System.Windows.Forms.Label();
            this.txthamluong = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txthoatchat = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.cmdLuuchidan = new Janus.Windows.EditControls.UIButton();
            this.cmdAddDetail = new Janus.Windows.EditControls.UIButton();
            this.txtSolan = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtsoluongdung = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtChiDanDungThuoc = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtCachDung = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txtSoLuong = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtid = new Janus.Windows.GridEX.EditControls.EditBox();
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
            this.splitContainer1.Panel1.Controls.Add(this.chkthuoctheodanhmuc);
            this.splitContainer1.Panel1.Controls.Add(this.txtthuoc);
            this.splitContainer1.Panel1.Controls.Add(this.txtloidan);
            this.splitContainer1.Panel1.Controls.Add(this.cmddonngoaicu);
            this.splitContainer1.Panel1.Controls.Add(this.txtdonvitinh);
            this.splitContainer1.Panel1.Controls.Add(this.label6);
            this.splitContainer1.Panel1.Controls.Add(this.txthamluong);
            this.splitContainer1.Panel1.Controls.Add(this.txthoatchat);
            this.splitContainer1.Panel1.Controls.Add(this.label8);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.label5);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.label17);
            this.splitContainer1.Panel1.Controls.Add(this.cmdLuuchidan);
            this.splitContainer1.Panel1.Controls.Add(this.cmdAddDetail);
            this.splitContainer1.Panel1.Controls.Add(this.txtSolan);
            this.splitContainer1.Panel1.Controls.Add(this.txtsoluongdung);
            this.splitContainer1.Panel1.Controls.Add(this.label4);
            this.splitContainer1.Panel1.Controls.Add(this.label12);
            this.splitContainer1.Panel1.Controls.Add(this.label14);
            this.splitContainer1.Panel1.Controls.Add(this.txtChiDanDungThuoc);
            this.splitContainer1.Panel1.Controls.Add(this.txtCachDung);
            this.splitContainer1.Panel1.Controls.Add(this.txtSoLuong);
            this.splitContainer1.Panel1.Controls.Add(this.label7);
            this.splitContainer1.Panel1.Controls.Add(this.txtid);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(947, 625);
            this.splitContainer1.SplitterDistance = 256;
            this.splitContainer1.TabIndex = 0;
            this.splitContainer1.TabStop = false;
            // 
            // chkthuoctheodanhmuc
            // 
            this.chkthuoctheodanhmuc.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.chkthuoctheodanhmuc.Location = new System.Drawing.Point(789, 35);
            this.chkthuoctheodanhmuc.Name = "chkthuoctheodanhmuc";
            this.chkthuoctheodanhmuc.Size = new System.Drawing.Size(155, 23);
            this.chkthuoctheodanhmuc.TabIndex = 621;
            this.chkthuoctheodanhmuc.TabStop = false;
            this.chkthuoctheodanhmuc.Text = "Thuốc theo danh mục";
            this.chkthuoctheodanhmuc.CheckedChanged += new System.EventHandler(this.chkthuoctheodanhmuc_CheckedChanged);
            // 
            // txtthuoc
            // 
            this.txtthuoc._backcolor = System.Drawing.SystemColors.Control;
            this.txtthuoc._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtthuoc._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtthuoc.AddValues = true;
            this.txtthuoc.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtthuoc.AutoCompleteList")));
            this.txtthuoc.CaseSensitive = false;
            this.txtthuoc.CompareNoID = true;
            this.txtthuoc.DefaultCode = "-1";
            this.txtthuoc.DefaultID = "-1";
            this.txtthuoc.Drug_ID = null;
            this.txtthuoc.ExtraWidth = 0;
            this.txtthuoc.FillValueAfterSelect = false;
            this.txtthuoc.Font = new System.Drawing.Font("Arial", 12F);
            this.txtthuoc.LOAI_DANHMUC = "DMUC_THUOC";
            this.txtthuoc.Location = new System.Drawing.Point(115, 34);
            this.txtthuoc.MaxHeight = 250;
            this.txtthuoc.MinTypedCharacters = 2;
            this.txtthuoc.MyCode = "-1";
            this.txtthuoc.MyID = "-1";
            this.txtthuoc.Name = "txtthuoc";
            this.txtthuoc.RaiseEvent = true;
            this.txtthuoc.RaiseEventEnter = true;
            this.txtthuoc.RaiseEventEnterWhenEmpty = false;
            this.txtthuoc.SelectedIndex = -1;
            this.txtthuoc.Size = new System.Drawing.Size(668, 26);
            this.txtthuoc.splitChar = '@';
            this.txtthuoc.splitCharIDAndCode = '#';
            this.txtthuoc.TabIndex = 620;
            this.txtthuoc.TakeCode = false;
            this.txtthuoc.txtMyCode = null;
            this.txtthuoc.txtMyCode_Edit = null;
            this.txtthuoc.txtMyID = null;
            this.txtthuoc.txtMyID_Edit = null;
            this.txtthuoc.txtMyName = null;
            this.txtthuoc.txtMyName_Edit = null;
            this.txtthuoc.txtNext = null;
            this.txtthuoc._OnEnterMe += new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung.OnEnterMe(this.txtthuoc__OnEnterMe);
            // 
            // txtloidan
            // 
            this.txtloidan._backcolor = System.Drawing.SystemColors.Control;
            this.txtloidan._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtloidan._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtloidan.AddValues = true;
            this.txtloidan.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtloidan.AutoCompleteList")));
            this.txtloidan.CaseSensitive = false;
            this.txtloidan.CompareNoID = true;
            this.txtloidan.DefaultCode = "-1";
            this.txtloidan.DefaultID = "-1";
            this.txtloidan.Drug_ID = null;
            this.txtloidan.ExtraWidth = 0;
            this.txtloidan.FillValueAfterSelect = false;
            this.txtloidan.Font = new System.Drawing.Font("Arial", 10F);
            this.txtloidan.LOAI_DANHMUC = "DONTHUOC_LOIDAN";
            this.txtloidan.Location = new System.Drawing.Point(115, 204);
            this.txtloidan.MaxHeight = 250;
            this.txtloidan.MinTypedCharacters = 2;
            this.txtloidan.Multiline = true;
            this.txtloidan.MyCode = "-1";
            this.txtloidan.MyID = "-1";
            this.txtloidan.Name = "txtloidan";
            this.txtloidan.RaiseEvent = false;
            this.txtloidan.RaiseEventEnter = false;
            this.txtloidan.RaiseEventEnterWhenEmpty = false;
            this.txtloidan.SelectedIndex = -1;
            this.txtloidan.Size = new System.Drawing.Size(668, 47);
            this.txtloidan.splitChar = '@';
            this.txtloidan.splitCharIDAndCode = '#';
            this.txtloidan.TabIndex = 619;
            this.txtloidan.TakeCode = false;
            this.txtloidan.txtMyCode = null;
            this.txtloidan.txtMyCode_Edit = null;
            this.txtloidan.txtMyID = null;
            this.txtloidan.txtMyID_Edit = null;
            this.txtloidan.txtMyName = null;
            this.txtloidan.txtMyName_Edit = null;
            this.txtloidan.txtNext = null;
            // 
            // cmddonngoaicu
            // 
            this.cmddonngoaicu.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmddonngoaicu.Image = ((System.Drawing.Image)(resources.GetObject("cmddonngoaicu.Image")));
            this.cmddonngoaicu.ImageSize = new System.Drawing.Size(20, 20);
            this.cmddonngoaicu.Location = new System.Drawing.Point(789, 80);
            this.cmddonngoaicu.Name = "cmddonngoaicu";
            this.cmddonngoaicu.Size = new System.Drawing.Size(132, 57);
            this.cmddonngoaicu.TabIndex = 618;
            this.cmddonngoaicu.Text = "Đơn ngoài cũ";
            this.cmddonngoaicu.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.cmddonngoaicu.Click += new System.EventHandler(this.cmddonngoaicu_Click);
            // 
            // txtdonvitinh
            // 
            this.txtdonvitinh._backcolor = System.Drawing.SystemColors.Control;
            this.txtdonvitinh._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdonvitinh._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtdonvitinh.AddValues = true;
            this.txtdonvitinh.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtdonvitinh.AutoCompleteList")));
            this.txtdonvitinh.CaseSensitive = false;
            this.txtdonvitinh.CompareNoID = true;
            this.txtdonvitinh.DefaultCode = "-1";
            this.txtdonvitinh.DefaultID = "-1";
            this.txtdonvitinh.Drug_ID = null;
            this.txtdonvitinh.ExtraWidth = 0;
            this.txtdonvitinh.FillValueAfterSelect = false;
            this.txtdonvitinh.Font = new System.Drawing.Font("Arial", 12F);
            this.txtdonvitinh.LOAI_DANHMUC = "DONVITINH";
            this.txtdonvitinh.Location = new System.Drawing.Point(270, 98);
            this.txtdonvitinh.MaxHeight = 250;
            this.txtdonvitinh.MinTypedCharacters = 2;
            this.txtdonvitinh.MyCode = "-1";
            this.txtdonvitinh.MyID = "-1";
            this.txtdonvitinh.Name = "txtdonvitinh";
            this.txtdonvitinh.RaiseEvent = false;
            this.txtdonvitinh.RaiseEventEnter = false;
            this.txtdonvitinh.RaiseEventEnterWhenEmpty = false;
            this.txtdonvitinh.SelectedIndex = -1;
            this.txtdonvitinh.Size = new System.Drawing.Size(144, 26);
            this.txtdonvitinh.splitChar = '@';
            this.txtdonvitinh.splitCharIDAndCode = '#';
            this.txtdonvitinh.TabIndex = 4;
            this.txtdonvitinh.TakeCode = false;
            this.txtdonvitinh.txtMyCode = null;
            this.txtdonvitinh.txtMyCode_Edit = null;
            this.txtdonvitinh.txtMyID = null;
            this.txtdonvitinh.txtMyID_Edit = null;
            this.txtdonvitinh.txtMyName = null;
            this.txtdonvitinh.txtMyName_Edit = null;
            this.txtdonvitinh.txtNext = null;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label6.Location = new System.Drawing.Point(490, 67);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 23);
            this.label6.TabIndex = 612;
            this.label6.Text = "Hàm lượng:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txthamluong
            // 
            this.txthamluong._backcolor = System.Drawing.SystemColors.Control;
            this.txthamluong._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txthamluong._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txthamluong.AddValues = true;
            this.txthamluong.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txthamluong.AutoCompleteList")));
            this.txthamluong.CaseSensitive = false;
            this.txthamluong.CompareNoID = true;
            this.txthamluong.DefaultCode = "-1";
            this.txthamluong.DefaultID = "-1";
            this.txthamluong.Drug_ID = null;
            this.txthamluong.ExtraWidth = 0;
            this.txthamluong.FillValueAfterSelect = false;
            this.txthamluong.Font = new System.Drawing.Font("Arial", 12F);
            this.txthamluong.LOAI_DANHMUC = "DONNGOAI_HAMLUONG";
            this.txthamluong.Location = new System.Drawing.Point(580, 65);
            this.txthamluong.MaxHeight = 250;
            this.txthamluong.MinTypedCharacters = 2;
            this.txthamluong.MyCode = "-1";
            this.txthamluong.MyID = "-1";
            this.txthamluong.Name = "txthamluong";
            this.txthamluong.RaiseEvent = false;
            this.txthamluong.RaiseEventEnter = false;
            this.txthamluong.RaiseEventEnterWhenEmpty = false;
            this.txthamluong.SelectedIndex = -1;
            this.txthamluong.Size = new System.Drawing.Size(203, 26);
            this.txthamluong.splitChar = '@';
            this.txthamluong.splitCharIDAndCode = '#';
            this.txthamluong.TabIndex = 2;
            this.txthamluong.TakeCode = true;
            this.txthamluong.txtMyCode = null;
            this.txthamluong.txtMyCode_Edit = null;
            this.txthamluong.txtMyID = null;
            this.txthamluong.txtMyID_Edit = null;
            this.txthamluong.txtMyName = null;
            this.txthamluong.txtMyName_Edit = null;
            this.txthamluong.txtNext = null;
            // 
            // txthoatchat
            // 
            this.txthoatchat._backcolor = System.Drawing.SystemColors.Control;
            this.txthoatchat._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txthoatchat._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txthoatchat.AddValues = true;
            this.txthoatchat.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txthoatchat.AutoCompleteList")));
            this.txthoatchat.CaseSensitive = false;
            this.txthoatchat.CompareNoID = true;
            this.txthoatchat.DefaultCode = "-1";
            this.txthoatchat.DefaultID = "-1";
            this.txthoatchat.Drug_ID = null;
            this.txthoatchat.ExtraWidth = 0;
            this.txthoatchat.FillValueAfterSelect = false;
            this.txthoatchat.Font = new System.Drawing.Font("Arial", 12F);
            this.txthoatchat.LOAI_DANHMUC = "DONNGOAI_HOATCHAT";
            this.txthoatchat.Location = new System.Drawing.Point(115, 65);
            this.txthoatchat.MaxHeight = 250;
            this.txthoatchat.MinTypedCharacters = 2;
            this.txthoatchat.MyCode = "-1";
            this.txthoatchat.MyID = "-1";
            this.txthoatchat.Name = "txthoatchat";
            this.txthoatchat.RaiseEvent = false;
            this.txthoatchat.RaiseEventEnter = false;
            this.txthoatchat.RaiseEventEnterWhenEmpty = false;
            this.txthoatchat.SelectedIndex = -1;
            this.txthoatchat.Size = new System.Drawing.Size(299, 26);
            this.txthoatchat.splitChar = '@';
            this.txthoatchat.splitCharIDAndCode = '#';
            this.txthoatchat.TabIndex = 1;
            this.txthoatchat.TakeCode = true;
            this.txthoatchat.txtMyCode = null;
            this.txthoatchat.txtMyCode_Edit = null;
            this.txthoatchat.txtMyID = null;
            this.txthoatchat.txtMyID_Edit = null;
            this.txthoatchat.txtMyName = null;
            this.txthoatchat.txtMyName_Edit = null;
            this.txthoatchat.txtNext = null;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label8.Location = new System.Drawing.Point(12, 205);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(97, 23);
            this.label8.TabIndex = 609;
            this.label8.Text = "Lời dặn:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label3.Location = new System.Drawing.Point(25, 158);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 23);
            this.label3.TabIndex = 609;
            this.label3.Text = "Chỉ dẫn:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label2.Location = new System.Drawing.Point(25, 131);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 23);
            this.label2.TabIndex = 609;
            this.label2.Text = "Cách dùng:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label5.Location = new System.Drawing.Point(25, 67);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 23);
            this.label5.TabIndex = 609;
            this.label5.Text = "Hoạt chất:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label1.Location = new System.Drawing.Point(25, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 23);
            this.label1.TabIndex = 609;
            this.label1.Text = "Số lượng:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label17
            // 
            this.label17.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label17.Location = new System.Drawing.Point(25, 34);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(84, 23);
            this.label17.TabIndex = 609;
            this.label17.Text = "Chọn thuốc:";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmdLuuchidan
            // 
            this.cmdLuuchidan.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdLuuchidan.Image = ((System.Drawing.Image)(resources.GetObject("cmdLuuchidan.Image")));
            this.cmdLuuchidan.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdLuuchidan.Location = new System.Drawing.Point(971, 79);
            this.cmdLuuchidan.Name = "cmdLuuchidan";
            this.cmdLuuchidan.Size = new System.Drawing.Size(31, 28);
            this.cmdLuuchidan.TabIndex = 608;
            this.cmdLuuchidan.TabStop = false;
            this.cmdLuuchidan.Text = "&Lưu sổ tay đơn thuốc";
            this.cmdLuuchidan.UseWaitCursor = true;
            this.cmdLuuchidan.Visible = false;
            this.cmdLuuchidan.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            // 
            // cmdAddDetail
            // 
            this.cmdAddDetail.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddDetail.Image = ((System.Drawing.Image)(resources.GetObject("cmdAddDetail.Image")));
            this.cmdAddDetail.ImageSize = new System.Drawing.Size(20, 20);
            this.cmdAddDetail.Location = new System.Drawing.Point(789, 142);
            this.cmdAddDetail.Name = "cmdAddDetail";
            this.cmdAddDetail.Size = new System.Drawing.Size(132, 57);
            this.cmdAddDetail.TabIndex = 8;
            this.cmdAddDetail.Text = "Chấp nhận";
            this.cmdAddDetail.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.cmdAddDetail.Click += new System.EventHandler(this.cmdAddDetail_Click);
            // 
            // txtSolan
            // 
            this.txtSolan.Font = new System.Drawing.Font("Arial", 10F);
            this.txtSolan.Location = new System.Drawing.Point(699, 102);
            this.txtSolan.Name = "txtSolan";
            this.txtSolan.Size = new System.Drawing.Size(84, 23);
            this.txtSolan.TabIndex = 6;
            this.txtSolan.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtSolan.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txtsoluongdung
            // 
            this.txtsoluongdung.Font = new System.Drawing.Font("Arial", 10F);
            this.txtsoluongdung.Location = new System.Drawing.Point(493, 100);
            this.txtsoluongdung.Name = "txtsoluongdung";
            this.txtsoluongdung.Size = new System.Drawing.Size(87, 23);
            this.txtsoluongdung.TabIndex = 5;
            this.txtsoluongdung.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtsoluongdung.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(789, 151);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 19);
            this.label4.TabIndex = 599;
            this.label4.Text = "(lần)";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(635, 104);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(62, 19);
            this.label12.TabIndex = 599;
            this.label12.Text = "Chia làm:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(423, 100);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(68, 23);
            this.label14.TabIndex = 598;
            this.label14.Text = "Mỗi ngày:";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtChiDanDungThuoc
            // 
            this.txtChiDanDungThuoc.Font = new System.Drawing.Font("Arial", 10F);
            this.txtChiDanDungThuoc.Location = new System.Drawing.Point(115, 158);
            this.txtChiDanDungThuoc.Multiline = true;
            this.txtChiDanDungThuoc.Name = "txtChiDanDungThuoc";
            this.txtChiDanDungThuoc.Size = new System.Drawing.Size(668, 42);
            this.txtChiDanDungThuoc.TabIndex = 595;
            this.txtChiDanDungThuoc.TabStop = false;
            this.txtChiDanDungThuoc.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near;
            this.txtChiDanDungThuoc.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txtCachDung
            // 
            this.txtCachDung._backcolor = System.Drawing.SystemColors.Control;
            this.txtCachDung._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCachDung._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtCachDung.AddValues = true;
            this.txtCachDung.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtCachDung.AutoCompleteList")));
            this.txtCachDung.CaseSensitive = false;
            this.txtCachDung.CompareNoID = true;
            this.txtCachDung.DefaultCode = "-1";
            this.txtCachDung.DefaultID = "-1";
            this.txtCachDung.Drug_ID = null;
            this.txtCachDung.ExtraWidth = 0;
            this.txtCachDung.FillValueAfterSelect = false;
            this.txtCachDung.Font = new System.Drawing.Font("Arial", 10F);
            this.txtCachDung.LOAI_DANHMUC = "CDDT";
            this.txtCachDung.Location = new System.Drawing.Point(115, 131);
            this.txtCachDung.MaxHeight = 250;
            this.txtCachDung.MinTypedCharacters = 2;
            this.txtCachDung.MyCode = "-1";
            this.txtCachDung.MyID = "-1";
            this.txtCachDung.Name = "txtCachDung";
            this.txtCachDung.RaiseEvent = false;
            this.txtCachDung.RaiseEventEnter = false;
            this.txtCachDung.RaiseEventEnterWhenEmpty = false;
            this.txtCachDung.SelectedIndex = -1;
            this.txtCachDung.Size = new System.Drawing.Size(668, 23);
            this.txtCachDung.splitChar = '@';
            this.txtCachDung.splitCharIDAndCode = '#';
            this.txtCachDung.TabIndex = 7;
            this.txtCachDung.TakeCode = false;
            this.txtCachDung.txtMyCode = null;
            this.txtCachDung.txtMyCode_Edit = null;
            this.txtCachDung.txtMyID = null;
            this.txtCachDung.txtMyID_Edit = null;
            this.txtCachDung.txtMyName = null;
            this.txtCachDung.txtMyName_Edit = null;
            this.txtCachDung.txtNext = null;
            this.txtCachDung._OnSelectionChanged += new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung.OnSelectionChanged(this.txtCachDung__OnSelectionChanged);
            this.txtCachDung.TextChanged += new System.EventHandler(this.txtCachDung_TextChanged);
            // 
            // txtSoLuong
            // 
            this.txtSoLuong.Font = new System.Drawing.Font("Arial", 12F);
            this.txtSoLuong.Location = new System.Drawing.Point(115, 98);
            this.txtSoLuong.Name = "txtSoLuong";
            this.txtSoLuong.Size = new System.Drawing.Size(87, 26);
            this.txtSoLuong.TabIndex = 3;
            this.txtSoLuong.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtSoLuong.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label7.Location = new System.Drawing.Point(185, 100);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(84, 23);
            this.label7.TabIndex = 615;
            this.label7.Text = "Đơn vị:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtid
            // 
            this.txtid.Font = new System.Drawing.Font("Arial", 10F);
            this.txtid.Location = new System.Drawing.Point(826, 176);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(84, 23);
            this.txtid.TabIndex = 613;
            this.txtid.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtid.Visible = false;
            this.txtid.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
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
            this.splitContainer2.Size = new System.Drawing.Size(947, 365);
            this.splitContainer2.SplitterDistance = 309;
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
            this.grdPresDetail.Size = new System.Drawing.Size(947, 309);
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
            this.cmdDelete.Location = new System.Drawing.Point(379, 4);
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
            this.cmdPrintPres.Location = new System.Drawing.Point(270, 4);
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
            this.cmdSavePres.Location = new System.Drawing.Point(488, 4);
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
            this.cmdExit.Location = new System.Drawing.Point(596, 4);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(104, 40);
            this.cmdExit.TabIndex = 2;
            this.cmdExit.Text = "Thoát";
            this.cmdExit.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // frm_KCB_KeDonNgoai
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(947, 648);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.StatusBar);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "frm_KCB_KeDonNgoai";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kê đơn ngoài";
            this.Load += new System.EventHandler(this.frm_KCB_KeDonNgoai_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_KCB_KeDonNgoai_KeyDown);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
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
        private Janus.Windows.GridEX.EditControls.EditBox txtSoLuong;
        private UCs.AutoCompleteTextbox_Danhmucchung txtCachDung;
        private Janus.Windows.GridEX.EditControls.EditBox txtChiDanDungThuoc;
        private Janus.Windows.GridEX.EditControls.EditBox txtSolan;
        private Janus.Windows.GridEX.EditControls.EditBox txtsoluongdung;
        internal System.Windows.Forms.Label label12;
        internal System.Windows.Forms.Label label14;
        private Janus.Windows.EditControls.UIButton cmdLuuchidan;
        private Janus.Windows.EditControls.UIButton cmdAddDetail;
        private System.Windows.Forms.SplitContainer splitContainer2;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.Label label17;
        private Janus.Windows.EditControls.UIButton cmdDelete;
        internal Janus.Windows.EditControls.UIButton cmdPrintPres;
        internal Janus.Windows.EditControls.UIButton cmdSavePres;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private UCs.AutoCompleteTextbox_Danhmucchung txthoatchat;
        private UCs.AutoCompleteTextbox_Danhmucchung txthamluong;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.Label label6;
        private UCs.AutoCompleteTextbox_Danhmucchung txtdonvitinh;
        internal System.Windows.Forms.Label label7;
        public Janus.Windows.GridEX.EditControls.EditBox txtid;
        private Janus.Windows.EditControls.UIButton cmddonngoaicu;
        private UCs.AutoCompleteTextbox_Danhmucchung txtloidan;
        internal System.Windows.Forms.Label label8;
        private UCs.AutoCompleteTextbox_Danhmucchung txtthuoc;
        private Janus.Windows.EditControls.UICheckBox chkthuoctheodanhmuc;
    }
}