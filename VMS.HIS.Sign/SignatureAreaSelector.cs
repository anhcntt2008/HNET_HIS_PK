using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using PdfiumViewer;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Form cho phép user kéo chuột trên PDF để chọn vùng đặt chữ ký.
    /// Render từng trang PDF ra bitmap, overlay vùng chọn hiển thị real-time.
    /// Trả về: trang + rectangle tọa độ PDF point (gốc dưới-trái).
    /// </summary>
    public class SignatureAreaSelector : Form
    {
        // ============ KẾT QUẢ TRẢ VỀ ============
        /// <summary>Trang được chọn (1-based)</summary>
        public int SelectedPage { get; private set; }
        /// <summary>Tọa độ X (PDF point, gốc dưới-trái)</summary>
        public float SelectedX { get; private set; }
        /// <summary>Tọa độ Y (PDF point, gốc dưới-trái)</summary>
        public float SelectedY { get; private set; }
        /// <summary>Chiều rộng (PDF point)</summary>
        public float SelectedWidth { get; private set; }
        /// <summary>Chiều cao (PDF point)</summary>
        public float SelectedHeight { get; private set; }

        // ============ STATE ============
        private PdfDocument _doc;
        private int _currentPage;          // 0-based
        private Bitmap _pageBitmap;        // Bitmap đã render của trang hiện tại
        private float _renderScale = 1.5f; // Zoom render (1.5 = 150%)

        // Vùng kéo chuột (đơn vị: screen pixel trên bitmap)
        private bool _isDragging;
        private Point _dragStart;
        private Point _dragEnd;
        private Rectangle _selectedRect;   // Vùng đã chọn (bitmap coords)
        private bool _hasSelection;

        // Kích thước mặc định đề xuất (PDF point)
        private float _suggestedWidth;
        private float _suggestedHeight;

        // ============ UI CONTROLS ============
        private ToolStrip toolStrip;
        private ToolStripButton btnPrevPage, btnNextPage;
        private ToolStripLabel lblPageInfo;
        private ToolStripSeparator sep1;
        private ToolStripButton btnZoomOut, btnZoomIn;
        private ToolStripLabel lblZoom;
        private ToolStripSeparator sep2;
        private ToolStripLabel lblInstruction;
        private Panel panelCanvas;
        private PictureBox picBox;
        private Panel bottomPanel;
        private Label lblCoords;
        private Button btnOK, btnCancel, btnReset;

        public SignatureAreaSelector(string pdfPath, int initialPage = 0,
            float suggestedWidth = 180, float suggestedHeight = 70)
        {
            _suggestedWidth = suggestedWidth;
            _suggestedHeight = suggestedHeight;

            BuildUI();
            LoadPdf(pdfPath, initialPage);
        }

        private void BuildUI()
        {
            this.Text = "Chọn vùng đặt chữ ký - Kéo chuột để vẽ vùng";
            this.Size = new Size(1100, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(800, 600);
            this.KeyPreview = true;

            // ===== TOOLSTRIP TRÊN =====
            toolStrip = new ToolStrip { ImageScalingSize = new Size(20, 20) };

            btnPrevPage = new ToolStripButton("◀ Trang trước") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            btnPrevPage.Click += (s, e) => GotoPage(_currentPage - 1);
            btnNextPage = new ToolStripButton("Trang sau ▶") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            btnNextPage.Click += (s, e) => GotoPage(_currentPage + 1);
            lblPageInfo = new ToolStripLabel("Trang 1/1") { Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            sep1 = new ToolStripSeparator();
            btnZoomOut = new ToolStripButton("🔍-") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            btnZoomOut.Click += (s, e) => ChangeZoom(-0.25f);
            btnZoomIn = new ToolStripButton("🔍+") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            btnZoomIn.Click += (s, e) => ChangeZoom(0.25f);
            lblZoom = new ToolStripLabel("150%");
            sep2 = new ToolStripSeparator();
            lblInstruction = new ToolStripLabel(
                "💡 Kéo chuột để vẽ vùng đặt chữ ký. Kéo lại để chọn vùng mới.")
            {
                ForeColor = Color.DarkBlue
            };

            toolStrip.Items.AddRange(new ToolStripItem[] {
                btnPrevPage, lblPageInfo, btnNextPage,
                sep1,
                btnZoomOut, lblZoom, btnZoomIn,
                sep2,
                lblInstruction
            });
            this.Controls.Add(toolStrip);

            // ===== BOTTOM PANEL =====
            bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Color.FromArgb(240, 244, 250)
            };
            this.Controls.Add(bottomPanel);

            lblCoords = new Label
            {
                Location = new Point(15, 18),
                Size = new Size(600, 20),
                Font = new Font("Consolas", 9F),
                Text = "Chưa có vùng chọn",
                ForeColor = Color.Gray
            };
            bottomPanel.Controls.Add(lblCoords);

            btnReset = new Button
            {
                Text = "Xóa vùng",
                Location = new Point(790, 12),
                Size = new Size(85, 30)
            };
            btnReset.Click += (s, e) =>
            {
                _hasSelection = false;
                _selectedRect = Rectangle.Empty;
                lblCoords.Text = "Chưa có vùng chọn";
                lblCoords.ForeColor = Color.Gray;
                btnOK.Enabled = false;
                picBox.Invalidate();
            };
            bottomPanel.Controls.Add(btnReset);

            btnOK = new Button
            {
                Text = "✓ Chọn vùng này",
                Location = new Point(880, 12),
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(0, 114, 188),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Enabled = false,
                DialogResult = DialogResult.None
            };
            btnOK.Click += btnOK_Click;
            bottomPanel.Controls.Add(btnOK);

            btnCancel = new Button
            {
                Text = "Hủy",
                Location = new Point(1005, 12),
                Size = new Size(75, 30),
                DialogResult = DialogResult.Cancel
            };
            bottomPanel.Controls.Add(btnCancel);
            this.CancelButton = btnCancel;

            // ===== CANVAS PANEL - scroll được =====
            panelCanvas = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(80, 80, 80),
                AutoScroll = true
            };
            this.Controls.Add(panelCanvas);
            panelCanvas.BringToFront();

            // PictureBox hiển thị PDF
            picBox = new PictureBox
            {
                BackColor = Color.White,
                SizeMode = PictureBoxSizeMode.AutoSize,
                Cursor = Cursors.Cross
            };
            picBox.MouseDown += PicBox_MouseDown;
            picBox.MouseMove += PicBox_MouseMove;
            picBox.MouseUp += PicBox_MouseUp;
            picBox.Paint += PicBox_Paint;
            panelCanvas.Controls.Add(picBox);

            // Key bindings
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.PageDown || e.KeyCode == Keys.Right)
                    GotoPage(_currentPage + 1);
                else if (e.KeyCode == Keys.PageUp || e.KeyCode == Keys.Left)
                    GotoPage(_currentPage - 1);
                else if (e.Control && e.KeyCode == Keys.Oemplus)
                    ChangeZoom(0.25f);
                else if (e.Control && e.KeyCode == Keys.OemMinus)
                    ChangeZoom(-0.25f);
            };
        }

        // =========================================================
        // LOAD PDF
        // =========================================================
        private void LoadPdf(string pdfPath, int initialPage)
        {
            try
            {
                _doc = PdfDocument.Load(pdfPath);
                if (_doc.PageCount == 0)
                    throw new Exception("PDF không có trang nào");

                int target = initialPage > 0
                    ? Math.Min(initialPage - 1, _doc.PageCount - 1)
                    : _doc.PageCount - 1;
                GotoPage(target);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được PDF:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void GotoPage(int pageIndex)
        {
            if (_doc == null) return;
            if (pageIndex < 0 || pageIndex >= _doc.PageCount) return;

            _currentPage = pageIndex;
            _hasSelection = false;
            _selectedRect = Rectangle.Empty;

            RenderCurrentPage();
            UpdateNavState();
        }

        private void ChangeZoom(float delta)
        {
            float newScale = _renderScale + delta;
            if (newScale < 0.5f || newScale > 4.0f) return;
            _renderScale = newScale;
            lblZoom.Text = ((int)(_renderScale * 100)) + "%";
            RenderCurrentPage();
        }

        /// <summary>
        /// Render trang PDF hiện tại ra bitmap với scale đã chọn
        /// </summary>
        private void RenderCurrentPage()
        {
            try
            {
                // Lấy kích thước trang (đơn vị: point)
                SizeF pageSizePt = _doc.PageSizes[_currentPage];

                // Tính kích thước pixel cần render
                // PDF point: 1 point = 1/72 inch, 96 DPI => *96/72 = *1.333
                int widthPx = (int)(pageSizePt.Width * 96 / 72 * _renderScale);
                int heightPx = (int)(pageSizePt.Height * 96 / 72 * _renderScale);

                // Dispose bitmap cũ
                if (_pageBitmap != null) _pageBitmap.Dispose();

                _pageBitmap = (Bitmap)_doc.Render(
                    _currentPage, widthPx, heightPx, 96, 96,
                    PdfRenderFlags.Annotations);

                picBox.Image = _pageBitmap;
                picBox.Size = _pageBitmap.Size;

                UpdateCoordsLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi render trang PDF:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateNavState()
        {
            btnPrevPage.Enabled = _currentPage > 0;
            btnNextPage.Enabled = _currentPage < _doc.PageCount - 1;
            lblPageInfo.Text = string.Format("Trang {0}/{1}",
                _currentPage + 1, _doc.PageCount);
        }

        // =========================================================
        // MOUSE DRAG - vẽ vùng chọn
        // =========================================================
        private void PicBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _isDragging = true;
            _dragStart = e.Location;
            _dragEnd = e.Location;
            _hasSelection = false;
            picBox.Invalidate();
        }

        private void PicBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging) return;
            _dragEnd = e.Location;
            picBox.Invalidate();
            UpdateCoordsLabelFromDrag();
        }

        private void PicBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (!_isDragging) return;
            _isDragging = false;
            _dragEnd = e.Location;

            Rectangle r = RectFromPoints(_dragStart, _dragEnd);

            // Kiểm tra kích thước tối thiểu (tránh click lỡ)
            if (r.Width < 20 || r.Height < 10)
            {
                _hasSelection = false;
                _selectedRect = Rectangle.Empty;
                btnOK.Enabled = false;
                picBox.Invalidate();
                lblCoords.Text = "Vùng quá nhỏ - vui lòng kéo vùng rộng hơn";
                lblCoords.ForeColor = Color.OrangeRed;
                return;
            }

            // Giới hạn trong bitmap
            r = Rectangle.Intersect(r, new Rectangle(0, 0, _pageBitmap.Width, _pageBitmap.Height));
            _selectedRect = r;
            _hasSelection = true;
            btnOK.Enabled = true;
            picBox.Invalidate();
            UpdateCoordsLabel();
        }

        private Rectangle RectFromPoints(Point p1, Point p2)
        {
            int x = Math.Min(p1.X, p2.X);
            int y = Math.Min(p1.Y, p2.Y);
            int w = Math.Abs(p2.X - p1.X);
            int h = Math.Abs(p2.Y - p1.Y);
            return new Rectangle(x, y, w, h);
        }

        // =========================================================
        // VẼ OVERLAY VÙNG CHỌN
        // =========================================================
        private void PicBox_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            if (_isDragging)
            {
                // Đang kéo - vẽ vùng tạm
                Rectangle r = RectFromPoints(_dragStart, _dragEnd);
                DrawSelectionBox(g, r, Color.FromArgb(60, 0, 114, 188), Color.FromArgb(0, 114, 188));
            }
            else if (_hasSelection)
            {
                // Đã chọn - vẽ vùng cố định
                DrawSelectionBox(g, _selectedRect,
                    Color.FromArgb(80, 0, 180, 0), Color.Green);

                // Label "Chữ ký sẽ đặt ở đây"
                if (_selectedRect.Width >= 80 && _selectedRect.Height >= 30)
                {
                    using (Font f = new Font("Segoe UI", 9F, FontStyle.Bold))
                    using (Brush br = new SolidBrush(Color.DarkGreen))
                    {
                        string text = "✍ Chữ ký ở đây";
                        SizeF sz = g.MeasureString(text, f);
                        PointF tp = new PointF(
                            _selectedRect.X + (_selectedRect.Width - sz.Width) / 2,
                            _selectedRect.Y + (_selectedRect.Height - sz.Height) / 2);
                        g.DrawString(text, f, br, tp);
                    }
                }
            }
        }

        private void DrawSelectionBox(Graphics g, Rectangle r, Color fillColor, Color borderColor)
        {
            if (r.Width < 2 || r.Height < 2) return;

            using (Brush fill = new SolidBrush(fillColor))
                g.FillRectangle(fill, r);

            using (Pen pen = new Pen(borderColor, 2))
            {
                pen.DashStyle = DashStyle.Dash;
                g.DrawRectangle(pen, r);
            }

            // Vẽ 4 handle ở 4 góc
            int hs = 6;
            using (Brush bh = new SolidBrush(borderColor))
            {
                g.FillRectangle(bh, r.Left - hs / 2, r.Top - hs / 2, hs, hs);
                g.FillRectangle(bh, r.Right - hs / 2, r.Top - hs / 2, hs, hs);
                g.FillRectangle(bh, r.Left - hs / 2, r.Bottom - hs / 2, hs, hs);
                g.FillRectangle(bh, r.Right - hs / 2, r.Bottom - hs / 2, hs, hs);
            }
        }

        // =========================================================
        // HIỂN THỊ TỌA ĐỘ (QUY ĐỔI RA PDF POINT)
        // =========================================================
        private void UpdateCoordsLabelFromDrag()
        {
            Rectangle r = RectFromPoints(_dragStart, _dragEnd);
            RectangleF pdfRect = BitmapToPdfRect(r);
            lblCoords.ForeColor = Color.DarkBlue;
            lblCoords.Text = string.Format(
                "Đang vẽ: X={0:F0}, Y={1:F0}, W={2:F0}, H={3:F0} (PDF point)",
                pdfRect.X, pdfRect.Y, pdfRect.Width, pdfRect.Height);
        }

        private void UpdateCoordsLabel()
        {
            if (!_hasSelection)
            {
                lblCoords.Text = "Chưa có vùng chọn - Kéo chuột để vẽ vùng";
                lblCoords.ForeColor = Color.Gray;
                return;
            }
            RectangleF pdfRect = BitmapToPdfRect(_selectedRect);
            lblCoords.ForeColor = Color.DarkGreen;
            lblCoords.Text = string.Format(
                "✓ Đã chọn: Trang {0} | X={1:F0}, Y={2:F0}, W={3:F0}, H={4:F0} (PDF point)",
                _currentPage + 1, pdfRect.X, pdfRect.Y, pdfRect.Width, pdfRect.Height);
        }

        /// <summary>
        /// Convert rectangle (bitmap pixel, gốc trên-trái)
        /// → rectangle PDF (point, gốc dưới-trái)
        /// </summary>
        private RectangleF BitmapToPdfRect(Rectangle bmpRect)
        {
            if (_pageBitmap == null) return RectangleF.Empty;

            SizeF pageSizePt = _doc.PageSizes[_currentPage];
            float sx = pageSizePt.Width / _pageBitmap.Width;
            float sy = pageSizePt.Height / _pageBitmap.Height;

            float pdfX = bmpRect.X * sx;
            float pdfW = bmpRect.Width * sx;
            float pdfH = bmpRect.Height * sy;

            // Flip Y: bitmap gốc trên-trái, PDF gốc dưới-trái
            // pdfY = pageHeight - (bmpY + bmpHeight) * sy
            float pdfY = pageSizePt.Height - (bmpRect.Y + bmpRect.Height) * sy;

            return new RectangleF(pdfX, pdfY, pdfW, pdfH);
        }

        // =========================================================
        // OK - TRẢ VỀ KẾT QUẢ
        // =========================================================
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!_hasSelection) return;

            RectangleF pdfRect = BitmapToPdfRect(_selectedRect);
            SelectedPage = _currentPage + 1;  // 1-based
            SelectedX = pdfRect.X;
            SelectedY = pdfRect.Y;
            SelectedWidth = pdfRect.Width;
            SelectedHeight = pdfRect.Height;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (_pageBitmap != null) _pageBitmap.Dispose();
            if (_doc != null) _doc.Dispose();
        }
    }
}
