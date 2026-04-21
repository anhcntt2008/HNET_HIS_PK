using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.API.Binding
{
    public  class CheckCard_BHYT
    {
        //private LichSuKCBClient _lichSuKcbClient;
        private readonly Logger _log;

        public CheckCard_BHYT()
        {
            _log = LogManager.GetLogger("CheckTheBH");
            _log.Trace("Load URL CHECKBHXH = " + globalVariables.BhxhWebPath);
            if (string.IsNullOrEmpty(globalVariables.BhxhWebPath))
            {
                var objWebPath = new Select().From(SysWebServicePath.Schema)
                  .Where(SysWebServicePath.Columns.WebPathCode)
                  .IsEqualTo(globalVariables.BhxhWebCode).ExecuteSingle<SysWebServicePath>();
                if (objWebPath != null)
                    globalVariables.BhxhWebPath = objWebPath.WebPathName;
            }
            //log = LogManager.GetLogger("CheckCard_BHYT");
        }

        public string kiemtra_thongtin_bhyt(TheBHYT objApiTheBhyt, ref KQLichSuKCB objLichSuKcbbs,ref bool ketqua,string guiIDCheckthe)
        {
            try
            {
                //KQLichSuKCB objLichSuKcb;
                string url = globalVariables.BhxhWebPath;
                string apiLink = url + "/api/BHXH/KiemTraTheBHYT";
                const string contentType = "application/json";
                const string meThod = "POST";
                string stringData = JsonConvert.SerializeObject(objApiTheBhyt);
                string result = CreateRequest.WebRequest(apiLink, stringData, "", meThod, contentType);
                _log.Trace(result);
                //_log.Trace("result: " + result);
                if (!string.IsNullOrEmpty(result))
                {
                    objLichSuKcbbs = JsonConvert.DeserializeObject<KQLichSuKCB>(result);
                    KcbThongtinCheckthe objCheckthe = new KcbThongtinCheckthe();
                    objCheckthe.ThongTin = string.Format("{0}|{1}|{2}|{3}|{4}", objLichSuKcbbs.maKetQua, objApiTheBhyt.maThe, objApiTheBhyt.hoTen, objApiTheBhyt.ngaySinh, objApiTheBhyt.loai);
                    objCheckthe.Loai = objApiTheBhyt.loai;
                    objCheckthe.Ketqua = result;
                    objCheckthe.NgayCheck = globalVariables.SysDate;
                    objCheckthe.NguoiCheck = globalVariables.UserName;
                    objCheckthe.GuiIDCheckthe = guiIDCheckthe;
                    objCheckthe.IsNew = true; 
                    objCheckthe.Save();
                }
                if (objLichSuKcbbs == null)
                {
                    return "Dữ liệu cổng đang lỗi";
                }
                if (objLichSuKcbbs.maKetQua != "000" && objLichSuKcbbs.maKetQua != "001" && objLichSuKcbbs.maKetQua != "002" &&
                    objLichSuKcbbs.maKetQua != "003" && objLichSuKcbbs.maKetQua != "004")
                { 
                    ketqua = false;
                }
                else
                {
                    ketqua = true;
                }
                if (!string.IsNullOrEmpty(objLichSuKcbbs.ghiChu))
                {
                    _log.Trace("ghi chu: " + objLichSuKcbbs.ghiChu);
                    return objLichSuKcbbs.ghiChu;
                }
                else
                {
                    return "Không có dữ liệu trả về";
                }  
               

            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return ex.Message;
            }
        }
        //public KQNhanLichSuKCBBS CheckCard366(ApiTheBHYT objApiTheBhyt)
        //{
        //    KQNhanLichSuKCBBS objLichSuKcb = _lichSuKcbClient.KiemTraTheBh_366(objApiTheBhyt);
        //    return objLichSuKcb;
        //}
        //public KQNhanLichSuKCBBS CheckCard595(ApiTheBHYT objApiTheBhyt)
        //{
        //    KQNhanLichSuKCBBS objLichSuKcb = _lichSuKcbClient.KiemTraTheBh_366(objApiTheBhyt);
        //    return objLichSuKcb;
        //}
    }




    public class CreateRequest
    {
        private static NLog.Logger _log;
        public static string WebRequest(string pzUrl, string pzData, string pzAuthorization, string pzMethod, string pzContentType)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "WebRequest"));
                _log.Trace(pzUrl);
                var httpWebRequest = (HttpWebRequest)System.Net.WebRequest.Create(pzUrl);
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
                _log.Trace(result);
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
    }
    public class KQLichSuKCB
    {
        public string maKetQua { get; set; }
        public string ghiChu { get; set; }
        public string maThe { get; set; }
        public string hoTen { get; set; }
        public string ngaySinh { get; set; }
        public string gioiTinh { get; set; }
        public string diaChi { get; set; }
        public string maDKBD { get; set; }
        public string cqBHXH { get; set; }
        public string gtTheTu { get; set; }
        public string gtTheDen { get; set; }
        public string maKV { get; set; }
        public string ngayDu5Nam { get; set; }
        public string maSoBHXH { get; set; }
        public string maTheCu { get; set; }
        public string maTheMoi { get; set; }
        public string maDKBDMoi { get; set; }
        public string tenDKBDMoi { get; set; }  
        public string gtTheTuMoi { get; set; }
        public string gtTheDenMoi { get; set; } 

        public List<LichSuKCB2018> dsLichSuKCB2018 { get; set; }
        public List<LichSuKT2018> dsLichSuKT2018 { get; set; }
    }
    public class LichSuKCB2018
    {
        public long maHoSo { get; set; }
        public string maCSKCB { get; set; }
        public string ngayVao { get; set; }
        public string ngayRa { get; set; }
        public string tenBenh { get; set; }
        public string tinhTrang { get; set; }
        public string kqDieuTri { get; set; }
        public string lyDoVV { get; set; }
    }
    public class LichSuKT2018
    {
        public string userKT { get; set; }
        public string thoiGianKT { get; set; }
        public string thongBao { get; set; }
        public string maLoi { get; set; }
    }
    public class TheBHYT
    {
        [DataMember]
        public string maThe { get; set; }

        [DataMember]
        public string hoTen { get; set; }

        [DataMember]
        public string ngaySinh { get; set; }
        [DataMember]
        public string loai { get; set; }

    }
}
