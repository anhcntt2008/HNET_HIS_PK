using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.HIS.UI.Forms.Dungchung.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
    public partial class Frm_Lichsu_kcb : Form
    {
        private int id_benhnhan = -1;
        private string ma_luotkham = "";
        public Frm_Lichsu_kcb( long _idbenhnhan)
        {
            InitializeComponent();
            id_benhnhan = Utility.Int32Dbnull(_idbenhnhan);
        }

        private void Frm_Lichsu_kcb_Load(object sender, EventArgs e)
        {
            Uc_lichsu_kcb ucLichsu = new Uc_lichsu_kcb(id_benhnhan) { Dock = DockStyle.Fill, Visible = true, };
            panel1.Controls.Add(ucLichsu);
        }
    }
}
