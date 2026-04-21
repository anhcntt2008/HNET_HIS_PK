//using VMS.API.Binding.AsiaInvoices;
using System;
using System.Collections.Generic;
using System.Data;
using System.ServiceModel;
using System.Text;
using NLog;
using NLog.Config;
using NLog.Targets;
using SubSonic;
using VMS.API.Binding.AsiaInvoices;
using VNS.HIS.DAL;
using VNS.Libs;
using TblInvoice = VNS.Invoices.Model.TblInvoice;

namespace VMS.API.Binding.Class
{
    public class ClassAsiaInvoices
    {
        private readonly AsiaConnectionClient _connectAsiaInvoices;
        private readonly Logger _log;

        public ClassAsiaInvoices()
        {
            LogConfig();
            _log = LogManager.GetLogger("ConnectAsiasoft");
            if (string.IsNullOrEmpty(globalVariables.AsiaInvoiceWebPath))
            {
                _log.Trace("WebPath is null");
                var objServicePath =
                    new Select().From(SysWebServicePath.Schema)
                        .Where(SysWebServicePath.Columns.WebPathCode)
                        .IsEqualTo(globalVariables.AsiaInvoiceWebCode).ExecuteSingle<SysWebServicePath>();
                if (objServicePath != null)
                {
                    globalVariables.AsiaInvoiceWebPath = objServicePath.WebPathName;
                    _log.Trace("WebPath is: " + globalVariables.AsiaInvoiceWebPath);
                }
            }
            else
            {
                _log.Trace("WebPath is: " + globalVariables.AsiaInvoiceWebPath);
            }
            var basicHttpbinding = new BasicHttpBinding(BasicHttpSecurityMode.None);
            basicHttpbinding.Name = "basicHttpsBinding";
            basicHttpbinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
            basicHttpbinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
            var endpointAddress = new EndpointAddress(globalVariables.AsiaInvoiceWebPath);
            basicHttpbinding.UseDefaultWebProxy = false;
            basicHttpbinding.MaxReceivedMessageSize = 2147483647;
            basicHttpbinding.ReaderQuotas.MaxArrayLength = 2147483647;
            basicHttpbinding.ReaderQuotas.MaxDepth = 2147483647;
            basicHttpbinding.ReaderQuotas.MaxStringContentLength = 2147483647;
            basicHttpbinding.ReaderQuotas.MaxBytesPerRead = 2147483647;
            basicHttpbinding.ReaderQuotas.MaxNameTableCharCount = 2147483647;
            _connectAsiaInvoices = new AsiaConnectionClient(basicHttpbinding, endpointAddress);
        }

