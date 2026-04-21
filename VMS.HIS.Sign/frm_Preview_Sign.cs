using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using PdfiumViewer;

using iTextSharp.text.pdf;
using iTextSharp.text.pdf.security;

namespace VMS.HIS.Sign
{
    public partial class frm_Preview_Sign : Form
    {
        private PdfViewer pdfViewer;
        private string currentPdfPath = null;
        private double currentZoom = 1.0;
        private List<SignerInfo> lastSigners = new List<SignerInfo>();

        // User chính đang "hoạt động" - hiển thị trên banner.
        // User này sẽ được dùng mặc định cho ký 1 người / ký tắt
        private SignUserSession _activeSession;

        // Inline overlay state
        private SignatureAreaOverlay _pickOverlay;
        private Action<SignatureAreaResult> _pickCallback;

        // Controller cho integration với VMS HIS Crystal Report + API file server
        // Nếu null → chạy mode standalone (chỉ ký file PDF local)
        private PrintPreviewController _controller;

        /// <summary>
        /// Constructor standalone - dùng để test hoặc ký file rời
        /// </summary>
        public frm_Preview_Sign()
        {
            InitializeComponent();
            InitPdfViewer();
            InitCommon();
        }

        /// <summary>
        /// Constructor tích hợp VMS HIS - nhận ReportDocument + KcbLuotkham.
        /// Tự động:
        ///  - Query KcbThongtinFile
        ///  - Nếu có file đã ký → download từ server và load
        ///  - Nếu chưa → export từ Crystal Report → load
        /// </summary>
        public frm_Preview_Sign(
            CrystalDecisions.CrystalReports.Engine.ReportDocument rptDoc,
            VNS.HIS.DAL.KcbLuotkham objLuotkham,
            VNS.HIS.DAL.SysReport objReport,
            string reportCode,
            string soPhieu,
            string formTitle = null)
            : this()
        {
            if (!string.IsNullOrEmpty(formTitle)) this.Text = formTitle;

            _controller = new PrintPreviewController(rptDoc, objLuotkham, objReport,
                reportCode, soPhieu);

            // Nút Ký lại chỉ có nghĩa khi có controller
            btnResign.Visible = true;

            this.Load += (s, e) =>
            {
                try
                {
                    lblStatus.Text = "Đang tải file...";
                    Application.DoEvents();

                    string localPath = _controller.EnsureLocalFile();
                    LoadPdf(localPath);

                    if (_controller.IsAlreadySigned)
                    {
                        lblStatus.Text = "✓ File đã được ký số trước đó";
                        btnSign.ToolTipText = "File đã ký - có thể ký lại hoặc thêm chữ ký mới";
                    }
                    else
                    {
                        lblStatus.Text = "File mới - chưa ký số";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khởi tạo file:\n" + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            this.FormClosed += (s, e) =>
            {
                try
                {
                    if (_controller != null) _controller.Cleanup();
                }
                catch { }
            };
        }

        private void InitCommon()
        {
            // Khởi tạo ComboBox "Hình thức ký" - để ở đây để Designer dễ parse file Designer
            cbxSignMethod.Items.Clear();
            cbxSignMethod.Items.Add("🔐 Ký điện tử");
            cbxSignMethod.Items.Add("🔑 USB Token");
            cbxSignMethod.Items.Add("🌐 VNPT SmartCA");
            cbxSignMethod.SelectedIndex = 0;

            SessionCache.CacheChanged += UpdateSessionStatus;
            UpdateSessionStatus();
            UpdateLoginBanner();

            // ESC hủy pick
            this.KeyPreview = true;
            this.KeyDown += frm_Preview_Sign_KeyDown;

            this.FormClosed += (s, e) => SessionCache.Clear();
        }

        // Constructor cũ bị xóa - gộp vào InitCommon

        /// <summary>
        /// Constructor nhận đường dẫn file PDF có sẵn để load
        /// </summary>
        public frm_Preview_Sign(string filePath) : this()
        {
            if (File.Exists(filePath))
            {
                this.Load += (s, e) => LoadPdf(filePath);
            }
        }

        private void InitPdfViewer()
        {
            pdfViewer = new PdfViewer();
            pdfViewer.Dock = DockStyle.Fill;
            pdfViewer.ShowToolbar = false;
            pdfViewer.ShowBookmarks = false;
            panelViewer.Controls.Add(pdfViewer);
        }

        private void frm_Preview_Sign_KeyDown(object sender, KeyEventArgs e)
        {
            if (_pickOverlay != null)
            {
                // Chỉ xử lý ESC - Enter không cần nữa vì auto-confirm khi thả chuột
                if (e.KeyCode == Keys.Escape) { btnPickCancel_Click(null, null); e.Handled = true; }
            }
        }

        // ============================================================
        // LOGIN BANNER - ĐÃ BỎ (workflow mới: nhập pass khi ký, không login trước)
        // Giữ stub để code cũ (multi-sign, menu session) vẫn compile + chạy.
        // ============================================================
        private void UpdateLoginBanner()
        {
            // Banner đã ẩn - chỉ cập nhật status bar session count
        }

        private void UpdateSessionStatus()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(UpdateSessionStatus));
                return;
            }
            int n = SessionCache.Count;
            lblSession.Text = string.Format("🔒 {0} session{1}", n, n == 1 ? "" : "s");
            lblSession.ForeColor = n > 0 ? Color.DarkGreen : Color.Gray;
        }

        // Stub handlers - giữ để Designer không lỗi. Banner đã ẩn nên không bao giờ được gọi.
        private void btnLoginQuick_Click(object sender, EventArgs e) { }
        private void btnSwitchUser_Click(object sender, EventArgs e) { }

