using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using com.itextpdf.text.pdf.security;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.security;
using Newtonsoft.Json;
using NLog;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// VNPT SmartCA Remote Signing Signer.
    ///
    /// Workflow VNPT SmartCA (2-step signing):
    /// 1. Client tạo PDF có placeholder chữ ký → tính hash
    /// 2. Gửi hash lên VNPT API → user xác nhận bằng app SmartCA trên điện thoại
    /// 3. API trả về chữ ký (PKCS#7) → client nhét vào placeholder
    ///
    /// Tương tự cho các API khác: CMC TrustCA, CA2, FPT-CA SmartSign...
    /// → chỉ khác về endpoint và format request/response.
    ///
    /// Config App.config:
    ///   SignApi.Endpoint    = https://gwsca.vnpt.vn/ (hoặc endpoint demo)
    ///   SignApi.AppId       = client_id được cấp
    ///   SignApi.AppSecret   = client_secret
    ///   SignApi.UserId      = số điện thoại / CMND đã đăng ký SmartCA
    /// </summary>
    public class VnptSmartCASigner : IPdfSigner
    {
        private static readonly Logger log = LogManager.GetCurrentClassLogger();

        private readonly string _endpoint;
        private readonly string _appId;
        private readonly string _appSecret;
        private readonly string _userId;
        private readonly string _displayName;
        private readonly byte[] _signatureImage;

        public SignMethod Method { get { return SignMethod.Api; } }
        public string SignerDisplayName { get { return _displayName; } }

        public VnptSmartCASigner(string endpoint, string appId, string appSecret,
            string userId, string displayName, byte[] signatureImage = null)
        {
            _endpoint = endpoint.TrimEnd('/');
            _appId = appId;
            _appSecret = appSecret;
            _userId = userId;
            _displayName = displayName;
            _signatureImage = signatureImage;
        }

        public void SignPdf(SignParams p)
        {
            // Step 1: Tạo PDF có placeholder → lấy hash cần ký
            byte[] preparedPdf;
            byte[] hashToSign;
            string fieldName;
            PrepareDocument(p, out preparedPdf, out hashToSign, out fieldName);

            // Step 2: Gửi hash lên VNPT SmartCA → đợi user confirm trên app
            string transactionId = RequestSignatureFromApi(hashToSign, p.Reason);

            // Step 3: Polling chờ user ký trên app (timeout 3 phút)
            byte[] signedPkcs7 = WaitForSignature(transactionId, TimeSpan.FromMinutes(3));

            // Step 4: Embed chữ ký vào PDF
            EmbedSignatureIntoPdf(preparedPdf, signedPkcs7, fieldName, p.OutputPdfPath);
        }

        /// <summary>
        /// Tạo PDF có placeholder + appearance (ảnh + text) → trả về bytes và hash
        /// </summary>
        private void PrepareDocument(SignParams p, out byte[] preparedPdf,
            out byte[] hashToSign, out string fieldName)
        {
            using (var reader = new PdfReader(p.InputPdfPath))
            using (var ms = new MemoryStream())
            {
                PdfStamper stamper = PdfStamper.CreateSignature(reader, ms, '\0', null, true);
                PdfSignatureAppearance sap = stamper.SignatureAppearance;

                string signText = PdfSignerCore.BuildSignText(
                    p.DisplayFullName, "SmartCA: " + _userId, p.Reason);
                PdfSignerCore.ConfigureAppearance(sap, reader, p, signText, _signatureImage);
                fieldName = p.FieldName;

                // Tạo placeholder với kích thước 8192 bytes cho chữ ký
                IExternalSignatureContainer external = new ExternalBlankSignatureContainer(
                    PdfName.ADOBE_PPKLITE, PdfName.ADBE_PKCS7_DETACHED);
                MakeSignature.SignExternalContainer(sap, external, 8192);

                preparedPdf = ms.ToArray();
            }

            // Đọc lại để lấy hash cần ký
            using (var reader = new PdfReader(preparedPdf))
            {
                AcroFields af = reader.AcroFields;
                PdfDictionary sigDict = af.GetSignatureDictionary(fieldName);
                if (sigDict == null)
                    throw new Exception("Không tạo được signature placeholder");

                // Lấy ByteRange để tính hash của phần cần ký
                PdfArray byteRange = sigDict.GetAsArray(PdfName.BYTERANGE);
                Stream rangeStream = af.ExtractRevision(fieldName);

                using (var sha = SHA256.Create())
                {
                    hashToSign = sha.ComputeHash(rangeStream);
                }
                rangeStream.Close();
            }
        }

        /// <summary>
        /// Gọi VNPT SmartCA API để yêu cầu ký. Trả về transactionId.
        /// Endpoint & payload cần điều chỉnh theo tài liệu chính thức của VNPT.
        /// </summary>
        private string RequestSignatureFromApi(byte[] hash, string reason)
        {
            // Bước 1: lấy access token
            string accessToken = GetAccessToken();

            // Bước 2: gửi request ký
            string url = _endpoint + "/signature/v1/sign/hash";
            var payload = new
            {
                user_id = _userId,
                data_to_be_signed = Convert.ToBase64String(hash),
                sign_type = "pdf",
                description = reason ?? "Ký tài liệu"
            };
            string body = JsonConvert.SerializeObject(payload);

            string response = HttpPost(url, body, accessToken);
            log.Trace("SmartCA sign response: " + response);

            var obj = JsonConvert.DeserializeObject<Dictionary<string, object>>(response);
            if (obj == null || !obj.ContainsKey("transaction_id"))
                throw new Exception("VNPT SmartCA không trả về transaction_id. Response: " + response);

            return obj["transaction_id"].ToString();
        }

        /// <summary>
        /// Polling kết quả ký. User cần xác nhận trên app SmartCA trong thời gian timeout.
        /// </summary>
        private byte[] WaitForSignature(string transactionId, TimeSpan timeout)
        {
            string accessToken = GetAccessToken();
            string url = _endpoint + "/signature/v1/sign/status/" + transactionId;
            DateTime start = DateTime.Now;

            while ((DateTime.Now - start) < timeout)
            {
                Thread.Sleep(3000); // poll mỗi 3 giây

                string response = HttpGet(url, accessToken);
                var obj = JsonConvert.DeserializeObject<Dictionary<string, object>>(response);
                if (obj == null) continue;

                string status = obj.ContainsKey("status") ? obj["status"].ToString() : "";
                log.Trace("SmartCA poll status: " + status);

                if (status == "completed" || status == "signed")
                {
                    if (obj.ContainsKey("signature_value"))
                    {
                        string sigB64 = obj["signature_value"].ToString();
                        return Convert.FromBase64String(sigB64);
                    }
                }
                else if (status == "rejected" || status == "cancelled" || status == "failed")
                {
                    throw new Exception("User đã từ chối ký trên app SmartCA");
                }
                // else: "pending" → tiếp tục poll
            }

            throw new TimeoutException(
                "Quá thời gian chờ user xác nhận trên app SmartCA. Vui lòng thử lại.");
        }

        /// <summary>
        /// Nhét chữ ký PKCS#7 vào placeholder đã tạo
        /// </summary>
        private void EmbedSignatureIntoPdf(byte[] preparedPdf, byte[] signedPkcs7,
            string fieldName, string outputPath)
        {
            using (var reader = new PdfReader(preparedPdf))
            using (var fout = new FileStream(outputPath, FileMode.Create))
            {
                IExternalSignatureContainer container =
                    new RawSignatureContainer(signedPkcs7);
                MakeSignature.SignDeferred(reader, fieldName, fout, container);
            }
        }

        /// <summary>Container đơn giản để nhét bytes chữ ký đã có sẵn</summary>
        private class RawSignatureContainer : IExternalSignatureContainer
        {
            private readonly byte[] _sig;
            public RawSignatureContainer(byte[] sig) { _sig = sig; }

            public byte[] Sign(Stream data) { return _sig; }

            public void ModifySigningDictionary(PdfDictionary signDic)
            {
                signDic.Put(PdfName.FILTER, PdfName.ADOBE_PPKLITE);
                signDic.Put(PdfName.SUBFILTER, PdfName.ADBE_PKCS7_DETACHED);
            }
        }

        // =====================================================================
        // OAuth2 token - cache theo appId để không dùng nhầm token giữa các instance
        // =====================================================================
        private const int HttpTimeoutMs = 30000;
        private static readonly Dictionary<string, CachedToken> _tokenCache =
            new Dictionary<string, CachedToken>();
        private static readonly object _tokenLock = new object();

        private class CachedToken
        {
            public string Token;
            public DateTime Expiry;
        }

        private string GetAccessToken()
        {
            string cacheKey = _endpoint + "|" + _appId;
            lock (_tokenLock)
            {
                CachedToken cached;
                if (_tokenCache.TryGetValue(cacheKey, out cached)
                    && !string.IsNullOrEmpty(cached.Token) && DateTime.Now < cached.Expiry)
                    return cached.Token;
            }

            string url = _endpoint + "/oauth2/v1/token";
            string body = string.Format(
                "grant_type=client_credentials&client_id={0}&client_secret={1}",
                Uri.EscapeDataString(_appId), Uri.EscapeDataString(_appSecret));

            string response = HttpSend("POST", url, body, "application/x-www-form-urlencoded", null);
            var obj = JsonConvert.DeserializeObject<Dictionary<string, object>>(response);
            if (obj == null || !obj.ContainsKey("access_token"))
                throw new Exception("Không lấy được access token VNPT SmartCA");

            string token = obj["access_token"].ToString();
            int expiresIn = obj.ContainsKey("expires_in")
                ? Convert.ToInt32(obj["expires_in"]) : 3600;

            lock (_tokenLock)
            {
                _tokenCache[cacheKey] = new CachedToken
                {
                    Token = token,
                    Expiry = DateTime.Now.AddSeconds(expiresIn - 60)
                };
            }
            return token;
        }

        // =====================================================================
        // HTTP helper (gộp POST JSON / POST form / GET)
        // =====================================================================
        private string HttpPost(string url, string jsonBody, string accessToken)
        {
            return HttpSend("POST", url, jsonBody, "application/json", accessToken);
        }

        private string HttpGet(string url, string accessToken)
        {
            return HttpSend("GET", url, null, null, accessToken);
        }

        private static string HttpSend(string method, string url, string body,
            string contentType, string accessToken)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = method;
            req.Timeout = HttpTimeoutMs;
            if (!string.IsNullOrEmpty(accessToken))
                req.Headers["Authorization"] = "Bearer " + accessToken;

            if (body != null)
            {
                req.ContentType = contentType;
                byte[] data = Encoding.UTF8.GetBytes(body);
                req.ContentLength = data.Length;
                using (var s = req.GetRequestStream()) s.Write(data, 0, data.Length);
            }

            try
            {
                using (var resp = (HttpWebResponse)req.GetResponse())
                using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    return sr.ReadToEnd();
            }
            catch (WebException wex)
            {
                if (wex.Response == null) throw;
                using (var sr = new StreamReader(wex.Response.GetResponseStream(), Encoding.UTF8))
                    throw new Exception("HTTP error: " + sr.ReadToEnd(), wex);
            }
        }
    }
}
