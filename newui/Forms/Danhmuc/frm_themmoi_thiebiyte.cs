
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
    public partial class frm_themmoi_thiebiyte : Form
    {
        private DataTable _mDtNuocSanXuat;
        public action emAction = action.Insert;
        public GridEX grdlist;
        public DataTable pDatadanhmucthietbi = new DataTable();
        public DataRow drpDatadanhmucthietbi;
        public frm_themmoi_thiebiyte()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        private void frm_themmoi_thiebiyte_Load(object sender, EventArgs e)
        {
            txtnuocsanxuat.Init();
            Getdata();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (!Validata()) return;
            switch (emAction)
            {
                case action.Insert:
                    Insert();
                    break;
                case action.Update:
                    Update();
                    break;
            }
        }
        private bool Validata()
        {
            if (string.IsNullOrEmpty(txttenthietbi.Text))
            {
                Utility.ShowMsg("Tên thiết bị không được để trống", "Thông báo");
                txttenthietbi.Focus();
                return false;
            }
            return true;
        }
        private void Insert()
        {
            DmucThietBiYTe objdanhmucthietbi = CreateDanhMucThietBiYTe();
            ActionResult actionResult = Insertdanhmucthietbi(objdanhmucthietbi);
            if (actionResult == ActionResult.Success)
            {
                txtID.Text = Utility.sDbnull(objdanhmucthietbi.Id);
                Utility.SetMsg(lblMessage, "Thêm thông tin thành công", true);
                string noidung = "Thêm danh mục thiết bị y tế:  " + txtID.Text;
                THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, noidung, action.Insert, "UI");
                ProcessData();
                Utility.GonewRowJanus(grdlist, DmucThietBiYTe.Columns.Id, txtID.Text);
            }
            else
            {
                Utility.ShowMsg("Bạn thực hiện không thành công", "Thông báo");
            }
        }
        public ActionResult Insertdanhmucthietbi(DmucThietBiYTe objdanhmucthietbi)
        {
            try
            {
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
        private void Update()
        {
            DmucThietBiYTe objdanhmucthietbi = CreateDanhMucThietBiYTe();
            objdanhmucthietbi.Save();string noidung = "Sửa danh mục thiết bị y tế:  " + txtID.Text;
            THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, noidung, action.Update, "UI");
            ProcessDataUpdate();
            Utility.SetMsg(lblMessage, "Sửa thông tin thành công", true);        
        }
        private void ProcessDataUpdate()
        {
            try
            {
                EnumerableRowCollection<DataRow> query = from dv in pDatadanhmucthietbi.AsEnumerable()
                                                         where
                                                             Utility.Int32Dbnull(dv[DmucThietBiYTe.Columns.Id]) ==
                                                             Utility.Int32Dbnull(txtID.Text, 0)
                                                         select dv;
                if (query.Any())
                {
                    DataRow dr = query.FirstOrDefault();
                    if (dr != null)
                    {
                       
                        dr["STT"] = Utility.sDbnull(txtstt.Text);
                        dr["TEN_TB"] = Utility.sDbnull(txttenthietbi.Text, "");
                        dr["KY_HIEU"] = Utility.sDbnull(txtkyhieu.Text);
                        dr["CONGTY_SX"] = Utility.DecimaltoDbnull(txtcongtysx.Text, 0);
                        dr["NUOC_SX"] = txtnuocsanxuat.Text;
                        dr["NAM_SX"] = txtnamsx.Text;
                        dr["NAM_SD"] = txtnamsd.Text;
                        dr["MA_MAY"] = Utility.sDbnull(txtmamay.Text);
                        dr["SO_LUU_HANH"] = txtsoluuhanh.Text;
                        dr["HD_TU"] = dthieuluchopdongtu.Value;
                        dr["HD_DEN"] = dthieuluchopdongden.Value;
                    }
                }
                pDatadanhmucthietbi.AcceptChanges();
                Utility.GotoNewRowJanus(grdlist, DmucThietBiYTe.Columns.Id, pDatadanhmucthietbi.ToString());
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
            DataRow dr = pDatadanhmucthietbi.NewRow();
            dr["ID"] = Utility.sDbnull(txtID.Text);
            dr["STT"] = Utility.sDbnull(txtstt.Text);
            dr["TEN_TB"] = Utility.sDbnull(txttenthietbi.Text, "");
            dr["KY_HIEU"] = Utility.sDbnull(txtkyhieu.Text);
            dr["CONGTY_SX"] = Utility.DecimaltoDbnull(txtcongtysx.Text, 0);
            dr["NUOC_SX"] = txtnuocsanxuat.Text;
            dr["NAM_SX"] = txtnamsx.Text;
            dr["NAM_SD"] = txtnamsd.Text;
            dr["MA_MAY"] = Utility.sDbnull(txtmamay.Text);
            dr["SO_LUU_HANH"] = txtsoluuhanh.Text;
            dr["HD_TU"] = dthieuluchopdongtu.Value;
            dr["HD_DEN"] = dthieuluchopdongden.Value;


            pDatadanhmucthietbi.Rows.Add(dr);
            pDatadanhmucthietbi.AcceptChanges();
            Utility.GotoNewRowJanus(grdlist, DmucThietBiYTe.Columns.Id, pDatadanhmucthietbi.ToString());
            Close();
        }
        private DmucThietBiYTe CreateDanhMucThietBiYTe()
        {
            var objdanhmucthietbi = new DmucThietBiYTe();
            if (emAction == action.Update)
            {
                objdanhmucthietbi.MarkOld();
                objdanhmucthietbi.IsLoaded = true;
                objdanhmucthietbi.IsNew = false;
                objdanhmucthietbi.Id = Utility.Int32Dbnull(txtID.Text, -1);
            }
            objdanhmucthietbi.Stt = Utility.Int32Dbnull(txtstt.Text);
            objdanhmucthietbi.TenTb = Utility.sDbnull(txttenthietbi.Text);
            objdanhmucthietbi.KyHieu = Utility.sDbnull(txtkyhieu.Text);
            objdanhmucthietbi.CongtySx = Utility.sDbnull(txtcongtysx.Text);
            objdanhmucthietbi.NuocSx = Utility.sDbnull(txtnuocsanxuat.Text, 0);
            objdanhmucthietbi.NamSx = Utility.sDbnull(txtnamsx.Text);
            objdanhmucthietbi.NamSd = Utility.sDbnull(txtnamsd.Text);
            objdanhmucthietbi.MaMay = Utility.sDbnull(txtmamay.Text);
            objdanhmucthietbi.SoLuuHanh = Utility.sDbnull(txtsoluuhanh.Text);
            objdanhmucthietbi.HdTu =dthieuluchopdongtu.Value;
            objdanhmucthietbi.HdDen = dthieuluchopdongden.Value;                 
            return objdanhmucthietbi;
        }
        private void Getdata()
        {
            if (emAction == action.Update)
            {
                DmucThietBiYTe objDanhMucThietBiYTe = DmucThietBiYTe.FetchByID(Utility.Int32Dbnull(txtID.Text, -1));
                if (objDanhMucThietBiYTe != null)
                {
                    txtstt.Text = Utility.sDbnull(objDanhMucThietBiYTe.Stt, "");
                    txttenthietbi.Text = Utility.sDbnull(objDanhMucThietBiYTe.TenTb, "");
                    txtkyhieu.Text = Utility.sDbnull(objDanhMucThietBiYTe.KyHieu, "");
                    txtcongtysx.Text = Utility.sDbnull(objDanhMucThietBiYTe.CongtySx, "");
                    txtnuocsanxuat._Text = Utility.sDbnull(objDanhMucThietBiYTe.NuocSx, "0");
                    txtnamsx.Text = Utility.sDbnull(objDanhMucThietBiYTe.NamSx, "");
                    txtnamsd.Text = Utility.sDbnull(objDanhMucThietBiYTe.NamSd, "");
                    txtmamay.Text = Utility.sDbnull(objDanhMucThietBiYTe.MaMay, "");
                    txtsoluuhanh.Text = Utility.sDbnull(objDanhMucThietBiYTe.SoLuuHanh, "");
                    dthieuluchopdongtu.Value = Convert.ToDateTime(objDanhMucThietBiYTe.HdTu);
                    dthieuluchopdongden.Value = Convert.ToDateTime(objDanhMucThietBiYTe.HdDen);
                   
                }
            }
            if (emAction == action.Insert)
            {
               
            }
           
        }
    }
}
