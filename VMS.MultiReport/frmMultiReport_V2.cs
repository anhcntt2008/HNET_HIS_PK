using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Janus.Windows.UI.Tab;
using VMS.HandyTools;
using VNS.Libs;
using Utility = VMS.HandyTools.Utility;

namespace VMS.MultiReport
{
    public partial class frmMultiReport_V2 : Form
    {
        private string sqlConn;
        private bool bIsAdmin;

        public frmMultiReport_V2()
        {
            InitializeComponent();
        }

        private void frmMultiReport_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                //if (e.Control)
                //    switch (e.KeyCode)
                //    {
                //        case Keys.F12 : splitContainer2.Panel2Collapsed = !splitContainer2.Panel2Collapsed;
                //            break;

                //    }
                //else
                switch (e.KeyCode)
                {
                    //case Keys.F2: FocusGridSearchInfo();
                    //    break;
                    case Keys.F3: btnSearch.PerformClick();
                        break;
                    case Keys.F5: csmReloadReportList.PerformClick();
                        break;
                    case Keys.Escape: cmdExit.PerformClick();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmMultiReport_Load(object sender, EventArgs e)
        {
            try
            {
                bIsAdmin = Utility.sDbnull(this.Tag).ToUpper().Contains("ADMIN");
                grdReportList.RootTable.Columns["MultiReport_IsAdmin"].Visible = bIsAdmin;
                splitContainer2.Panel2Collapsed = !bIsAdmin;
                dtpToDate.Value = dtpToDate.Value.AddDays(1).AddMilliseconds(-1);
                LoadReportList();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                cmdExit.PerformClick();
            }
            
        }

        private void LoadReportList()
        {
            DataTable dt =
                SqlUtility.GetDataSet(
                    string.Format(
                        "select * from D_Multi_Report where 1 = {0} or MultiReport_ID in (select ma_baocao From qhe_quyen_baocao Where id_nhanvien = {1} ) or Not Exists (select 1 from  qhe_quyen_baocao   Where id_nhanvien = {1} ) order by [MultiReport_Sequence]",
                        bIsAdmin ? 1 : 0, globalVariables.gv_intIDNhanvien)).Tables[0];
            grdReportList.DataSource = dt;
            grdReportList.MoveFirst();
        }

        List<string> arrTenThamSo = new List<string>();
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdReportList.CurrentRow == null)
                {
                    txtQuery.Text = string.Empty;
                    return;
                }
                if (grdReportList.CurrentRow.RowType != RowType.Record)
                {
                    txtQuery.Text = string.Empty;
                    return;
                }
                uiTab2.TabPages.Clear();
                string sQuery = Utility.sDbnull(grdReportList.GetValue("MultiReport_Query_String"));
                sQuery = sQuery.Replace("{TUNGAY}", dtpFromDate.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                sQuery = sQuery.Replace("{DENNGAY}", dtpToDate.Value.ToString("yyyy-MM-dd HH:mm:ss"));
                string[] arrThamSo = txtParameter.Text.Split(',');
                for (int i = 0; i < arrTenThamSo.Count(); i++)
                {
                    //So sánh số lượng tham số trong query và số lượng tham số được nhập vào
                    if (i < arrThamSo.Count()) sQuery = sQuery.Replace("{" + arrTenThamSo[i] + "}", arrThamSo[i]);
                    else
                    {
                        int idx = sQuery.IndexOf("{" + arrTenThamSo[i] + "}");
                        if (idx <= 0) sQuery = sQuery.Replace("{" + arrTenThamSo[i] + "}", "-1");
                        else if (sQuery[idx - 1].ToString() != "'") sQuery = sQuery.Replace("{" + arrTenThamSo[i] + "}", "-1");
                        else sQuery = sQuery.Replace("{" + arrTenThamSo[i] + "}", "");
                    }
                }
                string sQueryType = Utility.sDbnull(grdReportList.GetValue("MultiReport_Query_Type"));
                txtQuery.Text = sQuery;
                GenerateResult(sQuery, sQueryType);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void GenerateResult(string sQuery, string sQueryType)
        {
            if (sQueryType == "EXECUTE")
            {
                SqlUtility.ExecuteQuery(sQuery);
                Utility.ShowMsg("Thực hiện thành công !");
                return;
            }

            DataSet ds = SqlUtility.GetDataSet(sQuery);
            int count = 1;
            foreach (DataTable dtResult in ds.Tables)
            {
                UITabPage tabPage = new UITabPage();
                GridEX gridEx = new GridEX();
                gridEx.RecordNavigator = true;
                gridEx.FilterMode = FilterMode.Automatic;
                gridEx.FilterRowButtonStyle = FilterRowButtonStyle.ConditionOperatorDropDown;
                gridEx.FilterRowFormatStyle.BackColor = Color.FromArgb(255, 255, 192);
                gridEx.FilterRowUpdateMode = FilterRowUpdateMode.WhenValueChanges;
                gridEx.GroupByBoxVisible = false;
                gridEx.AllowEdit = InheritableBoolean.False;
                gridEx.RootTable = new GridEXTable();
                gridEx.Dock =  DockStyle.Fill;
                gridEx.RowHeaders = InheritableBoolean.True;
                tabPage.Controls.Add(gridEx);
                tabPage.Text = string.Format("Bảng {0}", count);
                count ++;
                uiTab2.TabPages.Add(tabPage);

                foreach (DataColumn dc in dtResult.Columns)
                {
                    GridEXColumn col = new GridEXColumn();
                    col.Key = Utility.sDbnull(dc.ColumnName);
                    col.DataMember = Utility.sDbnull(dc.ColumnName);
                    string[] arrStrings = dc.ColumnName.Split('#');
                    col.Caption = Utility.sDbnull(arrStrings[0]);
                    if (arrStrings.Count() > 1) col.Width = Utility.Int32Dbnull(arrStrings[1], 100);
                    if (arrStrings.Count() > 2) col.Visible = Utility.Int16Dbnull(arrStrings[2], -1) != 1;
                    col.FilterRowComparison = ConditionOperator.Contains;

                    gridEx.RootTable.Columns.Add(col);
                    if (col.Caption == "colColour")
                    {
                        GridEXFormatCondition condition = new GridEXFormatCondition();
                        condition.Column = col;
                        condition.Value1 = 1;
                        condition.FormatStyle.BackColor = Color.FromArgb(255, 255, 192);
                        gridEx.RootTable.FormatConditions.Add(condition);
                    }
                }
                gridEx.DataSource = dtResult;
            }
        }

        private void cmdExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (uiTab2.SelectedTab == null) return;
                GridEX grdResult = (GridEX)uiTab2.SelectedTab.Controls[0];
                if (grdResult.RowCount <= 0)
                {
                    Utility.ShowMsg("Không có dữ liệu !");
                    return;
                }

                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "xml files (*.xml)|*.xml|All files (*.*)|*.*";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    using (Stream s = File.Open(saveFileDialog1.FileName, FileMode.Create))
                    {
                        gridEXExporter1.GridEX = grdResult;
                        gridEXExporter1.Export(s);    

                    }
                    Utility.ShowMsg("Xuất XML thành công !");
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void csmReloadReportList_Click(object sender, EventArgs e)
        {
            LoadReportList();
        }

        private void grdReportList_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (grdReportList.CurrentRow == null)
                {
                    lblThamSo.Text = string.Empty; return;
                }
                if (grdReportList.CurrentRow.RowType != RowType.Record)
                {
                    lblThamSo.Text = string.Empty; return;
                }
                switch (Utility.sDbnull(grdReportList.GetValue("MultiReport_Query_Type")))
                {
                    case "GETDATATABLE" : btnSearch.Text = "Tìm kiếm (F3)"; break;
                    case "EXECUTE": btnSearch.Text = "Thực hiện (F3)"; break;
                }
                arrTenThamSo.Clear();
                string s = Utility.sDbnull(grdReportList.GetValue("MultiReport_Query_String")).Trim();
                txtQuery.Text = s;
                s = s.Replace("{TUNGAY}", "").Replace("{DENNGAY}", "");
                int idx = s.IndexOf('{');
                while (idx >=0)
                {
                    string sTenThamSo = s.Substring(idx + 1, s.IndexOf('}') - idx - 1);
                    if (!arrTenThamSo.Contains(sTenThamSo)) arrTenThamSo.Add(sTenThamSo);
                    s = s.Substring(s.IndexOf('}') + 1);
                    idx = s.IndexOf('{');
                }
                lblThamSo.Text = "* " + arrTenThamSo.Count + " tham số: " + string.Join(",", arrTenThamSo.ToArray());
                if (arrTenThamSo.Count <= 0) lblThamSo.Text = lblThamSo.Text.Replace(":", "");

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdExportExcelTemplate_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdReportList.CurrentRow == null) {return;}
                if (grdReportList.CurrentRow.RowType != RowType.Record) {return;}
                if (uiTab2.TabPages.Count <= 0)
                {
                    Utility.ShowMsg("Không có dữ liệu");
                    return;
                }
                DataSet dsConfig = SqlUtility.GetDataSet(string.Format("select * from D_Multi_Report_Sheet_Config where MultiReport_ID = {0} order by Sheet_Sequence" +
                                                                       "\r\n" +
                                                                       "select * from D_Multi_Report_Config where [MultiReport_ID] = {0} order by MultiReport_Config_ExcelColPosition",
                    grdReportList.GetValue("MultiReport_ID")));
                if (dsConfig.Tables[0].Rows.Count <= 0 | dsConfig.Tables[1].Rows.Count <= 0)
                {
                    Utility.ShowMsg("Cấu hình file Excel không đủ thông tin");
                    return;
                }
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "xls files (*.xls)|*.xls|All files (*.*)|*.*";
                if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;
                PerformSaveExcel(dsConfig, saveFileDialog1.FileName);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
     
