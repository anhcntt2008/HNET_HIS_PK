using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SubSonic;
using VNS.Libs;
using VNS.HIS.DAL;
using Janus.Windows.GridEX;

namespace VNS.HIS.UI.DANHMUC
{
    public partial class frm_themmoi_hoatchat : Form
    {
        #region "Declare Variable (Level private)"
        bool m_blnLoaded = false;
        public action em_Action = action.Insert;
        public GridEX grdList;
        private Query _QuerySurvey = DmucHoatchat.CreateQuery();
        public DataTable dthoatchat;
        #endregion

        #region "Contructor"
        public frm_themmoi_hoatchat()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            txtSurveyName.LostFocus+=new EventHandler(txtSurveyName_LostFocus);
            
        }
        #endregion
        private void txtSurveyName_LostFocus(object sender, System.EventArgs e)
        {
            txtSurveyName.Text = Utility.chuanhoachuoi(txtSurveyName.Text);
        }
        #region "Method Of Event Form"

        /// <summary>
        /// Form đóng khi nhấn nút
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        /// <summary>
        /// lưu lại thông tin 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdSave_Click(object sender, EventArgs e)
        {
            PerformAction();
        }
       /// <summary>
       /// Load thông tin khi load Form lên
       /// </summary>
       /// <param name="sender"></param>
       /// <param name="e"></param>
        private void frm_themmoi_hoatchat_Load(object sender, EventArgs e)
        {
            m_blnLoaded = true;
            if (em_Action == action.Update) GetData();
            MofifyCommand();
            
           
        }
       
