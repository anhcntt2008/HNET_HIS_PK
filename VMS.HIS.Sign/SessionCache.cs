using System;
using System.Collections.Generic;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Cache session user đã đăng nhập trong phiên làm việc của app.
    /// Session hết hạn tự động sau TimeoutMinutes (mặc định 30 phút) kể từ lần dùng cuối.
    /// Session CHỈ tồn tại trong RAM của process - tắt app là mất.
    ///
    /// Lưu ý bảo mật: Private key bytes được giữ trong RAM - đây là tradeoff giữa
    /// tiện dụng và bảo mật. User nào cần siêu bảo mật có thể bật PromptPasswordAtSign
    /// cho từng lần ký để bỏ qua cache.
    /// </summary>
    public static class SessionCache
    {
        /// <summary>
        /// Thời gian timeout (phút). Mặc định 30 phút - có thể đọc từ App.config.
        /// C# 4.0 không hỗ trợ auto-property initializer → dùng backing field.
        /// </summary>
        private static int _timeoutMinutes = 30;
        public static int TimeoutMinutes
        {
            get { return _timeoutMinutes; }
            set { _timeoutMinutes = value; }
        }

        static SessionCache()
        {
            // Đọc từ App.config nếu có
            try
            {
                string v = System.Configuration.ConfigurationManager
                    .AppSettings["SessionTimeoutMinutes"];
                int t;
                if (!string.IsNullOrEmpty(v) && int.TryParse(v, out t) && t > 0)
                    _timeoutMinutes = t;
            }
            catch { }
        }

        private class CachedEntry
        {
            public SignUserSession Session;
            public DateTime LastAccessed;
            public DateTime CachedAt;
        }

        private static readonly Dictionary<string, CachedEntry> _cache =
            new Dictionary<string, CachedEntry>(StringComparer.OrdinalIgnoreCase);

        private static readonly object _lock = new object();

        /// <summary>
        /// Event triggered khi 1 session được cache/bỏ cache (cho statusbar hiển thị)
        /// </summary>
        public static event Action CacheChanged;

        /// <summary>
        /// Thêm session vào cache
        /// </summary>
        public static void Put(SignUserSession session)
        {
            if (session == null || string.IsNullOrEmpty(session.Username)) return;

            lock (_lock)
            {
                _cache[session.Username] = new CachedEntry
                {
                    Session = session,
                    CachedAt = DateTime.Now,
                    LastAccessed = DateTime.Now
                };
            }
            RaiseChanged();
        }

        /// <summary>
        /// Lấy session nếu còn hợp lệ, null nếu không có/đã hết hạn
        /// </summary>
        public static SignUserSession Get(string username)
        {
            if (string.IsNullOrEmpty(username)) return null;

            lock (_lock)
            {
                CachedEntry entry;
                if (!_cache.TryGetValue(username, out entry)) return null;

                // Check timeout
                if ((DateTime.Now - entry.LastAccessed).TotalMinutes > TimeoutMinutes)
                {
                    _cache.Remove(username);
                    RaiseChanged();
                    return null;
                }

                // Sliding expiration - update last accessed
                entry.LastAccessed = DateTime.Now;
                return entry.Session;
            }
        }

        /// <summary>
        /// Kiểm tra có session đang cache cho user này không
        /// </summary>
        public static bool Has(string username)
        {
            return Get(username) != null;
        }

        /// <summary>
        /// Xóa session của 1 user (logout)
        /// </summary>
        public static void Remove(string username)
        {
            if (string.IsNullOrEmpty(username)) return;
            lock (_lock)
            {
                if (_cache.ContainsKey(username))
                {
                    // Xóa private key bytes khỏi RAM
                    var e = _cache[username];
                    if (e.Session != null && e.Session.PrivateKeyDer != null)
                        Array.Clear(e.Session.PrivateKeyDer, 0, e.Session.PrivateKeyDer.Length);
                    _cache.Remove(username);
                }
            }
            RaiseChanged();
        }

        /// <summary>
        /// Xóa toàn bộ cache (logout all)
        /// </summary>
        public static void Clear()
        {
            lock (_lock)
            {
                foreach (var e in _cache.Values)
                {
                    if (e.Session != null && e.Session.PrivateKeyDer != null)
                        Array.Clear(e.Session.PrivateKeyDer, 0, e.Session.PrivateKeyDer.Length);
                }
                _cache.Clear();
            }
            RaiseChanged();
        }

        /// <summary>
        /// Danh sách các user đang có session cache (để hiển thị UI)
        /// </summary>
        public static List<CachedSessionInfo> GetActiveUsers()
        {
            List<CachedSessionInfo> result = new List<CachedSessionInfo>();
            lock (_lock)
            {
                List<string> expired = new List<string>();
                foreach (var kv in _cache)
                {
                    if ((DateTime.Now - kv.Value.LastAccessed).TotalMinutes > TimeoutMinutes)
                    {
                        expired.Add(kv.Key);
                        continue;
                    }

                    TimeSpan remaining = TimeSpan.FromMinutes(TimeoutMinutes) -
                                         (DateTime.Now - kv.Value.LastAccessed);
                    result.Add(new CachedSessionInfo
                    {
                        Username = kv.Value.Session.Username,
                        FullName = kv.Value.Session.FullName,
                        CachedAt = kv.Value.CachedAt,
                        LastAccessed = kv.Value.LastAccessed,
                        RemainingMinutes = (int)remaining.TotalMinutes
                    });
                }
                foreach (string u in expired) _cache.Remove(u);
            }
            return result;
        }

        public static int Count
        {
            get { lock (_lock) return _cache.Count; }
        }

        private static void RaiseChanged()
        {
            Action h = CacheChanged;
            if (h != null) h();
        }
    }

    public class CachedSessionInfo
    {
        public string Username;
        public string FullName;
        public DateTime CachedAt;
        public DateTime LastAccessed;
        public int RemainingMinutes;
    }
}
