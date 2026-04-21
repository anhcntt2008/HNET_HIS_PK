using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using SubSonic;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;  
using VNS.HIS.DAL;

namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
    public partial class ucHIV_AIDS : UserControl
    {
        public int _IdBenhan = -1;
        public int _patientID = -1;
        public string _patientCode = string.Empty;

        public KcbDanhsachBenhnhan objPatientInfo = null;
        public KcbLuotkham objPatientExam = null;

        public KcbBenhanHivAid objBenhAn = null;

        public delegate void reloadData();
        public reloadData _reloadData;
        DataTable _dtPhacDo = new DataTable();

        public ucHIV_AIDS()
        {
            InitializeComponent();
            cmdPrint.Click += cmdPrint_Click;
            cmdHuy.Click += cmdHuy_Click;
            cmdSave.Click += cmdSave_Click;
            cmdExit.Click += cmdExit_Click;
            this.Load += ucHIV_AIDS_Load;
            //dtpngaykdhiv.ValueChanged += (s, e) => { dtpngaykdhiv.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpngaykdhiv.CustomFormat = (dtpngaykdhiv.Value != dtpngaykdhiv.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
            dtpngaykdhiv.ValueChanged += (s, e) => { dtpngaykdhiv.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpngaykdhiv.CustomFormat = (dtpngaykdhiv.Checked && dtpngaykdhiv.Value != dtpngaykdhiv.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
            dtpbddtarv.ValueChanged += (s, e) => { dtpbddtarv.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpbddtarv.CustomFormat = (dtpbddtarv.Checked && dtpbddtarv.Value != dtpbddtarv.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
            dtpngaybddtrilao.ValueChanged += (s, e) => { dtpngaybddtrilao.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpngaybddtrilao.CustomFormat = (dtpngaybddtrilao.Checked && dtpngaybddtrilao.Value != dtpngaybddtrilao.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
            dtpngayktdtrilao.ValueChanged += (s, e) => { dtpngayktdtrilao.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpngayktdtrilao.CustomFormat = (dtpngayktdtrilao.Checked && dtpngayktdtrilao.Value != dtpngayktdtrilao.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
            dtpngayxntlvr.ValueChanged += (s, e) => { dtpngayxntlvr.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpngayxntlvr.CustomFormat = (dtpngayxntlvr.Checked && dtpngayxntlvr.Value != dtpngayxntlvr.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
            dtpngaykqxntlvr.ValueChanged += (s, e) => { dtpngaykqxntlvr.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpngaykqxntlvr.CustomFormat = (dtpngaykqxntlvr.Checked && dtpngaykqxntlvr.Value != dtpngaykqxntlvr.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
            dtpngayxnpcr.ValueChanged += (s, e) => { dtpngayxnpcr.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpngayxnpcr.CustomFormat = (dtpngayxnpcr.Checked && dtpngayxnpcr.Value != dtpngayxnpcr.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
            dtpngaykqxnpcr.ValueChanged += (s, e) => { dtpngaykqxnpcr.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpngaykqxnpcr.CustomFormat = (dtpngaykqxnpcr.Checked && dtpngaykqxnpcr.Value != dtpngaykqxnpcr.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
            dtpngaynhanttmangthai.ValueChanged += (s, e) => { dtpngaynhanttmangthai.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpngaynhanttmangthai.CustomFormat = (dtpngaynhanttmangthai.Checked && dtpngaynhanttmangthai.Value != dtpngaynhanttmangthai.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
            dtpngaybatdaudtctx.ValueChanged += (s, e) => { dtpngaybatdaudtctx.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpngaybatdaudtctx.CustomFormat = (dtpngaybatdaudtctx.Checked && dtpngaybatdaudtctx.Value != dtpngaybatdaudtctx.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
            dtpngaybatdauxutri.ValueChanged += (s, e) => { dtpngaybatdauxutri.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpngaybatdauxutri.CustomFormat = (dtpngaybatdauxutri.Checked && dtpngaybatdauxutri.Value != dtpngaybatdauxutri.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
            dtpngayketthucxutri.ValueChanged += (s, e) => { dtpngayketthucxutri.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom; dtpngayketthucxutri.CustomFormat = (dtpngayketthucxutri.Checked && dtpngayketthucxutri.Value != dtpngayketthucxutri.MinDate) ? "dd/MM/yyyy HH:mm" : "  /  /    "; };
        }
        public void Init()
        {
            txtidbenhan.Text = Utility.sDbnull(_IdBenhan);
            txtpatientid.Text = Utility.sDbnull(_patientID);
            txtpatientcode.Text = Utility.sDbnull(_patientCode);
            dtpngaylapbenhan.Value = DateTime.Now;
            GetDanhmucDungChung();

            LoadThongTin();
        }
        void getSoBenhan(int year)
        {
            KcbBenhanHivAid dtSoBenhan = new Select().From(KcbBenhanHivAid.Schema).Where(KcbBenhanHivAid.Columns.NgaylapBenhan).IsGreaterThanOrEqualTo(new DateTime(year, 01, 01)).OrderDesc(KcbBenhanHivAid.Columns.IdBenhan).ExecuteSingle<KcbBenhanHivAid>();
            if (dtSoBenhan != null)
            {
                int max = Utility.Int32Dbnull(Utility.sDbnull(dtSoBenhan.SoBenhan).Substring(2, 5)) + 1;
                string soba = (year.ToString()).Substring(2, 2) + max.ToString("0000#");
                txtsobenhan.Text = Utility.sDbnull(soba, (year.ToString()).Substring(2, 2) + "00001");
            }
            else
            {
                txtsobenhan.Text = (year.ToString()).Substring(2, 2) + @"00001";
            }
        }
        void LoadThongTin()
        {
           
            if (Utility.Int32Dbnull(_IdBenhan, -1) > 0)
            {
                objBenhAn = KcbBenhanHivAid.FetchByID(Utility.Int32Dbnull(_IdBenhan, -1));
            }
            else
            {
                objBenhAn = new Select().From(KcbBenhanHivAid.Schema)
                                                .Where(KcbBenhanHivAid.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(_patientID))
                                               //And(KcbBenhanHivAid.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(_patientCode))
                                                .ExecuteSingle<KcbBenhanHivAid>();
            }
            if (objBenhAn != null)
            {
                txtidbenhan.Text = Utility.sDbnull(objBenhAn.IdBenhan, "-1");
                txtpatientid.Text = Utility.sDbnull(objBenhAn.IdBenhnhan, "-1");
                txtpatientcode.Text = Utility.sDbnull(objBenhAn.MaLuotkham, string.Empty);
                txtidthe.Text = Utility.sDbnull(objBenhAn.IdThe, "-1");
                txtsobenhan.Text = Utility.sDbnull(objBenhAn.SoBenhan, string.Empty);
                dtpngaylapbenhan.Value = Convert.ToDateTime(objBenhAn.NgaylapBenhan);

                dtpngaykdhiv.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.NgaykdHiv, string.Empty)) ? Convert.ToDateTime(objBenhAn.NgaykdHiv) : dtpngaykdhiv.MinDate;
                dtpbddtarv.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.BddtArv, string.Empty)) ? Convert.ToDateTime(objBenhAn.BddtArv) : dtpbddtarv.MinDate;
                txtmaphacdodieutribd.SetCode(Utility.sDbnull(objBenhAn.MaPhacDoDieuTriBd, string.Empty));
                txtmabacphacdobd.SetCode(Utility.sDbnull(objBenhAn.MaBacPhacDoBd, string.Empty));
                txtmalydodtri.SetCode(Utility.sDbnull(objBenhAn.MaLydoDtri, string.Empty));
                txtloaidtrilao.SetCode(Utility.sDbnull(objBenhAn.LoaiDtriLao, string.Empty));
                txtphacdodtrilao.SetCode(Utility.sDbnull(objBenhAn.PhacdoDtriLao, string.Empty));
                dtpngaybddtrilao.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.NgaybdDtriLao, string.Empty)) ? Convert.ToDateTime(objBenhAn.NgaybdDtriLao) : dtpngaybddtrilao.MinDate;
                dtpngayktdtrilao.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.NgayktDtriLao, string.Empty)) ? Convert.ToDateTime(objBenhAn.NgayktDtriLao) : dtpngayktdtrilao.MinDate;
                txtmalydoxntlvr.SetCode(Utility.sDbnull(objBenhAn.MaLydoXntlVr, string.Empty));
                dtpngayxntlvr.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.NgayXnTlvr, string.Empty)) ? Convert.ToDateTime(objBenhAn.NgayXnTlvr) : dtpngayxntlvr.MinDate;
                txtkqxntlvr.SetCode(Utility.sDbnull(objBenhAn.KqXntlVr, string.Empty));
                dtpngaykqxntlvr.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.NgayKqXnTlvr, string.Empty)) ? Convert.ToDateTime(objBenhAn.NgayKqXnTlvr) : dtpngaykqxntlvr.MinDate;
                txtmaloaibn.SetCode(Utility.sDbnull(objBenhAn.MaLoaiBn, string.Empty));
                txtmatinhtrangdk.SetCode(Utility.sDbnull(objBenhAn.MaTinhTrangDk, string.Empty));
                txtlanxnpcr.SetCode(Utility.sDbnull(objBenhAn.LanXnPcr, string.Empty));
                dtpngayxnpcr.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.NgayXnPcr, string.Empty)) ? Convert.ToDateTime(objBenhAn.NgayXnPcr) : dtpngayxnpcr.MinDate;
                dtpngaykqxnpcr.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.NgayKqXnPcr, string.Empty)) ? Convert.ToDateTime(objBenhAn.NgayKqXnPcr) : dtpngaykqxnpcr.MinDate;
                txtmakqxnpcr.SetCode(Utility.sDbnull(objBenhAn.MaKqXnPcr, string.Empty));
                dtpngaynhanttmangthai.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.NgayNhanTtMangThai, string.Empty)) ? Convert.ToDateTime(objBenhAn.NgayNhanTtMangThai) : dtpngaynhanttmangthai.MinDate;
                dtpngaybatdaudtctx.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.NgayBatDauDtCtx, string.Empty)) ? Convert.ToDateTime(objBenhAn.NgayBatDauDtCtx) : dtpngaybatdaudtctx.MinDate;
                txtmaxutri.SetCode(Utility.sDbnull(objBenhAn.MaXuTri, string.Empty));
                dtpngaybatdauxutri.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.NgayBatDauXuTri, string.Empty)) ? Convert.ToDateTime(objBenhAn.NgayBatDauXuTri) : dtpngaybatdauxutri.MinDate;
                dtpngayketthucxutri.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.NgayKetThucXuTri, string.Empty)) ? Convert.ToDateTime(objBenhAn.NgayKetThucXuTri) : dtpngayketthucxutri.MinDate;
                txtmaphacdodieutri.SetCode(Utility.sDbnull(objBenhAn.MaPhacDoDieuTri, string.Empty));
                txtmabacphacdo.SetCode(Utility.sDbnull(objBenhAn.MaBacPhacDo, string.Empty));
                txtsongaycapthuocarv.Value = Utility.Int32Dbnull(objBenhAn.SoNgayCapThuocArv, 0);

                txtnoilaymauhiv.SetCode(Utility.sDbnull(objBenhAn.NoiLayMauXn, string.Empty));
                txtnoixnkhangdinhhiv.SetCode(Utility.sDbnull(objBenhAn.NoiXnKd, string.Empty));
                txtnoidautienphatarv.SetCode(Utility.sDbnull(objBenhAn.NoiBddtArv, string.Empty));
                txtsangloclao.SetCode(Utility.sDbnull(objBenhAn.SangLocLao, string.Empty));
                txtketquadieutrilao.SetCode(Utility.sDbnull(objBenhAn.KqDtriLao, string.Empty));
                txtgiaidonlamsang.SetCode(Utility.sDbnull(objBenhAn.GiaiDoanLamSang, string.Empty));
                txtnhomdoituong.SetCode(Utility.sDbnull(objBenhAn.NhomDoiTuong, string.Empty));
                dtngaychuyenphacdo.Value = Utility.IsDateTime(Utility.sDbnull(objBenhAn.NgayChuyenPhacDo, string.Empty)) ? Convert.ToDateTime(objBenhAn.NgayChuyenPhacDo) : dtngaychuyenphacdo.MinDate;
                txtlydochuyenphacdo.SetCode(Utility.sDbnull(objBenhAn.LyDoChuyenPhacDo, string.Empty));

            }
            else
            {
                ClearControl();
                getSoBenhan(THU_VIEN_CHUNG.GetSysDateTime().Year);
            }
            ModifyCommand();
        }
        void ClearControl()
        {
            txtidbenhan.Text = "-1";
            txtpatientid.Text = Utility.sDbnull(_patientID, -1);
            txtpatientcode.Text = Utility.sDbnull(_patientCode, string.Empty);
            txtidthe.Text = "-1";
            txtsobenhan.Text = string.Empty;
            dtpngaylapbenhan.Value = DateTime.Now;
            
            dtpngaykdhiv.Value = dtpngaykdhiv.MinDate;
            dtpbddtarv.Value = dtpbddtarv.MinDate;
            txtmaphacdodieutribd.SetCode("-1");
            txtmabacphacdobd.SetCode("-1");
            txtmalydodtri.SetCode("-1");
            txtloaidtrilao.SetCode("-1");
            txtphacdodtrilao.SetCode("-1");
            dtpngaybddtrilao.Value = dtpngaybddtrilao.MinDate;
            dtpngayktdtrilao.Value = dtpngayktdtrilao.MinDate;
            txtmalydoxntlvr.SetCode("-1");
            dtpngayxntlvr.Value = dtpngayxntlvr.MinDate;
            txtkqxntlvr.SetCode("-1");
            dtpngaykqxntlvr.Value = dtpngaykqxntlvr.MinDate;
            txtmaloaibn.SetCode("-1");
            txtmatinhtrangdk.SetCode("-1");
            txtlanxnpcr.SetCode("-1");
            dtpngayxnpcr.Value = dtpngayxnpcr.MinDate;
            dtpngaykqxnpcr.Value = dtpngaykqxnpcr.MinDate;
            txtmakqxnpcr.SetCode("-1");
            dtpngaynhanttmangthai.Value = dtpngaynhanttmangthai.MinDate;
            dtpngaybatdaudtctx.Value = dtpngaybatdaudtctx.MinDate;
            txtmaxutri.SetCode("-1");
            dtpngaybatdauxutri.Value = dtpngaybatdauxutri.MinDate;
            dtpngayketthucxutri.Value = dtpngayketthucxutri.MinDate;
            txtmaphacdodieutri.SetCode("-1");
            txtmabacphacdo.SetCode("-1");
            txtsongaycapthuocarv.Value = 0;


            txtnoilaymauhiv.SetCode("-1");
            txtnoixnkhangdinhhiv.SetCode("-1");
            txtnoidautienphatarv.SetCode("-1");
            txtsangloclao.SetCode("-1");
            txtketquadieutrilao.SetCode("-1");
            txtgiaidonlamsang.SetCode("-1");
            txtnhomdoituong.SetCode("-1");
            txtlydochuyenphacdo.SetCode("-1");
            dtngaychuyenphacdo.Value = dtpngaynhanttmangthai.MinDate;

          
        }
        private void ModifyCommand()
        {
            if (Utility.Int64Dbnull(txtidbenhan.Text, -1) > 0)
            {
                cmdHuy.Enabled = cmdPrint.Enabled = true;
            }
            else
            {
                cmdHuy.Enabled = cmdPrint.Enabled = false;
            }
        }
        private void AutocompleteCoSoKCB()
        {
            
            DataTable m_dtNoiKCBBD = globalVariables.gv_dtDmucNoiKCBBD;
            try
            {
                if (m_dtNoiKCBBD == null) return;
                if (!m_dtNoiKCBBD.Columns.Contains("ShortCut"))
                    m_dtNoiKCBBD.Columns.Add(new DataColumn("ShortCut", typeof(string)));
                txtnoilaymauhiv.Init(m_dtNoiKCBBD, new List<string>() { VDmucNoiKCBBD.Columns.IdKcbbd, VDmucNoiKCBBD.Columns.MotaThem, VDmucNoiKCBBD.Columns.TenKcbbd });
                txtnoixnkhangdinhhiv.Init(m_dtNoiKCBBD, new List<string>() { VDmucNoiKCBBD.Columns.IdKcbbd, VDmucNoiKCBBD.Columns.MotaThem, VDmucNoiKCBBD.Columns.TenKcbbd });
                txtnoidautienphatarv.Init(m_dtNoiKCBBD, new List<string>() { VDmucNoiKCBBD.Columns.IdKcbbd, VDmucNoiKCBBD.Columns.MotaThem, VDmucNoiKCBBD.Columns.TenKcbbd });

            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
        }
        private void GetDanhmucDungChung()
        {
            _dtPhacDo = new Select().From(DmucMaphacdoHiv.Schema).ExecuteDataSet().Tables[0];

            if (_dtPhacDo != null)
            {
                txtmaphacdodieutribd.Init(_dtPhacDo, new List<string>() { DmucMaphacdoHiv.Columns.MaPhacdo, DmucMaphacdoHiv.Columns.MaPhacdo, DmucMaphacdoHiv.Columns.TenPhacdo });
                txtmaphacdodieutri.Init(_dtPhacDo, new List<string>() { DmucMaphacdoHiv.Columns.MaPhacdo, DmucMaphacdoHiv.Columns.MaPhacdo, DmucMaphacdoHiv.Columns.TenPhacdo });
            }
            txtmaphacdodieutribd.SetId(-1);
            txtmaphacdodieutri.SetId(-1);

            //txtmaphacdodieutribd.Init();
            txtmabacphacdobd.Init();
            txtmalydodtri.Init();
            txtloaidtrilao.Init();
            txtphacdodtrilao.Init();
            txtmalydoxntlvr.Init();
            txtkqxntlvr.Init();
            txtmaloaibn.Init();
            txtmatinhtrangdk.Init();
            txtlanxnpcr.Init();
            txtmakqxnpcr.Init();
            txtmaxutri.Init();        
            txtmabacphacdo.Init();
            AutocompleteCoSoKCB();
            txtsangloclao.Init();
            txtketquadieutrilao.Init();
            txtgiaidonlamsang.Init();
            txtnhomdoituong.Init();
            txtlydochuyenphacdo.Init();
        }
        private void cmdPrint_Click(object sender, EventArgs e)
        {
            //if (Utility.Int32Dbnull(txtidbenhan.Text, -1) <= 0)
            //{
            //    Utility.ShowMsg("Thông tin Chăm sóc và Điều trị chưa lưu vào CSDL. Không thể thực hiện thao tác này");
            //    return;
            //}
            //DataTable _dtReport = SPs.SpPhieuChamSocDieuTriHiv(Utility.Int32Dbnull(txtidbenhan.Text, -1)).GetDataSet().Tables[0];
            //if (_dtReport.Rows.Count <= 0)
            //{
            //    Utility.ShowMsg("Không có dữ liệu để in");
            //    return;
            //}

            //DateTime ngayin = THU_VIEN_CHUNG.GetSysDateTime();

            //Utility.UpdateLogotoDatatable(ref _dtReport);
            //THU_VIEN_CHUNG.CreateXML(_dtReport, "dsPhieuChamSocDieuTriHiv.XML");
            //string tieude = "";
            //string reportcode = "PHIEUCHAMSOC_DIEUTRI_HIV";
            //ReportDocument crpt = new ReportDocument();
            //string path = Utility.sDbnull(Utility.GetReport(reportcode, ref tieude, ref ));
            //tieude = Utility.sDbnull(Utility.TieuDeBaoCao(reportcode));
            //if (File.Exists(path))
            //{
            //    crpt.Load(path);
            //}
            //else
            //{
            //    Utility.ShowMsg(string.Format("Không tìm thấy File {0}", path), "Thông báo không tìm thấy File", MessageBoxIcon.Warning);
            //    return;
            //}
            //var objForm = new frmPrintPreview(tieude, crpt, true, _dtReport.Rows.Count > 0);
            //try
            //{
            //    objForm.crptTrinhKyName = Path.GetFileName(path);
            //    crpt.SetDataSource(_dtReport);
            //    objForm.crptTrinhKyName = Path.GetFileName(path);
            //    if (SystemReports.IsThamKemTheo(reportcode))
            //    {
            //        SystemReports.LoadThamSoBaoCao(reportcode, crpt, ngayin, _dtReport);
            //    }
            //    else
            //    {
            //        crpt.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
            //        crpt.SetParameterValue("BranchName", globalVariables.Branch_Name);
            //        crpt.SetParameterValue("Address", globalVariables.Branch_Address);
            //        crpt.SetParameterValue("Phone", globalVariables.Branch_Phone);
            //        crpt.SetParameterValue("CurrentDate", Utility.FormatDateTimeWithThanhPho(ngayin));
            //        crpt.SetParameterValue("sTitleReport", tieude);
            //        crpt.SetParameterValue("BottomCondition", THU_VIEN_CHUNG.BottomCondition());

            //    }
            //    objForm.crptViewer.ReportSource = crpt;
            //    objForm.ShowDialog();
            //}
            //catch (Exception ex)
            //{
            //    Utility.ShowMsg(ex.ToString());
            //}
            //finally
            //{
            //    Utility.FreeMemory(crpt);
            //}
        }

        private void cmdHuy_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.Int32Dbnull(txtidbenhan.Text, -1) <= 0)
                {
                    Utility.ShowMsg("Thông tin Chăm sóc và Điều trị chưa lưu vào CSDL. Không thể thực hiện thao tác này");
                    return;
                }
                if (Utility.AcceptQuestion("Bạn chắc chắn muốn xóa thông tin Chăm sóc và Điều trị chưa lưu vào CSDL?") == false) return;
                int record = new Delete().From(KcbBenhanHivAid.Schema).Where(KcbBenhanHivAid.Columns.IdBenhan).IsEqualTo(Utility.Int32Dbnull(txtidbenhan.Text, -1)).Execute();
                if (record > 0)
                {
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Xóa thông tin Chăm sóc và điều trị HIV/AIDS của người bệnh {0} số bệnh án {1} ngày lập phiếu {2}",
                                                                                    txtpatientcode.Text, txtsobenhan.Text, dtpngaylapbenhan.Value), action.Delete);
                    _IdBenhan = -1;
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
            if(txtloaidtrilao.myCode != "0")
            {
                if (string.IsNullOrEmpty(txtphacdodtrilao.Text))
                {
                    Utility.ShowMsg("Loại điều trị lao đang chọn khác 0, cần phải nhập thông tin phác đồ");
                    txtsobenhan.Focus();
                    return false;
                }
                if ((dtpngaybddtrilao.Value != dtpngaybddtrilao.MinDate))
                {
                    Utility.ShowMsg("Loại điều trị lao đang chọn khác 0, cần phải ngày bắt đầu điều trị lao");
                    txtsobenhan.Focus();
                    return false;
                }
                if ((dtpngayktdtrilao.Value != dtpngayktdtrilao.MinDate))
                {
                    Utility.ShowMsg("Loại điều trị lao đang chọn khác 0, cần phải ngày kết thúc bắt đầu điều trị lao");
                    txtsobenhan.Focus();
                    return false;
                }
            }
           


            if (string.IsNullOrEmpty(txtsobenhan.Text))
            {
                Utility.ShowMsg("Số khám không được để trống");
                txtsobenhan.Focus();
                return false;
            }
            if (!Utility.IsDateTime(dtpngaylapbenhan.Text))
            {
                Utility.ShowMsg("Ngày khám không đúng định dạng");
                dtpngaylapbenhan.Focus();
                return false;
            }
            if (Utility.Int32Dbnull(txtidbenhan.Text, -1) <= 0)
            {
                var query = new Select().From(KcbBenhanHivAid.Schema)
                                        .Where(KcbBenhanHivAid.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(txtpatientid.Text, -1))
                                        .And(KcbBenhanHivAid.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(txtpatientcode.Text, string.Empty));
                if (query.GetRecordCount() > 0)
                {
                    KcbBenhanHivAid _obj = query.ExecuteSingle<KcbBenhanHivAid>();
                    Utility.ShowMsg(string.Format("Bệnh nhân {0} đã được lập Phiếu chăm sóc và điều trị HIV/AIDS lúc {1} bởi {2}, đề nghị lấy lại dữ liệu."
                                                , _obj.MaLuotkham, _obj.NgayTao, _obj.NguoiTao));
                    return false;
                }

                query = new Select().From(KcbBenhanHivAid.Schema)
                                        .Where(KcbBenhanHivAid.Columns.SoBenhan).IsEqualTo(Utility.sDbnull(txtsobenhan.Text, string.Empty)); ;
                if (query.GetRecordCount() > 0)
                {
                    KcbBenhanHivAid _obj = query.ExecuteSingle<KcbBenhanHivAid>();
                    Utility.ShowMsg(string.Format("Số bệnh án {0} đã được sử dụng cho người bệnh {3} lúc {1} bởi {2}, đề nghị kiểm tra lại dữ liệu."
                                                , _obj.SoBenhan, _obj.NgayTao, _obj.NguoiTao, _obj.MaLuotkham));
                    return false;
                }
            }
            return true;
        }
        void CreatePhieu()
        {
            SqlQuery sqlQuery = new Select().From(KcbBenhanHivAid.Schema).Where(KcbBenhanHivAid.Columns.IdBenhan).IsEqualTo(Utility.Int64Dbnull(txtidbenhan.Text, -1));
            if (sqlQuery.GetRecordCount() <= 0)
            {
                objBenhAn = new KcbBenhanHivAid();
                objBenhAn.IsNew = true;
                objBenhAn.IdBenhan = -1;
                objBenhAn.DaGui = 0;
                objBenhAn.NgayTao = globalVariables.SysDate;
                objBenhAn.NguoiTao = globalVariables.UserName;
                objBenhAn.IpMayTao = globalVariables.gv_strIPAddress;
            }
            else
            {
                KcbBenhanHivAid obj = sqlQuery.ExecuteSingle<KcbBenhanHivAid>();
                objBenhAn.IsNew = false;
                objBenhAn.MarkOld();
                objBenhAn.NguoiSua = globalVariables.UserName;
                objBenhAn.NgaySua = globalVariables.SysDate;
                objBenhAn.IpMaySua = globalVariables.gv_strIPAddress;
            }

            objBenhAn.IdBenhnhan = Utility.Int32Dbnull(txtpatientid.Text, -1);
            objBenhAn.MaLuotkham = Utility.sDbnull(txtpatientcode.Text, string.Empty);
            objBenhAn.IdThe = Utility.Int32Dbnull(txtidthe.Text, -1);
            objBenhAn.SoBenhan = Utility.sDbnull(txtsobenhan.Text, string.Empty);
            objBenhAn.NgaylapBenhan = dtpngaylapbenhan.Value;

            if (dtpngaykdhiv.Value != dtpngaykdhiv.MinDate)
                objBenhAn.NgaykdHiv = dtpngaykdhiv.Value;
            if (dtpbddtarv.Value != dtpbddtarv.MinDate)
                objBenhAn.BddtArv = dtpbddtarv.Value;
            objBenhAn.MaPhacDoDieuTriBd = Utility.sDbnull(txtmaphacdodieutribd.MyID, string.Empty);
            objBenhAn.MaBacPhacDoBd = txtmabacphacdobd.myCode != "-1" && !string.IsNullOrEmpty(txtmabacphacdobd.myCode) ? Utility.Int32Dbnull(txtmabacphacdobd.myCode) : 0;
            objBenhAn.MaLydoDtri = txtmalydodtri.myCode != "-1" && !string.IsNullOrEmpty(txtmalydodtri.myCode) ? Utility.Int32Dbnull(txtmalydodtri.myCode) : 0;
            objBenhAn.LoaiDtriLao = txtloaidtrilao.myCode != "-1" && !string.IsNullOrEmpty(txtloaidtrilao.myCode) ? Utility.Int32Dbnull(txtloaidtrilao.myCode) : 0;
            objBenhAn.PhacdoDtriLao = txtphacdodtrilao.myCode != "-1" && !string.IsNullOrEmpty(txtphacdodtrilao.myCode) ? Utility.Int32Dbnull(txtphacdodtrilao.myCode) : 0;

            if (dtpngaybddtrilao.Value != dtpngaybddtrilao.MinDate)
                objBenhAn.NgaybdDtriLao = dtpngaybddtrilao.Value;
            if (dtpngayktdtrilao.Value != dtpngayktdtrilao.MinDate)
                objBenhAn.NgayktDtriLao = dtpngayktdtrilao.Value;

            objBenhAn.MaLydoXntlVr = txtmalydoxntlvr.myCode != "-1" && !string.IsNullOrEmpty(txtmalydoxntlvr.myCode) ? Utility.Int32Dbnull(txtmalydoxntlvr.myCode) : 0;
            if (dtpngayxntlvr.Value != dtpngayxntlvr.MinDate)
                objBenhAn.NgayXnTlvr = dtpngayxntlvr.Value;

            objBenhAn.KqXntlVr = txtkqxntlvr.myCode != "-1" && !string.IsNullOrEmpty(txtkqxntlvr.myCode) ? Utility.Int32Dbnull(txtkqxntlvr.myCode) : 0;
            if (dtpngaykqxntlvr.Value != dtpngaykqxntlvr.MinDate)
                objBenhAn.NgayKqXnTlvr = dtpngaykqxntlvr.Value;

            objBenhAn.MaLoaiBn = txtmaloaibn.myCode != "-1" && !string.IsNullOrEmpty(txtmaloaibn.myCode) ? Utility.Int32Dbnull(txtmaloaibn.myCode) : 0;
            objBenhAn.MaTinhTrangDk = Utility.sDbnull(txtmatinhtrangdk.myCode, string.Empty);

            objBenhAn.LanXnPcr = txtlanxnpcr.myCode != "-1" && !string.IsNullOrEmpty(txtlanxnpcr.myCode) ? Utility.Int32Dbnull(txtlanxnpcr.myCode) : 0;
            if (dtpngayxnpcr.Value != dtpngayxnpcr.MinDate)
                objBenhAn.NgayXnPcr = dtpngayxnpcr.Value;
            if (dtpngaykqxnpcr.Value != dtpngaykqxnpcr.MinDate)
                objBenhAn.NgayKqXnPcr = dtpngaykqxnpcr.Value;

            objBenhAn.MaKqXnPcr = txtmakqxnpcr.myCode != "-1" && !string.IsNullOrEmpty(txtmakqxnpcr.myCode) ? Utility.Int32Dbnull(txtmakqxnpcr.myCode) : 0;
            if (dtpngaynhanttmangthai.Value != dtpngaynhanttmangthai.MinDate)
                objBenhAn.NgayNhanTtMangThai = dtpngaynhanttmangthai.Value;
            if (dtpngaybatdaudtctx.Value != dtpngaybatdaudtctx.MinDate)
                objBenhAn.NgayBatDauDtCtx = dtpngaybatdaudtctx.Value;

            objBenhAn.MaXuTri = txtmaxutri.myCode != "-1" && !string.IsNullOrEmpty(txtmaxutri.myCode) ? Utility.Int32Dbnull(txtmaxutri.myCode) : 0;
            if (dtpngaybatdauxutri.Value != dtpngaybatdauxutri.MinDate)
                objBenhAn.NgayBatDauXuTri = dtpngaybatdauxutri.Value;
            if (dtpngayketthucxutri.Value != dtpngayketthucxutri.MinDate)
                objBenhAn.NgayKetThucXuTri = dtpngayketthucxutri.Value;

            objBenhAn.MaPhacDoDieuTri = Utility.sDbnull(txtmaphacdodieutri.MyID, string.Empty);
            objBenhAn.MaBacPhacDo = txtmabacphacdo.myCode != "-1" && !string.IsNullOrEmpty(txtmabacphacdo.myCode) ? Utility.Int32Dbnull(txtmabacphacdo.myCode) : 0;
            objBenhAn.SoNgayCapThuocArv = Utility.Int32Dbnull(txtsongaycapthuocarv.Value, 0);
            objBenhAn.NoiLayMauXn = Utility.sDbnull(txtnoilaymauhiv.MyCode, string.Empty);
            objBenhAn.NoiXnKd = Utility.sDbnull(txtnoixnkhangdinhhiv.MyCode, string.Empty);
            objBenhAn.NoiBddtArv = Utility.sDbnull(txtnoidautienphatarv.MyCode, string.Empty);
            objBenhAn.SangLocLao = Utility.DecimaltoDbnull(txtsangloclao.MyCode, string.Empty);
            objBenhAn.KqDtriLao = Utility.DecimaltoDbnull(txtketquadieutrilao.MyCode, string.Empty);
            objBenhAn.GiaiDoanLamSang = Utility.DecimaltoDbnull(txtgiaidonlamsang.MyCode, string.Empty);
            objBenhAn.NhomDoiTuong = Utility.DecimaltoDbnull(txtnhomdoituong.MyCode, string.Empty);
            if (dtngaychuyenphacdo.Value != dtngaychuyenphacdo.MinDate)
                objBenhAn.NgayChuyenPhacDo = dtngaychuyenphacdo.Value;
            objBenhAn.LyDoChuyenPhacDo = Utility.DecimaltoDbnull(txtlydochuyenphacdo.MyCode, string.Empty);
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsvalidData() == false) return;
                objPatientExam = KcbLuotkham.FetchByID(_patientCode);
                if (objPatientExam != null)
                {
                    CreatePhieu();
                    objBenhAn.Save();
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Cập nhật thông tin Chăm sóc và điều trị HIV/AIDS của người bệnh {0} số bệnh án {1} ngày khám {2}",
                                                                                            txtpatientcode.Text, txtsobenhan.Text, dtpngaylapbenhan.Value));

                    _IdBenhan = objBenhAn.IdBenhan;
                    txtidbenhan.Text = Utility.sDbnull(_IdBenhan, "-1");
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

        private void ucHIV_AIDS_Load(object sender, EventArgs e)
        {
            //chkKhamLai.Checked = true;
        }

        #region txtmaphacdodieutribd
        private void txtmaphacdodieutribd__OnSelectionChanged()
        {
            //if (Utility.sDbnull(txtmaphacdodieutribd.MyID, string.Empty) == "KHAC")
            //    txtmabacphacdobd.Enabled = true;
            //else
            //    txtmabacphacdobd.Enabled = false;
        }

        private void txtmaphacdodieutribd_TextChanged(object sender, EventArgs e)
        {
            //if (Utility.sDbnull(txtmaphacdodieutribd.MyID, string.Empty) == "KHAC")
            //    txtmabacphacdobd.Enabled = true;
            //else
            //    txtmabacphacdobd.Enabled = false;
        }
        #endregion

        #region txtmabacphacdobd
        private void txtmabacphacdobd__OnSaveAs()
        {
            if (Utility.DoTrim(txtmabacphacdobd.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmabacphacdobd.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtmabacphacdobd.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmabacphacdobd.myCode;
                txtmabacphacdobd.Init();
                txtmabacphacdobd.SetCode(oldCode);
                txtmabacphacdobd.Focus();
            }
        }

        private void txtmabacphacdobd__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmabacphacdobd.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmabacphacdobd.myCode;
                txtmabacphacdobd.Init();
                txtmabacphacdobd.SetCode(oldCode);
                txtmabacphacdobd.Focus();
            }
        }
        #endregion

        #region txtmalydodtri
        private void txtmalydodtri__OnSaveAs()
        {
            if (Utility.DoTrim(txtmalydodtri.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmalydodtri.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtmalydodtri.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmalydodtri.myCode;
                txtmalydodtri.Init();
                txtmalydodtri.SetCode(oldCode);
                txtmalydodtri.Focus();
            }
        }

        private void txtmalydodtri__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmalydodtri.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmalydodtri.myCode;
                txtmalydodtri.Init();
                txtmalydodtri.SetCode(oldCode);
                txtmalydodtri.Focus();
            }
        }
        #endregion

        #region txtloaidtrilao
        private void txtloaidtrilao__OnSaveAs()
        {
            if (Utility.DoTrim(txtloaidtrilao.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtloaidtrilao.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtloaidtrilao.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtloaidtrilao.myCode;
                txtloaidtrilao.Init();
                txtloaidtrilao.SetCode(oldCode);
                txtloaidtrilao.Focus();
            }
        }

        private void txtloaidtrilao__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtloaidtrilao.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtloaidtrilao.myCode;
                txtloaidtrilao.Init();
                txtloaidtrilao.SetCode(oldCode);
                txtloaidtrilao.Focus();
            }
        }

        private void txtloaidtrilao_TextChanged(object sender, EventArgs e)
        {
            if (Utility.sDbnull(txtloaidtrilao.myCode, string.Empty) == "1")
                txtphacdodtrilao.LOAI_DANHMUC = "ARV_PD_DTRI_LAO_TIEMAN";
            else
                txtphacdodtrilao.LOAI_DANHMUC = "ARV_PHACDO_DTRI_LAO_HIV";
            txtphacdodtrilao.Init();
        }
        #endregion

        #region txtphacdodtrilao
        private void txtphacdodtrilao__OnSaveAs()
        {
            if (Utility.DoTrim(txtphacdodtrilao.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtphacdodtrilao.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtphacdodtrilao.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtphacdodtrilao.myCode;
                txtphacdodtrilao.Init();
                txtphacdodtrilao.SetCode(oldCode);
                txtphacdodtrilao.Focus();
            }
        }

        private void txtphacdodtrilao__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtphacdodtrilao.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtphacdodtrilao.myCode;
                txtphacdodtrilao.Init();
                txtphacdodtrilao.SetCode(oldCode);
                txtphacdodtrilao.Focus();
            }
        }
        #endregion

        #region txtmalydoxntlvr
        private void txtmalydoxntlvr__OnSaveAs()
        {
            if (Utility.DoTrim(txtmalydoxntlvr.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmalydoxntlvr.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtmalydoxntlvr.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmalydoxntlvr.myCode;
                txtmalydoxntlvr.Init();
                txtmalydoxntlvr.SetCode(oldCode);
                txtmalydoxntlvr.Focus();
            }
        }

        private void txtmalydoxntlvr__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmalydoxntlvr.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmalydoxntlvr.myCode;
                txtmalydoxntlvr.Init();
                txtmalydoxntlvr.SetCode(oldCode);
                txtmalydoxntlvr.Focus();
            }
        }
        #endregion

        #region txtkqxntlvr
        private void txtkqxntlvr__OnSaveAs()
        {
            if (Utility.DoTrim(txtkqxntlvr.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtkqxntlvr.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtkqxntlvr.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtkqxntlvr.myCode;
                txtkqxntlvr.Init();
                txtkqxntlvr.SetCode(oldCode);
                txtkqxntlvr.Focus();
            }
        }

        private void txtkqxntlvr__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtkqxntlvr.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtkqxntlvr.myCode;
                txtkqxntlvr.Init();
                txtkqxntlvr.SetCode(oldCode);
                txtkqxntlvr.Focus();
            }
        }
        #endregion

        #region txtmaloaibn
        private void txtmaloaibn__OnSaveAs()
        {
            if (Utility.DoTrim(txtmaloaibn.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmaloaibn.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtmaloaibn.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmaloaibn.myCode;
                txtmaloaibn.Init();
                txtmaloaibn.SetCode(oldCode);
                txtmaloaibn.Focus();
            }
        }

        private void txtmaloaibn__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmaloaibn.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmaloaibn.myCode;
                txtmaloaibn.Init();
                txtmaloaibn.SetCode(oldCode);
                txtmaloaibn.Focus();
            }
        }
        #endregion

        #region txtmatinhtrangdk
        private void txtmatinhtrangdenkham__OnSaveAs()
        {
            if (Utility.DoTrim(txtmatinhtrangdk.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmatinhtrangdk.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtmatinhtrangdk.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmatinhtrangdk.myCode;
                txtmatinhtrangdk.Init();
                txtmatinhtrangdk.SetCode(oldCode);
                txtmatinhtrangdk.Focus();
            }
        }

        private void txtmatinhtrangdenkham__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmatinhtrangdk.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmatinhtrangdk.myCode;
                txtmatinhtrangdk.Init();
                txtmatinhtrangdk.SetCode(oldCode);
                txtmatinhtrangdk.Focus();
            }
        }
        #endregion

        #region txtlanxnpcr
        private void txtlanxnpcr__OnSaveAs()
        {
            if (Utility.DoTrim(txtlanxnpcr.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtlanxnpcr.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtlanxnpcr.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtlanxnpcr.myCode;
                txtlanxnpcr.Init();
                txtlanxnpcr.SetCode(oldCode);
                txtlanxnpcr.Focus();
            }
        }

        private void txtlanxnpcr__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtlanxnpcr.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtlanxnpcr.myCode;
                txtlanxnpcr.Init();
                txtlanxnpcr.SetCode(oldCode);
                txtlanxnpcr.Focus();
            }
        }
        #endregion

        #region txtmakqxnpcr
        private void txtmakqxnpcr__OnSaveAs()
        {
            if (Utility.DoTrim(txtmakqxnpcr.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmakqxnpcr.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtmakqxnpcr.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmakqxnpcr.myCode;
                txtmakqxnpcr.Init();
                txtmakqxnpcr.SetCode(oldCode);
                txtmakqxnpcr.Focus();
            }
        }

        private void txtmakqxnpcr__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmakqxnpcr.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmakqxnpcr.myCode;
                txtmakqxnpcr.Init();
                txtmakqxnpcr.SetCode(oldCode);
                txtmakqxnpcr.Focus();
            }
        }
        #endregion

        #region txtmaxutri
        private void txtmaxutri__OnSaveAs()
        {
            if (Utility.DoTrim(txtmaxutri.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmaxutri.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtmaxutri.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmaxutri.myCode;
                txtmaxutri.Init();
                txtmaxutri.SetCode(oldCode);
                txtmaxutri.Focus();
            }
        }

        private void txtmaxutri__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmaxutri.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmaxutri.myCode;
                txtmaxutri.Init();
                txtmaxutri.SetCode(oldCode);
                txtmaxutri.Focus();
            }
        }
        #endregion

        #region txtmaphacdodieutri
        private void txtmaphacdodieutri_TextChanged(object sender, EventArgs e)
        {
            if (Utility.sDbnull(txtmaphacdodieutri.MyID, string.Empty) == "KHAC")
                txtmabacphacdo.Enabled = true;
            else
                txtmabacphacdo.Enabled = false;
        }

        private void txtmaphacdodieutri__OnSelectionChanged()
        {
            if (Utility.sDbnull(txtmaphacdodieutri.MyID, string.Empty) == "KHAC")
                txtmabacphacdo.Enabled = true;
            else
                txtmabacphacdo.Enabled = false;
        }
        #endregion

        #region txtmabacphacdo
        private void txtmabacphacdo__OnSaveAs()
        {
            if (Utility.DoTrim(txtmabacphacdo.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmabacphacdo.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtmabacphacdo.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmabacphacdo.myCode;
                txtmabacphacdo.Init();
                txtmabacphacdo.SetCode(oldCode);
                txtmabacphacdo.Focus();
            }
        }

        private void txtmabacphacdo__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtmabacphacdo.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtmabacphacdo.myCode;
                txtmabacphacdo.Init();
                txtmabacphacdo.SetCode(oldCode);
                txtmabacphacdo.Focus();
            }
        }
        #endregion
        #region txtsangloclao
        private void txtsangloclao__OnSaveAs()
        {
            if (Utility.DoTrim(txtsangloclao.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtsangloclao.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtsangloclao.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtsangloclao.myCode;
                txtsangloclao.Init();
                txtsangloclao.SetCode(oldCode);
                txtsangloclao.Focus();
            }
        }

        private void txtsangloclao__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtsangloclao.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtsangloclao.myCode;
                txtsangloclao.Init();
                txtsangloclao.SetCode(oldCode);
                txtsangloclao.Focus();
            }
        }
        #endregion
        #region txtketquadieutrilao
        private void txtketquadieutrilao__OnSaveAs()
        {
            if (Utility.DoTrim(txtketquadieutrilao.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtketquadieutrilao.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtketquadieutrilao.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtketquadieutrilao.myCode;
                txtketquadieutrilao.Init();
                txtketquadieutrilao.SetCode(oldCode);
                txtketquadieutrilao.Focus();
            }
        }

        private void txtketquadieutrilao__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtketquadieutrilao.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtketquadieutrilao.myCode;
                txtketquadieutrilao.Init();
                txtketquadieutrilao.SetCode(oldCode);
                txtketquadieutrilao.Focus();
            }
        }
        #endregion
        #region txtgiaidonlamsang
        private void txtgiaidonlamsang__OnSaveAs()
        {
            if (Utility.DoTrim(txtgiaidonlamsang.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtgiaidonlamsang.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtgiaidonlamsang.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtgiaidonlamsang.myCode;
                txtgiaidonlamsang.Init();
                txtgiaidonlamsang.SetCode(oldCode);
                txtgiaidonlamsang.Focus();
            }
        }

        private void txtgiaidonlamsang__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtgiaidonlamsang.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtgiaidonlamsang.myCode;
                txtgiaidonlamsang.Init();
                txtgiaidonlamsang.SetCode(oldCode);
                txtgiaidonlamsang.Focus();
            }
        }
        #endregion
        #region txtnhomdoituong
        private void txtnhomdoituong__OnSaveAs()
        {
            if (Utility.DoTrim(txtnhomdoituong.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtnhomdoituong.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtnhomdoituong.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtnhomdoituong.myCode;
                txtnhomdoituong.Init();
                txtnhomdoituong.SetCode(oldCode);
                txtnhomdoituong.Focus();
            }
        }

        private void txtnhomdoituong__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtnhomdoituong.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtnhomdoituong.myCode;
                txtnhomdoituong.Init();
                txtnhomdoituong.SetCode(oldCode);
                txtnhomdoituong.Focus();
            }
        }
        #endregion

        #region txtlydochuyenphacdo
        private void txtlydochuyenphacdo__OnSaveAs()
        {
            if (Utility.DoTrim(txtlydochuyenphacdo.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtlydochuyenphacdo.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtlydochuyenphacdo.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtlydochuyenphacdo.myCode;
                txtlydochuyenphacdo.Init();
                txtlydochuyenphacdo.SetCode(oldCode);
                txtlydochuyenphacdo.Focus();
            }
        }

        private void txtlydochuyenphacdo__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtlydochuyenphacdo.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtlydochuyenphacdo.myCode;
                txtlydochuyenphacdo.Init();
                txtlydochuyenphacdo.SetCode(oldCode);
                txtlydochuyenphacdo.Focus();
            }
        }
        #endregion
        private void CalendarCombo_TodayButtonClick(object sender, EventArgs e)
        {
            ((Janus.Windows.CalendarCombo.CalendarCombo)sender).Value = new System.DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
        }

        private void autoCompleteTextbox_Danhmucchung3_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmdSave_Click_1(object sender, EventArgs e)
        {

        }

        private void txtnoilaymauhiv_TextChanged(object sender, EventArgs e)
        {
            
         
        }

        private void grpThongTin_Enter(object sender, EventArgs e)
        {

        }
    }
}
