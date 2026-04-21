using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using NLog;
using SubSonic;
using VMS.API.Binding.Pharmacy;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.API.Binding.Class
{
    public class PharmacyBus
    {
        private readonly Logger log;
        private string ma_co_so = "27-000058";
        public PharmacyBus()
        {
            log = LogManager.GetLogger("Pharmacy");
            if (globalVariables.PharmacyWebPath == "")
            {
                var objServicePathpharmacy =
               new Select().From(SysWebServicePath.Schema)
                   .Where(SysWebServicePath.Columns.WebPathCode)
                   .IsEqualTo(globalVariables.PharmacyWebCode).ExecuteSingle<SysWebServicePath>();
                if (objServicePathpharmacy != null)
                {
                    globalVariables.PharmacyWebPath = objServicePathpharmacy.WebPathName;
                }
            }
        }

        public bool TT27_GuiDonThuoc(long idDonthuocTt)
        {
            try
            {
                //DataTable dt = 
                return true;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                return false;
            }
        }

        //public string  GetToken()
        //{
        //   return _pharmacyClient.GetToken();
        //}
        //public void lienthong_xoaphieunhap(string idPhieunhap, ref string eMessge)
        //{
        //    try
        //    {
        //        DataTable dt =
        //            SPs.ThuocLaydulieuinphieunhapxuat(Utility.Int32Dbnull(idPhieunhap)).GetDataSet().Tables[0];
        //        var objPhieuNhap = new phieu_nhap();
        //        if (dt.Rows.Count > 0)
        //        {
        //            log.Trace(dt.Rows.Count.ToString());
        //            objPhieuNhap.ma_phieu = Utility.sDbnull(idPhieunhap);
        //            objPhieuNhap.ma_co_so = ma_co_so;
        //            objPhieuNhap.ngay_nhap = Utility.sDbnull(dt.Rows[0]["lt_ngaynhap"]);
        //            objPhieuNhap.loai_phieu_nhap = 1;
        //            objPhieuNhap.ghi_chu = Utility.sDbnull(dt.Rows[0]["mota_them"]);
        //            objPhieuNhap.ten_co_so_cung_cap = Utility.sDbnull(dt.Rows[0]["ten_nha_ccap"]);
        //            var lichitiet = new List<chi_tiet>();
        //            foreach (DataRow row in dt.AsEnumerable())
        //            {
        //                var objChiTiet = new chi_tiet();
        //                objChiTiet.ma_thuoc = Utility.sDbnull(row["lt_mathuoc"]);
        //                objChiTiet.ten_thuoc = Utility.sDbnull(row["ten_thuoc"]);
        //                objChiTiet.so_lo = Utility.sDbnull(row["lt_so_lo"]);
        //                objChiTiet.ngay_san_xuat = "";
        //                objChiTiet.han_dung = Utility.sDbnull(row["lt_ngay_hethan"]);
        //                objChiTiet.so_dklh = Utility.sDbnull(row["lt_sodangky"]);
        //                objChiTiet.so_luong = Utility.DecimaltoDbnull(row["so_luong"]);
        //                objChiTiet.don_gia = Utility.DecimaltoDbnull(row["gia_nhap"]);
        //                objChiTiet.don_vi_tinh = Utility.sDbnull(row["ten_donvitinh"]);
        //                lichitiet.Add(objChiTiet);
        //            }
        //            objPhieuNhap.chi_tiet = lichitiet.ToArray();
        //            string a = _pharmacyClient.lienthong_xoaphieunhap(ma_co_so, idPhieunhap, ref eMessge);

        //        }
        //        else
        //        {
        //            eMessge = "Khong ton tai du lieu cua phieu";
        //            log.Trace("Khong ton tai du lieu cua phieu");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        eMessge = ex.Message;
        //        log.Trace(ex.Message);
        //    }
        //}
        //public void lienthong_phieunhap(string idPhieunhap, ref string eMessge)
        //{
        //    try
        //    {
        //        DataTable dt =
        //            SPs.ThuocLaydulieuinphieunhapxuat(Utility.Int32Dbnull(idPhieunhap)).GetDataSet().Tables[0];
        //        var objPhieuNhap = new phieu_nhap();
        //        if (dt.Rows.Count > 0)
        //        {
        //            log.Trace(dt.Rows.Count.ToString());
        //            objPhieuNhap.ma_phieu = Utility.sDbnull(idPhieunhap);
        //            objPhieuNhap.ma_co_so = ma_co_so;
        //            objPhieuNhap.ngay_nhap = Utility.sDbnull(dt.Rows[0]["lt_ngaynhap"]);
        //            objPhieuNhap.loai_phieu_nhap = 1;
        //            objPhieuNhap.ghi_chu = Utility.sDbnull(dt.Rows[0]["mota_them"]);
        //            objPhieuNhap.ten_co_so_cung_cap = Utility.sDbnull(dt.Rows[0]["ten_nha_ccap"]);
        //            var lichitiet = new List<chi_tiet>();
        //            foreach (DataRow row in dt.AsEnumerable())
        //            {
        //                var objChiTiet = new chi_tiet();
        //                objChiTiet.ma_thuoc = Utility.sDbnull(row["lt_mathuoc"]);
        //                objChiTiet.ten_thuoc = Utility.sDbnull(row["ten_thuoc"]);
        //                objChiTiet.so_lo = Utility.sDbnull(row["lt_so_lo"]);
        //                objChiTiet.ngay_san_xuat = "";
        //                objChiTiet.han_dung = Utility.sDbnull(row["lt_ngay_hethan"]);
        //                objChiTiet.so_dklh = Utility.sDbnull(row["lt_sodangky"]);
        //                objChiTiet.so_luong = Utility.DecimaltoDbnull(row["so_luong"]);
        //                objChiTiet.don_gia = Utility.DecimaltoDbnull(row["gia_nhap"]);
        //                objChiTiet.don_vi_tinh = Utility.sDbnull(row["ten_donvitinh"]);
        //                lichitiet.Add(objChiTiet);
        //            }
        //            objPhieuNhap.chi_tiet = lichitiet.ToArray();
        //            string a = _pharmacyClient.lienthong_themmoiphieunhap(objPhieuNhap, ref eMessge); 

        //        }
        //        else
        //        {
        //            eMessge = "Khong ton tai du lieu cua phieu";
        //            log.Trace("Khong ton tai du lieu cua phieu");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        eMessge = ex.Message;
        //        log.Trace(ex.Message);
        //    }
        //}
    }
}