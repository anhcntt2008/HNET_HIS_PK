using System;
using System.Data;
using System.Transactions;
using CrystalDecisions.CrystalReports.Engine;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace newBus.Ngoaitru
{
    public class KCB_GUIMAU
    {
        private readonly Logger log;

        public KCB_GUIMAU()
        {
            log = LogManager.GetLogger("KCB_GUIMAU");
        }
        public ActionResult Mau_ThemMoiLichhen(KcbLichhenTraketqua objKcbLichhenTraketqua, ref long id)
        {
            try
            {
                using (var scope = new TransactionScope())
                {
                    using (var dbscope = new SharedDbConnectionScope())
                    {
                        objKcbLichhenTraketqua.IsNew = true;
                        objKcbLichhenTraketqua.Save();
                        id = objKcbLichhenTraketqua.Id;
                    }
                    scope.Complete();
                    return ActionResult.Success;
                }
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
                return ActionResult.Error;
            }
        }
        public ActionResult Mau_CapnhatLichHen(KcbLichhenTraketqua objKcbLichhenTraketqua)
        {
            try
            {
                using (var scope = new TransactionScope())
                {
                    using (var dbscope = new SharedDbConnectionScope())
                    {
                        objKcbLichhenTraketqua.MarkOld();
                        objKcbLichhenTraketqua.IsNew = false;
                        objKcbLichhenTraketqua.Save();
                    }
                    scope.Complete();
                    return ActionResult.Success;
                }
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
                return ActionResult.Error;
            }
        }
        public ActionResult Mau_ThemMoiBBTuChoi(KcbBienbanTuchoi objBienbanTuchoi, ref long id)
        {
            try
            {
                using (var scope = new TransactionScope())
                {
                    using (var dbscope = new SharedDbConnectionScope())
                    {
                        objBienbanTuchoi.IsNew = true;
                        objBienbanTuchoi.Save();
                        id = objBienbanTuchoi.Id;
                    }
                    scope.Complete();
                    return ActionResult.Success;
                }
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
                return ActionResult.Error;
            }
        }

        public ActionResult Mau_CapnhatBBTuChoi(KcbBienbanTuchoi objBienbanTuchoi)
        {
            try
            {
                using (var scope = new TransactionScope())
                {
                    using (var dbscope = new SharedDbConnectionScope())
                    {
                        objBienbanTuchoi.MarkOld(); 
                        objBienbanTuchoi.IsNew = false;
                        objBienbanTuchoi.Save();
                    }
                    scope.Complete();
                    return ActionResult.Success;
                }
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
                return ActionResult.Error;
            }
        }
        public void Mau_InLichHenTraKetQua(DataTable mDtReport, string sTitleReport, string khoGiay)
        {
            var reportDocument = new ReportDocument();
            string tieude = "", reportname = "";
            switch (khoGiay)
            {
                case "A4":
                    reportDocument = Utility.GetReport("mau_lichhen_traketqua_A4", ref tieude, ref reportname);
                    break;
                case "A5":
                    reportDocument = Utility.GetReport("mau_lichhen_traketqua_A5", ref tieude, ref reportname);
                    break;
            }
            if (reportDocument == null) return;

            ReportDocument crpt = reportDocument;
            var objForm = new frmPrintPreview(sTitleReport, crpt, true, mDtReport.Rows.Count > 0);
            try
            {
                mDtReport.AcceptChanges();
                crpt.SetDataSource(mDtReport);
                Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
                Utility.SetParameterValue(crpt, "sTitleReport", sTitleReport);
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
                objForm.crptViewer.ReportSource = crpt;
                objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInPhieuKCB, 0);
                objForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }
        public void Mau_InBienBanTuChoi(DataTable mDtReport, string sTitleReport, string khoGiay)
        {
            var reportDocument = new ReportDocument();
            string tieude = "", reportname = "";
            switch (khoGiay)
            {
                case "A4":
                    reportDocument = Utility.GetReport("mau_bienban_tuchoi_A4", ref tieude, ref reportname);
                    break;
                case "A5":
                    reportDocument = Utility.GetReport("mau_bienban_tuchoi_A5", ref tieude, ref reportname);
                    break;
            }
            if (reportDocument == null) return;

            ReportDocument crpt = reportDocument;
            var objForm = new frmPrintPreview(sTitleReport, crpt, true, mDtReport.Rows.Count > 0);
            try
            {
                mDtReport.AcceptChanges();
                crpt.SetDataSource(mDtReport);
                Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
                Utility.SetParameterValue(crpt, "sTitleReport", sTitleReport);
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName,  globalVariables.SysDate));
                objForm.crptViewer.ReportSource = crpt;
                objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInPhieuKCB, 0);
                objForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }
    }
}