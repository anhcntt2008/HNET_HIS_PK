using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using NLog;
using VNS.HIS.BusRule.Class;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.BHYT.Services
{
    public class BaseResponseModels
    {
        public bool IsError { get; set; }
        public string StatusCode { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
        public BaseResponseModels()
        {
            IsError = false;
            StatusCode = "200";
        }
    }
    class BHXH4210XML
    {
        public static Logger MyLog;

        KCB_BHYT _kcbBhyt = new KCB_BHYT();
        public BHXH4210XML(Logger logger)
        {
            MyLog = logger;
        }

        public void AutoSendXml4210()
        {
            MyLog = LogManager.GetLogger("AutoSendXML4210_Log");
            try
            {
                string _path = AppDomain.CurrentDomain + "\\4210";
                if (!Directory.Exists(_path))
                    Directory.CreateDirectory(_path);
                  DataTable  dt =  SPs.Xml4210LaydanhsachNguoibenh(DateTime.Now.Add(new TimeSpan(-1, 0, 0, 0)), DateTime.Now, 0).GetDataSet().  Tables[0];
                if (dt.Rows.Count > 0)
                {
                    MyLog.Debug("________________________Begin_________________________");
                    MyLog.Debug("Tong so: " + dt.Rows.Count + "row");
                    foreach (DataRow row in dt.AsEnumerable())
                    {
                        string eMeessga = "";
                        string maluotKham = Utility.sDbnull(row["ma_luotkham"]);
                        int idBenhnhan = Utility.Int32Dbnull(row["id_benhnhan"]);
                        MyLog.Debug(string.Format("Ma lan kham: {0} - Ma Benh nhan: {1} ", maluotKham, idBenhnhan));
                        bool kt = _kcbBhyt.ProcessCreateTemp(maluotKham, idBenhnhan);
                        if (kt)
                        {
                            _kcbBhyt.ProcessCreateXml(maluotKham, _path, true, ref eMeessga);
                        }
                        MyLog.Trace(eMeessga); 
                    }
                    MyLog.Debug("________________________End_________________________");
                }
            }
            catch (Exception ex)
            {
                MyLog.Trace(ex.Message);
            }
        } 

    }
}
