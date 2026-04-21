using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceModel;
using NLog;
using SubSonic;
using VMS.API.Binding.histolis;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.API.Binding
{
    public class ConnectHisToLis
    {
        private KetNoiHisLisClient _ketNoiHisLis;
        private readonly Logger _log;

        public ConnectHisToLis()
        {
            var objServicePath =
                   new Select().From(SysWebServicePath.Schema)
                       .Where(SysWebServicePath.Columns.WebPathCode)
                       .IsEqualTo(globalVariables.HistolisWebCode).ExecuteSingle<SysWebServicePath>();
            if (objServicePath != null)
            {
                globalVariables.HistolisWebPath = objServicePath.WebPathName;
                BasicHttpBinding basicHttpbinding = new BasicHttpBinding(BasicHttpSecurityMode.None);
                basicHttpbinding.Name = "basicHttpsBinding";
                basicHttpbinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
                basicHttpbinding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
                EndpointAddress endpointAddress = new EndpointAddress(globalVariables.HistolisWebPath);
                //_BillingClient.Endpoint.Address = new EndpointAddress(endpointAddress, basicHttpbinding);
                _ketNoiHisLis = new KetNoiHisLisClient(basicHttpbinding, endpointAddress);
            }
            else
            {
                globalVariables.HistolisWebPath = "";
            }
            _log = LogManager.GetLogger("ConnectHisToLis");
        }
        public bool DeleteToLis(string sophieu, string barcode, ref string errmsg)
        {
            _log.Trace("Begin: _____________________________________");
            try
            {
                _log.Trace(globalVariables.HistolisWebPath);
                if (globalVariables.HistolisWebPath == "") return true;
                DataSet dsData = SPs.KetnoiLayChiDinhXetNgiemNew(sophieu).GetDataSet();
                DataTable dt = dsData.Tables[1];
                bool ok = _ketNoiHisLis.DeletePatientToLabLink(barcode, ref errmsg);
                if (ok)
                {
                    _log.Trace(string.Format("Delete to Lis Success. Sophieu: {0} - Barcode: {1}", sophieu, barcode));
                    _log.Trace(string.Format("End: ____________________________________"));
                    List<string> lstIdchidinhchitiet = (from p in dt.AsEnumerable()
                                                        select Utility.sDbnull(p[KcbChidinhclsChitiet.Columns.IdChitietchidinh])).ToList();
                    SPs.HisLisCapnhatdulieuchuyensangLis(string.Join(",", lstIdchidinhchitiet.ToArray()), 2, 1).Execute();
                    return true;
                }
                else
                {
                    _log.Trace(errmsg);
                    return false;
                }

            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return false;
            }


        }
        public bool SentToLis(string sophieu, string barcode, ref string errmsg)
        {
            try
            {
                _log.Trace("Begin: _____________________________________");
                DataSet dsData = SPs.KetnoiLayChiDinhXetNgiemNew(sophieu).GetDataSet();
                DataTable dt = dsData.Tables[1];
                barcode = barcode == "" ? sophieu.Replace(".", "") : barcode;
                bool ok = _ketNoiHisLis.InsertTestOrderToLablink(dsData, sophieu, barcode, ref errmsg);
                if (ok)
                {
                    _log.Trace(string.Format("Sent to Lis Success. Sophieu: {0} - Barcode: {1}", sophieu, barcode));
                    _log.Trace(string.Format("End: ____________________________________"));
                    List<string> lstIdchidinhchitiet = (from p in dt.AsEnumerable()
                                                        select Utility.sDbnull(p[KcbChidinhclsChitiet.Columns.IdChitietchidinh])).ToList();
                    SPs.HisLisCapnhatdulieuchuyensangLis(string.Join(",", lstIdchidinhchitiet.ToArray()), 2, 1).Execute();
                    return true;
                }
                else
                {
                    _log.Trace(errmsg);
                    return false;
                }

            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return false;
            }


        }
    }
}


