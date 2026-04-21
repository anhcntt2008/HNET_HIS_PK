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
   public class SMSVnptBrandname
    {
       private readonly Logger _log;
       public SMSVnptBrandname()
       {
           _log = LogManager.GetLogger("SMSVnptBrandname");
           _log.Trace("Load URL SMSVnptBrandname = " + globalVariables.SMSWWebPath);
           if (string.IsNullOrEmpty(globalVariables.SMSWWebPath))
           {
               var objWebPath = new Select().From(SysWebServicePath.Schema)
                 .Where(SysWebServicePath.Columns.WebPathCode)
                 .IsEqualTo(globalVariables.SMSWebCode).ExecuteSingle<SysWebServicePath>();
               if (objWebPath != null)
                   globalVariables.SMSWWebPath = objWebPath.WebPathName;
           }
       }

       public bool SendSms(SMSContent objContent , ref string eMessage)
       {
           try
           {
               bool ketqua = false; 
               string url = globalVariables.SMSWWebPath;
               string apiLink = url + "/api/SMS/VnptSendSMS";
               const string contentType = "application/json";
               const string meThod = "POST";
               string stringData = JsonConvert.SerializeObject(objContent);
               string result = CreateRequest.WebRequest(apiLink, stringData, "", meThod, contentType);
               _log.Trace(result);
               if (!string.IsNullOrEmpty(result))
               {
                   ResponseData objResponseData = JsonConvert.DeserializeObject<ResponseData>(result);
                   if (objResponseData != null)
                   {
                       if (objResponseData.IsSuccess)
                       {
                           ketqua = true;
                           eMessage = objResponseData.Messge;
                       }
                       else
                       {
                           ketqua = false;
                           eMessage = objResponseData.Messge;
                       }

                   }
               }
               return ketqua;
           }
           catch (Exception ex)
           {
               eMessage = ex.Message;
               _log.Trace(ex.Message);
               return false;
           }
       }
       public bool SendSmsMarketing(SMSContent objContent, ref string eMessage)
       {
           try
           {
               bool ketqua = false;
               string url = globalVariables.SMSWWebPath;
               string apiLink = url + "/api/SMS/VnptSendSMSMarketing";
               const string contentType = "application/json";
               const string meThod = "POST";
               string stringData = JsonConvert.SerializeObject(objContent);
               string result = CreateRequest.WebRequest(apiLink, stringData, "", meThod, contentType);
               _log.Trace(result);
               if (!string.IsNullOrEmpty(result))
               {
                   ResponseData objResponseData = JsonConvert.DeserializeObject<ResponseData>(result);
                   if (objResponseData != null)
                   {
                       if (objResponseData.IsSuccess)
                       {
                           ketqua = true;
                           eMessage = objResponseData.Messge;
                       }
                       else
                       {
                           ketqua = false;
                           eMessage = objResponseData.Messge;
                       }

                   }
               }
               return ketqua;
           }
           catch (Exception ex)
           {
               eMessage = ex.Message;
               _log.Trace(ex.Message);
               return false;
           }
       }
    }  

    public class SMSContent
    {
        public RQST RQST { get; set; }
    }

    public class RQST
    {
        public string name { get; set; }
        public string REQID { get; set; }
        public string LABELID { get; set; }
        public string CONTRACTTYPEID { get; set; }
        public string CONTRACTID { get; set; }
        public string TEMPLATEID { get; set; }
        public List<PARAM> PARAMS { get; set; }
        public string SCHEDULETIME { get; set; }
        public string MOBILELIST { get; set; }
        public string ISTELCOSUB { get; set; }
        public string AGENTID { get; set; }
        public string APIUSER { get; set; }
        public string APIPASS { get; set; }
        public string USERNAME { get; set; }
        public string DATACODING { get; set; }
        public string SALEORDERID { get; set; }
        public string PACKAGEID { get; set; }
    }

    public class PARAM
    {
        public string NUM { get; set; }
        public string CONTENT { get; set; }
    }
}
