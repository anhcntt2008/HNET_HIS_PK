using System;
using System.Data;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.Libs;

namespace VNS.HIS.UI.THUOC
{
    public partial class frm_DanhSachLoThuoc : Form
    {
        public double dongia = -1;
        public int id_kho = -1;
        public int id_thuoc = -1;
        public int id_thuockho = -1;
        public int iddonthuocct = -1;
        private DataTable m_dtDataKho = new DataTable();
        private DataTable m_dtKhothuoc = new DataTable();
        public KcbDonthuoc objPrescriptiond;
        public KcbDonthuocChitiet objPrescriptiondetail;
        public string patient_code = "-1";
        public double phuthu = -1;
        public double sl_ke = -1;
        public string tenthuoc = "";

        public frm_DanhSachLoThuoc()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        private void cmdChoXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdList.CurrentRow != null)
                {
                    int idthuockho = Utility.Int32Dbnull(grdList.GetValue(TThuockho.Columns.IdThuockho));
                    int idkho = Utility.Int32Dbnull(grdList.GetValue(TThuockho.Columns.IdKho));
                    int idThuoc = -1;
                    var frm = new frm_ThuocChoXacNhan();
                    frm.id_ThuocKho = idthuockho;
                    frm.id_kho = idkho;
                    frm.id_thuoc = idThuoc;
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        /// <summary>
        ///     update bảng kê đơn, bảng thanhh toán, bảng tạm kê
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                int idThuockhoMoi = Utility.Int32Dbnull(grdList.GetValue(TThuockho.Columns.IdThuockho), -1);
                if (idThuockhoMoi > 0)
                {
                    string returmessage = string.Empty;
                    ActionResult actionResult = new XuatThuoc().ThayTheLoThuoc_KeNgoaiTru(objPrescriptiond,
                        objPrescriptiondetail, idThuockhoMoi, ref returmessage, Name);
                    switch (actionResult)
                    {
                        case ActionResult.Success:

                            Utility.ShowMsg("Chuyển thuốc thành công", "Thông báo", MessageBoxIcon.Information);
                            THU_VIEN_CHUNG.Log(Name, globalVariables.UserName,
                                string.Format(
                                    "Chuyển ID thuốc kho từ: {0}, sang ID thuốc kho :{1} , Tên thuốc :{2},  ID đơn thuốc : {3}, Mã lần khám: {4}",
                                    id_thuockho, idThuockhoMoi, tenthuoc, objPrescriptiond.IdDonthuoc,
                                    objPrescriptiond.MaLuotkham), action.Update, "UI");
                            Close();
                            break;
                        case ActionResult.PresIsConfirmed:
                            Utility.ShowMsg("Không có dữ liệu update", "Thông báo lỗi", MessageBoxIcon.Error);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void frm_DanhSachLoThuoc_Load(object sender, EventArgs e)
        {
            // viết lại 1 câu lấy danh sách thuốc
            m_dtKhothuoc =
                SPs.ThuocLaythongtinTonkhoThuocthaythe(Utility.Int32Dbnull(id_kho, -1), id_thuoc,
                    id_thuockho, Utility.DecimaltoDbnull(dongia, -1), Utility.DecimaltoDbnull(phuthu, -1),
                    Utility.DecimaltoDbnull(sl_ke, -1), 1, 1).GetDataSet().Tables[0];
            Utility.AddColumToDataTable(ref m_dtKhothuoc, "IsHetHan", typeof (Int32));
            Utility.SetDataSourceForDataGridEx(grdList, m_dtKhothuoc, true, true, "1=1", "");
        }
    }
}