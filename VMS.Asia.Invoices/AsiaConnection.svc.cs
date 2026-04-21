using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Transactions;
using NLog;
using NLog.Config;
using NLog.Targets;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Invoices.Model;

namespace VMS.Asia.Invoices
{
    
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "AsiaConnection" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select AsiaConnection.svc or AsiaConnection.svc.cs at the Solution Explorer and start debugging.
    public class AsiaConnection : IAsiaConnection
    {
        private Logger _log;
        public AsiaConnection()
        {
            LogConfig();
            _log = LogManager.GetCurrentClassLogger(); 
            string connectionString =  ConfigurationManager.ConnectionStrings["subSonicConnectionString"].ConnectionString;
            //Log.Trace(DataService.Providers["subSonicConnectionString"].DefaultConnectionString);
            _log.Trace(connectionString);
            InitSubSonic(connectionString, "ORM");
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
        private void InitSubSonic(string sqlConnstr, string providerName)
        {
            DataService.Providers = new DataProviderCollection();
            var myProvider = new CustomSqlProvider(sqlConnstr);
            if (DataService.Providers[providerName] == null)
            {
                DataService.Providers.Add(myProvider);
                DataService.Provider = myProvider;

            }
            else
            {
                DataService.Provider.DefaultConnectionString = sqlConnstr;
            }
        }

        public bool UpdateStatusBySoCt(int soCt, int trangThai, ref string eMessga)
        {
            try
            {
                _log = LogManager.GetLogger("UpdateStatusBySoCt");
                _log.Trace("update status so ct: " + soCt+ "voi trang thai: " + trangThai);
                StoredProcedure sp = SPs.SpUpdateCancel(soCt, trangThai);
                int r=   sp.Execute();
                if (r < 0)
                {
                    return false;
                }
                    return true;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                eMessga = ex.Message;
                return false;
            }
        }
        public DataTable GetStatusBySoCt(int soCt, ref string eMessga)
        {
            try
            {
                _log = LogManager.GetLogger("GetStatusBySoCt");
                _log.Trace("get status so ct: " + soCt);
                DataTable dt = SPs.SpGetStatus(soCt).GetDataSet().Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                eMessga = ex.Message;
                return null;
            }
        }

        public DataTable GetDataAll(DateTime tuNgay, DateTime denNgay, int trangThai, ref string eMessga)
        {
            try
            {
                _log.Trace("GetDataAll" + tuNgay + "------" + denNgay + "------" + trangThai);
                DataTable dt = SPs.SpGetdataAll(tuNgay, denNgay, trangThai).GetDataSet().Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                eMessga = ex.Message;
                return null;
            }
        }

        public  bool SentToInvoices(List<TblInvoice> listInvoices, ref string eMessga)
        {
            try
            {
                _log = LogManager.GetLogger("SentToInvoices");
                using (var scope = new TransactionScope())
                {
                    using (var dbscope = new SharedDbConnectionScope())
                    {
                        _log.Trace("________Begin_________");
                        int i = 0;
                        foreach (TblInvoice objInvoice in listInvoices)
                        {
                            i++;
                            StoredProcedure sp = SPs.SpInsertData(objInvoice.MaKh, objInvoice.TenKhVat, objInvoice.DiaChiVat,objInvoice.SoCtChitiet,
                                objInvoice.SoCt,
                                objInvoice.NgayCt,
                                objInvoice.MaHang, objInvoice.TenHang, objInvoice.Kho, objInvoice.DonVitinh, objInvoice.SoLuong,
                                objInvoice.GiaTruoc,
                                objInvoice.TienTruocthue, objInvoice.ThueSuat, objInvoice.TienSauthue, objInvoice.Chietkhau,
                                objInvoice.TienChietkhau, objInvoice.Pttt,objInvoice.Bhyt, objInvoice.Tutuc, objInvoice.TenNguoigiao, objInvoice.TrangThai,
                                objInvoice.NguoiTao, objInvoice.NgayTao,
                                objInvoice.NguoiSua, objInvoice.NgaySua, objInvoice.IpMaytao, objInvoice.IpMactao,
                                objInvoice.IpMaysua, objInvoice.IpMacsua, objInvoice.Id);
                            sp.Execute();
                            long id = Convert.ToInt64(sp.OutputValues[0]);
                            if (id > 0)
                            {
                                _log.Trace(i + " Success tranfer with id:  " + id + " and ma_hang: " + objInvoice.MaHang);
                            }
                            else
                            {
                                eMessga = i + " Erorr tranfer  with ma_hang:  " + objInvoice.MaHang;
                                _log.Trace(i + " Erorr tranfer  with ma_hang: " + objInvoice.MaHang);
                            }
                        }
                      dbscope.Dispose();
                    }
                    scope.Complete();
                   
                }
                _log.Trace("________End_________");
                return true;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return false;
            }
        }
    }
    internal class CustomSqlProvider : SqlDataProvider
    {
        public CustomSqlProvider(string connectionString)
        {
            this.DefaultConnectionString = connectionString;
        }

        public override string Name
        {
            get { return "ORM"; }
        }
    }
}
