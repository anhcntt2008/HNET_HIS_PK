using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.Libs;
using VNS.HIS.DAL;
using SubSonic;
using CrystalDecisions.CrystalReports.Engine;
using Microsoft.VisualBasic;
using VNS.Properties;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UI.Forms.Cauhinh;
namespace VNS.HIS.UI.THUOC
{
    public partial class frm_PhieuKhoaKe : Form
    {
     
        private bool _bHasloaded = false;
        private DataTable _mDtDataNhapKho=new DataTable();
        private DataTable _mDtDataPhieuChiTiet = new DataTable();
       
        public string KIEU_THUOC_VT = "THUOC";
        public frm_PhieuKhoaKe(string kieuThuocVt)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            this.KIEU_THUOC_VT = kieuThuocVt;
            dtFromdate.Value = globalVariables.SysDate.AddMonths(-1);
            dtToDate.Value = globalVariables.SysDate;
            this.KeyDown+=new KeyEventHandler(frm_PhieuCapphatThuocTonghop_KeyDown);
            grdList.ApplyingFilter+=new CancelEventHandler(grdList_ApplyingFilter);
            grdList.SelectionChanged+=new EventHandler(grdList_SelectionChanged);
            CauHinh();
        }
        /// <summary>
        /// hàm thực hiện việc phím tắt của form hiện tại
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frm_PhieuCapphatThuocTonghop_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.N && e.Control) cmdThemPhieuNhap.PerformClick();
            if (e.KeyCode == Keys.U && e.Control) cmdUpdatePhieuNhap.PerformClick();
            if (e.KeyCode == Keys.D && e.Control) cmdXoaPhieuNhap.PerformClick();
            if (e.KeyCode == Keys.F4) cmdInPhieuNhapKho.PerformClick();
            if (e.KeyCode == Keys.F3) cmdSearch.PerformClick();
            if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
        }
        /// <summary>
        /// hàm thực hiện việc tim kiem thong tin 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdSearch_Click(object sender, EventArgs e)
        {
            TIMKIEM_THONGTIN();

        }
        /// <summary>
        /// HÀM THỰC HIỆN TÌM KIẾM THÔNG TIN 
        /// </summary>
        private void TIMKIEM_THONGTIN()
        {
            
            int trangThai = -1;
            if (radDaNhap.Checked) trangThai = 1;
            if (radChuaNhapKho.Checked) trangThai = 0;
            string MaKho = "-1";
           
            _mDtDataNhapKho =  new THUOC_NHAPKHO().Laydanhsachphieunhapkho(chkByDate.Checked ? dtFromdate.Value.ToString("dd/MM/yyyy") :"01/01/1900",
                                             chkByDate.Checked ? dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900",-1, Utility.Int32Dbnull(cboKhoaLinh.SelectedValue, -1), 
                                             Utility.sDbnull("-1"),
                                             Utility.sDbnull(cboKhoxuat.SelectedValue, "-1"), Utility.Int32Dbnull(cboNhanVien.SelectedValue, -1),
                                             -1, "ALL", Utility.sDbnull(txtSoPhieu.Text), trangThai, (int)LoaiPhieu.PhieuXuatSuDung, MaKho,2, KIEU_THUOC_VT);

            Utility.SetDataSourceForDataGridEx_Basic(grdList, _mDtDataNhapKho, true, true, "1=1", "");
            if (!Utility.isValidGrid(grdList)) if (_mDtDataPhieuChiTiet != null) _mDtDataPhieuChiTiet.Clear();
            //Utility.SetGridEXSortKey(grdList, TPhieuNhapxuatthuoc.Columns.IdPhieu,
            //                        Janus.Windows.GridEX.SortOrder.Ascending);
            ModifyCommand();
        }
        private void ModifyCommand()
        {
            cmdThemPhieuNhap.Enabled = true;
            if (grdList.RowCount <= 0 || grdList.CurrentRow == null || grdList.CurrentRow.RowType != RowType.Record)
            {
                cmdUpdatePhieuNhap.Enabled = false;
                cmdXoaPhieuNhap.Enabled = false;
                cmdNhapKho.Enabled = false;
                cmdHuychuyenkho.Enabled = false;
                cmdInPhieuNhapKho.Enabled = false;
            }
            else
            {
                cmdInPhieuNhapKho.Enabled = true;
                int trangThai = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.TrangThai), 0);
                cmdXoaPhieuNhap.Enabled = trangThai == 0;
                cmdUpdatePhieuNhap.Enabled = cmdXoaPhieuNhap.Enabled;
                cmdNhapKho.Enabled = trangThai == 0;
                cmdHuychuyenkho.Enabled = !cmdNhapKho.Enabled;
            }
        }
        /// <summary>
        /// hàm thực hiện việc thoát form hiện tại
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        /// <summary>
        /// trạng thái của khi chọn toàn bọ hoặc bỏ ngày tháng
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chkByDate_CheckedChanged(object sender, EventArgs e)
        {
            dtToDate.Enabled = dtFromdate.Enabled = chkByDate.Checked;
        }
        private bool IsValid4UpdateDelete()
        {
            int idPhieu = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
            SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuoc.Schema)
                .Where(TPhieuNhapxuatthuoc.Columns.TrangThai).IsEqualTo(1)
                .And(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(idPhieu);
            if (sqlQuery.GetRecordCount() > 0)
            {
                Utility.ShowMsg("Phiếu đang chọn đã được xác nhận cấp phát cho khoa, Bạn không thể sửa hoặc xóa thông tin", "Thông báo", MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        /// <summary>
        /// hàm thực hiện xóa thông tin của hiếu nhập chi tiết
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdXoaPhieuNhap_Click(object sender, EventArgs e)
        {
            int idPhieu = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
            if (!IsValid4UpdateDelete()) return;
            if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn xóa thông tin phiếu cấp phát với mã phiếu {0} hay không?", idPhieu), "Thông báo", true))
            {
                ActionResult actionResult = new THUOC_NHAPKHO().XoaPhieuNhapKho(idPhieu);
                switch (actionResult)
                {
                    case ActionResult.Success: 
                        grdList.CurrentRow.Delete();
                        new Delete().From(TblKedonthuocTempt.Schema)
                            .Where(TblKedonthuocTempt.Columns.IdDonthuoc)
                            .IsEqualTo(idPhieu)
                            .And(TblKedonthuocTempt.Columns.LoaiPhieu)
                            .IsEqualTo(LoaiPhieu.PhieuXuatSuDung)
                            .Execute();
                        grdList.UpdateData();
                        _mDtDataNhapKho.AcceptChanges();
                        Utility.ShowMsg("Bạn xóa thông tin phiếu cấp phát thành công", "Thông báo", MessageBoxIcon.Information);
                        break;
                    case ActionResult.Error:
                        break;
                }

            }
            ModifyCommand();
        }

        private void frm_PhieuCapphatThuocTonghop_Load(object sender, EventArgs e)
        {
            try
            {
                cmdConfig.Visible = globalVariables.IsAdmin;
                InitData();
                TIMKIEM_THONGTIN();
                ModifyCommand();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
          
        }
        private DataTable _mDtKhoXuat,_mKhoaLinh =new DataTable();
        /// <summary>
        /// hàm thực hiện việc khởi tạo thông tin của Form
        /// </summary>
        private void InitData()
        {
            _mKhoaLinh = THU_VIEN_CHUNG.LaydanhmuckhoaPhong("ALL", -1);
            if (KIEU_THUOC_VT == "THUOC")
            {
                _mDtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE_NOITRU();
            }
            else
            {
                _mDtKhoXuat = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
            }
            DataBinding.BindDataCombobox(cboKhoxuat, _mDtKhoXuat,
                                      TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho,
                                      "---Kho xuất---",true);
            DataBinding.BindDataCombobox(cboKhoaLinh, _mKhoaLinh,
                                     DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong,
                                     "---Khoa lĩnh---",true);
            _bHasloaded = true;
        }

        /// <summary>
        /// hà thực hiện việc in phiêu xuat kho
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdInPhieuNhapKho_Click(object sender, EventArgs e)
        {
            int idPhieuNhap = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
            TPhieuNhapxuatthuoc objPhieuNhap = TPhieuNhapxuatthuoc.FetchByID(idPhieuNhap);
            if (objPhieuNhap != null)
            {
                if (Utility.Byte2Bool(objPhieuNhap.DuTru))
                    Baocao.thuoc_phieuin_nhapxuat.InphieuDutru(idPhieuNhap, "PHIẾU DỰ TRÙ", globalVariables.SysDate);
                else
                {
                    if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_INPHIEUXUATKHO _2LIEN", "0", false) == "1")
                        Baocao.thuoc_phieuin_nhapxuat.InphieuXuatkho_2lien(idPhieuNhap, "PHIẾU XUẤT THUỐC SỬ DỤNG", globalVariables.SysDate);
                    else
                        Baocao.thuoc_phieuin_nhapxuat.InphieuXuatkho(idPhieuNhap, "PHIẾU XUẤT THUỐC SỬ DỤNG", globalVariables.SysDate);
                }
            }

           
           
        }
        /// <summary>
        /// hàm thực hiện việc cho phép chuyển thông tin xác nhận vào kho
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdNhapKho_Click(object sender, EventArgs e)
        {
            try
            {
                cmdNhapKho.Enabled = false;
                if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xác nhận phiếu cấp phát thuốc-khoa đang chọn hay không?", "Thông báo", true))
                {
                    string errMsg = "";
                    int idPhieu = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
                    TPhieuNhapxuatthuoc objTPhieuNhapxuatthuoc = TPhieuNhapxuatthuoc.FetchByID(idPhieu);
                    if (objTPhieuNhapxuatthuoc != null)
                    {
                        DateTime ngayxacnhan = globalVariables.SysDate;
                        if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_HIENTHI_NGAYXACNHAN", "0", false) == "1")
                        {
                            var chonngayXacnhan = new frm_ChonngayXacnhan();
                            chonngayXacnhan.pdt_InputDate = objTPhieuNhapxuatthuoc.NgayHoadon;
                            chonngayXacnhan.ShowDialog();
                            if (chonngayXacnhan.b_Cancel)
                                return;
                            else
                                ngayxacnhan = chonngayXacnhan.pdt_InputDate;
                        }
                        ActionResult actionResult = new CapphatThuocKhoa().XacNhanPhieuCapphatThuocSuDung(objTPhieuNhapxuatthuoc, ngayxacnhan, ref errMsg);
                        switch (actionResult)
                        {
                            case ActionResult.Success:
                                Utility.SetMsg(uiStatusBar2.Panels["MSG"], "Đã xác nhận phiếu cấp phát thuốc-khoa thành công", false);
                                grdList.CurrentRow.BeginEdit();
                                grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
                                grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = ngayxacnhan;
                                grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = globalVariables.UserName;
                                grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
                                grdList.CurrentRow.EndEdit();
                                break;
                            case ActionResult.Exceed:
                                Utility.ShowMsg("Không có thuốc trong kho xuất nên không thể xác nhận phiếu xuất\n" + errMsg);
                                break;
                            case ActionResult.NotEnoughDrugInStock:
                                Utility.ShowMsg("Thuốc trong kho xuất không còn đủ số lượng nên không thể xác nhận phiếu xuất\n" + errMsg);
                                break;
                            case ActionResult.Error:
                                Utility.ShowMsg("Lỗi: " + errMsg);
                                break;
                        }
                    }
                }
            }
            catch (Exception ex )
            {
                Utility.ShowMsg(ex.Message);
            }
            finally
            {
                cmdNhapKho.Enabled = true;
                ModifyCommand();
            }
           
        }

        /// <summary>
        /// hàm thực hiện việc cho phép lọc thông tin trên lưới
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
        {
            ModifyCommand();
        }
       /// <summary>
       /// hàm thực hiện việc di chuyển thông tin của trên lưới
       /// </summary>
       /// <param name="sender"></param>
       /// <param name="e"></param>
        private void grdList_SelectionChanged(object sender, EventArgs e)
        {
            if (grdList.CurrentRow != null && grdList.CurrentRow.RowType == RowType.Record)
            {
                int idPhieu = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
                _mDtDataPhieuChiTiet = new THUOC_NHAPKHO().LaythongtinChitietPhieunhapKho(idPhieu);
                Utility.SetDataSourceForDataGridEx_Basic(grdPhieuNhapChiTiet, _mDtDataPhieuChiTiet, true, true, "1=1", "");
            }
            else
            {
                grdPhieuNhapChiTiet.DataSource = null;
            }
            ModifyCommand();
        }
        /// <summary>
        /// hàm thực hiện việc thêm phiếu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
        {
            try
            {
                var frm = new frm_themmoi_phieukhoake();
                frm.m_enAction = action.Insert;
                frm.p_mDataPhieuNhapKho = _mDtDataNhapKho;
                frm.KIEU_THUOC_VT = KIEU_THUOC_VT;
                frm.grdList = grdList;
                frm.txtIDPhieuNhapKho.Text = "-1";
                frm.ShowDialog();
                if (frm.b_Cancel)
                {
                    grdList_SelectionChanged(grdList, new EventArgs());
                }
            }
            catch (Exception exception)
            {
                 Utility.ShowMsg(exception.ToString());
            }
            finally
            {
                ModifyCommand();
            }
        }
        /// <summary>
        /// hàm thực hiện việc cho phép thông tin của phiếu cấp phát
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdUpdatePhieuNhap_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValid4UpdateDelete()) return;
                int idPhieu = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
                var frm = new frm_themmoi_phieukhoake();
                frm.m_enAction = action.Update;
                frm.KIEU_THUOC_VT = KIEU_THUOC_VT;
                frm.grdList = grdList;
                frm.p_mDataPhieuNhapKho = _mDtDataNhapKho;
                frm.txtIDPhieuNhapKho.Text = Utility.sDbnull(idPhieu);
                frm.ShowDialog();
                if (frm.b_Cancel)
                {
                    grdList_SelectionChanged(grdList, new EventArgs());
                }
            }
            catch (Exception exception)
            {
                 Utility.ShowMsg(exception.ToString());
            }
            finally
            {
                ModifyCommand();
            }
        }

        private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
            {
                cmdSearch.PerformClick();
            }
        }
        private void cmdHuychuyenkho_Click(object sender, EventArgs e)
        {
            try
            {
                cmdHuychuyenkho.Enabled = false;
                Utility.SetMsg(uiStatusBar2.Panels["MSG"], "", false);
                if (Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy xác nhận phiếu cấp phát thuốc-khoa đang chọn hay không?", "Thông báo", true))
                {
                    string errMsg = "";
                    int idPhieu = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
                    TPhieuNhapxuatthuoc objTPhieuNhapxuatthuoc = TPhieuNhapxuatthuoc.FetchByID(idPhieu);
                    if (objTPhieuNhapxuatthuoc != null)
                    {
                        ActionResult actionResult =
                            new CapphatThuocKhoa().HuyXacNhanPhieuSuDung(objTPhieuNhapxuatthuoc, ref errMsg);
                        switch (actionResult)
                        {
                            case ActionResult.Success:
                                Utility.SetMsg(uiStatusBar2.Panels["MSG"], "Bạn thực hiện hủy xác nhận phiếu cấp phát thành công", false);
                                grdList.CurrentRow.BeginEdit();
                                grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 0;
                                grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = DBNull.Value;
                                grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = DBNull.Value;
                                grdList.CurrentRow.EndEdit();
                                break;
                            case ActionResult.Exceed:
                                Utility.ShowMsg("Thuốc trong kho nhập đã được sử dụng hết nên bạn không thể hủy phiếu cấp phát", "Thông báo lỗi", MessageBoxIcon.Error);
                                break;
                            case ActionResult.NotEnoughDrugInStock:
                                Utility.ShowMsg("Thuốc trong kho nhập đã gần hết nên bạn không thể hủy phiếu cấp phát", "Thông báo lỗi", MessageBoxIcon.Error);
                                break;
                            case ActionResult.Error:
                                Utility.ShowMsg("Lỗi: " + errMsg, "Thông báo lỗi", MessageBoxIcon.Error);
                                break;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            finally
            {
                ModifyCommand();
            }
          
        }

        private void cmdConfig_Click(object sender, EventArgs e)
        {
            try
            {
                var frm = new frm_Properties(PropertyLib._DuocNoitruProperties);
                frm.ShowDialog();
                CauHinh();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
        }
        private void CauHinh()
        {
            cmdThemPhieuNhap.Visible =
                cmdUpdatePhieuNhap.Visible =
                    cmdXoaPhieuNhap.Visible = Utility.Coquyen("thuoc_quyen_themsuaxoa_phieukhoake");
            cmdNhapKho.Visible = Utility.Coquyen("thuoc_quyen_xacnhan_phieukhoake");
            cmdHuychuyenkho.Visible = Utility.Coquyen("thuoc_quyen_huy_phieukhoake");
        }

        private void grdList_FormattingRow(object sender, RowLoadEventArgs e)
        {

        }
        
    }
}
