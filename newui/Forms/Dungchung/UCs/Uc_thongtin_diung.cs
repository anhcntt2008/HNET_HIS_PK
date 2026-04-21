using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using SubSonic; 
using VNS.HIS.DAL;

namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
    public partial class Uc_thongtin_diung : UserControl
    {
        private KcbDanhsachBenhnhan _objBenhnhan;
        private action _action = action.Insert;
        private KcbThongtinDiung _objDiung;
        public Uc_thongtin_diung(KcbDanhsachBenhnhan objBenhnhan )
        {
            InitializeComponent();
            _objBenhnhan = objBenhnhan;
            txtthucan._OnSaveAs += txtthucan__OnSaveAs;
            txtthucan._OnShowData += txtthucan__OnShowData; 
        }
        private void txtthucan__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtthucan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtthucan.myCode;
                txtthucan.Init();
                txtthucan.SetCode(oldCode);
                txtthucan.Focus();
            }
        }

        private void txtthucan__OnSaveAs()
        {
            if (Utility.DoTrim(txtthucan.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtthucan.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtthucan.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtthucan.myCode;
                txtthucan.Init();
                txtthucan.SetCode(oldCode);
                txtthucan.Focus();
            }
        }
        private void Uc_thongtin_diung_Load(object sender, EventArgs e)
        {
            try
            {
                // load thông tin bệnh nhân 
                txttenbenhnhan.Text = Utility.sDbnull(_objBenhnhan.TenBenhnhan);
                txtTuoi.Text = Utility.sDbnull(globalVariables.SysDate.Year - _objBenhnhan.NamSinh);
                txtGioitinh.Text = Utility.sDbnull(_objBenhnhan.GioiTinh);
                txtdiachi.Text = Utility.sDbnull(_objBenhnhan.DiaChi);
                // load thông tin danh mục 
                txtthucan.Init();
                DataTable dtHoatChat = new Select().OrderAsc(DmucHoatchat.Columns.SttHienthi).From(DmucHoatchat.Schema).ExecuteDataSet().Tables[0];
                txtthuoc.Init(globalVariables.gv_dtDanhMucThuoc, new List<string>() { DmucThuoc.Columns.IdThuoc, DmucThuoc.Columns.MaThuoc, DmucThuoc.Columns.TenThuoc });
                txthoatchat.Init(dtHoatChat, new List<string>() { DmucHoatchat.Columns.IdHoatchat, DmucHoatchat.Columns.MaHoatchat, DmucHoatchat.Columns.TenHoatchat });
                txtthucan.Clear();
                txtthuoc.Clear();
                txthoatchat.Clear();
                // load thông tin dị ứng thuốc 
                _objDiung =
                   SPs.KcbLaythongtinDiung(Utility.Int32Dbnull(_objBenhnhan.IdBenhnhan), -1)
                       .ExecuteTypedList<KcbThongtinDiung>()
                       .FirstOrDefault();
                if (_objDiung != null)
                {
                    _action = action.Update;
                    rtfhoatchat.Text = Utility.sDbnull(_objDiung.DiungHoatchat, "");
                    rtfthuoc.Text = Utility.sDbnull(_objDiung.DiungThuoc, "");
                    rtfthucan.Text = Utility.sDbnull(_objDiung.DiungThucan, "");
                    rtfdiungkhac.Text = Utility.sDbnull(_objDiung.DiungKhac, "");
                    rtfmotathem.Text = Utility.sDbnull(_objDiung.MotaThem, "");
                }
                else
                {
                    _action = action.Insert;
                    rtfhoatchat.Clear();
                    rtfthuoc.Clear();
                    rtfthucan.Clear();
                    rtfdiungkhac.Clear();
                    rtfmotathem.Clear();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void txthoatchat_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cmdhoatchat.PerformClick();
            }
        }
        private void txtthuoc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cmdthuoc.PerformClick();
            }
        }

        private void txtthucan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cmdthucan.PerformClick();
            }
        }
        private void cmdhoatchat_Click(object sender, EventArgs e)
        {
            rtfhoatchat.Text = rtfhoatchat.Text == "" ? txthoatchat.Text : rtfhoatchat.Text + "; " + txthoatchat.Text;
            txthoatchat.Clear();
            txthoatchat.Focus(); 
        }

        private void cmdthuoc_Click(object sender, EventArgs e)
        {
            rtfthuoc.Text = rtfthuoc.Text == "" ? txtthuoc.Text : rtfthuoc.Text + "; " + txtthuoc.Text;
            
            txtthuoc.Clear();
            txtthuoc.Focus();
        }

        private void cmdthucan_Click(object sender, EventArgs e)
        {
            rtfthucan.Text = rtfthucan.Text == "" ? txtthucan.Text : rtfthucan.Text + "; " + txtthucan.Text;
            txtthucan.Clear();
            txtthucan.Focus();
        }

        private void txtmayte_TextChanged(object sender, EventArgs e)
        {

        }

        private KcbThongtinDiung TaoThongTinDiUng()
        {
            if (_objDiung == null) 
                _objDiung = new KcbThongtinDiung();
            _objDiung.IdBenhnhan = Utility.Int32Dbnull(_objBenhnhan.IdBenhnhan);
            _objDiung.TrangThai = 0;
            _objDiung.DiungHoatchat = Utility.sDbnull(rtfhoatchat.Text); 
            _objDiung.DiungThuoc = Utility.sDbnull(rtfthuoc.Text);
            _objDiung.DiungThucan = Utility.sDbnull(rtfthucan.Text);
            _objDiung.DiungKhac = Utility.sDbnull(rtfdiungkhac.Text);
            _objDiung.MotaThem = Utility.sDbnull(rtfmotathem.Text);
            return _objDiung;
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                KcbThongtinDiung objDiung = TaoThongTinDiUng();
                if (_action == action.Insert)
                {
                    objDiung.NgayTao = globalVariables.SysDate;
                    objDiung.NguoiTao = globalVariables.UserName;
                    objDiung.IsNew = true;
                }
                else
                {
                    objDiung.NgaySua = globalVariables.SysDate;
                    objDiung.NguoiSua = globalVariables.UserName;
                    objDiung.IsNew = false;
                    objDiung.MarkOld();
                }
                ActionResult actionResult = new KCB_THAMKHAM().CapNhapDiUngBenh(objDiung);
                switch (actionResult)
                {
                    case ActionResult.Success:
                        _action = action.Update; 
                        Utility.SetMsg(lblMess,"Cập nhập thành công thông tin dị ứng",false);
                        break;
                    case ActionResult.Error:
                        _action = action.Update;
                        Utility.SetMsg(lblMess, "Cập nhập không thành công thông tin dị ứng", true);
                        break;
                }
                
            }
            catch (Exception ex) 
            {
                Utility.ShowMsg(ex.Message);
            }
           
        }
    }
}
