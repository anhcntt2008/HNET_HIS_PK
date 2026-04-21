using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using newBus.Ngoaitru;
using VNS.HIS.DAL;
using VNS.Libs;
using SubSonic;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
    public partial class frm_PhienHen_TraKetQua : Form
    {
        public KcbLuotkham ObjKcbLuotkham;
        private action action = action.Insert;
        private KCB_GUIMAU _kcbGuimau = new KCB_GUIMAU();
        public frm_PhienHen_TraKetQua()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            dtpngayguimau.Value = dtpngayhentra.Value = globalVariables.SysDate;
        }
        private void LaydanhsachbacsiChidinh()
        {
            try
            {
                txtBacsi.Init(globalVariables.gv_dtDmucNhanvien,
                              new List<string>
                                  {
                                      DmucNhanvien.Columns.IdNhanvien,
                                      DmucNhanvien.Columns.MaNhanvien,
                                      DmucNhanvien.Columns.TenNhanvien
                                  });
                if (globalVariables.gv_intIDNhanvien <= 0)
                {
                    txtBacsi.SetId(-1);
                }
                else
                {
                    txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
                }
                if (globalVariables.IsAdmin)
                {
                    txtBacsi.Enabled = true;
                }
                else
                {
                    txtBacsi.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi: " + ex.Message);
            }
        }
        private KcbLichhenTraketqua CreatePhieuHenTraKetQua()
        {
            var objKcbLichhenTraKetQua = new KcbLichhenTraketqua();
            if (action == action.Insert)
            {
                objKcbLichhenTraKetQua.Id = -1;
                objKcbLichhenTraKetQua.MacMaytao = THU_VIEN_CHUNG.GetMACAddress();
                objKcbLichhenTraKetQua.IpMaytao = THU_VIEN_CHUNG.GetIP4Address();
                objKcbLichhenTraKetQua.NguoiTao = globalVariables.UserName;
            }
            else
            {
                objKcbLichhenTraKetQua.MacMaysua = THU_VIEN_CHUNG.GetMACAddress();
                objKcbLichhenTraKetQua.IpMaysua = THU_VIEN_CHUNG.GetIP4Address();
                objKcbLichhenTraKetQua.NguoiSua = globalVariables.UserName;
            }
            objKcbLichhenTraKetQua.MaLuotkham = ObjKcbLuotkham.MaLuotkham;
            objKcbLichhenTraKetQua.IdBenhnhan = ObjKcbLuotkham.IdBenhnhan;
            objKcbLichhenTraKetQua.NgayGuimau = dtpngayguimau.Value;
            objKcbLichhenTraKetQua.NgayHen = dtpngayhentra.Value;
            objKcbLichhenTraKetQua.PhuongthucTra = txtphuongthuctra.myCode;
            objKcbLichhenTraKetQua.Ghichu = txtghichu.Text;
            objKcbLichhenTraKetQua.DaIn = 0;
            objKcbLichhenTraKetQua.DaTra = 0;

            return objKcbLichhenTraKetQua;
        }
        private void frm_PhienHen_TraKetQua_Load(object sender, EventArgs e)
        {
            LaydanhsachbacsiChidinh();
            if (ObjKcbLuotkham != null)
            {
                KcbDanhsachBenhnhan objDanhsachBenhnhan = KcbDanhsachBenhnhan.FetchByID(ObjKcbLuotkham.IdBenhnhan);
                if (objDanhsachBenhnhan != null)
                {
                    var objBienbanTuchoi = new Select().From(KcbLichhenTraketqua.Schema)
                       .Where(KcbLichhenTraketqua.Columns.MaLuotkham)
                       .IsEqualTo(ObjKcbLuotkham.MaLuotkham)
                       .And(KcbLichhenTraketqua.Columns.IdBenhnhan)
                       .IsEqualTo(ObjKcbLuotkham.IdBenhnhan).ExecuteSingle<KcbLichhenTraketqua>();
                    if (objBienbanTuchoi != null)
                    {
                        txtid.Text = Utility.sDbnull(objBienbanTuchoi.Id);
                        txthovaten._Text = Utility.sDbnull(objDanhsachBenhnhan.TenBenhnhan, "");
                        txtdiachi._Text = Utility.sDbnull(objDanhsachBenhnhan.DiaChi, "");
                        txtcmtnd.Text = Utility.sDbnull(objDanhsachBenhnhan.Cmt, "");
                        txtdienthoai.Text = Utility.sDbnull(objDanhsachBenhnhan.DienThoai, "");
                        dtpngayguimau.Value = Convert.ToDateTime(objBienbanTuchoi.NgayGuimau);
                        dtpngayhentra.Value = Convert.ToDateTime(objBienbanTuchoi.NgayHen);
                    }
                    else
                    {
                        txtid.Text = Utility.sDbnull(-1);
                        txthovaten._Text = Utility.sDbnull(objDanhsachBenhnhan.TenBenhnhan, "");
                        txtdiachi._Text = Utility.sDbnull(objDanhsachBenhnhan.DiaChi, "");
                        txtcmtnd.Text = Utility.sDbnull(objDanhsachBenhnhan.Cmt, "");
                        txtdienthoai.Text = Utility.sDbnull(objDanhsachBenhnhan.DienThoai, "");
                       dtpngayhentra.Value =   dtpngayguimau.Value = globalVariables.SysDate;
                    }
                }
            }
        }
        private bool InvaliData()
        {
            if (ObjKcbLuotkham == null)
            {
                Utility.ShowMsg("Không tồn tại bệnh nhân", "Thông báo", MessageBoxIcon.Warning);
                return false;
            }
            if (Utility.sDbnull(txtphuongthuctra.myCode, "") == "")
            {
                Utility.ShowMsg("Bạn chưa chọn phương thức trả kết quả", "Thông báo", MessageBoxIcon.Warning);
                txtphuongthuctra.Focus();
                return false;
            }
            if (Utility.sDbnull(txtBacsi.MyCode, "") == "")
            {
                Utility.ShowMsg("Bạn chưa chọn người hẹn trả", "Thông báo", MessageBoxIcon.Warning);
                txtBacsi.Focus();
                return false;
            }
            return true;
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {

                ActionResult actionResult;
                if (!InvaliData()) return;
                KcbLichhenTraketqua objKcbLichhenTraKetQua = CreatePhieuHenTraKetQua();
                switch (action)
                {

                    case action.Insert:
                        long _id = -1;
                        actionResult = _kcbGuimau.Mau_ThemMoiLichhen(objKcbLichhenTraKetQua, ref _id);
                        switch (actionResult)
                        {
                            case ActionResult.Success:
                                txtid.Text = Utility.sDbnull(_id);
                                cmdinphieu.Enabled = true;
                                new Update(KcbDanhsachBenhnhan.Schema).Set(KcbDanhsachBenhnhan.Columns.Cmt)
                                    .EqualTo(txtcmtnd.Text.Trim())
                                    .Set(KcbDanhsachBenhnhan.Columns.DienThoai)
                                    .EqualTo(txtdienthoai.Text)
                                    .Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan)
                                    .IsEqualTo(ObjKcbLuotkham.IdBenhnhan)
                                    .Execute();
                                break;
                            case ActionResult.Error:
                                Utility.ShowMsg("Lỗi trong quá trình lưu thông tin");
                                cmdinphieu.Enabled = true;
                                break;
                        }
                        break;
                    case action.Update:
                        actionResult = _kcbGuimau.Mau_CapnhatLichHen(objKcbLichhenTraKetQua);
                        switch (actionResult)
                        {
                            case ActionResult.Success:
                                Utility.ShowMsg("Cập nhập thông tin thành công");
                                break;
                            case ActionResult.Error:
                                Utility.ShowMsg("Lỗi trong quá trình cập nhật thông tin");
                                break;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdinphieu_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.Int64Dbnull(txtid.Text, -1) <= 0)
                {
                    Utility.ShowMsg("Không tồn tại dữ liệu để in");
                    return;
                }
                DataTable dt =
                    SPs.MauLichhenTraketqua(Utility.Int64Dbnull(txtid.Text, -1), ObjKcbLuotkham.MaLuotkham,
                        ObjKcbLuotkham.IdBenhnhan).GetDataSet().Tables[0];
                THU_VIEN_CHUNG.CreateXML(dt, "mau_lichhen_traketqua_A4.XML");
                if (dt.Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không có dữ liệu để in", "Thông báo", MessageBoxIcon.Warning);
                    return;
                }
                _kcbGuimau.Mau_InLichHenTraKetQua(dt, "PHIẾU HẸN TRẢ KẾT QUẢ", "A4");
                new Update(KcbLichhenTraketqua.Schema).Set(KcbLichhenTraketqua.Columns.DaIn).EqualTo(1)
                    .Set(KcbLichhenTraketqua.Columns.NguoiIn).EqualTo(globalVariables.UserName)
                    .Where(KcbLichhenTraketqua.Columns.Id).IsEqualTo(Utility.Int64Dbnull(txtid.Text, -1)).Execute();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
    }
}
