using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using SubSonic;
using VMS.HIS.Methadone.Classess;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;

namespace VNS.HIS.UI.Forms.NghiepVu
{
    public partial class Frm_KCB_ThemMoiBenhNhan : Form
    {
        public action MEnAction = action.Insert;
        public SysTrace MyTrace;
        public GridEX GrdList;
        public bool MBlnCancel;
        public DataTable MDtPatient = new DataTable();
        public delegate void OnActionSuccess();
        public event OnActionSuccess _OnActionSuccess;
        string _mStrMaluotkham = "";//Lưu giá trị patientcode khi cập nhật để người dùng ko được phép gõ Patient_code lung tung
        DmucDoituongkcb _objDoituongKcb = null;

        private bool _allowTextChanged;

        public Frm_KCB_ThemMoiBenhNhan()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            dtpngaycap.Value =  globalVariables.SysDate;
            dtpNgaydieutri.Value = globalVariables.SysDate;
          
            dtpBOD.TextChanged += dtpBOD_TextChanged;
          
            CauHinhKcb();
        }
           DataTable _dtThanhpho = new DataTable();
          DataTable _dtQuanHuyen = new DataTable();
         DataTable _dtxaphuong = new DataTable();
         DataTable _dtcosodtri = new DataTable();
        DataTable _dtdoituong = new DataTable();
        void InitData()
        {
            try
            {
                // Load đối tượng bệnh nhân. 
                _dtdoituong = globalVariables.gv_dtDoituong;
                txtdoituong.Init(_dtdoituong, new List<string> { DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.MaDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb });
                // Load danh mục cơ sở điều trị 
                _dtcosodtri = globalVariables.gv_dtDmucNoiKCBBD;
                txtcosodieutri.Init(_dtcosodtri, new List<string> { DmucNoiKCBBD.Columns.IdKcbbd, DmucNoiKCBBD.Columns.MotaThem, DmucNoiKCBBD.Columns.TenKcbbd });
                // load thông tin danh mục địa chỉ
                _dtThanhpho = globalVariables.gv_dtDmucDiachinh.Select("loai_diachinh = 0").CopyToDataTable();
                txtthuongtrutinhthanh.Init(_dtThanhpho, new List<string> { VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.TenDiachinh });
                txttamtrutinhthanh.Init(_dtThanhpho, new List<string> { VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.TenDiachinh });
                // load thông tin quận huyện 
                //_dtQuanHuyen = globalVariables.gv_dtDmucDiachinh.Select("loai_diachinh = 1").CopyToDataTable();
                //txtthuongtruquanhuyen.Init(_dtQuanHuyen, new List<string> { VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.TenDiachinh });
                //txttamtruquanhuyen.Init(_dtQuanHuyen, new List<string> { VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.TenDiachinh });
                //// load thông tin xã phường
                //_dtxaphuong = globalVariables.gv_dtDmucDiachinh.Select("loai_diachinh = 2").CopyToDataTable();
                //txtthuongtruxathitran.Init(_dtxaphuong, new List<string> { VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.TenDiachinh });
                //txttamtruxathitran.Init(_dtxaphuong, new List<string> { VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.TenDiachinh });
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ ex.Message);
            }
           
        }

        private void LoadDanhmucchung()
        {
            try
            {
                txtgioitinh.Init();
                txtdantoc.Init();
                txthocvan.Init();
                txthonnhan.Init();
                txtloaigiayto.Init();
                txtnghenghiep.Init();
                txttongiao.Init();
                txtttdieutri.Init();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        MethaLuotdieutri _objLuotDieuTri = null;
        MethaDanhsachBenhnhan objBenhnhan = null;
        private void SinhMaLanKham()
        {
            txtsolandtri.Text = string.Empty;
            if (MEnAction == action.Insert)
            {
                txtsothe.Text = @"Tự sinh";
            }
            txtmadieutri.Text = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM(0);
            _mStrMaluotkham = txtmadieutri.Text;
            //Tạm bỏ
            //LaySoThuTuDoiTuong();
            SqlQuery sqlQuery = new Select(Aggregate.Max(KcbLuotkham.Columns.SolanKham)).From(KcbLuotkham.Schema)
                .Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(txtidbenhnhan.Text, -1));
            var soThuTuKham = sqlQuery.ExecuteScalar<Int32>();
            txtsolandtri.Text = Utility.sDbnull(soThuTuKham + 1);
        }
        private void Frm_KCB_ThemMoiBenhNhan_Load(object sender, EventArgs e)
        {
            _allowTextChanged = false;
            dtpBOD.CustomFormat = PropertyLib._KCBProperties.Nhapngaythangnamsinh ? "dd/MM/yyyy HH:mm" : "yyyy";
            txtTuoi.Enabled = dtpBOD.CustomFormat == @"yyyy";
            lblLoaituoi.Visible = dtpBOD.CustomFormat != @"yyyy";
            dtpBOD_TextChanged(dtpBOD, e);
            InitData();
            LoadDanhmucchung();
            if (MEnAction == action.Insert)//Thêm mới BN
            {
                _objLuotDieuTri = null;
                txtgioitinh.setDefaultValue();
                SinhMaLanKham();
                txthovaten.Select();
            }
            else if (MEnAction == action.Update)//Cập nhật thông tin Bệnh nhân
            {
                LoadThongtinBenhnhan();
                //LaydanhsachdangkyKcb();
                txthovaten.Select();
            }
            else if (MEnAction == action.Add) //Thêm mới lần khám
            {
                _objLuotDieuTri = null;
                string ngayKham = globalVariables.SysDate.ToString("dd/MM/yyyy");
                if (!KiemTraTrangThaiBenhNhan(txtidbenhnhan.Text.Trim(), ref ngayKham))
                    //Nếu đã thanh toán kết thúc xong hết thì thêm lần khám mới
                {
                    SinhMaLanKham();
                    LoadThongtinBenhnhan();
                }
                else //Còn lần khám chưa thanh toán-->Kiểm tra
                {
                    //nếu là ngày hiện tại thì đặt về trạng thái sửa
                    if (ngayKham == "NOREG" || ngayKham == globalVariables.SysDate.ToString("dd/MM/yyyy"))
                    {
                        LoadThongtinBenhnhan();
                        if (ngayKham == "NOREG") //Bn chưa đăng ký phòng khám nào cả. 
                        {
                            if (globalVariables.SysDate.ToString("dd/MM/yyyy") ==  dtpNgaydieutri.Value.ToString("dd/MM/yyyy"))
                            {
                                MEnAction = action.Update;
                            }
                            else//Thêm lần khám cho ngày mới
                            {
                                MEnAction = action.Add;
                                SinhMaLanKham();
                            }
                        }
                    }
                }
            }
            ModifyCommand();
            _allowTextChanged = true;
        }
        private void ModifyCommand()
        {
            cmdcapnhat.Enabled = Utility.DoTrim(txthovaten.Text).Length > 0;
        }
        private bool KiemTraTrangThaiBenhNhan(string patient_ID, ref string NgayKhamGanNhat)
        {
            try
            {
                if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_BOQUATHANHTOAN", "1", false) == "1")
                {
                    return false;
                }
                // DataTable temdt = _KCB_DANGKY.KcbLaythongtinBenhnhan(Utility.Int64Dbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan)));
                DataTable temdt = SPs.KcbLaythongtinBenhnhan(Utility.Int64Dbnull(patient_ID)).GetDataSet().Tables[0];
                if (temdt != null && Utility.ByteDbnull(temdt.Rows[0][MethaLuotdieutri.Columns.TrangthaiDieutri], 0) > 0 && Utility.ByteDbnull(temdt.Rows[0][MethaLuotdieutri.Columns.TrangthaiDieutri], 0) < 5)
                {
                    Utility.ShowMsg("Bệnh nhân đang ở trạng thái nội trú và chưa ra viện nên không thể thêm lần khám mới. Đề nghị bạn xem lại");
                    return true;
                }

                if (temdt != null && temdt.Rows.Count <= 0)
                {
                    NgayKhamGanNhat = "NOREG";
                    //Chưa đăngký khám lần nào(mới gõ thông tin BN)-->Trạng thái sửa
                    return true; //Chưa thanh toán-->Cho về trạng thái sửa
                }
                if (temdt != null && temdt.Rows.Count > 0 && temdt.Select("trangthai_dieutri = 0").Length > 0)
                {
                    NgayKhamGanNhat = temdt.Select("trangthai_dieutri=0", "ma_luotkham")[0]["Ngay_Kham"].ToString();
                    return true; //Chưa thanh toán-->Có thể cho về trạng thái sửa
                }
                else //Đã thanh toán--.Thêm lần khám mới
                    return false;
            }
            catch (Exception ex)
            {
                return false; //Đã thanh toán--.Thêm lần khám mới
            }
        }
        void LoadThongtinBenhnhan()
        {
            try
            {
                
                _allowTextChanged = false;
                objBenhnhan = MethaDanhsachBenhnhan.FetchByID(txtidbenhnhan.Text);
                if (objBenhnhan != null)
                {
                    txthovaten.Text = Utility.sDbnull(objBenhnhan.TenBenhnhan);
                    if (objBenhnhan.NgaySinh != null) dtpBOD.Value = objBenhnhan.NgaySinh.Value;
                    else if (objBenhnhan.NamSinh != null) dtpBOD.Value = new DateTime((int)objBenhnhan.NamSinh, 1, 1);
                    txtgioitinh.SetCode(objBenhnhan.GioiTinh);
                    txtdantoc.SetCode(objBenhnhan.DanToc);
                    txttongiao.SetCode(objBenhnhan.TonGiao);
                    txtsodienthoai.Text = Utility.sDbnull(objBenhnhan.SoDienthoai);
                    txtnghenghiep.SetCode(objBenhnhan.NgheNghiep);
                    txthonnhan.SetCode(objBenhnhan.TtHonnhan);
                    txthocvan.SetCode(objBenhnhan.TtHocvan);
                    txttaichinh.SetCode(objBenhnhan.TtTaichinh);
                    txtttdieutri.SetCode(objBenhnhan.TtDieutri);
                    txtnoigioithieu.Text = Utility.sDbnull(objBenhnhan.NoiGioithieu);
                    txtcosodieutri.SetId(objBenhnhan.CosoDtri);
                    txtthuongtrutinhthanh.SetId(objBenhnhan.TtMatinh);
                    txtthuongtruquanhuyen.SetId(objBenhnhan.TtMaquan);
                    txtthuongtruxathitran.SetId(objBenhnhan.TtMaxa);
                    txtthuongtruchitiet.Text = Utility.sDbnull(objBenhnhan.TtThonap);
                    txtdiachithuongtru.Text = Utility.sDbnull(objBenhnhan.DiachiThuongtru);
                    txttamtrutinhthanh.SetId(objBenhnhan.TamtruMatinh);
                    txttamtruquanhuyen.SetId(objBenhnhan.TamtruMaquan);
                    txttamtruxathitran.SetId(objBenhnhan.TamtruMaxa);
                    txttamtruchitiet.Text = Utility.sDbnull(objBenhnhan.TamtruThonap);
                    txtdiachitamtru.Text = Utility.sDbnull(objBenhnhan.DiachiTamtru);
                    txtloaigiayto.SetCode(objBenhnhan.LoaiGiayto);
                    txtsogiayto.Text = Utility.sDbnull(objBenhnhan.SoGiayto);
                    dtpngaycap.Value = Convert.ToDateTime(objBenhnhan.Ngaycap);
                    txtnoicap.Text = Utility.sDbnull(objBenhnhan.Noicap);
                    txtnguoithanhoten.Text = Utility.sDbnull(objBenhnhan.NguoithanHovaten);
                    txtnguoithandiachi.Text = Utility.sDbnull(objBenhnhan.NguoithanDiachi);
                    txtnguoithansodienthoai.Text = Utility.sDbnull(objBenhnhan.NguoithanSdt);
                    txtnguoithanquanhe.SetCode(objBenhnhan.NguoithanMoiquanhe);
                    _objLuotDieuTri =
                        new Select().From(MethaLuotdieutri.Schema)
                            .Where(MethaLuotdieutri.Columns.MaDieutri)
                            .IsEqualTo(txtmadieutri.Text)
                            .And(MethaLuotdieutri.Columns.IdBenhnhan)
                            .IsEqualTo(txtidbenhnhan.Text)
                            .ExecuteSingle<MethaLuotdieutri>();
                    if (_objLuotDieuTri != null)
                    {
                        dtpNgaydieutri.Value = Convert.ToDateTime(_objLuotDieuTri.NgayDieutri);
                        txtsolandtri.Text = Utility.sDbnull(_objLuotDieuTri.SolanDtri);
                        txtdoituong.SetId(_objLuotDieuTri.IdDoituong);
                    }
                }
                
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:"+ exception.Message);   
            }
        }
        private void Frm_KCB_ThemMoiBenhNhan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                  SendKeys.Send("{TAB}");
                //ProcessTabKey(true);
            }
        }

        private void txtthuongtrutinhthanh_Leave(object sender, EventArgs e)
        {
            if (Utility.sDbnull(txtthuongtrutinhthanh.MyID.ToString()) !="-1")
            {
                DataRow[] rowquanhuyen =
                    globalVariables.gv_dtDmucDiachinh.Select("loai_diachinh = 1 and ma_cha = '" +
                                                             txtthuongtrutinhthanh.MyID + "'");
                if (rowquanhuyen.Any())
                {
                    _dtQuanHuyen = rowquanhuyen.CopyToDataTable();
                    txtthuongtruquanhuyen.Init(_dtQuanHuyen, new List<string> { VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.TenDiachinh });
                }
                else
                {
                    txtthuongtruquanhuyen.Init(null);
                    txtthuongtruxathitran.Init(null);
                }
            }
          
        }

        private void txtthuongtruquanhuyen_Leave(object sender, EventArgs e)
        {
            if (Utility.sDbnull(txtthuongtruquanhuyen.MyID.ToString()) != "-1")
            {
                   DataRow[] rowxaphuong  = globalVariables.gv_dtDmucDiachinh.Select("loai_diachinh = 2 and ma_cha = '" + txtthuongtruquanhuyen.MyID + "'");
                if (rowxaphuong.Any())
                {
                    _dtxaphuong = rowxaphuong.CopyToDataTable();
                    txtthuongtruxathitran.Init(_dtxaphuong, new List<string> { VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.TenDiachinh });
                }
                else
                {
                    txtthuongtruxathitran.Init(null);
                }

                     
            }
         
        }

        private void txttamtrutinhthanh_Leave(object sender, EventArgs e)
        {

            if (Utility.sDbnull(txttamtrutinhthanh.MyID.ToString()) != "-1")
            {
                DataRow[] rowquanhuyen =
                    globalVariables.gv_dtDmucDiachinh.Select("loai_diachinh = 1 and ma_cha = '" +
                                                             txttamtrutinhthanh.MyID + "'");
                if (rowquanhuyen.Any())
                {
                    _dtQuanHuyen = rowquanhuyen.CopyToDataTable();
                    txttamtruquanhuyen.Init(_dtQuanHuyen,
                        new List<string>
                        {
                            VDmucDiachinh.Columns.MaDiachinh,
                            VDmucDiachinh.Columns.MaDiachinh,
                            VDmucDiachinh.Columns.TenDiachinh
                        });
                }
                else
                {
                    txttamtruquanhuyen.Init(null);
                    txttamtruxathitran.Init(null);
                }
            }
        }

        private void txttamtruquanhuyen_Leave(object sender, EventArgs e)
        {

            //if (Utility.sDbnull(txttamtruquanhuyen.MyID.ToString()) != "-1")
            //{
            //    DataRow[] rowxaphuong = globalVariables.gv_dtDmucDiachinh.Select("loai_diachinh = 2 and ma_cha = '" + txttamtruquanhuyen.MyID + "'");
            //    if (rowxaphuong.Any())
            //    {
            //        _dtxaphuong = rowxaphuong.CopyToDataTable();
            //        txttamtruxathitran.Init(_dtxaphuong, new List<string> { VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.MaDiachinh, VDmucDiachinh.Columns.TenDiachinh });
            //    }
            //    else
            //    {
            //        txttamtruxathitran.Init(null);
            //    }


            //}
        }

        private void txttamtruquanhuyen__OnSelectionChanged()
        {

        }

        private void txttamtruquanhuyen_TextChanged(object sender, EventArgs e)
        {

            if (Utility.sDbnull(txttamtruquanhuyen.MyID.ToString()) != "-1")
            {
                DataRow[] rowxaphuong = globalVariables.gv_dtDmucDiachinh.Select("loai_diachinh = 2 and ma_cha = '" + txttamtruquanhuyen.MyID + "'");
                if (rowxaphuong.Any())
                {
                    _dtxaphuong = rowxaphuong.CopyToDataTable();
                    txttamtruxathitran.Init(_dtxaphuong,
                        new List<string>
                        {
                            VDmucDiachinh.Columns.MaDiachinh,
                            VDmucDiachinh.Columns.MaDiachinh,
                            VDmucDiachinh.Columns.TenDiachinh
                        });
                }
                else
                {
                    txttamtruxathitran.Init(null);
                }


            }
        }
       
        void ResetLuotkham()
        {
            new Update(KcbDmucLuotkham.Schema)
                      .Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(0)
                      .Set(KcbDmucLuotkham.Columns.UsedBy).EqualTo(DBNull.Value)
                      .Set(KcbDmucLuotkham.Columns.StartTime).EqualTo(DBNull.Value)
                      .Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(null)
                      .Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(_mStrMaluotkham)
                      .And(KcbDmucLuotkham.Columns.TrangThai).IsEqualTo(1)
                      .And(KcbDmucLuotkham.Columns.UsedBy).IsEqualTo(globalVariables.UserName)
                      .And(KcbDmucLuotkham.Columns.Nam).IsEqualTo(globalVariables.SysDate.Year).Execute();
        }
        private void CauHinhKcb()
        {

            dtpBOD.Value = globalVariables.SysDate;
            dtpBOD.CustomFormat = PropertyLib._KCBProperties.Nhapngaythangnamsinh ? "dd/MM/yyyy HH:mm" : "yyyy";
            txtTuoi.Enabled = dtpBOD.CustomFormat == "yyyy";
            lblLoaituoi.Visible = dtpBOD.CustomFormat != "yyyy";
            mnuBOD.Checked = dtpBOD.CustomFormat != "yyyy";
        }
        private void cmdthemmoi_Click(object sender, EventArgs e)
        {
            ResetLuotkham();
            ClearControl();
            SinhMaLanKham();
        }

        private void ClearControl()
        {
            dtpNgaydieutri.Value = globalVariables.SysDate;
            txtsothe.Clear();
            txtmadieutri.Clear();
            txthovaten.Clear();
            txtgioitinh.setDefaultValue();
            dtpBOD.Value = globalVariables.SysDate;
            txtTuoi.Text = Utility.sDbnull(0);
            txtdantoc.setDefaultValue();
            txttongiao.setDefaultValue();
            txtsodienthoai.Clear();
            txtnghenghiep.setDefaultValue();
            txthonnhan.setDefaultValue();
            txthocvan.setDefaultValue();
            txttaichinh.setDefaultValue();
            txtttdieutri.setDefaultValue();
            txtnoigioithieu.Clear();
            txtcosodieutri.SetId(-1);
            txtthuongtruchitiet.Clear();
            txtthuongtruquanhuyen.Clear();
            txtthuongtrutinhthanh.Clear();
            txtthuongtruxathitran.Clear();
            txtdiachithuongtru.Clear();
            txttamtruchitiet.Clear();
            txttamtruquanhuyen.Clear();
            txttamtrutinhthanh.Clear();
            txttamtruxathitran.Clear();
            txtloaigiayto.setDefaultValue();
            txtsogiayto.Clear();
            dtpngaycap.Value = globalVariables.SysDate;
            txtnoicap.Clear();
            txtnguoithandiachi.Clear();
            txtnguoithanhoten.Clear();
            txtnguoithanquanhe.Clear();
            txtnguoithansodienthoai.Clear();
        }

        private void cmdcauhinh_Click(object sender, EventArgs e)
        {
            frm_Properties frm = new frm_Properties(PropertyLib._KCBProperties);
            frm.ShowDialog();
            CauHinhKcb();
        }
        bool _allowAgeChanged = true;
        void dtpBOD_TextChanged(object sender, EventArgs e)
        {

            _allowAgeChanged = false;
            long week = Microsoft.VisualBasic.DateAndTime.DateDiff(Microsoft.VisualBasic.DateInterval.WeekOfYear, dtpBOD.Value, dtpNgaydieutri.Value);
            long month = Microsoft.VisualBasic.DateAndTime.DateDiff(Microsoft.VisualBasic.DateInterval.Month, dtpBOD.Value, dtpNgaydieutri.Value);
            long year = Microsoft.VisualBasic.DateAndTime.DateDiff(Microsoft.VisualBasic.DateInterval.Year, dtpBOD.Value, dtpNgaydieutri.Value);
            int tinhtuoitheotuan = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTUAN", "6", false));
            int tinhtuoitheothang = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTHANG", "17", false));
            int tuoi = (int)(month <= tinhtuoitheotuan ? week : (month <= tinhtuoitheothang ? month : year));
            string loaituoi = (month <= tinhtuoitheotuan ? "Tuần" : (month <= tinhtuoitheothang ? "Tháng" : ""));
            if (dtpBOD.CustomFormat == "yyyy")
            {
                tuoi = (int)year;
            }
            txtTuoi.Text = tuoi.ToString();
            UIAction.SetText(lblLoaituoi, loaituoi);
            _allowAgeChanged = true;
        }

        private void mnuBOD_Click(object sender, EventArgs e)
        {
            dtpBOD.CustomFormat = mnuBOD.Checked ? "dd/MM/yyyy HH:mm" : "yyyy";
            txtTuoi.Enabled = dtpBOD.CustomFormat == "yyyy";
            lblLoaituoi.Visible = dtpBOD.CustomFormat != "yyyy";
            dtpBOD_TextChanged(dtpBOD, e);
        }
        byte _idLoaidoituongKcb = 1;
        Int16 _idDoituongKcb = 1;
        string _maDoituongKcb = "DV";
        string _tenDoituongKcb = "Dịch vụ";
        decimal _ptramBhytCu = 0m;
        decimal _ptramBhytGocCu = 0m;
        private MethaLuotdieutri ThemMoiLuotDieuTri()
        {
            try
            {
                if (MEnAction == action.Insert || MEnAction == action.Add)
                {
                    _objLuotDieuTri = new MethaLuotdieutri();
                    _objLuotDieuTri.IsNew = true;
                }
                else
                {
                    if (_objLuotDieuTri == null)
                        _objLuotDieuTri = MethaLuotdieutri.FetchByID(_mStrMaluotkham);
                    _objLuotDieuTri.MarkOld();
                    _objLuotDieuTri.IsNew = false;
                }
                _objLuotDieuTri.MaDieutri = _mStrMaluotkham;
                _objLuotDieuTri.NgayDieutri = dtpNgaydieutri.Value;
                long week = Microsoft.VisualBasic.DateAndTime.DateDiff(Microsoft.VisualBasic.DateInterval.WeekOfYear, dtpBOD.Value, dtpNgaydieutri.Value);
                long month = Microsoft.VisualBasic.DateAndTime.DateDiff(Microsoft.VisualBasic.DateInterval.Month, dtpBOD.Value, dtpNgaydieutri.Value);
                long year = Microsoft.VisualBasic.DateAndTime.DateDiff(Microsoft.VisualBasic.DateInterval.Year, dtpBOD.Value, dtpNgaydieutri.Value);
                int tinhtuoitheotuan = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTUAN", "6", false));
                int tinhtuoitheothang = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTHANG", "17", false));
                _objLuotDieuTri.Tuoi = (int)(dtpBOD.CustomFormat == @"yyyy" ? year : (month <= tinhtuoitheotuan ? week : (month <= tinhtuoitheothang ? month : year)));
                _objLuotDieuTri.LoaiTuoi = (byte)(dtpBOD.CustomFormat == @"yyyy" ? 0 : (month <= tinhtuoitheotuan ? 2 : (month <= tinhtuoitheothang ? 1 : 0)));
                 _maDoituongKcb = Utility.sDbnull(txtdoituong.MyCode);
                _objDoituongKcb = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(_maDoituongKcb).ExecuteSingle<DmucDoituongkcb>();
                if (_objDoituongKcb == null) return null;
                _objLuotDieuTri.IdDoituong = Utility.ByteDbnull(_objDoituongKcb.IdDoituongKcb);
                _objLuotDieuTri.MaDoituong = Utility.sDbnull(_objDoituongKcb.MaDoituongKcb);
                _objLuotDieuTri.IdLoaidoituong = Utility.ByteDbnull(_objDoituongKcb.IdLoaidoituongKcb);
                // tạm thời bỏ qua đối tượng bhyt 
                _objLuotDieuTri.MatheBhyt = "";
                _objLuotDieuTri.PtramHuong = 0;
                _objLuotDieuTri.PtramGoc = 0;
                _objLuotDieuTri.IdThe = -1;
                _objLuotDieuTri.DungTuyen = 1;
                _objLuotDieuTri.LuongCoban = globalVariables.LUONGCOBAN;
                _objLuotDieuTri.SolanDtri = Utility.ByteDbnull(txtsolandtri.Text);
                _objLuotDieuTri.NguoiTiepdon = globalVariables.UserName;
                _objLuotDieuTri.SoBenhan = "";
                _objLuotDieuTri.CosoDtri = Utility.Int32Dbnull(txtcosodieutri.MyID);
                _objLuotDieuTri.TrangthaiDieutri = 0;
                if (MEnAction == action.Insert)
                {
                    _objLuotDieuTri.NgayDieutri = dtpNgaydieutri.Value;
                    _objLuotDieuTri.NguoiTao = globalVariables.UserName;
                    _objLuotDieuTri.NgayTao = globalVariables.SysDate;
                    _objLuotDieuTri.IpMaytao = globalVariables.gv_strIPAddress;
                    _objLuotDieuTri.IpMacTao = globalVariables.gv_strMacAddress;
                }
                if (MEnAction == action.Update)
                {
                    _objLuotDieuTri.NgayDieutri = globalVariables.SysDate;
                    _objLuotDieuTri.NguoiSua = globalVariables.UserName;
                    _objLuotDieuTri.NgaySua = dtpNgaydieutri.Value;
                    _objLuotDieuTri.IpMaysua = globalVariables.gv_strIPAddress;
                    _objLuotDieuTri.IpMacSua = globalVariables.gv_strMacAddress;
                }
                return _objLuotDieuTri;
            }
            catch (Exception ex)
            {
                Utility.CatchException("Lỗi khi tạo thông tin lượt khám", ex);
                return null;
            } 
        }
        private MethaDanhsachBenhnhan ThemMoiBenhNhan()
        {
            if (objBenhnhan == null)
            {
                objBenhnhan = new MethaDanhsachBenhnhan();
                objBenhnhan.IsNew = true;
            }
            if (MEnAction != action.Insert)
            {
                objBenhnhan = MethaDanhsachBenhnhan.FetchByID(Utility.Int64Dbnull(txtidbenhnhan.Text, -1));
                objBenhnhan.IsNew = false;
            }
            objBenhnhan.TenBenhnhan = txthovaten.Text;
            objBenhnhan.MaLienket = Utility.sDbnull(txtsothe.Text);
            objBenhnhan.GioiTinh = Utility.sDbnull( txtgioitinh.Text);
            objBenhnhan.IdGioitinh = Utility.sDbnull( txtgioitinh.MyCode);
            objBenhnhan.NgaySinh = Convert.ToDateTime( dtpBOD.Value);
            objBenhnhan.NamSinh = Utility.Int32Dbnull( (dtpBOD.Value.Year));
            objBenhnhan.DanToc = Utility.sDbnull(txtdantoc.MyCode);
            objBenhnhan.TonGiao = Utility.sDbnull(txttongiao.MyCode);
            objBenhnhan.SoDienthoai = Utility.sDbnull(txtsodienthoai.Text);
            objBenhnhan.NgheNghiep = Utility.sDbnull(txtnghenghiep.MyCode);
            objBenhnhan.TtHonnhan = Utility.sDbnull(txtgioitinh.MyCode);
            objBenhnhan.TtHocvan = Utility.sDbnull(txtgioitinh.MyCode);
            objBenhnhan.TtTaichinh = Utility.sDbnull(txtgioitinh.MyCode);
            objBenhnhan.TtDieutri = Utility.sDbnull(txtgioitinh.MyCode);
            objBenhnhan.NoiGioithieu = Utility.sDbnull(txtgioitinh.Text);
            objBenhnhan.CosoDtri = Utility.Int32Dbnull(txtcosodieutri.MyID);
            // thông tin thường trú
            objBenhnhan.TtMatinh = Utility.sDbnull( txtthuongtrutinhthanh.Text);
            objBenhnhan.TtMaquan = Utility.sDbnull( txtthuongtruquanhuyen.Text);
            objBenhnhan.TtMaxa = Utility.sDbnull( txtthuongtruxathitran.Text);
            objBenhnhan.TtThonap = Utility.sDbnull( txtthuongtruchitiet.Text);
            objBenhnhan.DiachiThuongtru = Utility.sDbnull( txtdiachithuongtru.Text);
            // thông tin tạm trú
            objBenhnhan.TamtruMatinh = Utility.sDbnull( txttamtrutinhthanh.Text);
            objBenhnhan.TamtruMaquan = Utility.sDbnull( txttamtruquanhuyen.Text);
            objBenhnhan.TamtruMaxa = Utility.sDbnull( txttamtruxathitran.Text);
            objBenhnhan.TamtruThonap = Utility.sDbnull(txttamtruchitiet.Text);
            objBenhnhan.DiachiTamtru = Utility.sDbnull(txtdiachitamtru.Text);
            // thông tin giấy tờ tùy thân
            objBenhnhan.LoaiGiayto = Utility.sDbnull(txtloaigiayto.MyCode);
            objBenhnhan.SoGiayto = Utility.sDbnull(txtsogiayto.Text);
            objBenhnhan.Ngaycap = Convert.ToDateTime(dtpngaycap.Value);
            objBenhnhan.Noicap = Utility.sDbnull(txtnoicap.Text);
            // thông tin người thân 
            objBenhnhan.NguoithanHovaten = Utility.sDbnull(txtnguoithanhoten.Text);
            objBenhnhan.NguoithanSdt = Utility.sDbnull(txtnguoithansodienthoai.Text);
            objBenhnhan.NguoithanDiachi = Utility.sDbnull(txtnguoithandiachi.Text);
            objBenhnhan.NguoithanMoiquanhe = Utility.sDbnull(txtnguoithanquanhe.MyCode);

            if (MEnAction == action.Insert)
            {
                objBenhnhan.NgayTiepdon = dtpNgaydieutri.Value;
                objBenhnhan.Nguoitao = globalVariables.UserName;
                objBenhnhan.Ngaytao = globalVariables.SysDate;
                objBenhnhan.Ipmaytao = globalVariables.gv_strIPAddress;
            }
            if (MEnAction == action.Update)
            {
                objBenhnhan.Ngaysua = globalVariables.SysDate;
                objBenhnhan.Nguoisua = globalVariables.UserName;
                objBenhnhan.NgayTiepdon = dtpNgaydieutri.Value;
                objBenhnhan.Ipmaysua = globalVariables.gv_strIPAddress;
            }
            return objBenhnhan;
        }
        private void cmdcapnhat_Click(object sender, EventArgs e)
        {
            try
            {
                cmdcapnhat.Enabled = false;
                if (MEnAction == action.Update)
                {
                    txtsothe.Enabled = false;
                    txtmadieutri.Enabled = false;

                }
                if (!IsValidData()) return;
                PerformAction();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ex.Message);
            }
        }

        private bool IsValidData()
        {
            if (MEnAction == action.Insert && dtpNgaydieutri.Value.ToString("dd/MM/yyyy") != globalVariables.SysDate.ToString("dd/MM/yyyy"))
            {
                if (!Utility.AcceptQuestion("Ngày tiếp đón khác ngày hiện tại. Bạn có chắc chắn hay không?", "Cảnh báo", true))
                {
                    dtpNgaydieutri.Focus();
                    return false;
                }
            }
            if (string.IsNullOrEmpty(txthovaten.Text))
            {
                Utility.ShowMsg("Bạn phải nhập tên Bệnh nhân","Cảnh báo", MessageBoxIcon.Warning);
                txthovaten.Focus();
                return false;
            }

            if (Utility.Int32Dbnull(txtTuoi.Text, 0) < 0)
            {
                Utility.ShowMsg("Tuổi Bệnh nhân phải lớn hơn hoặc bằng không. Mời bạn kiểm tra lại", "Cảnh báo", MessageBoxIcon.Warning);
                txtTuoi.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtgioitinh.Text))
            {
                Utility.ShowMsg("Bạn phải chọn giới tính của Bệnh nhân. Mời bạn kiểm tra lại", "Cảnh báo", MessageBoxIcon.Warning);
                txtgioitinh.Focus();
                return false;
            }
            if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_BATNHAP_DIACHI_BENHNHAN", "0", false) == "1")
            {
                if (Utility.DoTrim(txtdiachitamtru.Text) == "")
                {
                    Utility.ShowMsg("Bạn phải nhập địa chỉ tạm trú Bệnh nhân", "Cảnh báo", MessageBoxIcon.Warning);
                    txtdiachitamtru.Focus();
                    return false;
                }
                if (Utility.DoTrim(txtdiachithuongtru.Text) == "")
                {
                    Utility.ShowMsg("Bạn phải nhập địa chỉ thường trú Bệnh nhân", "Cảnh báo", MessageBoxIcon.Warning);
                    txtdiachithuongtru.Focus();
                    return false;
                }
            }

            return IsValidIdentifyNum();
        }
        private bool IsValidIdentifyNum()
        {
            try
            {
                if (txtsogiayto.Text.Trim() == "") return true;
                string sql = "";
                QueryCommand cmd = MethaDanhsachBenhnhan.CreateQuery().BuildCommand();
                cmd.CommandType = CommandType.Text;
                sql =
                    "Select so_giayto,id_benhnhan,ten_benhnhan,gioi_tinh from kcb_danhsach_benhnhan ";
                sql += " where so_giayto = '" + txtsogiayto.Text.Trim() + "' and loai_giayto = '"+txtloaigiayto.MyCode.Trim()+"' ";
                if (MEnAction == action.Insert)
                    sql += "";
                else //Là update hoặc thêm mới lần khám cần kiểm tra có trùng với BN khác chưa
                    sql += " AND id_benhnhan <> " + txtidbenhnhan.Text.Trim();
                cmd.CommandSql = sql;
                DataTable temdt = DataService.GetDataSet(cmd).Tables[0];
                if (temdt.Rows.Count > 0)
                {
                    Utility.ShowMsg(
                        string.Format("Số giấy tờ này đang được sử dụng cho Bệnh nhân {0}:{1}\nMời bạn kiểm tra lại",
                                      temdt.Rows[0][MethaDanhsachBenhnhan.Columns.IdBenhnhan], temdt.Rows[0]["ten_benhnhan"]));
                    txtsogiayto.Focus();
                    return false;
                }
                return temdt.Rows.Count <= 0;
            }
            catch
            {
                return false;
            }
        }
        private void PerformAction()
        {
            switch (MEnAction)
            {
                case action.Update:
                    if (!InValiExistsBn()) return;
                    UpdatePatient();
                    break;
                case action.Insert:
                    InsertPatient();
                    break;
                case action.Add:
                    ThemLanKham();
                    break;
            }
        }

        private bool InValiExistsBn()
        {
            if (string.IsNullOrEmpty(txtmadieutri.Text))
            {
                Utility.ShowMsg("Mã điều trị không bỏ trống", "Thông báo", MessageBoxIcon.Error);
                txtmadieutri.Focus();
                txtmadieutri.SelectAll();
                return false;
            }
            SqlQuery sqlQuery = new Select().From(MethaLuotdieutri.Schema)
                .Where(MethaLuotdieutri.Columns.MaDieutri).IsEqualTo(Utility.sDbnull(txtmadieutri.Text));
            if (sqlQuery.GetRecordCount() <= 0)
            {
                Utility.ShowMsg("Mã điều trị này không tồn tại trong CSDL. \n Mời bạn xem lại", "Thông báo",
                                MessageBoxIcon.Error);
                txtmadieutri.Focus();
                txtmadieutri.SelectAll();
                return false;
            }
            return true;
        }
        Metha_DangKy _methaDangKy = new Metha_DangKy();
        private void UpdatePatient()
        {
            try
            {
                objBenhnhan = ThemMoiBenhNhan();
                _objLuotDieuTri = ThemMoiLuotDieuTri();
                string msg = "";
                ActionResult actionResult = _methaDangKy.UpdateThongTinDieuTri(this.MyTrace, objBenhnhan,
                    _objLuotDieuTri, ref msg);
                if (msg.Trim() != "")
                {
                    Utility.ShowMsg("Lỗi:" + msg);
                }
                switch (actionResult)
                {
                    case ActionResult.Success:

                        break;
                    case ActionResult.Error:

                        break;
                    case ActionResult.Cancel:

                        break;
                }
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:"+ exception.Message);
            }
        }

        private void ThemLanKham()
        {
            throw new NotImplementedException();
        }

        private void InsertPatient()
        {
            throw new NotImplementedException();
        }
    }
}
