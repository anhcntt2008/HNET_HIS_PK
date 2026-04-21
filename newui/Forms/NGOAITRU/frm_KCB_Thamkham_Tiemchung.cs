using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using NLog;
using SubSonic;
using VNS.HIS.UI.Forms.Dungchung.UCs;
using VNS.Libs;
using VNS.HIS.DAL;
using VNS.UI.QMS;
using VNS.Properties;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;

namespace VNS.HIS.UI.NGOAITRU
{
    /// <summary>
    /// 06/11/2013 3h57
    /// </summary>
    public partial class frm_KCB_Thamkham_Tiemchung : BaseForm
    {
        KCB_THAMKHAM _KCB_THAMKHAM = new KCB_THAMKHAM();
        KCB_KEDONTHUOC _KCB_KEDONTHUOC = new KCB_KEDONTHUOC();
        private readonly Logger log;
        bool _buttonClick = false;
        private int Distance = 488;
        private int Exam_ID = -1;
        public KcbLuotkham objLuotkham=null;
        public KcbDanhsachBenhnhan objBenhnhan=null;
        KcbDangkyKcb objkcbdangky = null;
        private bool Selected;
        private string TEN_BENHPHU = "";
        private bool hasMorethanOne = true;
        private string _rowFilter = "1=1";
        private bool b_Hasloaded;
        private DataSet ds = new DataSet();
        private DataTable dt_ICD = new DataTable();
        private DataTable m_dtDoctorAssign;
        private DataTable m_dtChitietDonthuoc = new DataTable();
        private DataTable m_dtDonthuocChitiet_View = new DataTable();
        private DataTable m_kl;
        private string m_strDefaultLazerPrinterName = "";

        /// <summary>
        /// hàm thực hiện việc chọn bệnh nhân
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private string m_strMaLuotkham = "";

        private DataTable m_dtDanhsachbenhnhanthamkham = new DataTable();
        private frm_DanhSachKham objSoKham;
        private GridEXRow row_Selected;
        private bool trieuchung;
        string Args = "ALL";
        private string kieukham = "ALL";
        public frm_KCB_Thamkham_Tiemchung(string sThamso)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            KeyPreview = true;
            Args = sThamso;
            log = LogManager.GetCurrentClassLogger();

            List<string> listKieukham = sThamso.Split(';').ToList();
            foreach (var row in listKieukham)
            {
                kieukham = kieukham + "," + row.Split('-')[1];
            }
           
            dtInput_Date.Value =
                dtpCreatedDate.Value=dtNgayNhapVien.Value = globalVariables.SysDate;

            dtFromDate.Value = globalVariables.SysDate;
            dtToDate.Value = globalVariables.SysDate;

            LoadLaserPrinters();
            CauHinhQms();
            CauHinhThamKham();
            txtIdKhoaNoiTru.Visible = txtPatientDept_ID.Visible = globalVariables.IsAdmin;
            InitEvents();
        }
        void InitEvents()
        {
            FormClosing += frm_LAOKHOA_Add_TIEPDON_BN_FormClosing;
            Load+=new EventHandler(frm_KCB_Thamkham_Tiemchung_Load);
            KeyDown+=new KeyEventHandler(frm_KCB_Thamkham_Tiemchung_KeyDown);
            txtSoKham.LostFocus += txtSoKham_LostFocus;
            txtSoKham.KeyDown+=new KeyEventHandler(txtSoKham_KeyDown);
            cmdSearch.Click+=new EventHandler(cmdSearch_Click);
            radChuaKham.CheckedChanged+=new EventHandler(radChuaKham_CheckedChanged);
            radDaKham.CheckedChanged+=new EventHandler(radDaKham_CheckedChanged);
            txtPatient_Code.KeyDown+=new KeyEventHandler(txtPatient_Code_KeyDown);
            grdList.ColumnButtonClick+=new ColumnActionEventHandler(grdList_ColumnButtonClick);
            grdList.KeyDown += new KeyEventHandler(grdList_KeyDown);
            grdList.DoubleClick += new EventHandler(grdList_DoubleClick);
            grdList.MouseClick += new MouseEventHandler(grdList_MouseClick);
            grdPresDetail.UpdatingCell += grdPresDetail_UpdatingCell;
            cmdSave.Click+=new EventHandler(cmdSave_Click);

            cmdChuyenVien.Click += cmdChuyenVien_Click;
            cmdCauHinh.Click+=new EventHandler(cmdCauHinh_Click);
            
            cboLaserPrinters.SelectedIndexChanged+=new EventHandler(cboLaserPrinters_SelectedIndexChanged);

            cboA4Donthuoc.SelectedIndexChanged += new EventHandler(cboA4_SelectedIndexChanged);
            cboPrintPreviewDonthuoc.SelectedIndexChanged += new EventHandler(cboPrintPreview_SelectedIndexChanged);
            cmdCreateNewPres.Click+=new EventHandler(cmdCreateNewPres_Click);
            cmdUpdatePres.Click+=new EventHandler(cmdUpdatePres_Click);
            cmdDeletePres.Click+=new EventHandler(cmdDeletePres_Click);
            cmdPrintPres.Click+=new EventHandler(cmdPrintPres_Click);

            mnuDelDrug.Click+=new EventHandler(mnuDelDrug_Click);
            cmdThamkhamConfig.Click += new EventHandler(cmdThamkhamConfig_Click);
            cmdUnlock.Click += new EventHandler(cmdUnlock_Click);
            cmdChuyenPhong.Click += new EventHandler(cmdChuyenPhong_Click);
            txtKet_Luan._OnShowData += new UCs.AutoCompleteTextbox_Danhmucchung.OnShowData(txtKet_Luan__OnShowData);
            txtChongchidinhkhac._OnShowData += new UCs.AutoCompleteTextbox_Danhmucchung.OnShowData(txtChongchidinhkhac__OnShowData);
            txtHuongdieutri._OnShowData += new UCs.AutoCompleteTextbox_Danhmucchung.OnShowData(txtHuongdieutri__OnShowData);
            txtKet_Luan._OnSaveAs += new UCs.AutoCompleteTextbox_Danhmucchung.OnSaveAs(txtKet_Luan__OnSaveAs);
            txtChongchidinhkhac._OnSaveAs += new UCs.AutoCompleteTextbox_Danhmucchung.OnSaveAs(txtChongchidinhkhac__OnSaveAs);
            txtHuongdieutri._OnSaveAs += new UCs.AutoCompleteTextbox_Danhmucchung.OnSaveAs(txtHuongdieutri__OnSaveAs);
            cmdLuuChandoan.Click += cmdLuuChandoan_Click;
            //txtChongchidinhkhac._OnShowData += txtChongchidinhkhac__OnShowData;
            txtPhanungSautiem._OnShowData += txtPhanungSautiem__OnShowData;
            chkKPL_All.CheckedChanged += chkKPL_All_CheckedChanged;
            chkKPL_Daochon.CheckedChanged += chkKPL_Daochon_CheckedChanged;
            chkKL_All.CheckedChanged += chkKL_All_CheckedChanged;
            chkKL_Daochon.CheckedChanged += chkKL_Daochon_CheckedChanged;


            chkKPL1.CheckedChanged += _CheckedChanged;
            chkKPL2.CheckedChanged += _CheckedChanged;
            chkKPL3.CheckedChanged += _CheckedChanged;
            chkKPL4.CheckedChanged += _CheckedChanged;
            chkKPL5.CheckedChanged += _CheckedChanged;
            chkKPL6.CheckedChanged += _CheckedChanged;
            chkKPL7.CheckedChanged += _CheckedChanged;
            chkKPL8.CheckedChanged += _CheckedChanged;
            chkKPL12.CheckedChanged += _CheckedChanged;
            chkKPL13.CheckedChanged += _CheckedChanged;
            chkKPL14.CheckedChanged += _CheckedChanged;

            chkKL2.CheckedChanged += _CheckedChanged;
            chkKL3.CheckedChanged += _CheckedChanged;

            chkPhanungVacxin.CheckedChanged += chkPhanungVacxin_CheckedChanged;
            txtVacxin._OnEnterMe += txtVacxin__OnEnterMe;
            cmdDatiem.Click += cmdDatiem_Click;
            cmdChuatiem.Click += cmdChuatiem_Click;

            chkMuithu.CheckedChanged += chkMuithu_CheckedChanged;
            chkHennhaclai.CheckedChanged += chkHennhaclai_CheckedChanged;

            cmdInbangke.Click += cmdInbangke_Click;
            txtKQ._OnShowData += txtKQ__OnShowData;
            txtLydotiem._OnShowData += txtLydotiem__OnShowData;
            chkNgaytiem.CheckedChanged += chkNgaytiem_CheckedChanged;
            cmdKecongtiem.Click += cmdKecongtiem_Click;
            cmdInbangke_1.Click += cmdInbangke_1_Click;
            cmdLapphieuhenTC.Click += cmdLapphieuhenTC_Click;
        }

        void cmdLapphieuhenTC_Click(object sender, EventArgs e)
        {
            if (objBenhnhan != null && objLuotkham != null && objkcbdangky != null)
            {
                frm_KCB_Lapphieuhen_Tiemchung _Lapphieuhen_Tiemchung = new frm_KCB_Lapphieuhen_Tiemchung();
                _Lapphieuhen_Tiemchung.objLuotkham = objLuotkham;
                _Lapphieuhen_Tiemchung.objBN = objBenhnhan;
                _Lapphieuhen_Tiemchung.ShowDialog();
            }
        }

        void cmdInbangke_1_Click(object sender, EventArgs e)
        {
            cmdInbangke_Click(cmdInbangke, e);
        }
        DataTable m_dtCongtiem = new DataTable();
        void LayCongtiem()
        {
            m_dtCongtiem = new Select().From(KcbChidinhcl.Schema)
                .Where(KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan)
                .And(KcbChidinhcl.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham)
                .And(KcbChidinhcl.Columns.KieuChidinh).IsEqualTo(4)
                .ExecuteDataSet().Tables[0];
            if (m_dtCongtiem != null && m_dtCongtiem.Rows.Count > 0)
            {
                errorProvider1.Clear();
            }
            else
                errorProvider1.SetError(cmdKecongtiem, "Chú ý: Chưa kê khai công tiêm chủng");
        }
        void cmdKecongtiem_Click(object sender, EventArgs e)
        {
            if (m_dtChitietDonthuoc != null && m_dtChitietDonthuoc.Rows.Count <= 0)
            {
                Utility.ShowMsg("Chú ý: Bạn nên kê vắc xin tiêm trước khi kê công tiêm chủng");
            }
            DataRow[] arrDr = m_dtCongtiem.Select("1=1");
            if (arrDr.Length <= 0)
                ThemCongtiem();
            else
                CapnhatCongtiem(Utility.Int64Dbnull(arrDr[0]["id_chidinh"], 0));
        }
        private void ThemCongtiem()
        {
            try
            {
                frm_KCB_CHIDINH_CLS frm = new frm_KCB_CHIDINH_CLS("CONGTIEM", 4);
                frm.txtAssign_ID.Text = "-100";
                frm.AutoAddAfterCheck = true;
                frm.Exam_ID = Utility.Int32Dbnull(txtExam_ID.Text);
                frm.objLuotkham = objLuotkham;
                frm.objBenhnhan = objBenhnhan;
                frm.objPhieudieutriNoitru = null;
                frm.m_eAction = action.Insert;
                frm.txtAssign_ID.Text = "-1";
                frm.HosStatus = 0;
                frm.ShowDialog();
                if (!frm.m_blnCancel)
                {
                    LayCongtiem();
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.ToString());
            }
            finally
            {
                txtPatient_Code.Focus();
                txtPatient_Code.SelectAll();
            }
        }
        private void CapnhatCongtiem(long idChidinh)
        {
            try
            {
                frm_KCB_CHIDINH_CLS frm = new frm_KCB_CHIDINH_CLS("CONGTIEM", 4);
                frm.txtAssign_ID.Text = "-100";
                frm.AutoAddAfterCheck = true;
                frm.Exam_ID = Utility.Int32Dbnull(txtExam_ID.Text); 
                frm.objLuotkham = objLuotkham;
                frm.objBenhnhan = objBenhnhan;
                frm.objPhieudieutriNoitru = null;
                frm.m_eAction = action.Update;
                frm.txtAssign_ID.Text = idChidinh.ToString();
                frm.HosStatus = 0;
                frm.ShowDialog();
                if (!frm.m_blnCancel)
                {
                    LayCongtiem();
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.ToString());
            }
            finally
            {
                txtPatient_Code.Focus();
                txtPatient_Code.SelectAll();
            }
        }
        void chkNgaytiem_CheckedChanged(object sender, EventArgs e)
        {
            dtpNgaysudung.Enabled = chkNgaytiem.Checked;
            if (chkNgaytiem.Checked)
                dtpNgaysudung.Focus();
        }

