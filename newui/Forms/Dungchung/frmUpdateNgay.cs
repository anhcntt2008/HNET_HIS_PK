using System;
using System.Data;
using System.Transactions;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
    public partial class frmUpdateNgay : Form
    {
        private readonly string ma_lk = "";
        public int id_kham = -1;

        public frmUpdateNgay(string maLankham)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            ma_lk = maLankham;
        }

        private void frmUpdateNgay_Load(object sender, EventArgs e)
        {
            cmdUpdate.Focus();
            DataTable dt = SPs.KcbGetthongtinNgaykham(ma_lk).GetDataSet().Tables[0];
            if (dt.Rows.Count > 0)
            {
                txtidbenhnhan.Text = Utility.sDbnull(dt.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan], "-1");
                txtHoTen.Text = Utility.sDbnull(dt.Rows[0][KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
                txtNamSinh.Text = Utility.sDbnull(dt.Rows[0][KcbDanhsachBenhnhan.Columns.NamSinh], "");
                txtDiaChi.Text = Utility.sDbnull(dt.Rows[0][KcbDanhsachBenhnhan.Columns.DiaChi], "");
                cboPatientSex.SelectedIndex = Utility.GetSelectedIndex(cboPatientSex,
                    Utility.sDbnull(dt.Rows[0][KcbDanhsachBenhnhan.Columns.IdGioitinh]));
                txtDoiTuong.Text = Utility.sDbnull(dt.Rows[0][DmucDoituongkcb.Columns.TenDoituongKcb], "");
                txtNgoaitru.Text = Utility.sDbnull(dt.Rows[0][KcbLuotkham.Columns.Noitru], "");
                txtSoDT.Text = Utility.sDbnull(dt.Rows[0][KcbDanhsachBenhnhan.Columns.DienThoai], "");
                txtmathe.Text = Utility.sDbnull(dt.Rows[0][KcbLuotkham.Columns.MatheBhyt], "");
                txtnoidongtruso.Text = Utility.sDbnull(dt.Rows[0][KcbLuotkham.Columns.NoiDongtrusoKcbbd], "");
                txtnoidkkcb.Text = Utility.sDbnull(dt.Rows[0][KcbLuotkham.Columns.MaKcbbd], "");


                if (id_kham > 0)
                {
                    KcbDonthuoc objDonthuoc =
                        new Select().From(KcbDonthuoc.Schema)
                            .Where(KcbDonthuoc.Columns.IdKham)
                            .IsEqualTo(id_kham)
                            .ExecuteSingle<KcbDonthuoc>();
                    if (objDonthuoc != null)
                    {
                        dtpNgayKeDon.Value = Convert.ToDateTime(objDonthuoc.NgayKedon);
                    }
                    else
                    {
                        dtpNgayKeDon.IsNullDate = true;
                        lblngaykedon.Text = @"Chưa kê đơn";
                    }
                }

                if (dt.Rows[0][KcbLuotkham.Columns.NgayTiepdon] == null)
                {
                    dtpNgayTiepDon.IsNullDate = true;
                    lblngaytiepdon.Text = @"Chưa tiếp đón";
                }
               
                else
                {
                    dtpNgayTiepDon.Value = Convert.ToDateTime(dt.Rows[0][KcbLuotkham.Columns.NgayTiepdon]);
                }

               
                if (dt.Rows[0][KcbLuotkham.Columns.NgayThanhtoan].ToString() == "")
                {
                    dtpNgayTToan.IsNullDate = true;
                    lblngayttoan.Text = @"Chưa thanh toán";
                }
                else
                {
                    dtpNgayTToan.Value = Convert.ToDateTime(dt.Rows[0][KcbLuotkham.Columns.NgayThanhtoan]);
                }

                if (dt.Rows[0][KcbDangkyKcb.Columns.NgayKham] == null)
                {
                    dtpngaykham.IsNullDate = true;
                    lblngaykham.Text = @"Chưa khám";
                }
                else
                {
                    dtpngaykham.Value = Convert.ToDateTime(dt.Rows[0][KcbDangkyKcb.Columns.NgayKham]);
                }
                if (dt.Rows[0][KcbDangkyKcb.Columns.NgayKethuckham] == null)
                {
                    dtpngayketthuc.IsNullDate = true;
                    lblngayketthuckham.Text = @"Chưa kết thúc";
                }
                else
                {
                    dtpngayketthuc.Value = Convert.ToDateTime(dt.Rows[0][KcbDangkyKcb.Columns.NgayKethuckham]);
                }
                Text = txtHoTen.Text + "-" + txtNamSinh.Text;
            }
            else
            {
                Utility.ShowMsg("Không thể load được thông tin bệnh nhân");
                Close();
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool IsvaliUpdate()
        {
            if (dtpNgayTToan.Value < dtpNgayTiepDon.Value)
            {
                Utility.ShowMsg("Thời gian thanh toán không thể nhỏ hơn thời gian tiếp đón!");
                return false;
            }
            if (dtpNgayTToan.Value < dtpNgayKeDon.Value && txtNgoaitru.Text.Trim() == @"Nội trú")
            {
                Utility.ShowMsg("Thời gian thanh toán không thể nhỏ hơn  thời gian ra viện!");
                return false;
            }
            //if (dtpNgayTToan.Value < dtpNgayNhapVien.Value && txtNgoaitru.Text.Trim() == @"Nội trú")
            //{
            //    Utility.ShowMsg("Thời gian thanh toán không thể nhỏ hơn  thời gian nhập viện!");
            //    return false;
            //}

            //if (dtpNgayNhapVien.Value < dtpNgayTiepDon.Value && txtNgoaitru.Text.Trim() == @"Nội trú")
            //{
            //    Utility.ShowMsg("Thời gian nhập viện không thể nhỏ hơn  thời gian tiếp đón!");
            //    return false;
            //}

            //if (dtpNgayKeDon.Value < dtpNgayNhapVien.Value && txtNgoaitru.Text.Trim() == @"Nội trú")
            //{
            //    {
            //        Utility.ShowMsg("Thời gian nhập viện không thể nhỏ hơn  thời gian ra viện!");
            //        return false;
            //    }
            //}
            return true;
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsvaliUpdate()) return;
                using (var scope = new TransactionScope())
                {
                    using (var sh = new SharedDbConnectionScope())
                    {
                       
                        new Update(KcbLuotkham.Schema).Set(KcbLuotkham.Columns.NgayTiepdon)
                            .EqualTo(dtpNgayTiepDon.Value)
                            .Set(KcbLuotkham.Columns.NgayKedon).EqualTo(dtpNgayKeDon.Value)
                            .Set(KcbLuotkham.Columns.NgayThanhtoan).EqualTo(dtpNgayTToan.Value)
                            .Set(KcbLuotkham.Columns.NguoiSua).EqualTo(globalVariables.UserName)
                            .Set(KcbLuotkham.Columns.NgaySua).EqualTo(globalVariables.SysDate)
                            .Set(KcbLuotkham.Columns.IpMaysua).EqualTo(globalVariables.gv_strIPAddress)
                            .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(ma_lk).Execute();

                        new Update(KcbDangkyKcb.Schema)
                            .Set(KcbDangkyKcb.Columns.NgayKham).EqualTo(dtpngaykham.Value)  
                            .Set(KcbDangkyKcb.Columns.NgayKethuckham).EqualTo(dtpngayketthuc.Value)
                            .Where(KcbDangkyKcb.Columns.MaLuotkham)
                            .IsEqualTo(ma_lk)
                            .And(KcbDangkyKcb.Columns.IdKham)
                            .IsEqualTo(id_kham)
                            .Execute();

                        //new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.NgayTao).EqualTo(dtpNgayKeDon.Value)
                        //    .Set(KcbPhieuDct.Columns.NgaySua).EqualTo(globalVariables.SysDate)
                        //    .Set(KcbPhieuDct.Columns.NguoiSua).EqualTo(globalVariables.UserName)
                        //    .Set(KcbPhieuDct.Columns.IpMaysua).EqualTo(globalVariables.gv_strIPAddress)
                        //    .Where(KcbPhieuDct.Columns.MaLuotkham)
                        //    .IsEqualTo(ma_lk)
                        //    .Execute();

                        new Update(KcbThanhtoan.Schema).Set(KcbThanhtoan.Columns.NgayThanhtoan)
                            .EqualTo(dtpNgayTToan.Value)
                            //.Set(KcbThanhtoan.Columns.NguoiSua).EqualTo(globalVariables.UserName)
                            //.Set(KcbThanhtoan.Columns.NgaySua).EqualTo(globalVariables.SysDate)
                            .Set(KcbThanhtoan.Columns.IpMaysua).EqualTo(globalVariables.gv_strIPAddress)
                            .Where(KcbThanhtoan.Columns.MaLuotkham)
                            .IsEqualTo(ma_lk)
                            .Execute();

                        new Update(KcbDonthuoc.Schema).Set(KcbDonthuoc.Columns.NgayKedon).EqualTo(dtpNgayKeDon.Value)
                            .Set(KcbDonthuoc.Columns.NguoiSua).EqualTo(globalVariables.UserName)
                            .Set(KcbDonthuoc.Columns.NgaySua).EqualTo(globalVariables.SysDate)
                            .Set(KcbDonthuoc.Columns.IpMaysua).EqualTo(globalVariables.gv_strIPAddress)
                            .Where(KcbDonthuoc.Columns.MaLuotkham).IsEqualTo(ma_lk)
                            .And(KcbDonthuoc.Columns.IdKham).IsEqualTo(id_kham)
                            .Execute();
                        THU_VIEN_CHUNG.Log(Name, globalVariables.UserName,
                                            string.Format("Thực hiện update thông tin bệnh nhân: {0} ", ma_lk), action.Update, "");
                        Utility.ShowMsg("Update thông tin thành công");
                    }
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        private void frmUpdateNgay_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
            if (e.Control && e.KeyCode == Keys.S) cmdUpdate.PerformClick();
        }
    }
}