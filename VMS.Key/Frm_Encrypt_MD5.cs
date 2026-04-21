using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace VMS.Key_Demo
{
    public partial class Frm_Encrypt_MD5 : Form
    {
        public Frm_Encrypt_MD5()
        {
            InitializeComponent();
        }

        private void cmdCapNhap_Click(object sender, EventArgs e)
        {
            txtmd5.Text = Encrypt(txtKey.Text.Trim(), true);
        }
        private string Encrypt(string toEncrypt, bool useHashing)
        {
            byte[] keyArray;
            byte[] toEncryptArray = Encoding.UTF8.GetBytes(toEncrypt);
            if (useHashing)
            {
                var hashmd5 = new MD5CryptoServiceProvider();
                keyArray = hashmd5.ComputeHash(Encoding.UTF8.GetBytes("anhcntt2008 @gmail.com"));
            }
            else keyArray = Encoding.UTF8.GetBytes("anhcntt2008@gmail.com");
            var tdes = new TripleDESCryptoServiceProvider
            {
                Key = keyArray,
                Mode = CipherMode.ECB,
                Padding = PaddingMode.PKCS7
            };
            ICryptoTransform cTransform = tdes.CreateEncryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }
    }
}
