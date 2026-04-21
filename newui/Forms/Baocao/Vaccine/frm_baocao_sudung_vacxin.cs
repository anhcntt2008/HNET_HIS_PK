using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SubSonic;
using VNS.Libs;
using VNS.HIS.DAL;
using C1.C1Excel;
using System.Diagnostics;
using VNS.Properties;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.UI.Baocao;
using Janus.Windows.GridEX;
using System.Globalization;

namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{

    public partial class frm_baocao_sudung_vacxin : Form
    {
        DataTable m_dtReport = null;
        private HisDuocProperties HisDuocProperties;
        string KIEU_THUOC_VT = "THUOC";
        TDmucKho _item = null;
        bool allowChanged = false;
        string KieuKho = "";
        string ma_loaithuoc = "ALL";
        string ma_nhomthuoc = "ALL";
        public frm_baocao_sudung_vacxin(string args)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            this.KieuKho = args.Split('-')[0];
            this.KIEU_THUOC_VT = args.Split('-')[1];
            this.ma_loaithuoc = args.Split('-')[2];
            this.ma_nhomthuoc = args.Split('-')[3];
            
            dtNgayIn.Value = dtFromDate.Value = dtToDate.Value =dtpNam.Value= globalVariables.SysDate;
         
            cmdExit.Click+=new EventHandler(cmdExit_Click);
            this.Load+=new EventHandler(frm_baocao_sudung_vacxin_Load);
            cmdBaoCao.Click+=new EventHandler(cmdBaoCao_Click);
            this.KeyDown+=new KeyEventHandler(frm_baocao_sudung_vacxin_KeyDown);
            cboKho.SelectedIndexChanged += new EventHandler(cboKho_SelectedIndexChanged);
            chkTheoNhomThuoc.CheckedChanged += new EventHandler(chkTheoNhomThuoc_CheckedChanged);
            optThang.CheckedChanged += _CheckedChanged;
            optQuy.CheckedChanged += _CheckedChanged;
            optNam.CheckedChanged += _CheckedChanged;

            gridEXExporter1.GridEX = grdList;
            CauHinh();
        }

        void _CheckedChanged(object sender, EventArgs e)
        {
           

        }
        void UpdateGroup()
        {
            try
            {
                if (m_dtReport == null || m_dtReport.Columns.Count <= 0) return;
                var counts = m_dtReport.AsEnumerable().GroupBy(x => x.Field<string>("tennhom"))
                    .Select(g => new { g.Key, Count = g.Count() });
                if (chkTheoNhomThuoc.Checked)
                {
                    if (grdList.RootTable.Groups.Count <= 0)
                    {
                        GridEXColumn gridExColumn = grdList.RootTable.Columns["tennhom"];
                        var gridExGroup = new GridEXGroup(gridExColumn);
                        grdList.RootTable.Groups.Add(gridExGroup);
                    }
                }
                else
                {
                    GridEXColumn gridExColumn = grdList.RootTable.Columns["tennhom"];
                    var gridExGroup = new GridEXGroup(gridExColumn);
                    grdList.RootTable.Groups.Clear();
                }
                grdList.UpdateData();
                grdList.Refresh();
            }
            catch
            {
            }
        }
        void modifyTieude()
        {
           
        }
        void chkTheoNhomThuoc_CheckedChanged(object sender, EventArgs e)
        {
            modifyTieude();
            UpdateGroup();
        }

       
        void txtLoaithuoc__OnEnterMe()
        {

        }
        void txtLoaithuoc__OnSelectionChanged()
        {

        }
        void cboKho_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!allowChanged) return;
            SelectStock();
        }
        void SelectStock()
        {
            if (Utility.Int32Dbnull(cboKho.SelectedValue, -1) < 0)
                _item = null;
            else
            {
                _item = new Select().From(TDmucKho.Schema).Where(TDmucKho.IdKhoColumn).IsEqualTo(Utility.Int32Dbnull(cboKho.SelectedValue)).ExecuteSingle<TDmucKho>();
                GetKieuThuocVT();
                BindThuocVT();
            }
        }
        void BindThuocVT()
        {
            AutocompleteThuoc();
            AutocompleteLoaithuoc();
        }
        private void AutocompleteLoaithuoc()
        {
            DataTable dtLoaithuoc = SPs.ThuocLayDanhmucLoaiThuocTheokho(Utility.Int32Dbnull(cboKho.SelectedValue, -1)).GetDataSet().Tables[0];
            txtLoaithuoc.Init(dtLoaithuoc, new List<string>() { DmucLoaithuoc.Columns.IdLoaithuoc, DmucLoaithuoc.Columns.MaLoaithuoc, DmucLoaithuoc.Columns.TenLoaithuoc });
        }
        private void AutocompleteThuoc()
        {

            try
            {
                DataTable _dataThuoc = SPs.ThuocLayDanhmucThuocTheokho(Utility.Int32Dbnull(cboKho.SelectedValue, -1)).GetDataSet().Tables[0];
                if (_dataThuoc == null)
                {
                    txtthuoc.dtData = null;
                    return;
                }
                txtthuoc.dtData = _dataThuoc;
                txtthuoc.ChangeDataSource();
            }
            catch
            {
            }
        }
        void GetKieuThuocVT()
        {
            try
            {

                if (_item != null)
                {
                    KIEU_THUOC_VT = _item.KhoThuocVt;

                    modifyTieude();
                }
                else
                {
                    KIEU_THUOC_VT = "ALL";
                }
            }
            catch
            {
                KIEU_THUOC_VT = "ALL";
            }
        }
        private void CauHinh()
        {
            HisDuocProperties =PropertyLib._HisDuocProperties;
        }
        
        /// <summary>
        /// hàm thực hiện việc đống form hiện tại
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private DataTable m_dtDrugData = new DataTable();
        /// <summary>
        /// load thông tin 
        /// của form hiện tai
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frm_baocao_sudung_vacxin_Load(object sender, EventArgs e)
        {
            DataTable dtkho = null;
           
            DataBinding.BindData(cboKho, dtkho, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
            DataTable m_dtNhomThuoc = new Select().From(DmucLoaithuoc.Schema).Where(DmucLoaithuoc.Columns.KieuThuocvattu).IsEqualTo(KIEU_THUOC_VT)
                .OrderAsc(DmucLoaithuoc.Columns.SttHthi).ExecuteDataSet().Tables[0];
            allowChanged = true;
            cboKho_SelectedIndexChanged(cboKho, e);
        }
        
        /// <summary>
        /// hàm thực hiện in phiếu báo cáo 
        /// thông tin 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                string nhomthuoc = "-1";

                nhomthuoc = txtLoaithuoc.MyID.ToString();
                string fromdate="01/01/2000";
                string todate="01/01/2000";
                string _value = "1";
                string _tondau = "Tồn đầu";
                string _toncuoi = "Tồn cuối";
                string FromDateToDate = Utility.FromToDateTime(dtFromDate.Text, dtToDate.Text);
                if (optThang.Checked)
                {
                    if (cboThang.SelectedIndex < 0)
                    {
                        Utility.ShowMsg("Bạn phải chọn Tháng báo cáo");
                        cboThang.Focus();
                        return;
                    }
                    _value = cboThang.SelectedValue.ToString();
                    _tondau = "Tồn đầu tháng " + _value;
                    _toncuoi = "Tồn cuối tháng " + _value;
                    FromDateToDate = "Tháng " + _value;
                    switch (_value)
                    {
                        case "2":
                            fromdate = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(_value, 2), 1).ToString("dd/MM/yyyy");
                            todate = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(_value, 2), 29).ToString("dd/MM/yyyy");
                            break;
                        case "4":
                        case "6":
                        case "9":
                        case "11":
                            fromdate = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(_value, 2), 1).ToString("dd/MM/yyyy");
                            todate = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(_value, 2), 30).ToString("dd/MM/yyyy");
                            break;
                        default:
                            fromdate = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(_value, 2), 1).ToString("dd/MM/yyyy");
                            todate = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(_value, 2), 31).ToString("dd/MM/yyyy");
                            break;
                    }
                }
                else if (optQuy.Checked)
                {
                    if (cboQuy.SelectedIndex < 0)
                    {
                        Utility.ShowMsg("Bạn phải chọn Quý báo cáo");
                        cboQuy.Focus();
                        return;
                    }
                    _value = cboQuy.SelectedValue.ToString();
                    _tondau = "Tồn đầu quý " + _value;
                    _toncuoi = "Tồn cuối quý " + _value;
                    FromDateToDate = "Quý " + _value;
                    switch (_value)
                    {
                        case "1":
                            fromdate = new DateTime(dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
                            todate = new DateTime(dtpNam.Value.Year, 3, 31).ToString("dd/MM/yyyy");
                            break;
                        case "2":
                            fromdate = new DateTime(dtpNam.Value.Year, 4, 1).ToString("dd/MM/yyyy");
                            todate = new DateTime(dtpNam.Value.Year, 6, 30).ToString("dd/MM/yyyy");
                            break;
                        case "3":
                            fromdate = new DateTime(dtpNam.Value.Year, 7, 1).ToString("dd/MM/yyyy");
                            todate = new DateTime(dtpNam.Value.Year, 9, 30).ToString("dd/MM/yyyy");
                            break;
                        case "4":
                            fromdate = new DateTime(dtpNam.Value.Year, 10, 1).ToString("dd/MM/yyyy");
                            todate = new DateTime(dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
                            break;
                        default:
                            fromdate = new DateTime(dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
                            todate = new DateTime(dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
                            break;
                    }
                }
                else if (optNam.Checked)
                {
                    FromDateToDate = "Năm " + dtpNam.Value.Year.ToString();
                    _tondau = "Tồn " + dtpNam.Value.AddYears(-1).Year.ToString();
                    _toncuoi = "Tồn " + dtpNam.Value.Year.ToString(); 
                    fromdate = new DateTime(dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
                    todate = new DateTime(dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
                }
                else
                {
                    _tondau = "Tồn đầu " + dtFromDate.Value.ToString("dd/MM/yyyy");
                    _toncuoi = "Tồn cuối " + dtToDate.Value.ToString("dd/MM/yyyy");
                    fromdate = dtFromDate.Value.ToString("dd/MM/yyyy");
                    todate = dtToDate.Value.ToString("dd/MM/yyyy");
                }
              

                m_dtReport = BAOCAO_THUOC.VacxinBaocaotinhinhsudung(fromdate,
                                        todate,
                                       Utility.Int32Dbnull(cboKho.SelectedValue), nhomthuoc, Utility.Int32Dbnull(txtthuoc.MyID, -1), chkBiendong.Checked ? 1 : 0);


                string _sort = "stt_hthi_nhom,tenbietduoc";
                Utility.SetDataSourceForDataGridEx(grdList, m_dtReport, true, true, "1=1", _sort);
                UpdateGroup();
                THU_VIEN_CHUNG.CreateXML(m_dtReport, "vacxin_baocao_tinhinhsudung.xml");
                if (m_dtReport.Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Warning);
                    return;
                }
                thuoc_baocao.BaocaotinhinhsudungVacxin(m_dtReport, KIEU_THUOC_VT, "BÁO CÁO SỬ DỤNG", _tondau, _toncuoi,
                                                                                      dtNgayIn.Value, FromDateToDate,
                                                                                      Utility.sDbnull(cboKho.Text), chkTheoNhomThuoc.Checked);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ ex.Message);
            }
        }
        /// <summary>
        /// hàm thực hiện việc phím tắt thông tin 
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frm_baocao_sudung_vacxin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if (e.KeyCode == Keys.F4) cmdBaoCao.PerformClick();
            if (e.KeyCode == Keys.F5) cmdExportToExcel.PerformClick();
        }

       

       

        private void cmdBaoCao_Click_1(object sender, EventArgs e)
        {

        }

        private void cmdExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (THU_VIEN_CHUNG.Laygiatrithamsohethong("BAOCAO_XUATTHEOMAU_EXCEL", "0", false) == "1")
                {
                  




                    string nhomthuoc = "-1";

                    nhomthuoc = txtLoaithuoc.MyID.ToString();
                    string fromdate = "01/01/2000";
                    string todate = "01/01/2000";
                    string _value = "1";
                    string _tondau = "Tồn đầu";
                    string _toncuoi = "Tồn cuối";
                    string FromDateToDate = Utility.FromToDateTime(dtFromDate.Text, dtToDate.Text);
                    if (optThang.Checked)
                    {
                        if (cboThang.SelectedIndex < 0)
                        {
                            Utility.ShowMsg("Bạn phải chọn Tháng báo cáo");
                            cboThang.Focus();
                            return;
                        }
                        _value = cboThang.SelectedValue.ToString();
                        _tondau = "Tồn đầu tháng " + _value;
                        _toncuoi = "Tồn cuối tháng " + _value;
                        FromDateToDate = "Tháng " + _value;
                        switch (_value)
                        {
                            case "2":
                                fromdate = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(_value, 2), 1).ToString("dd/MM/yyyy");
                                todate = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(_value, 2), 29).ToString("dd/MM/yyyy");
                                break;
                            case "4":
                            case "6":
                            case "9":
                            case "11":
                                fromdate = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(_value, 2), 1).ToString("dd/MM/yyyy");
                                todate = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(_value, 2), 30).ToString("dd/MM/yyyy");
                                break;
                            default:
                                fromdate = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(_value, 2), 1).ToString("dd/MM/yyyy");
                                todate = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(_value, 2), 31).ToString("dd/MM/yyyy");
                                break;
                        }
                    }
                    else if (optQuy.Checked)
                    {
                        if (cboQuy.SelectedIndex < 0)
                        {
                            Utility.ShowMsg("Bạn phải chọn Quý báo cáo");
                            cboQuy.Focus();
                            return;
                        }
                        _value = cboQuy.SelectedValue.ToString();
                        _tondau = "Tồn đầu quý " + _value;
                        _toncuoi = "Tồn cuối quý " + _value;
                        FromDateToDate = "Quý " + _value;
                        switch (_value)
                        {
                            case "1":
                                fromdate = new DateTime(dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
                                todate = new DateTime(dtpNam.Value.Year, 3, 31).ToString("dd/MM/yyyy");
                                break;
                            case "2":
                                fromdate = new DateTime(dtpNam.Value.Year, 4, 1).ToString("dd/MM/yyyy");
                                todate = new DateTime(dtpNam.Value.Year, 6, 30).ToString("dd/MM/yyyy");
                                break;
                            case "3":
                                fromdate = new DateTime(dtpNam.Value.Year, 7, 1).ToString("dd/MM/yyyy");
                                todate = new DateTime(dtpNam.Value.Year, 9, 30).ToString("dd/MM/yyyy");
                                break;
                            case "4":
                                fromdate = new DateTime(dtpNam.Value.Year, 10, 1).ToString("dd/MM/yyyy");
                                todate = new DateTime(dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
                                break;
                            default:
                                fromdate = new DateTime(dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
                                todate = new DateTime(dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
                                break;
                        }
                    }
                    else if (optNam.Checked)
                    {
                        FromDateToDate = "Năm " + dtpNam.Value.Year.ToString();
                        _tondau = "Tồn " + dtpNam.Value.AddYears(-1).Year.ToString();
                        _toncuoi = "Tồn " + dtpNam.Value.Year.ToString();
                        fromdate = new DateTime(dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
                        todate = new DateTime(dtpNam.Value.Year, 12, 31).ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        _tondau = "Tồn đầu " + dtFromDate.Value.ToString("dd/MM/yyyy");
                        _toncuoi = "Tồn cuối " + dtToDate.Value.ToString("dd/MM/yyyy");
                        fromdate = dtFromDate.Value.ToString("dd/MM/yyyy");
                        todate = dtToDate.Value.ToString("dd/MM/yyyy");
                    }


                   DataSet ds_dtReport = SPs.ThuocBaocaosudungVacxin(fromdate,
                                            todate,
                                           Utility.Int32Dbnull(cboKho.SelectedValue), nhomthuoc, Utility.Int32Dbnull(txtthuoc.MyID, -1), chkBiendong.Checked ? 1 : 0).GetDataSet();

                    DataTable ht_kho1 = ds_dtReport.Tables[0];
                    DataTable ht_kho21 = ds_dtReport.Tables[1];
                    DataTable ht_tong = ds_dtReport.Tables[2];
                    string _sort = "stt_hthi_nhom,tenbietduoc";
                  
                    UpdateGroup();
                   
                    if (ht_tong.Rows.Count <= 0)
                    {
                        Utility.ShowMsg("Không tìm thấy dữ liệu", "Thông báo", MessageBoxIcon.Warning);
                        return;
                    }
                    //thuoc_baocao.BaocaotinhinhsudungVacxin(m_dtReport, KIEU_THUOC_VT, baocaO_TIEUDE1.TIEUDE, _tondau, _toncuoi,
                    //                                                                      dtNgayIn.Value, FromDateToDate,
                    //                                                                      Utility.sDbnull(cboKho.Text), chkTheoNhomThuoc.Checked);
                    if (ht_tong.Rows.Count <= 0)
                    {
                        Utility.ShowMsg("Không có dữ liệu Thống kê theo điều kiện bạn chọn!");
                        Utility.DefaultNow(this);
                        return;
                    }
                    System.Globalization.CultureInfo viCulture = new CultureInfo("vi-VN");
                    
                    //DateTime tungay = dtFromDate.Value;
                    //DateTime denngay = dtToDate.Value;
                    //string ngaytu = tungay.ToString("dd");
                    //string thangtu = tungay.ToString("MM");
                    //string ngayden = denngay.ToString("dd");
                    //string thangden = denngay.ToString("MM");
                    //int namden = denngay.Year;
                    //DateTime today = DateTime.Now;
                    //string ngaybaocao = today.ToString("dd");
                    //string thangbaocao = today.ToString("MM");
                    //int nambaocao = today.Year;
                    //Utility.SetDataSourceForDataGridEx(grdList, m_dtReport, true, true, "1=1", "");
                    const string reportcode = "excel_vacxin_baocao_sudung";
                    string duongdan = Utility.GetPathExcel(reportcode);
                    var book = new C1XLBook();
                    book.Load(duongdan);
                    book.DefaultFont = new Font("Time New Roman", 11, FontStyle.Regular);
                    XLSheet sheet = book.Sheets[0];
                   
                    DataTable dt = ht_tong;
                    int idxRow = 1;
                    int idxColSh = 0;
                 
                    sheet[idxRow, idxColSh + 0].SetValue("STT", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 1].SetValue("Loại  bệnh", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 2].SetValue("Tên vắc xin", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 3].SetValue("Tên nhà sản xuất", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 4].SetValue("Số lô", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 5].SetValue("Số đăng ký", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 6].SetValue("Hạn dùng", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 7].SetValue("Tên nhà cung cấp", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 8].SetValue("Số tồn", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 9].SetValue("Số nhập", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 10].SetValue("Số tiêm", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 11].SetValue("Số hủy", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 12].SetValue("Số điều chuyển", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 13].SetValue("Số sử dụng (*)", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 14].SetValue("Số hiện còn", HamDungChung.StyleTiTleBorder(book));
                    idxRow++;
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        sheet[idxRow, idxColSh].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(book));
                        sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt.Rows[i]["tennhom"]), HamDungChung.styleStringLeft(book));
                         sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 3].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 4].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 5].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 7].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 8].SetValue(Convert.ToString(dt.Rows[i]["SL_TONDAU"]), HamDungChung.styleNumber_UnStyle(book));
                        sheet[idxRow, idxColSh + 9].SetValue(Convert.ToString(dt.Rows[i]["SLNHAP"]), HamDungChung.styleNumber_UnStyle(book));
                        sheet[idxRow, idxColSh + 10].SetValue(Convert.ToString(dt.Rows[i]["SLTIEM"]), HamDungChung.styleNumber_UnStyle(book));
                        sheet[idxRow, idxColSh + 11].SetValue(Convert.ToString(dt.Rows[i]["SLHUY"]), HamDungChung.styleNumber_UnStyle(book));
                        sheet[idxRow, idxColSh + 12].SetValue(0, HamDungChung.styleNumber_UnStyle(book));
                        sheet[idxRow, idxColSh + 13].SetValue(Convert.ToString(dt.Rows[i]["SLTIEM"]), HamDungChung.styleNumber_UnStyle(book));
                        sheet[idxRow, idxColSh + 14].SetValue(Convert.ToString(dt.Rows[i]["SL_TONCUOI"]), HamDungChung.styleNumber_UnStyle(book));
                        idxRow = idxRow + 1;
                    }
                    idxRow = idxRow + 1;
                    sheet[idxRow, idxColSh + 0].SetValue("STT", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 1].SetValue("Loại  bệnh", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 2].SetValue("Tên vắc xin", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 3].SetValue("Tên nhà sản xuất", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 4].SetValue("Số lô", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 5].SetValue("Số đăng ký", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 6].SetValue("Hạn dùng", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 7].SetValue("Tên nhà cung cấp", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 8].SetValue("Số tồn", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 9].SetValue("Số nhập", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 10].SetValue("Số tiêm", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 11].SetValue("Số hủy", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 12].SetValue("Số điều chuyển", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 13].SetValue("Số sử dụng (*)", HamDungChung.StyleTiTleBorder(book));
                    sheet[idxRow, idxColSh + 14].SetValue("Số hiện còn", HamDungChung.StyleTiTleBorder(book));
                    idxRow = idxRow + 1;
                    DataTable dt1 = ht_kho1;
                    int stt = 1;
                    string sGroup1 = string.Empty;
                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {
                        if (sGroup1 != Utility.sDbnull(dt1.Rows[i]["tennhom"]))
                        {
                            sGroup1 = Utility.sDbnull(dt1.Rows[i]["tennhom"]);
                            //DataRow[] rows = dt1.Select(string.Format("tennhom = {0}"), Convert.ToString(dt.Rows[i]["tennhom"]));
                            //int countrow_tennhom = rows.Length;
                            sheet[idxRow, 0].SetValue(Utility.sDbnull(stt), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, 1].SetValue(Utility.sDbnull(sGroup1), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, 8].SetValue(Utility.DecimaltoDbnull(dt.Compute("SUM(SL_TONDAU)", "tennhom = '" + sGroup1 + "'"), 0), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, 9].SetValue(Utility.DecimaltoDbnull(dt.Compute("SUM(SLNHAP)", "tennhom = '" + sGroup1 + "'"), 0), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, 10].SetValue(Utility.DecimaltoDbnull(dt.Compute("SUM(SLTIEM)", "tennhom = '" + sGroup1 + "'"), 0), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, 11].SetValue(Utility.DecimaltoDbnull(dt.Compute("SUM(SLHUY)", "tennhom = '" + sGroup1 + "'"), 0), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, 12].SetValue(Utility.DecimaltoDbnull(dt.Compute("0", "tennhom = '" + sGroup1 + "'"), 0), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, 13].SetValue(Utility.DecimaltoDbnull(dt.Compute("SUM(SLTIEM)", "tennhom = '" + sGroup1 + "'"), 0), HamDungChung.styleStringLeft(book));
                            sheet[idxRow, 14].SetValue(Utility.DecimaltoDbnull(dt.Compute("SUM(SL_TONCUOI)", "tennhom = '" + sGroup1 + "'"), 0), HamDungChung.styleStringLeft(book));
                            idxRow++;
                            stt++;
                            //idxRow = idxRow + countrow_tennhom;
                        }
                        
                        //sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt1.Rows[i]["tennhom"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(dt1.Rows[i]["tenbietduoc"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 3].SetValue(Convert.ToString(dt1.Rows[i]["hang_sanxuat"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 4].SetValue(Convert.ToString(dt1.Rows[i]["so_lo"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 5].SetValue(Convert.ToString(dt1.Rows[i]["so_dky"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString(dt1.Rows[i]["ngay_hethan"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 7].SetValue(Convert.ToString(dt1.Rows[i]["ten_nhacungcap"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 8].SetValue(Utility.DecimaltoDbnull(dt1.Rows[i]["SL_TONDAU"]), HamDungChung.styleNumber_UnStyle(book));
                        sheet[idxRow, idxColSh + 9].SetValue(Utility.DecimaltoDbnull(dt1.Rows[i]["SLNHAP"]), HamDungChung.styleNumber_UnStyle(book));
                        sheet[idxRow, idxColSh + 10].SetValue(Utility.DecimaltoDbnull(dt1.Rows[i]["SLTIEM"]), HamDungChung.styleNumber_UnStyle(book));
                        sheet[idxRow, idxColSh + 11].SetValue(Utility.DecimaltoDbnull(dt1.Rows[i]["SLHUY"]), HamDungChung.styleNumber_UnStyle(book));
                        sheet[idxRow, idxColSh + 12].SetValue(Utility.DecimaltoDbnull("0"), HamDungChung.styleNumber_UnStyle(book));
                        sheet[idxRow, idxColSh + 13].SetValue(Utility.DecimaltoDbnull(dt1.Rows[i]["SLTIEM"]), HamDungChung.styleNumber_UnStyle(book));
                        sheet[idxRow, idxColSh + 14].SetValue(Utility.DecimaltoDbnull(dt1.Rows[i]["SL_TONCUOI"]), HamDungChung.styleNumber_UnStyle(book));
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
                    if (grdList.RowCount <= 0)
                    {
                        Utility.ShowMsg("Không có dữ liệu để xuất file excel", "Thông báo");
                        return;
                    }
                    gridEXExporter1.GridEX = grdList;

                    saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
                    saveFileDialog1.FileName = string.Format("{0}.xls", "BÁO CÁO SỬ DỤNG");
                    //saveFileDialog1.ShowDialog();
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        string sPath = saveFileDialog1.FileName;
                        FileStream fs = new FileStream(sPath, FileMode.Create);
                        fs.CanWrite.CompareTo(true);
                        fs.CanRead.CompareTo(true);
                        gridEXExporter1.Export(fs);
                        fs.Dispose();
                    }
                    saveFileDialog1.Dispose();
                    saveFileDialog1.Reset();
                }
            }
            catch (Exception exception)
            {

            }


            string inputFilePath = "input.xlsx";
            string outputFilePath = "output.xlsx";

            // Create an instance of C1Excel
            var workbook = new C1XLBook();

            // Load an existing Excel file or create a new one
            workbook.Load(inputFilePath);

         

            // Save the modified workbook to a new file
            workbook.Save(outputFilePath);

        }
   
        private void frm_baocao_sudung_vacxin_KeyDown_1(object sender, KeyEventArgs e)
        {

        }
        /// <summary>
        /// hàm thực hiện việc 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdGetDataDrug_Click(object sender, EventArgs e)
        {
           
        }

        private void cboThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (optThang.Checked)
            {
                var myDate = cboThang.SelectedValue;
                //  fromdate = new DateTime(dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
                // todate = new DateTime(dtpNam.Value.Year, 3, 31).ToString("dd/MM/yyyy");
                var startOfMonth = new DateTime(dtpNam.Value.Year, Utility.Int32Dbnull(myDate), 1);
                dtFromDate.Value = startOfMonth;
                var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
                dtToDate.Value = endOfMonth;
            }
        }

        private void cboQuy_SelectedValueChanged(object sender, EventArgs e)
        {
            if (optQuy.Checked)
            {
                var fromdate = new DateTime();
                var todate = new DateTime();
                switch (Utility.sDbnull(cboQuy.SelectedValue))
                {
                    case "1":
                        fromdate = new DateTime(dtpNam.Value.Year, 1, 1);
                        dtFromDate.Value = fromdate;

                        todate = new DateTime(dtpNam.Value.Year, 3, 31);
                        dtToDate.Value = todate;
                        break;
                    case "2":
                        fromdate = new DateTime(dtpNam.Value.Year, 4, 1);
                        dtFromDate.Value = fromdate;

                        todate = new DateTime(dtpNam.Value.Year, 6, 30);
                        dtToDate.Value = todate;
                        break;
                    case "3":
                        fromdate = new DateTime(dtpNam.Value.Year, 7, 1);
                        dtFromDate.Value = fromdate;

                        todate = new DateTime(dtpNam.Value.Year, 9, 30);
                        dtToDate.Value = todate;
                        break;
                    case "4":
                        fromdate = new DateTime(dtpNam.Value.Year, 10, 1);
                        dtFromDate.Value = fromdate;

                        todate = new DateTime(dtpNam.Value.Year, 12, 31);
                        dtToDate.Value = todate;
                        break;
                    default:
                        fromdate = new DateTime(dtpNam.Value.Year, 1, 1);
                        dtFromDate.Value = fromdate;

                        todate = new DateTime(dtpNam.Value.Year, 12, 31);
                        dtToDate.Value = todate;
                        break;
                }
            }
        }

        private void dtpNam_ValueChanged(object sender, EventArgs e)
        {
            if (optNam.Checked)
            {
                var myDate = dtpNam.Value;
                //  fromdate = new DateTime(dtpNam.Value.Year, 1, 1).ToString("dd/MM/yyyy");
                // todate = new DateTime(dtpNam.Value.Year, 3, 31).ToString("dd/MM/yyyy");
                var startOfMonth = new DateTime(dtpNam.Value.Year, 1, 1);
                dtFromDate.Value = startOfMonth;
                var endOfMonth = new DateTime(dtpNam.Value.Year, 12, 31);
                dtToDate.Value = endOfMonth;
            }
        }
    }
}
