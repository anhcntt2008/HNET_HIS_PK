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
using SubSonic;
using Microsoft.VisualBasic;
using VNS.Libs;
using VNS.HIS.DAL;
using VNS.HIS.BusRule.Classes;


namespace VNS.HIS.UI.Baocao
{
    public partial class frm_baocaodoanhthuphongkham_phanbo : Form
    {
        public DataTable _dtData = new DataTable();
        bool m_blnhasLoaded = false;
        string tieude = "", reportname = "";
        decimal tong_tien = 0m;
        public frm_baocaodoanhthuphongkham_phanbo()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            Initevents();
            dtNgayInPhieu.Value = globalVariables.SysDate;
            dtToDate.Value = dtNgayInPhieu.Value = dtFromDate.Value = globalVariables.SysDate;
        }
        void Initevents()
        {
            KeyDown += frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown;
            cmdExit.Click += cmdExit_Click;
            Load += frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load;
            chkTachCDHA.CheckedChanged+=chkChitiet_CheckedChanged;
            ShowGrid();
        }
        void chkChitiet_CheckedChanged(object sender, EventArgs e)
        {
            ShowGrid();
        }
        void ShowGrid()
        {
            if (chkTachCDHA.Checked)
            {
                grdChitiet.BringToFront();
                baocaO_TIEUDE1.Init("baocao_doanhthuphongkham_phanbo_chitiet");
            }
            else
            {
                grdList.BringToFront();
                baocaO_TIEUDE1.Init("baocao_doanhthuphongkham_phanbo_tonghop");
            }
        }
        DataTable m_dtKhoathucHien=new DataTable();
        private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_Load(object sender, EventArgs eventArgs)
        {
            try 
            {
                if (THU_VIEN_CHUNG.LayDanhSachCosotheoNhanvien().Rows.Count <= 1)
                {
                    DataBinding.BindDataCombobox(cbocoso, THU_VIEN_CHUNG.LayDanhSachCosotheoNhanvien(),
                                     DmucCoso.Columns.MaCoso, DmucCoso.Columns.TenCoso);
                }
                else
                {
                    DataBinding.BindDataCombobox(cbocoso, THU_VIEN_CHUNG.LayDanhSachCosotheoNhanvien(),
                                    DmucCoso.Columns.MaCoso, DmucCoso.Columns.TenCoso, "Tất cả", true);
                }
                DataBinding.BindDataCombobox(cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(),
                                           DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
                DataBinding.BindDataCombobox(cboNhanvien, THU_VIEN_CHUNG.LaydanhsachThunganvien(),
                                      DmucNhanvien.Columns.UserName, DmucNhanvien.Columns.TenNhanvien, "Chọn nhân viên thu ngân", true);
                m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
                DataBinding.BindDataCombobox(cboKhoa, m_dtKhoathucHien,
                                     DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "Chọn khoa KCB", true);
                var query = from khoa in m_dtKhoathucHien.AsEnumerable()
                            where Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) == globalVariables.MA_KHOA_THIEN
                            select khoa;
                if (query.Count() > 0)
                {
                    cboKhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
                } 
                txtPttt.Init();
            }
            catch (Exception ex)
            {
                Utility.CatchException("Lỗi khi load chức năng!", ex);
            }
        }
        /// <summary>
        /// hàm thực hiện việc phím tắt thông tin của form 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frm_BAOCAO_TONGHOP_TAI_KKB_DTUONG_THUPHI_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if (e.KeyCode == Keys.F4) cmdInPhieuXN.PerformClick();
            if (e.KeyCode == Keys.F5) cmdExportToExcel.PerformClick();
        }
        /// <summary>
        /// hàm thực hiên việc thoát form hiện tại
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void cmdExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkTachCDHA.Checked)
                {
                    _dtData =
                      BAOCAO_NGOAITRU.BaocaoDoanhthuphongkhamPhanBoChitiet(dtFromDate.Value, dtToDate.Value,
                          Utility.sDbnull(cboDoituongKCB.SelectedValue, -1),
                          Utility.sDbnull(cboNhanvien.SelectedValue, -1),
                          Utility.ByteDbnull(cboLoaidichvu.SelectedValue, 2),
                          Utility.sDbnull(cboKhoa.SelectedValue, -1), Utility.sDbnull(txtPttt.myCode, ""),
                          globalVariables.MA_COSO);
                    Utility.SetDataSourceForDataGridEx(grdChitiet, _dtData, false, true, "1=1", "");
                    if (_dtData.Rows.Count > 0)
                    {
                        Utility.SetDataSourceForDataGridEx(grdList, _dtData, true, true, "1=1", "");
                        const string reportcode = "baocao_doanhthuphongkham_phanbo_chitiet";
                        string duongdan = Utility.GetPathExcel(reportcode);
                        var book = new C1XLBook();
                        book.Load(duongdan);
                        book.DefaultFont = new Font("Time New Roman", 11, FontStyle.Regular);
                        XLSheet sheet = book.Sheets[0];
                        DataTable dt = _dtData;
                        int idxRow = 6;
                        int idxColSh = 0;
                        string condition =
                              string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Hình thức:{3} - Thu ngân: {4}",
                              dtFromDate.Text, dtToDate.Text,
                              cboDoituongKCB.SelectedIndex >= 0
                                  ? Utility.sDbnull(cboDoituongKCB.Text)
                                  : "Tất cả", Utility.sDbnull(txtPttt.myCode, "") != "" ? Utility.sDbnull(txtPttt.Text)
                                  : "Tất cả", Utility.sDbnull(cboNhanvien.SelectedValue, "") != "" ? Utility.sDbnull(cboNhanvien.Text)
                                  : "Tất cả");

                        sheet[3, idxColSh].SetValue(Convert.ToString(condition), HamDungChung.styleStringCenter(book));
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            sheet[idxRow, idxColSh].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(book));
                            sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt.Rows[i]["id_benhnhan"]), HamDungChung.styleNumber(book));
                            sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(dt.Rows[i]["ma_luotkham"]), HamDungChung.styleNumber(book));
                            sheet[idxRow, idxColSh + 3].SetValue(Convert.ToString(dt.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, idxColSh + 4].SetValue(Convert.ToString(dt.Rows[i]["tuoi"]), HamDungChung.styleNumber(book));
                            sheet[idxRow, idxColSh + 5].SetValue(Convert.ToString(dt.Rows[i]["gioi_tinh"]), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString(dt.Rows[i]["dien_thoai"]), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, idxColSh + 7].SetValue(Convert.ToString(dt.Rows[i]["so_tien"]), HamDungChung.styleDecimalBoldAllBorder(book));
                            sheet[idxRow, idxColSh + 8].SetValue(Convert.ToString(dt.Rows[i]["ten_pttt"]), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, idxColSh + 9].SetValue(Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]), HamDungChung.styleStringLeft(book));
                            idxRow = idxRow + 1;
                        }
                        // vị trí dòng dữ liệu của table tiếp theo, vị trí cột bắt đầu t? 0                             
                        string getTime = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
                        string pathDirectory = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
                        if (!Directory.Exists(pathDirectory))
                        {
                            Directory.CreateDirectory(pathDirectory);
                        }

                        book.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\" + reportcode +
                                  getTime + ".xls");
                        Process.Start(
                            new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory +
                                                 "\\TemplateExcel\\ExportExcel\\" +
                                                 reportcode + getTime + ".xls"));
                    }
                    else
                    {
                        Utility.ShowMsg("Không có dữ liệu để báo cáo!");
                    }
                    //saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
                    //saveFileDialog1.FileName = string.Format("{0}.xls", tieude);
                    ////saveFileDialog1.ShowDialog();
                    //if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    //{
                    //    string sPath = saveFileDialog1.FileName;
                    //    FileStream fs = new FileStream(sPath, FileMode.Create);
                    //    fs.CanWrite.CompareTo(true);
                    //    fs.CanRead.CompareTo(true);
                    //    gridEXExporter1.Export(fs);
                    //    fs.Dispose();
                    //}
                    //saveFileDialog1.Dispose();
                    //saveFileDialog1.Reset();
                }
                else
                {
                    _dtData =
                     BAOCAO_NGOAITRU.BaocaoDoanhthuphongkhamPhanBoTonghop(dtFromDate.Value, dtToDate.Value,
                         Utility.sDbnull(cboDoituongKCB.SelectedValue, -1),
                         Utility.sDbnull(cboNhanvien.SelectedValue, -1),
                         Utility.ByteDbnull(cboLoaidichvu.SelectedValue, 2), Utility.sDbnull(cboKhoa.SelectedValue, -1), Utility.sDbnull(txtPttt.myCode, ""), globalVariables.MA_COSO);

                    Utility.SetDataSourceForDataGridEx(grdList, _dtData, false, true, "1=1", "");
                    Janus.Windows.GridEX.GridEXColumn gridExColumnTientong = grdChitiet.RootTable.Columns["so_tien"];
                    tong_tien = Utility.DecimaltoDbnull(grdChitiet.GetTotal(gridExColumnTientong, Janus.Windows.GridEX.AggregateFunction.Sum));
                    if (_dtData.Rows.Count > 0)
                    {
                        Utility.SetDataSourceForDataGridEx(grdList, _dtData, true, true, "1=1", "");
                        const string reportcode = "baocao_doanhthuphongkham_phanbo_tonghop";
                        string duongdan = Utility.GetPathExcel(reportcode);
                        var book = new C1XLBook();
                        book.Load(duongdan);
                        book.DefaultFont = new Font("Time New Roman", 11, FontStyle.Regular);
                        XLSheet sheet = book.Sheets[0];
                        DataTable dt = _dtData;
                        int idxRow = 6;
                        int idxColSh = 0;
                        string condition =
                              string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Hình thức:{3} - Thu ngân: {4}",
                              dtFromDate.Text, dtToDate.Text,
                              cboDoituongKCB.SelectedIndex >= 0
                                  ? Utility.sDbnull(cboDoituongKCB.Text)
                                  : "Tất cả", Utility.sDbnull(txtPttt.myCode, "") != "" ? Utility.sDbnull(txtPttt.Text)
                                  : "Tất cả", Utility.sDbnull(cboNhanvien.SelectedValue, "") != "" ? Utility.sDbnull(cboNhanvien.Text)
                                  : "Tất cả");

                        sheet[3, idxColSh].SetValue(Convert.ToString(condition), HamDungChung.styleStringCenter(book));
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            sheet[idxRow, idxColSh].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(book));
                            sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt.Rows[i]["ten_pttt"]), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(dt.Rows[i]["so_tien"]), HamDungChung.styleDecimalBoldAllBorder(book));
                            sheet[idxRow, idxColSh + 3].SetValue(Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]), HamDungChung.styleStringLeft(book));
                            idxRow = idxRow + 1;
                        }
                        // vị trí dòng dữ liệu của table tiếp theo, vị trí cột bắt đầu t? 0                             
                        string getTime = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
                        string pathDirectory = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
                        if (!Directory.Exists(pathDirectory))
                        {
                            Directory.CreateDirectory(pathDirectory);
                        }

                        book.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\" + reportcode +
                                  getTime + ".xls");
                        Process.Start(
                            new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory +
                                                 "\\TemplateExcel\\ExportExcel\\" +
                                                 reportcode + getTime + ".xls"));
                    }
                    else
                    {
                        Utility.ShowMsg("Không có dữ liệu để báo cáo!");
                    }
                    //saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
                    //saveFileDialog1.FileName = string.Format("{0}.xls", tieude);
                    ////saveFileDialog1.ShowDialog();
                    //if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    //{
                    //    string sPath = saveFileDialog1.FileName;
                    //    FileStream fs = new FileStream(sPath, FileMode.Create);
                    //    fs.CanWrite.CompareTo(true);
                    //    fs.CanRead.CompareTo(true);
                    //    gridEXExporter2.Export(fs);
                    //    fs.Dispose();
                    //}
                    //saveFileDialog1.Dispose();
                    //saveFileDialog1.Reset();
                }
                

            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
        }
        /// <summary>
        /// hàm thực hiện việc in phiếu báo cáo tổng hợp
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdInPhieuXN_Click(object sender, EventArgs e)
        {

            string ma_coso = "ALL";
            if (Utility.sDbnull(cbocoso.SelectedValue) != "-1")
            {
                ma_coso = Utility.sDbnull(cbocoso.SelectedValue);
            }
            if (chkTachCDHA.Checked)
            {
                _dtData =
                    BAOCAO_NGOAITRU.BaocaoDoanhthuphongkhamPhanBoChitiet( dtFromDate.Value , dtToDate.Value ,
                        Utility.sDbnull(cboDoituongKCB.SelectedValue, -1),
                        Utility.sDbnull(cboNhanvien.SelectedValue, -1),
                        Utility.ByteDbnull(cboLoaidichvu.SelectedValue, 2), Utility.sDbnull(cboKhoa.SelectedValue, -1), Utility.sDbnull(txtPttt.myCode, ""), ma_coso);

                Utility.SetDataSourceForDataGridEx(grdChitiet, _dtData, false, true, "1=1", "");
                Janus.Windows.GridEX.GridEXColumn gridExColumnTientong = grdChitiet.RootTable.Columns["so_tien"];
                tong_tien = Utility.DecimaltoDbnull(grdChitiet.GetTotal(gridExColumnTientong, Janus.Windows.GridEX.AggregateFunction.Sum));

            }
            else
            {
                _dtData =
                    BAOCAO_NGOAITRU.BaocaoDoanhthuphongkhamPhanBoTonghop(dtFromDate.Value, dtToDate.Value,
                        Utility.sDbnull(cboDoituongKCB.SelectedValue, -1),
                        Utility.sDbnull(cboNhanvien.SelectedValue, -1),
                        Utility.ByteDbnull(cboLoaidichvu.SelectedValue, 2), Utility.sDbnull(cboKhoa.SelectedValue, -1), Utility.sDbnull(txtPttt.myCode, ""), ma_coso);

                Utility.SetDataSourceForDataGridEx(grdList, _dtData, false, true, "1=1", "");
                Janus.Windows.GridEX.GridEXColumn gridExColumnTientong = grdChitiet.RootTable.Columns["so_tien"];
                tong_tien = Utility.DecimaltoDbnull(grdChitiet.GetTotal(gridExColumnTientong, Janus.Windows.GridEX.AggregateFunction.Sum));
            }

            if (_dtData.Rows.Count <= 0)
            {
                Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Information);
                return;
            }
            Utility.UpdateLogotoDatatable(ref _dtData);
           
           
            string Condition = string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} - Nhân viên :{3}", dtFromDate.Text, dtToDate.Text,
                                          cboDoituongKCB.SelectedIndex >= 0
                                              ? Utility.sDbnull(cboDoituongKCB.Text)
                                              : "Tất cả",
                                          cboNhanvien.SelectedIndex > 0
                                              ? Utility.sDbnull(cboNhanvien.Text)
                                              : "Tất cả");
            string reportcode = chkTachCDHA.Checked ? "baocao_doanhthuphongkham_phanbo_chitiet" : "baocao_doanhthuphongkham_phanbo_tonghop";
            THU_VIEN_CHUNG.CreateXML(_dtData,reportcode + ".xml");
            var crpt = Utility.GetReport(reportcode, ref tieude, ref reportname);
            if (crpt == null) return;

            string staffName = globalVariables.gv_strTenNhanvien;
            if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien)) staffName = globalVariables.UserName;
            try
            {
                frmPrintPreview objForm = new frmPrintPreview(tieude, crpt, true, _dtData.Rows.Count <= 0 ? false : true);
                crpt.SetDataSource(_dtData);
                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = reportcode;
                crpt.SetParameterValue("StaffName", staffName);
                crpt.SetParameterValue("BranchName", globalVariables.Branch_Name);
                crpt.SetParameterValue("Address", globalVariables.Branch_Address);
                crpt.SetParameterValue("Phone", globalVariables.Branch_Phone);
                crpt.SetParameterValue("FromDateToDate", Condition);
                crpt.SetParameterValue("sTitleReport", tieude);
                crpt.SetParameterValue("sMoneybyLetter", new MoneyByLetter().sMoneyToLetter(tong_tien.ToString()));
                crpt.SetParameterValue("sCurrentDate", Utility.FormatDateTimeWithThanhPho(dtNgayInPhieu.Value));
                crpt.SetParameterValue("BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                objForm.crptViewer.ReportSource = crpt;
                objForm.ShowDialog();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
        }
        

        private void cboKhoa_ThucHien_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
