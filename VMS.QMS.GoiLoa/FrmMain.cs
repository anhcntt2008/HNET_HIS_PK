using System;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using newLib;
using Newtonsoft.Json;
using NLog;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;
using WMPLib;

namespace VMS.QMS.GoiLoa
{
    public partial class FrmMain : Form
    {
        WindowsMediaPlayer player = new WindowsMediaPlayer();
        WMPPlayState Trangthai = WMPPlayState.wmppsPlaying;
        private string _path = "";
        private QMSPrintProperties _hisqmsProperties;
        private Logger log;
        private string urlLink = "";
        public FrmMain()
        {
            try
            {
                InitializeComponent();
                log = LogManager.GetCurrentClassLogger();
                globalVariables.m_strPropertiesFolder = Application.StartupPath + @"\Properties\";
                PropertyLib._ConfigProperties = PropertyLib.GetConfigProperties();
                PropertyLib._HISQMSProperties = PropertyLib.GetHISQMSProperties(); 
                PropertyLib._QMSPrintProperties = PropertyLib.GetQMSPrintProperties();
                _hisqmsProperties = PropertyLib._QMSPrintProperties;
                try
                {
                    if (Utility.DoTrim(PropertyLib._ConfigProperties.WSURL) == string.Empty)
                        urlLink = "http://localhost:8055";
                    else
                        urlLink = PropertyLib._ConfigProperties.WSURL;
                    log.Trace("apiLink: " + urlLink);
                }
                catch (Exception exWs)
                {
                    Utility.ShowMsg("Lỗi khởi tạo" + exWs.Message);
                }
                string connectionString = "";
                if (PropertyLib._ConfigProperties.RunUnderWS)
                {
                    string apiLink = urlLink + "api/ConnectionSql/GetConnectString";
                    string result = CreateRequest.WebRequest(apiLink, "", "", "GET", "application/json");
                    if (!string.IsNullOrEmpty(result))
                    {
                        log.Trace("result: " + result);
                        var objThongtinKetnoi = JsonConvert.DeserializeObject<thongtin_ketnoi>(result);
                        if (objThongtinKetnoi != null)
                        {
                            connectionString = Decrypt(objThongtinKetnoi.stringconnectSQL);
                            //globalVariables.MA_COSO = Utility.sDbnull(objThongtinKetnoi.cosolamviec, "");
                        }
                    }
                }
                else
                {
                    globalVariables.ServerName = PropertyLib._ConfigProperties.DataBaseServer;
                    globalVariables.sUName = PropertyLib._ConfigProperties.UID;
                    globalVariables.sPwd = PropertyLib._ConfigProperties.PWD;
                    globalVariables.sDbName = PropertyLib._ConfigProperties.DataBaseName;
                    globalVariables.sMenuStyle = "DOCKING"; // Utility.sDbnull(dsConfigXML.Tables[0].Rows[0]["INTERFACEDISPLAY"], "MENU").ToUpper();
                    globalVariables.MA_KHOA_THIEN = PropertyLib._ConfigProperties.MaKhoa;
                    globalVariables.MA_PHONG_THIEN = PropertyLib._ConfigProperties.Maphong;
                    globalVariables.SOMAYLE = PropertyLib._ConfigProperties.Somayle;
                    globalVariables.MIN_STT = PropertyLib._ConfigProperties.Min;
                    globalVariables.MAX_STT = PropertyLib._ConfigProperties.Max;
                    //globalVariables.MA_COSO = PropertyLib._ConfigProperties.ma_coso;
                    connectionString =
                        string.Format(
                            "workstation id={0};packet size=4096;data source={0};persist security info=False;initial catalog={1};uid={2};pwd={3}",
                            globalVariables.ServerName, globalVariables.sDbName, globalVariables.sUName,
                            globalVariables.sPwd);
                } 
                Utility.InitSubSonic(connectionString, "ORM"); 
                notifyIcon1.ContextMenuStrip = contextMenuStrip1;
                notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
                notifyIcon1.BalloonTipText = @"Chương trình gọi loa";
                notifyIcon1.BalloonTipTitle = @"Welcome";
                notifyIcon1.ShowBalloonTip(2000);
                CauHinh();
                try
                {
                    string[] mp3List = Directory.GetFiles(_path, "*.mp3");
                    foreach (string f in mp3List)
                    {
                        DateTime createFile = File.GetCreationTime(f);
                        if (createFile.Date < DateTime.Now.Date)
                            File.Delete(f);
                    }
                    timer1.Start();
                    timer2.Start();
                    timer3.Start();
                }
                catch (Exception ex)
                {
                    Utility.ShowMsg(ex.Message,"Cảnh báo");
                }
              
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
           
        }
        private string Decrypt(string toDecrypt)
        {
            string key = "anhcntt2008@gmail.com";
            bool useHashing = true;
            byte[] keyArray;
            byte[] toEncryptArray = Convert.FromBase64String(toDecrypt);

            if (useHashing)
            {
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
            }
            else
                keyArray = UTF8Encoding.UTF8.GetBytes(key);

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;

            ICryptoTransform cTransform = tdes.CreateDecryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

            return UTF8Encoding.UTF8.GetString(resultArray);
        }
        private void FrmMain_Load(object sender, EventArgs e)
        {
            InitMaLoa();
        }
        void player_PlayStateChange(int NewState)
        {
            if (NewState == 1)
            {
                this.player.controls.play();
            }

        }
        private void cmdGoiSo_Click(object sender, EventArgs e)
        {
            try
            {
                string noidung = txtnoidung.Text;
                if (!string.IsNullOrEmpty(noidung))
                {
                    // giải pháp cho API 
                    string filename = "";
                    string messge = "";
                    string url = urlLink + "api/QMS/SaveAudio";
                    const string contentType = "application/json";
                    const string meThod = "POST";
                    txtnoidung.Text = noidung; 
                    Noidung objNoidung= new Noidung();
                    objNoidung.noidung = noidung;
                    string jsonnoidung = JsonConvert.SerializeObject(objNoidung);
                    var result = CreateRequest.WebRequest(url, jsonnoidung, "", meThod, contentType); 
                    //new SpeakerClient().SaveAudio(txtnoidung.Text, ref filename, ref messge); 
                    if (!string.IsNullOrEmpty(result))
                    {
                        ResponseData responseData = JsonConvert.DeserializeObject<ResponseData>(result);
                        if (responseData != null && responseData.data !=null)
                        {
                            FileDetail objDetail =
                                JsonConvert.DeserializeObject<FileDetail>(responseData.data.ToString());
                            if (objDetail != null)
                            {
                                filename = objDetail.fileName;
                                using (var stream = File.Open(string.Format("{0}\\{1}.mp3", _path, objDetail.fileName), FileMode.Create))
                                {
                                    stream.Position = 100;
                                    // Assuming data is the data you want to write to the file
                                    stream.Write(objDetail.fileByte, 0, objDetail.fileByte.Length);
                                }
                                player.URL = string.Format("{0}\\{1}.mp3", _path, filename);
                                double rate = Utility.DoubletoDbnull(_hisqmsProperties.DoTre, 1);
                                player.settings.rate = rate;
                                int duration = 0;
                                player.controls.play();
                                while (player.playState == WMPPlayState.wmppsTransitioning)
                                {
                                    Application.DoEvents();
                                    Thread.Yield();
                                    duration = Convert.ToInt32(player.currentMedia.duration * _hisqmsProperties.ThoigianQuayTre);
                                }
                                Thread.Sleep(duration);
                            }
                           
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
           
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            string messge = "";
            try
            {
                string noidung = "";
                if (grdListGoiLaiSoKham.RowCount <= 0)
                {
                    return;
                }
                else
                {
                    int id = Utility.Int32Dbnull(grdListGoiLaiSoKham.CurrentRow.Cells[QmsGoiLoa.Columns.Id].Value);
                    noidung = Utility.sDbnull(grdListGoiLaiSoKham.CurrentRow.Cells[QmsGoiLoa.Columns.NoiDung].Value);
                    if (!string.IsNullOrEmpty(noidung))
                    {
                        string filename = "";
                        string url = urlLink + "api/QMS/SaveAudio";
                        const string contentType = "application/json";
                        const string meThod = "POST";
                        txtnoidung.Text = noidung;
                        Noidung objNoidung = new Noidung();
                        objNoidung.noidung = noidung;
                        string jsonnoidung = JsonConvert.SerializeObject(objNoidung);
                        var result = CreateRequest.WebRequest(url, jsonnoidung, "", meThod, contentType);
                        //new SpeakerClient().SaveAudio(txtnoidung.Text, ref filename, ref messge); 
                        if (!string.IsNullOrEmpty(result))
                        {
                            ResponseData responseData = JsonConvert.DeserializeObject<ResponseData>(result);
                            if (responseData != null && responseData.data != null)
                            {
                                FileDetail objDetail =
                                    JsonConvert.DeserializeObject<FileDetail>(responseData.data.ToString());
                                if (objDetail != null)
                                {
                                    filename = objDetail.fileName;
                                    using (var stream = File.Open(string.Format("{0}\\{1}.mp3", _path, objDetail.fileName), FileMode.Create))
                                    {
                                        stream.Position = 100;
                                        // Assuming data is the data you want to write to the file
                                        stream.Write(objDetail.fileByte, 0, objDetail.fileByte.Length);
                                    }
                                    player.URL = string.Format("{0}\\{1}.mp3", _path, filename);
                                    double rate = Utility.DoubletoDbnull(_hisqmsProperties.DoTre, 1);
                                    player.settings.rate = rate;
                                    int duration = 0;
                                    player.controls.play();
                                    while (player.playState == WMPPlayState.wmppsTransitioning)
                                    {
                                        Application.DoEvents();
                                        Thread.Yield();
                                        duration = Convert.ToInt32(player.currentMedia.duration * _hisqmsProperties.ThoigianQuayTre);
                                    }
                                    Thread.Sleep(duration);
                                }

                            }
                        }
                    }
                    _strList = _strList + "," + id;
                    if (grdListGoiLaiSoKham.CurrentRow != null)
                    {
                        grdListGoiLaiSoKham.CurrentRow.Delete();
                        player.controls.stop();
                    }

                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + messge  + ex.Message);
            }
          
        }
        string s = "";
        DataTable _dtGoiLoa = new DataTable();
        private string _strList = "-1";
        private void timer2_Tick(object sender, EventArgs e)
        {
            try
            {
                string a = _strList.ToString();
                _dtGoiLoa = SPs.QmsGoiLoaGetAllByMaLoa(txtmaloa.Text.Trim(), 0, _strList).GetDataSet().Tables[0];
                if (_dtGoiLoa.Rows.Count > 0)
                {
                    grdListGoiLaiSoKham.DataSource = _dtGoiLoa;
                }
                else
                {
                    grdListGoiLaiSoKham.DataSource = null;
                }
                _strList = "-1";
            }
            catch (Exception ex)
            {
                
            }
            
        }
        private void FrmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
           
                ShowInTaskbar = false;
                notifyIcon1.Visible = true;
                notifyIcon1.ShowBalloonTip(2000);
        }
        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ShowInTaskbar = true;
            notifyIcon1.Visible = false;
            WindowState = FormWindowState.Normal;
        }
        private void hiệnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowInTaskbar = true;
            notifyIcon1.Visible = false;
            WindowState = FormWindowState.Normal;
        }
        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void notifyIcon1_DoubleClick(object sender, EventArgs e)
        {
            this.Activate();
        }
        private void FrmMain_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized )
            {
                ShowInTaskbar = false;
                notifyIcon1.Visible = true;
                notifyIcon1.ShowBalloonTip(2000);
            }
        }
        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            ShowInTaskbar = false;
            notifyIcon1.Visible = true;
            notifyIcon1.ShowBalloonTip(2000);
        }
        void InitMaLoa()
        {
            string userPrintNumberFile = Application.StartupPath + "\\CAUHINH\\cauhinhloa.txt";
                if (File.Exists(userPrintNumberFile))
                {
                    txtmaloa.Text = File.ReadAllText(userPrintNumberFile);
                }
        }
        private void cmdsavemaloa_Click(object sender, EventArgs e)
        {
            if (txtmaloa.Text.Trim() != "")
            {
                string userPrintNumberFile = Application.StartupPath + "\\CAUHINH\\cauhinhloa.txt";
                    string parentFolder = Path.GetDirectoryName(userPrintNumberFile);
                    File.Delete(userPrintNumberFile);
                    if (parentFolder != null && !Directory.Exists(parentFolder)) Directory.CreateDirectory(parentFolder);
                    bool isAppend = File.Exists(userPrintNumberFile);
                    using (var writer = new StreamWriter(userPrintNumberFile, isAppend))
                    {
                        writer.WriteLine(txtmaloa.Text.Trim());
                        writer.Flush();
                        writer.Close();
                    }
            }
        }
        private void CauHinh()
        {
            if (_hisqmsProperties != null)
            {
                _path = _hisqmsProperties.ThuMucLuuTru;
                timer1.Interval = _hisqmsProperties.ThoigianQuayTre < 1000 ? 2000 : _hisqmsProperties.ThoigianQuayTre;
                timer2.Interval = Utility.Int32Dbnull(_hisqmsProperties.ThoiGianLayDuLieu) < 1000 ? 1000 : Utility.Int32Dbnull(_hisqmsProperties.ThoiGianLayDuLieu);
            }
        }
        private void cmdCauHinh_Click(object sender, EventArgs e)
        {
            var frm = new frm_Config();
            frm.QmsPrintProperties = _hisqmsProperties;
            frm.ShowDialog();
            CauHinh();
        }
        public  byte[] WebRequestToBytes(string pzUrl, string pzData, string pzAuthorization, string pzMethod, string pzContentType)
        {
            try
            {
                var httpWebRequest = (HttpWebRequest)System.Net.WebRequest.Create(pzUrl);
                httpWebRequest.ContentType = pzContentType;
                httpWebRequest.Method = pzMethod;
                httpWebRequest.UserAgent = "VBIT";
                httpWebRequest.MediaType = "application/json";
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
                byte[] bytes;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    bytes = StrBytes(streamReader);
                }
                return bytes;
            }
            catch (Exception ex)
            {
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
        private  byte[] StrBytes(StreamReader reader)
        {
            var bytes = default(byte[]);
            using (var memstream = new MemoryStream())
            {
                var buffer = new byte[512];
                var bytesRead = default(int);
                while ((bytesRead = reader.BaseStream.Read(buffer, 0, buffer.Length)) > 0)
                    memstream.Write(buffer, 0, bytesRead);
                bytes = memstream.ToArray();
            }
            return bytes;
        }
        private void uiButton1_Click(object sender, EventArgs e)
        {
            try
            {
                string noidung = txtnoidung.Text.Trim(); 
                string url =      string.Format(
                  "https://translate.googleapis.com/translate_tts?ie=UTF-8&q={0}&tl={1}&total=1&idx=0&textlen={2}&client=gtx",
                   HttpUtility.UrlEncode(noidung), "vi", noidung.Length);

                //url =
                //    "https://www.google.com/search?q=(429)+Too+Many+Requests.&sxsrf=ALeKk00pn25SKCQl2rqc0kqV2kVa6enn4A:1622793809729&source=lnms&tbm=isch&sa=X&ved=2ahUKEwjP-8mEwv3wAhUTO3AKHV_PDmwQ_AUoAnoECAIQBA&biw=1536&bih=754#imgrc=D2PPfqkOcsMa0M";

                byte[] aaa = WebRequestToBytes(url, "", "", "GET", "application/json");
                //player.URL = url;
                //string filename = Guid.NewGuid().ToString(); 
                //WebClient webClient = new WebClient(); 
                //webClient.DownloadFileCompleted += new AsyncCompletedEventHandler(Completed);
                //webClient.DownloadProgressChanged += new DownloadProgressChangedEventHandler(ProgressChanged);
                //webClient.DownloadFileAsync(new Uri(url), string.Format(@"{0}\{1}.mp3", _path, filename));
                //byte []  aaa = webClient.DownloadDataAsync(new Uri(url));
                //{

                //    webClient.DownloadFile(url, string.Format(@"{0}\{1}.mp3", _path, filename));
                //    //byte [] daBytes =  webClient.DownloadData(url);
                //    //using (var stream = File.Open(string.Format("{0}\\{1}.png", _path, filename), FileMode.Create))
                //    //{
                //    //    stream.Position = 100;
                //    //    // Assuming data is the data you want to write to the file
                //    //    stream.Write(daBytes, 0, daBytes.Length);
                //    //}
                //}
            
                double time = player.controls.currentPosition; 
                //return always 0 for you, because you pause first and after get the value
                player.controls.play();
                Thread.Yield();
                while (player.playState == WMPLib.WMPPlayState.wmppsTransitioning)
                {
                    Application.DoEvents();
                    Thread.Yield();
                }
                int duration = Convert.ToInt32(player.currentMedia.duration * 1000);
                Thread.Sleep(duration);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"  + ex.Message);
            }
        
        }

        private void ProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            //progressBar.Value = e.ProgressPercentage;
        }

        private void Completed(object sender, AsyncCompletedEventArgs e)
        {
            var file = (byte[]) e.UserState;
            MessageBox.Show("Download completed!");
        }
    }
    public class thongtin_ketnoi
    {
        public string stringconnectSQL { get; set; }
        public string cosolamviec { get; set; }
    }

    public class Noidung
    {
        public string noidung { get; set; }
    }


    public class ResponseData
    {
        public bool IsSuccess { get; set; }
        public string Messge { get; set; }
        public object data { get; set; }
    }

    public class FileDetail
    {

        // Properties
        public byte[] fileByte { get; set; }
        public string fileName { get; set; }
    }
}