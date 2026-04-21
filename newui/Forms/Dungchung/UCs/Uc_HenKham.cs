using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
    public partial class Uc_HenKham : UserControl
    {
        public Uc_HenKham()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        private void Uc_HenKham_Load(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
    }
}
