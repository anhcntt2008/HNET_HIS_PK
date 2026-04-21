using Janus.Windows.GridEX;
using SubSonic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.DANHMUC
{
    public partial class frm_DanhMucThietBiYTe : Form
    {
        private DataTable m_dtData = new DataTable();
        private int v_id = -1;
        public frm_DanhMucThietBiYTe()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        private void cmdThemMoi_Click(object sender, EventArgs e)
        {
            frm_themmoi_thiebiyte frm = new frm_themmoi_thiebiyte();
            frm.txtID.Text = "-1";
            frm.emAction = action.Insert;
            frm.grdlist = grdlist;
            frm.pDatadanhmucthietbi = m_dtData;
            frm.ShowDialog();
            ModifyCommand();
        }

        private void cmdSua_Click(object sender, EventArgs e)
        {
            if (grdlist.CurrentRow != null && grdlist.CurrentRow.RowType == RowType.Record)
            {
                frm_themmoi_thiebiyte frm = new frm_themmoi_thiebiyte();              
                frm.txtID.Text = grdlist.GetValue(DmucThietBiYTe.Columns.Id).ToString();
                frm.emAction = action.Update;
                frm.grdlist = grdlist;
                frm.pDatadanhmucthietbi = m_dtData;
                if (grdlist.CurrentRow != null)
                    frm.drpDatadanhmucthietbi = Utility.FetchOnebyCondition(m_dtData, "ID =" + v_id);
                frm.ShowDialog();
            }

            ModifyCommand();
        }

        private void cmdXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdlist.CurrentRow != null)
                {
                    SqlQuery q = new Select().From(DmucThietBiYTe.Schema).Where(DmucThietBiYTe.Columns.Id).IsEqualTo(v_id);
                    if (q.GetRecordCount() > 0)
                    {
                        if (grdlist.CurrentRow != null)
                        {
                            if (Utility.AcceptQuestion("Bạn có muốn xoá bản ghi đang chọn không", "Thông báo", true))
                            {
                                new Delete().From(DmucThietBiYTe.Schema)
                                    .Where(DmucThietBiYTe.Columns.Id).IsEqualTo(v_id).Execute();
                                m_dtData.Select("ID=" + v_id)[0].Delete();
                                m_dtData.AcceptChanges();

                            }
                        }
                    }
                }
            
            }
            catch (Exception)
            {

                ModifyCommand();
            }
        }

        private void frm_DanhMucThietBiYTe_Load(object sender, EventArgs e)
        {
           
            Search();
            ModifyCommand();
        }

        private void cmdTimKiem_Click(object sender, EventArgs e)
        {
            Search();
            ModifyCommand();
        }
        void Search()
        {
            try
            {
                SqlQuery sqlQuery = new Select().From(DmucThietBiYTe.Schema);
                m_dtData = sqlQuery.ExecuteDataSet().Tables[0];               
                Utility.SetDataSourceForDataGridEx(grdlist, m_dtData, true, true, "", "", true);
                GridEXColumn gridExColumn = grdlist.RootTable.Columns[DmucThietBiYTe.Columns.Stt];
                ModifyCommand();
            }
            catch (Exception)
            {

              
            }

        }
        void ModifyCommand()
        {
            try
            {
               if( m_dtData.Rows.Count > 0)
                {
                    cmdSua.Enabled = grdlist.RowCount > 0;
                    cmdXoa.Enabled = grdlist.RowCount > 0 ;
                }
                
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }

        }

        private void grdlist_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (grdlist.CurrentRow != null)
                {
                    v_id = Utility.Int32Dbnull(grdlist.CurrentRow.Cells["ID"].Value, -1);
                    ModifyCommand();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
    }
}
