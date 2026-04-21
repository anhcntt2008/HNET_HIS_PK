namespace VNS.HIS.VATTU
{
    partial class frm_themmoi_vattu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_themmoi_vattu));
            this.chkThemlientuc = new Janus.Windows.EditControls.UICheckBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.Label3 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.cmdNew = new Janus.Windows.EditControls.UIButton();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.Label1 = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.Label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.cboDrugNature = new System.Windows.Forms.ComboBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.chkHieuLuc = new Janus.Windows.EditControls.UICheckBox();
            this.label28 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblMsg = new System.Windows.Forms.Label();
            this.txtDonvitinh = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txtNuocSX = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txtKieuthuocVT = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.GroupBox1 = new System.Windows.Forms.GroupBox();
            this.txtDongia = new MaskedTextBox.MaskedTextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtGiaDV = new MaskedTextBox.MaskedTextBox();
            this.pnlGia = new System.Windows.Forms.Panel();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtTEN_BHYT = new System.Windows.Forms.TextBox();
            this.txtLoaithuoc = new VNS.HIS.UCs.AutoCompleteTextbox();
            this.txtDesc = new System.Windows.Forms.TextBox();
            this.txtHangSX = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txtName = new VNS.HIS.UCs.AutoCompleteTextbox();
            this.txtcanhbao = new System.Windows.Forms.TextBox();
            this.GroupBox1.SuspendLayout();
            this.pnlGia.SuspendLayout();
            this.SuspendLayout();
            // 
            // chkThemlientuc
            // 
            this.chkThemlientuc.Checked = true;
            this.chkThemlientuc.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkThemlientuc.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkThemlientuc.Location = new System.Drawing.Point(12, 490);
            this.chkThemlientuc.Name = "chkThemlientuc";
            this.chkThemlientuc.Size = new System.Drawing.Size(201, 23);
            this.chkThemlientuc.TabIndex = 27;
            this.chkThemlientuc.TabStop = false;
            this.chkThemlientuc.Text = "Thêm mới liên tục?";
            this.chkThemlientuc.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
            // 
            // toolTip1
            // 
            this.toolTip1.IsBalloon = true;
            this.toolTip1.ToolTipTitle = "Trợ giúp";
            // 
            // Label3
            // 
            this.Label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.Location = new System.Drawing.Point(11, 226);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(96, 23);
            this.Label3.TabIndex = 4;
            this.Label3.Text = "Mô tả thêm";
            this.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip1.SetToolTip(this.Label3, "Với thuốc có tính chất độc hại có thể ghi vào đây dòng cảnh báo khi kê đơn");
            // 
            // label29
            // 
            this.label29.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.ForeColor = System.Drawing.Color.Red;
            this.label29.Location = new System.Drawing.Point(11, 100);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(96, 23);
            this.label29.TabIndex = 50;
            this.label29.Text = "Tên khác";
            this.label29.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip1.SetToolTip(this.label29, "Ctrl+C để copy tên thuốc");
            // 
            // label33
            // 
            this.label33.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.Location = new System.Drawing.Point(11, 343);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(96, 23);
            this.label33.TabIndex = 1751;
            this.label33.Text = "Cảnh báo";
            this.label33.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolTip1.SetToolTip(this.label33, "Với thuốc có tính chất độc hại có thể ghi vào đây dòng cảnh báo khi kê đơn");
            // 
            // cmdNew
            // 
            this.cmdNew.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdNew.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdNew.Location = new System.Drawing.Point(398, 476);
            this.cmdNew.Name = "cmdNew";
            this.cmdNew.Size = new System.Drawing.Size(138, 38);
            this.cmdNew.TabIndex = 31;
            this.cmdNew.Text = "Thêm mới";
            this.cmdNew.ToolTipText = "Nhấn vào đây để thêm mới Bệnh nhân";
            this.cmdNew.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            // 
            // cmdSave
            // 
            this.cmdSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSave.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdSave.Location = new System.Drawing.Point(254, 476);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(138, 38);
            this.cmdSave.TabIndex = 1750;
            this.cmdSave.Text = "Cập nhật";
            this.cmdSave.ToolTipText = "Nhấn vào đây để thêm mới Bệnh nhân";
            this.cmdSave.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // Label1
            // 
            this.Label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.Color.Red;
            this.Label1.Location = new System.Drawing.Point(11, 25);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(96, 23);
            this.Label1.TabIndex = 0;
            this.Label1.Text = "ID";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtID
            // 
            this.txtID.BackColor = System.Drawing.Color.White;
            this.txtID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtID.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.Location = new System.Drawing.Point(113, 26);
            this.txtID.MaxLength = 3;
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(190, 21);
            this.txtID.TabIndex = 0;
            // 
            // Label5
            // 
            this.Label5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.Color.Red;
            this.Label5.Location = new System.Drawing.Point(317, 29);
            this.Label5.Name = "Label5";
            this.Label5.Size = new System.Drawing.Size(76, 15);
            this.Label5.TabIndex = 7;
            this.Label5.Text = "Mã cơ sở";
            this.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(11, 74);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 23);
            this.label6.TabIndex = 10;
            this.label6.Text = "Tên vật tư";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label16
            // 
            this.label16.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(11, 124);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(96, 23);
            this.label16.TabIndex = 22;
            this.label16.Text = "Tính chất";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cboDrugNature
            // 
            this.cboDrugNature.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDrugNature.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDrugNature.FormattingEnabled = true;
            this.cboDrugNature.ItemHeight = 15;
            this.cboDrugNature.Items.AddRange(new object[] {
            "Không độc hại",
            "Độc hại cần cảnh báo"});
            this.cboDrugNature.Location = new System.Drawing.Point(112, 124);
            this.cboDrugNature.Name = "cboDrugNature";
            this.cboDrugNature.Size = new System.Drawing.Size(192, 23);
            this.cboDrugNature.TabIndex = 11;
            // 
            // label18
            // 
            this.label18.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(306, 188);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(90, 23);
            this.label18.TabIndex = 27;
            this.label18.Text = "Hãng sản xuất";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label19
            // 
            this.label19.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(11, 188);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(96, 23);
            this.label19.TabIndex = 30;
            this.label19.Text = "Nước sản xuất";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkHieuLuc
            // 
            this.chkHieuLuc.Checked = true;
            this.chkHieuLuc.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHieuLuc.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHieuLuc.Location = new System.Drawing.Point(113, 432);
            this.chkHieuLuc.Name = "chkHieuLuc";
            this.chkHieuLuc.Size = new System.Drawing.Size(81, 20);
            this.chkHieuLuc.TabIndex = 27;
            this.chkHieuLuc.TabStop = false;
            this.chkHieuLuc.Text = "Hiệu lực?";
            // 
            // label28
            // 
            this.label28.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.ForeColor = System.Drawing.Color.Red;
            this.label28.Location = new System.Drawing.Point(11, 50);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(96, 23);
            this.label28.TabIndex = 48;
            this.label28.Text = "Kiểu VT";
            this.label28.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(300, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 23);
            this.label2.TabIndex = 109;
            this.label2.Text = "Loại VT";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label4.Location = new System.Drawing.Point(304, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 23);
            this.label4.TabIndex = 111;
            this.label4.Text = "Đơn vị  tính";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMsg
            // 
            this.lblMsg.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMsg.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.Location = new System.Drawing.Point(3, 449);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(729, 18);
            this.lblMsg.TabIndex = 112;
            this.lblMsg.Text = "Thông báo";
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDonvitinh
            // 
            this.txtDonvitinh._backcolor = System.Drawing.SystemColors.Control;
            this.txtDonvitinh._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDonvitinh._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtDonvitinh.AddValues = true;
            this.txtDonvitinh.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtDonvitinh.AutoCompleteList")));
            this.txtDonvitinh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDonvitinh.CaseSensitive = false;
            this.txtDonvitinh.CompareNoID = true;
            this.txtDonvitinh.DefaultCode = "-1";
            this.txtDonvitinh.DefaultID = "-1";
            this.txtDonvitinh.Drug_ID = null;
            this.txtDonvitinh.ExtraWidth = 0;
            this.txtDonvitinh.FillValueAfterSelect = false;
            this.txtDonvitinh.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDonvitinh.LOAI_DANHMUC = "DONVITINH";
            this.txtDonvitinh.Location = new System.Drawing.Point(399, 125);
            this.txtDonvitinh.MaxHeight = -1;
            this.txtDonvitinh.MinTypedCharacters = 2;
            this.txtDonvitinh.MyCode = "-1";
            this.txtDonvitinh.MyID = "-1";
            this.txtDonvitinh.Name = "txtDonvitinh";
            this.txtDonvitinh.RaiseEvent = false;
            this.txtDonvitinh.RaiseEventEnter = false;
            this.txtDonvitinh.RaiseEventEnterWhenEmpty = false;
            this.txtDonvitinh.SelectedIndex = -1;
            this.txtDonvitinh.Size = new System.Drawing.Size(127, 21);
            this.txtDonvitinh.splitChar = '@';
            this.txtDonvitinh.splitCharIDAndCode = '#';
            this.txtDonvitinh.TabIndex = 12;
            this.txtDonvitinh.TakeCode = false;
            this.txtDonvitinh.txtMyCode = null;
            this.txtDonvitinh.txtMyCode_Edit = null;
            this.txtDonvitinh.txtMyID = null;
            this.txtDonvitinh.txtMyID_Edit = null;
            this.txtDonvitinh.txtMyName = null;
            this.txtDonvitinh.txtMyName_Edit = null;
            this.txtDonvitinh.txtNext = null;
            // 
            // txtNuocSX
            // 
            this.txtNuocSX._backcolor = System.Drawing.SystemColors.Control;
            this.txtNuocSX._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNuocSX._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNuocSX.AddValues = true;
            this.txtNuocSX.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtNuocSX.AutoCompleteList")));
            this.txtNuocSX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNuocSX.CaseSensitive = false;
            this.txtNuocSX.CompareNoID = true;
            this.txtNuocSX.DefaultCode = "-1";
            this.txtNuocSX.DefaultID = "-1";
            this.txtNuocSX.Drug_ID = null;
            this.txtNuocSX.ExtraWidth = 100;
            this.txtNuocSX.FillValueAfterSelect = false;
            this.txtNuocSX.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNuocSX.LOAI_DANHMUC = "NUOCSX";
            this.txtNuocSX.Location = new System.Drawing.Point(112, 190);
            this.txtNuocSX.MaxHeight = -1;
            this.txtNuocSX.MinTypedCharacters = 2;
            this.txtNuocSX.MyCode = "-1";
            this.txtNuocSX.MyID = "-1";
            this.txtNuocSX.Name = "txtNuocSX";
            this.txtNuocSX.RaiseEvent = false;
            this.txtNuocSX.RaiseEventEnter = false;
            this.txtNuocSX.RaiseEventEnterWhenEmpty = false;
            this.txtNuocSX.SelectedIndex = -1;
            this.txtNuocSX.Size = new System.Drawing.Size(191, 21);
            this.txtNuocSX.splitChar = '@';
            this.txtNuocSX.splitCharIDAndCode = '#';
            this.txtNuocSX.TabIndex = 18;
            this.txtNuocSX.TakeCode = false;
            this.txtNuocSX.txtMyCode = null;
            this.txtNuocSX.txtMyCode_Edit = null;
            this.txtNuocSX.txtMyID = null;
            this.txtNuocSX.txtMyID_Edit = null;
            this.txtNuocSX.txtMyName = null;
            this.txtNuocSX.txtMyName_Edit = null;
            this.txtNuocSX.txtNext = null;
            // 
            // txtKieuthuocVT
            // 
            this.txtKieuthuocVT._backcolor = System.Drawing.SystemColors.Control;
            this.txtKieuthuocVT._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKieuthuocVT._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtKieuthuocVT.AddValues = true;
            this.txtKieuthuocVT.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtKieuthuocVT.AutoCompleteList")));
            this.txtKieuthuocVT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKieuthuocVT.CaseSensitive = false;
            this.txtKieuthuocVT.CompareNoID = true;
            this.txtKieuthuocVT.DefaultCode = "-1";
            this.txtKieuthuocVT.DefaultID = "-1";
            this.txtKieuthuocVT.Drug_ID = null;
            this.txtKieuthuocVT.ExtraWidth = 0;
            this.txtKieuthuocVT.FillValueAfterSelect = false;
            this.txtKieuthuocVT.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKieuthuocVT.LOAI_DANHMUC = "KIEUTHUOCVT";
            this.txtKieuthuocVT.Location = new System.Drawing.Point(113, 51);
            this.txtKieuthuocVT.MaxHeight = -1;
            this.txtKieuthuocVT.MinTypedCharacters = 2;
            this.txtKieuthuocVT.MyCode = "-1";
            this.txtKieuthuocVT.MyID = "-1";
            this.txtKieuthuocVT.Name = "txtKieuthuocVT";
            this.txtKieuthuocVT.RaiseEvent = false;
            this.txtKieuthuocVT.RaiseEventEnter = false;
            this.txtKieuthuocVT.RaiseEventEnterWhenEmpty = false;
            this.txtKieuthuocVT.SelectedIndex = -1;
            this.txtKieuthuocVT.Size = new System.Drawing.Size(190, 21);
            this.txtKieuthuocVT.splitChar = '@';
            this.txtKieuthuocVT.splitCharIDAndCode = '#';
            this.txtKieuthuocVT.TabIndex = 2;
            this.txtKieuthuocVT.TakeCode = false;
            this.txtKieuthuocVT.txtMyCode = null;
            this.txtKieuthuocVT.txtMyCode_Edit = null;
            this.txtKieuthuocVT.txtMyID = null;
            this.txtKieuthuocVT.txtMyID_Edit = null;
            this.txtKieuthuocVT.txtMyName = null;
            this.txtKieuthuocVT.txtMyName_Edit = null;
            this.txtKieuthuocVT.txtNext = null;
            // 
            // GroupBox1
            // 
            this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.GroupBox1.Controls.Add(this.label33);
            this.GroupBox1.Controls.Add(this.txtcanhbao);
            this.GroupBox1.Controls.Add(this.txtKieuthuocVT);
            this.GroupBox1.Controls.Add(this.txtName);
            this.GroupBox1.Controls.Add(this.txtNuocSX);
            this.GroupBox1.Controls.Add(this.txtHangSX);
            this.GroupBox1.Controls.Add(this.txtDonvitinh);
            this.GroupBox1.Controls.Add(this.txtDesc);
            this.GroupBox1.Controls.Add(this.lblMsg);
            this.GroupBox1.Controls.Add(this.label4);
            this.GroupBox1.Controls.Add(this.txtLoaithuoc);
            this.GroupBox1.Controls.Add(this.label2);
            this.GroupBox1.Controls.Add(this.txtTEN_BHYT);
            this.GroupBox1.Controls.Add(this.label29);
            this.GroupBox1.Controls.Add(this.label28);
            this.GroupBox1.Controls.Add(this.chkHieuLuc);
            this.GroupBox1.Controls.Add(this.label19);
            this.GroupBox1.Controls.Add(this.label18);
            this.GroupBox1.Controls.Add(this.cboDrugNature);
            this.GroupBox1.Controls.Add(this.label16);
            this.GroupBox1.Controls.Add(this.label6);
            this.GroupBox1.Controls.Add(this.txtCode);
            this.GroupBox1.Controls.Add(this.Label5);
            this.GroupBox1.Controls.Add(this.Label3);
            this.GroupBox1.Controls.Add(this.txtID);
            this.GroupBox1.Controls.Add(this.Label1);
            this.GroupBox1.Controls.Add(this.pnlGia);
            this.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.GroupBox1.Location = new System.Drawing.Point(0, 0);
            this.GroupBox1.Name = "GroupBox1";
            this.GroupBox1.Size = new System.Drawing.Size(735, 470);
            this.GroupBox1.TabIndex = 0;
            this.GroupBox1.TabStop = false;
            this.GroupBox1.Text = "Thông tin chi tiết vật tư";
            // 
            // txtDongia
            // 
            this.txtDongia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDongia.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDongia.Location = new System.Drawing.Point(100, 4);
            this.txtDongia.Masked = MaskedTextBox.Mask.Decimal;
            this.txtDongia.Name = "txtDongia";
            this.txtDongia.Size = new System.Drawing.Size(191, 21);
            this.txtDongia.TabIndex = 14;
            this.txtDongia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label25
            // 
            this.label25.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label25.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(299, 8);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(86, 15);
            this.label25.TabIndex = 1744;
            this.label25.Text = "Giá xuất";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(10, 7);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 15);
            this.label7.TabIndex = 12;
            this.label7.Text = "Giá nhập:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtGiaDV
            // 
            this.txtGiaDV.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtGiaDV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGiaDV.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGiaDV.Location = new System.Drawing.Point(387, 5);
            this.txtGiaDV.Masked = MaskedTextBox.Mask.Decimal;
            this.txtGiaDV.Name = "txtGiaDV";
            this.txtGiaDV.Size = new System.Drawing.Size(127, 21);
            this.txtGiaDV.TabIndex = 14;
            this.txtGiaDV.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // pnlGia
            // 
            this.pnlGia.Controls.Add(this.txtGiaDV);
            this.pnlGia.Controls.Add(this.label7);
            this.pnlGia.Controls.Add(this.label25);
            this.pnlGia.Controls.Add(this.txtDongia);
            this.pnlGia.Location = new System.Drawing.Point(12, 153);
            this.pnlGia.Name = "pnlGia";
            this.pnlGia.Size = new System.Drawing.Size(695, 30);
            this.pnlGia.TabIndex = 13;
            this.pnlGia.TabStop = true;
            // 
            // txtCode
            // 
            this.txtCode.BackColor = System.Drawing.Color.White;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCode.Enabled = false;
            this.txtCode.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode.Location = new System.Drawing.Point(398, 26);
            this.txtCode.MaxLength = 20;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(309, 21);
            this.txtCode.TabIndex = 1;
            // 
            // txtTEN_BHYT
            // 
            this.txtTEN_BHYT.BackColor = System.Drawing.Color.White;
            this.txtTEN_BHYT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTEN_BHYT.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTEN_BHYT.Location = new System.Drawing.Point(112, 101);
            this.txtTEN_BHYT.MaxLength = 100;
            this.txtTEN_BHYT.Name = "txtTEN_BHYT";
            this.txtTEN_BHYT.Size = new System.Drawing.Size(595, 21);
            this.txtTEN_BHYT.TabIndex = 5;
            // 
            // txtLoaithuoc
            // 
            this.txtLoaithuoc._backcolor = System.Drawing.SystemColors.Control;
            this.txtLoaithuoc._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoaithuoc._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtLoaithuoc.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtLoaithuoc.AutoCompleteList")));
            this.txtLoaithuoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLoaithuoc.CaseSensitive = false;
            this.txtLoaithuoc.CompareNoID = true;
            this.txtLoaithuoc.DefaultCode = "-1";
            this.txtLoaithuoc.DefaultID = "-1";
            this.txtLoaithuoc.Drug_ID = null;
            this.txtLoaithuoc.ExtraWidth = 100;
            this.txtLoaithuoc.FillValueAfterSelect = false;
            this.txtLoaithuoc.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoaithuoc.Location = new System.Drawing.Point(398, 51);
            this.txtLoaithuoc.MaxHeight = 300;
            this.txtLoaithuoc.MinTypedCharacters = 2;
            this.txtLoaithuoc.MyCode = null;
            this.txtLoaithuoc.MyID = null;
            this.txtLoaithuoc.MyText = "";
            this.txtLoaithuoc.Name = "txtLoaithuoc";
            this.txtLoaithuoc.RaiseEvent = false;
            this.txtLoaithuoc.RaiseEventEnter = false;
            this.txtLoaithuoc.RaiseEventEnterWhenEmpty = true;
            this.txtLoaithuoc.SelectedIndex = -1;
            this.txtLoaithuoc.Size = new System.Drawing.Size(309, 21);
            this.txtLoaithuoc.splitChar = '@';
            this.txtLoaithuoc.splitCharIDAndCode = '#';
            this.txtLoaithuoc.TabIndex = 3;
            this.txtLoaithuoc.TakeCode = false;
            this.txtLoaithuoc.txtMyCode = null;
            this.txtLoaithuoc.txtMyCode_Edit = null;
            this.txtLoaithuoc.txtMyID = null;
            this.txtLoaithuoc.txtMyID_Edit = null;
            this.txtLoaithuoc.txtMyName = null;
            this.txtLoaithuoc.txtMyName_Edit = null;
            this.txtLoaithuoc.txtNext = null;
            // 
            // txtDesc
            // 
            this.txtDesc.BackColor = System.Drawing.Color.White;
            this.txtDesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDesc.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDesc.Location = new System.Drawing.Point(111, 226);
            this.txtDesc.MaxLength = 255;
            this.txtDesc.Multiline = true;
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDesc.Size = new System.Drawing.Size(611, 111);
            this.txtDesc.TabIndex = 25;
            // 
            // txtHangSX
            // 
            this.txtHangSX._backcolor = System.Drawing.SystemColors.Control;
            this.txtHangSX._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHangSX._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtHangSX.AddValues = true;
            this.txtHangSX.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtHangSX.AutoCompleteList")));
            this.txtHangSX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHangSX.CaseSensitive = false;
            this.txtHangSX.CompareNoID = true;
            this.txtHangSX.DefaultCode = "-1";
            this.txtHangSX.DefaultID = "-1";
            this.txtHangSX.Drug_ID = null;
            this.txtHangSX.ExtraWidth = 0;
            this.txtHangSX.FillValueAfterSelect = false;
            this.txtHangSX.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHangSX.ForeColor = System.Drawing.Color.Black;
            this.txtHangSX.LOAI_DANHMUC = "HANGSX";
            this.txtHangSX.Location = new System.Drawing.Point(399, 190);
            this.txtHangSX.MaxHeight = -1;
            this.txtHangSX.MinTypedCharacters = 2;
            this.txtHangSX.MyCode = "-1";
            this.txtHangSX.MyID = "-1";
            this.txtHangSX.Name = "txtHangSX";
            this.txtHangSX.RaiseEvent = false;
            this.txtHangSX.RaiseEventEnter = false;
            this.txtHangSX.RaiseEventEnterWhenEmpty = false;
            this.txtHangSX.SelectedIndex = -1;
            this.txtHangSX.Size = new System.Drawing.Size(308, 21);
            this.txtHangSX.splitChar = '@';
            this.txtHangSX.splitCharIDAndCode = '#';
            this.txtHangSX.TabIndex = 19;
            this.txtHangSX.TakeCode = false;
            this.txtHangSX.txtMyCode = null;
            this.txtHangSX.txtMyCode_Edit = null;
            this.txtHangSX.txtMyID = null;
            this.txtHangSX.txtMyID_Edit = null;
            this.txtHangSX.txtMyName = null;
            this.txtHangSX.txtMyName_Edit = null;
            this.txtHangSX.txtNext = null;
            // 
            // txtName
            // 
            this.txtName._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtName._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtName.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtName.AutoCompleteList")));
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.CaseSensitive = false;
            this.txtName.CompareNoID = true;
            this.txtName.DefaultCode = "-1";
            this.txtName.DefaultID = "-1";
            this.txtName.Drug_ID = null;
            this.txtName.ExtraWidth = 0;
            this.txtName.FillValueAfterSelect = false;
            this.txtName.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(112, 75);
            this.txtName.MaxHeight = 289;
            this.txtName.MinTypedCharacters = 2;
            this.txtName.MyCode = "-1";
            this.txtName.MyID = "-1";
            this.txtName.MyText = "";
            this.txtName.Name = "txtName";
            this.txtName.RaiseEvent = true;
            this.txtName.RaiseEventEnter = false;
            this.txtName.RaiseEventEnterWhenEmpty = false;
            this.txtName.SelectedIndex = -1;
            this.txtName.Size = new System.Drawing.Size(594, 21);
            this.txtName.splitChar = '@';
            this.txtName.splitCharIDAndCode = '#';
            this.txtName.TabIndex = 4;
            this.txtName.TakeCode = false;
            this.txtName.txtMyCode = null;
            this.txtName.txtMyCode_Edit = null;
            this.txtName.txtMyID = null;
            this.txtName.txtMyID_Edit = null;
            this.txtName.txtMyName = null;
            this.txtName.txtMyName_Edit = null;
            this.txtName.txtNext = null;
            // 
            // txtcanhbao
            // 
            this.txtcanhbao.BackColor = System.Drawing.Color.White;
            this.txtcanhbao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcanhbao.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcanhbao.Location = new System.Drawing.Point(111, 343);
            this.txtcanhbao.MaxLength = 255;
            this.txtcanhbao.Multiline = true;
            this.txtcanhbao.Name = "txtcanhbao";
            this.txtcanhbao.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtcanhbao.Size = new System.Drawing.Size(611, 83);
            this.txtcanhbao.TabIndex = 1750;
            // 
            // frm_themmoi_vattu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(735, 525);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.cmdNew);
            this.Controls.Add(this.GroupBox1);
            this.Controls.Add(this.chkThemlientuc);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_themmoi_vattu";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cập nhật thông tin vật tư";
            this.Load += new System.EventHandler(this.frmDrug_Load);
            this.GroupBox1.ResumeLayout(false);
            this.GroupBox1.PerformLayout();
            this.pnlGia.ResumeLayout(false);
            this.pnlGia.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.EditControls.UICheckBox chkThemlientuc;
        private System.Windows.Forms.ToolTip toolTip1;
        private Janus.Windows.EditControls.UIButton cmdNew;
        private Janus.Windows.EditControls.UIButton cmdSave;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.TextBox txtID;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox cboDrugNature;
        internal System.Windows.Forms.Label label18;
        internal System.Windows.Forms.Label label19;
        private Janus.Windows.EditControls.UICheckBox chkHieuLuc;
        internal System.Windows.Forms.Label label28;
        internal System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label lblMsg;
        private UCs.AutoCompleteTextbox_Danhmucchung txtDonvitinh;
        private UCs.AutoCompleteTextbox_Danhmucchung txtNuocSX;
        private UCs.AutoCompleteTextbox_Danhmucchung txtKieuthuocVT;
        internal System.Windows.Forms.GroupBox GroupBox1;
        internal System.Windows.Forms.Label label33;
        internal System.Windows.Forms.TextBox txtcanhbao;
        private UCs.AutoCompleteTextbox txtName;
        private UCs.AutoCompleteTextbox_Danhmucchung txtHangSX;
        internal System.Windows.Forms.TextBox txtDesc;
        private UCs.AutoCompleteTextbox txtLoaithuoc;
        internal System.Windows.Forms.TextBox txtTEN_BHYT;
        internal System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Panel pnlGia;
        private MaskedTextBox.MaskedTextBox txtGiaDV;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.Label label25;
        private MaskedTextBox.MaskedTextBox txtDongia;
    }
}