        public static void LogConfig()
        {
            try
            {
                var config = new LoggingConfiguration();
                var fileTarget = new FileTarget
                {
                    FileName =
                        "${basedir}/Mylogs/${date:format=yyyy}/${date:format=MM}/${date:format=dd}/${logger}.log",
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

        public DataTable GetDataAll(DateTime tuNgay, DateTime denNgay, int trangThai, ref string eMeessga)
        {
            try
            {
                return _connectAsiaInvoices.GetDataAll(tuNgay, denNgay, trangThai, ref eMeessga);
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return null;
            }
        }

        public DataTable GetStatusBySoCt(int soCt, ref string eMeessga)
        {
            try
            {
                return _connectAsiaInvoices.GetStatusBySoCt(soCt, ref eMeessga);
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return null;
            }
        }

        public bool CancelInvoice(int soCt, int trangThai, ref string eMeessga)
        {
            try
            {
                _log.Trace("CancelInvoice :" + soCt);
                return _connectAsiaInvoices.UpdateStatusBySoCt(soCt, trangThai, ref eMeessga);
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return false;
            }
        }

        public bool InvoicesInsertIntoTbl(string sthamso, string kieu)
        {
            string eMessga = "";
            try
            {
                DataTable dt = SPs.SpThanhtoanLaythongtinThanhtoan(sthamso, kieu).GetDataSet().Tables[0];
                if (dt.Rows.Count > 0)
                {
                    var listobjInvoices = new List<TblInvoice>();
                    foreach (DataRow row in dt.AsEnumerable())
                    {
                        var objInvoice = new TblInvoice();
                        objInvoice.MaKh = Utility.sDbnull(row["ma_luotkham"], "");
                        objInvoice.TenKhVat = Utility.sDbnull(row["ten_benhnhan"], "");
                        objInvoice.DiaChiVat = Utility.sDbnull(row["dia_chi"], "");
                        objInvoice.SoCt = Utility.sDbnull(row["so_ct"], "");
                        objInvoice.NgayCt = Convert.ToDateTime(row["ngay_ct"]);
                        objInvoice.MaHang = Utility.sDbnull(row["ma_hang"], "");
                        objInvoice.TenHang = Utility.sDbnull(row["TEN_hang"], "");
                        objInvoice.Kho = Utility.sDbnull(row["kho"], "");
                        objInvoice.DonVitinh = Utility.sDbnull(row["donvi_tinh"], "");
                        objInvoice.SoLuong = Utility.DecimaltoDbnull(row["so_luong"], "");
                        objInvoice.GiaTruoc = Utility.DecimaltoDbnull(row["gia_truoc"], "");
                        objInvoice.TienTruocthue = Utility.DecimaltoDbnull(row["tien_truocthue"], "");
                        objInvoice.ThueSuat = Utility.DecimaltoDbnull(row["thue_suat"], "");
                        objInvoice.TienSauthue = Utility.DecimaltoDbnull(row["tien_sauthue"], "");
                        objInvoice.Chietkhau = Utility.DecimaltoDbnull(row["chietkhau"], "");
                        objInvoice.TienChietkhau = Utility.DecimaltoDbnull(row["tien_chietkhau"], "");
                        objInvoice.Pttt = Utility.sDbnull(row["pttt"], "");
                        objInvoice.Bhyt = Utility.ByteDbnull(row["bhyt"], "");
                        objInvoice.Tutuc = Utility.ByteDbnull(row["tutuc"], "");
                        objInvoice.TenNguoigiao = Utility.sDbnull(row["ten_nguoigiao"], "");
                        objInvoice.TrangThai = Utility.Int16Dbnull(0);
                        objInvoice.NguoiTao = globalVariables.UserName;
                        objInvoice.NgayTao = globalVariables.SysDate;
                        objInvoice.NguoiSua = "";
                        objInvoice.NgaySua = null;
                        objInvoice.IpMaytao = globalVariables.gv_strIPAddress;
                        objInvoice.IpMacsua = "";
                        objInvoice.IpMactao = globalVariables.gv_strMacAddress;
                        objInvoice.IpMacsua = "";
                        listobjInvoices.Add(objInvoice);
                    }
                    bool kt = _connectAsiaInvoices.SentToInvoices(listobjInvoices.ToArray(), ref eMessga);
                    if (kt)
                    {
                        if (kieu == "0")
                        {
                            new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TrangthaiSeri)
                                .EqualTo(1)
                                .Where(KcbThanhtoan.Columns.IdThanhtoan)
                                .IsEqualTo(sthamso)
                                .Execute();
                        }
                        else
                        {
                            new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TrangthaiSeri)
                                .EqualTo(1)
                                .Where(KcbThanhtoan.Columns.MaLuotkham)
                                .IsEqualTo(sthamso)
                                .Execute();
                        }
                        _log.Trace("thanh cong");
                    }
                    else
                    {
                        _log.Trace("loi");
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return false;
            }
            finally
            {
                GC.Collect();
            }
        }

        public bool InvoicesAsiaInsert(List<TblInvoice> listobjInvoices)
        {
            string eMessga = "";
            try
            {

                bool kt = _connectAsiaInvoices.SentToInvoices(listobjInvoices.ToArray(), ref eMessga);
                if (kt)
                {
                    _log.Trace("SoCt:" + listobjInvoices[0].SoCt);
                    new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.TrangthaiSeri)
                                .EqualTo(1)
                                .Where(KcbThanhtoan.Columns.IdThanhtoan)
                                .IsEqualTo(listobjInvoices[0].SoCt)
                                .Execute();
                    _log.Trace("thanh cong");
                }
                else
                {
                    _log.Trace("loi: " + eMessga);
                }

               
                return true;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return false;
            }
            finally
            {
                GC.Collect();
            }

        }
    }
}