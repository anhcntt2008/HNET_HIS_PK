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
    public partial class frm_baocaothanhtoanchitiet : Form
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

        public frm_baocaothanhtoanchitiet(string args)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            this.args = args;
            Initevents();
            cmdExit.Click += cmdExit_Click;
            dtNgayInPhieu.Value = globalVariables.SysDate;
            dtToDate.Value = dtNgayInPhieu.Value = dtFromDate.Value = globalVariables.SysDate;
        }
        public frm_baocaothanhtoanchitiet()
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
            Load += frm_baocaothanhtoanchitiet_Load;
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

        private void frm_baocaothanhtoanchitiet_Load(object sender, EventArgs e)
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
                dataSet =
                    SPs.BaocaoThanhtoanChitiet(dtFromDate.Value, dtToDate.Value, args,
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
                string reportCode = "baocao_thanhtoan_chitiet";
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
                    sheet[idxRow, idxColSh].SetValue(Convert.ToInt32(i + 1), HamDungChung.styleDecimalAllBorder(book));
                        sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt.Rows[i]["ma_luotkham"]), HamDungChung.styleStringCenter(book));
                        sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(dt.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 3].SetValue(Convert.ToString(dt.Rows[i]["TenNguoiMua"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 4].SetValue(Convert.ToString(dt.Rows[i]["MaSoThue"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 5].SetValue(Convert.ToString(dt.Rows[i]["dia_chi"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString(dt.Rows[i]["dien_thoai"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 7].SetValue(Convert.ToString(dt.Rows[i]["SoTaiKhoan"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 8].SetValue(Convert.ToString(dt.Rows[i]["NganHang"]), HamDungChung.styleStringLeft(book));
                        sheet[idxRow, idxColSh + 9].SetValue(Convert.ToString(dt.Rows[i]["HinhThucTT"]), HamDungChung.styleStringLeft(book));
                        long idthanhtoan = Utility.Int64Dbnull(dt.Rows[i]["id_thanhtoan"]);
                        int idxRowchitiet = idxRow;
                        DataRow [] drthanhtoan = dtChitiet.Select(" id_thanhtoan = " + idthanhtoan + " ");
                        if (drthanhtoan.Any())
                        {
                            DataTable dtThanhtoan = drthanhtoan.CopyToDataTable();
                            for (int j = 0; j < dtThanhtoan.Rows.Count; j++)
                            {
                                if (j == 0)
                                {
                                    sheet[idxRowchitiet, idxColSh + 10].SetValue(Convert.ToString(dtThanhtoan.Rows[j]["MaSanPham"]), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 11].SetValue(Convert.ToString(dtThanhtoan.Rows[j]["SanPham"]), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 12].SetValue(Convert.ToString(dtThanhtoan.Rows[j]["DonViTinh"]), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 13].SetValue(Convert.ToDecimal(dtThanhtoan.Rows[j]["SoLuong"]), HamDungChung.styleDecimalAllBorder(book));
                                    sheet[idxRowchitiet, idxColSh + 14].SetValue(Convert.ToDecimal(dtThanhtoan.Rows[j]["DonGia"]), HamDungChung.styleDecimalAllBorder(book));
                                    sheet[idxRowchitiet, idxColSh + 15].SetValue(Convert.ToInt32(dtThanhtoan.Rows[j]["TCSP"]), HamDungChung.styleDecimalZeroAllBorder(book));
                                    sheet[idxRowchitiet, idxColSh + 16].SetValue(Convert.ToDecimal(dtThanhtoan.Rows[j]["ThanhTien"]), HamDungChung.styleDecimalAllBorder(book));
                                }
                                else
                                {
                                    sheet[idxRowchitiet, idxColSh].SetValue(Convert.ToString(""),     HamDungChung.styleStringCenter(book));
                                    sheet[idxRowchitiet, idxColSh + 1].SetValue(Convert.ToString(""), HamDungChung.styleStringCenter(book));
                                    sheet[idxRowchitiet, idxColSh + 2].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 3].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 4].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 5].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 6].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 7].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 8].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 9].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 10].SetValue(Convert.ToString(dtThanhtoan.Rows[j]["MaSanPham"]), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 11].SetValue(Convert.ToString(dtThanhtoan.Rows[j]["SanPham"]), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 12].SetValue(Convert.ToString(dtThanhtoan.Rows[j]["DonViTinh"]), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 13].SetValue(Convert.ToDecimal(dtThanhtoan.Rows[j]["SoLuong"]), HamDungChung.styleDecimalAllBorder(book));
                                    sheet[idxRowchitiet, idxColSh + 14].SetValue(Convert.ToDecimal(dtThanhtoan.Rows[j]["DonGia"]), HamDungChung.styleDecimalAllBorder(book));
                                    sheet[idxRowchitiet, idxColSh + 15].SetValue(Convert.ToInt32(dtThanhtoan.Rows[j]["TCSP"]), HamDungChung.styleDecimalZeroAllBorder(book));
                                    sheet[idxRowchitiet, idxColSh + 16].SetValue(Convert.ToDecimal(dtThanhtoan.Rows[j]["ThanhTien"]), HamDungChung.styleDecimalAllBorder(book));
                                    sheet[idxRowchitiet, idxColSh + 17].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 18].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 19].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 20].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                    sheet[idxRowchitiet, idxColSh + 21].SetValue(Convert.ToString(""), HamDungChung.styleStringLeft(book));
                                }
                               
                                idxRowchitiet = idxRowchitiet + 1;
                            }
                        }
                        sheet[idxRow, idxColSh + 17].SetValue(Convert.ToDecimal(dt.Rows[i]["TongTienSanPham"]), HamDungChung.styleDecimalAllBorder(book));
                        sheet[idxRow, idxColSh + 18].SetValue(Convert.ToDecimal(dt.Rows[i]["BnThanhToan"]), HamDungChung.styleDecimalAllBorder(book));
                        sheet[idxRow, idxColSh + 19].SetValue(Convert.ToDecimal(dt.Rows[i]["BHYTThanhToan"]), HamDungChung.styleDecimalAllBorder(book));
                        sheet[idxRow, idxColSh + 20].SetValue(Convert.ToDecimal(dt.Rows[i]["BnTamUng"]), HamDungChung.styleDecimalAllBorder(book));
                        sheet[idxRow, idxColSh + 21].SetValue(Convert.ToDecimal(dt.Rows[i]["TienHoanLai"]), HamDungChung.styleDecimalAllBorder(book));
                        idxRow = idxRowchitiet;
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

        private void cmdPrint_Click_1(object sender, EventArgs e)
        {

        }

        private void cmdExportToExcel_Click_1(object sender, EventArgs e)
        {

        }


    }
}