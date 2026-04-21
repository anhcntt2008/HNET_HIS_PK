using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.C1Excel;
using Microsoft.VisualBasic;
using SubSonic;
using VNS.Libs;
using VNS.HIS.DAL;
using VNS.HIS.BusRule.Classes;
using Janus.Windows.GridEX;


namespace VNS.HIS.UI.Baocao
{
    public partial class frm_thongkeravien : Form
    {
        public DataTable _reportTable = new DataTable();
        bool m_blnhasLoaded = false;
        string tieude = "", reportname = "";
        decimal tong_tien = 0m;
        public frm_thongkeravien()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            Initevents();
            this.cmdExit.Click += new EventHandler(cmdExit_Click);
            dtNgayInPhieu.Value = globalVariables.SysDate;
            dtToDate.Value = dtNgayInPhieu.Value = dtFromDate.Value = globalVariables.SysDate;
        }
        void Initevents()
        {
            this.cmdExportToExcel.Click += new System.EventHandler(this.cmdExportToExcel_Click);
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            this.Load += new System.EventHandler(this.frm_thongkeravien_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_thongkeravien_KeyDown);
        
        } 
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        DataTable m_dtKhoathucHien = new DataTable();
        private void frm_thongkeravien_Load(object sender, EventArgs e)
        {
            try
            {
               

                DataBinding.BindDataCombobox(cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(),
                                           DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
                txtBacSy.Init(globalVariables.gv_dtDmucNhanvien, new List<string> () {DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.MaNhanvien, DmucNhanvien.Columns.TenNhanvien});
                m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("ALL", 0);
                DataBinding.BindDataCombobox(cbokhoa, m_dtKhoathucHien,
                                     DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
                var query = from khoa in m_dtKhoathucHien.AsEnumerable()
                            where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
                            select khoa;
                if (query.Any())
                {
                    cbokhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
                }
                m_blnhasLoaded = true;
            }
            catch (Exception ex)
            {
                Utility.CatchException("Lỗi khi load chức năng!",ex);
            }

        }

        /// <summary>
        /// hàm thực hiện việc in báo cáo thống kê chuyển viện
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdPrint_Click(object sender, EventArgs e)
        {
            try
            {
                 _reportTable =
                        BAOCAO_NGOAITRU.BaoCaoThongkeRavien(
                            chkByDate.Checked ? dtFromDate.Value : Convert.ToDateTime("01/01/1900"),
                            chkByDate.Checked ? dtToDate.Value : globalVariables.SysDate, Utility.Int32Dbnull(cbokhoa.SelectedValue,-1), Utility.sDbnull(txtBacSy.MyID,-1),
                            Utility.sDbnull(cboNTNT.SelectedValue, -1));
                    THU_VIEN_CHUNG
                        .CreateXML(_reportTable, "baocao_thongke_ravien.XML");
                    Utility.SetDataSourceForDataGridEx(grdChuyendi, _reportTable, false, true, "1=1", "");
                if (_reportTable.Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Warning);
                    return;
                }
                ExportExcel(_reportTable);
                //tẠM THỜI ĐÓNG VÌ CHƯA VẼ REPORT

                //string StaffName = globalVariables.gv_strTenNhanvien;
                //if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien)) StaffName = globalVariables.UserName;
                //string Condition = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Loại điều trị :{3} ", dtFromDate.Text, dtToDate.Text,
                //                        cboDoituongKCB.SelectedIndex > 0
                //                            ? Utility.sDbnull(cboDoituongKCB.Text)
                //                            : "Tất cả", cboNTNT.SelectedIndex > 0 ? Utility.sDbnull(cboNTNT.Text) : "Tất cả");
                //Utility.UpdateLogotoDatatable(ref _reportTable);
                //string reportCode = "baocao_thongke_ravien";
                //var crpt = Utility.GetReport(reportCode, ref tieude, ref reportname);
                //if (crpt == null) return;


                //frmPrintPreview objForm = new frmPrintPreview(tieude, crpt, true, _reportTable.Rows.Count <= 0 ? false : true);
                //crpt.SetDataSource(_reportTable);
                //objForm.mv_sReportFileName = Path.GetFileName(reportname);
                //objForm.mv_sReportCode = reportCode;
                //Utility.SetParameterValue(crpt, "StaffName", StaffName);
                //Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                //Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                //Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                //Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                //Utility.SetParameterValue(crpt, "FromDateToDate", Condition);
                //Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                //Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTimeWithThanhPho(dtNgayInPhieu.Value));
                //Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                //Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
                //objForm.crptViewer.ReportSource = crpt;
                //objForm.ShowDialog();
            }
            catch(Exception ex)
            {
                Utility.CatchException("Lỗi khi in báo cáo",ex);
            }
        }

        private void ExportExcel(DataTable dt)
        {

            string reportcode = "baocao_thongke_ravien";
            string duongdan = Utility.GetPathExcel(reportcode);
            var book = new C1XLBook();
            book.Load(duongdan);
            book.DefaultFont = new Font("Time New Roman", 11, FontStyle.Regular);
            XLSheet sheet = book.Sheets[0];
            int idxRow = 1;
            int idxColSh = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                sheet[idxRow, idxColSh].SetValue(Convert.ToString(dt.Rows[i]["STT"]), HamDungChung.styleStringCenter(book));
                sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt.Rows[i]["MA_CT"]), HamDungChung.styleStringCenter(book));
                sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(dt.Rows[i]["MA_CSKCB"]), HamDungChung.styleStringCenter(book));
                sheet[idxRow, idxColSh + 3].SetValue(Convert.ToString(dt.Rows[i]["SO_SERI"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 4].SetValue(Convert.ToString(dt.Rows[i]["MA_KHOA"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 5].SetValue(Convert.ToString(dt.Rows[i]["MA_SOBHXH"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString(dt.Rows[i]["MA_THE"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 7].SetValue(Convert.ToString(dt.Rows[i]["HO_TEN"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 8].SetValue(Convert.ToString(dt.Rows[i]["DIA_CHI"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 9].SetValue(Convert.ToString(dt.Rows[i]["NGAY_SINH"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 10].SetValue(Convert.ToString(dt.Rows[i]["DAN_TOC"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 11].SetValue(Convert.ToString(dt.Rows[i]["GIOI_TINH"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 12].SetValue(Convert.ToString(dt.Rows[i]["NGHE_NGHIEP"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 13].SetValue(Convert.ToString(dt.Rows[i]["NGAY_VAO"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 14].SetValue(Convert.ToString(dt.Rows[i]["NGAY_RA"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 15].SetValue(Convert.ToString(dt.Rows[i]["TUOI_THAI"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 16].SetValue(Convert.ToString(dt.Rows[i]["CHAN_DOAN"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 17].SetValue(Convert.ToString(dt.Rows[i]["PP_DIEUTRI"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 18].SetValue(Convert.ToString(dt.Rows[i]["GHI_CHU"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 19].SetValue(Convert.ToString(dt.Rows[i]["NGUOI_DAI_DIEN"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 20].SetValue(Convert.ToString(dt.Rows[i]["MA_TRUONGKHOA"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 21].SetValue(Convert.ToString(dt.Rows[i]["NGAY_CT"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 22].SetValue(Convert.ToString(dt.Rows[i]["TEN_TRUONGKHOA"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 23].SetValue(Convert.ToString(dt.Rows[i]["HO_TEN_CHA"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 24].SetValue(Convert.ToString(dt.Rows[i]["HO_TEN_ME"]), HamDungChung.styleStringLeft(book));
                sheet[idxRow, idxColSh + 25].SetValue(Convert.ToString(dt.Rows[i]["TEKT"]), HamDungChung.styleStringLeft(book));
                idxRow = idxRow + 1;
            }
            string getTime = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
            string pathDirectory = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
            if (!Directory.Exists(pathDirectory))
            {
                Directory.CreateDirectory(pathDirectory);
            }

            book.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\" + reportcode +
                      getTime + ".xls");
            Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\" +
                                     reportcode + getTime + ".xls"));

        }
       

        private void cmdExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                _reportTable =  BAOCAO_NGOAITRU.BaoCaoThongkeRavien(
                            chkByDate.Checked ? dtFromDate.Value : Convert.ToDateTime("01/01/1900"),
                            chkByDate.Checked ? dtToDate.Value : globalVariables.SysDate, Utility.Int32Dbnull(cbokhoa.SelectedValue,-1), Utility.sDbnull(txtBacSy.MyID,-1),
                            Utility.sDbnull(cboNTNT.SelectedValue, -1));
                    THU_VIEN_CHUNG
                        .CreateXML(_reportTable, "baocao_thongke_ravien.XML"); 
                    Utility.SetDataSourceForDataGridEx(grdChuyendi, _reportTable, false, true, "1=1", "");
                    if (_reportTable.Rows.Count <= 0)
                    {
                        Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Warning);
                        return;
                    }
                ExportExcel(_reportTable);
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi" + exception.Message);
            }
        }
        private void frm_thongkeravien_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if (e.KeyCode == Keys.F4) cmdPrint.PerformClick();
            if (e.KeyCode == Keys.F5) cmdExportToExcel.PerformClick();
        }

    }
}
