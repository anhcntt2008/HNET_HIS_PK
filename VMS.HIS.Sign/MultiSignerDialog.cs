using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Thông tin 1 người ký
    /// </summary>
    public class SignerInfo
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string DisplayName { get; set; }
        public string Reason { get; set; }
        public string Location { get; set; }

        // Vị trí chữ ký
        public int PageNumber { get; set; }       // 0 = trang cuối, >0 = trang cụ thể
        public int PositionIndex { get; set; }    // 0..5 khi dùng preset
        public bool CustomPosition { get; set; }  // true = dùng X/Y/W/H
        public float X { get; set; }
        public float Y { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }

        public bool PromptPasswordAtSign { get; set; }

        public SignerInfo()
        {
            Reason = "Ký phê duyệt";
            Location = "Hà Nội";
            PageNumber = 0;
            PositionIndex = 0;
            Width = 180;
            Height = 70;
            PromptPasswordAtSign = true;
        }
    }

    // ============================================================
    // Dialog danh sách người ký - NHẬN pdfPath để preview chọn vùng
    // ============================================================
    public class MultiSignerDialog : Form
    {
        private ListView lvSigners;
        private Button btnAdd, btnEdit, btnRemove, btnUp, btnDown;
        private Button btnOK, btnCancel;

        public List<SignerInfo> Signers { get; private set; }

        /// <summary>PDF file path để mở selector chọn vùng</summary>
        public string PdfPath { get; set; }

        public MultiSignerDialog(List<SignerInfo> existing = null, string pdfPath = null)
        {
            Signers = existing != null ? new List<SignerInfo>(existing) : new List<SignerInfo>();
            PdfPath = pdfPath;
            BuildUI();
            RefreshList();
        }

        private void BuildUI()
        {
            this.Text = "Cấu hình danh sách người ký";
            this.Size = new Size(880, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MinimizeBox = false;
            this.MaximizeBox = false;

            Label lblInfo = new Label
            {
                Text = "Thứ tự ký từ trên xuống. Vị trí 'Kéo chọn' = dùng chuột kéo trên PDF để xác định vùng chính xác.",
                Location = new Point(12, 10),
                Size = new Size(840, 30),
                ForeColor = Color.DarkBlue
            };
            this.Controls.Add(lblInfo);

            lvSigners = new ListView
            {
                Location = new Point(12, 45),
                Size = new Size(740, 360),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                MultiSelect = false,
                Font = new Font("Segoe UI", 9F)
            };
            lvSigners.Columns.Add("#", 35);
            lvSigners.Columns.Add("Username", 110);
            lvSigners.Columns.Add("Họ tên", 160);
            lvSigners.Columns.Add("Trang", 55);
            lvSigners.Columns.Add("Vị trí", 180);
            lvSigners.Columns.Add("Password", 80);
            lvSigners.Columns.Add("Lý do", 115);
            lvSigners.DoubleClick += (s, e) => EditSelected();
            this.Controls.Add(lvSigners);

            btnAdd = MakeButton("➕ Thêm", 760, 45, (s, e) => AddSigner());
            btnEdit = MakeButton("✏ Sửa", 760, 80, (s, e) => EditSelected());
            btnRemove = MakeButton("🗑 Xóa", 760, 115, (s, e) => RemoveSelected());
            btnUp = MakeButton("↑ Lên", 760, 160, (s, e) => Move(-1));
            btnDown = MakeButton("↓ Xuống", 760, 195, (s, e) => Move(1));

            btnOK = new Button
            {
                Text = "Bắt đầu ký",
                Location = new Point(570, 415),
                Size = new Size(100, 28),
                DialogResult = DialogResult.OK,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 114, 188),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOK.Click += (s, e) =>
            {
                if (Signers.Count == 0)
                {
                    MessageBox.Show("Chưa có người ký nào.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.None;
                }
            };
            btnCancel = new Button
            {
                Text = "Hủy",
                Location = new Point(680, 415),
                Size = new Size(80, 28),
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);
            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }

        private Button MakeButton(string text, int x, int y, EventHandler handler)
        {
            Button b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(100, 30),
                Font = new Font("Segoe UI", 9F)
            };
            b.Click += handler;
            this.Controls.Add(b);
            return b;
        }

        private void RefreshList()
        {
            lvSigners.Items.Clear();
            for (int i = 0; i < Signers.Count; i++)
            {
                SignerInfo s = Signers[i];
                ListViewItem item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(s.Username ?? "");
                item.SubItems.Add(s.DisplayName ?? "");
                item.SubItems.Add(s.PageNumber == 0 ? "Cuối" : s.PageNumber.ToString());
                item.SubItems.Add(FormatPosition(s));
                item.SubItems.Add(s.PromptPasswordAtSign ? "Hỏi khi ký" : "Đã nhập");
                item.SubItems.Add(s.Reason);
                lvSigners.Items.Add(item);
            }
        }

        private static string FormatPosition(SignerInfo s)
        {
            if (s.CustomPosition)
                return string.Format("Kéo chọn: ({0:F0},{1:F0}) {2:F0}×{3:F0}",
                    s.X, s.Y, s.Width, s.Height);
            return GetPositionName(s.PositionIndex);
        }

        public static string GetPositionName(int idx)
        {
            switch (idx)
            {
                case 0: return "Dưới - Phải";
                case 1: return "Dưới - Trái";
                case 2: return "Giữa - Phải";
                case 3: return "Giữa - Trái";
                case 4: return "Trên - Phải";
                case 5: return "Trên - Trái";
                default: return "Dưới - Phải";
            }
        }

        private void AddSigner()
        {
            SignerInfo s = new SignerInfo();
            s.PositionIndex = Signers.Count % 6;
            using (SignerEditDialog dlg = new SignerEditDialog(s, PdfPath))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Signers.Add(dlg.Signer);
                    RefreshList();
                }
            }
        }

        private void EditSelected()
        {
            if (lvSigners.SelectedIndices.Count == 0) return;
            int idx = lvSigners.SelectedIndices[0];
            using (SignerEditDialog dlg = new SignerEditDialog(Signers[idx], PdfPath))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    Signers[idx] = dlg.Signer;
                    RefreshList();
                }
            }
        }

        private void RemoveSelected()
        {
            if (lvSigners.SelectedIndices.Count == 0) return;
            Signers.RemoveAt(lvSigners.SelectedIndices[0]);
            RefreshList();
        }

        private void Move(int delta)
        {
            if (lvSigners.SelectedIndices.Count == 0) return;
            int idx = lvSigners.SelectedIndices[0];
            int newIdx = idx + delta;
            if (newIdx < 0 || newIdx >= Signers.Count) return;
            SignerInfo tmp = Signers[idx];
            Signers[idx] = Signers[newIdx];
            Signers[newIdx] = tmp;
            RefreshList();
            lvSigners.Items[newIdx].Selected = true;
        }
    }

    // ============================================================
    // Dialog edit 1 người ký - CÓ NÚT KÉO CHỌN VÙNG
    // ============================================================
    public class SignerEditDialog : Form
    {
        private ComboBox cbUser;
        private TextBox txtPassword, txtReason, txtLocation, txtPage;
        private ComboBox cbPosition;
        private CheckBox chkPromptPassword, chkCustomPos;
        private TextBox txtX, txtY, txtW, txtH;
        private Button btnOK, btnCancel, btnRefreshUsers, btnPickArea;
        private Label lblPickResult;

        private string _pdfPath;

        public SignerInfo Signer { get; private set; }

        public SignerEditDialog(SignerInfo signer, string pdfPath = null)
        {
            Signer = signer;
            _pdfPath = pdfPath;
            BuildUI();
            LoadUsers();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Thông tin người ký";
            this.Size = new Size(560, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MinimizeBox = false;
            this.MaximizeBox = false;

            int y = 15;
            AddLabel("User:", 15, y);
            cbUser = new ComboBox
            {
                Location = new Point(130, y),
                Width = 310,
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Display",
                ValueMember = "Username"
            };
            btnRefreshUsers = new Button
            {
                Text = "↻",
                Location = new Point(445, y - 1),
                Size = new Size(80, 22)
            };
            btnRefreshUsers.Click += (s, e) => LoadUsers();
            this.Controls.Add(cbUser);
            this.Controls.Add(btnRefreshUsers);

            y += 30;
            chkPromptPassword = new CheckBox
            {
                Text = "Yêu cầu nhập mật khẩu khi đến lượt ký (khuyên dùng)",
                Location = new Point(130, y),
                Size = new Size(395, 22),
                Checked = true
            };
            chkPromptPassword.CheckedChanged += (s, e) =>
                txtPassword.Enabled = !chkPromptPassword.Checked;
            this.Controls.Add(chkPromptPassword);

            y += 28;
            AddLabel("Mật khẩu:", 15, y);
            txtPassword = new TextBox
            {
                Location = new Point(130, y),
                Width = 395,
                UseSystemPasswordChar = true,
                Enabled = false
            };
            this.Controls.Add(txtPassword);

            y += 35;
            AddLabel("Lý do ký:", 15, y);
            txtReason = new TextBox { Location = new Point(130, y), Width = 395 };
            this.Controls.Add(txtReason);

            y += 30;
            AddLabel("Địa điểm:", 15, y);
            txtLocation = new TextBox { Location = new Point(130, y), Width = 395 };
            this.Controls.Add(txtLocation);

            y += 30;
            AddLabel("Trang ký:", 15, y);
            txtPage = new TextBox { Location = new Point(130, y), Width = 60 };
            Label lblHint = new Label
            {
                Text = "(0 = trang cuối, 1,2,3...)",
                Location = new Point(200, y + 3),
                Size = new Size(320, 20),
                ForeColor = Color.Gray
            };
            this.Controls.Add(txtPage);
            this.Controls.Add(lblHint);

            y += 30;
            AddLabel("Vị trí:", 15, y);
            cbPosition = new ComboBox
            {
                Location = new Point(130, y),
                Width = 395,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            for (int i = 0; i < 6; i++)
                cbPosition.Items.Add(MultiSignerDialog.GetPositionName(i));
            this.Controls.Add(cbPosition);

            y += 30;
            chkCustomPos = new CheckBox
            {
                Text = "Kéo chọn vùng trên PDF (đè lên vị trí mặc định):",
                Location = new Point(15, y),
                Size = new Size(350, 22)
            };
            chkCustomPos.CheckedChanged += (s, e) => UpdateCustomPos();
            this.Controls.Add(chkCustomPos);

            btnPickArea = new Button
            {
                Text = "📐 Kéo chọn vùng...",
                Location = new Point(370, y - 3),
                Size = new Size(155, 28),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(40, 150, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnPickArea.Click += btnPickArea_Click;
            this.Controls.Add(btnPickArea);

            y += 30;
            AddLabel("X:", 15, y);
            txtX = new TextBox { Location = new Point(40, y), Width = 70 };
            AddLabel("Y:", 120, y);
            txtY = new TextBox { Location = new Point(145, y), Width = 70 };
            AddLabel("W:", 225, y);
            txtW = new TextBox { Location = new Point(250, y), Width = 70 };
            AddLabel("H:", 330, y);
            txtH = new TextBox { Location = new Point(355, y), Width = 70 };
            this.Controls.Add(txtX); this.Controls.Add(txtY);
            this.Controls.Add(txtW); this.Controls.Add(txtH);

            y += 30;
            lblPickResult = new Label
            {
                Location = new Point(15, y),
                Size = new Size(510, 20),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.DarkGreen
            };
            this.Controls.Add(lblPickResult);

            btnOK = new Button
            {
                Text = "OK",
                Location = new Point(360, 400),
                Size = new Size(75, 28),
                DialogResult = DialogResult.OK
            };
            btnOK.Click += SaveData;
            btnCancel = new Button
            {
                Text = "Hủy",
                Location = new Point(445, 400),
                Size = new Size(75, 28),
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
                Text = text,
                Location = new Point(x, y + 3),
                Size = new Size(120, 20)
            });
        }

        private void LoadUsers()
        {
            try
            {
                List<SignUserSummary> users = UserRepository.ListUsers();
                cbUser.DataSource = null;
                List<object> items = new List<object>();
                foreach (SignUserSummary u in users)
                    items.Add(new
                    {
                        Username = u.Username,
                        FullName = u.FullName,
                        Display = u.Username + " - " + u.FullName
                    });
                cbUser.DataSource = items;
                cbUser.DisplayMember = "Display";
                cbUser.ValueMember = "Username";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách user:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            if (!string.IsNullOrEmpty(Signer.Username))
                cbUser.Text = Signer.Username;
            txtPassword.Text = Signer.Password ?? "";
            chkPromptPassword.Checked = Signer.PromptPasswordAtSign;
            txtPassword.Enabled = !chkPromptPassword.Checked;
            txtReason.Text = Signer.Reason ?? "";
            txtLocation.Text = Signer.Location ?? "";
            txtPage.Text = Signer.PageNumber.ToString();
            cbPosition.SelectedIndex = Signer.PositionIndex;
            chkCustomPos.Checked = Signer.CustomPosition;
            txtX.Text = Signer.X.ToString();
            txtY.Text = Signer.Y.ToString();
            txtW.Text = Signer.Width.ToString();
            txtH.Text = Signer.Height.ToString();
            UpdateCustomPos();
            UpdatePickResultLabel();
        }

        private void UpdatePickResultLabel()
        {
            if (Signer.CustomPosition && Signer.Width > 0)
            {
                lblPickResult.Text = string.Format(
                    "✓ Vùng đã chọn: Trang {0} | X={1:F0} Y={2:F0} W={3:F0} H={4:F0} (PDF point)",
                    Signer.PageNumber == 0 ? "cuối" : Signer.PageNumber.ToString(),
                    Signer.X, Signer.Y, Signer.Width, Signer.Height);
            }
            else
            {
                lblPickResult.Text = "";
            }
        }

        /// <summary>
        /// Mở SignatureAreaSelector để kéo chuột chọn vùng
        /// </summary>
        private void btnPickArea_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_pdfPath))
            {
                MessageBox.Show("Không có file PDF để chọn vùng.\n" +
                    "Vui lòng mở file PDF trước khi cấu hình ký.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Trang hiện tại (parse từ textbox)
            int page;
            if (!int.TryParse(txtPage.Text, out page)) page = 0;

            // Kích thước đề xuất
            float w = 180, h = 70;
            float.TryParse(txtW.Text, out w);
            float.TryParse(txtH.Text, out h);
            if (w <= 0) w = 180;
            if (h <= 0) h = 70;

            using (SignatureAreaSelector sel =
                new SignatureAreaSelector(_pdfPath, page, w, h))
            {
                if (sel.ShowDialog(this) != DialogResult.OK) return;

                // Nhận kết quả
                txtPage.Text = sel.SelectedPage.ToString();
                txtX.Text = sel.SelectedX.ToString("F0");
                txtY.Text = sel.SelectedY.ToString("F0");
                txtW.Text = sel.SelectedWidth.ToString("F0");
                txtH.Text = sel.SelectedHeight.ToString("F0");
                chkCustomPos.Checked = true;
                UpdateCustomPos();

                lblPickResult.Text = string.Format(
                    "✓ Đã chọn vùng: Trang {0} | X={1:F0} Y={2:F0} W={3:F0} H={4:F0}",
                    sel.SelectedPage, sel.SelectedX, sel.SelectedY,
                    sel.SelectedWidth, sel.SelectedHeight);
                lblPickResult.ForeColor = Color.DarkGreen;
            }
        }

        private void SaveData(object sender, EventArgs e)
        {
            dynamic sel = cbUser.SelectedItem;
            if (sel == null && string.IsNullOrWhiteSpace(cbUser.Text))
            {
                MessageBox.Show("Vui lòng chọn user.");
                this.DialogResult = DialogResult.None;
                return;
            }

            if (sel != null)
            {
                Signer.Username = sel.Username;
                Signer.DisplayName = sel.FullName;
            }
            else
            {
                Signer.Username = cbUser.Text.Trim();
            }

            Signer.PromptPasswordAtSign = chkPromptPassword.Checked;
            Signer.Password = chkPromptPassword.Checked ? null : txtPassword.Text;

            if (!Signer.PromptPasswordAtSign && string.IsNullOrEmpty(Signer.Password))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu hoặc tick chọn hỏi khi ký.");
                this.DialogResult = DialogResult.None;
                return;
            }

            Signer.Reason = txtReason.Text.Trim();
            Signer.Location = txtLocation.Text.Trim();
            int page;
            int.TryParse(txtPage.Text, out page);
            Signer.PageNumber = page;
            Signer.PositionIndex = Math.Max(0, cbPosition.SelectedIndex);
            Signer.CustomPosition = chkCustomPos.Checked;
            float f;
            float.TryParse(txtX.Text, out f); Signer.X = f;
            float.TryParse(txtY.Text, out f); Signer.Y = f;
            float.TryParse(txtW.Text, out f); Signer.Width = f > 0 ? f : 180;
            float.TryParse(txtH.Text, out f); Signer.Height = f > 0 ? f : 70;
        }

        private void UpdateCustomPos()
        {
            bool custom = chkCustomPos.Checked;
            txtX.Enabled = custom; txtY.Enabled = custom;
            txtW.Enabled = custom; txtH.Enabled = custom;
            cbPosition.Enabled = !custom;
        }
    }
}
