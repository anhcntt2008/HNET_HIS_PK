namespace VNS.HIS.UI.Forms.CanLamSang
{
    partial class frm_DynanicValues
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_DynanicValues));
            Janus.Windows.GridEX.GridEXLayout grdDynamicValue_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel1 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel2 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel3 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel4 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            this.sysColor = new System.Windows.Forms.ToolStrip();
            this.cmdNew = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.cmdEdit = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.cmdDelete = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.cmdRefresh = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.grdDynamicValue = new Janus.Windows.GridEX.GridEX();
            this.tabcontent = new Janus.Windows.UI.Tab.UITab();
            this.tabcontentrtf = new Janus.Windows.UI.Tab.UITabPage();
            this.rtf = new RicherTextBox.RicherTextBox();
            this.tabcontenthtml = new Janus.Windows.UI.Tab.UITabPage();
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.sysColor.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdDynamicValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabcontent)).BeginInit();
            this.tabcontent.SuspendLayout();
            this.tabcontentrtf.SuspendLayout();
            this.SuspendLayout();
            // 
            // sysColor
            // 
            this.sysColor.BackColor = System.Drawing.SystemColors.Control;
            this.sysColor.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sysColor.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cmdNew,
            this.toolStripSeparator1,
            this.cmdEdit,
            this.toolStripSeparator2,
            this.cmdDelete,
            this.toolStripSeparator4,
            this.cmdRefresh,
            this.toolStripButton1});
            this.sysColor.Location = new System.Drawing.Point(0, 0);
            this.sysColor.Name = "sysColor";
            this.sysColor.Size = new System.Drawing.Size(1179, 39);
            this.sysColor.TabIndex = 5;
            this.sysColor.Text = "toolStrip1";
            // 
            // cmdNew
            // 
            this.cmdNew.Font = new System.Drawing.Font("Arial", 9.75F);
            this.cmdNew.Image = ((System.Drawing.Image)(resources.GetObject("cmdNew.Image")));
            this.cmdNew.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmdNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdNew.Name = "cmdNew";
            this.cmdNew.Size = new System.Drawing.Size(144, 36);
            this.cmdNew.Text = "&Thêm mới (Ctrl+N)";
            this.cmdNew.Click += new System.EventHandler(this.cmdNew_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // cmdEdit
            // 
            this.cmdEdit.Font = new System.Drawing.Font("Arial", 9.75F);
            this.cmdEdit.Image = ((System.Drawing.Image)(resources.GetObject("cmdEdit.Image")));
            this.cmdEdit.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmdEdit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdEdit.Name = "cmdEdit";
            this.cmdEdit.Size = new System.Drawing.Size(106, 36);
            this.cmdEdit.Text = "&Sửa(Ctrl+E)";
            this.cmdEdit.Click += new System.EventHandler(this.cmdEdit_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 39);
            // 
            // cmdDelete
            // 
            this.cmdDelete.Font = new System.Drawing.Font("Arial", 9.75F);
            this.cmdDelete.Image = ((System.Drawing.Image)(resources.GetObject("cmdDelete.Image")));
            this.cmdDelete.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmdDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdDelete.Name = "cmdDelete";
            this.cmdDelete.Size = new System.Drawing.Size(102, 36);
            this.cmdDelete.Text = "&Xoá(Ctrl+D)";
            this.cmdDelete.Click += new System.EventHandler(this.cmdDelete_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 39);
            // 
            // cmdRefresh
            // 
            this.cmdRefresh.Font = new System.Drawing.Font("Arial", 9.75F);
            this.cmdRefresh.Image = ((System.Drawing.Image)(resources.GetObject("cmdRefresh.Image")));
            this.cmdRefresh.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.cmdRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cmdRefresh.Name = "cmdRefresh";
            this.cmdRefresh.Size = new System.Drawing.Size(88, 36);
            this.cmdRefresh.Text = "Refresh";
            this.cmdRefresh.Click += new System.EventHandler(this.cmdRefresh_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Font = new System.Drawing.Font("Arial", 9.75F);
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(99, 36);
            this.toolStripButton1.Text = "Thoát(Esc)";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.panel1);
            this.groupBox1.Controls.Add(this.uiStatusBar1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("Arial", 10F);
            this.groupBox1.Location = new System.Drawing.Point(0, 39);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1179, 585);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh mục kết quả";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 19);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1173, 540);
            this.panel1.TabIndex = 14;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.grdDynamicValue);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tabcontent);
            this.splitContainer1.Size = new System.Drawing.Size(1173, 540);
            this.splitContainer1.SplitterDistance = 380;
            this.splitContainer1.TabIndex = 0;
            // 
            // grdDynamicValue
            // 
            grdDynamicValue_DesignTimeLayout.LayoutString = resources.GetString("grdDynamicValue_DesignTimeLayout.LayoutString");
            this.grdDynamicValue.DesignTimeLayout = grdDynamicValue_DesignTimeLayout;
            this.grdDynamicValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdDynamicValue.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdDynamicValue.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdDynamicValue.FilterRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grdDynamicValue.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdDynamicValue.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdDynamicValue.GroupByBoxVisible = false;
            this.grdDynamicValue.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdDynamicValue.Location = new System.Drawing.Point(0, 0);
            this.grdDynamicValue.Name = "grdDynamicValue";
            this.grdDynamicValue.RecordNavigator = true;
            this.grdDynamicValue.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdDynamicValue.Size = new System.Drawing.Size(380, 540);
            this.grdDynamicValue.TabIndex = 13;
            this.grdDynamicValue.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            this.grdDynamicValue.SelectionChanged += new System.EventHandler(this.grdDynamicValue_SelectionChanged);
            // 
            // tabcontent
            // 
            this.tabcontent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabcontent.Location = new System.Drawing.Point(0, 0);
            this.tabcontent.Name = "tabcontent";
            this.tabcontent.Size = new System.Drawing.Size(789, 540);
            this.tabcontent.TabIndex = 2;
            this.tabcontent.TabPages.AddRange(new Janus.Windows.UI.Tab.UITabPage[] {
            this.tabcontentrtf,
            this.tabcontenthtml});
            this.tabcontent.SelectedTabChanged += new Janus.Windows.UI.Tab.TabEventHandler(this.tabcontent_SelectedTabChanged);
            // 
            // tabcontentrtf
            // 
            this.tabcontentrtf.Controls.Add(this.rtf);
            this.tabcontentrtf.Location = new System.Drawing.Point(1, 24);
            this.tabcontentrtf.Name = "tabcontentrtf";
            this.tabcontentrtf.Size = new System.Drawing.Size(785, 513);
            this.tabcontentrtf.TabStop = true;
            this.tabcontentrtf.Text = "Nội dung rtf";
            // 
            // rtf
            // 
            this.rtf._AcceptsTab = true;
            this.rtf._Multiline = true;
            this.rtf._Readonly = false;
            this.rtf.AlignCenterVisible = false;
            this.rtf.AlignLeftVisible = false;
            this.rtf.AlignRightVisible = false;
            this.rtf.BoldVisible = false;
            this.rtf.BulletsVisible = false;
            this.rtf.ChooseFontVisible = false;
            this.rtf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtf.FindReplaceVisible = false;
            this.rtf.FontColorVisible = false;
            this.rtf.FontFamilyVisible = false;
            this.rtf.FontSizeVisible = false;
            this.rtf.GroupAlignmentVisible = false;
            this.rtf.GroupBoldUnderlineItalicVisible = false;
            this.rtf.GroupFontColorVisible = false;
            this.rtf.GroupFontNameAndSizeVisible = false;
            this.rtf.GroupIndentationAndBulletsVisible = false;
            this.rtf.GroupInsertVisible = false;
            this.rtf.GroupSaveAndLoadVisible = false;
            this.rtf.GroupZoomVisible = false;
            this.rtf.INDENT = 10;
            this.rtf.IndentVisible = false;
            this.rtf.InsertPictureVisible = false;
            this.rtf.ItalicVisible = false;
            this.rtf.LoadVisible = false;
            this.rtf.Location = new System.Drawing.Point(0, 0);
            this.rtf.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rtf.Name = "rtf";
            this.rtf.OutdentVisible = false;
            this.rtf.Rtf = "{\\rtf1\\ansi\\ansicpg1252\\deff0\\nouicompat\\deflang2057{\\fonttbl{\\f0\\fnil\\fcharset20" +
    "4 Microsoft Sans Serif;}}\r\n{\\*\\generator Riched20 10.0.19041}\\viewkind4\\uc1 \r\n\\p" +
    "ard\\f0\\fs18\\lang1049\\par\r\n}\r\n";
            this.rtf.SaveVisible = false;
            this.rtf.SelectionLength = 0;
            this.rtf.SeparatorAlignVisible = false;
            this.rtf.SeparatorBoldUnderlineItalicVisible = false;
            this.rtf.SeparatorFontColorVisible = false;
            this.rtf.SeparatorFontVisible = false;
            this.rtf.SeparatorIndentAndBulletsVisible = false;
            this.rtf.SeparatorInsertVisible = false;
            this.rtf.SeparatorSaveLoadVisible = false;
            this.rtf.Size = new System.Drawing.Size(785, 513);
            this.rtf.TabIndex = 1;
            this.rtf.ToolStripVisible = false;
            this.rtf.UnderlineVisible = false;
            this.rtf.WordWrapVisible = false;
            this.rtf.ZoomFactorTextVisible = false;
            this.rtf.ZoomInVisible = false;
            this.rtf.ZoomOutVisible = false;
            // 
            // tabcontenthtml
            // 
            this.tabcontenthtml.Location = new System.Drawing.Point(1, 24);
            this.tabcontenthtml.Name = "tabcontenthtml";
            this.tabcontenthtml.Size = new System.Drawing.Size(785, 513);
            this.tabcontenthtml.TabStop = true;
            this.tabcontenthtml.Text = "Nội dung html";
            // 
            // webBrowser1
            // 
            this.webBrowser1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webBrowser1.Location = new System.Drawing.Point(387, 83);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(785, 513);
            this.webBrowser1.TabIndex = 1;
            // 
            // uiStatusBar1
            // 
            this.uiStatusBar1.Font = new System.Drawing.Font("Arial", 9.75F);
            this.uiStatusBar1.Location = new System.Drawing.Point(3, 559);
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel1.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel1.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel1.Key = "";
            uiStatusBarPanel1.ProgressBarValue = 0;
            uiStatusBarPanel1.Text = "Ctrl+N: thêm mới";
            uiStatusBarPanel1.Width = 117;
            uiStatusBarPanel2.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel2.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel2.Key = "";
            uiStatusBarPanel2.ProgressBarValue = 0;
            uiStatusBarPanel2.Text = "Ctrl+E: sửa thông tin ";
            uiStatusBarPanel2.Width = 142;
            uiStatusBarPanel3.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel3.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel3.Key = "";
            uiStatusBarPanel3.ProgressBarValue = 0;
            uiStatusBarPanel3.Text = "Ctrl+D: xóa thông tin ";
            uiStatusBarPanel3.Width = 140;
            uiStatusBarPanel4.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel4.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel4.Key = "";
            uiStatusBarPanel4.ProgressBarValue = 0;
            uiStatusBarPanel4.Text = "Esc:Thoát Form hiện tại";
            uiStatusBarPanel4.Width = 155;
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel1,
            uiStatusBarPanel2,
            uiStatusBarPanel3,
            uiStatusBarPanel4});
            this.uiStatusBar1.Size = new System.Drawing.Size(1173, 23);
            this.uiStatusBar1.TabIndex = 12;
            this.uiStatusBar1.VisualStyle = Janus.Windows.UI.VisualStyle.OfficeXP;
            // 
            // timer1
            // 
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Location = new System.Drawing.Point(555, 302);
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.Size = new System.Drawing.Size(69, 21);
            this.txtNoiDung.TabIndex = 530;
            this.txtNoiDung.TextChanged += new System.EventHandler(this.txtNoiDung_TextChanged);
            // 
            // frm_DynanicValues
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1179, 624);
            this.Controls.Add(this.webBrowser1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.sysColor);
            this.Controls.Add(this.txtNoiDung);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.Name = "frm_DynanicValues";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh sách mẫu kết quả";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frm_DynanicValues_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_DynanicValues_KeyDown);
            this.sysColor.ResumeLayout(false);
            this.sysColor.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdDynamicValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabcontent)).EndInit();
            this.tabcontent.ResumeLayout(false);
            this.tabcontentrtf.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip sysColor;
        private System.Windows.Forms.ToolStripButton cmdNew;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton cmdEdit;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton cmdDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton cmdRefresh;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.GroupBox groupBox1;
        private Janus.Windows.GridEX.GridEX grdDynamicValue;
        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private RicherTextBox.RicherTextBox rtf;
        private Janus.Windows.UI.Tab.UITab tabcontent;
        private Janus.Windows.UI.Tab.UITabPage tabcontentrtf;
        private Janus.Windows.UI.Tab.UITabPage tabcontenthtml;
        private System.Windows.Forms.WebBrowser webBrowser1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TextBox txtNoiDung;

    }
}