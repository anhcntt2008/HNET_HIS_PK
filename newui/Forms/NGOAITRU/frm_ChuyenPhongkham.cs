using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.Classess;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
    public partial class frm_ChuyenPhongkham : Form
    {
        private readonly KCB_THAMKHAM _KCB_THAMKHAM = new KCB_THAMKHAM();
        private readonly KCB_DANGKY _kcbDangky = new KCB_DANGKY();
        private bool AutoLoad;
        public string MA_DTUONG = "DV";
        public DmucDichvukcb _DmucDichvukcb = null;
        private DmucDoituongkcb _objDoituongKcb;
        private KcbLuotkham _objLuotkham = new KcbLuotkham();
        public decimal dongia = -1;
        private DataTable m_ExamTypeRelationList;
        private DataTable m_PhongKham;
        public bool m_blnCancel = true;
        private DataTable m_dtDangkyPhongkham = new DataTable();
        private DataTable m_kieuKham;
        public KcbDangkyKcb objDangkyKcb_Cu = null;
        private string kieukham = "ALL";
        public frm_ChuyenPhongkham()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            InitEvents();
        }
        public frm_ChuyenPhongkham(string sthamso)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            List<string> listKieukham = sthamso.Split(';').ToList();
            foreach (var row in listKieukham)
            {
                kieukham = kieukham + "," + row.Split('-')[1];
            }
            InitEvents();
        }
        private void InitEvents()
        {
            //this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_KCB_DANGKY_FormClosing);
            Load += frm_ChuyenPhongkham_Load;
            KeyDown += frm_ChuyenPhongkham_KeyDown;
            txtLoaikham._OnShowData += txtLoaikham__OnShowData;
            txtKieuKham._OnSelectionChanged += txtKieuKham__OnSelectionChanged;
            txtPhongkham._OnSelectionChanged += txtPhongkham__OnSelectionChanged;
            txtPhongkham._OnEnterMe += txtPhongkham__OnEnterMe;
            txtKieuKham._OnEnterMe += txtKieuKham__OnEnterMe;
            //cmdChuyen.Click += cmdChuyen_Click;
            cmdClose.Click += cmdClose_Click;
            txtLydo._OnShowData += txtLydo__OnShowData;
            txtLydo._OnSaveAs += txtLydo__OnSaveAs;
            txtLoaikham._OnSelectionChanged +=txtLoaikham__OnSelectionChanged;
            txtLoaikham._OnEnterMe +=txtLoaikham__OnEnterMe;
        }

        private void txtLydo__OnSaveAs()
        {
            if (Utility.DoTrim(txtLydo.Text) == "") return;
            var _DMUC_DCHUNG = new DMUC_DCHUNG(txtLydo.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtLydo.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtLydo.myCode;
                txtLydo.Init();
                txtLydo.SetCode(oldCode);
                txtLydo.Focus();
            }
        }

        private void txtLydo__OnShowData()
        {
            var _DMUC_DCHUNG = new DMUC_DCHUNG(txtLydo.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtLydo.myCode;
                txtLydo.Init();
                txtLydo.SetCode(oldCode);
                txtLydo.Focus();
            }
        }

        private bool IsvalidDoiPhong()
        {
            SqlQuery sqlQuery = new Select().From(KcbDonthuoc.Schema)
                .Where(KcbDonthuoc.Columns.IdKham).IsEqualTo(objDangkyKcb_Cu.IdKham);
            if (sqlQuery.GetRecordCount() > 0 && raddoikham.Checked)
            {
                Utility.ShowMsg("Bác sĩ đã kê đơn thuốc cho lần khám này nên không thể đổi phòng. Đề nghị hủy đơn thuốc trước khi đổi phòng khám", "");
                return false;
            }
            sqlQuery = new Select().From(KcbChidinhcl.Schema)
                .Where(KcbChidinhcl.Columns.IdKham).IsEqualTo(objDangkyKcb_Cu.IdKham);
            if (sqlQuery.GetRecordCount() > 0 && raddoikham.Checked)
            {
                Utility.ShowMsg("Bác sĩ đã chỉ định cận lâm sàng cho lần khám này nên không thể đổi phòng. Đề nghị hủy chỉ định cận lâm sàng trước khi đổi phòng khám", "");
                return false;
            }
            return true;
        }
        private void cmdClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        void txtLoaikham__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtLoaikham.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtLoaikham.myCode;
                txtLoaikham.Init();
                txtLoaikham.SetCode(oldCode);
                txtLoaikham.Focus();
            }
        }
        private void    cmdChuyen_Click(object sender, EventArgs e)
        {
            try
            {
                Utility.SetMsg(lblMsg, "", true);

                if (cboKieuKham.SelectedIndex  < 0)
                {
                    Utility.SetMsg(lblMsg, "Bạn cần chọn phòng khám cần chuyển", true);
                    cboKieuKham.Focus();
                    cboKieuKham.SelectedIndex = -1;
                    return;
                }
                if (Utility.Int32Dbnull(cboKieuKham.Value) == objDangkyKcb_Cu.IdPhongkham)
                {
                    Utility.SetMsg(lblMsg, "Bạn phải chọn phòng khám khác " + txtPhonghientai.Text, true);
                    cboKieuKham.Focus();
                    cboKieuKham.SelectedIndex = -1;
                    return;
                }
                if (Utility.DoTrim(txtLydo.Text) == "")
                {
                    Utility.SetMsg(lblMsg, "Bạn cần nhập lý do chuyển phòng", true);
                    txtLydo.Focus();
                    return;
                }
                if (Utility.DoTrim(txtLoaikham.Text) == "")
                {
                    Utility.SetMsg(lblMsg, "Bạn cần chọn loại bệnh nhân", true);
                    txtLoaikham.Focus();
                    return;
                }
                _objLuotkham.KieuKham = txtLoaikham.MyCode;
                //_DmucDichvukcb.IdPhongkham = Utility.Int16Dbnull(txtPhongkham.MyID, -1);
                if (radChuyenkham.Checked)
                {
                  
                    KcbDangkyKcb objDangkyKcb = TaoDangkyKcb();
                    long idKham = _kcbDangky.AddRegExam(objDangkyKcb, _objLuotkham, false, -1);
                    if (idKham > 0)
                    {
                        lblMsg.Text = @"Chuyển phòng khám thành công";
                        cmdChuyen.Enabled = false;
                        THU_VIEN_CHUNG.Log(Name, globalVariables.UserName,
                            string.Format("  {0} từ phòng khám {1} đến phòng {2}",
                                objDangkyKcb_Cu.MaLuotkham, txtPhonghientai.Text, cboKieuKham.Text), action.Insert, "");
                    }
                }
                else
                {
                    if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THAMKHAM_DOIPHONG_BATCHIDINHVATHUOC", "0", false) == "1")
                    {
                        if (!IsvalidDoiPhong())
                        {
                            return;
                        }
                    }
                    KcbDangkyKcb objDangkyKcb = CapnhatDangKyKcb(objDangkyKcb_Cu.IdKham);
                    if (objDangkyKcb != null)
                    {
                        if (ChuyenPhongkham.DoiPhongkham(objDangkyKcb_Cu.IdKham, Utility.DoTrim(txtLydo.Text), objDichvuKCB, _objLuotkham, objDangkyKcb) == ActionResult.Success)
                        {
                            lblMsg.Text = @"Đổi phòng khám thành công";
                            cmdChuyen.Enabled = false;
                            THU_VIEN_CHUNG.Log(Name, globalVariables.UserName,
                                string.Format("Đổi bệnh nhân {0} từ phòng khám {1} sang phòng {2}",
                                    objDangkyKcb_Cu.MaLuotkham, txtPhonghientai.Text, cboKieuKham.Text), action.Update, "");
                            InMauChuyenKhoa(Utility.sDbnull(objDangkyKcb_Cu.MaLuotkham, ""),
                                Utility.Int64Dbnull(objDangkyKcb_Cu.IdBenhnhan, -1));
                            m_blnCancel = false;
                            Close();
                        }
                    }
                    else
                    {
                        Utility.ShowMsg("Không tồn tại lần khám để đổi phòng khám. \n Mời bạn xem lại");
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi" + ex.Message);
                //throw;
            }
        }

        private void InMauChuyenKhoa(string maLuotkham, long idBenhnhan)
        {
            try
            {
                DataTable _dtInphieu = _KCB_THAMKHAM.InMauPhieuChuyenKhoa(maLuotkham, idBenhnhan).Tables[0];
                THU_VIEN_CHUNG.CreateXML(_dtInphieu, "thamkham_phieukham_chuyenkhoa.xml");
                string reportcode = "";
                if (raddoikham.Checked)
                {
                    reportcode = "PHIEUKHAM_CHUYENKHOA";
                }
                else
                {
                    reportcode = "PHIEUKHAM_BENHPHAM";
                }
                KcbInphieu.INMAU_CHUYENKHAM_CHUYENKHOA(_dtInphieu, "PHIẾU KHÁM CHUYÊN KHOA", reportcode, txtLydo.Text);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        private KcbDangkyKcb TaoDangkyKcb()
        {
            bool b_HasKham = false;
            EnumerableRowCollection<DataRow> query = from phong in m_dtDangkyPhongkham.AsEnumerable().Cast<DataRow>()
                where
                    Utility.Int32Dbnull(phong[KcbDangkyKcb.Columns.IdDichvuKcb],
                        -100) ==
                    Utility.Int32Dbnull(txtPhongkham.MyID, -1)
                select phong;
            if (query.Count() > 0)
            {
                Utility.ShowMsg("Bệnh nhân đã đăng ký dịch vụ khám này. Đề nghị bạn xem lại");
                b_HasKham = true;
            }
            else
            {
                b_HasKham = false;
            }

            if (!b_HasKham)
            {
                var objRegExam = new KcbDangkyKcb();
                DmucDichvukcb objDichvuKcb = DmucDichvukcb.FetchByID(Utility.Int32Dbnull(cboKieuKham.Value));
                _objDoituongKcb =
                    new Select().From(DmucDoituongkcb.Schema)
                        .Where(DmucDoituongkcb.MaDoituongKcbColumn)
                        .IsEqualTo(objDangkyKcb_Cu.MaDoituongkcb)
                        .ExecuteSingle<DmucDoituongkcb>();
                if (objDichvuKcb != null)
                {
                   var objdepartment =
                    new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.IdKhoaphongColumn).IsEqualTo(
                        Utility.Int16Dbnull(objDichvuKcb.IdPhongkham, -1)).ExecuteSingle<DmucKhoaphong>();
               
                    objRegExam.IdDichvuKcb = Utility.Int16Dbnull(objDichvuKcb.IdDichvukcb, -1);
                    objRegExam.IdKieukham = objDichvuKcb.IdKieukham;
                    objRegExam.NhomBaocao = objDichvuKcb.NhomBaocao;
                    objRegExam.DonGia = Utility.DecimaltoDbnull(objDichvuKcb.DonGia, 0);
                    objRegExam.TyleTt = 100;
                    objRegExam.MadoituongGia = objDangkyKcb_Cu.MaDoituongkcb;
                    objRegExam.NguoiTao = globalVariables.UserName;
                    objRegExam.LaPhidichvukemtheo = 0;
                    objRegExam.SttKham = -1;
                    objRegExam.SttKham = THU_VIEN_CHUNG.LaySothutuKCB(Utility.Int32Dbnull(objDichvuKcb.IdPhongkham, -1));
                    objRegExam.IdCha = -1;
                    if (objdepartment != null)
                    {
                        objRegExam.IdKhoakcb = objdepartment.IdKhoaphong;
                        objRegExam.MaPhongStt = objdepartment.MaPhongStt;
                    }
                    if (_objDoituongKcb != null)
                    {
                        objRegExam.IdLoaidoituongkcb = _objDoituongKcb.IdLoaidoituongKcb;
                        objRegExam.MaDoituongkcb = _objDoituongKcb.MaDoituongKcb;
                        objRegExam.IdDoituongkcb = _objDoituongKcb.IdDoituongKcb;
                    }
                    if (Utility.Int16Dbnull(objDichvuKcb.IdPhongkham, -1) > -1)
                        objRegExam.IdPhongkham = Utility.Int16Dbnull(objDichvuKcb.IdPhongkham, -1);
                    else
                        objRegExam.IdPhongkham = Utility.Int16Dbnull(objDichvuKcb.IdPhongkham, -1);

                    objRegExam.PhuThu = _objLuotkham.DungTuyen == 1
                        ? Utility.DecimaltoDbnull(objDichvuKcb.PhuthuDungtuyen)
                        : Utility.DecimaltoDbnull(objDichvuKcb.PhuthuTraituyen);

                    if (!THU_VIEN_CHUNG.IsBaoHiem(objRegExam.IdLoaidoituongkcb))
                        objRegExam.PhuThu = 0;
                    objRegExam.NgayDangky = globalVariables.SysDate;
                    objRegExam.IdBenhnhan = Utility.Int32Dbnull(_objLuotkham.IdBenhnhan, -1);
                    objRegExam.TrangthaiThanhtoan = 0;
                    objRegExam.TrangthaiHuy = 0;
                    objRegExam.Noitru = 0;
                    objRegExam.TrangthaiIn = 0;
                    objRegExam.IpMaytao = globalVariables.gv_strIPAddress;
                    objRegExam.TenMaytao = globalVariables.gv_strComputerName;

                    objRegExam.TuTuc = Utility.ByteDbnull(objDichvuKcb.TuTuc, 0);
                    if (_objLuotkham.DungTuyen == 0 && THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_TRAITUYENNGOAITRU_GIADICHVU", false) == "1")
                        objRegExam.TuTuc = globalVariables.gv_Thongtuyen ? Utility.ByteDbnull(objDichvuKcb.TuTuc, 0) : Utility.ByteDbnull(1);
                    objRegExam.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
                    objRegExam.TenDichvuKcb = Utility.sDbnull(objDichvuKcb.TenDichvukcb);
                    objRegExam.NgayTiepdon = globalVariables.SysDate;
                    objRegExam.MaLuotkham = Utility.sDbnull(objDangkyKcb_Cu.MaLuotkham, "");
                    objRegExam.NguoiChuyen = globalVariables.UserName;
                    objRegExam.NgayChuyen = globalVariables.SysDate;
                    objRegExam.LydoChuyen = Utility.sDbnull(txtLydo.Text);
                    objRegExam.TrangthaiChuyen = 1;
                    //Bỏ đi do sinh lại ở mục business
                    if (THU_VIEN_CHUNG.IsNgoaiGio())
                    {
                        objRegExam.KhamNgoaigio = 1;
                        objRegExam.DonGia = Utility.DecimaltoDbnull(objDichvuKcb.DongiaNgoaigio, 0);
                        objRegExam.PhuThu = _objLuotkham.DungTuyen == 1
                            ? Utility.DecimaltoDbnull(objDichvuKcb.PhuthuNgoaigio, 0)
                            : Utility.DecimaltoDbnull(objDichvuKcb.PhuthuDungtuyen);
                    }
                    else
                    {
                        objRegExam.KhamNgoaigio = 0;
                    }
                }
                else
                {
                    objRegExam = null;
                }
                if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHGIAKHAM_THONGTU37", "0", false) == "1")
                {
                    THU_VIEN_CHUNG.TinhlaiGiaChiphiKcb(m_dtDangkyPhongkham, ref objRegExam);
                }
                return objRegExam;
            }


            return null;
        }
        private KcbDangkyKcb CapnhatDangKyKcb(long idkham)
        {
            bool b_HasKham = false;
            EnumerableRowCollection<DataRow> query = from phong in m_dtDangkyPhongkham.AsEnumerable().Cast<DataRow>()
                                                     where
                                                         Utility.Int32Dbnull(phong[KcbDangkyKcb.Columns.IdDichvuKcb],
                                                             -100) ==
                                                         Utility.Int32Dbnull(txtPhongkham.MyID, -1)
                                                     select phong;
            if (query.Count() > 0)
            {
                Utility.ShowMsg("Bệnh nhân đã đăng ký dịch vụ khám này. Đề nghị bạn xem lại");
                b_HasKham = true;
            }
            else
            {
                b_HasKham = false;
            }

            if (!b_HasKham)
            {
                var objRegExam = KcbDangkyKcb.FetchByID(idkham);

                if (objRegExam != null)
                {
                    if (objRegExam.TrangthaiThanhtoan == 1)
                    {
                        Utility.ShowMsg("Dịch vụ đã được thanh toán nên bạn không thể đổi phòng khám được. ", "Cảnh báo"); 
                        return null;
                    }
                    else
                    {
                        DmucDichvukcb objDichvuKcb = DmucDichvukcb.FetchByID(Utility.Int32Dbnull(cboKieuKham.Value));
                        _objDoituongKcb =
                            new Select().From(DmucDoituongkcb.Schema)
                                .Where(DmucDoituongkcb.MaDoituongKcbColumn)
                                .IsEqualTo(objDangkyKcb_Cu.MaDoituongkcb)
                                .ExecuteSingle<DmucDoituongkcb>();
                        if (objDichvuKcb != null)
                        {
                            var objdepartment =
                             new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.IdKhoaphongColumn).IsEqualTo(
                                 Utility.Int16Dbnull(objDichvuKcb.IdPhongkham, -1)).ExecuteSingle<DmucKhoaphong>();

                            objRegExam.IdDichvuKcb = Utility.Int16Dbnull(objDichvuKcb.IdDichvukcb, -1);
                            objRegExam.IdKieukham = objDichvuKcb.IdKieukham;
                            objRegExam.NhomBaocao = objDichvuKcb.NhomBaocao;
                            objRegExam.DonGia = Utility.DecimaltoDbnull(objDichvuKcb.DonGia, 0);
                            objRegExam.TyleTt = objRegExam.TyleTt;
                            objRegExam.MadoituongGia = objDangkyKcb_Cu.MaDoituongkcb;
                            objRegExam.NguoiTao = globalVariables.UserName;
                            objRegExam.LaPhidichvukemtheo = 0;
                            objRegExam.SttKham = -1;
                            objRegExam.SttKham = THU_VIEN_CHUNG.LaySothutuKCB(Utility.Int32Dbnull(objDichvuKcb.IdPhongkham, -1));
                            objRegExam.IdCha = -1;
                            if (objdepartment != null)
                            {
                                objRegExam.IdKhoakcb = objdepartment.IdKhoaphong;
                                objRegExam.MaPhongStt = objdepartment.MaPhongStt;
                            }
                            if (_objDoituongKcb != null)
                            {
                                objRegExam.IdLoaidoituongkcb = _objDoituongKcb.IdLoaidoituongKcb;
                                objRegExam.MaDoituongkcb = _objDoituongKcb.MaDoituongKcb;
                                objRegExam.IdDoituongkcb = _objDoituongKcb.IdDoituongKcb;
                            }
                            if (Utility.Int16Dbnull(objDichvuKcb.IdPhongkham, -1) > -1)
                                objRegExam.IdPhongkham = Utility.Int16Dbnull(objDichvuKcb.IdPhongkham, -1);
                            else
                                objRegExam.IdPhongkham = Utility.Int16Dbnull(objDichvuKcb.IdPhongkham, -1);

                            objRegExam.PhuThu = _objLuotkham.DungTuyen == 1
                                ? Utility.DecimaltoDbnull(objDichvuKcb.PhuthuDungtuyen)
                                : Utility.DecimaltoDbnull(objDichvuKcb.PhuthuTraituyen);

                            if (!THU_VIEN_CHUNG.IsBaoHiem(objRegExam.IdLoaidoituongkcb))
                                objRegExam.PhuThu = 0;
                            objRegExam.NgayDangky = globalVariables.SysDate;
                            objRegExam.IdBenhnhan = Utility.Int32Dbnull(_objLuotkham.IdBenhnhan, -1);
                            objRegExam.TrangthaiThanhtoan = 0;
                            objRegExam.TrangthaiHuy = 0;
                            objRegExam.IdBacsikham = -1;
                            objRegExam.Noitru = 0;
                            objRegExam.TrangthaiIn = 0;
                            objRegExam.IpMaytao = globalVariables.gv_strIPAddress;
                            objRegExam.TenMaytao = globalVariables.gv_strComputerName;

                            objRegExam.TuTuc = Utility.ByteDbnull(objDichvuKcb.TuTuc, 0);
                            if (_objLuotkham.DungTuyen == 0 && THU_VIEN_CHUNG.Laygiatrithamsohethong("BHYT_TRAITUYENNGOAITRU_GIADICHVU", false) == "1" && THU_VIEN_CHUNG.IsBaoHiem(objRegExam.IdLoaidoituongkcb))
                                objRegExam.TuTuc = 1;
                            objRegExam.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
                            objRegExam.TenDichvuKcb = Utility.sDbnull(objDichvuKcb.TenDichvukcb);
                            objRegExam.NgayTiepdon = globalVariables.SysDate;
                            objRegExam.MaLuotkham = Utility.sDbnull(objDangkyKcb_Cu.MaLuotkham, "");
                            objRegExam.NguoiChuyen = globalVariables.UserName;
                            objRegExam.NgayChuyen = globalVariables.SysDate;
                            objRegExam.LydoChuyen = Utility.sDbnull(txtLydo.Text);
                            objRegExam.TrangthaiChuyen = 1;
                            //Bỏ đi do sinh lại ở mục business
                            if (THU_VIEN_CHUNG.IsNgoaiGio())
                            {
                                objRegExam.KhamNgoaigio = 1;
                                objRegExam.DonGia = Utility.DecimaltoDbnull(objDichvuKcb.DongiaNgoaigio, 0);
                                objRegExam.PhuThu = _objLuotkham.DungTuyen == 1
                                    ? Utility.DecimaltoDbnull(objDichvuKcb.PhuthuNgoaigio, 0)
                                    : Utility.DecimaltoDbnull(objDichvuKcb.PhuthuDungtuyen);
                            }
                            else
                            {
                                objRegExam.KhamNgoaigio = 0;
                            }
                        }
                        else
                        {
                            objRegExam = null;
                        }
                        //if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHGIAKHAM_THONGTU37", "0", false) == "1")
                        //{
                        //    THU_VIEN_CHUNG.TinhlaiGiaChiphiKcb(m_dtDangkyPhongkham, ref objRegExam);
                        //}
                        return objRegExam;
                    }
                  
                }
            }
            return null;
        }
        private void frm_ChuyenPhongkham_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                cmdClose_Click(cmdClose, new EventArgs());
            if (e.KeyCode == Keys.S && e.Control) cmdChuyen.PerformClick();
            if (e.KeyCode == Keys.Enter) SendKeys.Send("{TAB}");
        }

        private DataTable _mDtDanhsachDichvuKcb = new DataTable();
        private void NapKieuKham()
        {
            try
            {
                //_mDtDanhsachDichvuKcb = THU_VIEN_CHUNG.LayDsach_Dvu_KCB(_objLuotkham.MaDoituongKcb,"ALL", -1);
                cboKieuKham.DataSource = null;
                cboKieuKham.DataSource = m_ExamTypeRelationList;
                cboKieuKham.DataMember = DmucDichvukcb.Columns.IdDichvukcb;
                cboKieuKham.ValueMember = DmucDichvukcb.Columns.IdDichvukcb;
                cboKieuKham.DisplayMember = DmucDichvukcb.Columns.TenDichvukcb;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi: "+ ex.Message);
            }
           
        }
        private void frm_ChuyenPhongkham_Load(object sender, EventArgs e)
        {
            try
            {
                txtLoaikham.Init();
                _objLuotkham = KcbLuotkham.FetchByID(objDangkyKcb_Cu.MaLuotkham);
                txtLoaikham.SetCode(Utility.sDbnull(_objLuotkham.KieuKham));
                m_dtDangkyPhongkham = _kcbDangky.LayDsachDvuKCB(objDangkyKcb_Cu.MaLuotkham,
                    Utility.Int64Dbnull(objDangkyKcb_Cu.IdBenhnhan));
                txtLydo.Init();
                //m_dtDanhsachDichvuKCB = THU_VIEN_CHUNG.LayDsach_Dvu_KCB(objecttypeCode, this.Args.Split('-')[1], -1);
                m_ExamTypeRelationList = THU_VIEN_CHUNG.LayDsach_Dvu_KCB(MA_DTUONG, kieukham, dongia);
                NapKieuKham();
                Get_PHONGKHAM(MA_DTUONG);
                Get_KIEUKHAM(MA_DTUONG);
                AutocompleteKieuKham();
                AutocompletePhongKham();
                txtKieuKham.SetId(objDangkyKcb_Cu.IdKieukham);
                txtPhongkham.Focus();
                txtPhongkham.SelectAll();
              
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void txtPhongkham__OnEnterMe()
        {
            AutoLoad = true;
            AutoLoadKieuKham();
        }

        private void txtPhongkham__OnSelectionChanged()
        {
            AutoLoadKieuKham();
        }

        private void txtKieuKham__OnSelectionChanged()
        {
            AutoLoadKieuKham();
        }

        private void txtKieuKham__OnEnterMe()
        {
            AutoLoad = true;
            AutoLoadKieuKham();
        }

        private void AutoLoadKieuKham()
        {
            try
            {
                if (Utility.Int32Dbnull(txtKieuKham.MyID, -1) == -1 || Utility.Int32Dbnull(txtPhongkham.MyID, -1) == -1)
                {
                    _DmucDichvukcb = null;
                    return;
                }
                DataRow[] arrDr =
                    m_ExamTypeRelationList.Select("(ma_doituong_kcb='ALL' OR ma_doituong_kcb='" + MA_DTUONG +"') AND id_kieukham=" +
                                                  txtKieuKham.MyID.ToString().Trim() + " AND  id_phongkham=" +
                                                  txtPhongkham.MyID.ToString().Trim());
                //nếu ko có đích danh phòng thì lấy dịch vụ bất kỳ theo kiểu khám và đối tượng
                if (arrDr.Length <= 0)
                    arrDr =
                        m_ExamTypeRelationList.Select("(ma_doituong_kcb='ALL' OR ma_doituong_kcb='" + MA_DTUONG + "')");
                                                      //" AND id_kieukham=" +
                                                      //txtKieuKham.MyID.ToString().Trim() + " AND id_phongkham=-1 ");
                if (arrDr.Length <= 0)
                {
                    _DmucDichvukcb = null;
                }
                else
                {
                    _DmucDichvukcb =
                        new Select().From(DmucDichvukcb.Schema)
                            .Where(DmucDichvukcb.Columns.IdDichvukcb)
                            .IsEqualTo(arrDr[0][DmucDichvukcb.Columns.IdDichvukcb])
                            .ExecuteSingle<DmucDichvukcb>();
                }
            }
            catch
            {
                _DmucDichvukcb = null;
            }
            finally
            {
                AutoLoad = false;
            }
        }

        private void Get_PHONGKHAM(string MA_DTUONG)
        {
            m_PhongKham = THU_VIEN_CHUNG.Get_PHONGKHAM(MA_DTUONG);
            DataTable _tempt = m_PhongKham.Clone();
            foreach (DataRow dr in m_PhongKham.Rows)
            {
                if (
                    m_ExamTypeRelationList.Select(DmucDichvukcb.Columns.IdPhongkham + "=" +
                                                  Utility.Int32Dbnull(dr[DmucKhoaphong.Columns.IdKhoaphong], -1)).Length >
                    0)
                {
                    _tempt.ImportRow(dr);
                }
            }
            m_PhongKham = _tempt.Copy();
        }

        private void Get_KIEUKHAM(string MA_DTUONG)
        {
            m_kieuKham = THU_VIEN_CHUNG.Get_KIEUKHAM(MA_DTUONG, dongia);
            DataTable _tempt = m_kieuKham.Clone();
            foreach (DataRow dr in m_kieuKham.Rows)
            {
                if (
                    m_ExamTypeRelationList.Select(DmucDichvukcb.Columns.IdKieukham + "=" + Utility.Int32Dbnull(dr[DmucKieukham.Columns.IdKieukham], -1)).Length >
                    0)
                {
                    _tempt.ImportRow(dr);
                }
            }
            m_kieuKham = _tempt.Copy();
        }

        private void AutocompletePhongKham()
        {
            try
            {
                if (m_PhongKham == null) return;
                if (!m_PhongKham.Columns.Contains("ShortCut"))
                    m_PhongKham.Columns.Add(new DataColumn("ShortCut", typeof (string)));
                foreach (DataRow dr in m_PhongKham.Rows)
                {
                    string shortcut = "";
                    string realName = dr[DmucKhoaphong.Columns.TenKhoaphong].ToString().Trim() + " " +
                                      Utility.Bodau(dr[DmucKhoaphong.Columns.TenKhoaphong].ToString().Trim());
                    shortcut = dr[DmucKhoaphong.Columns.MaKhoaphong].ToString().Trim();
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
            }
            catch
            {
            }
            finally
            {
                var source = new List<string>();
                EnumerableRowCollection<string> query = from p in m_PhongKham.AsEnumerable()
                    select
                        p.Field<Int16>(DmucKhoaphong.Columns.IdKhoaphong) + "#" +
                        p.Field<string>(DmucKhoaphong.Columns.MaKhoaphong) + "@" +
                        p.Field<string>(DmucKhoaphong.Columns.TenKhoaphong) + "@" + p.Field<string>("shortcut");
                source = query.ToList();
                txtPhongkham.AutoCompleteList = source;
                txtPhongkham.TextAlign = HorizontalAlignment.Center;
                txtPhongkham.CaseSensitive = false;
                txtPhongkham.MinTypedCharacters = 1;
            }
        }

        private void AutocompleteKieuKham()
        {
            try
            {
                if (m_kieuKham == null) return;
                if (!m_kieuKham.Columns.Contains("ShortCut"))
                    m_kieuKham.Columns.Add(new DataColumn("ShortCut", typeof (string)));
                foreach (DataRow dr in m_kieuKham.Rows)
                {
                    string shortcut = "";
                    string realName = dr[DmucKieukham.Columns.TenKieukham].ToString().Trim() + " " +
                                      Utility.Bodau(dr[DmucKieukham.Columns.TenKieukham].ToString().Trim());
                    shortcut = dr[DmucKieukham.Columns.MaKieukham].ToString().Trim();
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
            }
            catch
            {
            }
            finally
            {
                var source = new List<string>();
                EnumerableRowCollection<string> query = from p in m_kieuKham.AsEnumerable()
                    select
                        p.Field<Int16>(DmucKieukham.Columns.IdKieukham) + "#" +
                        p.Field<string>(DmucKieukham.Columns.MaKieukham) + "@" +
                        p.Field<string>(DmucKieukham.Columns.TenKieukham) + "@" + p.Field<string>("shortcut");
                source = query.ToList();
                txtKieuKham.AutoCompleteList = source;
                txtKieuKham.TextAlign = HorizontalAlignment.Center;
                txtKieuKham.CaseSensitive = false;
                txtKieuKham.MinTypedCharacters = 1;
            }
        }

        private void cmdInPhieukhamchuyenkhoa_Click(object sender, EventArgs e)
        {
            try
            {
                InMauChuyenKhoa(Utility.sDbnull(objDangkyKcb_Cu.MaLuotkham, ""),
                    Utility.Int64Dbnull(objDangkyKcb_Cu.IdBenhnhan, -1));
                m_blnCancel = true;
                Close();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi: " + ex.Message);
            }
        }

        private void txtPhongkham_Leave(object sender, EventArgs e)
        {
            //AutocompletePhongKham();
        }

        public DmucDichvukcb objDichvuKCB;
        private void cboKieuKham_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (AutoLoad || cboKieuKham.SelectedIndex == -1) return;
                int iddichvukcb = Utility.Int32Dbnull(cboKieuKham.Value);
                 objDichvuKCB =
                DmucDichvukcb.FetchByID(Utility.Int32Dbnull(cboKieuKham.Value));
                _objDoituongKcb =
                    new Select().From(DmucDoituongkcb.Schema)
                        .Where(DmucDoituongkcb.MaDoituongKcbColumn)
                        .IsEqualTo(_objLuotkham.MaDoituongKcb)
                        .ExecuteSingle<DmucDoituongkcb>();
                DmucKhoaphong objdepartment =
                    new Select().From(DmucKhoaphong.Schema)
                        .Where(DmucKhoaphong.MaKhoaphongColumn)
                        .IsEqualTo(globalVariables.MA_KHOA_THIEN)
                        .ExecuteSingle<DmucKhoaphong>();
                if (objDichvuKCB != null)
                {
                    txtKieuKham.SetId(objDichvuKCB.IdKieukham);
                    txtIDPkham.Text = Utility.sDbnull(objDichvuKCB.IdPhongkham);
                    cboKieuKham.Text = Utility.sDbnull(objDichvuKCB.TenDichvukcb);
                    //txtPhongkham._Text=
                }
                else
                    txtKieuKham.SetId(-1);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        private void raddoikham_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (raddoikham.Checked)
                {
                    m_ExamTypeRelationList = THU_VIEN_CHUNG.LayDsach_Dvu_KCB(MA_DTUONG, "ALL", -1);
                    NapKieuKham();
                }
                
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void radChuyenkham_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                m_ExamTypeRelationList = THU_VIEN_CHUNG.LayDsach_Dvu_KCB(MA_DTUONG, "ALL",dongia);
                NapKieuKham();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            
        }

        private void txtLoaikham__OnSelectionChanged()
        {
          
        }

        private void txtLoaikham__OnEnterMe()
        {
            try
            {
                DmucChung objDmucChung =
                    new Select().From(DmucChung.Schema)
                        .Where(DmucChung.Columns.Loai)
                        .IsEqualTo(txtLoaikham.LOAI_DANHMUC)
                        .And(DmucChung.Columns.Ma)
                        .IsEqualTo(txtLoaikham.myCode)
                        .ExecuteSingle<DmucChung>();
                //Utility.ShowMsg(objDmucChung.MotaThem);
                if (!string.IsNullOrEmpty(objDmucChung.MotaThem))
                {
                    m_ExamTypeRelationList = THU_VIEN_CHUNG.LayDsach_Dvu_KCB("ALL", objDmucChung.MotaThem, dongia);
                    NapKieuKham();
                    Get_PHONGKHAM(MA_DTUONG);
                    Get_KIEUKHAM(MA_DTUONG);
                    AutocompleteKieuKham();
                    AutocompletePhongKham();
                }

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
    }
}