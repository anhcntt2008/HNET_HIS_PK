using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Các loại event audit log
    /// </summary>
    public static class AuditEvent
    {
        public const string Login = "LOGIN";
        public const string LoginFailed = "LOGIN_FAILED";
        public const string Logout = "LOGOUT";
        public const string Register = "REGISTER";
        public const string Sign = "SIGN";
        public const string SignFailed = "SIGN_FAILED";
        public const string ViewSignatures = "VIEW_SIGNATURES";
        public const string OpenPdf = "OPEN_PDF";
        public const string Print = "PRINT";
        public const string Download = "DOWNLOAD";
    }

    /// <summary>
    /// Context chung cho mọi log entry (tự populate machine, user, IP)
    /// </summary>
    public class AuditContext
    {
        public int? UserId;
        public string Username;
        public string FileName;
        public string FileHash;
        public string OutputPath;
        public string Reason;
        public string SignLocation;
        public int? PageNumber;
        public string SignatureFieldName;
        public string BatchId;
        public int? BatchStep;
        public bool IsSuccess = true;
        public string ErrorMessage;
        public int? DurationMs;
    }

    /// <summary>
    /// Audit log service - gọi SP ghi log, không throw để không ảnh hưởng flow chính
    /// </summary>
    public static class AuditLogger
    {
        // Cached machine info
        private static readonly string _machineName = SafeGet(() => Environment.MachineName);
        private static readonly string _windowsUser = SafeGet(() => Environment.UserName);
        private static readonly string _ipAddress = GetLocalIP();

        /// <summary>
        /// Ghi log - fail-silent, chỉ ghi Debug nếu lỗi
        /// </summary>
        public static void Log(string eventType, AuditContext ctx = null)
        {
            if (ctx == null) ctx = new AuditContext();

            try
            {
                using (SqlConnection conn = new SqlConnection(UserRepository.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("dbo.SP_AuditLog_Insert", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 5;  // Timeout nhanh để không block UI
                    cmd.Parameters.AddWithValue("@EventType", eventType);
                    AddNullable(cmd, "@UserId", ctx.UserId);
                    AddNullable(cmd, "@Username", ctx.Username);
                    AddNullable(cmd, "@FileName", ctx.FileName);
                    AddNullable(cmd, "@FileHash", ctx.FileHash);
                    AddNullable(cmd, "@OutputPath", ctx.OutputPath);
                    AddNullable(cmd, "@Reason", ctx.Reason);
                    AddNullable(cmd, "@SignLocation", ctx.SignLocation);
                    AddNullable(cmd, "@PageNumber", ctx.PageNumber);
                    AddNullable(cmd, "@SignatureFieldName", ctx.SignatureFieldName);
                    AddNullable(cmd, "@MachineName", _machineName);
                    AddNullable(cmd, "@WindowsUser", _windowsUser);
                    AddNullable(cmd, "@IpAddress", _ipAddress);
                    cmd.Parameters.AddWithValue("@IsSuccess", ctx.IsSuccess);
                    AddNullable(cmd, "@ErrorMessage", ctx.ErrorMessage);
                    AddNullable(cmd, "@DurationMs", ctx.DurationMs);
                    AddNullable(cmd, "@BatchId", ctx.BatchId);
                    AddNullable(cmd, "@BatchStep", ctx.BatchStep);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Không throw - chỉ log ra Debug
                System.Diagnostics.Debug.WriteLine("AuditLogger error: " + ex.Message);
            }
        }

        /// <summary>
        /// Helper: log event thành công ngắn gọn
        /// </summary>
        public static void LogSuccess(string eventType, string username, string fileName = null)
        {
            Log(eventType, new AuditContext
            {
                Username = username,
                FileName = fileName,
                IsSuccess = true
            });
        }

        /// <summary>
        /// Helper: log event lỗi
        /// </summary>
        public static void LogFailure(string eventType, string username, string errorMessage, string fileName = null)
        {
            Log(eventType, new AuditContext
            {
                Username = username,
                FileName = fileName,
                IsSuccess = false,
                ErrorMessage = errorMessage
            });
        }

        // =========================================================
        // QUERY
        // =========================================================
        public class AuditLogRow
        {
            public long LogId;
            public DateTime EventTime;
            public string EventType;
            public int? UserId;
            public string Username;
            public string FileName;
            public string Reason;
            public string MachineName;
            public string WindowsUser;
            public string IpAddress;
            public bool IsSuccess;
            public string ErrorMessage;
            public int? DurationMs;
            public string BatchId;
            public int? BatchStep;
            public int? PageNumber;
            public string SignatureFieldName;
            public string OutputPath;
            public string FileHash;
            public string SignLocation;
        }

        public static List<AuditLogRow> Query(
            DateTime? from = null, DateTime? to = null,
            string username = null, string eventType = null,
            string fileName = null, bool onlyFailed = false,
            string batchId = null, int top = 500)
        {
            List<AuditLogRow> list = new List<AuditLogRow>();
            try
            {
                using (SqlConnection conn = new SqlConnection(UserRepository.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("dbo.SP_AuditLog_Query", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    AddNullable(cmd, "@FromDate", from);
                    AddNullable(cmd, "@ToDate", to);
                    AddNullable(cmd, "@Username", username);
                    AddNullable(cmd, "@EventType", eventType);
                    AddNullable(cmd, "@FileName", fileName);
                    cmd.Parameters.AddWithValue("@OnlyFailed", onlyFailed ? 1 : 0);
                    AddNullable(cmd, "@BatchId", batchId);
                    cmd.Parameters.AddWithValue("@Top", top);

                    conn.Open();
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new AuditLogRow
                            {
                                LogId = Convert.ToInt64(r["LogId"]),
                                EventTime = Convert.ToDateTime(r["EventTime"]),
                                EventType = r["EventType"].ToString(),
                                UserId = r["UserId"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["UserId"]),
                                Username = NS(r["Username"]),
                                FileName = NS(r["FileName"]),
                                Reason = NS(r["Reason"]),
                                MachineName = NS(r["MachineName"]),
                                WindowsUser = NS(r["WindowsUser"]),
                                IpAddress = NS(r["IpAddress"]),
                                IsSuccess = Convert.ToBoolean(r["IsSuccess"]),
                                ErrorMessage = NS(r["ErrorMessage"]),
                                DurationMs = r["DurationMs"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["DurationMs"]),
                                BatchId = NS(r["BatchId"]),
                                BatchStep = r["BatchStep"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["BatchStep"]),
                                PageNumber = r["PageNumber"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["PageNumber"]),
                                SignatureFieldName = NS(r["SignatureFieldName"]),
                                OutputPath = NS(r["OutputPath"]),
                                FileHash = NS(r["FileHash"]),
                                SignLocation = NS(r["SignLocation"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("AuditLogger.Query error: " + ex.Message);
            }
            return list;
        }

        // =========================================================
        // HELPER - tính SHA-256 của file
        // =========================================================
        public static string ComputeFileHash(string path)
        {
            try
            {
                using (SHA256 sha = SHA256.Create())
                using (FileStream fs = File.OpenRead(path))
                {
                    byte[] hash = sha.ComputeHash(fs);
                    return BitConverter.ToString(hash).Replace("-", "").ToLower();
                }
            }
            catch { return null; }
        }

        // =========================================================
        // Private helpers
        // =========================================================
        private static string NS(object o) { return o == DBNull.Value ? null : o.ToString(); }

        private static void AddNullable(SqlCommand cmd, string name, object value)
        {
            if (value == null || (value is string && string.IsNullOrEmpty((string)value)))
                cmd.Parameters.AddWithValue(name, DBNull.Value);
            else
                cmd.Parameters.AddWithValue(name, value);
        }

        private static string SafeGet(Func<string> fn)
        {
            try { return fn(); } catch { return null; }
        }

        private static string GetLocalIP()
        {
            try
            {
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    foreach (UnicastIPAddressInformation ip in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                            return ip.Address.ToString();
                    }
                }
            }
            catch { }
            return null;
        }
    }
}
