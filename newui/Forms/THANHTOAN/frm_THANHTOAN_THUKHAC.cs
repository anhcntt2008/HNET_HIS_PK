using System;
using System.Data;
using System.Windows.Forms;
//using VMS.HIS.BHYT.Class;
using VNS.Libs;
using VNS.HIS.DAL;
using VNS.HIS.Classes;
using VNS.HIS.BusRule.Classes;
using SubSonic;
using VNS.HIS.UI.DANHMUC;

namespace VNS.HIS.UI.Forms.THANHTOAN
{
    public partial class frm_THANHTOAN_THUKHAC : Form
    {
        
        public bool m_blnCancel = true;
        public KcbLuotkham objLuotkham;
        public string ten_benhnhan = ""; 
        public int _kieuThanhtoan  = 0 ; //0: ngoai tru, 1 : noi tru
        KCB_THANHTOAN_THUKHAC _THANHTOAN = new KCB_THANHTOAN_THUKHAC();
        private DataTable m_dtPayment;
        int idthukhac = -1;
        public frm_THANHTOAN_THUKHAC()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            dtPaymentDate.Value = globalVariables.SysDate;
            txtlydothu._OnShowData += txtlydothu__OnShowData;
        }

        private void txtlydothu__OnShowData()
        {
            var _DMUC_DCHUNG = new DMUC_DCHUNG(txtlydothu.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtlydothu.myCode;
                txtlydothu.Init();
                txtlydothu.SetCode(oldCode);
                txtlydothu.Focus();
            }
        }
        private KcbThanhtoanThukhac TaophieuThanhtoan()
        {
            KcbThanhtoanThukhac objPayment = new KcbThanhtoanThukhac();
            objPayment.IdThukhac = -1;
            objPayment.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham, "");
            objPayment.IdBenhnhan = Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1);
            objPayment.NgayThanhtoan = dtPaymentDate.Value;
            objPayment.IdNhanvienThanhtoan = globalVariables.gv_intIDNhanvien;
            objPayment.Trangthai = 0;
            objPayment.Sotien = Utility.DecimaltoDbnull(txtTongChiPhi.Text);
            objPayment.Lydothu = txtlydothu.Text;
            objPayment.NgayTao = globalVariables.SysDate;
            objPayment.NguoiTao = globalVariables.UserName;
            objPayment.TienNguyengia = 0;// Utility.DecimaltoDbnull(txtNguyengia.Text);
            objPayment.TienBhytTt = 0;//Utility.DecimaltoDbnull(txtBHYT.Text);
            objPayment.TienBenhvienHotro = 0;// Utility.DecimaltoDbnull(txtBVhotro.Text);
            return objPayment;
        }
        private void LaydanhsachLichsuthanhtoan(KcbLuotkham objLuotkham)
        {
            try
            {
                m_dtPayment = null;
                m_dtPayment = _THANHTOAN.LaythongtinCacLanthanhtoan(objLuotkham.MaLuotkham,  Utility.Int32Dbnull(objLuotkham.IdBenhnhan), -1);
            }
            catch (Exception exception)
            {
                Utility.CatchException("Lỗi khi lấy thông tin lịch sử thanh toán của bệnh nhân", exception);
                // throw;
            }
        }
        private void cmdThutien_Click(object sender, EventArgs e)
        {
              if (objLuotkham != null)
              {
                   idthukhac = -1;
                  string errMsg = "";
                 ActionResult actionResult = _THANHTOAN.Thanhtoanthukhac(TaophieuThanhtoan(), objLuotkham, ref idthukhac, ref errMsg);                 
                  switch (actionResult)
                  {
                      case ActionResult.Success:
                          LaydanhsachLichsuthanhtoan(objLuotkham);
                          Utility.SetDataSourceForDataGridEx(grdDanhSach, m_dtPayment, false, true, "1=1" , "");
                          Utility.GotoNewRowJanus(grdDanhSach, KcbThanhtoanThukhac.Columns.IdThukhac, idthukhac.ToString());
                          if (idthukhac <= 0)
                          {
                              grdDanhSach.MoveFirst();
                          }                       
                          break;
                      case ActionResult.Error:
                          Utility.ShowMsg("Lỗi trong quá trình thanh toán", "Thông báo lỗi", MessageBoxIcon.Error);
                          break;
                      case ActionResult.Cancel:
                          Utility.ShowMsg(errMsg);
                          break;
                  }
              }
        }

  

        private void grdDanhSach_ColumnButtonClick(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
              if (e.Column.Key == "cmdInPhieu")
            {
                InPhieu();
            }
            if (e.Column.Key == "cmdHuyPhieu")
            {
                HuyThanhtoan();
            }
        }
        private void InPhieu()
        {
            idthukhac = Utility.Int32Dbnull(grdDanhSach.CurrentRow.Cells[KcbThanhtoanThukhac.Columns.IdThukhac].Value, -1);
            byte trangthai = Utility.ByteDbnull(grdDanhSach.CurrentRow.Cells[KcbThanhtoanThukhac.Columns.Trangthai].Value, 0);
            new INPHIEU_THANHTOAN_NGOAITRU().In_phieuthukhac(idthukhac, trangthai);
        }
        string lydo_huy = "";
        private void HuyThanhtoan()
        {
            try
            {
                lydo_huy = "";
                idthukhac = -1;
                if (!Utility.isValidGrid(grdDanhSach)) return;
                if (grdDanhSach.CurrentRow != null)
                {
                    byte trangthai = Utility.ByteDbnull(grdDanhSach.CurrentRow.Cells[KcbThanhtoanThukhac.Columns.Trangthai].Value, 0);
                    if (trangthai == 1)
                    {
                        Utility.ShowMsg("Phiếu thu dđã ở trạng thái hủy, không thể hủy lại", "Thông báo", MessageBoxIcon.None);
                        return;
                    }

                    if (Utility.AcceptQuestion("Bạn có muốn hủy thông tin phiếu thu không", "Thông báo", true))
                    {
                        idthukhac = Utility.Int32Dbnull(grdDanhSach.CurrentRow.Cells[KcbThanhtoanThukhac.Columns.IdThukhac].Value, -1);
                        lydo_huy = Utility.sDbnull(grdDanhSach.CurrentRow.Cells[KcbThanhtoanThukhac.Columns.Lydohuy].Value, "");
                        KcbThanhtoanThukhac objPayment = KcbThanhtoanThukhac.FetchByID(idthukhac);

                        if (objPayment != null)
                        {
                            //Kiểm tra nhập lý do hủy

                            //if (lydo_huy.Length <= 0)
                            //{
                            //    Utility.ShowMsg(
                            //        "Yêu cầu nhập lý do hủy");
                            //    return;
                            //}
                            objPayment.Lydohuy = lydo_huy;
                            objPayment.NgayHuy = globalVariables.SysDate;
                            objPayment.NguoiHuy = globalVariables.UserName;
                            ActionResult actionResult = _THANHTOAN.Huythukhac(objPayment);
                            switch (actionResult)
                            {
                                case ActionResult.Success:
                                    Utility.ShowMsg("Hủy phiếu thu thành công", "Thông báo", MessageBoxIcon.None);
                                    LaydanhsachLichsuthanhtoan(objLuotkham);
                                    Utility.SetDataSourceForDataGridEx(grdDanhSach, m_dtPayment, false, true, "1=1", "");
                                    break;
                                case ActionResult.ExistedRecord:
                                    break;
                                case ActionResult.Error:
                                    Utility.ShowMsg("Lỗi trong quá trình hủy thông tin thanh toán", "Thông báo",
                                        MessageBoxIcon.Error);
                                    break;
                                case ActionResult.UNKNOW:
                                    Utility.ShowMsg("Lỗi không xác định", "Thông báo", MessageBoxIcon.Error);
                                    break;
                                case ActionResult.Cancel:
                                    break;
                            }
                        }
                    }
                 
                    }
                }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
            finally
            {
                GC.Collect();
            }

        }

        private void frm_THANHTOAN_THUKHAC_Load(object sender, EventArgs e)
        {
            txtlydothu.Init();
            txtnhanvien.Text = globalVariables.gv_strTenNhanvien;
            LaydanhsachLichsuthanhtoan(objLuotkham);
            Utility.SetDataSourceForDataGridEx(grdDanhSach, m_dtPayment, false, true, "1=1", "");
            txtlydothu.Focus();
        }
        decimal sotienthu = 0;
        private void txtNguyengia_TextChanged(object sender, EventArgs e)
        {
            //sotienthu = Utility.DecimaltoDbnull(txtNguyengia.Text, 0) - Utility.DecimaltoDbnull(txtBHYT.Text, 0) - Utility.DecimaltoDbnull(txtBVhotro.Text, 0);
            //txtTongChiPhi.Text = Utility.sDbnull(sotienthu);
        }

        private void txtBHYT_TextChanged(object sender, EventArgs e)
        {
            //sotienthu = Utility.DecimaltoDbnull(txtNguyengia.Text, 0) - Utility.DecimaltoDbnull(txtBHYT.Text, 0) - Utility.DecimaltoDbnull(txtBVhotro.Text, 0);
            //txtTongChiPhi.Text = Utility.sDbnull(sotienthu);
        }

        private void txtBVhotro_TextChanged(object sender, EventArgs e)
        {
            //sotienthu = Utility.DecimaltoDbnull(txtNguyengia.Text, 0) - Utility.DecimaltoDbnull(txtBHYT.Text, 0) - Utility.DecimaltoDbnull(txtBVhotro.Text, 0);
            //txtTongChiPhi.Text = Utility.sDbnull(sotienthu);
        }

        private void txtTongChiPhi_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtTongChiPhi_Leave(object sender, EventArgs e)
        {
            //sotienthu = Utility.DecimaltoDbnull(txtNguyengia.Text, 0) - Utility.DecimaltoDbnull(txtBHYT.Text, 0) - Utility.DecimaltoDbnull(txtBVhotro.Text, 0);
            //if (sotienthu != Utility.DecimaltoDbnull(txtTongChiPhi.Text))
            //{
            //    Utility.ShowMsg("Số tiền phải thu (4) != (1) - (2) - (3) ", "Thông báo", MessageBoxIcon.Warning);
            //}
        }

        private void txtlydothu__OnEnterMe()
        {
            if(Utility.sDbnull(txtlydothu.Text) != "")
            {
                DmucChung dmucChung = new Select().From(DmucChung.Schema).Where(DmucChung.Columns.Ma).IsEqualTo(Utility.sDbnull(txtlydothu.MyCode, ""))
                    .And(DmucChung.Columns.Loai).IsEqualTo(Utility.sDbnull(txtlydothu.LOAI_DANHMUC, "")).ExecuteSingle<DmucChung>(); 
                if(dmucChung != null)
                {
                    bool isValid = decimal.TryParse(dmucChung.MotaThem, out decimal soTien);
                    if (isValid)
                    {
                        //txtTongChiPhi.Text = dmucChung.MotaThem;
                        txtTongChiPhi.Text = string.Format("{0:N0}", dmucChung.MotaThem);
                    }    
                      
                } 
                    
            }    
        }

        private void cmdThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
