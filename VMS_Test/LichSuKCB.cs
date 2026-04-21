using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BHXH_CheckThe;
using BHXH_CheckThe.Model;
using Newtonsoft.Json;
using NLog;
using NLog.Config;
using NLog.Targets;

namespace VMS_Test
{
    public partial class LichSuKCB : Form
    {
     
         private Logger _log;
        private string url = string.Empty;
        private string username = "";
        string password = "";
        public LichSuKCB()
        {
            LogConfig();
            _log = LogManager.GetLogger("CheckThe");
             url = DbUtil.getURL();
            username = ""; // DbUtil.getUserName();
            password = ""; // TienIch.CreateMd5(DbUtil.getPassword());
        }
        private bool KiemTraMangInternet()
        {
            try
            {
                _log.Trace("url kiểm tra cổng:{0}", "egw.baohiemxahoi.gov.vn");
                Ping pingrequest = new Ping();
                PingReply reply = pingrequest.Send("egw.baohiemxahoi.gov.vn", 100);
                _log.Trace("url:{0}", url);
                if (reply != null && (reply.Status == IPStatus.Success))
                {
                    return true;
                }

            }
            catch (Exception)
            {
                return false;
            }
            return false;
        }
        /// <summary>
        /// hàm khở tạo thông tin 
        /// </summary>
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

