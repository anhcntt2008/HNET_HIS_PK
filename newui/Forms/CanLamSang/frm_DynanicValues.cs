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
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.CanLamSang
{
    public partial class frm_DynanicValues : Form
    {
        public string kieu = "ALL"; // html; rtf; all
        public frm_DynanicValues()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            txtNoiDung.Visible = globalVariables.IsAdmin;
            webBrowser1.Url = new Uri(Application.StartupPath + @"\editor\ckeditor.html");
         
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNoiDung.Text)) ClickData();

        }
        private void ClickData()
        {
            if (webBrowser1.Document != null) webBrowser1.Document.InvokeScript("setValue", new[] { txtNoiDung.Text });
            timer1.Stop();
        }
        private void cmdNew_Click(object sender, EventArgs e)
        {
            frm_Add_DynamicValues frm = new frm_Add_DynamicValues(kieu);
            frm.grdList = grdDynamicValue;
            frm.dtDynamicValue = _dtDynamicValue;
            frm.em_Action = action.Insert;
            frm.ShowDialog();
            ModifyCommand();
        }
        private void ModifyCommand()
        {
            bool _enabled = Utility.isValidGrid(grdDynamicValue);
            cmdEdit.Enabled = _enabled;
            cmdDelete.Enabled = _enabled;
        }
        private void frm_DynanicValues_Load(object sender, EventArgs e)
        {
            if (kieu == "HTML")
            {
                tabcontenthtml.TabVisible = true;
                tabcontentrtf.TabVisible = false;
            }
            else if (kieu == "RTF")
            {
                tabcontentrtf.TabVisible = true;
                tabcontenthtml.TabVisible = false;
            }
            else
            {
                tabcontenthtml.TabVisible = true;
                tabcontentrtf.TabVisible = true;
            }
            _dtDynamicValue = new Select().From(DynamicValue.Schema).ExecuteDataSet().Tables[0];
            Utility.SetDataSourceForDataGridEx(grdDynamicValue, _dtDynamicValue, true, true, "1=1", DynamicValue.Columns.Id);
        }

        private void frm_DynanicValues_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) SendKeys.Send("{TAB}");
            if (e.KeyCode == Keys.Escape) toolStripButton1.PerformClick();

            if (e.Control && e.KeyCode == Keys.N) cmdNew.PerformClick();
            if (e.Control && e.KeyCode == Keys.E) cmdEdit.PerformClick();
            if (e.Control && e.KeyCode == Keys.D) cmdDelete.PerformClick();
        }
        DataTable _dtDynamicValue = new DataTable();
        private void cmdRefresh_Click(object sender, EventArgs e)
        {
            Utility.WaitNow(this);
            _dtDynamicValue = new Select().From(DynamicValue.Schema).ExecuteDataSet().Tables[0];
            Utility.SetDataSourceForDataGridEx(grdDynamicValue, _dtDynamicValue, true, true, "1=1", DynamicValue.Columns.Id);
            Utility.DefaultNow(this);
        }

        private void cmdEdit_Click(object sender, EventArgs e)
        {
            frm_Add_DynamicValues frm = new frm_Add_DynamicValues(kieu);
            frm.em_Action = action.Update;
            frm.dtDynamicValue = _dtDynamicValue;
            frm.grdList = grdDynamicValue;
            frm.txtid.Text = Utility.sDbnull(grdDynamicValue.CurrentRow.Cells[DynamicValue.Columns.Id].Value, "");
            frm.ShowDialog();
            ModifyCommand();
        }

        private void grdDynamicValue_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                int id = Utility.Int32Dbnull(grdDynamicValue.CurrentRow.Cells[DynamicValue.Columns.Id].Value, -1);
                if (id > 0)
                {
                    DynamicValue obj = DynamicValue.FetchByID(id);
                    if (obj != null)
                    {
                        rtf.Rtf = obj.Rtf;
                        txtNoiDung.Text = obj.Html;
                    }
                    else
                    {
                        rtf.Rtf = "";
                        txtNoiDung.Text = "";
                    }
                }
                else
                {
                    rtf.Rtf = "";
                    txtNoiDung.Text = "";
                }
               

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            finally
            {
                 ModifyCommand();
            }
         
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin đang chọn hay không", "Thông báo", true))
            {
                int record = new Delete().From(DynamicValue.Schema)
                    .Where(DynamicValue.Columns.Id).IsEqualTo(Utility.Int32Dbnull(grdDynamicValue.CurrentRow.Cells[DynamicValue.Columns.Id].Value, "")).Execute();

                if (record > 0)
                {
                    DataRow[] arrDr = _dtDynamicValue.Select(DynamicValue.Columns.Id + "='" + Utility.Int32Dbnull(grdDynamicValue.CurrentRow.Cells[DynamicValue.Columns.Id].Value, "") + "'");
                    if (arrDr.Length > 0) _dtDynamicValue.Rows.Remove(arrDr[0]);
                    grdDynamicValue.Refresh();
                    Utility.ShowMsg("Bạn xóa thông tin đang chọn thành công", "Thông báo");
                }
                else
                {
                    Utility.ShowMsg("Có lỗi trong khi xóa thông tin hoạt chất", "Thông báo");
                }
            }
            ModifyCommand();
        }

        private void txtNoiDung_TextChanged(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            this.Close();
            GC.Collect();
        }

        private void tabcontent_SelectedTabChanged(object sender, Janus.Windows.UI.Tab.TabEventArgs e)
        {
            if (tabcontent.SelectedTab == tabcontenthtml)
                webBrowser1.Visible = true;
            else webBrowser1.Visible = false;
        }
    }
}
