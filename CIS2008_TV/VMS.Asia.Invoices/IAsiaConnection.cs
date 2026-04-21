using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using VNS.Invoices.Model;

namespace VMS.Asia.Invoices
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IAsiaConnection" in both code and config file together.
    [ServiceContract]
    public interface IAsiaConnection
    {
        [OperationContract]
        bool SentToInvoices(List<TblInvoice> listInvoices, ref string eMessga);

        [OperationContract]
        bool UpdateStatusBySoCt(int soCt, int trangThai, ref string eMessga);

        [OperationContract]
        DataTable GetStatusBySoCt(int soCt, ref string eMessga);
        [OperationContract]
        DataTable GetDataAll(DateTime tuNgay, DateTime denNgay, int trangThai, ref string eMessga);

    }
}
