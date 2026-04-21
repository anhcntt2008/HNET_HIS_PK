using System;
using System.Configuration;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Dialog cho user chọn phương thức ký:
    /// 1. Ký điện tử (user/pass từ DB)
    /// 2. Ký USB Token (Windows Certificate Store)
    /// 3. Ký qua API (remote signing)
    ///
    /// Trả về IPdfSigner đã sẵn sàng dùng.
    /// </summary>
    public class SignMethodDialog : Form
    {
        private RadioButton rbElectronic, rbUsbToken, rbApi;
        private Label lblElectronicDesc, lblUsbTokenDesc, lblApiDesc;
        private Button btnOK, btnCancel;

        // Output
        public IPdfSigner Signer { get; private set; }
        public SignMethod SelectedMethod { get; private set; }

        // Input - để dialog biết user nào đang active
        private readonly SignUserSession _currentSession;

        public SignMethodDialog(SignUserSession currentSession)
        {
            _currentSession = currentSession;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Chọn phương thức ký số";
            this.Size = new Size(520, 400);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblTitle = new Label
            {
                Text = "Chọn phương thức ký phù hợp:",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(15, 15),
                Size = new Size(480, 25),
                ForeColor = Color.FromArgb(0, 114, 188)
            };
            this.Controls.Add(lblTitle);

            int y = 50;

            // 1. Ký điện tử
            rbElectronic = new RadioButton
            {
                Text = "🔐  Ký điện tử (user/password)",
                Location = new Point(20, y),
                Size = new Size(460, 26),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Checked = true
            };
            this.Controls.Add(rbElectronic);

            lblElectronicDesc = new Label
            {
                Location = new Point(42, y + 26),
                Size = new Size(450, 34),
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 8.5F),
                Text = _currentSession != null
                    ? string.Format("Ký bằng user đang đăng nhập: {0} ({1})\nKhông cần cắm USB token, tiện lợi cho ký nội bộ.",
                        _currentSession.FullName, _currentSession.Username)
                    : "Yêu cầu đăng nhập với user/password hệ thống ký số.\nDùng cặp khóa lưu trong DB (mã hóa bằng password)."
            };
            this.Controls.Add(lblElectronicDesc);

            // 2. USB Token
            y += 75;
            rbUsbToken = new RadioButton
            {
                Text = "🔑  Ký USB Token (VNPT-CA, Viettel-CA, FPT-CA, CKCA...)",
                Location = new Point(20, y),
                Size = new Size(460, 26),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            this.Controls.Add(rbUsbToken);

            lblUsbTokenDesc = new Label
            {
                Location = new Point(42, y + 26),
                Size = new Size(450, 34),
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 8.5F),
                Text = "Ký bằng USB Token cắm vào máy (lấy certificate từ Windows Certificate Store).\nDùng cho ký pháp lý với CA công cộng."
            };
            this.Controls.Add(lblUsbTokenDesc);

            // 3. API
            y += 75;
            rbApi = new RadioButton
            {
                Text = "🌐  Ký qua API (SmartCA / Remote signing)",
                Location = new Point(20, y),
                Size = new Size(460, 26),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            this.Controls.Add(rbApi);

            lblApiDesc = new Label
            {
                Location = new Point(42, y + 26),
                Size = new Size(450, 34),
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 8.5F),
                Text = "Ký qua API remote (VNPT SmartCA, CMC TrustCA, hoặc API nội bộ).\nKhông cần USB Token vật lý, user xác thực qua OTP/app."
            };
            this.Controls.Add(lblApiDesc);

            // Buttons
            btnOK = new Button
            {
                Text = "Tiếp tục",
                Location = new Point(310, 320),
                Size = new Size(100, 34),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 114, 188),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += btnOK_Click;
            this.Controls.Add(btnOK);

            btnCancel = new Button
            {
                Text = "Hủy",
                Location = new Point(415, 320),
                Size = new Size(80, 34),
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (rbElectronic.Checked)
                {
                    SelectedMethod = SignMethod.Electronic;

                    // Kiểm tra cache trước
                    SignUserSession session = _currentSession;
                    if (session != null && !SessionCache.Has(session.Username))
                        session = null;

                    // Không có session → hỏi password qua dialog nhỏ (KHÔNG cần login trước)
                    if (session == null)
                    {
                        session = PasswordPromptDialog.Prompt(this, null,
                            "Xác thực ký số điện tử");
                        if (session == null)
                        {
                            this.DialogResult = DialogResult.None;
                            return;
                        }
                    }
                    Signer = new ElectronicSigner(session);
                }
                else if (rbUsbToken.Checked)
                {
                    SelectedMethod = SignMethod.UsbToken;
                    X509Certificate2 cert = UsbTokenSigner.PickCertificateFromWindowsStore();
                    if (cert == null)
                    {
                        this.DialogResult = DialogResult.None;
                        return;
                    }
                    // Nếu có user đang login → dùng ảnh chữ ký của họ
                    byte[] img = _currentSession != null ? _currentSession.SignatureImage : null;
                    Signer = new UsbTokenSigner(cert, img);
                }
                else if (rbApi.Checked)
                {
                    SelectedMethod = SignMethod.Api;
                    string endpoint = ConfigurationManager.AppSettings["SignApi.Endpoint"];
                    string appId = ConfigurationManager.AppSettings["SignApi.AppId"];
                    string appSecret = ConfigurationManager.AppSettings["SignApi.AppSecret"];
                    string userId = ConfigurationManager.AppSettings["SignApi.UserId"];
                    if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(appId))
                    {
                        MessageBox.Show(
                            "Chưa cấu hình API ký số (VNPT SmartCA).\n\n" +
                            "Vui lòng thêm vào App.config:\n" +
                            "<add key=\"SignApi.Endpoint\" value=\"https://gwsca.vnpt.vn\"/>\n" +
                            "<add key=\"SignApi.AppId\"    value=\"client_id\"/>\n" +
                            "<add key=\"SignApi.AppSecret\" value=\"client_secret\"/>\n" +
                            "<add key=\"SignApi.UserId\"   value=\"SMS/CMND đã đăng ký\"/>",
                            "Thiếu cấu hình", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.DialogResult = DialogResult.None;
                        return;
                    }

                    // Nếu chưa cấu hình UserId trong config → lấy từ session
                    if (string.IsNullOrEmpty(userId) && _currentSession != null)
                        userId = _currentSession.Username;

                    string displayName = _currentSession != null
                        ? _currentSession.FullName : (userId ?? "Unknown");
                    byte[] img = _currentSession != null ? _currentSession.SignatureImage : null;

                    Signer = new VnptSmartCASigner(endpoint, appId, appSecret,
                        userId, displayName, img);

                    MessageBox.Show(
                        "Sau khi bấm OK, vui lòng mở app VNPT SmartCA trên điện thoại " +
                        "và xác nhận giao dịch ký trong vòng 3 phút.",
                        "Xác nhận trên app SmartCA",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
            }
        }
    }
}
