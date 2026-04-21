using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Runtime.Serialization;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
using NLog;
using NLog.Config;
using NLog.Targets;

namespace VMS_Test
{
   
    public partial class Frm_test_token : Form
    {
        public class chi_tiet
        {
            public string ma_thuoc { get; set; }
            public string ten_thuoc { get; set; }
            public string so_lo { get; set; }
            public string ngay_san_xuat { get; set; }
            public string han_dung { get; set; }
            public string so_dklh { get; set; }
            public decimal so_luong { get; set; }
            public decimal don_gia { get; set; }
            public string don_vi_tinh { get; set; }
        }
        public class phieu_nhap
        {
            public string ma_phieu { get; set; }
            public string ma_co_so { get; set; }
            public string ngay_nhap { get; set; }
            public int loai_phieu_nhap { get; set; } // 1: Nhập từ nhà cung cấp; 2: Khách trả; 3: Nhập tồn
            public string ghi_chu { get; set; }
            public string ten_co_so_cung_cap { get; set; }
            public List<chi_tiet> chi_tiet { get; set; }
            //public string mess { get; set; }

        }
        public class account
        {
            public string usr { get; set; }
            public string pwd { get; set; }
        }

        public class ApiKeyToken
        {
            [DataMember]
            public string code { get; set; }

            [DataMember]
            public string message { get; set; }
            [DataMember]
            public data data { get; set; }
        }

        public class data
        {
            [DataMember]
            public string token { get; set; }

