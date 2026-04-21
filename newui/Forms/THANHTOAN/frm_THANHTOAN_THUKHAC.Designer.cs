namespace VNS.HIS.UI.Forms.THANHTOAN
{
    partial class frm_THANHTOAN_THUKHAC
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
            Janus.Windows.GridEX.GridEXLayout grdDanhSach_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_THANHTOAN_THUKHAC));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtPatient_Code = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtnhanvien = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtPatientName = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtlydothu = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txtTongChiPhi = new MaskedTextBox.MaskedTextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.dtPaymentDate = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.cmdThutien = new Janus.Windows.EditControls.UIButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.grdDanhSach = new Janus.Windows.GridEX.GridEX();
            this.cmdThoat = new Janus.Windows.EditControls.UIButton();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdDanhSach)).BeginInit();
            this.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBox2);
            this.splitContainer1.Size = new System.Drawing.Size(928, 432);
            this.splitContainer1.SplitterDistance = 234;
            this.splitContainer1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label19);
            this.groupBox1.Controls.Add(this.txtPatient_Code);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtnhanvien);
            this.groupBox1.Controls.Add(this.label20);
            this.groupBox1.Controls.Add(this.txtPatientName);
            this.groupBox1.Controls.Add(this.cmdThoat);
            this.groupBox1.Controls.Add(this.txtlydothu);
            this.groupBox1.Controls.Add(this.txtTongChiPhi);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.dtPaymentDate);
            this.groupBox1.Controls.Add(this.cmdThutien);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("Arial", 9F);
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(928, 234);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Nhập thông tin thu khác";
            // 
            // label19
            // 
            this.label19.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(97, 37);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(98, 24);
            this.label19.TabIndex = 385;
            this.label19.Text = "Mã lần khám:";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPatient_Code
            // 
            this.txtPatient_Code.BackColor = System.Drawing.Color.Honeydew;
            this.txtPatient_Code.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
            this.txtPatient_Code.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txtPatient_Code.Location = new System.Drawing.Point(201, 37);
            this.txtPatient_Code.Name = "txtPatient_Code";
            this.txtPatient_Code.ReadOnly = true;
            this.txtPatient_Code.Size = new System.Drawing.Size(168, 26);
            this.txtPatient_Code.TabIndex = 386;
            this.txtPatient_Code.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtPatient_Code.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(390, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 24);
            this.label2.TabIndex = 383;
            this.label2.Text = "Nhân viên:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtnhanvien
            // 
            this.txtnhanvien.BackColor = System.Drawing.Color.White;
            this.txtnhanvien.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
            this.txtnhanvien.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnhanvien.Location = new System.Drawing.Point(492, 135);
            this.txtnhanvien.Name = "txtnhanvien";
            this.txtnhanvien.ReadOnly = true;
            this.txtnhanvien.Size = new System.Drawing.Size(347, 24);
            this.txtnhanvien.TabIndex = 384;
            this.txtnhanvien.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near;
            this.txtnhanvien.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label20
            // 
            this.label20.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(390, 70);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(98, 24);
            this.label20.TabIndex = 381;
            this.label20.Text = "Tên bệnh nhân:";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPatientName
            // 
            this.txtPatientName.BackColor = System.Drawing.Color.White;
            this.txtPatientName.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
            this.txtPatientName.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientName.Location = new System.Drawing.Point(492, 69);
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.ReadOnly = true;
            this.txtPatientName.Size = new System.Drawing.Size(347, 24);
            this.txtPatientName.TabIndex = 382;
            this.txtPatientName.TextAlignment = Janus.Windows.GridEX.TextAlignment.Near;
            this.txtPatientName.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // txtlydothu
            // 
            this.txtlydothu._backcolor = System.Drawing.SystemColors.Control;
            this.txtlydothu._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtlydothu._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtlydothu.AddValues = true;
            this.txtlydothu.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtlydothu.AutoCompleteList")));
            this.txtlydothu.CaseSensitive = false;
            this.txtlydothu.CompareNoID = true;
            this.txtlydothu.DefaultCode = "-1";
            this.txtlydothu.DefaultID = "-1";
            this.txtlydothu.Drug_ID = null;
            this.txtlydothu.ExtraWidth = 0;
            this.txtlydothu.FillValueAfterSelect = false;
            this.txtlydothu.Font = new System.Drawing.Font("Arial", 12F);
            this.txtlydothu.LOAI_DANHMUC = "THUKHAC_LYDO";
            this.txtlydothu.Location = new System.Drawing.Point(201, 99);
            this.txtlydothu.MaxHeight = -1;
            this.txtlydothu.MinTypedCharacters = 2;
            this.txtlydothu.MyCode = "-1";
            this.txtlydothu.MyID = "-1";
            this.txtlydothu.Name = "txtlydothu";
            this.txtlydothu.RaiseEvent = false;
            this.txtlydothu.RaiseEventEnter = false;
            this.txtlydothu.RaiseEventEnterWhenEmpty = false;
            this.txtlydothu.SelectedIndex = -1;
            this.txtlydothu.Size = new System.Drawing.Size(638, 26);
            this.txtlydothu.splitChar = '@';
            this.txtlydothu.splitCharIDAndCode = '#';
            this.txtlydothu.TabIndex = 379;
            this.txtlydothu.TakeCode = false;
            this.txtlydothu.txtMyCode = null;
            this.txtlydothu.txtMyCode_Edit = null;
            this.txtlydothu.txtMyID = null;
            this.txtlydothu.txtMyID_Edit = null;
            this.txtlydothu.txtMyName = null;
            this.txtlydothu.txtMyName_Edit = null;
            this.txtlydothu.txtNext = null;
            this.txtlydothu._OnEnterMe += new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung.OnEnterMe(this.txtlydothu__OnEnterMe);
            // 
            // txtTongChiPhi
            // 
            this.txtTongChiPhi.BackColor = System.Drawing.Color.LemonChiffon;
            this.txtTongChiPhi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTongChiPhi.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.txtTongChiPhi.Location = new System.Drawing.Point(201, 130);
            this.txtTongChiPhi.Masked = MaskedTextBox.Mask.Digit;
            this.txtTongChiPhi.Name = "txtTongChiPhi";
            this.txtTongChiPhi.Size = new System.Drawing.Size(168, 29);
            this.txtTongChiPhi.TabIndex = 4;
            this.txtTongChiPhi.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTongChiPhi.TextChanged += new System.EventHandler(this.txtTongChiPhi_TextChanged);
            this.txtTongChiPhi.Leave += new System.EventHandler(this.txtTongChiPhi_Leave);
            // 
            // label12
            // 
            this.label12.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label12.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(16, 71);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(179, 24);
            this.label12.TabIndex = 371;
            this.label12.Text = "Ngày thanh toán:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtPaymentDate
            // 
            this.dtPaymentDate.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dtPaymentDate.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtPaymentDate.DropDownCalendar.FirstMonth = new System.DateTime(2014, 4, 1, 0, 0, 0, 0);
            this.dtPaymentDate.DropDownCalendar.Name = "";
            this.dtPaymentDate.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            this.dtPaymentDate.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtPaymentDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.dtPaymentDate.Location = new System.Drawing.Point(201, 71);
            this.dtPaymentDate.Name = "dtPaymentDate";
            this.dtPaymentDate.ShowUpDown = true;
            this.dtPaymentDate.Size = new System.Drawing.Size(168, 22);
            this.dtPaymentDate.TabIndex = 372;
            this.dtPaymentDate.Value = new System.DateTime(2013, 6, 19, 0, 0, 0, 0);
            this.dtPaymentDate.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            // 
            // cmdThutien
            // 
            this.cmdThutien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdThutien.ButtonStyle = Janus.Windows.EditControls.ButtonStyle.Button;
            this.cmdThutien.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdThutien.Image = ((System.Drawing.Image)(resources.GetObject("cmdThutien.Image")));
            this.cmdThutien.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdThutien.Location = new System.Drawing.Point(267, 175);
            this.cmdThutien.Name = "cmdThutien";
            this.cmdThutien.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
            this.cmdThutien.Office2007CustomColor = System.Drawing.Color.Red;
            this.cmdThutien.Size = new System.Drawing.Size(167, 35);
            this.cmdThutien.TabIndex = 6;
            this.cmdThutien.Text = "&Thu tiền";
            this.cmdThutien.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdThutien.Click += new System.EventHandler(this.cmdThutien_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(16, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 24);
            this.label1.TabIndex = 340;
            this.label1.Text = "Lý do thu:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Blue;
            this.label8.Location = new System.Drawing.Point(76, 135);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(119, 24);
            this.label8.TabIndex = 338;
            this.label8.Text = "Số tiền thu(1):";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.grdDanhSach);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(928, 194);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Danh sách các lần thu";
            // 
            // grdDanhSach
            // 
            this.grdDanhSach.AlternatingColors = true;
            this.grdDanhSach.AlternatingRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.grdDanhSach.BackColor = System.Drawing.SystemColors.Control;
            grdDanhSach_DesignTimeLayout.LayoutString = resources.GetString("grdDanhSach_DesignTimeLayout.LayoutString");
            this.grdDanhSach.DesignTimeLayout = grdDanhSach_DesignTimeLayout;
            this.grdDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdDanhSach.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
            this.grdDanhSach.Font = new System.Drawing.Font("Arial", 9F);
            this.grdDanhSach.GroupByBoxFormatStyle.BackColor = System.Drawing.SystemColors.Control;
            this.grdDanhSach.GroupByBoxFormatStyle.BackColorGradient = System.Drawing.SystemColors.Control;
            this.grdDanhSach.GroupByBoxVisible = false;
            this.grdDanhSach.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdDanhSach.GroupRowFormatStyle.ForeColor = System.Drawing.Color.Navy;
            this.grdDanhSach.GroupTotalRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grdDanhSach.GroupTotals = Janus.Windows.GridEX.GroupTotals.Always;
            this.grdDanhSach.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdDanhSach.Location = new System.Drawing.Point(3, 16);
            this.grdDanhSach.Name = "grdDanhSach";
            this.grdDanhSach.RecordNavigator = true;
            this.grdDanhSach.RowFormatStyle.BackColor = System.Drawing.SystemColors.Control;
            this.grdDanhSach.RowHeaderContent = Janus.Windows.GridEX.RowHeaderContent.RowPosition;
            this.grdDanhSach.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdDanhSach.SelectedFormatStyle.BackColor = System.Drawing.SystemColors.Control;
            this.grdDanhSach.SelectedInactiveFormatStyle.BackColor = System.Drawing.SystemColors.Control;
            this.grdDanhSach.Size = new System.Drawing.Size(922, 175);
            this.grdDanhSach.TabIndex = 9;
            this.grdDanhSach.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdDanhSach.TotalRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grdDanhSach.TotalRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdDanhSach.TotalRowPosition = Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
            this.grdDanhSach.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            this.grdDanhSach.ColumnButtonClick += new Janus.Windows.GridEX.ColumnActionEventHandler(this.grdDanhSach_ColumnButtonClick);
            // 
            // cmdThoat
            // 
            this.cmdThoat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdThoat.ButtonStyle = Janus.Windows.EditControls.ButtonStyle.Button;
            this.cmdThoat.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdThoat.Image = ((System.Drawing.Image)(resources.GetObject("cmdThoat.Image")));
            this.cmdThoat.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdThoat.Location = new System.Drawing.Point(440, 175);
            this.cmdThoat.Name = "cmdThoat";
            this.cmdThoat.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
            this.cmdThoat.Office2007CustomColor = System.Drawing.Color.Red;
            this.cmdThoat.Size = new System.Drawing.Size(167, 35);
            this.cmdThoat.TabIndex = 380;
            this.cmdThoat.Text = "&Thoát";
            this.cmdThoat.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdThoat.Click += new System.EventHandler(this.cmdThoat_Click);
            // 
            // frm_THANHTOAN_THUKHAC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(928, 432);
            this.Controls.Add(this.splitContainer1);
            this.Name = "frm_THANHTOAN_THUKHAC";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thu khác";
            this.Load += new System.EventHandler(this.frm_THANHTOAN_THUKHAC_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdDanhSach)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private Janus.Windows.GridEX.GridEX grdDanhSach;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label1;
        private Janus.Windows.EditControls.UIButton cmdThutien;
        private System.Windows.Forms.Label label12;
        private Janus.Windows.CalendarCombo.CalendarCombo dtPaymentDate;
        private MaskedTextBox.MaskedTextBox txtTongChiPhi;
        private UCs.AutoCompleteTextbox_Danhmucchung txtlydothu;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label19;
        private Janus.Windows.GridEX.EditControls.EditBox txtnhanvien;
        public Janus.Windows.GridEX.EditControls.EditBox txtPatientName;
        public Janus.Windows.GridEX.EditControls.EditBox txtPatient_Code;
        private Janus.Windows.EditControls.UIButton cmdThoat;
    }
}