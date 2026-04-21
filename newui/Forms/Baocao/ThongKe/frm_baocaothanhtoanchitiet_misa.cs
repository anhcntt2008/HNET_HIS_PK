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
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using AggregateFunction = Janus.Windows.GridEX.AggregateFunction;
//using reports.Baocao;


namespace VNS.HIS.UI.Baocao
{
    public partial class frm_baocaothanhtoanchitiet_misa : Form
    {
        private readonly string args = "";
        private MoneyByLetter _moneyByLetter = new MoneyByLetter();
        public DataTable _reportTable = new DataTable();
        DataSet dataSet = new DataSet();
        DataTable dtChitiet = new DataTable();
        private bool m_blnhasLoaded;
        private DataTable m_dtKhoathucHien = new DataTable();
        private string reportname = "";
        private string tieude = "";
        private int _iddichvuchitiet = new int();
        private string _mabschidinh = "-1";
        private decimal tong_tien;

        public frm_baocaothanhtoanchitiet_misa(string args)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            this.args = args;
            Initevents();
            cmdExit.Click += cmdExit_Click;
            dtNgayInPhieu.Value = globalVariables.SysDate;
            dtToDate.Value = dtNgayInPhieu.Value = dtFromDate.Value = globalVariables.SysDate;
        }
        public frm_baocaothanhtoanchitiet_misa()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            Initevents();
            cmdExit.Click += cmdExit_Click;
            dtNgayInPhieu.Value = globalVariables.SysDate;
            dtToDate.Value = dtNgayInPhieu.Value = dtFromDate.Value = globalVariables.SysDate;
        }

        private void Initevents()
        {
            cmdExportToExcel.Click += cmdExportToExcel_Click;
            cmdPrint.Click += cmdPrint_Click;
            cmdExit.Click += cmdExit_Click;
            Load += frm_baocaothanhtoanchitiet_misa_Load;
            cbokhoa.SelectedIndexChanged += cbokhoa_SelectedIndexChanged;
        }

        private void cbokhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            // DataBinding.BindDataCombobox(cboPhong, THU_VIEN_CHUNG.Laydanhsachphongthuockhoa(Utility.sDbnull( cbokhoa.SelectedValue,"-1"),-1), DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong, "----Chọn phòng thực hiện ----",true);
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frm_baocaothanhtoanchitiet_misa_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dtNhomdichvu = new Select().From(VDmucDichvucl.Schema).ExecuteDataSet().Tables[0];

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
                DataTable dtdmuc = new Select().From(DmucDichvuclsChitiet.Schema).Where(DmucDichvuclsChitiet.Columns.TrangThai).IsEqualTo(1).ExecuteDataSet().Tables[0];
                txtchitietdichvu.Init(dtdmuc,
                    new List<string>
                    {
                        DmucDichvuclsChitiet.Columns.IdChitietdichvu,
                        DmucDichvuclsChitiet.Columns.MaChitietdichvu,
                        DmucDichvuclsChitiet.Columns.TenChitietdichvu
                    });
                txtchitietdichvu.SetId(-1);
                DataTable dtBacsi = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, -1);
                m_blnhasLoaded = true;
            }
            catch (Exception ex)
            {
                Utility.CatchException("Lỗi khi load chức năng!", ex);
            }
        }
        

        /// <summary>
        /// hàm thực hiện việc in phiếu xét nghiêm
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdPrint_Click(object sender, EventArgs e)
        {
            try
            {
                dataSet = SPs.BaocaoThanhtoanChitietMisa(dtFromDate.Value, dtToDate.Value, args,
                        Utility.Int16Dbnull(cboDoituongKCB.SelectedValue), "").GetDataSet();
                _reportTable = dataSet.Tables[0];
                dtChitiet = dataSet.Tables[1];
                THU_VIEN_CHUNG.CreateXML(_reportTable, "baocao_thanhtoan_chitiet.XML");
                if (_reportTable.Rows.Count > 0)
                {
                    Utility.SetDataSourceForDataGridEx(grdList, _reportTable, false, true, "1=1", "");
                    cmdExportToExcel.PerformClick();
                }
                else
                {
                    Utility.ShowMsg("Không có dữ liệu tìm kiếm");
                    grdList.DataSource = null;
                }
               
           
            }
            catch (Exception ex)
            {
                Utility.CatchException("Lỗi khi in báo cáo", ex);
            }
        }


        private void cmdExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                Utility.UpdateLogotoDatatable(ref _reportTable);
                string reportCode = "baocao_thanhtoan_chitiet_misa";
                string duongdan = Utility.GetPathExcel(reportCode);
                var book = new C1XLBook();
                book.Load(duongdan);
                book.DefaultFont = new Font("Time New Roman", 11, FontStyle.Regular);
                XLSheet sheet = book.Sheets[0];
                DataTable dt = _reportTable;
                int idxRow = 1;
                int idxColSh = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sheet[idxRow, idxColSh].SetValue(Convert.ToString(dt.Rows[i]["hienthi_trenso"]), HamDungChung.styleStringCenter(book));
                    sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt.Rows[i]["hinhthuc_banhang"]), HamDungChung.styleStringCenter(book));
                    sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(dt.Rows[i]["phuongthuc_thanhtoan"]), HamDungChung.styleStringCenter(book));
                    sheet[idxRow, idxColSh + 3].SetValue(Convert.ToString(dt.Rows[i]["kiemphieu_xuatkho"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 4].SetValue(Convert.ToString(dt.Rows[i]["lapkem_hoadon"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 5].SetValue(Convert.ToString(dt.Rows[i]["dalap_hoadon"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString(dt.Rows[i]["ngay_hachtoan"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 7].SetValue(Convert.ToString(dt.Rows[i]["ngay_chungtu"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 8].SetValue(Convert.ToString(dt.Rows[i]["so_chungtu"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 9].SetValue(Convert.ToString(dt.Rows[i]["so_phieuxuat"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 10].SetValue(Convert.ToString(dt.Rows[i]["lydo_xuat"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 11].SetValue(Convert.ToString(dt.Rows[i]["so_hoadon"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 12].SetValue(Convert.ToString(dt.Rows[i]["ngay_hoadon"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 13].SetValue(Convert.ToString(dt.Rows[i]["ma_khachhang"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 14].SetValue(Convert.ToString(dt.Rows[i]["ten_khachhang"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 15].SetValue(Convert.ToString(dt.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 16].SetValue(Convert.ToString(dt.Rows[i]["ma_sothue"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 17].SetValue(Convert.ToString(dt.Rows[i]["dien_giai"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 18].SetValue(Convert.ToString(dt.Rows[i]["taikhoan_nop"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 19].SetValue(Convert.ToString(dt.Rows[i]["nhanvien_banhang"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 20].SetValue(Convert.ToString(dt.Rows[i]["ma_hang"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 21].SetValue(Convert.ToString(dt.Rows[i]["ten_hang"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 22].SetValue(Convert.ToString(dt.Rows[i]["hang_khuyenmai"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 23].SetValue(Convert.ToString(dt.Rows[i]["taikhoan_no"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 24].SetValue(Convert.ToString(dt.Rows[i]["taikhoan_thu"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 25].SetValue(Convert.ToString(dt.Rows[i]["donvi_tinh"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 26].SetValue(Convert.ToDecimal(dt.Rows[i]["so_luong"]), HamDungChung.styleDecimalAllBorder(book));
                    sheet[idxRow, idxColSh + 27].SetValue(Convert.ToDecimal(dt.Rows[i]["dongia_sauthue"]), HamDungChung.styleDecimalAllBorder(book));
                    sheet[idxRow, idxColSh + 28].SetValue(Convert.ToDecimal(dt.Rows[i]["don_gia"]), HamDungChung.styleDecimalAllBorder(book));
                    sheet[idxRow, idxColSh + 29].SetValue(Convert.ToDecimal(dt.Rows[i]["thanh_tien"]), HamDungChung.styleDecimalAllBorder(book));
                    sheet[idxRow, idxColSh + 30].SetValue(Convert.ToDecimal(dt.Rows[i]["tile_chietkhau"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 31].SetValue(Convert.ToDecimal(dt.Rows[i]["tien_chietkhau"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 32].SetValue(Convert.ToString(dt.Rows[i]["taikhoan_chietkhau"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 33].SetValue(Convert.ToString(dt.Rows[i]["gia_tinhthue"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 34].SetValue(Convert.ToString(dt.Rows[i]["ptram_thue"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 35].SetValue(Convert.ToString(dt.Rows[i]["tienthue_xuat"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 36].SetValue(Convert.ToString(dt.Rows[i]["taikhoan_thue"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 37].SetValue(Convert.ToString(dt.Rows[i]["thue_gtgt"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 38].SetValue(Convert.ToString(dt.Rows[i]["tienthue_gtgt"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 39].SetValue(Convert.ToString(dt.Rows[i]["taikhoan_gtgt"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 40].SetValue(Convert.ToString(dt.Rows[i]["hanghoa_khongkhaithue"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 41].SetValue(Convert.ToString(dt.Rows[i]["kho"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 42].SetValue(Convert.ToString(dt.Rows[i]["taikhoan_giavon"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 43].SetValue(Convert.ToString(dt.Rows[i]["taikhoan_kho"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 44].SetValue(Convert.ToString(dt.Rows[i]["dongia_von"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 45].SetValue(Convert.ToString(dt.Rows[i]["tien_von"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 46].SetValue(Convert.ToString(dt.Rows[i]["hanghoa_giuho"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 47].SetValue(Convert.ToString(dt.Rows[i]["ptram_thue"]), HamDungChung.styleStringLeft(book));
                    idxRow = idxRow + 1;
                }
                string getTime = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
                string pathDirectory = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
                if (!Directory.Exists(pathDirectory))
                {
                    Directory.CreateDirectory(pathDirectory);
                }

                book.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\" + reportCode +
                          getTime + ".xls");
                Process.Start(
                    new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\" +
                                         reportCode + getTime + ".xls"));
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:" +exception.Message);
            }
        }

        private void cmdExportToExcel_Click_1(object sender, EventArgs e)
        {

        }

        private void cmdPrint_Click_1(object sender, EventArgs e)
        {

        }
    }
}