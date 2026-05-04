using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace VNS.HIS.UI.HinhAnh
{
    /// <summary>
    /// Thumbnail 1 file (ảnh hoặc video) hiển thị trong tab Hình ảnh.
    /// - Click PictureBox để tick/bỏ tick "In phiếu"
    /// - Double-click để mở file gốc bằng app mặc định của Windows
    /// - File video hiển thị icon video thay vì thumbnail
    /// </summary>
    public class ucThumbFile : UserControl
    {
        #region Fields & Properties
        private PictureBox picPreview;
        private CheckBox chkPrint;
        private Label lblName;
        private Label lblBadge; // số thứ tự 1..4 khi được chọn in

        public string FilePath { get; private set; }
        public string FileName => Path.GetFileName(FilePath);
        public bool IsVideo { get; private set; }

        /// <summary>Record trong kcb_hinhanh_file (null = file local chưa sync DB)</summary>
        public long? IdFile { get; set; }

        /// <summary>URL trên FTP/UNC sau khi upload (null = chưa upload)</summary>
        public string LinkUrl { get; set; }

        public bool IsPickedForPrint
        {
            get => chkPrint.Checked;
            set => chkPrint.Checked = value;
        }

        /// <summary>Thứ tự in (1..4). 0 = không in.</summary>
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
            Size = new Size(thumbSize.Width + 10, thumbSize.Height + 40);
            BorderStyle = BorderStyle.FixedSingle;
            Margin = new Padding(4);

            picPreview = new PictureBox
            {
                Location = new Point(5, 5),
                Size = thumbSize,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Black,
                Cursor = Cursors.Hand
            };
            picPreview.Click += (s, e) => chkPrint.Checked = !chkPrint.Checked;
            picPreview.DoubleClick += (s, e) => DoubleClicked?.Invoke(this, EventArgs.Empty);

            chkPrint = new CheckBox
            {
                Text = "In phiếu",
                Location = new Point(5, thumbSize.Height + 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 8F)
            };
            chkPrint.CheckedChanged += (s, e) => PrintCheckedChanged?.Invoke(this, EventArgs.Empty);

            lblName = new Label
            {
                Text = TruncateName(FileName, 20),
                Location = new Point(70, thumbSize.Height + 10),
                AutoSize = false,
                Size = new Size(thumbSize.Width - 65, 18),
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.Gray
            };

            // Badge hiển thị số thứ tự 1..4 khi được chọn in
            lblBadge = new Label
            {
                Text = "",
                Size = new Size(22, 22),
                Location = new Point(thumbSize.Width - 15, 5),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };

            Controls.Add(picPreview);
            Controls.Add(lblBadge);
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
                    // Hiển thị icon video — có thể thay bằng icon đẹp hơn từ resources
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
                // File có thể đang được máy chụp ghi → hiển thị placeholder
                picPreview.Image = CreateErrorIcon(picPreview.Size, ex.Message);
            }
        }

        /// <summary>
        /// Load ảnh KHÔNG lock file — cực kỳ quan trọng vì máy siêu âm
        /// có thể đang ghi thêm ảnh vào cùng folder.
        /// </summary>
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
                g.Clear(Color.FromArgb(40, 40, 40));
                // Vẽ tam giác play
                int cx = size.Width / 2, cy = size.Height / 2, r = Math.Min(size.Width, size.Height) / 4;
                var pts = new[]
                {
                    new Point(cx - r/2, cy - r),
                    new Point(cx - r/2, cy + r),
                    new Point(cx + r,   cy)
                };
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.FillPolygon(Brushes.White, pts);
            }
            return bmp;
        }

        private static Image CreateErrorIcon(Size size, string msg)
        {
            var bmp = new Bitmap(size.Width, size.Height);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(60, 60, 60));
                using (var f = new Font("Segoe UI", 7F))
                    g.DrawString("Không đọc được\n" + TruncateName(msg, 30),
                                 f, Brushes.Orange, new RectangleF(2, 2, size.Width - 4, size.Height - 4));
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
            if (disposing)
            {
                picPreview?.Image?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ucThumbFile
            // 
            this.Name = "ucThumbFile";
            this.Size = new System.Drawing.Size(290, 270);
            this.ResumeLayout(false);

        }
    }
}
