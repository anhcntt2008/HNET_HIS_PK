using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using VNS.Libs;
using VNS.Properties;

namespace VMS.HIS.GoiKham.Classsess
{
    public static class GoikhamBussiness 
    {
        public static void InPhieuQuanLyGoi(DataTable m_dtReport, string printerName, DateTime ngayin)
        {
            Utility.UpdateLogotoDatatable(ref m_dtReport);
            var crpt = new ReportDocument();
            string path = "";
            var reportCode = "GOI_PHIEUQUANLY";
            string tieude = "", reportname = "";
            path = Utility.sDbnull(Utility.GetReport(reportCode, ref tieude, ref reportname));
            if (File.Exists(path))
            {
                crpt.Load(path);
            }
            else
            {
                Utility.ShowMsg(string.Format("Không tìm thấy File {0}", path), "Thông báo không tìm thấy File",
                    MessageBoxIcon.Warning);
                return;
            }
            var objForm = new frmPrintPreview("Phiếu quản lý gói", crpt, true, m_dtReport.Rows.Count <= 0 ? false : true);
            try
            {
                m_dtReport.AcceptChanges();
                crpt.SetDataSource(m_dtReport);
                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = reportCode;
                crpt.SetDataSource(m_dtReport.DefaultView);
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "Telephone", globalVariables.Branch_Phone);
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
                Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, ngayin));
                objForm.crptViewer.ReportSource = crpt;
                if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInBienlai))
                {
                    objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
                    objForm.ShowDialog();
                }
                else
                {
                    objForm.addTrinhKy_OnFormLoad();
                    crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
                    crpt.PrintToPrinter(1, false, 0, 0);
                }

            }
            catch (Exception ex)
            {
                if (globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(ex.ToString());
                }
            }
            finally
            {
                crpt.Dispose();
                objForm.Dispose();

            }
        }
    }
}
