using System;
using System.Data;
using System.IO;
using System.Transactions;
using CrystalDecisions.CrystalReports.Engine;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Class
{
    public class NghiOm
    {
        private readonly Logger _log;

        public NghiOm()
        {
            _log = LogManager.GetCurrentClassLogger();
        }

        public DataTable BaoCaoDanhSachNghiOm(DateTime tuNgay, DateTime denNgay, string maKhoaThucHien, int trangThai)
        {
            DataTable dt =
                SPs.BaocaoDanhsachThongtinNghiom(tuNgay, denNgay, maKhoaThucHien, trangThai).GetDataSet().Tables[0];
            return dt;
        }

        public void InBaoCaoNghiOm(DataTable mDtReport, string sTitleReport, string condition)
        {
            Utility.UpdateLogotoDatatable(ref mDtReport);
            string tieude = "", reportname = "";
            ReportDocument reportDocument = Utility.GetReport("baocao_danhsach_nghiom", ref tieude, ref reportname);
            if (reportDocument == null) return;
            ReportDocument crpt = reportDocument;
      
            var objForm = new frmPrintPreview(sTitleReport, crpt, true, mDtReport.Rows.Count > 0);
            try
            {
                mDtReport.AcceptChanges();
                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = "baocao_danhsach_nghiom";
                crpt.SetDataSource(mDtReport);
                Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
                Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt, "Condition", condition);
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky",
                    Utility.getTrinhky(objForm.mv_sReportFileName,
                        globalVariables.SysDate));
                objForm.crptViewer.ReportSource = crpt;
                objForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.ToString());
            }
            finally
            {
                Utility.FreeMemory(crpt);
            }
        }
        public void InPhieuChungNhan(DataTable mDtReport, string sTitleReport)
        {
            Utility.UpdateLogotoDatatable(ref mDtReport);
            string tieude = "", reportname = "";
            ReportDocument reportDocument = Utility.GetReport("nghiom_giaychungnhan", ref tieude, ref reportname);
            if (reportDocument == null) return;
            ReportDocument crpt = reportDocument;
            THU_VIEN_CHUNG.CreateXML(mDtReport, "nghiom_giaychungnhan.xml");
            var objForm = new frmPrintPreview(sTitleReport, crpt, true, mDtReport.Rows.Count > 0);
            try
            {
                mDtReport.AcceptChanges();
                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = "nghiom_giaychungnhan";
                crpt.SetDataSource(mDtReport);
                Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
                Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky",
                    Utility.getTrinhky(objForm.mv_sReportFileName,
                        globalVariables.SysDate));
                objForm.crptViewer.ReportSource = crpt;
                objForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.ToString());
            }
            finally
            {
                Utility.FreeMemory(crpt);
            }
        }

        public DataTable LayNghiomCapPhat(string userName)
        {
            return SPs.NghiomLaydanhsachNghiomDacapphatTheouser(userName).GetDataSet().Tables[0];
        }

        public int ThemMoiNghiOmLog(NghiomLog objNghiomLog)
        {
            int record = -1;
            try
            {
                using (var Scope = new TransactionScope())
                {
                    using (var dbScope = new SharedDbConnectionScope())
                    {
                        StoredProcedure sp =
                            SPs.NghiomLogsInsert(objNghiomLog.IdNghiomLog, objNghiomLog.IdCapphat,
                                objNghiomLog.MauNghiom,
                                objNghiomLog.KiHieu, objNghiomLog.MaQuyen, objNghiomLog.Serie,
                                objNghiomLog.IdBenhnhan, objNghiomLog.MaLuotkham, objNghiomLog.DonviLamviec,
                                objNghiomLog.ChandoanPpdt, objNghiomLog.NghiTungay, objNghiomLog.NghiDenngay,
                                objNghiomLog.NghiSongay,
                                objNghiomLog.HotenCha, objNghiomLog.HotenMe, globalVariables.gv_intIDNhanvien,
                                objNghiomLog.BacsyKhambenh, objNghiomLog.TrangThai, objNghiomLog.MaLydo,
                                objNghiomLog.GhiChu,
                                objNghiomLog.NgayCapphat, objNghiomLog.NgayTao, objNghiomLog.NguoiTao,
                                objNghiomLog.IpMaytao, objNghiomLog.MatheBhyt, objNghiomLog.MasoBhxh);
                        record = sp.Execute();
                        objNghiomLog.IdNghiomLog = Utility.Int64Dbnull(sp.OutputValues[0]); //Để update lại vào bảng thanh toán
                        //update bảng HoadonCapphat
                        new Update(NghiomCapphat.Schema).Set(NghiomCapphat.Columns.SerieHientai)
                            .EqualTo(objNghiomLog.Serie)
                            .Set(NghiomCapphat.Columns.TrangThai).EqualTo(1)
                            .Where(NghiomCapphat.Columns.IdCapphat).IsEqualTo(objNghiomLog.IdCapphat)
                            .Execute();
                        // hàm thực hiện việc khóa hóa đơn đỏ đã dùng
                        new Update(SysNghiomMau.Schema)
                            .Set(SysNghiomMau.Columns.KhoaLai).EqualTo(1)
                            .Where(SysNghiomMau.Columns.MauNghiom).IsEqualTo(objNghiomLog.MauNghiom)
                            .And(SysNghiomMau.Columns.MaQuyen).IsEqualTo(objNghiomLog.MaQuyen)
                            .And(SysNghiomMau.Columns.KiHieu).IsEqualTo(objNghiomLog.KiHieu)
                            .And(SysNghiomMau.Columns.SerieHientai)
                            .IsEqualTo(Utility.Int32Dbnull(objNghiomLog.Serie))
                            .Execute();
                        SqlQuery sqlQuery = new Select().From<NghiomMau>()
                                .Where(NghiomMau.Columns.MauNghiom)
                                .IsEqualTo(objNghiomLog.MauNghiom);
                        var objHoadonMau = sqlQuery.ExecuteSingle<NghiomMau>();
                        if (objHoadonMau != null)
                        {
                            if (Utility.Int64Dbnull(objHoadonMau.SerieCuoi) <= Utility.Int64Dbnull(objNghiomLog.Serie))
                            {
                                objHoadonMau.MarkOld();
                                objHoadonMau.TrangThai = 2; //nếu seris  vượt quá thi khoa lại
                                objHoadonMau.Save();
                            }
                        }
                    }
                    Scope.Complete();
                    return record;
                }
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return record;
            }
        }

        public int CapNhatNghiOmLog(NghiomLog objNghiomLog)
        {
            int record = -1;
            try
            {
                using (var Scope = new TransactionScope())
                {
                    using (var dbScope = new SharedDbConnectionScope())
                    {
                        StoredProcedure sp =
                            SPs.NghiomLogsUpdate(objNghiomLog.IdNghiomLog, objNghiomLog.IdCapphat,
                                objNghiomLog.MauNghiom,
                                objNghiomLog.KiHieu, objNghiomLog.MaQuyen, objNghiomLog.Serie,
                                objNghiomLog.IdBenhnhan, objNghiomLog.MaLuotkham, objNghiomLog.DonviLamviec,
                                objNghiomLog.ChandoanPpdt, objNghiomLog.NghiTungay, objNghiomLog.NghiDenngay,
                                objNghiomLog.NghiSongay,
                                objNghiomLog.HotenCha, objNghiomLog.HotenMe, globalVariables.gv_intIDNhanvien,
                                objNghiomLog.BacsyKhambenh, objNghiomLog.TrangThai, objNghiomLog.MaLydo,
                                objNghiomLog.GhiChu,
                                objNghiomLog.NgayCapphat, objNghiomLog.NgaySua, objNghiomLog.NguoiSua,
                                objNghiomLog.IpMaysua, objNghiomLog.MatheBhyt, objNghiomLog.MasoBhxh);
                           record = sp.Execute();
                    }
                    Scope.Complete();
                    return record;
                }
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return record;
            }
        }
    }
}