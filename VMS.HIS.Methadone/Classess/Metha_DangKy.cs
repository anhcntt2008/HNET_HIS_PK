using System;
using NLog;
using SubSonic;
using System.Transactions;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.Methadone.Classess
{
    public class Metha_DangKy
    {
        private readonly Logger log;

        public Metha_DangKy()
        {
            log = LogManager.GetLogger("Metha_DangKy");
        }

        public ActionResult UpdateThongTinDieuTri(SysTrace objTrace, MethaDanhsachBenhnhan objDanhsachBenhnhan,
            MethaLuotdieutri objMethaLuotdieutri, ref string message)
        {
            var actionResult = ActionResult.Success;
            try
            {
                using (var scope = new TransactionScope())
                {
                    using (var dbscope = new SharedDbConnectionScope())
                    {
                        log.Trace("BEGIN UPDATING..................................................................................................");
                        StoredProcedure sp = SPs.MethaDanhsachBenhnhanUpdate(objDanhsachBenhnhan.IdBenhnhan,
                            objDanhsachBenhnhan.MaLienket, objDanhsachBenhnhan.MaBenhnhan,
                            objDanhsachBenhnhan.TenBenhnhan,
                            objDanhsachBenhnhan.TtMatinh, objDanhsachBenhnhan.TtMaquan, objDanhsachBenhnhan.TtMaxa,
                            objDanhsachBenhnhan.TtThonap, objDanhsachBenhnhan.DiachiThuongtru,
                            objDanhsachBenhnhan.TamtruMatinh,
                            objDanhsachBenhnhan.TamtruMaquan, objDanhsachBenhnhan.TamtruMaxa,
                            objDanhsachBenhnhan.TamtruThonap, objDanhsachBenhnhan.DiachiTamtru,
                            objDanhsachBenhnhan.NgaySinh, objDanhsachBenhnhan.NamSinh, objDanhsachBenhnhan.GioiTinh,
                            objDanhsachBenhnhan.IdGioitinh, objDanhsachBenhnhan.SoDienthoai,
                            objDanhsachBenhnhan.NgheNghiep, objDanhsachBenhnhan.DanToc, objDanhsachBenhnhan.TonGiao,
                            objDanhsachBenhnhan.Email,
                            objDanhsachBenhnhan.ImageBenhnhan, objDanhsachBenhnhan.TtHonnhan,
                            objDanhsachBenhnhan.TtHocvan, objDanhsachBenhnhan.TtTaichinh, objDanhsachBenhnhan.TtDieutri,
                            objDanhsachBenhnhan.NoiGioithieu, objDanhsachBenhnhan.CosoDtri,
                            objDanhsachBenhnhan.LacosoGiamgiu, objDanhsachBenhnhan.LoaiGiayto,
                            objDanhsachBenhnhan.SoGiayto, objDanhsachBenhnhan.Ngaycap, objDanhsachBenhnhan.Noicap,
                            objDanhsachBenhnhan.NguoithanHovaten,
                            objDanhsachBenhnhan.NguoithanMoiquanhe, objDanhsachBenhnhan.NguoithanDiachi,
                            objDanhsachBenhnhan.NguoithanSdt, objDanhsachBenhnhan.NgayBatdaudtri,
                            objDanhsachBenhnhan.NguoiTiepdon, objDanhsachBenhnhan.NgayTiepdon,
                            objDanhsachBenhnhan.MotaThem, objDanhsachBenhnhan.Nguoitao, objDanhsachBenhnhan.Ngaytao,
                            objDanhsachBenhnhan.Nguoisua, objDanhsachBenhnhan.Ngaysua, objDanhsachBenhnhan.Ipmaytao,
                            objDanhsachBenhnhan.Ipmaysua,
                            objDanhsachBenhnhan.LastAction);
                        sp.Execute();

                        log.Trace("1. Đã cập nhật thông tin Bệnh nhân thành công");

                        SPs.MethaLuotdieutriUpdate(objMethaLuotdieutri.MaDieutri, objMethaLuotdieutri.IdBenhnhan,
                            objMethaLuotdieutri.NgayDieutri, objMethaLuotdieutri.Tuoi, objMethaLuotdieutri.LoaiTuoi,
                            objMethaLuotdieutri.IdDoituong, objMethaLuotdieutri.MaDoituong,
                            objMethaLuotdieutri.IdLoaidoituong, objMethaLuotdieutri.MatheBhyt,
                            objMethaLuotdieutri.PtramGoc, objMethaLuotdieutri.PtramHuong, objMethaLuotdieutri.IdThe,
                            objMethaLuotdieutri.DungTuyen, objMethaLuotdieutri.NgayThanhtoan,
                            objMethaLuotdieutri.LuongCoban, objMethaLuotdieutri.TrieuChung, objMethaLuotdieutri.ChanDoan,
                            objMethaLuotdieutri.HuongDtri, objMethaLuotdieutri.SongayDtri, objMethaLuotdieutri.DaKedon,
                            objMethaLuotdieutri.SongayKedon,
                            objMethaLuotdieutri.NgayBatdaudon, objMethaLuotdieutri.SoBenhan,
                            objMethaLuotdieutri.SolanDtri, Convert.ToInt16(objMethaLuotdieutri.IdBacsyDtri),
                            objMethaLuotdieutri.NguoiTiepdon, objMethaLuotdieutri.CosoDtri,
                            objMethaLuotdieutri.CosoChuyen, objMethaLuotdieutri.TrangthaiDieutri,
                            objMethaLuotdieutri.NgayKetthuc, objMethaLuotdieutri.NgayBatdau,
                            objMethaLuotdieutri.MotaThem, objMethaLuotdieutri.NguoiTao, objMethaLuotdieutri.NgayTao,
                            objMethaLuotdieutri.NguoiSua, objMethaLuotdieutri.NgaySua, objMethaLuotdieutri.IpMaytao,
                            objMethaLuotdieutri.IpMaysua, objMethaLuotdieutri.IpMacTao,
                            objMethaLuotdieutri.IpMacSua, objMethaLuotdieutri.LastAction).Execute();
                        log.Trace("2. Đã cập nhật thông tin lần điều trị thành công");
                        scope.Complete();
                        log.Trace(
                            "END UPDATING..................................................................................................");
                        return ActionResult.Success;
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return ActionResult.Error;
            }
        }

        public ActionResult InsertThongTinBenhNhan(SysTrace objTrace, MethaDanhsachBenhnhan objDanhsachBenhnhan,
            MethaLuotdieutri objMethaLuotdieutri, ref string message)
        {
            int v_IdBenhnhan = -1;
            try
            {
                using (var scope = new TransactionScope())
                {
                    using (var dbscope = new SharedDbConnectionScope())
                    {
                        log.Trace("BEGIN INSERTING.........................................................................................................");
                        SPs.MethaDanhsachBenhnhanInsert(objDanhsachBenhnhan.IdBenhnhan,
                            objDanhsachBenhnhan.MaLienket, objDanhsachBenhnhan.MaBenhnhan,
                            objDanhsachBenhnhan.TenBenhnhan,
                            objDanhsachBenhnhan.TtMatinh, objDanhsachBenhnhan.TtMaquan, objDanhsachBenhnhan.TtMaxa,
                            objDanhsachBenhnhan.TtThonap, objDanhsachBenhnhan.DiachiThuongtru,
                            objDanhsachBenhnhan.TamtruMatinh,
                            objDanhsachBenhnhan.TamtruMaquan, objDanhsachBenhnhan.TamtruMaxa,
                            objDanhsachBenhnhan.TamtruThonap, objDanhsachBenhnhan.DiachiTamtru,
                            objDanhsachBenhnhan.NgaySinh, objDanhsachBenhnhan.NamSinh, objDanhsachBenhnhan.GioiTinh,
                            objDanhsachBenhnhan.IdGioitinh, objDanhsachBenhnhan.SoDienthoai,
                            objDanhsachBenhnhan.NgheNghiep, objDanhsachBenhnhan.DanToc, objDanhsachBenhnhan.TonGiao,
                            objDanhsachBenhnhan.Email,
                            objDanhsachBenhnhan.ImageBenhnhan, objDanhsachBenhnhan.TtHonnhan,
                            objDanhsachBenhnhan.TtHocvan, objDanhsachBenhnhan.TtTaichinh, objDanhsachBenhnhan.TtDieutri,
                            objDanhsachBenhnhan.NoiGioithieu, objDanhsachBenhnhan.CosoDtri,
                            objDanhsachBenhnhan.LacosoGiamgiu, objDanhsachBenhnhan.LoaiGiayto,
                            objDanhsachBenhnhan.SoGiayto, objDanhsachBenhnhan.Ngaycap, objDanhsachBenhnhan.Noicap,
                            objDanhsachBenhnhan.NguoithanHovaten,
                            objDanhsachBenhnhan.NguoithanMoiquanhe, objDanhsachBenhnhan.NguoithanDiachi,
                            objDanhsachBenhnhan.NguoithanSdt, objDanhsachBenhnhan.NgayBatdaudtri,
                            objDanhsachBenhnhan.NguoiTiepdon, objDanhsachBenhnhan.NgayTiepdon,
                            objDanhsachBenhnhan.MotaThem, objDanhsachBenhnhan.Nguoitao, objDanhsachBenhnhan.Ngaytao,
                            objDanhsachBenhnhan.Nguoisua, objDanhsachBenhnhan.Ngaysua, objDanhsachBenhnhan.Ipmaytao,
                            objDanhsachBenhnhan.Ipmaysua,
                            objDanhsachBenhnhan.LastAction).Execute();
                        log.Trace("END INSERTING.........................................................................................................");
                        return ActionResult.Success;
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return ActionResult.Error;
            }
           
        }
    }
}