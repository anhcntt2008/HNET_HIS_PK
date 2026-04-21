using VNS.HIS.UCs;

namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
    partial class ucKSKLaiXe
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucKSKLaiXe));
            this.grpChucNang = new Janus.Windows.EditControls.UIGroupBox();
            this.cmdPrint = new Janus.Windows.EditControls.UIButton();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.cmdHuy = new Janus.Windows.EditControls.UIButton();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.grpKSKLaiXe = new System.Windows.Forms.GroupBox();
            this.lblsokham = new System.Windows.Forms.Label();
            this.txtlydo = new AutoCompleteTextbox_Danhmucchung();
            this.chkKhamLai = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.dtpngaykham = new System.Windows.Forms.DateTimePicker();
            this.txtpatient_code = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtpatient_id = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txttinhtrangbenh = new System.Windows.Forms.TextBox();
            this.txtid_ksk = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtreg_id = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtexam_id = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dtpngaykhamlai = new System.Windows.Forms.DateTimePicker();
            this.txtid_bacsi_ketluan = new AutoCompleteTextbox();
            this.label37 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtketluan = new AutoCompleteTextbox_Danhmucchung();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpngayketluan = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.txthangbanglai = new AutoCompleteTextbox_Danhmucchung();
            this.cbomatuy = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbodvinongdocon = new System.Windows.Forms.ComboBox();
            this.label33 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtnongdocon = new System.Windows.Forms.NumericUpDown();
            this.txtsokham = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label36 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grpChucNang)).BeginInit();
            this.grpChucNang.SuspendLayout();
            this.grpKSKLaiXe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtnongdocon)).BeginInit();
            this.SuspendLayout();
            // 
            // grpChucNang
            // 
            this.grpChucNang.Controls.Add(this.cmdPrint);
            this.grpChucNang.Controls.Add(this.cmdExit);
            this.grpChucNang.Controls.Add(this.cmdHuy);
            this.grpChucNang.Controls.Add(this.cmdSave);
            this.grpChucNang.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpChucNang.Location = new System.Drawing.Point(0, 223);
            this.grpChucNang.Name = "grpChucNang";
            this.grpChucNang.Size = new System.Drawing.Size(1052, 57);
            this.grpChucNang.TabIndex = 1;
            this.grpChucNang.Text = "Chức năng";
            // 
            // cmdPrint
            // 
            this.cmdPrint.Enabled = false;
            this.cmdPrint.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPrint.Image = ((System.Drawing.Image)(resources.GetObject("cmdPrint.Image")));
            this.cmdPrint.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdPrint.Location = new System.Drawing.Point(278, 16);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(131, 30);
            this.cmdPrint.TabIndex = 1;
            this.cmdPrint.Text = "In phiếu (Ctrl+P)";
            this.cmdPrint.ToolTipText = "In giấy KSK";
            // 
            // cmdExit
            // 
            this.cmdExit.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExit.Image = ((System.Drawing.Image)(resources.GetObject("cmdExit.Image")));
            this.cmdExit.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdExit.Location = new System.Drawing.Point(662, 16);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(118, 30);
            this.cmdExit.TabIndex = 2;
            this.cmdExit.Text = "Thoát(Esc)";
            this.cmdExit.ToolTipText = "Thoát chức năng";
            // 
            // cmdHuy
            // 
            this.cmdHuy.Enabled = false;
            this.cmdHuy.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdHuy.Image = ((System.Drawing.Image)(resources.GetObject("cmdHuy.Image")));
            this.cmdHuy.ImageSize = new System.Drawing.Size(20, 20);
            this.cmdHuy.Location = new System.Drawing.Point(415, 16);
            this.cmdHuy.Name = "cmdHuy";
            this.cmdHuy.Size = new System.Drawing.Size(120, 30);
            this.cmdHuy.TabIndex = 3;
            this.cmdHuy.Text = "Hủy (Ctrl+D)";
            this.cmdHuy.ToolTipText = "Hủy giấy KSK";
            // 
            // cmdSave
            // 
            this.cmdSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSave.Image = ((System.Drawing.Image)(resources.GetObject("cmdSave.Image")));
            this.cmdSave.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdSave.Location = new System.Drawing.Point(539, 16);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(120, 30);
            this.cmdSave.TabIndex = 0;
            this.cmdSave.Text = "Lưu (Ctrl+S)";
            this.cmdSave.ToolTipText = "Thêm mới và cập nhật thông tin Khám sức khỏe";
            // 
            // grpKSKLaiXe
            // 
            this.grpKSKLaiXe.Controls.Add(this.lblsokham);
            this.grpKSKLaiXe.Controls.Add(this.txtlydo);
            this.grpKSKLaiXe.Controls.Add(this.chkKhamLai);
            this.grpKSKLaiXe.Controls.Add(this.label9);
            this.grpKSKLaiXe.Controls.Add(this.dtpngaykham);
            this.grpKSKLaiXe.Controls.Add(this.txtpatient_code);
            this.grpKSKLaiXe.Controls.Add(this.txtpatient_id);
            this.grpKSKLaiXe.Controls.Add(this.txttinhtrangbenh);
            this.grpKSKLaiXe.Controls.Add(this.txtid_ksk);
            this.grpKSKLaiXe.Controls.Add(this.txtreg_id);
            this.grpKSKLaiXe.Controls.Add(this.txtexam_id);
            this.grpKSKLaiXe.Controls.Add(this.label8);
            this.grpKSKLaiXe.Controls.Add(this.label7);
            this.grpKSKLaiXe.Controls.Add(this.dtpngaykhamlai);
            this.grpKSKLaiXe.Controls.Add(this.txtid_bacsi_ketluan);
            this.grpKSKLaiXe.Controls.Add(this.label37);
            this.grpKSKLaiXe.Controls.Add(this.label5);
            this.grpKSKLaiXe.Controls.Add(this.txtketluan);
            this.grpKSKLaiXe.Controls.Add(this.label4);
            this.grpKSKLaiXe.Controls.Add(this.dtpngayketluan);
            this.grpKSKLaiXe.Controls.Add(this.label3);
            this.grpKSKLaiXe.Controls.Add(this.txthangbanglai);
            this.grpKSKLaiXe.Controls.Add(this.cbomatuy);
            this.grpKSKLaiXe.Controls.Add(this.label2);
            this.grpKSKLaiXe.Controls.Add(this.cbodvinongdocon);
            this.grpKSKLaiXe.Controls.Add(this.label33);
            this.grpKSKLaiXe.Controls.Add(this.label1);
            this.grpKSKLaiXe.Controls.Add(this.txtnongdocon);
            this.grpKSKLaiXe.Controls.Add(this.txtsokham);
            this.grpKSKLaiXe.Controls.Add(this.label36);
            this.grpKSKLaiXe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKSKLaiXe.Location = new System.Drawing.Point(0, 0);
            this.grpKSKLaiXe.Name = "grpKSKLaiXe";
            this.grpKSKLaiXe.Size = new System.Drawing.Size(1052, 223);
            this.grpKSKLaiXe.TabIndex = 0;
            this.grpKSKLaiXe.TabStop = false;
            this.grpKSKLaiXe.Text = "Thông tin khám";
            // 
            // lblsokham
            // 
            this.lblsokham.Font = new System.Drawing.Font("Arial", 9F);
            this.lblsokham.Location = new System.Drawing.Point(208, 21);
            this.lblsokham.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblsokham.Name = "lblsokham";
            this.lblsokham.Size = new System.Drawing.Size(122, 17);
            this.lblsokham.TabIndex = 29;
            this.lblsokham.Tag = "/GKSKLX/{0}/{1}";
            this.lblsokham.Text = "/GKSKLX/";
            this.lblsokham.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtlydo
            // 
            this.txtlydo._backcolor = System.Drawing.SystemColors.Control;
            this.txtlydo._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtlydo._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtlydo.AddValues = true;
            this.txtlydo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtlydo.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtlydo.AutoCompleteList")));
            this.txtlydo.CaseSensitive = false;
            this.txtlydo.CompareNoID = true;
            this.txtlydo.DefaultCode = "-1";
            this.txtlydo.DefaultID = "-1";
            this.txtlydo.Drug_ID = null;
            this.txtlydo.ExtraWidth = 0;
            this.txtlydo.FillValueAfterSelect = false;
            this.txtlydo.LOAI_DANHMUC = "KSKLX_LYDO";
            this.txtlydo.Location = new System.Drawing.Point(495, 108);
            this.txtlydo.MaxHeight = -1;
            this.txtlydo.MinTypedCharacters = 2;
            this.txtlydo.MyCode = "-1";
            this.txtlydo.MyID = "-1";
            this.txtlydo.Name = "txtlydo";
            this.txtlydo.RaiseEvent = false;
            this.txtlydo.RaiseEventEnter = false;
            this.txtlydo.RaiseEventEnterWhenEmpty = false;
            this.txtlydo.SelectedIndex = -1;
            this.txtlydo.Size = new System.Drawing.Size(551, 20);
            this.txtlydo.splitChar = '@';
            this.txtlydo.splitCharIDAndCode = '#';
            this.txtlydo.TabIndex = 10;
            this.txtlydo.TakeCode = false;
            this.txtlydo.txtMyCode = null;
            this.txtlydo.txtMyCode_Edit = null;
            this.txtlydo.txtMyID = null;
            this.txtlydo.txtMyID_Edit = null;
            this.txtlydo.txtMyName = null;
            this.txtlydo.txtMyName_Edit = null;
            this.txtlydo.txtNext = null;
            // 
            // chkKhamLai
            // 
            this.chkKhamLai.AutoSize = true;
            this.chkKhamLai.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkKhamLai.Location = new System.Drawing.Point(20, 108);
            this.chkKhamLai.Name = "chkKhamLai";
            this.chkKhamLai.Size = new System.Drawing.Size(107, 19);
            this.chkKhamLai.TabIndex = 16;
            this.chkKhamLai.Text = "Ngày khám lại:";
            this.chkKhamLai.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Arial", 9F);
            this.label9.Location = new System.Drawing.Point(372, 22);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(122, 17);
            this.label9.TabIndex = 18;
            this.label9.Text = "Ngày khám:";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpngaykham
            // 
            this.dtpngaykham.Location = new System.Drawing.Point(495, 20);
            this.dtpngaykham.Name = "dtpngaykham";
            this.dtpngaykham.Size = new System.Drawing.Size(219, 20);
            this.dtpngaykham.TabIndex = 1;
            // 
            // txtpatient_code
            // 
            this.txtpatient_code.Location = new System.Drawing.Point(936, 20);
            this.txtpatient_code.Margin = new System.Windows.Forms.Padding(4);
            this.txtpatient_code.Name = "txtpatient_code";
            this.txtpatient_code.Size = new System.Drawing.Size(31, 20);
            this.txtpatient_code.TabIndex = 26;
            this.txtpatient_code.Visible = false;
            this.txtpatient_code.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            // 
            // txtpatient_id
            // 
            this.txtpatient_id.Location = new System.Drawing.Point(897, 20);
            this.txtpatient_id.Margin = new System.Windows.Forms.Padding(4);
            this.txtpatient_id.Name = "txtpatient_id";
            this.txtpatient_id.Size = new System.Drawing.Size(31, 20);
            this.txtpatient_id.TabIndex = 25;
            this.txtpatient_id.Visible = false;
            this.txtpatient_id.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            // 
            // txttinhtrangbenh
            // 
            this.txttinhtrangbenh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txttinhtrangbenh.Location = new System.Drawing.Point(128, 130);
            this.txttinhtrangbenh.Multiline = true;
            this.txttinhtrangbenh.Name = "txttinhtrangbenh";
            this.txttinhtrangbenh.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.txttinhtrangbenh.Size = new System.Drawing.Size(917, 87);
            this.txttinhtrangbenh.TabIndex = 11;
            // 
            // txtid_ksk
            // 
            this.txtid_ksk.Location = new System.Drawing.Point(862, 20);
            this.txtid_ksk.Margin = new System.Windows.Forms.Padding(4);
            this.txtid_ksk.Name = "txtid_ksk";
            this.txtid_ksk.Size = new System.Drawing.Size(27, 20);
            this.txtid_ksk.TabIndex = 24;
            this.txtid_ksk.Visible = false;
            this.txtid_ksk.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            // 
            // txtreg_id
            // 
            this.txtreg_id.Location = new System.Drawing.Point(976, 20);
            this.txtreg_id.Margin = new System.Windows.Forms.Padding(4);
            this.txtreg_id.Name = "txtreg_id";
            this.txtreg_id.Size = new System.Drawing.Size(31, 20);
            this.txtreg_id.TabIndex = 27;
            this.txtreg_id.Visible = false;
            this.txtreg_id.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            // 
            // txtexam_id
            // 
            this.txtexam_id.Location = new System.Drawing.Point(1015, 20);
            this.txtexam_id.Margin = new System.Windows.Forms.Padding(4);
            this.txtexam_id.Name = "txtexam_id";
            this.txtexam_id.Size = new System.Drawing.Size(30, 20);
            this.txtexam_id.TabIndex = 28;
            this.txtexam_id.Visible = false;
            this.txtexam_id.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Arial", 9F);
            this.label8.Location = new System.Drawing.Point(5, 165);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(122, 17);
            this.label8.TabIndex = 17;
            this.label8.Text = "Tình trạng bệnh:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(350, 111);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(141, 15);
            this.label7.TabIndex = 22;
            this.label7.Text = "Lý do khám lại:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpngaykhamlai
            // 
            this.dtpngaykhamlai.Location = new System.Drawing.Point(128, 108);
            this.dtpngaykhamlai.Name = "dtpngaykhamlai";
            this.dtpngaykhamlai.Size = new System.Drawing.Size(219, 20);
            this.dtpngaykhamlai.TabIndex = 9;
            // 
            // txtid_bacsi_ketluan
            // 
            this.txtid_bacsi_ketluan._backcolor = System.Drawing.SystemColors.Control;
            this.txtid_bacsi_ketluan._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtid_bacsi_ketluan._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtid_bacsi_ketluan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtid_bacsi_ketluan.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtid_bacsi_ketluan.AutoCompleteList")));
            this.txtid_bacsi_ketluan.BackColor = System.Drawing.SystemColors.Window;
            this.txtid_bacsi_ketluan.CaseSensitive = false;
            this.txtid_bacsi_ketluan.CompareNoID = true;
            this.txtid_bacsi_ketluan.DefaultCode = "-1";
            this.txtid_bacsi_ketluan.DefaultID = "-1";
            this.txtid_bacsi_ketluan.Drug_ID = null;
            this.txtid_bacsi_ketluan.ExtraWidth = 0;
            this.txtid_bacsi_ketluan.FillValueAfterSelect = false;
            this.txtid_bacsi_ketluan.Location = new System.Drawing.Point(495, 86);
            this.txtid_bacsi_ketluan.MaxHeight = -1;
            this.txtid_bacsi_ketluan.MinTypedCharacters = 2;
            this.txtid_bacsi_ketluan.MyCode = "-1";
            this.txtid_bacsi_ketluan.MyID = "-1";
            this.txtid_bacsi_ketluan.MyText = "";
            this.txtid_bacsi_ketluan.Name = "txtid_bacsi_ketluan";
            this.txtid_bacsi_ketluan.RaiseEvent = false;
            this.txtid_bacsi_ketluan.RaiseEventEnter = false;
            this.txtid_bacsi_ketluan.RaiseEventEnterWhenEmpty = false;
            this.txtid_bacsi_ketluan.SelectedIndex = -1;
            this.txtid_bacsi_ketluan.Size = new System.Drawing.Size(551, 20);
            this.txtid_bacsi_ketluan.splitChar = '@';
            this.txtid_bacsi_ketluan.splitCharIDAndCode = '#';
            this.txtid_bacsi_ketluan.TabIndex = 8;
            this.txtid_bacsi_ketluan.TakeCode = false;
            this.txtid_bacsi_ketluan.txtMyCode = null;
            this.txtid_bacsi_ketluan.txtMyCode_Edit = null;
            this.txtid_bacsi_ketluan.txtMyID = null;
            this.txtid_bacsi_ketluan.txtMyID_Edit = null;
            this.txtid_bacsi_ketluan.txtMyName = null;
            this.txtid_bacsi_ketluan.txtMyName_Edit = null;
            this.txtid_bacsi_ketluan.txtNext = null;
            // 
            // label37
            // 
            this.label37.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label37.Location = new System.Drawing.Point(350, 89);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(141, 15);
            this.label37.TabIndex = 21;
            this.label37.Text = "Bác sĩ kết luận:";
            this.label37.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 9F);
            this.label5.Location = new System.Drawing.Point(350, 66);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(141, 17);
            this.label5.TabIndex = 20;
            this.label5.Text = "Kết luận:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtketluan
            // 
            this.txtketluan._backcolor = System.Drawing.SystemColors.Control;
            this.txtketluan._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtketluan._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtketluan.AddValues = true;
            this.txtketluan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtketluan.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtketluan.AutoCompleteList")));
            this.txtketluan.CaseSensitive = false;
            this.txtketluan.CompareNoID = true;
            this.txtketluan.DefaultCode = "-1";
            this.txtketluan.DefaultID = "-1";
            this.txtketluan.Drug_ID = null;
            this.txtketluan.ExtraWidth = 0;
            this.txtketluan.FillValueAfterSelect = false;
            this.txtketluan.LOAI_DANHMUC = "KSKLX_KETLUAN";
            this.txtketluan.Location = new System.Drawing.Point(495, 64);
            this.txtketluan.MaxHeight = -1;
            this.txtketluan.MinTypedCharacters = 2;
            this.txtketluan.MyCode = "-1";
            this.txtketluan.MyID = "-1";
            this.txtketluan.Name = "txtketluan";
            this.txtketluan.RaiseEvent = false;
            this.txtketluan.RaiseEventEnter = false;
            this.txtketluan.RaiseEventEnterWhenEmpty = false;
            this.txtketluan.SelectedIndex = -1;
            this.txtketluan.Size = new System.Drawing.Size(551, 20);
            this.txtketluan.splitChar = '@';
            this.txtketluan.splitCharIDAndCode = '#';
            this.txtketluan.TabIndex = 6;
            this.txtketluan.TakeCode = false;
            this.txtketluan.txtMyCode = null;
            this.txtketluan.txtMyCode_Edit = null;
            this.txtketluan.txtMyID = null;
            this.txtketluan.txtMyID_Edit = null;
            this.txtketluan.txtMyName = null;
            this.txtketluan.txtMyName_Edit = null;
            this.txtketluan.txtNext = null;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial", 9F);
            this.label4.Location = new System.Drawing.Point(5, 88);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(122, 17);
            this.label4.TabIndex = 15;
            this.label4.Text = "Ngày kết luận:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpngayketluan
            // 
            this.dtpngayketluan.Location = new System.Drawing.Point(128, 86);
            this.dtpngayketluan.Name = "dtpngayketluan";
            this.dtpngayketluan.Size = new System.Drawing.Size(219, 20);
            this.dtpngayketluan.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Arial", 9F);
            this.label3.Location = new System.Drawing.Point(5, 66);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 17);
            this.label3.TabIndex = 14;
            this.label3.Text = "Hạng bằng lái:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txthangbanglai
            // 
            this.txthangbanglai._backcolor = System.Drawing.SystemColors.Control;
            this.txthangbanglai._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txthangbanglai._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txthangbanglai.AddValues = true;
            this.txthangbanglai.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txthangbanglai.AutoCompleteList")));
            this.txthangbanglai.CaseSensitive = false;
            this.txthangbanglai.CompareNoID = true;
            this.txthangbanglai.DefaultCode = "-1";
            this.txthangbanglai.DefaultID = "-1";
            this.txthangbanglai.Drug_ID = null;
            this.txthangbanglai.ExtraWidth = 0;
            this.txthangbanglai.FillValueAfterSelect = false;
            this.txthangbanglai.LOAI_DANHMUC = "KSKLX_HANG_BANGLAI";
            this.txthangbanglai.Location = new System.Drawing.Point(128, 64);
            this.txthangbanglai.MaxHeight = -1;
            this.txthangbanglai.MinTypedCharacters = 2;
            this.txthangbanglai.MyCode = "-1";
            this.txthangbanglai.MyID = "-1";
            this.txthangbanglai.Name = "txthangbanglai";
            this.txthangbanglai.RaiseEvent = false;
            this.txthangbanglai.RaiseEventEnter = false;
            this.txthangbanglai.RaiseEventEnterWhenEmpty = false;
            this.txthangbanglai.SelectedIndex = -1;
            this.txthangbanglai.Size = new System.Drawing.Size(219, 20);
            this.txthangbanglai.splitChar = '@';
            this.txthangbanglai.splitCharIDAndCode = '#';
            this.txthangbanglai.TabIndex = 5;
            this.txthangbanglai.TakeCode = false;
            this.txthangbanglai.txtMyCode = null;
            this.txthangbanglai.txtMyCode_Edit = null;
            this.txthangbanglai.txtMyID = null;
            this.txthangbanglai.txtMyID_Edit = null;
            this.txthangbanglai.txtMyName = null;
            this.txthangbanglai.txtMyName_Edit = null;
            this.txthangbanglai.txtNext = null;
            // 
            // cbomatuy
            // 
            this.cbomatuy.FormattingEnabled = true;
            this.cbomatuy.Items.AddRange(new object[] {
            "0: Âm tính",
            "1: Dương tính"});
            this.cbomatuy.Location = new System.Drawing.Point(862, 42);
            this.cbomatuy.Name = "cbomatuy";
            this.cbomatuy.Size = new System.Drawing.Size(184, 21);
            this.cbomatuy.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(780, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 15);
            this.label2.TabIndex = 23;
            this.label2.Text = "Ma túy:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbodvinongdocon
            // 
            this.cbodvinongdocon.FormattingEnabled = true;
            this.cbodvinongdocon.Items.AddRange(new object[] {
            "miligam/100ml máu",
            "miligam/1 lít khí thở"});
            this.cbodvinongdocon.Location = new System.Drawing.Point(495, 42);
            this.cbodvinongdocon.Name = "cbodvinongdocon";
            this.cbodvinongdocon.Size = new System.Drawing.Size(219, 21);
            this.cbodvinongdocon.TabIndex = 3;
            // 
            // label33
            // 
            this.label33.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.Location = new System.Drawing.Point(350, 45);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(141, 15);
            this.label33.TabIndex = 19;
            this.label33.Text = "Đơn vị nồng độ cồn:";
            this.label33.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 9F);
            this.label1.Location = new System.Drawing.Point(5, 44);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 17);
            this.label1.TabIndex = 13;
            this.label1.Text = "Nồng độ cồn:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtnongdocon
            // 
            this.txtnongdocon.Location = new System.Drawing.Point(128, 42);
            this.txtnongdocon.Name = "txtnongdocon";
            this.txtnongdocon.Size = new System.Drawing.Size(219, 20);
            this.txtnongdocon.TabIndex = 2;
            // 
            // txtsokham
            // 
            this.txtsokham.Location = new System.Drawing.Point(128, 20);
            this.txtsokham.Margin = new System.Windows.Forms.Padding(4);
            this.txtsokham.Name = "txtsokham";
            this.txtsokham.Size = new System.Drawing.Size(77, 20);
            this.txtsokham.TabIndex = 0;
            this.txtsokham.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            // 
            // label36
            // 
            this.label36.Font = new System.Drawing.Font("Arial", 9F);
            this.label36.Location = new System.Drawing.Point(5, 22);
            this.label36.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(122, 17);
            this.label36.TabIndex = 12;
            this.label36.Text = "Số:";
            this.label36.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ucKSKLaiXe
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.grpKSKLaiXe);
            this.Controls.Add(this.grpChucNang);
            this.Name = "ucKSKLaiXe";
            this.Size = new System.Drawing.Size(1052, 280);
            ((System.ComponentModel.ISupportInitialize)(this.grpChucNang)).EndInit();
            this.grpChucNang.ResumeLayout(false);
            this.grpKSKLaiXe.ResumeLayout(false);
            this.grpKSKLaiXe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtnongdocon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.EditControls.UIGroupBox grpChucNang;
        private Janus.Windows.EditControls.UIButton cmdPrint;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private Janus.Windows.EditControls.UIButton cmdHuy;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private System.Windows.Forms.GroupBox grpKSKLaiXe;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown txtnongdocon;
        private Janus.Windows.GridEX.EditControls.EditBox txtsokham;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label3;
        private AutoCompleteTextbox_Danhmucchung txthangbanglai;
        private System.Windows.Forms.ComboBox cbomatuy;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label5;
        private AutoCompleteTextbox_Danhmucchung txtketluan;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpngayketluan;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtpngaykhamlai;
        private AutoCompleteTextbox txtid_bacsi_ketluan;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label8;
        private Janus.Windows.GridEX.EditControls.EditBox txtid_ksk;
        private Janus.Windows.GridEX.EditControls.EditBox txtreg_id;
        private Janus.Windows.GridEX.EditControls.EditBox txtexam_id;
        private System.Windows.Forms.TextBox txttinhtrangbenh;
        private Janus.Windows.GridEX.EditControls.EditBox txtpatient_code;
        private Janus.Windows.GridEX.EditControls.EditBox txtpatient_id;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dtpngaykham;
        private System.Windows.Forms.CheckBox chkKhamLai;
        private AutoCompleteTextbox_Danhmucchung txtlydo;
        private System.Windows.Forms.ComboBox cbodvinongdocon;
        private System.Windows.Forms.Label lblsokham;
    }
}
