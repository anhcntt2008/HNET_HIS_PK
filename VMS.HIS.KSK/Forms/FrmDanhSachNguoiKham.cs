using System.IO;
using NLog;
using SubSonic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VMS.HIS.KSK.Classess;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.KSK.Forms
{
     
    public partial class FrmDanhSachNguoiKham : Form
    {
        private DataTable _dtDmucKhachHang = new DataTable();
        private DataTable _dtsolo = new DataTable();
        private BussinessKsk _bussinessKsk = new BussinessKsk();
        private NLog.Logger _log; 
        /// <summary>
        /// sthamso 
        /// </summary>
        /// <param name="sthamso">THANHTOAN: giành cho việc thanh toán; DANHSACH: giành cho chập nhật thông tin: TATCA: giữ nguyên </param>
        public FrmDanhSachNguoiKham(string sthamso)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            _log = LogManager.GetCurrentClassLogger();
            if (sthamso == "DANHSACH")
            {
                splitContainer1.Panel2Collapsed = true;
            }
            else
            {
                splitContainer1.Panel2Collapsed = false;
            }
            dtFromDate.Value = dtToDate.Value = dtPaymentDate.Value = globalVariables.SysDate;
        }

        private void FrmDanhSachNguoiKham_Load(object sender, EventArgs e)
        {
            try
            {
                _dtDmucKhachHang = new Select().From(KskDmucKhachhang.Schema).ExecuteDataSet().Tables[0];
                txtDoanhNghiep.Init(_dtDmucKhachHang,
                    new List<string>
                    {
                        KskDmucKhachhang.Columns.IdKhachHang,
                        KskDmucKhachhang.Columns.MaKhachHang,
                        KskDmucKhachhang.Columns.TenKhachHang
                    }); 
                txtDoanhNghiep.SetId(-1);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
         
        }

        private DataSet ds;
        private void cmdSearch_Click(object sender, EventArgs e)
        {
            try
            {
                 ds = _bussinessKsk.TimkiemDanhsach(dtFromDate.Value, dtToDate.Value,
                    Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1), Utility.sDbnull(txtsolo.MyCode, ""));
                DataTable dtList = ds.Tables[0];
                DataTable dtchidinh = ds.Tables[1];
                Utility.SetDataSourceForDataGridEx_Basic(grdList, dtList, true, true, "","");
                Utility.SetDataSourceForDataGridEx_Basic(grdChiDinh, dtchidinh, true, true, "", "");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            } 
        }
        private void grdList_ColumnButtonClick(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            if (e.Column.Key == "cmdChon")
            {
                frm_mau_thongtu14 frm = new frm_mau_thongtu14(Utility.sDbnull(grdList.CurrentRow.Cells["ma_luotkham"].Value));
                frm.ShowDialog();
            }
        }

        private void cmdsuathongtin_Click(object sender, EventArgs e)
        {
            int id_ksk = -1;
            frm_thongtin_hanhchinh frm = new frm_thongtin_hanhchinh(id_ksk);
            frm.ShowDialog();
        }

        private void txtDoanhNghiep__OnEnterMe()
        {
            if(Utility.Int32Dbnull(txtDoanhNghiep.MyID,-1) <=0 ) return;
            _dtsolo = new Select().From(KskDanhmucSolo.Schema).Where(KskDanhmucSolo.Columns.IdKhachhang).IsEqualTo(Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1)).ExecuteDataSet().Tables[0];
            txtsolo.Init(_dtsolo,
                 new List<string>
                    {
                        KskDanhmucSolo.Columns.Id,
                        KskDanhmucSolo.Columns.MaSolo,
                        KskDanhmucSolo.Columns.TenSolo
                    });
            txtsolo.SetId(-1);
        }

        private void txtDoanhNghiep_Leave(object sender, EventArgs e)
        {
            if (Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1) <= 0) return;
            _dtsolo = new Select().From(KskDanhmucSolo.Schema).Where(KskDanhmucSolo.Columns.IdKhachhang).IsEqualTo(Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1)).ExecuteDataSet().Tables[0];
            txtsolo.Init(_dtsolo,
                 new List<string>
                    {
                        KskDanhmucSolo.Columns.Id,
                        KskDanhmucSolo.Columns.MaSolo,
                        KskDanhmucSolo.Columns.TenSolo
                    });
            txtsolo.SetId(-1);
        }

        private void cmdExcel_Click(object sender, EventArgs e)
        {

            try
            {
                //Janus.Windows.GridEX.GridEXRow[] gridExRows = grdList.GetCheckedRows();
                if (grdList.RowCount <= 0)
                {
                    Utility.ShowMsg("Không có dữ liệu", "Thông báo");
                    grdList.Focus();
                    return;
                }
                saveFileDialog1.Filter = @"Excel File(*.xls)|*.xls";
                saveFileDialog1.FileName = string.Format("{0}.xls", "Danhsachkhamsuckhoe");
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
    }
}
