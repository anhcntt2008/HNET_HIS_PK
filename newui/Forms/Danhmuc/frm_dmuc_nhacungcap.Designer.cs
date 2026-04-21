namespace VNS.HIS.UI.DANHMUC
{
    partial class frm_dmuc_nhacungcap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_dmuc_nhacungcap));
            Janus.Windows.GridEX.GridEXLayout grdlist_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.cmdThemMoi = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.cmdSua = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.cmdXoa = new System.Windows.Forms.ToolStripButton();
            this.cmdTimKiem = new System.Windows.Forms.ToolStripButton();
            this.cmdThoat = new System.Windows.Forms.ToolStripButton();
            this.uiGroupBox2 = new Janus.Windows.EditControls.UIGroupBox();
            this.grdlist = new Janus.Windows.GridEX.GridEX();
            this.toolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).BeginInit();
            this.uiGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdlist)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip
            // 
            this.toolStrip.BackColor = System.Drawing.SystemColors.Control;
            this.toolStrip.Font = new System.Drawing.Font("Arial", 9F);
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmdThemMoi,
            this.toolStripSeparator6,
            this.cmdSua,
            this.toolStripSeparator7,
            this.cmdXoa,
            this.cmdTimKiem,
            this.cmdThoat});
            this.toolStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(1052, 25);
            this.toolStrip.TabIndex = 7;
            this.toolStrip.Text = "toolStrip1";
            // 
            // cmdThemMoi
            // 
            this.cmdThemMoi.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cmdThemMoi.Image = ((System.Drawing.Image)(resources.GetObject("cmdThemMoi.Image")));
            this.cmdThemMoi.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmdThemMoi.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdThemMoi.Name = "cmdThemMoi";
            this.cmdThemMoi.Size = new System.Drawing.Size(82, 22);
            this.cmdThemMoi.Text = "&Thêm mới";
            this.cmdThemMoi.Click += new System.EventHandler(this.cmdThemMoi_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(6, 25);
            // 
            // cmdSua
            // 
            this.cmdSua.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cmdSua.Image = ((System.Drawing.Image)(resources.GetObject("cmdSua.Image")));
            this.cmdSua.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmdSua.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdSua.Name = "cmdSua";
            this.cmdSua.Size = new System.Drawing.Size(107, 22);
            this.cmdSua.Text = "&Sửa thông tin ";
            this.cmdSua.Click += new System.EventHandler(this.cmdSua_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(6, 25);
            // 
            // cmdXoa
            // 
            this.cmdXoa.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cmdXoa.Image = ((System.Drawing.Image)(resources.GetObject("cmdXoa.Image")));
            this.cmdXoa.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmdXoa.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdXoa.Name = "cmdXoa";
            this.cmdXoa.Size = new System.Drawing.Size(106, 22);
            this.cmdXoa.Text = "&Xóa thông tin ";
            this.cmdXoa.Click += new System.EventHandler(this.cmdXoa_Click);
            // 
            // cmdTimKiem
            // 
            this.cmdTimKiem.Image = ((System.Drawing.Image)(resources.GetObject("cmdTimKiem.Image")));
            this.cmdTimKiem.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdTimKiem.Name = "cmdTimKiem";
            this.cmdTimKiem.Size = new System.Drawing.Size(78, 22);
            this.cmdTimKiem.Text = "Tìm kiếm";
            this.cmdTimKiem.Click += new System.EventHandler(this.cmdTimKiem_Click);
            // 
            // cmdThoat
            // 
            this.cmdThoat.Image = ((System.Drawing.Image)(resources.GetObject("cmdThoat.Image")));
            this.cmdThoat.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmdThoat.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdThoat.Name = "cmdThoat";
            this.cmdThoat.Size = new System.Drawing.Size(87, 22);
            this.cmdThoat.Text = "&Thoát(Esc)";
            // 
            // uiGroupBox2
            // 
            this.uiGroupBox2.Controls.Add(this.grdlist);
            this.uiGroupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiGroupBox2.Font = new System.Drawing.Font("Arial", 9F);
            this.uiGroupBox2.Image = ((System.Drawing.Image)(resources.GetObject("uiGroupBox2.Image")));
            this.uiGroupBox2.Location = new System.Drawing.Point(0, 25);
            this.uiGroupBox2.Name = "uiGroupBox2";
            this.uiGroupBox2.Size = new System.Drawing.Size(1052, 599);
            this.uiGroupBox2.TabIndex = 9;
            this.uiGroupBox2.Text = "Danh sách thiết bị y tế";
            // 
            // grdlist
            // 
            grdlist_DesignTimeLayout.LayoutString = resources.GetString("grdlist_DesignTimeLayout.LayoutString");
            this.grdlist.DesignTimeLayout = grdlist_DesignTimeLayout;
            this.grdlist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdlist.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdlist.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdlist.FilterRowFormatStyle.BackColor = System.Drawing.Color.LemonChiffon;
            this.grdlist.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdlist.Font = new System.Drawing.Font("Arial", 9F);
            this.grdlist.GroupByBoxVisible = false;
            this.grdlist.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdlist.Location = new System.Drawing.Point(3, 18);
            this.grdlist.Name = "grdlist";
            this.grdlist.RecordNavigator = true;
            this.grdlist.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdlist.Size = new System.Drawing.Size(1046, 578);
            this.grdlist.TabIndex = 32;
            this.grdlist.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdlist.TotalRowPosition = Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
            this.grdlist.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            this.grdlist.SelectionChanged += new System.EventHandler(this.grdlist_SelectionChanged);
            // 
            // frm_dmuc_nhacungcap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1052, 624);
            this.Controls.Add(this.uiGroupBox2);
            this.Controls.Add(this.toolStrip);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.Name = "frm_dmuc_nhacungcap";
            this.ShowIcon = false;
            this.Text = "Danh mục nhà cung cấp";
            this.Load += new System.EventHandler(this.frm_dmuc_nhacungcap_Load);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).EndInit();
            this.uiGroupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdlist)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton cmdThemMoi;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripButton cmdSua;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripButton cmdXoa;
        private System.Windows.Forms.ToolStripButton cmdThoat;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox2;
        private Janus.Windows.GridEX.GridEX grdlist;
        private System.Windows.Forms.ToolStripButton cmdTimKiem;
    }
}