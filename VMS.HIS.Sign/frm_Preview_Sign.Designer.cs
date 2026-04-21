using System.ComponentModel;
using System.Windows.Forms;

namespace VMS.HIS.Sign
{
    partial class frm_Preview_Sign
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSessionManager = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAuditLog = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSignatureImage = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAdminRegister = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogoutAll = new System.Windows.Forms.ToolStripMenuItem();
            this.panelLoginBanner = new System.Windows.Forms.Panel();
            this.lblBannerIcon = new System.Windows.Forms.Label();
            this.lblBannerUser = new System.Windows.Forms.Label();
            this.lblBannerInfo = new System.Windows.Forms.Label();
            this.btnLoginQuick = new System.Windows.Forms.Button();
            this.btnSwitchUser = new System.Windows.Forms.Button();
            this.btnLogoutQuick = new System.Windows.Forms.Button();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnOpen = new System.Windows.Forms.ToolStripButton();
            this.lblSignMethod = new System.Windows.Forms.ToolStripLabel();
            this.cbxSignMethod = new System.Windows.Forms.ToolStripComboBox();
            this.sepSign = new System.Windows.Forms.ToolStripSeparator();
            this.btnSign = new System.Windows.Forms.ToolStripButton();
            this.btnMultiSign = new System.Windows.Forms.ToolStripButton();
            this.btnViewSignatures = new System.Windows.Forms.ToolStripButton();
            this.btnResign = new System.Windows.Forms.ToolStripButton();
            this.btnPrint = new System.Windows.Forms.ToolStripButton();
            this.btnDownload = new System.Windows.Forms.ToolStripButton();
            this.sep1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnZoomOut = new System.Windows.Forms.ToolStripButton();
            this.lblZoom = new System.Windows.Forms.ToolStripLabel();
            this.btnZoomIn = new System.Windows.Forms.ToolStripButton();
            this.btnZoomFit = new System.Windows.Forms.ToolStripButton();
            this.sep2 = new System.Windows.Forms.ToolStripSeparator();
            this.lblFile = new System.Windows.Forms.ToolStripLabel();
            this.panelPickMode = new System.Windows.Forms.Panel();
            this.lblPickTitle = new System.Windows.Forms.Label();
            this.lblPickInstruction = new System.Windows.Forms.Label();
            this.btnPickConfirm = new System.Windows.Forms.Button();
            this.btnPickCancel = new System.Windows.Forms.Button();
            this.panelViewer = new System.Windows.Forms.Panel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblSession = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblPage = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTools});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1150, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Visible = false;
            // 
            // mnuTools
            // 
            this.mnuTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSessionManager,
            this.mnuAuditLog,
            this.mnuSignatureImage,
            this.mnuAdminRegister,
            this.mnuLogoutAll});
            this.mnuTools.Name = "mnuTools";
            this.mnuTools.Size = new System.Drawing.Size(79, 20);
            this.mnuTools.Text = "🛠 Công cụ";
            // 
            // mnuSessionManager
            // 
            this.mnuSessionManager.Name = "mnuSessionManager";
            this.mnuSessionManager.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.mnuSessionManager.Size = new System.Drawing.Size(285, 22);
            this.mnuSessionManager.Text = "🔐 Quản lý Session đang cache...";
            this.mnuSessionManager.Click += new System.EventHandler(this.mnuSessionManager_Click);
            // 
            // mnuAuditLog
            // 
            this.mnuAuditLog.Name = "mnuAuditLog";
            this.mnuAuditLog.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L)));
            this.mnuAuditLog.Size = new System.Drawing.Size(285, 22);
            this.mnuAuditLog.Text = "📋 Nhật ký ký số (Audit Log)...";
            this.mnuAuditLog.Click += new System.EventHandler(this.mnuAuditLog_Click);
            // 
            // mnuSignatureImage
            // 
            this.mnuSignatureImage.Name = "mnuSignatureImage";
            this.mnuSignatureImage.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.I)));
            this.mnuSignatureImage.Size = new System.Drawing.Size(285, 22);
            this.mnuSignatureImage.Text = "🖼 Ảnh chữ ký của tôi...";
            this.mnuSignatureImage.Click += new System.EventHandler(this.mnuSignatureImage_Click);
            // 
            // mnuAdminRegister
            // 
            this.mnuAdminRegister.Name = "mnuAdminRegister";
            this.mnuAdminRegister.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.mnuAdminRegister.Size = new System.Drawing.Size(285, 22);
            this.mnuAdminRegister.Text = "👥 Quản lý đăng ký ký số...";
            this.mnuAdminRegister.Click += new System.EventHandler(this.mnuAdminRegister_Click);
            // 
            // mnuLogoutAll
            // 
            this.mnuLogoutAll.Name = "mnuLogoutAll";
            this.mnuLogoutAll.Size = new System.Drawing.Size(285, 22);
            this.mnuLogoutAll.Text = "🚪 Đăng xuất toàn bộ";
            this.mnuLogoutAll.Click += new System.EventHandler(this.mnuLogoutAll_Click);
            // 
            // panelLoginBanner
            // 
            this.panelLoginBanner.Location = new System.Drawing.Point(0, 0);
            this.panelLoginBanner.Name = "panelLoginBanner";
            this.panelLoginBanner.Size = new System.Drawing.Size(0, 0);
            this.panelLoginBanner.TabIndex = 0;
            this.panelLoginBanner.Visible = false;
            // 
            // lblBannerIcon
            // 
            this.lblBannerIcon.Location = new System.Drawing.Point(0, 0);
            this.lblBannerIcon.Name = "lblBannerIcon";
            this.lblBannerIcon.Size = new System.Drawing.Size(100, 23);
            this.lblBannerIcon.TabIndex = 0;
            this.lblBannerIcon.Visible = false;
            // 
            // lblBannerUser
            // 
            this.lblBannerUser.Location = new System.Drawing.Point(0, 0);
            this.lblBannerUser.Name = "lblBannerUser";
            this.lblBannerUser.Size = new System.Drawing.Size(100, 23);
            this.lblBannerUser.TabIndex = 0;
            this.lblBannerUser.Visible = false;
            // 
            // lblBannerInfo
            // 
            this.lblBannerInfo.Location = new System.Drawing.Point(0, 0);
            this.lblBannerInfo.Name = "lblBannerInfo";
            this.lblBannerInfo.Size = new System.Drawing.Size(100, 23);
            this.lblBannerInfo.TabIndex = 0;
            this.lblBannerInfo.Visible = false;
            // 
            // btnLoginQuick
            // 
            this.btnLoginQuick.Location = new System.Drawing.Point(0, 0);
            this.btnLoginQuick.Name = "btnLoginQuick";
            this.btnLoginQuick.Size = new System.Drawing.Size(75, 23);
            this.btnLoginQuick.TabIndex = 0;
            this.btnLoginQuick.Visible = false;
            this.btnLoginQuick.Click += new System.EventHandler(this.btnLoginQuick_Click);
            // 
            // btnSwitchUser
            // 
            this.btnSwitchUser.Location = new System.Drawing.Point(0, 0);
            this.btnSwitchUser.Name = "btnSwitchUser";
            this.btnSwitchUser.Size = new System.Drawing.Size(75, 23);
            this.btnSwitchUser.TabIndex = 0;
            this.btnSwitchUser.Visible = false;
            this.btnSwitchUser.Click += new System.EventHandler(this.btnSwitchUser_Click);
            // 
            // btnLogoutQuick
            // 
            this.btnLogoutQuick.Location = new System.Drawing.Point(0, 0);
            this.btnLogoutQuick.Name = "btnLogoutQuick";
            this.btnLogoutQuick.Size = new System.Drawing.Size(75, 23);
            this.btnLogoutQuick.TabIndex = 0;
            this.btnLogoutQuick.Visible = false;
            this.btnLogoutQuick.Click += new System.EventHandler(this.btnLogoutQuick_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnOpen,
            this.lblSignMethod,
            this.cbxSignMethod,
            this.sepSign,
            this.btnSign,
            this.btnMultiSign,
            this.btnViewSignatures,
            this.btnResign,
            this.btnPrint,
            this.btnDownload,
            this.sep1,
            this.btnZoomOut,
            this.lblZoom,
            this.btnZoomIn,
            this.btnZoomFit,
            this.sep2,
            this.lblFile});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1150, 25);
            this.toolStrip1.TabIndex = 1;
            // 
            // btnOpen
            // 
            this.btnOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnOpen.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(68, 22);
            this.btnOpen.Text = "📂 Mở PDF";
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // lblSignMethod
            // 
            this.lblSignMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSignMethod.Name = "lblSignMethod";
            this.lblSignMethod.Size = new System.Drawing.Size(90, 22);
            this.lblSignMethod.Text = "  Hình thức ký: ";
            // 
            // cbxSignMethod
            // 
            this.cbxSignMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxSignMethod.Name = "cbxSignMethod";
            this.cbxSignMethod.Size = new System.Drawing.Size(150, 25);
            this.cbxSignMethod.ToolTipText = "Chọn hình thức ký trước khi bấm \'Ký 1 người\'";
            // 
            // sepSign
            // 
            this.sepSign.Name = "sepSign";
            this.sepSign.Size = new System.Drawing.Size(6, 25);
            // 
            // btnSign
            // 
            this.btnSign.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSign.Enabled = false;
            this.btnSign.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSign.Name = "btnSign";
            this.btnSign.Size = new System.Drawing.Size(81, 22);
            this.btnSign.Text = "✍ Ký 1 người";
            this.btnSign.Click += new System.EventHandler(this.btnSign_Click);
            // 
            // btnMultiSign
            // 
            this.btnMultiSign.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnMultiSign.Enabled = false;
            this.btnMultiSign.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMultiSign.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnMultiSign.Name = "btnMultiSign";
            this.btnMultiSign.Size = new System.Drawing.Size(111, 22);
            this.btnMultiSign.Text = "👥 Ký nhiều người";
            this.btnMultiSign.Click += new System.EventHandler(this.btnMultiSign_Click);
            // 
            // btnViewSignatures
            // 
            this.btnViewSignatures.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnViewSignatures.Enabled = false;
            this.btnViewSignatures.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnViewSignatures.Name = "btnViewSignatures";
            this.btnViewSignatures.Size = new System.Drawing.Size(88, 22);
            this.btnViewSignatures.Text = "🔍 Xem chữ ký";
            this.btnViewSignatures.Click += new System.EventHandler(this.btnViewSignatures_Click);
            // 
            // btnResign
            // 
            this.btnResign.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnResign.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnResign.ForeColor = System.Drawing.Color.DarkOrange;
            this.btnResign.Name = "btnResign";
            this.btnResign.Size = new System.Drawing.Size(53, 22);
            this.btnResign.Text = "🔄 Ký lại";
            this.btnResign.ToolTipText = "Xóa chữ ký hiện tại và tạo file mới từ báo cáo gốc";
            this.btnResign.Visible = false;
            this.btnResign.Click += new System.EventHandler(this.btnResign_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnPrint.Enabled = false;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(36, 22);
            this.btnPrint.Text = "🖨 In";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnDownload
            // 
            this.btnDownload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnDownload.Enabled = false;
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(73, 22);
            this.btnDownload.Text = "⬇ Tải xuống";
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);
            // 
            // sep1
            // 
            this.sep1.Name = "sep1";
            this.sep1.Size = new System.Drawing.Size(6, 25);
            // 
            // btnZoomOut
            // 
            this.btnZoomOut.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnZoomOut.Enabled = false;
            this.btnZoomOut.Name = "btnZoomOut";
            this.btnZoomOut.Size = new System.Drawing.Size(23, 22);
            this.btnZoomOut.Text = "➖";
            this.btnZoomOut.Click += new System.EventHandler(this.btnZoomOut_Click);
            // 
            // lblZoom
            // 
            this.lblZoom.Name = "lblZoom";
            this.lblZoom.Size = new System.Drawing.Size(35, 22);
            this.lblZoom.Text = "100%";
            // 
            // btnZoomIn
            // 
            this.btnZoomIn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnZoomIn.Enabled = false;
            this.btnZoomIn.Name = "btnZoomIn";
            this.btnZoomIn.Size = new System.Drawing.Size(23, 22);
            this.btnZoomIn.Text = "➕";
            this.btnZoomIn.Click += new System.EventHandler(this.btnZoomIn_Click);
            // 
            // btnZoomFit
            // 
            this.btnZoomFit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnZoomFit.Enabled = false;
            this.btnZoomFit.Name = "btnZoomFit";
            this.btnZoomFit.Size = new System.Drawing.Size(39, 22);
            this.btnZoomFit.Text = "🔲 Fit";
            this.btnZoomFit.Click += new System.EventHandler(this.btnZoomFit_Click);
            // 
            // sep2
            // 
            this.sep2.Name = "sep2";
            this.sep2.Size = new System.Drawing.Size(6, 25);
            // 
            // lblFile
            // 
            this.lblFile.ForeColor = System.Drawing.Color.Gray;
            this.lblFile.Name = "lblFile";
            this.lblFile.Size = new System.Drawing.Size(75, 22);
            this.lblFile.Text = "Chưa mở file";
            // 
            // panelPickMode
            // 
            this.panelPickMode.Location = new System.Drawing.Point(0, 0);
            this.panelPickMode.Name = "panelPickMode";
            this.panelPickMode.Size = new System.Drawing.Size(0, 0);
            this.panelPickMode.TabIndex = 0;
            this.panelPickMode.Visible = false;
            // 
            // lblPickTitle
            // 
            this.lblPickTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPickTitle.Name = "lblPickTitle";
            this.lblPickTitle.Size = new System.Drawing.Size(100, 23);
            this.lblPickTitle.TabIndex = 0;
            this.lblPickTitle.Visible = false;
            // 
            // lblPickInstruction
            // 
            this.lblPickInstruction.Location = new System.Drawing.Point(0, 0);
            this.lblPickInstruction.Name = "lblPickInstruction";
            this.lblPickInstruction.Size = new System.Drawing.Size(100, 23);
            this.lblPickInstruction.TabIndex = 0;
            this.lblPickInstruction.Visible = false;
            // 
            // btnPickConfirm
            // 
            this.btnPickConfirm.Enabled = false;
            this.btnPickConfirm.Location = new System.Drawing.Point(0, 0);
            this.btnPickConfirm.Name = "btnPickConfirm";
            this.btnPickConfirm.Size = new System.Drawing.Size(75, 23);
            this.btnPickConfirm.TabIndex = 0;
            this.btnPickConfirm.Visible = false;
            this.btnPickConfirm.Click += new System.EventHandler(this.btnPickConfirm_Click);
            // 
            // btnPickCancel
            // 
            this.btnPickCancel.Location = new System.Drawing.Point(0, 0);
            this.btnPickCancel.Name = "btnPickCancel";
            this.btnPickCancel.Size = new System.Drawing.Size(75, 23);
            this.btnPickCancel.TabIndex = 0;
            this.btnPickCancel.Visible = false;
            this.btnPickCancel.Click += new System.EventHandler(this.btnPickCancel_Click);
            // 
            // panelViewer
            // 
            this.panelViewer.BackColor = System.Drawing.Color.DimGray;
            this.panelViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelViewer.Location = new System.Drawing.Point(0, 25);
            this.panelViewer.Name = "panelViewer";
            this.panelViewer.Size = new System.Drawing.Size(1150, 673);
            this.panelViewer.TabIndex = 2;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblSession,
            this.lblPage});
            this.statusStrip1.Location = new System.Drawing.Point(0, 698);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1150, 22);
            this.statusStrip1.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1067, 17);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Sẵn sàng";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSession
            // 
            this.lblSession.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSession.ForeColor = System.Drawing.Color.Gray;
            this.lblSession.IsLink = true;
            this.lblSession.Name = "lblSession";
            this.lblSession.Size = new System.Drawing.Size(68, 17);
            this.lblSession.Text = "🔒 0 session";
            this.lblSession.Click += new System.EventHandler(this.mnuSessionManager_Click);
            // 
            // lblPage
            // 
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(0, 17);
            // 
            // frm_Preview_Sign
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 720);
            this.Controls.Add(this.panelViewer);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(950, 600);
            this.Name = "frm_Preview_Sign";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HNET HIS - Ký số PDF";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        // ===== FIELDS (để Designer & code chính truy cập) =====

        // Menu
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuTools;
        private System.Windows.Forms.ToolStripMenuItem mnuSessionManager;
        private System.Windows.Forms.ToolStripMenuItem mnuAuditLog;
        private System.Windows.Forms.ToolStripMenuItem mnuSignatureImage;
        private System.Windows.Forms.ToolStripMenuItem mnuAdminRegister;
        private System.Windows.Forms.ToolStripMenuItem mnuLogoutAll;

        // Login banner (ẩn - để code cũ compile)
        private System.Windows.Forms.Panel panelLoginBanner;
        private System.Windows.Forms.Label lblBannerIcon;
        private System.Windows.Forms.Label lblBannerUser;
        private System.Windows.Forms.Label lblBannerInfo;
        private System.Windows.Forms.Button btnLoginQuick;
        private System.Windows.Forms.Button btnSwitchUser;
        private System.Windows.Forms.Button btnLogoutQuick;

        // Toolbar
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnOpen;
        private System.Windows.Forms.ToolStripLabel lblSignMethod;
        private System.Windows.Forms.ToolStripComboBox cbxSignMethod;
        private System.Windows.Forms.ToolStripSeparator sepSign;
        private System.Windows.Forms.ToolStripButton btnSign;
        private System.Windows.Forms.ToolStripButton btnMultiSign;
        private System.Windows.Forms.ToolStripButton btnViewSignatures;
        private System.Windows.Forms.ToolStripButton btnResign;
        private System.Windows.Forms.ToolStripButton btnPrint;
        private System.Windows.Forms.ToolStripButton btnDownload;
        private System.Windows.Forms.ToolStripSeparator sep1;
        private System.Windows.Forms.ToolStripButton btnZoomIn;
        private System.Windows.Forms.ToolStripButton btnZoomOut;
        private System.Windows.Forms.ToolStripButton btnZoomFit;
        private System.Windows.Forms.ToolStripLabel lblZoom;
        private System.Windows.Forms.ToolStripSeparator sep2;
        private System.Windows.Forms.ToolStripLabel lblFile;

        // Pick mode (ẩn)
        private System.Windows.Forms.Panel panelPickMode;
        private System.Windows.Forms.Label lblPickTitle;
        private System.Windows.Forms.Label lblPickInstruction;
        private System.Windows.Forms.Button btnPickConfirm;
        private System.Windows.Forms.Button btnPickCancel;

        // Viewer container
        private System.Windows.Forms.Panel panelViewer;

        // Status bar
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblSession;
        private System.Windows.Forms.ToolStripStatusLabel lblPage;
    }
}
