using System;
using System.Drawing;
using System.Windows.Forms;
using PdfiumViewer;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Chọn vùng ký bằng ControlPaint.DrawReversibleFrame - vẽ khung XOR lên màn hình.
    /// 
    /// Flow AUTO-SIGN:
    ///   1. User bấm "Ký" → Start() kích hoạt chế độ chọn vùng
    ///   2. User kéo chuột trên PDF vẽ khung (khung dashed XOR khi đang kéo)
    ///   3. Thả chuột → TỰ ĐỘNG confirm → AreaSelected event → ký ngay
    ///   
    /// User có thể nhấn ESC bất cứ lúc nào để hủy.
    /// Không còn cần nhấn Enter hay bấm nút Xác nhận nữa.
    /// </summary>
    public class SignatureAreaOverlay : IDisposable
    {
        private readonly PdfViewer _pdfViewer;
        private readonly PdfRenderer _renderer;

        private bool _isActive;
        private bool _isDragging;

        // Tọa độ theo SCREEN (cho DrawReversibleFrame)
        private Point _dragStartScreen;
        private Point _dragEndScreen;

        // Rectangle đã chọn (renderer client coords)
        private Rectangle _selectedRectClient;
        private bool _hasSelection;

        // Độ lớn tối thiểu để vùng được coi là hợp lệ (tránh click nhầm = đường thẳng)
        private const int MIN_WIDTH = 40;
        private const int MIN_HEIGHT = 20;

        private Cursor _originalCursor;

        public event Action<SignatureAreaResult> AreaSelected;
        public event Action Cancelled;
        public event Action SelectionChanged;

        public bool HasSelection { get { return _hasSelection; } }

        public SignatureAreaOverlay(PdfViewer pdfViewer)
        {
            _pdfViewer = pdfViewer;
            _renderer = pdfViewer.Renderer;
        }

        public void Start()
        {
            if (_isActive) return;
            _isActive = true;

            _originalCursor = _renderer.Cursor;
            _renderer.Cursor = Cursors.Cross;

            _renderer.MouseDown += Renderer_MouseDown;
            _renderer.MouseMove += Renderer_MouseMove;
            _renderer.MouseUp += Renderer_MouseUp;

            Form parentForm = _renderer.FindForm();
            if (parentForm != null)
                parentForm.KeyDown += Parent_KeyDown;

            _renderer.Focus();
        }

        public void Stop()
        {
            if (!_isActive) return;
            _isActive = false;

            // Xóa khung XOR nếu đang kéo
            if (_isDragging)
                DrawXorFrame(_dragStartScreen, _dragEndScreen);
            _isDragging = false;

            _renderer.Cursor = _originalCursor;
            _renderer.MouseDown -= Renderer_MouseDown;
            _renderer.MouseMove -= Renderer_MouseMove;
            _renderer.MouseUp -= Renderer_MouseUp;

            Form parentForm = _renderer.FindForm();
            if (parentForm != null) parentForm.KeyDown -= Parent_KeyDown;

            _hasSelection = false;
        }

        public void Dispose()
        {
            Stop();
        }

        // =========================================================
        // KEY - chỉ xử lý ESC để hủy (không cần Enter nữa vì auto-confirm)
        // =========================================================
        private void Parent_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_isActive) return;
            if (e.KeyCode == Keys.Escape)
            {
                // Xóa khung XOR nếu đang kéo
                if (_isDragging)
                {
                    DrawXorFrame(_dragStartScreen, _dragEndScreen);
                    _isDragging = false;
                }
                if (Cancelled != null) Cancelled();
                e.Handled = true;
            }
        }

        // =========================================================
        // MOUSE - kéo thả chuột = vẽ khung + auto-confirm
        // =========================================================
        private void Renderer_MouseDown(object sender, MouseEventArgs e)
        {
            if (!_isActive) return;
            if (e.Button != MouseButtons.Left) return;

            _hasSelection = false;
            _isDragging = true;
            _dragStartScreen = _renderer.PointToScreen(e.Location);
            _dragEndScreen = _dragStartScreen;

            _renderer.Focus();
        }

        private void Renderer_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isActive || !_isDragging) return;

            // Xóa khung cũ (XOR lại sẽ làm nó biến mất)
            DrawXorFrame(_dragStartScreen, _dragEndScreen);

            _dragEndScreen = _renderer.PointToScreen(e.Location);

            // Vẽ khung mới
            DrawXorFrame(_dragStartScreen, _dragEndScreen);
        }

        private void Renderer_MouseUp(object sender, MouseEventArgs e)
        {
            if (!_isActive || !_isDragging) return;

            // Xóa khung XOR cuối
            DrawXorFrame(_dragStartScreen, _dragEndScreen);
            _isDragging = false;

            // Convert sang client coord của renderer
            Point p1 = _renderer.PointToClient(_dragStartScreen);
            Point p2 = _renderer.PointToClient(_dragEndScreen);
            Rectangle r = new Rectangle(
                Math.Min(p1.X, p2.X), Math.Min(p1.Y, p2.Y),
                Math.Abs(p2.X - p1.X), Math.Abs(p2.Y - p1.Y));

            // Vùng quá nhỏ → có thể là click nhầm, bỏ qua
            if (r.Width < MIN_WIDTH || r.Height < MIN_HEIGHT)
            {
                _hasSelection = false;
                if (SelectionChanged != null) SelectionChanged();
                return;
            }

            _selectedRectClient = r;
            _hasSelection = true;
            if (SelectionChanged != null) SelectionChanged();

            // ===== AUTO CONFIRM - ký ngay sau khi thả chuột =====
            // Dùng BeginInvoke để UI cập nhật xong trước khi dialog ký pop lên
            // (tránh cảm giác khựng khi mouse up)
            if (_renderer.IsHandleCreated)
            {
                _renderer.BeginInvoke(new Action(delegate
                {
                    if (_isActive && _hasSelection) Confirm();
                }));
            }
            else
            {
                Confirm();
            }
        }

        // =========================================================
        // VẼ KHUNG XOR (khi đang kéo)
        // =========================================================
        private Rectangle ScreenRectFromPoints(Point p1, Point p2)
        {
            int x = Math.Min(p1.X, p2.X);
            int y = Math.Min(p1.Y, p2.Y);
            int w = Math.Abs(p2.X - p1.X);
            int h = Math.Abs(p2.Y - p1.Y);
            return new Rectangle(x, y, w, h);
        }

        private void DrawXorFrame(Point startScreen, Point endScreen)
        {
            Rectangle r = ScreenRectFromPoints(startScreen, endScreen);
            if (r.Width < 2 || r.Height < 2) return;

            // Vẽ khung dashed màu đen (XOR với mọi background)
            ControlPaint.DrawReversibleFrame(r, Color.Black, FrameStyle.Dashed);
        }

        // =========================================================
        // CONFIRM - gọi tự động sau khi thả chuột
        // =========================================================
        public void Confirm()
        {
            if (!_hasSelection) return;
            if (AreaSelected == null) return;

            SignatureAreaResult result = ConvertToPdfCoordinates(_selectedRectClient);
            if (result == null)
            {
                MessageBox.Show(
                    "Vùng chọn không nằm trên trang PDF nào. Vui lòng kéo lại trong vùng trang.",
                    "Vùng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _hasSelection = false;
                return;
            }
            AreaSelected(result);
        }

        private SignatureAreaResult ConvertToPdfCoordinates(Rectangle rendererRect)
        {
            if (_renderer == null || _pdfViewer.Document == null) return null;

            Point center = new Point(
                rendererRect.X + rendererRect.Width / 2,
                rendererRect.Y + rendererRect.Height / 2);

            int pageIndex = -1;
            Rectangle pageBoundsOnScreen = Rectangle.Empty;
            for (int i = 0; i < _pdfViewer.Document.PageCount; i++)
            {
                Rectangle pb = _renderer.BoundsFromPdf(new PdfRectangle(i,
                    new RectangleF(0, 0,
                        _pdfViewer.Document.PageSizes[i].Width,
                        _pdfViewer.Document.PageSizes[i].Height)));

                if (pb.Contains(center))
                {
                    pageIndex = i;
                    pageBoundsOnScreen = pb;
                    break;
                }
            }

            if (pageIndex < 0) return null;

            SizeF pageSize = _pdfViewer.Document.PageSizes[pageIndex];
            float sx = pageSize.Width / pageBoundsOnScreen.Width;
            float sy = pageSize.Height / pageBoundsOnScreen.Height;

            float relX = rendererRect.X - pageBoundsOnScreen.X;
            float relY = rendererRect.Y - pageBoundsOnScreen.Y;

            float pdfX = relX * sx;
            float pdfW = rendererRect.Width * sx;
            float pdfH = rendererRect.Height * sy;
            float pdfY = pageSize.Height - (relY + rendererRect.Height) * sy;

            if (pdfX < 0) pdfX = 0;
            if (pdfY < 0) pdfY = 0;
            if (pdfX + pdfW > pageSize.Width) pdfW = pageSize.Width - pdfX;
            if (pdfY + pdfH > pageSize.Height) pdfH = pageSize.Height - pdfY;

            return new SignatureAreaResult
            {
                PageNumber = pageIndex + 1,
                X = pdfX, Y = pdfY, Width = pdfW, Height = pdfH
            };
        }
    }

    public class SignatureAreaResult
    {
        public int PageNumber;
        public float X, Y, Width, Height;
    }
}
