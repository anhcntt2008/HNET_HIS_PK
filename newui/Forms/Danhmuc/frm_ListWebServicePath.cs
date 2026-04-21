using Janus.Windows.GridEX;
using SubSonic;
using System;
using System.Data;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
    public partial class frm_ListWebServicePath : Form
    {
        public frm_ListWebServicePath()
        {
            InitializeComponent(); 
            Utility.SetVisualStyle(this);
        }
        private DataTable m_dtWebServicePath;
        void ModifyCommand()
        {
            try
            {
                cmdEdit.Enabled = cmdDelete.Enabled = grdList.RowCount > 0 && grdList.CurrentRow.RowType == RowType.Record;
            }
            catch (Exception)
            {
                //throw;
            }
        }

        private void getData()
        {

            m_dtWebServicePath = new Select().From(SysWebServicePath.Schema).OrderAsc(SysWebServicePath.Columns.WebPathCode).ExecuteDataSet().Tables[0];
           
            Utility.SetDataSourceForDataGridEx(grdList, m_dtWebServicePath, true, true, "1=1", "");
            ModifyCommand();


        }

        private void frm_ListWebServicePath_Load(object sender, EventArgs e)
        {
            getData();
        }
        private void cmdAdd_Click(object sender, EventArgs e)
        {
            frm_Add_WebServicePath frm = new frm_Add_WebServicePath();
            frm.txtWebPathCode.Focus();
            frm.em_Action = action.Insert;
            frm.p_dtWebServicePath = m_dtWebServicePath;
            frm.grd = grdList;
            frm.ShowDialog();
        }

        private void cmdEdit_Click(object sender, EventArgs e)
        {
            frm_Add_WebServicePath frm = new frm_Add_WebServicePath();
            frm.txtWebPathCode.Text = Utility.sDbnull(grdList.GetValue(SysWebServicePath.Columns.WebPathCode));
            frm.txtWebPathCode.Enabled = true;
            frm.txtMaCoSo.Text = Utility.sDbnull(grdList.GetValue(SysWebServicePath.Columns.MaCoSo));
            frm.txtWebPathName.Text = Utility.sDbnull(grdList.GetValue(SysWebServicePath.Columns.WebPathName));
            frm.em_Action = action.Update;
            frm.p_dtWebServicePath = m_dtWebServicePath;
            frm.grd = grdList;

            frm.ShowDialog();
            getData();
        }
        private bool InVali()
        {
            if (grdList.GetCheckedRows().Length <= 0)
            {
                Utility.ShowMsg("Bạn phải chọn một thông tin để thực hiện xóa", "Thông báo", MessageBoxIcon.Warning);
                grdList.Focus();
                return false;
            }
            bool bExist = false;
            foreach (Janus.Windows.GridEX.GridEXRow gridExRow in grdList.GetCheckedRows())
            {
                string ma = Utility.sDbnull(gridExRow.Cells[SysWebServicePath.Columns.WebPathCode].Value);
                SqlQuery sqlQuery = new Select().From<SysWebServicePath>().Where(SysWebServicePath.Columns.WebPathCode).IsEqualTo(ma);
                if (sqlQuery.GetRecordCount() > 0)
                {
                    bExist = true;
                    break;
                }
            }
            //if (bExist)
            //{
            //    Utility.ShowMsg("Bản ghi tồn tại trong bảng DTinhChatThuoc, bạn không thể xóa", "Thông báo", MessageBoxIcon.Warning);
            //    grdTinhChat.Focus();
            //    return false;
            //}
            return true;

        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!InVali()) return;
                if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin  không", "Thông báo", true))
                {
                    foreach (Janus.Windows.GridEX.GridEXRow gridExRow in grdList.GetCheckedRows())
                    {
                        int record =
                            new Delete().From(SysWebServicePath.Schema)
                                .Where(SysWebServicePath.Columns.WebPathCode)
                                .IsEqualTo(Utility.sDbnull(gridExRow.Cells[SysWebServicePath.Columns.WebPathCode].Value, ""))
                                .Execute();

                        if (record > 0)
                        {
                            gridExRow.Delete();
                        }
                    }

                    grdList.UpdateData();
                    grdList.Refresh();

                    m_dtWebServicePath.AcceptChanges();
                    Utility.ShowMsg("Bạn xóa thông tin thành công", "thông báo");
                    ModifyCommand();

                }

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            getData();
        }
        private void cmdExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

