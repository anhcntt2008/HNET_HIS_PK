
using Janus.Windows.GridEX;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC 
{
    public partial class frm_themmoi_nhacungcap : Form
    {
        private DataTable _mDtNuocSanXuat;
        public action emAction = action.Insert;
        public GridEX grdlist;
        public DataTable pDatadanhmucNcc = new DataTable();
        public DataRow drpDatadanhmucthietbi;
        public frm_themmoi_nhacungcap()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        private void frm_themmoi_nhacungcap_Load(object sender, EventArgs e)
        {
            Getdata();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (!Validata()) return;
            switch (emAction)
            {
                case action.Insert:
                    InsertData();
                    break;
                case action.Update:
                    UpdateData();
                    break;
            }
        }
        private bool Validata()
        {
            if (string.IsNullOrEmpty(txtmancc.Text))
            {
                Utility.ShowMsg("Mã nhà cung cấp không được để trống", "Thông báo");
                txtmancc.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txttenncc.Text))
            {
                Utility.ShowMsg("Tên nhà cung cấp không được để trống", "Thông báo");
                txttenncc.Focus();
                return false;
            }
            return true;
        }
        private void InsertData()
        {
            DmucNhacungcap danhMucNcc = CreateDanhMucNcc();
            ActionResult actionResult = Insertdanhmucthietbi(danhMucNcc);
            if (actionResult == ActionResult.Success)
            {
                txtID.Text = Utility.sDbnull(danhMucNcc.IdNhacungcap);
                Utility.SetMsg(lblMessage, "Thêm thông tin thành công", true);
                string noidung = "Thêm danh mục thiết bị y tế:  " + txtID.Text;
                THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, noidung, action.Insert, "UI");
                ProcessData();
                Utility.GonewRowJanus(grdlist, DmucNhacungcap.Columns.IdNhacungcap, txtID.Text);
            }
            else
            {
                Utility.ShowMsg("Bạn thực hiện không thành công", "Thông báo");
            }
        }
        public ActionResult Insertdanhmucthietbi(DmucNhacungcap objdanhmucthietbi)
        {
            try
            {
                objdanhmucthietbi.NguoiTao = globalVariables.UserName;
                objdanhmucthietbi.NgayTao = globalVariables.SysDate;
                objdanhmucthietbi.IpMaytao = globalVariables.gv_strIPAddress;
                objdanhmucthietbi.IsNew = true; 
                objdanhmucthietbi.Save();                 
                return ActionResult.Success;               
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                return ActionResult.Error;
            }
        }
        private void UpdateData()
        {
            DmucNhacungcap objdanhmucthietbi = CreateDanhMucNcc();
            objdanhmucthietbi.NguoiSua = globalVariables.UserName;
            objdanhmucthietbi.NgaySua = globalVariables.SysDate;
            objdanhmucthietbi.IpMaysua = globalVariables.gv_strIPAddress;
            objdanhmucthietbi.Save();
            string noidung = "Sửa danh mục thiết bị y tế:  " + txtID.Text;
            THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, noidung, action.Update, "UI");
            ProcessDataUpdate();
            Utility.SetMsg(lblMessage, "Sửa thông tin thành công", true);        
        }
        private void ProcessDataUpdate()
        {
            try
            {
                EnumerableRowCollection<DataRow> query = from dv in pDatadanhmucNcc.AsEnumerable()
                                                         where
                                                             Utility.Int32Dbnull(dv[DmucNhacungcap.Columns.IdNhacungcap]) ==
                                                             Utility.Int32Dbnull(txtID.Text, 0)
                                                         select dv;
                if (query.Any())
                {
                    DataRow dr = query.FirstOrDefault();
                    if (dr != null)
                    {
                        dr[DmucNhacungcap.Columns.IdNhacungcap] = Utility.sDbnull(txtID.Text);
                        dr[DmucNhacungcap.Columns.MaNhacungcap] = Utility.sDbnull(txtstt.Text);
                        dr[DmucNhacungcap.Columns.TenNhacungcap] = Utility.sDbnull(txttenncc.Text, "");
                        dr[DmucNhacungcap.Columns.DaiDien] = Utility.sDbnull(txtdaidien.Text);
                        dr[DmucNhacungcap.Columns.DiaChi] = Utility.DecimaltoDbnull(txtdiachi.Text, 0);
                        dr[DmucNhacungcap.Columns.MaSothue] = txtmasothue.Text;
                        dr[DmucNhacungcap.Columns.DienThoai] = txtdienthoai.Text;
                        dr[DmucNhacungcap.Columns.Email] = txtemail.Text;
                        dr[DmucNhacungcap.Columns.Fax] = Utility.sDbnull(txtfax.Text);
                        dr[DmucNhacungcap.Columns.TrangThai] = chktrangthai.Checked ? "1" : "0";
                        dr[DmucNhacungcap.Columns.SttHienthi] = txtstt.Value;
                        dr[DmucNhacungcap.Columns.MotaThem] = txtmotathem.Text;
                    }
                }
                pDatadanhmucNcc.AcceptChanges();
                Utility.GotoNewRowJanus(grdlist, DmucNhacungcap.Columns.IdNhacungcap, pDatadanhmucNcc.ToString());
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            Close();
        }
        private void ProcessData()
        {            
            int id = Utility.Int32Dbnull(txtID.Text, -1);
            DataRow dr = pDatadanhmucNcc.NewRow();
            dr[DmucNhacungcap.Columns.IdNhacungcap] = Utility.sDbnull(txtID.Text);
            dr[DmucNhacungcap.Columns.MaNhacungcap] = Utility.sDbnull(txtstt.Text);
            dr[DmucNhacungcap.Columns.TenNhacungcap] = Utility.sDbnull(txttenncc.Text, "");
            dr[DmucNhacungcap.Columns.DaiDien] = Utility.sDbnull(txtdaidien.Text);
            dr[DmucNhacungcap.Columns.DiaChi] = Utility.DecimaltoDbnull(txtdiachi.Text, 0);
            dr[DmucNhacungcap.Columns.MaSothue] = txtmasothue.Text;
            dr[DmucNhacungcap.Columns.DienThoai] = txtdienthoai.Text;
            dr[DmucNhacungcap.Columns.Email] = txtemail.Text;
            dr[DmucNhacungcap.Columns.Fax] = Utility.sDbnull(txtfax.Text);
            dr[DmucNhacungcap.Columns.TrangThai] = chktrangthai.Checked ? "1" : "0";
            dr[DmucNhacungcap.Columns.SttHienthi] = txtstt.Value;
            dr[DmucNhacungcap.Columns.MotaThem] = txtmotathem.Text;
            pDatadanhmucNcc.Rows.Add(dr);
            pDatadanhmucNcc.AcceptChanges();
            Utility.GotoNewRowJanus(grdlist, DmucNhacungcap.Columns.IdNhacungcap, pDatadanhmucNcc.ToString());
            Close();
        }
        private DmucNhacungcap CreateDanhMucNcc()
        {
            var objdanhmucthietbi = new DmucNhacungcap();
            if (emAction == action.Update)
            {
                objdanhmucthietbi.MarkOld();
                objdanhmucthietbi.IsLoaded = true;
                objdanhmucthietbi.IsNew = false;
                objdanhmucthietbi.IdNhacungcap = Utility.Int32Dbnull(txtID.Text, -1);
            }
            objdanhmucthietbi.MaNhacungcap = Utility.sDbnull(txtmancc.Text);
            objdanhmucthietbi.TenNhacungcap = Utility.sDbnull(txttenncc.Text);
            objdanhmucthietbi.DaiDien = Utility.sDbnull(txtdaidien.Text);
            objdanhmucthietbi.DiaChi = Utility.sDbnull(txtdiachi.Text);
            objdanhmucthietbi.DienThoai = Utility.sDbnull(txtdienthoai.Text, "");
            objdanhmucthietbi.Fax = Utility.sDbnull(txtfax.Text);
            objdanhmucthietbi.Email = Utility.sDbnull(txtemail.Text);
            objdanhmucthietbi.MaSothue = Utility.sDbnull(txtmasothue.Text);
            objdanhmucthietbi.TrangThai = Utility.ByteDbnull(chktrangthai.Checked ? 1 : 0);
            objdanhmucthietbi.MotaThem = Utility.sDbnull(txtmotathem.Text,"");
            objdanhmucthietbi.SttHienthi = Utility.Int32Dbnull(txtstt.Value);        
            return objdanhmucthietbi;
        }
        private void Getdata()
        {
            if (emAction == action.Update)
            {
                DmucNhacungcap objNcc = DmucNhacungcap.FetchByID(Utility.Int32Dbnull(txtID.Text, -1));
                if (objNcc != null)
                {
                    txtmancc.Text = Utility.sDbnull(objNcc.MaNhacungcap, "");
                    txttenncc.Text = Utility.sDbnull(objNcc.TenNhacungcap, "");
                    txtstt.Text = Utility.sDbnull(objNcc.SttHienthi, "");
                    txtdiachi.Text = Utility.sDbnull(objNcc.DiaChi, "");
                    txtdaidien.Text = Utility.sDbnull(objNcc.DaiDien, "");
                    txtmasothue.Text = Utility.sDbnull(objNcc.MaSothue, "");
                    txtdienthoai.Text = Utility.sDbnull(objNcc.DienThoai, "");
                    txtfax.Text = Utility.sDbnull(objNcc.Fax, "");
                    txtemail.Text = Utility.sDbnull(objNcc.Email, "");
                    chktrangthai.Checked = Utility.Int16Dbnull(objNcc.TrangThai, "") == 1 ;
                    txtmotathem.Text = Utility.sDbnull(objNcc.MotaThem, "");
                   
                }
            }
            if (emAction == action.Insert)
            {
               
            }
           
        }

        private void cmdClear_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }
    }
}
