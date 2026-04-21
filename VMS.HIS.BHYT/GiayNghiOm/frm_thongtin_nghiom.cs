using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.BusRule.Class;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.HIS.DAL;
using VNS.HIS.BusRule;

namespace VMS.HIS.BHYT.GiayNghiOm
{
    public partial class frm_thongtin_nghiom : Form
    {
        NghiOm _nghiOm = new NghiOm();
        private DataTable _dtCapPhat;
        private int _nghiomCapphatID = -1;
        KcbLuotkham _objLuotkham = new KcbLuotkham();
        public frm_thongtin_nghiom()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            dtpngaysinh.Value =  dtpNgaycapphat.Value = dtpngaynghi.Value = dtphetngay.Value = globalVariables.SysDate;
            lblMessage.Text = "";
            txtlydohuy._OnSaveAs +=txtlydohuy__OnSaveAs;
            txtlydohuy._OnShowData +=txtlydohuy__OnShowData; 
            txtlydonghiom._OnSaveAs+=txtlydonghiom__OnSaveAs;
            txtlydonghiom._OnShowData +=txtlydonghiom__OnShowData;
            txtdonvilamviec._OnSaveAs +=txtdonvilamviec__OnSaveAs;
            txtdonvilamviec._OnShowData +=txtdonvilamviec__OnShowData;
        }
        void txtdonvilamviec__OnSaveAs()
        {
            if (Utility.DoTrim(txtlydonghiom.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtdonvilamviec.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtdonvilamviec.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtdonvilamviec.myCode;
                txtdonvilamviec.Init();
                txtdonvilamviec.SetCode(oldCode);
                txtdonvilamviec.Focus();
            }
        }

        void txtdonvilamviec__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtdonvilamviec.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtdonvilamviec.myCode;
                txtdonvilamviec.Init();
                txtdonvilamviec.SetCode(oldCode);
                txtdonvilamviec.Focus();
            }
        }
        void txtlydohuy__OnSaveAs()
        {
            if (Utility.DoTrim(txtlydohuy.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtlydohuy.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtlydohuy.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtlydohuy.myCode;
                txtlydohuy.Init();
                txtlydohuy.SetCode(oldCode);
                txtlydohuy.Focus();
            }
        }

        void txtlydohuy__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtlydohuy.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtlydohuy.myCode;
                txtlydohuy.Init();
                txtlydohuy.SetCode(oldCode);
                txtlydohuy.Focus();
            }
        }
        void txtlydonghiom__OnSaveAs()
        {
            if (Utility.DoTrim(txtlydonghiom.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtlydonghiom.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txtlydonghiom.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtlydonghiom.myCode;
                txtlydonghiom.Init();
                txtlydonghiom.SetCode(oldCode);
                txtlydonghiom.Focus();
            }
        }

        void txtlydonghiom__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtlydonghiom.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtlydonghiom.myCode;
                txtlydonghiom.Init();
                txtlydonghiom.SetCode(oldCode);
                txtlydonghiom.Focus();
            }
        }
        private void LoadNghiOmInfo()
        {
            try
            {
                if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_SUDUNG_CAPPHAT_SONGHIOM", "0", false) != "1") return;
                Utility.ResetMessageError(errorProvider1);
                if (globalVariables.UserName == null)
                    return;
                _dtCapPhat = _nghiOm.LayNghiomCapPhat(globalVariables.IsAdmin ? "ADMIN" : globalVariables.UserName);
                if (_dtCapPhat.Rows.Count <= 0)
                {
                    pNghiom.Enabled = false;
                    Utility.SetMsgError(errorProvider1, pNghiom, "Đã xử dụng hết số nghỉ ốm được cấp ");
                }
                grdNghiomCapPhat.DataSource = _dtCapPhat;
                grdNghiomCapPhat.AutoSizeColumns();
                var nghiomLog = new Select().From(NghiomLog.Schema).Where(NghiomLog.Columns.IdNhanvien).IsEqualTo(globalVariables.gv_intIDNhanvien).OrderDesc(NghiomLog.Columns.IdNghiomLog)
                        .And(NghiomLog.Columns.TrangThai).IsEqualTo(0)
                        .ExecuteSingle<NghiomLog>();
                if (nghiomLog != null)
                {
                    Utility.GotoNewRowJanus(grdNghiomCapPhat, NghiomLog.Columns.IdCapphat,Utility.sDbnull(nghiomLog.IdCapphat));
                }
                else
                {
                    grdNghiomCapPhat.MoveFirst();
                }
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
        }
        //private void txtdonvilamviec__OnSaveAs()
        //{
        //    if (Utility.DoTrim(txtdonvilamviec.Text) == "") return;
        //    var dmucDchung = new DMUC_DCHUNG(txtdonvilamviec.LOAI_DANHMUC);
        //    dmucDchung.SetStatus(true, txtdonvilamviec.Text);
        //    dmucDchung.ShowDialog();
        //    if (!dmucDchung.m_blnCancel)
        //    {
        //        string oldCode = txtdonvilamviec.myCode;
        //        txtdonvilamviec.Init();
        //        txtdonvilamviec.SetCode(oldCode);
        //        txtdonvilamviec.Focus();
        //    }
        //}
        private void GetDanhmucDungChung()
        {
            txtdonvilamviec.Init();
            txtlydonghiom.Init();
        }
        private void frm_thongtin_nghiom_Load(object sender, EventArgs e)
        {
            try
            {
                GetDanhmucDungChung();
                LaydanhsachbacsiChidinh();
                LoadNghiOmInfo();
                txtMaluotkham.Focus();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
          
        }

        private void cmdLoadnghiom_Click(object sender, EventArgs e)
        {
            LoadNghiOmInfo();
        }
        private void LoadMauNghiomTheoCoSo(int status)
        {
            try
            {
                string mahoadon = string.Empty;
                string kihieu = string.Empty;
                string maQuyen = string.Empty;
                string serie = string.Empty;
                int nghiOmMauID = Utility.Int32Dbnull(grdNghiomCapPhat.GetValue(NghiomMau.Columns.IdMau));
                string error = string.Empty;
                NghiomMau objNghiomMau = NghiomMau.FetchByID(nghiOmMauID);
                if (objNghiomMau != null)
                {


                    var sp1 = SPs.SinhSysNghiomMau(nghiOmMauID, objNghiomMau.MauNghiom, objNghiomMau.KiHieu, objNghiomMau.MaQuyen, "BV01", 1);
                    DataTable histemp = sp1.GetDataSet().Tables[0];
                    if (histemp.Rows.Count > 0)
                    {
                        mahoadon = Utility.sDbnull(histemp.Rows[0][SysNghiomMau.Columns.MauNghiom]);
                        serie = Utility.sDbnull(histemp.Rows[0][SysNghiomMau.Columns.SerieHientai]);
                        kihieu = Utility.sDbnull(histemp.Rows[0][SysNghiomMau.Columns.KiHieu]);
                        maQuyen = Utility.sDbnull(histemp.Rows[0][SysNghiomMau.Columns.MaQuyen]);

                    }

                }
                txtMaunghiom.Text = mahoadon;
                txtSerie.Text = serie;
                txtKiHieu.Text = kihieu;
                txtSerieDau.Text = Utility.sDbnull(grdNghiomCapPhat.CurrentRow.Cells[NghiomCapphat.Columns.SerieDau].Value, "");
                txtSerieCuoi.Text = Utility.sDbnull(grdNghiomCapPhat.CurrentRow.Cells[NghiomCapphat.Columns.SerieCuoi].Value, "");
                int sSerie = Utility.Int32Dbnull(serie);
                txtSerie.Text = Utility.sDbnull(sSerie <= 0 ? Utility.Int32Dbnull(grdNghiomCapPhat.CurrentRow.Cells[NghiomCapphat.Columns.SerieDau].Value, 0) : sSerie);
                txtSerie.MaxLength = Utility.DoTrim(txtSerieCuoi.Text).Length;
                txtSerie.Text = txtSerie.Text.PadLeft(Utility.sDbnull(grdNghiomCapPhat.CurrentRow.Cells[NghiomCapphat.Columns.SerieDau].Value).Length, '0');
                txtMaQuyen.Text = maQuyen;
                _nghiomCapphatID = Utility.Int32Dbnull(grdNghiomCapPhat.CurrentRow.Cells[NghiomCapphat.Columns.IdCapphat].Value, 0);
            }
            catch (Exception ex)
            {

                Utility.ShowMsg(ex.Message);
            }

        }
        private void grdNghiomCapPhat_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_SUDUNG_CAPPHAT_SONGHIOM", "0", false) != "1") return;
                if (grdNghiomCapPhat.CurrentRow != null)
                {
                    if (grdNghiomCapPhat.CurrentRow.RowType == RowType.Record)
                    {
                        LoadMauNghiomTheoCoSo(1);
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }
          private string Maluotkham { get; set; }

        private void txtMaLanKham_LostFocus(object sender, EventArgs eventArgs)
        {
            try
            {
                Maluotkham = Utility.sDbnull(txtMaluotkham.Text.Trim());
                if (!string.IsNullOrEmpty(Maluotkham) && txtMaluotkham.Text.Length < 8)
                {
                    Maluotkham = Utility.GetYY(globalVariables.SysDate) +
                                 Utility.FormatNumberToString(Utility.Int32Dbnull(txtMaluotkham.Text, 0), "000000");
                    txtMaluotkham.Text = Maluotkham;
                }
            }
            catch (Exception)
            {
                // throw;
            }
        }
        private void LoadThongTin(string maLk)
        {
            ClearControl();
            lblMessage.Text = "";
            txtidnghiomlog.Text = @"-1";
            DataTable dt = SPs.KcbGetthongtinNgaykham(Utility.sDbnull(maLk)).GetDataSet().Tables[0];
            if (dt.Rows.Count > 0)
            {
                txtidbenhnhan.Text = Utility.sDbnull(dt.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan], "-1");
                txttenbenhnhan.Text = Utility.sDbnull(dt.Rows[0][KcbDanhsachBenhnhan.Columns.TenBenhnhan], "");
                dtpngaysinh.Value = Convert.ToDateTime(dt.Rows[0][KcbDanhsachBenhnhan.Columns.NgaySinh]);
                txtdiachi.Text = Utility.sDbnull(dt.Rows[0][KcbDanhsachBenhnhan.Columns.DiaChi], "");
                txtkhoaphong.Text = Utility.sDbnull(dt.Rows[0]["ten_khoaphong"], "");
                txttuoi.Text = Utility.sDbnull(dt.Rows[0]["tuoi"], "");
                txtmathebhyt.Text = Utility.sDbnull(dt.Rows[0][KcbLuotkham.Columns.MatheBhyt], "") + @"-"
                                    + Utility.sDbnull(dt.Rows[0][KcbLuotkham.Columns.NoiDongtrusoKcbbd], "")
                                    + Utility.sDbnull(dt.Rows[0][KcbLuotkham.Columns.MaKcbbd], "");

                txtgioitinh.Text = Utility.sDbnull(dt.Rows[0][KcbDanhsachBenhnhan.Columns.IdGioitinh]) == "0"
                    ? "Nam"
                    : "Nữ";
                txtchandoan.Text = Utility.sDbnull(dt.Rows[0]["chan_doan"], "");
                _objLuotkham =
                   SPs.KcbGetthongtinLuotkham(maLk, Utility.Int64Dbnull(txtidbenhnhan.Text))
                       .ExecuteTypedList<KcbLuotkham>()
                       .FirstOrDefault();
                if (_objLuotkham != null)
                {
                    DataTable dtthongtin = SPs.NghiomLogsGetthongtin(_objLuotkham.MaLuotkham, Utility.Int64Dbnull(_objLuotkham.IdBenhnhan)).GetDataSet().Tables[0];
                    if (dtthongtin.Rows.Count > 0)
                    {
                        DataRow[] row = dtthongtin.Select("trang_thai = 0 ");
                        if (row.Any())
                        {
                            using (DataTable _dtthongtin = row.CopyToDataTable())
                            {
                                txtidnghiomlog.Text = Utility.sDbnull(_dtthongtin.Rows[0][NghiomLog.Columns.IdNghiomLog], "-1");
                                txtdonvilamviec.Text = Utility.sDbnull(_dtthongtin.Rows[0][NghiomLog.Columns.DonviLamviec], "");
                                txtBacsi.SetId(Utility.Int16Dbnull(_dtthongtin.Rows[0][NghiomLog.Columns.BacsyKhambenh], -1));
                                txtchandoan.Text = Utility.sDbnull(_dtthongtin.Rows[0][NghiomLog.Columns.ChandoanPpdt], "");
                                dtpngaynghi.Value = Convert.ToDateTime(_dtthongtin.Rows[0][NghiomLog.Columns.NghiTungay]);
                                dtphetngay.Value = Convert.ToDateTime(_dtthongtin.Rows[0][NghiomLog.Columns.NghiDenngay]);
                                txtsongaynghi.Text = Utility.sDbnull(_dtthongtin.Rows[0][NghiomLog.Columns.NghiSongay], "0");
                                txthotencha.Text = Utility.sDbnull(_dtthongtin.Rows[0][NghiomLog.Columns.HotenCha], "");
                                txthotenme.Text = Utility.sDbnull(_dtthongtin.Rows[0][NghiomLog.Columns.HotenMe], "");
                                txtlydonghiom.Text = Utility.sDbnull(_dtthongtin.Rows[0][NghiomLog.Columns.GhiChu], "");
                                txtmathebhyt.Text = Utility.sDbnull(_dtthongtin.Rows[0][NghiomLog.Columns.MatheBhyt], "");
                                Utility.SetMsg(lblMessage, string.Format(
                                        "Người bệnh được cấp chứng nhận nghỉ việc được hưởng bảo hiểm xã hội với thông tin sau: " +
                                        "(Mẫu nghỉ ốm: {0} - Mã  quyển: {1} - Kí hiệu: {2} - Số seri: {3} (In lần thứ: {4} bởi tài khoản {5} ",
                                        _dtthongtin.Rows[0][NghiomLog.Columns.MauNghiom],
                                        _dtthongtin.Rows[0][NghiomLog.Columns.MaQuyen],
                                        _dtthongtin.Rows[0][NghiomLog.Columns.KiHieu],
                                        _dtthongtin.Rows[0][NghiomLog.Columns.Serie], 
                                        _dtthongtin.Rows[0][NghiomLog.Columns.LanIn], 
                                        _dtthongtin.Rows[0][NghiomLog.Columns.NguoiIn]), false);
                            }
                            cmdChuyen.Enabled = false || globalVariables.IsAdmin;
                        }
                        else
                        {
                            txtidnghiomlog.Text = Utility.sDbnull(dtthongtin.Rows[0][NghiomLog.Columns.IdNghiomLog], "-1");
                            txtdonvilamviec.Text = Utility.sDbnull(dtthongtin.Rows[0][NghiomLog.Columns.DonviLamviec], "");
                            txtBacsi.SetId(Utility.Int16Dbnull(dtthongtin.Rows[0][NghiomLog.Columns.BacsyKhambenh], -1));
                            txtchandoan.Text = Utility.sDbnull(dtthongtin.Rows[0][NghiomLog.Columns.ChandoanPpdt], "");
                            dtpngaynghi.Value = Convert.ToDateTime(dtthongtin.Rows[0][NghiomLog.Columns.NghiTungay]);
                            dtphetngay.Value = Convert.ToDateTime(dtthongtin.Rows[0][NghiomLog.Columns.NghiDenngay]);
                            txtsongaynghi.Text = Utility.sDbnull(dtthongtin.Rows[0][NghiomLog.Columns.NghiSongay], "0");
                            txthotencha.Text = Utility.sDbnull(dtthongtin.Rows[0][NghiomLog.Columns.HotenCha], "");
                            txthotenme.Text = Utility.sDbnull(dtthongtin.Rows[0][NghiomLog.Columns.HotenMe], "");
                            txtlydonghiom.Text = Utility.sDbnull(dtthongtin.Rows[0][NghiomLog.Columns.GhiChu], "");
                            txtlydohuy.Text = Utility.sDbnull(dtthongtin.Rows[0][NghiomLog.Columns.MaLydo], "");
                            Utility.SetMsg(lblMessage, string.Format(
                                         "Người bệnh được cấp chứng nhận nghỉ việc được hưởng bảo hiểm xã hội với thông tin sau: (Mẫu nghỉ ốm: {0} - Mã  quyển: {1} " +
                                         "- Kí hiệu: {2} - Số seri: {3}- Nhưng đã được hủy bởi tài khoản: {4} - Lý do hủy: {5} ",
                                         dtthongtin.Rows[0][NghiomLog.Columns.MauNghiom],
                                         dtthongtin.Rows[0][NghiomLog.Columns.MaQuyen],
                                         dtthongtin.Rows[0][NghiomLog.Columns.KiHieu],
                                         dtthongtin.Rows[0][NghiomLog.Columns.Serie],
                                         dtthongtin.Rows[0][NghiomLog.Columns.NguoiHuy],
                                         dtthongtin.Rows[0][NghiomLog.Columns.MaLydo]), true);
                           
                        }
                    }
                }
                else
                {
                    Utility.ShowMsg("Không tồn tại bệnh nhân");
                }
                txtdonvilamviec.Focus();

            }
            else
            {
                Utility.ShowMsg("Không tồn tại bệnh nhân");
            }
            ModifyCommand();
        }
        private void LaydanhsachbacsiChidinh()
        {
            try
            {
                //   m_dtDoctorAssign = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, 0);
                txtBacsi.Init(globalVariables.gv_dtDmucNhanvien,
                              new List<string>
                                  {
                                      DmucNhanvien.Columns.IdNhanvien,
                                      DmucNhanvien.Columns.MaNhanvien,
                                      DmucNhanvien.Columns.TenNhanvien
                                  });
                if (globalVariables.gv_intIDNhanvien <= 0)
                {
                    txtBacsi.SetId(-1);
                }
                else
                {
                    txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
                }
                //if (globalVariables.IsAdmin)
                //{
                //    txtBacsi.Enabled = true;
                //}
                //else
                //{
                //    txtBacsi.Enabled = false;
                //}
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi: " + ex.Message);
            }
        }
        
        private NghiomLog CreateNghiomLog()
        {
            SqlQuery sqlQuery =
                new Select().From(NghiomLog.Schema)
                    .Where(NghiomLog.Columns.IdNghiomLog)
                    .IsEqualTo(Utility.Int64Dbnull(txtidnghiomlog.Text, -1))
                    .And(NghiomLog.Columns.TrangThai)
                    .IsEqualTo(0);
            NghiomLog objNghiomLog = new NghiomLog();
            if (sqlQuery.GetRecordCount() <= 0)
            {
                objNghiomLog.IsNew = true;
                objNghiomLog.IdNghiomLog = -1;
                objNghiomLog.NgayTao = globalVariables.SysDate;
                objNghiomLog.NguoiTao = globalVariables.UserName;
                objNghiomLog.IpMaytao = globalVariables.gv_strIPAddress;
                objNghiomLog.IdCapphat = Utility.Int64Dbnull(grdNghiomCapPhat.CurrentRow.Cells[NghiomCapphat.Columns.IdCapphat].Value);
                objNghiomLog.MauNghiom = Utility.sDbnull(txtMaunghiom.Text);
                objNghiomLog.KiHieu = Utility.sDbnull(txtKiHieu.Text);
                objNghiomLog.MaQuyen = Utility.sDbnull(txtMaQuyen.Text);
                objNghiomLog.Serie = Utility.sDbnull(txtSerie.Text);
            }
            else
            {
                NghiomLog obj = sqlQuery.ExecuteSingle<NghiomLog>();
                objNghiomLog.IsNew = false;
                objNghiomLog.MarkOld();
                objNghiomLog.IdNghiomLog = Utility.Int64Dbnull(obj.IdNghiomLog, -1);
                objNghiomLog.NguoiSua = globalVariables.UserName;
                objNghiomLog.NgaySua = globalVariables.SysDate;
                objNghiomLog.IpMaysua = globalVariables.gv_strIPAddress;
                objNghiomLog.IdCapphat = Utility.Int64Dbnull(obj.IdCapphat);
                objNghiomLog.MauNghiom = Utility.sDbnull(obj.MauNghiom);
                objNghiomLog.KiHieu = Utility.sDbnull(obj.KiHieu);
                objNghiomLog.MaQuyen = Utility.sDbnull(obj.MaQuyen);
                objNghiomLog.Serie = Utility.sDbnull(obj.Serie);
            }
            objNghiomLog.IdBenhnhan = Utility.Int64Dbnull(_objLuotkham.IdBenhnhan, -1); 
            objNghiomLog.MaLuotkham = Utility.sDbnull(_objLuotkham.MaLuotkham);
            objNghiomLog.DonviLamviec = Utility.sDbnull(txtdonvilamviec.Text);
            objNghiomLog.ChandoanPpdt = Utility.sDbnull(txtchandoan.Text);
            objNghiomLog.NghiTungay = dtpngaynghi.Value;
            objNghiomLog.NghiDenngay = dtphetngay.Value;
            objNghiomLog.NghiSongay = Utility.DecimaltoDbnull(txtsongaynghi.Text);
            objNghiomLog.HotenCha = Utility.sDbnull(txthotencha.Text);
            objNghiomLog.HotenMe = Utility.sDbnull(txthotenme.Text);
            objNghiomLog.IdNhanvien = Utility.Int16Dbnull(globalVariables.gv_intIDNhanvien);
            objNghiomLog.BacsyKhambenh = Utility.Int16Dbnull(txtBacsi.MyID);
            objNghiomLog.TrangThai = 0;
            objNghiomLog.MaLydo = "";
            objNghiomLog.GhiChu = Utility.sDbnull(txtlydonghiom.Text);
            objNghiomLog.NgayCapphat = dtpNgaycapphat.Value;
            objNghiomLog.MasoBhxh = Utility.sDbnull(masobaohiem);
            objNghiomLog.MatheBhyt = Utility.sDbnull(txtmathebhyt.Text);
            return objNghiomLog;
        }
        private void txtMaluotkham_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Maluotkham = Utility.sDbnull(txtMaluotkham.Text.Trim());
                if (!string.IsNullOrEmpty(Maluotkham) && txtMaluotkham.Text.Length < 8)
                {
                    Maluotkham = Utility.AutoFullPatientCode(txtMaluotkham.Text);
                    txtMaluotkham.Text = Maluotkham;
                    txtMaluotkham.Select(txtMaluotkham.Text.Length, txtMaluotkham.Text.Length);
                }
                if (!string.IsNullOrEmpty(txtMaluotkham.Text))
                {
                    LoadThongTin(txtMaluotkham.Text.Trim());
                }
            }
           
        }

        private void txtMaluotkham_TextChanged(object sender, EventArgs e)
        {
            Maluotkham = Utility.sDbnull(txtMaluotkham.Text);
        }

        private void cmdgetPatient_Click(object sender, EventArgs e)
        {
            Maluotkham = Utility.sDbnull(txtMaluotkham.Text.Trim());
            if (!string.IsNullOrEmpty(Maluotkham) && txtMaluotkham.Text.Length < 8)
            {
                Maluotkham = Utility.AutoFullPatientCode(txtMaluotkham.Text);
                txtMaluotkham.Text = Maluotkham;
                txtMaluotkham.Select(txtMaluotkham.Text.Length, txtMaluotkham.Text.Length);
            }
            if (!string.IsNullOrEmpty(txtMaluotkham.Text))
            {
                LoadThongTin(txtMaluotkham.Text.Trim());
            }
        }

        private void dtpngaynghi_ValueChanged(object sender, EventArgs e)
        {
            if (dtpngaynghi.Value > dtphetngay.Value)
            {
                Utility.sDbnull("Nghỉ từ ngày không thể lớn hơn hết ngày");
                dtpngaynghi.Value = dtphetngay.Value;
            }
            else
            {
                
                TimeSpan songay = dtphetngay.Value.Date - dtpngaynghi.Value.Date;
                int x = int.Parse(songay.TotalDays.ToString());
                txtsongaynghi.Text = (x + 1).ToString();

            }
        }
        private void dtphetngay_ValueChanged(object sender, EventArgs e)
        {
            if ( dtphetngay.Value < dtpngaynghi.Value)
            {
                Utility.sDbnull("Nghỉ từ ngày không thể lớn hơn hết ngày");
                dtphetngay.Value = dtpngaynghi.Value;
            }
            else
            {

                TimeSpan songay = dtphetngay.Value.Date - dtpngaynghi.Value.Date;
                int x = int.Parse(songay.TotalDays.ToString());
                txtsongaynghi.Text = (x +1).ToString();

            }
        }

        private bool IsvalidData()
        {
            if (grdNghiomCapPhat.RowCount <= 0)
            {
                Utility.ShowMsg("Bạn cần khai báo mẫu quyển nghỉ ốm trước khi sử dụng tính năng cấp giấy nghỉ ốm cho người bệnh này");
                return false;
            }
            if (string.IsNullOrEmpty(txtMaunghiom.Text))
            {
                Utility.ShowMsg("Mẫu số nghỉ ốm không được để trống");
                txtMaunghiom.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtMaQuyen.Text))
            {
                Utility.ShowMsg("Mã quyển không được để trống");
                txtMaQuyen.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtKiHieu.Text))
            {
                Utility.ShowMsg("Ký hiệu nghỉ ốm không được để trống");
                txtKiHieu.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtSerie.Text))
            {
                Utility.ShowMsg("Số serie không được để trống");
                txtSerie.Focus();
                return false;
            }

            QueryCommand cmd = NghiomLog.CreateQuery().BuildCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandSql = "SELECT * FROM nghiom_capphat lhm " +
                             "WHERE lhm.mau_nghiom = '" + Utility.DoTrim(txtMaunghiom.Text) + "' AND lhm.MA_QUYEN = '" +
                             Utility.DoTrim(txtMaQuyen.Text) + "' AND lhm.KI_HIEU ='" + Utility.DoTrim(txtKiHieu.Text) +
                             "' " +
                             "AND (CONVERT(INT,lhm.SERIE_DAU) <= CONVERT(INT,'" + Utility.DoTrim(txtSerie.Text) + "') " +
                             "AND CONVERT(INT, lhm.SERIE_CUOI) >= CONVERT(INT,'" + Utility.DoTrim(txtSerie.Text) + "'))";
            DataTable temp = DataService.GetDataSet(cmd).Tables[0];
            if (temp.Rows.Count <= 0)
            {
                Utility.ShowMsg("Không tồn tại số serie trong dải serie của lần cấp phát đang chọn. Mời bạn kiểm tra lại");
                return false;
            }
            NghiomLog nghiomLog = new Select().From(NghiomLog.Schema)
             .Where(NghiomLog.Columns.MauNghiom).IsEqualTo(Utility.DoTrim(txtMaunghiom.Text))
             .And(NghiomLog.Columns.KiHieu).IsEqualTo(Utility.DoTrim(txtKiHieu.Text))
             .And(NghiomLog.Columns.MaQuyen).IsEqualTo(Utility.DoTrim(txtMaQuyen.Text))
             .And(NghiomLog.Columns.Serie).IsEqualTo(Utility.DoTrim(txtSerie.Text))
             .ExecuteSingle<NghiomLog>();
            if (nghiomLog != null)
            {
                LoadNghiOmInfo();
            }
            return true;
        }
        string masobaohiem = "";
        private void cmdChuyen_Click(object sender, EventArgs e)
        {
            _objLuotkham =
                 SPs.KcbGetthongtinLuotkham(txtMaluotkham.Text, Utility.Int64Dbnull(txtidbenhnhan.Text))
                     .ExecuteTypedList<KcbLuotkham>()
                     .FirstOrDefault();
            if (_objLuotkham != null)
            {
                
                if (txtmathebhyt.Text.Length < 21)
                {
                    Utility.ShowMsg("Mã thẻ chưa chính xác!","Cảnh báo",  MessageBoxIcon.Warning);  
                    return;

                }
                if (txtmathebhyt.Text.Length == 21)
                {
                    List<string> _lsList = txtmathebhyt.Text.Split('-').ToList();
                    if (_lsList.Count >= 2)
                    {
                        masobaohiem = _lsList[0].Substring(_lsList[0].Length - 10, 10);
                    }
                    else
                    {
                        Utility.ShowMsg("Mã thẻ chưa chính xác!", "Cảnh báo", MessageBoxIcon.Warning);
                        return;
                    }
                }
                NghiomLog objNghiom= NghiomLog.FetchByID(Utility.Int64Dbnull(txtidnghiomlog.Text, -1));
                if ((objNghiom != null && objNghiom.TrangThai == 1) || objNghiom == null)
                {
                    if (!IsvalidData()) return;
                    NghiomLog objNghiomLog = CreateNghiomLog();
                    int record = _nghiOm.ThemMoiNghiOmLog(objNghiomLog);
                    if (record > 0)
                    {
                        LoadMauNghiomTheoCoSo(1);
                        txtidnghiomlog.Text = objNghiomLog.IdNghiomLog.ToString();
                        Utility.SetMsg(lblMessage, string.Format(
                             "Người bệnh được cấp chứng nhận nghỉ việc được hưởng bảo hiểm xã hội với thông tin sau: (Mẫu nghỉ ốm: {0} - Mã  quyển: {1} - Kí hiệu: {2} - Số seri: {3} ",
                             objNghiomLog.MauNghiom,
                             objNghiomLog.MaQuyen, objNghiomLog.KiHieu, objNghiomLog.Serie), false);
                        THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                        string.Format("Thêm mớithông tin giấy nghỉ ốm của bệnh nhân {0}- Với số seri: {1}",
                       objNghiomLog.MaLuotkham, objNghiomLog.Serie), action.Insert, "UI");
                    }
                    else
                    {
                        Utility.ShowMsg("Thêm dữ liệu không thành công", "Thông Báo", MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    NghiomLog objNghiomLog = CreateNghiomLog();
                    int record = _nghiOm.CapNhatNghiOmLog(objNghiomLog);
                    if (record > 0)
                    {
                       
                        Utility.SetMsg(lblMessage,string.Format(
                              "Người bệnh được cấp chứng nhận nghỉ việc được hưởng bảo hiểm xã hội với thông tin sau: (Mẫu nghỉ ốm: {0} - Mã  quyển: {1} - Kí hiệu: {2} - Số seri: {3} ",
                              objNghiomLog.MauNghiom,
                              objNghiomLog.MaQuyen, objNghiomLog.KiHieu, objNghiomLog.Serie),false);
                        Utility.ShowMsg("Cập nhật dữ liệu thành công");
                        THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                         string.Format("Cập nhật thông tin giấy nghỉ ốm của bệnh nhân {0}- Với số seri: {1}",
                        objNghiomLog.MaLuotkham, objNghiomLog.Serie), action.Update, "UI");
                    }
                    else
                    {
                        Utility.ShowMsg("Cập nhật dữ liệu không thành công","Thông Báo", MessageBoxIcon.Warning);
                    }

                }
               
            }
            else
            {
                Utility.ShowMsg("Không tồn tại bệnh nhân");
            }
            ModifyCommand();
           
        }

        private void frm_thongtin_nghiom_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) ProcessTabKey(true);
            if(e.Control && e.KeyCode == Keys.S) cmdChuyen.PerformClick();
            if(e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if(e.KeyCode == Keys.F4) cmdPrint.PerformClick();
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void ClearControl()
        {
            foreach (Control ctl in uiGroupBox2.Controls)
            {
                if (ctl is EditBox)
                {
                    ((EditBox)(ctl)).Clear();
                }
            }
            foreach (Control ctl in uiGroupBox4.Controls)
            {
                if (ctl is EditBox)
                {
                    ((EditBox)(ctl)).Clear();
                }
            }
            txtdonvilamviec.Clear();
            txtlydonghiom.Clear();
            txtlydohuy.Clear();
            dtpNgaycapphat.Value = dtphetngay.Value = dtpngaysinh.Value = dtpngaynghi.Value = globalVariables.SysDate;
        }
        private void ModifyCommand()
        {
            if (Utility.Int64Dbnull(txtidnghiomlog.Text, -1) > 0)
            {
                cmdHuy.Enabled = cmdPrint.Enabled = true;
            }
            else
            {
                cmdHuy.Enabled = cmdPrint.Enabled = false;
            }
        }
        private void cmdHuy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtlydohuy.Text))
            {
                Utility.ShowMsg("Lý do hủy không dược để trống");
                txtlydohuy.Focus();
                return;
            }
            SqlQuery sqlQuery =
               new Select().From(NghiomLog.Schema)
                   .Where(NghiomLog.Columns.IdNghiomLog)
                   .IsEqualTo(Utility.Int64Dbnull(txtidnghiomlog.Text, -1))
                   .And(NghiomLog.Columns.TrangThai)
                   .IsEqualTo(0);
            if (sqlQuery.GetRecordCount() <= 0)
            {

                Utility.ShowMsg("Không có dữ liệu để hủy");
                txtlydohuy.Focus();
                return;
            }
            if (Utility.Int64Dbnull(txtidnghiomlog.Text,-1) <=0)
            {
                Utility.ShowMsg("Không có dữ liệu để hủy");
                txtlydohuy.Focus();
                return;
            }
            if (
                Utility.AcceptQuestion(
                    string.Format(
                        "Bạn có chắc chắn muốn hủy giấy nghỉ ốm của người bệnh {0}. Chú ý: Số seria không thể sử dụng lại!",
                        txttenbenhnhan.Text.Trim()), "Cảnh báo", true)) ;
            {
                NghiomLog objNghiomLog = sqlQuery.ExecuteSingle<NghiomLog>();
                if (objNghiomLog != null)
                {
                    new Update(NghiomLog.Schema).Set(NghiomLog.Columns.TrangThai)
                  .EqualTo(1)
                  .Set(NghiomLog.Columns.MaLydo)
                  .EqualTo(txtlydohuy.Text.Trim())
                  .Set(NghiomLog.Columns.NguoiHuy)
                  .EqualTo(globalVariables.UserName)
                  .Where(NghiomLog.Columns.IdNghiomLog).IsEqualTo(Utility.Int64Dbnull(txtidnghiomlog.Text))
                  .Execute();

                    Utility.SetMsg(lblMessage, string.Format(
                                        "Người bệnh được cấp chứng nhận nghỉ việc được hưởng bảo hiểm xã hội với thông tin sau: (Mẫu nghỉ ốm: {0} - Mã  quyển: {1} - Kí hiệu: {2} - Số seri: {3}; Nhưng đã được hủy",
                                        objNghiomLog.MauNghiom,
                                        objNghiomLog.MaQuyen,
                                        objNghiomLog.KiHieu,
                                        objNghiomLog.Serie), true);
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                        string.Format("Hủy thông tin giấy nghỉ ốm của bệnh nhân {0}- Với số seri: {1}",
                            objNghiomLog.MaLuotkham, objNghiomLog.Serie), action.Delete, "UI");
                }
              
            }
            ModifyCommand();
        }

        private void cmdPrint_Click(object sender, EventArgs e)
        {
             _objLuotkham =
                 SPs.KcbGetthongtinLuotkham(txtMaluotkham.Text, Utility.Int64Dbnull(txtidbenhnhan.Text))
                     .ExecuteTypedList<KcbLuotkham>()
                     .FirstOrDefault();
            if (_objLuotkham != null)
            {
                DataTable dtTable =
                    SPs.NghiomLaythongtinInphieuchungnhan(_objLuotkham.MaLuotkham, _objLuotkham.IdBenhnhan, globalVariables.UserName).GetDataSet().Tables[0];
                if (dtTable.Rows.Count > 0)
                {
                    _nghiOm.InPhieuChungNhan(dtTable, "GIẤY CHỨNG NHẬN NGHỈ VIỆC HƯỞNG BẢO HIỂM XÃ HỘI");
                    new Update(NghiomLog.Schema)
                        .Set(NghiomLog.Columns.NguoiIn).EqualTo(globalVariables.UserName) 
                        .Set(NghiomLog.Columns.NgayIn).EqualTo(THU_VIEN_CHUNG.GetSysDateTime())
                        .Where(NghiomLog.Columns.IdNghiomLog).IsEqualTo(Utility.Int64Dbnull(txtidnghiomlog.Text)).Execute();
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,string.Format("Người dùng in phiếu nghỉ hưởng BHXH của bệnh nhân: {0}",Maluotkham), action.Select,"UI");
                }
                else
                {
                    Utility.ShowMsg("Không có dữ liệu để in");
                }
            }
        }
    }
}
