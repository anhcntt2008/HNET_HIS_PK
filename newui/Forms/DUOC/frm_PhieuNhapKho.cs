using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.Forms.Dungchung;
using VNS.HIS.UI.Forms.DUOC;
using VNS.Libs;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Properties;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UI.Forms.Cauhinh;
namespace VNS.HIS.UI.THUOC
{
    /// <summary>
    /// 
    /// </summary>
    public partial class frm_PhieuNhapKho : Form
    {
        #region "khai báo biến"
        THUOC_NHAPKHO _NHAPKHO = new THUOC_NHAPKHO();
        private int Distance = 488;
        private bool b_Hasloaded = false;
        private string FileName = string.Format("{0}/{1}", Application.StartupPath, string.Format("SplitterDistancefrm_PhieuNhapKho.txt"));
        private DataTable m_dtDataNhapKho=new DataTable();
        string KIEU_THUOC_VT = "THUOC";
        private int SplitterDistance
        {
            get { return Distance; }
            set { Distance = value; }
        }
        #endregion

        #region "Khởi tạo Form"
        public frm_PhieuNhapKho(string KIEU_THUOC_VT)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            this.KIEU_THUOC_VT = KIEU_THUOC_VT;
            
            //txtTieuDe.Text = BusinessHelper.GetTieuDeBaoCao(this.Name, txtTieuDe.Text);
            dtFromdate.Value = globalVariables.SysDate.AddMonths(-1);
            dtToDate.Value = globalVariables.SysDate;
            CauHinh();
        }
        private void txtTieuDe_LostFocus(object sender, EventArgs eventArgs)
        {
            //BusinessHelper.UpdateTieuDe(this.Name, txtTieuDe.Text);
        }
        private void CauHinh()
        {
          
            cmdConfig.Visible = globalVariables.IsAdmin;
            
          
        }
        #endregion

     
       
        /// <summary>
        /// hàm thực hiện viecj load thong tin của Form hiện tại
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frm_PhieuNhapKho_Load(object sender, EventArgs e)
        {
            InitData();
            TIMKIEM_THONGTIN();
            b_Hasloaded = true;
            ModifyCommand();
           
        }
        private DataTable m_dtKhoThuoc=new DataTable();
        /// <summary>
        /// hàm thực hiện việc khởi tạo thông tin của Form
        /// </summary>
        private void InitData()
        {
            txtNhacungcap.Init();
            if (KIEU_THUOC_VT == "THUOC")
            {
                m_dtKhoThuoc = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN();
            }
            else
            {
                m_dtKhoThuoc = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
            }
            if (m_dtKhoThuoc.Rows.Count > 1)
                txtkhonhap.Init(m_dtKhoThuoc,
                                          new List<string>()
                                              {TDmucKho.Columns.IdKho, TDmucKho.Columns.MaKho, TDmucKho.Columns.TenKho});
            //DataBinding.BindDataCombobox(cboKhoThuoc, m_dtKhoThuoc,
            //                           TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho,
            //                           "---Chọn kho---",false);
            else
                //DataBinding.BindDataCombobox(cboKhoThuoc, m_dtKhoThuoc,
                //                       TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho, "---Chọn---", true);
                txtkhonhap.Init(m_dtKhoThuoc,
                                          new List<string>() { TDmucKho.Columns.IdKho, TDmucKho.Columns.MaKho, TDmucKho.Columns.TenKho });
            //DataBinding.BindDataCombobox(cboKhoNhap, m_dtKhoNhap,
            //                          TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho,
            //                          "---Kho nhập---",false);
            txtNhanvien.Init(CommonLoadDuoc.LAYTHONGTIN_NHANVIEN());
            txtTenthuoc.Init(CommonLoadDuoc.LayThongTinThuoc(KIEU_THUOC_VT),
                             new List<string>()
                                 {DmucThuoc.Columns.IdThuoc, DmucThuoc.Columns.MaThuoc, DmucThuoc.Columns.TenThuoc});

        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        /// <summary>
        /// hàm thực hiện việc trạng thái của phần từ ngay tới ngày
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chkByDate_CheckedChanged(object sender, EventArgs e)
        {
            dtToDate.Enabled = dtFromdate.Enabled = chkByDate.Checked;
        }

        private void frm_PhieuNhapKho_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.N && e.Control)cmdThemPhieuNhap.PerformClick();
            if(e.KeyCode==Keys.E && e.Control)cmdUpdatePhieuNhap.PerformClick();
            if(e.KeyCode==Keys.D && e.Control)cmdXoaPhieuNhap.PerformClick();
            if(e.KeyCode==Keys.P && e.Control)cmdInPhieuNhapKho.PerformClick();

