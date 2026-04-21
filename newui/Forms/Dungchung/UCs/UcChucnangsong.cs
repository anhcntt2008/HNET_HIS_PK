using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
    public partial class UcChucnangsong : UserControl
    {
        private KcbLuotkham _objLuotkham;
        public action m_enAction = action.Update;
        public int _idKham = -1;
        public int _idPhieudieutri = -1;
        public string loaidieutri = "0";
        public UcChucnangsong(KcbLuotkham objLuotkham)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            _objLuotkham = objLuotkham;
        }

        private string eMessga = "";
        private void cmdSave_Click(object sender, EventArgs e)
        {
            KcbChisoSinhton objSinhton = TaomoiChisoSinhton();
            ActionResult actionResult = new KCB_THAMKHAM().CapNhapChisoSinhton(objSinhton, ref eMessga);
            switch (actionResult)
            {
                case ActionResult.Success:
                    txtidsinhton.Text = Utility.sDbnull(objSinhton.SinhtonId, "-1");
                    if (m_enAction == action.Insert)
                    {
                        DataRow dr = _dtChiso.NewRow();
                        dr[KcbChisoSinhton.Columns.CanNang] = txtCannang.Text;
                        dr[KcbChisoSinhton.Columns.ChieuCao] = txtChieucao.Text;
                        dr[KcbChisoSinhton.Columns.HuyetAp] = txtHa.Text;
                        dr[KcbChisoSinhton.Columns.Mach] = txtMach.Text; 
                        dr[KcbChisoSinhton.Columns.NhietDo] = txtNhietDo.Text;
                        dr[KcbChisoSinhton.Columns.NhipTho] = txtNhipTho.Text;
                        dr[KcbChisoSinhton.Columns.NhipTim] = txtNhipTim.Text;
                        dr[KcbChisoSinhton.Columns.NhomMau] = txtNhommau.Text;
                        dr[KcbChisoSinhton.Columns.Bmi] = txtbmi.Text;
                        dr[KcbChisoSinhton.Columns.SinhtonId] = txtidsinhton.Text;
                        dr[KcbChisoSinhton.Columns.TheodoiNt] = txttheodoi_nuoctieu.Text;
                        dr[KcbChisoSinhton.Columns.TheodoiThem] = txttheodoi_them.Text;
                        dr[KcbChisoSinhton.Columns.NgayTao] = globalVariables.SysDate;
                        dr[KcbChisoSinhton.Columns.NguoiTao] = globalVariables.UserName;
                        dr[KcbChisoSinhton.Columns.MaLuotkham] = _objLuotkham.MaLuotkham;
                        dr[KcbChisoSinhton.Columns.IdBenhnhan] = _objLuotkham.IdBenhnhan;
                        dr[KcbChisoSinhton.Columns.IdKham] = _idKham;
                        dr[KcbChisoSinhton.Columns.IdPhieudieutri] = _idPhieudieutri;
                        _dtChiso.Rows.Add(dr);
                        _dtChiso.AcceptChanges();
                        m_enAction = action.Update;
                    }
                    else
                    {
                        DataRow [] dr  = _dtChiso.Select("sinhton_id = " + txtidsinhton.Text + " ");
                        if (dr.Length > 0)
                        {
                            dr[0][KcbChisoSinhton.Columns.CanNang] = txtCannang.Text;
                            dr[0][KcbChisoSinhton.Columns.ChieuCao] = txtChieucao.Text;
                            dr[0][KcbChisoSinhton.Columns.HuyetAp] = txtHa.Text;
                            dr[0][KcbChisoSinhton.Columns.Mach] = txtMach.Text;
                            dr[0][KcbChisoSinhton.Columns.NhietDo] = txtNhietDo.Text;
                            dr[0][KcbChisoSinhton.Columns.NhipTho] = txtNhipTho.Text;
                            dr[0][KcbChisoSinhton.Columns.NhipTim] = txtNhipTim.Text;
                            dr[0][KcbChisoSinhton.Columns.NhomMau] = txtNhommau.Text;
                            dr[0][KcbChisoSinhton.Columns.Bmi] = txtbmi.Text;
                            dr[0][KcbChisoSinhton.Columns.SinhtonId] = txtidsinhton.Text;
                            dr[0][KcbChisoSinhton.Columns.TheodoiNt] = txttheodoi_nuoctieu.Text;
                            dr[0][KcbChisoSinhton.Columns.TheodoiThem] = txttheodoi_them.Text;
                            dr[0][KcbChisoSinhton.Columns.NgayTao] = globalVariables.SysDate;
                            dr[0][KcbChisoSinhton.Columns.NguoiTao] = globalVariables.UserName;
                            dr[0][KcbChisoSinhton.Columns.MaLuotkham] = _objLuotkham.MaLuotkham;
                            dr[0][KcbChisoSinhton.Columns.IdBenhnhan] = _objLuotkham.IdBenhnhan;
                            dr[0][KcbChisoSinhton.Columns.IdKham] = _idKham;
                            dr[0][KcbChisoSinhton.Columns.IdPhieudieutri] = _idPhieudieutri;
                        }
                        _dtChiso.AcceptChanges();
                    }
                    break;
                case ActionResult.Error:

                    break;
            }
        }
        private KcbChisoSinhton TaomoiChisoSinhton()
        {
            KcbChisoSinhton objSinhton = KcbChisoSinhton.FetchByID(Utility.Int32Dbnull(txtidsinhton.Text));
            if (m_enAction == action.Insert && objSinhton == null)
            {
                objSinhton = new KcbChisoSinhton();
                objSinhton.IsNew = true;
                objSinhton.NgayTao = globalVariables.SysDate;
                objSinhton.NguoiTao = globalVariables.UserName;
            }
            else
            {
                objSinhton.IsNew = false;
                objSinhton.NgaySua = globalVariables.SysDate;
                objSinhton.NguoiSua = globalVariables.UserName;
            }
            objSinhton.MaLuotkham = _objLuotkham.MaLuotkham; 
            objSinhton.IdBenhnhan = _objLuotkham.IdBenhnhan;
            objSinhton.IdKham = _idKham;
            objSinhton.IdPhieudieutri = _idPhieudieutri; 
            objSinhton.IdBacsyDtri = -1; 
            objSinhton.CanNang = Utility.sDbnull(txtCannang.Text, "");
            objSinhton.ChieuCao = Utility.sDbnull(txtChieucao.Text, "");
            objSinhton.HuyetAp = Utility.sDbnull(txtHa.Text, "");
            objSinhton.Mach = Utility.sDbnull(txtMach.Text, "");
            objSinhton.NhipTim = Utility.sDbnull(txtNhipTim.Text, "");
            objSinhton.NhietDo = Utility.sDbnull(txtNhietDo.Text, "");
            objSinhton.NhipTho = Utility.sDbnull(txtNhipTho.Text, "");
            objSinhton.NhomMau = Utility.sDbnull(txtNhommau.Text, "");
            objSinhton.Bmi = Utility.sDbnull(txtbmi.Text, "");
            objSinhton.TheodoiNt = Utility.sDbnull(txttheodoi_nuoctieu.Text, "");
            objSinhton.TheodoiThem = Utility.sDbnull(txttheodoi_them.Text, "");
            objSinhton.LoaiDieutri = loaidieutri;
            return objSinhton;
        }
        private void cmdThemMoiBN_Click(object sender, EventArgs e)
        {
            m_enAction = action.Insert;
            txtCannang.Clear();
            txtChieucao.Clear();
            txtHa.Clear();
            txtMach.Clear();
            txtNhietDo.Clear();
            txtNhipTho.Clear();
            txtNhipTim.Clear();
            txtNhommau.Clear();
            txtbmi.Clear();
            txttheodoi_nuoctieu.Clear();
            txttheodoi_them.Clear(); 
            txtidsinhton.Clear();
            txtMach.Focus();
        }
        private DataTable _dtChiso = null;
        private void UcChucnangsong_Load(object sender, EventArgs e)
        {
            txtNhommau.Init();
            txttheodoi_nuoctieu.Init();
            txttheodoi_them.Init();
            if (_objLuotkham != null)
            {
                 _dtChiso =
                    new Select().From(KcbChisoSinhton.Schema)
                        .Where(KcbChisoSinhton.Columns.MaLuotkham)
                        .IsEqualTo(_objLuotkham.MaLuotkham)
                        .And(KcbChisoSinhton.Columns.IdBenhnhan)
                        .IsEqualTo(_objLuotkham.IdBenhnhan).ExecuteDataSet().Tables[0];  
                Utility.SetDataSourceForDataGridEx_Basic(grdList, _dtChiso, true, true,"","");

            }
        }

        private void grdList_DoubleClick(object sender, EventArgs e)
        {
            if (Utility.isValidGrid(grdList))
            {
                m_enAction = action.Update;
                txtidsinhton.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbChisoSinhton.Columns.SinhtonId].Value, "");
                txtCannang.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbChisoSinhton.Columns.CanNang].Value, "");
                txtChieucao.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbChisoSinhton.Columns.ChieuCao].Value, "");
                txtHa.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbChisoSinhton.Columns.HuyetAp].Value, "");
                txtMach.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbChisoSinhton.Columns.Mach].Value, "");
                txtNhietDo.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbChisoSinhton.Columns.NhietDo].Value, "");
                txtNhipTho.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbChisoSinhton.Columns.NhipTim].Value, "");
                txtNhipTim.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbChisoSinhton.Columns.Mach].Value,"");
                txtNhommau._Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbChisoSinhton.Columns.NhomMau].Value, "");
                txtbmi.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbChisoSinhton.Columns.Bmi].Value , "0");
                txttheodoi_nuoctieu.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbChisoSinhton.Columns.TheodoiNt].Value, "");
                txttheodoi_them.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbChisoSinhton.Columns.TheodoiThem].Value, "");
            }
        }

        private void txtChieucao_Leave(object sender, EventArgs e)
        {
            if (Utility.DecimaltoDbnull(txtChieucao.Text, 0) > 0 && Utility.DecimaltoDbnull(txtChieucao.Text, 0) > 0)
            {
                txtbmi.Text =
                    Utility.sDbnull((Utility.DecimaltoDbnull(txtCannang.Text, 0) / ((Utility.DecimaltoDbnull(txtChieucao.Text, 0) / 100) *
                                   (Utility.DecimaltoDbnull(txtChieucao.Text, 0) / 100))).ToString("N"));
            }
        }

        private void txtCannang_Leave(object sender, EventArgs e)
        {
            if (Utility.DecimaltoDbnull(txtChieucao.Text, 0) > 0 && Utility.DecimaltoDbnull(txtChieucao.Text, 0) > 0)
            {
                txtbmi.Text =
                Utility.sDbnull((Utility.DecimaltoDbnull(txtCannang.Text, 0) / ((Utility.DecimaltoDbnull(txtChieucao.Text, 0) / 100) *
                               (Utility.DecimaltoDbnull(txtChieucao.Text, 0) / 100))).ToString("N"));
            }
        }
    }
}
