namespace VNS.HIS.UCs.Noitru
{
    partial class ucTamung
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucTamung));
            Janus.Windows.GridEX.GridEXLayout grdTamung_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtPttt = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label23 = new System.Windows.Forms.Label();
            this.chkPrintPreview = new System.Windows.Forms.CheckBox();
            this.lblMsg = new System.Windows.Forms.Label();
            this.cmdSua = new Janus.Windows.EditControls.UIButton();
            this.cmdthemmoi = new Janus.Windows.EditControls.UIButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtNguoithu = new VNS.HIS.UCs.AutoCompleteTextbox();
            this.cmdGhi = new Janus.Windows.EditControls.UIButton();
            this.txtLydo = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSotien = new MaskedTextBox.MaskedTextBox();
            this.dtpNgaythu = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.txtID = new Janus.Windows.GridEX.EditControls.EditBox();
            this.cmdIn = new Janus.Windows.EditControls.UIButton();
            this.cmdHuy = new Janus.Windows.EditControls.UIButton();
            this.cmdxoa = new Janus.Windows.EditControls.UIButton();
            this.chkSaveAndPrint = new System.Windows.Forms.CheckBox();
            this.lblTongtien = new System.Windows.Forms.Label();
            this.cmdConfig = new Janus.Windows.EditControls.UIButton();
            this.grdTamung = new Janus.Windows.GridEX.GridEX();
            this.ctxBienlai = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.serperator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuCapnhatPTTT = new System.Windows.Forms.ToolStripMenuItem();
            this.serperator1 = new System.Windows.Forms.ToolStripSeparator();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdTamung)).BeginInit();
            this.ctxBienlai.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.txtPttt);
            this.panel2.Controls.Add(this.label23);
            this.panel2.Controls.Add(this.chkPrintPreview);
            this.panel2.Controls.Add(this.lblMsg);
            this.panel2.Controls.Add(this.cmdSua);
            this.panel2.Controls.Add(this.cmdthemmoi);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.txtNguoithu);
            this.panel2.Controls.Add(this.txtLydo);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.txtSotien);
            this.panel2.Controls.Add(this.dtpNgaythu);
            this.panel2.Controls.Add(this.txtID);
            this.panel2.Controls.Add(this.cmdIn);
            this.panel2.Controls.Add(this.cmdHuy);
            this.panel2.Controls.Add(this.cmdxoa);
            this.panel2.Controls.Add(this.cmdGhi);
            this.panel2.Controls.Add(this.chkSaveAndPrint);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(712, 167);
            this.panel2.TabIndex = 10;
            // 
            // txtPttt
            // 
            this.txtPttt._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtPttt._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPttt._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtPttt.AddValues = true;
            this.txtPttt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPttt.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtPttt.AutoCompleteList")));
            this.txtPttt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPttt.CaseSensitive = false;
            this.txtPttt.CompareNoID = true;
            this.txtPttt.DefaultCode = "-1";
            this.txtPttt.DefaultID = "-1";
            this.txtPttt.Drug_ID = null;
            this.txtPttt.ExtraWidth = 0;
            this.txtPttt.FillValueAfterSelect = false;
            this.txtPttt.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPttt.LOAI_DANHMUC = "PHUONGTHUCTHANHTOAN";
            this.txtPttt.Location = new System.Drawing.Point(96, 92);
            this.txtPttt.MaxHeight = -1;
            this.txtPttt.MinTypedCharacters = 2;
            this.txtPttt.MyCode = "-1";
            this.txtPttt.MyID = "-1";
            this.txtPttt.Name = "txtPttt";
            this.txtPttt.RaiseEvent = false;
            this.txtPttt.RaiseEventEnter = false;
            this.txtPttt.RaiseEventEnterWhenEmpty = false;
            this.txtPttt.SelectedIndex = -1;
            this.txtPttt.Size = new System.Drawing.Size(227, 21);
            this.txtPttt.splitChar = '@';
            this.txtPttt.splitCharIDAndCode = '#';
            this.txtPttt.TabIndex = 559;
            this.txtPttt.TakeCode = false;
            this.txtPttt.txtMyCode = null;
            this.txtPttt.txtMyCode_Edit = null;
            this.txtPttt.txtMyID = null;
            this.txtPttt.txtMyID_Edit = null;
            this.txtPttt.txtMyName = null;
            this.txtPttt.txtMyName_Edit = null;
            this.txtPttt.txtNext = null;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Arial", 9F);
            this.label23.Location = new System.Drawing.Point(12, 97);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(77, 15);
            this.label23.TabIndex = 558;
            this.label23.Text = "Hình thức TT";
            // 
            // chkPrintPreview
            // 
            this.chkPrintPreview.Location = new System.Drawing.Point(96, 141);
            this.chkPrintPreview.Name = "chkPrintPreview";
            this.chkPrintPreview.Size = new System.Drawing.Size(126, 20);
            this.chkPrintPreview.TabIndex = 12;
            this.chkPrintPreview.TabStop = false;
            this.chkPrintPreview.Text = "Xem trước khi in?";
            this.chkPrintPreview.UseVisualStyleBackColor = true;
            // 
            // lblMsg
            // 
            this.lblMsg.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMsg.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMsg.Location = new System.Drawing.Point(329, 92);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(371, 23);
            this.lblMsg.TabIndex = 35;
            this.lblMsg.Text = "Msg";
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmdSua
            // 
            this.cmdSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdSua.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSua.Image = ((System.Drawing.Image)(resources.GetObject("cmdSua.Image")));
            this.cmdSua.Location = new System.Drawing.Point(418, 128);
            this.cmdSua.Name = "cmdSua";
            this.cmdSua.Size = new System.Drawing.Size(89, 30);
            this.cmdSua.TabIndex = 12;
            this.cmdSua.Text = "Sửa";
            this.cmdSua.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            // 
            // cmdthemmoi
            // 
            this.cmdthemmoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdthemmoi.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdthemmoi.Image = ((System.Drawing.Image)(resources.GetObject("cmdthemmoi.Image")));
            this.cmdthemmoi.Location = new System.Drawing.Point(320, 128);
            this.cmdthemmoi.Name = "cmdthemmoi";
            this.cmdthemmoi.Size = new System.Drawing.Size(89, 30);
            this.cmdthemmoi.TabIndex = 11;
            this.cmdthemmoi.Text = "Thêm";
            this.cmdthemmoi.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(258, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 23);
            this.label4.TabIndex = 27;
            this.label4.Text = "Số tiền";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(8, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 23);
            this.label3.TabIndex = 26;
            this.label3.Text = "Ngày thu";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(5, 37);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 23);
            this.label6.TabIndex = 25;
            this.label6.Text = "Lý do";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNguoithu
            // 
            this.txtNguoithu._backcolor = System.Drawing.SystemColors.Control;
            this.txtNguoithu._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNguoithu._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtNguoithu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNguoithu.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtNguoithu.AutoCompleteList")));
            this.txtNguoithu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNguoithu.CaseSensitive = false;
            this.txtNguoithu.CompareNoID = true;
            this.txtNguoithu.DefaultCode = "-1";
            this.txtNguoithu.DefaultID = "-1";
            this.txtNguoithu.Drug_ID = null;
            this.txtNguoithu.ExtraWidth = 0;
            this.txtNguoithu.FillValueAfterSelect = false;
            this.txtNguoithu.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNguoithu.Location = new System.Drawing.Point(96, 65);
            this.txtNguoithu.MaxHeight = 289;
            this.txtNguoithu.MinTypedCharacters = 2;
            this.txtNguoithu.MyCode = "-1";
            this.txtNguoithu.MyID = "-1";
            this.txtNguoithu.MyText = "";
            this.txtNguoithu.Name = "txtNguoithu";
            this.txtNguoithu.RaiseEvent = true;
            this.txtNguoithu.RaiseEventEnter = true;
            this.txtNguoithu.RaiseEventEnterWhenEmpty = true;
            this.txtNguoithu.SelectedIndex = -1;
            this.txtNguoithu.Size = new System.Drawing.Size(604, 21);
            this.txtNguoithu.splitChar = '@';
            this.txtNguoithu.splitCharIDAndCode = '#';
            this.txtNguoithu.TabIndex = 10;
            this.txtNguoithu.TakeCode = false;
            this.txtNguoithu.txtMyCode = null;
            this.txtNguoithu.txtMyCode_Edit = null;
            this.txtNguoithu.txtMyID = null;
            this.txtNguoithu.txtMyID_Edit = null;
            this.txtNguoithu.txtMyName = null;
            this.txtNguoithu.txtMyName_Edit = null;
            this.txtNguoithu.txtNext = this.cmdGhi;
            // 
            // cmdGhi
            // 
            this.cmdGhi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdGhi.Enabled = false;
            this.cmdGhi.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdGhi.Image = ((System.Drawing.Image)(resources.GetObject("cmdGhi.Image")));
            this.cmdGhi.Location = new System.Drawing.Point(516, 128);
            this.cmdGhi.Name = "cmdGhi";
            this.cmdGhi.Size = new System.Drawing.Size(89, 30);
            this.cmdGhi.TabIndex = 13;
            this.cmdGhi.Text = "Ghi";
            this.cmdGhi.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            // 
            // txtLydo
            // 
            this.txtLydo._backcolor = System.Drawing.SystemColors.Control;
            this.txtLydo._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLydo._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtLydo.AddValues = true;
            this.txtLydo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLydo.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtLydo.AutoCompleteList")));
            this.txtLydo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLydo.CaseSensitive = false;
            this.txtLydo.CompareNoID = true;
            this.txtLydo.DefaultCode = "\"\"";
            this.txtLydo.DefaultID = "-1";
            this.txtLydo.Drug_ID = null;
            this.txtLydo.ExtraWidth = 0;
            this.txtLydo.FillValueAfterSelect = false;
            this.txtLydo.LOAI_DANHMUC = "LYDOTAMUNG";
            this.txtLydo.Location = new System.Drawing.Point(96, 36);
            this.txtLydo.MaxHeight = 300;
            this.txtLydo.MinTypedCharacters = 2;
            this.txtLydo.MyCode = "-1";
            this.txtLydo.MyID = "-1";
            this.txtLydo.Name = "txtLydo";
            this.txtLydo.RaiseEvent = false;
            this.txtLydo.RaiseEventEnter = false;
            this.txtLydo.RaiseEventEnterWhenEmpty = false;
            this.txtLydo.SelectedIndex = -1;
            this.txtLydo.Size = new System.Drawing.Size(604, 21);
            this.txtLydo.splitChar = '@';
            this.txtLydo.splitCharIDAndCode = '#';
            this.txtLydo.TabIndex = 9;
            this.txtLydo.TakeCode = false;
            this.txtLydo.txtMyCode = null;
            this.txtLydo.txtMyCode_Edit = null;
            this.txtLydo.txtMyID = null;
            this.txtLydo.txtMyID_Edit = null;
            this.txtLydo.txtMyName = null;
            this.txtLydo.txtMyName_Edit = null;
            this.txtLydo.txtNext = this.txtNguoithu;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(9, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 23);
            this.label5.TabIndex = 20;
            this.label5.Text = "Người thu";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtSotien
            // 
            this.txtSotien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSotien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSotien.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSotien.Location = new System.Drawing.Point(330, 8);
            this.txtSotien.Masked = MaskedTextBox.Mask.Digit;
            this.txtSotien.Name = "txtSotien";
            this.txtSotien.Size = new System.Drawing.Size(370, 21);
            this.txtSotien.TabIndex = 8;
            this.txtSotien.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dtpNgaythu
            // 
            this.dtpNgaythu.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpNgaythu.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtpNgaythu.DropDownCalendar.Name = "";
            this.dtpNgaythu.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgaythu.Location = new System.Drawing.Point(96, 8);
            this.dtpNgaythu.Name = "dtpNgaythu";
            this.dtpNgaythu.ReadOnly = true;
            this.dtpNgaythu.ShowUpDown = true;
            this.dtpNgaythu.Size = new System.Drawing.Size(155, 21);
            this.dtpNgaythu.TabIndex = 7;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(7, 18);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(36, 21);
            this.txtID.TabIndex = 33;
            this.txtID.TabStop = false;
            this.txtID.Visible = false;
            // 
            // cmdIn
            // 
            this.cmdIn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdIn.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdIn.Image = ((System.Drawing.Image)(resources.GetObject("cmdIn.Image")));
            this.cmdIn.Location = new System.Drawing.Point(611, 128);
            this.cmdIn.Name = "cmdIn";
            this.cmdIn.Size = new System.Drawing.Size(89, 30);
            this.cmdIn.TabIndex = 14;
            this.cmdIn.Text = "In phiếu";
            this.cmdIn.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.cmdIn.Click += new System.EventHandler(this.cmdIn_Click_1);
            // 
            // cmdHuy
            // 
            this.cmdHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdHuy.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdHuy.Image = ((System.Drawing.Image)(resources.GetObject("cmdHuy.Image")));
            this.cmdHuy.ImageSize = new System.Drawing.Size(20, 20);
            this.cmdHuy.Location = new System.Drawing.Point(611, 128);
            this.cmdHuy.Name = "cmdHuy";
            this.cmdHuy.Size = new System.Drawing.Size(89, 30);
            this.cmdHuy.TabIndex = 16;
            this.cmdHuy.Text = "Hủy";
            this.cmdHuy.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            // 
            // cmdxoa
            // 
            this.cmdxoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdxoa.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdxoa.Image = ((System.Drawing.Image)(resources.GetObject("cmdxoa.Image")));
            this.cmdxoa.Location = new System.Drawing.Point(516, 128);
            this.cmdxoa.Name = "cmdxoa";
            this.cmdxoa.Size = new System.Drawing.Size(89, 30);
            this.cmdxoa.TabIndex = 13;
            this.cmdxoa.Text = "Xóa";
            this.cmdxoa.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            // 
            // chkSaveAndPrint
            // 
            this.chkSaveAndPrint.Location = new System.Drawing.Point(96, 119);
            this.chkSaveAndPrint.Name = "chkSaveAndPrint";
            this.chkSaveAndPrint.Size = new System.Drawing.Size(126, 20);
            this.chkSaveAndPrint.TabIndex = 11;
            this.chkSaveAndPrint.TabStop = false;
            this.chkSaveAndPrint.Text = "Lưu và In?";
            this.chkSaveAndPrint.UseVisualStyleBackColor = true;
            // 
            // lblTongtien
            // 
            this.lblTongtien.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTongtien.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongtien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lblTongtien.Location = new System.Drawing.Point(0, 341);
            this.lblTongtien.Name = "lblTongtien";
            this.lblTongtien.Size = new System.Drawing.Size(712, 28);
            this.lblTongtien.TabIndex = 37;
            this.lblTongtien.Text = "Tổng tiền:";
            this.lblTongtien.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmdConfig
            // 
            this.cmdConfig.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdConfig.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdConfig.Image = ((System.Drawing.Image)(resources.GetObject("cmdConfig.Image")));
            this.cmdConfig.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdConfig.Location = new System.Drawing.Point(669, 341);
            this.cmdConfig.Name = "cmdConfig";
            this.cmdConfig.Size = new System.Drawing.Size(40, 28);
            this.cmdConfig.TabIndex = 38;
            this.cmdConfig.TabStop = false;
            this.cmdConfig.Visible = false;
            this.cmdConfig.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            // 
            // grdTamung
            // 
            this.grdTamung.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            this.grdTamung.BackColor = System.Drawing.SystemColors.Control;
            this.grdTamung.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc" +
    " thông tin tiền tạm ứng</FilterRowInfoText></LocalizableData>";
            this.grdTamung.ContextMenuStrip = this.ctxBienlai;
            grdTamung_DesignTimeLayout.LayoutString = resources.GetString("grdTamung_DesignTimeLayout.LayoutString");
            this.grdTamung.DesignTimeLayout = grdTamung_DesignTimeLayout;
            this.grdTamung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdTamung.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdTamung.FilterRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grdTamung.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdTamung.FlatBorderColor = System.Drawing.SystemColors.Control;
            this.grdTamung.FocusCellFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.grdTamung.FocusCellFormatStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.grdTamung.FocusCellFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdTamung.Font = new System.Drawing.Font("Arial", 8.5F);
            this.grdTamung.GridLineColor = System.Drawing.SystemColors.Control;
            this.grdTamung.GroupByBoxVisible = false;
            this.grdTamung.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdTamung.Location = new System.Drawing.Point(0, 167);
            this.grdTamung.Name = "grdTamung";
            this.grdTamung.RecordNavigator = true;
            this.grdTamung.RowHeaderContent = Janus.Windows.GridEX.RowHeaderContent.RowIndex;
            this.grdTamung.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdTamung.Size = new System.Drawing.Size(712, 174);
            this.grdTamung.TabIndex = 39;
            this.grdTamung.TabStop = false;
            this.grdTamung.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdTamung.TotalRowPosition = Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
            this.grdTamung.TreeLineColor = System.Drawing.SystemColors.Control;
            this.grdTamung.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // ctxBienlai
            // 
            this.ctxBienlai.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.serperator2,
            this.mnuCapnhatPTTT,
            this.serperator1});
            this.ctxBienlai.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.ctxBienlai.Name = "contextMenuStrip1";
            this.ctxBienlai.Size = new System.Drawing.Size(256, 38);
            // 
            // serperator2
            // 
            this.serperator2.Name = "serperator2";
            this.serperator2.Size = new System.Drawing.Size(252, 6);
            // 
            // mnuCapnhatPTTT
            // 
            this.mnuCapnhatPTTT.Name = "mnuCapnhatPTTT";
            this.mnuCapnhatPTTT.Size = new System.Drawing.Size(255, 22);
            this.mnuCapnhatPTTT.Text = "Cập nhật phương thức thanh toán";
            this.mnuCapnhatPTTT.Click += new System.EventHandler(this.mnuCapnhatPTTT_Click);
            // 
            // serperator1
            // 
            this.serperator1.Name = "serperator1";
            this.serperator1.Size = new System.Drawing.Size(252, 6);
            // 
            // ucTamung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grdTamung);
            this.Controls.Add(this.cmdConfig);
            this.Controls.Add(this.lblTongtien);
            this.Controls.Add(this.panel2);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.Name = "ucTamung";
            this.Size = new System.Drawing.Size(712, 369);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdTamung)).EndInit();
            this.ctxBienlai.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.CheckBox chkPrintPreview;
        private System.Windows.Forms.CheckBox chkSaveAndPrint;
        private System.Windows.Forms.Label lblMsg;
        private Janus.Windows.EditControls.UIButton cmdSua;
        private Janus.Windows.EditControls.UIButton cmdthemmoi;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private HIS.UCs.AutoCompleteTextbox txtNguoithu;
        private Janus.Windows.EditControls.UIButton cmdGhi;
        private HIS.UCs.AutoCompleteTextbox_Danhmucchung txtLydo;
        private System.Windows.Forms.Label label5;
        private MaskedTextBox.MaskedTextBox txtSotien;
        private Janus.Windows.CalendarCombo.CalendarCombo dtpNgaythu;
        private Janus.Windows.GridEX.EditControls.EditBox txtID;
        private Janus.Windows.EditControls.UIButton cmdIn;
        private Janus.Windows.EditControls.UIButton cmdHuy;
        private Janus.Windows.EditControls.UIButton cmdxoa;
        private System.Windows.Forms.Label lblTongtien;
        private Janus.Windows.EditControls.UIButton cmdConfig;
        public Janus.Windows.GridEX.GridEX grdTamung;
        private System.Windows.Forms.Label label23;
        private AutoCompleteTextbox_Danhmucchung txtPttt;
        private System.Windows.Forms.ContextMenuStrip ctxBienlai;
        private System.Windows.Forms.ToolStripSeparator serperator2;
        private System.Windows.Forms.ToolStripMenuItem mnuCapnhatPTTT;
        private System.Windows.Forms.ToolStripSeparator serperator1;
    }
}
