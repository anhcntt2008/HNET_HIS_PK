using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
    public partial class frmCapnhapGia : Form
    {
        public string maDoituong = "DV";
        public int tutuc = 0;
        public bool b_Cancel = false;
        public decimal dongia = 0;
        public decimal phuthu = 0;
        public frmCapnhapGia()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        private void cmdsave_Click(object sender, EventArgs e)
        {
            dongia = Utility.DecimaltoDbnull(txtdongiamoi.Text);
            phuthu = Utility.DecimaltoDbnull(txtphuthumoi.Text);
            b_Cancel = true;
            this.Close();
        }

        private void frmCapnhapGia_Load(object sender, EventArgs e)
        {

        }
    }
}
