using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
    public partial class frmDanhSachKiemKe : Form
    {
        private string loai = "";
        public frmDanhSachKiemKe(string kiemke)
        {
            InitializeComponent();
            loai = kiemke;
            Utility.SetVisualStyle(this);
        }

        public int IdKho = -1;
        private void cmdClear_Click(object sender, EventArgs e)
        {
            rtbkiemke.Clear();
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            if (rtbkiemke.TextLength > 0)
            {
                TThanhphanKiemke objThanhphanKiemke =
               new Select().From(TThanhphanKiemke.Schema).Where(TThanhphanKiemke.Columns.Mota).IsEqualTo(loai).ExecuteSingle<TThanhphanKiemke>();
                if (objThanhphanKiemke != null)
                {
                    new Update(TThanhphanKiemke.Schema).Set(TThanhphanKiemke.Columns.ThanhPhan).EqualTo(rtbkiemke.Rtf).Where(TThanhphanKiemke.Columns.Mota).IsEqualTo(loai).Execute();
                }
                else
                {
                    objThanhphanKiemke = new TThanhphanKiemke();
                    objThanhphanKiemke.ThanhPhan = rtbkiemke.Rtf;
                    objThanhphanKiemke.IdKho = IdKho;
                    objThanhphanKiemke.Mota = loai.Trim();
                    objThanhphanKiemke.IsNew = true;
                    objThanhphanKiemke.Save();
                }
                Utility.ShowMsg("Cập nhật thành công ban kiểm kê");
            }
            else
            {
                Utility.ShowMsg("Thành phần kiểm kê không được trống");
            }

        }

        private int w = 720;
        private void frmDanhSachKiemKe_Load(object sender, EventArgs e)
        {
            w = this.Width;
            TThanhphanKiemke objThanhphanKiemke =
               new Select().From(TThanhphanKiemke.Schema).Where(TThanhphanKiemke.Columns.Mota).IsEqualTo(loai).ExecuteSingle<TThanhphanKiemke>();
            if (objThanhphanKiemke != null)
            {
                rtbkiemke.Rtf = objThanhphanKiemke.ThanhPhan;
            }
        }

        private void chkPortrait_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPortrait.Checked) Width = 842;
            else Width = w;
        }
    }
}