            [DataMember]
            public string token_type { get; set; }
        }
        public Frm_test_token()
        {
            InitializeComponent();
            var menu = new Janus.Windows.UI.CommandBars.UIContextMenu();
            menu.Commands.Add(new Janus.Windows.UI.CommandBars.UICommand("1", "Item1 ádasdasdasdsads"));
            menu.Commands.Add(new Janus.Windows.UI.CommandBars.UICommand("1", "-"));
            menu.Commands.Add(new Janus.Windows.UI.CommandBars.UICommand("2", "Item2"));
            uiButton1.DropDownContextMenu = menu;





            LogConfig();
            _log = LogManager.GetLogger("CheckThe");
            url = "https://duocquocgia.com.vn/";
            //url = "https://egw.baohiemxahoi.gov.vn/";
            //url = DbUtil.getURL();
            username = "bnh1738_admin"; // DbUtil.getUserName();
            password = "123456a";// TienIch.CreateMd5("khtc2014");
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
        public string WebRequest(string pzUrl, string pzData, string pzAuthorization, string pzMethod, string pzContentType)
        {
            try
            {
                var httpWebRequest = (HttpWebRequest)System.Net.WebRequest.Create(pzUrl);
                //httpWebRequest.Timeout = 100 Timeout.Infinite;
                //httpWebRequest.KeepAlive = true;
                httpWebRequest.ContentType = pzContentType;
                httpWebRequest.Method = pzMethod;
                if (!string.IsNullOrEmpty(pzAuthorization))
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
        private Logger _log;
        private string url = string.Empty;
        private string username = "";
        string password = "";
        public static void LogConfig()
        {
            try
            {
                var config = new LoggingConfiguration();
                var fileTarget = new FileTarget
                {
                    FileName =
                        "${basedir}/bin/MyLog/${date:format=yyyy}/${date:format=MM}/${date:format=dd}/${logger}.log",
                    Layout =
                        "${date:format=dd/MM/yyyy HH\\:mm\\:ss\\.fff}|${threadid}|${level}|${logger}|${message}",
                    ArchiveAboveSize = 5242880,
                    Encoding = Encoding.UTF8
                };
                //var debuggerTarget = new ColoredConsoleTarget
                //{
                //    //Name = "Lablink Service Debuger",
                //    Layout =
                //        "${date:format=dd/MM/yyy HH\\:mm\\:ss}|${threadid}|${level}|${logger}|${message}"
                //};
                config.AddTarget("file", fileTarget);
                //config.AddTarget("debugger", debuggerTarget);
                config.LoggingRules.Add(new LoggingRule("*", LogLevel.Trace, fileTarget));
                //config.LoggingRules.Add(new LoggingRule("*", LogLevel.Trace, debuggerTarget));
                LogManager.Configuration = config;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string GetToken()
        {
            try
            {
                string token = "";
                _log = LogManager.GetLogger(string.Format("{0}", "GetToken"));
                string apiLink = url + "api/tai_khoan/dang_nhap";
                string contentType = "application/json";
                var objAccount = new account();
                objAccount.usr = username;
                objAccount.pwd = password;
                string request = JsonConvert.SerializeObject(objAccount);
                string result = WebRequest(apiLink, request, "", "POST", contentType);
                _log.Trace("result call api login" + result);
                if (!string.IsNullOrEmpty(result))
                {
                    var obj = JsonConvert.DeserializeObject<ApiKeyToken>(result);
                    if (obj != null && !string.IsNullOrEmpty(obj.data.token))
                    {
                        token = obj.data.token;
                        MessageBox.Show(token, "Thông báo");
                        _log.Trace("result login" + result);
                        _log.Trace(token);
                    }
                }
                return token;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return null;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            GetToken();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string tokenKey = GetToken();
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_phieunhap"));
                _log.Trace("_______________Begin_________________");

                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/phieu_nhap";
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "POST";
                string authorization = "bearer" + " " + tokenKey;
                phieu_nhap objPhieuNhap = new phieu_nhap();
                objPhieuNhap.ma_phieu = "8168";
                objPhieuNhap.ma_co_so = "27-000058";
                objPhieuNhap.ngay_nhap = "20200901";
                objPhieuNhap.loai_phieu_nhap = 1;
                objPhieuNhap.ghi_chu = "";
                objPhieuNhap.ten_co_so_cung_cap = "Chi nhánh công ty cổ phần dược phẩm Bắc Ninh tại Hà Nội";
                var lichitiet = new List<chi_tiet>();
                    var objChiTiet = new chi_tiet();
                    objChiTiet.ma_thuoc = "nt.canvey";
                    objChiTiet.ten_thuoc = "Canvey";
                    objChiTiet.so_lo ="100";
                    objChiTiet.ngay_san_xuat = "20191231";
                    objChiTiet.han_dung = "20201231";
                    objChiTiet.so_dklh = "VN-16635-13";
                    objChiTiet.so_luong =1;
                    objChiTiet.don_gia =20000;
                    objChiTiet.don_vi_tinh ="Viên";
                    lichitiet.Add(objChiTiet);
                    objPhieuNhap.chi_tiet = lichitiet;
                 sDataRequest = JsonConvert.SerializeObject(objPhieuNhap);
                string result = WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
            }
            catch (Exception ex)
            {
                _log.Trace(ex);

            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            KQPhienLamViec plv = new KQPhienLamViec();
            using (var httpClientToken = new HttpClient())
            {
                url = "https://egw.baohiemxahoi.gov.vn/";
                _log.Trace(url);
                httpClientToken.BaseAddress = new Uri(url);
                httpClientToken.DefaultRequestHeaders.Accept.Clear();
                httpClientToken.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var values = new Dictionary<string, string>
                {
                    {"username", "27175_BV"},
                    {"password", "56578356377026483EEC3ADDF8467A5F"}
                };

                var content = new FormUrlEncodedContent(values);
                HttpResponseMessage response = httpClientToken.PostAsync("api/token/take", content).Result;
                if (response.IsSuccessStatusCode)
                {
                    plv = response.Content.ReadAsAsync<KQPhienLamViec>().Result;
               
                }
            }
        }
        public class KQPhienLamViec
        {
            public string maKetQua { get; set; }
            public ApiKey APIKey { get; set; }
        }
        public class ApiKey
        {
            [DataMember]
            public string access_token { get; set; }

            [DataMember]
            public string id_token { get; set; }

            [DataMember]
            public string token_type { get; set; }

            [DataMember]
            public string username { get; set; }

            [DataMember]
            public DateTime expires_in { get; set; }
        }

    }
}