        private void btnLogoutQuick_Click(object sender, EventArgs e)
        {
            if (_activeSession == null) return;
            string username = _activeSession.Username;
            SessionCache.Remove(username);
            _activeSession = null;
            AuditLogger.LogSuccess(AuditEvent.Logout, username);
            lblStatus.Text = "Đã đăng xuất: " + username;
        }

        private void DoLogin()
        {
            using (LoginDialog dlg = new LoginDialog())
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                SessionCache.Put(dlg.Session);
                _activeSession = dlg.Session;
                AuditLogger.Log(AuditEvent.Login, new AuditContext
                {
                    UserId = dlg.Session.UserId,
                    Username = dlg.Session.Username
                });
                UpdateLoginBanner();
                lblStatus.Text = "Đã đăng nhập: " + dlg.Session.FullName;
            }
        }

        // ============================================================
        // MENU
        // ============================================================
        private void mnuSessionManager_Click(object sender, EventArgs e)
        {
            using (SessionManagerDialog dlg = new SessionManagerDialog())
                dlg.ShowDialog(this);
            UpdateLoginBanner();
        }

        private void mnuAuditLog_Click(object sender, EventArgs e)
        {
            using (AuditLogViewer dlg = new AuditLogViewer())
                dlg.ShowDialog(this);
        }

