
namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
    partial class Uc_ThongtinFile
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
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel1 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel2 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.GridEX.GridEXLayout grdThongTin_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Uc_ThongtinFile));
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtPatientCode = new Janus.Windows.GridEX.EditControls.EditBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.btnZoom = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnLast = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.nudPage = new System.Windows.Forms.NumericUpDown();
            this.btnGoTo = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnFirst = new System.Windows.Forms.Button();
            this.btnOpenPDF = new System.Windows.Forms.Button();
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.grdThongTin = new Janus.Windows.GridEX.GridEX();
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdThongTin)).BeginInit();
            this.SuspendLayout();
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.btnSearch);
            this.uiGroupBox1.Controls.Add(this.txtPatientCode);
            this.uiGroupBox1.Controls.Add(this.numericUpDown1);
            this.uiGroupBox1.Controls.Add(this.btnZoom);
            this.uiGroupBox1.Controls.Add(this.btnPrint);
            this.uiGroupBox1.Controls.Add(this.btnLast);
            this.uiGroupBox1.Controls.Add(this.btnNext);
            this.uiGroupBox1.Controls.Add(this.nudPage);
            this.uiGroupBox1.Controls.Add(this.btnGoTo);
            this.uiGroupBox1.Controls.Add(this.btnPrevious);
            this.uiGroupBox1.Controls.Add(this.btnFirst);
            this.uiGroupBox1.Controls.Add(this.btnOpenPDF);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiGroupBox1.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Size = new System.Drawing.Size(906, 42);
            this.uiGroupBox1.TabIndex = 16;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSearch.Location = new System.Drawing.Point(170, 7);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(55, 30);
            this.btnSearch.TabIndex = 56;
            this.btnSearch.Text = "Check";
            this.btnSearch.UseVisualStyleBackColor = false;
            // 
            // txtPatientCode
            // 
            this.txtPatientCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.txtPatientCode.Location = new System.Drawing.Point(93, 8);
            this.txtPatientCode.Name = "txtPatientCode";
            this.txtPatientCode.Size = new System.Drawing.Size(71, 29);
            this.txtPatientCode.TabIndex = 55;
            this.txtPatientCode.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Font = new System.Drawing.Font("Arial", 14F);
            this.numericUpDown1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.numericUpDown1.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDown1.Location = new System.Drawing.Point(695, 8);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(54, 29);
            this.numericUpDown1.TabIndex = 11;
            this.numericUpDown1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numericUpDown1.Value = new decimal(new int[] {
            90,
            0,
            0,
            0});
            this.numericUpDown1.Visible = false;
            // 
            // btnZoom
            // 
            this.btnZoom.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnZoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZoom.ForeColor = System.Drawing.Color.White;
            this.btnZoom.Location = new System.Drawing.Point(643, 7);
            this.btnZoom.Name = "btnZoom";
            this.btnZoom.Size = new System.Drawing.Size(52, 30);
            this.btnZoom.TabIndex = 10;
            this.btnZoom.Text = "Zoom";
            this.btnZoom.UseVisualStyleBackColor = false;
            this.btnZoom.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrint.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(815, 7);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(88, 30);
            this.btnPrint.TabIndex = 9;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            // 
            // btnLast
            // 
            this.btnLast.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLast.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLast.ForeColor = System.Drawing.Color.White;
            this.btnLast.Location = new System.Drawing.Point(565, 7);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(78, 30);
            this.btnLast.TabIndex = 8;
            this.btnLast.Text = "Last Page";
            this.btnLast.UseVisualStyleBackColor = false;
            this.btnLast.Visible = false;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(487, 7);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(78, 30);
            this.btnNext.TabIndex = 7;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Visible = false;
            // 
            // nudPage
            // 
            this.nudPage.Font = new System.Drawing.Font("Arial", 14F);
            this.nudPage.ForeColor = System.Drawing.Color.RoyalBlue;
            this.nudPage.Location = new System.Drawing.Point(433, 8);
            this.nudPage.Name = "nudPage";
            this.nudPage.Size = new System.Drawing.Size(54, 29);
            this.nudPage.TabIndex = 6;
            this.nudPage.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudPage.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPage.Visible = false;
            // 
            // btnGoTo
            // 
            this.btnGoTo.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnGoTo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoTo.ForeColor = System.Drawing.Color.White;
            this.btnGoTo.Location = new System.Drawing.Point(381, 7);
            this.btnGoTo.Name = "btnGoTo";
            this.btnGoTo.Size = new System.Drawing.Size(52, 30);
            this.btnGoTo.TabIndex = 5;
            this.btnGoTo.Text = "GoTo";
            this.btnGoTo.UseVisualStyleBackColor = false;
            this.btnGoTo.Visible = false;
            // 
            // btnPrevious
            // 
            this.btnPrevious.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevious.ForeColor = System.Drawing.Color.White;
            this.btnPrevious.Location = new System.Drawing.Point(303, 7);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(78, 30);
            this.btnPrevious.TabIndex = 4;
            this.btnPrevious.Text = "Previous";
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Visible = false;
            // 
            // btnFirst
            // 
            this.btnFirst.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnFirst.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFirst.ForeColor = System.Drawing.Color.White;
            this.btnFirst.Location = new System.Drawing.Point(225, 7);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(78, 30);
            this.btnFirst.TabIndex = 3;
            this.btnFirst.Text = " First Page";
            this.btnFirst.UseVisualStyleBackColor = false;
            this.btnFirst.Visible = false;
            // 
            // btnOpenPDF
            // 
            this.btnOpenPDF.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnOpenPDF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenPDF.ForeColor = System.Drawing.Color.White;
            this.btnOpenPDF.Location = new System.Drawing.Point(3, 7);
            this.btnOpenPDF.Name = "btnOpenPDF";
            this.btnOpenPDF.Size = new System.Drawing.Size(88, 30);
            this.btnOpenPDF.TabIndex = 2;
            this.btnOpenPDF.Text = "Open";
            this.btnOpenPDF.UseVisualStyleBackColor = false;
            this.btnOpenPDF.Click += new System.EventHandler(this.btnOpenPDF_Click);
            // 
            // uiStatusBar1
            // 
            this.uiStatusBar1.Font = new System.Drawing.Font("Arial", 10F);
            this.uiStatusBar1.Location = new System.Drawing.Point(0, 605);
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel1.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel1.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel1.Key = "";
            uiStatusBarPanel1.ProgressBarValue = 0;
            uiStatusBarPanel1.Text = "Nhấn Ctrl+P hoặc nhấn P để thực hiện in                                          " +
    "            ";
            uiStatusBarPanel1.Width = 490;
            uiStatusBarPanel2.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel2.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel2.Key = "";
            uiStatusBarPanel2.ProgressBarValue = 0;
            uiStatusBarPanel2.Text = "                                                                            Nhấn " +
    "Ctrl+S hoặc nhấn phím S để xuất Excel";
            uiStatusBarPanel2.Visible = false;
            uiStatusBarPanel2.Width = 602;
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel1,
            uiStatusBarPanel2});
            this.uiStatusBar1.Size = new System.Drawing.Size(906, 27);
            this.uiStatusBar1.TabIndex = 17;
            this.uiStatusBar1.VisualStyle = Janus.Windows.UI.VisualStyle.OfficeXP;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 42);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.grdThongTin);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.webBrowser1);
            this.splitContainer1.Size = new System.Drawing.Size(906, 563);
            this.splitContainer1.SplitterDistance = 247;
            this.splitContainer1.TabIndex = 18;
            // 
            // grdThongTin
            // 
            this.grdThongTin.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            this.grdThongTin.DefaultFilterRowComparison = Janus.Windows.GridEX.FilterConditionOperator.Contains;
            grdThongTin_DesignTimeLayout.LayoutString = resources.GetString("grdThongTin_DesignTimeLayout.LayoutString");
            this.grdThongTin.DesignTimeLayout = grdThongTin_DesignTimeLayout;
            this.grdThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdThongTin.DynamicFiltering = true;
            this.grdThongTin.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdThongTin.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdThongTin.Font = new System.Drawing.Font("Arial", 9F);
            this.grdThongTin.GroupByBoxVisible = false;
            this.grdThongTin.Location = new System.Drawing.Point(0, 0);
            this.grdThongTin.Name = "grdThongTin";
            this.grdThongTin.RecordNavigator = true;
            this.grdThongTin.ScrollBars = Janus.Windows.GridEX.ScrollBars.Both;
            this.grdThongTin.Size = new System.Drawing.Size(247, 563);
            this.grdThongTin.TabIndex = 2;
            this.grdThongTin.SelectionChanged += new System.EventHandler(this.grdThongTin_SelectionChanged);
            // 
            // webBrowser1
            // 
            this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowser1.Location = new System.Drawing.Point(0, 0);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(655, 563);
            this.webBrowser1.TabIndex = 19;
            // 
            // Uc_ThongtinFile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.uiStatusBar1);
            this.Controls.Add(this.uiGroupBox1);
            this.Name = "Uc_ThongtinFile";
            this.Size = new System.Drawing.Size(906, 632);
            this.Load += new System.EventHandler(this.Uc_ThongtinFile_Load);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPage)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdThongTin)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        private System.Windows.Forms.Button btnSearch;
        private Janus.Windows.GridEX.EditControls.EditBox txtPatientCode;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button btnZoom;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnLast;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.NumericUpDown nudPage;
        private System.Windows.Forms.Button btnGoTo;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnOpenPDF;
        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private Janus.Windows.GridEX.GridEX grdThongTin;
        private System.Windows.Forms.WebBrowser webBrowser1;
    }
}