using System;
using System.IO;
using newLib;
using Newtonsoft.Json;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.Sign
{
    ///// <summary>
    ///// DTO ứng với API hiện tại của hệ thống VMS HIS
    ///// </summary>
    //public class FileData
    //{
    //    public string FilePath { get; set; }
    //    public string FileName { get; set; }
    //    public string FileGroup { get; set; }
    //    public string FileBase64 { get; set; }
    //}

    //public class FileDetail
    //{
    //    public byte[] fileByte { get; set; }
    //    public string fileName { get; set; }
    //}

    //public class ResponseFile
    //{
    //    public bool IsSuccess { get; set; }
    //    public string Messge { get; set; }
    //    public object data { get; set; }
    //}

    /// <summary>
    /// Service giao tiếp với File Server qua HTTP API.
    /// Tương thích với cơ chế hiện tại:
    ///   POST /api/File/WriteFileResult   - upload file
    ///   POST /api/File/GetFileResult     - download file
    ///   POST /api/File/DeleteFileResult  - xóa file
    /// </summary>
    public static class FileService
    {
        private static readonly Logger log = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// Đảm bảo globalVariables.FileWebPath đã được load.
        /// Gọi 1 lần đầu khi app start, hoặc khi cần lấy đường dẫn.
        /// </summary>
        public static void EnsureWebPathLoaded()
        {
            if (string.IsNullOrEmpty(globalVariables.FileWebPath))
            {
                try
                {
                    // Giống code cũ: new Select().From(...).Where(...).ExecuteSingle<T>()
                    SysWebServicePath objWebPath = new Select()
                        .From(SysWebServicePath.Schema)
                        .Where(SysWebServicePath.Columns.WebPathCode)
                        .IsEqualTo(globalVariables.FileWebCode)
                        .ExecuteSingle<SysWebServicePath>();
                    if (objWebPath != null)
                        globalVariables.FileWebPath = objWebPath.WebPathName;
                }
                catch (Exception ex)
                {
                    log.Trace("EnsureWebPathLoaded error: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Upload file (byte array) lên server. Chuyển tự động sang Base64.
        /// </summary>
        public static bool WriteFile(string fileName, string filePath,
            string fileGroup, byte[] bytes)
        {
            try
            {
                EnsureWebPathLoaded();
                FileData fd = new FileData
                {
                    FileName = fileName,
                    FilePath = filePath,
                    FileGroup = fileGroup,
                    FileBase64 = Convert.ToBase64String(bytes, 0, bytes.Length,
                        Base64FormattingOptions.InsertLineBreaks)
                };

                string apiLink = globalVariables.FileWebPath + "/api/File/WriteFileResult";
                string body = JsonConvert.SerializeObject(fd);
                string result = CreateRequest.WebRequest(apiLink, body, "", "POST", "application/json");
                if (string.IsNullOrEmpty(result))
                {
                    log.Trace("WriteFile: empty result");
                    return false;
                }
                var response = JsonConvert.DeserializeObject<ResponseFile>(result);
                if (response != null && response.IsSuccess) return true;
                log.Trace("WriteFile fail: " + result);
                return false;
            }
            catch (Exception ex)
            {
                log.Trace("WriteFile error: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Download file theo thông tin. Trả về byte[] hoặc null nếu không tồn tại.
        /// </summary>
        public static byte[] GetFileBytes(string fileName, string filePath, string fileGroup)
        {
            try
            {
                EnsureWebPathLoaded();
                FileData fd = new FileData
                {
                    FileName = fileName,
                    FilePath = filePath,
                    FileGroup = fileGroup
                };
                string apiLink = globalVariables.FileWebPath + "/api/File/GetFileResult";
                string body = JsonConvert.SerializeObject(fd);
                string result = CreateRequest.WebRequest(apiLink, body, "", "POST", "application/json");
                if (string.IsNullOrEmpty(result)) return null;

                var response = JsonConvert.DeserializeObject<ResponseFile>(result);
                if (response == null || response.data == null) return null;

                FileDetail detail = JsonConvert.DeserializeObject<FileDetail>(response.data.ToString());
                return detail != null ? detail.fileByte : null;
            }
            catch (Exception ex)
            {
                log.Trace("GetFileBytes error: " + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Xóa file trên server.
        /// </summary>
        public static bool DeleteFile(string filePath, string fileGroup = "FILE")
        {
            try
            {
                EnsureWebPathLoaded();
                FileData fd = new FileData
                {
                    FileName = "",
                    FilePath = filePath,
                    FileGroup = fileGroup,
                    FileBase64 = ""
                };
                string apiLink = globalVariables.FileWebPath + "/api/File/DeleteFileResult";
                string body = JsonConvert.SerializeObject(fd);
                string result = CreateRequest.WebRequest(apiLink, body, "", "POST", "application/json");
                if (string.IsNullOrEmpty(result)) return false;
                var response = JsonConvert.DeserializeObject<ResponseFile>(result);
                return response != null && response.IsSuccess;
            }
            catch (Exception ex)
            {
                log.Trace("DeleteFile error: " + ex.Message);
                return false;
            }
        }
    }
}
