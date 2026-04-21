using System;
using System.Drawing;
using System.Windows.Forms;
using VNS.Libs;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Dialog nhập password nhanh khi ký.
    /// - Nếu session cache còn hiệu lực → không cần hiển thị, tự lấy session
    /// - Nếu chưa có hoặc hết hạn → hỏi username (prefill từ globalVariables.UserName) + password
    /// - Sau khi login thành công, session được cache 30 phút (sliding)
    ///
    /// Workflow KHÔNG CẦN ĐĂNG NHẬP TRƯỚC - user chỉ cần nhập password khi bấm "Ký".
    /// </summary>
    public class PasswordPromptDialog : Form
    {
        private Label lblTitle, lblUser, lblPass, lblStatus;
        private TextBox txtUser, txtPass;
        private Button btnOK, btnCancel;
        private CheckBox chkRemember;

        /// <summary>Session sau khi login thành công</summary>
        public SignUserSession Session { get; private set; }

        /// <summary>
        /// Hiển thị dialog hỏi password. Prefill username từ tham số hoặc globalVariables.UserName.
        /// Trả về session mới (đã được cache) hoặc null nếu user hủy.
        /// </summary>
        public static SignUserSession Prompt(IWin32Window owner,
            string prefillUsername = null, string title = null)
        {
            // Kiểm tra cache trước - nếu đã có session còn hạn thì trả luôn
            string uname = prefillUsername;
            if (string.IsNullOrEmpty(uname))
            {
                try { uname = globalVariables.UserName; } catch { }
            }

            if (!string.IsNullOrEmpty(uname))
            {
                var cached = SessionCache.Get(uname);
                if (cached != null) return cached;
            }

            // Cache không có → hiển thị dialog
            using (var dlg = new PasswordPromptDialog(uname, title))
            {
                if (dlg.ShowDialog(owner) != DialogResult.OK) return null;
                return dlg.Session;
            }
        }

        public PasswordPromptDialog(string prefillUsername, string title)
        {
            BuildUI(title ?? "Xác thực ký số");
            if (!string.IsNullOrEmpty(prefillUsername))
            {
                txtUser.Text = prefillUsername;
                txtPass.Select();
            }
            else
            {
                txtUser.Select();
            }
        }

        private void BuildUI(string title)
        {
            this.Text = title;
            this.Size = new Size(400, 240);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;

            lblTitle = new Label
            {
                Text = "🔐 Nhập mật khẩu để ký số",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(15, 12),
                Size = new Size(360, 22),
                ForeColor = Color.FromArgb(0, 114, 188)
            };
            this.Controls.Add(lblTitle);

            lblUser = new Label
            {
                Text = "Tên đăng nhập:",
                Location = new Point(15, 50),
                Size = new Size(100, 20),
                Font = new Font("Segoe UI", 9F)
            };
            this.Controls.Add(lblUser);

            txtUser = new TextBox
            {
                Location = new Point(120, 47),
                Width = 255,
                Font = new Font("Segoe UI", 9.5F)
            };
            this.Controls.Add(txtUser);

            lblPass = new Label
            {
                Text = "Mật khẩu:",
                Location = new Point(15, 82),
                Size = new Size(100, 20),
                Font = new Font("Segoe UI", 9F)
            };
            this.Controls.Add(lblPass);

            txtPass = new TextBox
            {
                Location = new Point(120, 79),
                Width = 255,
                UseSystemPasswordChar = true,
                Font = new Font("Segoe UI", 9.5F)
            };
            this.Controls.Add(txtPass);

            chkRemember = new CheckBox
            {
                Text = "Ghi nhớ trong 30 phút (không cần nhập lại khi ký tiếp)",
                Location = new Point(120, 108),
                Size = new Size(260, 22),
                Checked = true,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.DimGray
            };
            this.Controls.Add(chkRemember);

            lblStatus = new Label
            {
                Location = new Point(15, 138),
                Size = new Size(360, 20),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.Red
            };
            this.Controls.Add(lblStatus);

            btnOK = new Button
            {
                Text = "Ký số",
                Location = new Point(200, 165),
                Size = new Size(90, 32),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 114, 188),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
                // KHÔNG set DialogResult.OK ở đây - sẽ gán trong Click handler
                // để tránh form tự đóng trước khi validate password
            };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += btnOK_Click;
            this.Controls.Add(btnOK);

            btnCancel = new Button
            {
                Text = "Hủy",
                Location = new Point(295, 165),
                Size = new Size(80, 32),
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string u = (txtUser.Text ?? "").Trim();
            string p = txtPass.Text ?? "";

            if (string.IsNullOrEmpty(u))
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "Vui lòng nhập tên đăng nhập";
                txtUser.Focus();
                return;
            }
            if (string.IsNullOrEmpty(p))
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "Vui lòng nhập mật khẩu";
                txtPass.Focus();
                return;
            }

            this.Cursor = Cursors.WaitCursor;
            btnOK.Enabled = false;
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Text = "Đang xác thực...";
            Application.DoEvents();

            try
            {
                Session = UserRepository.Login(u, p);
                if (chkRemember.Checked)
                {
                    SessionCache.Put(Session);
                }
                try
                {
                    AuditLogger.Log(AuditEvent.Login, new AuditContext
                    {
                        UserId = Session.UserId,
                        Username = Session.Username
                    });
                }
                catch { /* ignore audit error */ }

                // Xác thực OK → đóng form
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                Session = null;
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "✗ " + ex.Message;
                txtPass.SelectAll();
                txtPass.Focus();
                try
                {
                    AuditLogger.LogFailure(AuditEvent.LoginFailed, u, ex.Message);
                }
                catch { }
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnOK.Enabled = true;
            }
        }
    }
}
