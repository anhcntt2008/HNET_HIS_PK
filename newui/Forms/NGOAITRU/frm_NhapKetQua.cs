using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using Janus.Windows.GridEX;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UI.Classess;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.UCs;
namespace VNS.HIS.UI.Forms.NGOAITRU
{
    public partial class frm_NhapKetQua : Form
    {
        public frm_NhapKetQua()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            txtnguoidoc._OnShowData += txtnguoidoc__OnShowData; 
        }

        private string iddichvu = "";
        public frm_NhapKetQua(string lstiddichvu)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            txtnguoidoc._OnShowData += txtnguoidoc__OnShowData;
            iddichvu = lstiddichvu;
        }
        void txtnguoidoc__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtnguoidoc.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtnguoidoc.myCode;
                txtnguoidoc.Init();
                txtnguoidoc.SetCode(oldCode);
                txtnguoidoc.Focus();
            }
        }
        private void LaydanhsachbacsiChidinh()
        {
            try
            {              
                txtBacsi.Init(globalVariables.gv_dtDmucNhanvien, new List<string>() { DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.MaNhanvien, DmucNhanvien.Columns.TenNhanvien });
                if (globalVariables.gv_intIDNhanvien <= 0)
                {
                    txtBacsi.SetId(-1);
                }
                else
                {
                    txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
                }
               // txtBacsi.Enabled = globalVariables.IsAdmin;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }
        private void LoadData()
        {
            grdChidinh.DataSource = null;
            DataTable dt = SPs.KcbLaythongtinchidinhTheosophieu(Utility.sDbnull(txtSoPhieu.Text), iddichvu).GetDataSet().Tables[0];
            if (dt.Rows.Count <= 0)
            {
                Utility.ShowMsg("Số phiếu không tồn tại! \n Mời bạn check lại với phòng khám");
                return;
            }
            else
            {
                foreach (DataRow row in dt.Rows)
                {
                    txtidbenhnhan.Text = Utility.sDbnull(row["id_benhnhan"], ""); 
                    txtmaluotkham.Clear();
                    txtmaluotkham.Text = Utility.sDbnull(row["ma_luotkham"], "");
                    txtmathebhyt.Text = Utility.sDbnull(row["mathe_bhyt"], "");
                    txthovaten.Text = Utility.sDbnull(row["ten_benhnhan"], "");
                    txtgioitinh.Text = Utility.sDbnull(row["gioi_tinh"], "");
                    txtnamsinh.Text = Utility.sDbnull(row["nam_sinh"], "");
                    txtdiachi.Text = Utility.sDbnull(row["dia_chi"], "");
                    txtphong.Text = Utility.sDbnull(row["ten_khoaphong"], "");
                    txtchandoan.Text = Utility.sDbnull(row["chandoan"], "");
                    if (Utility.sDbnull(row["ngay_thuchien"], "") == "")
                    {
                        dtpNgaytraketqua.Value = globalVariables.SysDate;
                    }
                    else
                    {
                        dtpNgaytraketqua.Value = Convert.ToDateTime(row["ngay_thuchien"]);
                    }

                    if (Utility.Int16Dbnull(row["id_bacsi_thuchien"], -1)<=0)
                    {
                        
                    }
                    else
                    {
                        txtBacsi.SetId(Utility.sDbnull(row["id_bacsi_thuchien"], ""));
                    }
                   
                    
                }
                grdChidinh.DataSource = dt;
                txtThongbao.Text = @"Chỉ định xét nghiệm bệnh nhân!";
            }
        }
        private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ ex.Message);
            }
        }
        private KcbKetquaCl Taomoiketquacls(GridEXRow row)
        {
            var objketqua = new KcbKetquaCl();
            objketqua.IdBenhnhan = Utility.Int64Dbnull(txtidbenhnhan.Text);
            objketqua.MaLuotkham = Utility.sDbnull(txtmaluotkham.Text);
            objketqua.MaBenhpham = Utility.sDbnull(txtSoPhieu.Text);
            objketqua.MaChidinh = Utility.sDbnull(txtSoPhieu.Text);
            objketqua.IdChidinh = Utility.Int64Dbnull(row.Cells["id_chidinh"].Value);
            objketqua.IdChitietchidinh = Utility.Int64Dbnull(row.Cells["id_chitietchidinh"].Value);
            objketqua.IdDichvu = Utility.Int32Dbnull(row.Cells["id_dichvu"].Value);
            objketqua.IdDichvuchitiet = Utility.Int32Dbnull(row.Cells["id_chitietdichvu"].Value);
            objketqua.IdLab = -1;
            objketqua.IdChitietLab = -1;
            objketqua.Barcode = Utility.sDbnull(txtSoPhieu.Text);
            objketqua.SttIn = 0;
            objketqua.KetQua = Utility.sDbnull(row.Cells["ket_qua"].Value);
            objketqua.BtNam = "";
            objketqua.BtNam = "";
            objketqua.TenDonvitinh = "";
            objketqua.TenThongso = Utility.sDbnull(row.Cells["ten_chitietdichvu"].Value);
            objketqua.TenKq ="";
            objketqua.LoaiKq = 0;
            objketqua.ChophepHienthi = 1;
            objketqua.ChophepIn = 1;
            objketqua.MotaThem = Utility.sDbnull(row.Cells["ten_chitietdichvu"].Value);
            objketqua.NguoiTao = globalVariables.UserName;
            objketqua.NgayTao = globalVariables.SysDate;
            objketqua.NguoiSua = globalVariables.UserName;
            objketqua.NgaySua = globalVariables.SysDate;
            objketqua.TrangThai = 4;
            objketqua.NguoiXacnhan =  globalVariables.UserName;
            objketqua.NgayXacnhan = dtpNgaytraketqua.Value;
            objketqua.IpMaytao = "";
            objketqua.IpMaysua = "";
            objketqua.TenMaytao = "";
            objketqua.TenMaysua = "";
            return objketqua;
        }
        private void grdChidinh_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Control && e.KeyCode == Keys.S)
                {
                    foreach (var row in grdChidinh.GetCheckedRows())
                    {
                        int idChitietChidinh = Utility.Int32Dbnull(row.Cells["id_chitietchidinh"].Value, -1);
                        if (idChitietChidinh > 0)
                        {
                            int idKham = Utility.Int32Dbnull(row.Cells["id_kham"].Value, -1);
                            DataTable dt = SPs.KcbCheckthongtinKetthuckham(idKham, idChitietChidinh).GetDataSet().Tables[0];
                            if (dt.Rows.Count > 0 && string.IsNullOrEmpty(iddichvu))
                            {
                                Utility.ShowMsg("Phòng khám đã kết thúc nên không thể nhập kết quả xét nghiệm nữa! \n Mời bạn check lại với phòng khám");
                                return;
                            }
                            if (Utility.sDbnull(row.Cells["ket_qua"].Value).Trim() != "")
                            { 
                                SqlQuery sqlkt =  new Select().From(KcbKetquaCl.Schema).Where(KcbKetquaCl.Columns.IdChitietchidinh).IsEqualTo(row.Cells["id_chitietchidinh"].Value)
                                    .And(KcbKetquaCl.Columns.IdDichvuchitiet).IsEqualTo(row.Cells["id_chitietdichvu"].Value);
                                var objketqua = Taomoiketquacls(row);
                                if (sqlkt.GetRecordCount() > 0)
                                {
                                    objketqua.IsNew = false;
                                    objketqua.MarkOld();
                                }
                                else
                                {
                                    objketqua.IsNew = true;
                                }
                                objketqua.Save();
                                new Update(KcbChidinhclsChitiet.Schema)
                                    .Set(KcbChidinhclsChitiet.Columns.KetQua).EqualTo(Utility.sDbnull(row.Cells["ket_qua"].Value))
                                    .Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(4)
                                    .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(Utility.Int64Dbnull(row.Cells["id_chitietchidinh"].Value)).Execute();
                            }
                        }
                       
                        
                    }
                    txtThongbao.Text = @"Lưu kết quả thành công!";
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ ex.Message);
            }
           
        }

        private void frm_NhapKetQua_Load(object sender, EventArgs e)
        { 
            txtnguoidoc.Init();
            LaydanhsachbacsiChidinh();
            if (globalVariables.IsAdmin)
            {
                txtidbenhnhan.Visible = true;
                dtpNgaytraketqua.Value = DateTime.Now;
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool Kiemtrangayylenh()
        {
            try
            {
                DataTable dtngayylenh = SPs.KcbLaythongtinNgayylenh(Utility.Int64Dbnull(txtidbenhnhan.Text,-1),Utility.sDbnull(txtmaluotkham.Text, ""), -1).GetDataSet().Tables[0];
                if (dtngayylenh.Rows.Count > 0 && string.IsNullOrEmpty(iddichvu))
                {
                    if (Utility.sDbnull(dtngayylenh.Rows[0]["ngay_kham"]) != "")
                    {
                        if (Convert.ToDateTime(Utility.sDbnull(dtngayylenh.Rows[0]["ngay_kham"])) > dtpNgaytraketqua.Value)
                        {
                            Utility.ShowMsg("Ngày trả kết quả không thể lớn ngày khám bệnh", "Cảnh báo", MessageBoxIcon.Warning);
                            dtpNgaytraketqua.Focus();
                            return false;
                        }
                    }
                    if (Utility.sDbnull(dtngayylenh.Rows[0]["ngay_chidinh"]) != "")
                    {
                        if (Convert.ToDateTime(Utility.sDbnull(dtngayylenh.Rows[0]["ngay_chidinh"])) > dtpNgaytraketqua.Value)
                        {
                            Utility.ShowMsg("Ngày trả kết quả không thể lớn ngày chỉ định", "Cảnh báo", MessageBoxIcon.Warning);
                            dtpNgaytraketqua.Focus();
                            return false;
                        }
                    }
                    if (Utility.sDbnull(dtngayylenh.Rows[0]["ngay_kethuckham"]) != "")
                    {
                        if (Convert.ToDateTime(Utility.sDbnull(dtngayylenh.Rows[0]["ngay_kethuckham"])) < dtpNgaytraketqua.Value)
                        {
                            Utility.ShowMsg("Ngày trả kết quả không thể lớn ngày kết thúc", "Cảnh báo", MessageBoxIcon.Warning);
                            dtpNgaytraketqua.Focus();
                            return false;
                        }
                    }
                    if (Utility.Int32Dbnull(txtBacsi.MyID, -1) <= 0)
                    {
                        Utility.ShowMsg("Bạn cần chọn bác sĩ chỉ định trước khi thực hiện lưu chỉ định", "Cảnh báo", MessageBoxIcon.Warning);
                        txtBacsi.Focus();
                        return false;
                    }
                    return true;
                }
                else
                {
                    return true; 
                }
                
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                return false;
            }
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                if(!Kiemtrangayylenh()) return;
                foreach (var row in grdChidinh.GetCheckedRows())
                {
                    if (Utility.sDbnull(row.Cells["ket_qua"].Value).Trim() != "")
                    {

                        SqlQuery sqlkt = new Select().From(KcbKetquaCl.Schema).Where(KcbKetquaCl.Columns.IdChitietchidinh).IsEqualTo(
                            row.Cells["id_chitietchidinh"].Value).And(KcbKetquaCl.Columns.IdDichvuchitiet).IsEqualTo(row.Cells["id_chitietdichvu"].Value);
                        var objketqua = Taomoiketquacls(row);
                        if (sqlkt.GetRecordCount() > 0)
                        {
                            new Delete().From(KcbKetquaCl.Schema).Where(KcbKetquaCl.Columns.IdChitietchidinh).IsEqualTo(
                                row.Cells["id_chitietchidinh"].Value)
                                .And(KcbKetquaCl.Columns.IdDichvuchitiet)
                                .IsEqualTo(row.Cells["id_chitietdichvu"].Value)
                                .Execute();
                        }
                        objketqua.IsNew = true;
                        objketqua.Save();
                       
                        new Update(KcbChidinhclsChitiet.Schema)
                            .Set(KcbChidinhclsChitiet.Columns.KetQua).EqualTo(Utility.sDbnull(row.Cells["ket_qua"].Value))
                            .Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(4)
                            .Set(KcbChidinhclsChitiet.Columns.NgayThuchien).EqualTo(dtpNgaytraketqua.Value)
                            .Set(KcbChidinhclsChitiet.Columns.IdBacsiThuchien).EqualTo(Utility.Int16Dbnull(txtBacsi.MyID, globalVariables.gv_intIDNhanvien))
                            .Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(txtBacsi.Text)
                            .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(Utility.Int64Dbnull(row.Cells["id_chitietchidinh"].Value)).Execute();
                        THU_VIEN_CHUNG.Log(Name, globalVariables.UserName,
                                string.Format("Nhập kết quả mã LK: {0}, tên bệnh nhân: {1} Id phiếu chỉ định chi tiết: {2}",
                                    txtmaluotkham.Text , txthovaten.Text, Utility.Int64Dbnull(row.Cells["id_chitietchidinh"].Value)), action.Update);
                    }
                }
               
                txtThongbao.Text = @"Lưu kết quả thành công!";
                LoadData();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
         
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.KetQua)
                .EqualTo("")
                .Where(KcbChidinhclsChitiet.Columns.MaLuotkham)
                .IsEqualTo(txtmaluotkham.Text)
                .Execute();
            new Delete().From(KcbKetquaCl.Schema)
                .Where(KcbKetquaCl.Columns.MaLuotkham)
                .IsEqualTo(txtmaluotkham.Text)
                .Execute();
            grdChidinh.DataSource = null;
            THU_VIEN_CHUNG.Log(Name, globalVariables.UserName,
                               string.Format("Xóa kết quả mã LK: {0}, tên bệnh nhân: {1}",
                                   txtmaluotkham.Text, txthovaten.Text), action.Delete);
            DataTable dt = SPs.KcbLaythongtinchidinhTheosophieu(Utility.sDbnull(txtSoPhieu.Text), "").GetDataSet().Tables[0];
            if (dt.Rows.Count <= 0)
            {
                Utility.ShowMsg("Số phiếu không tồn tại! \n Mời bạn check lại với phòng khám");
                return;
            }
            else
            {
                foreach (DataRow row in dt.Rows)
                {
                    txtidbenhnhan.Text = Utility.sDbnull(row["id_benhnhan"], "");
                    txtmaluotkham.Text = Utility.sDbnull(row["ma_luotkham"], "");
                    txtmathebhyt.Text = Utility.sDbnull(row["mathe_bhyt"], "");
                    txthovaten.Text = Utility.sDbnull(row["ten_benhnhan"], "");
                    txtgioitinh.Text = Utility.sDbnull(row["gioi_tinh"], "");
                    txtnamsinh.Text = Utility.sDbnull(row["nam_sinh"], "");
                    txtdiachi.Text = Utility.sDbnull(row["dia_chi"], "");
                    txtphong.Text = Utility.sDbnull(row["ten_khoaphong"], "");
                    txtchandoan.Text = Utility.sDbnull(row["chandoan"], "");
                }
                grdChidinh.DataSource = dt;
            }
            txtThongbao.Text = @"Xóa kết quả thành công!";

        }

        private void cmdPrint_Click(object sender, EventArgs e)
        {
            try
            {
                const string reportCode = "THAMKHAM_KETQUA_XN";
                DataTable dtKetQua = SPs.KcbThamkhamInketquaCls(txtmaluotkham.Text).GetDataSet().Tables[0];
                if (dtKetQua.Rows.Count  <=0)
                {
                    return;
                }
                DataRow[] dtRow = dtKetQua.Select("id_loaidichvu = 'XN' and ket_qua <> ''");
                if (dtRow.Any())
                {
                    DataTable dt = dtRow.CopyToDataTable();
                    THU_VIEN_CHUNG.CreateXML(dt, "ketqua_theonhomin.xml");
                    KcbInphieu.InPhieuKetQua(dt, globalVariables.SysDate, "PHIẾU KẾT QUẢ XÉT NGHIỆM", "A4", false,
                        reportCode);
                }
                else
                {
                    Utility.ShowMsg("Không có kết quả xét nghiệm để in");
                }
                
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
        }

    }
}
