using System.ServiceModel;

namespace VMS.BHYT.WCF
{
    [ServiceContract]
    public interface ICheckThongTuyen
    {
       [OperationContract]
        KQNhanLichSuKCB KiemtraTheBhyt(ApiTheBHYT objTheBhyt, string userName, string passWord, string url);
    }

}
