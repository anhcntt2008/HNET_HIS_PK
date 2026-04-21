using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.CanLamSang
{
    public partial class frm_Add_DynamicValues : Form
    {
        public action em_Action = action.Insert;
        public int Id = -1;
        public GridEX grdList;
        private Query _querySurvey = DynamicValue.CreateQuery();
        public DataTable dtDynamicValue;
        private string _kieu = "";
        public frm_Add_DynamicValues(string kieu)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            txtNoiDung.Visible = globalVariables.IsAdmin;
            webBrowser1.Url = new Uri(Application.StartupPath + @"\editor\ckeditor.html"); 
            //timer1.Start();
            _kieu = kieu;
            if (_kieu == "HTML")
            {
                tabcontenthtml.TabVisible = true;
                tabcontentrtf.TabVisible = false;
            }
            else if (_kieu == "RTF")
            {
                tabcontentrtf.TabVisible = true;
                tabcontenthtml.TabVisible = false;
            }
            else
            {
                tabcontenthtml.TabVisible = true;
                tabcontentrtf.TabVisible = true;
            }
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
        private bool IsValidData()
        {

            if (string.IsNullOrEmpty(txtmaketqua.Text))
            {
                Utility.ShowMsg("Bạn phải nhập mã kết quả","Cảnh báo", MessageBoxIcon.Warning);
                txtmaketqua.Focus();
                return false;

            }
            if (string.IsNullOrEmpty(txttenketqua.Text))
            {
                Utility.ShowMsg("Bạn phải nhập tên kết quả", "Cảnh báo", MessageBoxIcon.Warning);
                txttenketqua.Focus();
                return false;

            }
            if (em_Action == action.Insert)
            {
                SqlQuery sqlQuery = new Select().From(DynamicValue.Schema).Where(DynamicValue.Columns.Ma).IsEqualTo(txtmaketqua.Text.Trim());
                if (sqlQuery.GetRecordCount() > 0)
                {
                    Utility.ShowMsg("Đã tồn tại mã kết quả tương ứng với mã này.\n Mời bạn sửa mã khác", "Cảnh báo", MessageBoxIcon.Warning);
                    txtmaketqua.Focus();
                    return false;
                }
            }
            return true;
        }
        private void GetData()
        {
            DynamicValue dynamicValue = DynamicValue.FetchByID(Utility.sDbnull(txtid.Text, ""));
            if (dynamicValue != null)
            {
                txtmaketqua.Text = dynamicValue.Ma;
                txttenketqua.Text = dynamicValue.Giatri;
                txtmauketqua._Text = dynamicValue.MaDoc;
                chktrangthai.Checked = Utility.Byte2Bool(dynamicValue.TrangThai);
                rtf.Rtf = dynamicValue.Rtf;
                txtketluan.Text = dynamicValue.KetLuan;
                txtNoiDung.Text = dynamicValue.Html;
                timer1.Start();
            }
        }
        
        private void frm_Add_DynamicValues_Load(object sender, EventArgs e)
        {
            try
            {
                txtketluan.Init();
                if (em_Action == action.Update)
                {
                    txtmaketqua.Enabled = false; 
                    GetData();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            foreach (Control control in grpControl.Controls)
            {
                if (control is Janus.Windows.GridEX.EditControls.EditBox)
                {
                    ((Janus.Windows.GridEX.EditControls.EditBox)(control)).Clear();
                }
                em_Action = action.Insert;
                txtmaketqua.Focus();
                txtmaketqua.Enabled = true;
            }

        }

        private void PerformActionInsert()
        {
            string html = webBrowser1.Document.InvokeScript("getValue").ToString();
            DynamicValue.Insert(txtmaketqua.Text.Trim(), txttenketqua.Text.Trim(), rtf.Rtf, -1, -1,
                txtmauketqua.Text.Trim(), Utility.ByteDbnull(chktrangthai.Checked), globalVariables.UserName, html,
                txtketluan.Text.Trim());

            DataRow dr = dtDynamicValue.NewRow();
            dr[DynamicValue.Columns.Id] = Utility.Int16Dbnull(_querySurvey.GetMax(DynamicValue.Columns.Id), -1);
            dr[DynamicValue.Columns.Ma] = txtmaketqua.Text;
            dr[DynamicValue.Columns.Giatri] = Utility.sDbnull(txttenketqua.Text.Trim(), "");
            dr[DynamicValue.Columns.MaDoc] = Utility.sDbnull(txtmauketqua.Text.Trim(), ""); 
            dr[DynamicValue.Columns.Rtf] = Utility.sDbnull(rtf.Rtf, ""); 
            dr[DynamicValue.Columns.TrangThai] = Utility.ByteDbnull(chktrangthai.Checked);
            dr[DynamicValue.Columns.KetLuan] = Utility.sDbnull(txtketluan.Text.Trim());
            dtDynamicValue.Rows.Add(dr);
            if (grdList != null) Utility.GotoNewRowJanus(grdList, DynamicValue.Columns.Id, txtid.Text);
            this.Close();
        }
        private void PerformActionUpdate()
        {
            string html = webBrowser1.Document.InvokeScript("getValue").ToString();
            new Update(DynamicValue.Schema).Set(DynamicValue.MaColumn).EqualTo(txtmaketqua.Text.Trim())
                .Set(DynamicValue.GiatriColumn).EqualTo(Utility.sDbnull(txttenketqua.Text.Trim()))
                .Set(DynamicValue.MaDocColumn).EqualTo(Utility.sDbnull(txtmauketqua.Text.Trim()))
                .Set(DynamicValue.RtfColumn).EqualTo(rtf.Rtf) 
                .Set(DynamicValue.Columns.TrangThai).EqualTo(chktrangthai.Checked)
                .Set(DynamicValue.Columns.Html).EqualTo(html)
                .Set(DynamicValue.Columns.KetLuan).EqualTo(Utility.sDbnull(txtketluan.Text.Trim()))
                .Where(DynamicValue.IdColumn).IsEqualTo(Utility.Int32Dbnull(txtid.Text, -1)).Execute();
            DataRow[] dr = dtDynamicValue.Select(DynamicValue.Columns.Id + "='" + Utility.Int32Dbnull(txtid.Text, -1) + "'");
            if (dr.GetLength(0) > 0)
            {
                dr[0][DynamicValue.Columns.Ma] = txtmaketqua.Text.Trim();
                dr[0][DynamicValue.Columns.Giatri] = Utility.sDbnull(txttenketqua.Text.Trim(), "");
                dr[0][DynamicValue.Columns.MaDoc] = Utility.sDbnull(txtmauketqua.Text.Trim(), "");
                dr[0][DynamicValue.Columns.Rtf] = Utility.sDbnull(rtf.Text, "");
                dr[0][DynamicValue.Columns.Html] = Utility.sDbnull(html, "");
                dr[0][DynamicValue.Columns.TrangThai] = Utility.Int32Dbnull(chktrangthai.Checked);
                dr[0][DynamicValue.Columns.KetLuan] = Utility.sDbnull(txtketluan.Text.Trim());
            }
            this.Close();
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                switch (em_Action)
                {
                    case action.Insert:
                        if (!IsValidData()) return;
                        PerformActionInsert();
                        break;
                    case action.Update:
                        if (!IsValidData()) return;
                        PerformActionUpdate();
                        break;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
          
        }

        private void txtNoiDung_TextChanged(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void uiTab1_SelectedTabChanged(object sender, Janus.Windows.UI.Tab.TabEventArgs e)
        {
            if (uiTab1.SelectedTab == tabcontenthtml)
                webBrowser1.Visible = true;
            else webBrowser1.Visible = false;
        }
    }
}
