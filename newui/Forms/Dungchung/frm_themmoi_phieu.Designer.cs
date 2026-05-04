using VNS.HIS.UCs;

namespace VNS.HIS.UI.Forms.Dungchung
{
    partial class frm_themmoi_phieu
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
            Janus.Windows.UI.StatusBar.UIStatusBarPanel uiStatusBarPanel3 = new Janus.Windows.UI.StatusBar.UIStatusBarPanel();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_themmoi_phieu));
            this.uiStatusBar1 = new Janus.Windows.UI.StatusBar.UIStatusBar();
            this.cmdNew = new Janus.Windows.EditControls.UIButton();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.txtloaiphieu = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.label1 = new System.Windows.Forms.Label();
            this.grpControl = new Janus.Windows.EditControls.UIGroupBox();
            this.txtemrmaphieu = new VNS.HIS.UCs.AutoCompleteTextbox();
            this.txtidFile = new Janus.Windows.GridEX.EditControls.MaskedEditBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dtInput_Date = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.txtPathFile = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMoTa = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmdChoose = new Janus.Windows.EditControls.UIButton();
            this.txttenphieuhis = new Janus.Windows.GridEX.EditControls.EditBox();
            ((System.ComponentModel.ISupportInitialize)(this.grpControl)).BeginInit();
            this.grpControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiStatusBar1
            // 
            this.uiStatusBar1.Font = new System.Drawing.Font("Arial", 9F);
            this.uiStatusBar1.Location = new System.Drawing.Point(0, 461);
            this.uiStatusBar1.Name = "uiStatusBar1";
            uiStatusBarPanel1.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel1.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel1.Key = "";
            uiStatusBarPanel1.ProgressBarValue = 0;
            uiStatusBarPanel1.Text = "Ctrl+N: Thêm mới";
            uiStatusBarPanel1.Width = 113;
            uiStatusBarPanel2.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel2.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel2.Key = "";
            uiStatusBarPanel2.ProgressBarValue = 0;
            uiStatusBarPanel2.Text = "Ctrl+S: Lưu thông tin ";
            uiStatusBarPanel2.Width = 130;
            uiStatusBarPanel3.AutoSize = System.Windows.Forms.StatusBarPanelAutoSize.Contents;
            uiStatusBarPanel3.BorderColor = System.Drawing.Color.Empty;
            uiStatusBarPanel3.Key = "";
            uiStatusBarPanel3.ProgressBarValue = 0;
            uiStatusBarPanel3.Text = "Esc:Thoát Form ";
            uiStatusBarPanel3.Width = 105;
            this.uiStatusBar1.Panels.AddRange(new Janus.Windows.UI.StatusBar.UIStatusBarPanel[] {
            uiStatusBarPanel1,
            uiStatusBarPanel2,
            uiStatusBarPanel3});
            this.uiStatusBar1.Size = new System.Drawing.Size(618, 25);
            this.uiStatusBar1.TabIndex = 5;
            this.uiStatusBar1.VisualStyle = Janus.Windows.UI.VisualStyle.OfficeXP;
            // 
            // cmdNew
            // 
            this.cmdNew.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.cmdNew.Image = ((System.Drawing.Image)(resources.GetObject("cmdNew.Image")));
            this.cmdNew.Location = new System.Drawing.Point(122, 408);
            this.cmdNew.Name = "cmdNew";
            this.cmdNew.Size = new System.Drawing.Size(130, 47);
            this.cmdNew.TabIndex = 8;
            this.cmdNew.Text = "Thêm mới";
            this.cmdNew.Click += new System.EventHandler(this.cmdNew_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.cmdExit.Image = ((System.Drawing.Image)(resources.GetObject("cmdExit.Image")));
            this.cmdExit.Location = new System.Drawing.Point(394, 408);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(130, 47);
            this.cmdExit.TabIndex = 7;
            this.cmdExit.Text = "Thoát(Esc)";
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.cmdSave.Image = ((System.Drawing.Image)(resources.GetObject("cmdSave.Image")));
            this.cmdSave.Location = new System.Drawing.Point(258, 408);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(130, 47);
            this.cmdSave.TabIndex = 6;
            this.cmdSave.Text = "&Lưu lại";
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(12, 94);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Mã phiếu EMR:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(12, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Loại phiếu:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMessage
            // 
            this.lblMessage.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblMessage.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic);
            this.lblMessage.Location = new System.Drawing.Point(3, 362);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(612, 35);
            this.lblMessage.TabIndex = 8;
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtloaiphieu
            // 
            this.txtloaiphieu._backcolor = System.Drawing.SystemColors.Control;
            this.txtloaiphieu._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtloaiphieu._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtloaiphieu.AddValues = true;
            this.txtloaiphieu.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtloaiphieu.AutoCompleteList")));
            this.txtloaiphieu.CaseSensitive = false;
            this.txtloaiphieu.CompareNoID = true;
            this.txtloaiphieu.DefaultCode = "";
            this.txtloaiphieu.DefaultID = "-1";
            this.txtloaiphieu.Drug_ID = null;
            this.txtloaiphieu.ExtraWidth = 0;
            this.txtloaiphieu.FillValueAfterSelect = false;
            this.txtloaiphieu.Font = new System.Drawing.Font("Arial", 10F);
            this.txtloaiphieu.LOAI_DANHMUC = "NHOMBAOCAO";
            this.txtloaiphieu.Location = new System.Drawing.Point(109, 65);
            this.txtloaiphieu.MaxHeight = 100;
            this.txtloaiphieu.MinTypedCharacters = 2;
            this.txtloaiphieu.MyCode = "-1";
            this.txtloaiphieu.MyID = "-1";
            this.txtloaiphieu.Name = "txtloaiphieu";
            this.txtloaiphieu.RaiseEvent = true;
            this.txtloaiphieu.RaiseEventEnter = true;
            this.txtloaiphieu.RaiseEventEnterWhenEmpty = true;
            this.txtloaiphieu.SelectedIndex = -1;
            this.txtloaiphieu.Size = new System.Drawing.Size(452, 23);
            this.txtloaiphieu.splitChar = '@';
            this.txtloaiphieu.splitCharIDAndCode = '#';
            this.txtloaiphieu.TabIndex = 11;
            this.txtloaiphieu.TakeCode = false;
            this.txtloaiphieu.txtMyCode = null;
            this.txtloaiphieu.txtMyCode_Edit = null;
            this.txtloaiphieu.txtMyID = null;
            this.txtloaiphieu.txtMyID_Edit = null;
            this.txtloaiphieu.txtMyName = null;
            this.txtloaiphieu.txtMyName_Edit = null;
            this.txtloaiphieu.txtNext = null;
            this.txtloaiphieu._OnEnterMe += new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung.OnEnterMe(this.txtloaiphieu__OnEnterMe);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(609, 35);
            this.label1.TabIndex = 12;
            this.label1.Text = "THÔNG TIN PHIẾU ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpControl
            // 
            this.grpControl.Controls.Add(this.txtemrmaphieu);
            this.grpControl.Controls.Add(this.txtidFile);
            this.grpControl.Controls.Add(this.label6);
            this.grpControl.Controls.Add(this.dtInput_Date);
            this.grpControl.Controls.Add(this.txtPathFile);
            this.grpControl.Controls.Add(this.label5);
            this.grpControl.Controls.Add(this.txtMoTa);
            this.grpControl.Controls.Add(this.label2);
            this.grpControl.Controls.Add(this.cmdChoose);
            this.grpControl.Controls.Add(this.label1);
            this.grpControl.Controls.Add(this.txtloaiphieu);
            this.grpControl.Controls.Add(this.lblMessage);
            this.grpControl.Controls.Add(this.label3);
            this.grpControl.Controls.Add(this.label4);
            this.grpControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpControl.Font = new System.Drawing.Font("Arial", 9F);
            this.grpControl.Location = new System.Drawing.Point(0, 0);
            this.grpControl.Name = "grpControl";
            this.grpControl.Size = new System.Drawing.Size(618, 400);
            this.grpControl.TabIndex = 10;
            // 
            // txtemrmaphieu
            // 
            this.txtemrmaphieu._backcolor = System.Drawing.SystemColors.Control;
            this.txtemrmaphieu._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtemrmaphieu._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtemrmaphieu.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtemrmaphieu.AutoCompleteList")));
            this.txtemrmaphieu.CaseSensitive = false;
            this.txtemrmaphieu.CompareNoID = true;
            this.txtemrmaphieu.DefaultCode = "";
            this.txtemrmaphieu.DefaultID = "-1";
            this.txtemrmaphieu.Drug_ID = null;
            this.txtemrmaphieu.ExtraWidth = 0;
            this.txtemrmaphieu.FillValueAfterSelect = false;
            this.txtemrmaphieu.Location = new System.Drawing.Point(109, 92);
            this.txtemrmaphieu.MaxHeight = -1;
            this.txtemrmaphieu.MinTypedCharacters = 2;
            this.txtemrmaphieu.MyCode = "-1";
            this.txtemrmaphieu.MyID = "-1";
            this.txtemrmaphieu.MyText = "";
            this.txtemrmaphieu.Name = "txtemrmaphieu";
            this.txtemrmaphieu.RaiseEvent = true;
            this.txtemrmaphieu.RaiseEventEnter = true;
            this.txtemrmaphieu.RaiseEventEnterWhenEmpty = false;
            this.txtemrmaphieu.SelectedIndex = -1;
            this.txtemrmaphieu.Size = new System.Drawing.Size(452, 21);
            this.txtemrmaphieu.splitChar = '@';
            this.txtemrmaphieu.splitCharIDAndCode = '#';
            this.txtemrmaphieu.TabIndex = 529;
            this.txtemrmaphieu.TakeCode = false;
            this.txtemrmaphieu.txtMyCode = null;
            this.txtemrmaphieu.txtMyCode_Edit = null;
            this.txtemrmaphieu.txtMyID = null;
            this.txtemrmaphieu.txtMyID_Edit = null;
            this.txtemrmaphieu.txtMyName = null;
            this.txtemrmaphieu.txtMyName_Edit = null;
            this.txtemrmaphieu.txtNext = null;
            // 
            // txtidFile
            // 
            this.txtidFile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtidFile.BackColor = System.Drawing.Color.White;
            this.txtidFile.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.txtidFile.Location = new System.Drawing.Point(493, 65);
            this.txtidFile.Name = "txtidFile";
            this.txtidFile.Numeric = true;
            this.txtidFile.Size = new System.Drawing.Size(68, 23);
            this.txtidFile.TabIndex = 528;
            this.txtidFile.Text = "1";
            this.txtidFile.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtidFile.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(-1, 329);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(107, 20);
            this.label6.TabIndex = 527;
            this.label6.Text = "Phiếu ngày:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtInput_Date
            // 
            this.dtInput_Date.CustomFormat = "dd/MM/yyyy";
            this.dtInput_Date.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dtInput_Date.DropDownCalendar.FirstMonth = new System.DateTime(2022, 9, 1, 0, 0, 0, 0);
            this.dtInput_Date.DropDownCalendar.Name = "";
            this.dtInput_Date.DropDownCalendar.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            this.dtInput_Date.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.dtInput_Date.Location = new System.Drawing.Point(109, 330);
            this.dtInput_Date.Name = "dtInput_Date";
            this.dtInput_Date.ShowUpDown = true;
            this.dtInput_Date.Size = new System.Drawing.Size(121, 21);
            this.dtInput_Date.TabIndex = 526;
            this.dtInput_Date.TabStop = false;
            this.dtInput_Date.Value = new System.DateTime(2013, 8, 10, 0, 0, 0, 0);
            this.dtInput_Date.VisualStyle = Janus.Windows.CalendarCombo.VisualStyle.Office2003;
            this.dtInput_Date.ValueChanged += new System.EventHandler(this.dtInput_Date_ValueChanged);
            // 
            // txtPathFile
            // 
            this.txtPathFile.Location = new System.Drawing.Point(109, 117);
            this.txtPathFile.MaxLength = 255;
            this.txtPathFile.Multiline = true;
            this.txtPathFile.Name = "txtPathFile";
            this.txtPathFile.ReadOnly = true;
            this.txtPathFile.Size = new System.Drawing.Size(452, 39);
            this.txtPathFile.TabIndex = 525;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(-1, 161);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 20);
            this.label5.TabIndex = 524;
            this.label5.Text = "Mô tả thêm:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtMoTa
            // 
            this.txtMoTa.Location = new System.Drawing.Point(109, 161);
            this.txtMoTa.MaxLength = 255;
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(452, 163);
            this.txtMoTa.TabIndex = 523;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(12, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 20);
            this.label2.TabIndex = 522;
            this.label2.Text = "Chọn File:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmdChoose
            // 
            this.cmdChoose.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.cmdChoose.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdChoose.Location = new System.Drawing.Point(563, 120);
            this.cmdChoose.Name = "cmdChoose";
            this.cmdChoose.Size = new System.Drawing.Size(45, 29);
            this.cmdChoose.TabIndex = 521;
            this.cmdChoose.Text = "......";
            this.cmdChoose.ToolTipText = "Chọn file đường dẫn";
            this.cmdChoose.Click += new System.EventHandler(this.cmdChoose_Click);
            // 
            // txttenphieuhis
            // 
            this.txttenphieuhis.Font = new System.Drawing.Font("Arial", 10F);
            this.txttenphieuhis.Location = new System.Drawing.Point(102, 88);
            this.txttenphieuhis.MaxLength = 50;
            this.txttenphieuhis.Name = "txttenphieuhis";
            this.txttenphieuhis.Size = new System.Drawing.Size(452, 23);
            this.txttenphieuhis.TabIndex = 10;
            // 
            // frm_themmoi_phieu
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(618, 486);
            this.Controls.Add(this.grpControl);
            this.Controls.Add(this.cmdNew);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.uiStatusBar1);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.KeyPreview = true;
            this.Name = "frm_themmoi_phieu";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.frm_themmoi_phieu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grpControl)).EndInit();
            this.grpControl.ResumeLayout(false);
            this.grpControl.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.UI.StatusBar.UIStatusBar uiStatusBar1;
        private Janus.Windows.EditControls.UIButton cmdNew;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblMessage;
        public AutoCompleteTextbox_Danhmucchung txtloaiphieu;
        private System.Windows.Forms.Label label1;
        private Janus.Windows.EditControls.UIGroupBox grpControl;
        private Janus.Windows.GridEX.EditControls.EditBox txttenphieuhis;
        private Janus.Windows.EditControls.UIButton cmdChoose;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private Janus.Windows.GridEX.EditControls.EditBox txtMoTa;
        private Janus.Windows.GridEX.EditControls.EditBox txtPathFile;
        private System.Windows.Forms.Label label6;
        private Janus.Windows.CalendarCombo.CalendarCombo dtInput_Date;
        public Janus.Windows.GridEX.EditControls.MaskedEditBox txtidFile;
        private AutoCompleteTextbox txtemrmaphieu;
    }
}