using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Transactions;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using SubSonic;
using VMS.HIS.GoiKham.Classsess;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.GoiKham
{
    public partial class frm_QuanLyGoiKham : Form
    {
        public string PatientCode;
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

        public frm_QuanLyGoiKham()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            _goiKhamService = new GoiKhamService();
            _bw.DoWork += bw_DoWork;
            _bw.RunWorkerCompleted += bw_RunWorkerCompleted;
            _bw.ProgressChanged += bw_ProgressChanged;
            _bw.WorkerReportsProgress = true;
            btnThanhToanCaNhan.Visible = cmdKetThucGoi.Visible =  btnKichHoatGoiCaNhan.Visible = Utility.Coquyen("GOI_QUYEN_THANHTOAN");

        }

        private void bw_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar.Value = e.ProgressPercentage;
        }

        private void bw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (Success)
            {
                btnTimKiemTheoLo.PerformClick();
                Utility.ShowMsg("Cập nhật thành công");


            }
            else
            {
                Utility.ShowMsg("Cập nhật không thành công. Vui lòng thử lại", "Thông báo", MessageBoxIcon.Warning);
            }
        }

        private void bw_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {

                var option = new TransactionOptions();
                option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                option.Timeout = TimeSpan.FromMinutes(55);
                using (var scope = new TransactionScope(TransactionScopeOption.Required, option))
                {
                    // 1: Thêm gói theo lô
                    // 2: Xác nhân thanh toán gói theo lô
                    // 3: Kích hoạt gói theo lô
                    var workType = Utility.Int32Dbnull(e.Argument);
                    var i = 0;
                    switch (workType)
                    {
                        case 1:
                            var idGoiDVu = Utility.Int32Dbnull(cboDanhSachGoiTheoLo.Value);
                            var hieuLucTu = dtpHieuLucTuTheoLo.Value;
                            var hieuLucDen = dtpHieuLucDenTheoLo.Value;
                            var tienGoi = Utility.DecimaltoDbnull(_dtThongTinGoiKhamTheoLo.Rows[0]["TIEN_GOI"]);
                            var mienGiam = Utility.DecimaltoDbnull(_dtThongTinGoiKhamTheoLo.Rows[0]["MIEN_GIAM"]);
                            var giamTruBhyt = Utility.DecimaltoDbnull(_dtThongTinGoiKhamTheoLo.Rows[0]["GIAMTRU_BHYT"]);
                            foreach (GridEXRow row in grdDanhSachBNTheoLo.GetCheckedRows())
                            {
                                _goiKhamService.ThemGoiKhamChoBN(Utility.Int32Dbnull(row.Cells["Patient_ID"].Value),
                                                                 idGoiDVu, tienGoi, mienGiam, giamTruBhyt, hieuLucTu,
                                                                 hieuLucDen, txtSoLo.Text);
                                int percentage = (i + 1) * 100 / grdDanhSachBNTheoLo.GetCheckedRows().Count();
                                _bw.ReportProgress(percentage);
                                i++;
                            }
                            grdDanhSachBNTheoLo.MoveFirst();
                            TinhTongTienTheoLo();
                            break;

                        case 2:
                            foreach (DataRow row in _dtDanhSachBNTheoLo.Rows)
                            {
                                var patientId = Utility.Int32Dbnull(row["Patient_ID"]);
                                var patientCode = Utility.sDbnull(row["Patient_Code"]);
                                var hosStatus = Utility.ByteDbnull(row["Hos_Status"]);
                                var depositCode = "";
                                var ngayGioThanhToan = DateTime.Now;
                                var dtGoiKhamTheoBN = _goiKhamService.LayGoiKhamTheoBN(patientId, txtSoLo.Text);
                                foreach (DataRow dr in dtGoiKhamTheoBN.Rows)
                                {
                                    var idQly = Utility.Int32Dbnull(dr["ID_QLY"]);
                                    var idGoiDvu = Utility.Int32Dbnull(dr["ID_GOI_DVU"]);
                                    var tienThu = Utility.DecimaltoDbnull(dr["THANH_TIEN"]);
                                    _goiKhamService.ThanhToanGoi(idGoiDvu, idQly, patientId, patientCode,
                                                                 tienThu,
                                                                 3, hosStatus,
                                                                 depositCode, ngayGioThanhToan, cboDanhSachGoiTheoLo.Text);

                                    _goiKhamService.CapNhatTrangThaiThanhToan(idQly);
                                }

                                int percentage = (i + 1) * 100 / _dtDanhSachBNTheoLo.Rows.Count;
                                _bw.ReportProgress(percentage);
                                i++;
                            }
                            break;
                        case 3:
                            foreach (DataRow row in _dtDanhSachBNTheoLo.Rows)
                            {
                                var patientId = Utility.Int32Dbnull(row["Patient_ID"]);
                                var dtGoiKhamTheoBN = _goiKhamService.LayGoiKhamTheoBN(patientId, txtSoLo.Text);
                                foreach (DataRow dr in dtGoiKhamTheoBN.Rows)
                                {
                                    var idQly = Utility.Int32Dbnull(dr["ID_QLY"]);
                                    _goiKhamService.KichHoatGoiChoBN(idQly);
                                }
                                int percentage = (i + 1) * 100 / _dtDanhSachBNTheoLo.Rows.Count;
                                _bw.ReportProgress(percentage);
                                i++;
                            }
                            break;
                    }
                    scope.Complete();
                    Success = true;
                }
            }
            catch (Exception ex)
            {
                Success = false;
                Utility.ShowMsg(ex.Message);
            }
        }

        private void TinhTongTienTheoLo()
        {
            try
            {
                lblTongTienTheoLo.Text = string.Format("{0:#,##0}", _goiKhamService.LayTongTienTheoLo(txtSoLo.Text));
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private DataTable m_dtHinhThucTT;
        private void frm_QuanLyGoiKham_Load(object sender, EventArgs e)
        {
            try

            {
                lblTongTienTheoLo.Text = string.Empty;
                dtpHieuLucTuCaNhan.Value = DateTime.Now;
                dtpHieuLucDenCaNhan.Value = DateTime.Now;
                LoadDanhSachGoiKhamHieuLuc();
                txtPatient_Code.Focus();
                if (!string.IsNullOrEmpty(PatientCode))
                {
                    tabControl.TabPages["tabTheoLo"].TabVisible = false;
                    txtPatient_Code.Text = PatientCode;
                    SendKeys.Send("{ENTER}");
                    txtPatient_Code.ReadOnly = true;
                }
                txtGhiChu.LostFocus += txtGhiChu_LostFocus;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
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
                cboDanhSachGoiTheoLo.DataSource = _dtGoiKham.DefaultView;
                cboDanhSachGoiTheoLo.ValueMember = "ID_GOI_DVU";
                cboDanhSachGoiTheoLo.DisplayMember = "TEN_GOI_DVU";
                cboDanhSachGoiTheoLo.DataMember = "MA_GOI_DVU";
                if (_dtGoiKham.Rows.Count > 0)
                {
                    cboDanhSachGoiTheoLo.SelectedIndex = 0;
                }
                else
                {
                    Utility.ShowMsg("Chưa có danh mục gói trong hệ thống");
                    return;
                }
                txtdanhmucgoicanhan.Init(_dtGoiKham,
                    new List<string>()
                    {
                        GoikhamDanhsach.Columns.IdGoikham,
                        GoikhamDanhsach.Columns.MaGoikham,
                        GoikhamDanhsach.Columns.TenGoikham
                    });
                //cboDanhSachGoiCaNhan.DataSource = _dtGoiKham.DefaultView;
                //cboDanhSachGoiCaNhan.ValueMember = "ID_GOI_DVU";
                //cboDanhSachGoiCaNhan.DisplayMember = "TEN_GOI_DVU";
                //cboDanhSachGoiCaNhan.DataMember = "MA_GOI_DVU";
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

        private void frm_QuanLyGoiKham_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    Close();
                    break;
            }
        }

        private void btnKichHoatGoiCaNhan_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.AcceptQuestion(string.Format("Bạn có muốn kích hoạt gói {0} cho bệnh nhân {1} không ?",
                      Utility.sDbnull(grdGoiKhamCaNhan.GetValue("TEN_GOI_DVU")), txtPatient_Name.Text), "Thông báo", false))
                {
                    var option = new TransactionOptions();
                    option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                    option.Timeout = TimeSpan.FromMinutes(55);
                    using (var scope = new TransactionScope(TransactionScopeOption.Required, option))
                    {
                        var idQly = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("ID_QLY"));
                        _goiKhamService.KichHoatGoiChoBN(idQly);

                        grdGoiKhamCaNhan.SetValue("DaKichHoat", true);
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

        private void btnChonFileExcel_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }

        private void btnTimKiemTheoLo_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtSoLo.Text.Trim()))
                {
                    Utility.ShowMsg("Đề nghị nhập số lô");
                    return;
                }
                _dtDanhSachBNTheoLo = _goiKhamService.LayDanhSachKSKTheoLo(txtSoLo.Text);
                grdDanhSachBNTheoLo.DataSource = _dtDanhSachBNTheoLo;
                if (_dtDanhSachBNTheoLo.Rows.Count > 0)
                {
                    grdDanhSachBNTheoLo.CheckAllRecords();
                    grdDanhSachBNTheoLo.MoveFirst();
                    btnXacNhanThanhToanTheoLo.Enabled = _goiKhamService.LayXacNhanThanhToanTheoLo(txtSoLo.Text);
                    btnKichHoatGoiTheoLo.Enabled = _goiKhamService.LayXacNhanKichHoatTheoLo(txtSoLo.Text);
                    btnThemGoiTheoLo.Enabled = true;
                    TinhTongTienTheoLo();
                }
                else
                {
                    btnXacNhanThanhToanTheoLo.Enabled = false;
                    btnKichHoatGoiTheoLo.Enabled = false;
                    btnThemGoiTheoLo.Enabled = false;
                }
                //cmdDeleteLo.Enabled = true;
                //DataTable dtAssignDetail =
                //   SPs.NoitietLayAssigndetail(Utility.Int32Dbnull(grdData.GetValue("Assign_id"))).GetDataSet().Tables[0];
                //if (dtAssignDetail != null)
                //{
                //    Utility.SetDataSourceForDataGridEx(grdAssignDetail, dtAssignDetail, true, true, "1=1", "");
                //}
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }

        private void btnThemGoiCaNhan_Click(object sender, EventArgs e)
        {
            try
            {
                var idGoiDVu = Utility.Int32Dbnull(txtdanhmucgoicanhan.MyID,-1);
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
                    if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_TuNgay"])))
                    {
                        dtpHieuLucTuCaNhan.Value = Convert.ToDateTime(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_TuNgay"]).Date;
                        dtpHieuLucTuCaNhan.Enabled = false;
                    }
                    else
                    {
                        dtpHieuLucTuCaNhan.Value = DateTime.Now.Date;
                        dtpHieuLucTuCaNhan.Enabled = true;
                    }

                    if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_DenNgay"])))
                    {
                        dtpHieuLucDenCaNhan.Value = Convert.ToDateTime(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_DenNgay"]).Date;
                        dtpHieuLucDenCaNhan.Enabled = false;
                    }
                    else
                    {
                        dtpHieuLucDenCaNhan.Value = DateTime.Now.Date;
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
                        var tienGoi = Utility.DecimaltoDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["TIEN_GOI"]);
                        var mienGiam = Utility.DecimaltoDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["MIEN_GIAM"]);
                        var giamTruBhyt = Utility.DecimaltoDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["GIAMTRU_BHYT"]);
                        var idQly = _goiKhamService.ThemGoiKhamChoBN(Utility.Int32Dbnull(txtPatient_ID.Text), idGoiDVu,
                                                                     tienGoi, mienGiam, giamTruBhyt, hieuLucTu,
                                                                     hieuLucDen, null);

                        var newRow = _dtGoiKhamTheoBNCaNhan.NewRow();
                        newRow["ID_QLY"] = idQly;
                        newRow["ID_GOI_DVU"] = idGoiDVu;
                        newRow["MA_GOI_DVU"] = _dtThongTinGoiKhamCaNhan.Rows[0]["MA_GOI_DVU"];
                        newRow["TEN_GOI_DVU"] = txtdanhmucgoicanhan.Text;
                        newRow["THANH_TIEN"] = _dtThongTinGoiKhamCaNhan.Rows[0]["THANH_TIEN"];
                        newRow["TIEN_GOI"] = _dtThongTinGoiKhamCaNhan.Rows[0]["TIEN_GOI"];
                        newRow["MIEN_GIAM"] = _dtThongTinGoiKhamCaNhan.Rows[0]["MIEN_GIAM"];
                        newRow["GIAMTRU_BHYT"] = _dtThongTinGoiKhamCaNhan.Rows[0]["GIAMTRU_BHYT"];
                        newRow["HieuLuc_TuNgay"] = hieuLucTu;
                        newRow["HieuLuc_DenNgay"] = hieuLucDen;
                        newRow["DaKichHoat"] = false;
                        _dtGoiKhamTheoBNCaNhan.Rows.Add(newRow);
                        _dtGoiKhamTheoBNCaNhan.AcceptChanges();
                        grdGoiKhamCaNhan.UpdateData();
                        grdGoiKhamCaNhan.MoveLast();
                        scope.Complete();
                    }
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
                .And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(txtPatient_ID.Text, -1))
                .ExecuteSingle<KcbLuotkham>();
             return objPatientExam;
        }
        private void txtPatient_Code_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtPatient_Code.Text)) return;

                if (e.KeyCode == Keys.Enter)
                {
                    txtPatient_Code.Text = Utility.AutoFullPatientCode(txtPatient_Code.Text); ;

                    if (!string.IsNullOrEmpty(txtPatient_Code.Text))
                    {
                        CreatePatientExam(Utility.sDbnull(txtPatient_Code.Text));
                        var dtPatientInfo = _goiKhamService.LayThongTinBNTheoPatientCode(Utility.sDbnull(txtPatient_Code.Text), Utility.Int32Dbnull(objPatientExam.IdBenhnhan));
                        if (dtPatientInfo.Rows.Count > 0)
                        {
                            txtPatient_ID.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["Patient_ID"]);
                            txtPatient_Name.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["Patient_Name"]);
                            txtGioiTinh.Text = Utility.Int32Dbnull(dtPatientInfo.Rows[0]["Patient_Sex"], 0) == 0 ? "Nam" : "Nữ";
                            dtpNgaysinh.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["Patient_Birth"]);
                            txtYear_Of_Birth.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["Year_Of_Birth"]);
                            txtTuoi.Text = Utility.sDbnull(Utility.Int32Dbnull(globalVariables.SysDate.Year) -
                                                                   Utility.Int32Dbnull(txtYear_Of_Birth.Text));
                            _hosStatus = Utility.ByteDbnull(dtPatientInfo.Rows[0]["Hos_Status"]);
                            switch (_hosStatus)
                            {
                                case 1:
                                    txtHosStatus.Text = "Nội trú";
                                    break;
                                case 0:
                                    txtHosStatus.Text = "Ngoại trú";
                                    break;
                                case 2:
                                    txtHosStatus.Text = "Ra viện";
                                    break;
                            }
                            txtDiaChi.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["Patient_Addr"]);
                            txtObjectType_Name.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["ObjectType_Name"]);
                            txtBHTT.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["Discount_Rate"]);
                            txtSoBHYT.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["Insurance_Num"]);
                            txtSoTheBN.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["So_TheBN"]);
                            dtpBHYTToDate.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["Insurance_ToDate"]);
                            dtNgayKhamLai.Text = Utility.sDbnull(dtPatientInfo.Rows[0]["NGAY_KHAM_LAI"]);
                            if (Utility.Int32Dbnull(dtPatientInfo.Rows[0]["SO_NGAY"]) > 0) dtNgayKhamLai.Enabled = true;
                            else
                            {
                                dtNgayKhamLai.Enabled = false;
                            }

                            _dtGoiKhamTheoBNCaNhan = _goiKhamService.LayGoiKhamTheoBN(Utility.Int32Dbnull(txtPatient_ID.Text), "-1");
                            grdGoiKhamCaNhan.DataSource = _dtGoiKhamTheoBNCaNhan;

                            btnThemGoiCaNhan.Enabled = true;
                            txtGhiChu.Enabled = true;
                        }
                        else
                        {
                            btnThemGoiCaNhan.Enabled = false;
                            txtGhiChu.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }

        private void txtPatient_ID_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtPatient_ID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }
        DataTable dtChiTietGoiKhamCaNhan = new DataTable();
        private void grdGoiKhamCaNhan_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (grdGoiKhamCaNhan.CurrentRow == null || grdGoiKhamCaNhan.CurrentRow.RowType != RowType.Record)
                {
                    grdChiTietGoiKhamCaNhan.DataSource = null;
                    grdLichSuThanhToanCaNhan.DataSource = null;
                    btnInChiTietGoi.Enabled = false;
                    return;
                }
                btnInChiTietGoi.Enabled = true;
                var idQly = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("ID_QLY"));
                var idGoiDvu = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("ID_GOI_DVU"));
                dtChiTietGoiKhamCaNhan = _goiKhamService.LayChiTietGoiKhamTheoBn(idGoiDvu, Utility.Int32Dbnull(txtPatient_ID.Text), idQly);
                if (dtChiTietGoiKhamCaNhan != null && dtChiTietGoiKhamCaNhan.Rows.Count > 0)
                {
                    if (!dtChiTietGoiKhamCaNhan.Columns.Contains("Tong_tien"))
                        dtChiTietGoiKhamCaNhan.Columns.AddRange(new DataColumn[] { new DataColumn("Tong_tien", typeof(decimal)), new DataColumn("Tong_tien_Chuachidinh", typeof(decimal)), new DataColumn("Tong_tien_Dachidinh", typeof(decimal)) });
                    foreach (DataRow dr in dtChiTietGoiKhamCaNhan.Rows)
                    {
                        dr["Tong_tien"] = Utility.DecimaltoDbnull(dr["SO_LUONG"], 0) * Utility.DecimaltoDbnull(dr["DON_GIA"], 0);
                        dr["Tong_tien_Chuachidinh"] = Utility.DecimaltoDbnull(dr["SO_LUONG_CON_LAI"], 0) * Utility.DecimaltoDbnull(dr["DON_GIA"], 0);
                        dr["Tong_tien_Dachidinh"] = Utility.DecimaltoDbnull(dr["Tong_tien"]) - Utility.DecimaltoDbnull(dr["Tong_tien_Chuachidinh"]);
                    }
                }
                grdChiTietGoiKhamCaNhan.DataSource = dtChiTietGoiKhamCaNhan;


                _dtLichSuThanhToanCaNhan = _goiKhamService.LayLichSuThanhToanGoi(idQly);
                grdLichSuThanhToanCaNhan.DataSource = _dtLichSuThanhToanCaNhan;

                if (grdLichSuThanhToanCaNhan.GetRows().Any())
                {
                    var daKichHoat = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("DaKichHoat"), 0);
                    var daketthuc = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("DaKetThuc"), 0);
                    btnKichHoatGoiCaNhan.Enabled = daKichHoat != 1;
                    cmdKetThucGoi.Enabled = daKichHoat  == 1 && daketthuc == 0;
                }
                else
                {
                    btnKichHoatGoiCaNhan.Enabled = false;
                    cmdKetThucGoi.Enabled = false;
                }

                txtGhiChu.Text = Utility.sDbnull(grdGoiKhamCaNhan.GetValue("GHI_CHU"));
                txtThanhTien.Text = Utility.sDbnull(grdGoiKhamCaNhan.GetValue("THANH_TIEN"));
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
        private void btnThanhToanCaNhan_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.AcceptQuestion(string.Format("Bạn có muốn thanh toán {0} VNĐ cho gói khám {1} của bệnh nhân {2} với phương thức là {3} không ?",
                    txtTienThu.Text, Utility.sDbnull(grdGoiKhamCaNhan.GetValue("TEN_GOI_DVU")), txtPatient_Name.Text, txtPttt.Text), "Thông báo", false))
                {
                    var idGoiDvu = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("ID_GOI_DVU"));
                    var idQly = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("ID_QLY"));
                    var option = new TransactionOptions();
                    option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                    option.Timeout = TimeSpan.FromMinutes(55);
                    using (var scope = new TransactionScope(TransactionScopeOption.Required, option))
                    {
                        long idTamung = -1;
                        _goiKhamService.ThanhToanGoi(idGoiDvu, idQly, Utility.Int32Dbnull(txtPatient_ID.Text), txtPatient_Code.Text,
                                                     Utility.DecimaltoDbnull(txtTienThu.Text),
                                                     Utility.sDbnull(txtPttt.myCode), _hosStatus,
                                                      ngayGioThanhToan, Utility.sDbnull(txtGhiChuTamUng.Text), ref idTamung);
                        if (idTamung > 0)
                        {
                            var newRow = _dtLichSuThanhToanCaNhan.NewRow();
                            newRow["id"] = idTamung;
                            newRow["ma_luotkham"] = txtPatient_Code.Text;
                            newRow["ma_luotkham"] = txtPatient_Code.Text;
                            newRow["ma_luotkham"] = txtPatient_Code.Text;
                            newRow["ngay_tamung"] = ngayGioThanhToan;
                            newRow["ToTalMoney"] = txtTienThu.Text;
                            newRow["HinhThucThanhToan"] = txtPttt.Text;
                            _dtLichSuThanhToanCaNhan.Rows.Add(newRow);
                            _dtLichSuThanhToanCaNhan.AcceptChanges();
                            grdGoiKhamCaNhan.UpdateData();
                            grdGoiKhamCaNhan_SelectionChanged(sender, e);
                            _goiKhamService.CapNhatTrangThaiThanhToan(idQly);

                            scope.Complete();
 
                        }
                        else
                        {
                            
                        }
                      
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }

        private void txtThanhTien_TextChanged(object sender, EventArgs e)
        {
            Utility.FormatCurrencyHIS(txtThanhTien);
        }

        private void txtTienConlai_TextChanged(object sender, EventArgs e)
        {
            Utility.FormatCurrencyHIS(txtTienConlai);
        }

        private void txtTienThu_TextChanged(object sender, EventArgs e)
        {
            if (Utility.DecimaltoDbnull(txtTienThu.Text) > Utility.DecimaltoDbnull(txtTienConlai.Text))
            {
                txtTienThu.Text = txtTienConlai.Text;
            }
            Utility.FormatCurrencyHIS(txtTienThu);
        }

        private void dtpHieuLucTuCaNhan_ValueChanged(object sender, EventArgs e)
        {
        }

        private void dtpHieuLucDenCaNhan_ValueChanged(object sender, EventArgs e)
        {
        }

        private void dtpHieuLucTuTheoLo_ValueChanged(object sender, EventArgs e)
        {
        }

        private void dtpHieuLucDenTheoLo_ValueChanged(object sender, EventArgs e)
        {
        }

        private void txtPatient_Code_TextChanged(object sender, EventArgs e)
        {
            btnThemGoiCaNhan.Enabled = false;
        }

        private void cboDanhSachGoiTheoLo_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                var idGoiDvu = Utility.Int32Dbnull(cboDanhSachGoiTheoLo.Value);
                _dtThongTinGoiKhamTheoLo = _goiKhamService.LayThongTinGoiKham(idGoiDvu);
                if (_dtThongTinGoiKhamTheoLo.Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamTheoLo.Rows[0]["HieuLuc_TuNgay"])))
                    {
                        dtpHieuLucTuTheoLo.Value = Convert.ToDateTime(_dtThongTinGoiKhamTheoLo.Rows[0]["HieuLuc_TuNgay"]).Date;
                        dtpHieuLucTuTheoLo.Enabled = false;
                    }
                    else
                    {
                        dtpHieuLucTuTheoLo.Value = DateTime.Now.Date;
                        dtpHieuLucTuTheoLo.Enabled = true;
                    }

                    if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamTheoLo.Rows[0]["HieuLuc_DenNgay"])))
                    {
                        dtpHieuLucDenTheoLo.Value = Convert.ToDateTime(_dtThongTinGoiKhamTheoLo.Rows[0]["HieuLuc_DenNgay"]).Date;
                        dtpHieuLucDenTheoLo.Enabled = false;
                    }
                    else
                    {
                        dtpHieuLucDenTheoLo.Value = DateTime.Now.Date;
                        dtpHieuLucDenTheoLo.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }

        private void btnThemGoiTheoLo_Click(object sender, EventArgs e)
        {
            try
            {
                if (!grdDanhSachBNTheoLo.GetCheckedRows().Any())
                {
                    Utility.ShowMsg("Bạn phải chọn ít nhất 1 bệnh nhân để thêm gói.");
                    return;
                }

                if (dtpHieuLucTuTheoLo.Value.Date > dtpHieuLucDenTheoLo.Value.Date)
                {
                    Utility.ShowMsg("Ngày hiệu lực từ đang lớn hơn ngày hiệu lực đến, bạn cần chỉnh sửa lại");
                    dtpHieuLucDenTheoLo.Focus();
                    return;
                }

                if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn thêm gói khám {0} cho {1} bệnh nhân không ?",
                        Utility.sDbnull(cboDanhSachGoiTheoLo.Text), grdDanhSachBNTheoLo.GetCheckedRows().Count()), "Thông báo", false))
                {

                    if (!_bw.IsBusy)
                    {
                        _bw.RunWorkerAsync(1);
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }

        private void grdDanhSachBNTheoLo_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (grdDanhSachBNTheoLo.CurrentRow == null || grdDanhSachBNTheoLo.CurrentRow.RowType != RowType.Record)
                {
                    grdGoiKhamTheoLo.DataSource = null;
                    return;
                }

                _dtGoiKhamTheoBNTheoLo = _goiKhamService.LayGoiKhamTheoBN(Utility.Int32Dbnull(grdDanhSachBNTheoLo.GetValue("Patient_ID")), txtSoLo.Text);
                if (_dtGoiKhamTheoBNTheoLo.Rows.Count > 0)
                {
                    grdGoiKhamTheoLo.DataSource = _dtGoiKhamTheoBNTheoLo;
                }
                else
                {
                    grdGoiKhamTheoLo.DataSource = null;
                    grdChiTietGoiKhamTheoLo.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void grdGoiKhamTheoLo_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (grdGoiKhamTheoLo.CurrentRow == null || grdGoiKhamTheoLo.CurrentRow.RowType != RowType.Record)
                {
                    grdChiTietGoiKhamTheoLo.DataSource = null;
                    return;
                }
                //var idQly = Utility.Int32Dbnull(grdGoiKhamTheoLo.GetValue("ID_QLY"));
                var idGoiDvu = Utility.Int32Dbnull(grdGoiKhamTheoLo.GetValue("ID_GOI_DVU"));
                var dtChiTietGoiKhamTheoLo = _goiKhamService.LayChiTietGoiKhamTheoBn(idGoiDvu, Utility.Int32Dbnull( grdDanhSachBNTheoLo.GetValue(  "Patient_ID")),-1);
                grdChiTietGoiKhamTheoLo.DataSource = dtChiTietGoiKhamTheoLo.Rows.Count > 0
                                                         ? dtChiTietGoiKhamTheoLo
                                                         : null;


            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void btnXacNhanThanhToanTheoLo_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.AcceptQuestion(string.Format("Bạn có muốn xác nhận thanh toán cho toàn bộ bệnh nhân có gói trong lô {0} không ?", txtSoLo.Text), "Thông báo", false))
                {
                    if (!_bw.IsBusy)
                    {
                        // 2: Xác nhận thanh toán theo lô
                        _bw.RunWorkerAsync(2);
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void btnKichHoatGoiTheoLo_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.AcceptQuestion(string.Format("Bạn có muốn kích hoạt cho toàn bộ bệnh nhân trong lô {0} không ?", txtSoLo.Text), "Thông báo", false))
                {
                    if (!_bw.IsBusy)
                    {
                        // 3: Kích hoạt theo lô
                        _bw.RunWorkerAsync(3);
                    }
                    btnTimKiemTheoLo.PerformClick();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void tabControl_SelectedTabChanged(object sender, Janus.Windows.UI.Tab.TabEventArgs e)
        {
            switch (e.Page.Key)
            {
                case "tabCaNhan":
                    txtPatient_Code.Focus();
                    txtPatient_Code.SelectAll();
                    break;
                case "tabTheoLo":
                    txtSoLo.Focus();
                    txtSoLo.SelectAll();
                    break;
            }
        }

        private void tsmiXoaGoi_Click(object sender, EventArgs e)
        {
            try
            {
                ToolStripItem menuItem = sender as ToolStripItem;
                if (menuItem != null)
                {
                    // Retrieve the ContextMenuStrip that owns this ToolStripItem
                    ContextMenuStrip owner = menuItem.Owner as ContextMenuStrip;
                    if (owner != null)
                    {
                        // Get the control that is displaying this context menu
                        var grd = (GridEX)owner.SourceControl;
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
                                    return ;
                                }
                                if (Utility.AcceptQuestion(string.Format("Bạn có muốn xóa gói khám {0} của bệnh nhân {1} không?",
                                    Utility.sDbnull(grd.GetValue("TEN_GOI_DVU")), txtPatient_Name.Text), "Thông báo", false))
                                {
                                    XoaGoiKhamCuaBN(grd);
                                }

                            }
                        }
                        else if (grd.Name == grdGoiKhamTheoLo.Name)
                        {
                            if (KiemTraGoiChuaSuDung(grdChiTietGoiKhamTheoLo))
                            {
                                if (Utility.AcceptQuestion(string.Format("Bạn có muốn xóa gói khám {0} của bệnh nhân {1} không?",
                                    Utility.sDbnull(grd.GetValue("TEN_GOI_DVU")), Utility.sDbnull(grdDanhSachBNTheoLo.GetValue("Patient_Name"))), "Thông báo", false))
                                {
                                    XoaGoiKhamCuaBN(grd);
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

        private void XoaGoiKhamCuaBN(GridEX grd)
        {
            try
            {
                var idQly = Utility.Int32Dbnull(grd.GetValue("ID_QLY"));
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

        private bool KiemTraGoiChuaSuDung(GridEX grd)
        {
            foreach (GridEXRow row in grd.GetRows())
            {
                var soLuong = Utility.Int32Dbnull(row.Cells["SO_LUONG"].Value);
                var soLuongConLai = Utility.Int32Dbnull(row.Cells["SO_LUONG_CON_LAI"].Value);
                var tenDichVu = Utility.sDbnull(row.Cells["ServiceDetail_Name"].Value);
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
        private void btnInChiTietGoi_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = _goiKhamService.LayPhieuQuanLyCrpt(Utility.Int32Dbnull(txtPatient_ID.Text), Utility.sDbnull(txtPatient_Code.Text),
                                                            Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("ID_GOI_DVU")));
                var sMoneyByLetter = new MoneyByLetter();
                if (!dt.Columns.Contains("sMoneyLetter"))
                {
                    dt.Columns.Add("sMoneyLetter");
                }
                foreach (DataRow row in dt.Rows)
                {
                    row["sMoneyLetter"] = sMoneyByLetter.sMoneyToLetter(Utility.sDbnull(row["THANH_TIEN"], "0"));
                }
                GoikhamBussiness.InPhieuQuanLyGoi(dt, Utility.GetDefaultPrinter(), DateTime.Now);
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
                int id_loai_thanhtoan = Utility.Int32Dbnull(grdLichSuThanhToanCaNhan.GetValue("id_loai_thanhtoan"),0);
                if (id_loai_thanhtoan == 0)
                {
                    XoaThanhToanGoi();
                }
                else
                {
                    
                }
              
            }
        }
        private void XoaThanhToanGoi()
        {

            int depositId = Utility.Int32Dbnull(grdLichSuThanhToanCaNhan.GetValue("Deposit_ID"));
            var idQly = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("ID_QLY"));

            NoitruTamung objDeposit = NoitruTamung.FetchByID(depositId);
            if (objDeposit != null)
            {
                if (!globalVariables.IsAdmin)
                {
                    if (Utility.Int32Dbnull(objDeposit.TrangThai) == 1)
                    {
                        Utility.ShowMsg("Bản ghi này đã được chốt, mời bạn xem lại", "Thông báo", MessageBoxIcon.Error);
                        return;
                    }
                }
                var objHoadonLog = new Select().From(HoadonLog.Schema)
                                      .Where(HoadonLog.Columns.IdThanhtoan).IsEqualTo(objDeposit.Id)
                                      .And(HoadonLog.Columns.TrangThai).IsEqualTo(0)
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
                                _goiKhamService.HuyThanhToanGoi(objDeposit, "Hủy đăng ký gói");
                                _goiKhamService.CapNhatTrangThaiHuyThanhToan(idQly);
                                DataRow[] arrDr = _dtLichSuThanhToanCaNhan.Select("Deposit_ID=" + depositId);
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
        Int16 HinhthucTT = 0;
        Int16 IdNganHang = -1;
        private void tsmChuyenHTTT_Click(object sender, EventArgs e)
        {
            int Deposit_ID = Utility.Int32Dbnull(grdLichSuThanhToanCaNhan.GetValue("Deposit_ID"));
            string Deposit_Code = Utility.sDbnull(grdLichSuThanhToanCaNhan.GetValue("Deposit_Code"));
            if (Deposit_ID > -1)
            {
                if (!Utility.isValidGrid(grdLichSuThanhToanCaNhan)) return;
                v_Payment_ID = Utility.Int32Dbnull(grdLichSuThanhToanCaNhan.CurrentRow.Cells[KcbThanhtoan.Columns.IdThanhtoan].Value, -1);
                //frm_PhanbotientheoPTTT _PhanbotientheoPTTT = new frm_PhanbotientheoPTTT(v_Payment_ID);
                //_PhanbotientheoPTTT.ShowDialog();

            }
        }

        private void cmdKetThucGoi_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.AcceptQuestion(string.Format("Bạn có muốn kết thúc gói {0} cho bệnh nhân {1} không ?",
                    Utility.sDbnull(grdGoiKhamCaNhan.GetValue("TEN_GOI_DVU")), txtPatient_Name.Text), "Thông báo", false))
                    
                {
                    var option = new TransactionOptions();
                    option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                    option.Timeout = TimeSpan.FromMinutes(55);
                    using (var scope = new TransactionScope(TransactionScopeOption.Required, option))
                    {
                        var idQly = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("ID_QLY"));
                        _goiKhamService.KetThucGoiChoBN(idQly);
                        grdGoiKhamCaNhan.SetValue("DaKetThuc", true);
                        grdGoiKhamCaNhan.UpdateData();
                        _dtGoiKhamTheoBNCaNhan.AcceptChanges();
                        THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Kết thúc gói khám, id gói: {0}, mã bệnh nhân : {1}, Mã lần khám:{2}", idQly, txtPatient_ID.Text, txtPatient_Code.Text), action.Update, "UI");
                        scope.Complete();
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
            }
        }

        private void txtdanhmucgoicanhan_TextChanged(object sender, EventArgs e)
        {
            var idGoiDVu = Utility.Int32Dbnull(txtdanhmucgoicanhan.MyID, -1);
            _dtThongTinGoiKhamCaNhan = _goiKhamService.LayThongTinGoiKham(idGoiDVu);
            if (_dtThongTinGoiKhamCaNhan.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_TuNgay"])))
                {
                    dtpHieuLucTuCaNhan.Value = Convert.ToDateTime(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_TuNgay"]).Date;
                    dtpHieuLucTuCaNhan.Enabled = false;
                }
                else
                {
                    dtpHieuLucTuCaNhan.Value = DateTime.Now.Date;
                    dtpHieuLucTuCaNhan.Enabled = true;
                }

                if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_DenNgay"])))
                {
                    dtpHieuLucDenCaNhan.Value = Convert.ToDateTime(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_DenNgay"]).Date;
                    dtpHieuLucDenCaNhan.Enabled = false;
                }
                else
                {
                    dtpHieuLucDenCaNhan.Value = DateTime.Now.Date;
                    dtpHieuLucDenCaNhan.Enabled = true;
                }
            }
        }

        private void cmdInTamUng_Click(object sender, EventArgs e)
        {
            INPHIEU_TAMUNG();
        }
        private void INPHIEU_TAMUNG()
        {
            try
            {

                int Deposit_ID = Utility.Int32Dbnull(grdLichSuThanhToanCaNhan.GetValue(NoitruTamung.Columns.IdTamung));
                NoitruTamung objDeposit = NoitruTamung.FetchByID(Deposit_ID);
                if (objDeposit != null)
                {
                    DataTable m_dtReportTamUng = noitru_TamungHoanung.NoitruInphieutamung(Deposit_ID);
                    noitru_TamungHoanung.InphieuTamung(m_dtReportTamUng, THU_VIEN_CHUNG.GetSysDateTime(), 1);

                }

            }
            catch (Exception exception)
            {

                if (globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(exception.ToString());
                }
            }

        }

        private void grdChiTietGoiKhamCaNhan_FormattingRow(object sender, RowLoadEventArgs e)
        {

        }
        private KcbThanhtoan CreatePayment_Khac()
        {

            var objPayment = new KcbThanhtoan();
            objPayment.MaLuotkham = Utility.sDbnull(objPatientExam.MaLuotkham, "");
            objPayment.IdBenhnhan = Utility.Int32Dbnull(objPatientExam.IdBenhnhan);
            objPayment.NgayTao = THU_VIEN_CHUNG.GetSysDateTime();
            objPayment.NguoiTao =globalVariables.UserName;
            objPayment.TrangthaiChot = 0;
            objPayment.MaThanhtoan = THU_VIEN_CHUNG.TaoMathanhtoan(THU_VIEN_CHUNG.GetSysDateTime());
            objPayment.NgayThanhtoan = THU_VIEN_CHUNG.GetSysDateTime();
            objPayment.IdNhanvienThanhtoan = globalVariables.gv_intIDNhanvien;
            objPayment.IpMaytao = THU_VIEN_CHUNG.GetIP4Address();
            objPayment.KieuThanhtoan = radNgoaiTru.Checked ? Utility.ByteDbnull(KieuThanhToan.ThuChiKhacNgoaiTru) : Utility.ByteDbnull(KieuThanhToan.ThuChiKhacNoiTru);
            return objPayment;
        }
        private KcbThanhtoanChitiet[] CreateArrayObjectPaymentDetail_Khac()
        {
            int idx = 0;


            var ObjectArrayPaymentDetail = new KcbThanhtoanChitiet[1];
            //ObjectArrayPaymentDetail[idx] = new KcbThanhtoanChitiet();
            //ObjectArrayPaymentDetail[idx].PaymentId = -1;
            //ObjectArrayPaymentDetail[idx].Quantity = Utility.DoubletoDbnull(1);
            //ObjectArrayPaymentDetail[idx].OriginPrice = Utility.DecimaltoDbnull(txtSoTien.Text);
            //ObjectArrayPaymentDetail[idx].SurchargePrice = Utility.DecimaltoDbnull(0);
            //ObjectArrayPaymentDetail[idx].ServiceId = Utility.Int16Dbnull(-1);
            //ObjectArrayPaymentDetail[idx].IsCancel = 0;
            //ObjectArrayPaymentDetail[idx].PaymentTypeId = Utility.ByteDbnull(KieuLoaiThanhToan.ChiPhiThem);
            //ObjectArrayPaymentDetail[idx].IsPayment = 1;
            //ObjectArrayPaymentDetail[idx].Id = -1;
            //ObjectArrayPaymentDetail[idx].ThuTuIn = -1;
            //ObjectArrayPaymentDetail[idx].DepartmentId = -1;
            //ObjectArrayPaymentDetail[idx].DoctorAssignId = -1;
            //ObjectArrayPaymentDetail[idx].ServiceDetailName = Utility.sDbnull(txtLyDoKhac.Text).Trim();
            //ObjectArrayPaymentDetail[idx].TenHienThi = Utility.sDbnull(txtLyDoKhac.Text).Trim();
            //ObjectArrayPaymentDetail[idx].IdDetail = -1;
            //ObjectArrayPaymentDetail[idx].MaKieuTtoan = BusinessHelper.MaKieuThanhToan(Utility.Int32Dbnull(KieuLoaiThanhToan.ChiPhiThem));
            //ObjectArrayPaymentDetail[idx].ServiceDetailId = Utility.Int16Dbnull(-1);
            //ObjectArrayPaymentDetail[idx].TienBnTra = Utility.DecimaltoDbnull(txtSoTien.Text);
            //ObjectArrayPaymentDetail[idx].PTramBh = Utility.DecimaltoDbnull(0);
            //ObjectArrayPaymentDetail[idx].MaDv = "DV";
            //ObjectArrayPaymentDetail[idx].NoiTru = Utility.ByteDbnull(radNgoaiTru.Checked ? 0 : 1);
            //ObjectArrayPaymentDetail[idx].TrongGoi = Utility.ByteDbnull(0);
            //ObjectArrayPaymentDetail[idx].NguoiTao = globalVariables.UserName;
            //ObjectArrayPaymentDetail[idx].NgayTao = BusinessHelper.GetSysDateTime();
            //ObjectArrayPaymentDetail[idx].IpMacTao = BusinessHelper.GetMACAddress();
            //ObjectArrayPaymentDetail[idx].IpMayTao = BusinessHelper.GetIP4Address();
            //ObjectArrayPaymentDetail[idx].PtramCkhau = Utility.DecimaltoDbnull(0);
            //ObjectArrayPaymentDetail[idx].DonViTinh = Utility.chuanhoachuoi("Lượt");
            //ObjectArrayPaymentDetail[idx].IdGoiDvu =  Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("ID_QLY"));
            return ObjectArrayPaymentDetail;

        }
        private KcbThanhtoan CreatePaymentHuy_Khac()
        {
            var objPayment = new KcbThanhtoan();
            //objPayment.PatientCode = Utility.sDbnull(objPatientExam.PatientCode, "");
            //objPayment.PatientId = Utility.Int32Dbnull(objPatientExam.PatientId);
            //objPayment.CreatedDate = BusinessHelper.GetSysDateTime();
            //objPayment.CreatedBy = globalVariables.UserName;
            //objPayment.Status = 1;
            //objPayment.PaymentCode = BusinessHelper.GeneratePaymentCode(BusinessHelper.GetSysDateTime(), 0);
            //objPayment.PaymentDate = BusinessHelper.GetSysDateTime();
            //objPayment.StaffId = globalVariables.gv_StaffID;
            //objPayment.IpMayTao = BusinessHelper.GetIP4Address();
            //objPayment.IpMacTao = BusinessHelper.GetMACAddress();
            //objPayment.MaCoSo = globalVariables.MA_COSO;
            //objPayment.MaKhoaThien = globalVariables.MA_KHOA_THIEN;
            //objPayment.NguoiIn = string.Empty;
            //objPayment.TrongGoi = 0;
            //objPayment.DaIn = 0;
            //objPayment.KieuThanhToan = radNgoaiTru.Checked ? Utility.Int32Dbnull(KieuThanhToan.Thu_Chi_Khac_NgoaiTru) : Utility.Int32Dbnull(KieuThanhToan.Thu_Chi_Khac_NoiTru);
            return objPayment;
        }
        private KcbThanhtoanChitiet[] CreateArrayObjectPaymentDetailHuy_Khac()
        {
            int idx = 0;
            var objectArrayPaymentDetail = new KcbThanhtoanChitiet[1];
            //objectArrayPaymentDetail[idx] = new KcbThanhtoanChitiet();
            //objectArrayPaymentDetail[idx].PaymentId = -1;
            //objectArrayPaymentDetail[idx].Quantity = Utility.DoubletoDbnull(1);
            //objectArrayPaymentDetail[idx].OriginPrice = Utility.DecimaltoDbnull(txtSoTien.Text);
            //objectArrayPaymentDetail[idx].SurchargePrice = Utility.DecimaltoDbnull(0);
            //objectArrayPaymentDetail[idx].ServiceId = Utility.Int16Dbnull(-1);
            //objectArrayPaymentDetail[idx].IsCancel = 1;
            //objectArrayPaymentDetail[idx].PaymentTypeId = Utility.ByteDbnull(KieuLoaiThanhToan.ChiPhiThem);
            //objectArrayPaymentDetail[idx].IsPayment = 1;
            //objectArrayPaymentDetail[idx].Id = -1;
            //objectArrayPaymentDetail[idx].ThuTuIn = -1;
            //objectArrayPaymentDetail[idx].DepartmentId = -1;
            //objectArrayPaymentDetail[idx].DoctorAssignId = -1;
            //objectArrayPaymentDetail[idx].ServiceDetailName = Utility.sDbnull(txtLyDoKhac.Text).Trim();
            //objectArrayPaymentDetail[idx].TenHienThi = Utility.sDbnull(txtLyDoKhac.Text).Trim();
            //objectArrayPaymentDetail[idx].IdDetail = -1;
            //objectArrayPaymentDetail[idx].MaKieuTtoan = BusinessHelper.MaKieuThanhToan(Utility.Int32Dbnull(KieuLoaiThanhToan.TraLaiTien));
            //objectArrayPaymentDetail[idx].ServiceDetailId = Utility.Int16Dbnull(-1);
            //objectArrayPaymentDetail[idx].TienBnTra = Utility.DecimaltoDbnull(0);
            //objectArrayPaymentDetail[idx].PTramBh = Utility.DecimaltoDbnull(0);
            //objectArrayPaymentDetail[idx].MaDv = "DV";
            //objectArrayPaymentDetail[idx].NoiTru = Utility.ByteDbnull(radNgoaiTru.Checked ? 0 : 1);
            //objectArrayPaymentDetail[idx].TrongGoi = Utility.ByteDbnull(0);
            //objectArrayPaymentDetail[idx].NguoiTao = globalVariables.UserName;
            //objectArrayPaymentDetail[idx].NgayTao = BusinessHelper.GetSysDateTime();
            //objectArrayPaymentDetail[idx].IpMacTao = BusinessHelper.GetMACAddress();
            //objectArrayPaymentDetail[idx].IpMayTao = BusinessHelper.GetIP4Address();
            //objectArrayPaymentDetail[idx].PtramCkhau = Utility.DecimaltoDbnull(0);
            //objectArrayPaymentDetail[idx].DonViTinh = Utility.chuanhoachuoi("Lượt");
            //objectArrayPaymentDetail[idx].TienTraLai = Utility.DecimaltoDbnull(txtSoTien.Text);
            //objectArrayPaymentDetail[idx].IdGoiDvu = Utility.Int32Dbnull(grdGoiKhamCaNhan.GetValue("ID_QLY"));
            return objectArrayPaymentDetail;
        }

        private void cmdThanhToanThuChiKhac_Click(object sender, EventArgs e)
        {
            if (grdGoiKhamCaNhan.CurrentRow == null || grdGoiKhamCaNhan.CurrentRow.RowType != RowType.Record)
            {
                return;
            }
            string patientCode = txtPatient_Code.Text;
            objPatientExam = CreatePatientExam(patientCode);
            if (objPatientExam != null )
            {
                //Thu thêm chi phí khác
                if (radThu.Checked)
                {
                    //string returnmessage = string.Empty;
                    //KcbThanhtoan objPayment = CreatePayment_Khac();
                    //HoadonLog objLHoadonLog = null;
                    //var actionResult = new VienPhiThanhToan().VienPhiThanhToanNgoaiTru(false,
                    //     Utility.DecimaltoDbnull(txtSoTien.Text), objPayment, objPatientExam,
                    //     CreateArrayObjectPaymentDetail_Khac(), ref returnmessage, null, objMienGiamThanhtoans, Utility.sDbnull(""));
                    //switch (actionResult)
                    //{
                    //    case ActionResult.Success:
                    //        Utility.ShowMsg("Thanh toán thành công", "Thông báo");
                    //        v_Payment_ID = Utility.Int32Dbnull(objPayment.PaymentId);
                    //        if (m_dtHinhThucTT.Rows.Count > 0)
                    //        {
                    //            var queryHinhThuc =
                    //                from chonNganHang in m_dtHinhThucTT.Copy().AsEnumerable().Cast<DataRow>()
                    //                where
                    //                    Utility.Int32Dbnull(chonNganHang["IdHinhThuc"]) ==
                    //                    Utility.Int32Dbnull(cbohinhthucthukhac.SelectedValue)
                    //                select chonNganHang;

                    //            if (queryHinhThuc.Any())
                    //            {
                    //                DataRow drHinhThuc = queryHinhThuc.FirstOrDefault();
                    //                if (drHinhThuc != null)
                    //                {
                    //                    if (Utility.Int16Dbnull(drHinhThuc["MoTa"], 0) == 1)
                    //                    {
                    //                        FrmPhanBoSoTienThanhToan frm = new FrmPhanBoSoTienThanhToan();
                    //                        frm.IDThanhtoan = v_Payment_ID;
                    //                        frm.MaPhieuThanhToan = Utility.sDbnull(objPayment.PaymentCode);
                    //                        frm.NgayThanhtoan = Convert.ToDateTime(objPayment.PaymentDate);
                    //                        frm.NguoiThanhToan = Utility.sDbnull(globalVariables.UserName);
                    //                        frm.TongTien = Utility.DecimaltoDbnull(objPayment.SoTienThanhtoan);
                    //                        frm.IDHinhthuc = Utility.Int32Dbnull(cboHinhThucThanhToan.SelectedValue);
                    //                        frm.PatientCode = Utility.sDbnull(objPatientExam.PatientCode, "");
                    //                        frm.PatientName = Utility.sDbnull(txtPatient_Name.Text);
                    //                        frm.ShowDialog();
                    //                    }
                    //                }
                    //            }
                    //        }
                    //        Utility.GotoNewRowJanus(grdLichSuThanhToanCaNhan, TPayment.Columns.PaymentId, Utility.sDbnull(v_Payment_ID, "-1"));
                    //        break;
                    //    case ActionResult.NotExistedRecord:
                    //        Utility.ShowMsg("Không tồn tại  bản ghi, hoặc bản ghi đã bị thay đổi, đã thanh toán\n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Error);
                    //        break;
                    //    case ActionResult.Error:
                    //        Utility.ShowMsg("Lỗi trong quá trình thanh toán", "Thông báo lỗi", MessageBoxIcon.Error);
                    //        break;
                    //}
                }
                // chi chi phí khác
                if (radChi.Checked)
                {
                    //string returnmessage = string.Empty;
                    //TPayment objPayment = CreatePaymentHuy_Khac();
                    //TMienGiamThanhtoan[] objMienGiamThanhtoans = null;
                    //LHoadonLog objLHoadonLog = null;
                    //ActionResult actionResult = new VienPhiThanhToan().VienPhiThanhToanNgoaiTru(false,
                    //     Utility.DecimaltoDbnull(txtSoTien.Text), objPayment, objPatientExam,
                    //     CreateArrayObjectPaymentDetailHuy_Khac(), ref returnmessage, null, objMienGiamThanhtoans, Utility.sDbnull(""));
                    //switch (actionResult)
                    //{
                    //    case ActionResult.Success:
                    //        Utility.ShowMsg("Thanh toán thành công", "Thông báo");
                    //        Utility.GotoNewRowJanus(grdLichSuThanhToanCaNhan, TPayment.Columns.PaymentId, Utility.sDbnull(v_Payment_ID, "-1"));
                    //        break;
                    //    case ActionResult.NotExistedRecord:
                    //        Utility.ShowMsg("Không tồn tại  bản ghi, hoặc bản ghi đã bị thay đổi, đã thanh toán\n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Error);
                    //        break;
                    //    case ActionResult.Error:
                    //        Utility.ShowMsg("Lỗi trong quá trình thanh toán", "Thông báo lỗi", MessageBoxIcon.Error);
                    //        break;
                    //}
                }
            }
            else
            {
                Utility.ShowMsg("Chưa chọn bệnh nhân để thực hiện chức năng thu thêm hoặc chi khác");
            }
        }

        private void cmdkhongsudung_Click(object sender, EventArgs e)
        {
            try
            {
                int id_goidichvu = Utility.Int32Dbnull(grdChiTietGoiKhamCaNhan.CurrentRow.Cells["ID_GOI_DVU"].Value, -1);
                int id_qhe = Utility.Int32Dbnull(grdChiTietGoiKhamCaNhan.CurrentRow.Cells["ID_QHE"].Value, -1);
                int servicesDetail_Id = Utility.Int32Dbnull(grdChiTietGoiKhamCaNhan.CurrentRow.Cells["ServiceDetail_ID"].Value, -1);
                int trangThai = Utility.Int32Dbnull(grdChiTietGoiKhamCaNhan.CurrentRow.Cells["trang_thai"].Value, 0);
                int trangthai_new = 0;
                if (trangThai == 0) trangthai_new = 1;
                else trangthai_new = 0;
                new Update(GoikhamQuanheDichvu.Schema).Set(GoikhamQuanheDichvu.Columns.TrangThai)
                    .EqualTo(trangthai_new)
                    .Where(GoikhamQuanheDichvu.Columns.IdQhe).IsEqualTo(id_qhe)
                    .And(GoikhamQuanheDichvu.Columns.IdChitietDichvu)
                    .IsEqualTo(servicesDetail_Id).Execute();
                grdChiTietGoiKhamCaNhan.CurrentRow.BeginEdit();
                grdChiTietGoiKhamCaNhan.CurrentRow.Cells["trang_thai"].Value = trangthai_new;
                grdChiTietGoiKhamCaNhan.CurrentRow.EndEdit();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);

            }
            finally
            {
                GetTongtienconlaitronggoi();
            }
        }

        private void contextMenuStrip2_Opening(object sender, CancelEventArgs e)
        {
            try
            {
                int trangThai = Utility.Int32Dbnull(grdChiTietGoiKhamCaNhan.CurrentRow.Cells["trang_thai"].Value, 0);
                if (trangThai == 0)
                {
                    cmdkhongsudung.Text = @"Không sử dụng dịch vụ";
                }
                else
                {
                    cmdkhongsudung.Text =  @"Sử dụng dịch vụ";
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);

            }

        }
        void GetTongtienconlaitronggoi()
        {
            try
            {
                lblTitle.Text = "";
                Decimal Tongtiengoi = Utility.DecimaltoDbnull(Utility.sDbnull(grdGoiKhamCaNhan.GetValue("THANH_TIEN")));
                //Tính lại do liên quan đến phần cập nhật đơn giá trên lưới
                if (dtChiTietGoiKhamCaNhan != null && dtChiTietGoiKhamCaNhan.Rows.Count > 0)
                {
                    if (!dtChiTietGoiKhamCaNhan.Columns.Contains("Tong_tien"))
                        dtChiTietGoiKhamCaNhan.Columns.AddRange(new DataColumn[] { new DataColumn("Tong_tien", typeof(decimal)), new DataColumn("Tong_tien_Chuachidinh", typeof(decimal)), new DataColumn("Tong_tien_Dachidinh", typeof(decimal)) });
                    foreach (DataRow dr in dtChiTietGoiKhamCaNhan.Rows)
                    {
                        dr["Tong_tien"] = Utility.DecimaltoDbnull(dr["SO_LUONG"], 0) * Utility.DecimaltoDbnull(dr["DON_GIA"], 0);
                        dr["Tong_tien_Chuachidinh"] = Utility.DecimaltoDbnull(dr["SO_LUONG_CON_LAI"], 0) * Utility.DecimaltoDbnull(dr["DON_GIA"], 0);
                        dr["Tong_tien_Dachidinh"] = Utility.DecimaltoDbnull(dr["Tong_tien"]) - Utility.DecimaltoDbnull(dr["Tong_tien_Chuachidinh"]);
                    }
                }

                decimal tongTienDachidinh =
                     (from row in dtChiTietGoiKhamCaNhan.AsEnumerable()
                      select Utility.DecimaltoDbnull(row["Tong_tien_dachidinh"])
                      ).Sum();
                decimal Tong_tien_Chuachidinh =
                   (from row in dtChiTietGoiKhamCaNhan.AsEnumerable()
                    where Utility.sDbnull(row["trang_thai"]) == "0"
                    select Utility.DecimaltoDbnull(row["Tong_tien_Chuachidinh"])
                    ).Sum();
                decimal Tong_tien =
                   (from row in dtChiTietGoiKhamCaNhan.AsEnumerable()
                    where Utility.sDbnull(row["trang_thai"]) == "0"
                    select Utility.DecimaltoDbnull(row["Tong_tien"])
                    ).Sum();

                decimal Tong_tien_khongsudung =
                 (from row in dtChiTietGoiKhamCaNhan.AsEnumerable()
                  where Utility.sDbnull(row["trang_thai"]) == "1"
                  select Utility.DecimaltoDbnull(row["Tong_tien"])
                  ).Sum();
                //lblTitle.Text = String.Format("Tổng tiền chưa chỉ định={0}", string.Format("{0:#,0.####}", Tong_tien_Chuachidinh));
                //lblTitle.Text = String.Format("Tổng tiền gói(1)={0}; Tổng tiền dịch vụ trong gói(2) ={1}; Tổng tiền dịch vụ đã chỉ định(3) ={2};Tổng tiền dịch vụ không sử dụng(4) ={3}; Tổng tiền dịch vụ chưa chỉ định(5=2-3) ={4}; ", string.Format("{0:#,0.####}", Tongtiengoi), string.Format("{0:#,0.####}", Tong_tien), string.Format("{0:#,0.####}", tongTienDachidinh), string.Format("{0:#,0.####}", Tong_tien_khongsudung), string.Format("{0:#,0.####}", Tong_tien_Chuachidinh));
                txtConlai.Text = string.Format("{0:#,0.####}", Tong_tien_Chuachidinh);
            }
            catch
            {
            }
        }
        private void txtSoTien_TextChanged(object sender, EventArgs e)
        {
            Utility.FormatCurrencyHIS(txtSoTien);
        }

        private void grdChiTietGoiKhamCaNhan_UpdatingCell(object sender, UpdatingCellEventArgs e)
        {
            if(e.Column.Key == "MienGiam")
                {
                int idGoidichvu = Utility.Int32Dbnull(grdChiTietGoiKhamCaNhan.CurrentRow.Cells["ID_GOI_DVU"].Value, -1);
                int id_qhe = Utility.Int32Dbnull(grdChiTietGoiKhamCaNhan.CurrentRow.Cells["ID_QHE"].Value, -1);
                int servicesDetail_Id = Utility.Int32Dbnull(grdChiTietGoiKhamCaNhan.CurrentRow.Cells["ServiceDetail_ID"].Value, -1);
                decimal miengiamcu = Utility.DecimaltoDbnull(e.InitialValue, 0);
                decimal miengiam_new = Utility.DecimaltoDbnull(e.Value);
                decimal dongia = Utility.DecimaltoDbnull(grdChiTietGoiKhamCaNhan.CurrentRow.Cells["don_gia"].Value);
                if (miengiam_new > dongia)
                {
                    Utility.ShowMsg("Số tiền miễn giảm không được lớn hơn đơn giá", "Thông báo", MessageBoxIcon.Warning);
                    e.Value = miengiamcu;
                    return;
                }
                else
                {
                    new Update(GoikhamQuanheDichvu.Schema).Set(GoikhamQuanheDichvu.Columns.Miengiam).EqualTo(miengiam_new)
                   .Where(GoikhamQuanheDichvu.Columns.IdQhe).IsEqualTo(id_qhe)
                   .And(GoikhamQuanheDichvu.Columns.IdChitietDichvu)
                   .IsEqualTo(servicesDetail_Id).Execute();
                    grdChiTietGoiKhamCaNhan.CurrentRow.BeginEdit();
                    grdChiTietGoiKhamCaNhan.CurrentRow.Cells["MienGiam"].Value = miengiam_new;
                    grdChiTietGoiKhamCaNhan.CurrentRow.EndEdit();
                }
               
            }
            if (e.Column.Key == "don_gia")
            {
                int idGoidichvu = Utility.Int32Dbnull(grdChiTietGoiKhamCaNhan.CurrentRow.Cells["ID_GOI_DVU"].Value, -1);
                int id_qhe = Utility.Int32Dbnull(grdChiTietGoiKhamCaNhan.CurrentRow.Cells["ID_QHE"].Value, -1);
                int servicesDetail_Id = Utility.Int32Dbnull(grdChiTietGoiKhamCaNhan.CurrentRow.Cells["ServiceDetail_ID"].Value, -1);
                decimal dongia = Utility.DecimaltoDbnull(e.Value);

                new Update(GoikhamQuanheDichvu.Schema).Set(GoikhamQuanheDichvu.Columns.DonGia).EqualTo(dongia)
                   .Where(GoikhamQuanheDichvu.Columns.IdQhe).IsEqualTo(id_qhe)
                   .And(GoikhamQuanheDichvu.Columns.IdChitietDichvu)
                   .IsEqualTo(servicesDetail_Id).Execute();
                    grdChiTietGoiKhamCaNhan.CurrentRow.BeginEdit();
                    grdChiTietGoiKhamCaNhan.CurrentRow.Cells["don_gia"].Value = dongia;
                    grdChiTietGoiKhamCaNhan.CurrentRow.EndEdit();
                    GetTongtienconlaitronggoi();
            }
        }

        private void txtdanhmucgoicanhan__OnSelectionChanged()
        {
           
        }

        private void txtdanhmucgoicanhan__OnEnterMe()
        {
            var idGoiDVu = Utility.Int32Dbnull(txtdanhmucgoicanhan.MyID, -1);
            _dtThongTinGoiKhamCaNhan = _goiKhamService.LayThongTinGoiKham(idGoiDVu);
            if (_dtThongTinGoiKhamCaNhan.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_TuNgay"])))
                {
                    dtpHieuLucTuCaNhan.Value = Convert.ToDateTime(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_TuNgay"]).Date;
                    dtpHieuLucTuCaNhan.Enabled = false;
                }
                else
                {
                    dtpHieuLucTuCaNhan.Value = DateTime.Now.Date;
                    dtpHieuLucTuCaNhan.Enabled = true;
                }

                if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_DenNgay"])))
                {
                    dtpHieuLucDenCaNhan.Value = Convert.ToDateTime(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_DenNgay"]).Date;
                    dtpHieuLucDenCaNhan.Enabled = false;
                }
                else
                {
                    dtpHieuLucDenCaNhan.Value = DateTime.Now.Date;
                    dtpHieuLucDenCaNhan.Enabled = true;
                }
            }
        }

        //private void txtdanhmucgoicanhan__OnSelectionChanged()
        //{
        //    try
        //    {
        //        var idGoiDvu = Utility.Int32Dbnull(txtdanhmucgoicanhan.MyID, -1);
        //        if (idGoiDvu <= 0)
        //        {
        //            Utility.ShowMsg("Bạn chưa chọn gói dịch vụ cho người bệnh");
        //            txtdanhmucgoicanhan.Focus();
        //            return;
        //        }
        //        _dtThongTinGoiKhamCaNhan = _goiKhamService.LayThongTinGoiKham(idGoiDvu);
        //        if (_dtThongTinGoiKhamCaNhan.Rows.Count > 0)
        //        {
        //            if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_TuNgay"])))
        //            {
        //                dtpHieuLucTuCaNhan.Value = Convert.ToDateTime(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_TuNgay"]).Date;
        //                dtpHieuLucTuCaNhan.Enabled = false;
        //            }
        //            else
        //            {
        //                dtpHieuLucTuCaNhan.Value = DateTime.Now.Date;
        //                dtpHieuLucTuCaNhan.Enabled = true;
        //            }

        //            if (!string.IsNullOrEmpty(Utility.sDbnull(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_DenNgay"])))
        //            {
        //                dtpHieuLucDenCaNhan.Value = Convert.ToDateTime(_dtThongTinGoiKhamCaNhan.Rows[0]["HieuLuc_DenNgay"]).Date;
        //                dtpHieuLucDenCaNhan.Enabled = false;
        //            }
        //            else
        //            {
        //                dtpHieuLucDenCaNhan.Value = DateTime.Now.Date;
        //                dtpHieuLucDenCaNhan.Enabled = true;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Utility.ShowMsg(MethodBase.GetCurrentMethod() + ex.Message);
        //    }
        //}

    }
}
