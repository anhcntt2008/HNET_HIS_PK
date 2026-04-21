using System;
using System.Collections.Generic;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Repository quản lý KcbThongtinFile - trạng thái file theo lượt khám / phiếu.
    /// Tương thích SubSonic 2.2 + .NET 4.0.
    /// 
    /// SubSonic 2.2 sinh class có các property public với getter/setter,
    /// nhưng một số property nullable (int?, byte?, DateTime?) cần handle cẩn thận.
    /// </summary>
    public static class FileRepository
    {
        private static readonly Logger log = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// Tìm thông tin file theo lượt khám + report + số phiếu.
        /// Dùng SP FileLaythongtinFile (giống code cũ của bạn).
        /// Trả về null nếu chưa có.
        /// </summary>
        public static KcbThongtinFile FindFile(string maLuotkham, string reportCode,
            string reportName, string soPhieu)
        {
            try
            {
                // SPs.FileLaythongtinFile trả về StoredProcedure → ExecuteTypedList<T>()
                List<KcbThongtinFile> list = SPs.FileLaythongtinFile(
                    maLuotkham, reportCode, reportName, soPhieu)
                    .ExecuteTypedList<KcbThongtinFile>();

                if (list == null || list.Count == 0) return null;
                return list[0];
            }
            catch (Exception ex)
            {
                log.Trace("FindFile error: " + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Tìm file đã ký theo 4 keys chuẩn:
        ///   ma_luotkham, report_code, id_phieu, ma_phieu
        /// Ưu tiên record có DaKy=1 và DuongdanDaky != null.
        /// Dùng SubSonic 2.2 Select để query trực tiếp trên bảng KcbThongtinFile.
        /// </summary>
        public static KcbThongtinFile FindSignedFile(string maLuotkham, string reportCode,
            string idPhieu, string maPhieu)
        {
            try
            {
                // Query trực tiếp: ưu tiên record đã ký (DaKy=1, có DuongdanDaky)
                List<KcbThongtinFile> list = new Select()
                    .From(KcbThongtinFile.Schema)
                    .Where(KcbThongtinFile.Columns.MaLuotkham).IsEqualTo(maLuotkham)
                    .And(KcbThongtinFile.Columns.ReportCode).IsEqualTo(reportCode)
                    .And(KcbThongtinFile.Columns.IdPhieu).IsEqualTo(idPhieu)
                    .And(KcbThongtinFile.Columns.MaPhieu).IsEqualTo(maPhieu ?? "FILE")
                    .And(KcbThongtinFile.Columns.TrangThai).IsEqualTo(0) // active record
                    .OrderDesc(KcbThongtinFile.Columns.DaKy)    // ưu tiên DaKy=1
                    .OrderDesc(KcbThongtinFile.Columns.NgayTao) // mới nhất
                    .ExecuteTypedList<KcbThongtinFile>();

                if (list == null || list.Count == 0) return null;
                return list[0];
            }
            catch (Exception ex)
            {
                log.Trace("FindSignedFile error: " + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Fetch theo primary key IdFile.
        /// SubSonic 2.2 generate static method FetchByID(PKType) trên mỗi class.
        /// Code gốc của bạn dùng KcbThongtinFile.FetchByID(id_File) → đã verify tồn tại.
        /// </summary>
        public static KcbThongtinFile FetchById(long idFile)
        {
            try
            {
                return KcbThongtinFile.FetchByID(idFile);
            }
            catch (Exception ex)
            {
                log.Trace("FetchById error: " + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Tạo record KcbThongtinFile mới cho file vừa sinh (chưa ký).
        /// Dùng constructor + setter explicit + Save() - tương thích SubSonic 2.2.
        /// </summary>
        public static long InsertNewFile(string maLuotkham, string reportCode,
            string reportName, string soPhieu, string duongDan, string motaThem)
        {
            try
            {
                // Bước 1: Update record cũ (nếu có) sang TrangThai=1 (inactive)
                // để tránh trùng lặp active record
                try
                {
                    new Update(KcbThongtinFile.Schema)
                        .Set(KcbThongtinFile.Columns.TrangThai).EqualTo(1)
                        .Where(KcbThongtinFile.Columns.MaLuotkham).IsEqualTo(maLuotkham)
                        .And(KcbThongtinFile.Columns.ReportCode).IsEqualTo(reportCode)
                        .And(KcbThongtinFile.Columns.ReportName).IsEqualTo(reportName)
                        .And(KcbThongtinFile.Columns.IdPhieu).IsEqualTo(soPhieu)
                        .Execute();
                }
                catch (Exception exUp)
                {
                    log.Trace("Update old records error: " + exUp.Message);
                }

                // Bước 2: Insert record mới.
                // Dùng setter explicit + IsNew=true (giống code gốc) + Save() → SubSonic 2.2 insert
                KcbThongtinFile f = new KcbThongtinFile();
                f.MaLuotkham = maLuotkham;
                f.ReportCode = reportCode;
                f.ReportName = reportName;
                f.IdPhieu = soPhieu;
                f.MaPhieu = "FILE";
                f.DuongDan = duongDan;
                f.TrangThai = 0;
                f.NguoiTao = globalVariables.UserName;
                f.NgayTao = globalVariables.SysDate;
                f.MotaThem = motaThem;
                f.IsNew = true;  // SubSonic 2.2 cần IsNew=true để insert
                f.Save();

                return f.IdFile;
            }
            catch (Exception ex)
            {
                log.Trace("InsertNewFile error: " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Insert record KcbThongtinFile mới với trạng thái ĐÃ KÝ luôn.
        /// Dùng khi user ký file chưa có record trong DB trước đó.
        /// </summary>
        public static long InsertSignedFile(string maLuotkham, string reportCode,
            string reportName, string soPhieu, string duongdanDaky, string nguoiKy)
        {
            try
            {
                // Đánh dấu record cũ (nếu có) là inactive
                try
                {
                    new Update(KcbThongtinFile.Schema)
                        .Set(KcbThongtinFile.Columns.TrangThai).EqualTo(1)
                        .Where(KcbThongtinFile.Columns.MaLuotkham).IsEqualTo(maLuotkham)
                        .And(KcbThongtinFile.Columns.ReportCode).IsEqualTo(reportCode)
                        .And(KcbThongtinFile.Columns.IdPhieu).IsEqualTo(soPhieu)
                        .Execute();
                }
                catch (Exception exUp) { log.Trace("Update old error: " + exUp.Message); }

                string nguoi = string.IsNullOrEmpty(nguoiKy) ? globalVariables.UserName : nguoiKy;

                KcbThongtinFile f = new KcbThongtinFile();
                f.MaLuotkham = maLuotkham;
                f.ReportCode = reportCode;
                f.ReportName = reportName;
                f.IdPhieu = soPhieu;
                f.MaPhieu = "FILE";
                f.DuongDan = duongdanDaky;       // file gốc = file đã ký
                f.DuongdanDaky = duongdanDaky;
                f.DaKy = 1;
                f.NguoiKy = nguoi;
                f.NgayKy = globalVariables.SysDate;
                f.TrangThai = 0;
                f.NguoiTao = globalVariables.UserName;
                f.NgayTao = globalVariables.SysDate;
                f.MotaThem = soPhieu;
                f.IsNew = true;
                f.Save();

                return f.IdFile;
            }
            catch (Exception ex)
            {
                log.Trace("InsertSignedFile error: " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Cập nhật thông tin file đã ký
        /// </summary>
        public static void UpdateSignedFile(long idFile, string duongdanDaky, string nguoiKy)
        {
            try
            {
                string nguoi = string.IsNullOrEmpty(nguoiKy) ? globalVariables.UserName : nguoiKy;

                new Update(KcbThongtinFile.Schema)
                    .Set(KcbThongtinFile.Columns.DaKy).EqualTo(1)
                    .Set(KcbThongtinFile.Columns.NguoiKy).EqualTo(nguoi)
                    .Set(KcbThongtinFile.Columns.NgayKy).EqualTo(globalVariables.SysDate)
                    .Set(KcbThongtinFile.Columns.DuongdanDaky).EqualTo(duongdanDaky)
                    .Where(KcbThongtinFile.Columns.IdFile).IsEqualTo(idFile)
                    .Execute();
            }
            catch (Exception ex)
            {
                log.Trace("UpdateSignedFile error: " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Xóa record theo PK
        /// </summary>
        public static void DeleteById(long idFile)
        {
            try
            {
                new Delete().From(KcbThongtinFile.Schema)
                    .Where(KcbThongtinFile.Columns.IdFile).IsEqualTo(idFile)
                    .Execute();
            }
            catch (Exception ex)
            {
                log.Trace("DeleteById error: " + ex.Message);
            }
        }

        /// <summary>
        /// Kiểm tra file đã ký chưa.
        /// DaKy có thể là int?/byte? trong SubSonic 2.2 → dùng Utility để safe cast.
        /// </summary>
        public static bool IsSigned(KcbThongtinFile f)
        {
            if (f == null) return false;
            try
            {
                // Utility.ByteDbnull hoặc IntDbnull thường có sẵn trong VNS.Libs
                // Dùng reflection-safe approach:
                int daky = 0;
                object raw = f.DaKy;
                if (raw != null)
                {
                    int parsed;
                    if (int.TryParse(raw.ToString(), out parsed))
                        daky = parsed;
                }

                if (daky != 1) return false;

                string duongdan = Utility.sDbnull(f.DuongdanDaky, "");
                return !string.IsNullOrEmpty(duongdan);
            }
            catch
            {
                return false;
            }
        }
    }
}
