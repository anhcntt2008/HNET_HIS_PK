using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.THUOC
{
    public partial class frm_ThuocChoXacNhan : Form
    {
        public int id_kho = -1;
        public int id_ThuocKho = -1;
        public int id_thuoc = -1;
        public DataTable m_dtChoXacNhan;
        public frm_ThuocChoXacNhan()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            Utility.VisiableGridEx(grdList, "Id_ThuocKho",globalVariables.IsAdmin);
            cmdxoacho.Visible = Utility.Coquyen("thuoc_quyen_xoathuoccho");
        }

        private void frm_ThuocChoXacNhan_Load(object sender, EventArgs e) 
        {

            m_dtChoXacNhan = SPs.ThuocLaydanhsachThuocchoxacnhan(id_ThuocKho, id_thuoc, id_kho).GetDataSet().Tables[0];
            Utility.SetDataSourceForDataGridEx(grdList, m_dtChoXacNhan,true,true,"1=1","");
        }

        private void cmdthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdxoacho_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa số lượng kê ảo này không?", "Thông báo", true))
                {
                    foreach (GridEXRow row in grdList.GetCheckedRows())
                    {
                        int idThuoc = Utility.Int32Dbnull(
                            row.Cells[TblKedonthuocTempt.Columns.IdThuoc].Value, -1);
                        long idchitiet = Utility.Int64Dbnull(
                            row.Cells[TblKedonthuocTempt.Columns.IdChitietdonthuoc].Value, -1);
                        long idphieu = Utility.Int64Dbnull(
                         row.Cells[TblKedonthuocTempt.Columns.IdChitietdonthuoc].Value, -1);
                        int loaiPhieu = Utility.Int32Dbnull(
                            row.Cells[TblKedonthuocTempt.Columns.LoaiPhieu].Value, -1);
                        new Delete().From(TblKedonthuocTempt.Schema)
                            .Where(TblKedonthuocTempt.Columns.IdChitietdonthuoc)
                            .IsEqualTo(idchitiet)
                            .And(TblKedonthuocTempt.Columns.LoaiPhieu)
                            .IsEqualTo(loaiPhieu)
                            .Execute();
                        row.Delete();
                        THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Xóa chờ thuốc {0} của id phiếu chi tiết {1} - Loại phiếu {2}", idThuoc, idchitiet, loaiPhieu), action.Delete, "UI");
                }
               
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            
        }
    }
}
