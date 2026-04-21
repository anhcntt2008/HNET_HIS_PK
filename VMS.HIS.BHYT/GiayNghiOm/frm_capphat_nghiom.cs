using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.Libs;
using SubSonic;
using VNS.HIS.DAL;


namespace VMS.HIS.BHYT
{
    public partial class frm_capphat_nghiom : Form
    {
        public DataTable dtCapPhat;
        public int HDON_MAU_ID;
        public int id_capphat = -1;
        private DataRow currentDr;
        private NghiomCapphat objCapPhat;
        private NghiomMau objnghiom;

        public frm_capphat_nghiom()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        private void frm_AddRedInvoice_Load(object sender, EventArgs e)
        {
            try
            {
                
                LoadSerieDauCuoi();
                if (id_capphat > 0)
                    LoadInvoice();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void LoadSerieDauCuoi()
        {
            objnghiom = new Select().From(NghiomMau.Schema).Where(NghiomMau.Columns.IdMau).IsEqualTo(HDON_MAU_ID).ExecuteSingle<NghiomMau>();
            txtMau_HD.Text = objnghiom.MauNghiom;
            txtKi_Hieu.Text = objnghiom.KiHieu;
            txtSoQuyen.Text = objnghiom.MaQuyen;
            lblSerieDau.Text = string.Format("({0})", objnghiom.SerieDau);
            txtSerie_Dau.MaxLength = lblSerieDau.Text.Length - 2;
            lblSerieCuoi.Text = string.Format("({0})", objnghiom.SerieCuoi);
            txtSerie_Cuoi.MaxLength = lblSerieCuoi.Text.Length - 2;
            txtSerie_HienTai.MaxLength = lblSerieCuoi.Text.Length - 2;
        }

        private void LoadInvoice()
        {
            objCapPhat = new Select().From(NghiomCapphat.Schema).Where(NghiomCapphat.Columns.IdCapphat).IsEqualTo(id_capphat).ExecuteSingle<NghiomCapphat>();
            txtSerie_Dau.Text = objCapPhat.SerieDau;
            txtSerie_Cuoi.Text = objCapPhat.SerieCuoi;
            txtSoQuyen.Text = objnghiom.MaQuyen;
            txtSerie_HienTai.Text = objCapPhat.SerieHientai;
            cboTrang_Thai.SelectedIndex = Utility.Int32Dbnull(objCapPhat.TrangThai);
            currentDr = Utility.GetDataRow(dtCapPhat, new string[] { NghiomCapphat.Columns.IdCapphat }, new object[] { id_capphat });
        }

        private void cmdGhi_Click(object sender, EventArgs e)
        {
            if (!ValidObj()) return;

            try
            {
                if (id_capphat <= 0 )
                {
                    NghiomCapphat obj = new NghiomCapphat();
                    obj.IdMau = HDON_MAU_ID;
                    obj.MauNghiom = txtMau_HD.Text;
                    obj.KiHieu = txtKi_Hieu.Text;
                    obj.MaQuyen = txtSoQuyen.Text;
                    //obj.MaNhanvien =txtNhanvien.MyCode;
                    obj.SerieDau = txtSerie_Dau.Text;
                    obj.SerieCuoi = txtSerie_Cuoi.Text;
                    obj.SerieHientai = txtSerie_HienTai.Text;
                    obj.NgayCapphat = globalVariables.SysDate;
                    obj.TrangThai = Utility.Int16Dbnull(cboTrang_Thai.SelectedValue);
                    obj.IsNew = true;
                    obj.Save();
                    id_capphat = Utility.Int32Dbnull(obj.IdCapphat);

                    new Update(NghiomMau.Schema).Set(NghiomMau.Columns.TrangThai).EqualTo(1).
                        Where(NghiomMau.Columns.IdMau).IsEqualTo(HDON_MAU_ID).Execute();

                    DataRow dr = dtCapPhat.NewRow();
                    ProcessData(ref dr);
                    dtCapPhat.Rows.InsertAt(dr, 0);
                    dtCapPhat.AcceptChanges();    
                }
                else
                {
                    int  seriMin = Utility.Int32Dbnull(HoadonLog.CreateQuery().WHERE(HoadonLog.Columns.IdCapphat, objCapPhat.IdCapphat).GetMin(HoadonLog.Columns.Serie),0);
                    int seriMax = Utility.Int32Dbnull(HoadonLog.CreateQuery().WHERE(HoadonLog.Columns.IdCapphat, objCapPhat.IdCapphat).GetMax(HoadonLog.Columns.Serie), 0);
                    if (Utility.Int32Dbnull(txtSerie_Dau.Text) > seriMin && seriMin > 0)
                   {
                       Utility.ShowMsg("Đã có số seri " + seriMin + " đc in nhỏ hơn số Seri đầu : " + txtSerie_Dau.Text);
                       txtSerie_Dau.Focus();
                       return;
                   }
                    if (Utility.Int32Dbnull(txtSerie_Cuoi.Text) < seriMax && seriMax > 0)
                   {
                       Utility.ShowMsg("Đã có số seri " + seriMax + " đc in lớn hơn số Seri cuối : " + txtSerie_Dau.Text);
                       txtSerie_Cuoi.Focus();
                       return;
                   }
                    objCapPhat.SerieDau = txtSerie_Dau.Text;
                    objCapPhat.SerieCuoi = txtSerie_Cuoi.Text;
                    objCapPhat.SerieHientai = txtSerie_HienTai.Text;
                    objCapPhat.TrangThai = Utility.Int16Dbnull(cboTrang_Thai.SelectedValue);
                    objCapPhat.IsNew = false;
                    objCapPhat.Save();
                    ProcessData(ref currentDr);
                    currentDr.AcceptChanges();
                }

                cmdThoat.PerformClick();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void ProcessData(ref DataRow dr)
        {
            dr[NghiomCapphat.Columns.IdCapphat] = id_capphat;
            dr[NghiomCapphat.Columns.MauNghiom] = txtMau_HD.Text;
            dr[NghiomCapphat.Columns.KiHieu] = txtKi_Hieu.Text;
            dr[NghiomCapphat.Columns.MaQuyen] = txtSoQuyen.Text;
            dr[NghiomCapphat.Columns.SerieDau] = txtSerie_Dau.Text;
            dr[NghiomCapphat.Columns.SerieCuoi] = txtSerie_Cuoi.Text;
            dr[NghiomCapphat.Columns.SerieHientai] = txtSerie_HienTai.Text;
            dr[NghiomCapphat.Columns.TrangThai] = cboTrang_Thai.SelectedIndex;
            dr["TRANG_THAI_Message"] = cboTrang_Thai.Text;
        }

        private bool ValidObj()
        {
            try
            {
                if (string.IsNullOrEmpty(txtMau_HD.Text) | string.IsNullOrEmpty(txtKi_Hieu.Text))
                {
                    Utility.ShowMsg("Mẫu nghỉ ốm và kí hiệu nghỉ ốm không được để trống");
                    return false;
                }

                if (string.IsNullOrEmpty(txtSerie_Dau.Text) | string.IsNullOrEmpty(txtSerie_Cuoi.Text))
                {
                    Utility.ShowMsg("Số serie nghỉ ốm không được để trống");
                    return false;
                }

                if (txtSerie_Dau.Text.Length != txtSerie_Cuoi.Text.Length | txtSerie_Dau.Text.Length != objnghiom.SerieDau.Length)
                {
                    Utility.ShowMsg("Số ký tự của serie đầu và serie cuối không đúng");
                    return false;
                }

                if (string.Compare(txtSerie_Dau.Text,txtSerie_Cuoi.Text,StringComparison.InvariantCulture) > 0)
                {
                    Utility.ShowMsg("Serie đầu phải nhỏ hơn serie cuối");
                    return false;
                }

                //int c1 = string.Compare(txtSerie_Dau.Text, objnghiom.SerieDau, StringComparison.InvariantCulture);
                //int c2 = string.Compare(txtSerie_Cuoi.Text, objnghiom.SerieCuoi, StringComparison.InvariantCulture);

                if (string.Compare(objnghiom.SerieDau,txtSerie_Dau.Text, StringComparison.InvariantCulture) > 0 | string.Compare(txtSerie_Cuoi.Text, objnghiom.SerieCuoi, StringComparison.InvariantCulture) > 0)
                {
                    Utility.ShowMsg(string.Format("Serie đầu hoặc cuối cần được nhập trong khoảng {0} đến {1}", lblSerieDau.Text,txtSerie_Cuoi.Text ));
                    return false;
                }


                foreach (DataRow row in dtCapPhat.Select(NghiomCapphat.Columns.IdMau+" = " + HDON_MAU_ID))
                    if (id_capphat <= 0 || (id_capphat > 0 && id_capphat != Utility.Int32Dbnull(row[NghiomCapphat.Columns.IdCapphat])))
                    {
                        Int32 sSerie_Dau = Utility.Int32Dbnull(row[NghiomCapphat.Columns.SerieDau]);
                        Int32 sSerie_Cuoi = Utility.Int32Dbnull(row[NghiomCapphat.Columns.SerieCuoi]);
                        if ((Utility.Int32Dbnull(txtSerie_Dau.Text) >= sSerie_Dau & Utility.Int32Dbnull(txtSerie_Dau.Text) <= sSerie_Cuoi)
                            || (Utility.Int32Dbnull(txtSerie_Cuoi.Text) >= sSerie_Dau & Utility.Int32Dbnull(txtSerie_Cuoi.Text) <= sSerie_Cuoi)
                            || (Utility.Int32Dbnull(txtSerie_Dau.Text) <= sSerie_Dau & Utility.Int32Dbnull(txtSerie_Cuoi.Text) >= sSerie_Cuoi))
                        {
                            Utility.ShowMsg(string.Format("Đã có serie trong khoảng ({0} - {1}) được cấp phát", txtSerie_Dau.Text,txtSerie_Cuoi.Text));
                            return false;
                        }
                    }

            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        private void frm_AddRedInvoice_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    SendKeys.Send("{TAB}");
                    return;
                }
                if (e.Control && e.KeyCode==Keys.S )
                {
                    cmdGhi_Click(cmdGhi, new EventArgs());
                    return;
                }
                if (e.Control && e.KeyCode == Keys.Escape)
                {
                    cmdThoat_Click(cmdThoat, new EventArgs());
                    return;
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
