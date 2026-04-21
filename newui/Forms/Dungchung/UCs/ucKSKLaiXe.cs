using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using SubSonic;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
    public partial class ucKSKLaiXe : UserControl
    {
        public int _idKsk = -1;
        public int _regID = -1;
        public int _examID = -1;
        public int _patientID = -1;
        public string _patientCode = string.Empty;

        public KcbDanhsachBenhnhan objPatientInfo = null;
        public TPatientExam objPatientExam = null;

        public TKskLaixe objKskLaiXe = null;

        public delegate void reloadData();
        public reloadData _reloadData;
        public ucKSKLaiXe()
        {
            InitializeComponent();
            cmdPrint.Click += cmdPrint_Click;
            cmdHuy.Click += cmdHuy_Click;
            cmdSave.Click += cmdSave_Click;
            cmdExit.Click += cmdExit_Click;
            chkKhamLai.CheckedChanged += chkKhamLai_CheckedChanged;
            dtpngaykham.ValueChanged += dtpngaykham_ValueChanged;
            this.Load += ucKSKLaiXe_Load;

            txtlydo._OnSaveAs += txtlydo__OnSaveAs;
            txtlydo._OnShowData += txtlydo__OnShowData;

            txthangbanglai._OnSaveAs += txthangbanglai__OnSaveAs;
            txthangbanglai._OnShowData += txthangbanglai__OnShowData;

            txtketluan._OnSaveAs += txtketluan__OnSaveAs;
            txtketluan._OnShowData += txtketluan__OnShowData;
        }
        public void Init()
        {
            txtid_ksk.Text = Utility.sDbnull(_idKsk);
            txtreg_id.Text = Utility.sDbnull(_regID);
            txtexam_id.Text = Utility.sDbnull(_examID);
            txtpatient_id.Text = Utility.sDbnull(_patientID);
            txtpatient_code.Text = Utility.sDbnull(_patientCode);
            dtpngaykham.Value = DateTime.Now;
            dtpngayketluan.Value = DateTime.Now;
            dtpngaykhamlai.Value = DateTime.Now;
            lblsokham.Text = string.Format(Utility.sDbnull(lblsokham.Tag), globalVariables.ACCOUNTCLINIC, dtpngaykham.Value.ToString("yy"));

            chkKhamLai_CheckedChanged(chkKhamLai, new EventArgs());
            GetDanhmucDungChung();

            LoadThongTin();
        }
        void getSoKham(int _year)
        {
            DataTable _dtSoKham = SPs.SpGetSoKhamKskLaiXe(_year).GetDataSet().Tables[0];
            if (_dtSoKham != null && _dtSoKham.Rows.Count > 0)
            {
                txtsokham.Text = Utility.sDbnull(_dtSoKham.Rows[0]["sokham"], "00001");
            }
            else
            {
                txtsokham.Text = "00001";
            }
        }
        void LoadThongTin()
        {
            QueryCommand cmd = TKskLaixe.CreateQuery().BuildCommand();
            cmd.CommandType = CommandType.Text;

            string _strQuery = "SELECT top 1 * FROM t_ksk_laixe lhm " +
                             " WHERE lhm.patient_id = " + Utility.sDbnull(_patientID, -1) +
                             " AND lhm.patient_code = '" + Utility.sDbnull(_patientCode, string.Empty) + "'";

            if (Utility.Int32Dbnull(_idKsk, -1) > 0)
            {
                _strQuery += " AND lhm.id_ksk = " + Utility.sDbnull(_patientID, -1);
            }
            if (Utility.Int32Dbnull(_regID, -1) > 0)
            {
                _strQuery += " AND lhm.reg_id = " + Utility.sDbnull(_regID, -1);
            }
            if (Utility.Int32Dbnull(_examID, -1) > 0)
            {
                _strQuery += " AND lhm.exam_id = " + Utility.sDbnull(_examID, -1);
            }

            cmd.CommandSql = _strQuery;
            DataTable temp = DataService.GetDataSet(cmd).Tables[0];
            if (temp.Rows.Count > 0)
            {
                txtid_ksk.Text = Utility.sDbnull(temp.Rows[0]["id_ksk"]);
                txtpatient_id.Text = Utility.sDbnull(temp.Rows[0]["patient_id"], -1);
                txtpatient_code.Text = Utility.sDbnull(temp.Rows[0]["patient_code"], string.Empty);
                txtreg_id.Text = Utility.sDbnull(temp.Rows[0]["reg_id"], "-1");
                txtexam_id.Text = Utility.sDbnull(temp.Rows[0]["exam_id"], "-1");
                txtsokham.Text = Utility.sDbnull(temp.Rows[0]["sokham"], string.Empty);
                dtpngaykham.Value = Convert.ToDateTime(temp.Rows[0]["ngaykham"]);
                txthangbanglai.SetCode(Utility.sDbnull(temp.Rows[0]["hangbanglai"], string.Empty));
                txtnongdocon.Value = Utility.DecimaltoDbnull(temp.Rows[0]["nongdocon"]);
                cbodvinongdocon.SelectedIndex = Utility.Int32Dbnull(temp.Rows[0]["dvinongdocon"], -1);
                cbomatuy.SelectedIndex = Utility.Int32Dbnull(temp.Rows[0]["matuy"], -1);
                txtketluan.Text = Utility.sDbnull(temp.Rows[0]["ketluan"], string.Empty);
                dtpngayketluan.Value = Convert.ToDateTime(temp.Rows[0]["ngayketluan"]);
                txtid_bacsi_ketluan.SetId(Utility.Int32Dbnull(temp.Rows[0]["id_bacsi_ketluan"], -1));
                dtpngaykhamlai.Value = Utility.IsDateTime(Utility.sDbnull(temp.Rows[0]["ngaykhamlai"], string.Empty)) ? Convert.ToDateTime(temp.Rows[0]["ngaykhamlai"]) : DateTime.Now;
                txtlydo.Text = Utility.sDbnull(temp.Rows[0]["lydo"], string.Empty);
                txttinhtrangbenh.Text = Utility.sDbnull(temp.Rows[0]["tinhtrangbenh"], string.Empty);
            }
            else
            {
                clearControl();
                getSoKham(BusinessHelper.GetSysDateTime().Year);
                lblsokham.Text = string.Format(Utility.sDbnull(lblsokham.Tag), globalVariables.ACCOUNTCLINIC, dtpngaykham.Value.ToString("yy"));
            }
            ModifyCommand();
        }
        void clearControl()
        {
            txtid_ksk.Text = "-1";
            txtpatient_id.Text = Utility.sDbnull(_patientID, -1);
            txtpatient_code.Text = Utility.sDbnull(_patientCode, string.Empty);
            txtreg_id.Text = Utility.sDbnull(_regID, "-1");
            txtexam_id.Text = Utility.sDbnull(_examID, "-1");
            txtsokham.Text = string.Empty;
            dtpngaykham.Value = DateTime.Now;
            txthangbanglai.SetCode(string.Empty);
            txtnongdocon.Value = 0;
            cbodvinongdocon.SelectedIndex = -1;
            cbomatuy.SelectedIndex = -1;
            txtketluan.Text = string.Empty;
            dtpngayketluan.Value = DateTime.Now;
            txtid_bacsi_ketluan.SetId(-1);
            chkKhamLai.Checked = false;
            dtpngaykhamlai.Value = DateTime.Now;
            txtlydo.Text = string.Empty;
            txttinhtrangbenh.Text = string.Empty;
        }
        private void ModifyCommand()
        {
            if (Utility.Int64Dbnull(txtid_ksk.Text, -1) > 0)
            {
                cmdHuy.Enabled = cmdPrint.Enabled = true;
            }
            else
            {
                cmdHuy.Enabled = cmdPrint.Enabled = false;
            }
        }

        private void GetDanhmucDungChung()
        {
            txthangbanglai.Init();
            txtketluan.Init();
            txtlydo.Init();
            txtid_bacsi_ketluan.Init(globalVariables.g_dtStaffs, new List<string> { LStaff.Columns.StaffId, LStaff.Columns.StaffCode, LStaff.Columns.StaffName });
            if (globalVariables.gv_StaffID <= 0)
            {
                txtid_bacsi_ketluan.SetId(-1);
            }
            else
            {
                txtid_bacsi_ketluan.SetId(globalVariables.gv_StaffID);
            }
        }
        #region txtlydo
        void txtlydo__OnSaveAs()
        {
            if (Utility.DoTrim(txtlydo.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtlydo.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtlydo.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtlydo.myCode;
                txtlydo.Init();
                txtlydo.SetCode(oldCode);
                txtlydo.Focus();
            }
        }
        void txtlydo__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtlydo.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtlydo.myCode;
                txtlydo.Init();
                txtlydo.SetCode(oldCode);
                txtlydo.Focus();
            }
        }
        #endregion

        #region txthangbanglai
        void txthangbanglai__OnSaveAs()
        {
            if (Utility.DoTrim(txthangbanglai.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txthangbanglai.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txthangbanglai.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txthangbanglai.myCode;
                txthangbanglai.Init();
                txthangbanglai.SetCode(oldCode);
                txthangbanglai.Focus();
            }
        }
        void txthangbanglai__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txthangbanglai.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txthangbanglai.myCode;
                txthangbanglai.Init();
                txthangbanglai.SetCode(oldCode);
                txthangbanglai.Focus();
            }
        }
        #endregion

        #region txtketluan
        void txtketluan__OnSaveAs()
        {
            if (Utility.DoTrim(txtketluan.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtketluan.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtketluan.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtketluan.myCode;
                txtketluan.Init();
                txtketluan.SetCode(oldCode);
                txtketluan.Focus();
            }
        }
        void txtketluan__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtketluan.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtketluan.myCode;
                txtketluan.Init();
                txtketluan.SetCode(oldCode);
                txtketluan.Focus();
            }
        }
        #endregion

        private void cmdPrint_Click(object sender, EventArgs e)
        {
            if (Utility.Int32Dbnull(txtid_ksk.Text, -1) <= 0)
            {
                Utility.ShowMsg("Thông tin KSK chưa lưu. Không thể thực hiện thao tác này");
                return;
            }
            DataTable _dtReport = SPs.SpKskLaiXePrint(Utility.Int32Dbnull(txtid_ksk.Text, -1)).GetDataSet().Tables[0];
            if (_dtReport.Rows.Count <= 0)
            {
                Utility.ShowMsg("Không có dữ liệu để in");
                return;
            }

            DateTime ngayin = BusinessHelper.GetSysDateTime();

            Utility.UpdateLogotoDatatable(ref _dtReport);
            BusinessHelper.CreateXml(_dtReport, "ksk_laixe.XML");
            string tieude = "";
            string reportcode = "KSK_LAIXE";
            ReportDocument crpt = new ReportDocument();
            string path = Utility.sDbnull(SystemReports.GetPathReport(reportcode));
            tieude = Utility.sDbnull(SystemReports.TieuDeBaoCao(reportcode));
            if (File.Exists(path))
            {
                crpt.Load(path);
            }
            else
            {
                Utility.ShowMsg(string.Format("Không tìm thấy File {0}", path), "Thông báo không tìm thấy File", MessageBoxIcon.Warning);
                return;
            }
            var objForm = new frmPrintPreview(tieude, crpt, true, _dtReport.Rows.Count > 0);
            try
            {
                objForm.crptTrinhKyName = Path.GetFileName(path);
                crpt.SetDataSource(_dtReport);
                objForm.crptTrinhKyName = Path.GetFileName(path);
                if (SystemReports.IsThamKemTheo(reportcode))
                {
                    SystemReports.LoadThamSoBaoCao(reportcode, crpt, ngayin, _dtReport);
                }
                else
                {
                    crpt.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
                    crpt.SetParameterValue("BranchName", globalVariables.Branch_Name);
                    crpt.SetParameterValue("Address", globalVariables.Branch_Address);
                    crpt.SetParameterValue("Phone", globalVariables.Branch_Phone);
                    crpt.SetParameterValue("CurrentDate", Utility.FormatDateTimeWithThanhPho(ngayin));
                    crpt.SetParameterValue("sTitleReport", tieude);
                    crpt.SetParameterValue("BottomCondition", BusinessHelper.BottomCondition());

                }
                objForm.crptViewer.ReportSource = crpt;
                objForm.ShowDialog();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.ToString());
            }
            finally
            {
                Utility.FreeMemory(crpt);
            }
        }

        private void cmdHuy_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.Int32Dbnull(txtid_ksk.Text, -1) <= 0)
                {
                    Utility.ShowMsg("Thông tin KSK chưa lưu. Không thể thực hiện thao tác này");
                    return;
                }
                if (Utility.AcceptQuestion("Bạn chắc chắn muốn xóa thông tin KSK này?") == false) return;
                int record = new Delete().From(TKskLaixe.Schema).Where(TKskLaixe.Columns.IdKsk).IsEqualTo(Utility.Int32Dbnull(txtid_ksk.Text, -1)).Execute();
                if (record > 0)
                {
                    HISLinkLog.Log(this.Name, globalVariables.UserName, string.Format("Xóa thông tin SK lái xe của người bệnh {0} số khám {1} ngày khám {2} hạng bằng lái {3} bác sĩ kết luận {4} ngày kết luận {5}",
                                                                                    txtpatient_code.Text, txtsokham.Text, dtpngaykham.Value, txthangbanglai.Text, txtid_bacsi_ketluan.Text, dtpngayketluan.Text), action.Delete);
                    _idKsk = -1;
                    LoadThongTin();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private bool IsvalidData()
        {
            if (string.IsNullOrEmpty(txtsokham.Text))
            {
                Utility.ShowMsg("Số khám không được để trống");
                txtsokham.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txthangbanglai.Text))
            {
                Utility.ShowMsg("Hạng bằng lái không được để trống");
                txthangbanglai.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtketluan.Text))
            {
                Utility.ShowMsg("Kết luận không được để trống");
                txtketluan.Focus();
                return false;
            }
            if (!Utility.IsDateTime(dtpngaykham.Text))
            {
                Utility.ShowMsg("Ngày khám không đúng định dạng");
                dtpngaykham.Focus();
                return false;
            }
            if (!Utility.IsDateTime(dtpngayketluan.Text))
            {
                Utility.ShowMsg("Ngày kết luận không đúng định dạng");
                dtpngayketluan.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtid_bacsi_ketluan.Text))
            {
                Utility.ShowMsg("Bác sĩ kết luận không được để trống");
                txtid_bacsi_ketluan.Focus();
                return false;
            }
            if (Utility.Int32Dbnull(txtid_bacsi_ketluan.MyID, -1) < 0)
            {
                Utility.ShowMsg("Bác sĩ kết luận không tồn tại trong hệ thống");
                txtid_bacsi_ketluan.Focus();
                return false;
            }
            if (dtpngayketluan.Value < dtpngaykham.Value)
            {
                Utility.ShowMsg("Ngày kết luận không được nhỏ hơn ngày khám");
                dtpngayketluan.Focus();
                return false;
            }
            if (chkKhamLai.CheckState == CheckState.Checked)
            {
                if (!Utility.IsDateTime(dtpngaykhamlai.Text))
                {
                    Utility.ShowMsg("Ngày khám lại không đúng định dạng");
                    dtpngayketluan.Focus();
                    return false;
                }
                if (dtpngaykhamlai.Value < dtpngayketluan.Value)
                {
                    Utility.ShowMsg("Ngày khám lại không được nhỏ hơn ngày kết luận");
                    dtpngaykhamlai.Focus();
                    return false;
                }
            }

            if (Utility.Int32Dbnull(txtid_ksk.Text, -1) <= 0)
            {
                var query = new Select().From(TKskLaixe.Schema)
                                        .Where(TKskLaixe.Columns.PatientId).IsEqualTo(Utility.Int32Dbnull(txtpatient_id.Text, -1))
                                        .And(TKskLaixe.Columns.PatientCode).IsEqualTo(Utility.sDbnull(txtpatient_code.Text, string.Empty))
                                        .And(TKskLaixe.Columns.Hangbanglai).IsEqualTo(Utility.sDbnull(txthangbanglai.myCode, string.Empty));
                if (query.GetRecordCount() > 0)
                {
                    TKskLaixe _obj = query.ExecuteSingle<TKskLaixe>();
                    Utility.ShowMsg(string.Format("Bệnh nhân {0} đã được lập KSK Lái xe hạng {3} lúc {1} bởi {2}, đề nghị lấy lại dữ liệu."
                                                , _obj.PatientCode, _obj.NgayTao, _obj.NguoiTao, txthangbanglai.Text));
                    return false;
                }

                query = new Select().From(TKskLaixe.Schema)
                                        .Where(TKskLaixe.Columns.Sokham).IsEqualTo(Utility.sDbnull(txtsokham.Text, string.Empty)); ;
                if (query.GetRecordCount() > 0)
                {
                    TKskLaixe _obj = query.ExecuteSingle<TKskLaixe>();
                    Utility.ShowMsg(string.Format("Số khám {0} đã được sử dụng cho người bệnh {4} KSK lái xe hạng {3} lúc {1} bởi {2}, đề nghị kiểm tra lại dữ liệu."
                                                , _obj.Sokham, _obj.NgayTao, _obj.NguoiTao, txthangbanglai.Text, _obj.PatientCode));
                    return false;
                }
            }
            return true;
        }
        void createKSKLaiXe()
        {
            SqlQuery sqlQuery = new Select().From(TKskLaixe.Schema).Where(TKskLaixe.Columns.IdKsk).IsEqualTo(Utility.Int64Dbnull(txtid_ksk.Text, -1));
            if (sqlQuery.GetRecordCount() <= 0)
            {
                objKskLaiXe = new TKskLaixe();
                objKskLaiXe.IsNew = true;
                objKskLaiXe.IdKsk = -1;
                objKskLaiXe.NgayTao = globalVariables.SysDate;
                objKskLaiXe.NguoiTao = globalVariables.UserName;
            }
            else
            {
                TKskLaixe obj = sqlQuery.ExecuteSingle<TKskLaixe>();
                objKskLaiXe.IsNew = false;
                objKskLaiXe.MarkOld();
                objKskLaiXe.NguoiSua = globalVariables.UserName;
                objKskLaiXe.NgaySua = globalVariables.SysDate;
            }
            
            objKskLaiXe.PatientId = Utility.Int32Dbnull(txtpatient_id.Text, -1);
            objKskLaiXe.PatientCode = Utility.sDbnull(txtpatient_code.Text, string.Empty);
            objKskLaiXe.RegId = Utility.Int32Dbnull(txtreg_id.Text, -1);
            objKskLaiXe.ExamId = Utility.Int32Dbnull(txtexam_id.Text, -1);
            objKskLaiXe.Sokham = Utility.sDbnull(txtsokham.Text, string.Empty);
            objKskLaiXe.Ngaykham = dtpngaykham.Value;
            objKskLaiXe.Hangbanglai = Utility.sDbnull(txthangbanglai.MyCode, string.Empty);
            objKskLaiXe.Nongdocon = Utility.DecimaltoDbnull(txtnongdocon.Value);
            objKskLaiXe.Dvinongdocon = Utility.sDbnull(cbodvinongdocon.SelectedIndex, "-1") == "-1" ? "" : Utility.sDbnull(cbodvinongdocon.SelectedIndex, "-1");
            objKskLaiXe.Matuy = Utility.sDbnull(cbomatuy.SelectedIndex, "-1") == "-1" ? "" : Utility.sDbnull(cbomatuy.SelectedIndex, "-1");
            objKskLaiXe.Ketluan = Utility.sDbnull(txtketluan.MyCode, string.Empty);
            objKskLaiXe.Ngayketluan = dtpngayketluan.Value;
            objKskLaiXe.IdBacsiKetluan = Utility.Int32Dbnull(txtid_bacsi_ketluan.MyID);
            if (chkKhamLai.CheckState == CheckState.Checked)
            {
                objKskLaiXe.Ngaykhamlai = dtpngaykhamlai.Value;
                objKskLaiXe.Lydo = Utility.sDbnull(txtlydo.Text, string.Empty);
            }
            objKskLaiXe.Tinhtrangbenh = Utility.sDbnull(txttinhtrangbenh.Text, string.Empty);
            objKskLaiXe.Dagui = 0; //đánh dấu trạng thái đã gửi xml mỗi khi cập nhật thông tin
            //objKskLaiXe.Ngaygui = Utility.sDbnull();

            //objKskLaiXe.Signdata = Utility.sDbnull();
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsvalidData() == false) return;
                objPatientExam = TPatientExam.FetchByID(_patientCode);
                if (objPatientExam != null)
                {
                    createKSKLaiXe();
                    objKskLaiXe.Save();
                    HISLinkLog.Log(this.Name, globalVariables.UserName, string.Format("Cập nhật thông tin khám sức khỏe lái xe của người bệnh {0} số khám {1} ngày khám {2} hạng bằng lái {3} bác sĩ kết luận {4} ngày kết luận {5}",
                                                                                            txtpatient_code.Text, txtsokham.Text, dtpngaykham.Value, txthangbanglai.Text, txtid_bacsi_ketluan.Text, dtpngayketluan.Text));

                    _idKsk = objKskLaiXe.IdKsk;
                    txtid_ksk.Text = Utility.sDbnull(_idKsk, "-1");
                    if (_reloadData != null)
                    {
                        _reloadData();
                    }
                    ModifyCommand();
                    Utility.ShowMsg("Thành công");
                }
                else
                {
                    Utility.ShowMsg(string.Format("Không tồn tại mã lần khám {0}. Đề nghị kiểm tra lại.", _patientCode));
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Parent.Dispose();
        }

        private void ucKSKLaiXe_Load(object sender, EventArgs e)
        {
            //chkKhamLai.Checked = true;
        }

        private void chkKhamLai_CheckedChanged(object sender, EventArgs e)
        {
            dtpngaykhamlai.Enabled = txtlydo.Enabled = chkKhamLai.CheckState == CheckState.Checked;
        }

        private void dtpngaykham_ValueChanged(object sender, EventArgs e)
        {
            lblsokham.Text = string.Format(Utility.sDbnull(lblsokham.Tag), globalVariables.ACCOUNTCLINIC, dtpngaykham.Value.ToString("yy"));
        }
    }
}