            if (e.KeyCode == Keys.X && e.Control) cmdNhapKho.PerformClick();
            if (e.KeyCode == Keys.Z && e.Control) cmdHuyXacnhan.PerformClick();

            if (e.KeyCode == Keys.F3 || (e.KeyCode == Keys.F && e.Control)) cmdSearch.PerformClick();
            if(e.KeyCode==Keys.Escape)cmdExit.PerformClick();
        }
        private void LoadAuCompleteThuoc()
        {
          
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
            int TRANG_THAI = -1;
            if(radDaNhap.Checked) TRANG_THAI = 1;
            if(radChuaNhapKho.Checked) TRANG_THAI = 0;
            string manhacungcap="ALL";
            if(Utility.DoTrim(txtNhacungcap.myCode)!="")
                manhacungcap=Utility.DoTrim(txtNhacungcap.myCode);
            string MaKho = "-1";
            
            foreach(DataRow _makho in m_dtKhoThuoc.AsEnumerable())
            {
                if (MaKho == "-1") MaKho = "-1,";
               MaKho += _makho["id_kho"] +",";
            }    


            m_dtDataNhapKho =  _NHAPKHO.Laydanhsachphieunhapkho(chkByDate.Checked ? dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900",
                                             chkByDate.Checked ? dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900",
                                             Utility.Int32Dbnull(txtTenthuoc.MyID,-1),-1,
                                             Utility.sDbnull(txtkhonhap.MyID, -1), "-1",
                                             Utility.Int32Dbnull(txtNhanvien.MyID, -1),
                                             -1, manhacungcap, Utility.sDbnull(txtSoPhieu.Text), TRANG_THAI, 
                                             (int)LoaiPhieu.PhieuNhapKho, MaKho, 2, KIEU_THUOC_VT);

            Utility.SetDataSourceForDataGridEx_Basic(grdList,m_dtDataNhapKho,true,true,"1=1","");
            if (!Utility.isValidGrid(grdList)) if (m_dtDataPhieuChiTiet != null) m_dtDataPhieuChiTiet.Clear();
            ModifyCommand();
        }
        /// <summary>
        /// hàm thực hiện việc thêm mới thông tin 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdThemPhieuNhap_Click(object sender, EventArgs e)
        {
            try
            {
                using (frm_Themmoi_Phieunhapkho frm = new frm_Themmoi_Phieunhapkho())
                {
                    frm.em_Action = action.Insert;
                    frm._OnActionSuccess += frm__OnActionSuccess;
                    frm.p_mDataPhieuNhapKho = m_dtDataNhapKho;
                    frm.KIEU_THUOC_VT = KIEU_THUOC_VT;
                    frm.grdList = grdList;
                    frm.txtIDPhieuNhapKho.Text = "-1";
                    frm.ShowDialog();
                    if (!frm.b_Cancel)
                    {
                        grdList_SelectionChanged(grdList, new EventArgs());
                    }
                }
            }
            catch (Exception exception)
            {
                if(globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(exception.ToString());
                }
              
            }
            finally
            {
                ModifyCommand();
            }
            
        }

        void frm__OnActionSuccess()
        {
            grdList_SelectionChanged(grdList, new EventArgs());
        }
        private bool InValiUpdateXoa()
        {
            int IdPhieu = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
            SqlQuery sqlQuery = new Select().From(TPhieuNhapxuatthuoc.Schema)
                .Where(TPhieuNhapxuatthuoc.Columns.TrangThai).IsEqualTo(1)
                .And(TPhieuNhapxuatthuoc.Columns.IdPhieu).IsEqualTo(IdPhieu);
            if(sqlQuery.GetRecordCount()>0)
            {
                Utility.ShowMsg("Phiếu nhập kho đang chọn đã được xác nhận. Bạn không thể sửa hoặc xóa thông tin","Thông báo",MessageBoxIcon.Warning);
                return false;
            }
            TPhieuNhapxuatthuoc objTPhieuNhapxuatthuoc = TPhieuNhapxuatthuoc.FetchByID(IdPhieu);
            if (Utility.sDbnull(objTPhieuNhapxuatthuoc.NguoiTao) != globalVariables.UserName && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_PHANQUYEN_USER", "1", false) == "1")
            {
                Utility.ShowMsg(
                    string.Format(
                        "Phiếu số {0} được tạo bởi tài khoản {1}. \n Xin liên hệ với người dùng {1} để sửa hoặc xóa, nhập phiếu",
                        objTPhieuNhapxuatthuoc.IdPhieu, objTPhieuNhapxuatthuoc.NguoiTao));
                return false;
            }
            return true;
        }
        /// <summary>
        /// hàm thực hiện cập nhâp thôn tin phiếu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdUpdatePhieuNhap_Click(object sender, EventArgs e)
        {
            try
            {
                if(!InValiUpdateXoa())return;
                int ITPhieuNhapxuatthuoc = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
                using (frm_Themmoi_Phieunhapkho frm = new frm_Themmoi_Phieunhapkho())
                {
                    frm._OnActionSuccess += frm__OnActionSuccess;
                    frm.em_Action = action.Update;
                    frm.KIEU_THUOC_VT = KIEU_THUOC_VT;
                    frm.grdList = grdList;
                    frm.p_mDataPhieuNhapKho = m_dtDataNhapKho;
                    frm.txtIDPhieuNhapKho.Text = Utility.sDbnull(ITPhieuNhapxuatthuoc);

                    frm.ShowDialog();
                    if (!frm.b_Cancel)
                    {
                        grdList_SelectionChanged(grdList, new EventArgs());
                    }
                }
            }
            catch (Exception exception)
            {
                if (globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(exception.ToString());
                }

            }
            finally
            {
                ModifyCommand();
            }
        }
        /// <summary>
        /// hàm thực hiện việc xóa thông tin chi tiết của phiếu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdXoaPhieuNhap_Click(object sender, EventArgs e)
        {
            Utility.SetMsg(uiStatusBar1.Panels["MSG"], "", false);
            int ITPhieuNhapxuatthuoc = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
            string khoxuat = Utility.sDbnull(grdList.CurrentRow.Cells["ten_khoxuat"].Value, "");
            string khonhap = Utility.sDbnull(grdList.CurrentRow.Cells["ten_khonhap"].Value, "");
            if (!InValiUpdateXoa())return;
            if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn xóa thông tin phiếu nhập kho với mã phiếu {0} hay không?", ITPhieuNhapxuatthuoc),"Thông báo",true))
            {
                ActionResult actionResult = _NHAPKHO.XoaPhieuNhapKho(ITPhieuNhapxuatthuoc);
                switch (actionResult)
                {
                    case ActionResult.Success:
                        grdList.CurrentRow.Delete();
                        m_dtDataNhapKho.AcceptChanges();
                        THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                                           string.Format(
                                               "Xóa phiếu nhập kho với số phiếu là :{0} -Tại kho {1}}",
                                               ITPhieuNhapxuatthuoc, khoxuat), action.Delete);
                        Utility.SetMsg(uiStatusBar1.Panels["MSG"], "Bạn xóa thông tin phiếu nhập kho thành công", false);
                        break;
                    case ActionResult.Error:
                        Utility.ShowMsg("Lỗi trong quá trình xóa thông tin của phiếu nhập kho", "Thông báo lỗi", MessageBoxIcon.Error);
                        break;
                }

            }
            ModifyCommand();
        }
        private DataTable m_dtDataPhieuChiTiet = new DataTable();
        private void grdList_SelectionChanged(object sender, EventArgs e)
        {
            if(grdList.CurrentRow!=null&&grdList.CurrentRow.RowType==RowType.Record)
            {
                int IDPhieu = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
                m_dtDataPhieuChiTiet =
                       _NHAPKHO.LaythongtinChitietPhieunhapKho(IDPhieu);
                Utility.SetDataSourceForDataGridEx(grdPhieuNhapChiTiet, m_dtDataPhieuChiTiet, false, true, "1=1", "");
            }
            else
            {
                grdPhieuNhapChiTiet.DataSource = null;
            }
            ModifyCommand();
        }
        /// <summary>
        /// hàm thực hiện viêc in phiếu nhập kho thuốc
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdInPhieuNhapKho_Click(object sender, EventArgs e)
        {
            try
            {
                int IdPhieu = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
                TPhieuNhapxuatthuoc objPhieuNhap = TPhieuNhapxuatthuoc.FetchByID(IdPhieu);
                if (objPhieuNhap != null)
                {
                    Baocao.thuoc_phieuin_nhapxuat.InphieuNhapkho(IdPhieu, "PHIẾU NHẬP", globalVariables.SysDate);
                    if(THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_INBIENBAN_KIEMNHAP","1",false) == "1")
                    Baocao.thuoc_phieuin_nhapxuat.InphieuNhapkhoKiemNhap(IdPhieu, "BIÊN BẢN KIỂM NHẬP", globalVariables.SysDate);
                }
            }
            catch(Exception ex)
            {
                Utility.ShowMsg("Lỗi khi in phiếu nhập kho:\n" + ex.Message);
            }
          

        }
        /// <summary>
        /// HÀM THỰC HIỆN VIỆC XÁC NHẬN NHẬP KHO THUỐC
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdNhapKho_Click(object sender, EventArgs e)
        {
            try
            {
                cmdNhapKho.Enabled = false;
                Utility.SetMsg(uiStatusBar1.Panels["MSG"], "", false);
                if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_HIENTHI_NGAYXACNHAN", "0", false) == "0")
                    if (!Utility.AcceptQuestion("Bạn có chắc chắn muốn xác nhận phiếu nhập kho đang chọn hay không?\nSau khi xác nhận, thuốc sẽ được cộng vào trong kho nhập", "Thông báo", true))
                    {
                        return;
                    }

                int ITPhieuNhapxuatthuoc = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
                TPhieuNhapxuatthuoc objTPhieuNhapxuatthuoc = TPhieuNhapxuatthuoc.FetchByID(ITPhieuNhapxuatthuoc);
                if (objTPhieuNhapxuatthuoc != null)
                {
                    if (Utility.ByteDbnull(objTPhieuNhapxuatthuoc.TrangThai, 0) == 1)
                    {
                        return;
                    }
                    if (Utility.sDbnull(objTPhieuNhapxuatthuoc.NguoiTao) != globalVariables.UserName && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_PHANQUYEN_USER", "1", false) == "1")
                    {
                        Utility.ShowMsg(
                            string.Format(
                                "Phiếu số {0} được tạo bởi tài khoản {1}. \n Xin liên hệ với người dùng {1} để sửa hoặc xóa, nhập phiếu",
                                objTPhieuNhapxuatthuoc.IdPhieu, objTPhieuNhapxuatthuoc.NguoiTao));
                        return;
                    }
                    DateTime _ngayxacnhan = globalVariables.SysDate;
                    if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_HIENTHI_NGAYXACNHAN", "0", false) == "1")
                    {
                        frm_ChonngayXacnhan _ChonngayXacnhan = new frm_ChonngayXacnhan();
                        _ChonngayXacnhan.pdt_InputDate = objTPhieuNhapxuatthuoc.NgayHoadon;
                        _ChonngayXacnhan.ShowDialog();
                        if (_ChonngayXacnhan.b_Cancel)
                            return;
                        else
                            _ngayxacnhan = _ChonngayXacnhan.pdt_InputDate;
                    }
                    ActionResult actionResult =
                        _NHAPKHO.XacNhanPhieuNhapKho(objTPhieuNhapxuatthuoc, _ngayxacnhan);
                    switch (actionResult)
                    {
                        case ActionResult.Success:
                            Utility.SetMsg(uiStatusBar1.Panels["MSG"], "Xác nhận phiếu nhập kho thành công", false);
                            grdList.CurrentRow.BeginEdit();
                            grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 1;
                            grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = _ngayxacnhan;
                            grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = globalVariables.UserName;
                            grdList.CurrentRow.EndEdit();
                            break;
                        case ActionResult.Error:
                            Utility.ShowMsg("Lỗi khi xác nhận phiếu nhập kho thuốc", "Thông báo lỗi", MessageBoxIcon.Error);
                            break;
                    }
                }



            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
            finally
            {
                ModifyCommand();
            }
            
        }
        private void ModifyCommand()
        {
            cmdThemPhieuNhap.Enabled = true;
            bool isvalidGrid = Utility.isValidGrid(grdList);
            cmdInPhieuNhapKho.Enabled = isvalidGrid;
            int Trang_thai = 0;
            if (isvalidGrid) 
                Trang_thai= Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.TrangThai), 0);
            cmdXoaPhieuNhap.Enabled = isvalidGrid && Trang_thai == 0;
            cmdUpdatePhieuNhap.Enabled = cmdXoaPhieuNhap.Enabled;
            cmdNhapKho.Enabled = isvalidGrid && Trang_thai == 0;
            cmdHuyXacnhan.Enabled = isvalidGrid && !cmdNhapKho.Enabled;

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

        private void cmdHuyXacnhan_Click(object sender, EventArgs e)
        {
            try
            {
                cmdHuyXacnhan.Enabled = false;
                Utility.SetMsg(uiStatusBar1.Panels["MSG"], "", false);
                if (Utility.AcceptQuestion("Bạn có muốn hủy xác nhận phiếu nhập kho đang chọn hay không?\nSau khi hủy, thuốc sẽ được trừ ra khỏi kho nhập", "Thông báo", true))
                {
                    int itPhieuNhapxuatthuoc = Utility.Int32Dbnull(grdList.GetValue(TPhieuNhapxuatthuoc.Columns.IdPhieu), -1);
                    string khonhap = Utility.sDbnull(grdList.CurrentRow.Cells["ten_khonhap"].Value, "");
                    TPhieuNhapxuatthuoc objTPhieuNhapxuatthuoc = TPhieuNhapxuatthuoc.FetchByID(itPhieuNhapxuatthuoc);
                    if (objTPhieuNhapxuatthuoc != null)
                    {
                        if (Utility.ByteDbnull(objTPhieuNhapxuatthuoc.TrangThai, 0) == 0)
                        {
                            return;
                        }
                        if (Utility.sDbnull(objTPhieuNhapxuatthuoc.NguoiXacnhan) != globalVariables.UserName && THU_VIEN_CHUNG.Laygiatrithamsohethong_off("THUOC_PHANQUYEN_USER", "1", false) == "1")
                        {
                            Utility.ShowMsg(
                                string.Format(
                                    "Phiếu số {0} được tạo bởi tài khoản {1}. \n Xin liên hệ với người dùng {1} để sửa hoặc xóa, nhập phiếu",
                                    objTPhieuNhapxuatthuoc.IdPhieu, objTPhieuNhapxuatthuoc.NguoiTao));
                            return;
                        }
                        string errMsg = "";
                        ActionResult actionResult =
                            _NHAPKHO.HuyXacNhanPhieuNhapKho(objTPhieuNhapxuatthuoc, ref errMsg);
                        switch (actionResult)
                        {
                            case ActionResult.Success:
                                Utility.SetMsg(uiStatusBar1.Panels["MSG"], "Bạn thực hiện hủy nhập kho thành công", false);
                                grdList.CurrentRow.BeginEdit();
                                grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.TrangThai].Value = 0;
                                grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayXacnhan].Value = DBNull.Value;
                                grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NguoiXacnhan].Value = DBNull.Value;
                                grdList.CurrentRow.EndEdit();
                                THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                                     string.Format(
                                         "Hủy phiếu nhập kho với số phiếu là :{0} - Tại kho {1}",
                                         itPhieuNhapxuatthuoc, khonhap), action.Update);
                                break;
                            case ActionResult.Exceed:
                                Utility.ShowMsg("Thuốc nhập đã được sử dụng hết nên bạn không thể hủy phiếu nhập", "Thông báo lỗi", MessageBoxIcon.Error);
                                break;
                            case ActionResult.NotEnoughDrugInStock:
                                Utility.ShowMsg("Thuốc nhập đã được sử dụng nên bạn không thể hủy phiếu nhập", "Thông báo lỗi", MessageBoxIcon.Error);
                                break;
                            case ActionResult.Error:
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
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
                frm_Properties frm = new frm_Properties( PropertyLib._NhapkhoProperties);
                frm.ShowDialog();
                CauHinh();

            }
            catch (Exception exception)
            {

            }
        }

        private void cmdthanhphankiemnhap_Click(object sender, EventArgs e)
        {
            var frm = new frmDanhSachKiemKe("KIEMNHAP");
            frm.IdKho = Convert.ToInt32(-1);
            frm.ShowDialog();
        }

        private void grdPhieuNhapChiTiet_FormattingRow(object sender, RowLoadEventArgs e)
        {

        }

        private void cmdinbarcode_Click(object sender, EventArgs e)
        {
            try
            {
                string barcodeData = "";
                int sohang = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("BARCODE_SOLUONG_TEM", "2", false));
                DataTable dtBarcode = new DataTable();
                if (!dtBarcode.Columns.Contains("ma_thuoc"))
                    dtBarcode.Columns.Add("ma_thuoc", typeof (string));
                if (!dtBarcode.Columns.Contains("gia_nhap"))
                    dtBarcode.Columns.Add("gia_nhap", typeof(decimal));
                if (!dtBarcode.Columns.Contains("ten_thuoc"))
                    dtBarcode.Columns.Add("ten_thuoc", typeof(string));

                foreach (GridEXRow  row in grdPhieuNhapChiTiet.GetCheckedRows())
                {
                    barcodeData = Utility.sDbnull(row.Cells["ID_THUOC"].Value);
                    DataRow drow = dtBarcode.NewRow();
                    drow["ma_thuoc"] = Utility.sDbnull(row.Cells["ID_THUOC"].Value);
                    drow["gia_nhap"] = Utility.sDbnull(row.Cells["gia_nhap"].Value);
                    drow["ten_thuoc"] = Utility.sDbnull(row.Cells["ten_thuoc_hoatchat"].Value);
                    dtBarcode.Rows.Add(drow);
                    int soluong = Utility.Int32Dbnull(row.Cells["so_luong"].Value);
                    int vongfor = soluong/sohang;
                    Utility.CreateBarcodeData(ref dtBarcode, barcodeData);
                    for (int i = 0; i < vongfor; i++)
                    {
                        new thuoc_phieuin_nhapxuat().PrintBarcode(dtBarcode, PropertyLib._NhapkhoProperties.TenMayIn, PropertyLib._NhapkhoProperties.BarCodeInngay ? 1 : 0);
                    }
                }

            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
        }

        private void cmdUpdateHD_Click(object sender, EventArgs e)
        {
            try
            {
                int idPhieu = Utility.Int32Dbnull(grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.IdPhieu].Value);
                if (idPhieu > 0)
                {
                    FrmUpdateHD frm = new FrmUpdateHD();
                    frm.IdPhieu = idPhieu;
                    frm.ShowDialog();
                    if (frm.success)
                    {
                        grdList.CurrentRow.BeginEdit();
                        grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.PhieuVay].Value = 0;
                        grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.NgayHoadon].Value = frm.ngayHoaDon;
                        grdList.CurrentRow.Cells[TPhieuNhapxuatthuoc.Columns.SoHoadon].Value = frm.soHoaDon;
                        grdList.CurrentRow.EndEdit();
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
    }
}
