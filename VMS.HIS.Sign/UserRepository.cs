using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using VNS.Libs;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Kết quả đăng nhập từ dmuc_nhanvien
    /// </summary>
    public class SignUserSession
    {
        public int UserId;              // id_nhanvien
        public string Username;         // user_name
        public string FullName;         // ten_nhanvien
        public string EmployeeCode;     // ma_nhanvien
        public string CertificatePem;
        public byte[] PrivateKeyDer;
        public byte[] SignatureImage;
    }

    public class SignUserSummary
    {
        public int UserId;
        public string Username;
        public string FullName;
        public string EmployeeCode;
    }

    public class SignUserSummaryAll : SignUserSummary
    {
        public bool IsRegistered;   // đã đăng ký ký số chưa
        public bool HasImage;
    }

    /// <summary>
    /// Format JSON lưu trong cột sign_user của dmuc_nhanvien.
    /// Chứa public key + private key đã mã hóa AES + metadata.
    /// </summary>
    public class SignKeyData
    {
        public string PublicKeyPem;
        public string CertificatePem;
        public string PrivateKeyEncBase64;   // private key đã mã hóa
        public string PrivateKeyIVBase64;    // IV cho AES
        public string PrivateKeySaltBase64;  // salt cho PBKDF2

        /// <summary>
        /// Serialize thành JSON đơn giản (không dùng JSON.NET để tránh dependency)
        /// </summary>
        public string ToJson()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            sb.Append("\"pub\":\"").Append(Escape(PublicKeyPem)).Append("\",");
            sb.Append("\"cert\":\"").Append(Escape(CertificatePem)).Append("\",");
            sb.Append("\"pke\":\"").Append(PrivateKeyEncBase64).Append("\",");
            sb.Append("\"iv\":\"").Append(PrivateKeyIVBase64).Append("\",");
            sb.Append("\"slt\":\"").Append(PrivateKeySaltBase64).Append("\"");
            sb.Append("}");
            return sb.ToString();
        }

        public static SignKeyData FromJson(string json)
        {
            if (string.IsNullOrEmpty(json)) return null;
            return new SignKeyData
            {
                PublicKeyPem = ExtractField(json, "pub"),
                CertificatePem = ExtractField(json, "cert"),
                PrivateKeyEncBase64 = ExtractField(json, "pke"),
                PrivateKeyIVBase64 = ExtractField(json, "iv"),
                PrivateKeySaltBase64 = ExtractField(json, "slt")
            };
        }

        private static string Escape(string s)
        {
            if (s == null) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"")
                    .Replace("\r", "\\r").Replace("\n", "\\n");
        }

        private static string ExtractField(string json, string field)
        {
            string marker = "\"" + field + "\":\"";
            int start = json.IndexOf(marker);
            if (start < 0) return null;
            start += marker.Length;
            // Tìm dấu " kết thúc (không phải \")
            int i = start;
            StringBuilder sb = new StringBuilder();
            while (i < json.Length)
            {
                char c = json[i];
                if (c == '\\' && i + 1 < json.Length)
                {
                    char next = json[i + 1];
                    if (next == 'n') sb.Append('\n');
                    else if (next == 'r') sb.Append('\r');
                    else if (next == '\\') sb.Append('\\');
                    else if (next == '"') sb.Append('"');
                    else sb.Append(next);
                    i += 2;
                }
                else if (c == '"') break;
                else { sb.Append(c); i++; }
            }
            return sb.ToString();
        }
    }

    public static class UserRepository
    {
        /// <summary>
        /// Connection string - mặc định lấy từ globalVariables (VNS HIS)
        /// </summary>
        private static string _connectionString;
        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    try { _connectionString = globalVariables.SqlConnectionString; }
                    catch { }
                }
                return _connectionString;
            }
            set { _connectionString = value; }
        }

        // =========================================================
        // GET SALT - trả về salt để client hash password
        // =========================================================
        public static byte[] GetSalt(string username)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.SP_Sign_User_GetSalt", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new Exception("Không lấy được salt");
                    string saltB64 = r["SaltBase64"].ToString();
                    return Convert.FromBase64String(saltB64);
                }
            }
        }

        // =========================================================
        // LOGIN
        // =========================================================
        public static SignUserSession Login(string username, string password)
        {
            byte[] salt = GetSalt(username);
            byte[] hash = CryptoHelper.HashPassword(password, salt);
            string hashB64 = Convert.ToBase64String(hash);

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.SP_Sign_User_Login", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", hashB64);
                conn.Open();

                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                        throw new Exception("Sai tên đăng nhập hoặc mật khẩu");

                    string signKeyJson = r["SignKeyData"] == DBNull.Value
                        ? null : r["SignKeyData"].ToString();

                    if (string.IsNullOrEmpty(signKeyJson))
                        throw new Exception("User chưa đăng ký ký số - liên hệ quản trị");

                    SignKeyData keyData = SignKeyData.FromJson(signKeyJson);
                    if (keyData == null)
                        throw new Exception("Dữ liệu khóa bị lỗi");

                    // Giải mã private key bằng password
                    byte[] encKey = Convert.FromBase64String(keyData.PrivateKeyEncBase64);
                    byte[] iv = Convert.FromBase64String(keyData.PrivateKeyIVBase64);
                    byte[] keySalt = Convert.FromBase64String(keyData.PrivateKeySaltBase64);
                    byte[] pkDer = CryptoHelper.DecryptPrivateKey(encKey, password, iv, keySalt);

                    SignUserSession sess = new SignUserSession
                    {
                        UserId = Convert.ToInt32(r["UserId"]),
                        Username = r["Username"].ToString(),
                        FullName = r["FullName"].ToString(),
                        EmployeeCode = r["EmployeeCode"] == DBNull.Value
                            ? null : r["EmployeeCode"].ToString(),
                        CertificatePem = keyData.CertificatePem,
                        PrivateKeyDer = pkDer,
                        SignatureImage = r["SignatureImage"] == DBNull.Value
                            ? null : (byte[])r["SignatureImage"]
                    };
                    return sess;
                }
            }
        }

        // =========================================================
        // REGISTER - sinh cặp khóa cho 1 nhân viên đã có trong dmuc_nhanvien
        // =========================================================
        public static int Register(string username, string fullName, string password)
        {
            // 1. Sinh salt + hash password
            byte[] pwdSalt = CryptoHelper.GenerateSalt(32);
            byte[] pwdHash = CryptoHelper.HashPassword(password, pwdSalt);

            // 2. Sinh cặp khóa RSA 2048 + self-signed cert
            CryptoHelper.GeneratedKeyPair kp =
                CryptoHelper.GenerateRsaKeyPairAndCert(fullName, username);

            // 3. Mã hóa private key bằng password
            byte[] encKey, iv, keySalt;
            CryptoHelper.EncryptPrivateKey(
                kp.PrivateKeyDer, password, out encKey, out iv, out keySalt);

            // 4. Build JSON
            SignKeyData data = new SignKeyData
            {
                PublicKeyPem = kp.PublicKeyPem,
                CertificatePem = kp.CertificatePem,
                PrivateKeyEncBase64 = Convert.ToBase64String(encKey),
                PrivateKeyIVBase64 = Convert.ToBase64String(iv),
                PrivateKeySaltBase64 = Convert.ToBase64String(keySalt)
            };
            string json = data.ToJson();

            // 5. Update DB
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.SP_Sign_User_Register", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordSalt", Convert.ToBase64String(pwdSalt));
                cmd.Parameters.AddWithValue("@PasswordHash", Convert.ToBase64String(pwdHash));
                cmd.Parameters.AddWithValue("@SignKeyData", json);
                conn.Open();
                object id = cmd.ExecuteScalar();
                return Convert.ToInt32(id);
            }
        }

        // =========================================================
        // LIST USERS - chỉ user ĐÃ đăng ký ký số
        // =========================================================
        public static List<SignUserSummary> ListUsers()
        {
            List<SignUserSummary> list = new List<SignUserSummary>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.SP_Sign_User_List", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new SignUserSummary
                        {
                            UserId = Convert.ToInt32(r["UserId"]),
                            Username = r["Username"] == DBNull.Value ? "" : r["Username"].ToString(),
                            FullName = r["FullName"].ToString(),
                            EmployeeCode = r["EmployeeCode"] == DBNull.Value
                                ? "" : r["EmployeeCode"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        // =========================================================
        // LIST ALL USERS - tất cả nhân viên (cho admin đăng ký)
        // =========================================================
        public static List<SignUserSummaryAll> ListAllUsers()
        {
            List<SignUserSummaryAll> list = new List<SignUserSummaryAll>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.SP_Sign_User_ListAll", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new SignUserSummaryAll
                        {
                            UserId = Convert.ToInt32(r["UserId"]),
                            Username = r["Username"] == DBNull.Value ? "" : r["Username"].ToString(),
                            FullName = r["FullName"].ToString(),
                            EmployeeCode = r["EmployeeCode"] == DBNull.Value
                                ? "" : r["EmployeeCode"].ToString(),
                            IsRegistered = Convert.ToBoolean(r["IsRegistered"]),
                            HasImage = Convert.ToBoolean(r["HasImage"])
                        });
                    }
                }
            }
            return list;
        }

        // =========================================================
        // UPDATE / DELETE ẢNH CHỮ KÝ
        // =========================================================
        public static void UpdateSignatureImage(int userId, string password, byte[] pngBytes)
        {
            string hashB64 = HashPasswordForUser(userId, password);

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.SP_Sign_User_UpdateSignatureImage", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@PasswordHash", hashB64);
                cmd.Parameters.Add("@SignatureImage", SqlDbType.Image).Value =
                    pngBytes != null ? (object)pngBytes : DBNull.Value;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteSignatureImage(int userId, string password)
        {
            string hashB64 = HashPasswordForUser(userId, password);

            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.SP_Sign_User_DeleteSignatureImage", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@PasswordHash", hashB64);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Lấy salt của user theo id_nhanvien rồi hash password
        /// </summary>
        private static string HashPasswordForUser(int userId, string password)
        {
            string saltB64;
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT LEFT(sign_pass, CHARINDEX(':', sign_pass) - 1)
                  FROM dbo.dmuc_nhanvien WHERE id_nhanvien = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                conn.Open();
                object o = cmd.ExecuteScalar();
                if (o == null || o == DBNull.Value)
                    throw new Exception("User chưa đăng ký ký số");
                saltB64 = o.ToString();
            }

            byte[] salt = Convert.FromBase64String(saltB64);
            byte[] hash = CryptoHelper.HashPassword(password, salt);
            return Convert.ToBase64String(hash);
        }
    }
}
