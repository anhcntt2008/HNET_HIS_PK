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

namespace VNS.HIS.UI.Forms.NGOAITRU
{
    public partial class frm_thongtin_donngoai : Form
    {
        public int id_benhnhan = -1;
        public DataTable dtDonthuocngoai = new DataTable(); 
        public DataTable dtSaochep = new DataTable();
        public bool bChapnhan = false;
        public frm_thongtin_donngoai()
        {
            InitializeComponent(); 
            Utility.SetVisualStyle(this);
        }

        private void frm_thongtin_donngoai_Load(object sender, EventArgs e)
        {
            dtDonthuocngoai = SPs.KcbDonthuocngoaiLaythongtin(id_benhnhan, "").GetDataSet().Tables[0];
            Utility.SetDataSourceForDataGridEx_Basic(grdPresDetail, dtDonthuocngoai, true, true, "", ""); 
        }

        private void cmdSavePres_Click(object sender, EventArgs e)
        {
            try
            {
                bChapnhan = true;
                dtSaochep = dtDonthuocngoai.Clone();
                foreach (GridEXRow row in grdPresDetail.GetCheckedRows())
                {
                    DataRow drRow = dtSaochep.NewRow();
                    drRow["id"] = -1;
                    drRow["id_benhhan"] = Utility.sDbnull(row.Cells["id_benhhan"].Value);
                    drRow["ma_luotkham"] = Utility.sDbnull(row.Cells["ma_luotkham"].Value);
                    drRow["ten_thuoc"] = Utility.sDbnull(row.Cells["ten_thuoc"].Value);
                    drRow["hoat_chat"] = Utility.sDbnull(row.Cells["hoat_chat"].Value);
                    drRow["ham_luong"] = Utility.sDbnull(row.Cells["ham_luong"].Value);
                    drRow["so_luong"] = Utility.sDbnull(row.Cells["so_luong"].Value);
                    drRow["donvi_tinh"] = Utility.sDbnull(row.Cells["donvi_tinh"].Value);
                    drRow["soluong_dung"] = Utility.sDbnull(row.Cells["soluong_dung"].Value);
                    drRow["solan_dung"] = Utility.sDbnull(row.Cells["solan_dung"].Value);
                    drRow["cach_dung"] = Utility.sDbnull(row.Cells["cach_dung"].Value);
                    drRow["chi_dan"] = Utility.sDbnull(row.Cells["chi_dan"].Value);
                    drRow["stt_in"] = Utility.sDbnull(row.Cells["stt_in"].Value);
                    dtSaochep.Rows.Add(drRow);
                } 
                this.Close();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            


        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
