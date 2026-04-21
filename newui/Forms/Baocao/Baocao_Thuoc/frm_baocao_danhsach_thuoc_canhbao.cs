using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using VNS.Libs;
using VNS.HIS.DAL;

using Microsoft.VisualBasic;
using SubSonic;
using VNS.HIS.UI.THUOC;
using VNS.HIS.BusRule.Classes;


namespace VNS.HIS.UI.BaoCao.Form_BaoCao
{
    public partial class frm_baocao_danhsach_thuoc_canhbao : Form
    {
        string KIEU_THUOC_VT = "THUOC";
        private AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();
        private int _drugID = new int();
        private string chuoiIDKhoThuoc = "-1";
        private DataTable dt_KhoThuoc = new DataTable();
        public frm_baocao_danhsach_thuoc_canhbao(string KIEU_THUOC_VT)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            this.KIEU_THUOC_VT = KIEU_THUOC_VT;
        }

        private void frm_baocao_danhsach_thuoc_canhbao_Load(object sender, EventArgs e)
        {
            if (KIEU_THUOC_VT .Contains("THUOC"))
            {
                dt_KhoThuoc = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_TATCA();
            }
            else
            {
                dt_KhoThuoc = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_TATCA();
            }
            
            cboKhoThuoc.DropDownDataSource = dt_KhoThuoc;
            cboKhoThuoc.DropDownDataMember = TDmucKho.Columns.IdKho;
            cboKhoThuoc.DropDownDisplayMember = TDmucKho.Columns.TenKho;
            cboKhoThuoc.DropDownValueMember = TDmucKho.Columns.IdKho;
            //AutocompleteLoaithuoc();
            //AutocompleteThuoc(); 
            Timkiem();
        }
        private void AutocompleteLoaithuoc()
        {
            DataTable dtLoaithuoc = new Select().From(DmucLoaithuoc.Schema).ExecuteDataSet().Tables[0];
            txtLoaithuoc.Init(dtLoaithuoc, new List<string>() { DmucLoaithuoc.Columns.IdLoaithuoc, DmucLoaithuoc.Columns.MaLoaithuoc, DmucLoaithuoc.Columns.TenLoaithuoc });
        }
        private void AutocompleteThuoc()
        {

            try
            {
                DataTable _dataThuoc = new Select().From(DmucThuoc.Schema).ExecuteDataSet().Tables[0];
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
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdInPhieuXN_Click(object sender, EventArgs e)
        {


        }

        private void cmdExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdList.RowCount <= 0)
                {
                    Utility.ShowMsg("Không có dữ liệu", "Thông báo");
                    grdList.Focus();
                    return;
                }
                saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
                saveFileDialog1.FileName = string.Format("{0}.xls", "thuoc_danhsach_canhbao");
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
            catch (Exception exception)
            {
            }
        }

        private void frm_baocao_danhsach_thuoc_canhbao_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) SendKeys.Send("{TAB}");
            //if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            //if ((e.Control && e.KeyCode == Keys.P) || e.KeyCode == Keys.F4) cmdInPhieuXN.PerformClick();
            //if ((e.Control && e.KeyCode == Keys.E) || e.KeyCode == Keys.F5) cmdExportToExcel.PerformClick();
        }
        private void Timkiem()
        {
            if (!string.IsNullOrEmpty(cboKhoThuoc.Text))
            {
                var query = (from chk in cboKhoThuoc.CheckedValues.AsEnumerable()
                             let x = Utility.sDbnull(chk)
                             select x).ToArray();
                if (query.Any())
                {
                    chuoiIDKhoThuoc = string.Join(",", query);
                }
            }
            Int16 ishethan;
            if (radTatCa.Checked)
            {
                ishethan = -1;
            }
            else if (radChuaHetHan.Checked)
            {
                ishethan = 0;
            }
            else if (radDaHetHan.Checked)
            {
                ishethan = 1;
            }
            else
            {
                ishethan = -1;
            }
            int songay = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_SONGAY_CANHBAO", "60", false));
            DataTable dt = SPs.ThuocBaocaoDanhsachthuocCanhbao(chuoiIDKhoThuoc, -1, -1, ishethan, songay, KIEU_THUOC_VT).GetDataSet().Tables[0];
            Utility.SetDataSourceForDataGridEx_Basic(grdList, dt, true, true, "", "");
        }
        private void cmdSearch_Click(object sender, EventArgs e)
        {
            Timkiem();
        }

        private void radChuaHetHan_CheckedChanged(object sender, EventArgs e)
        {
            Timkiem();
        }

        private void radDaHetHan_CheckedChanged(object sender, EventArgs e)
        {
            Timkiem();
        }

        private void radTatCa_CheckedChanged(object sender, EventArgs e)
        {
            Timkiem();
        }
    }
}
