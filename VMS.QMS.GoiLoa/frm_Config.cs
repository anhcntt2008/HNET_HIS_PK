using System;
using System.Windows.Forms;
using VNS.Libs;
using VNS.Properties;

namespace VMS.QMS.GoiLoa
{
  
    public partial class frm_Config : Form
    {
       // public SetCauHinh SetCauHinhParameter;

        public frm_Config()
        {
            InitializeComponent();
            this.FormClosing += new FormClosingEventHandler(frm_CauHinh_FormClosing);
        }
        public QMSPrintProperties QmsPrintProperties;
        private void frm_Config_Load(object sender, EventArgs e)
        {
            grdProperties.SelectedObject = QmsPrintProperties;
        }

     
        private void frm_CauHinh_FormClosing(object sender, FormClosingEventArgs e)
        {

            PropertyLib.SaveProperty(QmsPrintProperties);
        }

        private void grdProperties_SelectedObjectsChanged(object sender, EventArgs e)
        {

        }
    }
}
