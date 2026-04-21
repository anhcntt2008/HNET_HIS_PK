using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.HIS.UI.Forms.Dungchung.UCs;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
    public partial class frmChisoSinhton : Form
    {
        public KcbLuotkham ObjLuotkham;
        public int idKham = -1;
        public int idPhieuDtri = -1;
        public string loaidieutri = "0";
        public action _menAction = action.Update; 

        public frmChisoSinhton()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
          
        }

        private void frmChisoSinhton_Load(object sender, EventArgs e)
        {
            //UcChucnangsong ucLichsu = new UcChucnangsong(ObjLuotkham) { Dock = DockStyle.Fill, Visible = true, };
            //ucLichsu._idKham = idKham;
            //ucLichsu._idPhieudieutri = idPhieuDtri;
            //uiTabPage1.Controls.Clear();
            //uiTabPage1.Controls.Add(ucLichsu);
            UcChucnangsong objForm = new UcChucnangsong(ObjLuotkham);  

            //objForm.TopLevel = false;
            panel1.Controls.Add(objForm);
            //objForm.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            objForm.Dock = DockStyle.Fill;
            objForm.m_enAction = _menAction;
            objForm._idKham = idKham;
            objForm._idPhieudieutri = idPhieuDtri;
            objForm.loaidieutri = loaidieutri;
            objForm.Show();
        }
    }
}
