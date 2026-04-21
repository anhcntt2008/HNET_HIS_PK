using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using NLog;
using NLog.Config;
using NLog.Targets;
using VMS.Viettel.Pharmacy.Model;
using Newtonsoft.Json;

namespace VMS.Viettel.Pharmacy
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "NghiomMau" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select NghiomMau.svc or NghiomMau.svc.cs at the Solution Explorer and start debugging.
    public class Pharmacy : IPharmacy
    {
        private string url = string.Empty;
        private string username = "";
        string password = "";
     
        private Logger _log;
        private Pharmacy()
        {
            LogConfig();
            _log = LogManager.GetCurrentClassLogger();
            url = ConfigurationManager.AppSettings["URL"];
            username = ConfigurationManager.AppSettings["UserName"];
            password = ConfigurationManager.AppSettings["Password"];
            url = "https://duocquocgia.com.vn/";
            //url = "https://egw.baohiemxahoi.gov.vn/";
            //url = DbUtil.getURL();
            username = "bnh1738_admin"; // DbUtil.getUserName();
            password = "123456a";// TienIch.CreateMd5("khtc2014");
        }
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
        public string GetToken()
        {
            try
            {
                string token = "";
                _log = LogManager.GetLogger(string.Format("{0}", "GetToken"));
                _log.Trace("-------------Begin--------------");
                string apiLink = url + "api/tai_khoan/dang_nhap";
                string contentType = "application/json";
                _log.Trace(username);
                _log.Trace(password);
                var objAccount = new account();
                objAccount.usr = username;
                objAccount.pwd = password;
                _log.Trace(apiLink);
                string request = JsonConvert.SerializeObject(objAccount);
                string result = CreateRequest.WebRequest(apiLink, request, "", "POST", contentType);
                _log.Trace("result call api login" + result);
                if (!string.IsNullOrEmpty(result))
                {
                    var obj = JsonConvert.DeserializeObject<APiTokenKey>(result);
                    if (obj != null)
                    {
                         _log.Trace(obj.code);
                        if (obj.code == "200" && !string.IsNullOrEmpty(obj.data.token))
                        {
                            _log.Trace(obj);
                            token = obj.data.token;
                            _log.Trace("result login" + result);
                            _log.Trace(token);
                        }
                    }
                   
                   
                    else
                    {
                        _log.Trace("result login null" );
                        return null;
                    }
                  
                }
                _log.Trace("-------------End--------------");
                return token;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return null;
            }
        }
        public string lienthong_themmoidonthuoc( don_thuoc objDonThuoc, ref  string eMesssge)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_themmoidonthuoc"));
                _log.Trace("_______________Begin_________________");
                string token = "";
                string maketqua = "";
                string tokenKey = GetToken();
                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                    return null;
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/don_thuoc"; 
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "POST";
                string authorization = "bearer" + " " + tokenKey;
                sDataRequest = JsonConvert.SerializeObject(objDonThuoc);
                _log.Trace(sDataRequest);
                string result = CreateRequest.WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
                return result;
              
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
              return null;  
            }
        }
        public string lienthong_capnhatdonthuoc( don_thuoc objDonThuoc, ref string eMessage)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_capnhatdonthuoc"));
                _log.Trace("_______________Begin_________________");
                string token = "";
                string maketqua = "";
                string tokenKey = GetToken();
                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                    return null; 
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/don_thuoc"; 
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "PUT";
                string authorization = "Bear" + " " + tokenKey;
                sDataRequest = JsonConvert.SerializeObject(objDonThuoc);
                _log.Trace(sDataRequest);
                string result = CreateRequest.WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return null;
            }
        }
        public string lienthong_xoadonthuoc(string maCoSo, string maDonThuoc, ref  string eMesssge)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_xoadonthuoc"));
                _log.Trace("_______________Begin_________________");
                string token = "";
                string maketqua = "";
                string tokenKey = GetToken();
                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                    return null;
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/don_thuoc/" + maCoSo+"/" +maDonThuoc;
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "DELETE";
                string authorization = "Bear" + " " + tokenKey;
                //sDataRequest = JsonConvert.SerializeObject(ma_don_thuoc);
                _log.Trace(sDataRequest);
                string result = CreateRequest.WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace(ex);
                return null;
            }
        }
        public string lienthong_themmoihoadon(hoa_don objHoaDon, ref string eMesssge)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_themmoihoadon"));
                _log.Trace("_______________Begin_________________");
                string token = "";
                string maketqua = "";
                string tokenKey = GetToken();
                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                    return null;
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/hoa_don";
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "POST";
                string authorization = "Bear" + " " + tokenKey;
                _log.Trace(sDataRequest);
                sDataRequest = JsonConvert.SerializeObject(objHoaDon);
                string result = CreateRequest.WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return null;
            }
        }
        public string lienthong_capnhathoadon(hoa_don objHoaDon, ref string eMesssge)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_capnhathoado"));
                _log.Trace("_______________Begin_________________");
                string token = "";
                string maketqua = "";
                string tokenKey = GetToken();
                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                    return null;
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/hoa_don";
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "PUT";
                string authorization = "Bear" + " " + tokenKey;
                _log.Trace(sDataRequest);
                sDataRequest = JsonConvert.SerializeObject(objHoaDon);
                string result = CreateRequest.WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return null;
            }
        }
        public string lienthong_xoahoadon(string maCoSo, string maHoaDonCoSo, ref string eMesssge)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_capnhathoado"));
                _log.Trace("_______________Begin_________________");
                string token = "";
                string maketqua = "";
                string tokenKey = GetToken();
                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                    return null;
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/hoa_don/" + maCoSo + "/" + maHoaDonCoSo;
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "DELETE";
                string authorization = "Bear" + " " + tokenKey;
                _log.Trace(sDataRequest);
                //sDataRequest = JsonConvert.SerializeObject(objHoaDon);
                string result = CreateRequest.WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return null;
            }
        }
        public string lienthong_themmoiphieunhap( phieu_nhap objPhieuNhap , ref  string eMessge)
        {
            try
            {
                string tokenKey = GetToken();
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_phieunhap"));
                _log.Trace("_______________Begin_________________");
              
                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                    return null;
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/phieu_nhap";
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "POST";
                string authorization = "bearer" + " "  +tokenKey;
                sDataRequest = JsonConvert.SerializeObject(objPhieuNhap);
                _log.Trace(sDataRequest);
                _log.Trace(authorization);
                _log.Trace(apiLink);
                string result = CreateRequest.WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace(ex);
                return null;

            }

        }
        public string lienthong_capnhatphieunhap(RequestMethod method, phieu_nhap objPhieuNhap)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_capnhatphieunhap"));
                _log.Trace("_______________Begin_________________");
                string tokenKey = GetToken();
                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                    return null;
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/phieu_nhap";
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "PUT";
                string authorization = "Bear" + " " + tokenKey;
                _log.Trace(sDataRequest);
                sDataRequest = JsonConvert.SerializeObject(objPhieuNhap);
                string result = CreateRequest.WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace(ex);
                return null;
            }

        }
        public string lienthong_xoaphieunhap(string maCoSo, string maPhieuNhap ,ref string eMessge)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_xoaphieunhap"));
                _log.Trace("_______________Begin_________________");
                string tokenKey = GetToken();
                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                    return null;
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/phieu_nhap/" + maCoSo  + "/" + maPhieuNhap;
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "DELETE";
                string authorization = "Bear" + " " + tokenKey;
                _log.Trace(sDataRequest);
                //sDataRequest = JsonConvert.SerializeObject(objPhieuNhap);
                string result = CreateRequest.WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace(ex);
                return null;
            }

        }
        public string lienthong_themmoiphieuxuat(phieu_xuat objphieuXuat, ref  string eMessge)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_phieuxuat"));
                _log.Trace("_______________Begin_________________");
                string tokenKey = GetToken();
                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                    return null;
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/phieu_xuat";
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "POST";
                string authorization = "Bear" + " " + tokenKey;
                _log.Trace(sDataRequest);
                sDataRequest = JsonConvert.SerializeObject(objphieuXuat);
                string result = CreateRequest.WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace(ex);
                return null;

            }

        }
        public string lienthong_capnhatphieuxuat(phieu_xuat objphieuXuat, ref  string eMessge)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_capnhatphieunhap"));
                _log.Trace("_______________Begin_________________");
                string tokenKey = GetToken();
                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                    return null;
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/phieu_nhap";
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "PUT";
                string authorization = "Bear" + " " + tokenKey;
                _log.Trace(sDataRequest);
                sDataRequest = JsonConvert.SerializeObject(objphieuXuat);
                string result = CreateRequest.WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace(ex);
                return null;
            }

        }
        public string lienthong_xoaphieuxuat(string maCoSo, string maPhieuXuat, ref string eMessge)
        {
            try
            {
                _log = LogManager.GetLogger(string.Format("{0}", "lienthong_xoaphieunhap"));
                _log.Trace("_______________Begin_________________");
                string tokenKey = GetToken();
                if (string.IsNullOrEmpty(tokenKey))
                {
                    _log.Trace("tokenKey return null");
                    return null;
                }
                _log.Trace(tokenKey);
                string apiLink = url + "api/lien_thong/phieu_xuat/" + maCoSo + "/" + maPhieuXuat;
                string sDataRequest = "";
                string contentType = "application/json";
                string meThod = "DELETE";
                string authorization = "Bear" + " " + tokenKey;
                _log.Trace(sDataRequest);
                //sDataRequest = JsonConvert.SerializeObject(objPhieuNhap);
                string result = CreateRequest.WebRequest(apiLink, sDataRequest, authorization, meThod, contentType);
                if (string.IsNullOrEmpty(result))
                    _log.Trace("Result: " + result);
                _log.Trace("_______________End_________________");
                return result;
            }
            catch (Exception ex)
            {
                _log.Trace(ex);
                return null;
            }

        }

    }
}
