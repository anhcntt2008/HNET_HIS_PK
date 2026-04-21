namespace VMS.HIS.GoiKham
{
    partial class frm_DanhSachGoiKham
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_DanhSachGoiKham));
            Janus.Windows.GridEX.GridEXLayout grdGoiKham_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            Janus.Windows.GridEX.GridEXLayout grdChiTietGoiKham_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.cmdThemMoi = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.cmdSua = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.cmdXoa = new System.Windows.Forms.ToolStripButton();
            this.cmdload = new System.Windows.Forms.ToolStripButton();
            this.cmdThoat = new System.Windows.Forms.ToolStripButton();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.grdGoiKham = new Janus.Windows.GridEX.GridEX();
            this.grdChiTietGoiKham = new Janus.Windows.GridEX.GridEX();
            this.toolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdGoiKham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdChiTietGoiKham)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip
            // 
            this.toolStrip.BackColor = System.Drawing.SystemColors.Control;
            this.toolStrip.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmdThemMoi,
            this.toolStripSeparator1,
            this.cmdSua,
            this.toolStripSeparator2,
            this.cmdXoa,
            this.cmdload,
            this.cmdThoat});
            this.toolStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(1070, 25);
            this.toolStrip.TabIndex = 8;
            this.toolStrip.Text = "toolStrip1";
            // 
            // cmdThemMoi
            // 
            this.cmdThemMoi.Font = new System.Drawing.Font("Arial", 10F);
            this.cmdThemMoi.Image = ((System.Drawing.Image)(resources.GetObject("cmdThemMoi.Image")));
            this.cmdThemMoi.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmdThemMoi.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdThemMoi.Name = "cmdThemMoi";
            this.cmdThemMoi.Size = new System.Drawing.Size(114, 22);
            this.cmdThemMoi.Text = "&Thêm mới gói";
            this.cmdThemMoi.Click += new System.EventHandler(this.cmdThemMoi_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // cmdSua
            // 
            this.cmdSua.Font = new System.Drawing.Font("Arial", 10F);
            this.cmdSua.Image = ((System.Drawing.Image)(resources.GetObject("cmdSua.Image")));
            this.cmdSua.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmdSua.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdSua.Name = "cmdSua";
            this.cmdSua.Size = new System.Drawing.Size(115, 22);
            this.cmdSua.Text = "&Sửa gói khám";
            this.cmdSua.Click += new System.EventHandler(this.cmdSua_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // cmdXoa
            // 
            this.cmdXoa.Font = new System.Drawing.Font("Arial", 10F);
            this.cmdXoa.Image = ((System.Drawing.Image)(resources.GetObject("cmdXoa.Image")));
            this.cmdXoa.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmdXoa.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdXoa.Name = "cmdXoa";
            this.cmdXoa.Size = new System.Drawing.Size(113, 22);
            this.cmdXoa.Text = "&Xóa gói khám";
            this.cmdXoa.Click += new System.EventHandler(this.cmdXoa_Click);
            // 
            // cmdload
            // 
            this.cmdload.Font = new System.Drawing.Font("Arial", 10F);
            this.cmdload.Image = ((System.Drawing.Image)(resources.GetObject("cmdload.Image")));
            this.cmdload.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdload.Name = "cmdload";
            this.cmdload.Size = new System.Drawing.Size(152, 22);
            this.cmdload.Text = "Lấy danh sách (F5)";
            this.cmdload.Click += new System.EventHandler(this.cmdload_Click);
            // 
            // cmdThoat
            // 
            this.cmdThoat.Font = new System.Drawing.Font("Arial", 10F);
            this.cmdThoat.Image = ((System.Drawing.Image)(resources.GetObject("cmdThoat.Image")));
            this.cmdThoat.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmdThoat.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdThoat.Name = "cmdThoat";
            this.cmdThoat.Size = new System.Drawing.Size(98, 22);
            this.cmdThoat.Text = "&Thoát(Esc)";
            this.cmdThoat.Click += new System.EventHandler(this.cmdThoat_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 25);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.grdGoiKham);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.grdChiTietGoiKham);
            this.splitContainer1.Size = new System.Drawing.Size(1070, 494);
            this.splitContainer1.SplitterDistance = 467;
            this.splitContainer1.TabIndex = 9;
            // 
            // grdGoiKham
            // 
            this.grdGoiKham.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            this.grdGoiKham.AlternatingColors = true;
            this.grdGoiKham.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc" +
    " thông tin dùng chung</FilterRowInfoText></LocalizableData>";
            this.grdGoiKham.DefaultFilterRowComparison = Janus.Windows.GridEX.FilterConditionOperator.Contains;
            grdGoiKham_DesignTimeLayout.LayoutString = resources.GetString("grdGoiKham_DesignTimeLayout.LayoutString");
            this.grdGoiKham.DesignTimeLayout = grdGoiKham_DesignTimeLayout;
            this.grdGoiKham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdGoiKham.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdGoiKham.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdGoiKham.FilterRowFormatStyle.BackColor = System.Drawing.Color.LemonChiffon;
            this.grdGoiKham.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdGoiKham.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.grdGoiKham.GroupByBoxVisible = false;
            this.grdGoiKham.GroupRowFormatStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.grdGoiKham.GroupRowFormatStyle.ForeColor = System.Drawing.Color.Red;
            this.grdGoiKham.GroupRowVisualStyle = Janus.Windows.GridEX.GroupRowVisualStyle.Outlook2003;
            this.grdGoiKham.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdGoiKham.Location = new System.Drawing.Point(0, 0);
            this.grdGoiKham.Name = "grdGoiKham";
            this.grdGoiKham.RecordNavigator = true;
            this.grdGoiKham.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdGoiKham.Size = new System.Drawing.Size(467, 494);
            this.grdGoiKham.TabIndex = 1;
            this.grdGoiKham.RowDoubleClick += new Janus.Windows.GridEX.RowActionEventHandler(this.grdGoiKham_RowDoubleClick);
            this.grdGoiKham.SelectionChanged += new System.EventHandler(this.grdGoiKham_SelectionChanged);
            // 
            // grdChiTietGoiKham
            // 
            this.grdChiTietGoiKham.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            this.grdChiTietGoiKham.AlternatingColors = true;
            this.grdChiTietGoiKham.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc" +
    " thông tin dùng chung</FilterRowInfoText></LocalizableData>";
            this.grdChiTietGoiKham.ColumnAutoResize = true;
            this.grdChiTietGoiKham.DefaultFilterRowComparison = Janus.Windows.GridEX.FilterConditionOperator.Contains;
            grdChiTietGoiKham_DesignTimeLayout.LayoutString = resources.GetString("grdChiTietGoiKham_DesignTimeLayout.LayoutString");
            this.grdChiTietGoiKham.DesignTimeLayout = grdChiTietGoiKham_DesignTimeLayout;
            this.grdChiTietGoiKham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdChiTietGoiKham.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdChiTietGoiKham.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdChiTietGoiKham.FilterRowFormatStyle.BackColor = System.Drawing.Color.LemonChiffon;
            this.grdChiTietGoiKham.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdChiTietGoiKham.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.grdChiTietGoiKham.GroupByBoxVisible = false;
            this.grdChiTietGoiKham.GroupRowFormatStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.grdChiTietGoiKham.GroupRowFormatStyle.ForeColor = System.Drawing.Color.Red;
            this.grdChiTietGoiKham.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdChiTietGoiKham.Location = new System.Drawing.Point(0, 0);
            this.grdChiTietGoiKham.Name = "grdChiTietGoiKham";
            this.grdChiTietGoiKham.RecordNavigator = true;
            this.grdChiTietGoiKham.RowHeaderContent = Janus.Windows.GridEX.RowHeaderContent.RowIndex;
            this.grdChiTietGoiKham.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdChiTietGoiKham.Size = new System.Drawing.Size(599, 494);
            this.grdChiTietGoiKham.TabIndex = 1;
            this.grdChiTietGoiKham.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdChiTietGoiKham.TotalRowPosition = Janus.Windows.GridEX.TotalRowPosition.BottomFixed;
            // 
            // frm_DanhSachGoiKham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1070, 519);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.toolStrip);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.KeyPreview = true;
            this.Name = "frm_DanhSachGoiKham";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdGoiKham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdChiTietGoiKham)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton cmdThemMoi;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton cmdSua;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton cmdXoa;
        private System.Windows.Forms.ToolStripButton cmdThoat;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private Janus.Windows.GridEX.GridEX grdGoiKham;
        private Janus.Windows.GridEX.GridEX grdChiTietGoiKham;
        private System.Windows.Forms.ToolStripButton cmdload;

    }
}