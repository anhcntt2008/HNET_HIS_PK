using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VMS.API.Binding.Class;

namespace VMS_Test
{
    public partial class Frm_Test_Duoc : Form
    {
        PharmacyBus _pharmacy = new PharmacyBus();
        public Frm_Test_Duoc()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string eMessge = "";
            //_pharmacy.lienthong_phieunhap(textBox1.Text, ref eMessge);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string eMessge = "";
            //_pharmacy.lienthong_xoaphieunhap(textBox1.Text, ref eMessge);
        }

        private void button3_Click(object sender, EventArgs e)
        {
           //string a = _pharmacy.GetToken();
        }
    }
}
