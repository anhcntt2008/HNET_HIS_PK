using System;
using System.Data;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
    public class GoiKhamService
    {
        private static Logger log;

        public GoiKhamService()
        {
            log = LogManager.GetLogger("Goi_Kham");
        }

        public DataTable LayDanhSachGoiKham( string trangThai )
        {
            var dt = SPs.GoiLayDanhSachGoiKham(trangThai).GetDataSet().Tables[0];
            return dt;
        }

        public DataTable LayChiTietGoiKhamTheoIdGoi(int idGoiDvu)
        {
            var dt = SPs.GoiLayChiTietTheoMa(idGoiDvu).GetDataSet().Tables[0];
            return dt;
        }

        public DataTable LayChiTietGoiKhamTheoBn(int idGoiDvu, int patientId, int idQLy)
        {
            var dt = SPs.GoiLayChiTietGoiKhamTheoBN(idGoiDvu, patientId, idQLy).GetDataSet().Tables[0];
            return dt;
        }

        public string XoaGoiKham(int idGoikham)
        {
            try
            {
                new Delete().From(GoikhamChitiet.Schema).Where(GoikhamChitiet.Columns.IdGoikham).IsEqualTo(idGoikham).Execute();
                new Delete().From(GoikhamDanhsach.Schema).Where(GoikhamDanhsach.Columns.IdGoikham).IsEqualTo(idGoikham).Execute();
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public bool kiemtra_sudung_goikham(int idGoikham)
        {
            try
            {
                DataTable dt = SPs.GoiKiemtraSudung(idGoikham).GetDataSet().Tables[0];
                if (dt.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
                
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public DataTable LayThongTinGoiKham(int idGoiDvu)
        {
            var dtGoi =
                new Select("(tien_goikham - chiet_khau - GIAMTRU_BHYT) as THANH_TIEN, *").From(GoikhamDanhsach.Schema).Where(GoikhamDanhsach.Columns.IdGoikham).IsEqualTo(idGoiDvu).
                    ExecuteDataSet().Tables[0];
            return dtGoi;
        }

        public DataSet LayDanhMucDichVu()
        {
            var dsDanhMucDichVu = SPs.GoiLayDanhMucDichVu().GetDataSet();
            return dsDanhMucDichVu;
        }

        public string XoaDichVuTrongGoi(int idChiTiet)
        {
            try
            {
                new Delete().From(GoikhamChitiet.Schema).Where(GoikhamChitiet.Columns.IdChitiet).IsEqualTo(idChiTiet).Execute();
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public int ThemSuaGoiKham(int id, string maGoiDvu, string tenGoiDvu, decimal tienGoi, decimal mienGiam, decimal giamTruBHYT, DateTime? hieuLucTuNgay, DateTime? hieuLucDenNgay, bool hieuLuc)
        {
            GoikhamDanhsach goiDanhsach;
            if(id == -1)
            {
                goiDanhsach = new GoikhamDanhsach();
                goiDanhsach.IsNew = true;
            }
            else
            {
                goiDanhsach = GoikhamDanhsach.FetchByID(id);
            }
            goiDanhsach.MaGoikham = maGoiDvu;
            goiDanhsach.TenGoikham = tenGoiDvu;
            goiDanhsach.TienGoikham = tienGoi;
            goiDanhsach.ChietKhau = mienGiam;
            goiDanhsach.GiamtruBhyt = giamTruBHYT;
            goiDanhsach.HieulucTungay = hieuLucTuNgay;
            goiDanhsach.HieulucDenngay = hieuLucDenNgay;
            goiDanhsach.HieuLuc = hieuLuc;
            goiDanhsach.Save();
            return goiDanhsach.IdGoikham;
        }

        public int ThemChiTietGoiKham(int idGoiDvu, int serviceId, int serviceDetailId, string serviceDetailName, short soLanThucHien, short loaiDv, decimal donGia)
        {
            var goiChiTiet = new GoikhamChitiet();
            goiChiTiet.IdGoikham = idGoiDvu;
            goiChiTiet.IdDichvu = serviceId;
            goiChiTiet.IdChitietDichvu = serviceDetailId;
            goiChiTiet.TenDichvu = serviceDetailName;
            goiChiTiet.SoLuong = soLanThucHien;
            goiChiTiet.LoaiDichvu = loaiDv;
            goiChiTiet.DonGia = donGia;
            goiChiTiet.Save();
            return goiChiTiet.IdChitiet;
        }

        public void SuaChiTietGoiKham(int idChiTiet, short soLanThucHien)
        {
            var goiChiTiet = GoikhamChitiet.FetchByID(idChiTiet);
            goiChiTiet.SoLuong = soLanThucHien; 
            goiChiTiet.Save();
        }

        public DataTable LayDanhSachBN(bool theongay, DateTime fromDate, DateTime toDate, int objectType, int hosStatus,
            string patientName, int patientId, string patientCode, string patientPhone)
        {
            return null;
            //var dt = SPs.GoiLayDanhSachTiepDonBN(
            //    theongay ? fromDate : Convert.ToDateTime("01/01/1900"),
            //    theongay ? toDate : BusinessHelper.GetSysDateTime(),
            //    objectType, hosStatus,
            //    patientName,
            //    patientId,
            //    patientCode, globalVariables.MA_KHOA_THIEN,
            //    patientPhone).GetDataSet().Tables[0];
            //return dt;
        }

        public DataTable LayGoiKhamTheoBn(int patientId, string soLo)
        {
            var dt = SPs.GoiLayGoiKhamTheoBN(patientId, soLo).GetDataSet().Tables[0];
            return dt;
        }

        public int ThemGoiKhamChoBn(int patientId, int idGoiDVu, decimal tienGoi, decimal mienGiam, decimal giamTruBhyt, DateTime hieuLucTu, DateTime hieuLucDen, string soLo)
        {
            var goikhamQuanly = new GoikhamQuanly();
            goikhamQuanly.IdGoikham = idGoiDVu;
            goikhamQuanly.IdBenhnhan = patientId;
            goikhamQuanly.HieulucTungay = hieuLucTu;
            goikhamQuanly.HieulucDenngay = hieuLucDen;
            goikhamQuanly.NgayTao = THU_VIEN_CHUNG.GetSysDateTime();
            goikhamQuanly.NguoiTao = globalVariables.UserName;
            goikhamQuanly.TienGoi = tienGoi;
            goikhamQuanly.ChietKhau = mienGiam;
            goikhamQuanly.GiamtruBhyt = giamTruBhyt;
            goikhamQuanly.Solo = soLo;
            goikhamQuanly.TrangthaiHuy = false;
            goikhamQuanly.Save();
            var idQly = goikhamQuanly.IdQly;
            var dtDichVuTrongGoi =
                new Select().From(GoikhamChitiet.Schema).Where(GoikhamChitiet.Columns.IdGoikham).IsEqualTo(idGoiDVu).
                    ExecuteDataSet().Tables[0];
            foreach (DataRow row in dtDichVuTrongGoi.Rows)
            {
                var serviceId = Utility.Int32Dbnull(row["id_dichvu"]);
                var serviceDetailId = Utility.Int32Dbnull(row["id_chitiet_dichvu"]);
                var serviceDetailName = Utility.sDbnull(row["ten_dichvu"]);
                var loaiDv = Utility.Int16Dbnull(row["loai_dichvu"]);
                var soLuong = Utility.Int16Dbnull(row["SO_LUONG"]);
                decimal donGia = Utility.DecimaltoDbnull(row["DON_GIA"]);

                var goiQuanHe = new GoikhamQuanheDichvu();
                goiQuanHe.IdQly = idQly;
                goiQuanHe.IdGoikham = idGoiDVu;
                goiQuanHe.IdDichvu = serviceId;
                goiQuanHe.IdChitietDichvu = serviceDetailId;
                goiQuanHe.TenDichvu = serviceDetailName;
                goiQuanHe.LoaiDichvu = loaiDv;
                goiQuanHe.SoLuong = soLuong;
                goiQuanHe.DonGia = donGia;
                goiQuanHe.TrangThai = 0;
                goiQuanHe.SoluongDung = soLuong;
                goiQuanHe.Save();
            }

            return goikhamQuanly.IdQly;
        }

        public void SuaGoiKhamChoBN(int idQuanLy, DateTime hieuLucDen)
        {
            var goiquanly = GoikhamQuanly.FetchByID(idQuanLy);
            goiquanly.HieulucDenngay = hieuLucDen;
            goiquanly.Save();
        }

        public DataTable LayThongTinBNTheoPatientCode(string patientCode, int patientId)
        {
            var dt = SPs.KcbThamkhamLaythongtinBenhnhankcb(patientCode, patientId, -1).
                               GetDataSet().Tables[0];
            return dt;
        }

        public DataTable LayLichSuThanhToanGoi(int idQly)
        {
            var dt = SPs.GoiLayLichSuThanhToanGoi(idQly).GetDataSet().Tables[0];
            return dt;
        }

        public void ThanhToanGoi(int idGoiDvu, int idQly, int patientId, string patientCode, decimal totalMoney, string idHinhThuc,
            byte hosStatus, DateTime depositDate, string lydotamung, ref long id_tamung)
        {
            var deposit = new NoitruTamung();
            deposit.IdBenhnhan = patientId;
            deposit.MaLuotkham = patientCode;
            deposit.SoTien = totalMoney;
            deposit.IdQly = idQly;
            deposit.KieuTamung = Utility.ByteDbnull(KyQuiHoanQui.ThanhToanGoi);
            deposit.TrangThai = hosStatus;
            deposit.NgayTamung = depositDate;
            deposit.NgayTao = THU_VIEN_CHUNG.GetSysDateTime();
            deposit.NguoiTao = globalVariables.UserName;
            deposit.MaPttt = idHinhThuc;
            deposit.MaCoso = Utility.sDbnull(globalVariables.MA_COSO);
            deposit.MotaThem = Utility.sDbnull(lydotamung);
            deposit.IsNew = true;
            deposit.Save();
            id_tamung = deposit.Id;
        }
        public void HuyThanhToanGoi(NoitruTamung objDeposit, string lydoxoa)
        {
            try
            {

                int record = new Update(NoitruTamung.Schema)
                .Set(NoitruTamung.Columns.KieuTamung).EqualTo(KyQuiHoanQui.HuyKyQui)
                .Set(NoitruTamung.Columns.NguoiSua).EqualTo(globalVariables.UserName)
                .Set(NoitruTamung.Columns.NgaySua).EqualTo(THU_VIEN_CHUNG.GetSysDateTime())
                .Set(NoitruTamung.Columns.LydoHuy).EqualTo(lydoxoa)
                .Where(NoitruTamung.Columns.Id).IsEqualTo(objDeposit.Id).Execute();
                if (record > 0)
                {

                    KcbLoghuy objHuy = new KcbLoghuy();
                    objHuy.IdBenhnhan = objDeposit.IdBenhnhan;
                    objHuy.MaLuotkham = objDeposit.MaLuotkham;
                    objHuy.LoaiphieuHuy = Utility.ByteDbnull(KieuThanhToan.KyQui);//0= hủy thanh toán;1= hủy phiếu chi;2= hủy tạm ứng
                    objHuy.LydoHuy = lydoxoa;
                    objHuy.SotienHuy = Utility.DecimaltoDbnull(objDeposit.SoTien, 0);
                    objHuy.IdNhanvien = globalVariables.gv_intIDNhanvien;
                    objHuy.NgayHuy = globalVariables.SysDate;
                    objHuy.NguoiTao = globalVariables.UserName;
                    objHuy.NgayTao = THU_VIEN_CHUNG.GetSysDateTime();
                    objHuy.IsNew = true;
                    objHuy.Save();

                }                 
            }
            catch (Exception exception)
            {
                log.Error("loi trong qua trinh hủy gói :{0}", exception);
                THU_VIEN_CHUNG.Log(this.GetType().Name, globalVariables.UserName, string.Format("lỗi trong quá trình :{0} hủy gói tương ứng patient_code " +
                                                                                                ":{1} tương ứng với", exception.ToString(), objDeposit.MaLuotkham), action.Error, "Class");
             
            }
        }


        public void CapNhatTrangThaiThanhToan(int idQly)
        {
            var goiquanly = GoikhamQuanly.FetchByID(idQly);
            if (goiquanly != null)
            {
                goiquanly.Dathanhtoan = true;
                goiquanly.Save();
            }
        
        }
        public void CapNhatTrangThaiHuyThanhToan(int idQly)
        {
            var goiquanly = GoikhamQuanly.FetchByID(idQly);
            if (goiquanly != null)
            {
                goiquanly.Dathanhtoan = false;
                goiquanly.Save(); 
            }
        
        }
        public void KichHoatGoiChoBn(int idQly)
        {
            var goiquanly = GoikhamQuanly.FetchByID(idQly);
            if (goiquanly != null)
            {
                goiquanly.NgayKichhoat = DateTime.Now;
                goiquanly.Dakichhoat = true;
                goiquanly.Save();
            }
        }
        public void KetThucGoiChoBn(int idQly)
        {
            var goiquanly = GoikhamQuanly.FetchByID(idQly);
            if (goiquanly != null)
            {
                goiquanly.Daketthuc = 1;
                goiquanly.NgayKetthuc = THU_VIEN_CHUNG.GetSysDateTime();
                goiquanly.Save();
            }
        }
        public DataTable LayDanhSachKSKTheoLo(string soLo)
        {
            return null;
            //var dt = SPs.KskGetPatientListByBatch(soLo, -1).GetDataSet().Tables[0];
            //return dt;
        }

        public decimal LayTongTienTheoLo(string soLo)
        {
            var tongTien =
                new Select("SUM(TIEN_GOI - CHIET_KHAU - GIAMTRU_BHYT)").From(GoikhamQuanly.Schema).InnerJoin(GoikhamDanhsach.IdGoikhamColumn,
                                                                     GoikhamQuanly.IdGoikhamColumn).Where(
                                                                         GoikhamQuanly.Columns.Solo).IsEqualTo(soLo).
                    ExecuteScalar();
            return Utility.DecimaltoDbnull(tongTien);
        }

        public bool LayXacNhanThanhToanTheoLo(string soLo)
        {
            var daThanhToanHet =
                new Select(GoikhamQuanly.Columns.IdQly).From(GoikhamQuanly.Schema).Where(GoikhamQuanly.Columns.Solo).IsEqualTo(soLo)
                    .And(GoikhamQuanly.Columns.Dathanhtoan).IsNotEqualTo(true).GetRecordCount() > 0;
            return daThanhToanHet;
        }

        public bool LayXacNhanKichHoatTheoLo(string soLo)
        {
            var daKichHoatHet =
                new Select(GoikhamQuanly.Columns.IdQly).From(GoikhamQuanly.Schema).Where(GoikhamQuanly.Columns.Solo).IsEqualTo(soLo)
                    .And(GoikhamQuanly.Columns.Dakichhoat).IsNotEqualTo(1).GetRecordCount() > 0;
            return daKichHoatHet;
        }


        public void XoaGoiKhamCuaBn(int idQly, string lyDoHuy)
        {
           
            // new Delete().From(GoikhamQuanly.Schema).Where(GoikhamQuanly.Columns.IdQly).IsEqualTo(idQly).Execute();
            new Update(GoikhamQuanly.Schema)
                .Set(GoikhamQuanly.Columns.Dakichhoat).EqualTo(false)
                .Set(GoikhamQuanly.Columns.TrangthaiHuy).EqualTo(true)
                .Set(GoikhamQuanly.Columns.NguoiHuy).EqualTo(globalVariables.UserName)
                .Set(GoikhamQuanly.Columns.NgayHuy).EqualTo(THU_VIEN_CHUNG.GetSysDateTime())
                .Set(GoikhamQuanly.Columns.LydoHuy).EqualTo(lyDoHuy)
                .Where(GoikhamQuanly.Columns.IdQly).IsEqualTo(idQly).Execute();
        }

        public DataTable LayPhieuQuanLyCrpt(int patientId, string patientCode, int idGoiDvu)
        {
            return null;
            //var dt = SPs.GoiCrptLayPhieuQuanLy(patientId, patientCode, idGoiDvu).GetDataSet().Tables[0];
            //return dt;
        }

        public void ThemGhiChu(int idQly, string ghiChu)
        {
            var goiQly = GoikhamQuanly.FetchByID(idQly);
            goiQly.GhiChu = ghiChu;
            goiQly.Save();
        }
    }
}
