using System;
using System.Data;
using System.IO;
using System.Transactions;
using System.Windows.Forms;
using SubSonic;
using VNS.Libs;
using VNS.HIS.DAL;
using NLog;
using VNS.Properties;

namespace VNS.HIS.BusRule.Classes
{
    public class noitru_TamungHoanung
    {
        private NLog.Logger log;
        public noitru_TamungHoanung()
        {
            log = LogManager.GetCurrentClassLogger();
        }

        public static decimal LaySoTienTamUng(string ma_luotkham, long id_benhnhan, short kieu_tamung)
        {
            decimal tongso = 0;
            StoredProcedure sp = SPs.NoitruTamungGetsotien(ma_luotkham, id_benhnhan, Utility.ByteDbnull(kieu_tamung));
            DataTable dt = sp.GetDataSet().Tables[0];
            tongso = Utility.DecimaltoDbnull(dt.Compute("SUM(so_tien)", ""),0);
            return tongso;
        }
        public static  bool NoptienTamung(NoitruTamung objTamung)
        {
            try
            {
                using (var scope = new TransactionScope())
                {
                    using (var sh = new SharedDbConnectionScope())
                    {
                        objTamung.MaCoso = globalVariables.MA_COSO;
                        objTamung.Save();
                        KcbLuotkham objKcbLuotkham = Utility.getKcbLuotkham(objTamung.IdBenhnhan, objTamung.MaLuotkham);
                        if (objKcbLuotkham != null)
                        { 
                            objKcbLuotkham.IsNew = false;
                            objKcbLuotkham.MarkOld();
                            if (Utility.ByteDbnull(objKcbLuotkham.TrangthaiNoitru, 0) == 1)
                            {
                                objKcbLuotkham.TrangthaiNoitru = 2;
                                objKcbLuotkham.Save();
                            }
                        }
                    }
                    scope.Complete();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public static DataTable BaocaoTamungHoanung(int IdTNV, string tungay, string denngay, short IdKhoanoitru, short IdDoituongKcb, byte kieutamung)
        {
            return SPs.BaocaoTamungHoanung(IdTNV, tungay, denngay, IdKhoanoitru, IdDoituongKcb, kieutamung).GetDataSet().Tables[0];

        }
        public static bool XoaTienTamung(NoitruTamung objTamung,bool VanConTamung,string lydohuy)
        {
            try
            {
                using (var scope = new TransactionScope())
                {
                    using (var sh = new SharedDbConnectionScope())
                    {
                        KcbLoghuy objHuy = new KcbLoghuy();
                        objHuy.IdBenhnhan = objTamung.IdBenhnhan;
                        objHuy.MaLuotkham = objTamung.MaLuotkham;
                        objHuy.LoaiphieuHuy = Utility.ByteDbnull(KieuThanhToan.KyQui);//0= hủy thanh toán;1= hủy phiếu chi;2= hủy tạm ứng
                        objHuy.LydoHuy = lydohuy;
                        objHuy.SotienHuy =Utility.DecimaltoDbnull( objTamung.SoTien,0);
                        objHuy.IdNhanvien = globalVariables.gv_intIDNhanvien;
                        objHuy.NgayHuy=globalVariables.SysDate;
                        objHuy.NguoiTao=globalVariables.UserName;
                        objHuy.NgayTao=globalVariables.SysDate;
                        objTamung.MaCoso = globalVariables.MA_COSO;
                        objHuy.IsNew=true;
                        objHuy.Save();

                        int record = new Update(NoitruTamung.Schema)
                       .Set(NoitruTamung.Columns.KieuTamung).EqualTo(KyQuiHoanQui.HuyKyQui)
                       .Set(NoitruTamung.Columns.NguoiSua).EqualTo(globalVariables.UserName)
                       .Set(NoitruTamung.Columns.NgaySua).EqualTo(THU_VIEN_CHUNG.GetSysDateTime())
                       .Set(NoitruTamung.Columns.LydoHuy).EqualTo(lydohuy)
                       .Where(NoitruTamung.Columns.Id).IsEqualTo(objTamung.Id).Execute();
                        if (record > 0)
                        {
                            NoitruPhieudieutri objNoitruPhieudieutri = Utility.getNoitruPhieudieutri(objTamung.IdBenhnhan, objTamung.MaLuotkham);
                            KcbLuotkham objKcbLuotkham = Utility.getKcbLuotkham(objTamung.IdBenhnhan, objTamung.MaLuotkham);
                            if (Utility.Byte2Bool(objKcbLuotkham.TrangthaiNoitru) && objNoitruPhieudieutri == null && !VanConTamung)//Chỉ update nếu là nội trú
                            {
                                objKcbLuotkham.IsNew = false;
                                objKcbLuotkham.TrangthaiNoitru = 1;
                                objKcbLuotkham.MarkOld();
                                objKcbLuotkham.Save();
                            }
                        }
                        //new Delete().From(NoitruTamung.Schema).Where(NoitruTamung.Columns.Id).IsEqualTo(objTamung.Id).Execute(); 

                        
                    }
                    scope.Complete();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool DathanhtoanhetNgoaitru(long id_benhnhan, string ma_luotkham)
        {
            try
            {
                DataTable dtData = SPs.KcbKiemtrathanhtoanhetDoituongDVTruockhinhapvien(id_benhnhan, ma_luotkham).GetDataSet().Tables[0];
                if (dtData == null) return true;
                return Utility.DecimaltoDbnull(dtData.Compute("SUM(bnhan_chitra)", "1=1"), 0) == 0;
            }
            catch (Exception ex)
            {
                return false;
                
            }
        }

        public static void InphieuTamung(DataTable m_dtReport, DateTime ngayin, int SoLienBienLai)
        {
            try
            {
                THU_VIEN_CHUNG.CreateXML(m_dtReport, "noitru_phieutamung.xml");
                if (m_dtReport.Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Warning);
                    return;
                }
                string tieude = "", reportname = "";
                var crpt = Utility.GetReport("noitru_phieutamung", ref tieude, ref reportname);
                if (crpt == null) return;

                MoneyByLetter moneyByLetter = new MoneyByLetter();
                var objForm = new frmPrintPreview(tieude, crpt, true, m_dtReport.Rows.Count > 0);
                Utility.UpdateLogotoDatatable(ref m_dtReport);

                crpt.SetDataSource(m_dtReport);
                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = "noitru_phieutamung";
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "TelePhone", globalVariables.Branch_Phone);
                Utility.SetParameterValue(crpt, "sMoneyLetter", moneyByLetter.sMoneyToLetter(Utility.Int32Dbnull(m_dtReport.Compute("SUM(so_tien)", "1=1"), 0).ToString()));
                Utility.SetParameterValue(crpt, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(ngayin));
                Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, ngayin));
                objForm.crptViewer.ReportSource = crpt;

                if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewPhieuTamung))
                {
                    objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
                    objForm.ShowDialog();
                }
                else
                {
                    objForm.addTrinhKy_OnFormLoad();
                    crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
                    crpt.PrintToPrinter(objForm.vPageCopy, false, 0, 0);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
           

        }
        public static DataTable NoitruInphieutamung(long idTamung)
        {
            try
            {
               return SPs.NoitruInphieutamung(idTamung).GetDataSet().Tables[0];
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
                return null;

            }
        }
    }
}
