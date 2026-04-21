using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Dialog quản lý ảnh chữ ký cá nhân của user.
    /// - Xem ảnh hiện tại (nếu có)
    /// - Upload ảnh mới (JPG/PNG)
    /// - Xử lý nền trắng thành trong suốt (auto remove white background)
    /// - Xóa ảnh
    /// </summary>
    public class SignatureImageDialog : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly string _fullName;

        private PictureBox picPreview;
        private Button btnBrowse, btnRemoveBg, btnClear, btnSave, btnDelete, btnCancel;
        private Label lblStatus;
        private CheckBox chkRemoveBg;
        private TextBox txtPassword;

        private Bitmap _currentImage;      // ảnh đang xem
        private byte[] _originalImageBytes; // ảnh gốc đã load từ DB

        public SignatureImageDialog(SignUserSession session)
        {
            _userId = session.UserId;
            _username = session.Username;
            _fullName = session.FullName;

            BuildUI();
            LoadExistingImage(session.SignatureImage);
        }

        private void BuildUI()
        {
            this.Text = "Chữ ký hình ảnh - " + _username;
            this.Size = new Size(600, 560);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Header
            Label lblHeader = new Label
            {
                Text = "Chữ ký của: " + _fullName,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(15, 15),
                Size = new Size(560, 25),
                ForeColor = Color.FromArgb(0, 114, 188)
            };
            this.Controls.Add(lblHeader);

            Label lblInfo = new Label
            {
                Text = "Ảnh nên: nền trắng, kích thước vuông khoảng 300-600px, định dạng PNG/JPG",
                Font = new Font("Segoe UI", 8F),
                Location = new Point(15, 40),
                Size = new Size(560, 18),
                ForeColor = Color.Gray
            };
            this.Controls.Add(lblInfo);

            // Preview box
            picPreview = new PictureBox
            {
                Location = new Point(15, 70),
                Size = new Size(560, 280),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.WhiteSmoke
            };
            this.Controls.Add(picPreview);

            // Checkbox
            chkRemoveBg = new CheckBox
            {
                Text = "Tự động xóa nền trắng (cho chữ ký scan trên giấy)",
                Location = new Point(15, 360),
                Size = new Size(400, 22),
                Checked = true,
                Font = new Font("Segoe UI", 9F)
            };
            chkRemoveBg.CheckedChanged += (s, e) => ReprocessCurrentImage();
            this.Controls.Add(chkRemoveBg);

            // Buttons row 1
            btnBrowse = new Button
            {
                Text = "📂 Chọn ảnh...",
                Location = new Point(15, 390),
                Size = new Size(130, 32),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 114, 188),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBrowse.FlatAppearance.BorderSize = 0;
            btnBrowse.Click += btnBrowse_Click;
            this.Controls.Add(btnBrowse);

            btnClear = new Button
            {
                Text = "Xóa preview",
                Location = new Point(150, 390),
                Size = new Size(100, 32)
            };
            btnClear.Click += (s, e) =>
            {
                _currentImage = null;
                picPreview.Image = null;
                lblStatus.Text = "Đã xóa preview";
            };
            this.Controls.Add(btnClear);

            // Password
            Label lblPwd = new Label
            {
                Text = "Mật khẩu:",
                Location = new Point(15, 435),
                Size = new Size(80, 20),
                Font = new Font("Segoe UI", 9F)
            };
            this.Controls.Add(lblPwd);

            txtPassword = new TextBox
            {
                Location = new Point(100, 432),
                Width = 200,
                UseSystemPasswordChar = true,
                Font = new Font("Segoe UI", 9F)
            };
            this.Controls.Add(txtPassword);

            Label lblPwdHint = new Label
            {
                Text = "(để xác thực khi lưu/xóa)",
                Location = new Point(310, 435),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.Gray
            };
            this.Controls.Add(lblPwdHint);

            // Action buttons
            btnDelete = new Button
            {
                Text = "🗑 Xóa ảnh",
                Location = new Point(15, 470),
                Size = new Size(110, 32),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F)
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += btnDelete_Click;
            this.Controls.Add(btnDelete);

            btnSave = new Button
            {
                Text = "💾 Lưu ảnh",
                Location = new Point(360, 470),
                Size = new Size(110, 32),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += btnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button
            {
                Text = "Đóng",
                Location = new Point(475, 470),
                Size = new Size(100, 32),
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(btnCancel);
            this.CancelButton = btnCancel;

            // Status
            lblStatus = new Label
            {
                Location = new Point(15, 510),
                Size = new Size(560, 20),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.Gray
            };
            this.Controls.Add(lblStatus);
        }

        private void LoadExistingImage(byte[] imageBytes)
        {
            if (imageBytes == null || imageBytes.Length == 0)
            {
                lblStatus.Text = "Chưa có ảnh chữ ký - vui lòng upload";
                return;
            }

            try
            {
                _originalImageBytes = imageBytes;
                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    _currentImage = new Bitmap(ms);
                }
                picPreview.Image = _currentImage;
                lblStatus.Text = string.Format("Ảnh hiện tại: {0}×{1} px, {2:N0} bytes",
                    _currentImage.Width, _currentImage.Height, imageBytes.Length);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Lỗi đọc ảnh: " + ex.Message;
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Ảnh (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";
                ofd.Title = "Chọn ảnh chữ ký";
                if (ofd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    Bitmap original = new Bitmap(ofd.FileName);

                    // Giới hạn kích thước để không quá to
                    if (original.Width > 1000 || original.Height > 1000)
                    {
                        Bitmap resized = ResizeBitmap(original, 800, 800);
                        original.Dispose();
                        original = resized;
                    }

                    _currentImage = chkRemoveBg.Checked
                        ? RemoveWhiteBackground(original)
                        : new Bitmap(original);

                    original.Dispose();

                    picPreview.Image = _currentImage;
                    lblStatus.Text = string.Format("Đã tải: {0}×{1} px - Bấm 'Lưu ảnh' để lưu lên server",
                        _currentImage.Width, _currentImage.Height);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi đọc ảnh: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ReprocessCurrentImage()
        {
            // Khi toggle checkbox, xử lý lại từ ảnh gốc (nếu đã load)
            if (_currentImage == null) return;
            // Note: để đơn giản, chỉ áp dụng khi load ảnh mới
            // Nếu muốn toggle realtime cần giữ reference đến ảnh gốc
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_currentImage == null)
            {
                MessageBox.Show("Chưa có ảnh để lưu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu để xác thực.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            this.Cursor = Cursors.WaitCursor;
            btnSave.Enabled = false;
            lblStatus.Text = "Đang lưu...";
            Application.DoEvents();

            try
            {
                byte[] pngBytes;
                using (MemoryStream ms = new MemoryStream())
                {
                    _currentImage.Save(ms, ImageFormat.Png);
                    pngBytes = ms.ToArray();
                }

                UserRepository.UpdateSignatureImage(_userId, txtPassword.Text, pngBytes);

                // Update session cache nếu có
                var cached = SessionCache.Get(_username);
                if (cached != null) cached.SignatureImage = pngBytes;

                AuditLogger.LogSuccess("UPDATE_SIGNATURE_IMAGE", _username);

                MessageBox.Show("Đã lưu ảnh chữ ký thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblStatus.Text = "✓ Đã lưu ảnh";
                txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu ảnh: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "✗ Lỗi: " + ex.Message;
                AuditLogger.LogFailure("UPDATE_SIGNATURE_IMAGE", _username, ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Default;
                btnSave.Enabled = true;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu để xác thực.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (MessageBox.Show("Xóa ảnh chữ ký hiện tại?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                UserRepository.DeleteSignatureImage(_userId, txtPassword.Text);

                var cached = SessionCache.Get(_username);
                if (cached != null) cached.SignatureImage = null;

                _currentImage = null;
                picPreview.Image = null;
                lblStatus.Text = "✓ Đã xóa ảnh chữ ký";
                txtPassword.Clear();

                AuditLogger.LogSuccess("DELETE_SIGNATURE_IMAGE", _username);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // HELPERS
        // =========================================================
        private Bitmap ResizeBitmap(Bitmap src, int maxW, int maxH)
        {
            float ratio = Math.Min((float)maxW / src.Width, (float)maxH / src.Height);
            int w = (int)(src.Width * ratio);
            int h = (int)(src.Height * ratio);
            Bitmap dst = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(dst))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(src, 0, 0, w, h);
            }
            return dst;
        }

        /// <summary>
        /// Xóa nền trắng khỏi ảnh chữ ký - thay bằng transparent.
        /// Thuật toán đơn giản: pixel gần trắng (R, G, B > 220) → alpha = 0
        /// </summary>
        private Bitmap RemoveWhiteBackground(Bitmap src)
        {
            Bitmap result = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);

            // Lock bits để tăng tốc
            System.Drawing.Imaging.BitmapData srcData = src.LockBits(
                new Rectangle(0, 0, src.Width, src.Height),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            System.Drawing.Imaging.BitmapData dstData = result.LockBits(
                new Rectangle(0, 0, result.Width, result.Height),
                ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

            try
            {
                int bytes = Math.Abs(srcData.Stride) * src.Height;
                byte[] srcBuf = new byte[bytes];
                byte[] dstBuf = new byte[bytes];
                System.Runtime.InteropServices.Marshal.Copy(srcData.Scan0, srcBuf, 0, bytes);

                for (int i = 0; i < bytes; i += 4)
                {
                    byte b = srcBuf[i];
                    byte g = srcBuf[i + 1];
                    byte r = srcBuf[i + 2];
                    // byte a = srcBuf[i + 3];

                    // Ngưỡng: pixel gần trắng → trong suốt
                    if (r > 220 && g > 220 && b > 220)
                    {
                        dstBuf[i + 3] = 0; // alpha = 0
                    }
                    else
                    {
                        dstBuf[i] = b;
                        dstBuf[i + 1] = g;
                        dstBuf[i + 2] = r;
                        // Alpha scale theo độ sáng: pixel tối hơn → đậm hơn
                        int brightness = (r + g + b) / 3;
                        dstBuf[i + 3] = (byte)Math.Max(0, Math.Min(255, 255 - brightness));
                    }
                }

                System.Runtime.InteropServices.Marshal.Copy(dstBuf, 0, dstData.Scan0, bytes);
            }
            finally
            {
                src.UnlockBits(srcData);
                result.UnlockBits(dstData);
            }

            return result;
        }
    }
}
