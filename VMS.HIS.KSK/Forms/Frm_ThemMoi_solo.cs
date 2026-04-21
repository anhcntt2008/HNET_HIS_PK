using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.KSK.Forms
{
    public partial class Frm_ThemMoi_solo : Form
    {
        public Frm_ThemMoi_solo()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        //private readonly Query _mQuery = KskDanhmucSolo.CreateQuery();
        public action MEnAction = action.Insert;
        public  DataTable dt = new DataTable();
        private void GetData()
        {
            KskDanhmucSolo danhmucSolo = new Select().From(KskDanhmucSolo.Schema)
                .Where(KskDanhmucSolo.Columns.Id)
                .IsEqualTo(Utility.Int32Dbnull(txtId.Text))
                .ExecuteSingle<KskDanhmucSolo>();
            if (danhmucSolo != null)
            {
                txtMalo.Text = Utility.sDbnull(danhmucSolo.MaSolo);
                txtTenlo.Text = Utility.sDbnull(danhmucSolo.TenSolo);
                txtkhachhang.SetId(Utility.Int32Dbnull(danhmucSolo.IdKhachhang));
                txtsoluong.Text = Utility.sDbnull(danhmucSolo.SoLuong);
            }
        }

        private void ModifyCommand()
        {
            if (MEnAction == action.Insert)
            {
                
            }
            else
            {
                txtMalo.Enabled = false;
            }
        }

        private void LoadKhachhang()
        {
            DataTable dt = new Select().From(KskDmucKhachhang.Schema).Where(KskDmucKhachhang.Columns.TrangThai).IsEqualTo(1).ExecuteDataSet().Tables[0];
            txtkhachhang.Init(dt, new List<string>() { KskDmucKhachhang.Columns.IdKhachHang, KskDmucKhachhang.Columns.MaKhachHang, KskDmucKhachhang .Columns.TenKhachHang});
        }
        private void Frm_ThemMoi_solo_Load(object sender, EventArgs e)
        {
            LoadKhachhang();
            txtMalo.Focus();
            if (MEnAction == action.Update) GetData();
            ModifyCommand();
        }
        private void Frm_ThemMoi_solo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) SendKeys.Send("{TAB}");
            if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if (e.Control && e.KeyCode == Keys.S) cmdSave.PerformClick();
            if (e.Control && e.KeyCode == Keys.N) cmdNew.PerformClick();
        }

        private bool Isvalidata()
        {
            if (string.IsNullOrEmpty(txtMalo.Text))
            {
                Utility.ShowMsg("Mã số lô không được bỏ trống");
                txtMalo.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtTenlo.Text))
            {
                Utility.ShowMsg("Tên số lô không được bỏ trống");
                txtTenlo.Focus();
                return false;
            }
            if (Utility.Int32Dbnull(txtkhachhang.MyID,-1)<= 0)
            {
                Utility.ShowMsg("Cần chọn công ty/khách hàng cho số lô này");
                txtkhachhang.Focus();
                return false;
            }
            SqlQuery sqlktmakhachhang = new Select().From(KskDanhmucSolo.Schema).Where(KskDanhmucSolo.Columns.MaSolo).IsEqualTo(Utility.sDbnull(txtMalo.Text));
            if (sqlktmakhachhang.GetRecordCount() > 0 && MEnAction == action.Insert)
            {
                Utility.ShowMsg("Đã tồn tại mã số lô trong hệ thống");
                txtMalo.Focus();
                return false;
            }
            SqlQuery sqlkttenkhachhang = new Select().From(KskDanhmucSolo.Schema).Where(KskDanhmucSolo.Columns.TenSolo).IsEqualTo(Utility.sDbnull(txtTenlo.Text));
            if (sqlkttenkhachhang.GetRecordCount() > 0 && MEnAction == action.Insert)
            {
                Utility.ShowMsg("Đã tồn tại tên số lô trong hệ thống");
                txtTenlo.Focus();
                return false;
            }
            return true;
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            if (!Isvalidata()) return;
            var danhmucSolo = new KskDanhmucSolo();
            if (MEnAction == action.Insert)
            {
                danhmucSolo.IsNew = true;
                danhmucSolo.NgayTao = globalVariables.SysDate;
                danhmucSolo.NguoiTao = globalVariables.UserName;
            }
            else
            {
                danhmucSolo.MarkOld();
                danhmucSolo.IsLoaded = true;
            }
            danhmucSolo.MaSolo = Utility.sDbnull(txtMalo.Text, "");
            danhmucSolo.TenSolo = Utility.sDbnull(txtTenlo.Text);
            danhmucSolo.IdKhachhang = Utility.Int32Dbnull(txtkhachhang.MyID,"");
            danhmucSolo.SoLuong = Utility.DecimaltoDbnull(txtsoluong.Text, 0);
            danhmucSolo.Save();
            txtId.Text = Utility.sDbnull(danhmucSolo.Id);
            if (MEnAction == action.Insert)
            {
                ThemMoiLenLuoi();
            }
            else
            {
                UpdateLenLuoi();
            }
            if (chkThemMoiLienTuc.Checked)
            {
                ClearControl();
                MEnAction = action.Insert;
                lblMessage.Text = MEnAction == action.Insert ? @"Thêm mới thành công" : @"Cập nhật thành công";
               
            }
            else
            {
                MEnAction = action.Update;
                lblMessage.Text = MEnAction == action.Insert ? @"Thêm mới thành công" : @"Cập nhật thành công";
            }
            ModifyCommand();
          
        }
        private void UpdateLenLuoi()
        {
            DataRow[] dr = dt.Select(KskDanhmucSolo.Columns.Id + "="+ Utility.Int32Dbnull(txtId.Text));
            if (dr.GetLength(0) > 0)
            {
                dr[0][KskDanhmucSolo.Columns.Id] = Utility.Int64Dbnull(txtId.Text);
                dr[0][KskDanhmucSolo.Columns.MaSolo] = txtMalo.Text;
                dr[0][KskDanhmucSolo.Columns.TenSolo] = txtTenlo.Text;
                dr[0][KskDanhmucSolo.Columns.IdKhachhang] = txtkhachhang.MyID;
                dr[0][KskDanhmucSolo.Columns.SoLuong] = txtsoluong.Text;
            }
            dt.AcceptChanges();
        }
        private void ThemMoiLenLuoi()
        {
            DataRow dr = dt.NewRow();
            dr[KskDanhmucSolo.Columns.Id] = Utility.Int64Dbnull(txtId.Text);
            dr[KskDanhmucSolo.Columns.MaSolo] = txtMalo.Text;
            dr[KskDanhmucSolo.Columns.TenSolo] = txtTenlo.Text;
            dr[KskDanhmucSolo.Columns.IdKhachhang] = txtkhachhang.MyID;
            dr[KskDanhmucSolo.Columns.SoLuong] = txtsoluong.Text;
            dt.Rows.Add(dr);
            dt.AcceptChanges();
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void ClearControl()
        {
            txtId.Clear();
            txtMalo.Clear();
            txtTenlo.Clear();
            txtsoluong.Clear();
            txtkhachhang.SetId(-1);
        }
        private void cmdNew_Click(object sender, EventArgs e)
        {
            ClearControl();
            lblMessage.Text = "";
            MEnAction = action.Insert;
        }
    }
}
