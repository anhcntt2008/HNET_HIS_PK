using System;
using System.Drawing;
using System.Windows.Forms;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Dialog đăng nhập - gọi UserRepository.Login để xác thực
    /// </summary>
    public class LoginDialog : Form
    {
        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnRegister, btnCancel;
        private Label lblStatus;

        public SignUserSession Session { get; private set; }

        public LoginDialog()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Đăng nhập ký số";
            this.Size = new Size(400, 230);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lbl1 = new Label
            {
                Text = "Tên đăng nhập:",
                Location = new Point(20, 20),
                Size = new Size(100, 20)
            };
            txtUsername = new TextBox
            {
                Location = new Point(130, 18),
                Width = 230,
                Font = new Font("Segoe UI", 9F)
            };

            Label lbl2 = new Label
            {
                Text = "Mật khẩu:",
                Location = new Point(20, 55),
                Size = new Size(100, 20)
            };
            txtPassword = new TextBox
            {
                Location = new Point(130, 53),
                Width = 230,
                UseSystemPasswordChar = true,
                Font = new Font("Segoe UI", 9F)
            };

            btnLogin = new Button
            {
                Text = "Đăng nhập",
                Location = new Point(130, 95),
                Size = new Size(110, 30),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 114, 188),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += btnLogin_Click;

            btnRegister = new Button
            {
                Text = "Đăng ký...",
                Location = new Point(250, 95),
                Size = new Size(110, 30)
            };
            btnRegister.Click += btnRegister_Click;

            btnCancel = new Button
            {
                Text = "Hủy",
                Location = new Point(20, 95),
                Size = new Size(100, 30),
                DialogResult = DialogResult.Cancel
            };

            lblStatus = new Label
            {
                Location = new Point(20, 140),
                Size = new Size(340, 40),
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 8F)
            };

            this.Controls.AddRange(new Control[] {
                lbl1, txtUsername, lbl2, txtPassword,
                btnLogin, btnRegister, btnCancel, lblStatus
            });
            this.AcceptButton = btnLogin;
            this.CancelButton = btnCancel;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblStatus.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return;
            }

            this.Cursor = Cursors.WaitCursor;
            lblStatus.Text = "Đang xác thực...";
            Application.DoEvents();

            try
            {
                Session = UserRepository.Login(
                    txtUsername.Text.Trim(), txtPassword.Text);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                AuditLogger.LogFailure(AuditEvent.LoginFailed,
                    txtUsername.Text.Trim(), ex.Message);
                lblStatus.Text = "Lỗi: " + ex.Message;
                txtPassword.Focus();
                txtPassword.SelectAll();
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (RegisterDialog dlg = new RegisterDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = dlg.Username;
                    txtPassword.Focus();
                    lblStatus.ForeColor = Color.Green;
                    lblStatus.Text = "Đăng ký thành công. Vui lòng đăng nhập.";
                }
            }
        }
    }

    /// <summary>
    /// Dialog đăng ký user mới - sinh cặp khóa RSA 2048
    /// </summary>
    public class RegisterDialog : Form
    {
        private TextBox txtUsername, txtFullName, txtPassword, txtConfirm;
        private Button btnOK, btnCancel;
        private Label lblStatus;
        private ProgressBar progress;

        public string Username { get; private set; }

        public RegisterDialog()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Đăng ký user mới";
            this.Size = new Size(420, 320);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int y = 20;
            AddLabel("Tên đăng nhập:", 20, y);
            txtUsername = new TextBox { Location = new Point(140, y - 2), Width = 240 };
            this.Controls.Add(txtUsername);

            y += 35;
            AddLabel("Họ và tên:", 20, y);
            txtFullName = new TextBox { Location = new Point(140, y - 2), Width = 240 };
            this.Controls.Add(txtFullName);

            y += 35;
            AddLabel("Mật khẩu:", 20, y);
            txtPassword = new TextBox
            {
                Location = new Point(140, y - 2), Width = 240,
                UseSystemPasswordChar = true
            };
            this.Controls.Add(txtPassword);

            y += 35;
            AddLabel("Nhập lại:", 20, y);
            txtConfirm = new TextBox
            {
                Location = new Point(140, y - 2), Width = 240,
                UseSystemPasswordChar = true
            };
            this.Controls.Add(txtConfirm);

            y += 40;
            Label hint = new Label
            {
                Text = "Hệ thống sẽ sinh cặp khóa RSA 2048 cho bạn.\n" +
                       "Private key được mã hóa bằng mật khẩu - KHÔNG QUÊN MẬT KHẨU!",
                Location = new Point(20, y),
                Size = new Size(380, 40),
                ForeColor = Color.DarkOrange,
                Font = new Font("Segoe UI", 8F)
            };
            this.Controls.Add(hint);

            y += 50;
            progress = new ProgressBar
            {
                Location = new Point(20, y),
                Size = new Size(380, 12),
                Style = ProgressBarStyle.Marquee,
                Visible = false
            };
            this.Controls.Add(progress);

            lblStatus = new Label
            {
                Location = new Point(20, y + 15),
                Size = new Size(380, 20),
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 8F)
            };
            this.Controls.Add(lblStatus);

            btnOK = new Button
            {
                Text = "Đăng ký",
                Location = new Point(200, 240),
                Size = new Size(90, 30),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnOK.Click += btnOK_Click;
            btnCancel = new Button
            {
                Text = "Hủy",
                Location = new Point(300, 240),
                Size = new Size(90, 30),
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private void AddLabel(string text, int x, int y)
        {
            this.Controls.Add(new Label
            {
                Text = text, Location = new Point(x, y), Size = new Size(120, 20)
            });
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblStatus.Text = "Vui lòng nhập đầy đủ thông tin.";
                return;
            }
            if (txtPassword.Text != txtConfirm.Text)
            {
                lblStatus.Text = "Mật khẩu xác nhận không khớp.";
                return;
            }
            if (txtPassword.Text.Length < 6)
            {
                lblStatus.Text = "Mật khẩu phải có ít nhất 6 ký tự.";
                return;
            }

            this.Cursor = Cursors.WaitCursor;
            progress.Visible = true;
            lblStatus.ForeColor = Color.Blue;
            lblStatus.Text = "Đang sinh cặp khóa RSA 2048 (có thể mất vài giây)...";
            btnOK.Enabled = false;
            Application.DoEvents();

            try
            {
                int userId = UserRepository.Register(
                    txtUsername.Text.Trim(),
                    txtFullName.Text.Trim(),
                    txtPassword.Text);

                Username = txtUsername.Text.Trim();

                AuditLogger.Log(AuditEvent.Register, new AuditContext
                {
                    UserId = userId,
                    Username = Username,
                    IsSuccess = true
                });

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "Lỗi: " + ex.Message;
                AuditLogger.LogFailure(AuditEvent.Register,
                    txtUsername.Text.Trim(), ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                progress.Visible = false;
                btnOK.Enabled = true;
            }
        }
    }
}