        private KQPhienLamViec GetTokenKey()
        {
            KQPhienLamViec plv = new KQPhienLamViec();
            using (var httpClientToken = new HttpClient())
            {
                username = "27025_BV";
                password = "khtc2014";
                _log.Trace(url);
                httpClientToken.BaseAddress = new Uri(url);
                httpClientToken.DefaultRequestHeaders.Accept.Clear();
                httpClientToken.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                // HTTP POST
                var input = new ApiToken {username = username, password = password};
                var values = new Dictionary<string, string>
                {
                    {"username", username},
                    {"password", password}
                };
               
                var content = new FormUrlEncodedContent(values);
                HttpResponseMessage response = httpClientToken.PostAsync("api/token/take", content).Result;
                if (response.IsSuccessStatusCode)
                {
                    plv = response.Content.ReadAsAsync<KQPhienLamViec>().Result;
                    var key = plv.APIKey;
                    _log.Trace("username:{0}", username);
                    _log.Trace("Mật khẩu:{0}", password);
                    _log.Trace("Nhận đc token key:{0}", key.id_token);
                    _log.Trace("mã nhận đc yêu cầu token:{0}", plv.maKetQua);
                }
            }
            return plv;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                ApiTheBHYT theBhyt = new ApiTheBHYT();
                theBhyt.maThe = "DN4010114138504";
                theBhyt.hoTen = "PHẠM NGỌC ÁNH";
                theBhyt.ngaySinh = "1989";

                KQNhanLichSuKCBBS objKqNhanLichSuKcb2018 = new KQNhanLichSuKCBBS();

                KQPhienLamViec objPhienLamViec = GetTokenKey();
                var key = objPhienLamViec.APIKey;
                _log.Trace("Kiểm tra thẻ BH :{0} của bệnh nhân:{1} với năm sinh :{2}, giới tính:{3}", theBhyt.maThe,
                    theBhyt.hoTen, theBhyt.ngaySinh, theBhyt.gioiTinh);
                _log.Trace("Với mã KCBBD:{0}", theBhyt.maCSKCB);
                _log.Trace("Hạn thẻ từ:{0} đến:{1}", theBhyt.ngayBD, theBhyt.ngayKT);
                using (var clientRequest = new HttpClient())
                {
                    clientRequest.BaseAddress = new Uri(url);
                    clientRequest.DefaultRequestHeaders.Accept.Clear();
                    clientRequest.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    string urlTokenKey = string.Format("token={0}&id_token={1}&username={2}&password={3}", key.access_token, key.id_token, username, password);
                    _log.Trace("Đường dẫn :{0}", urlTokenKey);
                    HttpResponseMessage httpResponseMessage = clientRequest.PostAsJsonAsync("api/egw/NhanLichSuKCB2018?" + urlTokenKey,
                        new ApiTheBHYT
                        {
                            maThe = theBhyt.maThe,
                            hoTen = theBhyt.hoTen,
                            ngaySinh = theBhyt.ngaySinh,
                        }).Result;
                    _log.Trace(httpResponseMessage.IsSuccessStatusCode);
                    if (httpResponseMessage.IsSuccessStatusCode)
                    {
                        string result = httpResponseMessage.Content.ReadAsStringAsync().Result;
                        try
                        {
                            objKqNhanLichSuKcb2018 = (KQNhanLichSuKCBBS)JsonConvert.DeserializeObject<KQNhanLichSuKCBBS>(result);
                            _log.Trace("Mã kết quả trả về: {0}", objKqNhanLichSuKcb2018.maKetQua);
                            if (UtilMessage366.ExistsResponseCodeMember366(objKqNhanLichSuKcb2018.maKetQua))
                            {
                                objKqNhanLichSuKcb2018.maloi = objKqNhanLichSuKcb2018.maKetQua;
                                objKqNhanLichSuKcb2018.maKetQua = UtilMessage366.Member366[objKqNhanLichSuKcb2018.maKetQua];
                                objKqNhanLichSuKcb2018.dsLichSuKCB2018 = objKqNhanLichSuKcb2018.dsLichSuKCB2018;
                                KQChiTietThe objChiTietThe = (KQChiTietThe)JsonConvert.DeserializeObject<KQChiTietThe>(result);
                                objKqNhanLichSuKcb2018.ghiChu = objChiTietThe.ghiChu;
                                objKqNhanLichSuKcb2018.maThe = objKqNhanLichSuKcb2018.maThe;
                                objKqNhanLichSuKcb2018.hoTen = objChiTietThe.hoTen;
                                objKqNhanLichSuKcb2018.gioiTinh = objChiTietThe.gioiTinh;
                                objKqNhanLichSuKcb2018.ngaySinh = objChiTietThe.ngaySinh;
                                objKqNhanLichSuKcb2018.diaChi = objChiTietThe.diaChi;
                                objKqNhanLichSuKcb2018.maDKBD = objChiTietThe.maDKBD;
                                objKqNhanLichSuKcb2018.cqBHXH = objChiTietThe.cqBHXH;
                                objKqNhanLichSuKcb2018.gtTheTu = objChiTietThe.gtTheTu;
                                objKqNhanLichSuKcb2018.gtTheDen = objChiTietThe.gtTheDen;
                                objKqNhanLichSuKcb2018.maKV = objChiTietThe.maKV;
                                objKqNhanLichSuKcb2018.ngayDu5Nam = objChiTietThe.ngayDu5Nam;
                                objKqNhanLichSuKcb2018.maSoBHXH = objChiTietThe.maSoBHXH;
                                objKqNhanLichSuKcb2018.maTheCu = objChiTietThe.maTheCu;
                                objKqNhanLichSuKcb2018.maTheMoi = objChiTietThe.maTheMoi;
                                objKqNhanLichSuKcb2018.gtTheTuMoi = objChiTietThe.gtTheTuMoi;
                                objKqNhanLichSuKcb2018.gtTheDenMoi = objChiTietThe.gtTheDenMoi;
                            }
                            else
                            {
                                objKqNhanLichSuKcb2018.maloi = objKqNhanLichSuKcb2018.maKetQua;
                                objKqNhanLichSuKcb2018.maKetQua = "Không tồn tại mã lỗi trong quyết 917/ 3815";
                                objKqNhanLichSuKcb2018.dsLichSuKCB2018 = objKqNhanLichSuKcb2018.dsLichSuKCB2018;
                            }

                        }
                        catch (Exception ex)
                        {
                            _log.Error("lỗi trong quá trình check thẻ bảo hiểm:{0}", ex.Message);
                        }

                    }
                    _log.Trace("Kết thúc kiểm tra thẻ bảo hiểm");
                }


            }
            catch (Exception exception)
            {
                _log.Error("lỗi trong quá trình check the:{0}", exception.Message);
            }
        }
    }
}
