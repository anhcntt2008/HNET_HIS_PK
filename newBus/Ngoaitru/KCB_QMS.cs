using System;
using System.Data;
using System.Transactions;
using System.Linq;
using SubSonic;
using VNS.Libs;
using VNS.HIS.DAL;
using System.Text;
using SubSonic;
using NLog;
namespace VNS.HIS.BusRule.Classes
{
    public class KCB_QMS
    {
        private NLog.Logger log;
        public KCB_QMS()
        {
            log = LogManager.GetLogger("KCB_QMS");
        }

        public DataTable QmsLayDanhsachchokham(string maphong_stt, string ma_khoa, int soluong)
        {
            DataTable dt = new DataTable();
            try
            {
                dt = SPs.QmsDanhsachchokham(maphong_stt, ma_khoa, soluong).GetDataSet().Tables[0];
                return dt;
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
                return null;
            }
        }
        public bool QmsUpdateChoKham(int regId, int hienThi, int trangthai)
        {
            try
            {
                SPs.QmsChoKhamUpdate(regId, hienThi, trangthai).Execute();
                return true;
            }
            catch (Exception ex)
            {

                log.Trace(ex.Message);
                return false;
            }
        }
        public DataTable QmsChokhamDanhSachGoiLai(string maQuay, string maKhoa)
        {
            DataTable dt = SPs.QmsChoKhamDanhsachGoilai(maQuay, maKhoa).GetDataSet().Tables[0];
            return dt;
        }
        public void QmsChoKhamLaySo(string maPhong, string maKhoaThuchien, int regId, ref int sokham, ref int tongso, ref int id_kham, ref int uuTien, ref string tenBenhNhan)
        {
            try
            {
                StoredProcedure sp = SPs.QmsChoKhamLayso(maPhong, maKhoaThuchien, regId, sokham, tongso, regId, uuTien, tenBenhNhan);
                sp.Execute();
                sokham = Utility.Int32Dbnull(sp.OutputValues[0], -1);
                tongso = Utility.Int32Dbnull(sp.OutputValues[1]);
                id_kham = Utility.Int32Dbnull(sp.OutputValues[2]);
                uuTien = Utility.Int32Dbnull(sp.OutputValues[3]);
                tenBenhNhan = Utility.sDbnull(sp.OutputValues[4]);
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
            }
        }
        public void LaySoKhamQms(string maQuay, string maKhoa, string madoituongkcb, ref int soKham, ref int idDichvukcb, ref int idQms,byte uutien, int loaiqms,string loaiqmsbo)
        {
            try
            {
                soKham = 0;
                idDichvukcb = 0;
                StoredProcedure sp = SPs.QmsLayso(maQuay, maKhoa, madoituongkcb, soKham, idDichvukcb, idQms, uutien, loaiqms, loaiqmsbo, globalVariables.MA_COSO);
                sp.Execute();
                soKham = Utility.Int32Dbnull(sp.OutputValues[0]);
                idDichvukcb = Utility.Int32Dbnull(sp.OutputValues[1]);
                idQms = Utility.Int32Dbnull(sp.OutputValues[2]);
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
            }
         
        }
        public void QmsGoiLoa(string soKham, string quaygoi, string maygoi, string maKhoa, byte trangThai, string nguoiGoi, DateTime ngayGoi, string mayTao, string loaGoi, string noiDung)
        {
            try
            {
                StoredProcedure sp = SPs.QmsGoiLoaInsert(soKham, quaygoi, maygoi, maKhoa, trangThai, nguoiGoi, ngayGoi,
                    mayTao, loaGoi, noiDung);
                int kt =  sp.Execute();
                if (kt > 0)
                {
                    log.Trace("Goi Loa thanh cong:  " + noiDung);
                }
                else
                {
                    log.Trace("Goi Loa khong thanh cong:  " + noiDung);
                }
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
            }

        } 
    }
}