        /// <summary>
        /// Phím tắt của Form khi dùng Phím tứt
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frm_themmoi_hoatchat_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) SendKeys.Send("{TAB}");
            if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if (e.Control && e.KeyCode == Keys.S) cmdSave.PerformClick();
            if (e.KeyCode == Keys.F5) ClearControl();
        }
        #endregion
        #region "Event Common Form"
       

        /// <summary>
        /// trạng thái khi bắt sự kiện thông tin Save thông tin
        /// </summary>
        private void PerformAction()
        {
            switch (em_Action)
            {
                case action.Insert:
                    if (!IsValidData()) return;
                    PerformActionInsert();
                    break;
                case action.Update:
                    if (!InValiUpdateData()) return;
                    PerformActionUpdate();
                    break;
            }

        }
        /// <summary>
        /// Kiểm tra thông tin khi Insert thông tin 
        /// </summary>
        /// <returns></returns>
        private bool IsValidData()
        {

            if (string.IsNullOrEmpty(txtSurveyCode.Text))
            {
                Utility.SetMsgError(errorProvider1, txtSurveyCode, "Bạn phải nhập mã hoạt chất");
                txtSurveyCode.Focus();
                return false;

            }
            if (string.IsNullOrEmpty(txtSurveyName.Text))
            {
                Utility.SetMsgError(errorProvider2, txtSurveyName, "Bạn phải nhập tên hoạt chất");
                txtSurveyName.Focus();
                return false;

            }
           
            SqlQuery q = new Select().From(DmucHoatchat.Schema)
               .Where(DmucHoatchat.Columns.TenHoatchat).IsEqualTo(txtSurveyName.Text);
            if (q.GetRecordCount() > 0)
            {
                Utility.ShowMsg("Đã tồn tại mã hoạt chất, Yêu cầu nhập lại");
                txtSurveyCode.Focus();
                return false;
            }
           
            return true;
        }
        /// <summary>
        /// kiểm tra thông tin khi Update thông tin 
        /// </summary>
        /// <returns></returns>
        private bool InValiUpdateData()
        {

            if (string.IsNullOrEmpty(txtSurveyCode.Text))
            {
                Utility.SetMsgError(errorProvider1, txtSurveyCode, "Bạn phải nhập mã hoạt chất");
                txtSurveyCode.Focus();
                return false;

            }
            if (string.IsNullOrEmpty(txtSurveyName.Text))
            {
                Utility.SetMsgError(errorProvider2, txtSurveyName, "Bạn phải nhập tên hoạt chất");
                txtSurveyName.Focus();
                return false;

            }
            return true;
        }
        private void PerformActionInsert()
        {
            DmucHoatchat.Insert(txtSurveyCode.Text, txtSurveyName.Text, Utility.Int32Dbnull(txtsoluong.Value),
                txtsDesc.Text, Utility.Int32Dbnull(txtIntOrder.Value), Utility.ByteDbnull(chktrangthai.Checked),
                globalVariables.SysDate, globalVariables.UserName, null, null);

            DataRow dr = dthoatchat.NewRow();
            dr[DmucHoatchat.Columns.IdHoatchat] = Utility.Int16Dbnull(_QuerySurvey.GetMax(DmucHoatchat.Columns.IdHoatchat), -1);
            dr[DmucHoatchat.Columns.MaHoatchat] = txtSurveyCode.Text;
            dr[DmucHoatchat.Columns.TenHoatchat] = Utility.sDbnull(txtSurveyName.Text, "");
            dr[DmucHoatchat.Columns.GhiChu] = Utility.sDbnull(txtsDesc.Text, "");
            dr[DmucHoatchat.Columns.SttHienthi] = Utility.Int32Dbnull(txtIntOrder.Text, "0");
            dr[DmucHoatchat.Columns.SoHoatchat] = Utility.Int32Dbnull(txtsoluong.Text, "0");
            dr[DmucHoatchat.Columns.NguoiTao] = Utility.sDbnull(globalVariables.UserName, "");
            dr[DmucHoatchat.Columns.NgayTao] = Utility.sDbnull(globalVariables.SysDate, "");
            dthoatchat.Rows.Add(dr);
            if (grdList != null) Utility.GotoNewRowJanus(grdList, DmucHoatchat.Columns.IdHoatchat, txtidhoatchat.Text);
            this.Close();
        }
        private void PerformActionUpdate()
        {
            new Update(DmucHoatchat.Schema).Set(DmucHoatchat.TenHoatchatColumn).EqualTo(txtSurveyName.Text)
                .Set(DmucHoatchat.SoHoatchatColumn).EqualTo(Utility.Int32Dbnull(txtsoluong.Value))
                .Set(DmucHoatchat.SttHienthiColumn).EqualTo(Utility.Int32Dbnull(txtIntOrder.Value))
                .Set(DmucHoatchat.MaHoatchatColumn).EqualTo(txtSurveyCode.Text.Trim())
                .Set(DmucHoatchat.GhiChuColumn).EqualTo(txtsDesc.Text)
                .Set(DmucHoatchat.Columns.NguoiSua).EqualTo(globalVariables.UserName)
                .Set(DmucHoatchat.Columns.NgaySua).EqualTo(globalVariables.SysDate)
                .Set(DmucHoatchat.Columns.TrangThai).EqualTo(chktrangthai.Checked)
                .Where(DmucHoatchat.IdHoatchatColumn).IsEqualTo(Utility.Int32Dbnull(txtidhoatchat.Text, -1)).Execute();


            DataRow[] dr = dthoatchat.Select(DmucHoatchat.Columns.IdHoatchat + "='" + Utility.Int32Dbnull(txtidhoatchat.Text, -1) + "'");
            if (dr.GetLength(0) > 0)
            {
                dr[0][DmucHoatchat.Columns.MaHoatchat] = txtSurveyCode.Text;
                dr[0][DmucHoatchat.Columns.TenHoatchat] = Utility.sDbnull(txtSurveyName.Text, "");
                dr[0][DmucHoatchat.Columns.SttHienthi] = Utility.Int32Dbnull(txtIntOrder.Value);
                dr[0][DmucHoatchat.Columns.SoHoatchat] = Utility.Int32Dbnull(txtsoluong.Value);
                dr[0][DmucHoatchat.Columns.GhiChu] = Utility.sDbnull(txtsDesc.Text, "");
                dr[0][DmucHoatchat.Columns.TrangThai] = Utility.Int32Dbnull(chktrangthai.Checked);
                dr[0][DmucHoatchat.Columns.NguoiSua] = Utility.sDbnull(globalVariables.UserName, "");
                dr[0][DmucHoatchat.Columns.NgaySua] = Utility.sDbnull(globalVariables.SysDate, "");

            }
            this.Close();

        }

        private void GetData()
        {
            DmucHoatchat objDiachinh = DmucHoatchat.FetchByID(Utility.sDbnull(txtidhoatchat.Text, ""));
            if (objDiachinh != null)
            {
                txtsDesc.Text = objDiachinh.GhiChu;
                txtSurveyCode.Text = objDiachinh.MaHoatchat;
                txtSurveyName.Text = objDiachinh.TenHoatchat;
                txtsoluong.Value = Utility.Int32Dbnull(objDiachinh.SoHoatchat, 0);
                txtIntOrder.Value = Utility.DecimaltoDbnull(objDiachinh.SttHienthi,0);
                chktrangthai.Checked = Utility.Byte2Bool(objDiachinh.TrangThai);
            }
        }
        
        private void MofifyCommand()
        {

            if (string.IsNullOrEmpty(txtSurveyCode.Text))
            {
                Utility.SetMsgError(errorProvider1, txtSurveyCode, "Bạn phải nhập mã hoạt chất");
                txtSurveyCode.Focus();


            }
            if (string.IsNullOrEmpty(txtSurveyName.Text))
            {
                Utility.SetMsgError(errorProvider2, txtSurveyName, "Bạn phải nhập tên hoạt chất");
                //txtDieaseCode.Focus();


            }
          
            if (em_Action == action.Insert)
            {
                    txtIntOrder.Value =
                        Utility.Int32Dbnull(
                            new Select(Aggregate.Max(DmucHoatchat.Columns.SttHienthi)).From(DmucHoatchat.Schema)
                                .ExecuteScalar()) + 1;
            }
        }
        #endregion

        private void cmdClear_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ClearControl();
        }
        void ClearControl()
        {
            foreach (Control control in grpControl.Controls)
            {
                if (control is Janus.Windows.GridEX.EditControls.EditBox)
                {
                    ((Janus.Windows.GridEX.EditControls.EditBox)(control)).Clear();
                }
                em_Action = action.Insert;
                txtSurveyCode.Focus();
            }
        }

      
       
    }
}
