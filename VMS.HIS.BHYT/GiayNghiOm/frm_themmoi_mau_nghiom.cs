using System;
using System.Data;
using System.Windows.Forms;
using VNS.Libs;
using SubSonic;
using VNS.HIS.DAL;


namespace VMS.HIS.BHYT
{
    public partial class frm_themmoi_mau_nghiom : Form
    {
        public DataTable dtList;
        private DataRow currentDr;

        public frm_themmoi_mau_nghiom()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        private void frm_themmoi_mau_nghiom_Load(object sender, EventArgs e)
        {
            try
            {
                dtpHieuLuc.Value = globalVariables.SysDate;
                dtpHetHieuLuc.Value = globalVariables.SysDate;
                txtNguoi_Tao.Text = globalVariables.UserName;
                cboTrang_Thai.SelectedIndex = 0;
                if (!string.IsNullOrEmpty(txtmau.Text))
                    LoadInvoice();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void LoadInvoice()
        {
            NghiomMau obj = new Select().From(NghiomMau.Schema).Where(NghiomMau.Columns.MauNghiom).IsEqualTo(txtmau.Text).And(
                    NghiomMau.Columns.KiHieu).IsEqualTo(txtKi_Hieu.Text).ExecuteSingle<NghiomMau>();
            txtSerie_Dau.Text = obj.SerieDau;
            txtSerie_Cuoi.Text = obj.SerieCuoi;
            txtSoQuyen.Text = obj.MaQuyen;
            txtNguoi_Tao.Text = obj.NguoiTao;
            if (obj.NgayTao != null) txtNgay_Tao.Text = obj.NgayTao.Value.ToString("dd/MM/yyyy");
            dtpHieuLuc.Value = Convert.ToDateTime(obj.NgayBatdau);
            dtpHetHieuLuc.Value = Convert.ToDateTime(obj.NgayKetthuc);
            txtNguoi_Sua.Text = Utility.sDbnull(obj.NguoiSua);
            txtNgay_Sua.Text = obj.NgaySua == null ? "" : obj.NgaySua.Value.ToString("dd/MM/yyyy");
            cboTrang_Thai.SelectedValue = obj.TrangThai;
            currentDr = Utility.GetDataRow(dtList, new string[] { NghiomMau.Columns.MauNghiom, NghiomMau.Columns.KiHieu }, new object[] { txtmau.Text, txtKi_Hieu.Text });
            txtNguoi_Sua.Text = globalVariables.UserName;
            //NghiomMau obj  = NghiomMau.CreateQuery().WHERE(NghiomMau.Columns.MauHdon,txtMau_HD.Text).AND(NghiomMau.Columns.KiHieu,txtKi_Hieu.Text).ge
        }

        private void cmdGhi_Click(object sender, EventArgs e)
        {
            if (!ValidObj()) return;

            try
            {
                if (currentDr == null)
                {
                    DateTime dateTime = globalVariables.SysDate;
                    txtNgay_Tao.Text = dateTime.ToString();

                    NghiomMau obj = new NghiomMau();
                    obj.MauNghiom = txtmau.Text;
                    obj.KiHieu = txtKi_Hieu.Text;
                    obj.MaQuyen = txtSoQuyen.Text;
                    obj.SerieDau = txtSerie_Dau.Text;
                    obj.SerieCuoi = txtSerie_Cuoi.Text;
                    obj.NgayBatdau = dtpHieuLuc.Value.Date;
                    obj.NgayKetthuc = dtpHetHieuLuc.Value.Date;
                    obj.TrangThai = 0;
                    obj.NgayTao = dateTime;
                    obj.NguoiTao = globalVariables.UserName;
                    obj.IsNew = true;
                    obj.Save();

                    DataRow dr = dtList.NewRow();
                    ProcessData(ref dr, Utility.Int32Dbnull(obj.IdMau, -1));
                    dtList.Rows.InsertAt(dr, 0);
                    dtList.AcceptChanges();    
                }
                else
                {
                    DateTime dateTime =globalVariables.SysDate;
                    txtNgay_Sua.Text = dateTime.ToString();
                    txtNguoi_Sua.Text = globalVariables.UserName;

                    new Update(NghiomMau.Schema).Set(NghiomMau.Columns.MauNghiom).EqualTo(txtmau.Text).
                        Set(NghiomMau.Columns.KiHieu).EqualTo(txtKi_Hieu.Text).
                        Set(NghiomMau.Columns.SerieDau).EqualTo(txtSerie_Dau.Text).
                        Set(NghiomMau.Columns.MaQuyen).EqualTo(txtSoQuyen.Text).
                        Set(NghiomMau.Columns.SerieCuoi).EqualTo(txtSerie_Cuoi.Text).
                        Set(NghiomMau.Columns.NgayBatdau).EqualTo(dtpHieuLuc.Value.Date).
                        Set(NghiomMau.Columns.NgayKetthuc).EqualTo(dtpHetHieuLuc.Value.Date).
                        Set(NghiomMau.Columns.NguoiSua).EqualTo(txtNguoi_Sua.Text).
                        Set(NghiomMau.Columns.NgaySua).EqualTo(dateTime).
                        Where(NghiomMau.Columns.IdMau).IsEqualTo(Utility.sDbnull(currentDr[NghiomMau.Columns.IdMau])).                       
                        //And(NghiomMau.Columns.MaQuyen).IsEqualTo(Utility.sDbnull(txtSoQuyen.Text)).
                        Execute();

                    ProcessData(ref currentDr, Utility.Int32Dbnull(currentDr[NghiomMau.Columns.IdMau]));
                    currentDr.AcceptChanges();
                }

                cmdThoat.PerformClick();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void ProcessData(ref DataRow dr, int HDMau_Id)
        {
            dr[NghiomMau.Columns.IdMau] = HDMau_Id;
            dr[NghiomMau.Columns.MauNghiom] = txtmau.Text;
            dr[NghiomMau.Columns.KiHieu] = txtKi_Hieu.Text;
            dr[NghiomMau.Columns.SerieDau] = txtSerie_Dau.Text;
            dr[NghiomMau.Columns.SerieCuoi] = txtSerie_Cuoi.Text;
            dr[NghiomMau.Columns.NgayBatdau] = dtpHieuLuc.Value.ToString("dd/MM/yyyy");
            dr[NghiomMau.Columns.NgayKetthuc] = dtpHetHieuLuc.Value.ToString("dd/MM/yyyy");
            dr[NghiomMau.Columns.TrangThai] = cboTrang_Thai.SelectedIndex;
            dr[NghiomMau.Columns.NgayTao] = txtNgay_Tao.Text;
            dr[NghiomMau.Columns.NguoiTao] = txtNguoi_Tao.Text;
            if (!string.IsNullOrEmpty(txtNgay_Sua.Text))
            {
                dr[NghiomMau.Columns.NgaySua] = txtNgay_Sua.Text;
                dr[NghiomMau.Columns.NguoiSua] = txtNguoi_Sua.Text;    
            }
        }

        private bool ValidObj()
        {
            try
            {
                if (string.IsNullOrEmpty(txtmau.Text) || string.IsNullOrEmpty(txtKi_Hieu.Text))
                {
                    Utility.ShowMsg("[Mã quyển] & [Kí hiệu] & [Số quyển] nghỉ ốm không được để trống");
                    return false;
                }

                if (string.IsNullOrEmpty(txtSerie_Dau.Text) || string.IsNullOrEmpty(txtSerie_Cuoi.Text))
                {
                    Utility.ShowMsg("Số serie nghỉ ốm không được để trống");
                    return false;
                }

                if (txtSerie_Dau.Text.Length != txtSerie_Cuoi.Text.Length)
                {
                    Utility.ShowMsg("Số ký tự của serie đầu và serie cuối phải giống nhau");
                    return false;
                }

                if (string.Compare(txtSerie_Dau.Text,txtSerie_Cuoi.Text,StringComparison.InvariantCulture) > 0)
                {
                    Utility.ShowMsg("Serie đầu phải nhỏ hơn serie cuối");
                    return false;
                }

                if (dtpHetHieuLuc.Value.Date - dtpHieuLuc.Value.Date < TimeSpan.FromDays(30))
                {
                    if (!Utility.AcceptQuestion("Đề nghị xác nhận sử dụng mẫu nghỉ ốm dưới 30 ngày", "Thông báo", false))
                        return false;
                }

                if (currentDr == null)
                    if (NghiomMau.CreateQuery().WHERE(NghiomMau.Columns.MauNghiom, txtmau.Text).AND(NghiomMau.Columns.KiHieu, txtKi_Hieu.Text)
                        .AND(NghiomMau.Columns.MaQuyen, txtSoQuyen.Text)
                        .GetRecordCount() > 0)
                    {
                        Utility.ShowMsg(string.Format("Tồn tại mã nghỉ ốm {0} -  kí hiệu {1} - Số Quyển {2}", txtmau.Text,
                                                      txtKi_Hieu.Text, txtSoQuyen.Text));
                        return false;
                    }
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        private void dtpHieuLuc_ValueChanged(object sender, EventArgs e)
        {
            if (dtpHetHieuLuc.Value < dtpHieuLuc.Value)
                dtpHetHieuLuc.Value = dtpHieuLuc.Value;
        }

        private void dtpHetHieuLuc_ValueChanged(object sender, EventArgs e)
        {
            if (dtpHetHieuLuc.Value < dtpHieuLuc.Value)
                dtpHieuLuc.Value = dtpHetHieuLuc.Value;
        }

        private void frm_themmoi_mau_nghiom_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Control)
                {
                    switch (e.KeyCode)
                    {
                        case Keys.S:
                            cmdGhi.PerformClick();
                            break;
                    }
                }
                else
                    switch (e.KeyCode)
                    {
                        case Keys.Escape:
                            cmdThoat.PerformClick();
                            break;
                    }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtSerie_Dau_KeyPress(object sender, KeyPressEventArgs e)
        {
            Utility.OnlyDigit(e);
        }

        private void txtSerie_Cuoi_KeyPress(object sender, KeyPressEventArgs e)
        {
            Utility.OnlyDigit(e);
        }       
    }
}
