namespace VNS.HIS.UI.Forms.NghiepVu
{
    partial class Frm_KCB_QuanLyBenhNhan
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
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel5 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel6 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel7 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel8 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.GridEX.GridEXLayout grdList_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_KCB_QuanLyBenhNhan));
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.txttenbenhnhan = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtma_dtri = new Janus.Windows.GridEX.EditControls.EditBox();
            this.dtpdenngay = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.dtptungay = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.cmdTimkiem = new Janus.Windows.EditControls.UIButton();
            this.cmdXoa = new Janus.Windows.EditControls.UIButton();
            this.cmdSua = new Janus.Windows.EditControls.UIButton();
            this.cmdThemMoi = new Janus.Windows.EditControls.UIButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.uiGroupBox2 = new Janus.Windows.EditControls.UIGroupBox();
            this.grdList = new Janus.Windows.GridEX.GridEX();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).BeginInit();
            this.uiGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdList)).BeginInit();
            this.SuspendLayout();
            // 
            // uiStatusBar1
            // 
            this.uiStatusBar1.Font = new System.Drawing.Font("Arial", 9.75F);
            this.uiStatusBar1.Location = new System.Drawing.Point(0, 659);
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel5.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel5.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel5.Key = "";
            uiStatusBarPanel5.ProgressBarValue = 0;
            uiStatusBarPanel5.Text = "Ctrl+N: thêm mới";
            uiStatusBarPanel5.Width = 117;
            uiStatusBarPanel6.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel6.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel6.Key = "";
            uiStatusBarPanel6.ProgressBarValue = 0;
            uiStatusBarPanel6.Text = "Ctrl+E: sửa thông tin ";
            uiStatusBarPanel6.Width = 142;
            uiStatusBarPanel7.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel7.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel7.Key = "";
            uiStatusBarPanel7.ProgressBarValue = 0;
            uiStatusBarPanel7.Text = "Ctrl+D: xóa thông tin ";
            uiStatusBarPanel7.Width = 140;
            uiStatusBarPanel8.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel8.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel8.Key = "";
            uiStatusBarPanel8.ProgressBarValue = 0;
            uiStatusBarPanel8.Text = "Esc:Thoát Form hiện tại";
            uiStatusBarPanel8.Width = 155;
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel5,
            uiStatusBarPanel6,
            uiStatusBarPanel7,
            uiStatusBarPanel8});
            this.uiStatusBar1.Size = new System.Drawing.Size(1289, 23);
            this.uiStatusBar1.TabIndex = 7;
            this.uiStatusBar1.VisualStyle = Janus.Windows.UI.VisualStyle.OfficeXP;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1289, 659);
            this.panel1.TabIndex = 8;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1289, 659);
            this.splitContainer1.SplitterDistance = 358;
            this.splitContainer1.TabIndex = 0;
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
            this.splitContainer2.Panel1.Controls.Add(this.uiGroupBox1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.uiGroupBox2);
            this.splitContainer2.Size = new System.Drawing.Size(358, 659);
            this.splitContainer2.SplitterDistance = 189;
            this.splitContainer2.SplitterWidth = 1;
            this.splitContainer2.TabIndex = 0;
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.txttenbenhnhan);
            this.uiGroupBox1.Controls.Add(this.txtma_dtri);
            this.uiGroupBox1.Controls.Add(this.dtpdenngay);
            this.uiGroupBox1.Controls.Add(this.dtptungay);
            this.uiGroupBox1.Controls.Add(this.cmdTimkiem);
            this.uiGroupBox1.Controls.Add(this.cmdXoa);
            this.uiGroupBox1.Controls.Add(this.cmdSua);
            this.uiGroupBox1.Controls.Add(this.cmdThemMoi);
            this.uiGroupBox1.Controls.Add(this.label4);
            this.uiGroupBox1.Controls.Add(this.label3);
            this.uiGroupBox1.Controls.Add(this.label2);
            this.uiGroupBox1.Controls.Add(this.label1);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiGroupBox1.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Size = new System.Drawing.Size(358, 189);
            this.uiGroupBox1.TabIndex = 0;
            this.uiGroupBox1.Text = "Thông tin tìm kiếm";
            this.uiGroupBox1.VisualStyle = Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
            // 
            // txttenbenhnhan
            // 
            this.txttenbenhnhan.BackColor = System.Drawing.Color.LightYellow;
            this.txttenbenhnhan.ButtonFont = new System.Drawing.Font("Arial", 14F);
            this.txttenbenhnhan.Font = new System.Drawing.Font("Arial", 15F);
            this.txttenbenhnhan.Location = new System.Drawing.Point(97, 112);
            this.txttenbenhnhan.Name = "txttenbenhnhan";
            this.txttenbenhnhan.Size = new System.Drawing.Size(242, 30);
            this.txttenbenhnhan.TabIndex = 1665;
            this.txttenbenhnhan.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // txtma_dtri
            // 
            this.txtma_dtri.BackColor = System.Drawing.Color.LightYellow;
            this.txtma_dtri.ButtonFont = new System.Drawing.Font("Arial", 14F);
            this.txtma_dtri.Font = new System.Drawing.Font("Arial", 15F);
            this.txtma_dtri.Location = new System.Drawing.Point(97, 76);
            this.txtma_dtri.Name = "txtma_dtri";
            this.txtma_dtri.Size = new System.Drawing.Size(242, 30);
            this.txtma_dtri.TabIndex = 1664;
            this.txtma_dtri.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // dtpdenngay
            // 
            this.dtpdenngay.CustomFormat = "dd/MM/yyyy";
            this.dtpdenngay.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtpdenngay.DropDownCalendar.Name = "";
            this.dtpdenngay.DropDownCalendar.Visible = false;
            this.dtpdenngay.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
            this.dtpdenngay.Font = new System.Drawing.Font("Arial", 10F);
            this.dtpdenngay.Location = new System.Drawing.Point(97, 47);
            this.dtpdenngay.Name = "dtpdenngay";
            this.dtpdenngay.ShowUpDown = true;
            this.dtpdenngay.Size = new System.Drawing.Size(113, 23);
            this.dtpdenngay.TabIndex = 1663;
            this.dtpdenngay.Value = new System.DateTime(2014, 9, 28, 0, 0, 0, 0);
            this.dtpdenngay.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
            // 
            // dtptungay
            // 
            this.dtptungay.CustomFormat = "dd/MM/yyyy";
            this.dtptungay.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtptungay.DropDownCalendar.Name = "";
            this.dtptungay.DropDownCalendar.Visible = false;
            this.dtptungay.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
            this.dtptungay.Font = new System.Drawing.Font("Arial", 10F);
            this.dtptungay.Location = new System.Drawing.Point(97, 20);
            this.dtptungay.Name = "dtptungay";
            this.dtptungay.ShowUpDown = true;
            this.dtptungay.Size = new System.Drawing.Size(113, 23);
            this.dtptungay.TabIndex = 1662;
            this.dtptungay.Value = new System.DateTime(2014, 9, 28, 0, 0, 0, 0);
            this.dtptungay.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2007;
            // 
            // cmdTimkiem
            // 
            this.cmdTimkiem.Location = new System.Drawing.Point(216, 20);
            this.cmdTimkiem.Name = "cmdTimkiem";
            this.cmdTimkiem.Size = new System.Drawing.Size(123, 49);
            this.cmdTimkiem.TabIndex = 3;
            this.cmdTimkiem.Text = "Tìm kiếm";
            this.cmdTimkiem.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.cmdTimkiem.Click += new System.EventHandler(this.cmdTimkiem_Click);
            // 
            // cmdXoa
            // 
            this.cmdXoa.Location = new System.Drawing.Point(237, 150);
            this.cmdXoa.Name = "cmdXoa";
            this.cmdXoa.Size = new System.Drawing.Size(102, 33);
            this.cmdXoa.TabIndex = 2;
            this.cmdXoa.Text = "Xóa";
            this.cmdXoa.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            // 
            // cmdSua
            // 
            this.cmdSua.Location = new System.Drawing.Point(129, 150);
            this.cmdSua.Name = "cmdSua";
            this.cmdSua.Size = new System.Drawing.Size(102, 33);
            this.cmdSua.TabIndex = 1;
            this.cmdSua.Text = "Sửa";
            this.cmdSua.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            // 
            // cmdThemMoi
            // 
            this.cmdThemMoi.Location = new System.Drawing.Point(21, 150);
            this.cmdThemMoi.Name = "cmdThemMoi";
            this.cmdThemMoi.Size = new System.Drawing.Size(102, 33);
            this.cmdThemMoi.TabIndex = 0;
            this.cmdThemMoi.Text = "Thêm mới";
            this.cmdThemMoi.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.cmdThemMoi.Click += new System.EventHandler(this.cmdThemMoi_Click);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial", 12F);
            this.label4.Location = new System.Drawing.Point(9, 117);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 20);
            this.label4.TabIndex = 1669;
            this.label4.Text = "Họ và tên:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Arial", 12F);
            this.label3.Location = new System.Drawing.Point(9, 81);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 20);
            this.label3.TabIndex = 1668;
            this.label3.Text = "Mã điều trị:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 12F);
            this.label2.Location = new System.Drawing.Point(9, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 20);
            this.label2.TabIndex = 1667;
            this.label2.Text = "Đến ngày:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 12F);
            this.label1.Location = new System.Drawing.Point(9, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 20);
            this.label1.TabIndex = 1666;
            this.label1.Text = "Từ ngày:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiGroupBox2
            // 
            this.uiGroupBox2.Controls.Add(this.grdList);
            this.uiGroupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiGroupBox2.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox2.Name = "uiGroupBox2";
            this.uiGroupBox2.Size = new System.Drawing.Size(358, 469);
            this.uiGroupBox2.TabIndex = 1;
            this.uiGroupBox2.Text = "Danh sách người bệnh";
            this.uiGroupBox2.VisualStyle = Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
            // 
            // grdList
            // 
            this.grdList.AlternatingColors = true;
            grdList_DesignTimeLayout.LayoutString = resources.GetString("grdList_DesignTimeLayout.LayoutString");
            this.grdList.DesignTimeLayout = grdList_DesignTimeLayout;
            this.grdList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdList.DynamicFiltering = true;
            this.grdList.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdList.FilterRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grdList.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdList.Font = new System.Drawing.Font("Arial", 10F);
            this.grdList.GroupByBoxVisible = false;
            this.grdList.GroupRowFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
            this.grdList.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdList.Location = new System.Drawing.Point(3, 17);
            this.grdList.Name = "grdList";
            this.grdList.RecordNavigator = true;
            this.grdList.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdList.Size = new System.Drawing.Size(352, 449);
            this.grdList.TabIndex = 14;
            this.grdList.UseGroupRowSelector = true;
            this.grdList.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2007;
            // 
            // Frm_KCB_QuanLyBenhNhan
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1289, 682);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.uiStatusBar1);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.KeyPreview = true;
            this.Name = "Frm_KCB_QuanLyBenhNhan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý bệnh nhân";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).EndInit();
            this.uiGroupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private Janus.Windows.GridEX.EditControls.EditBox txttenbenhnhan;
        private Janus.Windows.GridEX.EditControls.EditBox txtma_dtri;
        private Janus.Windows.CalendarCombo.CalendarCombo dtpdenngay;
        private Janus.Windows.CalendarCombo.CalendarCombo dtptungay;
        private Janus.Windows.EditControls.UIButton cmdTimkiem;
        private Janus.Windows.EditControls.UIButton cmdXoa;
        private Janus.Windows.EditControls.UIButton cmdSua;
        private Janus.Windows.EditControls.UIButton cmdThemMoi;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox2;
        private Janus.Windows.GridEX.GridEX grdList;


    }
}