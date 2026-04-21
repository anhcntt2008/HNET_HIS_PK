using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VMS.HIS.BHYT
{
    public partial class FrmListError : Form
    {
        public FrmListError()
        {
            InitializeComponent();
        }

        public DataTable dtError;
        private void FrmListError_Load(object sender, EventArgs e)
        {
            grdList.DataSource = dtError;
            if (!grdList.GetRows().Any())
            {
                lblMessga.Text = @"Không có lỗi trong danh sách!";
            }
            else
            {
                lblMessga.Text = string.Format("Có {0} lỗi trong danh sách!", grdList.GetDataRows().Count());
            }
        }

        private void cmdTimKiem_Click(object sender, EventArgs e)
        {
            string name_excel = "DanhSachLoi";
            if (grdList.RowCount <= 0)
            {
                MessageBox.Show(@"Không có lỗi!", @"Thông Báo");
                grdList.Focus();
                return;
            }
            saveFileDialog1.Filter = @"Excel File(*.xls)|*.xls";
            saveFileDialog1.FileName = string.Format("{0}.xls", name_excel);
            //saveFileDialog1.ShowDialog();
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string sPath = saveFileDialog1.FileName;
                FileStream fs = new FileStream(sPath, FileMode.Create);
                fs.CanWrite.CompareTo(true);
                fs.CanRead.CompareTo(true);
                gridEXExporter1.Export(fs);
                fs.Dispose();
            }
            saveFileDialog1.Dispose();
            saveFileDialog1.Reset();
        }
    }
}
