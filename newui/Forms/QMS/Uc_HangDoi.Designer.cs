namespace VNS.HIS.UI.Forms.QMS
{
    partial class Uc_HangDoi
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
            Janus.Windows.GridEX.GridEXLayout grdList_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Uc_HangDoi));
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem1 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem2 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem3 = new Janus.Windows.EditControls.UIComboBoxItem();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lblphongthuthuat = new System.Windows.Forms.Label();
            this.grdList = new Janus.Windows.GridEX.GridEX();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.cmdCauHinh = new Janus.Windows.EditControls.UIButton();
            this.cboPhongKhamNgoaiTru = new Janus.Windows.EditControls.UIComboBox();
            this.label22 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdList)).BeginInit();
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
            this.splitContainer1.Panel1.Controls.Add(this.cboPhongKhamNgoaiTru);
            this.splitContainer1.Panel1.Controls.Add(this.label22);
            this.splitContainer1.Panel1.Controls.Add(this.cmdCauHinh);
            this.splitContainer1.Panel1.Controls.Add(this.lblphongthuthuat);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.grdList);
            this.splitContainer1.Size = new System.Drawing.Size(1168, 459);
            this.splitContainer1.SplitterDistance = 66;
            this.splitContainer1.TabIndex = 0;
            // 
            // lblphongthuthuat
            // 
            this.lblphongthuthuat.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblphongthuthuat.Font = new System.Drawing.Font("Arial", 40F, System.Drawing.FontStyle.Bold);
            this.lblphongthuthuat.Location = new System.Drawing.Point(0, 0);
            this.lblphongthuthuat.Name = "lblphongthuthuat";
            this.lblphongthuthuat.Size = new System.Drawing.Size(590, 66);
            this.lblphongthuthuat.TabIndex = 0;
            this.lblphongthuthuat.Text = "PHÒNG THỦ THUẬT";
            this.lblphongthuthuat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grdList
            // 
            this.grdList.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            this.grdList.ColumnAutoResize = true;
            grdList_DesignTimeLayout.LayoutString = resources.GetString("grdList_DesignTimeLayout.LayoutString");
            this.grdList.DesignTimeLayout = grdList_DesignTimeLayout;
            this.grdList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdList.FocusStyle = Janus.Windows.GridEX.FocusStyle.Solid;
            this.grdList.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdList.GridLineColor = System.Drawing.Color.Navy;
            this.grdList.GridLineStyle = Janus.Windows.GridEX.GridLineStyle.Solid;
            this.grdList.GroupByBoxVisible = false;
            this.grdList.Location = new System.Drawing.Point(0, 0);
            this.grdList.Margin = new System.Windows.Forms.Padding(6);
            this.grdList.Name = "grdList";
            this.grdList.RowFormatStyle.ForeColor = System.Drawing.Color.DarkBlue;
            this.grdList.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdList.ScrollBarWidth = 17;
            this.grdList.Size = new System.Drawing.Size(1168, 389);
            this.grdList.TabIndex = 1;
            this.grdList.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // cmdCauHinh
            // 
            this.cmdCauHinh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdCauHinh.Image = ((System.Drawing.Image)(resources.GetObject("cmdCauHinh.Image")));
            this.cmdCauHinh.Location = new System.Drawing.Point(1139, 0);
            this.cmdCauHinh.Name = "cmdCauHinh";
            this.cmdCauHinh.Size = new System.Drawing.Size(29, 29);
            this.cmdCauHinh.TabIndex = 3;
            this.cmdCauHinh.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.cmdCauHinh.Click += new System.EventHandler(this.cmdCauHinh_Click);
            // 
            // cboPhongKhamNgoaiTru
            // 
            this.cboPhongKhamNgoaiTru.BorderStyle = Janus.Windows.UI.BorderStyle.Flat;
            this.cboPhongKhamNgoaiTru.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            uiComboBoxItem1.FormatStyle.Alpha = 0;
            uiComboBoxItem1.IsSeparator = false;
            uiComboBoxItem1.Text = "Nữ";
            uiComboBoxItem1.Value = 1;
            uiComboBoxItem2.FormatStyle.Alpha = 0;
            uiComboBoxItem2.IsSeparator = false;
            uiComboBoxItem2.Text = "Nam";
            uiComboBoxItem2.Value = 0;
            uiComboBoxItem3.FormatStyle.Alpha = 0;
            uiComboBoxItem3.IsSeparator = false;
            uiComboBoxItem3.Text = "Khác";
            uiComboBoxItem3.Value = 2;
            this.cboPhongKhamNgoaiTru.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem1,
            uiComboBoxItem2,
            uiComboBoxItem3});
            this.cboPhongKhamNgoaiTru.Location = new System.Drawing.Point(693, 21);
            this.cboPhongKhamNgoaiTru.Name = "cboPhongKhamNgoaiTru";
            this.cboPhongKhamNgoaiTru.Size = new System.Drawing.Size(224, 21);
            this.cboPhongKhamNgoaiTru.TabIndex = 83;
            this.cboPhongKhamNgoaiTru.TabStop = false;
            this.cboPhongKhamNgoaiTru.Text = "Chọn phòng khám";
            this.cboPhongKhamNgoaiTru.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cboPhongKhamNgoaiTru.SelectedValueChanged += new System.EventHandler(this.cboPhongKhamNgoaiTru_SelectedValueChanged);
            // 
            // label22
            // 
            this.label22.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.label22.Location = new System.Drawing.Point(596, 20);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(96, 23);
            this.label22.TabIndex = 82;
            this.label22.Text = "Phòng khám:";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Uc_HangDoi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1168, 459);
            this.Controls.Add(this.splitContainer1);
            this.Name = "Uc_HangDoi";
            this.Load += new System.EventHandler(this.Uc_HangDoi_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label lblphongthuthuat;
        private Janus.Windows.GridEX.GridEX grdList;
        private System.Windows.Forms.Timer timer1;
        private Janus.Windows.EditControls.UIButton cmdCauHinh;
        private Janus.Windows.EditControls.UIComboBox cboPhongKhamNgoaiTru;
        private System.Windows.Forms.Label label22;
    }
}