        /// <summary>
        /// Mở dialog quản lý ảnh chữ ký cá nhân của user đang active
        /// </summary>
        private void mnuSignatureImage_Click(object sender, EventArgs e)
        {
            if (_activeSession == null)
            {
                MessageBox.Show("Vui lòng đăng nhập trước.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SignatureImageDialog dlg = new SignatureImageDialog(_activeSession))
                dlg.ShowDialog(this);
        }

        /// <summary>
        /// Mở dialog admin đăng ký ký số cho nhân viên từ dmuc_nhanvien
        /// </summary>
        private void mnuAdminRegister_Click(object sender, EventArgs e)
        {
            using (AdminRegisterDialog dlg = new AdminRegisterDialog())
                dlg.ShowDialog(this);
        }

        private void mnuLogoutAll_Click(object sender, EventArgs e)
        {
            if (SessionCache.Count == 0)
            {
                MessageBox.Show("Không có session nào đang hoạt động.",
                    "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Đăng xuất toàn bộ session?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (var u in SessionCache.GetActiveUsers())
                    AuditLogger.LogSuccess(AuditEvent.Logout, u.Username);
                SessionCache.Clear();
                _activeSession = null;
                UpdateLoginBanner();
                lblStatus.Text = "Đã đăng xuất tất cả";
            }
        }

        // ============================================================
        // 1. LOAD PDF
        // ============================================================
        private void btnOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "PDF Files (*.pdf)|*.pdf";
                if (ofd.ShowDialog() == DialogResult.OK) LoadPdf(ofd.FileName);
            }
        }

        private void LoadPdf(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                MessageBox.Show("File PDF không tồn tại:\n" + path,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Disable UI trong lúc load
            SetUILoading(true);
            lblStatus.Text = "Đang tải PDF...";
            lblFile.Text = "Đang tải: " + Path.GetFileName(path);
            lblFile.ForeColor = Color.DimGray;
            Application.DoEvents();

            // Dispose document cũ trước
            if (pdfViewer.Document != null)
            {
                try { pdfViewer.Document.Dispose(); } catch { }
                pdfViewer.Document = null;
            }

            // Load trực tiếp - PdfDocument.Load nhanh với file local
            // (chỉ chậm khi file lớn > 50MB)
            PdfiumViewer.PdfDocument doc = null;
            Exception loadError = null;

            Cursor old = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            try
            {
                doc = PdfiumViewer.PdfDocument.Load(path);
            }
            catch (Exception ex)
            {
                loadError = ex;
            }
            finally
            {
                this.Cursor = old;
            }

            if (loadError != null)
            {
                SetUILoading(false);
                MessageBox.Show("Không mở được PDF:\n" + loadError.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AuditLogger.LogFailure(AuditEvent.OpenPdf, null, loadError.Message, path);
                return;
            }

            try
            {
                pdfViewer.Document = doc;
                currentPdfPath = path;
                lblFile.Text = Path.GetFileName(path);
                lblFile.ForeColor = Color.Black;
                lblStatus.Text = "Sẵn sàng - " + pdfViewer.Document.PageCount + " trang";
                lblPage.Text = "Tổng trang: " + pdfViewer.Document.PageCount;

                // Enable buttons
                btnSign.Enabled = true;
                btnMultiSign.Enabled = true;
                btnViewSignatures.Enabled = true;
                btnPrint.Enabled = true;
                btnDownload.Enabled = true;
                btnZoomIn.Enabled = true;
                btnZoomOut.Enabled = true;
                btnZoomFit.Enabled = true;

                // Fit best ban đầu
                pdfViewer.Renderer.ZoomMode = PdfViewerZoomMode.FitBest;
                currentZoom = pdfViewer.Renderer.Zoom;
                UpdateZoomLabel();

                SetUILoading(false);

                // Audit log ngầm (không block UI)
                System.Threading.ThreadPool.QueueUserWorkItem(delegate(object state)
                {
                    try
                    {
                        AuditLogger.Log(AuditEvent.OpenPdf, new AuditContext
                        {
                            FileName = path,
                            FileHash = AuditLogger.ComputeFileHash(path)
                        });
                    }
                    catch { }
                });
            }
            catch (Exception ex)
            {
                SetUILoading(false);
                MessageBox.Show("Không hiển thị được PDF:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Enable/disable toolbar khi đang load file để tránh user click liên tục
        /// </summary>
        private void SetUILoading(bool loading)
        {
            this.Cursor = loading ? Cursors.WaitCursor : Cursors.Default;
            btnOpen.Enabled = !loading;
            if (loading)
            {
                btnSign.Enabled = false;
                btnMultiSign.Enabled = false;
                btnViewSignatures.Enabled = false;
                btnPrint.Enabled = false;
                btnDownload.Enabled = false;
                btnZoomIn.Enabled = false;
                btnZoomOut.Enabled = false;
                btnZoomFit.Enabled = false;
            }
        }

        // ============================================================
        // INLINE PICK - CHỌN VÙNG NGAY TRÊN PDF CHÍNH
        // ============================================================
        /// <summary>
        /// Bật chế độ chọn vùng.
        /// Dùng ControlPaint.DrawReversibleFrame vẽ XOR lên desktop khi kéo chuột
        /// (đảm bảo hiển thị được trên PdfRenderer).
        /// Khi xong hiển thị khung xanh lá cố định bằng Label đè lên renderer.
        /// </summary>
        private void StartPickArea(Action<SignatureAreaResult> onConfirm)
        {
            if (pdfViewer.Document == null) return;
            if (_pickOverlay != null) return;

            _pickCallback = onConfirm;

            _pickOverlay = new SignatureAreaOverlay(pdfViewer);
            _pickOverlay.AreaSelected += OnPickAreaSelected;
            _pickOverlay.Cancelled += OnPickCancelled;
            _pickOverlay.Start();

            panelPickMode.Visible = false;
            btnPickConfirm.Enabled = false;
            menuStrip1.Enabled = false;

            // Hint ngắn gọn ở status bar - user sẽ thấy để biết cần kéo chuột
            lblStatus.Text = "Kéo chuột để chọn vùng ký trên PDF (ESC để hủy)";
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(0, 114, 188);
        }

        private void btnPickConfirm_Click(object sender, EventArgs e)
        {
            if (_pickOverlay != null) _pickOverlay.Confirm();
        }

        private void btnPickCancel_Click(object sender, EventArgs e)
        {
            EndPickMode();
            if (_pickCallback != null)
            {
                Action<SignatureAreaResult> cb = _pickCallback;
                _pickCallback = null;
                cb(null); // null = cancel
            }
        }

        private void OnPickAreaSelected(SignatureAreaResult result)
        {
            Action<SignatureAreaResult> cb = _pickCallback;
            _pickCallback = null;
            EndPickMode();
            if (cb != null) cb(result);
        }

        private void OnPickCancelled()
        {
            Action<SignatureAreaResult> cb = _pickCallback;
            _pickCallback = null;
            EndPickMode();
            if (cb != null) cb(null);
        }

        private void EndPickMode()
        {
            if (_pickOverlay != null)
            {
                try { _pickOverlay.Stop(); _pickOverlay.Dispose(); } catch { }
                _pickOverlay = null;
            }
            panelPickMode.Visible = false;
            menuStrip1.Enabled = true;

            // Reset status bar về màu bình thường
            lblStatus.ForeColor = System.Drawing.SystemColors.ControlText;

            pdfViewer.Focus();
        }

        // ============================================================
        // ============================================================
        // 2a. KÝ 1 NGƯỜI - CHỌN PHƯƠNG THỨC KÝ + VÙNG INLINE
        // ============================================================
        private void btnSign_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentPdfPath))
            {
                MessageBox.Show("Chưa có file PDF để ký.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // BƯỚC 1: Tạo signer dựa trên ComboBox "Hình thức ký" trên toolbar
            IPdfSigner signer = BuildSignerFromComboBox();
            if (signer == null) return;

            // BƯỚC 2: Chọn vùng ký trực tiếp trên PDF
            StartPickArea(result =>
            {
                if (result == null) return;
                DoSignWithMethod(signer, result);
            });
        }

        /// <summary>
        /// Tạo IPdfSigner dựa trên hình thức ký user đã chọn trong cbxSignMethod.
        ///   Index 0: Ký điện tử (user/pass DB) → hỏi password qua PasswordPromptDialog
        ///   Index 1: USB Token → mở Windows Certificate Store
        ///   Index 2: VNPT SmartCA → lấy config từ App.config
        /// Trả về null nếu user hủy hoặc thiếu config.
        /// </summary>
        private IPdfSigner BuildSignerFromComboBox()
        {
            int method = cbxSignMethod.SelectedIndex;
            if (method < 0) method = 0;

            try
            {
                switch (method)
                {
                    case 0: // Ký điện tử
                        {
                            // Ưu tiên session đang cache
                            SignUserSession session = _activeSession;
                            if (session != null && !SessionCache.Has(session.Username))
                                session = null;

                            if (session == null)
                            {
                                // Hỏi password - dialog sẽ tự trả về null nếu user hủy
                                session = PasswordPromptDialog.Prompt(this, null,
                                    "Xác thực ký số điện tử");
                                if (session == null) return null;

                                // QUAN TRỌNG: cache session vào _activeSession
                                // → lần ký tiếp không phải nhập pass lại
                                _activeSession = session;
                            }
                            return new ElectronicSigner(session);
                        }

                    case 1: // USB Token
                        {
                            System.Security.Cryptography.X509Certificates.X509Certificate2 cert =
                                UsbTokenSigner.PickCertificateFromWindowsStore();
                            if (cert == null) return null;

                            byte[] img = _activeSession != null ? _activeSession.SignatureImage : null;
                            return new UsbTokenSigner(cert, img);
                        }

                    case 2: // VNPT SmartCA
                        {
                            string endpoint = System.Configuration.ConfigurationManager
                                .AppSettings["SignApi.Endpoint"];
                            string appId = System.Configuration.ConfigurationManager
                                .AppSettings["SignApi.AppId"];
                            string appSecret = System.Configuration.ConfigurationManager
                                .AppSettings["SignApi.AppSecret"];
                            string userId = System.Configuration.ConfigurationManager
                                .AppSettings["SignApi.UserId"];

                            if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(appId))
                            {
                                MessageBox.Show(
                                    "Chưa cấu hình VNPT SmartCA API trong App.config.\n\n" +
                                    "Các key cần thiết:\n" +
                                    "  SignApi.Endpoint\n" +
                                    "  SignApi.AppId\n" +
                                    "  SignApi.AppSecret\n" +
                                    "  SignApi.UserId",
                                    "Thiếu cấu hình",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return null;
                            }

                            if (string.IsNullOrEmpty(userId) && _activeSession != null)
                                userId = _activeSession.Username;

                            string displayName = _activeSession != null
                                ? _activeSession.FullName
                                : (string.IsNullOrEmpty(userId) ? "Unknown" : userId);
                            byte[] img = _activeSession != null ? _activeSession.SignatureImage : null;

                            MessageBox.Show(
                                "Sau khi chọn vùng ký, vui lòng mở app VNPT SmartCA trên điện thoại " +
                                "và xác nhận giao dịch trong vòng 3 phút.",
                                "Xác nhận trên app",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            return new VnptSmartCASigner(endpoint, appId, appSecret,
                                userId, displayName, img);
                        }

                    default:
                        return null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo hình thức ký:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// Ký dùng IPdfSigner (abstraction cho 3 phương thức).
        /// Có tích hợp với PrintPreviewController nếu đang ký file từ Crystal Report.
        /// </summary>
        private void DoSignWithMethod(IPdfSigner signer, SignatureAreaResult area)
        {
            try
            {
                lblStatus.Text = "Đang ký bằng " + GetMethodName(signer.Method) +
                    " bởi " + signer.SignerDisplayName + "...";
                this.Cursor = Cursors.WaitCursor;
                Application.DoEvents();

                // Nếu có controller (đang ký file KcbThongtinFile) → dùng controller
                if (_controller != null)
                {
                    string output = _controller.SignAndUpload(signer, area);
                    LoadPdf(output);

                    MessageBox.Show(string.Format(
                        "✓ Ký số thành công bằng {0}!\n\n" +
                        "File đã được upload lên server và cập nhật DB.",
                        GetMethodName(signer.Method)),
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Standalone mode - ký file local
                string outputPath = GetSignedOutputPath(currentPdfPath);
                SignParams p = new SignParams
                {
                    InputPdfPath = currentPdfPath,
                    OutputPdfPath = outputPath,
                    Reason = "Ký phê duyệt",
                    Location = "Hà Nội",
                    DisplayFullName = signer.SignerDisplayName,
                    DisplayUsername = _activeSession != null ? _activeSession.Username : "",
                    PageNumber = area != null ? area.PageNumber : 0,
                    X = area != null ? area.X : 380,
                    Y = area != null ? area.Y : 40,
                    Width = area != null ? area.Width : 180,
                    Height = area != null ? area.Height : 70
                };

                signer.SignPdf(p);
                LoadPdf(outputPath);

                MessageBox.Show(string.Format(
                    "✓ Ký số thành công bằng {0}!\nFile: {1}",
                    GetMethodName(signer.Method), outputPath),
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi ký:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ký thất bại";
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private string GetMethodName(SignMethod m)
        {
            switch (m)
            {
                case SignMethod.Electronic: return "ký điện tử (user/pass)";
                case SignMethod.UsbToken: return "USB Token";
                case SignMethod.Api: return "VNPT SmartCA";
                default: return m.ToString();
            }
        }

        // Giữ lại hàm cũ cho compatibility (dùng bởi multi-sign)
        private void DoSignWithArea(SignUserSession session, SignatureAreaResult area)
        {
            var signer = new ElectronicSigner(session);
            DoSignWithMethod(signer, area);
        }

        // ============================================================
        // KÝ LẠI - xóa file cũ, tạo mới từ báo cáo gốc
        // ============================================================
        private void btnResign_Click(object sender, EventArgs e)
        {
            if (_controller == null)
            {
                MessageBox.Show("Chức năng ký lại chỉ dùng khi tích hợp với hệ thống VMS HIS.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                "Thao tác này sẽ:\n\n" +
                "  • Xóa file đã ký hiện tại trên server\n" +
                "  • Xóa record trong CSDL\n" +
                "  • Tạo file mới từ báo cáo gốc (Crystal Report)\n\n" +
                "Bạn có chắc muốn ký lại?",
                "Xác nhận ký lại", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                != DialogResult.Yes) return;

            try
            {
                this.Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Đang xóa file cũ và tạo lại...";
                Application.DoEvents();

                string newPath = _controller.ResignFlow();
                LoadPdf(newPath);

                lblStatus.Text = "✓ Đã tạo file mới - sẵn sàng ký";
                MessageBox.Show("Đã xóa file cũ và tạo lại thành công.\nVui lòng ký tài liệu mới.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi ký lại:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // ============================================================
        // 2b. KÝ NHIỀU NGƯỜI
        // ============================================================
        private void btnMultiSign_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentPdfPath)) return;

            using (MultiSignerDialog dlg = new MultiSignerDialog(lastSigners, currentPdfPath))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                lastSigners = dlg.Signers;

                string batchId = Guid.NewGuid().ToString("N").Substring(0, 16);
                string currentFile = currentPdfPath;
                string finalFile = null;

                try
                {
                    for (int i = 0; i < dlg.Signers.Count; i++)
                    {
                        SignerInfo s = dlg.Signers[i];
                        lblStatus.Text = string.Format("Đang ký {0}/{1}: {2}...",
                            i + 1, dlg.Signers.Count, s.Username);
                        Application.DoEvents();

                        SignUserSession session;
                        bool allowCache = !s.PromptPasswordAtSign;
                        session = AcquireSession(s.Username, s.Password, allowCache,
                            string.Format("Bước {0}/{1} - {2}",
                                i + 1, dlg.Signers.Count, s.DisplayName ?? s.Username));

                        if (session == null)
                            throw new Exception("Đã hủy ký ở bước " + (i + 1));

                        string tempOutput = GetSignedOutputPath(currentFile, i + 1);
                        SignPdfWithSession(currentFile, tempOutput, session,
                            s.Reason, s.Location, s.PageNumber, s.PositionIndex,
                            s.CustomPosition, s.X, s.Y, s.Width, s.Height,
                            batchId, i + 1);

                        currentFile = tempOutput;
                        if (i == dlg.Signers.Count - 1) finalFile = tempOutput;
                    }

                    if (finalFile != null)
                    {
                        LoadPdf(finalFile);
                        MessageBox.Show(string.Format(
                            "Đã ký {0} người!\nFile: {1}\nBatchId: {2}",
                            dlg.Signers.Count, finalFile, batchId),
                            "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblStatus.Text = "Ký thất bại";
                }
            }
        }

        // ============================================================
        // ACQUIRE SESSION (cache-first)
        // ============================================================
        private SignUserSession AcquireSession(string username = null, string presetPassword = null,
            bool allowCache = true, string promptCaption = null)
        {
            if (allowCache && !string.IsNullOrEmpty(username))
            {
                SignUserSession cached = SessionCache.Get(username);
                if (cached != null) return cached;
            }

            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(presetPassword))
                return LoginAndCache(username, presetPassword);

            if (!string.IsNullOrEmpty(username))
            {
                string pwd = Prompt.ShowDialog(
                    string.Format("Nhập mật khẩu cho user '{0}':", username),
                    promptCaption ?? "Mật khẩu ký số");
                if (pwd == null) return null;
                return LoginAndCache(username, pwd);
            }

            using (LoginDialog dlg = new LoginDialog())
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return null;
                SessionCache.Put(dlg.Session);
                AuditLogger.Log(AuditEvent.Login, new AuditContext
                {
                    UserId = dlg.Session.UserId,
                    Username = dlg.Session.Username
                });
                return dlg.Session;
            }
        }

        private SignUserSession LoginAndCache(string username, string password)
        {
            try
            {
                SignUserSession s = UserRepository.Login(username, password);
                SessionCache.Put(s);
                AuditLogger.Log(AuditEvent.Login, new AuditContext
                {
                    UserId = s.UserId,
                    Username = s.Username
                });
                return s;
            }
            catch (Exception ex)
            {
                AuditLogger.LogFailure(AuditEvent.LoginFailed, username, ex.Message);
                throw;
            }
        }

        // ============================================================
        // CORE: KÝ PDF + AUDIT LOG
        // ============================================================
        private void SignPdfWithSession(
            string src, string dest, SignUserSession session,
            string reason, string location,
            int pageNumber, int positionIndex,
            bool customPos, float x, float y, float w, float h,
            string batchId, int? batchStep)
        {
            Stopwatch sw = Stopwatch.StartNew();
            string fieldName = null;
            int actualPage = 0;

            AuditContext logCtx = new AuditContext
            {
                UserId = session.UserId,
                Username = session.Username,
                FileName = src,
                OutputPath = dest,
                Reason = reason,
                SignLocation = location,
                BatchId = batchId,
                BatchStep = batchStep,
                FileHash = AuditLogger.ComputeFileHash(src)
            };

            try
            {
                Org.BouncyCastle.Crypto.AsymmetricKeyParameter privateKey =
                    CryptoHelper.LoadPrivateKeyFromDer(session.PrivateKeyDer);
                Org.BouncyCastle.X509.X509Certificate cert =
                    CryptoHelper.LoadCertificateFromPem(session.CertificatePem);
                Org.BouncyCastle.X509.X509Certificate[] chain = new[] { cert };
                IExternalSignature es = new PrivateKeySignature(privateKey, "SHA-256");

                using (PdfReader reader = new PdfReader(src))
                using (FileStream fout = new FileStream(dest, FileMode.Create))
                {
                    PdfStamper stamper = PdfStamper.CreateSignature(reader, fout, '\0', null, true);
                    PdfSignatureAppearance sap = stamper.SignatureAppearance;
                    sap.Reason = reason;
                    sap.Location = location;
                    sap.SignDate = DateTime.Now;

                    actualPage = pageNumber > 0
                        ? Math.Min(pageNumber, reader.NumberOfPages)
                        : reader.NumberOfPages;

                    iTextSharp.text.Rectangle rect = customPos
                        ? new iTextSharp.text.Rectangle(x, y, x + w, y + h)
                        : GetPositionRect(reader, actualPage, positionIndex, w, h);

                    fieldName = "sig_" + DateTime.Now.Ticks + "_" +
                                Guid.NewGuid().ToString("N").Substring(0, 6);
                    sap.SetVisibleSignature(rect, actualPage, fieldName);

                    // FONT UNICODE cho tiếng Việt
                    iTextSharp.text.pdf.BaseFont bfVN = LoadVietnameseFont();

                    string signText = string.Format(
                        "Ký bởi: {0}\nUser: {1}\nNgày: {2}\nLý do: {3}",
                        session.FullName, session.Username,
                        DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), reason);

                    // Nếu có ảnh → tự vẽ layer2 với ảnh trái + text phải, căn giữa dọc
                    if (session.SignatureImage != null && session.SignatureImage.Length > 0)
                    {
                        try
                        {
                            iTextSharp.text.Image sigImg =
                                iTextSharp.text.Image.GetInstance(session.SignatureImage);

                            // Rendering mode = NONE để iTextSharp không tự vẽ gì vào Layer2
                            // → ta toàn quyền vẽ bằng tay
                            sap.SignatureRenderingMode =
                                PdfSignatureAppearance.RenderingMode.GRAPHIC_AND_DESCRIPTION;
                            // Vẫn set Layer2Text để metadata đúng, nhưng layer2 sẽ bị ghi đè
                            sap.Layer2Text = signText;
                            sap.Layer2Font = new iTextSharp.text.Font(bfVN, 8f,
                                iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);

                            // TỰ VẼ Layer 2 với layout căn giữa dọc
                            DrawCustomSignatureLayer2(sap, sigImg, signText, bfVN,
                                rect.Width, rect.Height);
                        }
                        catch (Exception imgEx)
                        {
                            System.Diagnostics.Debug.WriteLine("Sig image error: " + imgEx.Message);
                            // Fallback: text only
                            sap.Layer2Font = new iTextSharp.text.Font(bfVN, 8f,
                                iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
                            sap.Layer2Text = signText;
                            sap.SignatureRenderingMode =
                                PdfSignatureAppearance.RenderingMode.DESCRIPTION;
                        }
                    }
                    else
                    {
                        sap.Layer2Font = new iTextSharp.text.Font(bfVN, 8f,
                            iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
                        sap.Layer2Text = signText;
                        sap.SignatureRenderingMode =
                            PdfSignatureAppearance.RenderingMode.DESCRIPTION;
                    }

                    MakeSignature.SignDetached(sap, es, chain, null, null, null, 0,
                        CryptoStandard.CMS);
                    stamper.Close();
                }

                sw.Stop();
                logCtx.PageNumber = actualPage;
                logCtx.SignatureFieldName = fieldName;
                logCtx.DurationMs = (int)sw.ElapsedMilliseconds;
                logCtx.IsSuccess = true;
                AuditLogger.Log(AuditEvent.Sign, logCtx);
            }
            catch (Exception ex)
            {
                sw.Stop();
                logCtx.DurationMs = (int)sw.ElapsedMilliseconds;
                logCtx.IsSuccess = false;
                logCtx.ErrorMessage = ex.ToString();
                AuditLogger.Log(AuditEvent.SignFailed, logCtx);
                throw;
            }
        }

        /// <summary>
        /// Tự vẽ Layer 2 của chữ ký với layout:
        /// - Ảnh chữ ký bên TRÁI, căn giữa theo chiều dọc
        /// - Text (Ký bởi / User / Ngày / Lý do) bên PHẢI, căn giữa theo chiều dọc
        /// - Cả 2 cùng baseline trung tâm → thẳng hàng nhau
        ///
        /// Tọa độ trong Layer2 là gốc dưới-trái (chuẩn PDF)
        /// </summary>
        private void DrawCustomSignatureLayer2(
            PdfSignatureAppearance sap,
            iTextSharp.text.Image sigImage,
            string signText,
            iTextSharp.text.pdf.BaseFont font,
            float width, float height)
        {
            iTextSharp.text.pdf.PdfTemplate layer2 = sap.GetLayer(2);

            // Khung chia: trái 40% cho ảnh, phải 60% cho text
            float imageAreaWidth = width * 0.40f;
            float textAreaX = imageAreaWidth + 4; // padding 4pt giữa ảnh và text
            float textAreaWidth = width - textAreaX - 2;

            float padding = 3;

            // =========================================================
            // 1. Vẽ ảnh chữ ký bên trái - căn giữa dọc
            // =========================================================
            float imgBoxW = imageAreaWidth - padding * 2;
            float imgBoxH = height - padding * 2;

            // Tính scale giữ nguyên tỉ lệ ảnh
            float imgRatio = sigImage.Width / sigImage.Height;
            float boxRatio = imgBoxW / imgBoxH;

            float drawW, drawH;
            if (imgRatio > boxRatio)
            {
                // Ảnh "rộng" hơn box → fit theo width
                drawW = imgBoxW;
                drawH = drawW / imgRatio;
            }
            else
            {
                // Ảnh "cao" hơn box → fit theo height
                drawH = imgBoxH;
                drawW = drawH * imgRatio;
            }

            // Căn giữa ảnh trong box bên trái (cả ngang và dọc)
            float imgX = padding + (imgBoxW - drawW) / 2;
            float imgY = padding + (imgBoxH - drawH) / 2;

            sigImage.SetAbsolutePosition(imgX, imgY);
            sigImage.ScaleAbsolute(drawW, drawH);
            layer2.AddImage(sigImage);

            // =========================================================
            // 2. Vẽ text bên phải - căn giữa dọc
            // =========================================================
            float fontSize = 8f;
            float lineHeight = fontSize * 1.2f; // khoảng cách giữa các dòng

            string[] lines = signText.Split('\n');
            float totalTextHeight = lines.Length * lineHeight;

            // Căn giữa dọc: tính Y của dòng ĐẦU TIÊN (vì PDF gốc dưới-trái, dòng trên = Y cao)
            float textTopY = (height + totalTextHeight) / 2 - lineHeight * 0.8f;

            layer2.BeginText();
            layer2.SetFontAndSize(font, fontSize);
            layer2.SetColorFill(iTextSharp.text.BaseColor.BLACK);

            for (int i = 0; i < lines.Length; i++)
            {
                float lineY = textTopY - i * lineHeight;
                layer2.SetTextMatrix(textAreaX, lineY);
                layer2.ShowText(lines[i]);
            }

            layer2.EndText();
        }

        /// <summary>
        /// Load font Unicode hỗ trợ tiếng Việt từ Windows Fonts folder.
        /// Thử các font theo thứ tự ưu tiên. Cache kết quả lại.
        /// BaseFont.IDENTITY_H = Unicode encoding (cần thiết cho tiếng Việt)
        /// BaseFont.EMBEDDED = nhúng font vào PDF (đảm bảo hiển thị trên mọi máy)
        /// </summary>
        private static iTextSharp.text.pdf.BaseFont _cachedVietnameseFont;

        private iTextSharp.text.pdf.BaseFont LoadVietnameseFont()
        {
            if (_cachedVietnameseFont != null) return _cachedVietnameseFont;

            string fontsDir = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);

            // Thử lần lượt các font theo ưu tiên
            string[] candidates = new[]
            {
                "arial.ttf",      // Arial - có sẵn trên mọi máy Windows, hỗ trợ VN tốt
                "tahoma.ttf",     // Tahoma - backup
                "times.ttf",      // Times New Roman
                "calibri.ttf",    // Calibri
                "segoeui.ttf"     // Segoe UI
            };

            foreach (string fontFile in candidates)
            {
                string path = System.IO.Path.Combine(fontsDir, fontFile);
                if (!System.IO.File.Exists(path)) continue;

                try
                {
                    _cachedVietnameseFont = iTextSharp.text.pdf.BaseFont.CreateFont(
                        path,
                        iTextSharp.text.pdf.BaseFont.IDENTITY_H,   // Unicode
                        iTextSharp.text.pdf.BaseFont.EMBEDDED);    // Nhúng font
                    return _cachedVietnameseFont;
                }
                catch { continue; }
            }

            // Fallback cuối cùng - Helvetica (KHÔNG hỗ trợ tiếng Việt đầy đủ)
            _cachedVietnameseFont = iTextSharp.text.pdf.BaseFont.CreateFont(
                iTextSharp.text.pdf.BaseFont.HELVETICA,
                iTextSharp.text.pdf.BaseFont.CP1252,
                iTextSharp.text.pdf.BaseFont.NOT_EMBEDDED);
            return _cachedVietnameseFont;
        }

        private iTextSharp.text.Rectangle GetPositionRect(
            PdfReader reader, int pageNum, int idx, float w, float h)
        {
            iTextSharp.text.Rectangle ps = reader.GetPageSize(pageNum);
            float pw = ps.Width, ph = ps.Height, m = 30;
            float x, y;
            switch (idx)
            {
                case 0: x = pw - w - m; y = m; break;
                case 1: x = m; y = m; break;
                case 2: x = pw - w - m; y = (ph - h) / 2; break;
                case 3: x = m; y = (ph - h) / 2; break;
                case 4: x = pw - w - m; y = ph - h - m; break;
                case 5: x = m; y = ph - h - m; break;
                default: x = pw - w - m; y = m; break;
            }
            return new iTextSharp.text.Rectangle(x, y, x + w, y + h);
        }

        // ============================================================
        // XEM CHỮ KÝ
        // ============================================================
        private void btnViewSignatures_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentPdfPath)) return;

            AuditLogger.Log(AuditEvent.ViewSignatures, new AuditContext
            {
                FileName = currentPdfPath
            });

            try
            {
                using (PdfReader reader = new PdfReader(currentPdfPath))
                {
                    AcroFields af = reader.AcroFields;
                    List<string> names = af.GetSignatureNames();
                    if (names.Count == 0)
                    {
                        MessageBox.Show("File chưa có chữ ký số nào.",
                            "Chữ ký", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    sb.AppendLine("Tổng số chữ ký: " + names.Count);
                    sb.AppendLine(new string('─', 60));
                    int idx = 1;
                    foreach (string name in names)
                    {
                        PdfPKCS7 pkcs7 = af.VerifySignature(name);
                        bool valid = pkcs7.Verify();
                        bool coversAll = af.SignatureCoversWholeDocument(name);
                        sb.AppendLine(string.Format("[{0}] {1}", idx++, name));
                        sb.AppendLine("   Người ký: " + pkcs7.SigningCertificate.SubjectDN);
                        sb.AppendLine("   Ngày ký: " + pkcs7.SignDate.ToString("dd/MM/yyyy HH:mm:ss"));
                        sb.AppendLine("   Lý do: " + (pkcs7.Reason ?? ""));
                        sb.AppendLine("   Địa điểm: " + (pkcs7.Location ?? ""));
                        sb.AppendLine("   Hợp lệ: " + (valid ? "✓ OK" : "✗ Không hợp lệ"));
                        sb.AppendLine("   Bao phủ toàn bộ: " + (coversAll ? "Có" : "Không"));
                        sb.AppendLine();
                    }
                    ShowScrollableMessage("Danh sách chữ ký số", sb.ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowScrollableMessage(string title, string content)
        {
            Form f = new Form
            {
                Text = title,
                Size = new Size(700, 500),
                StartPosition = FormStartPosition.CenterParent
            };
            TextBox tb = new TextBox
            {
                Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both,
                Dock = DockStyle.Fill, Font = new Font("Consolas", 9F),
                Text = content, WordWrap = false
            };
            f.Controls.Add(tb);
            f.ShowDialog(this);
        }

        private string GetSignedOutputPath(string inputPath, int stepIndex = 0)
        {
            string dir = Path.GetDirectoryName(inputPath);
            string name = Path.GetFileNameWithoutExtension(inputPath);
            int k = name.IndexOf("_signed_");
            if (k > 0) name = name.Substring(0, k);
            string suffix = stepIndex > 0
                ? "_signed_step" + stepIndex + "_" + DateTime.Now.ToString("HHmmss")
                : "_signed_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            return Path.Combine(dir, name + suffix + ".pdf");
        }

        // ============================================================
        // 3. IN
        // ============================================================
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (pdfViewer.Document == null) return;
            bool printed = false;
            try
            {
                using (PrintDocument pd = pdfViewer.Document.CreatePrintDocument())
                using (PrintDialog dlg = new PrintDialog())
                {
                    dlg.Document = pd;
                    dlg.AllowSomePages = true;
                    dlg.AllowSelection = true;
                    dlg.UseEXDialog = true;
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        pd.PrinterSettings = dlg.PrinterSettings;
                        pd.PrintController = new StandardPrintController();
                        pd.Print();
                        printed = true;
                        lblStatus.Text = "Đã in: " + dlg.PrinterSettings.PrinterName;
                        AuditLogger.Log(AuditEvent.Print, new AuditContext
                        {
                            FileName = currentPdfPath,
                            Reason = "Printer: " + dlg.PrinterSettings.PrinterName
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                AuditLogger.LogFailure(AuditEvent.Print, null, ex.Message, currentPdfPath);
                return;
            }

            // In xong → đóng form preview
            if (printed)
            {
                this.BeginInvoke(new Action(delegate
                {
                    try { this.Close(); } catch { }
                }));
            }
        }

        // ============================================================
        // 4. TẢI
        // ============================================================
        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentPdfPath)) return;
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Files (*.pdf)|*.pdf";
                sfd.FileName = Path.GetFileName(currentPdfPath);
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.Copy(currentPdfPath, sfd.FileName, true);
                        lblStatus.Text = "Đã tải: " + sfd.FileName;
                        MessageBox.Show("Tải xuống thành công!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        AuditLogger.Log(AuditEvent.Download, new AuditContext
                        {
                            FileName = currentPdfPath,
                            OutputPath = sfd.FileName
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        AuditLogger.LogFailure(AuditEvent.Download, null, ex.Message, currentPdfPath);
                    }
                }
            }
        }

        // ============================================================
        // 5. ZOOM (PdfiumViewer 2.13.0)
        // - PdfRenderer có method SetZoom() để set zoom level
        // - ZoomMode phải set trước khi set Zoom
        // ============================================================
        private void btnZoomIn_Click(object sender, EventArgs e)
        {
            if (pdfViewer.Document == null) return;
            try
            {
                // Lấy zoom hiện tại từ renderer (không dùng biến currentZoom lưu trữ)
                double current = pdfViewer.Renderer.Zoom;
                double newZoom = Math.Min(current * 1.25, 5.0);
                pdfViewer.Renderer.ZoomMode = PdfViewerZoomMode.FitWidth;
                pdfViewer.Renderer.Zoom = newZoom;
                currentZoom = newZoom;
                UpdateZoomLabel();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ZoomIn error: " + ex.Message);
            }
        }

        private void btnZoomOut_Click(object sender, EventArgs e)
        {
            if (pdfViewer.Document == null) return;
            try
            {
                double current = pdfViewer.Renderer.Zoom;
                double newZoom = Math.Max(current / 1.25, 0.25);
                pdfViewer.Renderer.ZoomMode = PdfViewerZoomMode.FitWidth;
                pdfViewer.Renderer.Zoom = newZoom;
                currentZoom = newZoom;
                UpdateZoomLabel();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ZoomOut error: " + ex.Message);
            }
        }

        private void btnZoomFit_Click(object sender, EventArgs e)
        {
            if (pdfViewer.Document == null) return;
            try
            {
                pdfViewer.Renderer.ZoomMode = PdfViewerZoomMode.FitBest;
                // Force recalc layout
                pdfViewer.Renderer.PerformLayout();
                currentZoom = pdfViewer.Renderer.Zoom;
                UpdateZoomLabel();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ZoomFit error: " + ex.Message);
            }
        }

        private void UpdateZoomLabel()
        {
            try
            {
                double z = pdfViewer.Document != null ? pdfViewer.Renderer.Zoom : currentZoom;
                lblZoom.Text = ((int)(z * 100)) + "%";
            }
            catch
            {
                lblZoom.Text = ((int)(currentZoom * 100)) + "%";
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Oemplus) || keyData == (Keys.Control | Keys.Add))
            { btnZoomIn_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Control | Keys.OemMinus) || keyData == (Keys.Control | Keys.Subtract))
            { btnZoomOut_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Control | Keys.D0))
            { btnZoomFit_Click(this, EventArgs.Empty); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    public static class Prompt
    {
        public static string ShowDialog(string text, string caption)
        {
            Form prompt = new Form
            {
                Width = 440, Height = 170,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false, MinimizeBox = false
            };
            Label lbl = new Label { Left = 20, Top = 20, Text = text, Width = 380 };
            TextBox tb = new TextBox { Left = 20, Top = 50, Width = 380, UseSystemPasswordChar = true };
            Button ok = new Button { Text = "OK", Left = 240, Width = 75, Top = 90, DialogResult = DialogResult.OK };
            Button cancel = new Button { Text = "Hủy", Left = 325, Width = 75, Top = 90, DialogResult = DialogResult.Cancel };
            prompt.Controls.AddRange(new Control[] { lbl, tb, ok, cancel });
            prompt.AcceptButton = ok;
            prompt.CancelButton = cancel;
            return prompt.ShowDialog() == DialogResult.OK ? tb.Text : null;
        }
    }
}
