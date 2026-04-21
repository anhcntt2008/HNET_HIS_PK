using System;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using NLog;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Điều phối toàn bộ flow: load file đã ký / sinh file từ Crystal / ký / upload lại server.
    /// Tương thích .NET Framework 4.0 + C# 4.0 + SubSonic 2.2.
    ///
    /// Flow:
    ///   1. EnsureLocalFile(): query DB → download nếu có, hoặc export từ Crystal
    ///   2. SignAndUpload(signer, area): ký → upload → update DB
    ///   3. ResignFlow(): xóa file cũ + tạo mới
    /// </summary>
    public class PrintPreviewController
    {
        private static readonly Logger log = LogManager.GetCurrentClassLogger();

        // ===== Context =====
        private readonly ReportDocument _rptDoc;
        private readonly KcbLuotkham _objLuotkham;
        private readonly SysReport _objReport;
        private readonly string _reportCode;
        private readonly string _soPhieu;

        private readonly string _localBasePath;

        // ===== State (dùng backing field thay vì auto-property initializer cho C# 4.0) =====
        private string _localPdfPath;
        private string _relativePath;
        private long _fileId = -1;
        private bool _isAlreadySigned = false;

        public string LocalPdfPath { get { return _localPdfPath; } }
        public string RelativePath { get { return _relativePath; } }
        public long FileId { get { return _fileId; } }
        public bool IsAlreadySigned { get { return _isAlreadySigned; } }

        // ===== Constructor =====
        public PrintPreviewController(ReportDocument rptDoc, KcbLuotkham objLuotkham,
            SysReport objReport, string reportCode, string soPhieu)
        {
            if (rptDoc == null) throw new ArgumentNullException("rptDoc");
            if (objLuotkham == null) throw new ArgumentNullException("objLuotkham");
            if (objReport == null) throw new ArgumentNullException("objReport");

            _rptDoc = rptDoc;
            _objLuotkham = objLuotkham;
            _objReport = objReport;
            _reportCode = reportCode ?? "";
            _soPhieu = soPhieu ?? "";

            _localBasePath = Path.Combine(Application.StartupPath, "PDFFile");
            if (!Directory.Exists(_localBasePath))
            {
                try { Directory.CreateDirectory(_localBasePath); } catch { }
            }

            _relativePath = BuildRelativePath();
        }

        // =========================================================
        // HELPERS
        // =========================================================
        private string BuildRelativePath()
        {
            // Giống logic code gốc - không cần try-catch vì NgayTiepdon là DateTime non-null
            return string.Format("{0}/{1}/{2}/{3}",
                _objLuotkham.NgayTiepdon.ToString("yyyy"),
                _objLuotkham.NgayTiepdon.ToString("MM"),
                _objLuotkham.NgayTiepdon.ToString("dd"),
                _objLuotkham.MaLuotkham);
        }

        private string BuildLocalFullPath()
        {
            string dir = Path.Combine(_localBasePath, _relativePath.Replace('/', Path.DirectorySeparatorChar));
            if (!Directory.Exists(dir))
            {
                try { Directory.CreateDirectory(dir); }
                catch (Exception ex)
                {
                    log.Trace("CreateDirectory error: " + ex.Message);
                    throw;
                }
            }
            return Path.Combine(dir,
                string.Format("{0}_{1}.pdf", _reportCode, _soPhieu));
        }

        /// <summary>
        /// Lấy tên report file chuẩn từ cấu hình SysReport.
        /// Ưu tiên FileRieng > FileChuan (logic từ code gốc).
        /// </summary>
        private string GetReportName()
        {
            if (_objReport == null) return "";
            string fileRieng = "";
            string fileChuan = "";
            try { fileRieng = Utility.sDbnull(_objReport.FileRieng, ""); } catch { }
            try { fileChuan = Utility.sDbnull(_objReport.FileChuan, ""); } catch { }
            return string.IsNullOrEmpty(fileRieng) ? fileChuan : fileRieng;
        }

        /// <summary>
        /// Kiểm tra SysReport có IsSign=1 không. SubSonic 2.2 có thể generate
        /// IsSign là int? hoặc int → handle cả 2 trường hợp qua Utility.ByteDbnull.
        /// </summary>
        private bool IsReportRequiresSign()
        {
            if (_objReport == null) return false;
            try
            {
                // SubSonic 2.2 thường generate IsSign là int? hoặc byte?
                // Dùng reflection an toàn hơn hardcode type
                object val = _objReport.IsSign;
                if (val == null) return false;
                int i;
                if (int.TryParse(val.ToString(), out i)) return i == 1;
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Lấy MaLuotkham (không bị null vì code gốc không check null)
        /// </summary>
        private string GetMaLuotkham()
        {
            return _objLuotkham.MaLuotkham;
        }

        /// <summary>
        /// Lấy MaBaocao
        /// </summary>
        private string GetMaBaocao()
        {
            return _objReport.MaBaocao;
        }

        // =========================================================
        // 1. ENSURE LOCAL FILE
        //    Bước 1: Tìm file đã ký trong DB theo 4 keys (ma_luotkham, report_code, id_phieu, ma_phieu)
        //    Bước 2: Nếu có DuongdanDaky → download về local để hiển thị
        //    Bước 3: Nếu không có → export từ Crystal Report + insert DB record mới
        // =========================================================
        public string EnsureLocalFile()
        {
            string reportName = GetReportName();
            string localPath = BuildLocalFullPath();
            string maLuotkham = GetMaLuotkham();
            string reportCode = GetMaBaocao();
            const string maPhieu = "FILE"; // constant dùng chung cho toàn bộ HIS

            // ===== BƯỚC 1: Query DB tìm file (ƯU TIÊN file đã ký) =====
            KcbThongtinFile objFile = null;
            try
            {
                // Dùng FindSignedFile (4 keys chuẩn) trước
                objFile = FileRepository.FindSignedFile(
                    maLuotkham, reportCode, _soPhieu, maPhieu);

                // Fallback: dùng SP cũ (có thêm reportName) nếu FindSignedFile không thấy
                if (objFile == null)
                {
                    objFile = FileRepository.FindFile(
                        maLuotkham, reportCode, reportName, _soPhieu);
                }
            }
            catch (Exception ex)
            {
                log.Trace("FindFile error: " + ex.Message);
                // Không throw - vẫn tiếp tục tạo mới từ Crystal
            }

            // ===== BƯỚC 2: Có record trong DB → download từ server =====
            if (objFile != null)
            {
                try
                {
                    _fileId = Utility.Int64Dbnull(objFile.IdFile);
                    _isAlreadySigned = FileRepository.IsSigned(objFile);

                    // Ưu tiên DuongdanDaky (file đã ký), fallback DuongDan
                    string serverPath = Utility.sDbnull(objFile.DuongdanDaky, "");
                    if (string.IsNullOrEmpty(serverPath))
                        serverPath = Utility.sDbnull(objFile.DuongDan, "");

                    // ===== TỐI ƯU TỐC ĐỘ: Nếu file local đã tồn tại + không quá cũ → dùng luôn =====
                    // File local ở Application.StartupPath/PDFFile/yyyy/MM/dd/maLuotkham/
                    // Chỉ áp dụng khi file có kích thước > 1KB (file nhỏ hơn có thể lỗi)
                    if (File.Exists(localPath))
                    {
                        try
                        {
                            FileInfo fi = new FileInfo(localPath);
                            if (fi.Length > 1024)
                            {
                                _localPdfPath = localPath;
                                log.Trace("Using cached local file (skip download): " + localPath);
                                return localPath;
                            }
                        }
                        catch { /* ignore - fall through to download */ }
                    }

                    if (!string.IsNullOrEmpty(serverPath))
                    {
                        byte[] bytes = FileService.GetFileBytes(
                            Utility.sDbnull(objFile.ReportName, ""),
                            serverPath,
                            Utility.sDbnull(objFile.MaPhieu, "FILE"));

                        if (bytes != null && bytes.Length > 0)
                        {
                            File.WriteAllBytes(localPath, bytes);
                            _localPdfPath = localPath;
                            log.Trace("Downloaded existing file: " + serverPath);
                            return localPath;
                        }
                    }
                    log.Trace("DB có record nhưng file server không tải được → tạo lại từ Crystal");
                }
                catch (Exception ex)
                {
                    log.Trace("Download existing file error: " + ex.Message);
                    // fall through - tạo lại từ Crystal
                }
            }

            // ===== Chưa có file hoặc download lỗi → export từ Crystal =====
            // TỐI ƯU: nếu file local đã tồn tại (từ lần trước) → dùng luôn, không export lại
            if (File.Exists(localPath))
            {
                try
                {
                    FileInfo fi = new FileInfo(localPath);
                    if (fi.Length > 1024)
                    {
                        _localPdfPath = localPath;
                        _isAlreadySigned = false;
                        log.Trace("Using cached local file (no DB record): " + localPath);
                        return localPath;
                    }
                }
                catch { }
            }

            try
            {
                _rptDoc.ExportToDisk(ExportFormatType.PortableDocFormat, localPath);
            }
            catch (Exception ex)
            {
                log.Trace("ExportToDisk error: " + ex.Message);
                throw new Exception("Lỗi xuất file PDF từ Crystal Report: " + ex.Message, ex);
            }

            _localPdfPath = localPath;
            _isAlreadySigned = false;

            // ===== Insert record mới nếu report yêu cầu ký =====
            if (IsReportRequiresSign())
            {
                try
                {
                    string relativeFile = string.Format("{0}/{1}_{2}.pdf",
                        _relativePath, _reportCode, _soPhieu);
                    _fileId = FileRepository.InsertNewFile(
                        GetMaLuotkham(),
                        GetMaBaocao(),
                        reportName,
                        _soPhieu,
                        relativeFile,
                        _soPhieu);
                }
                catch (Exception ex)
                {
                    log.Trace("InsertNewFile error: " + ex.Message);
                    // Không throw - file đã sinh xong, chỉ lỗi insert DB
                }
            }

            log.Trace("Created new PDF from Crystal: " + localPath);
            return localPath;
        }

        // =========================================================
        // 2. SIGN AND UPLOAD
        // =========================================================
        public string SignAndUpload(IPdfSigner signer, SignatureAreaResult area)
        {
            if (signer == null) throw new ArgumentNullException("signer");
            if (string.IsNullOrEmpty(_localPdfPath) || !File.Exists(_localPdfPath))
                throw new InvalidOperationException("Chưa có file PDF để ký. Gọi EnsureLocalFile() trước.");

            string outputPath = _localPdfPath.Substring(0, _localPdfPath.Length - 4) + "_signed.pdf";

            // ===== Build SignParams =====
            string displayName = "";
            string displayUser = "";
            try { displayName = globalVariables.gv_strTenNhanvien ?? ""; } catch { }
            try { displayUser = globalVariables.UserName ?? ""; } catch { }

            SignParams p = new SignParams();
            p.InputPdfPath = _localPdfPath;
            p.OutputPdfPath = outputPath;
            p.Reason = "Ký phê duyệt";
            p.Location = displayName;
            p.DisplayFullName = displayName;
            p.DisplayUsername = displayUser;

            if (area != null)
            {
                p.PageNumber = area.PageNumber;
                p.X = area.X;
                p.Y = area.Y;
                p.Width = area.Width;
                p.Height = area.Height;
            }
            else
            {
                // Mặc định góc dưới-phải trang cuối
                p.PageNumber = 0;
                p.X = 380;
                p.Y = 40;
                p.Width = 180;
                p.Height = 70;
            }

            // ===== Thực hiện ký =====
            System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                signer.SignPdf(p);
            }
            catch (Exception ex)
            {
                log.Trace("SignPdf error: " + ex.Message);
                throw new Exception("Lỗi ký PDF: " + ex.Message, ex);
            }
            sw.Stop();

            if (!File.Exists(outputPath))
                throw new Exception("Ký xong nhưng không tìm thấy file output: " + outputPath);

            // ===== LƯU FILE LOCAL (ghi đè file gốc để user thấy file đã ký) =====
            // outputPath đang là XXX_signed.pdf - copy sang XXX.pdf để file chính = file đã ký
            try
            {
                File.Copy(outputPath, _localPdfPath, true);
                log.Trace("Overwritten local file with signed version: " + _localPdfPath);
            }
            catch (Exception ex)
            {
                log.Trace("Overwrite local error: " + ex.Message);
                // Không throw - chỉ là tiện ích, không quan trọng
            }

            // ===== Upload file đã ký =====
            string remoteSignedPath = string.Format("{0}/{1}_{2}_signed.pdf",
                _relativePath, _reportCode, _soPhieu);

            byte[] signedBytes;
            try
            {
                signedBytes = File.ReadAllBytes(outputPath);
            }
            catch (Exception ex)
            {
                throw new Exception("Không đọc được file đã ký: " + ex.Message, ex);
            }

            bool uploaded = false;
            try
            {
                uploaded = FileService.WriteFile(
                    Path.GetFileName(outputPath), remoteSignedPath, "FILE", signedBytes);
            }
            catch (Exception ex)
            {
                log.Trace("WriteFile error: " + ex.Message);
            }

            if (!uploaded)
            {
                throw new Exception("Không upload được file đã ký lên server. File local: " + outputPath);
            }

            // ===== Update DB hoặc Insert mới nếu chưa có =====
            if (_fileId > 0)
            {
                try
                {
                    FileRepository.UpdateSignedFile(_fileId, remoteSignedPath,
                        signer.SignerDisplayName);
                    log.Trace("Updated KcbThongtinFile id=" + _fileId);
                }
                catch (Exception ex)
                {
                    log.Trace("UpdateSignedFile error: " + ex.Message);
                }
            }
            else
            {
                // Chưa có record (có thể user mở file bằng đường dẫn không qua controller)
                // → Insert record mới với trạng thái đã ký
                try
                {
                    string reportName = GetReportName();
                    long newId = FileRepository.InsertSignedFile(
                        GetMaLuotkham(), GetMaBaocao(), reportName,
                        _soPhieu, remoteSignedPath, signer.SignerDisplayName);
                    _fileId = newId;
                    log.Trace("Inserted new signed KcbThongtinFile id=" + newId);
                }
                catch (Exception ex)
                {
                    log.Trace("InsertSignedFile error: " + ex.Message);
                }
            }

            _isAlreadySigned = true;

            // ===== Audit log =====
            try
            {
                AuditContext ctx = new AuditContext();
                ctx.Username = displayUser;
                ctx.FileName = Path.GetFileName(outputPath);
                ctx.OutputPath = remoteSignedPath;
                ctx.Reason = "Phương thức: " + signer.Method.ToString();
                ctx.PageNumber = p.PageNumber;
                ctx.DurationMs = (int)sw.ElapsedMilliseconds;
                ctx.IsSuccess = true;
                AuditLogger.Log(AuditEvent.Sign, ctx);
            }
            catch { /* ignore audit log error */ }

            log.Trace(string.Format("Signed & uploaded: {0} - method={1}, {2}ms",
                remoteSignedPath, signer.Method, sw.ElapsedMilliseconds));

            return outputPath;
        }

        // =========================================================
        // 3. RE-SIGN (ký lại)
        // =========================================================
        public string ResignFlow()
        {
            if (_fileId < 0)
            {
                return EnsureLocalFile();
            }

            // Dùng FileRepository thay vì KcbThongtinFile.FetchByID trực tiếp
            // để tránh lỗi nếu SubSonic 2.2 generate method khác
            try
            {
                KcbThongtinFile objFile = FileRepository.FetchById(_fileId);
                if (objFile != null)
                {
                    // Xóa file đã ký cũ trên server
                    string signedPath = Utility.sDbnull(objFile.DuongdanDaky, "");
                    if (!string.IsNullOrEmpty(signedPath))
                    {
                        try { FileService.DeleteFile(signedPath); }
                        catch (Exception ex) { log.Trace("Delete signed file error: " + ex.Message); }
                    }

                    // Xóa file gốc
                    string origPath = Utility.sDbnull(objFile.DuongDan, "");
                    if (!string.IsNullOrEmpty(origPath))
                    {
                        try { FileService.DeleteFile(origPath); }
                        catch (Exception ex) { log.Trace("Delete orig file error: " + ex.Message); }
                    }

                    // Xóa record DB
                    FileRepository.DeleteById(_fileId);
                }
            }
            catch (Exception ex)
            {
                log.Trace("ResignFlow cleanup error: " + ex.Message);
            }

            // Reset state
            _fileId = -1;
            _isAlreadySigned = false;
            _localPdfPath = null;

            // Tạo lại file mới
            return EnsureLocalFile();
        }

        // =========================================================
        // CLEANUP
        // =========================================================
        public void Cleanup()
        {
            try
            {
                string dir = Path.Combine(_localBasePath,
                    _relativePath.Replace('/', Path.DirectorySeparatorChar));
                if (!Directory.Exists(dir)) return;

                string[] files = Directory.GetFiles(dir);
                foreach (string f in files)
                {
                    try { File.Delete(f); }
                    catch { /* ignore */ }
                }
            }
            catch (Exception ex)
            {
                log.Trace("Cleanup error: " + ex.Message);
            }
        }
    }
}
