using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Transactions;
using System.Windows.Forms;
using NLog;
using NLog.LayoutRenderers;
using SubSonic;
using VMS.API.Binding.Class;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.BusRule.Classes
{
    /// <summary>
    /// </summary>
    public class KCB_THANHTOAN_THUKHAC
    {
        private readonly Logger log;

        public KCB_THANHTOAN_THUKHAC()
        {

        }



        public ActionResult Huythukhac(KcbThanhtoanThukhac objThanhtoanthukhac)
        {
            try
            {
               // StoredProcedure sp = SPs.SpKcbThanhtoanThukhacDelete(objThanhtoanthukhac.IdThukhac, objThanhtoanthukhac.MaLuotkham, objThanhtoanthukhac.IdBenhnhan, objThanhtoanthukhac.Lydohuy, objThanhtoanthukhac.NguoiHuy, objThanhtoanthukhac.NgayHuy);
               // sp.Execute();
                return ActionResult.Success;
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
                return ActionResult.Exception;
            }
        }

        public ActionResult Thanhtoanthukhac(KcbThanhtoanThukhac objThanhtoanthukhac, KcbLuotkham objLuotkham, ref int idThukhac, ref string errMsg)
        {
            if (errMsg == null) throw new ArgumentNullException("errMsg");
            errMsg = "";

            try
            {
                using (var scope = new TransactionScope())
                {
                    using (var dbscope = new SharedDbConnectionScope())
                    {

                        StoredProcedure sp = SPs.SpKcbThanhtoanThukhacInsert(objThanhtoanthukhac.IdThukhac, objThanhtoanthukhac.MaLuotkham, objThanhtoanthukhac.IdBenhnhan,
                            objThanhtoanthukhac.NgayThanhtoan, objThanhtoanthukhac.IdNhanvienThanhtoan, objThanhtoanthukhac.KieuThanhtoan, objThanhtoanthukhac.Trangthai,
                            objThanhtoanthukhac.Sotien, objThanhtoanthukhac.Lydothu, objThanhtoanthukhac.NguoiTao, objThanhtoanthukhac.NgayTao,
                            objThanhtoanthukhac.TienNguyengia, objThanhtoanthukhac.TienBhytTt, objThanhtoanthukhac.TienBenhvienHotro);
                        sp.Execute();
                        objThanhtoanthukhac.IdThukhac = Utility.Int64Dbnull(sp.OutputValues[0], -1);
                        dbscope.Dispose();
                    }
                    scope.Complete();
                    idThukhac = Utility.Int32Dbnull(objThanhtoanthukhac.IdThukhac, -1);
                    return ActionResult.Success;
                }
            }
            catch (Exception ex)
            {
                log.Error("Loi thuc hien thanh toan:" + ex);
                return ActionResult.Error;
            }
        }
        public DataTable LaythongtinCacLanthanhtoan(string maLuotkham, int? idBenhnhan, int? kieuThanhToan)
        {
            return SPs.KcbThanhtoanLaydanhsachThukhacTheobenhnhan(maLuotkham,idBenhnhan, kieuThanhToan).GetDataSet().Tables[0];
        }
        public DataTable Inphieuthukhac(int? idThukhac, byte? trangthai)
        {
            return SPs.InThanhtoanThukhacTheosophieu(idThukhac, trangthai).GetDataSet().Tables[0];
        }

    }
}
     

    
