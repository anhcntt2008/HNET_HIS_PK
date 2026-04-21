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
                sap.Reason = p.Reason;
                sap.Location = p.Location;
                sap.SignDate = DateTime.Now;

                int page = p.PageNumber > 0
                    ? Math.Min(p.PageNumber, reader.NumberOfPages)
                    : reader.NumberOfPages;

                fieldName = "sig_" + DateTime.Now.Ticks + "_" +
                    Guid.NewGuid().ToString("N").Substring(0, 6);

                sap.SetVisibleSignature(
                    new iTextSharp.text.Rectangle(p.X, p.Y, p.X + p.Width, p.Y + p.Height),
                    page, fieldName);

                // Font + layout (tái dùng từ PdfSignerCore)
                string fontPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
                BaseFont bfVN = File.Exists(fontPath)
                    ? BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED)
                    : BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);

                sap.Layer2Font = new iTextSharp.text.Font(bfVN, 8f);
                sap.Layer2Text = string.Format(
                    "Ký bởi: {0}\nSmartCA: {1}\nNgày: {2}\nLý do: {3}",
                    p.DisplayFullName, _userId,
                    DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), p.Reason);

                if (_signatureImage != null && _signatureImage.Length > 0)
                {
                    try
                    {
                        var img = iTextSharp.text.Image.GetInstance(_signatureImage);
                        sap.SignatureRenderingMode =
                            PdfSignatureAppearance.RenderingMode.GRAPHIC_AND_DESCRIPTION;
                        sap.SignatureGraphic = img;
                    }
                    catch { }
                }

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
        // OAuth2 token
        // =====================================================================
        private static string _cachedToken;
        private static DateTime _tokenExpiry;

        private string GetAccessToken()
        {
            if (!string.IsNullOrEmpty(_cachedToken) && DateTime.Now < _tokenExpiry)
                return _cachedToken;

            string url = _endpoint + "/oauth2/v1/token";
            string body = string.Format(
                "grant_type=client_credentials&client_id={0}&client_secret={1}",
                Uri.EscapeDataString(_appId), Uri.EscapeDataString(_appSecret));

            string response = HttpPostForm(url, body);
            var obj = JsonConvert.DeserializeObject<Dictionary<string, object>>(response);
            if (obj == null || !obj.ContainsKey("access_token"))
                throw new Exception("Không lấy được access token VNPT SmartCA");

            _cachedToken = obj["access_token"].ToString();
            int expiresIn = obj.ContainsKey("expires_in")
                ? Convert.ToInt32(obj["expires_in"]) : 3600;
            _tokenExpiry = DateTime.Now.AddSeconds(expiresIn - 60);
            return _cachedToken;
        }

        // =====================================================================
        // HTTP helpers
        // =====================================================================
        private string HttpPost(string url, string jsonBody, string accessToken)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "POST";
            req.ContentType = "application/json";
            req.Headers["Authorization"] = "Bearer " + accessToken;
            req.Timeout = 30000;
            byte[] data = Encoding.UTF8.GetBytes(jsonBody);
            req.ContentLength = data.Length;
            using (var s = req.GetRequestStream()) s.Write(data, 0, data.Length);
            return ReadResponse(req);
        }

        private string HttpGet(string url, string accessToken)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.Headers["Authorization"] = "Bearer " + accessToken;
            req.Timeout = 30000;
            return ReadResponse(req);
        }

        private string HttpPostForm(string url, string body)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "POST";
            req.ContentType = "application/x-www-form-urlencoded";
            req.Timeout = 30000;
            byte[] data = Encoding.UTF8.GetBytes(body);
            req.ContentLength = data.Length;
            using (var s = req.GetRequestStream()) s.Write(data, 0, data.Length);
            return ReadResponse(req);
        }

        private string ReadResponse(HttpWebRequest req)
        {
            try
            {
                using (var resp = (HttpWebResponse)req.GetResponse())
                using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    return sr.ReadToEnd();
            }
            catch (WebException wex)
            {
                // Đọc error response
                if (wex.Response != null)
                {
                    using (var sr = new StreamReader(wex.Response.GetResponseStream(), Encoding.UTF8))
                    {
                        string err = sr.ReadToEnd();
                        throw new Exception("HTTP error: " + err, wex);
                    }
                }
                throw;
            }
        }
    }
}
