using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;
using NLog;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.Forms.THANHTOAN
{
    public partial class frm_thanhtoan_pos : Form
    {
        public string Tennguoibenh = "";
        public string Gioitinh = "";
        public string Namsinh = "";
        public string Diachi = "";
        public decimal Tongtien = 0;
        public string PosIP = "";
        public int Idthanhtoan = -1;
        private NLog.Logger _log;
        public bool Thanhcong = false;
        public frm_thanhtoan_pos()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            _log = LogManager.GetLogger(Name);
        }

        private void frm_thanhtoan_pos_Load(object sender, EventArgs e)
        {
            try
            {
                txthovaten.Text = Tennguoibenh;
                txtnamsinh.Text = Namsinh;
                txtdiachi.Text = Diachi;
                txtgioitinh.Text = Gioitinh;
                txtBNPhaiTra.Text = Tongtien.ToString("N");
                txtpos.Text = string.Format("http://{0}/ecr?rqt=Request:{1}|UserName:{2}&cmd=sale|{3}|1|2|3|4|5", PosIP, Idthanhtoan, globalVariables.UserName, Convert.ToDecimal(txtBNPhaiTra.Text).ToString("####"));
                cmdchapnhan.Enabled = true;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                cmdchapnhan.Enabled = false;
            }
            
        }
        public  string WebRequest(string pzUrl, string pzData, string pzAuthorization, string pzMethod, string pzContentType)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "WebRequest"));
                var httpWebRequest = (HttpWebRequest)System.Net.WebRequest.Create(pzUrl);
                httpWebRequest.ContentType = pzContentType;
                httpWebRequest.Method = pzMethod;
                httpWebRequest.Headers.Add("Authorization", pzAuthorization);
                httpWebRequest.Proxy = new WebProxy();//no proxy
                if (!string.IsNullOrEmpty(pzData))
                {
                    using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
                    {
                        string json = pzData;

                        streamWriter.Write(json);
                        streamWriter.Flush();
                        streamWriter.Close();
                    }
                }
                InitiateSslTrust();//bypass SSL
                var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
                var result = string.Empty;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();
                }
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace("WebRequest " + ex.Message);
                return null;
            }
        }


        public static void InitiateSslTrust()
        {
            try
            {
                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(delegate { return true; });
            }
            catch (Exception ex)
            {

            }
        }
        private void cmdchapnhan_Click(object sender, EventArgs e)
        {
            try
            {
                Application.DoEvents();
                string request =  WebRequest(txtpos.Text, "", "", "GET", "application/json"); 
                Utility.ShowMsg(request);
                //System.Diagnostics.Process.Start(txtpos.Text);
                rtxketqua.Rtf = "";

            }
            catch (Exception ex)
            {
                Thanhcong = false;
                _log.Trace(ex.Message);
                cmdchapnhan.Enabled = false;
            }
            
        }

        private void cmdThoat_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtBNPhaiTra_TextChanged(object sender, EventArgs e)
        {
            txtpos.Text = string.Format("http://{0}/ecr?rqt=Request:{1}|UserName:{2}&cmd=sale|{3}|1|2|3|4|5", PosIP, Idthanhtoan, globalVariables.UserName, Convert.ToDecimal(txtBNPhaiTra.Text).ToString("####"));
        }
    }
}
