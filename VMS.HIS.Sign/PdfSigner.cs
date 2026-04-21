using System;
using System.Drawing;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.security;
using Org.BouncyCastle.Pkcs;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// 3 phương thức ký số được hỗ trợ:
    /// 1. ELECTRONIC: ký điện tử dùng cặp khóa user/pass lưu trong DB (dmuc_nhanvien)
    /// 2. USB_TOKEN:  ký số dùng USB Token / Windows Certificate Store
    /// 3. API:        ký qua API bên ngoài (VNPT SmartCA, VNPT-CA, CMC TrustCA...)
    /// </summary>
    public enum SignMethod
    {
        Electronic = 0,
        UsbToken = 1,
        Api = 2
    }

    /// <summary>
    /// Tham số chung cho mọi lần ký
    /// </summary>
    public class SignParams
    {
        public string InputPdfPath;
        public string OutputPdfPath;
        public string Reason = "Ký phê duyệt";
        public string Location = "Hà Nội";
        public int PageNumber;           // 0 = trang cuối
        public float X, Y, Width, Height; // PDF point
        public string DisplayFullName;   // Tên hiển thị
        public string DisplayUsername;
        public byte[] SignatureImage;    // PNG (optional)
        public string FieldName;         // tự sinh nếu null
    }

    /// <summary>
    /// Interface chung cho mọi signer
    /// </summary>
    public interface IPdfSigner
    {
        SignMethod Method { get; }
        string SignerDisplayName { get; }

        /// <summary>Ký file PDF. Trả về true nếu thành công.</summary>
        void SignPdf(SignParams p);
    }

    // =====================================================================
    // 1. ELECTRONIC SIGNER - dùng cặp khóa từ DB (user/pass)
    // =====================================================================
    public class ElectronicSigner : IPdfSigner
    {
        private readonly SignUserSession _session;

        public SignMethod Method { get { return SignMethod.Electronic; } }
        public string SignerDisplayName { get { return _session.FullName; } }

        public ElectronicSigner(SignUserSession session)
        {
            _session = session;
        }

        public void SignPdf(SignParams p)
        {
            // Parse khóa từ session
            var privateKey = CryptoHelper.LoadPrivateKeyFromDer(_session.PrivateKeyDer);
            var cert = CryptoHelper.LoadCertificateFromPem(_session.CertificatePem);
            var chain = new[] { cert };

            IExternalSignature es = new PrivateKeySignature(privateKey, "SHA-256");
            PdfSignerCore.SignWithExternal(p, es, chain, _session.SignatureImage,
                _session.FullName ?? p.DisplayFullName,
                _session.Username ?? p.DisplayUsername);
        }
    }

    // =====================================================================
    // 2. USB TOKEN SIGNER - dùng cert từ Windows Certificate Store
    // =====================================================================
    public class UsbTokenSigner : IPdfSigner
    {
        private readonly X509Certificate2 _cert;
        private readonly byte[] _signatureImage;

        public SignMethod Method { get { return SignMethod.UsbToken; } }
        public string SignerDisplayName
        {
            get { return ShortDN(_cert != null ? _cert.Subject : ""); }
        }

        public UsbTokenSigner(X509Certificate2 cert, byte[] signatureImage = null)
        {
            _cert = cert;
            _signatureImage = signatureImage;
        }

        public void SignPdf(SignParams p)
        {
            if (_cert == null)
                throw new InvalidOperationException("Chưa chọn certificate USB Token");

            // Convert sang BouncyCastle
            Org.BouncyCastle.X509.X509CertificateParser cp =
                new Org.BouncyCastle.X509.X509CertificateParser();
            Org.BouncyCastle.X509.X509Certificate[] chain = new[]
            {
                cp.ReadCertificate(_cert.RawData)
            };

            IExternalSignature es = new X509Certificate2Signature(_cert, "SHA-256");
            PdfSignerCore.SignWithExternal(p, es, chain, _signatureImage,
                ShortDN(_cert.Subject), p.DisplayUsername);
        }

        /// <summary>
        /// Hiển thị dialog chọn cert từ Windows Store.
        /// Trả về null nếu user hủy.
        /// </summary>
        public static X509Certificate2 PickCertificateFromWindowsStore()
        {
            var store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            store.Open(OpenFlags.ReadOnly);
            try
            {
                var valid = store.Certificates.Find(X509FindType.FindByTimeValid,
                    DateTime.Now, false);
                if (valid.Count == 0)
                    throw new Exception("Không tìm thấy certificate hợp lệ. Vui lòng cắm USB Token.");

                var selected = X509Certificate2UI.SelectFromCollection(valid,
                    "Chọn certificate", "Chọn chứng thư USB Token để ký",
                    X509SelectionFlag.SingleSelection);
                return selected.Count > 0 ? selected[0] : null;
            }
            finally
            {
                store.Close();
            }
        }

        private static string ShortDN(string dn)
        {
            try
            {
                int i = dn.IndexOf("CN=", StringComparison.OrdinalIgnoreCase);
                if (i < 0) return dn;
                int j = dn.IndexOf(",", i);
                return j > 0 ? dn.Substring(i + 3, j - i - 3) : dn.Substring(i + 3);
            }
            catch { return dn; }
        }
    }

    // =====================================================================
    // 3. API SIGNER - ký qua API remote (SmartCA, VNPT-CA, ...)
    // =====================================================================
    /// <summary>
    /// Ký thông qua remote signing API. Cấu hình URL + credentials trong App.config.
    /// Workflow điển hình:
    ///   1. Client tính hash của file PDF (trường hợp đã export)
    ///   2. Gửi hash lên API → API ký bằng HSM cloud → trả chữ ký
    ///   3. Client nhét chữ ký vào PDF
    ///
    /// Đây là stub để tích hợp với SmartCA, VNPT-CA hay bất kỳ API nào.
    /// Cần override phương thức RequestSignature() cho đúng API thực tế.
    /// </summary>
    public class ApiSigner : IPdfSigner
    {
        private readonly string _apiEndpoint;
        private readonly string _apiKey;
        private readonly string _userIdOnApi;
        private readonly string _displayName;
        private readonly byte[] _signatureImage;

        public SignMethod Method { get { return SignMethod.Api; } }
        public string SignerDisplayName { get { return _displayName; } }

        public ApiSigner(string apiEndpoint, string apiKey, string userIdOnApi,
            string displayName, byte[] signatureImage = null)
        {
            _apiEndpoint = apiEndpoint;
            _apiKey = apiKey;
            _userIdOnApi = userIdOnApi;
            _displayName = displayName;
            _signatureImage = signatureImage;
        }

        public void SignPdf(SignParams p)
        {
            // Implementation cần adapt theo API cụ thể.
            // Dưới đây là skeleton cho pattern "2-step signing" (hash → sign → embed)
            // mà hầu hết remote API dùng:

            throw new NotImplementedException(
                "API Signer: cần implement theo API cụ thể (VNPT SmartCA, CMC TrustCA, v.v.).\n" +
                "Tham khảo doc: iTextSharp ExternalBlankSignatureContainer pattern.");

            // ========================================================
            // SAMPLE FLOW (uncomment + điều chỉnh khi tích hợp):
            // ========================================================
            /*
            using (PdfReader reader = new PdfReader(p.InputPdfPath))
            using (FileStream fout = new FileStream(p.OutputPdfPath, FileMode.Create))
            {
                PdfStamper stamper = PdfStamper.CreateSignature(reader, fout, '\0', null, true);
                PdfSignatureAppearance sap = stamper.SignatureAppearance;
                sap.Reason = p.Reason;
                sap.Location = p.Location;

                int page = p.PageNumber > 0 ? p.PageNumber : reader.NumberOfPages;
                sap.SetVisibleSignature(
                    new iTextSharp.text.Rectangle(p.X, p.Y, p.X + p.Width, p.Y + p.Height),
                    page, p.FieldName ?? "sig_" + DateTime.Now.Ticks);

                // Dùng ExternalBlankSignatureContainer để tạo placeholder
                IExternalSignatureContainer external = new ExternalBlankSignatureContainer(
                    PdfName.ADOBE_PPKLITE, PdfName.ADBE_PKCS7_DETACHED);
                MakeSignature.SignExternalContainer(sap, external, 8192);

                // Giờ đọc lại file đã có placeholder, lấy hash, gửi API
                // ... (signed = CallRemoteApi(hash))
                // IExternalSignatureContainer externalContainer = new MyRemoteSignatureContainer(signed);
                // using (PdfReader reader2 = new PdfReader(p.OutputPdfPath))
                // using (FileStream fout2 = new FileStream(finalPath, FileMode.Create))
                // {
                //     MakeSignature.SignDeferred(reader2, "Signature1", fout2, externalContainer);
                // }
            }
            */
        }

        /// <summary>
        /// Gọi API remote sign. Cần override method này cho phù hợp với provider.
        /// </summary>
        protected virtual byte[] RequestSignature(byte[] hash)
        {
            throw new NotImplementedException();
        }
    }

    // =====================================================================
    // CORE - logic ký PDF chung (dùng cho mọi signer)
    // =====================================================================
    internal static class PdfSignerCore
    {
        private const float DefaultFontSize = 8f;

        public static void SignWithExternal(SignParams p, IExternalSignature es,
            Org.BouncyCastle.X509.X509Certificate[] chain,
            byte[] signatureImage,
            string displayFullName,
            string displayUsername)
        {
            using (PdfReader reader = new PdfReader(p.InputPdfPath))
            using (FileStream fout = new FileStream(p.OutputPdfPath, FileMode.Create))
            {
                // append = true → giữ lại chữ ký trước (incremental signing)
                PdfStamper stamper = PdfStamper.CreateSignature(reader, fout, '\0', null, true);
                PdfSignatureAppearance sap = stamper.SignatureAppearance;

                string signText = BuildSignText(displayFullName, "User: " + displayUsername, p.Reason);
                ConfigureAppearance(sap, reader, p, signText, signatureImage);

                MakeSignature.SignDetached(sap, es, chain, null, null, null, 0,
                    CryptoStandard.CMS);
                stamper.Close();
            }
        }

        /// <summary>
        /// Thiết lập appearance chung (vị trí, font, text, ảnh) cho cả 2 flow:
        /// ký trực tiếp và ký có placeholder (remote signing).
        /// Sau khi gọi, <c>p.FieldName</c> được cập nhật thành tên field đã sinh.
        /// </summary>
        internal static void ConfigureAppearance(PdfSignatureAppearance sap,
            PdfReader reader, SignParams p, string signText, byte[] signatureImage)
        {
            sap.Reason = p.Reason ?? "Ký phê duyệt";
            sap.Location = p.Location ?? "";
            sap.SignDate = DateTime.Now;

            int actualPage = p.PageNumber > 0
                ? Math.Min(p.PageNumber, reader.NumberOfPages)
                : reader.NumberOfPages;

            var rect = new iTextSharp.text.Rectangle(
                p.X, p.Y, p.X + p.Width, p.Y + p.Height);
            string fieldName = p.FieldName ?? GenerateFieldName();
            sap.SetVisibleSignature(rect, actualPage, fieldName);
            p.FieldName = fieldName;

            BaseFont bfVN = CreateVietnameseFont();
            sap.Layer2Font = new iTextSharp.text.Font(bfVN, DefaultFontSize,
                iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
            sap.Layer2Text = signText;

            ApplySignatureImage(sap, signatureImage, signText, bfVN, p.Width, p.Height);
        }

        /// <summary>Font Unicode cho tiếng Việt (fallback về Helvetica nếu không có Arial)</summary>
        internal static BaseFont CreateVietnameseFont()
        {
            string fontPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            return File.Exists(fontPath)
                ? BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED)
                : BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
        }

        /// <summary>Sinh tên field chữ ký duy nhất cho mỗi lần ký</summary>
        internal static string GenerateFieldName()
        {
            return "sig_" + DateTime.Now.Ticks + "_" +
                   Guid.NewGuid().ToString("N").Substring(0, 6);
        }

        internal static string BuildSignText(string displayFullName, string secondLine, string reason)
        {
            return string.Format("Ký bởi: {0}\n{1}\nNgày: {2}\nLý do: {3}",
                displayFullName, secondLine,
                DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                reason ?? "");
        }

        private static void ApplySignatureImage(PdfSignatureAppearance sap,
            byte[] signatureImage, string signText, BaseFont font,
            float width, float height)
        {
            if (signatureImage == null || signatureImage.Length == 0)
            {
                sap.SignatureRenderingMode = PdfSignatureAppearance.RenderingMode.DESCRIPTION;
                return;
            }

            try
            {
                var sigImg = iTextSharp.text.Image.GetInstance(signatureImage);
                sap.SignatureRenderingMode =
                    PdfSignatureAppearance.RenderingMode.GRAPHIC_AND_DESCRIPTION;
                DrawCustomLayer(sap, sigImg, signText, font, width, height);
            }
            catch
            {
                sap.SignatureRenderingMode = PdfSignatureAppearance.RenderingMode.DESCRIPTION;
            }
        }

        /// <summary>
        /// Vẽ layer2 tùy chỉnh: ảnh trái căn giữa dọc + text phải căn giữa dọc
        /// </summary>
        private static void DrawCustomLayer(PdfSignatureAppearance sap,
            iTextSharp.text.Image sigImage, string signText, BaseFont font,
            float width, float height)
        {
            PdfTemplate layer2 = sap.GetLayer(2);

            const float padding = 3f;
            float imageAreaWidth = width * 0.40f;
            float textAreaX = imageAreaWidth + 4;

            // Ảnh căn giữa dọc + ngang, fit trong box theo ratio
            float imgBoxW = imageAreaWidth - padding * 2;
            float imgBoxH = height - padding * 2;
            float imgRatio = sigImage.Width / sigImage.Height;
            float drawW, drawH;
            if (imgRatio > imgBoxW / imgBoxH)
            {
                drawW = imgBoxW;
                drawH = drawW / imgRatio;
            }
            else
            {
                drawH = imgBoxH;
                drawW = drawH * imgRatio;
            }
            sigImage.SetAbsolutePosition(
                padding + (imgBoxW - drawW) / 2,
                padding + (imgBoxH - drawH) / 2);
            sigImage.ScaleAbsolute(drawW, drawH);
            layer2.AddImage(sigImage);

            // Text căn giữa dọc
            float lineHeight = DefaultFontSize * 1.2f;
            string[] lines = signText.Split('\n');
            float textTopY = (height + lines.Length * lineHeight) / 2 - lineHeight * 0.8f;

            layer2.BeginText();
            layer2.SetFontAndSize(font, DefaultFontSize);
            layer2.SetColorFill(iTextSharp.text.BaseColor.BLACK);
            for (int i = 0; i < lines.Length; i++)
            {
                layer2.SetTextMatrix(textAreaX, textTopY - i * lineHeight);
                layer2.ShowText(lines[i]);
            }
            layer2.EndText();
        }
    }
}
