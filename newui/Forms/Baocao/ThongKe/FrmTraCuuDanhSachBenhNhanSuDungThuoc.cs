using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Baocao.ThongKe
{
    public partial class FrmTraCuuDanhSachBenhNhanSuDungThuoc : Form
    {
        public string KieuThuocVt = "THUOC";
        public FrmTraCuuDanhSachBenhNhanSuDungThuoc()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }
        private void AutocompleteThuoc()
        {
            try
            {
                DataTable _dataThuoc = CommonLoadDuoc.LayThongTinThuoc(KieuThuocVt);
                if (_dataThuoc == null)
                {
                    txtthuoc.dtData = null;
                    return;
                }
                txtthuoc.dtData = _dataThuoc;
                txtthuoc.ChangeDataSource();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Loi: "+ ex.Message);
            }
        }
        private void FrmTraCuuDanhSachBenhNhanSuDungThuoc_Load(object sender, EventArgs e)
        {
            DataBinding.BindDataCombobox(cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(),
                                             DmucDoituongkcb.Columns.IdDoituongKcb,
                                             DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng", true);
            AutocompleteThuoc();
            grdResult.DataSource = null;
            dtFromDate.Value = globalVariables.SysDate;
            dtToDate.Value = globalVariables.SysDate;
        }

        private void cmdExportToExcel_Click(object sender, EventArgs e)
        {
            ExcelUtlity.ExportGridEx(grdResult);
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void cmdSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtResult =
                SPs.ThuocTracuuDanhsachsudung(Utility.Int32Dbnull(txtthuoc.MyID, -1),
                    Utility.Int32Dbnull(cboDoituongKCB.SelectedValue, -1), dtFromDate.Value, dtToDate.Value)
                    .GetDataSet()
                    .Tables[0];
                if (dtResult.Rows.Count > 0)
                {
                    grdResult.DataSource = dtResult;
                    cmdExportToExcel.Enabled = true;
                }
                else
                {
                    Utility.ShowMsg("Không tìm thấy dữ liệu");
                    grdResult.DataSource = null;
                    cmdExportToExcel.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Loi:"+ ex.Message);
                throw;
            }
            
        }
    }
}
