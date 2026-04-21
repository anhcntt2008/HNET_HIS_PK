using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Text;
using Newtonsoft.Json;
using NLog;
using NLog.Config;
using NLog.Targets;

namespace VMS.BHYT.WCF
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class CheckThongTuyen : ICheckThongTuyen
    {
        public CheckThongTuyen()
        {
            LogConfig();
            _log = LogManager.GetLogger("CheckThongTuyen");
        }
        private readonly Logger _log;
        private readonly string _url = string.Empty;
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
                config.AddTarget("file", fileTarget);
                config.LoggingRules.Add(new LoggingRule("*", LogLevel.Trace, fileTarget));
                LogManager.Configuration = config;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
     
        private bool KiemTraMangInternet(string url)
        {
            try
            {
                _log.Trace("url kiểm tra cổng:{0}", url);
                Ping pingrequest = new Ping();
                PingReply reply = pingrequest.Send(url, 100);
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
        private KQTokenKey GetTokenKey(string userName, string passWord)
        {
            var plv = new KQTokenKey();
            using (var httpClientToken = new HttpClient())
            {

                _log.Trace(_url);
                httpClientToken.BaseAddress = new Uri(_url);
                httpClientToken.DefaultRequestHeaders.Accept.Clear();
                httpClientToken.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                // HTTP POST
                var input = new ApiToken { username = userName, password = passWord };
                var values = new Dictionary<string, string>
                {
                    {"username", userName},
                    {"password", passWord}
                };

                var content = new FormUrlEncodedContent(values);
                HttpResponseMessage response = httpClientToken.PostAsync("api/token/take", content).Result;
                if (response.IsSuccessStatusCode)
                {
                    plv = response.Content.ReadAsAsync<KQTokenKey>().Result;
                    var key = plv.APIKey;
                    _log.Trace("username:{0}", userName);
                    _log.Trace("Mật khẩu:{0}", passWord);
                    _log.Trace("Nhận đc token key:{0}", key.id_token);
                    _log.Trace("mã nhận đc yêu cầu token:{0}", plv.maKetQua);
                }
            }
            return plv;
        }
        public KQNhanLichSuKCB KiemtraTheBhyt(ApiTheBHYT objTheBhyt, string userName, string passWord, string url)
        {
            var objKqNhanLichSuKcb = new KQNhanLichSuKCB();
            if (!KiemTraMangInternet(url))
            {
                objKqNhanLichSuKcb.maKetQua = "Máy chủ kiểm tra không có kết nối InterNet\n yêu cầu có mạng online mới thực hiện check thẻ";
            }
            else
            {
                try
                {

                    KQTokenKey objTokenKey = GetTokenKey(userName, passWord);
                    var key = objTokenKey.APIKey;
                    _log.Trace("Kiểm tra thẻ BH :{0} của bệnh nhân:{1} với năm sinh :{2}, giới tính:{3}", objTheBhyt.maThe, objTheBhyt.hoTen, objTheBhyt.ngaySinh, objTheBhyt.gioiTinh);
                    _log.Trace("Với mã KCBBD:{0}", objTheBhyt.maCSKCB);
                    _log.Trace("Hạn thẻ từ:{0} đến:{1}", objTheBhyt.ngayBD, objTheBhyt.ngayKT);
                    using (var clientRequest = new HttpClient())
                    {
                        clientRequest.BaseAddress = new Uri(_url);
                        clientRequest.DefaultRequestHeaders.Accept.Clear();
                        clientRequest.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        //HTTP POST 
                        string urlTokenKey = string.Format("token={0}&id_token={1}&username={2}&password={3}", key.access_token, key.id_token, userName, passWord);
                        _log.Trace("Đường dẫn :{0}", urlTokenKey);
                        // HttpResponseMessage httpResponseMessage = clientRequest.PostAsJsonAsync("api/egw/nhanLichSuKCB?" + urlTokenKey,
                        HttpResponseMessage httpResponseMessage = clientRequest.PostAsJsonAsync("api/egw/KQNhanLichSuKCB595?" + urlTokenKey,
                            new ApiTheBHYT
                            {
                                maThe = objTheBhyt.maThe,
                                hoTen = objTheBhyt.hoTen,
                                ngaySinh = objTheBhyt.ngaySinh,
                                gioiTinh = objTheBhyt.gioiTinh,
                                maCSKCB = objTheBhyt.maCSKCB,
                                ngayBD = objTheBhyt.ngayBD,
                                ngayKT = objTheBhyt.ngayKT,
                            }).Result;
                        if (httpResponseMessage.IsSuccessStatusCode)
                        {
                            string result = httpResponseMessage.Content.ReadAsStringAsync().Result;
                            try
                            {
                                objKqNhanLichSuKcb = (KQNhanLichSuKCB)JsonConvert.DeserializeObject<KQNhanLichSuKCB>(result);
                                _log.Trace("Mã kết quả trả về: {0}", objKqNhanLichSuKcb.maKetQua);
                                // if (UtilMessage.ExistsResponseCode1900(objKqNhanLichSuKcb.maKetQua))
                                if (UtilMessage595.ExistsResponseCodeMember595(objKqNhanLichSuKcb.maKetQua))
                                {
                                    objKqNhanLichSuKcb.maloi = objKqNhanLichSuKcb.maKetQua;
                                    objKqNhanLichSuKcb.maKetQua = UtilMessage595.Member595[objKqNhanLichSuKcb.maKetQua];
                                    objKqNhanLichSuKcb.dsLichSuKCB = objKqNhanLichSuKcb.dsLichSuKCB;
                                    //Tra ve thong tin dung cua the bhyt 
                                    objKqNhanLichSuKcb.ObjKqChiTietThe = JsonConvert.DeserializeObject<KQChiTietThe>(result);

                                }
                                else
                                {
                                    objKqNhanLichSuKcb.maloi = objKqNhanLichSuKcb.maKetQua;
                                    objKqNhanLichSuKcb.maKetQua = "Không tồn tại mã lỗi trong quyết 917/ 3815";
                                    objKqNhanLichSuKcb.dsLichSuKCB = objKqNhanLichSuKcb.dsLichSuKCB;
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


            return objKqNhanLichSuKcb;
        }
    }
}
