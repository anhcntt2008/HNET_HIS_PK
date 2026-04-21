using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using newBus.Ngoaitru;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
    public partial class frm_BienBan_TuChoi : Form
    {
        public KcbLuotkham ObjKcbLuotkham; 
        private action action = action.Insert;
        private KCB_GUIMAU _kcbGuimau = new KCB_GUIMAU();
        public frm_BienBan_TuChoi()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            dtpngaytuchoi.Value = globalVariables.SysDate;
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

        private KcbBienbanTuchoi CreateKcbBienbanTuchoi()
        {
            var objKcbBienbanTuchoi = new KcbBienbanTuchoi();
            if (action == action.Insert)
            {
                objKcbBienbanTuchoi.Id = -1;
                objKcbBienbanTuchoi.MacMaytao = THU_VIEN_CHUNG.GetMACAddress();
                objKcbBienbanTuchoi.IpMaytao = THU_VIEN_CHUNG.GetIP4Address();
                objKcbBienbanTuchoi.NguoiTao = globalVariables.UserName;
            }
            else
            {
                objKcbBienbanTuchoi.MacMaysua = THU_VIEN_CHUNG.GetMACAddress();
                objKcbBienbanTuchoi.IpMaysua = THU_VIEN_CHUNG.GetIP4Address();
                objKcbBienbanTuchoi.NguoiSua = globalVariables.UserName;
            }
            
            objKcbBienbanTuchoi.MaLuotkham = ObjKcbLuotkham.MaLuotkham;
            objKcbBienbanTuchoi.IdBenhnhan = ObjKcbLuotkham.IdBenhnhan;
            objKcbBienbanTuchoi.LydoTuchoi = txtlydotuchoi.Text;
            objKcbBienbanTuchoi.NguoiGiao = txtbengiaomau.Text;
            objKcbBienbanTuchoi.NguoiNhan = txtbennhanmau.Text;
            objKcbBienbanTuchoi.NgayTuchoi = dtpngaytuchoi.Value;
            objKcbBienbanTuchoi.IdNhanvien = Utility.Int32Dbnull(txtBacsi.MyID,-1);
            return objKcbBienbanTuchoi;
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                
                ActionResult actionResult;
                if (!InvaliData()) return;
                KcbBienbanTuchoi objBienbanTuchoi = CreateKcbBienbanTuchoi();
                switch (action)
                {
                      
                    case action.Insert:
                        long _id = -1;
                         actionResult = _kcbGuimau.Mau_ThemMoiBBTuChoi(objBienbanTuchoi, ref _id);
                        switch (actionResult)
                        {
                            case ActionResult.Success:
                                txtid.Text = Utility.sDbnull(_id);
                                cmdinphieu.Enabled = true;
                                break;
                                case ActionResult.Error:
                                Utility.ShowMsg("Lỗi trong quá trình lưu thông tin");
                                cmdinphieu.Enabled = true;
                                break;
                        }
                    break;
                    case action.Update:
                    actionResult = _kcbGuimau.Mau_CapnhatBBTuChoi(objBienbanTuchoi);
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

        private bool InvaliData()
        {
            if (ObjKcbLuotkham == null)
            {
                Utility.ShowMsg("Không tồn tại bệnh nhân", "Thông báo", MessageBoxIcon.Warning);
                return false;
            }
            if (Utility.sDbnull(txtbengiaomau.Text,"") == "")
            {
                Utility.ShowMsg("Không được để trống bên giao mẫu", "Thông báo", MessageBoxIcon.Warning);
                txtbengiaomau.Focus();
                return false;
            }
            if (Utility.sDbnull(txtbennhanmau.Text, "") == "")
            {
                Utility.ShowMsg("Không được để trống bên nhận mẫu", "Thông báo", MessageBoxIcon.Warning);
                txtbennhanmau.Focus();
                return false;
            }
            if (Utility.sDbnull(txtlydotuchoi.Text, "") == "")
            {
                Utility.ShowMsg("Không được để trống lý do từ chối mẫu", "Thông báo", MessageBoxIcon.Warning);
                txtbennhanmau.Focus();
                return false;
            }
            return true;
        }
        private void frm_BienBan_TuChoi_Load(object sender, EventArgs e)
        {
            LaydanhsachbacsiChidinh();
            if (ObjKcbLuotkham != null)
            {
                KcbDanhsachBenhnhan objDanhsachBenhnhan = KcbDanhsachBenhnhan.FetchByID(ObjKcbLuotkham.IdBenhnhan);
                if (objDanhsachBenhnhan != null)
                {
                     var objBienbanTuchoi =
                    new Select().From(KcbBienbanTuchoi.Schema)
                        .Where(KcbBienbanTuchoi.Columns.MaLuotkham)
                        .IsEqualTo(ObjKcbLuotkham.MaLuotkham)
                        .And(KcbBienbanTuchoi.Columns.IdBenhnhan)
                        .IsEqualTo(ObjKcbLuotkham.IdBenhnhan).ExecuteSingle<KcbBienbanTuchoi>();
                    if (objBienbanTuchoi != null)
                    {
                        txtid.Text = Utility.sDbnull(objBienbanTuchoi.Id);
                        txtbengiaomau._Text = Utility.sDbnull(objBienbanTuchoi.NguoiGiao, "");
                        txtbennhanmau._Text = Utility.sDbnull(objBienbanTuchoi.NguoiNhan, "");
                        txtlydotuchoi._Text = Utility.sDbnull(objBienbanTuchoi.LydoTuchoi, "");
                        dtpngaytuchoi.Value = Convert.ToDateTime(objBienbanTuchoi.NgayTuchoi);
                        txtBacsi.SetId(objBienbanTuchoi.IdNhanvien);
                    }
                    else
                    {

                        txtid.Text = Utility.sDbnull(-1);
                        txtbengiaomau._Text = Utility.sDbnull(objDanhsachBenhnhan.TenBenhnhan);
                        txtbennhanmau._Text = globalVariables.gv_strTenNhanvien;
                        txtlydotuchoi._Text = "";
                        dtpngaytuchoi.Value = globalVariables.SysDate;
                        txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
                    }
                }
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
                    SPs.MauInbienbanTuchoi(Utility.Int64Dbnull(txtid.Text, -1), ObjKcbLuotkham.MaLuotkham,
                        ObjKcbLuotkham.IdBenhnhan).GetDataSet().Tables[0];
                THU_VIEN_CHUNG.CreateXML(dt, "mau_bienban_tuchoi_A4.XML");
                if (dt.Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không có dữ liệu để in", "Thông báo", MessageBoxIcon.Warning);
                    return;
                }
                _kcbGuimau.Mau_InBienBanTuChoi(dt, "BIÊN BẢN TỪ CHỐI MẪU XÉT NGHIỆM", "A4");
                new Update(KcbBienbanTuchoi.Schema).Set(KcbBienbanTuchoi.Columns.DaIn)
                    .EqualTo(1)
                    .Set(KcbBienbanTuchoi.Columns.NguoiIn)
                    .EqualTo(globalVariables.UserName)
                    .Where(KcbBienbanTuchoi.Columns.Id).IsEqualTo(Utility.Int64Dbnull(txtid.Text, -1)).Execute();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
    }
}
