using VNS.HIS.UCs;

namespace VNS.HIS.UI.THUOC
{
    partial class frm_AddUpdateSoTon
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_AddUpdateSoTon));
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtgiabhyt = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtphuthutt = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.txtphuthudt = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtttthau = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtsodangky = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtsolo = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtid_thuockho = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dtNgayHetHan = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.label7 = new System.Windows.Forms.Label();
            this.txtVAT = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSoLuong = new Janus.Windows.GridEX.EditControls.IntegerUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtGiaBan = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.txtGiaNhap = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTenThuoc = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtID_Thuoc = new Janus.Windows.GridEX.EditControls.EditBox();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.txtnhacungcap = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txtKhonhap = new VNS.HIS.UCs.AutoCompleteTextbox();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.txtKhonhap);
            this.uiGroupBox1.Controls.Add(this.txtnhacungcap);
            this.uiGroupBox1.Controls.Add(this.label16);
            this.uiGroupBox1.Controls.Add(this.txtgiabhyt);
            this.uiGroupBox1.Controls.Add(this.label14);
            this.uiGroupBox1.Controls.Add(this.label15);
            this.uiGroupBox1.Controls.Add(this.txtphuthutt);
            this.uiGroupBox1.Controls.Add(this.txtphuthudt);
            this.uiGroupBox1.Controls.Add(this.label13);
            this.uiGroupBox1.Controls.Add(this.txtttthau);
            this.uiGroupBox1.Controls.Add(this.label12);
            this.uiGroupBox1.Controls.Add(this.label11);
            this.uiGroupBox1.Controls.Add(this.txtsodangky);
            this.uiGroupBox1.Controls.Add(this.txtsolo);
            this.uiGroupBox1.Controls.Add(this.label10);
            this.uiGroupBox1.Controls.Add(this.label9);
            this.uiGroupBox1.Controls.Add(this.txtid_thuockho);
            this.uiGroupBox1.Controls.Add(this.label8);
            this.uiGroupBox1.Controls.Add(this.dtNgayHetHan);
            this.uiGroupBox1.Controls.Add(this.label7);
            this.uiGroupBox1.Controls.Add(this.txtVAT);
            this.uiGroupBox1.Controls.Add(this.label6);
            this.uiGroupBox1.Controls.Add(this.txtSoLuong);
            this.uiGroupBox1.Controls.Add(this.label5);
            this.uiGroupBox1.Controls.Add(this.label4);
            this.uiGroupBox1.Controls.Add(this.txtGiaBan);
            this.uiGroupBox1.Controls.Add(this.txtGiaNhap);
            this.uiGroupBox1.Controls.Add(this.label3);
            this.uiGroupBox1.Controls.Add(this.label2);
            this.uiGroupBox1.Controls.Add(this.txtTenThuoc);
            this.uiGroupBox1.Controls.Add(this.label1);
            this.uiGroupBox1.Controls.Add(this.txtID_Thuoc);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiGroupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiGroupBox1.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Size = new System.Drawing.Size(442, 320);
            this.uiGroupBox1.TabIndex = 0;
            this.uiGroupBox1.Text = "&Thông tin số lượng tồn";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(206, 204);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(60, 15);
            this.label16.TabIndex = 31;
            this.label16.Text = "Giá BHYT";
            // 
            // txtgiabhyt
            // 
            this.txtgiabhyt.Location = new System.Drawing.Point(278, 201);
            this.txtgiabhyt.Name = "txtgiabhyt";
            this.txtgiabhyt.Numeric = true;
            this.txtgiabhyt.Size = new System.Drawing.Size(134, 21);
            this.txtgiabhyt.TabIndex = 30;
            this.txtgiabhyt.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(6, 226);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(68, 15);
            this.label14.TabIndex = 29;
            this.label14.Text = "Phụ thu DT";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(206, 229);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(66, 15);
            this.label15.TabIndex = 28;
            this.label15.Text = "Phụ thu TT";
            // 
            // txtphuthutt
            // 
            this.txtphuthutt.Location = new System.Drawing.Point(278, 226);
            this.txtphuthutt.Name = "txtphuthutt";
            this.txtphuthutt.Numeric = true;
            this.txtphuthutt.Size = new System.Drawing.Size(134, 21);
            this.txtphuthutt.TabIndex = 27;
            this.txtphuthutt.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
            // 
            // txtphuthudt
            // 
            this.txtphuthudt.Location = new System.Drawing.Point(87, 226);
            this.txtphuthudt.Name = "txtphuthudt";
            this.txtphuthudt.Numeric = true;
            this.txtphuthudt.Size = new System.Drawing.Size(100, 21);
            this.txtphuthudt.TabIndex = 26;
            this.txtphuthudt.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(207, 284);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(48, 15);
            this.label13.TabIndex = 25;
            this.label13.Text = "TT thầu";
            // 
            // txtttthau
            // 
            this.txtttthau.Enabled = false;
            this.txtttthau.Location = new System.Drawing.Point(278, 281);
            this.txtttthau.Name = "txtttthau";
            this.txtttthau.Size = new System.Drawing.Size(134, 21);
            this.txtttthau.TabIndex = 24;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(207, 257);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(67, 15);
            this.label12.TabIndex = 23;
            this.label12.Text = "Số đăng ký";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(206, 122);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(35, 15);
            this.label11.TabIndex = 22;
            this.label11.Text = "Số lô";
            // 
            // txtsodangky
            // 
            this.txtsodangky.Enabled = false;
            this.txtsodangky.Location = new System.Drawing.Point(278, 254);
            this.txtsodangky.Name = "txtsodangky";
            this.txtsodangky.Size = new System.Drawing.Size(134, 21);
            this.txtsodangky.TabIndex = 21;
            // 
            // txtsolo
            // 
            this.txtsolo.Enabled = false;
            this.txtsolo.Location = new System.Drawing.Point(278, 119);
            this.txtsolo.Name = "txtsolo";
            this.txtsolo.Size = new System.Drawing.Size(134, 21);
            this.txtsolo.TabIndex = 20;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Arial", 9F);
            this.label10.Location = new System.Drawing.Point(3, 91);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(83, 19);
            this.label10.TabIndex = 19;
            this.label10.Text = "Nhà cung cấp";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(193, 36);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(73, 15);
            this.label9.TabIndex = 17;
            this.label9.Text = "Id thuốc kho";
            // 
            // txtid_thuockho
            // 
            this.txtid_thuockho.Enabled = false;
            this.txtid_thuockho.Location = new System.Drawing.Point(278, 33);
            this.txtid_thuockho.Name = "txtid_thuockho";
            this.txtid_thuockho.Size = new System.Drawing.Size(134, 21);
            this.txtid_thuockho.TabIndex = 16;
            this.txtid_thuockho.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 119);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(79, 15);
            this.label8.TabIndex = 15;
            this.label8.Text = "&Ngày hết hạn";
            // 
            // dtNgayHetHan
            // 
            this.dtNgayHetHan.CustomFormat = "dd/MM/yyyy";
            this.dtNgayHetHan.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtNgayHetHan.DropDownCalendar.Name = "";
            this.dtNgayHetHan.Location = new System.Drawing.Point(87, 119);
            this.dtNgayHetHan.Name = "dtNgayHetHan";
            this.dtNgayHetHan.ShowUpDown = true;
            this.dtNgayHetHan.Size = new System.Drawing.Size(106, 21);
            this.dtNgayHetHan.TabIndex = 14;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(9, 253);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(28, 15);
            this.label7.TabIndex = 13;
            this.label7.Text = "&VAT";
            // 
            // txtVAT
            // 
            this.txtVAT.Location = new System.Drawing.Point(87, 253);
            this.txtVAT.Name = "txtVAT";
            this.txtVAT.Numeric = true;
            this.txtVAT.Size = new System.Drawing.Size(100, 21);
            this.txtVAT.TabIndex = 12;
            this.txtVAT.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 179);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 15);
            this.label6.TabIndex = 11;
            this.label6.Text = "&Số lượng";
            // 
            // txtSoLuong
            // 
            this.txtSoLuong.Location = new System.Drawing.Point(87, 177);
            this.txtSoLuong.Maximum = 90000000;
            this.txtSoLuong.Name = "txtSoLuong";
            this.txtSoLuong.Size = new System.Drawing.Size(100, 21);
            this.txtSoLuong.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 201);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "&Giá nhập";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(206, 180);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "&Giá bán";
            // 
            // txtGiaBan
            // 
            this.txtGiaBan.Location = new System.Drawing.Point(278, 177);
            this.txtGiaBan.Name = "txtGiaBan";
            this.txtGiaBan.Numeric = true;
            this.txtGiaBan.Size = new System.Drawing.Size(134, 21);
            this.txtGiaBan.TabIndex = 7;
            this.txtGiaBan.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
            // 
            // txtGiaNhap
            // 
            this.txtGiaNhap.Location = new System.Drawing.Point(87, 201);
            this.txtGiaNhap.Name = "txtGiaNhap";
            this.txtGiaNhap.Numeric = true;
            this.txtGiaNhap.Size = new System.Drawing.Size(100, 21);
            this.txtGiaNhap.TabIndex = 6;
            this.txtGiaNhap.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(4, 152);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "&Kho thuốc";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "&Tên thuốc";
            // 
            // txtTenThuoc
            // 
            this.txtTenThuoc.Location = new System.Drawing.Point(87, 61);
            this.txtTenThuoc.Name = "txtTenThuoc";
            this.txtTenThuoc.Size = new System.Drawing.Size(325, 21);
            this.txtTenThuoc.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "&ID thuốc";
            // 
            // txtID_Thuoc
            // 
            this.txtID_Thuoc.Enabled = false;
            this.txtID_Thuoc.Location = new System.Drawing.Point(87, 34);
            this.txtID_Thuoc.Name = "txtID_Thuoc";
            this.txtID_Thuoc.Size = new System.Drawing.Size(100, 21);
            this.txtID_Thuoc.TabIndex = 0;
            // 
            // cmdExit
            // 
            this.cmdExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExit.Location = new System.Drawing.Point(210, 326);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(109, 32);
            this.cmdExit.TabIndex = 1;
            this.cmdExit.Text = "&Thoát Form";
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSave.Location = new System.Drawing.Point(94, 326);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(110, 32);
            this.cmdSave.TabIndex = 2;
            this.cmdSave.Text = "&Lưu lại";
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // txtnhacungcap
            // 
            this.txtnhacungcap._backcolor = System.Drawing.SystemColors.Control;
            this.txtnhacungcap._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnhacungcap._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtnhacungcap.AddValues = true;
            this.txtnhacungcap.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtnhacungcap.AutoCompleteList")));
            this.txtnhacungcap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnhacungcap.CaseSensitive = false;
            this.txtnhacungcap.CompareNoID = true;
            this.txtnhacungcap.DefaultCode = "-1";
            this.txtnhacungcap.DefaultID = "-1";
            this.txtnhacungcap.Drug_ID = null;
            this.txtnhacungcap.ExtraWidth = 0;
            this.txtnhacungcap.FillValueAfterSelect = false;
            this.txtnhacungcap.LOAI_DANHMUC = "NHACUNGCAP";
            this.txtnhacungcap.Location = new System.Drawing.Point(87, 88);
            this.txtnhacungcap.MaxHeight = 300;
            this.txtnhacungcap.MinTypedCharacters = 2;
            this.txtnhacungcap.MyCode = "-1";
            this.txtnhacungcap.MyID = "-1";
            this.txtnhacungcap.Name = "txtnhacungcap";
            this.txtnhacungcap.RaiseEvent = false;
            this.txtnhacungcap.RaiseEventEnter = false;
            this.txtnhacungcap.RaiseEventEnterWhenEmpty = false;
            this.txtnhacungcap.SelectedIndex = -1;
            this.txtnhacungcap.Size = new System.Drawing.Size(325, 21);
            this.txtnhacungcap.splitChar = '@';
            this.txtnhacungcap.splitCharIDAndCode = '#';
            this.txtnhacungcap.TabIndex = 32;
            this.txtnhacungcap.TakeCode = false;
            this.txtnhacungcap.txtMyCode = null;
            this.txtnhacungcap.txtMyCode_Edit = null;
            this.txtnhacungcap.txtMyID = null;
            this.txtnhacungcap.txtMyID_Edit = null;
            this.txtnhacungcap.txtMyName = null;
            this.txtnhacungcap.txtMyName_Edit = null;
            this.txtnhacungcap.txtNext = null;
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
            this.txtKhonhap.Location = new System.Drawing.Point(87, 149);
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
            this.txtKhonhap.Size = new System.Drawing.Size(324, 21);
            this.txtKhonhap.splitChar = '@';
            this.txtKhonhap.splitCharIDAndCode = '#';
            this.txtKhonhap.TabIndex = 33;
            this.txtKhonhap.TakeCode = false;
            this.txtKhonhap.txtMyCode = null;
            this.txtKhonhap.txtMyCode_Edit = null;
            this.txtKhonhap.txtMyID = null;
            this.txtKhonhap.txtMyID_Edit = null;
            this.txtKhonhap.txtMyName = null;
            this.txtKhonhap.txtMyName_Edit = null;
            this.txtKhonhap.txtNext = null;
            // 
            // frm_AddUpdateSoTon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(442, 370);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.uiGroupBox1);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_AddUpdateSoTon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cập nhập số lượng tồn";
            this.Load += new System.EventHandler(this.frm_AddUpdateSoTon_Load);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private System.Windows.Forms.Label label1;
        internal Janus.Windows.GridEX.EditControls.EditBox txtID_Thuoc;
        private System.Windows.Forms.Label label2;
        internal Janus.Windows.GridEX.EditControls.EditBox txtTenThuoc;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private Janus.Windows.GridEX.EditControls.MaskedEditBox txtGiaBan;
        private Janus.Windows.GridEX.EditControls.MaskedEditBox txtGiaNhap;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private Janus.Windows.GridEX.EditControls.MaskedEditBox txtVAT;
        private System.Windows.Forms.Label label8;
        private Janus.Windows.CalendarCombo.CalendarCombo dtNgayHetHan;
        private System.Windows.Forms.Label label9;
        internal Janus.Windows.GridEX.EditControls.EditBox txtid_thuockho;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        internal Janus.Windows.GridEX.EditControls.EditBox txtsodangky;
        internal Janus.Windows.GridEX.EditControls.EditBox txtsolo;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        internal Janus.Windows.GridEX.EditControls.EditBox txtttthau;
        private System.Windows.Forms.Label label16;
        private Janus.Windows.GridEX.EditControls.MaskedEditBox txtgiabhyt;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private Janus.Windows.GridEX.EditControls.MaskedEditBox txtphuthutt;
        private Janus.Windows.GridEX.EditControls.MaskedEditBox txtphuthudt;
        private Janus.Windows.GridEX.EditControls.IntegerUpDown txtSoLuong;
        private AutoCompleteTextbox_Danhmucchung txtnhacungcap;
        private AutoCompleteTextbox txtKhonhap;
    }
}