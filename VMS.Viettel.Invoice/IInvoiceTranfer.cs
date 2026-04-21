using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace VMS.Viettel.Invoice
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IInvoiceTranfer
    {

        [OperationContract]
       bool CreateInvoice(InvoiceInfo objInvoiceInfo, BuyerInfo objBuyer, SellerInfo objSeller, List<ItemInfo> lstItem,
            SummarizeInfo objSummary);

    }
  
}
