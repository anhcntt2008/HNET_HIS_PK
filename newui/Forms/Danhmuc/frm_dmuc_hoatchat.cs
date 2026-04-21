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
using VNS.Libs;
using VNS.HIS.DAL;

namespace VNS.HIS.UI.DANHMUC
{
    public partial class frm_dmuc_hoatchat : Form
    {
        public frm_dmuc_hoatchat()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            this.KeyPreview = true;
            grdSurveys.SelectionChanged+=new EventHandler(grdSurveys_SelectionChanged);
            grdSurveys.FilterApplied+=new EventHandler(grdSurveys_FilterApplied);
            cmdRefresh.Click += new EventHandler(cmdRefresh_Click);
        }
        DataTable _dtHoatchat = new DataTable();
        void cmdRefresh_Click(object sender, EventArgs e)
        {
            Utility.WaitNow(this);
             _dtHoatchat = new Select().OrderAsc(DmucHoatchat.Columns.SttHienthi).From(DmucHoatchat.Schema).ExecuteDataSet().Tables[0];
            Utility.SetDataSourceForDataGridEx(grdSurveys, _dtHoatchat, true, true, "1=1", DmucHoatchat.Columns.SttHienthi);
            Utility.DefaultNow(this);
        }
        private void frm_dmuc_hoatchat_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) SendKeys.Send("{TAB}");
            if (e.KeyCode == Keys.Escape) toolStripButton1.PerformClick();
            
            if (e.Control && e.KeyCode == Keys.N) cmdNew.PerformClick();
            if (e.Control && e.KeyCode == Keys.E) cmdEdit.PerformClick();
            if (e.Control && e.KeyCode == Keys.D) cmdDelete.PerformClick();
            if (e.KeyCode == Keys.F4) cmdPrint.PerformClick();
        }

        private void frm_dmuc_hoatchat_Load(object sender, EventArgs e)
        {
            _dtHoatchat = new Select().OrderAsc(DmucHoatchat.Columns.SttHienthi).From(DmucHoatchat.Schema).ExecuteDataSet().Tables[0];
            Utility.SetDataSourceForDataGridEx(grdSurveys, _dtHoatchat, true, true, "1=1", DmucHoatchat.Columns.SttHienthi);
        }
       
        
        /// <summary>
        /// trạng thái của nút
        /// </summary>
        private void ModifyCommand()
        {
            bool _enabled = Utility.isValidGrid(grdSurveys);
            cmdEdit.Enabled = _enabled;
            cmdDelete.Enabled = _enabled;
            cmdPrint.Enabled = _enabled;
        }

        //private int v_Survey_code =-1;
        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (!IsValidData())return;
            if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin đang chọn hay không", "Thông báo", true))
            {
                int record = new Delete().From(DmucHoatchat.Schema)
                    .Where(DmucHoatchat.Columns.IdHoatchat).IsEqualTo(Utility.Int32Dbnull(grdSurveys.CurrentRow.Cells[DmucHoatchat.Columns.IdHoatchat ].Value, "")).Execute();

                if (record > 0)
                {
                    //grdSurveys.CurrentRow.Delete();
                    //grdSurveys.UpdateData();
                    //grdSurveys.Refresh();
                    DataRow[] arrDr = _dtHoatchat.Select(DmucHoatchat.Columns.IdHoatchat + "='" +  Utility.Int32Dbnull(grdSurveys.CurrentRow.Cells[DmucHoatchat.Columns.IdHoatchat ].Value, "") + "'");
                    if (arrDr.Length > 0) _dtHoatchat.Rows.Remove(arrDr[0]);
                    grdSurveys.Refresh();
                    Utility.ShowMsg("Bạn xóa thông tin hoạt chất đang chọn thành công", "Thông báo");
                }
                else
                {
                    Utility.ShowMsg("Có lỗi trong khi xóa thông tin hoạt chất", "Thông báo");
                }
            }
            ModifyCommand();
        }
        private bool  IsValidData()
        {
           int  vSurveyCode = Utility.Int32Dbnull(grdSurveys.GetValue(DmucHoatchat.Columns.IdHoatchat),"");
            SqlQuery sqlQuery = new Select().From(DmucThuoc.Schema)
                .Where(DmucThuoc.Columns.IdHoatchat).IsEqualTo(vSurveyCode);
            if(sqlQuery.GetRecordCount()>0)
            {
                Utility.ShowMsg("Hoạt chất đã được sử dụng trong bảng danh mục thuốc. Bạn không thể xóa","Thông báo");
                grdSurveys.Focus();
                return false;
            }
            return true;
        }
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdNew_Click(object sender, EventArgs e)
        {
            frm_themmoi_hoatchat frm = new frm_themmoi_hoatchat();
            frm.grdList = grdSurveys;
            frm.dthoatchat = _dtHoatchat;
            frm.em_Action = action.Insert;
            frm.ShowDialog();
            ModifyCommand();
        }

        private void cmdEdit_Click(object sender, EventArgs e)
        {
            frm_themmoi_hoatchat frm = new frm_themmoi_hoatchat();
            frm.em_Action = action.Update;
            frm.dthoatchat = _dtHoatchat;
            frm.grdList = grdSurveys;
            frm.txtidhoatchat.Text =  Utility.sDbnull(grdSurveys.CurrentRow.Cells[DmucHoatchat.Columns.IdHoatchat].Value, "");
            frm.ShowDialog();
            ModifyCommand();
        }

        private void grdSurveys_SelectionChanged(object sender, EventArgs e)
        {
            ModifyCommand();
            //if(grdSurveys.CurrentRow!=null)
            //{
            //    v_Survey_code = Utility.Int32Dbnull(grdSurveys.CurrentRow.Cells[DmucHoatchat.Columns.IdHoatchat ].Value, "");
            //}
        }
       
        /// <summary>
        /// trạng thái của nút khi lọc dữ liệu trên lưới
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdSurveys_FilterApplied(object sender, EventArgs e)
        {
            ModifyCommand();
        }

        private void cmdPrint_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void grdSurveys_UpdatingCell(object sender, UpdatingCellEventArgs e)
        {
            //GridEXRow currentRow = grdSurveys.CurrentRow;
            if (e.Column.Key == "so_hoatchat")
            {
                int id_hoatchat = Utility.Int32Dbnull(grdSurveys.CurrentRow.Cells[DmucHoatchat.Columns.IdHoatchat].Value, -1);
                if (id_hoatchat > 0)
                {
                    new Update(DmucHoatchat.Schema).Set(DmucHoatchat.Columns.SoHoatchat)
                        .EqualTo(e.Value)
                        .Where(DmucHoatchat.Columns.IdHoatchat)
                        .IsEqualTo(id_hoatchat)
                        .Execute();
                }
            }
        }
    }
}
