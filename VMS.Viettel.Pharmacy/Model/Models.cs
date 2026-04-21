using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace VMS.Viettel.Pharmacy.Model
{
    public class account
    {
        public string usr { get; set; }
        public string pwd { get; set; }
    }
      public class APiTokenKey
      {
          [DataMember]
          public string code { get; set; }

          [DataMember]
          public string message { get; set; }
          [DataMember]
          public data data { get; set; } 
      }

      public class data
      {
          [DataMember]
          public string token { get; set; }

          [DataMember]
          public string token_type { get; set; }
      }
      public enum RequestMethod
      {
          GET = 1,
          POST = 2,
          PUT = 3,
          DELETE = 4
      }
    public class thong_tin_don_vi
    {
        public string ma_co_so_kcb { get; set; }
        public string ten_co_so_kcb { get; set; }
    }

    public class thong_tin_benh_nhan
    {
        public string ma_benh_nhan { get; set; }
        public string ho_ten { get; set; }
        public int tuoi_benh_nhan { get; set; }
        public int gioi_tinh { get; set; }
        public decimal can_nang { get; set; }
        public int chieu_cao { get; set; }
        public string dia_chi { get; set; }
    }

    public class thong_tin_benh
    {
        public string ma_benh { get; set; }
        public string ten_benh { get; set; }
    }

    public class thong_tin_don_thuoc
    {
        public string ma_thuoc { get; set; }
        public string ten_thuoc { get; set; }
        public string don_vi_tinh { get; set; }
        public string ham_luong { get; set; }
        public string duong_dung { get; set; }
        public string lieu_dung { get; set; }
        public string so_dang_ky { get; set; }
        public decimal so_luong { get; set; }
     
    }
    public class don_thuoc
    {
        public string ma_don_thuoc_co_so_kcb { get; set; }
        public thong_tin_don_vi ObjthongTinDonVi { get; set; }
        public thong_tin_benh_nhan ObjThongTinBenhNhan { get; set; }
        public thong_tin_benh ObjThongTinBenh { get; set; }
        public List<thong_tin_don_thuoc> ObjThongTinDonThuoc { get; set; }
        public string ngay_ke_don { get; set; } //Ngày kê đơn. Đinh dạng yyyyMMddHHmm
        public string mess { get; set; } 
        public string ma_don_thuoc_quoc_gia { get; set; } 
    }

    public class hoa_don_chi_tiet
    {
        public string ma_thuoc { get; set; }
        public string ten_thuoc { get; set; }
        public int so_lo { get; set; }
        public int ngay_san_xuat { get; set; } // Ngày sản xuất thuốc. Định dạng: yyyyMMdd
        public decimal han_dung { get; set; } //Hạn dùng thuốc. Định dạng: yyyyMMdd
        public int don_vi_tinh { get; set; }
        public string ham_luong { get; set; }
        public decimal so_luong { get; set; }
        public decimal don_gia { get; set; }
        public decimal thanh_tien { get; set; }
        public decimal ty_le_quy_doi { get; set; }
    }
    public class hoa_don
    {
        public string ma_hoa_don { get; set; }
        public string ma_co_so { get; set; }
        public string ma_don_thuoc_quoc_gia { get; set; }
        public string ngay_ban { get; set; } //x	Ngày bán. Định dạng: yyyyMMdd
        public string ho_ten_nguoi_ban { get; set; }
        public string ho_ten_khach_hang { get; set; }
        public List<hoa_don_chi_tiet> ObjhHoaDonChiTiet { get; set; }
        public string mess { get; set; } 
        public string ma_hoa_don_quocgia { get; set; } 
    }

    public class chi_tiet
    {
        public string ma_thuoc { get; set; }
        public string ten_thuoc { get; set; }
        public string so_lo { get; set; }
        public string ngay_san_xuat { get; set; }
        public string han_dung { get; set; }
        public string so_dklh { get; set; }
        public decimal so_luong { get; set; }
        public decimal don_gia { get; set; }
        public string don_vi_tinh { get; set; }
    }
    public class phieu_nhap
    {
        public string ma_phieu { get; set; }
        public string ma_co_so { get; set; }
        public string ngay_nhap { get; set; }
        public int loai_phieu_nhap { get; set; } // 1: Nhập từ nhà cung cấp; 2: Khách trả; 3: Nhập tồn
        public string ghi_chu { get; set; }
        public string ten_co_so_cung_cap { get; set; } 
        public List<chi_tiet> chi_tiet { get; set; }
        public string mess { get; set; }  

    }
    public class phieu_xuat
    {
        public string ma_phieu { get; set; }
        public string ma_co_50 { get; set; }
        public string ngay_xuat { get; set; }
        public int loai_phieu_xuat { get; set; } //2: Xuất trả nhà cung cấp; 3: Xuất hủy
        public string ghi_chu { get; set; }
        public string ten_co_so_nhan { get; set; }
        public List<chi_tiet> ObjChiTiet { get; set; }
        public string mess { get; set; }

    }
}