using System;
using System.Data;
using SubSonic;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
    public partial class frm_Add_WebServicePath : Form
    {
        public DataTable p_dtWebServicePath = new DataTable();
        public action em_Action = action.Insert;
        public Janus.Windows.GridEX.GridEX grd;
        public frm_Add_WebServicePath()
        {
            InitializeComponent(); 
            Utility.SetVisualStyle(this);
        }


        public bool Kiemtra()
        {
            SqlQuery Ma = new Select().From(SysWebServicePath.Schema)
                                           .Where(SysWebServicePath.Columns.WebPathCode).IsEqualTo(txtWebPathCode.Text);
            if (string.IsNullOrEmpty(txtWebPathCode.Text))
            {
                Utility.ShowMsg("Mã webservice không được để trống.", "Thông báo", MessageBoxIcon.Warning);
                txtWebPathCode.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtMaCoSo.Text))
            {
                Utility.ShowMsg("Mã cơ sở không được bổ trống.", "Thông báo", MessageBoxIcon.Warning);
                txtMaCoSo.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtWebPathName.Text))
            {
                Utility.ShowMsg("Tên WebService không được bổ trống.", "Thông báo", MessageBoxIcon.Warning);
                txtWebPathName.Focus();
                return false;
            }

            return true;
        }


        public bool b_Cancel = false;
        private void PerformAction()
        {
            switch (em_Action)
            {
                case action.Insert:
                    InsertData();
                    break;
                case action.Update:
                    UpdateData();
                    break;
            }
            b_Cancel = true;

        }
        private SysWebServicePath CreateWebServicePath()
        {
            SysWebServicePath WebService = new SysWebServicePath();

            if (em_Action == action.Update)
            {
                WebService.IsLoaded = true;
                WebService.MarkOld();
                //lq.MaQuyen = Utility.sDbnull(txtMa.Text, "");

            }
            WebService.WebPathCode = Utility.sDbnull(txtWebPathCode.Text);
            WebService.MaCoSo = Utility.sDbnull(txtMaCoSo.Text);
            WebService.WebPathName = Utility.sDbnull(txtWebPathName.Text);
            return WebService;

        }
        private void UpdateData()
        {
            try
            {

                SysWebServicePath objWeb = CreateWebServicePath();
                objWeb.Save();

                objWeb = SysWebServicePath.FetchByID(Utility.sDbnull(txtWebPathCode.Text, ""));

                //DataRow[] arrDr =
                //    p_dtDataquyen.Select(string.Format("{0}={1}", LQuyen.Columns.MaQuyen, Utility.sDbnull(txtMa.Text)));


                //    if (arrDr.GetLength(0) > 0)
                //    {
                //        arrDr[0].Delete();
                //    }

                if (objWeb != null)
                {
                    DataRow dataRow = p_dtWebServicePath.NewRow();
                    Utility.FromObjectToDatarow(objWeb, ref dataRow);
                    p_dtWebServicePath.Rows.Add(dataRow);
                    Utility.GonewRowJanus(grd, SysWebServicePath.Columns.WebPathCode, Utility.sDbnull(txtWebPathCode.Text));
                }
                Utility.ShowMsg("Bạn thực hiện sửa thông tin thành công", "Thông báo", MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {


                throw;
            }
        }

        private void InsertData()
        {
            try
            {

                SysWebServicePath objWeb = CreateWebServicePath();
                objWeb.IsNew = true;
                objWeb.Save();
                txtWebPathCode.Text = Utility.sDbnull(objWeb.WebPathCode);
                objWeb = SysWebServicePath.FetchByID(Utility.sDbnull(txtWebPathCode.Text));
                if (objWeb != null)
                {
                    DataRow dataRow = p_dtWebServicePath.NewRow();
                    Utility.FromObjectToDatarow(objWeb, ref dataRow);
                    p_dtWebServicePath.Rows.Add(dataRow);
                    Utility.GonewRowJanus(grd, SysWebServicePath.Columns.WebPathCode, Utility.sDbnull(txtWebPathCode.Text));
                }
                Utility.ShowMsg("Bạn thực hiện thêm mới thành công", "Thông báo", MessageBoxIcon.Information);
                //ClearControl();

            }
            catch (Exception)
            {

                throw;
            }

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Kiemtra()) return;
            PerformAction();

            this.Close();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_Add_Quyen_Load(object sender, EventArgs e)
        {
            txtWebPathCode.Focus();
        }

        private void frm_Add_WebServicePath_Load(object sender, EventArgs e)
        {

        }
    }
}
    

