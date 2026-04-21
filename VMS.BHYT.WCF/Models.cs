using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VMS.BHYT.WCF
{

    [DataContract]
    public class ApiToken
    {
        [DataMember]
        public string username { get; set; }
        [DataMember]
        public string password { get; set; }
    }

    public class KQTokenKey
    {
        public string maKetQua { get; set; }
        public ApiKey APIKey { get; set; }
    }

    public class ApiKey
    {
        [DataMember]
        public string access_token { get; set; }
        [DataMember]
        public string id_token { get; set; }
        [DataMember]
        public string token_type { get; set; }
        [DataMember]
        public string username { get; set; }
        [DataMember]
        public DateTime expires_in { get; set; }
    }

    public class KQGuiHoSoGiamDinh
    {
        public string maKetQua { get; set; }
        public string maGiaoDich { get; set; }
    }

    public class KQGuiHoSoTongHop
    {
        public string maKetQua { get; set; }
        public string maGiaoDich { get; set; }
    }

    public class KQGuiHoSoDanhMuc
    {
        public string maKetQua { get; set; }
        public string maGiaoDich { get; set; }
    }
    public class KQGuiHoSoChuyenTuyen
    {
        public string maKetQua { get; set; }
        public string maGiaoDich { get; set; }
    }

    [DataContract]
    public class ApiThe
    {
        [DataMember]
        public string ma_the { get; set; }
        [DataMember]
        public string ho_ten { get; set; }
        [DataMember]
        public string ngay_sinh { get; set; }
        [DataMember]
        public short gioi_tinh { get; set; }
        [DataMember]
        public string maCSKCB { get; set; }
        [DataMember]
        public string ngay_bd { get; set; }
        [DataMember]
        public string ngay_kt { get; set; }
    }

    [DataContract]
    public class ApiTheBHYT
    {
        [DataMember]
        public string maThe { get; set; }
        [DataMember]
        public string hoTen { get; set; }
        [DataMember]
        public string ngaySinh { get; set; }
        [DataMember]
        public short gioiTinh { get; set; }
        [DataMember]
        public string maCSKCB { get; set; }
        [DataMember]
        public string ngayBD { get; set; }
        [DataMember]
        public string ngayKT { get; set; }
    }

    [DataContract]
    public class ApiContent
    {
        public string token { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public short loaiHoSo { get; set; }
        public string maTinh { get; set; }
        public string maCSKCB { get; set; }
        public byte[] fileHS { get; set; }
    }
    [DataContract]

    public class KQNhanHoSoChuyenTuyen
    {
        public string maKetQua { get; set; }
        public string fileHoSoChuyenTuyen { get; set; }
    }

    [DataContract]
    public class ApiTheGuiHSCT
    {
        [DataMember]
        public string ma_the { get; set; }
        [DataMember]
        public string ho_ten { get; set; }
        [DataMember]
        public string ngay_sinh { get; set; }
        [DataMember]
        public short gioi_tinh { get; set; }
        [DataMember]
        public string cskcb_di { get; set; }
        [DataMember]
        public string cskcb_den { get; set; }
        [DataMember]
        public byte[] fileHS { get; set; }
    }
    [DataContract]
    public class ApiTheNhanHSCT
    {
        [DataMember]
        public string ma_the { get; set; }
        [DataMember]
        public string ho_ten { get; set; }
        [DataMember]
        public string ngay_sinh { get; set; }
        [DataMember]
        public short gioi_tinh { get; set; }
        [DataMember]
        public string cskcb_di { get; set; }
        [DataMember]
        public string cskcb_den { get; set; }
    }
      public class KQChiTietThe
    {
        public string hoTen { get; set; }
        public string gioiTinh { get; set; }
        public string ngaySinh { get; set; }
        public string diaChi { get; set; }
        public string maDKBD { get; set; }
        public string cqBHXH { get; set; }
        public string gtTheTu { get; set; }
        public string gtTheDen { get; set; }
        public string maKV { get; set; }
        public string ngayDu5Nam { get; set; }
    }
    public class KQNhanLichSuKCB
    {
        public string maKetQua { get; set; }
        public string maloi { get; set; }
        public List<LichSuKCB> dsLichSuKCB { get; set; }
        public KQChiTietThe ObjKqChiTietThe { get; set;}
    }
    public class LichSuKCB
    {
        public long maHoSo { get; set; }
        public string maCSKCB { get; set; }
        public string tuNgay { get; set; }
        public string denNgay { get; set; }
        public string tenBenh { get; set; }
        public string tinhTrang { get; set; }
        public string kqDieuTri { get; set; }
    }

    
    public class Xml29324
    {
        public long Id { get; set; }
        public string MaLk { get; set; }
        public int? Stt { get; set; }
        public string MaThuoc { get; set; }
        public string MaNhom { get; set; }
        public string TenThuoc { get; set; }
        public string DonViTinh { get; set; }
        public string HamLuong { get; set; }
        public string DuongDung { get; set; }
        public string LieuDung { get; set; }
        public string SoDangKy { get; set; }
        public double? SoLuong { get; set; }
        public long? DonGia { get; set; }
        public double? TyLe { get; set; }
        public long? ThanhTien { get; set; }
        public string MaKhoa { get; set; }
        public string MaBacSi { get; set; }
        public string MaBenh { get; set; }
        public DateTime? NgayYl { get; set; }
        public short? MaPttt { get; set; }
        public int CosokcbId { get; set; }
        public int? TinhthanhId { get; set; }
        public short Trangthai { get; set; }
        public long? HosoId { get; set; }
        public long? Xml19324Id { get; set; }
        public long? KygiamdinhId { get; set; }
        public string Mieuta { get; set; }
        public short? Status { get; set; }
        public int? ThuocId { get; set; }
        public bool isXuatToanTP { get; set; }
        public long xuattoan { get; set; }
    }
    public class Xml39324
    {
        public long Id { get; set; }
        public string MaLk { get; set; }
        public int? Stt { get; set; }
        public string MaDichVu { get; set; }
        public string MaVatTu { get; set; }
        public string MaNhom { get; set; }
        public string TenDichVu { get; set; }
        public string DonViTinh { get; set; }
        public double? SoLuong { get; set; }
        public long? DonGia { get; set; }
        public double? TyleTt { get; set; }
        public long? ThanhTien { get; set; }
        public string MaKhoa { get; set; }
        public string MaBacSi { get; set; }
        public string MaBenh { get; set; }
        public DateTime? NgayYl { get; set; }
        public DateTime? NgayKq { get; set; }
        public short? MaPttt { get; set; }
        public int CosokcbId { get; set; }
        public int? TinhthanhId { get; set; }
        public short Trangthai { get; set; }
        public string Mieuta { get; set; }
        public short? Status { get; set; }
        public long? HosoId { get; set; }
        public long? Xml19324 { get; set; }
        public long? KygiamdinhId { get; set; }
        public bool isXuatToanTP { get; set; }
        public long xuattoan { get; set; }
    }
    public class Xml49324
    {
        public long Id { get; set; }
        public string MaLk { get; set; }
        public int? Stt { get; set; }
        public string MaDichVu { get; set; }
        public string MaChiSo { get; set; }
        public string TenChiSo { get; set; }
        public string GiaTri { get; set; }
        public string MaMay { get; set; }
        public string MoTa { get; set; }
        public string KetLuan { get; set; }
        public string NgayKq { get; set; }
        public long? HosoId { get; set; }
        public long? KygiamdinhId { get; set; }
        public int? CosokcbId { get; set; }
        public int? TinhthanhId { get; set; }
        public short? Trangthai { get; set; }
        public string Mieuta { get; set; }
        public short? Status { get; set; }
        public long? Xml19324Id { get; set; }
        public bool isXuatToanTP { get; set; }
        public long xuattoan { get; set; }
    }
    public class Xml59324
    {
        public long Id { get; set; }
        public string MaLk { get; set; }
        public int? Stt { get; set; }
        public string DienBien { get; set; }
        public string HoiChan { get; set; }
        public string PhauThuat { get; set; }
        public string NgayYl { get; set; }
        public long? HosoId { get; set; }
        public long? KygiamdinhId { get; set; }
        public int? CosokcbId { get; set; }
        public int? TinhthanhId { get; set; }
        public short Trangthai { get; set; }
        public string Mieuta { get; set; }
        public short? Status { get; set; }
        public long? Xml19324Id { get; set; }
        public bool isXuatToanTP { get; set; }
        public long xuattoan { get; set; }
    }
    public class KQNhanDSGDDanhMucThang
    {
        [DataMember]
        public string maKetQua { get; set; }
        [DataMember]
        public List<GDDanhMuc> dsGDDanhMuc { get; set; }
    }
    public class GDDanhMuc
    {
        public string tenFile { get; set; }
        public string ngayTao { get; set; }
        public decimal dungLuong { get; set; }
    }
    [DataContract]
    public class KQNhanKQGDDanhMuc
    {
        [DataMember]
        public string maKetQua { get; set; }
        [DataMember]
        public string fileKQ { get; set; }
    }

    public class KQNhanKQTiepNhanHS
    {
        public string maKetQua { get; set; }
        public List<KQGuiHosoNgay> dsKQGuiHosoNgay { get; set; }
    }

    public class KQGuiHosoNgay
    {
        public string ngayGui { get; set; }
        public int tongSo { get; set; }
        public int soHSThanhCong { get; set; }
        public int soHSLoi { get; set; }
        public decimal tongTien { get; set; }
    }
    public class KQNhanChiTietHSLoiNgay
    {
        public string maKetQua { get; set; }
        public List<ThongTinHSLoi> dsHSLoi { get; set; }
    }
    public class ThongTinHSLoi
    {
        public string maGiaoDich { get; set; }
        public string mieuTa { get; set; }
        public string ngayGui { get; set; }
    }

    public class KQNhanChiTietLoiHS
    {
        public string maKetQua { get; set; }
        public List<ChiTietLoiHS> dsLoi { get; set; }
    }
    public class ChiTietLoiHS
    {
        public string maLoi { get; set; }
        public string moTaLoi { get; set; }
    }
    public class KQNhanDSDotGDThang
    {
        public string maKetQua { get; set; }
        public List<ChiTietDotGD> dsDotGD { get; set; }
    }

    public class ChiTietDotGD
    {
        public string tenDotGD { get; set; }
        public string maDotGD { get; set; }
        public short thangGD { get; set; }
        public short namGD { get; set; }
        public string loaiGD { get; set; }
        public string ngayTao { get; set; }
    }

    public class KQNhanKQGDHoSo
    {
        public string maKetQua { get; set; }
        public string fileBase64String { get; set; }
    }
    public class KQNhanQuyetToanThangQuy
    {
        public string maKetQua { get; set; }
        public string fileBase64String { get; set; }
    }

  

}

