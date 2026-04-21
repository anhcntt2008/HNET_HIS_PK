using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Printing;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using VMS.HIS.KSK.Classess;
using VNS.HIS.DAL;
using VNS.Libs;
using SubSonic;

namespace VMS.HIS.KSK.Forms
{
    public partial class frmPrintMany : Form
    {
        private DataSet ds;
        private DataTable _dtDmucKhachHang = new DataTable();
        private DataTable _dtsolo = new DataTable();
        private BussinessKsk _bussinessKsk = new BussinessKsk();
        public DataTable dtPrintingStatus = new DataTable();
        public BackgroundWorker WorkerPrint = new BackgroundWorker();
        public PrintDocument printDocument = new PrintDocument();
        public DataSet dsPrinting = new DataSet();
        private NLog.Logger _log;
        public string CurrentPrinterName; 

        public frmPrintMany()
        {
            InitializeComponent(); 
            Utility.SetVisualStyle(this);
            dtpDateFrom.Value = dtpDateTo.Value = dtpngayin.Value  = globalVariables.SysDate; 
            dtPrintingStatus.Columns.Add("so_hoso");
            dtPrintingStatus.Columns.Add("Barcode");
            dtPrintingStatus.Columns.Add("ten_benhnhan");
            dtPrintingStatus.Columns.Add("id_benhnhan");
            dtPrintingStatus.Columns.Add("PrinterName");
            dtPrintingStatus.Columns.Add("PrintData", typeof(List<DataRow>));
        }
        private void cboPrinter_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                //Thay đổi tên máy in ở file cấu hình
                CurrentPrinterName = cboPrinter.SelectedValue.ToString();
                File.WriteAllText(@"CAUHINH\Printer.txt", CurrentPrinterName);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void LoadPrinter()
        {
            try
            {
                if (!File.Exists(@"CAUHINH\Printer.txt"))
                {
                    using (StreamWriter sw = File.CreateText(@"CAUHINH\Printer.txt"))
                    {
                        sw.Write(printDocument.PrinterSettings.PrinterName);
                    }
                }
                CurrentPrinterName = File.ReadAllText(@"CAUHINH\Printer.txt");

                PrinterSettings.StringCollection allPrinters = PrinterSettings.InstalledPrinters;

                var lstPriters = new DataTable();
                lstPriters.Columns.Add("PrinterName");
                foreach (string allPrinter in allPrinters)
                {
                    DataRow row = lstPriters.NewRow();
                    row["PrinterName"] = allPrinter;
                    lstPriters.Rows.Add(row);
                }
                cboPrinter.DataSource = lstPriters;
                cboPrinter.DisplayMember = "PrinterName";
                cboPrinter.ValueMember = "PrinterName";
                cboPrinter.SelectedValue = CurrentPrinterName;

                cboPrinter.SelectedValueChanged += cboPrinter_SelectedValueChanged;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void txtDoanhNghiep__OnEnterMe()
        {
            if (Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1) <= 0) return;
            _dtsolo = new Select().From(KskDanhmucSolo.Schema).Where(KskDanhmucSolo.Columns.IdKhachhang).IsEqualTo(Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1)).ExecuteDataSet().Tables[0];
            txtsolo.Init(_dtsolo,
                 new List<string>
                    {
                        KskDanhmucSolo.Columns.Id,
                        KskDanhmucSolo.Columns.MaSolo,
                        KskDanhmucSolo.Columns.TenSolo
                    });
            txtsolo.SetId(-1);
        }

