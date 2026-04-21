using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;

namespace VMS.Viettel.Invoice
{
    public class GetAppSetting
    {
        public static string GetUrl()
        {
            var value = ConfigurationManager.AppSettings["APILink"];
            return value;
        }
        public static string GetCodeTax()
        {
            var value = ConfigurationManager.AppSettings["CodeTax"];
            return value;
        }
        public static string GetPassword()
        {
            var value = ConfigurationManager.AppSettings["UserPass"];
            return value;
        }
    }
}