using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;

namespace VMS.HIS.Sign
{
    /// <summary>
    /// Tiện ích sinh cặp khóa RSA, mã hóa/giải mã private key bằng password user
    /// </summary>
    public static class CryptoHelper
    {
        // =========================================================
        // 1. HASH PASSWORD (SHA-256 + salt) - để gửi lên DB xác thực
        // =========================================================
        public static byte[] HashPassword(string password, byte[] salt)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] pwdBytes = Encoding.UTF8.GetBytes(password);
                byte[] combined = new byte[pwdBytes.Length + salt.Length];
                Buffer.BlockCopy(pwdBytes, 0, combined, 0, pwdBytes.Length);
                Buffer.BlockCopy(salt, 0, combined, pwdBytes.Length, salt.Length);

                // Hash lặp 10000 lần (chống brute force)
                byte[] hash = sha.ComputeHash(combined);
                for (int i = 0; i < 9999; i++)
                    hash = sha.ComputeHash(hash);

                // Mở rộng ra 64 byte bằng cách hash 2 lần
                byte[] result = new byte[64];
                Buffer.BlockCopy(hash, 0, result, 0, 32);
                byte[] hash2 = sha.ComputeHash(hash);
                Buffer.BlockCopy(hash2, 0, result, 32, 32);
                return result;
            }
        }

        public static byte[] GenerateSalt(int size = 32)
        {
            byte[] salt = new byte[size];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
                rng.GetBytes(salt);
            return salt;
        }

        // =========================================================
        // 2. MÃ HÓA PRIVATE KEY BẰNG PASSWORD (AES-256-CBC)
        //    Key AES dẫn xuất từ password qua PBKDF2 (Rfc2898)
        // =========================================================
        public static void EncryptPrivateKey(
            byte[] privateKeyDer, string password,
            out byte[] encrypted, out byte[] iv, out byte[] salt)
        {
            salt = GenerateSalt(32);
            iv = new byte[16];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
                rng.GetBytes(iv);

            byte[] aesKey;
            using (Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(password, salt, 50000))
                aesKey = kdf.GetBytes(32); // AES-256

            using (Aes aes = Aes.Create())
            {
                aes.Key = aesKey;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform enc = aes.CreateEncryptor())
                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, enc, CryptoStreamMode.Write))
                {
                    cs.Write(privateKeyDer, 0, privateKeyDer.Length);
                    cs.FlushFinalBlock();
                    encrypted = ms.ToArray();
                }
            }
        }

        public static byte[] DecryptPrivateKey(
            byte[] encrypted, string password, byte[] iv, byte[] salt)
        {
            byte[] aesKey;
            using (Rfc2898DeriveBytes kdf = new Rfc2898DeriveBytes(password, salt, 50000))
                aesKey = kdf.GetBytes(32);

            using (Aes aes = Aes.Create())
            {
                aes.Key = aesKey;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform dec = aes.CreateDecryptor())
                using (MemoryStream ms = new MemoryStream(encrypted))
                using (CryptoStream cs = new CryptoStream(ms, dec, CryptoStreamMode.Read))
                using (MemoryStream result = new MemoryStream())
                {
                    byte[] buffer = new byte[4096];
                    int read;
                    while ((read = cs.Read(buffer, 0, buffer.Length)) > 0)
                        result.Write(buffer, 0, read);
                    return result.ToArray();
                }
            }
        }

        // =========================================================
        // 3. SINH CẶP KHÓA RSA 2048 + SELF-SIGNED CERTIFICATE
        // =========================================================
        public class GeneratedKeyPair
        {
            public AsymmetricCipherKeyPair KeyPair;
            public byte[] PrivateKeyDer;         // PKCS#8 DER
            public string PublicKeyPem;
            public string CertificatePem;
            public Org.BouncyCastle.X509.X509Certificate BcCertificate;
        }

        /// <summary>
        /// Sinh cặp khóa RSA 2048 + self-signed certificate X.509 có giá trị 10 năm
        /// </summary>
        public static GeneratedKeyPair GenerateRsaKeyPairAndCert(
            string fullName, string username, string email = null)
        {
            // 1. Sinh cặp khóa RSA 2048
            RsaKeyPairGenerator gen = new RsaKeyPairGenerator();
            gen.Init(new KeyGenerationParameters(new SecureRandom(), 2048));
            AsymmetricCipherKeyPair kp = gen.GenerateKeyPair();

            // 2. Tạo self-signed certificate
            X509V3CertificateGenerator certGen = new X509V3CertificateGenerator();
            BigInteger serial = BigInteger.ProbablePrime(120, new Random());
            certGen.SetSerialNumber(serial);

            string subject = string.Format("CN={0}, OU=Users, O=DigiHC, C=VN",
                EscapeDn(fullName));
            if (!string.IsNullOrEmpty(email))
                subject += ", E=" + email;

            X509Name dn = new X509Name(subject);
            certGen.SetIssuerDN(dn);
            certGen.SetSubjectDN(dn);
            certGen.SetNotBefore(DateTime.UtcNow.AddDays(-1));
            certGen.SetNotAfter(DateTime.UtcNow.AddYears(10));
            certGen.SetPublicKey(kp.Public);

            // Dùng SHA256WithRSA để ký cert
            Org.BouncyCastle.Crypto.ISignatureFactory sigFactory =
                new Org.BouncyCastle.Crypto.Operators.Asn1SignatureFactory(
                    "SHA256WithRSA", kp.Private, new SecureRandom());
            Org.BouncyCastle.X509.X509Certificate cert = certGen.Generate(sigFactory);

            // 3. Export private key ra DER (PKCS#8)
            PrivateKeyInfo pki = PrivateKeyInfoFactory.CreatePrivateKeyInfo(kp.Private);
            byte[] privateKeyDer = pki.GetDerEncoded();

            // 4. Public key + certificate ra PEM
            string publicKeyPem = ToPem("PUBLIC KEY",
                Org.BouncyCastle.X509.SubjectPublicKeyInfoFactory
                    .CreateSubjectPublicKeyInfo(kp.Public).GetDerEncoded());
            string certPem = ToPem("CERTIFICATE", cert.GetEncoded());

            return new GeneratedKeyPair
            {
                KeyPair = kp,
                PrivateKeyDer = privateKeyDer,
                PublicKeyPem = publicKeyPem,
                CertificatePem = certPem,
                BcCertificate = cert
            };
        }

        // =========================================================
        // 4. HELPER: parse private key / cert từ format đã lưu
        // =========================================================
        public static AsymmetricKeyParameter LoadPrivateKeyFromDer(byte[] der)
        {
            return PrivateKeyFactory.CreateKey(der);
        }

        public static Org.BouncyCastle.X509.X509Certificate LoadCertificateFromPem(string pem)
        {
            using (StringReader sr = new StringReader(pem))
            {
                PemReader pr = new PemReader(sr);
                object obj = pr.ReadObject();
                if (obj is Org.BouncyCastle.X509.X509Certificate)
                    return (Org.BouncyCastle.X509.X509Certificate)obj;
                throw new Exception("PEM không phải là certificate hợp lệ");
            }
        }

        // =========================================================
        // Helpers
        // =========================================================
        private static string ToPem(string label, byte[] der)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-----BEGIN " + label + "-----");
            string b64 = Convert.ToBase64String(der);
            for (int i = 0; i < b64.Length; i += 64)
                sb.AppendLine(b64.Substring(i, Math.Min(64, b64.Length - i)));
            sb.AppendLine("-----END " + label + "-----");
            return sb.ToString();
        }

        private static string EscapeDn(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Replace(",", "\\,").Replace("=", "\\=");
        }
    }
}
