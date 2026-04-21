using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using VMS.Viettel.Pharmacy.Model;

namespace VMS.Viettel.Pharmacy
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "INghiomMau" in both code and config file together.
    [ServiceContract]
    public interface IPharmacy
    {
        [OperationContract]
        string GetToken();
        [OperationContract]
        string lienthong_themmoidonthuoc(don_thuoc objDonThuoc, ref string eMesssge);
        [OperationContract]
        string lienthong_capnhatdonthuoc(don_thuoc objDonThuoc, ref string eMessage);
        [OperationContract]
        string lienthong_xoadonthuoc(string ma_co_so, string ma_don_thuoc, ref  string eMesssge);
        [OperationContract]
        string lienthong_themmoihoadon(hoa_don objHoaDon, ref string eMesssge);
        [OperationContract]
        string lienthong_capnhathoadon(hoa_don objHoaDon, ref string eMesssge);

        [OperationContract]
        string lienthong_xoahoadon(string ma_co_so, string ma_hoa_don_co_so, ref string eMesssge);

        [OperationContract]
        string lienthong_themmoiphieunhap(phieu_nhap objPhieuNhap, ref  string eMessge);
        [OperationContract]
        string lienthong_capnhatphieunhap(RequestMethod method, phieu_nhap objPhieuNhap);
        [OperationContract]
        string lienthong_xoaphieunhap(string ma_co_so, string ma_phieu_nhap, ref string eMessge);

        [OperationContract]
        string lienthong_themmoiphieuxuat(phieu_xuat objphieuXuat, ref  string eMessge);
        [OperationContract]
        string lienthong_capnhatphieuxuat(phieu_xuat objphieuXuat, ref  string eMessge);

        [OperationContract]
        string lienthong_xoaphieuxuat(string ma_co_so, string ma_phieu_xuat, ref string eMessge);
    }
}