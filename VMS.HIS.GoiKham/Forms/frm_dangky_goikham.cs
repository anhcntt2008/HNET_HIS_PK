using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs; 
using  SubSonic;

namespace VMS.HIS.GoiKham.Forms
{
    public partial class frm_dangky_goikham : Form
    {
        public string PatientCode;
        public bool isCallForm = false;
        private int v_Payment_ID = -1;
        private KcbLuotkham objPatientExam;
        private GoiKhamService _goiKhamService;
        private DataTable _dtDanhSachBN;
        private DataTable _dtGoiKham;
        private DataTable _dtGoiKhamTheoBNCaNhan;
        private DataTable _dtGoiKhamTheoBNTheoLo;
        private DataTable _dtThongTinGoiKhamCaNhan;
        private DataTable _dtThongTinGoiKhamTheoLo;
        private DataTable _dtLichSuThanhToanCaNhan;
        private DataTable _dtDanhSachBNTheoLo;
        private byte _hosStatus;
        private BackgroundWorker _bw = new BackgroundWorker();
        private bool Success = true;
        private bool hasLoad;
        public frm_dangky_goikham()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            _goiKhamService = new GoiKhamService();
            btnThanhToanCaNhan.Visible =
                cmdKetThucGoi.Visible =
                    btnKichHoatGoiCaNhan.Visible = Utility.Coquyen("GOI_QUYEN_THANHTOAN");
            dtmFrom.Value = dtmTo.Value = globalVariables.SysDate; 
        }
        void txtGhiChu_LostFocus(object sender, EventArgs e)
        {
            try
            {
                var idQly = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("ID_QLY"));
                _goiKhamService.ThemGhiChu(idQly, txtGhiChu.Text);
                grdGoiKhamCaNhan.SetValue("Ghi_Chu", txtGhiChu.Text);
                grdGoiKhamCaNhan.UpdateData();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }
        private void LoadDanhSachGoiKhamHieuLuc()
        {
            try
            {
                _dtGoiKham = _goiKhamService.LayDanhSachGoiKham("");
                _dtGoiKham.DefaultView.RowFilter = "HIEU_LUC = 1";
                txtdanhmucgoicanhan.Init(_dtGoiKham,
                    new List<string>()
                    {
                        GoikhamDanhsach.Columns.IdGoikham,
                        GoikhamDanhsach.Columns.MaGoikham,
                        GoikhamDanhsach.Columns.TenGoikham
                    });
                if (_dtGoiKham.Rows.Count > 0)
                {
                    txtdanhmucgoicanhan.SetId(-1);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }
        private void frm_dangky_goikham_Load(object sender, EventArgs e)
        {
            try
            {
                hasLoad = false;
                txtPttt.Init(); 
                txtGhiChu.Init();
                dtpHieuLucTuCaNhan.Value = DateTime.Now;
                dtpHieuLucDenCaNhan.Value = DateTime.Now;
                LoadDanhSachGoiKhamHieuLuc();
                txtPatient_Code.Focus();
                if (!string.IsNullOrEmpty(PatientCode) && isCallForm)
                {
                    txtPatient_Code.Text = PatientCode;
                    LoadData();
                    hasLoad = true; 
                    grdGoiKhamCaNhan_SelectionChanged(sender, e);
                }
                txtGhiChu.LostFocus += txtGhiChu_LostFocus;
                hasLoad = true;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }

        private void txtdanhmucgoicanhan_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void btnThemGoiCaNhan_Click(object sender, EventArgs e)
        {
            try
            {
                var idGoiDVu = Utility.Int32Dbnull(txtdanhmucgoicanhan.MyID, -1);
                _dtThongTinGoiKhamCaNhan = _goiKhamService.LayThongTinGoiKham(idGoiDVu);
                if (idGoiDVu <= 0)
                {
                    Utility.ShowMsg("Bạn chưa chọn gói dịch vụ cho người bệnh");
                    txtdanhmucgoicanhan.Focus();
                    return;
                }
                var hieuLucTu = dtpHieuLucTuCaNhan.Value;
                var hieuLucDen = dtpHieuLucDenCaNhan.Value;

                if (hieuLucTu > hieuLucDen)
                {
                    Utility.ShowMsg("Ngày hiệu lực từ đang lớn hơn ngày hiệu lực đến, bạn cần chỉnh sửa lại");
                    dtpHieuLucDenCaNhan.Focus();
                    return;
                }

                if (_dtThongTinGoiKhamCaNhan.Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["hieuluc_tungay"])))
                    {
                        dtpHieuLucTuCaNhan.Value = Convert.ToDateTime(_dtThongTinGoiKhamCaNhan.Rows[0]["hieuluc_tungay"]).Date;
                        dtpHieuLucTuCaNhan.ReadOnly = true;
                    }
                    else
                    {
                        dtpHieuLucTuCaNhan.Value = globalVariables.SysDate.Date;
                        dtpHieuLucTuCaNhan.Enabled = true;
                    }

                    if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["hieuluc_denngay"])))
                    {
                        dtpHieuLucDenCaNhan.Value = Convert.ToDateTime(_dtThongTinGoiKhamCaNhan.Rows[0]["hieuluc_denngay"]).Date;
                        dtpHieuLucDenCaNhan.ReadOnly = true;
                    }
                    else
                    {
                        dtpHieuLucDenCaNhan.Value = globalVariables.SysDate.Date;
                        dtpHieuLucDenCaNhan.Enabled = true;
                    }
                }
                if (_dtThongTinGoiKhamCaNhan.Rows.Count <= 0)
                {
                    Utility.ShowMsg(string.Format("Gói khám {0} không tồn tại ", Utility.sDbnull(txtdanhmucgoicanhan.Text)));
                    txtdanhmucgoicanhan.Focus();
                    return;
                }
                if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn thêm gói khám {0} cho bệnh nhân {1} không ?",
                    Utility.sDbnull(txtdanhmucgoicanhan.Text), txtPatient_Name.Text), "Thông báo", false))
                {
                    var option = new TransactionOptions();
                    option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                    option.Timeout = TimeSpan.FromMinutes(55);
                    using (var scope = new TransactionScope(TransactionScopeOption.Required, option))
                    {
                        var tienGoi = Utility.DecimaltoDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["tien_goikham"]);
                        var mienGiam = Utility.DecimaltoDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["chiet_khau"]);
                        var giamTruBhyt = Utility.DecimaltoDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["GIAMTRU_BHYT"]);
                        var idQly = _goiKhamService.ThemGoiKhamChoBn(Utility.Int32Dbnull(txtPatient_ID.Text), idGoiDVu,
                                                                     tienGoi, mienGiam, giamTruBhyt, hieuLucTu,
                                                                     hieuLucDen, null);

                        var newRow = _dtGoiKhamTheoBNCaNhan.NewRow();
                        newRow["id_qly"] = idQly;
                        newRow["id_goikham"] = idGoiDVu;
                        newRow["ma_goikham"] = _dtThongTinGoiKhamCaNhan.Rows[0]["ma_goikham"];
                        newRow["ten_goikham"] = txtdanhmucgoicanhan.Text;
                        newRow["tien_goi"] = _dtThongTinGoiKhamCaNhan.Rows[0]["thanh_tien"];
                        newRow["thanh_tien"] = _dtThongTinGoiKhamCaNhan.Rows[0]["thanh_tien"];
                        newRow["tien_goikham"] = _dtThongTinGoiKhamCaNhan.Rows[0]["tien_goikham"];
                        newRow["chiet_khau"] = _dtThongTinGoiKhamCaNhan.Rows[0]["chiet_khau"];
                        newRow["GIAMTRU_BHYT"] = _dtThongTinGoiKhamCaNhan.Rows[0]["GIAMTRU_BHYT"];
                        newRow["hieuluc_tungay"] = hieuLucTu;
                        newRow["hieuluc_denngay"] = hieuLucDen;
                        newRow["dakichhoat"] = false;
                        _dtGoiKhamTheoBNCaNhan.Rows.Add(newRow);
                        _dtGoiKhamTheoBNCaNhan.AcceptChanges();
                        grdGoiKhamCaNhan.UpdateData();
                        grdGoiKhamCaNhan.MoveLast();
                        scope.Complete(); 
                    }
                    tabThongtinchitiet.SelectedTab = tabThongtinchitiet.TabPages[0];
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }
        private KcbLuotkham CreatePatientExam(string sPatientCode)
        {
            objPatientExam = new Select().From(KcbLuotkham.Schema)
                .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(sPatientCode)
                .ExecuteSingle<KcbLuotkham>();
            return objPatientExam;
        }

        private void LoadData()
        {
            if (!string.IsNullOrEmpty(txtPatient_Code.Text))
            {
                CreatePatientExam(Utility.sDbnull(txtPatient_Code.Text));
                if (objPatientExam != null)
                {
                    var dtPatientInfo = _goiKhamService.LayThongTinBNTheoPatientCode(objPatientExam.MaLuotkham,
                    Utility.Int32Dbnull(objPatientExam.IdBenhnhan));
                    if (dtPatientInfo.Rows.Count > 0)
                    {
                        txtPatient_ID.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["id_benhnhan"]);
                        txtPatient_Name.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ten_benhnhan"]);
                        txtGioiTinh.Text = Utility.Int32Dbnull(dtPatientInfo.Rows[0]["id_gioitinh"], 0) == 0 ? "Nam" : "Nữ";
                        dtpNgaysinh.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ngay_sinh"]);
                        txtYear_Of_Birth.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["nam_sinh"]);
                        txtTuoi.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["tuoi"]);
                        _hosStatus = Utility.ByteDbnull(dtPatientInfo.Rows[0]["noitru"]);
                        switch (_hosStatus)
                        {
                            case 1:
                                txtHosStatus.Text = @"Nội trú";
                                break;
                            case 0:
                                txtHosStatus.Text = @"Ngoại trú";
                                break;
                            case 2:
                                txtHosStatus.Text = @"Ra viện";
                                break;
                        }
                        txtDiaChi.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["dia_chi"]);
                        txtObjectType_Name.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ten_doituong_kcb"]);
                        txtBHTT.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ptram_bhyt"]);
                        txtSoBHYT.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["mathe_bhyt"]);
                        txtSoTheBN.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ma_benhnhan"]);
                        dtpBHYTToDate.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ngayketthuc_bhyt"]);
                        _dtGoiKhamTheoBNCaNhan = _goiKhamService.LayGoiKhamTheoBn(Utility.Int32Dbnull(txtPatient_ID.Text), "-1");
                        grdGoiKhamCaNhan.DataSource = _dtGoiKhamTheoBNCaNhan;
                        if (_dtGoiKhamTheoBNCaNhan.Rows.Count <= 0)
                        {
                            txtThanhTien.Clear();
                            txtTienConlai.Clear();
                            txtTienThu.Clear();
                        }
                        btnThemGoiCaNhan.Enabled = true;
                        txtGhiChu.Enabled = true;
                    }
                    else
                    {
                        btnThemGoiCaNhan.Enabled = false;
                        txtGhiChu.Enabled = false;
                        txtThanhTien.Clear();
                        txtTienConlai.Clear();
                        txtTienThu.Clear();
                    }
                }
            }
        }

        private void txtPatient_Code_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtPatient_Code.Text)) return;

                if (e.KeyCode == Keys.Enter)
                {
                    txtPatient_Code.Text = Utility.AutoFullPatientCode(txtPatient_Code.Text); 
                    LoadData();
                    //if (!string.IsNullOrEmpty(txtPatient_Code.Text))
                    //{
                    //    CreatePatientExam(Utility.sDbnull(txtPatient_Code.Text));
                    //    if (objPatientExam != null)
                    //    {
                    //        var dtPatientInfo = _goiKhamService.LayThongTinBNTheoPatientCode(objPatientExam.MaLuotkham,
                    //        Utility.Int32Dbnull(objPatientExam.IdBenhnhan));
                    //        if (dtPatientInfo.Rows.Count > 0)
                    //        {
                    //            txtPatient_ID.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["id_benhnhan"]);
                    //            txtPatient_Name.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ten_benhnhan"]);
                    //            txtGioiTinh.Text = Utility.Int32Dbnull(dtPatientInfo.Rows[0]["id_gioitinh"], 0) == 0 ? "Nam" : "Nữ";
                    //            dtpNgaysinh.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ngay_sinh"]);
                    //            txtYear_Of_Birth.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["nam_sinh"]);
                    //            txtTuoi.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["tuoi"]);
                    //            _hosStatus = Utility.ByteDbnull(dtPatientInfo.Rows[0]["noitru"]);
                    //            switch (_hosStatus)
                    //            {
                    //                case 1:
                    //                    txtHosStatus.Text = @"Nội trú";
                    //                    break;
                    //                case 0:
                    //                    txtHosStatus.Text = @"Ngoại trú";
                    //                    break;
                    //                case 2:
                    //                    txtHosStatus.Text = @"Ra viện";
                    //                    break;
                    //            }
                    //            txtDiaChi.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["dia_chi"]);
                    //            txtObjectType_Name.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ten_doituong_kcb"]);
                    //            txtBHTT.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ptram_bhyt"]);
                    //            txtSoBHYT.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["mathe_bhyt"]);
                    //            txtSoTheBN.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ma_benhnhan"]);
                    //            dtpBHYTToDate.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ngayketthuc_bhyt"]);
                    //            _dtGoiKhamTheoBNCaNhan = _goiKhamService.LayGoiKhamTheoBn(Utility.Int32Dbnull(txtPatient_ID.Text), "-1");
                    //            grdGoiKhamCaNhan.DataSource = _dtGoiKhamTheoBNCaNhan;
                    //            if (_dtGoiKhamTheoBNCaNhan.Rows.Count <= 0)
                    //            {
                    //                txtThanhTien.Clear();
                    //                txtTienConlai.Clear();
                    //                txtTienThu.Clear();
                    //            }
                    //            btnThemGoiCaNhan.Enabled = true;
                    //            txtGhiChu.Enabled = true;
                    //        }
                    //        else
                    //        {
                    //            btnThemGoiCaNhan.Enabled = false;
                    //            txtGhiChu.Enabled = false; 
                    //            txtThanhTien.Clear();
                    //            txtTienConlai.Clear();
                    //            txtTienThu.Clear();
                    //        }
                    //    }
                    //}
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }

        private void grdGoiKhamCaNhan_SelectionChanged(object sender, EventArgs e)
        {
            try 
            {
                if (!hasLoad)
                    return;
                if (grdGoiKhamCaNhan.CurrentRow == null || grdGoiKhamCaNhan.CurrentRow.RowType != RowType.Record)
                {
                    grdChiTietGoiKhamCaNhan.DataSource = null;
                    grdLichSuThanhToanCaNhan.DataSource = null;
                    btnInChiTietGoi.Enabled = false;
                    return;
                }
                btnInChiTietGoi.Enabled = true;
                var idQly = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("id_qly"));
                var idGoiDvu = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("id_goikham"));
                _dtChiTietGoiKhamCaNhan = _goiKhamService.LayChiTietGoiKhamTheoBn(idGoiDvu, Utility.Int32Dbnull(txtPatient_ID.Text), idQly);
                if (_dtChiTietGoiKhamCaNhan != null && _dtChiTietGoiKhamCaNhan.Rows.Count > 0)
                {
                    if (!_dtChiTietGoiKhamCaNhan.Columns.Contains("Tong_tien"))
                        _dtChiTietGoiKhamCaNhan.Columns.AddRange(new DataColumn[] { new DataColumn("Tong_tien", typeof(decimal)), new DataColumn("Tong_tien_Chuachidinh", typeof(decimal)), new DataColumn("Tong_tien_Dachidinh", typeof(decimal)) });
                    foreach (DataRow dr in _dtChiTietGoiKhamCaNhan.Rows)
                    {
                        dr["Tong_tien"] = Utility.DecimaltoDbnull(dr["SO_LUONG"], 0) * Utility.DecimaltoDbnull(dr["DON_GIA"], 0);
                        dr["Tong_tien_Chuachidinh"] = Utility.DecimaltoDbnull(dr["SO_LUONG_CON_LAI"], 0) * Utility.DecimaltoDbnull(dr["DON_GIA"], 0);
                        dr["Tong_tien_Dachidinh"] = Utility.DecimaltoDbnull(dr["Tong_tien"]) - Utility.DecimaltoDbnull(dr["Tong_tien_Chuachidinh"]);
                    }
                }
                grdChiTietGoiKhamCaNhan.DataSource = _dtChiTietGoiKhamCaNhan;
                _dtLichSuThanhToanCaNhan = _goiKhamService.LayLichSuThanhToanGoi(idQly);
                grdLichSuThanhToanCaNhan.DataSource = _dtLichSuThanhToanCaNhan;

                if (grdLichSuThanhToanCaNhan.GetRows().Any())
                {
                    var daKichHoat = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("dakichhoat"), 0);
                    var daketthuc = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("daketthuc"), 0);
                    btnKichHoatGoiCaNhan.Enabled = daKichHoat != 1;
                    cmdKetThucGoi.Enabled = daKichHoat == 1 && daketthuc == 0;
                }
                else
                {
                    btnKichHoatGoiCaNhan.Enabled = false;
                    cmdKetThucGoi.Enabled = false;
                }

                txtGhiChu.Text = Utility.sDbnull(grdGoiKhamCaNhan.GetValue("GHI_CHU"));
                txtThanhTien.Text = string.Format("{0:#,0.####}", Utility.DecimaltoDbnull(grdGoiKhamCaNhan.GetValue("THANH_TIEN")));
                var tongTienDaThanhToan =
                    (from row in _dtLichSuThanhToanCaNhan.AsEnumerable()
                     select Utility.DecimaltoDbnull(row["TotalMoney"])).Sum();
                decimal tienconlai = Utility.DecimaltoDbnull(txtThanhTien.Text) - tongTienDaThanhToan;
                txtTienConlai.Text = string.Format("{0:#,0.####}", tienconlai);
                txtTienThu.Text = string.Format("{0:#,0.####}", tienconlai);//txtTienConlai.Text.ToString("");
                GetTongtienconlaitronggoi();
                btnThanhToanCaNhan.Enabled = Utility.DecimaltoDbnull(txtTienConlai.Text, 0) != 0;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }
        DataTable _dtChiTietGoiKhamCaNhan = new DataTable();
        void GetTongtienconlaitronggoi()
        {
            try
            {
                //Tính lại do liên quan đến phần cập nhật đơn giá trên lưới
                if (_dtChiTietGoiKhamCaNhan != null && _dtChiTietGoiKhamCaNhan.Rows.Count > 0)
                {
                    if (!_dtChiTietGoiKhamCaNhan.Columns.Contains("Tong_tien"))
                        _dtChiTietGoiKhamCaNhan.Columns.AddRange(new DataColumn[] { new DataColumn("Tong_tien", typeof(decimal)), 
                            new DataColumn("Tong_tien_Chuachidinh", typeof(decimal)), new DataColumn("Tong_tien_Dachidinh", typeof(decimal)) });
                    foreach (DataRow dr in _dtChiTietGoiKhamCaNhan.Rows)
                    {
                        dr["Tong_tien"] = Utility.DecimaltoDbnull(dr["SO_LUONG"], 0) * Utility.DecimaltoDbnull(dr["DON_GIA"], 0);
                        dr["Tong_tien_Chuachidinh"] = Utility.DecimaltoDbnull(dr["SO_LUONG_CON_LAI"], 0) * Utility.DecimaltoDbnull(dr["DON_GIA"], 0);
                        dr["Tong_tien_Dachidinh"] = Utility.DecimaltoDbnull(dr["Tong_tien"]) - Utility.DecimaltoDbnull(dr["Tong_tien_Chuachidinh"]);
                    }
                }
                if (_dtChiTietGoiKhamCaNhan != null)
                {
                    decimal tongTienChuachidinh =
                        (from row in _dtChiTietGoiKhamCaNhan.AsEnumerable()
                            where Utility.sDbnull(row["trang_thai"]) == "0"
                            select Utility.DecimaltoDbnull(row["Tong_tien_Chuachidinh"])
                            ).Sum();
                    txtConlai.Text = string.Format("{0:#,0.####}", tongTienChuachidinh);
                }
            }
            catch(Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private bool KiemTraGoiChuaSuDung(GridEX grd)
        {
            foreach (GridEXRow row in grd.GetRows())
            {
                var soLuong = Utility.Int32Dbnull(row.Cells["SO_LUONG"].Value);
                var soLuongConLai = Utility.Int32Dbnull(row.Cells["SO_LUONG_CON_LAI"].Value);
                var tenDichVu = Utility.sDbnull(row.Cells["ten_dichvu"].Value);
                if (soLuong != soLuongConLai)
                {
                    Utility.ShowMsg(string.Format("Dịch vụ {0} trong gói đã được sử dụng ít nhất 1 lần. Không thể xóa gói.", tenDichVu));
                    return false;
                }
            }
            return true;
        }
        private bool KiemTraGoiDaThanhToan()
        {
            if (_dtLichSuThanhToanCaNhan.Rows.Count > 0)
            {
                Utility.ShowMsg(string.Format("Gói đã đươc thanh toán. Không thể xóa gói."));
                return false;
            }
            return true;
        }
        private void tsmiXoaGoi_Click(object sender, EventArgs e)
        {
            try
            { 
               var menuItem = sender as ToolStripItem;
                if (menuItem != null)
                {
                    var owner = menuItem.Owner as ContextMenuStrip;
                    if (owner != null)
                    {
                        var grd = (GridEX) owner.SourceControl;
                        if (grd.CurrentRow == null || grd.CurrentRow.RowType != RowType.Record)
                        {
                            return;
                        }
                        if (grd.Name == grdGoiKhamCaNhan.Name)
                        {
                            if (KiemTraGoiChuaSuDung(grdChiTietGoiKhamCaNhan) && KiemTraGoiDaThanhToan())
                            {
                                if (string.IsNullOrEmpty(txtLyDoHuy.Text))
                                {
                                    Utility.ShowMsg("Bắt buộc phải nhập lý do hủy", "Thông báo", MessageBoxIcon.Warning);
                                    txtLyDoHuy.Focus();
                                    return;
                                }
                                if (Utility.AcceptQuestion(string.Format("Bạn có muốn xóa gói khám {0} của bệnh nhân {1} không?",
                                    Utility.sDbnull(grd.GetValue("ten_goikham")), txtPatient_Name.Text), "Thông báo", false))
                                {
                                    XoaGoiKhamCuaBn(grd);
                                }

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void XoaGoiKhamCuaBn(GridEX grd)
        {
            try
            {
                var idQly = Utility.Int32Dbnull(grd.GetValue("id_qly"));
                var option = new TransactionOptions();
                option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                option.Timeout = TimeSpan.FromMinutes(55);
                using (var scope = new TransactionScope(TransactionScopeOption.Required, option))
                {
                    _goiKhamService.XoaGoiKhamCuaBn(idQly, Utility.sDbnull(txtLyDoHuy.Text));
                    grd.CurrentRow.Delete();
                    grd.UpdateData();
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void XoaThanhToanGoi()
        {
            try
            {
                int depositId = Utility.Int32Dbnull(grdLichSuThanhToanCaNhan.GetValue("id_thanhtoan"));
                var idQly = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("id_qly"));

                NoitruTamung objtamung = NoitruTamung.FetchByID(depositId);
                if (objtamung != null)
                {
                    if (!globalVariables.IsAdmin)
                    {
                        if (Utility.Int32Dbnull(objtamung.DaChot) == 1)
                        {
                            Utility.ShowMsg("Bản ghi này đã được chốt, mời bạn xem lại", "Thông báo", MessageBoxIcon.Error);
                            return;
                        }
                    }
                    var objHoadonLog = new Select().From(HoadonLog.Schema)
                                          .Where(HoadonLog.Columns.IdThanhtoan).IsEqualTo(objtamung.Id)
                                          .And(HoadonLog.Columns.TrangThai).IsEqualTo(0)
                                           .And(HoadonLog.Columns.LoaiXuat).IsEqualTo(1)
                                          .ExecuteSingle<HoadonLog>();
                    if (objHoadonLog != null && objHoadonLog.DaGui == 1)
                    {
                        Utility.ShowMsg("Hóa đơn đã được gửi sang hóa đơn điện tử. Để hủy thanh toán mời bạn hủy hóa đơn điện tử trước.", "Thông báo", MessageBoxIcon.Error);
                        return;
                    }
                    if (KiemTraGoiChuaSuDung(grdChiTietGoiKhamCaNhan))
                    {

                        try
                        {

                            if (Utility.AcceptQuestion(string.Format("Bạn có muốn hủy thanh toán tiền gói không ?"), "Thông báo", false))
                            {
                                var option = new TransactionOptions();
                                option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                                option.Timeout = TimeSpan.FromMinutes(55);
                                using (var scope = new TransactionScope(TransactionScopeOption.Required, option))
                                {
                                    _goiKhamService.HuyThanhToanGoi(objtamung, "Hủy đăng ký gói");
                                    _goiKhamService.CapNhatTrangThaiHuyThanhToan(idQly);
                                    DataRow[] arrDr = _dtLichSuThanhToanCaNhan.Select("id_thanhtoan=" + depositId);
                                    if (arrDr.GetLength(0) > 0)
                                    {
                                        arrDr[0].Delete();
                                    }
                                    _dtLichSuThanhToanCaNhan.AcceptChanges();
                                    grdGoiKhamCaNhan.UpdateData();
                                    scope.Complete();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        
        }

        private void grdLichSuThanhToanCaNhan_ColumnButtonClick(object sender, ColumnActionEventArgs e)
        {
            if (e.Column.Key == "cmdDelete")
            {
                int idLoaiThanhtoan = Utility.Int32Dbnull(grdLichSuThanhToanCaNhan.GetValue("id_loai_thanhtoan"), 0);
                if (idLoaiThanhtoan == 0)
                {
                    XoaThanhToanGoi();
                }
            }
        }

        private void btnThanhToanCaNhan_Click(object sender, EventArgs e)
        {
            try
            {

                if (Utility.sDbnull(txtPttt.myCode, "") == "" || Utility.sDbnull(txtPttt.myCode, "") == "-1")
                {
                    Utility.ShowMsg("Chưa chọn hình thức thanh toán", "Cảnh báo", MessageBoxIcon.Warning); 
                    return;
                }

                if (Utility.AcceptQuestion(string.Format("Bạn có muốn thanh toán {0} VNĐ cho gói khám {1} của bệnh nhân {2} với phương thức là {3} không ?",
                    txtTienThu.Text, Utility.sDbnull(grdGoiKhamCaNhan.GetValue("ten_goikham")), txtPatient_Name.Text, txtPttt.Text), "Thông báo", false))
                {
                    var idGoiDvu = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("id_goikham"));
                    var idQly = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("id_qly"));
                    DateTime ngayGioThanhToan = THU_VIEN_CHUNG.GetSysDateTime();
                    var option = new TransactionOptions();
                    option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                    option.Timeout = TimeSpan.FromMinutes(55);
                    using (var scope = new TransactionScope(TransactionScopeOption.Required, option))
                    {
                        long idTamung = -1;
                        _goiKhamService.ThanhToanGoi(idGoiDvu, idQly, Utility.Int32Dbnull(objPatientExam.IdBenhnhan), objPatientExam.MaLuotkham,
                            Utility.DecimaltoDbnull(txtTienThu.Text),
                            Utility.sDbnull(txtPttt.myCode), _hosStatus,
                            ngayGioThanhToan, Utility.sDbnull(txtGhiChu.Text), ref idTamung);
                        if (idTamung > 0)
                        {
                            var newRow = _dtLichSuThanhToanCaNhan.NewRow();
                            newRow["id_thanhtoan"] = idTamung;
                            newRow["id_benhnhan"] = objPatientExam.IdBenhnhan.ToString();
                            newRow["ma_luotkham"] = objPatientExam.MaLuotkham;
                            newRow["id_loai_thanhtoan"] = 0;
                            newRow["ngay_tamung"] = ngayGioThanhToan;
                            newRow["ToTalMoney"] = txtTienThu.Text;
                            newRow["loai_thanhtoan"] = "Thanh toán gói";
                            newRow["HinhThucThanhToan"] = txtPttt.Text;
                            newRow["ma_pttt"] = txtPttt.MyCode;
                            newRow["mota_them"] = txtGhiChu.Text; 
                            _dtLichSuThanhToanCaNhan.Rows.Add(newRow);
                            _dtLichSuThanhToanCaNhan.AcceptChanges();
                            grdGoiKhamCaNhan.UpdateData();
                            grdGoiKhamCaNhan_SelectionChanged(sender, e);
                            _goiKhamService.CapNhatTrangThaiThanhToan(idQly);
                            scope.Complete();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }

        private void btnKichHoatGoiCaNhan_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.AcceptQuestion(string.Format("Bạn có muốn kích hoạt gói {0} cho bệnh nhân {1} không ?",
                      Utility.sDbnull(grdGoiKhamCaNhan.GetValue("tien_goikham")), txtPatient_Name.Text), "Thông báo", false))
                {
                    var option = new TransactionOptions();
                    option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                    option.Timeout = TimeSpan.FromMinutes(55);
                    using (var scope = new TransactionScope(TransactionScopeOption.Required, option))
                    {
                        var idQly = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("id_qly"));
                        _goiKhamService.KichHoatGoiChoBn(idQly);
                        grdGoiKhamCaNhan.SetValue("dakichhoat", true);
                        grdGoiKhamCaNhan.UpdateData();
                        _dtGoiKhamTheoBNCaNhan.AcceptChanges();
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }

        private void cmdKetThucGoi_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.AcceptQuestion(string.Format("Bạn có muốn kết thúc gói {0} cho bệnh nhân {1} không ?",
                    Utility.sDbnull(grdGoiKhamCaNhan.GetValue("ten_goikham")), txtPatient_Name.Text), "Thông báo", false))
                {
                    var option = new TransactionOptions();
                    option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                    option.Timeout = TimeSpan.FromMinutes(55);
                    using (var scope = new TransactionScope(TransactionScopeOption.Required, option))
                    {
                        var idQly = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("id_qly"));
                        _goiKhamService.KetThucGoiChoBn(idQly);
                        grdGoiKhamCaNhan.SetValue("daketthuc", true);
                        grdGoiKhamCaNhan.UpdateData();
                        _dtGoiKhamTheoBNCaNhan.AcceptChanges();
                        THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                            string.Format("Kết thúc gói khám, id gói: {0}, mã bệnh nhân : {1}, Mã lần khám:{2}", idQly,
                                txtPatient_ID.Text, txtPatient_Code.Text), action.Update, "UI");
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }

        private void frm_dangky_goikham_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    Close();
                    break; 
                //case Keys.Enter:  
                //    //SendKeys.Send();
                //    SendKeys.Send("{ENTER}");
                //    break;
            } 

        }

        private void cmdTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt =
                    SPs.GoiDanhsachdangkyBenhnhan(dtmFrom.Value, dtmTo.Value,
                        Utility.Int32Dbnull(txtidbenhnhan.Text.Trim()), txtmaluotkham.Text.Trim(),
                        txttenbenhnhan.Text.Trim()).GetDataSet().Tables[0]; 
                Utility.SetDataSourceForDataGridEx_Basic(grdList,dt,true,true,"","");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void grdList_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                string patientCode = Utility.sDbnull(grdList.GetValue("ma_luotkham"));
                int idBenhnhan = Utility.Int32Dbnull(grdList.GetValue("id_benhnhan"));
                if (!string.IsNullOrEmpty(patientCode))
                {
                    tabControl.SelectedTab = tabControl.TabPages[0];
                    txtPatient_Code.Text = patientCode;
                    SendKeys.Send("{ENTER}");
                    //txtPatient_Code.ReadOnly = true;
                }
               
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void txtdanhmucgoicanhan__OnEnterMe()
        {
            var idGoiDVu = Utility.Int32Dbnull(txtdanhmucgoicanhan.MyID, -1);
            if (idGoiDVu > 0)
            {
                _dtThongTinGoiKhamCaNhan = _goiKhamService.LayThongTinGoiKham(idGoiDVu);
                if (_dtThongTinGoiKhamCaNhan.Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_TuNgay"])))
                    {
                        dtpHieuLucTuCaNhan.Value = Convert.ToDateTime(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_TuNgay"]).Date;
                        dtpHieuLucTuCaNhan.ReadOnly = true;
                    }
                    else
                    {
                        dtpHieuLucTuCaNhan.Value = DateTime.Now.Date;
                        dtpHieuLucTuCaNhan.Enabled = true;
                    }

                    if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_DenNgay"])))
                    {
                        dtpHieuLucDenCaNhan.Value = Convert.ToDateTime(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_DenNgay"]).Date;
                        dtpHieuLucDenCaNhan.ReadOnly = true;
                    }
                    else
                    {
                        dtpHieuLucDenCaNhan.Value = DateTime.Now.Date;
                        dtpHieuLucDenCaNhan.Enabled = true;
                    }
                    _dtChiTietGoiKhamCaNhan = _goiKhamService.LayChiTietGoiKhamTheoIdGoi(idGoiDVu);
                    grdChitietGoi.DataSource = _dtChiTietGoiKhamCaNhan;
                    tabThongtinchitiet.SelectedTab = tabThongtinchitiet.TabPages[1];
                }
            }
            
        }
    }
}
