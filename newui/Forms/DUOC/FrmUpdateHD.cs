using System;
using System.Transactions;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.DUOC
{
    public partial class FrmUpdateHD : Form
    {
        public FrmUpdateHD()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }
        public long IdPhieu = 0;
        public bool success = false;
        public DateTime ngayHoaDon = globalVariables.SysDate;
        public string soHoaDon = "";
        private void FrmUpdateHD_Load(object sender, EventArgs e)
        {
            lblThongtin.Text = string.Format("Bạn đang sửa thông tin của phiếu nhập kho có ID: {0}", IdPhieu);
            TPhieuNhapxuatthuoc objNhapxuatthuoc = TPhieuNhapxuatthuoc.FetchByID(IdPhieu);
            if (objNhapxuatthuoc != null)
            {
                dtNgayhoadon.Value = objNhapxuatthuoc.NgayHoadon;
                txtSoHoaDon.Text = Utility.sDbnull(objNhapxuatthuoc.SoHoadon,"");
                txtCo.Text = Utility.sDbnull(objNhapxuatthuoc.TkCo, "");
                txtNo.Text = Utility.sDbnull(objNhapxuatthuoc.TkNo, "");
                txtLyDoNhap._Text = Utility.sDbnull(objNhapxuatthuoc.MotaThem, "");
                txtSoCTkemtheo.Text = Utility.sDbnull(objNhapxuatthuoc.SoChungtuKemtheo, "");
                txthopdongso.Text = Utility.sDbnull(objNhapxuatthuoc.HopdongSo, "");
                dtngayhopdong.Value = objNhapxuatthuoc.NgayHopdong != null ? Convert.ToDateTime(objNhapxuatthuoc.NgayHopdong) : globalVariables.SysDate;
                chkByDate.Checked = objNhapxuatthuoc.NgayHopdong != null;
            }
        }

        private void cmdCopy_Click(object sender, EventArgs e)
        {
            dtNgayhoadon2.Value = dtNgayhoadon.Value;
            txtSoHoaDon2.Text = txtSoHoaDon.Text;
            txtCo2.Text = txtCo.Text;
            txtNo2.Text = txtNo.Text;
            txtLyDoNhap2._Text = txtLyDoNhap.Text;
            txtSoCTkemtheo2.Text = txtSoCTkemtheo.Text;
            txthopdongso2._Text = txthopdongso.Text;
            dtngayhopdong2.Value = dtngayhopdong.Value;
            chkByDate2.Checked = chkByDate.Checked;
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool Ivalidata()
        {
            return true;
        }
        private void cmdupdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.Coquyen("quyen_suathongtin_hoadonnhap"))
                {
                    if (!Ivalidata()) return;
                    if (
                        Utility.AcceptQuestion(
                            string.Format("Bạn có chắc chắn muốn sửa thông tin của phiếu {0} không?", IdPhieu),
                            "Question", true))
                    {
                        using (var Scope = new TransactionScope())
                        {
                            using (var dbScope = new SharedDbConnectionScope())
                            {
                                new Update(TPhieuNhapxuatthuoc.Schema)
                                    .Set(TPhieuNhapxuatthuoc.Columns.SoHoadon).EqualTo(txtSoHoaDon2.Text)
                                    .Set(TPhieuNhapxuatthuoc.Columns.NgayHoadon).EqualTo(dtNgayhoadon2.Value)
                                    .Set(TPhieuNhapxuatthuoc.Columns.TkCo).EqualTo(txtCo2.Text)
                                    .Set(TPhieuNhapxuatthuoc.Columns.TkNo).EqualTo(txtNo2.Text)
                                    .Set(TPhieuNhapxuatthuoc.Columns.MotaThem).EqualTo(txtLyDoNhap2.Text)
                                    .Set(TPhieuNhapxuatthuoc.Columns.SoChungtuKemtheo).EqualTo(txtSoCTkemtheo2.Text)
                                    .Set(TPhieuNhapxuatthuoc.Columns.HopdongSo).EqualTo(txthopdongso2.Text)
                                    .Set(TPhieuNhapxuatthuoc.Columns.NgayHopdong).EqualTo(dtNgayhoadon2.Value)
                                    .Where(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(IdPhieu).Execute();
                                new Update(TBiendongThuoc.Schema)
                                    .Set(TBiendongThuoc.Columns.SoHoadon).EqualTo(txtSoHoaDon2.Text)
                                    .Set(TBiendongThuoc.Columns.NgayHoadon).EqualTo(dtNgayhoadon2.Value)
                                    .Set(TBiendongThuoc.Columns.MotaThem).EqualTo(txtLyDoNhap2.Text)
                                    .Set(TBiendongThuoc.Columns.SoChungtuKemtheo).EqualTo(txtSoCTkemtheo2.Text)
                                    .Where(TBiendongThuoc.Columns.IdPhieu)
                                    .IsEqualTo(IdPhieu)
                                    .And(TBiendongThuoc.Columns.MaLoaiphieu)
                                    .IsEqualTo(1)
                                    .Execute();
                            }
                            Scope.Complete();
                            success = true;
                        }
                        
                    }
                }
                else
                {
                    Utility.ShowMsg("Bạn chưa được phân quyền sửa thông tin phiếu nhập kho!");
                }
                
               

            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ ex.Message);
            }
        }
        private void FrmUpdateHD_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if(e.Control && e.KeyCode == Keys.S) cmdupdate.PerformClick();
            if (e.KeyCode == Keys.Enter) SendKeys.Send("{TAB}");
        }

        private void chkhopdong2_CheckedChanged(object sender, EventArgs e)
        {
            if (chkByDate.Checked) dtngayhopdong.Enabled = true;
            else dtngayhopdong.Enabled = false;
        }
    }
}
