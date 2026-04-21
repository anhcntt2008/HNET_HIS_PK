using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;
using SortOrder = Janus.Windows.GridEX.SortOrder;
using VNS.Properties; 

namespace VNS.HIS.UI.Forms.QMS
{
    public partial class Uc_HangDoi : Form
    {
        private string _khoaphong = "";
        private bool hasLoaded = false;
        public Uc_HangDoi(string khoaphong)
        {
            InitializeComponent(); 
            Utility.SetVisualStyle(this);
            _khoaphong = khoaphong;  
            CauHinh();
            timer1.Start();
        }
        private DataTable _mDtDanhSachChoKham = new DataTable();
        private void CauHinh()
        {

            if (PropertyLib._HISQMSProperties != null)
            {

                if (PropertyLib._HISQMSProperties.ThoiGianTuDongLay <= 0) PropertyLib._HISQMSProperties.ThoiGianTuDongLay = 3000;

                timer1.Interval = PropertyLib._HISQMSProperties.ThoiGianTuDongLay;
                timer1.Enabled = true;
                timer1.Start();

            }
            else
            {
                timer1.Enabled = true;
                timer1.Start();
                timer1.Interval = 3000;
            }

        }
        private void LoadData()
        {
            try
            {
                _mDtDanhSachChoKham = SPs.QmsLaydanhsachbenhnhanchokham(Utility.sDbnull(cboPhongKhamNgoaiTru.SelectedValue),
                                                      globalVariables.MA_KHOA_THIEN,
                                                      PropertyLib._HISQMSProperties.SoLuongHienThi).GetDataSet().Tables[
                                                          0];
                Utility.SetDataSourceForDataGridEx(grdList, _mDtDanhSachChoKham, false, true, "1=1", "");
                Janus.Windows.GridEX.GridEXColumn gridExColumn = grdList.RootTable.Columns["STT"];
                Utility.SetGridEXSortKey(grdList, gridExColumn, SortOrder.Ascending);

            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);

            }
        }

        private void Uc_HangDoi_Load(object sender, EventArgs e)
        {
            globalVariables.gv_dtKhoaPhongNgoaiTru = SPs.DmucLaydanhsachCacphongkhamTheoBacsi(globalVariables.UserName, globalVariables.idKhoatheoMay,
                     Utility.Bool2byte(true), 0, "ALL",globalVariables.MA_COSO).GetDataSet().Tables[0];
            DataBinding.BindDataCombobox(cboPhongKhamNgoaiTru, globalVariables.gv_dtKhoaPhongNgoaiTru, DmucKhoaphong.Columns.MaPhongStt, DmucKhoaphong.Columns.TenKhoaphong,
                                       "---Chọn phòng khám---", false);
            LoadData();
            hasLoaded = true;

        }

        private void cmdCauHinh_Click(object sender, EventArgs e)
        {
            try
            {
                frm_Properties frm = new frm_Properties(PropertyLib._HISQMSProperties);
                frm.ShowDialog();
                CauHinh();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void cboPhongKhamNgoaiTru_SelectedValueChanged(object sender, EventArgs e)
        {
            if (hasLoaded)
            {
                LoadData();
            }
        }

    }
}
