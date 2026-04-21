using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.CanLamSang
{
    public partial class frm_test_ckeditor : Form
    {
        public frm_test_ckeditor()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            webBrowser1.Url = new Uri(@"D:\Personal\SEAM.HIS\Running" + @"\editor\ckeditor.html");
            webBrowser1.Document.InvokeScript("setValue", new[] { "1" });
        }
    }
}
