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
using VNS.HIS.BusRule.Class;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.BHYT.GiayNghiOm
{
    public partial class frm_danhsach_thongtin_nghiom : Form
    {
        private readonly string thamso = "";
        public DataTable _dtData = new DataTable();
        private MoneyByLetter _moneyByLetter = new MoneyByLetter();
        private bool m_blnhasLoaded = false;
        private DataTable m_dtKhoathucHien = new DataTable();
        private string reportname = "";
        private string tieude = "";
        private decimal tong_tien = 0m;
        private  NghiOm _nghiOm = new NghiOm();
        public frm_danhsach_thongtin_nghiom()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            dtNgayInPhieu.Value = globalVariables.SysDate;
            dtToDate.Value = dtNgayInPhieu.Value = dtFromDate.Value = globalVariables.SysDate;
        }

        private void frm_danhsach_thongtin_nghiom_Load(object sender, EventArgs e)
        {
            try
            {
                DataBinding.BindDataCombobox(cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(),
                                             DmucDoituongkcb.Columns.IdDoituongKcb,
                                             DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);

                m_dtKhoathucHien = THU_VIEN_CHUNG.Laydanhmuckhoa("ALL", 0);
                DataBinding.BindDataCombobox(cboKhoa, m_dtKhoathucHien,
                                             DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong,
                                             "Chọn khoa KCB", true);
                EnumerableRowCollection<DataRow> query = from khoa in m_dtKhoathucHien.AsEnumerable()
                                                         where
                                                             Utility.sDbnull(khoa[DmucKhoaphong.Columns.MaKhoaphong]) ==
                                                             globalVariables.MA_KHOA_THIEN
                                                         select khoa;
                if (query.Count() > 0)
                {
                    cboKhoa.SelectedValue = globalVariables.MA_KHOA_THIEN;
                }
            }
            catch (Exception ex)
            {
                Utility.CatchException("Lỗi khi load chức năng!", ex);
            }
        }

        private void chkByDate_CheckedChanged(object sender, EventArgs e)
        {
            dtToDate.Enabled = dtFromDate.Enabled = chkByDate.Checked;
        }

        private void frm_danhsach_thongtin_nghiom_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if (e.KeyCode == Keys.F4) cmdInPhieuXN.PerformClick();
            if (e.KeyCode == Keys.F5) cmdExportToExcel.PerformClick();
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cmdExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                int trangthai = radcapphat.Checked ? 1 : 0;
                DataTable dtTable = _nghiOm.BaoCaoDanhSachNghiOm(dtFromDate.Value, dtToDate.Value,
                    globalVariables.MA_KHOA_THIEN, trangthai);
                string reportcode = "baocao_danhsach_nghiom";
                string duongdan = Utility.GetPathExcel(reportcode);
                var book = new C1XLBook();
                book.Load(duongdan);
                book.DefaultFont = new Font("Time New Roman", 11, FontStyle.Regular);
                XLSheet sheet = book.Sheets[0];
                DataTable dt = dtTable;
                int idxRow = 1;
                int idxColSh = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sheet[idxRow, idxColSh].SetValue(i + 1, HamDungChung.styleNumber_UnStyle(book));
                    sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt.Rows[i]["MA_CT"]), HamDungChung.styleStringCenter(book));
                    sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(dt.Rows[i]["SO_KCB"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 3].SetValue(Convert.ToString(dt.Rows[i]["MA_BV"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 4].SetValue(Convert.ToString(dt.Rows[i]["MA_BS"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 5].SetValue(Convert.ToString(dt.Rows[i]["MA_SOBHXH"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString(dt.Rows[i]["MA_THE"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 7].SetValue(Convert.ToString(dt.Rows[i]["HO_TEN"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 8].SetValue(Convert.ToString(dt.Rows[i]["NGAY_SINH"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 9].SetValue(Convert.ToString(dt.Rows[i]["GIOI_TINH"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 10].SetValue(Convert.ToString(dt.Rows[i]["PP_DIEUTRI"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 11].SetValue(Convert.ToString(dt.Rows[i]["MA_DVI"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 12].SetValue(Convert.ToString(dt.Rows[i]["TEN_DVI"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 13].SetValue(Convert.ToString(dt.Rows[i]["TU_NGAY"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 14].SetValue(Convert.ToString(dt.Rows[i]["DEN_NGAY"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 15].SetValue(Convert.ToInt32(dt.Rows[i]["SO_NGAY"]), HamDungChung.styleNumber(book));
                    sheet[idxRow, idxColSh + 16].SetValue(Convert.ToString(dt.Rows[i]["HO_TEN_CHA"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 17].SetValue(Convert.ToString(dt.Rows[i]["HO_TEN_ME"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 18].SetValue(Convert.ToString(dt.Rows[i]["NGAY_CT"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 19].SetValue(Convert.ToString(dt.Rows[i]["NGUOI_DAI_DIEN"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 20].SetValue(Convert.ToString(dt.Rows[i]["TEN_BSY"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 21].SetValue(Convert.ToString(dt.Rows[i]["SERI"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 22].SetValue(Convert.ToString(dt.Rows[i]["MAU_SO"]), HamDungChung.styleStringLeft(book));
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
                Process.Start(
                    new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\" +
                                         reportcode + getTime + ".xls"));
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:" + exception.Message);
            }
        }

        private void cmdInPhieuXN_Click(object sender, EventArgs e)
        {
            int trangthai = radcapphat.Checked ? 1 : 0;
            DataTable dtTable = _nghiOm.BaoCaoDanhSachNghiOm(dtFromDate.Value, dtToDate.Value,
                globalVariables.MA_KHOA_THIEN, trangthai);
            grdList.DataSource = dtTable;
            THU_VIEN_CHUNG.CreateXML(dtTable, "baocao_danhsach_nghiom.xml");
            if (dtTable.Rows.Count <= 0)
            {
                Utility.ShowMsg("Không có dữ liệu để báo cáo","Thông báo", MessageBoxIcon.Warning);
            }
            else
            {
                string condition = string.Format("Từ ngày {0} đến ngày {1} - Loại báo cáo {2}",
                    dtFromDate.Value.ToString("dd/MM/yyyy"), dtToDate.Value.ToString("dd/MM/yyyy"),
                    radcapphat.Checked ? radcapphat.Text : radhuy.Text);
                _nghiOm.InBaoCaoNghiOm(dtTable, "DANH SÁCH NGHỈ ỐM", condition);
            }
        }
    }
}
