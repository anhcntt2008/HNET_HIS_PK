using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace VMS.HIS.Sign
{
    // ================================================================
    // FORM XEM AUDIT LOG - có filter, export CSV
    // ================================================================
    public class AuditLogViewer : Form
    {
        private DateTimePicker dtpFrom, dtpTo;
        private TextBox txtUsername, txtFileName;
        private ComboBox cbEventType;
        private CheckBox chkOnlyFailed;
        private Button btnSearch, btnExport, btnRefresh, btnClose;
        private ListView lvLog;
        private Label lblCount;

        public AuditLogViewer()
        {
            BuildUI();
            DoSearch();
        }

        private void BuildUI()
        {
            this.Text = "Nhật ký hoạt động ký số";
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(900, 500);

            // Filter panel
            Panel pnlFilter = new Panel
            {
                Dock = DockStyle.Top,
                Height = 95,
                BackColor = Color.FromArgb(240, 244, 250)
            };
            this.Controls.Add(pnlFilter);

            // Row 1
            AddLabelTo(pnlFilter, "Từ ngày:", 10, 12);
            dtpFrom = new DateTimePicker
            {
                Location = new Point(75, 10),
                Width = 180,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy HH:mm",
                Value = DateTime.Today.AddDays(-7)
            };
            pnlFilter.Controls.Add(dtpFrom);

            AddLabelTo(pnlFilter, "Đến:", 265, 12);
            dtpTo = new DateTimePicker
            {
                Location = new Point(310, 10),
                Width = 180,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy HH:mm",
                Value = DateTime.Now.AddDays(1)
            };
            pnlFilter.Controls.Add(dtpTo);

            AddLabelTo(pnlFilter, "User:", 500, 12);
            txtUsername = new TextBox { Location = new Point(540, 10), Width = 140 };
            pnlFilter.Controls.Add(txtUsername);

            AddLabelTo(pnlFilter, "Loại:", 690, 12);
            cbEventType = new ComboBox
            {
                Location = new Point(730, 10),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbEventType.Items.Add("(Tất cả)");
            cbEventType.Items.AddRange(new object[] {
                "LOGIN", "LOGIN_FAILED", "LOGOUT", "REGISTER",
                "SIGN", "SIGN_FAILED",
                "VIEW_SIGNATURES", "OPEN_PDF", "PRINT", "DOWNLOAD"
            });
            cbEventType.SelectedIndex = 0;
            pnlFilter.Controls.Add(cbEventType);

            // Row 2
            AddLabelTo(pnlFilter, "File:", 10, 52);
            txtFileName = new TextBox { Location = new Point(75, 50), Width = 415 };
            pnlFilter.Controls.Add(txtFileName);

            chkOnlyFailed = new CheckBox
            {
                Text = "Chỉ lỗi",
                Location = new Point(500, 52),
                Size = new Size(80, 22)
            };
            pnlFilter.Controls.Add(chkOnlyFailed);

            btnSearch = new Button
            {
                Text = "🔍 Tìm kiếm",
                Location = new Point(590, 48),
                Size = new Size(100, 28),
                BackColor = Color.FromArgb(0, 114, 188),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnSearch.Click += (s, e) => DoSearch();
            pnlFilter.Controls.Add(btnSearch);

            btnExport = new Button
            {
                Text = "⬇ Xuất CSV",
                Location = new Point(700, 48),
                Size = new Size(100, 28)
            };
            btnExport.Click += ExportCsv;
            pnlFilter.Controls.Add(btnExport);

            btnRefresh = new Button
            {
                Text = "↻ Refresh",
                Location = new Point(810, 48),
                Size = new Size(90, 28)
            };
            btnRefresh.Click += (s, e) => DoSearch();
            pnlFilter.Controls.Add(btnRefresh);

            btnClose = new Button
            {
                Text = "Đóng",
                Location = new Point(910, 48),
                Size = new Size(80, 28),
                DialogResult = DialogResult.Cancel
            };
            pnlFilter.Controls.Add(btnClose);

            // Count label
            lblCount = new Label
            {
                Location = new Point(10, 80),
                Size = new Size(500, 15),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray
            };
            pnlFilter.Controls.Add(lblCount);

            // ListView
            lvLog = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 8.5F)
            };
            lvLog.Columns.Add("Thời gian", 140);
            lvLog.Columns.Add("Loại", 110);
            lvLog.Columns.Add("User", 120);
            lvLog.Columns.Add("File", 200);
            lvLog.Columns.Add("Lý do", 120);
            lvLog.Columns.Add("Trang", 50);
            lvLog.Columns.Add("Máy", 100);
            lvLog.Columns.Add("IP", 100);
            lvLog.Columns.Add("KQ", 40);
            lvLog.Columns.Add("Thời gian xử lý", 80);
            lvLog.Columns.Add("Lỗi", 200);
            lvLog.DoubleClick += ShowDetails;
            this.Controls.Add(lvLog);
            lvLog.BringToFront();
        }

        private void AddLabelTo(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(70, 20),
                Font = new Font("Segoe UI", 9F)
            });
        }

        private void DoSearch()
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                string username = string.IsNullOrWhiteSpace(txtUsername.Text) ? null : txtUsername.Text.Trim();
                string eventType = cbEventType.SelectedIndex <= 0 ? null : cbEventType.SelectedItem.ToString();
                string fileName = string.IsNullOrWhiteSpace(txtFileName.Text) ? null : txtFileName.Text.Trim();

                var rows = AuditLogger.Query(
                    dtpFrom.Value, dtpTo.Value,
                    username, eventType, fileName,
                    chkOnlyFailed.Checked, null, 2000);

                lvLog.BeginUpdate();
                lvLog.Items.Clear();
                foreach (var r in rows)
                {
                    ListViewItem item = new ListViewItem(r.EventTime.ToString("dd/MM/yyyy HH:mm:ss"));
                    item.SubItems.Add(r.EventType);
                    item.SubItems.Add(r.Username ?? "");
                    item.SubItems.Add(r.FileName == null ? "" : Path.GetFileName(r.FileName));
                    item.SubItems.Add(r.Reason ?? "");
                    item.SubItems.Add(r.PageNumber == null ? "" : r.PageNumber.ToString());
                    item.SubItems.Add(r.MachineName ?? "");
                    item.SubItems.Add(r.IpAddress ?? "");
                    item.SubItems.Add(r.IsSuccess ? "✓" : "✗");
                    item.SubItems.Add(r.DurationMs == null ? "" : r.DurationMs + " ms");
                    item.SubItems.Add(r.ErrorMessage ?? "");
                    item.Tag = r;

                    if (!r.IsSuccess)
                        item.BackColor = Color.FromArgb(255, 230, 230);
                    else if (r.EventType == AuditEvent.Sign)
                        item.BackColor = Color.FromArgb(230, 255, 230);

                    lvLog.Items.Add(item);
                }
                lvLog.EndUpdate();
                lblCount.Text = string.Format("Tìm thấy {0} bản ghi", rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải log: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void ShowDetails(object sender, EventArgs e)
        {
            if (lvLog.SelectedItems.Count == 0) return;
            var r = (AuditLogger.AuditLogRow)lvLog.SelectedItems[0].Tag;

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("LogId:         " + r.LogId);
            sb.AppendLine("Thời gian:     " + r.EventTime.ToString("dd/MM/yyyy HH:mm:ss.fff"));
            sb.AppendLine("Loại event:    " + r.EventType);
            sb.AppendLine("User:          " + r.Username + " (ID: " + r.UserId + ")");
            sb.AppendLine("Kết quả:       " + (r.IsSuccess ? "Thành công" : "Thất bại"));
            sb.AppendLine();
            sb.AppendLine("File:          " + r.FileName);
            sb.AppendLine("File hash:     " + r.FileHash);
            sb.AppendLine("Output:        " + r.OutputPath);
            sb.AppendLine();
            sb.AppendLine("Lý do ký:      " + r.Reason);
            sb.AppendLine("Địa điểm:      " + r.SignLocation);
            sb.AppendLine("Trang:         " + r.PageNumber);
            sb.AppendLine("Field name:    " + r.SignatureFieldName);
            sb.AppendLine();
            sb.AppendLine("Máy tính:      " + r.MachineName);
            sb.AppendLine("Windows user:  " + r.WindowsUser);
            sb.AppendLine("IP:            " + r.IpAddress);
            sb.AppendLine();
            sb.AppendLine("BatchId:       " + r.BatchId);
            sb.AppendLine("Step:          " + r.BatchStep);
            sb.AppendLine("Thời gian:     " + r.DurationMs + " ms");
            if (!string.IsNullOrEmpty(r.ErrorMessage))
            {
                sb.AppendLine();
                sb.AppendLine("Lỗi:");
                sb.AppendLine(r.ErrorMessage);
            }

            Form f = new Form
            {
                Text = "Chi tiết log #" + r.LogId,
                Size = new Size(700, 500),
                StartPosition = FormStartPosition.CenterParent
            };
            TextBox tb = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 9F),
                Text = sb.ToString(),
                WordWrap = false
            };
            f.Controls.Add(tb);
            f.ShowDialog(this);
        }

        private void ExportCsv(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV (*.csv)|*.csv";
                sfd.FileName = "audit_log_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        sw.WriteLine("Thời gian,Loại,User,File,Lý do,Trang,Máy,IP,KQ,Thời gian xử lý (ms),Lỗi");
                        foreach (ListViewItem item in lvLog.Items)
                        {
                            System.Text.StringBuilder row = new System.Text.StringBuilder();
                            for (int i = 0; i < item.SubItems.Count; i++)
                            {
                                if (i > 0) row.Append(",");
                                row.Append("\"" + (item.SubItems[i].Text ?? "").Replace("\"", "\"\"") + "\"");
                            }
                            sw.WriteLine(row.ToString());
                        }
                    }
                    MessageBox.Show("Đã xuất: " + sfd.FileName, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    // ================================================================
    // DIALOG QUẢN LÝ SESSION CACHE - xem/xóa session đang cache
    // ================================================================
    public class SessionManagerDialog : Form
    {
        private ListView lvSessions;
        private Button btnLogoutOne, btnLogoutAll, btnRefresh, btnClose;
        private Label lblInfo;
        private Timer timer;

        public SessionManagerDialog()
        {
            BuildUI();
            RefreshList();
            timer = new Timer { Interval = 5000 };
            timer.Tick += (s, e) => RefreshList();
            timer.Start();
            this.FormClosed += (s, e) => timer.Stop();
        }

        private void BuildUI()
        {
            this.Text = "Quản lý session";
            this.Size = new Size(720, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblInfo = new Label
            {
                Location = new Point(10, 10),
                Size = new Size(680, 35),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.DarkBlue
            };
            this.Controls.Add(lblInfo);

            lvSessions = new ListView
            {
                Location = new Point(10, 50),
                Size = new Size(580, 240),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Segoe UI", 9F)
            };
            lvSessions.Columns.Add("Username", 110);
            lvSessions.Columns.Add("Họ tên", 180);
            lvSessions.Columns.Add("Đăng nhập lúc", 130);
            lvSessions.Columns.Add("Hoạt động cuối", 130);
            lvSessions.Columns.Add("Còn lại", 80);
            this.Controls.Add(lvSessions);

            btnLogoutOne = new Button
            {
                Text = "Đăng xuất user này",
                Location = new Point(600, 50),
                Size = new Size(100, 50),
                Font = new Font("Segoe UI", 8.5F)
            };
            btnLogoutOne.Click += (s, e) =>
            {
                if (lvSessions.SelectedItems.Count == 0) return;
                string username = lvSessions.SelectedItems[0].SubItems[0].Text;
                SessionCache.Remove(username);
                AuditLogger.LogSuccess(AuditEvent.Logout, username);
                RefreshList();
            };
            this.Controls.Add(btnLogoutOne);

            btnLogoutAll = new Button
            {
                Text = "Đăng xuất tất cả",
                Location = new Point(600, 110),
                Size = new Size(100, 40),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogoutAll.Click += (s, e) =>
            {
                if (MessageBox.Show("Đăng xuất toàn bộ session?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    foreach (var u in SessionCache.GetActiveUsers())
                        AuditLogger.LogSuccess(AuditEvent.Logout, u.Username);
                    SessionCache.Clear();
                    RefreshList();
                }
            };
            this.Controls.Add(btnLogoutAll);

            btnRefresh = new Button
            {
                Text = "↻ Làm mới",
                Location = new Point(600, 160),
                Size = new Size(100, 30)
            };
            btnRefresh.Click += (s, e) => RefreshList();
            this.Controls.Add(btnRefresh);

            btnClose = new Button
            {
                Text = "Đóng",
                Location = new Point(600, 260),
                Size = new Size(100, 30),
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(btnClose);
            this.CancelButton = btnClose;
        }

        private void RefreshList()
        {
            var users = SessionCache.GetActiveUsers();
            lblInfo.Text = string.Format(
                "Có {0} session đang được cache. Timeout: {1} phút (sliding - reset mỗi khi sử dụng).",
                users.Count, SessionCache.TimeoutMinutes);

            lvSessions.BeginUpdate();
            lvSessions.Items.Clear();
            foreach (var u in users)
            {
                ListViewItem item = new ListViewItem(u.Username);
                item.SubItems.Add(u.FullName);
                item.SubItems.Add(u.CachedAt.ToString("dd/MM HH:mm:ss"));
                item.SubItems.Add(u.LastAccessed.ToString("dd/MM HH:mm:ss"));
                item.SubItems.Add(u.RemainingMinutes + " phút");
                if (u.RemainingMinutes < 5)
                    item.ForeColor = Color.OrangeRed;
                lvSessions.Items.Add(item);
            }
            lvSessions.EndUpdate();
        }
    }
}
