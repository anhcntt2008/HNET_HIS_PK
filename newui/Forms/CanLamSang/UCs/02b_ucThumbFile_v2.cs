using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace VNS.HIS.UI.HinhAnh
{
    /// <summary>
    /// Thumbnail 1 file (ảnh hoặc video) hiển thị trong tab Hình ảnh.
    /// V2 changes:
    ///  - Nền trắng thay vì đen (fix vấn đề ảnh hiển thị nền đen)
    ///  - 2 checkbox: "Upload" (đẩy lên server) và "In phiếu"
    ///  - Mặc định Upload = true (sync full folder), Print = false (user chọn 4 ảnh)
    /// </summary>
    public class ucThumbFile : UserControl
    {
        #region Fields & Properties
        private PictureBox picPreview;
        private CheckBox chkUpload;
        private CheckBox chkPrint;
        private Label lblName;
        private Label lblBadge;

        public string FilePath { get; private set; }
        public string FileName => Path.GetFileName(FilePath);
        public bool IsVideo { get; private set; }

        public long? IdFile { get; set; }
        public string LinkUrl { get; set; }

        /// <summary>Đánh dấu ảnh đã upload thành công (dim đi, disable chkUpload)</summary>
        public bool IsUploaded
        {
            get => _isUploaded;
            set
            {
                _isUploaded = value;
                if (value)
                {
                    chkUpload.Checked = true;
                    chkUpload.Enabled = false;
                    chkUpload.Text = "Đã đẩy ✓";
                    chkUpload.ForeColor = Color.Green;
                }
            }
        }
        private bool _isUploaded;

        public bool IsPickedForUpload
        {
            get => chkUpload.Checked;
            set => chkUpload.Checked = value;
        }

        public bool IsPickedForPrint
        {
            get => chkPrint.Checked;
            set => chkPrint.Checked = value;
        }

        public int PrintOrder
        {
            get => _printOrder;
            set
            {
                _printOrder = value;
                lblBadge.Text = value > 0 ? value.ToString() : "";
                lblBadge.Visible = value > 0;
            }
        }
        private int _printOrder;

        public event EventHandler PrintCheckedChanged;
        public event EventHandler UploadCheckedChanged;
        public event EventHandler DoubleClicked;
        #endregion

        public ucThumbFile(string filePath, Size thumbSize)
        {
            FilePath = filePath;
            IsVideo = IsVideoFile(filePath);
            BuildUI(thumbSize);
            LoadPreview();
        }

        #region UI Building
        private void BuildUI(Size thumbSize)
        {
            // FIX: nền control là trắng — tránh viền đen quanh ảnh
            BackColor = Color.White;
            Size = new Size(thumbSize.Width + 10, thumbSize.Height + 60);
            BorderStyle = BorderStyle.FixedSingle;
            Margin = new Padding(4);

            picPreview = new PictureBox
            {
                Location = new Point(5, 5),
                Size = thumbSize,
                SizeMode = PictureBoxSizeMode.Zoom,
                // FIX: nền PictureBox trắng thay vì đen
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            // Click ảnh = toggle In phiếu (nhanh cho user)
            picPreview.Click += (s, e) =>
            {
                if (!IsVideo) chkPrint.Checked = !chkPrint.Checked;
            };
            picPreview.DoubleClick += (s, e) => DoubleClicked?.Invoke(this, EventArgs.Empty);

            chkUpload = new CheckBox
            {
                Text = "Upload",
                Checked = true, // mặc định sync toàn bộ folder lên server
                Location = new Point(5, thumbSize.Height + 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(0, 102, 204)
            };
            chkUpload.CheckedChanged += (s, e) => UploadCheckedChanged?.Invoke(this, EventArgs.Empty);

            chkPrint = new CheckBox
            {
                Text = "In phiếu",
                Location = new Point(5, thumbSize.Height + 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(180, 60, 60)
            };
            chkPrint.CheckedChanged += (s, e) => PrintCheckedChanged?.Invoke(this, EventArgs.Empty);

            lblName = new Label
            {
                Text = TruncateName(FileName, 22),
                Location = new Point(thumbSize.Width - 130, thumbSize.Height + 38),
                AutoSize = false,
                Size = new Size(130, 18),
                Font = new Font("Segoe UI", 7F),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleRight
            };

            // Badge số thứ tự ảnh in 1..4 (góc phải trên)
            lblBadge = new Label
            {
                Text = "",
                Size = new Size(24, 24),
                Location = new Point(thumbSize.Width - 17, 5),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };

            Controls.Add(picPreview);
            Controls.Add(lblBadge);
            Controls.Add(chkUpload);
            Controls.Add(chkPrint);
            Controls.Add(lblName);
            lblBadge.BringToFront();
        }
        #endregion

        #region Load Preview
        private void LoadPreview()
        {
            try
            {
                if (IsVideo)
                {
                    picPreview.Image = CreateVideoIcon(picPreview.Size);
                    picPreview.SizeMode = PictureBoxSizeMode.CenterImage;
                }
                else
                {
                    picPreview.Image = LoadImageNoLock(FilePath);
                }
            }
            catch (Exception ex)
            {
                picPreview.Image = CreateErrorIcon(picPreview.Size, ex.Message);
            }
        }

        private static Image LoadImageNoLock(string path)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var ms = new MemoryStream())
            {
                fs.CopyTo(ms);
                ms.Position = 0;
                return Image.FromStream(ms);
            }
        }

        private static Image CreateVideoIcon(Size size)
        {
            var bmp = new Bitmap(size.Width, size.Height);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(50, 50, 55));
                int cx = size.Width / 2, cy = size.Height / 2, r = Math.Min(size.Width, size.Height) / 4;
                var pts = new[]
                {
                    new Point(cx - r/2, cy - r),
                    new Point(cx - r/2, cy + r),
                    new Point(cx + r,   cy)
                };
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.FillPolygon(Brushes.White, pts);
                using (var f = new Font("Segoe UI", 8F))
                    g.DrawString("VIDEO", f, Brushes.White, 4, size.Height - 18);
            }
            return bmp;
        }

        private static Image CreateErrorIcon(Size size, string msg)
        {
            var bmp = new Bitmap(size.Width, size.Height);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(245, 245, 245));
                using (var f = new Font("Segoe UI", 7F))
                    g.DrawString("Không đọc được\n" + TruncateName(msg, 30),
                                 f, Brushes.DarkOrange,
                                 new RectangleF(4, 4, size.Width - 8, size.Height - 8));
            }
            return bmp;
        }
        #endregion

        #region Helpers
        public static bool IsVideoFile(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            return ext == ".mp4" || ext == ".avi" || ext == ".mov"
                || ext == ".wmv" || ext == ".mkv" || ext == ".flv" || ext == ".webm";
        }

        public static bool IsImageFile(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png"
                || ext == ".bmp" || ext == ".gif" || ext == ".tif" || ext == ".tiff";
        }

        public static bool IsSupportedFile(string path)
            => IsImageFile(path) || IsVideoFile(path);

        private static string TruncateName(string s, int max)
            => string.IsNullOrEmpty(s) ? "" : (s.Length <= max ? s : s.Substring(0, max) + "...");
        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing) picPreview?.Image?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ucThumbFile
            // 
            this.Name = "ucThumbFile";
            this.Size = new System.Drawing.Size(232, 215);
            this.ResumeLayout(false);

        }
    }
}
