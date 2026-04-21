using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using C1.C1Excel;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.GridEX;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Baocao
{
    public partial class frm_tonghopkhamchuabenh : Form
    {
        private readonly string sThamSo = "";
        public DataTable _reportTable = new DataTable();
        private DataTable m_dtKhoathucHien = new DataTable();
        private string reportname = "";
        private string tieude = "";
        private string kieukham = "ALL";
        public frm_tonghopkhamchuabenh(string Arg)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            Initevents();
            sThamSo = Arg;
            List<string> listKieukham = Arg.Split(';').ToList();
            foreach (var row in listKieukham)
            {
                kieukham = kieukham + "," + row.Split('-')[1];
            }
            cmdExit.Click += cmdExit_Click;
            dtNgayInPhieu.Value = globalVariables.SysDate;
            dtToDate.Value = dtNgayInPhieu.Value = dtFromDate.Value = globalVariables.SysDate;
            dtFromDate.Value = new DateTime(globalVariables.SysDate.Year, globalVariables.SysDate.Month, globalVariables.SysDate.Day, 00, 00, 00);
            dtToDate.Value = new DateTime(globalVariables.SysDate.Year, globalVariables.SysDate.Month, globalVariables.SysDate.Day, 23, 59, 59);
        }
        public frm_tonghopkhamchuabenh()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            Initevents();
            sThamSo = "ALL";
            cmdExit.Click += cmdExit_Click;
            dtNgayInPhieu.Value = globalVariables.SysDate;
            dtToDate.Value = dtNgayInPhieu.Value = dtFromDate.Value = globalVariables.SysDate;
        }

        private void Initevents()
        {
            cmdExportToExcel.Click += cmdExportToExcel_Click;
            cmdPrint.Click += cmdPrint_Click;
            cmdExit.Click += cmdExit_Click;
            Load += frm_tonghopkhamchuabenh_Load;
            KeyDown += frm_tonghopkhamchuabenh_KeyDown;
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Autocompletenhanvien()
        {
            DataTable _nhanvien = SPs.DmucLaydanhsachNhanvienTiepdon().GetDataSet().Tables[0];
            try
            {
                if (_nhanvien == null) return;
                if (!_nhanvien.Columns.Contains("ShortCut"))
                    _nhanvien.Columns.Add(new DataColumn("ShortCut", typeof (string)));
                foreach (DataRow dr in _nhanvien.Rows)
                {
                    string shortcut = "";
                    string realName = dr[DmucNhanvien.Columns.TenNhanvien].ToString().Trim() + " " +
                                      Utility.Bodau(dr[DmucNhanvien.Columns.TenNhanvien].ToString().Trim());
                    shortcut = dr[DmucNhanvien.Columns.UserName].ToString().Trim();
                    string[] arrWords = realName.ToLower().Split(' ');
                    string _space = "";
                    string _Nospace = "";
                    foreach (string word in arrWords)
                    {
                        if (word.Trim() != "")
                        {
                            _space += word + " ";
                            //_Nospace += word;
                        }
                    }
                    shortcut += _space; // +_Nospace;
                    foreach (string word in arrWords)
                    {
                        if (word.Trim() != "")
                            shortcut += word.Substring(0, 1);
                    }
                    dr["ShortCut"] = shortcut;
                }
            }
            catch
            {
            }
            finally
            {
                var source = new List<string>();
                EnumerableRowCollection<string> query = from p in _nhanvien.AsEnumerable()
                    select
                        p[DmucNhanvien.Columns.IdNhanvien] + "#" + Utility.sDbnull(p[DmucNhanvien.Columns.UserName], "") +
                        "@" + p.Field<string>(DmucNhanvien.Columns.TenNhanvien) + "@" + p.Field<string>("shortcut");
                source = query.ToList();
                txtNhanvien.AutoCompleteList = source;
                txtNhanvien.TextAlign = HorizontalAlignment.Center;
                txtNhanvien.CaseSensitive = false;
                txtNhanvien.MinTypedCharacters = 1;
            }
        }

        private void frm_tonghopkhamchuabenh_Load(object sender, EventArgs e)
        {
            try
            {
                Autocompletenhanvien();
                DataBinding.BindDataCombobox(cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(),
                    DmucDoituongkcb.Columns.IdDoituongKcb,
                    DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
                m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("NGOAI", 0);
                DataBinding.BindDataCombobox(cbokhoa, m_dtKhoathucHien,
                    DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong,
                    "Chọn khoa KCB", true);
                EnumerableRowCollection<DataRow> query = from khoa in m_dtKhoathucHien.AsEnumerable()
                    where
                        Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) ==
                        globalVariables.MA_KHOA_THIEN
                    select khoa;
                if (query.Count() > 0)
                {
                    cbokhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi khi load chức năng!" + ex.Message);
            }
        }

        /// <summary>
        ///     hàm thực hiện việc in phiếu xét nghiêm
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdPrint_Click(object sender, EventArgs e)
        {
            _reportTable = BAOCAO_NGOAITRU.BaoCaoThongkeKhamChuaBenh(dtFromDate.Value, dtToDate.Value,
                Utility.Int32Dbnull(cboDoituongKCB.SelectedValue, -1),
                Utility.Int32Dbnull(chkLoaitimkiem.Checked, 0),
                Utility.Int32Dbnull(cboNTNT.SelectedValue, -1),
                Utility.Int32Dbnull(txtNhanvien.MyID, -100), kieukham);
            THU_VIEN_CHUNG.CreateXML(_reportTable, "baocao_thongke_thutienchitiet.XML");
            if (_reportTable.Rows.Count <= 0)
            {
                Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Warning);
                grdChitiet.DataSource = null;
                return;
            }
            Utility.SetDataSourceForDataGridEx(grdChitiet, _reportTable, true, true, "", "");
            string StaffName = globalVariables.gv_strTenNhanvien;
            if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien)) StaffName = globalVariables.UserName;
            //string Condition = "";
            string Condition =
                string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} -Thu ngân viên :{3} -  Trạng thái:{4} ",
                    dtFromDate.Text, dtToDate.Text,
                    cboDoituongKCB.SelectedIndex > 0
                        ? Utility.sDbnull(cboDoituongKCB.Text)
                        : "Tất cả",
                    Utility.Int32Dbnull(txtNhanvien.MyID, -100) > 0
                        ? Utility.sDbnull(txtNhanvien.Text)
                        : "Tất cả",
                    cboGT.SelectedIndex > 0 ? Utility.sDbnull(cboNTNT.Text) : "Tất cả");
            //Utility.UpdateLogotoDatatable(ref _reportTable);
            string reportCode = "";
            if (radChitiet.Checked)
            {
                reportCode = "baocao_thongke_thutienchitiet";
            }
            else
            {
                reportCode = "baocao_thongke_thutientonghop";
            }

            ReportDocument crpt = Utility.GetReport(reportCode, ref tieude, ref reportname);
            if (crpt == null) return;
            try
            {
                var objForm = new frmPrintPreview(tieude, crpt, true, _reportTable.Rows.Count <= 0 ? false : true);
                crpt.SetDataSource(_reportTable);
                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = reportCode;
                Utility.SetParameterValue(crpt, "StaffName", StaffName);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                Utility.SetParameterValue(crpt, "FromDateToDate", Condition);
                Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(dtNgayInPhieu.Value));
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky",
                    Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
                objForm.crptViewer.ReportSource = crpt;
                objForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
            finally
            {
                Utility.FreeMemory(crpt);
            }
        }


        private void cmdExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                _reportTable = BAOCAO_NGOAITRU.BaoCaoThongkeKhamChuaBenh(dtFromDate.Value, dtToDate.Value,
                    Utility.Int32Dbnull(cboDoituongKCB.SelectedValue, -1),
                    Utility.Int32Dbnull(chkLoaitimkiem.Checked, 0),
                    Utility.Int32Dbnull(cboGT.SelectedValue, -1),
                    Utility.Int32Dbnull(txtNhanvien.MyID, -100), kieukham);
                if (_reportTable.Rows.Count > 0)
                {
                    Utility.SetDataSourceForDataGridEx(grdChitiet, _reportTable, true, true, "1=1", "");
                    const string reportcode = "baocao_thongke_thutienchitiet";
                    string duongdan = Utility.GetPathExcel(reportcode);
                    var book = new C1XLBook();
                    book.Load(duongdan);
                    book.DefaultFont = new Font("Time New Roman", 11, FontStyle.Regular);
                    XLSheet sheet = book.Sheets[0];
                    DataTable dt = _reportTable;
                    int idxRow = 6;
                    int idxColSh = 0;
                    string condition =
                         string.Format("Từ ngày {0} đến {1} - Đối tượng : {2} -Thu ngân viên :{3} -  Trạng thái:{4} ",
                    dtFromDate.Text, dtToDate.Text,
                    cboDoituongKCB.SelectedIndex > 0
                        ? Utility.sDbnull(cboDoituongKCB.Text)
                        : "Tất cả",
                    Utility.Int32Dbnull(txtNhanvien.MyID, -100) > 0
                        ? Utility.sDbnull(txtNhanvien.Text)
                        : "Tất cả",
                    cboGT.SelectedIndex > 0 ? Utility.sDbnull(cboNTNT.Text) : "Tất cả");
                    sheet[4, idxColSh].SetValue(Convert.ToString(condition), HamDungChung.styleStringCenter(book));
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (i == 0)
                        {
                            sheet[idxRow, idxColSh].SetValue(Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]), HamDungChung.styleStringLeft_Bold(book));
                            idxRow = idxRow + 1;
                            sheet[idxRow, idxColSh].SetValue(string.Format("{0}", Convert.ToString(dt.Rows[i]["ten_doituong_kcb"])), HamDungChung.styleStringLeft_Bold(book));
                            idxRow = idxRow + 1;
                        }
                        else
                        {
                            if (dt.Rows[i]["ngay_thanhtoan"].ToString() != dt.Rows[i - 1]["ngay_thanhtoan"].ToString())
                            {
                                sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString("Cộng ngày:"), HamDungChung.styleStringCenter(book));
                                sheet[idxRow, idxColSh + 7].SetValue(Convert.ToDecimal(dt.Compute("sum(TienKham)", "ngay_thanhtoan = '" + Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 8].SetValue(Convert.ToDecimal(dt.Compute("sum(TienCLS)", "ngay_thanhtoan = '" + Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 9].SetValue(Convert.ToDecimal(dt.Compute("sum(TienThuoc)", "ngay_thanhtoan = '" + Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 10].SetValue(Convert.ToDecimal(dt.Compute("sum(Tien_giuong)", "ngay_thanhtoan = '" + Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 11].SetValue(Convert.ToDecimal(dt.Compute("sum(TongChiPhi)", "ngay_thanhtoan = '" + Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 12].SetValue(Convert.ToDecimal(dt.Compute("sum(phu_thu)", "ngay_thanhtoan = '" + Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 13].SetValue(Convert.ToDecimal(dt.Compute("sum(tongcong)", "ngay_thanhtoan = '" + Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 14].SetValue(Convert.ToDecimal(dt.Compute("sum(bhyt_chitra)", "ngay_thanhtoan = '" + Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 15].SetValue(Convert.ToDecimal(dt.Compute("sum(bnhan_chitra)", "ngay_thanhtoan = '" + Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 16].SetValue(Convert.ToDecimal(dt.Compute("sum(bnhan_tutra)", "ngay_thanhtoan = '" + Convert.ToString(dt.Rows[i]["ngay_thanhtoan"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                idxRow = idxRow + 1;
                                sheet[idxRow, idxColSh].SetValue(string.Format("{0}", Convert.ToString(dt.Rows[i]["ngay_thanhtoan"])), HamDungChung.styleStringLeft_Bold(book));
                                idxRow = idxRow + 1;
                            }
                            if (dt.Rows[i]["ten_doituong_kcb"].ToString() != dt.Rows[i - 1]["ten_doituong_kcb"].ToString())
                            {
                                sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString("Cộng đối tượng:"), HamDungChung.styleStringCenter(book));
                                sheet[idxRow, idxColSh + 7].SetValue(Convert.ToDecimal(dt.Compute("sum(TienKham)", "ten_doituong_kcb = '" + Convert.ToString(dt.Rows[i]["ten_doituong_kcb"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 8].SetValue(Convert.ToDecimal(dt.Compute("sum(TienCLS)", "ten_doituong_kcb = '" + Convert.ToString(dt.Rows[i]["ten_doituong_kcb"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 9].SetValue(Convert.ToDecimal(dt.Compute("sum(TienThuoc)", "ten_doituong_kcb = '" + Convert.ToString(dt.Rows[i]["ten_doituong_kcb"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 10].SetValue(Convert.ToDecimal(dt.Compute("sum(Tien_giuong)", "ten_doituong_kcb = '" + Convert.ToString(dt.Rows[i]["ten_doituong_kcb"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 11].SetValue(Convert.ToDecimal(dt.Compute("sum(TongChiPhi)", "ten_doituong_kcb = '" + Convert.ToString(dt.Rows[i]["ten_doituong_kcb"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 12].SetValue(Convert.ToDecimal(dt.Compute("sum(phu_thu)", "ten_doituong_kcb = '" + Convert.ToString(dt.Rows[i]["ten_doituong_kcb"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 13].SetValue(Convert.ToDecimal(dt.Compute("sum(tongcong)", "ten_doituong_kcb = '" + Convert.ToString(dt.Rows[i]["ten_doituong_kcb"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 14].SetValue(Convert.ToDecimal(dt.Compute("sum(bhyt_chitra)", "ten_doituong_kcb = '" + Convert.ToString(dt.Rows[i]["ten_doituong_kcb"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 15].SetValue(Convert.ToDecimal(dt.Compute("sum(bnhan_chitra)", "ten_doituong_kcb = '" + Convert.ToString(dt.Rows[i]["ten_doituong_kcb"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                sheet[idxRow, idxColSh + 16].SetValue(Convert.ToDecimal(dt.Compute("sum(bnhan_tutra)", "ten_doituong_kcb = '" + Convert.ToString(dt.Rows[i]["ten_doituong_kcb"]) + "' ")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                                idxRow = idxRow + 1;
                                sheet[idxRow, idxColSh].SetValue(string.Format("{0}", Convert.ToString(dt.Rows[i]["ten_doituong_kcb"])), HamDungChung.styleStringLeft_Bold(book));
                                idxRow = idxRow + 1;
                            }
                            sheet[idxRow, idxColSh].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(book));
                            sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt.Rows[i]["ma_luotkham"]), HamDungChung.styleStringCenter(book));
                            sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(dt.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, idxColSh + 3].SetValue(Convert.ToString(dt.Rows[i]["nam_sinh"]), HamDungChung.styleStringCenter(book));
                            sheet[idxRow, idxColSh + 4].SetValue(Convert.ToString(dt.Rows[i]["gioi_tinh"]), HamDungChung.styleStringCenter(book));
                            sheet[idxRow, idxColSh + 5].SetValue(Convert.ToString(dt.Rows[i]["mathe_bhyt"]), HamDungChung.styleStringCenter(book));
                            sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString(dt.Rows[i]["ptram_bhyt"]), HamDungChung.styleStringCenter(book));
                            sheet[idxRow, idxColSh + 7].SetValue(Convert.ToDecimal(dt.Rows[i]["TienKham"]), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                            sheet[idxRow, idxColSh + 8].SetValue(Convert.ToDecimal(dt.Rows[i]["TienCLS"]), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                            sheet[idxRow, idxColSh + 9].SetValue(Convert.ToDecimal(dt.Rows[i]["TienThuoc"]), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                            sheet[idxRow, idxColSh + 10].SetValue(Convert.ToDecimal(dt.Rows[i]["Tien_giuong"]), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                            sheet[idxRow, idxColSh + 11].SetValue(Convert.ToDecimal(dt.Rows[i]["TongChiPhi"]), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                            sheet[idxRow, idxColSh + 12].SetValue(Convert.ToDecimal(dt.Rows[i]["phu_thu"]), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                            sheet[idxRow, idxColSh + 13].SetValue(Convert.ToDecimal(dt.Rows[i]["tongcong"]), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                            sheet[idxRow, idxColSh + 14].SetValue(Convert.ToDecimal(dt.Rows[i]["bhyt_chitra"]), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                            sheet[idxRow, idxColSh + 15].SetValue(Convert.ToDecimal(dt.Rows[i]["bnhan_chitra"]), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                            sheet[idxRow, idxColSh + 16].SetValue(Convert.ToDecimal(dt.Rows[i]["bnhan_tutra"]), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                            idxRow = idxRow + 1;
                        }
                    }
                    sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString("Tổng cộng:"), HamDungChung.styleStringCenter(book));
                    sheet[idxRow, idxColSh + 7].SetValue(Convert.ToDecimal(dt.Compute("sum(TienKham)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                    sheet[idxRow, idxColSh + 8].SetValue(Convert.ToDecimal(dt.Compute("sum(TienCLS)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                    sheet[idxRow, idxColSh + 9].SetValue(Convert.ToDecimal(dt.Compute("sum(TienThuoc)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                    sheet[idxRow, idxColSh + 10].SetValue(Convert.ToDecimal(dt.Compute("sum(Tien_giuong)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                    sheet[idxRow, idxColSh + 11].SetValue(Convert.ToDecimal(dt.Compute("sum(TongChiPhi)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                    sheet[idxRow, idxColSh + 12].SetValue(Convert.ToDecimal(dt.Compute("sum(phu_thu)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                    sheet[idxRow, idxColSh + 13].SetValue(Convert.ToDecimal(dt.Compute("sum(tongcong)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                    sheet[idxRow, idxColSh + 14].SetValue(Convert.ToDecimal(dt.Compute("sum(bhyt_chitra)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                    sheet[idxRow, idxColSh + 15].SetValue(Convert.ToDecimal(dt.Compute("sum(bnhan_chitra)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                    sheet[idxRow, idxColSh + 16].SetValue(Convert.ToDecimal(dt.Compute("sum(bnhan_tutra)", "1=1")), HamDungChung.styleDecimalBoldAllBorder_Money(book));
                    idxRow = idxRow + 1;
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
                //Janus.Windows.GridEX.GridEXRow[] gridExRows = grdList.GetCheckedRows();
                //ExcelUtlity.ExportGridEx(grdChitiet);
                //saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
                //saveFileDialog1.FileName = string.Format("{0}.xls", tieude);
                ////saveFileDialog1.ShowDialog();
                //if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                //{
                //    string sPath = saveFileDialog1.FileName;
                //    var fs = new FileStream(sPath, FileMode.Create);
                //    fs.CanWrite.CompareTo(true);
                //    fs.CanRead.CompareTo(true);
                //    gridEXExporter1.Export(fs);
                //    fs.Dispose();
                //}
                //saveFileDialog1.Dispose();
                //saveFileDialog1.Reset();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:" + exception.Message);
            }
        }


        private void frm_tonghopkhamchuabenh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if (e.KeyCode == Keys.F4) cmdPrint.PerformClick();
            if (e.KeyCode == Keys.F5) cmdExportToExcel.PerformClick();
        }

        private void grdChitiet_FormattingRow(object sender, RowLoadEventArgs e)
        {
        }

        private void cmdPrint_Click_1(object sender, EventArgs e)
        {
        }

        private void cmdExportToExcel_Click_1(object sender, EventArgs e)
        {
        }
    }
}