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

namespace VMS.HIS.KSK.Forms
{
    public partial class Frm_DanhMucSoLo : Form
    {
        public Frm_DanhMucSoLo()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        DataTable dtdmucsolo = new DataTable();
        private void cmdNew_Click(object sender, EventArgs e)
        {
            var frm = new Frm_ThemMoi_solo();
            frm.txtId.Text = @"-1";
            frm.MEnAction = action.Insert;
            frm.dt = dtdmucsolo;
            frm.ShowDialog();
        }

        private void cmdEdit_Click(object sender, EventArgs e)
        {
            var frm = new Frm_ThemMoi_solo();
            frm.txtId.Text = Utility.sDbnull(grdkhachhang.GetValue(KskDanhmucSolo.Columns.Id), -1);
            frm.MEnAction = action.Update;
            frm.dt = dtdmucsolo;
            frm.ShowDialog();
        }

        private void cmdThoat_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            
            foreach (GridEXRow row in grdkhachhang.GetCheckedRows())
            {
                int idkhachhang = Utility.Int32Dbnull(row.Cells[KskDanhmucSolo.Columns.Id].Value);
                new Delete().From(KskDanhmucSolo.Schema)
                    .Where(KskDanhmucSolo.Columns.Id)
                    .IsEqualTo(idkhachhang)
                    .Execute();
                row.Delete();
            }
        }

        private void Frm_DanhMucSoLo_Load(object sender, EventArgs e)
        {
            try
            {
                dtdmucsolo = new Select().From(KskDanhmucSolo.Schema).ExecuteDataSet().Tables[0];
                Utility.SetDataSourceForDataGridEx(grdkhachhang, dtdmucsolo, true, true, "", "");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        private void Frm_DanhMucSoLo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N) cmdNew.PerformClick();
            if (e.Control && e.KeyCode == Keys.E) cmdEdit.PerformClick();
            if (e.Control && e.KeyCode == Keys.D) cmdDelete.PerformClick();
            if ( e.KeyCode == Keys.Escape) cmdThoat.PerformClick();
            if (e.KeyCode == Keys.F5)
            {
                dtdmucsolo = new Select().From(KskDanhmucSolo.Schema).ExecuteDataSet().Tables[0];
                Utility.SetDataSourceForDataGridEx(grdkhachhang, dtdmucsolo, true, true, "", "");
            }
        }
    }
}
