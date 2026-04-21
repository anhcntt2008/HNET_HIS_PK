using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using NLog;
using NLog.Config;
using NLog.Targets;

namespace VMS.Viettel.Invoice
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "InvoiceTranfer" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select InvoiceTranfer.svc or InvoiceTranfer.svc.cs at the Solution Explorer and start debugging.
    public class InvoiceTranfer : IInvoiceTranfer
    {
        private readonly string _codeTax = "";
        private readonly Logger _log;
        private readonly string _userPass = "";
        private string _apiLink = string.Empty;
        private string _autStr = "";

        public InvoiceTranfer()
        {
            LogConfig();
            _log = LogManager.GetLogger("InvoiceTranfer");
            _apiLink = GetAppSetting.GetUrl();
            _codeTax = GetAppSetting.GetCodeTax();
            _userPass = GetAppSetting.GetPassword();
        }

        public bool CreateInvoice(InvoiceInfo objInvoiceInfo, BuyerInfo objBuyer, SellerInfo objSeller,
            List<ItemInfo> lstItem, SummarizeInfo objSummary)
        {
            try
            {
                if (!KiemTraMangInternet())
                {
                    _log.Trace("Không có mạng Internet");
                    return false;
                }
                _apiLink = _apiLink + @"/InvoiceAPI/InvoiceWS/createInvoice/" + _codeTax;
                _autStr = CreateRequest.Base64Encode(_userPass);
                _log.Trace(_apiLink);
                _log.Trace(_autStr);
                const string contentType = "application/json";
                //const string paymentMethodName = "TM";
                string request = @"{    ""generalInvoiceInfo"": " +
                                 @"{       ""invoiceType"":""" + objInvoiceInfo.invoiceType +
                                 @""",       ""templateCode"":""" + objInvoiceInfo.templateCode +
                                 @""", 	""invoiceSeries"":""" + objInvoiceInfo.invoiceSeries +
                                 @""",       ""transactionUuid"": """ + objInvoiceInfo.uuId +
                                 @""",       ""invoiceIssuedDate"":" + objInvoiceInfo.invoiceIssuedDate +
                                 @",       ""currencyCode"":""" + objInvoiceInfo.currencyCode + @""", 
                    ""adjustmentType"":""" + objInvoiceInfo.adjustmentType + @""",  
                    ""paymentStatus"":" + objInvoiceInfo.paymentStatus + @",       
                    ""paymentType"":""" + objInvoiceInfo.paymentType + @""",      
                    ""paymentTypeName"":""" + objInvoiceInfo.paymentTypeName + @""",       
                    ""cusGetInvoiceRight"":" + objInvoiceInfo.cusGetInvoiceRight + @",      
                    ""buyerIdNo"":""" + objBuyer.buyerIdNo + @""",        
                    ""buyerIdType"":""" + objBuyer.buyerIdType + @"""    },    
                    ""userName"":""" + objBuyer.ten_nhanvien + @"""    },    
                    ""buyerInfo"":{       
                    ""buyerName"":""" + objBuyer.buyerName + @""",       
                    ""buyerLegalName"":""" + objBuyer.buyerLegalName + @""",       
                    ""buyerTaxCode"":""" + objBuyer.buyerTaxCode + @""",      
                    ""buyerAddressLine"":""" + objBuyer.buyerAddressLine + @""",       
                    ""buyerPhoneNumber"":""" + objBuyer.buyerPhoneNumber + @""",      
                    ""buyerEmail"":""" + objBuyer.buyerEmail + @""",      
                    ""buyerIdNo"":""" + objBuyer.buyerIdNo + @""",        
                    ""buyerIdType"":""" + objBuyer.buyerIdType + @"""    },    
                    ""sellerInfo"":{       
                    ""sellerLegalName"":""" + objSeller.sellerLegalName + @""",       
                    ""sellerTaxCode"":""" + objSeller.sellerTaxCode + @""",        
                    ""sellerAddressLine"":""" + objSeller.sellerAddressLine + @""",          
                    ""sellerPhoneNumber"":""" + objSeller.sellerPhoneNumber + @""",             
                    ""sellerEmail"":""" + objSeller.sellerEmail + @""",              
                    ""sellerBankName"":""" + objSeller.sellerBankName + @""",             
                    ""sellerBankAccount"":""" + objSeller.sellerBankAccount + @"""   },    
                    ""extAttribute"":[     ],    
                    ""payments"":[       {
                    ""paymentMethodName"":""" + objInvoiceInfo.paymentType + @"""    }    ],    
                    ""deliveryInfo"":{     },    
                    ""itemInfo"":[       ";
                int indexItem = 1;
                foreach (ItemInfo itemInfo in lstItem)
                {
                    request += @"{""lineNumber"":" + itemInfo.lineNumber + @",          
                    ""itemCode"":""" + itemInfo.itemCode + @""",    
                    ""itemName"":""" + itemInfo.itemName + @""",          
                    ""unitName"":""" + itemInfo.unitName + @""",     
                    ""unitPrice"":" + itemInfo.unitPrice + @",             
                    ""quantity"":" + itemInfo.quantity + @",               
                    ""itemTotalAmountWithoutTax"":" + itemInfo.itemTotalAmountWithoutTax + @",               
                    ""taxPercentage"":" + itemInfo.taxPercentage + @",              
                    ""taxAmount"":" + itemInfo.taxAmount + @",              
                    ""discount"":" + itemInfo.discount + @",                
                    ""itemDiscount"":" + itemInfo.itemDiscount + @"     }";
                    if (indexItem > 1)
                        request += " , ";
                    indexItem++;
                }
                request += @"],    
                    ""discountItemInfo"":[     ],   
                    ""meterReading"": [{             
                    ""previousIndex"": ""5454"",             
                    ""currentIndex"": ""244"",             
                    ""factor"": ""22"",             
                    ""amount"": ""2""           },           
                    {             ""previousIndex"": ""44"",             
                    ""currentIndex"": ""44"",             
                    ""factor"": ""33"",             
                    ""amount"": ""3""           }],    
                    ""summarizeInfo"":{       
                    ""sumOfTotalLineAmountWithoutTax"":" + objSummary.sumOfTotalLineAmountWithoutTax + @",          
                    ""totalAmountWithoutTax"":" + objSummary.totalAmountWithoutTax + @",   
                    ""totalTaxAmount"":" + objSummary.totalTaxAmount + @",  
                    ""totalAmountWithTax"":" + objSummary.totalAmountWithTax + @", 
                    ""totalAmountWithTaxInWords"":""" + objSummary.totalAmountWithTaxInWords + @""",       
                    ""discountAmount"":" + objSummary.discountAmount + @",     
                    ""settlementDiscountAmount"":" + objSummary.settlementDiscountAmount + @",    
                    ""taxPercentage"":" + objSummary.taxPercentage + @"  },    
                    ""taxBreakdowns"":[       {          
                    ""taxAmount"":" + objSummary.totalTaxAmount + @"}    ] } ";
                _log.Trace(request);
                string result = CreateRequest.WebRequest(_apiLink, request, _autStr, "POST", contentType);
               _log.Trace(result);
                return true;
            }
            catch (Exception exception)
            {
                _log.Trace(exception.Message);
                return false;
            }
           
        }
        private bool KiemTraMangInternet()
        {
            try
            {
                _log.Trace("url kiểm tra cổng:{0}", "google.com.vn");
                var pingrequest = new Ping();
                PingReply reply = pingrequest.Send("google.com.vn", 100);
                _log.Trace("url:{0}", _apiLink);
                if (reply != null && (reply.Status == IPStatus.Success))
                {
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
            return false;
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
    }
}