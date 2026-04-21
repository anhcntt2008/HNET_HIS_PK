using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.Libs;
using VNS.HIS.DAL;
using VNS.Properties;
using VNS.HIS.BusRule.Classes;
using SubSonic;

namespace VNS.HIS.UI.NOITRU
{
    public partial class frm_Nhapvien : Form
    {
        public KcbLuotkham objLuotkham;
        public int id_kham;
        public bool b_Cancel = false;
        public frm_Nhapvien()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            txtGhiChu.LostFocus+=new EventHandler(txtGhiChu_LostFocus);
            this.KeyDown += new KeyEventHandler(frm_Nhapvien_KeyDown);
            dtNgayNhapVien.Value = globalVariables.SysDate;
            chkThoatngaysaukhinhapvien.CheckedChanged += new EventHandler(chkThoatngaysaukhinhapvien_CheckedChanged); 
            txtmaloaikcb.Init();
            if (globalVariables.gv_TuSinhSo_BA)
            {
                cmdTuSinh.Enabled = false;
                txtSoBenhAn.ReadOnly = true;
            } 
        }

        public frm_Nhapvien(string loaikcb)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            txtGhiChu.LostFocus += new EventHandler(txtGhiChu_LostFocus);
            this.KeyDown += new KeyEventHandler(frm_Nhapvien_KeyDown);
            dtNgayNhapVien.Value = globalVariables.SysDate;
            chkThoatngaysaukhinhapvien.CheckedChanged += new EventHandler(chkThoatngaysaukhinhapvien_CheckedChanged);
            txtmaloaikcb.Init();
            if (globalVariables.gv_TuSinhSo_BA)
            {
                cmdTuSinh.Enabled = false;
                txtSoBenhAn.ReadOnly = true;
            }
            txtmaloaikcb.SetCode(loaikcb);
        }

        void chkThoatngaysaukhinhapvien_CheckedChanged(object sender, EventArgs e)
        {
            PropertyLib._NoitruProperties.ThoatNgaysaukhiNhapvienthanhcong = chkThoatngaysaukhinhapvien.Checked;
            PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
        }

        void frm_Nhapvien_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) SendKeys.Send("{TAB}");
            if (e.KeyCode == Keys.Escape) cmdExit_Click(cmdExit, new EventArgs());
            if (e.Control && e.KeyCode == Keys.S) cmdAccept_Click(cmdAccept, new EventArgs());
            if (e.Control && e.KeyCode == Keys.D) cmdHUY_VAO_VIEN_Click(cmdHUY_VAO_VIEN, new EventArgs());
        }
        private void txtGhiChu_LostFocus(object sender, EventArgs e)
        {
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdPHIEU_VAOVIEN_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dsTable =
               new noitru_nhapvien().NoitruLaythongtinInphieunhapvien(objLuotkham.MaLuotkham, Utility.Int32Dbnull(objLuotkham.IdBenhnhan));
                if (dsTable.Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không tìm thấy bản ghi nào\n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Error);
                    return;
                }
                VNS.HIS.UI.Baocao.noitru_baocao.Inphieunhapvien(dsTable, "PHIẾU NHẬP VIỆN", globalVariables.SysDate);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            
        }

        private void cmdTuSinh_Click(object sender, EventArgs e)
        {
            txtSoBenhAn.Text = Utility.sDbnull(THU_VIEN_CHUNG.LaySoBenhAn());
        }
        /// <summary>
        /// hàm thực hiện việc lấy thôn gtin của dữ liệu
        /// </summary>
        private void GetData()
        {
           objLuotkham = new Select().From(KcbLuotkham.Schema)
                .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham)
                .And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).ExecuteSingle<KcbLuotkham>();
           if (objLuotkham != null)
           {
               txtKhoanoitru.SetId(objLuotkham.IdKhoanoitru);
               if (!string.IsNullOrEmpty(objLuotkham.NgayNhapvien.ToString()))
               {
                   dtNgayNhapVien.Value = Convert.ToDateTime(objLuotkham.NgayNhapvien);
               }
               else
               {
                   dtNgayNhapVien.Value = THU_VIEN_CHUNG.GetSysDateTime();
               }
               txtGhiChu.Text = Utility.sDbnull(objLuotkham.MotaNhapvien);
               txtSoBenhAn.Text = string.IsNullOrEmpty(Utility.sDbnull(objLuotkham.SoBenhAn, "")) ? THU_VIEN_CHUNG.LaySoBenhAn(): Utility.sDbnull(objLuotkham.SoBenhAn, "");
               SqlQuery sqlQuery2 = new Select().From(NoitruPhieukhamvaovien.Schema)
                   .Where(NoitruPhieukhamvaovien.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham)
                   .And(NoitruPhieukhamvaovien.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan);
               var objphieukham = sqlQuery2.ExecuteSingle<NoitruPhieukhamvaovien>();
               if (objphieukham != null)
               {
                   // thong tin kham nhap vien  
                   txtDiaChiNguoiBaoTin.Text = Utility.sDbnull(objphieukham.DiachiBaotin); 
                   txtDiaChiNguoiBaoTin.Text = Utility.sDbnull(objphieukham.DiachiBaotin); 
                   txtDiaChiNguoiBaoTin.Text = Utility.sDbnull(objphieukham.DiachiBaotin); 



                   txtmaloaikcb.SetCode(Utility.sDbnull(objphieukham.MaLoaiKcb)); 
                   txtChandoanvaovien.Text = Utility.sDbnull(objphieukham.ChandoanVaovien);
                   txtLydovaovien.Text = objphieukham.LydoVaovien;
                   txtQuanlybenhly.Text = objphieukham.QuatrinhBenhly;
                   txtBanthan.Text = objphieukham.TsuBanThan;
                   txtGiadinh.Text = objphieukham.TsuGiaDinh;
                   txtToanthan.Text = objphieukham.KhamToanThan;
                   txtCacbophan.Text = objphieukham.KhamBophan;
                   txtTTKQLamSang.Text = objphieukham.KetquaLamsang;
                   txtDaXuLy.Text = objphieukham.ThuocDadung; 
                   cboTaiNan_TTich.SelectedValue = Utility.Int16Dbnull(objphieukham.TainanThuontich);
                   txtGhiChu.Text = Utility.sDbnull(objphieukham.GhiChu);
                   txtTenNguoiBaoTin.Text = Utility.sDbnull(objphieukham.NguoiBaotin);
                   txtDiaChiNguoiBaoTin.Text = Utility.sDbnull(objphieukham.DiachiBaotin);
                   txtDTNguoiBaoTin.Text = Utility.sDbnull(objphieukham.DienthoaiBaotin); 
                   // thong tin chỉ số sinh tồn 
                   txtMach.Text = Utility.sDbnull(objphieukham.ChisoMach, "");
                   txtNhietDo.Text = Utility.sDbnull(objphieukham.ChisoNhietdo, "");
                   txtHa.Text = Utility.sDbnull(objphieukham.ChisoHuyetap, "");
                   txtNhipTho.Text = Utility.sDbnull(objphieukham.ChisoNhiptho, "");
                   txtCannang.Text = Utility.sDbnull(objphieukham.ChisoCannang, "");
                   txtChieucao.Text = Utility.sDbnull(objphieukham.ChisoChieucao, "");
                   txtbmi.Text = Utility.sDbnull(objphieukham.ChisoBmi, "");
               }
               else
               {
                   var objChisoSinhton =
                      new Select().From(KcbChisoSinhton.Schema)
                          .Where(KcbChisoSinhton.Columns.MaLuotkham)
                          .IsEqualTo(objLuotkham.MaLuotkham)
                          .And(KcbChisoSinhton.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan)
                          .And(KcbChisoSinhton.Columns.LoaiDieutri)
                          .IsEqualTo(Utility.Int32Dbnull(loai_dieutri.BN_NGOAITRU))
                          .ExecuteSingle<KcbChisoSinhton>();
                   if (objChisoSinhton != null)
                   {
                       txtMach.Text = Utility.sDbnull(objChisoSinhton.Mach, "");
                       txtNhietDo.Text = Utility.sDbnull(objChisoSinhton.NhietDo, "");
                       txtHa.Text = Utility.sDbnull(objChisoSinhton.HuyetAp, "");
                       txtNhipTho.Text = Utility.sDbnull(objChisoSinhton.NhipTho, "");
                       txtCannang.Text = Utility.sDbnull(objChisoSinhton.CanNang, "");
                       txtChieucao.Text = Utility.sDbnull(objChisoSinhton.ChieuCao, "");
                       txtbmi.Text = Utility.sDbnull(objChisoSinhton.Bmi, "");
                   }

                   SqlQuery sqlQuery = new Select().From(KcbChandoanKetluan.Schema)
                                      .Where(KcbChandoanKetluan.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham)
                                       .And(KcbChandoanKetluan.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).OrderAsc(
                   KcbChandoanKetluan.Columns.NgayChandoan);
                   var objInfoCollection = sqlQuery.ExecuteAsCollection<KcbChandoanKetluanCollection>();
                   string chandoan = "";
                   string mabenh = "";
                   foreach (KcbChandoanKetluan objDiagInfo in objInfoCollection)
                   {
                       string icdName = "";
                       string icdCode = "";
                       GetChanDoan(Utility.sDbnull(objDiagInfo.MabenhChinh, ""),
                                   Utility.sDbnull(objDiagInfo.MabenhPhu, ""), ref icdName, ref icdCode);
                       chandoan += string.IsNullOrEmpty(objDiagInfo.Chandoan) ? icdName: Utility.sDbnull(objDiagInfo.Chandoan) + ", " + icdName;
                       mabenh += icdCode;
                   }
                   txtChandoanvaovien.Text = chandoan; 
                   DataSet ds = new noitru_nhapvien().KcbLaythongtinthuocKetquaCls(objLuotkham.MaLuotkham, Utility.Int32Dbnull(objLuotkham.IdBenhnhan));
                   DataTable dtThuoc = ds.Tables[0];
                   DataTable dtketqua = ds.Tables[1];

                   string[] query = (from thuoc in dtThuoc.AsEnumerable()
                                     let y = Utility.sDbnull(thuoc["ten_thuoc"])
                                     select y).ToArray();
                   string donthuoc = string.Join(";", query);
                   string[] querykq = (from kq in dtketqua.AsEnumerable()
                                       let y = Utility.sDbnull(kq["ketqua"])
                                       select y).ToArray();
                   string ketquaCls = string.Join("; ", querykq);

                   txtTTKQLamSang.Text = ketquaCls;
                   txtDaXuLy.Text = donthuoc;
               }
               if (!string.IsNullOrEmpty(objLuotkham.NgayNhapvien.ToString()))
               {
                   dtNgayNhapVien.Value = Convert.ToDateTime(objLuotkham.NgayNhapvien);
               }
               else
               {
                   dtNgayNhapVien.Value = THU_VIEN_CHUNG.GetSysDateTime();
               }
              
           }
           else
           {
               Utility.SetMsg(lblMsg, "Chưa chọn bệnh nhân để nhập viện", true);
           }
        }
        private void ModifyCommand()
        {
            try
            {
                cmdPHIEU_VAOVIEN.Enabled = Utility.Int32Dbnull(objLuotkham.TrangthaiNoitru, -1) > 0;
                cmdHUY_VAO_VIEN.Enabled = Utility.Int32Dbnull(objLuotkham.TrangthaiNoitru, -1) >= 1;

                cmdAccept.Tag = objLuotkham.TrangthaiNoitru == 0 ? "0" : "1";
                cmdAccept.Text = objLuotkham.TrangthaiNoitru == 0 ? "Nhập viện" : "Cập nhật";
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }

        }
        private bool InValiHuyVaoVien()
        {
            Utility.SetMsg(lblMsg, "", false);
            KcbLuotkham objKcbLuotkham = new Select().From(KcbLuotkham.Schema)
                .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham)
                .And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).ExecuteSingle<KcbLuotkham>();
            if (objKcbLuotkham != null && objKcbLuotkham.TrangthaiNoitru <=0)
            {
                Utility.SetMsg(lblMsg, "Bệnh nhân phải là bệnh nhân nội trú,Bạn mới có thể thực hiện việc hủy nội trú", true);
                return false;
            }
            if (objKcbLuotkham != null && objKcbLuotkham.TrangthaiNoitru >1)
            {
                Utility.SetMsg(lblMsg, "Bệnh nhân đã có dữ liệu nội trú nên không thể hủy nhập viện được. Mời bạn kiểm tra lại", true);
                return false;
            }
           
            NoitruPhanbuonggiuongCollection objNoitruPhanbuonggiuong = new Select().From(NoitruPhanbuonggiuong.Schema)
               .Where(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1)
               .And(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
            if (objNoitruPhanbuonggiuong != null && objNoitruPhanbuonggiuong.Count > 1)
            {
                Utility.SetMsg(lblMsg, "Bệnh nhân đã chuyển khoa hoặc chuyển giường nên bạn không thể hủy thông tin nhập viện", true);
                return false;
            }
            if (objNoitruPhanbuonggiuong != null && objNoitruPhanbuonggiuong.Count == 1 && Utility.Int32Dbnull(objNoitruPhanbuonggiuong[0].IdBuong, -1) > 0)
            {
                Utility.ShowMsg("Bệnh nhân đã phân buồng giường nên bạn không thể hủy thông tin nhập viện ", "Thông báo", MessageBoxIcon.Warning);
                return false;
            }
            
            
            NoitruTamung _NoitruTamung = new Select().From(NoitruTamung.Schema)
              .Where(NoitruTamung.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham)
              .And(NoitruTamung.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).ExecuteSingle<NoitruTamung>();
            if (_NoitruTamung != null)
            {
                Utility.SetMsg(lblMsg, "Bệnh nhân này đã đóng tiền tạm ứng , Bạn không thể hủy nhập viện", true);
                return false;
            }
            return true;
        }
        private void cmdHUY_VAO_VIEN_Click(object sender, EventArgs e)
        {
            try
            {
                Utility.SetMsg(lblMsg, "", false);
                if (!InValiHuyVaoVien()) return;
                if (
                    Utility.AcceptQuestion(
                        "Bạn có muốn thực hiện việc hủy nhập viện cho bệnh nhân nội trú không,\n Nếu hủy thì bệnh nhân sẽ trở lại ngoại trú,Thông tin gói dịch vụ nội trú sẽ bị xóa theo ?",
                        "Thông báo", true))
                {
                    if (objLuotkham != null)
                    {
                        ActionResult actionResult =
                            new noitru_nhapvien().Huynhapvien(
                                objLuotkham);
                        switch (actionResult)
                        {
                            case ActionResult.Success:
                                objLuotkham.TrangthaiNoitru = 0;
                                objLuotkham.SoBenhAn = string.Empty;
                                objLuotkham.NgayNhapvien = null;
                                objLuotkham.IdKhoanoitru = -1;
                                objLuotkham.MotaNhapvien = "";
                                objLuotkham.IdNhapvien = -1;
                                objLuotkham.Noitru = 0;
                                txtSoBenhAn.Clear();
                                new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.IdBacsikham).EqualTo(null)
                                    .Set(KcbDangkyKcb.Columns.TrangThai) .EqualTo(0)
                                    .Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(id_kham).Execute();
                                ModifyCommand();
                                Utility.SetMsg(lblMsg, "Bạn hủy nội trú cho bệnh nhân thành công", false);
                                break;
                            case ActionResult.Error:
                                Utility.SetMsg(lblMsg, "Lỗi trong quá trình hủy nội trú cho bệnh nhân", true);
                                break;
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            finally
            {
                ModifyCommand();
            }
        }

        private void InitData()
        {
            try
            { 
                txtmaloaikcb.Init(); 
                DataTable mDtKhoaNoitru = THU_VIEN_CHUNG.Laydanhmuckhoa("NOI", 0);
                txtKhoanoitru.Init(mDtKhoaNoitru,
                    new List<string>
                    {
                        DmucKhoaphong.Columns.IdKhoaphong,
                        DmucKhoaphong.Columns.MaKhoaphong,
                        DmucKhoaphong.Columns.TenKhoaphong
                    });
                txtbacsydieutri.Init(globalVariables.gv_dtDmucNhanvien,
                    new List<string>
                    {
                        DmucNhanvien.Columns.IdNhanvien,
                        DmucNhanvien.Columns.MaNhanvien,
                        DmucNhanvien.Columns.TenNhanvien
                    });
                if (globalVariables.gv_intIDNhanvien <= 0)
                {
                    txtbacsydieutri.SetId(-1);
                }
                else
                {
                    txtbacsydieutri.SetId(globalVariables.gv_intIDNhanvien);
                }
                if (globalVariables.IsAdmin)
                {
                    txtbacsydieutri.Enabled = true;
                }
                else
                {
                    txtbacsydieutri.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
           
        }
        private void frm_Nhapvien_Load(object sender, EventArgs e)
        {
            InitData();
            GetData();
            ModifyCommand();
            chkInNgaySauKhiNhapVien.Checked = PropertyLib._NoitruProperties.InphieuNhapvienNgaysaukhiNhapvien;
            chkThoatngaysaukhinhapvien.Checked = PropertyLib._NoitruProperties.ThoatNgaysaukhiNhapvienthanhcong;
            txtKhoanoitru.Focus();

        }
        private NoitruPhanbuonggiuong TaoBuonggiuong()
        {
            var objPatientDept = new NoitruPhanbuonggiuong();
            objPatientDept.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
            objPatientDept.IdBenhnhan = Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1);
            objPatientDept.IdKhoanoitru = Utility.Int16Dbnull(txtKhoanoitru.MyID, -1);
            objPatientDept.NgayTao = globalVariables.SysDate;
            objPatientDept.NgayVaokhoa = dtNgayNhapVien.Value;
            objPatientDept.IdKham = id_kham;
            objPatientDept.NguoiTao = globalVariables.UserName;
            objPatientDept.IdBacsiChidinh = globalVariables.gv_intIDNhanvien;
            objPatientDept.NoiTru = 1;
            objPatientDept.TrangthaiThanhtoan = 0;
            objPatientDept.TrangThai = 0;
            objPatientDept.DuyetBhyt = 0;
            objPatientDept.CachtinhSoluong = 0;
            objPatientDept.SoluongGio = 0;
            return objPatientDept;
        }
        private bool IsValidData()
        {
            Utility.SetMsg(lblMsg, "", false);
            Utility.ResetMessageError(errorProvider1);
            if (Utility.Int32Dbnull(txtKhoanoitru.MyID, -1) == -1)
            {
                Utility.SetMsg(lblMsg, "Bạn phải chọn mã loại khám chữa bệnh ", true);
                txtmaloaikcb.Focus();
                return false;
            }
            if (Utility.sDbnull(txtKhoanoitru.MyCode, "") == "")
            {
                Utility.SetMsg(lblMsg, "Bạn phải chọn khoa nội trú", true);
                txtKhoanoitru.Focus();
                return false;
            }
            var objNoitruPhanbuonggiuong = new Select().From(NoitruPhanbuonggiuong.Schema)
               .Where(NoitruPhanbuonggiuong.Columns.NoiTru).IsEqualTo(1)
               .And(NoitruPhanbuonggiuong.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham).ExecuteAsCollection<NoitruPhanbuonggiuongCollection>();
            if (objNoitruPhanbuonggiuong != null && objNoitruPhanbuonggiuong.Count > 1)
            {
                Utility.SetMsg(lblMsg, "Bệnh nhân đã chuyển khoa hoặc chuyển giường nên bạn không thể cập nhật lại thông tin nhập viện", true);
                return false;
            }
            SqlQuery sqlQuery2 = new Select().From(NoitruPhieudieutri.Schema)
              .Where(NoitruPhieudieutri.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham);
            if (sqlQuery2.GetRecordCount() > 0)
            {
                Utility.SetMsg(lblMsg, "Bệnh nhân đã có phiếu điều trị nên bạn không thể cập nhật lại thông tin nhập viện", true);
                return false;
            }
            if (objNoitruPhanbuonggiuong != null && objNoitruPhanbuonggiuong.Count == 1 && Utility.Int32Dbnull(objNoitruPhanbuonggiuong[0].IdBuong, -1) > 0)
            {
                Utility.ShowMsg("Bệnh nhân đã phân buồng giường nên bạn không thể cập nhật lại thông tin nhập viện", "Thông báo", MessageBoxIcon.Warning);
                return false;
            }
            objLuotkham = new Select().From(KcbLuotkham.Schema)
              .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham)
              .And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objLuotkham.IdBenhnhan).ExecuteSingle<KcbLuotkham>();

            if (objLuotkham != null && objLuotkham.TrangthaiNoitru > 1)
            {
                Utility.SetMsg(lblMsg, "Bệnh nhân đã có dữ liệu nội trú nên bạn không thể cập nhật lại thông tin nhập viện. Mời bạn kiểm tra lại ", true);
                return false;
            }
           
            return true;
        }

        private NoitruPhieukhamvaovien CreatePhieuKhamVaovien()
        {
            var objphieukhamvaovien = new NoitruPhieukhamvaovien();
            objphieukhamvaovien.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
            objphieukhamvaovien.IdBenhnhan = Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1);
            objphieukhamvaovien.IdKhoanoitru = Utility.Int32Dbnull(txtKhoanoitru.MyID, -1);  
            objphieukhamvaovien.IdBacsydieutri = Utility.Int32Dbnull(txtbacsydieutri.MyID, -1);  
            objphieukhamvaovien.GhiChu = Utility.sDbnull(txtGhiChu.Text, "");  
            objphieukhamvaovien.DienthoaiBaotin = Utility.sDbnull(txtDTNguoiBaoTin.Text, "");  
            objphieukhamvaovien.NguoiBaotin = Utility.sDbnull(txtTenNguoiBaoTin.Text, "");  
            objphieukhamvaovien.DiachiBaotin = Utility.sDbnull(txtDiaChiNguoiBaoTin.Text, "");  
            objphieukhamvaovien.LydoVaovien = Utility.sDbnull(txtLydovaovien.Text);
            objphieukhamvaovien.QuatrinhBenhly = Utility.sDbnull(txtQuanlybenhly.Text);
            objphieukhamvaovien.TsuBanThan = Utility.sDbnull(txtBanthan.Text);
            objphieukhamvaovien.TsuGiaDinh = Utility.sDbnull(txtGiadinh.Text);
            objphieukhamvaovien.KhamToanThan = Utility.sDbnull(txtToanthan.Text);
            objphieukhamvaovien.KhamBophan = Utility.sDbnull(txtCacbophan.Text);
            objphieukhamvaovien.ChandoanVaovien = Utility.sDbnull(txtChandoanvaovien.Text);
            objphieukhamvaovien.KetquaLamsang = Utility.sDbnull(txtTTKQLamSang.Text);
            objphieukhamvaovien.DaXuly = Utility.sDbnull(txtDaXuLy.Text);
            objphieukhamvaovien.MaLoaiKcb = Utility.sDbnull(txtmaloaikcb.MyCode, "");
            objphieukhamvaovien.IdKham = Utility.Int32Dbnull(id_kham, -1);
            objphieukhamvaovien.ChisoMach = Utility.sDbnull(txtMach.Text);
            objphieukhamvaovien.ChisoNhietdo = Utility.sDbnull(txtNhietDo.Text);
            objphieukhamvaovien.ChisoHuyetap = Utility.sDbnull(txtNhipTho.Text);
            objphieukhamvaovien.ChisoNhiptho = Utility.sDbnull(txtNhipTho.Text);
            objphieukhamvaovien.ChisoCannang = Utility.sDbnull(txtCannang.Text);
            objphieukhamvaovien.ChisoChieucao = Utility.sDbnull(txtChieucao.Text);
            objphieukhamvaovien.ChisoBmi = Utility.sDbnull(txtbmi.Text);

            return objphieukhamvaovien;
        }
        /// <summary>
        /// hàm thuwchj hiện việc nhập viện không có gói, gói sẽ là nulll cho bệnh nhân
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdAccept_Click(object sender, EventArgs e)
        {
            try
            {
                Utility.SetMsg(lblMsg, "", false);
                if (!IsValidData()) return;
                NoitruPhieukhamvaovien objPhieukhamvaovien = CreatePhieuKhamVaovien();
                objLuotkham.SoBenhAn = Utility.sDbnull(txtSoBenhAn.Text);
                objLuotkham.MotaNhapvien = Utility.DoTrim(txtGhiChu.Text);
                ActionResult actionResult = new noitru_nhapvien().Nhapvien(TaoBuonggiuong(), objPhieukhamvaovien, objLuotkham, null);
                switch (actionResult)
                {
                    case ActionResult.Success:
                        txtSoBenhAn.Text = Utility.sDbnull(objLuotkham.SoBenhAn, "");
                        objLuotkham.IdKhoanoitru = Utility.Int16Dbnull(txtKhoanoitru.MyID, -1);
                        objLuotkham.TrangthaiNoitru = 1;
                        objLuotkham.SoBenhAn = Utility.sDbnull(txtSoBenhAn.Text);
                        objLuotkham.NgayNhapvien = dtNgayNhapVien.Value;
                        objLuotkham.MotaNhapvien = Utility.DoTrim(txtGhiChu.Text);
                        b_Cancel = true;
                        Utility.SetMsg(lblMsg,
                            Utility.sDbnull(cmdAccept.Tag, "0") == "0"
                                ? "Bạn thực hiện nhập viện cho bệnh nhân thành công"
                                : "Bạn thực hiện cập nhật khoa nội trú cho bệnh nhân thành công", false);
                        // this.Close();
                        if (chkInNgaySauKhiNhapVien.Checked)
                        {
                            IN_PHIEU_KHAM_VAO_VIEN();
                        }
                        new Update(KcbDangkyKcb.Schema).Set(KcbDangkyKcb.Columns.IdBacsikham).EqualTo(globalVariables.gv_intIDNhanvien)
                            .Set(KcbDangkyKcb.Columns.TrangThai).EqualTo(1)
                            .Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(id_kham).Execute();
                        if (chkThoatngaysaukhinhapvien.Checked) this.Close();
                        break;
                    case ActionResult.Error:
                        Utility.SetMsg(lblMsg, "Lỗi trong quá trình nhập viện ", true);
                        break;
                    case ActionResult.ExistedRecord:
                        Utility.SetMsg(lblMsg, "Bệnh nhân đã thanh toán, Mời bạn xem lại ", true);
                        break;

                }
            }
            catch (Exception ex)
            {
                Utility.sDbnull("Lỗi:" + ex.Message);
            }

            finally
            {
                ModifyCommand();
            }
        }
        private  void IN_PHIEU_KHAM_VAO_VIEN()
        {
           
        }
        private void GetChanDoan(string icdChinh, string idcPhu, ref string icdName, ref string icdCode)
        {
            try
            {
                List<string> lstICD = icdChinh.Split(',').ToList();
                DmucBenhCollection list =
                    new DmucBenhController().FetchByQuery(
                        DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, lstICD));
                foreach (DmucBenh _item in list)
                {
                    icdName += _item.TenBenh + ";";
                    icdCode += _item.MaBenh + ";";
                }
                lstICD = idcPhu.Split(',').ToList();
                list =
                    new DmucBenhController().FetchByQuery(
                        DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, lstICD));
                foreach (DmucBenh item in list)
                {
                    icdName += item.TenBenh + ";";
                    icdCode += item.MaBenh + ";";
                }
                if (icdName.Trim() != "") icdName = icdName.Substring(0, icdName.Length - 1);
                if (icdCode.Trim() != "") icdCode = icdCode.Substring(0, icdCode.Length - 1);
            }
            catch(Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void chkInNgaySauKhiNhapVien_CheckedChanged(object sender, EventArgs e)
        {
            PropertyLib._NoitruProperties.InphieuNhapvienNgaysaukhiNhapvien = chkInNgaySauKhiNhapVien.Checked;
            PropertyLib.SaveProperty(PropertyLib._NoitruProperties);
        }

        private void cmdConfig_Click(object sender, EventArgs e)
        {
            try
            {
                var properties = new frm_Properties(PropertyLib._NoitruProperties);
                properties.ShowDialog();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        
        }
    }
}
