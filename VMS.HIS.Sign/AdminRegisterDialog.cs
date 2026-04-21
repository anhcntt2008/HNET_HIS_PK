using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Dialog ADMIN: quản lý đăng ký ký số cho nhân viên.
    /// Hiển thị danh sách toàn bộ nhân viên trong dmuc_nhanvien, cho phép:
    /// - Đăng ký ký số (sinh cặp khóa) cho nhân viên chưa đăng ký
    /// - Xem trạng thái: đã đăng ký? có ảnh chữ ký?
    /// </summary>
    public class AdminRegisterDialog : Form
    {
        private ListView lvStaff;
        private Button btnRegister, btnRefresh, btnClose;
        private TextBox txtSearch;
        private Label lblStatus;

        private List<SignUserSummaryAll> _allUsers;

        public AdminRegisterDialog()
        {
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Quản lý đăng ký ký số cho nhân viên";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(700, 400);

            // Header
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(240, 244, 250)
            };
            this.Controls.Add(pnlHeader);

            Label lblTitle = new Label
            {
                Text = "Danh sách nhân viên - Trạng thái đăng ký ký số",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(15, 10),
                Size = new Size(500, 25),
                ForeColor = Color.FromArgb(0, 114, 188)
            };
            pnlHeader.Controls.Add(lblTitle);

            Label lblSearch = new Label
            {
                Text = "Tìm kiếm:",
                Location = new Point(15, 38),
                Size = new Size(70, 20),
                Font = new Font("Segoe UI", 9F)
            };
            pnlHeader.Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Location = new Point(85, 35),
                Width = 300,
                Font = new Font("Segoe UI", 9F)
            };
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            pnlHeader.Controls.Add(txtSearch);

            btnRefresh = new Button
            {
                Text = "↻ Làm mới",
                Location = new Point(400, 33),
                Size = new Size(90, 28)
            };
            btnRefresh.Click += (s, e) => LoadData();
            pnlHeader.Controls.Add(btnRefresh);

            // ListView
            lvStaff = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 9F),
                MultiSelect = false
            };
            lvStaff.Columns.Add("ID", 50);
            lvStaff.Columns.Add("Mã NV", 90);
            lvStaff.Columns.Add("User name", 110);
            lvStaff.Columns.Add("Họ tên", 250);
            lvStaff.Columns.Add("Đã ĐK ký số", 110);
            lvStaff.Columns.Add("Có ảnh CK", 100);
            lvStaff.DoubleClick += (s, e) => RegisterSelected();
            this.Controls.Add(lvStaff);
            lvStaff.BringToFront();

            // Footer
            Panel pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(245, 245, 245)
            };
            this.Controls.Add(pnlFooter);

            lblStatus = new Label
            {
                Location = new Point(15, 20),
                Size = new Size(500, 20),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.DarkBlue
            };
            pnlFooter.Controls.Add(lblStatus);

            btnRegister = new Button
            {
                Text = "✓ Đăng ký ký số cho nhân viên này",
                Location = new Point(530, 15),
                Size = new Size(230, 32),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += (s, e) => RegisterSelected();
            pnlFooter.Controls.Add(btnRegister);

            btnClose = new Button
            {
                Text = "Đóng",
                Location = new Point(770, 15),
                Size = new Size(90, 32),
                DialogResult = DialogResult.Cancel,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            pnlFooter.Controls.Add(btnClose);
            this.CancelButton = btnClose;
        }

        private void LoadData()
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                _allUsers = UserRepository.ListAllUsers();
                ApplyFilter();
                int registered = 0, hasImage = 0;
                foreach (var u in _allUsers)
                {
                    if (u.IsRegistered) registered++;
                    if (u.HasImage) hasImage++;
                }
                lblStatus.Text = string.Format(
                    "Tổng {0} nhân viên | {1} đã đăng ký ký số | {2} có ảnh chữ ký",
                    _allUsers.Count, registered, hasImage);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void ApplyFilter()
        {
            if (_allUsers == null) return;
            string keyword = (txtSearch.Text ?? "").Trim().ToLower();

            lvStaff.BeginUpdate();
            lvStaff.Items.Clear();
            foreach (var u in _allUsers)
            {
                if (!string.IsNullOrEmpty(keyword))
                {
                    bool match = (u.Username ?? "").ToLower().Contains(keyword)
                        || (u.FullName ?? "").ToLower().Contains(keyword)
                        || (u.EmployeeCode ?? "").ToLower().Contains(keyword);
                    if (!match) continue;
                }

                ListViewItem item = new ListViewItem(u.UserId.ToString());
                item.SubItems.Add(u.EmployeeCode ?? "");
                item.SubItems.Add(u.Username ?? "");
                item.SubItems.Add(u.FullName ?? "");
                item.SubItems.Add(u.IsRegistered ? "✓ Đã đăng ký" : "✗ Chưa");
                item.SubItems.Add(u.HasImage ? "✓ Có" : "");
                item.Tag = u;

                if (u.IsRegistered)
                    item.BackColor = Color.FromArgb(230, 255, 230);
                else
                    item.BackColor = Color.FromArgb(255, 248, 220);

                lvStaff.Items.Add(item);
            }
            lvStaff.EndUpdate();
        }

        private void RegisterSelected()
        {
            if (lvStaff.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 nhân viên.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SignUserSummaryAll u = (SignUserSummaryAll)lvStaff.SelectedItems[0].Tag;

            if (u.IsRegistered)
            {
                if (MessageBox.Show(
                    string.Format("Nhân viên '{0}' đã đăng ký ký số.\n\n" +
                                  "Bạn có muốn ĐĂNG KÝ LẠI (tạo cặp khóa mới)?\n\n" +
                                  "⚠ Lưu ý: Các tài liệu đã ký trước đó KHÔNG bị ảnh hưởng, " +
                                  "nhưng user sẽ không ký được tài liệu mới bằng key cũ nữa.",
                                  u.FullName),
                    "Đăng ký lại?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    != DialogResult.Yes)
                    return;
            }

            if (string.IsNullOrEmpty(u.Username))
            {
                MessageBox.Show("Nhân viên này chưa có user_name. Vui lòng cập nhật thông tin trước.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Hỏi password mặc định
            using (SetPasswordDialog pwdDlg = new SetPasswordDialog(u.FullName, u.Username))
            {
                if (pwdDlg.ShowDialog(this) != DialogResult.OK) return;

                this.Cursor = Cursors.WaitCursor;
                try
                {
                    UserRepository.Register(u.Username, u.FullName, pwdDlg.Password);
                    AuditLogger.LogSuccess(AuditEvent.Register, u.Username);

                    MessageBox.Show(string.Format(
                        "✓ Đã đăng ký ký số thành công cho '{0}'.\n\n" +
                        "Username: {1}\nMật khẩu: {2}\n\n" +
                        "Vui lòng giao mật khẩu này cho nhân viên và yêu cầu đổi sau lần đăng nhập đầu tiên.",
                        u.FullName, u.Username, pwdDlg.Password),
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    AuditLogger.LogFailure(AuditEvent.Register, u.Username, ex.Message);
                }
                finally
                {
                    this.Cursor = Cursors.Default;
                }
            }
        }
    }

    /// <summary>
    /// Dialog nhập/set mật khẩu khi đăng ký cho nhân viên
    /// </summary>
    public class SetPasswordDialog : Form
    {
        private TextBox txtPassword, txtConfirm;
        private CheckBox chkAutoGen;
        private Label lblHint;
        private Button btnOK, btnCancel;

        public string Password { get; private set; }

        public SetPasswordDialog(string fullName, string username)
        {
            this.Text = "Đặt mật khẩu ký số";
            this.Size = new Size(440, 260);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblTitle = new Label
            {
                Text = "Đăng ký cho: " + fullName,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(15, 10),
                Size = new Size(400, 22),
                ForeColor = Color.FromArgb(0, 114, 188)
            };
            this.Controls.Add(lblTitle);

            Label lblUsername = new Label
            {
                Text = "User: " + username,
                Location = new Point(15, 32),
                Size = new Size(400, 20),
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 8.5F)
            };
            this.Controls.Add(lblUsername);

            chkAutoGen = new CheckBox
            {
                Text = "Tự động sinh mật khẩu ngẫu nhiên (khuyên dùng)",
                Location = new Point(15, 60),
                Size = new Size(400, 22),
                Checked = true,
                Font = new Font("Segoe UI", 9F)
            };
            chkAutoGen.CheckedChanged += (s, e) => ToggleMode();
            this.Controls.Add(chkAutoGen);

            Label lbl1 = new Label
            {
                Text = "Mật khẩu:",
                Location = new Point(15, 95),
                Size = new Size(80, 20)
            };
            this.Controls.Add(lbl1);

            txtPassword = new TextBox
            {
                Location = new Point(100, 92),
                Width = 300,
                Font = new Font("Consolas", 10F),
                ReadOnly = true
            };
            this.Controls.Add(txtPassword);

            Label lbl2 = new Label
            {
                Text = "Xác nhận:",
                Location = new Point(15, 125),
                Size = new Size(80, 20)
            };
            this.Controls.Add(lbl2);

            txtConfirm = new TextBox
            {
                Location = new Point(100, 122),
                Width = 300,
                Font = new Font("Consolas", 10F),
                ReadOnly = true
            };
            this.Controls.Add(txtConfirm);

            lblHint = new Label
            {
                Text = "✓ Mật khẩu được sinh tự động. Bạn có thể xem và giao cho nhân viên.",
                Location = new Point(15, 155),
                Size = new Size(400, 30),
                ForeColor = Color.Green,
                Font = new Font("Segoe UI", 8.5F)
            };
            this.Controls.Add(lblHint);

            btnOK = new Button
            {
                Text = "Đăng ký",
                Location = new Point(220, 195),
                Size = new Size(90, 30),
                DialogResult = DialogResult.OK,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += btnOK_Click;
            this.Controls.Add(btnOK);

            btnCancel = new Button
            {
                Text = "Hủy",
                Location = new Point(315, 195),
                Size = new Size(90, 30),
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;

            ToggleMode(); // khởi tạo với auto-gen
        }

        private void ToggleMode()
        {
            if (chkAutoGen.Checked)
            {
                string pwd = GeneratePassword(10);
                txtPassword.Text = pwd;
                txtConfirm.Text = pwd;
                txtPassword.ReadOnly = true;
                txtConfirm.ReadOnly = true;
                txtPassword.UseSystemPasswordChar = false;
                txtConfirm.UseSystemPasswordChar = false;
                lblHint.Text = "✓ Mật khẩu sinh tự động - bạn có thể xem và giao cho nhân viên.";
                lblHint.ForeColor = Color.Green;
            }
            else
            {
                txtPassword.Text = "";
                txtConfirm.Text = "";
                txtPassword.ReadOnly = false;
                txtConfirm.ReadOnly = false;
                txtPassword.UseSystemPasswordChar = true;
                txtConfirm.UseSystemPasswordChar = true;
                lblHint.Text = "Nhập mật khẩu thủ công (ít nhất 6 ký tự)";
                lblHint.ForeColor = Color.DarkOrange;
                txtPassword.Focus();
            }
        }

        private string GeneratePassword(int length)
        {
            // Chỉ dùng ký tự dễ đọc (không nhầm lẫn 0/O, 1/l/I)
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";
            var rng = new System.Security.Cryptography.RNGCryptoServiceProvider();
            byte[] bytes = new byte[length];
            rng.GetBytes(bytes);
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
                sb.Append(chars[b % chars.Length]);
            return sb.ToString();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Mật khẩu không khớp.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }
            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }
            Password = txtPassword.Text;
        }
    }
}
