namespace VNS.HIS.UI.THUOC
{
    partial class frm_themmoi_PhieuDuTru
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
            Janus.Windows.GridEX.GridEXLayout grdListChiTiet_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_themmoi_PhieuDuTru));
            this.grdListChiTiet = new Janus.Windows.GridEX.GridEX();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuHuy = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuHuyAll = new System.Windows.Forms.ToolStripMenuItem();
            this.chkUpdate = new Janus.Windows.EditControls.UICheckBox();
            this.uiGroupBox2 = new Janus.Windows.EditControls.UIGroupBox();
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.txtKhonhap = new VNS.HIS.UCs.AutoCompleteTextbox();
            this.txtNhanvien = new VNS.HIS.UCs.AutoCompleteTextbox_Nhanvien();
            this.dtNgayNhap = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.label6 = new System.Windows.Forms.Label();
            this.txtIDPhieuNhapKho = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMaPhieu = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtNhacungcap = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.chkHienthithuoccoDutru = new Janus.Windows.EditControls.UICheckBox();
            this.txtSoluongdutru = new MaskedTextBox.MaskedTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtthuoc = new VNS.HIS.UCs.AutoCompleteTextbox_Thuoc();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.cmdHuydutru_all = new Janus.Windows.EditControls.UIButton();
            this.cmdPrint = new Janus.Windows.EditControls.UIButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.grdListChiTiet)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).BeginInit();
            this.uiGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grdListChiTiet
            // 
            this.grdListChiTiet.AlternatingColors = true;
            this.grdListChiTiet.ContextMenuStrip = this.contextMenuStrip1;
            grdListChiTiet_DesignTimeLayout.LayoutString = resources.GetString("grdListChiTiet_DesignTimeLayout.LayoutString");
            this.grdListChiTiet.DesignTimeLayout = grdListChiTiet_DesignTimeLayout;
            this.grdListChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdListChiTiet.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
            this.grdListChiTiet.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdListChiTiet.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdListChiTiet.FilterRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grdListChiTiet.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdListChiTiet.Font = new System.Drawing.Font("Arial", 9F);
            this.grdListChiTiet.GroupByBoxVisible = false;
            this.grdListChiTiet.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdListChiTiet.Location = new System.Drawing.Point(3, 17);
            this.grdListChiTiet.Name = "grdListChiTiet";
            this.grdListChiTiet.RecordNavigator = true;
            this.grdListChiTiet.RowHeaderContent = Janus.Windows.GridEX.RowHeaderContent.RowIndex;
            this.grdListChiTiet.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdListChiTiet.RowWithErrorsFormatStyle.ForeColor = System.Drawing.SystemColors.Control;
            this.grdListChiTiet.Size = new System.Drawing.Size(987, 350);
            this.grdListChiTiet.TabIndex = 4;
            this.grdListChiTiet.TabStop = false;
            this.grdListChiTiet.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            this.grdListChiTiet.CellUpdated += new Janus.Windows.GridEX.ColumnActionEventHandler(this.grdListChiTiet_CellUpdated);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHuy,
            this.toolStripMenuItem1,
            this.mnuHuyAll});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(325, 54);
            // 
            // mnuHuy
            // 
            this.mnuHuy.Name = "mnuHuy";
            this.mnuHuy.Size = new System.Drawing.Size(324, 22);
            this.mnuHuy.Text = "Hủy dự trù thuốc đang chọn";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(321, 6);
            // 
            // mnuHuyAll
            // 
            this.mnuHuyAll.Name = "mnuHuyAll";
            this.mnuHuyAll.Size = new System.Drawing.Size(324, 22);
            this.mnuHuyAll.Text = "Hủy dự trù toàn bộ thuốc trong kho đang chọn";
            // 
            // chkUpdate
            // 
            this.chkUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkUpdate.Checked = true;
            this.chkUpdate.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUpdate.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUpdate.Location = new System.Drawing.Point(3, 498);
            this.chkUpdate.Name = "chkUpdate";
            this.chkUpdate.Size = new System.Drawing.Size(353, 23);
            this.chkUpdate.TabIndex = 9;
            this.chkUpdate.Text = "Cập nhật ngay sau khi thay đổi trên lưới?";
            this.chkUpdate.Visible = false;
            // 
            // uiGroupBox2
            // 
            this.uiGroupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uiGroupBox2.Controls.Add(this.grdListChiTiet);
            this.uiGroupBox2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiGroupBox2.Location = new System.Drawing.Point(3, 109);
            this.uiGroupBox2.Name = "uiGroupBox2";
            this.uiGroupBox2.Size = new System.Drawing.Size(993, 370);
            this.uiGroupBox2.TabIndex = 465;
            this.uiGroupBox2.Text = "Danh sách thuốc";
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.txtKhonhap);
            this.uiGroupBox1.Controls.Add(this.txtNhanvien);
            this.uiGroupBox1.Controls.Add(this.dtNgayNhap);
            this.uiGroupBox1.Controls.Add(this.label6);
            this.uiGroupBox1.Controls.Add(this.txtIDPhieuNhapKho);
            this.uiGroupBox1.Controls.Add(this.label4);
            this.uiGroupBox1.Controls.Add(this.txtMaPhieu);
            this.uiGroupBox1.Controls.Add(this.txtNhacungcap);
            this.uiGroupBox1.Controls.Add(this.label7);
            this.uiGroupBox1.Controls.Add(this.label5);
            this.uiGroupBox1.Controls.Add(this.chkHienthithuoccoDutru);
            this.uiGroupBox1.Controls.Add(this.txtSoluongdutru);
            this.uiGroupBox1.Controls.Add(this.label3);
            this.uiGroupBox1.Controls.Add(this.txtthuoc);
            this.uiGroupBox1.Controls.Add(this.label2);
            this.uiGroupBox1.Controls.Add(this.label1);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiGroupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiGroupBox1.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Size = new System.Drawing.Size(1008, 142);
            this.uiGroupBox1.TabIndex = 464;
            this.uiGroupBox1.Text = "Chọn kho thuốc";
            // 
            // txtKhonhap
            // 
            this.txtKhonhap._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtKhonhap._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKhonhap._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtKhonhap.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtKhonhap.AutoCompleteList")));
            this.txtKhonhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKhonhap.CaseSensitive = false;
            this.txtKhonhap.CompareNoID = true;
            this.txtKhonhap.DefaultCode = "-1";
            this.txtKhonhap.DefaultID = "-1";
            this.txtKhonhap.Drug_ID = null;
            this.txtKhonhap.ExtraWidth = 0;
            this.txtKhonhap.FillValueAfterSelect = false;
            this.txtKhonhap.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKhonhap.Location = new System.Drawing.Point(127, 22);
            this.txtKhonhap.MaxHeight = 289;
            this.txtKhonhap.MinTypedCharacters = 2;
            this.txtKhonhap.MyCode = "-1";
            this.txtKhonhap.MyID = "-1";
            this.txtKhonhap.MyText = "";
            this.txtKhonhap.Name = "txtKhonhap";
            this.txtKhonhap.RaiseEvent = true;
            this.txtKhonhap.RaiseEventEnter = true;
            this.txtKhonhap.RaiseEventEnterWhenEmpty = true;
            this.txtKhonhap.SelectedIndex = -1;
            this.txtKhonhap.Size = new System.Drawing.Size(419, 21);
            this.txtKhonhap.splitChar = '@';
            this.txtKhonhap.splitCharIDAndCode = '#';
            this.txtKhonhap.TabIndex = 58;
            this.txtKhonhap.TakeCode = false;
            this.txtKhonhap.txtMyCode = null;
            this.txtKhonhap.txtMyCode_Edit = null;
            this.txtKhonhap.txtMyID = null;
            this.txtKhonhap.txtMyID_Edit = null;
            this.txtKhonhap.txtMyName = null;
            this.txtKhonhap.txtMyName_Edit = null;
            this.txtKhonhap.txtNext = null;
            // 
            // txtNhanvien
            // 
            this.txtNhanvien._backcolor = System.Drawing.SystemColors.Control;
            this.txtNhanvien._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNhanvien.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtNhanvien.AutoCompleteList")));
            this.txtNhanvien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNhanvien.CaseSensitive = false;
            this.txtNhanvien.CompareNoID = true;
            this.txtNhanvien.DefaultCode = "-1";
            this.txtNhanvien.DefaultID = "-1";
            this.txtNhanvien.Drug_ID = null;
            this.txtNhanvien.ExtraWidth = 0;
            this.txtNhanvien.FillValueAfterSelect = false;
            this.txtNhanvien.LOAI_NHANVIEN = null;
            this.txtNhanvien.Location = new System.Drawing.Point(679, 20);
            this.txtNhanvien.MaxHeight = 200;
            this.txtNhanvien.MinTypedCharacters = 2;
            this.txtNhanvien.MyCode = "-1";
            this.txtNhanvien.MyID = "-1";
            this.txtNhanvien.Name = "txtNhanvien";
            this.txtNhanvien.RaiseEvent = false;
            this.txtNhanvien.RaiseEventEnter = false;
            this.txtNhanvien.RaiseEventEnterWhenEmpty = false;
            this.txtNhanvien.SelectedIndex = -1;
            this.txtNhanvien.Size = new System.Drawing.Size(313, 23);
            this.txtNhanvien.splitChar = '@';
            this.txtNhanvien.splitCharIDAndCode = '#';
            this.txtNhanvien.TabIndex = 57;
            this.txtNhanvien.TakeCode = false;
            this.txtNhanvien.txtMyCode = null;
            this.txtNhanvien.txtMyCode_Edit = null;
            this.txtNhanvien.txtMyID = null;
            this.txtNhanvien.txtMyID_Edit = null;
            this.txtNhanvien.txtMyName = null;
            this.txtNhanvien.txtMyName_Edit = null;
            this.txtNhanvien.txtNext = null;
            // 
            // dtNgayNhap
            // 
            // 
            // 
            // 
            this.dtNgayNhap.DropDownCalendar.Name = "";
            this.dtNgayNhap.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            this.dtNgayNhap.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtNgayNhap.Location = new System.Drawing.Point(440, 78);
            this.dtNgayNhap.Name = "dtNgayNhap";
            this.dtNgayNhap.ShowUpDown = true;
            this.dtNgayNhap.Size = new System.Drawing.Size(106, 21);
            this.dtNgayNhap.TabIndex = 55;
            this.dtNgayNhap.Value = new System.DateTime(2014, 9, 12, 0, 0, 0, 0);
            this.dtNgayNhap.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Arial", 9F);
            this.label6.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label6.Location = new System.Drawing.Point(302, 79);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(135, 20);
            this.label6.TabIndex = 56;
            this.label6.Text = "Ngày dự trù:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtIDPhieuNhapKho
            // 
            this.txtIDPhieuNhapKho.BackColor = System.Drawing.SystemColors.Control;
            this.txtIDPhieuNhapKho.Enabled = false;
            this.txtIDPhieuNhapKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIDPhieuNhapKho.Location = new System.Drawing.Point(681, 77);
            this.txtIDPhieuNhapKho.Name = "txtIDPhieuNhapKho";
            this.txtIDPhieuNhapKho.Size = new System.Drawing.Size(134, 23);
            this.txtIDPhieuNhapKho.TabIndex = 52;
            this.txtIDPhieuNhapKho.TabStop = false;
            this.txtIDPhieuNhapKho.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial", 9F);
            this.label4.Location = new System.Drawing.Point(578, 79);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 20);
            this.label4.TabIndex = 54;
            this.label4.Text = "Mã phiếu:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtMaPhieu
            // 
            this.txtMaPhieu.Enabled = false;
            this.txtMaPhieu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaPhieu.Location = new System.Drawing.Point(821, 77);
            this.txtMaPhieu.Name = "txtMaPhieu";
            this.txtMaPhieu.Size = new System.Drawing.Size(171, 23);
            this.txtMaPhieu.TabIndex = 53;
            this.txtMaPhieu.TabStop = false;
            this.txtMaPhieu.Text = "Tự sinh.....";
            this.txtMaPhieu.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txtNhacungcap
            // 
            this.txtNhacungcap._backcolor = System.Drawing.SystemColors.Control;
            this.txtNhacungcap._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNhacungcap._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNhacungcap.AddValues = true;
            this.txtNhacungcap.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtNhacungcap.AutoCompleteList")));
            this.txtNhacungcap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNhacungcap.CaseSensitive = false;
            this.txtNhacungcap.CompareNoID = true;
            this.txtNhacungcap.DefaultCode = "-1";
            this.txtNhacungcap.DefaultID = "-1";
            this.txtNhacungcap.Drug_ID = null;
            this.txtNhacungcap.ExtraWidth = 0;
            this.txtNhacungcap.FillValueAfterSelect = false;
            this.txtNhacungcap.LOAI_DANHMUC = "NHACUNGCAP";
            this.txtNhacungcap.Location = new System.Drawing.Point(679, 48);
            this.txtNhacungcap.MaxHeight = 300;
            this.txtNhacungcap.MinTypedCharacters = 2;
            this.txtNhacungcap.MyCode = "-1";
            this.txtNhacungcap.MyID = "-1";
            this.txtNhacungcap.Name = "txtNhacungcap";
            this.txtNhacungcap.RaiseEvent = false;
            this.txtNhacungcap.RaiseEventEnter = false;
            this.txtNhacungcap.RaiseEventEnterWhenEmpty = false;
            this.txtNhacungcap.SelectedIndex = -1;
            this.txtNhacungcap.Size = new System.Drawing.Size(313, 23);
            this.txtNhacungcap.splitChar = '@';
            this.txtNhacungcap.splitCharIDAndCode = '#';
            this.txtNhacungcap.TabIndex = 50;
            this.txtNhacungcap.TakeCode = false;
            this.txtNhacungcap.txtMyCode = null;
            this.txtNhacungcap.txtMyCode_Edit = null;
            this.txtNhacungcap.txtMyID = null;
            this.txtNhacungcap.txtMyID_Edit = null;
            this.txtNhacungcap.txtMyName = null;
            this.txtNhacungcap.txtMyName_Edit = null;
            this.txtNhacungcap.txtNext = null;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Arial", 9F);
            this.label7.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label7.Location = new System.Drawing.Point(576, 48);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 20);
            this.label7.TabIndex = 51;
            this.label7.Text = "Nhà cung cấp:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(583, 21);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 20);
            this.label5.TabIndex = 21;
            this.label5.Text = "Người dự trù:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkHienthithuoccoDutru
            // 
            this.chkHienthithuoccoDutru.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkHienthithuoccoDutru.Checked = true;
            this.chkHienthithuoccoDutru.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHienthithuoccoDutru.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHienthithuoccoDutru.Location = new System.Drawing.Point(127, 109);
            this.chkHienthithuoccoDutru.Name = "chkHienthithuoccoDutru";
            this.chkHienthithuoccoDutru.Size = new System.Drawing.Size(257, 23);
            this.chkHienthithuoccoDutru.TabIndex = 3;
            this.chkHienthithuoccoDutru.TabStop = false;
            this.chkHienthithuoccoDutru.Text = "Hiển thị các thuốc có dự trù lên trên cùng?";
            // 
            // txtSoluongdutru
            // 
            this.txtSoluongdutru.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoluongdutru.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoluongdutru.Location = new System.Drawing.Point(127, 79);
            this.txtSoluongdutru.Masked = MaskedTextBox.Mask.Digit;
            this.txtSoluongdutru.Name = "txtSoluongdutru";
            this.txtSoluongdutru.Size = new System.Drawing.Size(118, 21);
            this.txtSoluongdutru.TabIndex = 2;
            this.txtSoluongdutru.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Số lượng dự trù:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtthuoc
            // 
            this.txtthuoc._backcolor = System.Drawing.SystemColors.Control;
            this.txtthuoc._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtthuoc.AllowedSelectPrice = false;
            this.txtthuoc.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtthuoc.AutoCompleteList")));
            this.txtthuoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtthuoc.CaseSensitive = false;
            this.txtthuoc.CompareNoID = true;
            this.txtthuoc.DefaultCode = "-1";
            this.txtthuoc.DefaultID = "-1";
            this.txtthuoc.Drug_ID = null;
            this.txtthuoc.ExtraWidth = 0;
            this.txtthuoc.ExtraWidth_Pre = 0;
            this.txtthuoc.FillValueAfterSelect = true;
            this.txtthuoc.Font = new System.Drawing.Font("Arial", 9F);
            this.txtthuoc.GridView = false;
            this.txtthuoc.Location = new System.Drawing.Point(127, 50);
            this.txtthuoc.MaxHeight = 300;
            this.txtthuoc.MinTypedCharacters = 2;
            this.txtthuoc.MyCode = "-1";
            this.txtthuoc.MyID = "-1";
            this.txtthuoc.MyText = "";
            this.txtthuoc.Name = "txtthuoc";
            this.txtthuoc.RaiseEvent = true;
            this.txtthuoc.RaiseEventEnter = true;
            this.txtthuoc.RaiseEventEnterWhenEmpty = true;
            this.txtthuoc.SelectedIndex = -1;
            this.txtthuoc.Size = new System.Drawing.Size(419, 21);
            this.txtthuoc.splitChar = '@';
            this.txtthuoc.splitCharIDAndCode = '#';
            this.txtthuoc.TabIndex = 1;
            this.txtthuoc.TakeCode = false;
            this.txtthuoc.txtMyCode = null;
            this.txtthuoc.txtMyCode_Edit = null;
            this.txtthuoc.txtMyID = null;
            this.txtthuoc.txtMyID_Edit = null;
            this.txtthuoc.txtMyName = null;
            this.txtthuoc.txtMyName_Edit = null;
            this.txtthuoc.txtNext = null;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(31, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Thuốc dự trù:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Chọn kho dự trù:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmdSave
            // 
            this.cmdSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSave.Image = ((System.Drawing.Image)(resources.GetObject("cmdSave.Image")));
            this.cmdSave.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdSave.Location = new System.Drawing.Point(580, 491);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(133, 31);
            this.cmdSave.TabIndex = 6;
            this.cmdSave.Text = "Lưu thông tin ";
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdExit.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExit.Image = ((System.Drawing.Image)(resources.GetObject("cmdExit.Image")));
            this.cmdExit.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdExit.Location = new System.Drawing.Point(858, 490);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(135, 31);
            this.cmdExit.TabIndex = 8;
            this.cmdExit.Text = "Thoát Form";
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cmdHuydutru_all
            // 
            this.cmdHuydutru_all.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdHuydutru_all.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdHuydutru_all.Image = ((System.Drawing.Image)(resources.GetObject("cmdHuydutru_all.Image")));
            this.cmdHuydutru_all.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdHuydutru_all.Location = new System.Drawing.Point(425, 491);
            this.cmdHuydutru_all.Name = "cmdHuydutru_all";
            this.cmdHuydutru_all.Size = new System.Drawing.Size(149, 31);
            this.cmdHuydutru_all.TabIndex = 5;
            this.cmdHuydutru_all.TabStop = false;
            this.cmdHuydutru_all.Text = "Xóa dự trù";
            this.toolTip1.SetToolTip(this.cmdHuydutru_all, "Hủy dự trù cho các thuốc đánh dấu chọn trên lưới");
            this.cmdHuydutru_all.Visible = false;
            this.cmdHuydutru_all.Click += new System.EventHandler(this.cmdHuydutru_all_Click);
            // 
            // cmdPrint
            // 
            this.cmdPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdPrint.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPrint.Image = ((System.Drawing.Image)(resources.GetObject("cmdPrint.Image")));
            this.cmdPrint.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdPrint.Location = new System.Drawing.Point(719, 490);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(133, 31);
            this.cmdPrint.TabIndex = 7;
            this.cmdPrint.Text = "In dự trù";
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // toolTip1
            // 
            this.toolTip1.IsBalloon = true;
            this.toolTip1.ToolTipTitle = "Trợ giúp";
            // 
            // frm_themmoi_PhieuDuTru
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1008, 530);
            this.Controls.Add(this.cmdPrint);
            this.Controls.Add(this.chkUpdate);
            this.Controls.Add(this.cmdHuydutru_all);
            this.Controls.Add(this.uiGroupBox2);
            this.Controls.Add(this.uiGroupBox1);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdSave);
            this.KeyPreview = true;
            this.Name = "frm_themmoi_PhieuDuTru";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý lập dự trù nhà cung cấp";
            this.Load += new System.EventHandler(this.frm_themmoi_PhieuDuTru_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdListChiTiet)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).EndInit();
            this.uiGroupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.EditControls.UICheckBox chkUpdate;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox2;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private UCs.AutoCompleteTextbox_Thuoc txtthuoc;
        private MaskedTextBox.MaskedTextBox txtSoluongdutru;
        private Janus.Windows.EditControls.UIButton cmdHuydutru_all;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuHuy;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem mnuHuyAll;
        private Janus.Windows.EditControls.UIButton cmdPrint;
        private Janus.Windows.EditControls.UICheckBox chkHienthithuoccoDutru;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label label5;
        private UCs.AutoCompleteTextbox_Danhmucchung txtNhacungcap;
        private System.Windows.Forms.Label label7;
        internal Janus.Windows.GridEX.EditControls.EditBox txtIDPhieuNhapKho;
        private System.Windows.Forms.Label label4;
        private Janus.Windows.GridEX.EditControls.EditBox txtMaPhieu;
        private Janus.Windows.CalendarCombo.CalendarCombo dtNgayNhap;
        private System.Windows.Forms.Label label6;
        private UCs.AutoCompleteTextbox_Nhanvien txtNhanvien;
        private UCs.AutoCompleteTextbox txtKhonhap;
        private Janus.Windows.GridEX.GridEX grdListChiTiet;
    }
}