using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.NGOAITRU;
using VNS.Libs;
using System.Text;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
    public partial class frm_Phieuravien : Form
    {
        private bool AllowTextChanged;
        public bool AutoLoad = false;
        private action m_enAct = action.Insert;
        public bool mv_blnCancel = true;
        public KcbLuotkham objLuotkham = null;
        private NoitruPhieuravien objRavien;

        public frm_Phieuravien()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            InitEvents();
        }

        private void InitEvents()
        {
            txtMaluotkham.KeyDown += txtMaluotkham_KeyDown;
            KeyDown += frm_Phieuravien_KeyDown;
            Load += frm_Phieuravien_Load;

            txtKieuchuyenvien._OnSaveAs += txtKieuchuyenvien__OnSaveAs;
            txtKieuchuyenvien._OnShowData += txtKieuchuyenvien__OnShowData;

            txtKqdieutri._OnSaveAs += txtKqdieutri__OnSaveAs;
            txtKqdieutri._OnShowData += txtKqdieutri__OnShowData;

            txtTinhtrangravien._OnSaveAs += txtTinhtrangravien__OnSaveAs;
            txtTinhtrangravien._OnShowData += txtTinhtrangravien__OnShowData;

            txtPhuongphapdieutri._OnSaveAs += txtPhuongphapdieutri__OnSaveAs;
            txtPhuongphapdieutri._OnShowData += txtPhuongphapdieutri__OnShowData;

            cmdExit.Click += cmdExit_Click;
            cmdChuyen.Click += cmdChuyen_Click;
            cmdHuy.Click += cmdHuy_Click;

            cmdgetPatient.Click += cmdgetPatient_Click;
            cmdGetBV.Click += cmdGetBV_Click;
            cmdPrint.Click += cmdPrint_Click;

            chkChuyenvien.CheckedChanged += chkChuyenvien_CheckedChanged;
            dtpNgayravien.ValueChanged += dtpNgayravien_ValueChanged;
        }

        private void dtpNgayravien_ValueChanged(object sender, EventArgs e)
        {
            if (!AllowTextChanged) return;
            if (objLuotkham.NgayNhapvien != null)
                txtTongSoNgayDtri.Text =
                    THU_VIEN_CHUNG.Songay(objLuotkham.NgayNhapvien.Value,dtpNgayravien.Value)
                        .ToString(CultureInfo.InvariantCulture);
        }

        private void chkChuyenvien_CheckedChanged(object sender, EventArgs e)
        {
            txtNoichuyenden.Enabled =
                cmdGetBV.Enabled =
                    txtNguoivanchuyen.Enabled =
                        cboDoctorAssign.Enabled = txtphuongtienvc.Enabled = chkChuyenvien.Checked;
        }

        private void cmdPrint_Click(object sender, EventArgs e)
        {
            try
            {
                Utility.WaitNow(this);
                DataTable dtData =
                    SPs.NoitruInphieuravien(Utility.DoTrim(txtMaluotkham.Text)).GetDataSet().Tables[0];

                if (dtData.Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Warning);
                    return;
                }
                THU_VIEN_CHUNG.CreateXML(dtData, "noitru_phieuravien.XML");
                Utility.UpdateLogotoDatatable(ref dtData);
                string StaffName = globalVariables.gv_strTenNhanvien;
                if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien)) StaffName = globalVariables.UserName;

                string tieude = "", reportname = "";
                ReportDocument crpt = Utility.GetReport("noitru_phieuravien", ref tieude, ref reportname);
                if (crpt == null) return;
                var objForm = new frmPrintPreview(baocaO_TIEUDE1.TIEUDE, crpt, true,
                    dtData.Rows.Count <= 0 ? false : true);
                crpt.SetDataSource(dtData);

                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = "noitru_phieuravien";
                Utility.SetParameterValue(crpt, "StaffName", StaffName);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                Utility.SetParameterValue(crpt, "sTitleReport", baocaO_TIEUDE1.TIEUDE);
                Utility.SetParameterValue(crpt, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(Convert.ToDateTime(dtData.Rows[0]["ngay_ravien"].ToString())));
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky",
                          Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
                objForm.crptViewer.ReportSource = crpt;
                objForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
            finally
            {
                Utility.DefaultNow(this);
            }
        }

        private void cmdGetBV_Click(object sender, EventArgs e)
        {
            var _danhsachbenhvien = new frm_danhsachbenhvien();
            if (_danhsachbenhvien.ShowDialog() == DialogResult.OK)
            {
                txtNoichuyenden.SetId(_danhsachbenhvien.idBenhvien);
            }
        }

        private void cmdgetPatient_Click(object sender, EventArgs e)
        {
            var _DSACH_BN_TKIEM = new frm_DSACH_BN_TKIEM("ALL");
            if (_DSACH_BN_TKIEM.ShowDialog() == DialogResult.OK)
            {
                txtMaluotkham.Text = _DSACH_BN_TKIEM.MaLuotkham;
                txtMaluotkham_KeyDown(txtMaluotkham, new KeyEventArgs(Keys.Enter));
            }
        }

        private void cmdHuy_Click(object sender, EventArgs e)
        {
            if (objLuotkham == null)
            {
                Utility.SetMsg(lblMsg, "Bạn cần chọn bệnh nhân trước khi thực hiện hủy chuyển viện", true);
                return;
            }
            if (objLuotkham.TrangthaiNoitru == 4)
            {
                Utility.SetMsg(lblMsg,
                    "Bệnh nhân đã được xác nhận dữ liệu nội trú để ra viện nên bạn không thể hủy ra viện", true);
                return;
            }
            if (objLuotkham.TrangthaiNoitru == 5)
            {
                Utility.SetMsg(lblMsg,
                    "Bệnh nhân đã được duyệt thanh toán nội trú để ra viện nên bạn không thể hủy ra viện", true);
                return;
            }
            if (objLuotkham.TrangthaiNoitru == 6)
            {
                Utility.SetMsg(lblMsg,
                    "Bệnh nhân đã kết thúc điều trị nội trú(Đã thanh toán xong) nên bạn không thể hủy ra viện", true);
                return;
            }
            if (
                Utility.AcceptQuestion(
                    string.Format("Bạn có chắc chắn muốn hủy ra viện cho bệnh nhân {0} hay không?", txtTenBN.Text),
                    "Xác nhận hủy ra viện", true))
            {
                try
                {
                    using (var scope = new TransactionScope())
                    {
                        using (var dbscope = new SharedDbConnectionScope())
                        {
                            objLuotkham.TthaiChuyendi = 0;
                            objLuotkham.IdBenhvienDi = -1;
                            objLuotkham.IdBacsiChuyenvien = -1;
                            objLuotkham.TrangthaiNoitru = 2;
                            objLuotkham.NgayRavien = null;
                            objLuotkham.IdRavien = -1;
                            objLuotkham.SoRavien = "";
                            objLuotkham.IsNew = false;
                            objLuotkham.MarkOld();
                            objLuotkham.Save();
                            new Delete().From(NoitruPhieuravien.Schema)
                                .Where(NoitruPhieuravien.Columns.IdRavien)
                                .IsEqualTo(Utility.Int32Dbnull(txtId.Text, -1))
                                .Execute();
                            NoitruPhanbuonggiuong objNoitruPhanbuonggiuong =
                                NoitruPhanbuonggiuong.FetchByID(objLuotkham.IdRavien.Value);
                            if (objNoitruPhanbuonggiuong != null)
                            {
                                objNoitruPhanbuonggiuong.MarkOld();
                                objNoitruPhanbuonggiuong.IsNew = false;
                                objNoitruPhanbuonggiuong.SoLuong = 0;
                                objNoitruPhanbuonggiuong.SoluongGio = 0;
                                objNoitruPhanbuonggiuong.NgayKetthuc = null;
                                objNoitruPhanbuonggiuong.Save();
                            }
                        }
                        scope.Complete();
                        mv_blnCancel = false;
                        Utility.SetMsg(lblMsg, string.Format("Hủy ra viện cho bệnh nhân {0} thành công", txtTenBN.Text),
                            true);
                        cmdHuy.Enabled = false;
                        cmdPrint.Enabled = false;
                        cmdChuyen.Enabled = objLuotkham != null && objLuotkham.TrangthaiNoitru <= 3;
                    }
                }
                catch (Exception ex)
                {
                    Utility.CatchException(ex);
                }
            }
        }
        private string GetDanhsachBenhphu()
        {
            var sMaICDPHU = new StringBuilder("");
            try
            {
                int recordRow = 0;

                if (dt_ICD.Rows.Count > 0)
                {
                    foreach (DataRow row in dt_ICD_PHU.Rows)
                    {
                        if (recordRow > 0)
                            sMaICDPHU.Append(",");
                        sMaICDPHU.Append(Utility.sDbnull(row[DmucBenh.Columns.MaBenh], ""));
                        recordRow++;
                    }
                }
                return sMaICDPHU.ToString();
            }
            catch
            {
                return "";
            }
        }
        private void cmdChuyen_Click(object sender, EventArgs e)
        {
            Utility.SetMsg(lblMsg, "", false);
            if (Utility.DoTrim(txtSoRaVien.Text) == "")
            {
                Utility.SetMsg(lblMsg, "Bạn phải nhập thông tin số phiếu ra viện", true);
                txtSoRaVien.Focus();
                return;
            }
            if (chkChuyenvien.Checked)
                if (txtNoichuyenden.MyCode == "-1")
                {
                    Utility.SetMsg(lblMsg, "Bạn phải nhập thông tin nơi chuyển đến", true);
                    txtNoichuyenden.Focus();
                    return;
                }
            //int
            if (dtpNgaynhapvien.Value >= dtpNgayravien.Value)
            {
                Utility.SetMsg(lblMsg, "Ngày ra viện không thể nhỏ hơn ngày nhập viện", true);
                dtpNgayravien.Focus();
                return;
            }
            DateTime maxlapphieu = new DateTime() ;
            DataTable dt =
                SPs.NoitruLaythongtinPhieudieutri(objLuotkham.MaLuotkham, Utility.Int32Dbnull(objLuotkham.IdBenhnhan))
                    .GetDataSet()
                    .Tables[0];
            if (dt.Rows.Count > 0)
            {
                maxlapphieu = Convert.ToDateTime(dt.Rows[0]["sNgaydieutri"]);
            }
            else
            {
                maxlapphieu = globalVariables.SysDate;
            }
            if (dtpNgayravien.Value < maxlapphieu)
            {
                Utility.SetMsg(lblMsg, string.Format("Ngày ra viện không thể nhỏ hơn ngày lập phiếu điều trị {0}", maxlapphieu.ToString("G")), true);
                dtpNgayravien.Focus();
                return;
            }
            if (dtpNgaynhapvien.Value > maxlapphieu)
            {
                Utility.SetMsg(lblMsg, string.Format("Ngày nhập viện không thể lớn hơn ngày lập phiếu điều trị {0}", maxlapphieu.ToString("G")), true);
                dtpNgaynhapvien.Focus();
                return;
            }
            //TimeSpan day;
            //DateTime ngayravien;
            //DateTime ngayvaovien = Convert.ToDateTime(dtpNgaynhapvien.Value).Date;
            //ngayravien = dtpNgayravien.Value.Date;
            //day = ngayravien - ngayvaovien;
            //int songaydtri =  Utility.Int32Dbnull(Utility.Int32Dbnull(day.Days));
            //if (Utility.Int32Dbnull(txtTongSoNgayDtri.Text) != songaydtri)
            //{
            //    if (!Utility.AcceptQuestion(
            //            "Ngày ra viện - Ngày vào viện không bằng số ngày điều trị. Bạn có chắc muốn lưu dữ liệu không?",
            //            "Cảnh báo", true))
            //    {
            //        return;
            //    }
            //}
            if (Utility.Int32Dbnull(txtTongSoNgayDtri.Text) != THU_VIEN_CHUNG.SoNgayGiuong(objLuotkham))
            {
                if (!Utility.AcceptQuestion("Số ngày giường hiện tại đang không bằng số ngày điều trị. Bạn có chắc muốn lưu dữ liệu không?",
                       "Cảnh báo", true))
                {
                    return;
                }
            }
            try
            {
                if (m_enAct == action.Insert)
                {
                    objRavien = new NoitruPhieuravien();
                    objRavien.IsNew = true;
                }
                else
                {
                    objRavien = NoitruPhieuravien.FetchByID(Utility.Int32Dbnull(txtId.Text));
                    objRavien.IsNew = false;
                    objRavien.MarkOld();
                }
                objRavien.NgayRavien = dtpNgayravien.Value;
                objRavien.SophieuRavien = Utility.DoTrim(txtSoRaVien.Text);
                objRavien.TongsongayDieutri = Utility.Int32Dbnull(txtTongSoNgayDtri.Text);
                objRavien.MabenhChinh =  Utility.sDbnull(txtMaBenhChinh.Text);
                objRavien.MotaBenhchinh = Utility.sDbnull(txtTenBenhChinh.Text);
                string sMaIcdphu = GetDanhsachBenhphu();
                objRavien.MabenhPhu = sMaIcdphu;
                objRavien.IdBenhnhan = objLuotkham.IdBenhnhan;
                objRavien.MaLuotkham = objLuotkham.MaLuotkham;
                objRavien.SoBenhAn = Utility.Int32Dbnull(objLuotkham.SoBenhAn, -1);
                objRavien.IdKhoaravien = globalVariables.idKhoatheoMay;
                objRavien.IdKhoanoitru = objLuotkham.IdKhoanoitru;
                objRavien.TrangThai = 0;
                objRavien.MabenhGiaiphau = txtBenhgiaiphau.MyCode;
                objRavien.MabenhBienchung = txtBenhbienchung.MyCode;
                objRavien.MabenhNguyennhan = txtBenhnguyennhan.MyCode;
                objRavien.MaKquaDieutri = txtKqdieutri.MyCode;
                objRavien.MaKieuchuyenvien = txtKieuchuyenvien.MyCode;
                objRavien.MaTinhtrangravien = txtTinhtrangravien.MyCode;
                objRavien.IdBacsiChuyenvien = Utility.Int16Dbnull(cboDoctorAssign.SelectedValue, -1);
                objRavien.PhuongphapDieutri = Utility.DoTrim(txtPhuongphapdieutri.Text);
                objRavien.TrangthaiChuyenvien = Utility.Bool2byte(chkChuyenvien.Checked);
                objRavien.IdBenhvienDi = Utility.Int16Dbnull(txtNoichuyenden.MyID, -1);
                objRavien.LoidanBacsi = Utility.DoTrim(txtLoidanBS.Text);
                objRavien.YkienDexuat = Utility.DoTrim(txtYkien.Text);
                objRavien.PhuhopChandoanlamsang = Utility.Bool2byte(chkPhuHopChanDoanCLS.Checked);
                objRavien.NgayCapgiayravien = dtNGAY_CAP_GIAY_RVIEN.Value;
                objRavien.NgayTao = globalVariables.SysDate;
                KcbPhieuchuyenvien _phieuchuyenvien = null;
                if (chkChuyenvien.Checked)
                {
                    _phieuchuyenvien = new Select().From(KcbPhieuchuyenvien.Schema)
                        .Where(KcbPhieuchuyenvien.Columns.IdBenhnhan).IsEqualTo(txtIdBn.Text)
                        .And(KcbPhieuchuyenvien.Columns.MaLuotkham).IsEqualTo(txtMaluotkham.Text)
                        .And(KcbPhieuchuyenvien.Columns.NoiTru).IsEqualTo(1)
                        .ExecuteSingle<KcbPhieuchuyenvien>();

                    if (_phieuchuyenvien == null)
                    {
                        _phieuchuyenvien = new KcbPhieuchuyenvien();
                        _phieuchuyenvien.IsNew = true;
                    }
                    else
                    {
                        _phieuchuyenvien.IsNew = false;
                        _phieuchuyenvien.MarkOld();
                    }
                    _phieuchuyenvien.IdBenhnhan = objLuotkham.IdBenhnhan;
                    _phieuchuyenvien.MaLuotkham = objLuotkham.MaLuotkham;
                    _phieuchuyenvien.IdBenhvienChuyenden = Utility.Int16Dbnull(txtNoichuyenden.MyID, -1);
                    _phieuchuyenvien.DauhieuCls = Utility.DoTrim(txtTinhtrangravien.Text);
                    _phieuchuyenvien.KetquaXnCls = "";
                    _phieuchuyenvien.ChanDoan = "";
                    _phieuchuyenvien.NgayChuyenvien = objRavien.NgayRavien;
                    _phieuchuyenvien.IdBacsiChuyenvien = objRavien.IdBacsiChuyenvien;
                    _phieuchuyenvien.ThuocSudung = "";
                    _phieuchuyenvien.TrangthaiBenhnhan = Utility.DoTrim(txtKqdieutri.Text);
                    _phieuchuyenvien.HuongDieutri = Utility.DoTrim(txtPhuongphapdieutri.Text);
                    _phieuchuyenvien.PhuongtienChuyen = Utility.DoTrim(txtphuongtienvc.Text);
                    _phieuchuyenvien.TenNguoichuyen = Utility.DoTrim(txtNguoivanchuyen.Text);

                    _phieuchuyenvien.IdRavien = Utility.Int32Dbnull(txtIdravien.Text, -1);
                    _phieuchuyenvien.IdKhoanoitru = Utility.Int32Dbnull(txtIdkhoanoitru.Text, -1);
                    _phieuchuyenvien.IdBuong = Utility.Int32Dbnull(txtidBuong.Text, -1);
                    _phieuchuyenvien.IdGiuong = Utility.Int32Dbnull(txtidgiuong.Text, -1);
                }
                using (var scope = new TransactionScope())
                {
                    using (var dbscope = new SharedDbConnectionScope())
                    {
                        objRavien.Save();
                        if (_phieuchuyenvien != null)
                        {
                            _phieuchuyenvien.Save();
                            objLuotkham.TthaiChuyendi = 1;

                            objLuotkham.IdBacsiChuyenvien = _phieuchuyenvien.IdBacsiChuyenvien;
                            objLuotkham.NgayRavien = objRavien.NgayRavien;
                            objLuotkham.IdBenhvienDi = Utility.Int16Dbnull(txtNoichuyenden.MyID, -1);
                        }
                        objLuotkham.NgayRavien = objRavien.NgayRavien;
                        objLuotkham.IdRavien = objRavien.IdRavien;
                        objLuotkham.SoRavien = Utility.sDbnull(objRavien.IdRavien);
                        objLuotkham.TrangthaiNoitru = 3;
                        objLuotkham.IsNew = false;
                        objLuotkham.MarkOld();
                        objLuotkham.Save();

                        NoitruPhanbuonggiuong objNoitruPhanbuonggiuong =
                            NoitruPhanbuonggiuong.FetchByID(objLuotkham.IdRavien.Value);
                        if (objNoitruPhanbuonggiuong != null)
                        {
                            objNoitruPhanbuonggiuong.MarkOld();
                            objNoitruPhanbuonggiuong.IsNew = false;
                            objNoitruPhanbuonggiuong.NgayKetthuc = objRavien.NgayRavien;
                            objNoitruPhanbuonggiuong.CachtinhSoluong = 0;
                            objNoitruPhanbuonggiuong.SoluongGio =
                                (int)
                                    Math.Ceiling(
                                        (objNoitruPhanbuonggiuong.NgayKetthuc.Value -
                                         objNoitruPhanbuonggiuong.NgayVaokhoa).TotalHours);
                            objNoitruPhanbuonggiuong.SoLuong =
                                THU_VIEN_CHUNG.Songay(objNoitruPhanbuonggiuong.NgayKetthuc.Value,
                                    objNoitruPhanbuonggiuong.NgayVaokhoa);
                            objNoitruPhanbuonggiuong.Save();
                        }
                    }
                    scope.Complete();
                }
                mv_blnCancel = false;
                Utility.SetMsg(lblMsg,
                    m_enAct == action.Insert ? "Thêm mới phiếu ra viện thành công" : "Cập nhật phiếu ra viện thành công",
                    false);
                if (m_enAct == action.Insert)
                    cmdPrint.Enabled = true;
                cmdHuy.Enabled = objRavien != null && objLuotkham != null && objLuotkham.TrangthaiNoitru <= 3;
                m_enAct = action.Update;
                txtId.Text = objRavien.IdRavien.ToString();
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtPhuongphapdieutri__OnShowData()
        {
            var _DMUC_DCHUNG = new DMUC_DCHUNG(txtKieuchuyenvien.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtKieuchuyenvien.Text;
                txtKieuchuyenvien.Init();
                txtKieuchuyenvien._Text = oldCode;
                txtKieuchuyenvien.Focus();
            }
        }

        private void txtPhuongphapdieutri__OnSaveAs()
        {
            if (Utility.DoTrim(txtPhuongphapdieutri.Text) == "") return;
            var _DMUC_DCHUNG = new DMUC_DCHUNG(txtKieuchuyenvien.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtKieuchuyenvien.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtKieuchuyenvien.Text;
                txtKieuchuyenvien.Init();
                txtKieuchuyenvien._Text = oldCode;
                txtKieuchuyenvien.Focus();
            }
        }

        private void txtTinhtrangravien__OnShowData()
        {
            var _DMUC_DCHUNG = new DMUC_DCHUNG(txtTinhtrangravien.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtTinhtrangravien.Text;
                txtTinhtrangravien.Init();
                txtTinhtrangravien._Text = oldCode;
                txtTinhtrangravien.Focus();
            }
        }

        private void txtTinhtrangravien__OnSaveAs()
        {
            if (Utility.DoTrim(txtTinhtrangravien.Text) == "") return;
            var _DMUC_DCHUNG = new DMUC_DCHUNG(txtTinhtrangravien.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtTinhtrangravien.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtTinhtrangravien.Text;
                txtTinhtrangravien.Init();
                txtTinhtrangravien._Text = oldCode;
                txtTinhtrangravien.Focus();
            }
        }

        private void txtKqdieutri__OnShowData()
        {
            var _DMUC_DCHUNG = new DMUC_DCHUNG(txtKqdieutri.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtKqdieutri.Text;
                txtKqdieutri.Init();
                txtKqdieutri._Text = oldCode;
                txtKqdieutri.Focus();
            }
        }

        private void txtKqdieutri__OnSaveAs()
        {
            if (Utility.DoTrim(txtKqdieutri.Text) == "") return;
            var _DMUC_DCHUNG = new DMUC_DCHUNG(txtKqdieutri.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtKqdieutri.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtKqdieutri.Text;
                txtKqdieutri.Init();
                txtKqdieutri._Text = oldCode;
                txtKqdieutri.Focus();
            }
        }

        private void txtKieuchuyenvien__OnShowData()
        {
            var _DMUC_DCHUNG = new DMUC_DCHUNG(txtKieuchuyenvien.LOAI_DANHMUC);

            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtKieuchuyenvien.Text;
                txtKieuchuyenvien.Init();
                txtKieuchuyenvien._Text = oldCode;
                txtKieuchuyenvien.Focus();
            }
        }

        private void txtKieuchuyenvien__OnSaveAs()
        {
            if (Utility.DoTrim(txtPhuongphapdieutri.Text) == "") return;
            var _DMUC_DCHUNG = new DMUC_DCHUNG(txtKieuchuyenvien.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtKieuchuyenvien.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtKieuchuyenvien.Text;
                txtKieuchuyenvien.Init();
                txtKieuchuyenvien._Text = oldCode;
                txtKieuchuyenvien.Focus();
            }
        }
        private DataTable dt_ICD = new DataTable();
        private void Load_DSach_ICD()
        {
            try
            {
                dt_ICD = globalVariables.gv_dtDmucBenh;
                //_KCB_THAMKHAM.LaydanhsachBenh();
            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình lấy danh sách ICD");
            }
        }

        private void frm_Phieuravien_Load(object sender, EventArgs e)
        {
            try
            {
                LaydanhsachBacsi();
                baocaO_TIEUDE1.Init("noitru_phieuravien");
                AutocompleteBenhvien();
                Load_DSach_ICD();
                //AutocompleteICD();
                txtKieuchuyenvien.Init();
                txtKqdieutri.Init();
                txtPhuongphapdieutri.Init();
                txtTinhtrangravien.Init();
                txtphuongtienvc.Init();
                if (objLuotkham != null)
                    txtMaluotkham.Text = objLuotkham.MaLuotkham;
                if (AutoLoad)
                    txtMaluotkham_KeyDown(txtMaluotkham, new KeyEventArgs(Keys.Enter));
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Loi: "+ ex.Message);
            }
        }

        private void LaydanhsachBacsi()
        {
            try
            {
                DataTable dtBacsi = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, -1);
                DataBinding.BindDataCombox(cboDoctorAssign, dtBacsi, DmucNhanvien.Columns.IdNhanvien,
                    DmucNhanvien.Columns.TenNhanvien, "---Bác sỹ chỉ định---", true);
                if (globalVariables.gv_intIDNhanvien <= 0)
                {
                    if (cboDoctorAssign.Items.Count > 0)
                        cboDoctorAssign.SelectedIndex = 0;
                }
                else
                {
                    if (cboDoctorAssign.Items.Count > 0)
                        cboDoctorAssign.SelectedIndex = Utility.GetSelectedIndex(cboDoctorAssign,
                            globalVariables.gv_intIDNhanvien.ToString());
                }
            }
            catch (Exception exception)
            {
                // throw;
            }
        }

        private void frm_Phieuravien_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) ProcessTabKey(true);
            if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if (e.Control && e.KeyCode == Keys.S) cmdChuyen.PerformClick();
            if (e.Control && e.KeyCode == Keys.P) cmdPrint.PerformClick();
        }

        public void txtMaluotkham_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter && Utility.DoTrim(txtMaluotkham.Text) != "")
                {
                    AllowTextChanged = false;
                    if (!AutoLoad)
                    {
                        var dtPatient = new DataTable();

                        objLuotkham = null;
                        string _patient_Code = Utility.AutoFullPatientCode(txtMaluotkham.Text);
                        ClearControls();

                        dtPatient = new KCB_THAMKHAM().TimkiemBenhnhan(txtMaluotkham.Text, -1, 1, 0);

                        DataRow[] arrPatients = dtPatient.Select(KcbLuotkham.Columns.MaLuotkham + "='" + _patient_Code + "'");
                        if (arrPatients.GetLength(0) <= 0)
                        {
                            if (dtPatient.Rows.Count > 1)
                            {
                                var frm = new frm_DSACH_BN_TKIEM("ALL");
                                frm.MaLuotkham = txtMaluotkham.Text;
                                frm.dtPatient = dtPatient;
                                frm.ShowDialog();
                                if (!frm.has_Cancel)
                                {
                                    txtMaluotkham.Text = frm.MaLuotkham;
                                }
                            }
                        }
                        else
                        {
                            txtMaluotkham.Text = _patient_Code;
                        }
                    }
                    DataTable dt_Patient =
                        new KCB_THAMKHAM().NoitruTimkiemThongtinBenhnhansaukhigoMaBN(txtMaluotkham.Text, -1, "ALL");

                    if (dt_ICD_PHU != null && !dt_ICD_PHU.Columns.Contains(DmucBenh.Columns.MaBenh))
                    {
                        dt_ICD_PHU.Columns.Add(DmucBenh.Columns.MaBenh, typeof(string));
                    }
                    if (dt_ICD_PHU != null && !dt_ICD_PHU.Columns.Contains(DmucBenh.Columns.TenBenh))
                    {
                        dt_ICD_PHU.Columns.Add(DmucBenh.Columns.TenBenh, typeof(string));
                    }
                    grd_ICD.DataSource = dt_ICD_PHU;
                    if (dt_Patient != null && dt_Patient.Rows.Count > 0)
                    {
                        txtIdBn.Text = Utility.sDbnull(dt_Patient.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan], "");
                        objLuotkham =
                            new Select().From(KcbLuotkham.Schema)
                                .Where(KcbLuotkham.Columns.IdBenhnhan)
                                .IsEqualTo(txtIdBn.Text)
                                .And(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(txtMaluotkham.Text)
                                .ExecuteSingle<KcbLuotkham>();
                        dtpNgaynhapvien.Value = objLuotkham.NgayNhapvien.Value;
                        txtTenBN.Text = Utility.sDbnull(dt_Patient.Rows[0][KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
                        txttuoi.Text = Utility.sDbnull(dt_Patient.Rows[0]["Tuoi"], "");
                        txtgioitinh.Text = Utility.sDbnull(dt_Patient.Rows[0][KcbDanhsachBenhnhan.Columns.GioiTinh], "");
                        txtDiachi.Text = Utility.sDbnull(dt_Patient.Rows[0][KcbDanhsachBenhnhan.Columns.DiaChi], "");
                        txtmatheBhyt.Text = Utility.sDbnull(dt_Patient.Rows[0][KcbLuotkham.Columns.MatheBhyt], "");
                        txtKhoanoitru.Text = Utility.sDbnull(dt_Patient.Rows[0]["ten_khoaphong_noitru"], "");
                        txtBuong.Text = Utility.sDbnull(dt_Patient.Rows[0][NoitruDmucBuong.Columns.TenBuong], "");
                        txtGiuong.Text = Utility.sDbnull(dt_Patient.Rows[0][NoitruDmucGiuongbenh.Columns.TenGiuong], "");
                        txtMaBenhChinh.Text = Utility.sDbnull(dt_Patient.Rows[0]["mabenh_chinh"], "");
                        txtTenBenhChinh.Text = Utility.sDbnull(GetTenBenh(txtMaBenhChinh.Text));
                        txtIdkhoanoitru.Text = Utility.sDbnull(dt_Patient.Rows[0][KcbLuotkham.Columns.IdKhoanoitru], "-1");
                        txtIdravien.Text = Utility.sDbnull(dt_Patient.Rows[0][KcbLuotkham.Columns.IdRavien], "-1");
                        txtidBuong.Text = Utility.sDbnull(dt_Patient.Rows[0][KcbLuotkham.Columns.IdBuong], "-1");
                        txtidgiuong.Text = Utility.sDbnull(dt_Patient.Rows[0][KcbLuotkham.Columns.IdGiuong], "-1");
                        string dataString = Utility.sDbnull(dt_Patient.Rows[0]["mabenh_phu"], "");
                        isLike = true;
                        dt_ICD_PHU.Clear();
                        if (!string.IsNullOrEmpty(dataString))
                        {
                            string[] rows = dataString.Split(',');
                            foreach (string row in rows)
                            {
                                if (!string.IsNullOrEmpty(row))
                                {
                                    DataRow newDr = dt_ICD_PHU.NewRow();
                                    newDr[DmucBenh.Columns.MaBenh] = row;
                                    newDr[DmucBenh.Columns.TenBenh] = GetTenBenh(row);
                                    dt_ICD_PHU.Rows.Add(newDr);
                                    dt_ICD_PHU.AcceptChanges();
                                }
                            }
                            grd_ICD.DataSource = dt_ICD_PHU;
                        }
                        cmdChuyen.Enabled = true;
                        if (objLuotkham.TrangthaiNoitru == 0)
                        {
                            Utility.ShowMsg(
                                "Bệnh nhân chưa vào nội trú nên không thể lập phiếu ra viện. Đề nghị bạn kiểm tra lại");
                            cmdChuyen.Enabled = false;
                            return;
                        }
                        cmdChuyen.Enabled = objLuotkham != null && objLuotkham.TrangthaiNoitru <= 3;
                        LoadData();
                        dtpNgayravien.Focus();
                    }
                }
            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin bệnh nhân");
            }
            finally
            {
                AllowTextChanged = true;
            }
        }
        private string GetTenBenh(string maBenh)
        {
            string TenBenh = "";
            DataRow[] arrMaBenh =
                globalVariables.gv_dtDmucBenh.Select(string.Format(DmucBenh.Columns.MaBenh + "='{0}'", maBenh));
            if (arrMaBenh.GetLength(0) > 0) TenBenh = Utility.sDbnull(arrMaBenh[0][DmucBenh.Columns.TenBenh], "");
            return TenBenh;
        }
        private void LoadData()
        {
            //Tự động tính tổng số ngày điều trị
            txtTongSoNgayDtri.Text = THU_VIEN_CHUNG.Songay(dtpNgaynhapvien.Value, dtpNgayravien.Value).ToString();
            objRavien =
                new Select().From(NoitruPhieuravien.Schema)
                    .Where(NoitruPhieuravien.Columns.IdBenhnhan)
                    .IsEqualTo(objLuotkham.IdBenhnhan)
                    .And(NoitruPhieuravien.Columns.MaLuotkham)
                    .IsEqualTo(objLuotkham.MaLuotkham)
                    .ExecuteSingle<NoitruPhieuravien>();
            m_enAct = objRavien != null ? action.Update : action.Insert;
            cmdPrint.Enabled = objRavien != null;
            cmdHuy.Enabled = objRavien != null && objLuotkham != null && objLuotkham.TrangthaiNoitru <= 3;
            if (objRavien != null)
            {
                txtId.Text = objRavien.IdRavien.ToString();
                dtpNgayravien.Text = objRavien.NgayRavien.ToString("dd/MM/yyyy");
                txtSoRaVien.Text = objRavien.SophieuRavien;
                txtTongSoNgayDtri.Text = objRavien.TongsongayDieutri.ToString();
                txtMaBenhChinh.Text = Utility.sDbnull(objRavien.MabenhChinh);
                txtTenBenhChinh.Text = Utility.sDbnull(objRavien.MotaBenhchinh, GetTenBenh(objRavien.MabenhChinh));
                string dataString = Utility.sDbnull(objRavien.MabenhPhu, "");
                isLike = true;
                dt_ICD_PHU.Clear();
                if (!string.IsNullOrEmpty(dataString))
                {
                    string[] rows = dataString.Split(',');
                    foreach (string row in rows)
                    {
                        if (!string.IsNullOrEmpty(row))
                        {
                            DataRow newDr = dt_ICD_PHU.NewRow();
                            newDr[DmucBenh.Columns.MaBenh] = row;
                            newDr[DmucBenh.Columns.TenBenh] = GetTenBenh(row);
                            dt_ICD_PHU.Rows.Add(newDr);
                            dt_ICD_PHU.AcceptChanges();
                        }
                    }
                    grd_ICD.DataSource = dt_ICD_PHU;
                }
                txtBenhgiaiphau.SetCode(objRavien.MabenhGiaiphau);
                txtBenhbienchung.SetCode(objRavien.MabenhBienchung);
                txtBenhnguyennhan.SetCode(objRavien.MabenhNguyennhan);
                txtKqdieutri.SetCode(objRavien.MaKquaDieutri);
                txtKieuchuyenvien.SetCode(objRavien.MaKieuchuyenvien);
                txtTinhtrangravien.SetCode(objRavien.MaTinhtrangravien);
                txtPhuongphapdieutri.Text = objRavien.PhuongphapDieutri;
                chkChuyenvien.Checked = Utility.Byte2Bool(objRavien.TrangthaiChuyenvien);
                txtNoichuyenden.SetId(objRavien.IdBenhvienDi);
                txtLoidanBS.Text = objRavien.LoidanBacsi;
                txtYkien.Text = objRavien.YkienDexuat;
                chkPhuHopChanDoanCLS.Checked = Utility.Byte2Bool(objRavien.PhuhopChandoanlamsang);
                dtNGAY_CAP_GIAY_RVIEN.Text = objRavien.NgayCapgiayravien.Value.ToString("dd/MM/yyyy");
                cboDoctorAssign.SelectedIndex = Utility.GetSelectedIndex(cboDoctorAssign,
                    Utility.sDbnull(objRavien.IdBacsiChuyenvien, "-1"));
            }
            else
            {
                dtpNgayravien.Value = globalVariables.SysDate;
                txtSoRaVien.Text = THU_VIEN_CHUNG.Laysoravien();
                //txtKqdieutri.setDefaultValue();
                //txtTinhtrangravien.setDefaultValue();
                //txtLoidanBS.setDefaultValue();
                cmdPrint.Enabled = false;
                cmdHuy.Enabled = false;
            }
            chkChuyenvien_CheckedChanged(chkChuyenvien, new EventArgs());
        }

        private void AutocompleteBenhvien()
        {
            DataTable m_dtBenhvien = new Select().From(DmucBenhvien.Schema).ExecuteDataSet().Tables[0];
            try
            {
                if (m_dtBenhvien == null) return;
                if (!m_dtBenhvien.Columns.Contains("ShortCut"))
                    m_dtBenhvien.Columns.Add(new DataColumn("ShortCut", typeof (string)));
                foreach (DataRow dr in m_dtBenhvien.Rows)
                {
                    string shortcut = "";
                    string realName = dr[DmucBenhvien.Columns.TenBenhvien].ToString().Trim() + " " +
                                      Utility.Bodau(dr[DmucBenhvien.Columns.TenBenhvien].ToString().Trim());
                    shortcut = dr[DmucBenhvien.Columns.MaBenhvien].ToString().Trim();
                    string[] arrWords = realName.ToLower().Split(' ');
                    string _space = "";
                    string _Nospace = "";
                    foreach (string word in arrWords)
                    {
                        if (word.Trim() != "")
                        {
                            _space += word + " ";
                            //_Nospace += word;
                        }
                    }
                    shortcut += _space; // +_Nospace;
                    foreach (string word in arrWords)
                    {
                        if (word.Trim() != "")
                            shortcut += word.Substring(0, 1);
                    }
                    dr["ShortCut"] = shortcut;
                }
                var source = new List<string>();
                EnumerableRowCollection<string> query = from p in m_dtBenhvien.AsEnumerable()
                    select
                        p[DmucBenhvien.Columns.IdBenhvien] + "#" + p[DmucBenhvien.Columns.MaBenhvien] + "@" +
                        p[DmucBenhvien.Columns.TenBenhvien] + "@" + p["shortcut"];
                source = query.ToList();
                txtNoichuyenden.AutoCompleteList = source;
                txtNoichuyenden.TextAlign = HorizontalAlignment.Left;
                txtNoichuyenden.CaseSensitive = false;
                txtNoichuyenden.MinTypedCharacters = 1;
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
            finally
            {
            }
        }

        private void ClearControls()
        {
            try
            {
                cmdPrint.Enabled = false;
                cmdHuy.Enabled = false;

                foreach (Control control in pnlTop.Controls)
                {
                    if (control is EditBox)
                    {
                        ((EditBox) (control)).Clear();
                    }
                    else if (control is MaskedEditBox)
                    {
                        control.Text = "";
                    }
                    else if (control is AutoCompleteTextbox)
                    {
                        ((AutoCompleteTextbox) control)._Text = "";
                    }
                    else if (control is TextBox)
                    {
                        ((TextBox) (control)).Clear();
                    }
                }
                foreach (Control control in pnlFill.Controls)
                {
                    if (control is EditBox)
                    {
                        ((EditBox) (control)).Clear();
                    }
                    else if (control is MaskedEditBox)
                    {
                        control.Text = "";
                    }
                    else if (control is AutoCompleteTextbox)
                    {
                        ((AutoCompleteTextbox) control)._Text = "";
                    }
                    else if (control is TextBox)
                    {
                        ((TextBox) (control)).Clear();
                    }
                }
            }
            catch (Exception)
            {
            }
        }
        private DataTable dt_ICD_PHU = new DataTable();
        private string TEN_BENHPHU = "";
        private void AddMaBenh(string maBenh, string tenBenh)
        {
            //DataRow[] arrDr = dt_ICD_PHU.Select(string.Format("MA_ICD='{0}'", MaBenh));
            EnumerableRowCollection<DataRow> query = from benh in dt_ICD_PHU.AsEnumerable()
                                                     where Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == maBenh
                                                     select benh;
            if (!query.Any())
            {
                DataRow drv = dt_ICD_PHU.NewRow();
                drv[DmucBenh.Columns.MaBenh] = maBenh;
                EnumerableRowCollection<string> query1 = from benh in globalVariables.gv_dtDmucBenh.AsEnumerable()
                                                         where
                                                             Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) ==
                                                             maBenh
                                                         select Utility.sDbnull(benh[DmucBenh.Columns.TenBenh]);
                if (query1.Any())
                {
                    drv[DmucBenh.Columns.TenBenh] = Utility.sDbnull(query1.FirstOrDefault());
                }

                dt_ICD_PHU.Rows.Add(drv);
                dt_ICD_PHU.AcceptChanges();
                grd_ICD.AutoSizeColumns();
            }
        }
        private void cmdAddMaBenhPhu_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtMaBenhphu.Text.TrimStart().TrimEnd() == "" || txtMaBenhphu.Text.TrimStart().TrimEnd() == "")
                    return;
                EnumerableRowCollection<DataRow> query = from benh in dt_ICD_PHU.AsEnumerable()
                                                         where
                                                             Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) ==
                                                             txtMaBenhphu.Text
                                                         select benh;


                if (!query.Any())
                {
                    AddMaBenh(txtMaBenhphu.Text, TEN_BENHPHU);
                    txtMaBenhphu.ResetText();
                    txtTenBenhPhu.ResetText();
                    txtMaBenhphu.Focus();
                    txtMaBenhphu.SelectAll();
                }
                else
                {
                    txtMaBenhphu.ResetText();
                    txtTenBenhPhu.ResetText();
                    txtMaBenhphu.Focus();
                    txtMaBenhphu.SelectAll();
                }
            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình thêm thông tin vào lưới");
            }
        }
        private bool hasMorethanOne = true;
        private bool isLike = true;
        private void txtMaBenhChinh_TextChanged(object sender, EventArgs e)
        {
            try
            {
                hasMorethanOne = true;
                DataRow[] arrDr;
                isLike = false;
                //txtMaBenhChinh.Text. = txtMaBenhChinh.Text.ToUpper();
                if (isLike)
                    arrDr =
                        globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " like '" +
                                                             Utility.sDbnull(txtMaBenhChinh.Text, "") +
                                                             "%'");
                else
                    arrDr =
                        globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " = '" +
                                                             Utility.sDbnull(txtMaBenhChinh.Text, "") +
                                                             "'");
                if (!string.IsNullOrEmpty(txtMaBenhChinh.Text))
                {
                    if (arrDr.GetLength(0) == 1)
                    {
                        hasMorethanOne = false;
                        txtTenBenhChinh.Text = Utility.sDbnull(arrDr[0][DmucBenh.Columns.TenBenh], "");
                        txtMaBenhChinh.Text = arrDr[0][DmucBenh.Columns.MaBenh].ToString();
                    }
                    else
                    {
                        //txtDisease_ID.Text = "-1";
                        //ShowDiseaseList();
                        txtTenBenhChinh.Text = "";
                    }
                }
                else
                {
                    txtTenBenhChinh.Text = "";
                }
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
        }

        private void txtMaBenhChinh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (hasMorethanOne)
                {
                    DSACH_ICD(txtMaBenhChinh, DmucChung.Columns.Ma, 0);
                    hasMorethanOne = false;
                }
            }
        }
        private void DSACH_ICD(EditBox tEditBox, string loaitimkiem, int cp)
        {
            try
            {
                string sFillter = "";
                if (loaitimkiem.ToUpper() == DmucChung.Columns.Ten)
                {
                    sFillter = " Disease_Name like '%" + tEditBox.Text + "%' OR FirstChar LIKE '%" + tEditBox.Text +
                               "%'";
                }
                else if (loaitimkiem == DmucChung.Columns.Ma)
                {
                    sFillter = DmucBenh.Columns.MaBenh + " LIKE '%" + tEditBox.Text + "%'";
                }
                DataRow[] dataRows;
                dataRows = dt_ICD.Select(sFillter);
                if (dataRows.Length == 1)
                {
                    if (cp == 0)
                    {
                        txtMaBenhChinh.Text = "";
                        txtMaBenhChinh.Text = Utility.sDbnull(dataRows[0][DmucBenh.Columns.MaBenh], "");
                        hasMorethanOne = false;
                        txtMaBenhChinh_TextChanged(txtMaBenhChinh, new EventArgs());
                        txtMaBenhChinh.Focus();
                    }
                    else if (cp == 1)
                    {
                        txtMaBenhphu.Text = Utility.sDbnull(dataRows[0][DmucBenh.Columns.MaBenh], "");
                        hasMorethanOne = false;
                        txtMaBenhphu_TextChanged(txtMaBenhphu, new EventArgs());
                        txtMaBenhphu_KeyDown(txtMaBenhphu, new KeyEventArgs(Keys.Enter));
                    }
                }
                else if (dataRows.Length > 1)
                {
                    var frmDanhSachIcd = new frm_DanhSach_ICD(cp);
                    frmDanhSachIcd.dt_ICD = dataRows.CopyToDataTable();
                    frmDanhSachIcd.ShowDialog();
                    if (!frmDanhSachIcd.has_Cancel)
                    {
                        List<GridEXRow> lstSelectedRows = frmDanhSachIcd.lstSelectedRows;
                        if (cp == 0)
                        {
                            isLike = false;
                            txtMaBenhChinh.Text = "";
                            txtMaBenhChinh.Text =
                                Utility.sDbnull(lstSelectedRows[0].Cells[DmucBenh.Columns.MaBenh].Value, "");
                            hasMorethanOne = false;
                            txtMaBenhChinh_TextChanged(txtMaBenhChinh, new EventArgs());
                            txtMaBenhChinh_KeyDown(txtMaBenhChinh, new KeyEventArgs(Keys.Enter));
                        }
                        else if (cp == 1)
                        {
                            if (lstSelectedRows.Count == 1)
                            {
                                isLike = false;
                                txtMaBenhphu.Text = "";
                                txtMaBenhphu.Text =
                                    Utility.sDbnull(lstSelectedRows[0].Cells[DmucBenh.Columns.MaBenh].Value, "");
                                hasMorethanOne = false;
                                txtMaBenhphu_TextChanged(txtMaBenhphu, new EventArgs());
                                txtMaBenhphu_KeyDown(txtMaBenhphu, new KeyEventArgs(Keys.Enter));
                            }
                            else
                            {
                                foreach (GridEXRow row in lstSelectedRows)
                                {
                                    isLike = false;
                                    txtMaBenhphu.Text = "";
                                    txtMaBenhphu.Text =
                                        Utility.sDbnull(row.Cells[DmucBenh.Columns.MaBenh].Value, "");
                                    hasMorethanOne = false;
                                    txtMaBenhphu_TextChanged(txtMaBenhphu, new EventArgs());
                                    txtMaBenhphu_KeyDown(txtMaBenhphu, new KeyEventArgs(Keys.Enter));
                                }
                                hasMorethanOne = true;
                            }
                        }
                        tEditBox.Focus();
                    }
                    else
                    {
                        hasMorethanOne = true;
                        tEditBox.Focus();
                    }
                }
                else
                {
                    hasMorethanOne = true;
                    tEditBox.SelectAll();
                }
            }
            catch
            {
            }
            finally
            {
                isLike = true;
            }
        }

        private void txtMaBenhphu_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (hasMorethanOne)
                    {
                        DSACH_ICD(txtMaBenhphu, DmucChung.Columns.Ma, 1);
                        txtMaBenhphu.SelectAll();
                    }
                    else
                    {
                        cmdAddMaBenhPhu_Click(cmdAddMaBenhPhu, new EventArgs());
                        txtMaBenhphu.SelectAll();
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
        }

        private void txtMaBenhphu_TextChanged(object sender, EventArgs e)
        {
            hasMorethanOne = true;
            DataRow[] arrDr;
            if (isLike)
                arrDr =
                    globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " like '" +
                                                         Utility.sDbnull(txtMaBenhphu.Text, "") +
                                                         "%'");
            else
                arrDr =
                    globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " = '" +
                                                         Utility.sDbnull(txtMaBenhphu.Text, "") +
                                                         "'");
            if (!string.IsNullOrEmpty(txtMaBenhphu.Text))
            {
                if (arrDr.GetLength(0) == 1)
                {
                    hasMorethanOne = false;
                    txtMaBenhphu.Text = arrDr[0][DmucBenh.Columns.MaBenh].ToString();
                    txtTenBenhPhu.Text = Utility.sDbnull(arrDr[0][DmucBenh.Columns.TenBenh], "");
                    TEN_BENHPHU = txtTenBenhPhu.Text;
                    //  txtDisease_ID.Text = Utility.sDbnull(arrDr[0][DmucBenh.Columns.DiseaseId], "-1");
                }
                else
                {
                    //txtDisease_ID.Text = "-1";
                    txtTenBenhPhu.Text = "";
                    TEN_BENHPHU = "";
                }
            }
            else
            {
                //  txtDisease_ID.Text = "-1";

                txtMaBenhphu.Text = "";
                TEN_BENHPHU = "";
                //cmdSearchBenhChinh.PerformClick();
            }
        }
    }
}