namespace VNS.HIS.UI.Forms.NGOAITRU
{
    partial class FrmLuaChonBacsyThuchien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLuaChonBacsyThuchien));
            Janus.Windows.GridEX.GridEXLayout grdChidinh_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dtpngaythuchien = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtnhanvien = new VNS.HIS.UCs.AutoCompleteTextbox();
            this.txtThongbao = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.label3 = new System.Windows.Forms.Label();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtnamsinh = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtgioitinh = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txthovaten = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtmathebhyt = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtidbenhnhan = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSoPhieu = new Janus.Windows.GridEX.EditControls.EditBox();
            this.grdChidinh = new Janus.Windows.GridEX.GridEX();
            this.ctxDelDrug = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuDelDrug = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdChidinh)).BeginInit();
            this.ctxDelDrug.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiStatusBar1
            // 
            this.uiStatusBar1.Font = new System.Drawing.Font("Arial", 9F);
            this.uiStatusBar1.Location = new System.Drawing.Point(0, 538);
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel1.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel1.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel1.Key = "";
            uiStatusBarPanel1.ProgressBarValue = 0;
            uiStatusBarPanel1.Text = "Crtl + S: Cập nhật";
            uiStatusBarPanel1.Width = 111;
            uiStatusBarPanel2.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel2.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel2.Key = "";
            uiStatusBarPanel2.ProgressBarValue = 0;
            uiStatusBarPanel2.Text = "ESC: Thoát";
            uiStatusBarPanel2.Width = 77;
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel1,
            uiStatusBarPanel2});
            this.uiStatusBar1.Size = new System.Drawing.Size(1071, 23);
            this.uiStatusBar1.TabIndex = 1;
            this.uiStatusBar1.TabStop = false;
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.panel1);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiGroupBox1.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Size = new System.Drawing.Size(1071, 538);
            this.uiGroupBox1.TabIndex = 2;
            this.uiGroupBox1.Text = "Danh sách chỉ định";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 17);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1065, 518);
            this.panel1.TabIndex = 257;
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
            this.splitContainer1.Panel1.Controls.Add(this.dtpngaythuchien);
            this.splitContainer1.Panel1.Controls.Add(this.label6);
            this.splitContainer1.Panel1.Controls.Add(this.label9);
            this.splitContainer1.Panel1.Controls.Add(this.label5);
            this.splitContainer1.Panel1.Controls.Add(this.txtnhanvien);
            this.splitContainer1.Panel1.Controls.Add(this.txtThongbao);
            this.splitContainer1.Panel1.Controls.Add(this.label4);
            this.splitContainer1.Panel1.Controls.Add(this.cmdExit);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.cmdSave);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.label7);
            this.splitContainer1.Panel1.Controls.Add(this.txtnamsinh);
            this.splitContainer1.Panel1.Controls.Add(this.txtgioitinh);
            this.splitContainer1.Panel1.Controls.Add(this.txthovaten);
            this.splitContainer1.Panel1.Controls.Add(this.txtmathebhyt);
            this.splitContainer1.Panel1.Controls.Add(this.txtidbenhnhan);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.txtSoPhieu);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.grdChidinh);
            this.splitContainer1.Size = new System.Drawing.Size(1065, 518);
            this.splitContainer1.SplitterDistance = 142;
            this.splitContainer1.TabIndex = 0;
            // 
            // dtpngaythuchien
            // 
            this.dtpngaythuchien.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpngaythuchien.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtpngaythuchien.DropDownCalendar.Name = "";
            this.dtpngaythuchien.DropDownCalendar.Visible = false;
            this.dtpngaythuchien.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            this.dtpngaythuchien.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpngaythuchien.Location = new System.Drawing.Point(104, 94);
            this.dtpngaythuchien.Name = "dtpngaythuchien";
            this.dtpngaythuchien.ShowUpDown = true;
            this.dtpngaythuchien.Size = new System.Drawing.Size(146, 21);
            this.dtpngaythuchien.TabIndex = 531;
            this.dtpngaythuchien.Value = new System.DateTime(2014, 5, 11, 0, 0, 0, 0);
            this.dtpngaythuchien.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(470, 45);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 15);
            this.label6.TabIndex = 24;
            this.label6.Text = "Năm sinh:";
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label9.Location = new System.Drawing.Point(6, 93);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(94, 17);
            this.label9.TabIndex = 532;
            this.label9.Text = "Ngày thực hiện:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(355, 45);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 15);
            this.label5.TabIndex = 23;
            this.label5.Text = "Giới tính:";
            // 
            // txtnhanvien
            // 
            this.txtnhanvien._backcolor = System.Drawing.Color.WhiteSmoke;
            this.txtnhanvien._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnhanvien._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtnhanvien.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtnhanvien.AutoCompleteList")));
            this.txtnhanvien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnhanvien.CaseSensitive = false;
            this.txtnhanvien.CompareNoID = true;
            this.txtnhanvien.DefaultCode = "-1";
            this.txtnhanvien.DefaultID = "-1";
            this.txtnhanvien.Drug_ID = null;
            this.txtnhanvien.ExtraWidth = 0;
            this.txtnhanvien.FillValueAfterSelect = false;
            this.txtnhanvien.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnhanvien.Location = new System.Drawing.Point(104, 69);
            this.txtnhanvien.MaxHeight = 289;
            this.txtnhanvien.MinTypedCharacters = 2;
            this.txtnhanvien.MyCode = "-1";
            this.txtnhanvien.MyID = "-1";
            this.txtnhanvien.MyText = "";
            this.txtnhanvien.Name = "txtnhanvien";
            this.txtnhanvien.RaiseEvent = true;
            this.txtnhanvien.RaiseEventEnter = true;
            this.txtnhanvien.RaiseEventEnterWhenEmpty = true;
            this.txtnhanvien.SelectedIndex = -1;
            this.txtnhanvien.Size = new System.Drawing.Size(560, 21);
            this.txtnhanvien.splitChar = '@';
            this.txtnhanvien.splitCharIDAndCode = '#';
            this.txtnhanvien.TabIndex = 29;
            this.txtnhanvien.TabStop = false;
            this.txtnhanvien.TakeCode = false;
            this.txtnhanvien.txtMyCode = null;
            this.txtnhanvien.txtMyCode_Edit = null;
            this.txtnhanvien.txtMyID = null;
            this.txtnhanvien.txtMyID_Edit = null;
            this.txtnhanvien.txtMyName = null;
            this.txtnhanvien.txtMyName_Edit = null;
            this.txtnhanvien.txtNext = null;
            // 
            // txtThongbao
            // 
            this.txtThongbao.BackColor = System.Drawing.Color.White;
            this.txtThongbao.Enabled = false;
            this.txtThongbao.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtThongbao.Location = new System.Drawing.Point(256, 93);
            this.txtThongbao.Name = "txtThongbao";
            this.txtThongbao.ReadOnly = true;
            this.txtThongbao.Size = new System.Drawing.Size(408, 23);
            this.txtThongbao.TabIndex = 28;
            this.txtThongbao.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtThongbao.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(39, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 15);
            this.label4.TabIndex = 22;
            this.label4.Text = "Họ và tên:";
            // 
            // cmdExit
            // 
            this.cmdExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdExit.Font = new System.Drawing.Font("Arial", 9F);
            this.cmdExit.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdExit.Location = new System.Drawing.Point(686, 70);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(100, 30);
            this.cmdExit.TabIndex = 27;
            this.cmdExit.Text = "Thoát";
            this.cmdExit.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
            this.cmdExit.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(364, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 15);
            this.label3.TabIndex = 21;
            this.label3.Text = "Số thẻ:";
            // 
            // cmdSave
            // 
            this.cmdSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdSave.Font = new System.Drawing.Font("Arial", 9F);
            this.cmdSave.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdSave.Location = new System.Drawing.Point(686, 30);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(100, 30);
            this.cmdSave.TabIndex = 26;
            this.cmdSave.Text = "Lưu kết quả";
            this.cmdSave.ToolTipText = "Bạn nhấn nút in phiếu để thực hiện in phiếu xét nghiệm cho bệnh nhân";
            this.cmdSave.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(207, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 15);
            this.label2.TabIndex = 20;
            this.label2.Text = "ID BN:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(1, 71);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(99, 15);
            this.label7.TabIndex = 23;
            this.label7.Text = "Người thực hiện:";
            // 
            // txtnamsinh
            // 
            this.txtnamsinh.Location = new System.Drawing.Point(534, 42);
            this.txtnamsinh.Name = "txtnamsinh";
            this.txtnamsinh.ReadOnly = true;
            this.txtnamsinh.Size = new System.Drawing.Size(130, 21);
            this.txtnamsinh.TabIndex = 19;
            this.txtnamsinh.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txtgioitinh
            // 
            this.txtgioitinh.Location = new System.Drawing.Point(413, 42);
            this.txtgioitinh.Name = "txtgioitinh";
            this.txtgioitinh.ReadOnly = true;
            this.txtgioitinh.Size = new System.Drawing.Size(57, 21);
            this.txtgioitinh.TabIndex = 18;
            this.txtgioitinh.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txthovaten
            // 
            this.txthovaten.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.txthovaten.Location = new System.Drawing.Point(104, 42);
            this.txthovaten.Name = "txthovaten";
            this.txthovaten.ReadOnly = true;
            this.txthovaten.Size = new System.Drawing.Size(249, 21);
            this.txthovaten.TabIndex = 17;
            this.txthovaten.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txtmathebhyt
            // 
            this.txtmathebhyt.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.txtmathebhyt.Location = new System.Drawing.Point(413, 15);
            this.txtmathebhyt.Name = "txtmathebhyt";
            this.txtmathebhyt.ReadOnly = true;
            this.txtmathebhyt.Size = new System.Drawing.Size(251, 21);
            this.txtmathebhyt.TabIndex = 16;
            this.txtmathebhyt.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txtidbenhnhan
            // 
            this.txtidbenhnhan.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.txtidbenhnhan.Location = new System.Drawing.Point(259, 15);
            this.txtidbenhnhan.Name = "txtidbenhnhan";
            this.txtidbenhnhan.ReadOnly = true;
            this.txtidbenhnhan.Size = new System.Drawing.Size(94, 21);
            this.txtidbenhnhan.TabIndex = 15;
            this.txtidbenhnhan.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(56, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 15);
            this.label1.TabIndex = 11;
            this.label1.Text = "Mã LK:";
            // 
            // txtSoPhieu
            // 
            this.txtSoPhieu.BackColor = System.Drawing.Color.LemonChiffon;
            this.txtSoPhieu.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoPhieu.Location = new System.Drawing.Point(105, 14);
            this.txtSoPhieu.Name = "txtSoPhieu";
            this.txtSoPhieu.Size = new System.Drawing.Size(96, 23);
            this.txtSoPhieu.TabIndex = 10;
            this.txtSoPhieu.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtSoPhieu.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            this.txtSoPhieu.TextChanged += new System.EventHandler(this.txtSoPhieu_TextChanged);
            this.txtSoPhieu.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSoPhieu_KeyDown);
            // 
            // grdChidinh
            // 
            this.grdChidinh.AlternatingColors = true;
            this.grdChidinh.ContextMenuStrip = this.ctxDelDrug;
            grdChidinh_DesignTimeLayout.LayoutString = resources.GetString("grdChidinh_DesignTimeLayout.LayoutString");
            this.grdChidinh.DesignTimeLayout = grdChidinh_DesignTimeLayout;
            this.grdChidinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdChidinh.DynamicFiltering = true;
            this.grdChidinh.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
            this.grdChidinh.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdChidinh.FilterRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grdChidinh.Font = new System.Drawing.Font("Arial", 10F);
            this.grdChidinh.GroupByBoxVisible = false;
            this.grdChidinh.GroupRowFormatStyle.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.grdChidinh.GroupRowFormatStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.grdChidinh.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdChidinh.Location = new System.Drawing.Point(0, 0);
            this.grdChidinh.Name = "grdChidinh";
            this.grdChidinh.RowFormatStyle.BackColor = System.Drawing.SystemColors.Control;
            this.grdChidinh.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdChidinh.SelectedFormatStyle.BackColor = System.Drawing.SystemColors.Control;
            this.grdChidinh.SelectedInactiveFormatStyle.BackColor = System.Drawing.SystemColors.Control;
            this.grdChidinh.Size = new System.Drawing.Size(1065, 372);
            this.grdChidinh.TabIndex = 256;
            this.grdChidinh.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
            this.grdChidinh.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdChidinh.TotalRowFormatStyle.BackColor = System.Drawing.SystemColors.Info;
            this.grdChidinh.TotalRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdChidinh.TotalRowFormatStyle.ForeColor = System.Drawing.Color.Black;
            this.grdChidinh.TotalRowPosition = Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
            this.grdChidinh.UseGroupRowSelector = true;
            this.grdChidinh.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // ctxDelDrug
            // 
            this.ctxDelDrug.Font = new System.Drawing.Font("Arial", 9F);
            this.ctxDelDrug.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDelDrug});
            this.ctxDelDrug.Name = "ctxDelDrug";
            this.ctxDelDrug.Size = new System.Drawing.Size(194, 26);
            this.ctxDelDrug.Opening += new System.ComponentModel.CancelEventHandler(this.ctxDelDrug_Opening);
            // 
            // mnuDelDrug
            // 
            this.mnuDelDrug.Name = "mnuDelDrug";
            this.mnuDelDrug.Size = new System.Drawing.Size(193, 22);
            this.mnuDelDrug.Text = "Hủy xác nhận chỉ định";
            // 
            // FrmLuaChonBacsyThuchien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1071, 561);
            this.Controls.Add(this.uiGroupBox1);
            this.Controls.Add(this.uiStatusBar1);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.KeyPreview = true;
            this.Name = "FrmLuaChonBacsyThuchien";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cập nhật người thực hiện";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmLuaChonBacsyThuchien_FormClosed);
            this.Load += new System.EventHandler(this.FrmLuaChonBacsyThuchien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
            this.uiGroupBox1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdChidinh)).EndInit();
            this.ctxDelDrug.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private Janus.Windows.CalendarCombo.CalendarCombo dtpngaythuchien;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label5;
        private UCs.AutoCompleteTextbox txtnhanvien;
        private Janus.Windows.GridEX.EditControls.EditBox txtThongbao;
        private System.Windows.Forms.Label label4;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private System.Windows.Forms.Label label3;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private Janus.Windows.GridEX.EditControls.EditBox txtnamsinh;
        private Janus.Windows.GridEX.EditControls.EditBox txtgioitinh;
        private Janus.Windows.GridEX.EditControls.EditBox txthovaten;
        private Janus.Windows.GridEX.EditControls.EditBox txtmathebhyt;
        private Janus.Windows.GridEX.EditControls.EditBox txtidbenhnhan;
        private System.Windows.Forms.Label label1;
        public Janus.Windows.GridEX.EditControls.EditBox txtSoPhieu;
        private Janus.Windows.GridEX.GridEX grdChidinh;
        private System.Windows.Forms.ContextMenuStrip ctxDelDrug;
        private System.Windows.Forms.ToolStripMenuItem mnuDelDrug;
    }
}