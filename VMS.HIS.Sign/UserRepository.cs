using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Newtonsoft.Json;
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
    /// Field name ngắn ("pub"/"cert"/"pke"/"iv"/"slt") giữ nguyên để tương thích
    /// dữ liệu cũ đã lưu trong DB.
    /// </summary>
    public class SignKeyData
    {
        [JsonProperty("pub")] public string PublicKeyPem;
        [JsonProperty("cert")] public string CertificatePem;
        [JsonProperty("pke")] public string PrivateKeyEncBase64;
        [JsonProperty("iv")] public string PrivateKeyIVBase64;
        [JsonProperty("slt")] public string PrivateKeySaltBase64;

        public string ToJson()
        {
            return JsonConvert.SerializeObject(this);
        }

        public static SignKeyData FromJson(string json)
        {
            return string.IsNullOrEmpty(json) ? null : JsonConvert.DeserializeObject<SignKeyData>(json);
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
        // SQL helpers
        // =========================================================
        private delegate T RowMapper<T>(SqlDataReader r);

        /// <summary>Thực thi 1 SP + action (reader/scalar/nonquery) với param từ dictionary</summary>
        private static void ExecuteSp(string spName, IDictionary<string, object> parameters,
            Action<SqlCommand> action)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                {
                    foreach (var kv in parameters)
                        cmd.Parameters.AddWithValue(kv.Key, kv.Value ?? DBNull.Value);
                }
                conn.Open();
                action(cmd);
            }
        }

        private static List<T> QueryList<T>(string spName, IDictionary<string, object> parameters,
            RowMapper<T> map)
        {
            var list = new List<T>();
            ExecuteSp(spName, parameters, cmd =>
            {
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(map(r));
            });
            return list;
        }

        private static string Str(SqlDataReader r, string col, string ifNull = "")
        {
            return r[col] == DBNull.Value ? ifNull : r[col].ToString();
        }

        // =========================================================
        // GET SALT - trả về salt để client hash password
        // =========================================================
        public static byte[] GetSalt(string username)
        {
            byte[] salt = null;
            ExecuteSp("dbo.SP_Sign_User_GetSalt",
                new Dictionary<string, object> { { "@Username", username } },
                cmd =>
                {
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) throw new Exception("Không lấy được salt");
                        salt = Convert.FromBase64String(r["SaltBase64"].ToString());
                    }
                });
            return salt;
        }

        // =========================================================
        // LOGIN
        // =========================================================
        public static SignUserSession Login(string username, string password)
        {
            byte[] salt = GetSalt(username);
            string hashB64 = Convert.ToBase64String(CryptoHelper.HashPassword(password, salt));

            SignUserSession sess = null;
            ExecuteSp("dbo.SP_Sign_User_Login", new Dictionary<string, object>
            {
                { "@Username", username },
                { "@PasswordHash", hashB64 }
            }, cmd =>
            {
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                        throw new Exception("Sai tên đăng nhập hoặc mật khẩu");

                    string signKeyJson = Str(r, "SignKeyData", null);
                    if (string.IsNullOrEmpty(signKeyJson))
                        throw new Exception("User chưa đăng ký ký số - liên hệ quản trị");

                    SignKeyData keyData = SignKeyData.FromJson(signKeyJson);
                    if (keyData == null)
                        throw new Exception("Dữ liệu khóa bị lỗi");

                    byte[] pkDer = CryptoHelper.DecryptPrivateKey(
                        Convert.FromBase64String(keyData.PrivateKeyEncBase64),
                        password,
                        Convert.FromBase64String(keyData.PrivateKeyIVBase64),
                        Convert.FromBase64String(keyData.PrivateKeySaltBase64));

                    sess = new SignUserSession
                    {
                        UserId = Convert.ToInt32(r["UserId"]),
                        Username = Str(r, "Username"),
                        FullName = Str(r, "FullName"),
                        EmployeeCode = Str(r, "EmployeeCode", null),
                        CertificatePem = keyData.CertificatePem,
                        PrivateKeyDer = pkDer,
                        SignatureImage = r["SignatureImage"] == DBNull.Value
                            ? null : (byte[])r["SignatureImage"]
                    };
                }
            });
            return sess;
        }

        // =========================================================
        // REGISTER - sinh cặp khóa cho 1 nhân viên đã có trong dmuc_nhanvien
        // =========================================================
        public static int Register(string username, string fullName, string password)
        {
            byte[] pwdSalt = CryptoHelper.GenerateSalt(32);
            byte[] pwdHash = CryptoHelper.HashPassword(password, pwdSalt);

            CryptoHelper.GeneratedKeyPair kp =
                CryptoHelper.GenerateRsaKeyPairAndCert(fullName, username);

            byte[] encKey, iv, keySalt;
            CryptoHelper.EncryptPrivateKey(kp.PrivateKeyDer, password,
                out encKey, out iv, out keySalt);

            string json = new SignKeyData
            {
                PublicKeyPem = kp.PublicKeyPem,
                CertificatePem = kp.CertificatePem,
                PrivateKeyEncBase64 = Convert.ToBase64String(encKey),
                PrivateKeyIVBase64 = Convert.ToBase64String(iv),
                PrivateKeySaltBase64 = Convert.ToBase64String(keySalt)
            }.ToJson();

            int id = 0;
            ExecuteSp("dbo.SP_Sign_User_Register", new Dictionary<string, object>
            {
                { "@Username", username },
                { "@PasswordSalt", Convert.ToBase64String(pwdSalt) },
                { "@PasswordHash", Convert.ToBase64String(pwdHash) },
                { "@SignKeyData", json }
            }, cmd => { id = Convert.ToInt32(cmd.ExecuteScalar()); });
            return id;
        }

        // =========================================================
        // LIST USERS - chỉ user ĐÃ đăng ký ký số
        // =========================================================
        public static List<SignUserSummary> ListUsers()
        {
            return QueryList("dbo.SP_Sign_User_List", null, r => new SignUserSummary
            {
                UserId = Convert.ToInt32(r["UserId"]),
                Username = Str(r, "Username"),
                FullName = Str(r, "FullName"),
                EmployeeCode = Str(r, "EmployeeCode")
            });
        }

        // =========================================================
        // LIST ALL USERS - tất cả nhân viên (cho admin đăng ký)
        // =========================================================
        public static List<SignUserSummaryAll> ListAllUsers()
        {
            return QueryList("dbo.SP_Sign_User_ListAll", null, r => new SignUserSummaryAll
            {
                UserId = Convert.ToInt32(r["UserId"]),
                Username = Str(r, "Username"),
                FullName = Str(r, "FullName"),
                EmployeeCode = Str(r, "EmployeeCode"),
                IsRegistered = Convert.ToBoolean(r["IsRegistered"]),
                HasImage = Convert.ToBoolean(r["HasImage"])
            });
        }

        // =========================================================
        // UPDATE / DELETE ẢNH CHỮ KÝ
        // =========================================================
        public static void UpdateSignatureImage(int userId, string password, byte[] pngBytes)
        {
            string hashB64 = HashPasswordForUser(userId, password);
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand("dbo.SP_Sign_User_UpdateSignatureImage", conn))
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
            ExecuteSp("dbo.SP_Sign_User_DeleteSignatureImage", new Dictionary<string, object>
            {
                { "@UserId", userId },
                { "@PasswordHash", HashPasswordForUser(userId, password) }
            }, cmd => cmd.ExecuteNonQuery());
        }

        /// <summary>
        /// Lấy salt của user theo id_nhanvien rồi hash password
        /// </summary>
        private static string HashPasswordForUser(int userId, string password)
        {
            string saltB64;
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(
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
            return Convert.ToBase64String(CryptoHelper.HashPassword(password, salt));
        }
    }
}
