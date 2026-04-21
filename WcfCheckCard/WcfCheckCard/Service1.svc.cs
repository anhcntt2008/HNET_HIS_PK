using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace WcfCheckCard
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class Service1 : IService1
    {
        public string GetData(int value)
        {
            return string.Format("You entered: {0}", value);
        }


        public string CheckCardThongTuyen(string maThe, string hoTen, string ngaySinh, short gioiTinh,
            string maCskcb, string ngayBd, string ngayKt, string userName, string passWord)
        {
            try
            {
                string messge = "";
                string maloi = "";
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://egw.baohiemxahoi.gov.vn/");
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    string username = userName;
                    string password = CreateMd5(passWord);
                    // HTTP POST
                    var input = new ApiToken {username = username, password = password};
                    var values = new Dictionary<string, string>
                    {
                        {"username", username},
                        {"password", password}
                    };
                    var content = new FormUrlEncodedContent(values);
                    HttpResponseMessage response = client.PostAsync("api/token/take", content).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        KQPhienLamViec plv = response.Content.ReadAsAsync<KQPhienLamViec>().Result;
                        ApiKey key = plv.APIKey;
                        using (var clientPush = new HttpClient())
                        {
                            clientPush.BaseAddress = new Uri("http://egw.baohiemxahoi.gov.vn/");
                            clientPush.DefaultRequestHeaders.Accept.Clear();
                            clientPush.DefaultRequestHeaders.Accept.Add(
                                new MediaTypeWithQualityHeaderValue("application/json"));

                            //HTTP POST 
                            string data2 = string.Format("token={0}&id_token={1}&username={2}&password={3}",
                                key.access_token, key.id_token, username, password);
                            HttpResponseMessage response2 = clientPush.PostAsJsonAsync("api/egw/nhanLichSuKCB?" + data2,
                                new ApiTheBHYT
                                {
                                    maThe = maThe,
                                    hoTen = hoTen,
                                    ngaySinh = ngaySinh,
                                    gioiTinh = gioiTinh,
                                    maCSKCB = maCskcb,
                                    ngayBD = ngayBd,
                                    ngayKT = ngayKt,
                                }).Result;
                            if (response2.IsSuccessStatusCode)
                            {
                                string result = response2.Content.ReadAsStringAsync().Result;
                                try
                                {
                                    var kqua = JsonConvert.DeserializeObject<KQNhanLichSuKCB>(result);

                                    switch (kqua.maKetQua)
                                    {
                                        case "00":
                                            messge = @"Thông tin thẻ chính xác!";
                                            maloi = kqua.maKetQua;
                                            break;
                                        case "01":
                                            messge = @"Thẻ hết giá trị sử dụng!";
                                            maloi = kqua.maKetQua;
                                            break;
                                        case "02":
                                            messge = @"Khám chữa bệnh khi chưa đến hạn!";
                                            maloi = kqua.maKetQua;
                                            break;
                                        case "03":
                                            messge = @"Hết hạn thẻ khi chưa ra viện!";
                                            maloi = kqua.maKetQua;
                                            break;
                                        case "04":
                                            messge = @"Thẻ có giá trị khi đang nằm viện!";
                                            maloi = kqua.maKetQua;
                                            break;
                                        case "05":
                                            messge = @"Mã thẻ không có trong dữ liệu thẻ!";
                                            maloi = kqua.maKetQua;
                                            break;
                                        case "06":
                                            messge = @"Thẻ sai họ tên!";
                                            maloi = kqua.maKetQua;
                                            break;
                                        case "07":
                                            messge = @"Thẻ sai ngày sinh!";
                                            maloi = kqua.maKetQua;
                                            break;
                                        case "08":
                                            messge = @"Thẻ sai giới tính";
                                            maloi = kqua.maKetQua;
                                            break;
                                        case "09":
                                            messge = @"Thẻ sai nơi đăng ký KCB ban đầu!";
                                            maloi = kqua.maKetQua;
                                            break;
                                        case "401":
                                            messge = @"Lỗi không xác thực!";
                                            maloi = kqua.maKetQua;
                                            break;
                                        case "500":
                                            messge = @"An unexpectec error occurred";
                                            maloi = kqua.maKetQua;
                                            break;
                                        default:
                                            messge = @"Mã thẻ không có trong dữ liệu thẻ!";
                                            maloi = kqua.maKetQua;
                                            break;
                                    }
                                    var data = new
                                    {
                                        messge,
                                        maloi
                                    };
                                    return JsonConvert.SerializeObject(data);
                                }
                                catch (Exception ex)
                                {
                                    var data = new
                                    {
                                        messge = ex.ToString(),
                                        maloi = "ERROR"
                                    };
                                    return JsonConvert.SerializeObject(data);

                                    //  throw;
                                }
                                finally
                                {
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                var data = new
                {
                    messge = ex.ToString(),
                    maloi = "ERROR"
                };
                return JsonConvert.SerializeObject(data);
            }
            var loichung = new
            {
                messge = "fsljgdkhsdgslj",
                maloi = "ERROR"
            };
            return JsonConvert.SerializeObject(loichung);
        }

        private static string CreateMd5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                var sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }
    }
}