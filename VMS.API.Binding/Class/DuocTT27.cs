using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.API.Binding.Class
{
    public class DuocTT27
    {
        private readonly Logger _log;
        public DuocTT27()
        {
            _log = LogManager.GetLogger("DuocTT27");
            _log.Trace("Load URL TT27 = " + globalVariables.PharmacyWebPath);
            if (globalVariables.PharmacyWebPath == "")
            {
                var objServicePathpharmacy = new Select().From(SysWebServicePath.Schema)
                  .Where(SysWebServicePath.Columns.WebPathCode) // globalVariables.PharmacyWebCode = "PHARMACY";
                  .IsEqualTo(globalVariables.PharmacyWebCode).ExecuteSingle<SysWebServicePath>();
                if (objServicePathpharmacy != null)
                    globalVariables.PharmacyWebPath = objServicePathpharmacy.WebPathName;
            }

        }

        public string ThemBacSy(string ma_lienthong_bacsy, ref bool ketqua, ref  string messga)
        {
            ketqua = false;
            messga = "";
            try
            {
                string url = globalVariables.PharmacyWebPath;
                string apiLink = url + "/api/DTQG/ThemBacSy";
                const string contentType = "application/json";
                const string meThod = "POST"; 
                Thongtinbacsy objThongtinbacsy = new Thongtinbacsy();
                objThongtinbacsy.ma_lien_thong_bac_si = ma_lienthong_bacsy;
                string thongtin = JsonConvert.SerializeObject(objThongtinbacsy);
                string result = CreateRequest.WebRequest(apiLink, thongtin, "", meThod, contentType);
                _log.Trace(result);
                if (!string.IsNullOrEmpty(result))
                {
                    var objResponse = JsonConvert.DeserializeObject<ResponseData>(result);
                    if (objResponse != null)
                    {
                        if (objResponse.IsSuccess)
                        {
                            ketqua = true;
                            messga = objResponse.Messge;
                            return result;
                        }
                        else
                        {
                            ketqua = false;
                            messga = objResponse.Messge;
                            return result;
                        }

                    }
                    else
                    {
                        ketqua = false;
                        messga = result;
                        return result;
                    }
                }
                return messga;
            }
            catch (Exception ex)
            {
                ketqua = false;
                _log.Trace(ex.Message);
                return ex.Message;
            }
        }
        public string Guidonthuoc(string thongtin, ref bool ketqua, ref  string messga, ref string _result)
        {
            ketqua = false;
            messga = "";
            try
            {
                string url = globalVariables.PharmacyWebPath;
                string apiLink = url + "/api/DTQG/GuiDonThuoc";
                const string contentType = "application/json";
                const string meThod = "POST";
                string result = CreateRequest.WebRequest(apiLink, thongtin, "", meThod, contentType);
                _log.Trace(result);
                _result = result;
                if (!string.IsNullOrEmpty(result))
                {
                    var objResponse = JsonConvert.DeserializeObject<ResponseData>(result);
                    if (objResponse != null)
                    {
                        if (objResponse.IsSuccess)
                        {
                            ketqua = true;
                            messga = objResponse.Messge;
                            return result;
                        }
                        else
                        {
                            ketqua = false;
                            messga = objResponse.Messge;
                            return result;
                        }

                    }
                    else
                    {
                        ketqua = false;
                        messga = result;
                        return result;
                    }
                }
                return messga;
            }
            catch (Exception ex)
            {
                ketqua = false;
                _log.Trace(ex.Message);
                return ex.Message;
            }
        }


        public string LayThongTinDonThuoc(string ma_don_thuoc)
        {
            return "";
        }

        public string CapnhapSoluongBan(string thongtin, ref bool ketqua, ref  string messga, ref string _result)
        {
            ketqua = false;
            messga = "";
            try
            {
                string url = globalVariables.PharmacyWebPath;
                string apiLink = url + "/api/DTQG/CapnhapSoluongBan";
                const string contentType = "application/json";
                const string meThod = "POST";
                _log.Trace("apiLink: " + apiLink);
                _log.Trace("sDataRequest: " + thongtin);
                string result = CreateRequest.WebRequest(apiLink, thongtin, "", meThod, contentType);
                _log.Trace(result);
                _result = result;
                if (!string.IsNullOrEmpty(result))
                {
                    var objResponse = JsonConvert.DeserializeObject<ResponseData>(result);
                    if (objResponse != null)
                    {
                        if (objResponse.IsSuccess)
                        {
                            ketqua = true;
                            messga = objResponse.Messge;
                            return result;
                        }
                        else
                        {
                            ketqua = false;
                            messga = objResponse.Messge;
                            return result;
                        }

                    }
                    else
                    {
                        ketqua = false;
                        messga = result;
                        return result;
                    }
                }
                return messga;
            }
            catch (Exception ex)
            {
                ketqua = false;
                _log.Trace(ex.Message);
                return ex.Message;
            }
        }
    
    
    }

    
public class ResponseDonThuoc
{
public string ma_don_thuoc { get; set; }
public string ho_ten_benh_nhan { get; set; }
public string ngay_sinh_benh_nhan { get; set; }
public string thong_tin_nguoi_giam_ho { get; set; }
public string loai_don_thuoc { get; set; }
public string hinh_thuc_dieu_tri { get; set; }
public string dia_chi { get; set; }
public string gioi_tinh { get; set; }
public string can_nang { get; set; }
public string ma_so_the_bao_hiem_y_te { get; set; }
public string ma_dinh_danh_y_te { get; set; }
public List<Thong_Tin_Don_Thuoc>  thong_tin_don_thuoc { get; set; }
public List<Chan_Doan> chan_doan { get; set; }
public string luu_y { get; set; }
public string loi_dan { get; set; }
public string ten_bac_si { get; set; }
public string ten_co_so_kham_chua_benh { get; set; }
public string ma_bao_hiem_co_so_kham_chua_benh { get; set; }
public string so_dien_thoai_co_so_kham_chua_benh { get; set; }
public string so_dien_thoai_nguoi_kham_benh { get; set; }
public int don_cap_phat_thuoc { get; set; }
public string ngay_gio_ke_don { get; set; }
}

public class Thong_Tin_Don_Thuoc
{
public string ma_thuoc { get; set; }
public string biet_duoc { get; set; }
public string ten_thuoc { get; set; }
public string don_vi_tinh { get; set; }
public string so_luong { get; set; }
public string cach_dung { get; set; }
public int id { get; set; }
}

public class Chan_Doan
{
public string ma_chan_doan { get; set; }
public string ten_chan_doan { get; set; }
public string ket_luan { get; set; }
}

    public class capnhatsoluongban
    {
        public string ma_don_thuoc { get; set; }
        public List<thongTinDonThuoc> thong_tin_thuoc { get; set; }
        public string ma_dinh_danh_co_so_cung_ung_thuoc { get; set; }
        public string ten_co_so_cung_ung_thuoc { get; set; }
        public string so_dien_thoai_co_so_cung_ung_thuoc { get; set; }
        public string dia_chi_co_so_cung_ung_thuoc { get; set; }
        public string ma_hoa_don { get; set; }
    }
    public class thongTinDonThuoc
    {
        public string ma_thuoc { get; set; }
        public string biet_duoc { get; set; }
        public string ten_thuoc { get; set; }
        public string don_vi_tinh { get; set; }
        public string so_luong { get; set; }
        public string cach_dung { get; set; }
    }

    public class ResponseData
    {
        public bool IsSuccess { get; set; }
        public string Messge { get; set; }
        public object data { get; set; }
    }
    
public class Thongtinbacsy
{
public string ma_lien_thong_bac_si { get; set; }
}


    public class Response
    {
        public string Message { get; set; }

        public bool Success { get; set; }

        public string ErrorMessage { get; set; }
    }

    public class GuiDonThuocResponse
    {
        public string success { get; set; }
        public string checksum { get; set; }
        public object error { get; set; }
        public class Error
        {
            public List<string> loai_don_thuoc { get; set; }
            public List<string> ma_don_thuoc { get; set; }

        }
    }
}
