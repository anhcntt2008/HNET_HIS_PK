using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.NOITRU;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
    public partial class ucPatientInfo : UserControl
    {
        public int _IdBenhnhan = -1;
        public string _MaLuotkham = string.Empty;
        public KcbDanhsachBenhnhan objPatientInfo = null;
        public KcbLuotkham objPatientExam = null;

        public delegate void fillPatientInfo();
        public fillPatientInfo fillData;
        public ucPatientInfo()
        {
            InitializeComponent();
            //Utility.SetVisualStyle(this);
            dtpdate_of_birth.ValueChanged += (s, e) => { dtpdate_of_birth.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpdate_of_birth.CustomFormat = (dtpdate_of_birth.Value > dtpdate_of_birth.MinDate) ? "dd/MM/yyyy" : "  /  /    "; };
            dtpNgayCap_CMT.ValueChanged += (s, e) => { dtpNgayCap_CMT.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpNgayCap_CMT.CustomFormat = (dtpNgayCap_CMT.Value > dtpNgayCap_CMT.MinDate) ? "dd/MM/yyyy" : "  /  /    "; };
            dtpInsurance_FromDate.ValueChanged += (s, e) => { dtpInsurance_FromDate.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpInsurance_FromDate.CustomFormat = (dtpInsurance_FromDate.Value != dtpInsurance_FromDate.MinDate) ? "dd/MM/yyyy" : "  /  /    "; };
            dtpInsurance_ToDate.ValueChanged += (s, e) => { dtpInsurance_ToDate.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpInsurance_ToDate.CustomFormat = (dtpInsurance_ToDate.Value != dtpInsurance_ToDate.MinDate) ? "dd/MM/yyyy" : "  /  /    "; };

            txtpatient_code.KeyDown += txtpatient_code_KeyDown;
            txtpatient_code.Validated += txtpatient_code_Validated;
            cmdSearchPatient.Click += cmdSearchPatient_Click;
            llbUpdatepatientInfo.LinkClicked += llbUpdatepatientInfo_LinkClicked;
            this.Load += ucPatientInfo_Load;
        }

        private void txtpatient_code_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _MaLuotkham = Utility.sDbnull(txtpatient_code.Text.Trim());
                if (!string.IsNullOrEmpty(_MaLuotkham) && _MaLuotkham.Length < 8)
                {
                    _MaLuotkham = Utility.AutoFullPatientCode(_MaLuotkham);
                    txtpatient_code.Text = _MaLuotkham;
                    LoadThongTin(_MaLuotkham);
                }
            }
        }

        private void ClearControl()
        {
            foreach (Control ctl in grpThongTinBenhNhan.Controls)
            {
                if (ctl is EditBox)
                {
                    ((EditBox)(ctl)).Clear();
                }
            }
        }

        private void LoadThongTin(string maLk)
        {
            try
            {
                ClearControl();
                objPatientExam = new Select().From(KcbLuotkham.Schema).Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(maLk).ExecuteSingle<KcbLuotkham>();

                if (objPatientExam != null)
                {
                    _IdBenhnhan = Utility.Int32Dbnull(objPatientExam.IdBenhnhan);
                    _MaLuotkham = Utility.sDbnull(objPatientExam.MaLuotkham);
                    objPatientInfo = KcbDanhsachBenhnhan.FetchByID(_IdBenhnhan);
                    if (objPatientInfo != null)
                    {
                        txtpatient_id.Text = Utility.sDbnull(objPatientInfo.IdBenhnhan, "-1");
                        txtpatient_code.Text = Utility.sDbnull(objPatientExam.MaLuotkham, string.Empty);
                        txtpatient_name.Text = Utility.sDbnull(objPatientInfo.TenBenhnhan, string.Empty);
                        txtpatient_sex.Text = Utility.sDbnull(objPatientInfo.GioiTinh) == "0" ? "Nam" : "Nữ";
                        if (objPatientInfo.NgaySinh != null)
                        {
                            dtpdate_of_birth.Visible = true;
                            dtpdate_of_birth.Value = Convert.ToDateTime(objPatientInfo.NgaySinh);
                            txtYear_Of_Birth.Visible = false;
                        }
                        else
                        {
                            dtpdate_of_birth.Visible = false;
                            txtYear_Of_Birth.Text = Utility.sDbnull(objPatientInfo.NamSinh);
                            txtYear_Of_Birth.Visible = true;
                        }
                        txtpatient_add.Text = Utility.sDbnull(objPatientInfo.DiaChi, string.Empty);

                        //txtCountry_ID.SetId(Utility.Int16Dbnull(objPatientInfo.MaQuocgia, -1));
                        //txtProvince_ID.SetId(Utility.Int32Dbnull(objPatientInfo.MaTinhThanhpho, -1));
                        //txtDistrict_ID.SetId(Utility.Int32Dbnull(objPatientInfo.MaQuanhuyen, -1));
                        //txtWards_ID.SetId(Utility.Int32Dbnull(objPatientInfo.MaPhuongxa, -1));

                        txtIdentify_Num.Text = Utility.sDbnull(objPatientInfo.Cmt, string.Empty);
                        //dtpNgayCap_CMT.Value = Convert.ToDateTime(objPatientInfo.NgayCapCmt);
                        //txtNoiCap_CMT.Text = Utility.sDbnull(objPatientInfo.NoiCapCmt, string.Empty);

                        txttuoi.Text = Utility.sDbnull(objPatientExam.Tuoi, string.Empty);

                        txtObjectType.SetId(Utility.Int32Dbnull(objPatientExam.IdDoituongKcb, -1));
                        txtInsurance_Num.Text = Utility.sDbnull(objPatientExam.MatheBhyt, string.Empty) + "-" + Utility.sDbnull(objPatientExam.MatheBhyt, string.Empty) + Utility.sDbnull(objPatientExam.MatheBhyt, string.Empty);

                        dtpInsurance_FromDate.Value = Convert.ToDateTime(objPatientExam.NgaybatdauBhyt);
                        dtpInsurance_ToDate.Value = Convert.ToDateTime(objPatientExam.NgayketthucBhyt);

                        txtDepartment_ID.SetId(Utility.Int32Dbnull(objPatientExam.IdKhoanoitru, -1));
                        txtRoom_ID.SetId(Utility.Int32Dbnull(objPatientExam.IdBuong, -1));
                        txtBed_ID.SetId(Utility.Int32Dbnull(objPatientExam.IdGiuong, -1));

                        //txtRank_ID.SetId(Utility.Int32Dbnull(objPatientExam.RankId, -1));
                        //txtId_ChucVu.SetId(Utility.Int32Dbnull(objPatientExam.IdChucVu, -1));
                        //txtId_Dvi_CapTren.SetId(Utility.Int32Dbnull(objPatientExam.IdDviCapTren, -1));

                        txtRelative_Name.Text = Utility.sDbnull(objPatientInfo.NguoiLienhe, string.Empty);
                        txtRelative_Address.Text = Utility.sDbnull(objPatientInfo.DiachiLienhe, string.Empty);
                        txtRelative_Phone.Text = Utility.sDbnull(objPatientInfo.DienthoaiLienhe, string.Empty);
                        if (fillData != null)
                        {
                            fillData();
                        }
                    }
                    else
                    {
                        Utility.ShowMsg("Không tồn tại bệnh nhân");
                    }
                }
                else
                {
                    Utility.ShowMsg(string.Format("Không tồn tại lần khám có mã {0}", maLk));
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("LoadThongTin: " + ex.Message);
            }
        }

        private void GetDanhmucDungChung()
        {
            //if (globalVariables.g_dtRanks == null)
            //{
            //    globalVariables.g_dtRanks = new LRankCollection().Load().ToDataTable();
            //}
            //if (globalVariables.g_dtRanks != null)
            //{
            //    // load danh mục chức vụ 
            //    if (globalVariables.g_dtRanks.Select(string.Format("category_status = {0}", (int?)RankType.ChucVu)).Any())
            //    {
            //        txtId_ChucVu.Init(globalVariables.g_dtRanks.Select(string.Format("category_status = {0}", (int?)RankType.ChucVu)).CopyToDataTable(), new List<string>() { LRank.Columns.RankId, LRank.Columns.RankCode, LRank.Columns.RankName });
            //    }

            //    // load danh mục quân hàm 
            //    if (globalVariables.g_dtRanks.Select(string.Format("category_status = {0}", (int?)RankType.QuanHam)).Any())
            //    {
            //        txtRank_ID.Init(globalVariables.g_dtRanks.Select(string.Format("category_status = {0}", (int?)RankType.QuanHam)).CopyToDataTable(), new List<string>() { LRank.Columns.RankId, LRank.Columns.RankCode, LRank.Columns.RankName });
            //    }

            //    // load danh mục đơn vị làm việc
            //    if (globalVariables.g_dtRanks.Select(string.Format("category_status = {0}", (int?)RankType.DonviCongtac)).Any())
            //    {
            //        txtId_Dvi_CapTren.Init(globalVariables.g_dtRanks.Select(string.Format("category_status = {0}", (int?)RankType.DonviCongtac)).CopyToDataTable(), new List<string>() { LRank.Columns.RankId, LRank.Columns.RankCode, LRank.Columns.RankName });
            //    }
            //}
            //// load danh mục khoa/phòng
            //txtDepartment_ID.Init(globalVariables.g_dtDepartment, new List<string> { LDepartment.Columns.DepartmentId, LDepartment.Columns.DepartmentCode, LDepartment.Columns.DepartmentName });

            //// load danh mục buồng
            //DataTable _dtRoom = new Select().From(LRoom.Schema).ExecuteDataSet().Tables[0];
            //txtRoom_ID.Init(_dtRoom, new List<string> { LRoom.Columns.RoomId, LRoom.Columns.RoomCode, LRoom.Columns.RoomName });

            //// load danh mục giường
            //DataTable _dtBed = new Select().From(LBed.Schema).ExecuteDataSet().Tables[0];
            //txtBed_ID.Init(_dtBed, new List<string> { LBed.Columns.BedId, LBed.Columns.BedCode, LBed.Columns.BedName });

            ////load danh mục quốc gia
            //if (globalVariables.gv_DataQuocGia == null)
            //{
            //    globalVariables.gv_DataQuocGia = SPs.GetDataCountry().GetDataSet().Tables[0];
            //}
            //txtCountry_ID.Init(globalVariables.gv_DataQuocGia, new List<string>() { LCountry.Columns.CountryId, LCountry.Columns.CountryId, LCountry.Columns.CountryName });

            ////load danh mục địa chính
            //if (globalVariables.gv_mdtDataThanhPho == null)
            //{
            //    globalVariables.gv_mdtDataThanhPho = BusinessHelper.LayThongTinDiaChinh();
            //}

            //if (globalVariables.gv_mdtDataThanhPho != null)
            //{
            //    //danh mục tỉnh
            //    if (globalVariables.gv_mdtDataThanhPho.Select("Survey_Type = 0").Any())
            //    {
            //        txtProvince_ID.Init(globalVariables.gv_mdtDataThanhPho.Select("Survey_Type = 0").CopyToDataTable(), new List<string>() { LSurvey.Columns.SurveyId, LSurvey.Columns.SurveyCode, LSurvey.Columns.SurveyName });
            //    }

            //    //danh mục huyện
            //    if (globalVariables.gv_mdtDataThanhPho.Select("Survey_Type = 1").Any())
            //    {
            //        txtDistrict_ID.Init(globalVariables.gv_mdtDataThanhPho.Select("Survey_Type = 1").CopyToDataTable(), new List<string>() { LSurvey.Columns.SurveyId, LSurvey.Columns.SurveyCode, LSurvey.Columns.SurveyName });
            //    }

            //    //danh mục xã
            //    if (globalVariables.gv_mdtDataThanhPho.Select("Survey_Type = 2").Any())
            //    {
            //        txtWards_ID.Init(globalVariables.gv_mdtDataThanhPho.Select("Survey_Type = 2").CopyToDataTable(), new List<string>() { LSurvey.Columns.SurveyId, LSurvey.Columns.SurveyCode, LSurvey.Columns.SurveyName });
            //    }
            //}

            //if (globalVariables.gv_DataObjectType == null)
            //{
            //    globalVariables.gv_DataObjectType = SPs.LObjectTypeGetList().GetDataSet().Tables[0];
            //}
            //txtObjectType.Init(globalVariables.gv_DataObjectType, new List<string>() { LObjectType.Columns.ObjectTypeId, LObjectType.Columns.ObjectTypeCode, LObjectType.Columns.ObjectTypeName });

            txtDepartment_ID.SetId(-1);
            txtRoom_ID.SetId(-1);
            txtBed_ID.SetId(-1);

            txtRank_ID.SetId(-1);
            txtId_ChucVu.SetId(-1);
            txtId_Dvi_CapTren.SetId(-1);

            txtCountry_ID.SetId(-1);
            txtProvince_ID.SetId(-1);
            txtDistrict_ID.SetId(-1);
            txtWards_ID.SetId(-1);
        }

        private void ucPatientInfo_Load(object sender, EventArgs e)
        {
        }

        public void Init()
        {
            try
            {
                GetDanhmucDungChung();

                if (!string.IsNullOrEmpty(_MaLuotkham))
                {
                    LoadThongTin(_MaLuotkham);
                }
                txtpatient_code.Focus();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
        }

        private void cmdSearchPatient_Click(object sender, EventArgs e)
        {
            var frm = new frm_DSACH_BN_TKIEM("ALL");
            frm.ShowDialog();
            if (frm.has_Cancel)
            {
                _IdBenhnhan = Utility.Int32Dbnull(frm.IdBenhnhan, -1);
                _MaLuotkham = Utility.sDbnull(frm.MaLuotkham, string.Empty);
                txtpatient_code.Text = _MaLuotkham;
                LoadThongTin(txtpatient_code.Text);
            }
        }

        private void llbUpdatepatientInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (objPatientExam != null)
            {
                var frm = new FrmUpdateNgaykham(objPatientExam.MaLuotkham);
                frm.ShowDialog();
                LoadThongTin(objPatientExam.MaLuotkham);
            }
        }

        private void txtpatient_code_Validated(object sender, EventArgs e)
        {
            if (objPatientExam != null)
            {
                _MaLuotkham = Utility.sDbnull(objPatientExam.MaLuotkham, string.Empty);
                txtpatient_code.Text = _MaLuotkham;
            }
        }
    }
}