        Microsoft.Office.Interop.Excel.Application oXL;
        Microsoft.Office.Interop.Excel._Workbook oWB;
        Microsoft.Office.Interop.Excel._Worksheet oSheet;
        Microsoft.Office.Interop.Excel.Range oRng;
        object misvalue = System.Reflection.Missing.Value;
        private void PerformSaveExcel(DataSet dsConfig, string fileName)
        {
            try
            {
                oXL = new Microsoft.Office.Interop.Excel.Application();
                oXL.Visible = false;
                oXL.DisplayAlerts = false;
                oWB = oXL.Workbooks.Add("");

                for (int idx = dsConfig.Tables[0].Rows.Count-1; idx >= 0; idx--)
                {
                    int tableIdx = Utility.Int16Dbnull(dsConfig.Tables[0].Rows[idx]["MultiReport_Config_Table_Index"]);
                    DataRow[] dtExcelConfigForTable = dsConfig.Tables[1].Select("MultiReport_Config_Table_Index = " + dsConfig.Tables[0].Rows[idx]["MultiReport_Config_Table_Index"]);
                    if (dtExcelConfigForTable.Any())
                    {
                        GridEX gridEx = (GridEX)uiTab2.TabPages[tableIdx - 1].Controls[0];
                        GridEXRow[] arrRow = gridEx.GetRows();
                        oSheet = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets.Add();
                        oSheet.Name = Utility.sDbnull(dsConfig.Tables[0].Rows[idx]["Sheet_Name"], "Bảng " + (idx + 1));
                        for (int i = 0; i < dtExcelConfigForTable.Count(); i++)
                        {
                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[1, i + 1];
                            oRng.Value = Utility.sDbnull(dtExcelConfigForTable[i]["MultiReport_Config_ExcelColName"]);
                            oRng.ColumnWidth = Utility.Int32Dbnull(dtExcelConfigForTable[i]["MultiReport_Config_ExcelColWidth"], 15);

                            string colName = Utility.sDbnull(dtExcelConfigForTable[i]["MultiReport_Config_SqlColName"]);
                            if (gridEx.RootTable.Columns.Contains(colName))
                            {
                                string colNumberFormat = Utility.sDbnull(dtExcelConfigForTable[i]["MultiReport_Config_ExcelColNumberFormat"]).Trim();
                                string colAggregateFunction = Utility.sDbnull(dtExcelConfigForTable[i]["MultiReport_Config_ExcelColAggregateFunction"]).Trim();
                                if (!string.IsNullOrEmpty(colNumberFormat)) oRng.EntireColumn.NumberFormat = colNumberFormat;
                                for (int j = 0; j < arrRow.Count(); j++)
                                {
                                    oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[j + 2, i + 1];
                                    oRng.Value = Utility.sDbnull(arrRow[j].Cells[colName].Value);
                                }
                                if (!string.IsNullOrEmpty(colAggregateFunction))
                                {
                                    oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[arrRow.Count() + 2, i + 1];
                                    string columnLetter = oRng.get_AddressLocal(true, false, Microsoft.Office.Interop.Excel.XlReferenceStyle.xlA1, misvalue, misvalue).Split('$')[0];
                                    if (!string.IsNullOrEmpty(columnLetter))
                                        oRng.Formula = string.Format("={0}({1}2:{1}{2})", colAggregateFunction, columnLetter, arrRow.Count()+1);
                                    //oRng.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft].LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                                }
                            }
                        }
                        oSheet.Application.ActiveWindow.SplitRow = 1;
                        oSheet.Application.ActiveWindow.FreezePanes = true;
                        oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[1, 1];
                        oRng.EntireRow.Font.Bold = true;
                        int vHeader_Blank_Row_Count = Utility.Int16Dbnull(dsConfig.Tables[0].Rows[idx]["Header_Blank_Row_Count"]);
                        if (vHeader_Blank_Row_Count > 0)
                        {
                            for (int i = 0; i < vHeader_Blank_Row_Count; i++)
                            {
                                oRng.EntireRow.Insert(Microsoft.Office.Interop.Excel.XlInsertShiftDirection.xlShiftDown);
                            }
                            oRng = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[1, 1];
                            oRng.Value = Utility.sDbnull(dsConfig.Tables[0].Rows[idx]["Header_Title"]);
                            oRng.Font.Size = 16;
                            oRng.Font.Bold = true;

                            Microsoft.Office.Interop.Excel.Borders border = oRng.Borders;
                            border[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeLeft].LineStyle =
                                Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                            border[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop].LineStyle =
                                Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                            border[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom].LineStyle =
                                Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                            border[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight].LineStyle =
                                Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                            int vHeader_Title_Cell_Count = Utility.Int16Dbnull(dsConfig.Tables[0].Rows[idx]["Header_Title_Cell_Count"]);
                            if (vHeader_Title_Cell_Count > 1)
                            {
                                oSheet.Range[oSheet.Cells[1, 1], oSheet.Cells[1, vHeader_Title_Cell_Count]].Merge();
                                oRng.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                            }
                        }
                    }
                }
                string[] arrSheetName = (from dr in dsConfig.Tables[0].AsEnumerable() select Utility.sDbnull(dr.Field<object>("Sheet_Name")))
                        .ToArray();
                foreach (Microsoft.Office.Interop.Excel._Worksheet sheet in oWB.Sheets)
                {
                    if (!arrSheetName.Contains(sheet.Name)) sheet.Delete();
                }
                //oSheet = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets["Sheet1"];if (oSheet !=null) oSheet.Delete();
                oXL.UserControl = false;
                oWB.SaveAs(fileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlExcel8, Type.Missing, Type.Missing,
                            false, false, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive,
                            Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);
                Utility.ShowMsg("Xuất Excel thành công !");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            finally
            {
                while (System.Runtime.InteropServices.Marshal.ReleaseComObject(oRng) != 0) { }
                oRng = null;
                while (System.Runtime.InteropServices.Marshal.ReleaseComObject(oSheet) != 0) { }
                oSheet = null;
                if (oWB != null) oWB.Close(Missing.Value, Missing.Value, Missing.Value);
                while (System.Runtime.InteropServices.Marshal.ReleaseComObject(oWB) != 0) { }
                oWB = null;
                if (oXL != null) oXL.Quit();
                while (System.Runtime.InteropServices.Marshal.ReleaseComObject(oXL) != 0) { }
                oXL = null;
                GC.WaitForPendingFinalizers();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
            //System.Diagnostics.Process.Start(fileName);
        }
    }
}
