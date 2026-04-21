namespace VNS.Libs
{
    partial class frmPrintPreview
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrintPreview));
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel5 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel6 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            this.cmdTrinhKy = new Janus.Windows.EditControls.UIButton();
            this.cmdExcel = new Janus.Windows.EditControls.UIButton();
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.cmdPrint = new Janus.Windows.EditControls.UIButton();
            this.txtCopyPage = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.lblPageCopy = new System.Windows.Forms.Label();
            this.cboPrinter = new Janus.Windows.EditControls.UIComboBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.cmdCalculator = new Janus.Windows.EditControls.UIButton();
            this.cmdConfigKySo = new Janus.Windows.EditControls.UIButton();
            this.cmdKySolai = new Janus.Windows.EditControls.UIButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.reportTitle1 = new VNS.Libs.ReportTitle();
            this.tabinphieu = new Janus.Windows.UI.Tab.UITab();
            this.tabReport = new Janus.Windows.UI.Tab.UITabPage();
            this.crptViewer = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.tabPdf = new Janus.Windows.UI.Tab.UITabPage();
            this.panel3 = new System.Windows.Forms.Panel();
            this.radPdfViewer1 = new Telerik.WinControls.UI.RadPdfViewer();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cboPrint2 = new Janus.Windows.EditControls.UIComboBox();
            this.cmdPrint2 = new Janus.Windows.EditControls.UIButton();
            this.label1 = new System.Windows.Forms.Label();
            this.txtsoluong2 = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.uiComboBox1 = new Janus.Windows.EditControls.UIComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tabinphieu)).BeginInit();
            this.tabinphieu.SuspendLayout();
            this.tabReport.SuspendLayout();
            this.tabPdf.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radPdfViewer1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmdTrinhKy
            // 
            this.cmdTrinhKy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdTrinhKy.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdTrinhKy.Image = ((System.Drawing.Image)(resources.GetObject("cmdTrinhKy.Image")));
            this.cmdTrinhKy.ImageSize = new System.Drawing.Size(20, 20);
            this.cmdTrinhKy.Location = new System.Drawing.Point(542, 6);
            this.cmdTrinhKy.Name = "cmdTrinhKy";
            this.cmdTrinhKy.Size = new System.Drawing.Size(36, 25);
            this.cmdTrinhKy.TabIndex = 11;
            this.toolTip1.SetToolTip(this.cmdTrinhKy, "Cập nhật trình ký");
            this.cmdTrinhKy.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            // 
            // cmdExcel
            // 
            this.cmdExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdExcel.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExcel.Image = ((System.Drawing.Image)(resources.GetObject("cmdExcel.Image")));
            this.cmdExcel.ImageSize = new System.Drawing.Size(20, 20);
            this.cmdExcel.Location = new System.Drawing.Point(500, 6);
            this.cmdExcel.Name = "cmdExcel";
            this.cmdExcel.Size = new System.Drawing.Size(36, 25);
            this.cmdExcel.TabIndex = 12;
            this.toolTip1.SetToolTip(this.cmdExcel, "Xuất báo cáo ra file Excel");
            this.cmdExcel.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            // 
            // uiStatusBar1
            // 
            this.uiStatusBar1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiStatusBar1.Location = new System.Drawing.Point(0, 717);
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel5.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel5.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel5.Image = ((System.Drawing.Image)(resources.GetObject("uiStatusBarPanel5.Image")));
            uiStatusBarPanel5.Key = "";
            uiStatusBarPanel5.ProgressBarValue = 0;
            uiStatusBarPanel5.Text = "Nhấn Ctrl+P hoặc nhấn P để thực hiện in                                          " +
    "            ";
            uiStatusBarPanel5.Width = 505;
            uiStatusBarPanel6.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel6.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel6.Key = "";
            uiStatusBarPanel6.ProgressBarValue = 0;
            uiStatusBarPanel6.Text = "                                                                            Nhấn " +
    "Ctrl+S hoặc nhấn phím S để xuất Excel";
            uiStatusBarPanel6.Width = 601;
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel5,
            uiStatusBarPanel6});
            this.uiStatusBar1.PanelsBorderColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.uiStatusBar1.Size = new System.Drawing.Size(1018, 23);
            this.uiStatusBar1.TabIndex = 13;
            // 
            // cmdPrint
            // 
            this.cmdPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdPrint.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPrint.Image = ((System.Drawing.Image)(resources.GetObject("cmdPrint.Image")));
            this.cmdPrint.ImageSize = new System.Drawing.Size(20, 20);
            this.cmdPrint.Location = new System.Drawing.Point(943, 6);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
            this.cmdPrint.Office2007CustomColor = System.Drawing.Color.White;
            this.cmdPrint.Size = new System.Drawing.Size(68, 25);
            this.cmdPrint.TabIndex = 14;
            this.cmdPrint.Text = "In";
            this.cmdPrint.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // txtCopyPage
            // 
            this.txtCopyPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCopyPage.BackColor = System.Drawing.Color.White;
            this.txtCopyPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCopyPage.Location = new System.Drawing.Point(718, 7);
            this.txtCopyPage.Name = "txtCopyPage";
            this.txtCopyPage.Numeric = true;
            this.txtCopyPage.Size = new System.Drawing.Size(40, 23);
            this.txtCopyPage.TabIndex = 0;
            this.txtCopyPage.Text = "1";
            this.txtCopyPage.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtCopyPage.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            this.txtCopyPage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCopyPage_KeyDown);
            // 
            // lblPageCopy
            // 
            this.lblPageCopy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPageCopy.AutoSize = true;
            this.lblPageCopy.BackColor = System.Drawing.Color.Transparent;
            this.lblPageCopy.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPageCopy.Location = new System.Drawing.Point(638, 12);
            this.lblPageCopy.Name = "lblPageCopy";
            this.lblPageCopy.Size = new System.Drawing.Size(74, 15);
            this.lblPageCopy.TabIndex = 15;
            this.lblPageCopy.Text = "Số lượng in:";
            // 
            // cboPrinter
            // 
            this.cboPrinter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPrinter.ComboStyle = Janus.Windows.EditControls.ComboStyle.DropDownList;
            this.cboPrinter.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPrinter.Location = new System.Drawing.Point(764, 8);
            this.cboPrinter.Name = "cboPrinter";
            this.cboPrinter.Size = new System.Drawing.Size(173, 21);
            this.cboPrinter.TabIndex = 17;
            this.cboPrinter.Text = "Máy in";
            this.cboPrinter.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cboPrinter.SelectedIndexChanged += new System.EventHandler(this.cboPrinter_SelectedIndexChanged);
            // 
            // toolTip1
            // 
            this.toolTip1.IsBalloon = true;
            this.toolTip1.ToolTipTitle = "Trợ giúp";
            // 
            // cmdCalculator
            // 
            this.cmdCalculator.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdCalculator.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdCalculator.Image = ((System.Drawing.Image)(resources.GetObject("cmdCalculator.Image")));
            this.cmdCalculator.ImageSize = new System.Drawing.Size(20, 20);
            this.cmdCalculator.Location = new System.Drawing.Point(584, 6);
            this.cmdCalculator.Name = "cmdCalculator";
            this.cmdCalculator.Size = new System.Drawing.Size(36, 25);
            this.cmdCalculator.TabIndex = 18;
            this.toolTip1.SetToolTip(this.cmdCalculator, "Máy tính ");
            this.cmdCalculator.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdCalculator.Click += new System.EventHandler(this.cmdCalculator_Click);
            // 
            // cmdConfigKySo
            // 
            this.cmdConfigKySo.Font = new System.Drawing.Font("Arial", 9F);
            this.cmdConfigKySo.Image = ((System.Drawing.Image)(resources.GetObject("cmdConfigKySo.Image")));
            this.cmdConfigKySo.ImageSize = new System.Drawing.Size(20, 20);
            this.cmdConfigKySo.Location = new System.Drawing.Point(3, 2);
            this.cmdConfigKySo.Name = "cmdConfigKySo";
            this.cmdConfigKySo.Size = new System.Drawing.Size(35, 35);
            this.cmdConfigKySo.TabIndex = 454;
            this.toolTip1.SetToolTip(this.cmdConfigKySo, "Cấu hình chức năng thăm khám");
            this.cmdConfigKySo.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdConfigKySo.Click += new System.EventHandler(this.cmdConfigKySo_Click);
            // 
            // cmdKySolai
            // 
            this.cmdKySolai.Font = new System.Drawing.Font("Arial", 9F);
            this.cmdKySolai.Image = ((System.Drawing.Image)(resources.GetObject("cmdKySolai.Image")));
            this.cmdKySolai.ImageSize = new System.Drawing.Size(20, 20);
            this.cmdKySolai.Location = new System.Drawing.Point(44, 2);
            this.cmdKySolai.Name = "cmdKySolai";
            this.cmdKySolai.Size = new System.Drawing.Size(111, 35);
            this.cmdKySolai.TabIndex = 455;
            this.cmdKySolai.Text = "Ký số lại";
            this.toolTip1.SetToolTip(this.cmdKySolai, "Ký lại");
            this.cmdKySolai.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdKySolai.Click += new System.EventHandler(this.cmdKySolai_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.reportTitle1);
            this.panel1.Controls.Add(this.cmdExcel);
            this.panel1.Controls.Add(this.cmdCalculator);
            this.panel1.Controls.Add(this.cmdTrinhKy);
            this.panel1.Controls.Add(this.cboPrinter);
            this.panel1.Controls.Add(this.cmdPrint);
            this.panel1.Controls.Add(this.lblPageCopy);
            this.panel1.Controls.Add(this.txtCopyPage);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1014, 35);
            this.panel1.TabIndex = 22;
            // 
            // reportTitle1
            // 
            this.reportTitle1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.reportTitle1.Location = new System.Drawing.Point(0, 2);
            this.reportTitle1.MA_BAOCAO = null;
            this.reportTitle1.Name = "reportTitle1";
            this.reportTitle1.Phimtat = "Phím tắt";
            this.reportTitle1.PicImg = ((System.Drawing.Image)(resources.GetObject("reportTitle1.PicImg")));
            this.reportTitle1.ShortcutAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.reportTitle1.ShortcutFont = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reportTitle1.showHelp = false;
            this.reportTitle1.Size = new System.Drawing.Size(494, 33);
            this.reportTitle1.TabIndex = 21;
            this.reportTitle1.TIEUDE = "TIÊU ĐỀ BÁO CÁO";
            this.reportTitle1.TitleFont = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // tabinphieu
            // 
            this.tabinphieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabinphieu.Location = new System.Drawing.Point(0, 0);
            this.tabinphieu.Name = "tabinphieu";
            this.tabinphieu.Size = new System.Drawing.Size(1018, 717);
            this.tabinphieu.TabIndex = 24;
            this.tabinphieu.TabPages.AddRange(new Janus.Windows.UI.Tab.UITabPage[] {
            this.tabReport,
            this.tabPdf});
            // 
            // tabReport
            // 
            this.tabReport.Controls.Add(this.crptViewer);
            this.tabReport.Controls.Add(this.panel1);
            this.tabReport.Location = new System.Drawing.Point(1, 21);
            this.tabReport.Name = "tabReport";
            this.tabReport.Size = new System.Drawing.Size(1014, 693);
            this.tabReport.TabStop = true;
            this.tabReport.Text = "Thông tin in phiếu";
            // 
            // crptViewer
            // 
            this.crptViewer.ActiveViewIndex = -1;
            this.crptViewer.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.crptViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crptViewer.Cursor = System.Windows.Forms.Cursors.Default;
            this.crptViewer.DisplayBackgroundEdge = false;
            this.crptViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crptViewer.EnableDrillDown = false;
            this.crptViewer.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.crptViewer.Location = new System.Drawing.Point(0, 35);
            this.crptViewer.Name = "crptViewer";
            this.crptViewer.SelectionFormula = "";
            this.crptViewer.ShowCloseButton = false;
            this.crptViewer.ShowGroupTreeButton = false;
            this.crptViewer.ShowLogo = false;
            this.crptViewer.ShowParameterPanelButton = false;
            this.crptViewer.ShowPrintButton = false;
            this.crptViewer.ShowRefreshButton = false;
            this.crptViewer.Size = new System.Drawing.Size(1014, 658);
            this.crptViewer.TabIndex = 24;
            this.crptViewer.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            this.crptViewer.ViewTimeSelectionFormula = "";
            // 
            // tabPdf
            // 
            this.tabPdf.Controls.Add(this.panel3);
            this.tabPdf.Controls.Add(this.panel2);
            this.tabPdf.Location = new System.Drawing.Point(1, 21);
            this.tabPdf.Name = "tabPdf";
            this.tabPdf.Size = new System.Drawing.Size(1014, 693);
            this.tabPdf.TabStop = true;
            this.tabPdf.Text = "Thông tin File PDF";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.radPdfViewer1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 40);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1014, 653);
            this.panel3.TabIndex = 25;
            // 
            // radPdfViewer1
            // 
            this.radPdfViewer1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.radPdfViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.radPdfViewer1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radPdfViewer1.Location = new System.Drawing.Point(0, 0);
            this.radPdfViewer1.Margin = new System.Windows.Forms.Padding(2);
            this.radPdfViewer1.Name = "radPdfViewer1";
            // 
            // 
            // 
            this.radPdfViewer1.RootElement.ControlBounds = new System.Drawing.Rectangle(0, 0, 200, 200);
            this.radPdfViewer1.Size = new System.Drawing.Size(1014, 653);
            this.radPdfViewer1.TabIndex = 1;
            this.radPdfViewer1.ThumbnailsScaleFactor = 0.15F;
            this.radPdfViewer1.DoubleClick += new System.EventHandler(this.radPdfViewer1_DoubleClick);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.uiComboBox1);
            this.panel2.Controls.Add(this.cmdKySolai);
            this.panel2.Controls.Add(this.cmdConfigKySo);
            this.panel2.Controls.Add(this.cboPrint2);
            this.panel2.Controls.Add(this.cmdPrint2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.txtsoluong2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1014, 40);
            this.panel2.TabIndex = 24;
            // 
            // cboPrint2
            // 
            this.cboPrint2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPrint2.ComboStyle = Janus.Windows.EditControls.ComboStyle.DropDownList;
            this.cboPrint2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPrint2.Location = new System.Drawing.Point(758, 9);
            this.cboPrint2.Name = "cboPrint2";
            this.cboPrint2.Size = new System.Drawing.Size(173, 21);
            this.cboPrint2.TabIndex = 21;
            this.cboPrint2.Text = "Máy in";
            this.cboPrint2.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            // 
            // cmdPrint2
            // 
            this.cmdPrint2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdPrint2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdPrint2.Image = ((System.Drawing.Image)(resources.GetObject("cmdPrint2.Image")));
            this.cmdPrint2.ImageSize = new System.Drawing.Size(20, 20);
            this.cmdPrint2.Location = new System.Drawing.Point(937, 7);
            this.cmdPrint2.Name = "cmdPrint2";
            this.cmdPrint2.Office2007ColorScheme = Janus.Windows.UI.Office2007ColorScheme.Custom;
            this.cmdPrint2.Office2007CustomColor = System.Drawing.Color.White;
            this.cmdPrint2.Size = new System.Drawing.Size(68, 25);
            this.cmdPrint2.TabIndex = 19;
            this.cmdPrint2.Text = "In";
            this.cmdPrint2.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdPrint2.Click += new System.EventHandler(this.cmdPrint2_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(632, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 15);
            this.label1.TabIndex = 20;
            this.label1.Text = "Số lượng in:";
            // 
            // txtsoluong2
            // 
            this.txtsoluong2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtsoluong2.BackColor = System.Drawing.Color.White;
            this.txtsoluong2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsoluong2.Location = new System.Drawing.Point(712, 8);
            this.txtsoluong2.Name = "txtsoluong2";
            this.txtsoluong2.Numeric = true;
            this.txtsoluong2.Size = new System.Drawing.Size(40, 23);
            this.txtsoluong2.TabIndex = 18;
            this.txtsoluong2.Text = "1";
            this.txtsoluong2.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtsoluong2.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // uiComboBox1
            // 
            this.uiComboBox1.ComboStyle = Janus.Windows.EditControls.ComboStyle.DropDownList;
            this.uiComboBox1.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiComboBox1.Location = new System.Drawing.Point(241, 10);
            this.uiComboBox1.Name = "uiComboBox1";
            this.uiComboBox1.Size = new System.Drawing.Size(247, 21);
            this.uiComboBox1.TabIndex = 456;
            this.uiComboBox1.Text = "Máy in";
            this.uiComboBox1.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(187, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 15);
            this.label2.TabIndex = 457;
            this.label2.Text = "Chữ ký:";
            // 
            // frmPrintPreview
            // 
            this.AcceptButton = this.cmdPrint;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1018, 740);
            this.Controls.Add(this.tabinphieu);
            this.Controls.Add(this.uiStatusBar1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmPrintPreview";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Xem trước khi in";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmPrintPreview_FormClosing);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tabinphieu)).EndInit();
            this.tabinphieu.ResumeLayout(false);
            this.tabReport.ResumeLayout(false);
            this.tabPdf.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.radPdfViewer1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.EditControls.UIButton cmdTrinhKy;
        private Janus.Windows.EditControls.UIButton cmdExcel;
        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        private Janus.Windows.EditControls.UIButton cmdPrint;
        private System.Windows.Forms.Label lblPageCopy;
        private Janus.Windows.EditControls.UIComboBox cboPrinter;
        private System.Windows.Forms.ToolTip toolTip1;
        private Janus.Windows.EditControls.UIButton cmdCalculator;
        public Janus.Windows.GridEX.EditControls.MaskedEditBox txtCopyPage;
        private System.Windows.Forms.Panel panel1;
        private ReportTitle reportTitle1;
        private Janus.Windows.UI.Tab.UITab tabinphieu;
        private Janus.Windows.UI.Tab.UITabPage tabReport;
        public CrystalDecisions.Windows.Forms.CrystalReportViewer crptViewer;
        private Janus.Windows.UI.Tab.UITabPage tabPdf;
        private System.Windows.Forms.Panel panel3;
        private Telerik.WinControls.UI.RadPdfViewer radPdfViewer1;
        private System.Windows.Forms.Panel panel2;
        private Janus.Windows.EditControls.UIComboBox cboPrint2;
        private Janus.Windows.EditControls.UIButton cmdPrint2;
        private System.Windows.Forms.Label label1;
        public Janus.Windows.GridEX.EditControls.MaskedEditBox txtsoluong2;
        private Janus.Windows.EditControls.UIButton cmdConfigKySo;
        private Janus.Windows.EditControls.UIButton cmdKySolai;
        private System.Windows.Forms.Label label2;
        private Janus.Windows.EditControls.UIComboBox uiComboBox1;

    }
}