        void txtLydotiem__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtLydotiem.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtLydotiem.myCode;
                txtLydotiem.Init();
                txtLydotiem.SetCode(oldCode);
                txtLydotiem.Focus();
            }    
        }

        void txtKQ__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtKQ.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtKQ.myCode;
                txtKQ.Init();
                txtKQ.SetCode(oldCode);
                txtKQ.Focus();
            }    
        }

        void cmdInbangke_Click(object sender, EventArgs e)
        {
            if (_kcbChandoanKetluan == null)
            {
                Utility.ShowMsg("Bạn cần lưu thông tin khám phân loại và phải kê đơn vắc xin trước khi thực hiện in bảng kê trước tiêm chủng");
                return;
            }
            if (_kcbChandoanKetluan != null && objLuotkham != null && objkcbdangky != null)
            {
                DataTable dtData = _KCB_THAMKHAM.KcbTiemchungInbangketruocTiemchung(objLuotkham.IdBenhnhan, objLuotkham.MaLuotkham, _kcbChandoanKetluan.IdKham, -1, -1);
                
                if (dtData.Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không tìm thấy dữ liệu báo cáo theo điều kiện bạn chọn", "Thông báo", MessageBoxIcon.Information);
                    return;
                }
                string tieude = "", reportname = "";
                Utility.UpdateLogotoDatatable(ref dtData);
                string reportCode = "thamkham_Inbangketruoctiemchung_nguoilon";
                TimeSpan c = objLuotkham.NgayTiepdon - Convert.ToDateTime(objBenhnhan.NgaySinh);
                int ngay = Utility.Int32Dbnull(c.TotalDays);
                if (Utility.sDbnull(objBenhnhan.SoTiemchungQg, "") != "")
                {
                    Utility.CreateBarcodeData(ref dtData, objBenhnhan.SoTiemchungQg);
                }
                else
                {
                    Utility.CreateBarcodeData(ref dtData, objLuotkham.MaLuotkham);
                }
                decimal tong_tien = 0;
                decimal thanhtien_khac = 0;
                decimal thanhtien_vaccine = 0; 
                if (dtData.Columns.Contains("thanhtien_khac"))
                    thanhtien_khac = Convert.ToDecimal(Utility.sDbnull(dtData.Rows[0]["thanhtien_khac"], 0));
                if (dtData.Columns.Contains("thanh_tien"))
                {
                    foreach (DataRow row in dtData.AsEnumerable())
                    {
                        thanhtien_vaccine = thanhtien_vaccine + Convert.ToDecimal(Utility.sDbnull(row["thanh_tien"], 0));
                    }
                }
                tong_tien = thanhtien_khac + thanhtien_vaccine;

                if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_QRCODE", "0", false) == "1")
                {
                    string noi_dung = THU_VIEN_CHUNG.Laygiatrithamsohethong("BANK_NOIDUNG_CHUYENKHOAN", "", false);

                    string qRstring = QrCodeBank.QrCodeString(tong_tien.ToString("####"), string.Format("{0}", objLuotkham.MaLuotkham));
                    if (tong_tien > 0)
                    {
                        Utility.CreateQrCode(ref dtData, qRstring);
                    }

                }
              
                THU_VIEN_CHUNG.CreateXML(dtData, "thamkham_tiemchung_bangketruoctiemchung.xml");
                Dotuoi enDotuoi = Dotuoi.TreSosinh;
                if (ngay > 30)
                {
                    enDotuoi = Dotuoi.Nguoilon;
                }
                reportCode = enDotuoi == Dotuoi.TreSosinh ? "thamkham_Inbangketruoctiemchung_tresosinh" : "thamkham_Inbangketruoctiemchung_nguoilon";
                var crpt = Utility.GetReport(reportCode, ref tieude, ref reportname);
                if (crpt == null) return;

                if (string.IsNullOrEmpty(globalVariables.gv_strTenNhanvien)) ;
                try
                {
                    frmPrintPreview objForm = new frmPrintPreview(tieude, crpt, true, dtData.Rows.Count <= 0 ? false : true);
                    crpt.SetDataSource(dtData);
                    objForm.mv_sReportFileName = Path.GetFileName(reportname);
                    objForm.mv_sReportCode = reportCode;
                    Utility.SetParameterValue(crpt,"ParentBranchName", globalVariables.ParentBranch_Name);
                    Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                    Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                    Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                    Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                    Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                    Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName,objLuotkham.NgayTiepdon));
                    objForm.crptViewer.ReportSource = crpt;
                    objForm.ShowDialog();
                }
                catch (Exception ex)
                {
                    log.Error(ex.ToString());
                    Utility.ShowMsg(ex.Message);
                }
                PerformAction();
            }
        }

        void chkHennhaclai_CheckedChanged(object sender, EventArgs e)
        {
            dtpHennhaclai.Enabled = chkHennhaclai.Checked;
            if (chkHennhaclai.Checked)
                dtpHennhaclai.Focus();
        }

        void chkMuithu_CheckedChanged(object sender, EventArgs e)
        {
            txtMuithu.Enabled = chkMuithu.Checked;
            txtMuithu.ReadOnly = !chkMuithu.Checked;
            if (chkMuithu.Checked)
                txtMuithu.Focus();
        }

        void cmdChuatiem_Click(object sender, EventArgs e)
        {
            try
            {
               
                _KCB_THAMKHAM.DanhdautrangthaiTiem(_objChitiet, objkcbdangky.IdKham, false);
                if (_objChitiet != null)
                {
                    _objChitiet.DaDung = 0;
                    DataRow[] arrDr = m_dtChitietDonthuoc.Select(KcbDonthuocChitiet.Columns.IdChitietdonthuoc + "=" + _objChitiet.IdChitietdonthuoc.ToString());
                    if (arrDr.Length > 0)
                    {
                        arrDr[0][KcbDonthuocChitiet.Columns.DaDung] = 0;
                        m_dtChitietDonthuoc.AcceptChanges();
                    }

                }
                else
                {
                    foreach (DataRow dr in m_dtChitietDonthuoc.Rows)
                    {
                        dr[KcbDonthuocChitiet.Columns.DaDung] = 0;

                    }
                    m_dtChitietDonthuoc.AcceptChanges();
                }
                ModifyButtonTiemChung();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                log.Error(ex.ToString());
            }
        }

        void cmdDatiem_Click(object sender, EventArgs e)
        {
            try
            {
                _KCB_THAMKHAM.DanhdautrangthaiTiem(_objChitiet, objkcbdangky.IdKham, true);
                if (_objChitiet != null)
                {
                    _objChitiet.DaDung = 1;
                    DataRow[] arrDr = m_dtChitietDonthuoc.Select(KcbDonthuocChitiet.Columns.IdChitietdonthuoc + "=" + _objChitiet.IdChitietdonthuoc.ToString());
                    if (arrDr.Length > 0)
                    {
                        arrDr[0][KcbDonthuocChitiet.Columns.DaDung] = 1;
                        m_dtChitietDonthuoc.AcceptChanges();
                    }

                }
                else
                {
                    foreach (DataRow dr in m_dtChitietDonthuoc.Rows)
                    {
                        dr[KcbDonthuocChitiet.Columns.DaDung] = 1;

                    }
                    m_dtChitietDonthuoc.AcceptChanges();
                }
                ModifyButtonTiemChung();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                log.Error(ex.ToString());
            }
        }

        void Luurieng()
        {
            if (!chkPhanungVacxin.Checked)
            {
                Utility.SetMsg(lblMsg, "Bạn cần chọn vắc xin cần lưu riêng",true);
                chkPhanungVacxin.Focus();
                return;
            }
            if (_objChitiet==null)
            {
                Utility.SetMsg(lblMsg, "Bạn cần chọn vắc xin cần lưu riêng", true);
                txtVacxin.Focus();
                return;
            }
            if (Utility.Int32Dbnull(txtMuithu.Text,-1)<=0)
            {
                Utility.SetMsg(lblMsg, "Số mũi phải lớn hơn hoặc bằng 1", true);
                txtMuithu.Focus();
                return;
            }
            if (_objChitiet != null)
            {
                _objChitiet.PhanungSautiem = txtPhanungSautiem.myCode;
                _objChitiet.Xutri = txtHuongdieutri.myCode;
                _objChitiet.KetluanNguyennhan = txtKet_Luan.myCode;
                _objChitiet.NgaySudung = dtpNgaysudung.Value;
                _objChitiet.LydoTiemchung = txtLydotiem.myCode;
                _objChitiet.KetQua = txtKQ.myCode;
                _objChitiet.MuiThu = Utility.ByteDbnull(txtMuithu.Text, 1);
                if (chkHennhaclai.Checked)
                    _objChitiet.NgayhenMuiketiep = dtpHennhaclai.Value;
                else
                    _objChitiet.NgayhenMuiketiep = null;
                _objChitiet.NguoiTiem = Utility.Int16Dbnull(txtNguoitiem.MyID,-1);
                _KCB_THAMKHAM.LuuHoibenhvaChandoan(null, _objChitiet, true);
            }
        }
        KcbDonthuocChitiet _objChitiet = null;
        void txtVacxin__OnEnterMe()
        {
            try
            {
                errorProvider1.Clear();
                if (chkPhanungVacxin.Checked)
                {
                    _objChitiet = KcbDonthuocChitiet.FetchByID(Utility.sDbnull(txtVacxin.MyID, "-1"));
                    if (_objChitiet != null)
                    {
                        txtPhanungSautiem.SetCode(_objChitiet.PhanungSautiem);
                        txtHuongdieutri.SetCode(_objChitiet.Xutri);
                        txtKet_Luan.SetCode( _objChitiet.KetluanNguyennhan);
                        txtKQ.SetCode(_objChitiet.KetQua);
                        txtMuithu.Text = Utility.sDbnull(_objChitiet.MuiThu);
                        txtNguoitiem.SetId(_objChitiet.NguoiTiem);
                        txtLydotiem.SetCode(_objChitiet.LydoTiemchung);
                        chkMuithu.Enabled = _objChitiet != null;
                        chkHennhaclai.Enabled = chkNgaytiem.Enabled = chkMuithu.Enabled;
                        chkHennhaclai.Checked =chkHennhaclai.Enabled && _objChitiet.NgayhenMuiketiep != null;
                        if (chkHennhaclai.Checked)
                            if (_objChitiet.NgayhenMuiketiep != null)
                                dtpHennhaclai.Value = _objChitiet.NgayhenMuiketiep.Value;
                            else
                                dtpHennhaclai.Value = globalVariables.SysDate;
                        if (_objChitiet.NgaySudung != null) dtpNgaysudung.Value = _objChitiet.NgaySudung.Value;
                        cmdChuatiem.Enabled = Utility.Byte2Bool(_objChitiet.DaDung);
                        cmdDatiem.Enabled = !cmdChuatiem.Enabled;
                        pnlPhanungsautiem.Enabled = cmdChuatiem.Enabled;
                        if (!pnlPhanungsautiem.Enabled) errorProvider1.SetError(chkPhanungVacxin, "Cần phát vắc xin cho Bệnh nhân và đánh dấu trạng thái Đã tiêm trước khi thực hiện nhập liệu thông tin phản ứng sau tiêm chủng");
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                log.Error(ex.ToString());
            }
        }
        string code1 = "";
        string code2 = "";
        string code3 = "";
        string code4 = "";
        void chkPhanungVacxin_CheckedChanged(object sender, EventArgs e)
        {
            code1 = txtPhanungSautiem.myCode;
            code2 = txtHuongdieutri.myCode;
            code3 = txtKQ.myCode;
            code4 = txtKet_Luan.myCode;
            errorProvider1.Clear();
            txtVacxin.Enabled = chkPhanungVacxin.Checked;
            chkMuithu.Enabled = chkPhanungVacxin.Checked;
            dtpHennhaclai.Enabled = chkPhanungVacxin.Checked;
            txtNguoitiem.Enabled = chkPhanungVacxin.Checked;
            txtLydotiem.Enabled = txtNguoitiem.Enabled;
            chkNgaytiem.Enabled = chkMuithu.Enabled;
            txtVacxin.Focus();
            txtVacxin.SelectAll();
            if (!chkPhanungVacxin.Checked)
            {
                _objChitiet = null;
                if (_kcbChandoanKetluan != null)
                {
                    txtPhanungSautiem.SetCode(_kcbChandoanKetluan.PhanungSautiemchung);
                    txtHuongdieutri.SetCode(_kcbChandoanKetluan.HuongDieutri);
                    txtKet_Luan.SetCode(_kcbChandoanKetluan.KetluanNguyennhan);
                    txtKQ.SetCode(_kcbChandoanKetluan.Ketluan);
                }
                ModifyButtonTiemChung();
            }
            else
            {
                _objChitiet = KcbDonthuocChitiet.FetchByID(Utility.sDbnull(txtVacxin.MyID, "-1"));
                if (_objChitiet != null)
                {
                    txtPhanungSautiem.SetCode(_objChitiet.PhanungSautiem);
                    txtHuongdieutri.SetCode(_objChitiet.Xutri);
                    txtKet_Luan.SetCode(_objChitiet.KetluanNguyennhan);
                    txtKQ.SetCode(_objChitiet.KetQua);
                    txtMuithu.Text = Utility.sDbnull(_objChitiet.MuiThu);
                    txtNguoitiem.SetId(_objChitiet.NguoiTiem);
                    txtLydotiem.SetCode(_objChitiet.LydoTiemchung);
                    chkMuithu.Enabled = _objChitiet != null;
                    chkHennhaclai.Checked = chkHennhaclai.Enabled = chkMuithu.Enabled;
                    if (chkHennhaclai.Checked && _objChitiet.NgayhenMuiketiep!=null)
                        dtpHennhaclai.Value = _objChitiet.NgayhenMuiketiep.Value;
                    if (_objChitiet.NgaySudung != null) dtpNgaysudung.Value = _objChitiet.NgaySudung.Value;
                    cmdChuatiem.Enabled = Utility.Byte2Bool(_objChitiet.DaDung);
                    cmdDatiem.Enabled = !cmdChuatiem.Enabled;
                    pnlPhanungsautiem.Enabled = cmdChuatiem.Enabled;
                    if (!pnlPhanungsautiem.Enabled) errorProvider1.SetError(chkPhanungVacxin, "Cần phát vắc xin cho Bệnh nhân và đánh dấu trạng thái Đã tiêm trước khi thực hiện nhập liệu thông tin phản ứng sau tiêm chủng");
                }
                else
                {
                    txtPhanungSautiem.SetCode("-1");
                    txtHuongdieutri.SetCode("-1");
                    txtKQ.SetCode("-1");
                    txtKet_Luan.SetCode("-1");
                    chkHennhaclai.Checked = false;
                    cmdChuatiem.Enabled = cmdDatiem.Enabled = pnlPhanungsautiem.Enabled = false;
                }
            }
            
        }

        void _CheckedChanged(object sender, EventArgs e)
        {
           bool notEnough1 = chkKPL1.Checked || chkKPL2.Checked || chkKPL3.Checked || chkKPL4.Checked || chkKPL5.Checked || chkKPL6.Checked || chkKPL7.Checked || chkKPL8.Checked || chkKPL9.Checked
                || chkKPL12.Checked || chkKPL13.Checked || chkKPL14.Checked;
           bool notEnough2 = chkKL2.Checked || chkKL3.Checked;

           chkKL1.Enabled=  !notEnough1 && !notEnough2;
           chkKL1.Checked = !notEnough1 && !notEnough2 && chkKL1.Checked;
            errorProvider1.Clear();
            if (grdPresDetail.GetDataRows().Length > 0 && ((UICheckBox)sender).Checked)
            {
                ((UICheckBox)sender).Checked = false;
                errorProvider1.SetError(cmdLuuChandoan, "Đã có đơn vắc xin nên không cho phép đánh dấu các điều kiện không đủ điều kiện tiêm chủng");
            }
        }

        void chkKL_Daochon_CheckedChanged(object sender, EventArgs e)
        {
            chkKL1.Checked = !chkKL1.Checked;
            chkKL2.Checked = !chkKL2.Checked;
            chkKL3.Checked = !chkKL3.Checked; 
        }

        void chkKL_All_CheckedChanged(object sender, EventArgs e)
        {
            chkKL1.Checked = chkKL2.Checked = chkKL3.Checked = chkKL_All.Checked;
        }

        void chkKPL_Daochon_CheckedChanged(object sender, EventArgs e)
        {
            chkKPL1.Checked = !chkKPL1.Checked;
            chkKPL2.Checked = !chkKPL2.Checked;
            chkKPL3.Checked = !chkKPL3.Checked;
            chkKPL4.Checked = !chkKPL4.Checked;
            chkKPL5.Checked = !chkKPL5.Checked;
            chkKPL6.Checked = !chkKPL6.Checked;
            chkKPL7.Checked = !chkKPL7.Checked;
            chkKPL8.Checked = !chkKPL8.Checked;
            chkKPL9.Checked = !chkKPL9.Checked;
            chkKPL12.Checked = !chkKPL12.Checked;
            chkKPL13.Checked = !chkKPL13.Checked;
            chkKPL14.Checked = !chkKPL14.Checked; 

        }
        void chkKPL_All_CheckedChanged(object sender, EventArgs e)
        {
            chkKPL1.Checked =
                chkKPL2.Checked =
                chkKPL3.Checked =
                chkKPL4.Checked =
                chkKPL5.Checked = chkKPL6.Checked = chkKPL7.Checked = chkKPL8.Checked = chkKPL9.Checked = chkKPL12.Checked = chkKPL13.Checked = chkKPL14.Checked= chkKPL_All.Checked;

        }

        void txtPhanungSautiem__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPhanungSautiem.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPhanungSautiem.myCode;
                txtPhanungSautiem.Init();
                txtPhanungSautiem.SetCode(oldCode);
                txtPhanungSautiem.Focus();
            } 
        }
        void txtChongchidinhkhac__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtChongchidinhkhac.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtChongchidinhkhac.myCode;
                txtChongchidinhkhac.Init();
                txtChongchidinhkhac.SetCode(oldCode);
                txtChongchidinhkhac.Focus();
            }
        }
        void cmdChuyenVien_Click(object sender, EventArgs e)
        {
            frm_chuyenvien chuyenvien = new frm_chuyenvien();
            chuyenvien.txtMaluotkham.Text = objLuotkham.MaLuotkham;
            chuyenvien.txtChandoan1.Text = "KHÔNG";
            chuyenvien.txtdauhieucls._Text = "KHÔNG";
            chuyenvien.txtHuongdieutri._Text = "KHÔNG";
            chuyenvien.txtketquaCls.Text = "KHÔNG";
            chuyenvien.txtThuocsudung.Text = "KHÔNG";
            chuyenvien.txtTrangthainguoibenh._Text = txtPhanungSautiem.Text;
            chuyenvien.txtMaluotkham_KeyDown(chuyenvien.txtMaluotkham,new KeyEventArgs(Keys.Enter));
            chuyenvien.ShowDialog();
        }
        void cmdLuuChandoan_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkPhanungVacxin.Checked)
                    Luurieng();
                else
                {
                   ActionResult actionResult =  _KCB_THAMKHAM.LuuHoibenhvaChandoan(TaoDulieuChandoanKetluan(), null, true);
                    switch (actionResult)
                    {
                       case ActionResult.Success:
                            Utility.SetMsg(lblMsg, "Lưu thông tin thành công", false);
                            break;
                        case    ActionResult.Error:
                            Utility.SetMsg(lblMsg, "Lưu thông tin thành công", true);
                            break;
                    }
                }
            }
            catch (Exception)
            {
                
                throw;
            }
           
        }

        void grdPresDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
        {
            if (!Utility.isValidGrid(grdPresDetail)) return;
            if (e.Column.Key == "stt_in")
            {
                long idChitietdonthuoc = Utility.Int64Dbnull(grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, 0);
                if (idChitietdonthuoc > -1)
                    new KCB_KEDONTHUOC().Capnhatchidanchitiet(idChitietdonthuoc, KcbDonthuocChitiet.Columns.SttIn, e.Value.ToString());
                this.grdPresDetail.UpdateData();
            }
            if (e.Column.Key == "mota_them_chitiet" )
            {
                long idChitietdonthuoc = Utility.Int64Dbnull(grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, 0);
                if (idChitietdonthuoc > -1)
                    new KCB_KEDONTHUOC().Capnhatchidanchitiet(idChitietdonthuoc,KcbDonthuocChitiet.Columns.MotaThem, e.Value.ToString());
                this.grdPresDetail.UpdateData();
            }
        }
        void txtHuongdieutri__OnSaveAs()
        {
            if (Utility.DoTrim(txtHuongdieutri.Text) == "") return;
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtHuongdieutri.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtHuongdieutri.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtHuongdieutri.myCode;
                txtHuongdieutri.Init();
                txtHuongdieutri.SetCode(oldCode);
                txtHuongdieutri.Focus();
            }    
        }
        void txtChongchidinhkhac__OnSaveAs()
        {
            if (Utility.DoTrim(txtChongchidinhkhac.Text) == "") return;
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtChongchidinhkhac.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtChongchidinhkhac.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtChongchidinhkhac.myCode;
                txtChongchidinhkhac.Init();
                txtChongchidinhkhac.SetCode(oldCode);
                txtChongchidinhkhac.Focus();
            }
        }

        void txtKet_Luan__OnSaveAs()
        {
            if (Utility.DoTrim(txtKet_Luan.Text) == "") return;
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtKet_Luan.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtKet_Luan.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtKet_Luan.myCode;
                txtKet_Luan.Init();
                txtKet_Luan.SetCode(oldCode);
                txtKet_Luan.Focus();
            }    
        }
        void txtHuongdieutri__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtHuongdieutri.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtHuongdieutri.myCode;
                txtHuongdieutri.Init();
                txtHuongdieutri.SetCode(oldCode);
                txtHuongdieutri.Focus();
            } 
        }

        void txtKet_Luan__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtKet_Luan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtKet_Luan.myCode;
                txtKet_Luan.Init();
                txtKet_Luan.SetCode(oldCode);
                txtKet_Luan.Focus();
            } 
        }

        void cmdChuyenPhong_Click(object sender, EventArgs e)
        {
            try
            {
                Utility.SetMsg(lblMsg, "", false);
                if (objkcbdangky == null)
                {
                    Utility.ShowMsg("Bạn cần chọn bệnh nhân trước khi thực hiện chuyển phòng khám", "");
                    return;
                }
                var chuyenPhongkham = new frm_ChuyenPhongkham(Args);
                chuyenPhongkham.objDangkyKcb_Cu = objkcbdangky;
                chuyenPhongkham.MA_DTUONG = objkcbdangky.MaDoituongkcb;
                chuyenPhongkham.dongia = objkcbdangky.DonGia;
                chuyenPhongkham.txtPhonghientai.Text = txtPhongkham.Text;

                chuyenPhongkham.ShowDialog();
                if (!chuyenPhongkham.m_blnCancel)
                {
                    Utility.SetMsg(lblMsg, "Chuyển phòng khám thành công. Mời bạn chọn bệnh nhân khác để thăm khám",
                                   false);
                    DataRow[] arrDr = m_dtDanhsachbenhnhanthamkham.Select("id_kham=" + objkcbdangky.IdKham.ToString());
                    if (arrDr.Length > 0)
                    {
                        arrDr[0]["ten_phongkham"] = chuyenPhongkham.cboKieuKham.Text;
                        arrDr[0]["id_phongkham"] = chuyenPhongkham.objDichvuKCB.IdPhongkham;
                        m_dtDanhsachbenhnhanthamkham.AcceptChanges();
                    }
                    string filter = "";
                    filter = "id_phongkham=" + Utility.Int32Dbnull(cboPhongKhamNgoaiTru.SelectedValue, -1).ToString();
                    if (Utility.Int32Dbnull(cboPhongKhamNgoaiTru.SelectedValue, -1) > -1)
                    {
                        m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = "1=1";
                        m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = filter;
                    }
                    else //BN vẫn hiển thị như vậy-->Cần load lại dữ liệu
                    {
                        GetData();
                    }
                    txtPatient_Code.Focus();
                    txtPatient_Code.SelectAll();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi: " + ex.Message);
            }
        }

        void cmdUnlock_Click(object sender, EventArgs e)
        {
            if (Utility.Coquyen("quyen_mokhoa_tatca"))
            {
                Unlock();
            }
            else
            {
                Utility.ShowMsg("Bạn không có quyền mở khóa bệnh nhân", "Cảnh báo", MessageBoxIcon.Warning);
            }
          
        }
        void cmdThamkhamConfig_Click(object sender, EventArgs e)
        {
            frm_Properties frm = new frm_Properties(PropertyLib._ThamKhamProperties);
            frm.ShowDialog();
            CauHinhThamKham();
        }
        private void CauHinhThamKham()
        {
            if (PropertyLib._ThamKhamProperties!=null)
            {
                cboA4Donthuoc.Text = PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4 ? "A4" : "A5";
                cboPrintPreviewDonthuoc.SelectedIndex = PropertyLib._MayInProperties.PreviewInDonthuoc ? 0 : 1;

                cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
                cmdPrintPres.Visible = PropertyLib._ThamKhamProperties.ChophepIndonthuoc;
                grdList.Height = PropertyLib._ThamKhamProperties.ChieucaoluoidanhsachBenhnhan <= 0 ? 0 : PropertyLib._ThamKhamProperties.ChieucaoluoidanhsachBenhnhan;
                grpSearch.Height = PropertyLib._ThamKhamProperties.AntimkiemNangcao ? 0 : 145;
                
            }   
        }
        void grdList_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
                HienthithongtinBn();
        }
        void grdList_MouseClick(object sender, MouseEventArgs e)
        {
            if (PropertyLib._ThamKhamProperties.ViewAfterClick && !_buttonClick )
                HienthithongtinBn();
            _buttonClick = false;
        }

        void cboPrintPreview_SelectedIndexChanged(object sender, EventArgs e)
        {
            PropertyLib._MayInProperties.PreviewInDonthuoc = cboPrintPreviewDonthuoc.SelectedIndex == 0;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

        void cboA4_SelectedIndexChanged(object sender, EventArgs e)
        {
            PropertyLib._MayInProperties.CoGiayInDonthuoc = cboA4Donthuoc.SelectedIndex == 0 ? Papersize.A4 : Papersize.A5;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }
       

        void grdList_DoubleClick(object sender, EventArgs e)
        {
            HienthithongtinBn();
        }
        private void ShowOnMonitor2()
        {
            try
            {
                Screen[] sc;
                sc = Screen.AllScreens;
                IEnumerable<Screen> query = from mh in Screen.AllScreens
                                            select mh;
                //get all the screen width and heights

                if (query.Count() >= 2)
                {
                    objSoKham = new frm_DanhSachKham();
                    if (!CheckOpened(objSoKham.Name))
                    {
                        //SetParameterValueCallback += objSoKham.SetParamValueCallbackFn;
                        objSoKham.FormBorderStyle = FormBorderStyle.None;
                        objSoKham.Left = sc[1].Bounds.Width;
                        objSoKham.Top = sc[1].Bounds.Height;
                        objSoKham.StartPosition = FormStartPosition.CenterScreen;
                        objSoKham.Location = sc[1].Bounds.Location;
                        var p = new Point(sc[1].Bounds.Location.X, sc[1].Bounds.Location.Y);
                        objSoKham.Location = p;
                        objSoKham.WindowState = FormWindowState.Maximized;
                        objSoKham.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message); 
                log.Trace(ex.Message);
            }
        }
        private void ShowScreen()
        {
            try
            {
                if (PropertyLib._HISQMSProperties != null)
                {
                    if (PropertyLib._HISQMSProperties.IsQMS)
                    {
                        ShowOnMonitor2();
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                log.Trace(ex.Message);
            }
        }

        private bool CheckOpened(string name)
        {
            FormCollection fc = Application.OpenForms;

            foreach (Form frm in fc)
            {
                if (frm.Text == name)
                {
                    return true;
                }
            }
            return false;
        }

        private void frm_LAOKHOA_Add_TIEPDON_BN_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                Utility.FreeLockObject(m_strMaLuotkham);
                if (objSoKham != null && !(CheckOpened(objSoKham.Name))) objSoKham.Close();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                log.Trace(ex.Message);
            }
        }
        private void CauHinhQms()
        {
            
            if (PropertyLib._HISQMSProperties.IsQMS)
            {
                ShowScreen();
            }
           
        }

        /// <summary>
        /// hàm thực hiện việc tìm kiếm thông tin của thăm khám
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdSearch_Click(object sender, EventArgs e)
        {
            SearchPatient();
        }
        private void SearchPatient()
        {
            try
            {
                ClearControl();
                m_strMaLuotkham = "";
                objkcbdangky = null;
                objBenhnhan = null;
                objLuotkham = null;
                if (m_dtChitietDonthuoc != null) m_dtChitietDonthuoc.Clear();
                DateTime dtpFormDate = dtFromDate.Value;
                DateTime dtpToDate = dtToDate.Value;
                int status = -1;
                int soKham = -1;
                if (!string.IsNullOrEmpty(txtSoKham.Text))
                {
                    soKham = Utility.Int32Dbnull(txtSoKham.Text, -1);
                    status = -1;
                }
                else
                {
                    status = radChuaKham.Checked ? 0 : 1;
                }

                m_dtDanhsachbenhnhanthamkham =
                    _KCB_THAMKHAM.LayDSachBnhanThamkhamTiemchung(
                        !chkByDate.Checked ? globalVariables.SysDate.AddDays(-7) : dtpFormDate,
                        !chkByDate.Checked ? globalVariables.SysDate : dtpToDate, txtTenBN.Text, status,
                        soKham,Utility.Int32Dbnull(cboPhongKhamNgoaiTru.SelectedValue, -1), kieukham,
                        globalVariables.MA_KHOA_THIEN);
                if (!m_dtDanhsachbenhnhanthamkham.Columns.Contains("MAUSAC"))
                    m_dtDanhsachbenhnhanthamkham.Columns.Add("MAUSAC", typeof(int));
                Utility.SetDataSourceForDataGridEx_Basic(grdList, m_dtDanhsachbenhnhanthamkham, true, true, "", KcbDangkyKcb.Columns.SttKham); //"locked=0", "");
                cmdUnlock.Visible = false;
                ModifyCommmands();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                log.Trace(ex.Message);
            }
        }    
        private void LaydanhsachbacsiChidinh()
        {
            try
            {
               // m_dtDoctorAssign = THU_VIEN_CHUNG.LaydanhsachBacsi(-1,0);
                txtBacsi.Init(globalVariables.gv_dtDmucNhanvien, new List<string>() { DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.MaNhanvien, DmucNhanvien.Columns.TenNhanvien });
                if (globalVariables.gv_intIDNhanvien <= 0)
                {
                    txtBacsi.SetId(-1);
                }
                else
                {
                    txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
                }
                DataTable Nguoitiem =  THU_VIEN_CHUNG.Laydanhsachnhanvien("NGUOITIEM");
                 txtNguoitiem.Init(Nguoitiem, new List<string>() { DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.MaNhanvien, DmucNhanvien.Columns.TenNhanvien });
                txtNguoitiem.SetCode(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEMCHUNG_MANHANVIEN_MACDINH",false));
                if (txtNguoitiem.MyCode == "-1" && globalVariables.gv_intIDNhanvien > 0)
                {
                    txtNguoitiem.SetId(globalVariables.gv_intIDNhanvien);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                log.Trace(ex.Message);
            }
        }
        /// <summary>
        /// hàm thực hiện trạng thái của nút
        /// </summary>
        private void ModifyCommmands()
        {
                cmdPrintPres.Enabled = !string.IsNullOrEmpty(m_strMaLuotkham);
                cmdSave.Enabled = !string.IsNullOrEmpty(m_strMaLuotkham);
                cmdPrintPres.Enabled =Utility.isValidGrid( grdPresDetail) && !string.IsNullOrEmpty(m_strMaLuotkham);
               
                tabDiagInfo.Enabled = !string.IsNullOrEmpty(m_strMaLuotkham);
                cmdPrintPres.Enabled =
                    cmdDeletePres.Enabled =
                    cmdUpdatePres.Enabled = Utility.isValidGrid(grdPresDetail) && !string.IsNullOrEmpty(m_strMaLuotkham);
                cmdInbangke.Enabled = _kcbChandoanKetluan != null && grdPresDetail.GetDataRows().Length > 0;
                chkDaThucHien.Visible = chkDaThucHien.Checked;

                if (objLuotkham != null && (objLuotkham.Locked == 1 || objLuotkham.TrangthaiNoitru >= 1))
                {
                     cmdCreateNewPres.Enabled = cmdUpdatePres.Enabled = cmdDeletePres.Enabled = false;
                }
                else
                {
                    cmdCreateNewPres.Enabled = true && !string.IsNullOrEmpty(m_strMaLuotkham);
                }
                ctxDelDrug.Enabled = cmdUpdatePres.Enabled;
        }

        void ModifyButtonTiemChung()
        {
            chkPhanungVacxin.Enabled = m_dtChitietDonthuoc != null && m_dtChitietDonthuoc.Rows.Count > 0 ;
            if (chkPhanungVacxin.Checked)
            {
                cmdDatiem.Enabled = _objChitiet != null && Utility.Byte2Bool(_objChitiet.TrangThai);
                cmdChuatiem.Enabled = _objChitiet != null && Utility.Byte2Bool(_objChitiet.DaDung);
                pnlPhanungsautiem.Enabled = _objChitiet != null && Utility.Byte2Bool(_objChitiet.DaDung);
            }
            else
            {
                cmdDatiem.Enabled = m_dtChitietDonthuoc != null && m_dtChitietDonthuoc.Select("trangthai_chitiet=1").Length > 0;
                cmdChuatiem.Enabled = m_dtChitietDonthuoc != null && m_dtChitietDonthuoc.Select("da_dung=1").Length > 0;
                pnlPhanungsautiem.Enabled = m_dtChitietDonthuoc != null && m_dtChitietDonthuoc.Select("da_dung=1").Length > 0;
            }
            if (!pnlPhanungsautiem.Enabled) errorProvider1.SetError(chkPhanungVacxin, "Cần phát vắc xin cho Bệnh nhân và đánh dấu trạng thái Đã tiêm trước khi thực hiện nhập liệu thông tin phản ứng sau tiêm chủng");
        }
        private void Laythongtinchidinhngoaitru()
        {
            errorProvider1.Clear();
            LayCongtiem();
            ds =
                _KCB_THAMKHAM.LaythongtinCLSVaThuoc(Utility.Int32Dbnull(txtPatient_ID.Text, -1),
                                                         Utility.sDbnull(m_strMaLuotkham, ""),
                                                         Utility.Int32Dbnull(txtExam_ID.Text));
            m_dtChitietDonthuoc = ds.Tables[1];
            ModifyButtonTiemChung();
            txtVacxin.Init(m_dtChitietDonthuoc, new List<string>() { KcbDonthuocChitiet.Columns.IdChitietdonthuoc, KcbDonthuocChitiet.Columns.IdThuoc, DmucThuoc.Columns.TenThuoc });
            m_dtDonthuocChitiet_View = m_dtChitietDonthuoc.Clone();
            foreach (DataRow dr in m_dtChitietDonthuoc.Rows)
            {
                dr["CHON"] = 0;
                DataRow[] drview
                    = m_dtDonthuocChitiet_View
                    .Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" + Utility.sDbnull(dr[KcbDonthuocChitiet.Columns.IdThuoc], "-1")
                    + "AND " + KcbDonthuocChitiet.Columns.DonGia + "=" + Utility.sDbnull(dr[KcbDonthuocChitiet.Columns.DonGia], "-1"));
                if (drview.Length <= 0)
                {
                    m_dtDonthuocChitiet_View.ImportRow(dr);
                }
                else
                {

                    drview[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.Int32Dbnull(drview[0][KcbDonthuocChitiet.Columns.SoLuong], 0) + Utility.Int32Dbnull(dr[KcbDonthuocChitiet.Columns.SoLuong], 0);
                    drview[0]["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(drview[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(drview[0][KcbDonthuocChitiet.Columns.DonGia]);
                    drview[0]["TT"] = Utility.Int32Dbnull(drview[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(drview[0][KcbDonthuocChitiet.Columns.DonGia]) + Utility.DecimaltoDbnull(drview[0][KcbDonthuocChitiet.Columns.PhuThu]));
                    drview[0]["TT_BHYT"] = Utility.Int32Dbnull(drview[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(drview[0][KcbDonthuocChitiet.Columns.BhytChitra]);
                    drview[0]["TT_BN"] = Utility.Int32Dbnull(drview[0][KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(drview[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) + Utility.DecimaltoDbnull(drview[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
                    drview[0]["TT_PHUTHU"] = Utility.Int32Dbnull(drview[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(drview[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
                    drview[0]["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(drview[0][KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(drview[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);

                    drview[0][KcbDonthuocChitiet.Columns.SttIn] = Math.Min(Utility.Int32Dbnull(dr[KcbDonthuocChitiet.Columns.SttIn], 0), Utility.Int32Dbnull(drview[0][KcbDonthuocChitiet.Columns.SttIn], 0));
                    m_dtDonthuocChitiet_View.AcceptChanges();
                }
            }
            Utility.SetDataSourceForDataGridEx(grdPresDetail, m_dtDonthuocChitiet_View, false, true, "", KcbDonthuocChitiet.Columns.SttIn);
        }
       
        private void Get_DanhmucChung()
        {
            txtPhanungSautiem.Init();
            txtHuongdieutri.Init();
            txtKet_Luan.Init();
            txtKQ.Init();
            txtLydotiem.Init();
            txtChongchidinhkhac.Init();
           
        }

        private void frm_KCB_Thamkham_Tiemchung_Load(object sender, EventArgs e)
        {
            try
            {
                Get_DanhmucChung();
                bool tudongdanhdauTrangthaisudung = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEMCHUNG_TUDONGDANHDAU_TRANGTHAISUDUNG", "0", false) == "1";
                cmdDatiem.Visible = cmdChuatiem.Visible = !tudongdanhdauTrangthaisudung;
                LoadPhongkhamngoaitru();
                LaydanhsachbacsiChidinh();
                SearchPatient();
                ClearControl();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                log.Trace(ex.Message);
            }
            finally
            {
                ModifyCommmands();
                txtPatient_Code.Focus();
                txtPatient_Code.Select();
            }
        }
        private void LoadPhongkhamngoaitru()
        {

            DataBinding.BindDataCombobox(cboPhongKhamNgoaiTru, THU_VIEN_CHUNG.DmucLaydanhsachCacphongkhamTheoBacsi(globalVariables.UserName,globalVariables.idKhoatheoMay, Utility.Bool2byte(globalVariables.IsAdmin), (byte)0, Args.Split('-')[1]),
                                                 DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.TenKhoaphong,
                                                 "---Chọn phòng khám---", false);
        }
        private void ClearControl()
        {
                grdPresDetail.DataSource = null;
                txtReg_ID.Text = "";
                txtPatientDept_ID.Clear();
                txtIdKhoaNoiTru.Clear();
                txtKhoaNoiTru.Clear();
                foreach (Control control in pnlPatientInfor.Controls)
                {
                    if (control is EditBox)
                    {
                        ((EditBox)(control)).Clear();
                    }
                    else if (control is MaskedEditBox)
                    {
                        control.Text = "";
                    }
                    else if (control is VNS.HIS.UCs.AutoCompleteTextbox)
                    {
                        ((VNS.HIS.UCs.AutoCompleteTextbox)control)._Text = "";
                    }
                    else if (control is TextBox)
                    {
                        ((TextBox)(control)).Clear();
                    }
                }
                foreach (Control control in pnlThongtinBNKCB.Controls)
                {
                    if (control is EditBox)
                    {
                        ((EditBox)(control)).Clear();
                    }
                    else if (control is MaskedEditBox)
                    {
                        control.Text = "";
                    }
                    else if (control is VNS.HIS.UCs.AutoCompleteTextbox)
                    {
                        ((VNS.HIS.UCs.AutoCompleteTextbox)control)._Text = "";
                    }
                    else if (control is TextBox)
                    {
                        ((TextBox)(control)).Clear();
                    }
                }
                
                foreach (Control control in pnlKetluan.Controls)
                {
                    if (control is EditBox)
                    {
                        ((EditBox)(control)).Clear();
                    }
                    else if (control is MaskedEditBox)
                    {
                        control.Text = "";
                    }
                    else if (control is VNS.HIS.UCs.AutoCompleteTextbox)
                    {
                        ((VNS.HIS.UCs.AutoCompleteTextbox)control)._Text = "";
                    }
                    else if (control is TextBox)
                    {
                        ((TextBox)(control)).Clear();
                    }
                }

                foreach (Control control in pnlother.Controls)
                {
                    if (control is EditBox)
                    {
                        ((EditBox)(control)).Clear();
                    }
                    else if (control is MaskedEditBox)
                    {
                        control.Text = "";
                    }
                    else if (control is VNS.HIS.UCs.AutoCompleteTextbox)
                    {
                        ((VNS.HIS.UCs.AutoCompleteTextbox)control)._Text = "";
                    }
                    else if (control is TextBox)
                    {
                        ((TextBox)(control)).Clear();
                    }
                    
                }
        }

        KcbChandoanKetluan _kcbChandoanKetluan = null;
        /// <summary>
        /// Lấy về thông tin bệnh nhâ nội trú
        /// </summary>
        private void GetData()
        {
            try
            {
                Utility.SetMsg(lblMsg, "", false);
                if(!Utility.isValidGrid(grdList))
                {
                    return;
                }
                bool khamcheoCackhoa = THU_VIEN_CHUNG.Laygiatrithamsohethong("KHAMCHEO_CACKHOA", "0", true)=="1";
                chkPhanungVacxin.Checked = false;
                txtVacxin.SetId("-1");
                string patientCode = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham), "");
                m_strMaLuotkham = patientCode;
                if (!Utility.CheckLockObject(m_strMaLuotkham,"Thăm khám","TK"))
                    return;
                int idBenhnhan = Utility.Int32Dbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
                objLuotkham = new Select().From(KcbLuotkham.Schema)
                    .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(patientCode)
                    .And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(idBenhnhan).ExecuteSingle<KcbLuotkham>();
                objBenhnhan = KcbDanhsachBenhnhan.FetchByID(objLuotkham.IdBenhnhan);
                if (objLuotkham != null)
                {
                    string tenKhoaphong=Utility.sDbnull( grdList.GetValue("ten_khoaphong"),"");
                    
                    cmdChuyenPhong.Visible = objLuotkham.TrangthaiNoitru == 0;
                    int hienThi = Utility.Int32Dbnull(grdList.GetValue("hien_thi"), 0);
                    if (hienThi == 0)
                    {
                        Utility.ShowMsg("Bệnh nhân " + objBenhnhan.TenBenhnhan + " CHƯA NỘP TIỀN KHÁM trong khi thuộc đối tượng khám chữa bệnh CẦN THANH TOÁN TRƯỚC KHI VÀO PHÒNG KHÁM.\nYêu cầu Bệnh nhân đi NỘP TIỀN KHÁM TRƯỚC");
                        objLuotkham = null;
                        objBenhnhan = null;
                        m_strMaLuotkham = "";
                        return;
                    }
                    if (!khamcheoCackhoa && globalVariables.MA_KHOA_THIEN != objLuotkham.MaKhoaThuchien)
                    {
                        Utility.ShowMsg("Bệnh nhân này được tiếp đón và chỉ định khám cho khoa " + tenKhoaphong + ". Trong khi máy bạn đang cấu hình khám chữa bệnh cho khoa " + globalVariablesPrivate.objKhoaphong.TenKhoaphong + "\nHệ thống không cho phép khám chéo giữa các khoa. Đề nghị txt.Text IT trong đơn vị để được trợ giúp");
                        objLuotkham = null;
                        objBenhnhan = null;
                        m_strMaLuotkham = "";
                        return;
                    }
                    ClearControl();
                    txt_idchidinhphongkham.Text = Utility.sDbnull(grdList.GetValue(KcbDangkyKcb.Columns.IdKham));

                    objkcbdangky = KcbDangkyKcb.FetchByID(Utility.Int32Dbnull(txt_idchidinhphongkham.Text));
                    var objStaff = (from p in globalVariables.gv_dtDmucNhanvien.AsEnumerable()
                                    where p[DmucNhanvien.Columns.UserName].Equals(objLuotkham.NguoiKetthuc)
                                    select p).FirstOrDefault();
                   // DmucNhanvien objStaff = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.UserNameColumn).IsEqualTo(Utility.sDbnull(objLuotkham.NguoiKetthuc, "")).ExecuteSingle<DmucNhanvien>();
                    string tenNhanvien = objLuotkham.NguoiKetthuc;
                    if (objStaff != null)
                        tenNhanvien = Utility.sDbnull(objStaff["ten_nhanvien"], "");
                    pnlDonthuoc.Enabled = true;
                    if (objkcbdangky != null)
                    {
                       
                        cmdUnlock.Visible =objLuotkham.TrangthaiNoitru==0 && objLuotkham.Locked.ToString() == "1";
                        if (THU_VIEN_CHUNG.Laygiatrithamsohethong("QUYEN_NGUOIDUNG_MOKHOACHEO", "0", true) == "1")
                        {
                            cmdUnlock.Enabled = cmdUnlock.Visible && (Utility.Coquyen("quyen_mokhoa_tatca"));
                        }
                        else
                        {
                            cmdUnlock.Enabled = cmdUnlock.Visible && (Utility.Coquyen("quyen_mokhoa_tatca") || objLuotkham.NguoiKetthuc == globalVariables.UserName);
                        }
                        if (!cmdUnlock.Enabled)
                            toolTip1.SetToolTip(cmdUnlock, "Bạn không có quyền mở khóa Bệnh nhân này. Đề nghị liên hệ " + tenNhanvien + "(" + objLuotkham.NguoiKetthuc + " - Là người khóa BN này) để được họ mở khóa. Hoặc liên hệ Quản trị hệ thống");
                        else
                            toolTip1.SetToolTip(cmdUnlock, "Nhấn vào đây để mở khóa cho bệnh nhân đang chọn(Phím tắt Ctrl+U). Điều kiện là chỉ mở khóa đối với đối tượng Dịch vụ. Muốn mở khóa đối tượng BHYT thì cần liên lạc với bộ phận thanh toán hủy in phôi BHYT");
                        cmdChuyenVien.Enabled = objkcbdangky.TrangThai == 1;

                        DataTable mDtThongTin = _KCB_THAMKHAM.LayThongtinBenhnhanKCB(objLuotkham.MaLuotkham,
                                                                          Utility.Int32Dbnull(objLuotkham.IdBenhnhan,
                                                                                              -1),
                                                                          Utility.Int32Dbnull(txt_idchidinhphongkham.Text));
                               
                        if (mDtThongTin.Rows.Count > 0)
                        {
                            DataRow dr = mDtThongTin.Rows[0];
                            if (dr != null)
                            {
                               
                                dtInput_Date.Value = Convert.ToDateTime(dr[KcbLuotkham.Columns.NgayTiepdon]);
                                txtExam_ID.Text = Utility.sDbnull(grdList.GetValue(KcbDangkyKcb.Columns.IdKham));
                              

                                Exam_ID = Utility.Int32Dbnull(txtExam_ID.Text, -1);
                                txtGioitinh.Text =
                                    Utility.sDbnull(grdList.GetValue(KcbDanhsachBenhnhan.Columns.GioiTinh), "");
                                txt_idchidinhphongkham.Text = Utility.sDbnull(grdList.GetValue(KcbDangkyKcb.Columns.IdKham));
                                lblSOkham.Text = Utility.sDbnull(grdList.GetValue(KcbDangkyKcb.Columns.SttKham));
                                txtPatient_Name.Text = Utility.sDbnull(dr[KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
                                txtPatient_ID.Text = Utility.sDbnull(dr[KcbDanhsachBenhnhan.Columns.IdBenhnhan], "");
                                txtPatient_Code.Text = Utility.sDbnull(dr[KcbLuotkham.Columns.MaLuotkham], "");
                                txtDiaChi.Text = Utility.sDbnull(dr[KcbDanhsachBenhnhan.Columns.DiaChi], "");
                                txtDiachiBHYT.Text = Utility.sDbnull(dr[KcbDanhsachBenhnhan.Columns.DiachiBhyt], "");
                                txtObjectType_Name.Text = Utility.sDbnull(dr[DmucDoituongkcb.Columns.TenDoituongKcb], "");
                                txtSoBHYT.Text = Utility.sDbnull(dr[KcbLuotkham.Columns.MatheBhyt], "");
                                txtBHTT.Text = Utility.sDbnull(dr[KcbLuotkham.Columns.PtramBhyt], "0");
                                txtHanTheBHYT.Text = Utility.sDbnull(dr[KcbLuotkham.Columns.NgayketthucBhyt], "");
                                dtpNgayhethanBHYT.Text = Utility.sDbnull(dr[KcbLuotkham.Columns.NgayketthucBhyt], globalVariables.SysDate.ToString("dd/MM/yyyy"));
                                txtTuoi.Text = Utility.sDbnull(Utility.Int32Dbnull(globalVariables.SysDate.Year) - objBenhnhan.NgaySinh.Value.Year);
                                SetLableChecked();
                                if (objkcbdangky != null)
                                {
                                    txtReg_ID.Text = Utility.sDbnull(objkcbdangky.IdKham);
                                    dtpCreatedDate.Value = Convert.ToDateTime(objkcbdangky.NgayDangky);
                                    txtDepartment_ID.Text = Utility.sDbnull(objkcbdangky.IdPhongkham);
                                    var department = (from p in globalVariables.gv_dtDmucPhongban.AsEnumerable()
                                                       where p[DmucKhoaphong.Columns.IdKhoaphong].Equals(objkcbdangky.IdPhongkham)
                                                       select p).FirstOrDefault();
                                    if (department != null)
                                    {
                                        txtPhongkham.Text = Utility.sDbnull(department["ten_khoaphong"], "");
                                    }
                                    txtTenDvuKham.Text = Utility.sDbnull(objkcbdangky.TenDichvuKcb);
                                    txtNguoiTiepNhan.Text = Utility.sDbnull(objkcbdangky.NguoiTao);
                                    if (Utility.Int16Dbnull(objkcbdangky.IdBacsikham, -1) != -1)
                                    {
                                        txtBacsi.SetId(Utility.sDbnull(objkcbdangky.IdBacsikham, -1));
                                    }
                                    else
                                    {
                                        txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
                                    }

                                    chkDaThucHien.Checked = Utility.Int32Dbnull(objkcbdangky.TrangThai) == 1;
                                }
                                 _kcbChandoanKetluan = new Select().From(KcbChandoanKetluan.Schema)
                                         .Where(KcbChandoanKetluan.Columns.IdKham).IsEqualTo(objkcbdangky.IdKham).ExecuteSingle
                                         <KcbChandoanKetluan>();
                                 if (_kcbChandoanKetluan != null)
                                 {
                                     txtKQ.SetCode(_kcbChandoanKetluan.Ketluan);
                                     txtKet_Luan.SetCode(_kcbChandoanKetluan.KetluanNguyennhan);
                                     txtHuongdieutri.SetCode(_kcbChandoanKetluan.HuongDieutri);
                                     txtPhanungSautiem.SetCode(_kcbChandoanKetluan.PhanungSautiemchung);
                                     txtChongchidinhkhac.SetCode(_kcbChandoanKetluan.ChongchidinhKhac);
                                     chkKPL1.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL1);
                                     chkKPL2.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL2);
                                     chkKPL3.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL3);
                                     chkKPL4.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL4);
                                     chkKPL5.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL5);
                                     chkKPL6.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL6);
                                     chkKPL7.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL7);
                                     chkKPL8.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL8);
                                     chkKPL9.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL9);
                                     chkKPL10.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL10);
                                     chkKPL11.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL11);
                                     chkKPL12.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL12);
                                     chkKPL13.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL13);
                                     chkKPL14.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KPL14);



                                     chkKL1.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KL1);
                                     chkKL2.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KL2);
                                     chkKL3.Checked = Utility.Byte2Bool(_kcbChandoanKetluan.KL3);
                                     txtCannang.Text = Utility.sDbnull(_kcbChandoanKetluan.Cannang);
                                     txtChieucao.Text = Utility.sDbnull(_kcbChandoanKetluan.Chieucao);
                                     txtNhietDo.Text = Utility.sDbnull(_kcbChandoanKetluan.Nhietdo);
                                     txtibm.Text = Utility.sDbnull(_kcbChandoanKetluan.ChisoIbm);
                                     txtlydosangloc._Text = Utility.sDbnull(_kcbChandoanKetluan.LydoSangloc);
                                     txtketquahbsag._Text = Utility.sDbnull(_kcbChandoanKetluan.KetquaHbsag);
                                 }
                                 else
                                 {
                                     txtKQ.SetCode("-1");
                                     txtKet_Luan.SetCode("-1");
                                     txtHuongdieutri.SetCode("-1");
                                     txtPhanungSautiem.SetCode("-1");
                                     chkKPL1.Checked = false;
                                     chkKPL2.Checked = false;
                                     chkKPL3.Checked = false;
                                     chkKPL4.Checked = false;
                                     chkKPL5.Checked = false;
                                     chkKPL6.Checked = false;
                                     chkKPL7.Checked = false;
                                     chkKPL8.Checked = false;
                                     chkKPL9.Checked = false;
                                     chkKPL10.Checked = false;
                                     chkKPL11.Checked = false;
                                     chkKPL12.Checked = false;
                                     chkKPL13.Checked = false;
                                     chkKPL14.Checked = false;
                                     chkKL1.Checked = false;
                                     chkKL2.Checked = false;
                                     chkKL3.Checked = false;
                                     txtChanDoanKemTheo.Text = "";
                                     txtChongchidinhkhac.SetCode("-1");
                                     txtCannang.Text = "";
                                     txtChieucao.Text = "";
                                     txtNhietDo.Text = "";
                                     txtibm.Text = "";
                                     txtlydosangloc.Text = "";
                                     txtketquahbsag.Text = "";
                                 }
                                
                                Laythongtinchidinhngoaitru();
                            }
                        }
                        cmdKETTHUC.Enabled = true;
                    }
                    else
                    {
                        ClearControl();
                        cmdKETTHUC.Enabled = false;
                    }
                }
               
            }
            catch(Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            finally
            {
                ModifyCommmands();
            }
        }

        private void SetLableChecked()
        {
            TimeSpan c = objLuotkham.NgayTiepdon - Convert.ToDateTime(objBenhnhan.NgaySinh);
            int thang = Utility.Int32Dbnull(c.TotalDays);

            Dotuoi enDotuoi = Dotuoi.TreSosinh;
            if (thang > 30)
            {
                enDotuoi = Dotuoi.Nguoilon;
            }
            if (enDotuoi == Dotuoi.TreSosinh)
            {
                chkKPL14.Visible = chkKPL5.Visible = chkKPL8.Visible = chkKPL1.Visible = chkKPL12.Visible = chkKPL2.Visible = chkKPL4.Visible = chkKPL13.Visible = chkKPL3.Visible = true; 
                chkKPL1.Text = @"1. Đang mắc bệnh cấp tính hoặc bệnh mạn tính tiến triển*";
                chkKPL12.Text = @"2. Sốt/Hạ thân nhiệt (Sốt: nhiệt độ ≥ 37,5°C; Hạ thân nhiệt: nhiệt độ ≤ 35,5°C)";
                chkKPL2.Text = @"3. Cân nặng <2000 g";
                chkKPL4.Text = @"4. Khóc bé hoặc không khóc được";
                chkKPL13.Text = @"5. Da, môi không hồng";
                chkKPL3.Text = @"6. Bú kém hoặc bỏ bú";
                chkKPL14.Text = @"7. Tuổi thai < 34 tuần";
                chkKPL5.Text = @"8. Suy giảm miễn dịch chưa xác định mức độ hoặc mức độ nặng, có biểu hiện lâm sàng nghi nhiễm HIV";
                chkKPL8.Text = @"9. Có các chống chỉ định khác (Bao gồm):";
                chkKPL9.Visible = chkKPL6.Visible = chkKPL7.Visible  = false; 
                lblketqua.Visible = txtketquahbsag.Visible =  chkKPL10.Visible = true;
            }
            else
            {
                 chkKPL9.Visible = chkKPL6.Visible = chkKPL7.Visible =  chkKPL14.Visible = chkKPL5.Visible = chkKPL8.Visible = chkKPL1.Visible = chkKPL12.Visible = chkKPL2.Visible = chkKPL4.Visible = chkKPL13.Visible = chkKPL3.Visible = true;
                 chkKPL1.Text = @"1. Phản vệ độ III trở lên sau lần tiêm chủng trước (vắc xin có cùng thành phần)";
                 chkKPL12.Text = @"2. Phản vệ độ II sau lần tiêm chủng trước (vắc xin có cùng thành phần)";
                 chkKPL2.Text = @"3. Đang mắc bệnh cấp tính hoặc bệnh mạn tính tiến triển*";
                 chkKPL4.Text = @"4. Sốt/ Hạ thân nhiệt (Sốt: nhiệt độ ≥ 38°C; Hạ thân nhiệt: nhiệt độ ≤ 35,5°C)";
                 chkKPL13.Text = @"5. Suy giảm miễn dịch chưa xác định mức độ hoặc mức độ nặng, có biểu hiện lâm sàng nghi nhiễm HIV";
                 chkKPL3.Text = @"6. Đang hoặc mới kết thúc đợt điều trị corticoid liều cao (tương đương prednison >2mg/kg/ngày), hóa trị, xạ trị, gammaglobulin**";
                 chkKPL14.Text = @"7. Phản ứng tăng dần sau các lần tiêm chủng trước (vắc xin có cùng thành phần)";
                 chkKPL5.Text = @"8.  Nghe tim bất thường";
                 chkKPL6.Text = @"9. Nhịp thở, nghe phổi bất thường";
                 chkKPL7.Text = @"10. Tri giác bất thường (ly bì hoặc kích thích)";
                 chkKPL9.Text = @"11. Cân nặng <2000g";
                 chkKPL8.Text = @"12. Các chống chỉ định khác/tạm hoãn khác nếu có ghi rõ."; 
                lblketqua.Visible = txtketquahbsag.Visible = chkKPL10.Visible = false;
                chkKPL9.Text = @"12. Có các chống chỉ định khác (Bao gồm)::";
            }
        }
        void HienthithongtinBn()
        {
            try
            {
                Utility.FreeLockObject(m_strMaLuotkham);
                GetData();
                chkKPL1.Focus();
            }
            catch (Exception exception)
            {
                if (globalVariables.IsAdmin)
                    Utility.ShowMsg(exception.ToString()); 
                log.Trace(exception.Message);
            }
        }
        private void grdList_ColumnButtonClick(object sender, ColumnActionEventArgs e)
        {
            try
            {
                if (e.Column.Key == "cmdCHONBN")
                {
                    Utility.FreeLockObject(m_strMaLuotkham);
                    _buttonClick = true;
                    Janus.Windows.GridEX.GridEXColumn gridExColumn =
                        grdList.RootTable.Columns[KcbDangkyKcb.Columns.SttKham];
                    grdList.Col = gridExColumn.Position;
                    HienthithongtinBn();
                }
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
            finally
            {
                if (objBenhnhan != null)
                {
                    Uc_Lichsu_TiemChungcs ucDiUng = new Uc_Lichsu_TiemChungcs(objBenhnhan) { Dock = DockStyle.Fill, Visible = true, };
                    tablichsu.Controls.Clear();
                    tablichsu.Controls.Add(ucDiUng);
                }
            }
            
        }
        void Unlock()
        {
            try
            {
                if (objLuotkham == null)
                    return;
                KcbPhieuDct item = new Select().From(KcbPhieuDct.Schema)
                    .Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham)
                    .And(KcbPhieuDct.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).ExecuteSingle<KcbPhieuDct>();
                if (item != null)
                {
                    Utility.ShowMsg("Bệnh nhân này thuộc đối tượng BHYT đã được in phôi. Bạn cần txt.Text thanh toán hủy in phôi để mở khóa bệnh nhân");
                    return;
                }
                new Update(KcbLuotkham.Schema)
                                   .Set(KcbLuotkham.Columns.Locked).EqualTo(0)
                                   .Set(KcbLuotkham.Columns.TrangthaiNgoaitru).EqualTo(0)
                                   .Set(KcbLuotkham.Columns.NguoiKetthuc).EqualTo(string.Empty)
                                   .Set(KcbLuotkham.Columns.NgayKetthuc).EqualTo(null)
                                   .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(
                                       objLuotkham.MaLuotkham)
                                   .And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).Execute();
                objLuotkham.Locked = 0;
                objLuotkham.TrangthaiNgoaitru = 0;
                cmdUnlock.Visible = objLuotkham.Locked.ToString() == "1";
                GetData();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
        }
        /// <summary>
        /// hàm thực hiện việc dùng phím tắt in phiếu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frm_KCB_Thamkham_Tiemchung_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                //if ((ActiveControl!=null && ActiveControl.Name == grdList.Name) || (this.tabPageChanDoan.ActiveControl != null ))
                //    return;
                //else
                    SendKeys.Send("{TAB}");
            if (e.Control && e.KeyCode == Keys.P)
            {
                cmdPrintPres_Click(cmdPrintPres, new EventArgs());
            }

            if (e.Control & e.KeyCode==Keys.F) cmdSearch.PerformClick();
            if (e.KeyCode == Keys.Escape) Close();
            if (e.Control && e.KeyCode == Keys.U)
                Unlock();
            if (e.Control && e.KeyCode == Keys.F5)
            {
                //splitContainer1.Panel1Collapsed = !splitContainer1.Panel1Collapsed;
            }
            if (e.KeyCode == Keys.F11 && PropertyLib._AppProperties.ShowActiveControl) Utility.ShowMsg(this.ActiveControl.Name);
            if (e.KeyCode == Keys.F6)
            {
                txtPatient_Code.SelectAll();
                txtPatient_Code.Focus();
                return;
            }
            if (e.KeyCode == Keys.F1)
            {
                tabDiagInfo.SelectedTab = tabPageChanDoan;
                chkKPL1.Focus();
            }
            if (e.KeyCode == Keys.F2)
            {
                
            }
           
            if (e.KeyCode == Keys.F3)
            {
                tabDiagInfo.SelectedTab = tabPageChidinhThuoc;
                if (grdPresDetail.RowCount <= 0)
                {
                    cmdCreateNewPres.Focus();
                    cmdCreateNewPres_Click(cmdCreateNewPres, new EventArgs());
                }
                else
                {
                    cmdUpdatePres.Focus();
                    cmdUpdatePres_Click(cmdUpdatePres, new EventArgs());
                }
            }
            if (e.KeyCode == Keys.F4)
            {
                if (tabDiagInfo.SelectedTab == tabPageChidinhThuoc) cmdPrintPres.PerformClick();
            }
            if (e.Control && e.KeyCode == Keys.S) cmdSave.PerformClick();

            if (e.Control && e.KeyCode == Keys.N)
            {
                cmdCreateNewPres_Click(cmdCreateNewPres, new EventArgs());
            }

        }

        private void txtSoKham_LostFocus(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSoKham.Text))
            {
                chkByDate.Checked = false;
                cmdSearch.PerformClick();
            }
        }
        private void txtSoKham_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) cmdSearch.PerformClick();
        }
        private void txtPatient_Code_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    Utility.FreeLockObject(m_strMaLuotkham);
                    string patientCode = Utility.AutoFullPatientCode(txtPatient_Code.Text);
                    ClearControl();
                    txtPatient_Code.Text = patientCode;
                    if (grdList.RowCount>0 && PropertyLib._ThamKhamProperties.Timtrenluoi)
                    {
                        DataRow[] arrDataTempt = m_dtDanhsachbenhnhanthamkham.Select(KcbLuotkham.Columns.MaLuotkham + "='" + patientCode + "'");
                        if (arrDataTempt.Length > 0)
                        {
                            string status=radChuaKham.Checked?"0":"1";
                            string regStatus=Utility.sDbnull(arrDataTempt[0][KcbDangkyKcb.Columns.TrangThai],"0");
                            if (status != regStatus)
                            {
                                if (regStatus == "1") radDaKham.Checked = true;
                                else
                                    radChuaKham.Checked = true;
                            }
                            Utility.GotoNewRowJanus(grdList, KcbLuotkham.Columns.MaLuotkham, patientCode);
                            if (Utility.isValidGrid(grdList)) grdList_DoubleClick(grdList, new EventArgs());
                            return;
                        }
                    }
                    
                    DataTable dtPatient = _KCB_THAMKHAM.TimkiemBenhnhan(txtPatient_Code.Text,
                        Utility.Int32Dbnull(cboPhongKhamNgoaiTru.SelectedValue, -1),(byte)0, 0);
                    DataRow[] arrPatients = dtPatient.Select(KcbLuotkham.Columns.MaLuotkham + "='" + patientCode + "'");
                    if (arrPatients.GetLength(0) <= 0)
                    {
                        if (dtPatient.Rows.Count > 1)
                        {
                            var frm = new frm_DSACH_BN_TKIEM(Args);
                            frm.MaLuotkham = txtPatient_Code.Text;
                            frm.dtPatient = dtPatient;
                            frm.ShowDialog();
                            if (!frm.has_Cancel)
                            {
                                txtPatient_Code.Text = frm.MaLuotkham;
                            }
                        }
                    }
                    else
                    {
                        txtPatient_Code.Text = patientCode;
                    }
                    DataTable patient = _KCB_THAMKHAM.TimkiemThongtinBenhnhansaukhigoMaBN
                        (txtPatient_Code.Text, Utility.Int32Dbnull(cboPhongKhamNgoaiTru.SelectedValue, -1),globalVariables.MA_KHOA_THIEN);
                    grdList.DataSource = null;
                    grdList.DataSource = patient;
                    if (patient.Rows.Count > 0)
                    {
                        grdList.MoveToRowIndex(0);
                        grdList.CurrentRow.BeginEdit();
                        grdList.CurrentRow.Cells["MAUSAC"].Value = 1;
                        grdList.CurrentRow.EndEdit();
                        GetData();
                        txtPatient_Code.SelectAll();
                    }
                    else
                    {
                        string sPatientTemp = txtPatient_Code.Text;
                        m_strMaLuotkham = "";
                        objLuotkham = null;
                        objkcbdangky = null;
                        objBenhnhan = null;
                        ClearControl();
                        
                        txtPatient_Code.Text = sPatientTemp;
                        txtPatient_Code.SelectAll();
                    }
                    chkKPL1.Focus();
                }
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
            finally
            {
                ModifyCommmands();
            }
        }

        private void radChuaKham_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                int status = radChuaKham.Checked ? 0 : 1;
                m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = "1=1";
                m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = "trang_thai=" + status;
            }
            catch (Exception ex)
            {

                Utility.CatchException(ex);
            }
        }

       
        private void radDaKham_CheckedChanged(object sender, EventArgs e)
        {
            cmdSearch_Click(cmdSearch, e);
        }

        private void mnuDelDrug_Click(object sender, EventArgs e)
        {
            if (!IsValidDeleteSelectedDrug()) return;
            PerformActionDeleteSelectedDrug();
            ModifyCommmands();
        }

       

        private void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
        {
            SaveDefaultPrinter();
        }

        private void LoadLaserPrinters()
        {
            if (string.IsNullOrEmpty(PropertyLib._MayInProperties.TenMayInBienlai))
            {
                PropertyLib._MayInProperties.TenMayInBienlai = Utility.GetDefaultPrinter();
                m_strDefaultLazerPrinterName = Utility.sDbnull(PropertyLib._MayInProperties.TenMayInBienlai);
            }
            if (PropertyLib._ThamKhamProperties != null)
            {
                try
                {
                    //khoi tao may in
                    String pkInstalledPrinters;
                    cboLaserPrinters.Items.Clear();
                    for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
                    {
                        pkInstalledPrinters = PrinterSettings.InstalledPrinters[i];
                        cboLaserPrinters.Items.Add(pkInstalledPrinters);
                    }
                }
                catch (Exception ex)
                {

                    Utility.CatchException(ex);
                }
                finally
                {
                    m_strDefaultLazerPrinterName = Utility.sDbnull(PropertyLib._MayInProperties.TenMayInBienlai);

                    cboLaserPrinters.Text = m_strDefaultLazerPrinterName;
                }
            }
        }

        private void SaveDefaultPrinter()
        {
            try
            {
                PropertyLib._MayInProperties.TenMayInBienlai = Utility.sDbnull(cboLaserPrinters.Text);
                PropertyLib.SaveProperty(PropertyLib._MayInProperties);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi khi lưu trạng thái-->" + ex.Message);
            }
        }
        private void cmdCauHinh_Click(object sender, EventArgs e)
        {
            frm_Properties frm = new frm_Properties( PropertyLib._HISQMSProperties);
            frm.ShowDialog();
            CauHinhQms();
        }

        #region "khởi tạo các sụ kienj thông tin của vắc xin"

        private bool ExistsDonThuoc()
        {
            try
            {
                string _kenhieudon = THU_VIEN_CHUNG.Laygiatrithamsohethong("KE_NHIEU_DON", "N", true);
                KcbDonthuocCollection lstPres =
                    new Select()
                        .From(KcbDonthuoc.Schema)
                        .Where(KcbDonthuoc.MaLuotkhamColumn).IsEqualTo(Utility.sDbnull(objLuotkham.MaLuotkham)).
                        ExecuteAsCollection<KcbDonthuocCollection>();

                var lstPres1 = from p in lstPres
                               where p.IdKham == Exam_ID
                               select p;
                if (objLuotkham.MaDoituongKcb == "BHYT")
                {
                    if (_kenhieudon == "Y" && lstPres1.Count() <= 0)//Được phép kê mỗi phòng khám 1 đơn vắc xin
                        return false;
                    if (_kenhieudon == "N" && lstPres.Count > 0 && lstPres1.Count() <= 0)//Cảnh báo ko được phép kê đơn tiếp
                    {
                        Utility.ShowMsg("Chú ý: Bệnh nhân này thuộc đối tượng BHYT và đã được kê đơn vắc xin tại phòng khám khác. Bạn cần trao đổi với bộ phận khác để được cấu hình kê đơn vắc xin tại nhiều phòng khác khác nhau với đối tượng BHYT này", "Thông báo");
                        return false;
                    }
                }
                else//Bệnh nhân dịch vụ-->cho phép kê 1 đơn nếu đơn chưa thanh toán và nhiều đơn nếu các đơn trước đã thanh toán
                {
                    if (lstPres1.Count() > 0)
                        if (lstPres1.FirstOrDefault().TrangthaiThanhtoan == 0)//Chưa thanh toán-->Cần sửa đơn
                            return true;
                        else//Đã thanh toán-->Cho phép thêm đơn mới
                            return false;
                    return false;
                }
                return lstPres.Count > 0;
                //Tạm thời rem lại do vẫn có BN kê được >1 đơn vắc xin
                //var query = from thuoc in grdPresDetail.GetDataRows().AsEnumerable()
                //                    select thuoc;
                //if (query.Any()) return true;
                //else return false;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi khi kiểm tra số lượng đơn vắc xin của lần khám\n" + ex.Message);
                return false;
            }
        }
        bool CheckPatientSelected()
        {
            if (objLuotkham == null)
            {
                Utility.ShowMsg("Bạn phải chọn Bệnh nhân trước khi thực hiện các công việc chỉ định Thăm khám, CLS, Kê đơn");
                return false;
            }
            return true;
        }
        bool KiemtraDudieukienTiemchung()
        {
            bool notEnough1 = chkKPL1.Checked || chkKPL2.Checked || chkKPL3.Checked || chkKPL4.Checked || chkKPL5.Checked || chkKPL6.Checked || chkKPL7.Checked || chkKPL8.Checked;
            bool notEnough2 = chkKL2.Checked || chkKL3.Checked;
            bool enough = chkKL1.Checked;

            if (_kcbChandoanKetluan == null)
            {
                cmdLuuChandoan_Click(cmdLuuChandoan, new EventArgs());
                return enough && !notEnough1 && !notEnough2;
            }
            else
            {
                cmdLuuChandoan_Click(cmdLuuChandoan, new EventArgs());
                return enough && !notEnough1 && !notEnough2;
            }
        }
        private void cmdCreateNewPres_Click(object sender, EventArgs e)
        {
            if (!KiemtraDudieukienTiemchung())
            {
                Utility.ShowMsg("Bạn đang đánh dấu Bệnh nhân có dấu hiệu chưa đủ điều kiện để tiêm chủng nên hệ thống không cho phép bạn kê Vắc xin tiêm cho Bệnh nhân\nMời bạn kiểm tra lại");
                tabDiagInfo.SelectedTab = tabPageChanDoan;
                return;
            }
            if (!CheckPatientSelected()) return;
            if (!cmdCreateNewPres.Enabled) return;
            if (!ExistsDonThuoc())
            {
                ThemMoiDonThuoc();
            }
            else
            {
                UpdateDonThuoc();
            }
        }

        private void ThemMoiDonThuoc()
        {
            try
            {
                var frm = new frm_KCB_KeVacxin_Tiemchung("THUOC");
                frm.em_Action = action.Insert;
                frm.objLuotkham = this.objLuotkham;
                frm.objBenhnhan = this.objBenhnhan;
                frm._KcbChandoanKetluan = _kcbChandoanKetluan;
                frm.dt_ICD = dt_ICD;
                frm.id_kham = Utility.Int32Dbnull(txtExam_ID.Text);
                frm.objRegExam = KcbDangkyKcb.FetchByID(Utility.Int32Dbnull(txtReg_ID.Text));
                frm.txtPatientCode.Text = Utility.sDbnull(objLuotkham.MaLuotkham);
                frm.txtPatientID.Text = Utility.sDbnull(objLuotkham.IdBenhnhan);
                frm.txtPres_ID.Text = "-1";
                frm.noitru = 0;
                frm.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
                frm.ShowDialog();
                if (!frm.m_blnCancel)
                {
                    if (frm._KcbChandoanKetluan != null) _kcbChandoanKetluan = frm._KcbChandoanKetluan;
                    Laythongtinchidinhngoaitru();
                    Utility.GotoNewRowJanus(grdPresDetail, KcbDonthuoc.Columns.IdDonthuoc,
                                            Utility.sDbnull(frm.txtPres_ID.Text));
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                                            string.Format(
                                                "Thêm mới vắc xin của bệnh nhân có mã lượt khám là: {0}, và mã bệnh nhân là {1}",
                                                objLuotkham.MaLuotkham, objLuotkham.IdBenhnhan), action.Insert);
                }
            }
            catch (Exception exception)
            {
                if (globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(exception.ToString());
                }
                log.Trace(exception.Message);
            }
            finally
            {
                ModifyCommmands();
                txtPatient_Code.Focus();
                txtPatient_Code.SelectAll();
            }
        }
        /// <summary>
        /// ham thực hiện việc update thông tin của vắc xin
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdUpdatePres_Click(object sender, EventArgs e)
        {
            if (!cmdUpdatePres.Enabled) return;
            UpdateDonThuoc();
        }

        private bool Donthuoc_DangXacnhan(int presID)
        {
            var item =
                new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.IdDonthuocColumn).IsEqualTo(presID).And(
                    KcbDonthuoc.TrangThaiColumn).IsEqualTo(1).ExecuteSingle<KcbDonthuoc>();
            if (item != null) return true;
            return false;
        }

        private void UpdateDonThuoc()
        {
            try
            {
                if (grdPresDetail.CurrentRow != null && grdPresDetail.CurrentRow.RowType == RowType.Record)
                {
                    if (this.objLuotkham != null)
                    {
                        int presID = Utility.Int32Dbnull(grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
                        if (Donthuoc_DangXacnhan(presID))
                        {
                            Utility.ShowMsg(
                                "Đơn vắc xin này đang ở trạng thái đã duyệt cho Bệnh nhân nên không thể chỉnh sửa. Đề nghị quay lại hỏi bộ phận cấp phát vắc xin để hủy vắc xin trước khi cập nhật");
                            return;
                        }
                        var vCollect = new Select().From(KcbDonthuocChitiet.Schema.TableName)
                            .Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1)
                            .And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(presID)
                            .ExecuteAsCollection<KcbDonthuocChitietCollection>();
                        if (vCollect.Count > 0)
                        {
                            Utility.ShowMsg(
                                "Đơn vắc xin bạn đang chọn sửa đã được thanh toán. Muốn sửa lại đơn vắc xin Bạn cần phải liên hệ với bộ phận Thanh toán để hủy thanh toán và Bộ phận cấp vắc xin để hủy xác nhận đơn vắc xin tại kho vắc xin");
                            return;
                        }
                        if (!KiemtraDudieukienTiemchung())
                        {
                            Utility.ShowMsg("Bạn đang đánh dấu Bệnh nhân có dấu hiệu chưa đủ điều kiện để tiêm chủng nên hệ thống không cho phép bạn cập nhật Vắc xin tiêm cho Bệnh nhân\nMời bạn kiểm tra lại");
                            return;
                        }
                        KcbDonthuoc objPrescription = KcbDonthuoc.FetchByID(presID);
                        if (objPrescription != null)
                        {
                            var frm = new frm_KCB_KeVacxin_Tiemchung("THUOC");
                            frm.em_Action = action.Update;
                            frm._KcbChandoanKetluan = _kcbChandoanKetluan;
                            frm.dt_ICD = dt_ICD;
                            frm.noitru = 0;
                            frm.objLuotkham = this.objLuotkham;
                            frm.objBenhnhan = this.objBenhnhan;
                            frm.id_kham = Utility.Int32Dbnull(txtExam_ID.Text);
                            frm.objRegExam = KcbDangkyKcb.FetchByID(Utility.Int32Dbnull(txtReg_ID.Text));
                            frm.txtPatientCode.Text = Utility.sDbnull(objLuotkham.MaLuotkham);
                            frm.txtPatientID.Text = Utility.sDbnull(objLuotkham.IdBenhnhan);
                            frm.txtPres_ID.Text = Utility.sDbnull(objPrescription.IdDonthuoc);
                            frm.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
                            frm.ShowDialog();
                            if (!frm.m_blnCancel)
                            {
                                if (frm._KcbChandoanKetluan != null) _kcbChandoanKetluan = frm._KcbChandoanKetluan;
                                Laythongtinchidinhngoaitru();
                                Utility.GotoNewRowJanus(grdPresDetail, KcbDonthuocChitiet.Columns.IdDonthuoc,
                                                        Utility.sDbnull(frm.txtPres_ID.Text));
                                THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                                            string.Format(
                                                "Sửa vắc xin của có mã lượt khám là: {0}, và mã bệnh nhân là {1}",
                                                objLuotkham.MaLuotkham, objLuotkham.IdBenhnhan), action.Delete);
                            }
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                if (globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(exception.ToString());
                }
                log.Trace(exception.Message);
            }
            finally
            {
                ModifyCommmands();
            }
        }

        List<int> GetIdChitiet(int idDonthuoc,int idThuoc, decimal donGia, ref string s)
        {
            DataRow[] arrDr = m_dtChitietDonthuoc.Select(KcbDonthuocChitiet.Columns.IdDonthuoc + "=" + idDonthuoc + " AND " + KcbDonthuocChitiet.Columns.IdThuoc + "=" + idThuoc.ToString()
                    + "AND " + KcbDonthuocChitiet.Columns.DonGia + "=" + donGia);
            if (arrDr.Length > 0)
            {
                var p1 = (from q in arrDr.AsEnumerable()
                          select Utility.sDbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct();
                s = string.Join(",", p1.ToArray());
                var p = (from q in arrDr.AsEnumerable()
                         select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct();
                return p.ToList<int>();
            }
            return new List<int>();
        }
        void DeletefromDatatable(List<int> lstIdChitietDonthuoc)
        {
            try
            {
                var p = (from q in m_dtChitietDonthuoc.Select("1=1").AsEnumerable()
                         where lstIdChitietDonthuoc.Contains(Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]))
                         select q).ToArray<DataRow>();
                for (int i = 0; i <= p.Length - 1; i++)
                    m_dtChitietDonthuoc.Rows.Remove(p[i]);
                m_dtChitietDonthuoc.AcceptChanges();
            }
            catch (Exception exception)
            {
                if (globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(exception.ToString());
                }
                log.Trace(exception.Message);
            }
        }
        private void PerformActionDeletePres()
        {
            try
            {
                string s = "";
                string lstidThuoc = "";
                List<int> lstIdchitiet = new List<int>();
                foreach (GridEXRow gridExRow in grdPresDetail.GetCheckedRows())
                {
                    string stempt = "";
                    int idThuoc = Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, 0m);
                    int idDonthuoc = Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, 0m);
                    decimal dongia = Utility.DecimaltoDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, 0m);
                    List<int> temp = GetIdChitiet(idDonthuoc, idThuoc, dongia, ref stempt);
                    s += "," + stempt;
                    lstidThuoc = lstidThuoc + "," + idThuoc;
                    lstIdchitiet.AddRange(temp);
                    gridExRow.Delete();
                    grdPresDetail.UpdateData();

                }
                _KCB_KEDONTHUOC.XoaChitietDonthuoc(s);
                DeletefromDatatable(lstIdchitiet);
                m_dtChitietDonthuoc.AcceptChanges();
                THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                                             string.Format(
                                                 "Xóa vắc xin {2} của có mã lượt khám là: {0}, và mã bệnh nhân là {1}",
                                                 objLuotkham.MaLuotkham, objLuotkham.IdBenhnhan, lstidThuoc), action.Delete);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ ex.Message);
            }
        }
        private void PerformActionDeleteSelectedDrug()
        {
            try
            {
                int vIntIDDonthuoc =
                    Utility.Int32Dbnull(grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value,
                                        -1);
                _KCB_KEDONTHUOC.XoaChitietDonthuoc(vIntIDDonthuoc);
                grdPresDetail.CurrentRow.Delete();
                grdPresDetail.UpdateData();
                m_dtChitietDonthuoc.AcceptChanges();
                THU_VIEN_CHUNG.Log(Name, globalVariables.UserName,
                       string.Format(
                           "Xóa vắc xin có mã là: {0} - đơn thuôc: {3} của bệnh nhân có mã lần khám: {1} và mã bệnh nhân là: {2}",
                           Utility.Int32Dbnull(
                               grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1),
                           objLuotkham.MaLuotkham, objLuotkham.IdBenhnhan, Utility.Int32Dbnull(
                               grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, -1)),
                       action.Delete);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message + "-->" +
                                "Bạn nên dùng chức năng xóa vắc xin bằng cách chọn vắc xin và sử dụng nút xóa vắc xin");
            }
        }

        private bool KiemtraThuocTruockhixoa()
        {
            bool bCancel = false;
            if (grdPresDetail.GetCheckedRows().Length <= 0)
            {
                Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện việc xóa thông tin vắc xin ", "Thông báo",
                                MessageBoxIcon.Warning);
                grdPresDetail.Focus();
                return false;
            }

            foreach (GridEXRow gridExRow in grdPresDetail.GetCheckedRows())
            {
                if (Utility.sDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.NguoiTao].Value, "") != globalVariables.UserName)
                {
                    Utility.ShowMsg("Trong các vắc xin bạn chọn xóa, có một số vắc xin được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các vắc xin do chính bạn kê để thực hiện xóa");
                    return false;

                }
            }
            foreach (GridEXRow gridExRow in grdPresDetail.GetCheckedRows())
            {
                if (gridExRow.RowType == RowType.Record)
                {
                    int vIdChitietdonthuoc =
                        Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
                    KcbDonthuocChitiet kcbDonthuocChitiet = KcbDonthuocChitiet.FetchByID(vIdChitietdonthuoc);
                    if (kcbDonthuocChitiet != null && (Utility.Byte2Bool(kcbDonthuocChitiet.TrangthaiThanhtoan) || Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai)))
                    {
                        bCancel = true;
                        break;
                    }
                }
            }
            if (bCancel)
            {
                Utility.ShowMsg("Một số thuốc bạn chọn đã thanh toán hoặc đã phát thuốc cho Bệnh nhân nên bạn không được phép xóa. Mời bạn kiểm tra lại ", "Thông báo",
                                MessageBoxIcon.Warning);
                grdPresDetail.Focus();
                return false;
            }
            return true;
        }
        private bool IsValidDeleteSelectedDrug()
        {
            bool b_Cancel = false;
            KcbLuotkham item = Utility.getKcbLuotkham(Utility.Int64Dbnull(txtPatient_ID.Text, 0), m_strMaLuotkham);
            if (item == null)
            {
                Utility.ShowMsg("Bạn phải chọn Bệnh nhân hoặc bệnh nhân không tồn tại!", "Thông báo",
                                MessageBoxIcon.Warning);
                txtPatient_Code.Focus();
                return false;
            }

            if (Utility.Int32Dbnull(item.TrangthaiNoitru, -1) >= 1)
            {
                Utility.ShowMsg("Bệnh nhân đã được điều trị nội trú. Bạn chỉ có thể xem thông tin và không được phép làm các công việc liên quan đến ngoại trú", "Thông báo");
                cmdSave.Focus();
                return false;
            }
            if (grdPresDetail.RowCount <= 0 || grdPresDetail.CurrentRow.RowType != RowType.Record)
            {
                Utility.ShowMsg("Bạn phải chọn một vắc xin để xóa ", "Thông báo",
                                MessageBoxIcon.Warning);
                grdPresDetail.Focus();
                return false;
            }
            if (Utility.Coquyen("quyen_suadonthuoc") || Utility.sDbnull(grdPresDetail.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.NguoiTao].Value, "") == globalVariables.UserName)
            {
            }
            else
            {
                Utility.ShowMsg("vắc xin đang chọn xóa được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các vắc xin do chính bạn kê để thực hiện xóa");
                return false;
            }

            if (grdPresDetail.CurrentRow.RowType == RowType.Record)
            {
                int vIdChitietdonthuoc =
                    Utility.Int32Dbnull(grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value,
                                        -1);
                KcbDonthuocChitiet kcbDonthuocChitiet = KcbDonthuocChitiet.FetchByID(vIdChitietdonthuoc);
                if (kcbDonthuocChitiet != null && (Utility.Byte2Bool(kcbDonthuocChitiet.TrangthaiThanhtoan) || Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai)))
                {
                    b_Cancel = true;
                }
            }

            if (b_Cancel)
            {
                Utility.ShowMsg("Một số thuốc bạn chọn đã thanh toán hoặc đã phát thuốc cho Bệnh nhân nên bạn không được phép xóa. Mời bạn kiểm tra lại ", "Thông báo",
                                MessageBoxIcon.Warning);
                grdPresDetail.Focus();
                return false;
            }
            return true;
        }

        private void cmdDeletePres_Click(object sender, EventArgs e)
        {
            if (!KiemtraThuocTruockhixoa()) return;
            PerformActionDeletePres();
            ModifyCommmands();
        }

        /// <summary>
        /// ham thực hiện việc in phiếu thuôc
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdPrintPres_Click(object sender, EventArgs e)
        {
            try
            {
               
                int presID = Utility.Int32Dbnull(grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
                PrintPres(presID,"");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        /// <summary>
        /// hàm thực hiện việc in đơn vắc xin
        /// </summary>
        /// <param name="presId"></param>
        private void PrintPres(int presId, string forcedTitle)
        {
            DataTable vDtData = _KCB_KEDONTHUOC.LaythongtinDonthuoc_In(presId);
            Utility.AddColumToDataTable(ref vDtData, "BarCode", typeof (byte[]));
            Utility.Int32Dbnull(grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
            string ICD_Name = "";
            string ICD_Code = "";
            Utility.CreateBarcodeData(ref vDtData, presId.ToString());
            foreach (DataRow drv in vDtData.Rows)
            {
                drv["chan_doan"] = Utility.sDbnull(drv["chan_doan"]).Trim() == ""
                                    ? ICD_Name
                                    : Utility.sDbnull(drv["chan_doan"]) + ";" + ICD_Name;
                drv["ma_icd"] = ICD_Code;
            }
        //    THU_VIEN_CHUNG.CreateXML(v_dtData, "thamkham_InDonthuocA4.xml");
            vDtData.AcceptChanges();
            // log.Info("Thuc hien in don thuoc");
            Utility.UpdateLogotoDatatable(ref vDtData);
            string KhoGiay = "A5";
            if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4) KhoGiay = "A4";
            ReportDocument reportDocument;
             string tieude="", reportname = "",reportCode="";
            switch (KhoGiay)
            {
                case "A5":
                    reportCode = "thamkham_InDonthuocA5";
                    reportDocument =  Utility.GetReport("thamkham_InDonthuocA5",ref tieude,ref reportname);
                    break;
                case "A4":
                    reportCode = "thamkham_InDonthuocA4";
                    reportDocument = Utility.GetReport("thamkham_InDonthuocA4" ,ref tieude,ref reportname);
                    break;
                default:
                    reportCode = "thamkham_InDonthuocA5";
                    reportDocument = Utility.GetReport("thamkham_InDonthuocA5" ,ref tieude,ref reportname);
                    break;
            }
            if (reportDocument == null) return;
            if (Utility.DoTrim(forcedTitle).Length > 0)
                tieude = forcedTitle;
            Utility.WaitNow(this);
            ReportDocument crpt = reportDocument;
            var objForm = new frmPrintPreview("IN ĐƠN vắc xin BỆNH NHÂN", crpt, true, true);
            try
            {
                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = reportCode;
                crpt.SetDataSource(vDtData);
                Utility.SetParameterValue(crpt,"ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt,"BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt,"Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt,"Phone", globalVariables.Branch_Phone);
                Utility.SetParameterValue(crpt,"ReportTitle", "ĐƠN vắc xin");
                Utility.SetParameterValue(crpt,"CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
                Utility.SetParameterValue(crpt,"BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                objForm.crptViewer.ReportSource = crpt;
                if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai, PropertyLib._MayInProperties.PreviewInDonthuoc))
                {
                    objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
                    objForm.ShowDialog();
                    cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
                }
                else
                {
                    objForm.addTrinhKy_OnFormLoad();
                    crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
                    crpt.PrintToPrinter(1, false, 0, 0);
                }
                Utility.DefaultNow(this);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
                Utility.DefaultNow(this);
            }
        }
        #endregion

        #region "Xử lý tác vụ của phần lưu thông tin "

        private void cmdSave_Click(object sender, EventArgs e)
        {
            PerformAction();
        }
        /// <summary>
        /// HÀM KHƠI TẠO PHẦN CHỈ ĐỊNH CHUẨN ĐOÁN
        /// </summary>
        /// <returns></returns>
        private KcbChandoanKetluan TaoDulieuChandoanKetluan()
        {
            try
            {
                if (_kcbChandoanKetluan == null)
                {
                    _kcbChandoanKetluan = new KcbChandoanKetluan();
                    _kcbChandoanKetluan.IsNew = true;
                }
                else
                {
                    _kcbChandoanKetluan.IsNew = false;
                    _kcbChandoanKetluan.MarkOld();
                }
                _kcbChandoanKetluan.IdKham = Utility.Int64Dbnull(txtExam_ID.Text, -1);
                _kcbChandoanKetluan.MaLuotkham = Utility.sDbnull(m_strMaLuotkham, "");
                _kcbChandoanKetluan.IdBenhnhan = Utility.Int64Dbnull(txtPatient_ID.Text, "-1");
                _kcbChandoanKetluan.MabenhChinh = objLuotkham.MabenhChinh;
                _kcbChandoanKetluan.Nhommau = "";
                _kcbChandoanKetluan.Nhietdo = txtNhietDo.Text;
                _kcbChandoanKetluan.TrieuchungBandau = objLuotkham.TrieuChung;
                _kcbChandoanKetluan.Huyetap = "";
                _kcbChandoanKetluan.Mach = "";
                _kcbChandoanKetluan.Nhiptim = "";
                _kcbChandoanKetluan.Nhiptho = "";
                _kcbChandoanKetluan.Chieucao = txtChieucao.Text;
                _kcbChandoanKetluan.Cannang = txtCannang.Text;
                _kcbChandoanKetluan.LydoSangloc = txtlydosangloc.Text;
                _kcbChandoanKetluan.KetquaHbsag = txtketquahbsag.Text;
                _kcbChandoanKetluan.ChisoIbm = Utility.DecimaltoDbnull(txtibm.Text, 0);
                _kcbChandoanKetluan.HuongDieutri = txtHuongdieutri.myCode.Trim();
                _kcbChandoanKetluan.SongayDieutri = 0;
                _kcbChandoanKetluan.Ketluan = txtKQ.myCode;
                _kcbChandoanKetluan.KetluanNguyennhan = txtKet_Luan.myCode;
                _kcbChandoanKetluan.PhanungSautiemchung = txtPhanungSautiem.myCode;
                _kcbChandoanKetluan.ChongchidinhKhac = Utility.sDbnull(txtChongchidinhkhac.myCode);
                _kcbChandoanKetluan.KPL1 = Utility.Bool2byte(chkKPL1.Checked).ToString();
                _kcbChandoanKetluan.KPL2 = Utility.Bool2byte(chkKPL2.Checked).ToString();
                _kcbChandoanKetluan.KPL3 = Utility.Bool2byte(chkKPL3.Checked).ToString();
                _kcbChandoanKetluan.KPL4 = Utility.Bool2byte(chkKPL4.Checked).ToString();
                _kcbChandoanKetluan.KPL5 = Utility.Bool2byte(chkKPL5.Checked).ToString();
                _kcbChandoanKetluan.KPL6 = Utility.Bool2byte(chkKPL6.Checked).ToString();
                _kcbChandoanKetluan.KPL7 = Utility.Bool2byte(chkKPL7.Checked).ToString();
                _kcbChandoanKetluan.KPL8 = Utility.Bool2byte(chkKPL8.Checked).ToString();
                _kcbChandoanKetluan.KPL9 = Utility.Bool2byte(chkKPL9.Checked);
                _kcbChandoanKetluan.KPL10 = Utility.Bool2byte(chkKPL10.Checked);
                _kcbChandoanKetluan.KPL11 = Utility.Bool2byte(chkKPL11.Checked);
                _kcbChandoanKetluan.KPL12 = Utility.Bool2byte(chkKPL12.Checked).ToString();
                _kcbChandoanKetluan.KPL13 = Utility.Bool2byte(chkKPL13.Checked).ToString();
                _kcbChandoanKetluan.KPL14 = Utility.Bool2byte(chkKPL14.Checked).ToString();

                _kcbChandoanKetluan.KL1 = Utility.Bool2byte(chkKL1.Checked);
                _kcbChandoanKetluan.KL2 = Utility.Bool2byte(chkKL2.Checked);
                _kcbChandoanKetluan.KL3 = Utility.Bool2byte(chkKL3.Checked);

                if (Utility.Int16Dbnull(txtBacsi.MyID,-1)> 0)
                    _kcbChandoanKetluan.IdBacsikham = Utility.Int16Dbnull(txtBacsi.MyID, -1);
                else
                {
                    _kcbChandoanKetluan.IdBacsikham = globalVariables.gv_intIDNhanvien;
                }
                _kcbChandoanKetluan.MabenhPhu = objLuotkham.MabenhPhu;
                if (objkcbdangky != null)
                {
                    _kcbChandoanKetluan.IdKhoanoitru = Utility.Int32Dbnull(objkcbdangky.IdKhoakcb, -1);
                    _kcbChandoanKetluan.IdPhongkham = Utility.Int32Dbnull(objkcbdangky.IdPhongkham, -1);
                    DmucKhoaphong objDepartment = DmucKhoaphong.FetchByID(Utility.Int32Dbnull(objkcbdangky.IdPhongkham, -1));
                    if (objDepartment != null)
                    {
                        _kcbChandoanKetluan.TenPhongkham = Utility.sDbnull(objDepartment.TenKhoaphong, "");
                    }
                }
                else
                {
                    _kcbChandoanKetluan.IdKhoanoitru = globalVariables.idKhoatheoMay;
                    _kcbChandoanKetluan.IdPhongkham = globalVariables.idKhoatheoMay;
                }
                _kcbChandoanKetluan.IdKham = Utility.Int32Dbnull(txt_idchidinhphongkham.Text, -1);
                _kcbChandoanKetluan.NgayTao = dtpCreatedDate.Value;
                _kcbChandoanKetluan.NguoiTao = globalVariables.UserName;
                _kcbChandoanKetluan.NgayChandoan = dtpCreatedDate.Value;
                _kcbChandoanKetluan.Chandoan = objLuotkham.ChanDoan;
                _kcbChandoanKetluan.ChandoanKemtheo = objLuotkham.ChandoanKemtheo;
                _kcbChandoanKetluan.IdPhieudieutri = -1;
                _kcbChandoanKetluan.Noitru = 0;
                return _kcbChandoanKetluan;
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
                return null;
            }
            
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của dữ liệu trước khi đóng gói dữ liệu vào Entity
        /// </summary>
        /// <returns></returns>
        private bool IsValidData()
        {
            Utility.SetMsg(lblMsg, "", false);
            if (Utility.Int32Dbnull(txtBacsi.MyID, -1) <= 0)
            {
                Utility.SetMsg(lblMsg, "Bạn cần chọn bác sĩ khám trước khi kết thúc khám ngoại trú cho Bệnh nhân", true);
                txtBacsi.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtPatient_Code.Text))
            {
                Utility.SetMsg(lblMsg, "Bạn phải chọn Bệnh nhân để thực hiện thăm khám", true);
                txtPatient_Code.Focus();
                return false;
            }
            KcbLuotkham _item = Utility.getKcbLuotkham( Utility.Int64Dbnull(txtPatient_ID.Text,0),m_strMaLuotkham);
            if (_item==null)
            {
                Utility.ShowMsg("Bạn phải chọn Bệnh nhân hoặc bệnh nhân không tồn tại!", "Thông báo",
                                MessageBoxIcon.Warning);
                txtPatient_Code.Focus();
                return false;
            }
            //if (Utility.DoTrim(txtKQ.Text) == "" && chkKL1.Checked)
            //{
            //    Utility.SetMsg(lblMsg, "Bạn cần nhập kết quả tiêm chủng cho bệnh nhân", true);
            //    tabDiagInfo.SelectedTab = tabPageChanDoan;
            //    txtKQ.Focus();
            //    return false;
            //}
            
            chkDaThucHien.Checked = true;
            chkDaThucHien.Visible = chkDaThucHien.Checked;
            
            return true;
        }

        /// <summary>
        /// Thực hiện thao tác Insert,Update,Delete tới CSDL theo m_enAction
        /// </summary>
        private void PerformAction()
        {
            try
            {
                //Kiểm tra tính hợp lệ của dữ liệu trước khi thêm mới
                if (!IsValidData())
                {
                    return;
                }
                objkcbdangky.TrangThai = (byte?) (chkDaThucHien.Checked ? 1 : 0);
                DataRow[] arrDr = m_dtDanhsachbenhnhanthamkham.Select("id_kham=" + txtReg_ID.Text);
                if (arrDr.Length > 0)
                {
                    arrDr[0]["trang_thai"] = chkDaThucHien.Checked ? 1 : 0;
                }
                objkcbdangky.IdBacsikham = Utility.Int16Dbnull(txtBacsi.MyID, -1);
                if (objLuotkham.IdLoaidoituongKcb != null && !THU_VIEN_CHUNG.IsBaoHiem((byte) objLuotkham.IdLoaidoituongKcb))//Đối tượng dịch vụ được khóa ngay sau khi kết thúc khám
                {
                        objLuotkham.NguoiKetthuc =chkDaThucHien.Checked? globalVariables.UserName:"";
                        if (chkDaThucHien.Checked)
                            objLuotkham.NgayKetthuc = globalVariables.SysDate;
                        else
                            objLuotkham.NgayKetthuc = null;
                        objLuotkham.Locked = chkDaThucHien.Checked ? (byte)1 : (byte)0;
                        objLuotkham.TrangthaiNgoaitru = objLuotkham.Locked;
                }
                ActionResult actionResult =
                   _KCB_THAMKHAM.UpdateExamInfo(
                         TaoDulieuChandoanKetluan(), objkcbdangky, objLuotkham, null);
                switch (actionResult)
                {
                    case ActionResult.Success:
                       
                        IEnumerable<GridEXRow> query = from kham in grdList.GetDataRows()
                                                       where
                                                           kham.RowType == RowType.Record &&
                                                           Utility.Int32Dbnull(kham.Cells[KcbDangkyKcb.Columns.IdKham].Value) ==
                                                           Utility.Int32Dbnull(txt_idchidinhphongkham.Text)
                                                       select kham;
                        if (query.Count() > 0)
                        {
                            GridEXRow gridExRow = query.FirstOrDefault();
                            //gridExRow.BeginEdit();
                            if (gridExRow != null)
                            {
                                gridExRow.Cells[KcbDangkyKcb.Columns.TrangThai].Value = (byte?) (chkDaThucHien.Checked ? 1 : 0);
                                gridExRow.Cells[KcbLuotkham.Columns.NguoiKetthuc].Value = globalVariables.UserName;
                                gridExRow.Cells[KcbLuotkham.Columns.NgayKetthuc].Value = globalVariables.SysDate;
                            }
                            //gridExRow.EndEdit();
                            grdList.UpdateData();
                            Utility.GotoNewRowJanus(grdList, KcbDangkyKcb.Columns.IdKham, Utility.sDbnull(txt_idchidinhphongkham.Text));
                        }
                        chkDaThucHien.Checked = true;
                        //Tự động ẩn BN về tab đã khám
                        int status = radChuaKham.Checked ? 0 : 1;
                        if (status == 0)
                        {
                            m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = "1=1";
                            m_dtDanhsachbenhnhanthamkham.DefaultView.RowFilter = "trang_thai=" + status;
                        }
                        if (objLuotkham.Locked == 1 && objLuotkham.TrangthaiNoitru <= 0)//Đối tượng dịch vụ được khóa ngay sau khi kết thúc khám
                        {
                            cmdUnlock.Visible = true;
                            cmdUnlock.Enabled = true;
                        }
                        var objStaff = (from p in globalVariables.gv_dtDmucNhanvien.AsEnumerable()
                                        where p[DmucNhanvien.Columns.UserName].Equals(objLuotkham.NguoiKetthuc)
                                        select p).FirstOrDefault();
                       // DmucNhanvien objStaff = new Select().From(DmucNhanvien.Schema).Where(DmucNhanvien.UserNameColumn).IsEqualTo(Utility.sDbnull(objLuotkham.NguoiKetthuc, "")).ExecuteSingle<DmucNhanvien>();
                        string TenNhanvien = objLuotkham.NguoiKetthuc;
                        if (objStaff != null)
                            TenNhanvien = Utility.sDbnull(objStaff["ten_nhanvien"], "");
                        if (!cmdUnlock.Enabled)
                            toolTip1.SetToolTip(cmdUnlock, "Bạn không có quyền mở khóa Bệnh nhân này. Đề nghị liên hệ " + TenNhanvien + "(" + objLuotkham.NguoiKetthuc + " - Là người khóa BN này) để được họ mở khóa. Hoặc liên hệ Quản trị hệ thống");
                        else
                            toolTip1.SetToolTip(cmdUnlock, "Nhấn vào đây để mở khóa cho bệnh nhân đang chọn(Phím tắt Ctrl+U). Điều kiện là chỉ mở khóa đối với đối tượng Dịch vụ. Muốn mở khóa đối tượng BHYT thì cần liên lạc với bộ phận thanh toán hủy in phôi BHYT");
                        //Tự động bật tính năng nhập viện nội trú nếu hướng điều trị chọn là Nội trú và Bệnh nhân chưa nhập viện
                        if (objLuotkham.TrangthaiNoitru == 0 && txtHuongdieutri.myCode.ToUpper() == THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_MAHUONGDIEUTRI_CHUYENVIEN", false).ToUpper())
                        {
                            cmdChuyenVien_Click(cmdChuyenVien, new EventArgs()); ;
                        }
                        break;
                    case ActionResult.Error:
                        Utility.ShowMsg("Lỗi trong quá lưu thông tin ", "Thông báo lỗi", MessageBoxIcon.Error);
                        break;
                }
                ModifyCommmands();
            }
            catch (Exception ex)
            {
                log.Error(ex.ToString());
            }
        }

        #endregion
        private void chkKPL8_CheckedChanged(object sender, EventArgs e)
        {
            if (chkKPL8.Checked)
                txtChongchidinhkhac.Enabled = true;
            else
            {
                txtChongchidinhkhac.Enabled = false;
            }
        }
        private void UpdateGroup()
        {
            try
            {
                var counts = m_dtDanhsachbenhnhanthamkham.AsEnumerable().GroupBy(x => x.Field<string>("ma_doituong_kcb"))
                    .Select(g => new {g.Key, Count = g.Count()});
                if (counts.Count() >= 2)
                {
                    if (grdList.RootTable.Groups.Count <= 0)
                    {
                        GridEXColumn gridExColumn = grdList.RootTable.Columns["ma_doituong_kcb"];
                        var gridExGroup = new GridEXGroup(gridExColumn);
                        gridExGroup.GroupPrefix = "Nhóm đối tượng KCB: ";
                        grdList.RootTable.Groups.Add(gridExGroup);
                    }
                }
                else
                {
                    GridEXColumn gridExColumn = grdList.RootTable.Columns["ma_doituong_kcb"];
                    grdList.RootTable.Groups.Clear();
                }
                grdList.UpdateData();
                grdList.Refresh();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdNewPatient_Click(object sender, EventArgs e)
        {
            try
            {
                frm_KCB_DANGKY_V2 frm = new frm_KCB_DANGKY_V2(this.Args);
                frm.MEnAction = action.Insert;
                frm.m_dtPatient = m_dtDanhsachbenhnhanthamkham;
                this.myTrace.FunctionID = globalVariables.FunctionID;
                this.myTrace.FunctionName = globalVariables.FunctionName;
                frm.myTrace = this.myTrace;
                //frm._OnActionSuccess += frm__OnActionSuccess;
                frm.grdList = grdList;
                frm.ShowDialog();
                if (!frm.MBlnCancel)
                {
                    UpdateGroup();
                    grdList_DoubleClick(sender, e);
                }
            }
            catch (Exception)
            {
                
            }
        }

        private void txtCannang_Leave(object sender, EventArgs e)
        {
            if (Utility.DecimaltoDbnull(txtChieucao.Text, 0) > 0 && Utility.DecimaltoDbnull(txtChieucao.Text, 0) > 0)
            {
                txtibm.Text =
                Utility.sDbnull((Utility.DecimaltoDbnull(txtCannang.Text, 0) / ((Utility.DecimaltoDbnull(txtChieucao.Text, 0) / 100) *
                               (Utility.DecimaltoDbnull(txtChieucao.Text, 0) / 100))).ToString("N"));
            }
        }

        private void txtChieucao_Leave(object sender, EventArgs e)
        {
            if (Utility.DecimaltoDbnull(txtChieucao.Text, 0) > 0 && Utility.DecimaltoDbnull(txtChieucao.Text, 0) > 0)
            {
                txtibm.Text =
                    Utility.sDbnull((Utility.DecimaltoDbnull(txtCannang.Text, 0) / ((Utility.DecimaltoDbnull(txtChieucao.Text, 0) / 100) *
                                   (Utility.DecimaltoDbnull(txtChieucao.Text, 0) / 100))).ToString("N"));
            }
        }

        private void chkKPL9_CheckedChanged(object sender, EventArgs e)
        {
            if (chkKPL9.Checked)
                txtChongchidinhkhac.Enabled = true;
            else
            {
                txtChongchidinhkhac.Enabled = false;
            }
        }

        private void chkKPL10_CheckedChanged(object sender, EventArgs e)
        {
            if (chkKPL10.Checked)
                txtketquahbsag.Enabled = true;
            else
            {
                txtketquahbsag.Enabled = false;
            }
        }

        private void chkKPL11_CheckedChanged(object sender, EventArgs e)
        {
            if (chkKPL11.Checked)
                txtlydosangloc.Enabled = true;
            else
            {
                txtlydosangloc.Enabled = false;
            }
        }

        private void cmdUnlock_Click_1(object sender, EventArgs e)
        {

        }

        private void cmdLuuChandoan_Click_1(object sender, EventArgs e)
        {

        }
    }
}