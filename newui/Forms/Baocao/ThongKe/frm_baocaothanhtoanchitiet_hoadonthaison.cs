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
    public partial class frm_baocaothanhtoanchitiet_hoadonthaison : Form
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

        public frm_baocaothanhtoanchitiet_hoadonthaison(string args)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            this.args = args;
            Initevents();
            cmdExit.Click += cmdExit_Click;
            dtNgayInPhieu.Value = globalVariables.SysDate;
            dtToDate.Value = dtNgayInPhieu.Value = dtFromDate.Value = globalVariables.SysDate;
        }
        public frm_baocaothanhtoanchitiet_hoadonthaison()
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
            Load += frm_baocaothanhtoanchitiet_hoadonthaison_Load;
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

        private void frm_baocaothanhtoanchitiet_hoadonthaison_Load(object sender, EventArgs e)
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
                dataSet = SPs.BaocaoThanhtoanChitietHoadonThaison(dtFromDate.Value, dtToDate.Value, args,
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
                string reportCode = "baocao_thanhtoan_chitiet_hoadon_thaison";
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
                    sheet[idxRow, idxColSh].SetValue(Convert.ToString(dt.Rows[i]["mau_hd"]), HamDungChung.styleStringCenter(book));
                    sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt.Rows[i]["kihieu_hd"]), HamDungChung.styleStringCenter(book));
                    sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(dt.Rows[i]["ngay_hd"]), HamDungChung.styleStringCenter(book));
                    sheet[idxRow, idxColSh + 3].SetValue(Convert.ToString(dt.Rows[i]["so_bienlai"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 4].SetValue(Convert.ToString(dt.Rows[i]["ma_sothue"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 5].SetValue(Convert.ToString(dt.Rows[i]["ma_donvi"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString(dt.Rows[i]["ten_donvi"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 7].SetValue(Convert.ToString(dt.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 8].SetValue(Convert.ToString(dt.Rows[i]["ho_ten"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 9].SetValue(Convert.ToString(dt.Rows[i]["email"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 10].SetValue(Convert.ToString(dt.Rows[i]["ma_nguyente"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 11].SetValue(Convert.ToString(dt.Rows[i]["ti_gia"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 12].SetValue(Convert.ToString(dt.Rows[i]["ht_tt"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 13].SetValue(Convert.ToString(dt.Rows[i]["ptram_chietkhau"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 14].SetValue(Convert.ToString(dt.Rows[i]["tong_chietkhau"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 15].SetValue(Convert.ToString(dt.Rows[i]["ma_hang"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 16].SetValue(Convert.ToString(dt.Rows[i]["ten_hang"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 17].SetValue(Convert.ToString(dt.Rows[i]["ma_donvitinh"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 18].SetValue(Convert.ToString(dt.Rows[i]["so_luong"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 19].SetValue(Convert.ToString(dt.Rows[i]["don_gia"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 20].SetValue(Convert.ToString(dt.Rows[i]["tien_chietkhau"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 21].SetValue(Convert.ToString(dt.Rows[i]["thanh_tien"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 22].SetValue(Convert.ToString(dt.Rows[i]["ptram_vat"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 23].SetValue(Convert.ToString(dt.Rows[i]["tien_thuevat"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 24].SetValue(Convert.ToString(dt.Rows[i]["sodienthoai"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 25].SetValue(Convert.ToString(dt.Rows[i]["sodienthoai_nhanhoadon"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 26].SetValue(Convert.ToString(dt.Rows[i]["fax"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 27].SetValue(Convert.ToString(dt.Rows[i]["ma_chinhanh"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 28].SetValue(Convert.ToString(dt.Rows[i]["so_taikhoan"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 29].SetValue(Convert.ToString(dt.Rows[i]["ten_nganhang"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 30].SetValue(Convert.ToString(dt.Rows[i]["han_thanhtoan"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 31].SetValue(Convert.ToString(dt.Rows[i]["ten_hangchung"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 32].SetValue(Convert.ToString(dt.Rows[i]["ghichu_hoadon"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 33].SetValue(Convert.ToString(dt.Rows[i]["ghichu_noibo"]), HamDungChung.styleStringLeft(book));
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
    }
}