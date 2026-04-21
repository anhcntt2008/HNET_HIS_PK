using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Transactions;
using VNS.HIS.DAL;
using VNS.Libs;
using SubSonic;
using NLog;
using VNS.Properties;
using System.Data;
namespace VNS.HIS.NGHIEPVU.THUOC
{

    public class Quaythuoc
    {
        private NLog.Logger log;
        public Quaythuoc()
        {
            log = NLog.LogManager.GetCurrentClassLogger();
        }
        public static DataTable QuaythuocLaydanhsachkhachhang(int? idbenhnhan, string patientName, DateTime? Tungay, DateTime? Denngay,int idKho, int kieuTimkiem)
        {
            return SPs.QuaythuocLaydanhsachkhachhang(idbenhnhan,
                   patientName,
                   Tungay,
                   Denngay,idKho,kieuTimkiem).GetDataSet().Tables[0];
        }
        public static DataTable QuaythuocLaydonthuockhachhang( int id_donthuoc)
        {
            return SPs.QuaythuocLaydonthuockhachhang(id_donthuoc).GetDataSet().Tables[0];
        }
        public static DataTable QuaythuocBaoCaobanthuocchitiet(DateTime? FromDate, DateTime? ToDate, int? IDKHOXUAT,
          int? iddoituong, int? Kieuthongke, string kieuthuoc_vt)
        {
            return SPs.QuaythuocBanthuocChitiet(FromDate, ToDate, IDKHOXUAT, iddoituong, Kieuthongke, kieuthuoc_vt).GetDataSet().Tables[0];
        }
        public static DataTable QuaythuocBaoCaoDoanhThu(DateTime? FromDate, DateTime? ToDate, int? IDKHOXUAT, int? iddoituong, int id_thuoc, int idloaithuoc, int idnhanvien)
        {
            return SPs.QuaythuocBaocaoDoanhthu(FromDate, ToDate, IDKHOXUAT, iddoituong, id_thuoc, idloaithuoc, idnhanvien).GetDataSet().Tables[0];
        }
        public ActionResult TralaiThuoc(KcbThanhtoan objPhieuchi, KcbLuotkham objLuotkham, List<Int64> lstIdChitiet,List<KcbThanhtoanChitiet>  arrKcbThanhtoanChitietHuy,   
            string malydohuy, string noidunghuy, string lydotratien, decimal sotientralai)
        {
            try
            {
                var option = new TransactionOptions();
                option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                option.Timeout = TimeSpan.FromMinutes(100);
                using (var scope = new TransactionScope())
                {
                    using (var sh = new SharedDbConnectionScope())
                    {
                        decimal TT_BN = 0m;
                        decimal TT_BNCT = 0m;
                        decimal TT_PT = 0m;
                        decimal TT_TT = 0m;
                        decimal TT_BHYT = 0m;
                        decimal TT_Chietkhau_Chitiet = 0m;
                        List<KcbThanhtoanChitiet> arrKcbThanhtoanChitietHuykt =
                            new Select().From(KcbThanhtoanChitiet.Schema)
                                .Where(KcbThanhtoanChitiet.Columns.IdChitiet).In(lstIdChitiet)
                                .ExecuteAsCollection<KcbThanhtoanChitietCollection>().ToList<KcbThanhtoanChitiet>();
                        //Thêm mới dòng thanh toán hủy
                     
                        objPhieuchi.IdNhanvienThanhtoan = globalVariables.gv_intIDNhanvien;
                        objPhieuchi.NgayThanhtoan = globalVariables.SysDate;
                        objPhieuchi.MaThanhtoan = THU_VIEN_CHUNG.TaoMathanhtoan(globalVariables.SysDate);
                        objPhieuchi.MaLydoHuy = malydohuy;
                        objPhieuchi.IsNew = true;
                        objPhieuchi.Save(); 
                            TT_BN = 0m;
                        TT_BNCT = 0m;
                        TT_PT = 0m;
                        TT_TT = 0m;
                        TT_BHYT = 0m;
                        TT_Chietkhau_Chitiet = 0;
                        if (arrKcbThanhtoanChitietHuykt.Count != arrKcbThanhtoanChitietHuy.Count)
                        {
                            return ActionResult.DataChanged;
                        }
                        List<KcbDonthuocChitiet> listdonthuocchitiet = new List<KcbDonthuocChitiet>();
                        List<Int64> listIdDonthuoc = new List<Int64>();
                        //Cập nhật các dòng chi tiết được chọn hủy về trạng thái hủy và các dịch vụ trong các bảng tương ứng theo id_loaithanhtoan
                        foreach (KcbThanhtoanChitiet objKcbThanhtoanChitiet in arrKcbThanhtoanChitietHuy)
                        {
                            if (Utility.DecimaltoDbnull(objKcbThanhtoanChitiet.SoLuong, 0) > 0)
                            {
                                if (!Utility.Byte2Bool(objKcbThanhtoanChitiet.TuTuc))
                                {
                                    TT_BHYT += objKcbThanhtoanChitiet.BhytChitra*Utility.DecimaltoDbnull(objKcbThanhtoanChitiet.SoLuong);
                                }
                                TT_Chietkhau_Chitiet += Utility.DecimaltoDbnull(objKcbThanhtoanChitiet.TienChietkhau, 0);
                                TT_PT += objKcbThanhtoanChitiet.PhuThu*Utility.DecimaltoDbnull(objKcbThanhtoanChitiet.SoLuong);
                                if (Utility.Byte2Bool(objKcbThanhtoanChitiet.TuTuc))
                                    TT_TT += objKcbThanhtoanChitiet.BnhanChitra*Utility.DecimaltoDbnull(objKcbThanhtoanChitiet.SoLuong);
                                else
                                    TT_BNCT += objKcbThanhtoanChitiet.BnhanChitra* Utility.DecimaltoDbnull(objKcbThanhtoanChitiet.SoLuong);
                                if (objKcbThanhtoanChitiet.IdLoaithanhtoan == 3)
                                {

                                    KcbDonthuocChitiet objKcbDonthuocChitiet = KcbDonthuocChitiet.FetchByID(objKcbThanhtoanChitiet.IdPhieuChitiet);
                                    if (!Utility.Coquyen("thuoc_quyen_tralai"))
                                    {
                                        if (objKcbDonthuocChitiet != null && !Utility.Byte2Bool(objKcbDonthuocChitiet.TrangThai))
                                        {
                                            return ActionResult.PresIsConfirmed;
                                        }
                                    }
                                    //if (!lines2.Contains(lines3.ToString()))
                                    //{
                                    //    lines2.AddRange(lines3.Distinct().ToArray());
                                    //} 
                                    if (objKcbDonthuocChitiet != null)
                                    {
                                        if (!listIdDonthuoc.Contains(Utility.Int64Dbnull(objKcbDonthuocChitiet.IdDonthuoc, -1)))
                                            listIdDonthuoc.Add(Utility.Int64Dbnull(objKcbDonthuocChitiet.IdDonthuoc, -1));
                                        listdonthuocchitiet.Add(objKcbDonthuocChitiet);
                                    }
                                  
                                  
                                } 

                                //objKcbThanhtoanChitiet.IdThanhtoanhuy = objPhieuchi.IdThanhtoan;
                                objKcbThanhtoanChitiet.IdThanhtoan = objPhieuchi.IdThanhtoan;
                                //Để biết dòng hủy này hủy cho chi tiết thanh toán nào
                                objKcbThanhtoanChitiet.TrangthaiHuy = 1;
                                objKcbThanhtoanChitiet.IsNew = true;
                                //objKcbThanhtoanChitiet.MarkOld();
                                objKcbThanhtoanChitiet.Save();
                            }
                         
                        }
                        TT_BN += TT_PT + TT_BNCT + TT_TT;
                        //Update lại tiền thanh toán
                        new Update(KcbThanhtoan.Schema)
                            .Set(KcbThanhtoan.Columns.TongTien).EqualTo(TT_BHYT + TT_BN)
                            .Set(KcbThanhtoan.Columns.BnhanChitra).EqualTo(TT_BNCT)
                            .Set(KcbThanhtoan.Columns.BhytChitra).EqualTo(TT_BHYT)
                            .Set(KcbThanhtoan.Columns.PhuThu).EqualTo(TT_PT)
                            .Set(KcbThanhtoan.Columns.TuTuc).EqualTo(TT_TT)
                            .Where(KcbThanhtoan.Columns.IdThanhtoan).IsEqualTo(objPhieuchi.IdThanhtoan).Execute();

                        var objPhieuthu = new KcbPhieuthu();
                        objPhieuthu.IdThanhtoan = objPhieuchi.IdThanhtoan;
                        objPhieuthu.IdBenhnhan = objPhieuchi.IdBenhnhan;
                        objPhieuthu.MaLuotkham = objPhieuchi.MaLuotkham;
                        objPhieuthu.NoiDung = noidunghuy;
                        objPhieuthu.SoluongChungtugoc = 1;
                        objPhieuthu.LoaiPhieuthu = Convert.ToByte(1); //0= phiếu thu tiền;1= phiếu chi
                        objPhieuthu.MaPhieuthu = THU_VIEN_CHUNG.GetMaPhieuThu(globalVariables.SysDate, 1);
                        objPhieuthu.NgayThuchien = globalVariables.SysDate;
                        objPhieuthu.SoTien = sotientralai;
                        objPhieuthu.SotienGoc = sotientralai;
                        objPhieuthu.MaLydoChietkhau = objPhieuchi.MaLydoChietkhau;
                        objPhieuthu.TienChietkhauchitiet = TT_Chietkhau_Chitiet;
                        objPhieuthu.TienChietkhau = objPhieuchi.TongtienChietkhau;
                        objPhieuthu.TienChietkhauhoadon = objPhieuthu.TienChietkhau - objPhieuthu.TienChietkhauchitiet;
                        objPhieuthu.NguoiNop = globalVariables.UserName;
                        objPhieuthu.TaikhoanCo = "";
                        objPhieuthu.TaikhoanNo = "";
                        objPhieuthu.NoiTru = objPhieuchi.NoiTru;
                        objPhieuthu.LydoNop = lydotratien;
                        objPhieuthu.IdKhoaThuchien = globalVariables.idKhoatheoMay;
                        objPhieuthu.IdNhanvien = globalVariables.gv_intIDNhanvien;
                        objPhieuthu.IsNew = true;
                        objPhieuthu.Save();  
                         string eMessga = "";
                            foreach (long idDonthuoc in listIdDonthuoc)
                            {
                                KcbDonthuoc objDonthuoc = KcbDonthuoc.FetchByID(idDonthuoc);

                                List<KcbDonthuocChitiet> lstChitiet = new Select().From(KcbDonthuocChitiet.Schema) 
                                                          .Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(idDonthuoc)
                                                          .And(KcbDonthuocChitiet.Columns.SluongTralai).IsGreaterThan(0).ExecuteTypedList<KcbDonthuocChitiet>();
                                if (objDonthuoc != null && lstChitiet.Count > 0)
                                {
                                    ActionResult actionResult = new XuatThuoc().TrathuocBenhNhan(idDonthuoc, lstChitiet, globalVariables.SysDate, ref eMessga);
                                    switch (actionResult)
                                    {
                                        case ActionResult.Success:
                                            log.Trace(string.Format("Trả thuốc thành công {0}", objDonthuoc.IdDonthuoc));
                                            break;
                                        case ActionResult.NotEnoughDrugInStock:
                                            return actionResult;
                                    }
                                }
                            }
                        // // tra lai thuoc 
                        //if (THU_VIEN_CHUNG.Laygiatrithamsohethong_off("QUAYTHUOC_THANHTOAN_TUDONG_CAPPHAT", "0", false) == "1")
                        //{
                           
                        //}
                         

                    }
                    scope.Complete();
                    return ActionResult.Success;
                }
              
            }
            catch (Exception ex)
            {
                log.Trace(ex);
                return ActionResult.Error;
            }
        }
    }
 }
