using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Windows.Forms;
using NLog;
using VMS.API.Binding.Class;
using VMS.Viettel.Pharmacy.Model;
using chi_tiet = VMS.API.Binding.Pharmacy.chi_tiet;
using phieu_nhap = VMS.API.Binding.Pharmacy.phieu_nhap;
using RequestMethod = VMS.API.Binding.Pharmacy.RequestMethod;

namespace VMS_Test
{
    public partial class Form1 : Form
    {
        private string url = "http://daotao.duocquocgia.com.vn/";
        public Form1()
        {
            InitializeComponent();
              _log = LogManager.GetCurrentClassLogger();
        }
        private bool GetTokenKey(ref string maketqua, ref string token)
        {
            try
            {
                KQTokenKey plv = new KQTokenKey();
                using (var httpClientToken = new HttpClient())
                {

                    _log.Trace(url);

                    httpClientToken.BaseAddress = new Uri(url);
                    httpClientToken.DefaultRequestHeaders.Accept.Clear();
                    httpClientToken.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    // HTTP POST
                    var input = new DangNhap { username = username, password = password };
                    var values = new Dictionary<string, string>
                {
                    {"username", username},
                    {"password", password}
                };

                    var content = new FormUrlEncodedContent(values);
                    HttpResponseMessage response = httpClientToken.PostAsync("api/tai_khoan/dang_nhap", content).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        plv = response.Content.ReadAsAsync<KQTokenKey>().Result;
                        var key = plv.APIKey;
                        _log.Trace("username:{0}", username);
                        _log.Trace("Mật khẩu:{0}", password);
                        _log.Trace("Nhận đc token key:{0}", key.token);
                        _log.Trace("mã nhận đc yêu cầu token:{0}", plv.maKetQua);
                        maketqua = plv.maKetQua;
                        token = key.token;
                        return true;
                    }
                    else
                    {
                        _log.Trace("Tên đăng nhập hoặc mật khẩu không đúng");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Trace(ex);
                return false;
            }

        }
        private string username = "bnh1738_admin";
        string password = "123456a"; 

         private Logger _log;
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string maketqua = "";
                string token = "";
                GetTokenKey(ref maketqua, ref token);
                //KQTokenKey plv = new KQTokenKey();
                //using (var httpClientToken = new HttpClient())
                //{
                //    var values = new Dictionary<string, string>
                //    {
                //        {"usr", username},
                //        {"pwd", password}
                //    };

                ////var content = new FormUrlEncodedContent(values);
                //List<chi_tiet> listchitiet = new List<chi_tiet>();
                //chi_tiet objChiTiet = new chi_tiet();
                //objChiTiet.ma_thuoc = "nt.sezink";
                //objChiTiet.ten_thuoc = "Sezinkid MV";
                //objChiTiet.so_lo = "L00192";
                //objChiTiet.ngay_san_xuat = "20190101";
                //objChiTiet.han_dung = "20210101";
                //objChiTiet.so_dklh = "25129/2016/ATTP";
                //objChiTiet.so_luong = 10;
                //objChiTiet.don_gia = 7000;
                //objChiTiet.don_vi_tinh = "Ống";
                //listchitiet.Add(objChiTiet);

                //phieu_nhap objPhieuNhap = new phieu_nhap();
                //objPhieuNhap.ma_phieu = "1";
                //objPhieuNhap.ma_co_so = "1";
                //objPhieuNhap.ngay_nhap = "1";
                //objPhieuNhap.loai_phieu_nhap = 1;
                //objPhieuNhap.ghi_chu = "1";
                //objPhieuNhap.ten_co_so_cung_cap = "1";
                //objPhieuNhap.ObjChiTiet = listchitiet;
                //var content = JsonConvert.SerializeObject(objPhieuNhap);
                //_log.Trace(content);
                //_log.Trace(url);

                //httpClientToken.BaseAddress = new Uri(url);
                //httpClientToken.DefaultRequestHeaders.Accept.Clear();
                //httpClientToken.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                //// HTTP POST
                //var input = new DangNhap { username = username, password = password };

                ////var content = new FormUrlEncodedContent(values);
                //HttpResponseMessage response = httpClientToken.PostAsync("api/tai_khoan/dang_nhap", content).Result;
                //if (response.IsSuccessStatusCode)
                //{
                //    plv = response.Content.ReadAsAsync<KQTokenKey>().Result;
                //    var key = plv.APIKey;
                //    _log.Trace("username:{0}", username);
                //    _log.Trace("Mật khẩu:{0}", password);
                //    _log.Trace("Nhận đc token key:{0}", key.token);
                //    _log.Trace("mã nhận đc yêu cầu token:{0}", plv.maKetQua);
                //}
                //else
                //{
                //    _log.Trace("Tên đăng nhập hoặc mật khẩu không đúng");
                //}
            //}
            }
            catch (Exception ex)
            {
                _log.Trace(ex);
            } 
        //    phieu_nhap objPhieuNhap = new phieu_nhap();
        //    new PharmacyBus().lienthong_phieunhap("", RequestMethod.POST, objPhieuNhap);
        }
    }
}