        private void txtDoanhNghiep_Leave(object sender, EventArgs e)
        {
            if (Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1) <= 0) return;
            _dtsolo = new Select().From(KskDanhmucSolo.Schema).Where(KskDanhmucSolo.Columns.IdKhachhang).IsEqualTo(Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1)).ExecuteDataSet().Tables[0];
            txtsolo.Init(_dtsolo,
                 new List<string>
                    {
                        KskDanhmucSolo.Columns.Id,
                        KskDanhmucSolo.Columns.MaSolo,
                        KskDanhmucSolo.Columns.TenSolo
                    });
            txtsolo.SetId(-1);
        }
        private void btnSearchModification_Click(object sender, EventArgs e)
        {
            try
            {
                ds = _bussinessKsk.Timkiemdanhsachketqua(dtpDateFrom.Value, dtpDateTo.Value,
                    Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1), Utility.sDbnull(txtsolo.MyCode, ""));
                DataTable dtList = ds.Tables[0];
                Utility.SetDataSourceForDataGridEx_Basic(grdPatients, dtList, true, true, "", "");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            } 
        }
        private void PrintAction(GridEXRow[] arrCheckedRow)
        {
            try
            {
                string strPatientId = string.Join(",", (from grdEx in arrCheckedRow
                                                        select Utility.sDbnull(grdEx.Cells["id_benhnhan"].Value)).ToArray
                                                           ());

                DataTable dtPatientInfo = SPs.KskLaythongtinKetqua(strPatientId, dtpDateFrom.Value.Date, dtpDateTo.Value.Date). GetDataSet().Tables[0];
                foreach (GridEXRow row in arrCheckedRow)
                {
                    DataRow dataRow = dtPrintingStatus.NewRow();
                    dataRow["so_hoso"] = Utility.sDbnull(row.Cells["so_hoso"].Value);
                    dataRow["barcode"] = Utility.sDbnull(row.Cells["barcode"].Value);
                    dataRow["ten_benhnhan"] = Utility.sDbnull(row.Cells["ten_benhnhan"].Value);
                    dataRow["id_benhnhan"] = Utility.sDbnull(row.Cells["id_benhnhan"].Value);
                    GridEXRow row1 = row;
                    List<DataRow> dt = (from dr in dtPatientInfo.AsEnumerable()
                                        where Utility.sDbnull(dr["id_benhnhan"]) == Utility.sDbnull(row1.Cells["id_benhnhan"].Value)
                                        select dr).ToList();
                    dataRow["PrinterName"] = Utility.sDbnull(cboPrinter.SelectedValue);
                    dataRow["PrintData"] = dt;
                    dtPrintingStatus.Rows.Add(dataRow);
                }
                grdPrintingStatus.DataSource = dtPrintingStatus;
                if (!WorkerPrint.IsBusy)
                {
                    WorkerPrint.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi: " + ex);
            }
        }
        private void grdPatientList_ColumnButtonClick(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            try
            {
                //Tick nút chọn để in từng bệnh nhân
                if (grdPatients.CurrentColumn.Key == "BtnChon")
                {
                    PrintAction(new[] { grdPatients.CurrentRow });
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private bool CheckPrinterStatus(PrintQueue printer)
        {
            try
            {
                printer.Refresh();
                //Nếu không có tài liệu chờ in trả về tình trạng sẵn sàng
                if (printer.NumberOfJobs <= 0) return true;
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private void PerformPrint()
        {
            try
            {
                if (((List<DataRow>)dtPrintingStatus.Rows[0]["PrintData"]).Count <= 0)
                {
                    dtPrintingStatus.Rows.RemoveAt(0);
                    return;
                } 
               
                DataTable dtPrint = ((List<DataRow>)dtPrintingStatus.Rows[0]["PrintData"]).CopyToDataTable();
                 // thuc hien Print  
                string barcode = Utility.sDbnull(dtPrint.Rows[0]["barcode"], "");
                string sohoso = Utility.sDbnull(dtPrint.Rows[0]["so_hoso"], "");
                string ten_benhnhan = Utility.sDbnull(dtPrint.Rows[0]["ten_benhnhan"], "");
                string bophan = Utility.sDbnull(dtPrint.Rows[0]["bo_phan"], "");
                string pathBophan = txtPath.Text.Trim();
                if (chktachbophan.Checked)
                {
                    pathBophan = string.Format("{0}\\{1}", txtPath.Text.Trim(), bophan);
                }
                if (!Directory.Exists(pathBophan)) Directory.CreateDirectory(pathBophan);
                string fileName = string.Format("{0}\\{1}_{2}.pdf", pathBophan, sohoso, Utility.UnSignedCharacter(ten_benhnhan));
                _bussinessKsk.InKetQuaKham(dtPrint, dtpngayin.Value, true, chkPdf.Checked, fileName);
                dtPrintingStatus.Rows.RemoveAt(0);
                dtPrintingStatus.AcceptChanges();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void BwPerformPrint(object sender, DoWorkEventArgs e)
        {
            var ps = new PrintServer();
            PrintQueueCollection myPrintQueues = ps.GetPrintQueues();
            //Lấy máy in để xử lý trạng thái

            try
            {
                while (dtPrintingStatus.Rows.Count > 0)
                {
                    PrintQueue printer =
                        (from m in myPrintQueues
                         where m.Name.Equals(dtPrintingStatus.Rows[0]["PrinterName"].ToString())
                         select m).FirstOrDefault();
                    if (CheckPrinterStatus(printer))
                    {
                        PerformPrint();
                    }
                    else
                    {
                        Thread.Sleep(3000);
                    }
                }
                dsPrinting.Clear();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void frmPrintMany_Load(object sender, EventArgs e)
        {
            try
            {
                LoadPrinter();
                if (File.Exists(Application.StartupPath + "\\PathPDF.txt"))
                {
                    string readText = File.ReadAllText(Application.StartupPath + "\\PathPDF.txt");
                    txtPath.Text = readText.Trim();
                }
                else
                {
                    txtPath.Text = @"C:";
                }
                _dtDmucKhachHang = new Select().From(KskDmucKhachhang.Schema).ExecuteDataSet().Tables[0];
                txtDoanhNghiep.Init(_dtDmucKhachHang,
                    new List<string>
                    {
                        KskDmucKhachhang.Columns.IdKhachHang,
                        KskDmucKhachhang.Columns.MaKhachHang,
                        KskDmucKhachhang.Columns.TenKhachHang
                    });
                txtDoanhNghiep.SetId(-1);
                WorkerPrint.DoWork += BwPerformPrint;
                WorkerPrint.RunWorkerCompleted += BwRunWorkerPrintCompleted;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void BwRunWorkerPrintCompleted(object sender, RunWorkerCompletedEventArgs runWorkerCompletedEventArgs)
        {
            //Utility.ShowMsg("Bạn đã in thành công", "Thông báo");
        }
        private void chkpdf_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPdf.Checked)
            {
                txtPath.Visible = cmdPath.Visible = true;
            }
            else
            {
                txtPath.Visible = cmdPath.Visible = false;
            }
        }

        private void cmdPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdPatients.GetCheckedRows().Any())
                {
                    PrintAction(grdPatients.GetCheckedRows());
                    grdPrintingStatus.MoveTo(0);
                }
                else
                {
                    Utility.ShowMsg("Bạn chưa chọn bản ghi nào để in", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void RemovePrintQueue(bool removeAll)
        {
            try
            {
                if (removeAll)
                {
                    dtPrintingStatus.Clear();
                }
                else
                {
                    DataRow currentRow = (from ps in dtPrintingStatus.AsEnumerable()
                                          where
                                              ps["id_benhnhan"].ToString().Equals(
                                                  grdPrintingStatus.CurrentRow.Cells["id_benhnhan"].Value)
                                          select ps).FirstOrDefault();
                    if (currentRow != null) dtPrintingStatus.Rows.Remove(currentRow);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void grdPrintingStatus_ColumnButtonClick(object sender, ColumnActionEventArgs e)
        {
            try
            {
                //Xóa 1 bệnh nhân trong hàng đợi in
                if (grdPrintingStatus.CurrentColumn.Key == "BtnCancel")
                {
                    RemovePrintQueue(false);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdPreview_Click(object sender, EventArgs e)
        {
            try
            {
                string strPatientId = Utility.sDbnull(grdPatients.CurrentRow.Cells["id_benhnhan"].Value);
                DataTable dtPrint = SPs.KskLaythongtinKetqua(strPatientId, dtpDateFrom.Value.Date, dtpDateTo.Value.Date).GetDataSet().Tables[0];
                string barcode = Utility.sDbnull(dtPrint.Rows[0]["Barcode"], "");
                string sohoso = Utility.sDbnull(dtPrint.Rows[0]["so_hoso"], "");
                string ten_benhnhan = Utility.sDbnull(dtPrint.Rows[0]["ten_benhnhan"], "");
                string bophan = Utility.sDbnull(dtPrint.Rows[0]["bo_phan"], "");
                string pathBophan = txtPath.Text.Trim();
                if (chktachbophan.Checked)
                {
                    pathBophan = string.Format("{0}\\{1}", txtPath.Text.Trim(), bophan);
                }
                if (!Directory.Exists(pathBophan)) Directory.CreateDirectory(pathBophan);
                string fileName = string.Format("{0}\\{1}_{2}.pdf", pathBophan, sohoso, Utility.UnSignedCharacter(ten_benhnhan));
                _bussinessKsk.InKetQuaKham(dtPrint, dtpngayin.Value, false, chkPdf.Checked, fileName);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdPath_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = folderBrowserDialog1.SelectedPath;
                var file = new StreamWriter(Application.StartupPath + "\\PathPDF.txt");
                file.WriteLine(txtPath.Text.Trim());
                file.Close();
            }
        }
    }
}
