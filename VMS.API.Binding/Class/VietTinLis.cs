using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using Newtonsoft.Json;
using NLog;
using SubSonic;
using VMS.API.Binding.histolis;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.API.Binding.Class
{
   public class VietTinLis
   {
       private readonly Logger _log;

       public VietTinLis()
       {
           _log = LogManager.GetLogger("ConnectHisToLis");
           var objServicePath =
                   new Select().From(SysWebServicePath.Schema)
                       .Where(SysWebServicePath.Columns.WebPathCode)
                       .IsEqualTo(globalVariables.HistolisWebCode).ExecuteSingle<SysWebServicePath>();
           if (objServicePath != null)
           {
               globalVariables.HistolisWebPath = objServicePath.WebPathName;
           }
           else
           {
               globalVariables.HistolisWebPath = "";
           }
       }
       public bool UpdateThonTinBenhNhan(PatientBasicInfo patientBasicInfo, ref  string eMessga)
       {
           _log.Trace("Begin: _____________________________________");
           try
           {
               _log.Trace(globalVariables.HistolisWebPath);
               string url = globalVariables.HistolisWebPath;
               string apiLink = url + "/api/LisVietTin/UpdatePatientBasicInfo";
               const string contentType = "application/json";
               const string meThod = "POST";
               string stringData = JsonConvert.SerializeObject(patientBasicInfo);
               _log.Trace(stringData);
               string result = CreateRequest.WebRequest(apiLink, stringData, "", meThod, contentType);
               if (!string.IsNullOrEmpty(result))
               {
                   _log.Trace(result);
                   var objResponse = JsonConvert.DeserializeObject<ResultResponse>(result);
                   if (objResponse != null && objResponse.IsSuccess)
                   {
                       return true;
                   }
                   else
                   {
                       if (objResponse != null) eMessga = objResponse.ErrorMessage;
                       return false;
                   }
               }
               else
               {
                   _log.Trace("result is null or empty");
                   return false;
               }
           }
           catch (Exception ex)
           {
               _log.Trace(ex.Message);
               return false;
           }
       }
       public bool GuiDanhSach(ListPatientSequence  objPatientSequences ,ref  string eMessga) 
       {
           _log.Trace("Begin: _____________________________________");
           try
           {
               _log.Trace(globalVariables.HistolisWebPath);
               string url = globalVariables.HistolisWebPath;
               string apiLink = url + "/api/LisVietTin/ListPatientSequence";
               const string contentType = "application/json";
               const string meThod = "POST";
               string stringData = JsonConvert.SerializeObject(objPatientSequences);
               _log.Trace(apiLink);
               _log.Trace(stringData);
               string result = CreateRequest.WebRequest(apiLink, stringData, "", meThod, contentType);
               if (!string.IsNullOrEmpty(result))
               {
                   _log.Trace(result);
                   var objResponse = JsonConvert.DeserializeObject<ResultResponse>(result);
                   if (objResponse != null && objResponse.IsSuccess)
                   {
                       return true;
                   }
                   else
                   {
                       if (objResponse != null) eMessga = objResponse.ErrorMessage;
                       return false;
                   }
               }
               else
               {
                   _log.Trace("result is null or empty");
                   return false;
               }
           }
           catch (Exception ex)
           {
               eMessga = ex.Message;
               _log.Trace(ex.Message);
               return false;
           }
       }
    
    }
   public class PatientBasicInfo
   {
       public ThongTinPatient result { get; set; }
   }

   public class ThongTinPatient
   {
       [DataMember]
       public string PatientId { get; set; }
       [DataMember]
       public string InsureNumber { get; set; }
       [DataMember]
       public string OrderId { get; set; }
       [DataMember]
       public string HoTen { get; set; }
       [DataMember]
       public string GioChiDinh { get; set; }
       [DataMember]
       public string GioiTinh { get; set; }
       [DataMember]
       public string NamSinh { get; set; }
       [DataMember]
       public string NgaySinh { get; set; }
       [DataMember]
       public string Address { get; set; }
       [DataMember]
       public string MaBSChiDinh { get; set; }
       [DataMember]
       public string DoctorName { get; set; }
       [DataMember]
       public string MaDoiTuong { get; set; }
       [DataMember]
       public string ObjectName { get; set; }
       [DataMember]
       public string MaKhoaPhong { get; set; }
       [DataMember]
       public string LocationName { get; set; }
       [DataMember]
       public bool CapCuu { get; set; }
   }
        public class ListPatientSequence
    {
        public PatientSequence data { get; set; }
    }
        public class ResultResponse
        {
            [DataMember]
            public bool IsSuccess { get; set; }
            [DataMember]
            public string ErrorMessage { get; set; }
            public object Data { get; set; }
        }
    public class PatientSequence
    {
        [DataMember]
        public string MaYTe { get; set; }
        [DataMember]
        public string OrderID { get; set; }
        [DataMember]
        public string PID { get; set; }
        [DataMember]
        public string PatientName { get; set; }
        [DataMember]
        public string Sex { get; set; }
        [DataMember]
        public string NamSinh { get; set; }
        [DataMember]
        public string TGChiDinh { get; set; }
    }
}
