using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.GridEX;
using SubSonic;
using VMS.HIS.GoiKham.Forms;
using VNS.HIS.DAL;
using VNS.HIS.UI.Classess;
using VNS.HIS.UI.Forms.Dungchung;
using VNS.HIS.UI.Forms.Dungchung.UCs;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.HIS.UI.NOITRU;
using AggregateFunction = Janus.Windows.GridEX.AggregateFunction;
using System.IO;
using VNS.Libs;
using VNS.Properties;
using VNS.HIS.BusRule.Classes;
using System.Drawing.Printing;
using VNS.HIS.Classes;
using VNS.HIS.UI.Baocao;
using VNS.HIS.UI.THANHTOAN;
using VNS.HIS.UI.Forms.Cauhinh;
namespace VNS.HIS.UI.NGOAITRU
{
    public partial class frm_KCB_DSACH_BNHAN : BaseForm
    {
        KCB_CHIDINH_CANLAMSANG _KCB_CHIDINH_CANLAMSANG = new KCB_CHIDINH_CANLAMSANG();
        KCB_DANGKY _KCB_DANGKY = new KCB_DANGKY();
        private DataTable m_dtDanhsachDichvuKCB = new DataTable();
        private DataTable m_dtPatient=new DataTable();
        private DataTable m_PhongKham = new DataTable();
        private DataTable m_kieuKham;
        private DataTable m_dtChiDinhCLS = new DataTable();
        private bool m_blnHasloaded = false;
        string Args = "ALL";
        private string kieukham = "ALL";
        public frm_KCB_DSACH_BNHAN(string Args)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            this.Args = Args;
            List<string> listKieukham = Args.Split(';').ToList();
            foreach (var row in listKieukham)
            {
                kieukham = kieukham + "," + row.Split('-')[1];
            }
            this.InitTrace();
            this.KeyPreview = true;
            dtmFrom.Value = globalVariables.SysDate;
            dtmTo.Value = globalVariables.SysDate;
            grdList.RootTable.Columns["CHON"].Visible = kieukham.Contains("MAU");
            cmdchidinhhangloat.Visible = kieukham.Contains("MAU");
            InitEvents();
            CauHinh();
            cmdCauhinh.Visible = globalVariables.IsAdmin;
        }
        void InitEvents()
        {
            this.txtPatientCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPatientCode_KeyDown);
            this.txtPatient_ID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPatient_ID_KeyDown);
            this.cmdTimKiem.Click += new System.EventHandler(this.cmdTimKiem_Click);

            grdList.SelectionChanged += new EventHandler(grdList_SelectionChanged);
            grdList.MouseDoubleClick += grdList_MouseDoubleClick;
            this.grdRegExam.ColumnButtonClick += new Janus.Windows.GridEX.ColumnActionEventHandler(this.grdRegExam_ColumnButtonClick);
            this.grdRegExam.SelectionChanged += new System.EventHandler(this.grdRegExam_SelectionChanged);
           

            this.cmdThemMoiBN.Click += new System.EventHandler(this.cmdThemMoiBN_Click);
            this.cmdSuaThongTinBN.Click += new System.EventHandler(this.cmdSuaThongTinBN_Click);
            this.cmdThemLanKham.Click += new System.EventHandler(this.cmdThemLanKham_Click);
            this.cmdXoaBenhNhan.Click += new System.EventHandler(this.cmdXoaBenhNhan_Click);
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            
            this.cboKieuKham.ValueChanged += new System.EventHandler(this.cboKieuKham_ValueChanged);
            this.cmdAddDvuKCB.Click += new System.EventHandler(this.cmdAddDvuKCB_Click);
            this.lblPhuThu.TextChanged += new System.EventHandler(this.lblPhuThu_TextChanged);
            this.lblDonGia.TextChanged += new System.EventHandler(this.lblDonGia_TextChanged);
            this.lblDonGia.Click += new System.EventHandler(this.lblDonGia_Click);
            this.cmdThanhToanKham.Click += new System.EventHandler(this.cmdThanhToanKham_Click);
            this.cmdInPhieuKham.Click += new System.EventHandler(this.cmdInPhieuKham_Click);
            this.cmdXoaKham.Click += new System.EventHandler(this.cmdXoaKham_Click);

            this.grdAssignDetail.CellValueChanged += new Janus.Windows.GridEX.ColumnActionEventHandler(this.grdAssignDetail_CellValueChanged);
            this.grdAssignDetail.FormattingRow += new Janus.Windows.GridEX.RowLoadEventHandler(this.grdAssignDetail_FormattingRow);
            this.grdAssignDetail.ColumnHeaderClick += new Janus.Windows.GridEX.ColumnActionEventHandler(this.grdAssignDetail_ColumnHeaderClick);
            this.grdAssignDetail.SelectionChanged += new System.EventHandler(this.grdAssignDetail_SelectionChanged);
            this.txtTongChiPhi.TextChanged += new System.EventHandler(this.txtTongChiPhi_TextChanged);
            this.cmdXoaChiDinh.Click += new System.EventHandler(this.cmdXoaChiDinh_Click);
            this.cmdSuaChiDinh.Click += new System.EventHandler(this.cmdSuaChiDinh_Click);
            this.cmdThemChiDinh.Click += new System.EventHandler(this.cmdThemChiDinh_Click);
           
            this.chkByDate.CheckedChanged += new System.EventHandler(this.chkByDate_CheckedChanged);
           
            this.cmdCauhinh.Click += new System.EventHandler(this.cmdCauhinh_Click);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_KCB_DSACH_BNHAN_FormClosing);
            this.Load += new System.EventHandler(this.frm_KCB_DSACH_BNHAN_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_KCB_DSACH_BNHAN_KeyDown);
            txtPhongkham._OnSelectionChanged+=new UCs.AutoCompleteTextbox.OnSelectionChanged(txtPhongkham__OnSelectionChanged);
            txtKieuKham._OnSelectionChanged+=new UCs.AutoCompleteTextbox.OnSelectionChanged(txtKieuKham__OnSelectionChanged);
            txtExamtypeCode._OnSelectionChanged += new VNS.HIS.UCs.AutoCompleteTextbox.OnSelectionChanged(txtExamtypeCode__OnSelectionChanged);
            mnuMaDVu.Click += new EventHandler(mnuMaDVu_Click);

            cboKieuin.SelectedIndexChanged += new EventHandler(cboKieuin_SelectedIndexChanged);
            chkInsaukhiluu.CheckedChanged += new EventHandler(chkInsaukhiluu_CheckedChanged);
            cboPrintPreview.SelectedIndexChanged += new EventHandler(cboPrintPreview_SelectedIndexChanged);
            cboLaserPrinters.SelectedIndexChanged += new EventHandler(cboLaserPrinters_SelectedIndexChanged);
            cboA4.SelectedIndexChanged += new EventHandler(cboA4_SelectedIndexChanged);

            cmdInBienlai.Click += new EventHandler(cmdInlaihoadon_Click);
            cmdInhoadon.Click += new EventHandler(cmdInhoadon_Click);

            cmdPrintAssign.Click += new EventHandler(cmdPrintAssign_Click);

        }

        void grdList_MouseDoubleClick(object sender, MouseEventArgs e)
        {
           // cmdSuaThongTinBN.PerformClick();
        }

        void cmdPrintAssign_Click(object sender, EventArgs e)
        {
            try
            {
                string  mayin="";
                int vAssignId = Utility.Int32Dbnull(grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), -1);
                string vAssignCode = Utility.sDbnull(grdAssignDetail.GetValue(KcbChidinhcl.Columns.MaChidinh), -1);
                var nhomcls = new List<string>();
                foreach (GridEXRow gridExRow in grdAssignDetail.GetDataRows())
                {
                    if (Utility.Int64Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value) == vAssignId)
                        if (!nhomcls.Contains(Utility.sDbnull(gridExRow.Cells["nhom_in_cls"].Value)))
                        {
                            nhomcls.Add(Utility.sDbnull(gridExRow.Cells["nhom_in_cls"].Value));
                        }
                }
                string nhomincls = "ALL";
                if (cboServicePrint.SelectedIndex > 0)
                {
                    nhomincls = Utility.sDbnull(cboServicePrint.SelectedValue, "ALL");
                    if (nhomincls == "-1")
                    {
                        nhomincls = "DV";
                    }

                }
                if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THAMKHAM_INTACHTOANBO_CLS", "0", false) == "1" &&
                   chkIntach.Checked && cboServicePrint.SelectedIndex <= 0)
                {
                    KcbInphieu.InTachToanBoPhieuCls((int)objLuotkham.IdBenhnhan,
                        objLuotkham.MaLuotkham, vAssignId,
                        vAssignCode, nhomcls,
                        cboServicePrint.SelectedIndex, chkIntach.Checked,
                        ref mayin);
                }
                else
                {
                    KcbInphieu.InphieuChidinhCls((int)objLuotkham.IdBenhnhan, objLuotkham.MaLuotkham,
                        vAssignId,
                        vAssignCode, nhomincls, cboServicePrint.SelectedIndex,
                        chkIntach.Checked,
                        ref mayin);
                }
                //KcbInphieu.InphieuChidinhCls((int)objLuotkham.IdBenhnhan, objLuotkham.MaLuotkham, vAssignId, vAssignCode, nhomincls, cboServicePrint.SelectedIndex, chkIntach.Checked, ref mayin);
                if (mayin != "") cboLaserPrinters.Text = mayin;
            }
            catch(Exception ex)
            {
                Utility.CatchException(ex);
            }
        }

        void cmdInhoadon_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Utility.isValidGrid(grdRegExam)) return;
                int paymentId = Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdThanhtoan].Value);
                InHoadon(paymentId);
            }
            catch
            { }
        }

        void cmdInlaihoadon_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Utility.isValidGrid(grdRegExam)) return;
                int Payment_Id = Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdThanhtoan].Value);
                new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, Payment_Id, objLuotkham);
            }
            catch
            { }
        }

       

    
        void cboA4_SelectedIndexChanged(object sender, EventArgs e)
        {

            PropertyLib._MayInProperties.CoGiayInBienlai = cboA4.SelectedIndex == 0 ? Papersize.A4 : Papersize.A5;
            PropertyLib.SaveProperty(PropertyLib._KCBProperties);
        }

        void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            PropertyLib._MayInProperties.TenMayInPhieuKCB = cboLaserPrinters.Text;
            PropertyLib.SaveProperty(PropertyLib._KCBProperties);
        }

        void cboPrintPreview_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            PropertyLib._MayInProperties.PreviewPhieuKCB = cboPrintPreview.SelectedIndex == 0;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

        void chkInsaukhiluu_CheckedChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            PropertyLib._MayInProperties.InPhieuKCBsaukhiluu = chkInsaukhiluu.Checked;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

        void cboKieuin_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            PropertyLib._MayInProperties.KieuInPhieuKCB = cboKieuin.SelectedIndex == 0 ? KieuIn.Innhiet : KieuIn.InLaser;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

        void txtExamtypeCode__OnSelectionChanged()
        {
            cboKieuKham.Text = txtMyNameEdit.Text;
        }

        void mnuMaDVu_Click(object sender, EventArgs e)
        {
            PropertyLib._KCBProperties.GoMaDvu = mnuMaDVu.Checked;
            pnlKieuPhongkham.Visible = !PropertyLib._KCBProperties.GoMaDvu;
            pnlGoMaDvu.Visible = PropertyLib._KCBProperties.GoMaDvu;
            PropertyLib.SaveProperty(PropertyLib._KCBProperties);
        }

        void txtPhongkham__OnSelectionChanged()
        {
            AutoLoadKieuKham();
        }

        void txtKieuKham__OnSelectionChanged()
        {
            AutoLoadKieuKham();
        }
        private void AutoLoadKieuKham()
        {
            try
            {
                if (Utility.Int32Dbnull(txtIDKieuKham, -1) == -1 || Utility.Int32Dbnull(txtIDPkham, -1) == -1)
                {
                    cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
                    cboKieuKham.SelectedIndex = -1;
                }
                DataRow[] arrDr =
                     m_dtDanhsachDichvuKCB.Select(DmucDoituongkcb.Columns.MaDoituongKcb + "='ALL' OR " + DmucDoituongkcb.Columns.MaDoituongKcb + "='" + MA_DTUONG +"' AND " + DmucKieukham.Columns.IdKieukham + "=" +
                                                  txtIDKieuKham.Text.Trim() + " AND " + DmucDichvukcb.Columns.IdPhongkham + "=" + txtIDPkham.Text.Trim());
                if (arrDr.Length <= 0)
                {
                    cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
                    cboKieuKham.SelectedIndex = -1;
                }
                else
                {
                    cboKieuKham.Text = arrDr[0][DmucDichvukcb.Columns.TenDichvukcb].ToString();
                }
            }
            catch
            {
            }
        }
        private void CauHinh()
        {
            
            if (PropertyLib._KCBProperties != null)
            {
               
                cmdThanhToanKham.Enabled = PropertyLib._KCBProperties.Chophepthanhtoan;
                cmdThanhToanKham.Visible = cmdThanhToanKham.Enabled;
                grdRegExam.RootTable.Columns["colThanhtoan"].Visible = PropertyLib._KCBProperties.Chophepthanhtoan && (PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Trenluoi || PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Cahai);
                grdRegExam.RootTable.Columns["colDelete"].Visible = PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Trenluoi || PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Cahai;
                grdRegExam.RootTable.Columns["colIn"].Visible = PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Trenluoi || PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Cahai;
                pnlnutchucnang.Visible = PropertyLib._KCBProperties.Kieuhienthi != Kieuhienthi.Trenluoi;
                pnlnutchucnang.Height = PropertyLib._KCBProperties.Kieuhienthi == Kieuhienthi.Trenluoi ? 0 : 33;
                tabPageChiDinh.TabVisible = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_CHOPHEP_CHIDINH_KHONGQUAPHONGKHAM","0",false)=="1";
                tabChiDinh.Width = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_CHOPHEP_CHIDINH_KHONGQUAPHONGKHAM", "0", false) == "0" ? 0 : PropertyLib._KCBProperties.Chieurong;
                pnlKieuPhongkham.Visible = !PropertyLib._KCBProperties.GoMaDvu;
                pnlGoMaDvu.Visible = PropertyLib._KCBProperties.GoMaDvu;
                mnuMaDVu.Checked = PropertyLib._KCBProperties.GoMaDvu;
                cboA4.Text = PropertyLib._MayInProperties.CoGiayInBienlai == Papersize.A4 ? "A4" : "A5";
                cboPrintPreview.SelectedIndex = PropertyLib._MayInProperties.PreviewPhieuKCB ? 0 : 1;
                cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
                cboKieuin.SelectedIndex = PropertyLib._MayInProperties.KieuInPhieuKCB == KieuIn.Innhiet ? 0 : 1;
                chkInsaukhiluu.Checked = PropertyLib._MayInProperties.InPhieuKCBsaukhiluu;
                cboA4Cls.Text = PropertyLib._MayInProperties.CoGiayInCLS == Papersize.A4 ? "A4" : "A5";
                cboPrintPreviewCLS.SelectedIndex = PropertyLib._MayInProperties.PreviewInCLS ? 0 : 1;
                if (!globalVariables.IsAdmin)
                {
                    Tabpagedangky.TabVisible = !PropertyLib._KCBProperties.AnTabPhongKham;
                }
                tablichsu.TabVisible = Utility.Coquyen("quyen_tiepdon_xemlichsukham");
            }
            mnuUpdateMaBenhAn.Visible =
                mnuUpdateMaBenhNhan.Visible = mnuUpdateMalankham.Visible = mnuupdatengaykham.Visible = Utility.Coquyen("tiepdon_update_thongtinbenhnhan");
        }
        private void chkByDate_CheckedChanged(object sender, EventArgs e)
        {
            dtmTo.Enabled = dtmFrom.Enabled = chkByDate.Checked;
        }
        void TimKiemThongTin(bool theongay)
        {
            try
            {
                int Hos_status = -1;
                int trangthaikham = -1;
                DateTime tuNgay = dtmFrom.Value;
                DateTime denNgay = dtmTo.Value;
                if (!theongay)
                {
                    tuNgay  = new DateTime(1990,01,01);
                }
                //if (radNgoaiTru.Checked) Hos_status = 0;
                //if (radNoiTru.Checked) Hos_status = 1;
                Hos_status = Utility.Int16Dbnull(cboNoiNgoai.SelectedValue,-1);
                trangthaikham = Utility.Int16Dbnull(cbotrangthai.SelectedValue, -1);
                m_dtPatient = _KCB_DANGKY.KcbTiepdonTimkiemBenhnhan(tuNgay,denNgay,
                                                     Utility.Int32Dbnull(cboObjectType.SelectedValue, -1), Hos_status,
                                                     Utility.sDbnull(txtPatientName.Text),
                                                     Utility.Int32Dbnull(txtPatient_ID.Text, -1),
                                                     Utility.sDbnull(txtPatientCode.Text),
                                                     "", Utility.sDbnull(txtdienthoai.Text,""), globalVariables.MA_KHOA_THIEN, 0, (byte)100, kieukham, trangthaikham);
                Utility.SetDataSourceForDataGridEx(grdList, m_dtPatient, true, true, "1=1", "");
                //Utility.SetMsg(lblTongSo, string.Format("&Tổng số bản ghi :{0}", m_dtPatient.Rows.Count), true);
                if (grdList.GetDataRows().Length <= 0)
                    _mDtDangkyPhongkham.Rows.Clear();
                UpdateGroup();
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
        void UpdateGroup()
        {
            try
            {
                var counts = m_dtPatient.AsEnumerable().GroupBy(x => x.Field<string>("ma_doituong_kcb"))
                    .Select(g => new { g.Key, Count = g.Count() });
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
                    var gridExGroup = new GridEXGroup(gridExColumn);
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
        /// <summary>
        /// hàm thực hiện viecj tìm kiếm thông tin 
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdTimKiem_Click(object sender, EventArgs e)
        {
            TimKiemThongTin(true);
        }
        /// <summary>
        /// hàm thực hiện việc thoát Form hiện tại
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool _allowTextChanged;
        void NapThongtinDichvuKcb()
        {
            bool oldStatus = _allowTextChanged;
            try
            {
                _allowTextChanged = false;
                cboKieuKham.DataSource = null;
                //Khởi tạo danh mục Loại khám
                string objecttypeCode = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaDoituongKcb));
                m_dtDanhsachDichvuKCB = THU_VIEN_CHUNG.LayDsach_Dvu_KCB(objecttypeCode,this.Args.Split('-')[1], -1);
                Get_KIEUKHAM(objecttypeCode);
                Get_PHONGKHAM(objecttypeCode);
                AutocompleteMaDvu();
                AutocompletePhongKham();
                AutocompleteKieuKham();
                int idGoikham = Utility.Int32Dbnull(cboDanhSachGoi.SelectedValue);
                if (idGoikham > 0)
                {
                    m_dtDanhsachDichvuKCB = THU_VIEN_CHUNG.LayDsach_Dvu_KCB("DV", this.Args.Split('-')[1], -1);
                    ThemTrangThaiTrongGoi(m_dtDanhsachDichvuKCB, idGoikham);
                    m_dtDanhsachDichvuKCB.DefaultView.RowFilter = "id_goi = " + idGoikham;
                } 
                m_dtDanhsachDichvuKCB.AcceptChanges();
                cboKieuKham.DataSource = m_dtDanhsachDichvuKCB.DefaultView;
                cboKieuKham.DataMember = DmucDichvukcb.Columns.IdDichvukcb;
                cboKieuKham.ValueMember = DmucDichvukcb.Columns.IdDichvukcb;
                cboKieuKham.DisplayMember = DmucDichvukcb.Columns.TenDichvukcb;
                //   cboKieuKham.Visible = globalVariables.UserName == "ADMIN";
                if (m_dtDanhsachDichvuKCB == null || m_dtDanhsachDichvuKCB.Columns.Count <= 0) return;
                _allowTextChanged = true;
                // Lọc tìm kiếm dịch vụ trong gói
               
                if (m_dtDanhsachDichvuKCB.Rows.Count == 1 )
                {
                    cboKieuKham.SelectedIndex = 0;

                }
                _allowTextChanged = oldStatus;

            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }
        private void ThemTrangThaiTrongGoi(DataTable dt, int idGoiDvu)
        {
            try
            {
                if (!dt.Columns.Contains("TRONG_GOI"))
                {
                    dt.Columns.Add("TRONG_GOI", typeof(int));
                }
                if (!dt.Columns.Contains("id_goi"))
                {
                    dt.Columns.Add("id_goi");
                }
                var dtKhamHieuLuc = SPs.GoiLayLoaiKhamHieuLuc(idGoiDvu,
                                                                  Utility.Int32Dbnull(grdList.GetValue("id_benhnhan"))).GetDataSet().Tables[0];
                var lstKhamId =
                    (from dr in dtKhamHieuLuc.AsEnumerable() select Utility.Int32Dbnull(dr["id_chitiet_dichvu"])).ToList();
                foreach (DataRow row in dt.Rows)
                {
                    var examTypeId = Utility.Int32Dbnull(row["id_dichvukcb"]);
                    if (lstKhamId.Contains(examTypeId))
                    {
                        row["TRONG_GOI"] = 1;
                        row["id_goi"] = idGoiDvu;
                    }
                    else
                    {
                        row["TRONG_GOI"] = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void Get_PHONGKHAM(string MA_DTUONG)
        {
            m_PhongKham = THU_VIEN_CHUNG.Get_PHONGKHAM(MA_DTUONG);
        }

        private void Get_KIEUKHAM(string MA_DTUONG)
        {
            m_kieuKham = THU_VIEN_CHUNG.Get_KIEUKHAM(MA_DTUONG, -1);
        }
        /// <summary>
        /// hàm thực hiện việc load thông tin của tiếp đón lên
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frm_KCB_DSACH_BNHAN_Load(object sender, EventArgs e)
        {
            ModifyCommand();
            DataTable dtNhomin =  THU_VIEN_CHUNG.LayDulieuDanhmucChung("NHOM_INPHIEU_CLS", true);
            DataBinding.BindDataCombox(cboServicePrint, dtNhomin, DmucChung.Columns.Ma, DmucChung.Columns.Ten, "Tất cả", true);
            if (cboServicePrint.Items.Count > 0) cboServicePrint.SelectedIndex = 0;
            _allowTextChanged = true;
        //    mnuupdatengaykham.Visible = Utility.Coquyen("kcb_suathongtin_benhnhan");
            LayDsach_DoituongKCB();
            LayThongtinDVu_KCB();
            cboNoiNgoai.SelectedIndex = 0;
            TimKiemThongTin(true);
            AutoloadSaveAndPrintConfig();
            ModifyButtonCommandRegExam();
            LoadLaserPrinters();
            LoadLaserPrintersCLS();
            m_blnHasloaded = true;
        }
        private void LoadLaserPrinters()
        {
            if (string.IsNullOrEmpty(PropertyLib._MayInProperties.TenMayInPhieuKCB))
            {
                PropertyLib._MayInProperties.TenMayInPhieuKCB = Utility.GetDefaultPrinter();
                m_strDefaultLazerPrinterName = Utility.sDbnull(PropertyLib._MayInProperties.TenMayInPhieuKCB);
            }
            if (PropertyLib._KCBProperties != null)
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
                catch (Exception exception)
                {
                    Utility.ShowMsg("Lỗi:" + exception.Message);
                }
                finally
                {
                    m_strDefaultLazerPrinterName = Utility.sDbnull(PropertyLib._MayInProperties.TenMayInPhieuKCB);
                    cboLaserPrinters.Text = m_strDefaultLazerPrinterName;
                }
            }
            if (File.Exists(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt"))
            {
                chkIntach.Checked =
                    Convert.ToInt16(File.ReadAllText(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt")) ==
                    1
                        ? true
                        : false;
            }
        }
        private void LayThongtinDVu_KCB()
        {
            try
            {
            m_dtDanhsachDichvuKCB = THU_VIEN_CHUNG.LayDsach_Dvu_KCB("ALL",this.Args.Split('-')[1], -1);
            m_kieuKham= THU_VIEN_CHUNG.Get_KIEUKHAM("ALL",-1);
            m_PhongKham= THU_VIEN_CHUNG.Get_PHONGKHAM("ALL");
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:"+ exception.Message);
            }
        }
        private void AutocompleteMaDvu()
        {
            DataRow[] arrDr = null;
            try
            {
                if (m_dtDanhsachDichvuKCB == null) return;
                if (!m_dtDanhsachDichvuKCB.Columns.Contains("ShortCut"))
                    m_dtDanhsachDichvuKCB.Columns.Add(new DataColumn("ShortCut", typeof(string)));
                arrDr = m_dtDanhsachDichvuKCB.Select(DmucDoituongkcb.Columns.MaDoituongKcb + "='ALL' OR " + DmucDoituongkcb.Columns.MaDoituongKcb + "='" + MA_DTUONG + "'");
                if (arrDr.Length <= 0)
                {
                    this.txtExamtypeCode.AutoCompleteList = new List<string>();
                    return;
                }
                txtExamtypeCode.Init(m_dtDanhsachDichvuKCB, new List<string>() { DmucDichvukcb.Columns.IdDichvukcb, DmucDichvukcb.Columns.MaDichvukcb, DmucDichvukcb.Columns.TenDichvukcb });
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

       
        private void AutocompletePhongKham()
        {
            try
            {
                if (m_PhongKham == null) return;
                if (!m_PhongKham.Columns.Contains("ShortCut"))
                    m_PhongKham.Columns.Add(new DataColumn("ShortCut", typeof(string)));
                txtPhongkham.Init(m_PhongKham, new List<string>() { DmucKhoaphong.Columns.IdKhoaphong, DmucKhoaphong.Columns.MaKhoaphong, DmucKhoaphong.Columns.TenKhoaphong });
            }
            catch
            {
            }
            finally
            {

            }
        }

        private void AutocompleteKieuKham()
        {
            try
            {
                if (m_kieuKham == null) return;
                if (!m_kieuKham.Columns.Contains("ShortCut"))
                    m_kieuKham.Columns.Add(new DataColumn("ShortCut", typeof(string)));
                txtKieuKham.Init(m_kieuKham, new List<string>() { DmucKieukham.Columns.IdKieukham, DmucKieukham.Columns.MaKieukham, DmucKieukham.Columns.TenKieukham });
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }
        private void LayDsach_DoituongKCB()
        {
            DataBinding.BindDataCombobox(cboObjectType, globalVariables.gv_dtDoituong,
                                       DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Chọn đối tượng---", true);
        }

        private void LoadChiDinh()
        {
            string maLuotkham = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
            int patientId = Utility.Int32Dbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
            m_dtChiDinhCLS =_KCB_DANGKY.LayChiDinhCLS_KhongKham(maLuotkham, patientId, 200);
            Utility.SetDataSourceForDataGridEx(grdAssignDetail,m_dtChiDinhCLS,false,true,"1=1","");
            UpdateWhanChanged();
            ModifycommandAssignDetail();
        }
        private DataTable _mDtDangkyPhongkham=new DataTable();
        private void BindRegExam()
        {
            string maLuotkham = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
            int patientId = Utility.Int32Dbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
            _mDtDangkyPhongkham = _KCB_DANGKY.LayDsachDvuKCB(maLuotkham, patientId);
            Utility.SetDataSourceForDataGridEx(grdRegExam, _mDtDangkyPhongkham, false, true, "", KcbDangkyKcb.Columns.IdKham + " desc");
           
        }
        private void UpdateWhanChanged()
        {
            foreach (GridEXRow gridExRow in grdAssignDetail.GetDataRows())
            {
                if(gridExRow.RowType==RowType.Record)
                {
                    gridExRow.BeginEdit();
                    gridExRow.Cells["TT"].Value =
                        Utility.DecimaltoDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.DonGia].Value, 0)*
                        Utility.Int32Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.SoLuong].Value);

                }
            }
            grdList.UpdateData();
            m_dtChiDinhCLS.AcceptChanges();
            UpdateSumOfChiDinh();
        }

        private void UpdateSumOfChiDinh()
        {
            Janus.Windows.GridEX.GridEXColumn gridExColumn = grdAssignDetail.RootTable.Columns["TT"];
            Janus.Windows.GridEX.GridEXColumn gridExColumnPhuThu = grdAssignDetail.RootTable.Columns[KcbChidinhclsChitiet.Columns.PhuThu];
            decimal Thanhtien = Utility.DecimaltoDbnull(grdAssignDetail.GetTotal(gridExColumn, AggregateFunction.Sum));
            decimal phuthu = Utility.DecimaltoDbnull(grdAssignDetail.GetTotal(gridExColumnPhuThu, AggregateFunction.Sum));

            txtTongChiPhi.Text = Utility.sDbnull(Thanhtien);// + phuthu);
        }
        string MA_DTUONG = "DV";
        private void grdList_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (!Utility.isValidGrid(grdList))
                {
                    if (_mDtDangkyPhongkham != null) _mDtDangkyPhongkham.Clear();
                    objLuotkham = null;
                    return;
                }
                if (grdList.CurrentRow != null)
                {
                    objLuotkham = CreatePatientExam();
                    MA_DTUONG = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaDoituongKcb));
                    txtKieuKham._Text = "";
                    txtPhongkham._Text = "";
                    txtIDKieuKham.Text = "-1";
                    txtIDPkham.Text = "-1";
                    cboKieuKham.Text = "CHỌN PHÒNG KHÁM";
                    cboKieuKham.SelectedIndex = -1;
                    LoadDanhSachGoi();
                    NapThongtinDichvuKcb();
                    cboKieuKham_SelectedIndexChanged(cboKieuKham, new EventArgs());
                    BindRegExam();
                    LoadChiDinh();
                    if (objLuotkham != null && tablist.SelectedTab == tablichsu)
                    {
                        if (kieukham.Contains("KTC"))
                        {
                            KcbDanhsachBenhnhan objBenhnhan = KcbDanhsachBenhnhan.FetchByID(objLuotkham.IdBenhnhan);
                            var ucLichsu = new Uc_Lichsu_TiemChungcs(objBenhnhan)
                            {
                                Dock = DockStyle.Fill,
                                Visible = true,
                            };
                            tablichsu.Controls.Clear();
                            tablichsu.Controls.Add(ucLichsu);
                        }
                        else
                        {
                            var ucLichsu = new Uc_lichsu_kcb(Utility.Int32Dbnull(objLuotkham.IdBenhnhan))
                            {
                                Dock = DockStyle.Fill,
                                Visible = true,
                            };
                            tablichsu.Controls.Clear();
                            tablichsu.Controls.Add(ucLichsu);
                        }
                       
                      
                    }
                    LoadDanhSachGoi();
                }
               
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
            finally
            {
                ModifyButtonCommandRegExam();
                ModifyCommand();
            }
        }

        private void LoadDanhSachGoi()
        {
            try
            {
                DataTable dtGoiHieuLucTheoBn = SPs.GoiLayGoiKhamHieuLucTheoBN(Utility.Int32Dbnull(grdList.GetValue("id_benhnhan"))).GetDataSet().Tables[0];
                if (dtGoiHieuLucTheoBn.Rows.Count > 0)
                {
                    DataBinding.BindDataCombobox(cboDanhSachGoi, dtGoiHieuLucTheoBn, GoikhamDanhsach.Columns.IdGoikham, GoikhamDanhsach.Columns.TenGoikham, "---Chọn---", true);
                    cboDanhSachGoi.SelectedIndex = 1;
                    cboDanhSachGoi.Enabled = true;
                }
                else
                {
                    cboDanhSachGoi.DataSource = null;
                    cboDanhSachGoi.Items.Add("---Chọn---", -1);
                    cboDanhSachGoi.SelectedIndex = 0;
                    cboDanhSachGoi.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        /// <summary>
        /// hàm thực hiện việc cáu hình trạng thái của nút
        /// </summary>
        private void ModifyCommand()
        {
            cmdSuaThongTinBN.Enabled =
           cmdXoaBenhNhan.Enabled =
            cmdThemLanKham.Enabled = Utility.isValidGrid(grdList);
            plnAddDvuKCB.Enabled = Utility.isValidGrid(grdList);
        }
        /// <summary>
        /// hàm thực hiện viecj nhận formating trên lưới
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdAssignDetail_FormattingRow(object sender, RowLoadEventArgs e)
        {
           
            if (e.Row.RowType == RowType.TotalRow)
            {
                e.Row.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value = "Tổng cộng :";
            }
        }
        private void frm_KCB_DSACH_BNHAN_FormClosing(object sender, FormClosingEventArgs e)
        {
           
        }

        private void txtTongChiPhi_TextChanged(object sender, EventArgs e)
        {
            Utility.FormatCurrencyHIS(txtTongChiPhi);
        }

        private void cboKieuKham_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            //LG
        }
        private KcbDangkyKcb CreateNewRegExam()
        {
            bool b_HasKham = false;
            var query = from phong in _mDtDangkyPhongkham.AsEnumerable().Cast<DataRow>()
                        where
                            Utility.Int32Dbnull(phong[KcbDangkyKcb.Columns.IdDichvuKcb], -100) ==
                            Utility.Int32Dbnull(cboKieuKham.Value, -1)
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
                KcbDangkyKcb objRegExam = new KcbDangkyKcb();
                DmucDichvukcb objDichvuKCB = DmucDichvukcb.FetchByID(Utility.Int32Dbnull(cboKieuKham.Value));
                DmucKhoaphong objdepartment = new Select().From(DmucKhoaphong.Schema).Where(DmucKhoaphong.MaKhoaphongColumn).IsEqualTo(globalVariables.MA_KHOA_THIEN).ExecuteSingle<DmucKhoaphong>();
                DmucDoituongkcb objDoituongKCB = new Select().From(DmucDoituongkcb.Schema).Where(DmucDoituongkcb.MaDoituongKcbColumn).IsEqualTo(MA_DTUONG).ExecuteSingle<DmucDoituongkcb>();
                if (objDichvuKCB != null)
                {
                    string MaLuotkham = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
                    int Patient_ID = Utility.Int32Dbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
                    int dungtuyen = Utility.Int32Dbnull(grdList.GetValue(KcbLuotkham.Columns.DungTuyen), 0);
                    objRegExam.IdDichvuKcb = Utility.Int16Dbnull(objDichvuKCB.IdDichvukcb, -1);
                    objRegExam.IdKieukham = objDichvuKCB.IdKieukham;
                    objRegExam.NhomBaocao = objDichvuKCB.NhomBaocao;
                    objRegExam.LaPhidichvukemtheo = 0;
                    objRegExam.SttKham = -1;
                    objRegExam.IdCha = -1;
                    objRegExam.TyleTt = 100;
                    objRegExam.MadoituongGia = Utility.sDbnull(objLuotkham.MaDoituongKcb);
                    if(objLuotkham !=null)
                    {
                        objRegExam.MadoituongGia = objLuotkham.MadoituongGia;
                    }
                   
                    objRegExam.DonGia = Utility.DecimaltoDbnull(objDichvuKCB.DonGia, 0);
                    objRegExam.NguoiTao = globalVariables.UserName;
                    if (objdepartment != null)
                    {
                        objRegExam.IdKhoakcb = objdepartment.IdKhoaphong;
                        objRegExam.MaPhongStt = objdepartment.MaPhongStt;

                    }
                    if (objDoituongKCB != null)
                    {
                        objRegExam.IdLoaidoituongkcb = objDoituongKCB.IdLoaidoituongKcb;
                        objRegExam.MaDoituongkcb = objDoituongKCB.MaDoituongKcb;
                        objRegExam.IdDoituongkcb = objDoituongKCB.IdDoituongKcb;
                    }
                    if (Utility.Int16Dbnull(objDichvuKCB.IdPhongkham, -1) > -1)
                        objRegExam.IdPhongkham = Utility.Int16Dbnull(objDichvuKCB.IdPhongkham, -1);
                    else
                        objRegExam.IdPhongkham = Utility.Int16Dbnull(txtIDPkham.Text, -1);

                    if (Utility.Int32Dbnull(objDichvuKCB.IdBacsy) > 0)
                        objRegExam.IdBacsikham = Utility.Int16Dbnull(objDichvuKCB.IdBacsy);
                    else
                    {
                        objRegExam.IdBacsikham = globalVariables.gv_intIDNhanvien;
                    }
                    objRegExam.PhuThu = THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb) ? (dungtuyen == 1 ? Utility.DecimaltoDbnull(objDichvuKCB.PhuthuDungtuyen) : Utility.DecimaltoDbnull(objDichvuKCB.PhuthuTraituyen)) : 0m;
                    objRegExam.NgayDangky = globalVariables.SysDate;
                    objRegExam.IdBenhnhan = Patient_ID;
                    objRegExam.TrangthaiThanhtoan = 0;
                    objRegExam.TrangthaiHuy = 0;
                    objRegExam.Noitru = 0;
                    objRegExam.TrangthaiIn = 0;
                    objRegExam.TuTuc = globalVariables.gv_Thongtuyen ? Utility.ByteDbnull(objRegExam.TuTuc, 0) : Utility.ByteDbnull(1);
                    objRegExam.TuTuc = Utility.ByteDbnull(objDichvuKCB.TuTuc, 0);
                    objRegExam.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
                    objRegExam.TenDichvuKcb = cboKieuKham.Text;
                    objRegExam.NgayTiepdon = globalVariables.SysDate;
                    objRegExam.IpMaytao = globalVariables.gv_strIPAddress;
                    objRegExam.TenMaytao = globalVariables.gv_strComputerName;
                    objRegExam.MaLuotkham = MaLuotkham;
                    if (THU_VIEN_CHUNG.IsNgoaiGio())
                    {
                        objRegExam.KhamNgoaigio = 1;
                        objRegExam.DonGia = Utility.DecimaltoDbnull(objDichvuKCB.DongiaNgoaigio, 0);
                        objRegExam.PhuThu =Utility.Byte2Bool( objLuotkham.DungTuyen) ? Utility.DecimaltoDbnull(objDichvuKCB.PhuthuNgoaigio, 0) : Utility.DecimaltoDbnull(objDichvuKCB.PhuthuDungtuyen);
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
                    THU_VIEN_CHUNG.TinhlaiGiaChiphiKcb(_mDtDangkyPhongkham, ref objRegExam);
                }
                return objRegExam;
            }
            return null;

        }
   
        void ProcessData()
        {
            long vRegId = -1;
            if (objLuotkham == null) objLuotkham = CreatePatientExam();
            if(objLuotkham!=null)
            {
                KcbDangkyKcb objRegExam = CreateNewRegExam();
                if (objRegExam != null)
                {
                    objRegExam.MaLuotkham = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
                    objRegExam.IdBenhnhan = Utility.Int32Dbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan)); 
                    objRegExam.TrongGoi = 0;
                    var dv = ((DataView)cboKieuKham.DataSource);
                    if (dv.ToTable().Columns.Contains("id_goi"))
                    {
                        objRegExam.IdGoi = Utility.Int32Dbnull(dv[cboKieuKham.SelectedIndex]["id_goi"], -1);
                        objRegExam.TrongGoi = (byte?) (objRegExam.IdGoi > 0 ? 1 : 0);
                    }
                    ActionResult actionResult = _KCB_DANGKY.InsertRegExam(objRegExam, objLuotkham, ref vRegId, Utility.Int32Dbnull(cboKieuKham.Value));
                    if (actionResult == ActionResult.Success)
                    {
                        if (_mDtDangkyPhongkham != null)
                        {
                            BindRegExam();
                            Utility.GonewRowJanus(grdRegExam, KcbDangkyKcb.Columns.IdKham, vRegId.ToString());
                            cmdInPhieuKham.Focus();
                            if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_GOI_KHICHIDINH","1",false) =="1" && Utility.Int32Dbnull(objRegExam.IdGoi) > 0)
                            {
                                Thanhtoan();
                            }
                            _mDtDangkyPhongkham.AcceptChanges();
                        }
                        //Reset cac thong tin chi dinh phong kham
                        cboKieuKham.Text = @"CHỌN PHÒNG KHÁM";
                        cboKieuKham.SelectedIndex = -1;
                        txtKieuKham.Clear();
                        txtPhongkham.Clear();
                        txtIDPkham.Text = "-1";
                        txtIDKieuKham.Text = "-1";
                        txtExamtypeCode.Text = "-1";
                       
                    }
                    if (actionResult == ActionResult.Error)
                    {
                        Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin ", "Thông báo lỗi", MessageBoxIcon.Error);
                        return;
                    }
                }
            }
        } 
        
        private void cmdAddDvuKCB_Click(object sender, EventArgs e)
        {
            if(Utility.Int32Dbnull(cboKieuKham.Value)<=-1)
            {
                Utility.ShowMsg("Bạn phải chọn dịch vụ khám cần thêm cho bệnh nhân","Thông báo",MessageBoxIcon.Warning);
                return;
            }
            DmucDichvukcb objDichvuKcb =  DmucDichvukcb.FetchByID(Utility.Int32Dbnull(cboKieuKham.Value));
            if (objDichvuKcb != null)
            {
                Utility.SetMsg(lblDonGia, Utility.sDbnull(objDichvuKcb.DonGia), true);
                Utility.SetMsg(lblPhuThu, Utility.sDbnull(objLuotkham.DungTuyen != null && Utility.Int32Dbnull(objLuotkham.DungTuyen.Value, 0) == 1 ? objDichvuKcb.PhuthuDungtuyen : objDichvuKcb.PhuthuTraituyen), true);
                if ((_mDtDangkyPhongkham.Select(KcbDangkyKcb.Columns.IdPhongkham+ "=" + objDichvuKcb.IdPhongkham + "").GetLength(0) <= 0))
                {
                    ProcessData();
                }
                else
                {
                    if (Utility.AcceptQuestion("Bệnh nhân đã được đăng ký khám chữa bệnh tại phòng khám này. Bạn có muốn tiếp tục đăng ký dịch vụ KCB mới vừa chọn hay không?", "Thông báo", true))
                    {
                        ProcessData();
                    }
                }
            }
           
        }
        private KcbLuotkham CreatePatientExam()
        {
            string maLuotkham = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
            int patientId = Utility.Int32Dbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
            SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema)
                .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(maLuotkham)
                .And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(patientId);
            objLuotkham = sqlQuery.ExecuteSingle<KcbLuotkham>();
            return objLuotkham;


        }
        private KcbDanhsachBenhnhan CreatePatientInfo()
        {
            int Patient_ID = Utility.Int32Dbnull(grdList.GetValue(KcbDanhsachBenhnhan.Columns.IdBenhnhan));
            KcbDanhsachBenhnhan objBenhnhan = new KcbDanhsachBenhnhan();

            SqlQuery sqlQuery = new Select().From(KcbDanhsachBenhnhan.Schema)
                .Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(Patient_ID);
                
            objBenhnhan = sqlQuery.ExecuteSingle<KcbDanhsachBenhnhan>();
            return objBenhnhan;
        }
        private void ModifycommandAssignDetail()
        {
            try
            {
                cmdSuaChiDinh.Enabled = Utility.isValidGrid(grdAssignDetail);
                cmdXoaChiDinh.Enabled = grdAssignDetail.GetCheckedRows().Length > 0;
                cmdPrintAssign.Enabled =Utility.isValidGrid(grdAssignDetail);
                chkIntach.Enabled = cmdPrintAssign.Enabled;
                cboServicePrint.Enabled = cmdPrintAssign.Enabled;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
            //cmdSend.Enabled = grdAssignInfo.RowCount > 0;
        }

        private void cmdThemChiDinh_Click(object sender, EventArgs e)
        {
            KcbLuotkham objLuotkham = CreatePatientExam();
            KcbDanhsachBenhnhan objbenhnhan = CreatePatientInfo();
            if(objLuotkham!=null)
            {
                frm_KCB_CHIDINH_CLS frm = new frm_KCB_CHIDINH_CLS("-GOI,-TIEN,-CHIPHITHEM", 0);
                frm.Exam_ID = -1;
                frm.txtAssign_ID.Text = "-100";
                frm.objLuotkham = objLuotkham;
                frm.objBenhnhan = objbenhnhan;
                frm.txtidkham.Text = Utility.sDbnull(grdRegExam.GetValue("id_kham"), -1);
                frm.m_eAction = action.Insert;
                frm.HosStatus = 0;
                frm.ShowDialog();
                if (!frm.m_blnCancel)
                {
                    LoadChiDinh();
                    UpdateSumOfChiDinh();
                }
                ModifycommandAssignDetail();
            }
            ModifyCommand();
        }
        private bool InValiUpdateChiDinh()
        {
            int Assign_ID = Utility.Int32Dbnull(grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), "-1");
            SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema)
                .Where(KcbChidinhclsChitiet.Columns.IdChidinh).IsEqualTo(Assign_ID)
                .And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsGreaterThanOrEqualTo(1);
            if (sqlQuery.GetRecordCount() > 0)
            {
                Utility.ShowMsg("Phiếu chỉ định này đã thanh toán, Bạn không được phép sửa(Có thể liên hệ với Quầy thanh toán để hủy thanh toán trước khi sửa lại)", "Thông báo");
                cmdThemChiDinh.Focus();
                return false;
            }
            return true;
        }
        private void cmdSuaChiDinh_Click(object sender, EventArgs e)
        {
            try
            {
                KcbLuotkham objLuotkham = CreatePatientExam();
                KcbDanhsachBenhnhan objbenhnhan = CreatePatientInfo();
                if (objLuotkham != null)
                {
                    if (!InValiUpdateChiDinh()) return;
                    frm_KCB_CHIDINH_CLS frm = new frm_KCB_CHIDINH_CLS("-GOI,-TIEN", 0);
                    frm.HosStatus = 0;

                    frm.Exam_ID = Utility.Int32Dbnull(-1, -1);
                    frm.objLuotkham = CreatePatientExam();
                    frm.objBenhnhan = objbenhnhan;
                    frm.m_eAction = action.Update;
                    frm.txtAssign_ID.Text = Utility.sDbnull(grdAssignDetail.GetValue(KcbChidinhclsChitiet.Columns.IdChidinh), "-1");
                    frm.ShowDialog();
                    if (!frm.m_blnCancel)
                    {
                        //  LoadChiDinhCLS();
                        LoadChiDinh();
                        UpdateSumOfChiDinh();
                    }
                    ModifycommandAssignDetail();
                }
                ModifyCommand();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
              
        }
        private bool InValiAssign()
        {
            bool b_Cancel = false;
            if (grdAssignDetail.GetCheckedRows().Length <= 0)
            {
                Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện xóa chỉ định CLS", "Thông báo",
                                MessageBoxIcon.Warning);
                grdAssignDetail.Focus();
                return false;
            }
            foreach (GridEXRow gridExRow in grdAssignDetail.GetCheckedRows())
            {
                int AssignDetail_ID =
                    Utility.Int32Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
                SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema)
                    .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(AssignDetail_ID)
                    .And(KcbChidinhclsChitiet.Columns.NguoiTao).IsNotEqualTo(globalVariables.UserName);
                if (sqlQuery.GetRecordCount() > 0)
                {
                    Utility.ShowMsg("Trong các chỉ định bạn chọn xóa, có một số chỉ định được kê bởi Bác sĩ khác nên bạn không được phép xóa. Mời bạn chọn lại chỉ các chỉ định do chính bạn kê để thực hiện xóa");
                    return false;
                    break;
                }
            }
            foreach (Janus.Windows.GridEX.GridEXRow gridExRow in grdAssignDetail.GetCheckedRows())
            {
                int AssignDetail_ID = Utility.Int32Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value,
                                                          -1);
                SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema)
                    .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(AssignDetail_ID)
                    .And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
                if (sqlQuery.GetRecordCount() > 0)
                {
                    b_Cancel = true;
                    break;
                }
            }
            if (b_Cancel)
            {
                Utility.ShowMsg("Chỉ định bạn chọn đã được thanh toán nên bạn không thể xóa. Đề nghị kiểm tra lại");
                return false;

            }
            foreach (Janus.Windows.GridEX.GridEXRow gridExRow in grdAssignDetail.GetCheckedRows())
            {
                int AssignDetail_ID = Utility.Int32Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
                SqlQuery sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema)
                    .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(AssignDetail_ID)
                    .And(KcbChidinhclsChitiet.Columns.TrangThai).IsGreaterThanOrEqualTo(1);
                if (sqlQuery.GetRecordCount() > 0)
                {
                    b_Cancel = true;
                    break;
                }
            }
            if (b_Cancel)
            {
                Utility.ShowMsg("Chỉ định bạn chọn đã được chuyển làm cận lâm sàng hoặc đã có kết quả nên không thể xóa. Đề nghị kiểm tra lại");
                return false;
            }
            return true;
        }

        private void PerforActionDeleteAssign()
        {
            foreach (Janus.Windows.GridEX.GridEXRow gridExRow in grdAssignDetail.GetCheckedRows())
            {
                int AssignDetail_ID = Utility.Int32Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value,
                                                          -1);
                int Assign_ID = Utility.Int32Dbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.IdChidinh].Value,
                                                    -1);

                _KCB_CHIDINH_CANLAMSANG.XoaChiDinhCLSChitiet(AssignDetail_ID);
                gridExRow.Delete();
                m_dtChiDinhCLS.AcceptChanges();
            }
            UpdateSumOfChiDinh();
        }

        private void cmdXoaChiDinh_Click(object sender, EventArgs e)
        {
            try
            {
                if (!InValiAssign()) return;
                var query = (from chidinh in grdAssignDetail.GetCheckedRows().AsEnumerable()
                             let x = Utility.sDbnull(chidinh.Cells[DmucDichvuclsChitiet.Columns.TenChitietdichvu].Value)
                             select x).ToArray();
                string ServiceDetail_Name = string.Join("; ", query);
                string Question = string.Format("Bạn có muốn xóa thông tin chỉ đinh {0} \n đang chọn không", ServiceDetail_Name);
                if (Utility.AcceptQuestion(Question, "Thông báo", true))
                {
                    PerforActionDeleteAssign();
                    //ModifyCommmand();
                    ModifycommandAssignDetail();
                }

            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
           
           
        }

        private void grdAssignDetail_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
        {
            ModifycommandAssignDetail();
        }

        private void grdAssignDetail_CellValueChanged(object sender, ColumnActionEventArgs e)
        {
            ModifycommandAssignDetail();
        }

        private void txtTongChiPhiKham_TextChanged(object sender, EventArgs e)
        {
            //Utility.FormatCurrencyHIS(txtTongChiPhiKham);
        }

        private void cmdThemMoiBN_Click(object sender, EventArgs e)
        {
            try
            {
                frm_KCB_DANGKY_V2 frm = new frm_KCB_DANGKY_V2(this.Args);
                frm.MEnAction = action.Insert;
                frm.m_dtPatient = m_dtPatient;
                this.myTrace.FunctionID = globalVariables.FunctionID;
                this.myTrace.FunctionName = globalVariables.FunctionName;
                frm.myTrace = this.myTrace;
                frm._OnActionSuccess += frm__OnActionSuccess;
                frm.grdList = grdList;
                frm.ShowDialog();
                if (!frm.MBlnCancel)
                {
                    UpdateGroup();
                    grdList_SelectionChanged(grdList, new EventArgs());
                }
                ModifyCommand();
                ModifycommandAssignDetail();
                ModifyButtonCommandRegExam();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
           
        }

        void frm__OnActionSuccess()
        {
            UpdateGroup();
        }
        /// <summary>
        /// hàm thục hiện việc thêm lần khám
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdThemLanKham_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Utility.isValidGrid(grdList))
                {
                    Utility.ShowMsg("Bạn phải chọn bệnh nhân để thêm lượt khám mới");
                    return;
                }
                DataTable _temp = _KCB_DANGKY.KcbLaythongtinBenhnhan(Utility.Int64Dbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan)));
                if (_temp != null && Utility.ByteDbnull(_temp.Rows[0][KcbLuotkham.Columns.TrangthaiNoitru], 0) > 0 && Utility.ByteDbnull(_temp.Rows[0][KcbLuotkham.Columns.TrangthaiNoitru], 0) < 4)
                {
                    Utility.ShowMsg("Bệnh nhân đang ở trạng thái nội trú và chưa ra viện nên không thể thêm lần khám mới. Đề nghị bạn xem lại");
                    return ;
                }
                frm_KCB_DANGKY_V2 frm = new frm_KCB_DANGKY_V2(this.Args);
                frm.txtMaBN.Text = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
                frm.txtMaLankham.Text = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
                frm.txtMaBN.Enabled = false;
                frm._mabenhnhan = Utility.Int32Dbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
                frm.Maluotkham = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
                this.myTrace.FunctionID = globalVariables.FunctionID;
                this.myTrace.FunctionName = globalVariables.FunctionName;
                frm.myTrace = this.myTrace;
                frm.MEnAction = action.Add;
                frm._OnActionSuccess+=frm__OnActionSuccess;
                frm.m_dtPatient = m_dtPatient;
                frm.grdList = grdList;
                frm.ShowDialog();
                if (!frm.MBlnCancel)
                {
                    UpdateGroup();
                    grdList_SelectionChanged(grdList, new EventArgs());
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                                            string.Format(
                                                "Thêm lần khám của bệnh nhân có mã lượt khám là: {0}, và mã bệnh nhân là {1}",
                                                objLuotkham.MaLuotkham, objLuotkham.IdBenhnhan), action.Insert);
                }
                ModifyCommand();
                ModifycommandAssignDetail();
                ModifyButtonCommandRegExam();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" +ex.Message);
            }
        }
        /// <summary>
        /// hàm thực hiện sửa thông tin của bệnh nhân
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdSuaThongTinBN_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Utility.isValidGrid(grdList))
                {
                    Utility.ShowMsg("Bạn phải chọn ít nhất 1 bệnh nhân để sửa thông tin");
                    return;
                }
                SqlQuery sqlkiemtra = new Select().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham)));
                if(sqlkiemtra.GetRecordCount()>0)
                {
                    Utility.ShowMsg("Bệnh nhân này đã được thanh toán! Bạn cần thực hiện hủy thanh toán để tiếp tục chức năng");
                    return;
                }
                frm_KCB_DANGKY_V2 frm = new frm_KCB_DANGKY_V2(this.Args);
                frm.txtMaBN.Text = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
                frm.txtMaLankham.Text = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
                frm._mabenhnhan = Utility.Int32Dbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan));
                frm.Maluotkham = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
                frm.txtMaBN.Enabled = false;
                frm.txtMaLankham.Enabled = false;
                this.myTrace.FunctionID = globalVariables.FunctionID;
                this.myTrace.FunctionName = globalVariables.FunctionName;
                frm.myTrace = this.myTrace;
                frm._OnActionSuccess+=frm__OnActionSuccess;
                frm.MEnAction = action.Update;
                frm.m_dtPatient = m_dtPatient;
                frm.grdList = grdList;
                frm.ShowDialog();
                if (!frm.MBlnCancel)
                {
                    UpdateGroup();
                    grdList_SelectionChanged(grdList, new EventArgs());
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                                              string.Format(
                                                  "Sửa bệnh nhân có mã lượt khám là: {0}, và mã bệnh nhân là {1}",
                                                  Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham)), Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan))), action.Update);
                }
                ModifyCommand();
                ModifycommandAssignDetail();
                ModifyButtonCommandRegExam();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
          
        }
        #region "Thông tin khám chữa bệnh"
        private void cboKieuKham_TextChanged(object sender, EventArgs e)
        {
            string _rowFilter = "1=1";
            if (!string.IsNullOrEmpty(cboKieuKham.Text)&&m_blnHasloaded)
            {


                cboKieuKham.DroppedDown = true;

            }
            else
            {

                cboKieuKham.DroppedDown = false;
            }


        }
        /// <summary>
        /// hàm thực hiện việc xóa thông tin khám 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdXoaKham_Click(object sender, EventArgs e)
        {
            if (!Utility.isValidGrid(grdList))
            {
                Utility.ShowMsg("Bạn phải chọn ít nhất 1 bệnh nhân để xóa khám");
                return;
            }
            if (!IsValidData()) return;
            if (Utility.AcceptQuestion("Bạn có muốn thực hiện việc xóa thông tin khám đang chọn không ?", "Thông báo", true))
            {
                HuyThamKham();
            }
            ModifyButtonCommandRegExam();
        }
       private void HuyThamKham()
        {
           
            if (grdRegExam.CurrentRow != null)
            {

                int v_RegId = Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1);

                if (Utility.AcceptQuestion("Bạn muốn hủy dịch vụ khám đang chọn ", "Thông báo", true))
                {

                    ActionResult actionResult =  _KCB_DANGKY.PerformActionDeleteRegExam(v_RegId);
                    switch (actionResult)
                    {
                        case ActionResult.Success:
                            DataRow[] arrDr = _mDtDangkyPhongkham.Select(KcbDangkyKcb.Columns.IdKham + "=" + v_RegId + " OR  " + KcbDangkyKcb.IdChaColumn.ColumnName + "=" + v_RegId);
                            if (arrDr.GetLength(0) > 0)
                            {
                                int _count = arrDr.Length;
                                List<string> lstregid = (from p in arrDr.AsEnumerable()
                                                         select p.Field<long>(KcbDangkyKcb.IdKhamColumn.ColumnName).ToString()
                                                      ).ToList<string>();
                                for (int i = 1; i <= _count; i++)
                                {
                                    DataRow[] tempt = _mDtDangkyPhongkham.Select(KcbDangkyKcb.Columns.IdKham+ "=" + lstregid[i - 1]);
                                    if (tempt.Length > 0)
                                        tempt[0].Delete();
                                    _mDtDangkyPhongkham.AcceptChanges();
                                }
                            }
                            _mDtDangkyPhongkham.AcceptChanges();
                            
                            break;
                        case ActionResult.Error:
                            Utility.ShowMsg("Bạn thực hiện xóa dịch vụ khám không thành công. Liên hệ đơn vị cung cấp phần mềm để được trợ giúp", "Thông báo");
                            break;
                    }
                }
            }
            ModifyButtonCommandRegExam();

        }
        private void ModifyButtonCommandRegExam()
        {
            if (Utility.isValidGrid(grdRegExam))
            {
                cmdXoaKham.Enabled = Utility.Int32Dbnull(grdRegExam.GetValue(KcbDangkyKcb.Columns.TrangthaiThanhtoan), 0) == 0;
                cmdThanhToanKham.Enabled = PropertyLib._KCBProperties.Chophepthanhtoan;
                cmdThanhToanKham.Visible = cmdThanhToanKham.Enabled;
                cmdInBienlai.Enabled = !cmdXoaKham.Enabled;
                cmdInhoadon.Enabled = cmdInBienlai.Enabled;
                cmdThanhToanKham.Text =cmdXoaKham.Enabled? "T.Toán":"Hủy TT";
                cmdThanhToanKham.Tag = cmdXoaKham.Enabled ? "TT" : "HTT";
                cmdInPhieuKham.Enabled = grdRegExam.RowCount > 0 && grdRegExam.CurrentRow.RowType == RowType.Record;

                grdRegExam.RootTable.Columns["colThanhtoan"].ButtonText = cmdThanhToanKham.Text;
                pnlPrint.Visible = !cmdXoaKham.Enabled;
                cmdInBienlai.Visible = !cmdXoaKham.Enabled;
                cmdInhoadon.Visible = cmdInBienlai.Visible;
                //cmdThanhToanKham.Visible = cmdXoaKham.Enabled;
            }
            else
            {
                cmdXoaKham.Enabled  = cmdInPhieuKham.Enabled  = false;
                pnlPrint.Visible = false;
                cmdInBienlai.Visible = false;
                cmdInhoadon.Visible = false;
                cmdThanhToanKham.Visible = false;
            }
        }
        private void cmdInPhieuKham_Click(object sender, EventArgs e)
        {
            InPhieu();
            ModifyButtonCommandRegExam();
        }
        private readonly string strSaveandprintPath = Application.StartupPath + @"\CAUHINH\SaveAndPrintConfig.txt";
        private string m_strDefaultLazerPrinterName = "";
        private void Try2CreateFolder()
        {
            try
            {
                if (!Directory.Exists(Path.GetDirectoryName(strSaveandprintPath)))
                    Directory.CreateDirectory(Path.GetDirectoryName(strSaveandprintPath));
            }
            catch
            {
            }
        }
        private readonly string strSaveandprintPath1 = Application.StartupPath +
                                                       @"\CAUHINH\DefaultPrinter_PhieuHoaSinh.txt";
        private void AutoloadSaveAndPrintConfig()
        {
            try
            {
                Try2CreateFolder();
                if (File.Exists(strSaveandprintPath1))
                {
                       using (var _reader = new StreamReader(strSaveandprintPath1))
                {
                           if(_reader.ReadLine().Trim() !="")
                           {
                               m_strDefaultLazerPrinterName = _reader.ReadLine().Trim();

                               _reader.BaseStream.Flush();
                               _reader.Close();
                           }
                   
                }
                }
             
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }
        void InPhieu()
        {
            try
            {
                if (grdRegExam.GetDataRows().Count() <= 0 || grdRegExam.CurrentRow.RowType != RowType.Record)
                    return;
                if (PropertyLib._MayInProperties.KieuInPhieuKCB == KieuIn.Innhiet)
                    InPhieuKCB();
                else
                    InphieuKham();
            }
            catch(Exception ex)
            {

                Utility.ShowMsg("Lỗi khi in phiếu khám\n"+ex.Message);
            }
        }
        /// <summary>
        /// Lấy về regID của phòng khám thay vì lấy  phải phí dịch vụ kèm theo
        /// </summary>
        /// <returns></returns>
        int GetrealRegID()
        {
            int IdKham = Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells[KcbDangkyKcb.IdKhamColumn.ColumnName].Value, -1);
            int idphongchidinh = Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells[KcbDangkyKcb.IdChaColumn.ColumnName].Value, -1);
            int LaphiDVkemtheo = Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells[KcbDangkyKcb.LaPhidichvukemtheoColumn.ColumnName].Value, -1);
            if (LaphiDVkemtheo == 1)
            {
                foreach (GridEXRow _row in grdRegExam.GetDataRows())
                {
                    if (Utility.Int32Dbnull(_row.Cells[KcbDangkyKcb.IdKhamColumn.ColumnName].Value, -1) == idphongchidinh)
                        return Utility.Int32Dbnull(_row.Cells[KcbDangkyKcb.IdKhamColumn.ColumnName].Value, -1);
                }
            }
            else
                return IdKham;
            return IdKham;
        }
        private void InPhieuKCB()
        {
            
                int IdKham = -1;
                 string tieude="", reportname = "";
                 //VMS.HISLink.Report.Report.tiepdon_PHIEUKHAM_NHIET crpt = new VMS.HISLink.Report.Report.tiepdon_PHIEUKHAM_NHIET();
                ReportDocument crpt = Utility.GetReport("tiepdon_PHIEUKHAM_NHIET",ref tieude,ref reportname);
                if (crpt == null) return;
                var objPrint = new frmPrintPreview("IN PHIẾU KHÁM", crpt, true, true);
                IdKham = GetrealRegID();
                try
                {
                KcbDangkyKcb objRegExam = KcbDangkyKcb.FetchByID(IdKham);
                DmucKhoaphong lDepartment = DmucKhoaphong.FetchByID(objRegExam.IdPhongkham); 
                DataTable dtphieukham = new DataTable();
                Utility.AddColumToDataTable(ref dtphieukham, "PHONGKHAM" , typeof(string));
                Utility.AddColumToDataTable(ref dtphieukham, "STT", typeof(string));
                Utility.AddColumToDataTable(ref dtphieukham, "BENHAN", typeof(string));
                Utility.AddColumToDataTable(ref dtphieukham, "TENBN", typeof(string));
                Utility.AddColumToDataTable(ref dtphieukham, "GT_TUOI", typeof(string));
                Utility.AddColumToDataTable(ref dtphieukham, "SOTHE", typeof(string));
                Utility.AddColumToDataTable(ref dtphieukham, "HANTHE", typeof(string));
                Utility.AddColumToDataTable(ref dtphieukham, "DIACHI", typeof(string));
                    DataRow dr = dtphieukham.NewRow();
                    dr["PHONGKHAM"] = Utility.sDbnull(lDepartment.MaKhoaphong);
                    dr["STT"] = Utility.sDbnull(objRegExam.SttKham, "");
                    dr["BENHAN"] = Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value, "");
                    dr["TENBN"] = Utility.sDbnull(grdList.CurrentRow.Cells[KcbDanhsachBenhnhan.Columns.TenBenhnhan].Value, "");
                    dr["GT_TUOI"] =
                        Utility.sDbnull(grdList.CurrentRow.Cells[KcbDanhsachBenhnhan.Columns.GioiTinh].Value, "") + " - Sinh năm: " + Utility.sDbnull(grdList.CurrentRow.Cells[KcbDanhsachBenhnhan.Columns.NamSinh].Value, "") +
                        " - " + Utility.sDbnull(grdList.CurrentRow.Cells["Tuoi"].Value, "") + " tuổi";
                    string SOTHE = "Không có thẻ";
                    string HANTHE = "Không có hạn";
                    string DIACHI = "";
                    if (Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaDoituongKcb].Value) == "BHYT")
                    {
                        SOTHE = Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.MatheBhyt].Value, "Không có thẻ") + "-" +
                            Utility.sDbnull(grdList.CurrentRow.Cells["BHYT_NOICAP_BHYT"].Value, "") +
                            Utility.sDbnull(grdList.CurrentRow.Cells["Noicap_KCBBD"].Value, "");
                        HANTHE = Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.NgayketthucBhyt].Value);
                    }
                    DIACHI = Utility.sDbnull(grdList.CurrentRow.Cells[KcbDanhsachBenhnhan.Columns.DiaChi].Value, grdList.CurrentRow.Cells[KcbDanhsachBenhnhan.Columns.DiachiBhyt].Value);
                    dr["SOTHE"] = SOTHE;
                    dr["HANTHE"] = HANTHE;
                    dr["DIACHI"] = DIACHI;
                    dtphieukham.Rows.Add(dr);
                    Utility.CreateBarcodeData(ref dtphieukham,
                      Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value, ""));
                    THU_VIEN_CHUNG.CreateXML(dtphieukham, "PHIEU_KHAM.XML");
                    crpt.SetDataSource(dtphieukham);
                //Utility.SetParameterValue(crpt,"PHONGKHAM", Utility.sDbnull(lDepartment.MaKhoaphong));
                //Utility.SetParameterValue(crpt,"STT", Utility.sDbnull(objRegExam.SttKham, ""));
                //Utility.SetParameterValue(crpt,"BENHAN", Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value, ""));
                //Utility.SetParameterValue(crpt,"TENBN", Utility.sDbnull(grdList.CurrentRow.Cells[KcbDanhsachBenhnhan.Columns.TenBenhnhan].Value, ""));
                //Utility.SetParameterValue(crpt,"GT_TUOI", Utility.sDbnull(grdList.CurrentRow.Cells[KcbDanhsachBenhnhan.Columns.GioiTinh].Value, "") 
                //    + " - " + Utility.sDbnull(grdList.CurrentRow.Cells["Tuoi"].Value, "") + " tuổi");
                //string SOTHE = "Không có thẻ";
                //string HANTHE = "Không có hạn";
                //string DIACHI = "";
                //if (Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaDoituongKcb].Value) =="BHYT")
                //{
                //    SOTHE = Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.MatheBhyt].Value, "Không có thẻ");
                //    HANTHE = Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.NgayketthucBhyt].Value);
                //    DIACHI = Utility.sDbnull(grdList.CurrentRow.Cells[KcbDanhsachBenhnhan.Columns.DiaChi].Value);
                //}
                //Utility.SetParameterValue(crpt,"SOTHE", SOTHE);
                //Utility.SetParameterValue(crpt,"HANTHE",HANTHE);
                //Utility.SetParameterValue(crpt, "DIACHI", DIACHI);
                if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInPhieuKCB, PropertyLib._MayInProperties.PreviewPhieuKCB))
                    objPrint.ShowDialog();
                else
                {
                    crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInPhieuKCB;
                    crpt.PrintToPrinter(1, false, 0, 0);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Có lỗi trong quá trình in phiếu khám-->\n" + ex.Message);
            }
            finally
            {
                Utility.FreeMemory(crpt);
            }
        }
       
        private void InphieuKham()
        {
            int IdKham = GetrealRegID();
            KcbDangkyKcb objRegExam = KcbDangkyKcb.FetchByID(IdKham);
            if (objRegExam != null)
            {
                new Update(KcbDangkyKcb.Schema)
                    .Set(KcbDangkyKcb.Columns.TrangthaiIn).EqualTo(1)
                    .Set(KcbDangkyKcb.Columns.NgaySua).EqualTo(globalVariables.SysDate)
                    .Set(KcbDangkyKcb.Columns.NguoiSua).EqualTo(globalVariables.UserName)
                    .Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(objRegExam.IdKham).Execute();
                IEnumerable<GridEXRow> query = from kham in grdRegExam.GetDataRows()
                                               where
                                                   kham.RowType == RowType.Record &&
                                                   Utility.Int32Dbnull(kham.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1) ==
                                                   Utility.Int32Dbnull(objRegExam.IdKham)
                                               select kham;
                if (query.Count() > 0)
                {
                    GridEXRow gridExRow = query.FirstOrDefault();
                    gridExRow.BeginEdit();
                    gridExRow.Cells[KcbDangkyKcb.Columns.TrangthaiIn].Value = 1;
                    gridExRow.EndEdit();
                    grdRegExam.UpdateData();
                }
                DataTable v_dtData = _KCB_DANGKY.LayThongtinInphieuKcb(IdKham);
                Utility.CreateBarcodeData(ref v_dtData, Utility.sDbnull(grdRegExam.GetValue(KcbDangkyKcb.Columns.MaLuotkham)));
                if (v_dtData.Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không tìm thấy bản ghi nào", "Thông báo");
                    return;
                }
                KcbLuotkham objLuotkham = CreatePatientExam();
                if (objLuotkham != null)
                    KcbInphieu.INPHIEU_KHAM(Utility.sDbnull(objLuotkham.MaDoituongKcb), v_dtData,
                                                  "PHIẾU KHÁM BỆNH", cboA4.Text == @"A5" ? "A5" : "A4");
            }
        }
        /// <summary>
        /// hàm thực hiện lần thanh toán 
        /// </summary>
        /// <returns></returns>
        private KcbThanhtoan CreatePayment()
        {
            KcbLuotkham objLuotkham = CreatePatientExam();
            KcbThanhtoan objPayment = new KcbThanhtoan();
            if (objLuotkham != null)
            {
                objPayment.IdThanhtoan = -1;
                objPayment.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
                objPayment.IdBenhnhan = Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1);
                objPayment.NgayThanhtoan = globalVariables.SysDate;
                objPayment.IdNhanvienThanhtoan = globalVariables.gv_intIDNhanvien;
                objPayment.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
                objPayment.KieuThanhtoan = 0;//0=Ngoại trú;1=nội trú
                objPayment.TrangthaiIn = 0;
                objPayment.NgayIn = null;
                objPayment.NguoiIn = string.Empty;
                objPayment.NgayTonghop = null;
                objPayment.NguoiTonghop = string.Empty;
                objPayment.NgayChot = null;
                objPayment.TrangthaiChot = 0;
                objPayment.TongTien = 0;
                //2 mục này được tính lại ở Business
                objPayment.BnhanChitra = -1;
                objPayment.NoiTru = 0;
                objPayment.BhytChitra = -1;
                objPayment.TileChietkhau = 0;
                objPayment.KieuChietkhau = "%";
                objPayment.TongtienChietkhau = 0;
                objPayment.TongtienChietkhauChitiet = 0;
                objPayment.TongtienChietkhauHoadon = 0;
                objPayment.MaLydoChietkhau = "";
                objPayment.NgayTao = globalVariables.SysDate;
                objPayment.NguoiTao = globalVariables.UserName;
                objPayment.IpMaytao = globalVariables.gv_strIPAddress;
                objPayment.TenMaytao = globalVariables.gv_strComputerName;
                objPayment.MaPttt = "TM";
            }
            return objPayment;
        }
        KcbLuotkham objLuotkham = null;
        private List<int> GetIDKham()
        {
            List<int> lstRegID = new List<int>();
            int IdKham = Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1);
            DataRow[] arrDr = null;
            if (PropertyLib._KCBProperties.Thanhtoancaphidichvukemtheo)
                arrDr = _mDtDangkyPhongkham.Select(KcbDangkyKcb.IdKhamColumn.ColumnName + "=" + IdKham.ToString() + " OR " + KcbDangkyKcb.IdChaColumn.ColumnName + "=" + IdKham.ToString());
            else
                arrDr = _mDtDangkyPhongkham.Select(KcbDangkyKcb.IdKhamColumn.ColumnName + "=" + IdKham.ToString());
            foreach (DataRow dr in arrDr)
            {
                if (Utility.Int32Dbnull(dr[KcbDangkyKcb.Columns.IdThanhtoan], -1) >0)
                {
                    IdKham = Utility.Int32Dbnull(dr[KcbDangkyKcb.Columns.IdKham], -1);
                    if (!lstRegID.Contains(IdKham)) lstRegID.Add(IdKham);
                }
            }
            return lstRegID;
        }
        /// <summary>
        /// hàm thực hiện thanh toán chi tiết 
        /// </summary>
        /// <returns></returns>
        private KcbThanhtoanChitiet[] Taodulieuthanhtoanchitiet(ref List<int>lstRegId)
        {
            int idKham = Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1);
            DataRow[] arrDr = null;
            if (PropertyLib._KCBProperties.Thanhtoancaphidichvukemtheo)
                arrDr = _mDtDangkyPhongkham.Select(KcbDangkyKcb.IdKhamColumn.ColumnName + "=" + idKham + " OR " + KcbDangkyKcb.IdChaColumn.ColumnName + "=" + idKham);
            else
                arrDr = _mDtDangkyPhongkham.Select(KcbDangkyKcb.IdKhamColumn.ColumnName + "=" + idKham.ToString());
            List<KcbThanhtoanChitiet> lstPaymentDetail = new List<KcbThanhtoanChitiet>();

            foreach (DataRow dr in arrDr)
            {
                if (Utility.Int32Dbnull(dr[KcbDangkyKcb.Columns.IdThanhtoan], -1) <= 0)
                {
                    KcbThanhtoanChitiet newItem = new KcbThanhtoanChitiet();
                    newItem.IdThanhtoan = -1;
                    newItem.IdChitiet = -1;
                    newItem.TinhChiphi = 1;
                    if (!lstRegId.Contains(idKham)) lstRegId.Add(idKham);
                    if (objLuotkham.PtramBhyt != null) newItem.PtramBhyt = objLuotkham.PtramBhyt.Value;
                    newItem.SoLuong = 1;
                    //Phần tiền BHYT chi trả,BN chi trả sẽ tính lại theo % mới nhất của bệnh nhân trong phần Business
                    newItem.BnhanChitra = -1;
                    newItem.BhytChitra = -1;
                    newItem.DonGia = Utility.DecimaltoDbnull(dr[KcbDangkyKcb.Columns.DonGia], 0);
                    newItem.PhuThu = Utility.DecimaltoDbnull(dr[KcbDangkyKcb.Columns.PhuThu], 0);
                    newItem.TuTuc = Utility.ByteDbnull(dr[KcbDangkyKcb.Columns.TuTuc], 0);
                    newItem.TyleTt = Utility.DecimaltoDbnull(dr[KcbDangkyKcb.Columns.TyleTt], 0);
                    newItem.IdPhieu = Utility.Int32Dbnull(dr[KcbDangkyKcb.Columns.IdKham], -1);
                    newItem.IdKham = Utility.Int32Dbnull(dr[KcbDangkyKcb.Columns.IdKham], -1);
                    newItem.IdPhieuChitiet = Utility.Int32Dbnull(dr[KcbDangkyKcb.Columns.IdKham], -1);
                    newItem.IdDichvu = Utility.Int32Dbnull(dr[KcbDangkyKcb.Columns.IdDichvuKcb], -1);
                    newItem.IdChitietdichvu = Utility.Int32Dbnull(dr[KcbDangkyKcb.Columns.IdKieukham], -1);
                    newItem.TenChitietdichvu = Utility.sDbnull(dr[KcbDangkyKcb.Columns.TenDichvuKcb], "Không xác định").Trim();
                    newItem.TenBhyt = Utility.sDbnull(dr[KcbDangkyKcb.Columns.TenDichvuKcb], "Không xác định").Trim();
                    newItem.SttIn = 0;
                    newItem.IdPhongkham = Utility.Int16Dbnull(dr[KcbDangkyKcb.Columns.IdPhongkham], -1);
                    newItem.IdBacsiChidinh = globalVariables.gv_intIDNhanvien;
                    newItem.IdLoaithanhtoan = (byte)(Utility.Int32Dbnull(dr[KcbDangkyKcb.LaPhidichvukemtheoColumn.ColumnName], 0) == 1 ? 0 : 1);
                    newItem.TenLoaithanhtoan = THU_VIEN_CHUNG.MaKieuThanhToan(newItem.IdLoaithanhtoan);
                    newItem.MaDoituongKcb = objLuotkham.MaDoituongKcb;
                    newItem.TrongGoi = Utility.ByteDbnull(grdRegExam.GetValue("trong_goi"), 0);
                    newItem.IdGoi = Utility.ByteDbnull(grdRegExam.GetValue("id_goi"), 0);
                    newItem.DonviTinh = "Lượt";
                    newItem.KieuChietkhau = "%";
                    newItem.TileChietkhau = 0;
                    newItem.TienChietkhau = 0m;
                    newItem.IdThanhtoanhuy = -1;
                    newItem.TrangthaiHuy = 0;
                    newItem.TrangthaiBhyt = 0;
                    newItem.TrangthaiChuyen = 0;
                    newItem.NoiTru = 0;
                    newItem.NguonGoc = (byte)0;
                    newItem.NgayTao = globalVariables.SysDate;
                    newItem.NguoiTao = globalVariables.UserName;
                    lstPaymentDetail.Add(newItem);
                }
            }
            return lstPaymentDetail.ToArray(); ;
        }
        private void HuyThanhtoan()
        {
            try
            {
                string ma_lydohuy = "";
                if (!Utility.isValidGrid(grdRegExam)) return;

                if (objLuotkham == null)
                {
                    objLuotkham = CreatePatientExam();
                }
                if (objLuotkham == null)
                {
                    Utility.ShowMsg("Không lấy được thông tin bệnh nhân dựa vào dữ liệu trên lưới danh sách bệnh nhân. txt.Text IT để được trợ giúp");
                    return;
                }
                if (Utility.Int32Dbnull(objLuotkham.TrangthaiNoitru, 0) >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
                {
                    Utility.ShowMsg("Bệnh nhân này đã ở trạng thái nội trú nên hệ thống không cho phép hủy thanh toán ngoại trú nữa");
                    return;
                }
                KcbDangkyKcb objDangky = KcbDangkyKcb.FetchByID(Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1));
                if (objDangky == null)
                {
                    Utility.ShowMsg("Không lấy được thông tin Đăng ký dịch vụ KCB. txt.Text IT để được trợ giúp");
                    return;
                }
                if (Utility.Byte2Bool(objDangky.DachidinhCls))
                {
                    Utility.ShowMsg("Dịch vụ Khám đang chọn đã được bác sĩ chỉ định dịch vụ cận lâm sàng nên bạn không thể hủy thanh toán");
                    return;
                }
                if (Utility.Byte2Bool(objDangky.DakeDonthuoc))
                {
                    Utility.ShowMsg("Dịch vụ Khám đang chọn đã được bác sĩ kê đơn thuốc nên bạn không thể hủy thanh toán");
                    return;
                }
                if (Utility.Byte2Bool(objDangky.TrangThai))
                {
                    Utility.ShowMsg("Dịch vụ Khám đang chọn đã được khám xong nên bạn không thể hủy thanh toán");
                    return;
                }
                int v_intIdThanhtoan = Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells["Id_thanhtoan"].Value, -1);
                if (v_intIdThanhtoan != -1)
                {
                    List<int> lstRegID = GetIDKham();
                    if (PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan)
                    {
                        frm_HuyThanhtoan frm = new frm_HuyThanhtoan();
                        frm.objLuotkham = objLuotkham;
                        frm.v_Payment_Id = v_intIdThanhtoan;
                        frm.Chuathanhtoan = 0;
                        frm.ShowCancel = true;
                        frm.ShowDialog();
                        if (!frm.m_blnCancel)
                        {
                            foreach (DataRow _row in _mDtDangkyPhongkham.Rows)
                            {
                                if (lstRegID.Contains(Utility.Int32Dbnull(_row[KcbDangkyKcb.Columns.IdKham], -1)))
                                {
                                    _row["ten_trangthai_thanhtoan"] = "Chưa thanh toán";
                                    _row[KcbDangkyKcb.Columns.IdThanhtoan] = -1;
                                    _row[KcbDangkyKcb.Columns.TrangthaiThanhtoan] = 0;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan)
                            if (!Utility.AcceptQuestion(string.Format("Bạn có muốn hủy lần thanh toán với Mã thanh toán {0}", v_intIdThanhtoan.ToString()), "Thông báo", true))
                            {
                                return;
                            }
                        if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_BATNHAPLYDO_HUYTHANHTOAN", "1", false) == "1")
                        {
                            frm_Chondanhmucdungchung _Nhaplydohuythanhtoan = new frm_Chondanhmucdungchung("LYDOHUYTHANHTOAN", "Hủy thanh toán tiền Bệnh nhân", "Nhập lý do hủy thanh toán trước khi thực hiện...", "Lý do hủy thanh toán");
                            _Nhaplydohuythanhtoan.ShowDialog();
                            if (_Nhaplydohuythanhtoan.m_blnCancel) return;
                            ma_lydohuy = _Nhaplydohuythanhtoan.ma;
                        }
                        bool HUYTHANHTOAN_HUYBIENLAI = THU_VIEN_CHUNG.Laygiatrithamsohethong("HUYTHANHTOAN_HUYBIENLAI", "1", true) == "1";
                        ActionResult actionResult = new KCB_THANHTOAN().HuyThanhtoan(KcbThanhtoan.FetchByID(v_intIdThanhtoan), objLuotkham, ma_lydohuy, Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells[KcbThanhtoan.Columns.IdHdonLog], -1), HUYTHANHTOAN_HUYBIENLAI);
                        switch (actionResult)
                        {
                            case ActionResult.Success:
                                foreach (DataRow _row in _mDtDangkyPhongkham.Rows)
                                {
                                    if (lstRegID.Contains(Utility.Int32Dbnull(_row[KcbDangkyKcb.Columns.IdKham], -1)))
                                    {
                                        _row["ten_trangthai_thanhtoan"] = "Chưa thanh toán";
                                        _row[KcbDangkyKcb.Columns.IdThanhtoan] = -1;
                                        _row[KcbDangkyKcb.Columns.TrangthaiThanhtoan] = 0;
                                    }
                                }
                                break;
                            case ActionResult.ExistedRecord:
                                break;
                            case ActionResult.Error:
                                Utility.ShowMsg("Lỗi trong quá trình hủy thông tin thanh toán", "Thông báo", MessageBoxIcon.Error);
                                break;
                            case ActionResult.UNKNOW:
                                Utility.ShowMsg("Lỗi không xác định", "Thông báo", MessageBoxIcon.Error);
                                break;
                            case ActionResult.Cancel:
                                break;
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Utility.ShowMsg("Lỗi khi hủy thanh toán", "Thông báo", MessageBoxIcon.Error);
            }
            finally
            {
                ModifyButtonCommandRegExam();
            }
            
        }
        void Thanhtoan()
        {
            try
            {
                Utility.SetMsg(lblMsg, "", false);
                if (grdRegExam.RowCount <= 0)
                {
                    Utility.ShowMsg("Chọn phòng khám để thanh toán,Mời bạn xem lại", "Thông báo", MessageBoxIcon.Warning);
                    return;
                }
                int idKham = Utility.Int32Dbnull(grdRegExam.GetValue(KcbDangkyKcb.Columns.IdKham));
                SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema)
                    .Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(idKham)
                    .And(KcbDangkyKcb.Columns.TrangthaiThanhtoan).IsEqualTo(1);
                if (sqlQuery.GetRecordCount() > 0)
                {
                    Utility.ShowMsg("Bản ghi này đã thanh toán,Mời bạn xem lại", "Thông báo", MessageBoxIcon.Warning);
                    return;
                }
                if (PropertyLib._KCBProperties.Hoitruockhithanhtoan && Utility.Int32Dbnull(cboDanhSachGoi.SelectedValue,-1) <= 0)

                    if (!Utility.AcceptQuestion("Bạn có muốn thực hiện việc thanh toán khám bệnh cho bệnh nhân không ?",
                                               "Thông báo", true))
                        return;
                int paymentId = -1;
                objLuotkham = CreatePatientExam();
                if (Utility.Int32Dbnull(objLuotkham.TrangthaiNoitru, 0) >= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_CHAN_THANHTOANNGOAITRU", "2", false), 2))
                {
                    Utility.ShowMsg("Bệnh nhân này đã ở trạng thái nội trú nên hệ thống không cho phép thanh toán ngoại trú nữa");
                    return;
                }
                KcbThanhtoan objPayment = CreatePayment();
                List<int> lstRegId = new List<int>();
                decimal ttbnChitrathucsu = 0;
                string ErrMsg = "";
                ActionResult actionResult = new KCB_THANHTOAN().ThanhtoanChiphiDvuKcb(objPayment, objLuotkham, Taodulieuthanhtoanchitiet(ref lstRegId).ToList(), ref paymentId, -1, false, ref ttbnChitrathucsu, ref ErrMsg);

                switch (actionResult)
                {
                    case ActionResult.Success:
                        foreach (DataRow row in _mDtDangkyPhongkham.Rows)
                        {
                            if (lstRegId.Contains(Utility.Int32Dbnull(row[KcbDangkyKcb.Columns.IdKham], -1)))
                            {
                                row["ten_trangthai_thanhtoan"] = "Đã thanh toán";
                                row[KcbDangkyKcb.Columns.IdThanhtoan] = paymentId;
                                row[KcbDangkyKcb.Columns.TrangthaiThanhtoan] = 1;
                            }
                        }
                        _mDtDangkyPhongkham.AcceptChanges();
                        paymentId = Utility.Int32Dbnull(objPayment.IdThanhtoan);
                        if (PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan && ttbnChitrathucsu>0)
                        {
                            int kcbThanhtoanKieuinhoadon = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KIEUINHOADON", "1", false));
                            if (kcbThanhtoanKieuinhoadon == 1 || kcbThanhtoanKieuinhoadon == 3)
                                InHoadon(paymentId);
                            if (kcbThanhtoanKieuinhoadon == 2 || kcbThanhtoanKieuinhoadon == 3)
                             new INPHIEU_THANHTOAN_NGOAITRU().InBienlai(false, paymentId, objLuotkham);
                        }
                        Utility.SetMsg(lblMsg, "Thanh toán thành công", false);
                        break;
                    case ActionResult.Error:
                        Utility.SetMsg(lblMsg, "Lỗi khi thanh toán", true);
                        break;
                    case ActionResult.Cancel:
                        Utility.ShowMsg(ErrMsg);
                        break;
                }
            }
            catch(Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            finally
            {
                ModifyButtonCommandRegExam();
            }


        }
        private KcbPhieuthu CreatePhieuThu(KcbThanhtoan objPayment, decimal TONG_TIEN)
        {
            var objPhieuThu = new KcbPhieuthu();
            objPhieuThu.IdThanhtoan = objPayment.IdThanhtoan;
            objPhieuThu.MaPhieuthu = THU_VIEN_CHUNG.GetMaPhieuThu(globalVariables.SysDate, 0);
            objPhieuThu.SoluongChungtugoc = 1;
            objPhieuThu.LoaiPhieuthu = Convert.ToByte(0);
            objPhieuThu.NgayThuchien = globalVariables.SysDate;
            objPhieuThu.SoTien = TONG_TIEN;
            objPhieuThu.NguoiNop = globalVariables.UserName;
            objPhieuThu.IdNhanvien = globalVariables.gv_intIDNhanvien;
            objPhieuThu.IdKhoaThuchien = globalVariables.idKhoatheoMay;
            objPhieuThu.IdBenhnhan = objPayment.IdBenhnhan;
            objPhieuThu.MaLuotkham = objPayment.MaLuotkham;
            objPhieuThu.TaikhoanCo = "";
            objPhieuThu.TaikhoanNo = "";
            objPhieuThu.LydoNop = "Thu phí KCB bệnh nhân";
            objPhieuThu.NguoiTao = globalVariables.UserName;
            objPhieuThu.NgayTao = globalVariables.SysDate;
            return objPhieuThu;
        }
        void InHoadon(int _Payment_ID)
        {
            try
            {
                KcbThanhtoan objPayment = new Select().From(KcbThanhtoan.Schema).Where(KcbThanhtoan.IdThanhtoanColumn).IsEqualTo(_Payment_ID).ExecuteSingle<KcbThanhtoan>();
                if (objPayment == null)
                {
                    Utility.ShowMsg("Không lấy được thông tin hóa đơn thanh toán", "Thông báo lỗi", MessageBoxIcon.Warning);
                    return;
                }
                decimal TONG_TIEN = Utility.Int32Dbnull(objPayment.TongTien, -1);
                ActionResult actionResult = new KCB_THANHTOAN().UpdateDataPhieuThu(CreatePhieuThu(objPayment, TONG_TIEN));
                switch (actionResult)
                {
                    case ActionResult.Success:
                       new INPHIEU_THANHTOAN_NGOAITRU().IN_HOADON(_Payment_ID);
                        break;
                    case ActionResult.Error:
                        Utility.ShowMsg("Lỗi trong quá trình in hóa đơn", "Thông báo lỗi", MessageBoxIcon.Warning);
                        break;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi trong quá trình in hóa đơn\n" + ex.Message, "Thông báo lỗi");
            }
        }
      
      

      

        private void cmdThanhToanKham_Click(object sender, EventArgs e)
        {
            if (!Utility.isValidGrid(grdRegExam)) return;
            if (Utility.sDbnull(cmdThanhToanKham.Tag, "ABCD") == "TT")
                Thanhtoan();
            else
                HuyThanhtoan();
        }
        /// <summary>
        /// hàm thực hiện việc hủy phiếu khám bệnh
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdRegExam_ColumnButtonClick(object sender, ColumnActionEventArgs e)
        {
            if(e.Column.Key=="colDelete")
            {
                if (!IsValidData())
                    return;
                HuyThamKham();
            }
            if (e.Column.Key == "colIn")
            {
                InPhieu();
            }
            if (e.Column.Key == "colThanhtoan")
            {
                if (Utility.sDbnull(cmdThanhToanKham.Tag, "ABCD") == "TT")
                    Thanhtoan();
                else
                    HuyThanhtoan();
            }
        }

        #endregion
        private bool IsValidData()
        {
            if (!Utility.isValidGrid(grdRegExam)) return false;
            if (grdRegExam.CurrentRow == null) return false;
            int vRegId = Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdKham].Value, -1);
            string maLuotkham  = Utility.sDbnull(grdList.CurrentRow.Cells[KcbDangkyKcb.Columns.MaLuotkham].Value, -1);
            int idKhoaphong = Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells[KcbDangkyKcb.Columns.IdPhongkham].Value, -1);
            int idBenhnhan = Utility.Int32Dbnull(grdList.CurrentRow.Cells[KcbDangkyKcb.Columns.IdBenhnhan].Value, -1);
            KcbDangkyKcb objRegExam = KcbDangkyKcb.FetchByID(vRegId);
            if (objRegExam != null)
            {
                 if (objRegExam.IdKham <= 0) return true;
                if (Utility.Int32Dbnull(objRegExam.TrangthaiThanhtoan,0) > 0)
                {
                    Utility.ShowMsg("Đăng ký khám đang chọn đã thanh toán, Bạn không thể xóa", "Thông báo");
                    grdRegExam.Focus();
                    return false;
                }
                SqlQuery sqlQuery =
                    new Select().From(KcbDangkyKcb.Schema).Where(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(maLuotkham).And(KcbDangkyKcb.Columns.IdBenhnhan).IsEqualTo(idBenhnhan);
                if (sqlQuery.GetRecordCount() >= 2)
                {
                    if (Utility.DecimaltoDbnull(objRegExam.TyleTt,100) == 100 && THU_VIEN_CHUNG.IsBaoHiem(objLuotkham.IdLoaidoituongKcb))
                    {
                        Utility.ShowMsg("Bạn không thể xóa dịch vụ đăng ký lần 1 trước được. Mời bạn xóa dịch vụ đăng ký lần 2,3 trước", "Thông báo");
                        grdRegExam.Focus();
                        return false;
                    }
                }
                sqlQuery = new Select().From(NghiomLog.Schema)
                    .Where(NghiomLog.Columns.MaLuotkham).IsEqualTo(maLuotkham)
                    .And(NghiomLog.Columns.IdBenhnhan).IsEqualTo(idBenhnhan);
                if (sqlQuery.GetRecordCount() > 0)
                {
                    Utility.ShowMsg("Bệnh nhân đã có giấy nghỉ ốm. Mời bạn qua hủy giấy nghỉ ốm trước khi thực hiện xóa bệnh nhân", "Thông báo");
                    return false;
                }
                sqlQuery = new Select().From(KcbPhieuchuyenvien.Schema)
                    .Where(KcbPhieuchuyenvien.Columns.MaLuotkham).IsEqualTo(maLuotkham)
                    .And(KcbPhieuchuyenvien.Columns.IdBenhnhan)
                    .IsEqualTo(idBenhnhan)
                    .And(KcbPhieuchuyenvien.Columns.IdKhoanoitru)
                    .IsEqualTo(idKhoaphong);
                if (sqlQuery.GetRecordCount() > 0)
                {
                    Utility.ShowMsg("Bệnh nhân đã có giấy chuyển viện. Mời bạn qua hủy chuyển viện trước khi thực hiện xóa bệnh nhân", "Thông báo");
                    return false;
                }

                if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_XOATHONGTINLANKHAM_FULL", "0",false)=="1")
                {
                    SqlQuery q =
                        new Select().From(KcbChidinhclsChitiet.Schema).Where(KcbChidinhclsChitiet.Columns.IdKham).IsEqualTo(
                            objRegExam.IdKham).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
                    if (q.GetRecordCount() > 0)
                    {
                        Utility.ShowMsg("Đăng ký khám đang chọn đã được bác sĩ chỉ định CLS và đã được thanh toán. Yêu cầu Hủy thanh toán các chỉ định CLS trước khi hủy phòng khám", "Thông báo");
                        grdRegExam.Focus();
                        return false;
                    }
                    SqlQuery qPres =
                        new Select().From(KcbDonthuocChitiet.Schema).Where(KcbDonthuocChitiet.Columns.IdKham).IsEqualTo(
                            objRegExam.IdKham).And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
                    if (qPres.GetRecordCount() > 0)
                    {
                        Utility.ShowMsg("Đăng ký khám đang chọn đã được bác sĩ kê đơn thuốc và đã được thanh toán. Yêu cầu hủy thanh toán đơn thuốc trước khi hủy phòng khám", "Thông báo");
                        grdRegExam.Focus();
                        return false;
                    }
                }
                else//Nếu có chỉ định CLS hoặc thuốc thì không cho phép xóa
                {
                    SqlQuery q =
                        new Select().From(KcbChidinhcl.Schema).Where(KcbChidinhcl.Columns.IdKham).IsEqualTo(
                            objRegExam.IdKham);
                    if (q.GetRecordCount() > 0)
                    {
                        Utility.ShowMsg("Đăng ký khám đang chọn đã được bác sĩ chỉ định CLS. Yêu cầu xóa chỉ định CLS trước khi hủy phòng khám", "Thông báo");
                        grdRegExam.Focus();
                        return false;
                    }
                    SqlQuery qPres =
                        new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.IdKham).IsEqualTo(objRegExam.IdKham);
                    if (qPres.GetRecordCount() > 0)
                    {
                        Utility.ShowMsg("Đăng ký khám đang chọn đã được bác sĩ kê đơn thuốc. Yêu cầu xóa đơn thuốc trước khi hủy phòng khám", "Thông báo");
                        grdRegExam.Focus();
                        return false;
                    }
                }
               
            }
            return true;
        }
        private void frm_KCB_DSACH_BNHAN_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11) Utility.ShowMsg(this.ActiveControl.Name);      
            if (e.KeyCode == Keys.F3) cmdTimKiem.PerformClick();
            if (e.KeyCode == Keys.Enter) SendKeys.Send("{TAB}");
            if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if (e.KeyCode == Keys.F1) tabChiDinh.SelectedTab = Tabpagedangky;
            if (e.KeyCode == Keys.F2) tabChiDinh.SelectedTab = tabPageChiDinh;
            if (e.KeyCode == Keys.N && e.Control) cmdThemMoiBN.PerformClick();
            if (e.KeyCode == Keys.U && e.Control) cmdSuaThongTinBN.PerformClick();
            if (e.KeyCode == Keys.D && e.Control) cmdXoaBenhNhan.PerformClick();
            if (e.KeyCode == Keys.K && e.Control) cmdThemLanKham.PerformClick();
        }
        /// <summary>
        /// hàm thực hiện việc xóa thông tin bệnh nhân
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdXoaBenhNhan_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Utility.isValidGrid(grdList))
                {
                    Utility.ShowMsg("Bạn phải chọn ít nhất 1 bệnh nhân để xóa");
                    return;
                }
                string errMgs = "";
                string vMaLuotkham =
                   Utility.sDbnull(
                     grdList.GetValue(KcbLuotkham.Columns.MaLuotkham),
                       "");
                int vPatientId =
                     Utility.Int32Dbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);

                if (!IsValidDeleteData()) return;
                if (Utility.AcceptQuestion("Bạn có muốn xóa thông tin lần khám này không", "Thông báo", true))
                {
                    myTrace.FunctionID = globalVariables.FunctionID;
                    myTrace.FunctionName = globalVariables.FunctionName;
                    ActionResult actionResult = _KCB_DANGKY.PerformActionDeletePatientExam(myTrace,vMaLuotkham,
                                                                                                       vPatientId, ref errMgs);
                    switch (actionResult)
                    {
                        case ActionResult.Success:
                                grdList.CurrentRow.BeginEdit();
                                grdList.CurrentRow.Delete();
                                grdList.CurrentRow.EndEdit();
                                grdList.UpdateData();
                                grdList_SelectionChanged(grdList, e);
                            m_dtPatient.AcceptChanges();
                            UpdateGroup();
                            THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                                               string.Format(
                                                   "Xóa bệnh nhân có mã lượt khám là: {0}, và mã bệnh nhân là {1}",
                                                   vMaLuotkham, vPatientId), action.Delete);
                            //Utility.ShowMsg("Xóa lần khám thành công", "Thành công");
                            break;
                        case ActionResult.Exception:
                            if (errMgs != "")
                                Utility.ShowMsg(errMgs);
                            else
                                Utility.ShowMsg("Bệnh nhân đã có thông tin chỉ định dịch vụ hoặc đơn thuốc... /n bạn không thể xóa lần khám này", "Thông báo");
                            break;
                        case ActionResult.Error:
                            Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin", "Thông báo");
                            break;
                    }
                }
                ModifyButtonCommandRegExam();
                ModifyCommand();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ ex.Message);
            }
            finally
            {
                GC.Collect();
            }
        }
        private bool IsValidDeleteData()
        {
             string vMaLuotkham =
              Utility.sDbnull(
                grdList.GetValue(KcbLuotkham.Columns.MaLuotkham),
                  "");
           int vPatientId =
                Utility.Int32Dbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
           if (objLuotkham != null)
           {
               if (objLuotkham.TrangthaiNgoaitru > 0)
               {
                   Utility.ShowMsg("Bệnh nhân đang chọn đã thực hiện khám ngoại trú nên bạn không được phép xóa");
                   return false;
               }
               if (objLuotkham.TrangthaiNoitru > 0)
               {
                   Utility.ShowMsg("Bệnh nhân đang chọn đã nhập viện nội trú nên bạn không được phép xóa");
                   return false;
               }
           }
            SqlQuery sqlQuery = new Select().From(KcbDangkyKcb.Schema)
                .Where(KcbDangkyKcb.Columns.MaLuotkham).IsEqualTo(vMaLuotkham)
                .And(KcbDangkyKcb.Columns.IdBenhnhan).IsEqualTo(vPatientId)
                .And(KcbDangkyKcb.Columns.TrangthaiThanhtoan).IsEqualTo(1);
            if(sqlQuery.GetRecordCount()>0)
            {
                Utility.ShowMsg("Bản ghi trong đăng ký khám đã thanh toán, Bạn không xóa được");
                return false;
            }
            sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema)
                .Where(KcbChidinhclsChitiet.Columns.IdChidinh).In(
                    new Select(KcbChidinhcl.Columns.IdChidinh).From(KcbChidinhcl.Schema).Where(
                        KcbChidinhcl.Columns.MaLuotkham).IsEqualTo(vMaLuotkham).And(KcbChidinhcl.Columns.IdBenhnhan).
                        IsEqualTo(vPatientId)).And(KcbChidinhclsChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
            if (sqlQuery.GetRecordCount() > 0)
            {
                Utility.ShowMsg("Bạn không thể xóa bệnh nhân trên vì bệnh nhân đã thanh toán một số dịch vụ cận lâm sàng", "Thông báo");
                return false;
            }
            sqlQuery = new Select().From(KcbDonthuoc.Schema)
                .Where(KcbDonthuoc.Columns.MaLuotkham).IsEqualTo(vMaLuotkham).And(KcbDonthuoc.Columns.IdBenhnhan).
                        IsEqualTo(vPatientId)
                .And(KcbDonthuoc.Columns.TrangthaiThanhtoan).IsEqualTo(1);
            if (sqlQuery.GetRecordCount() > 0)
            {
                Utility.ShowMsg("Bạn không thể xóa bệnh nhân trên vì bệnh nhân đã có đơn thuốc được thanh toán", "Thông báo");
                return false;
            }
            sqlQuery = new Select().From(KcbThanhtoan.Schema)
                .Where(KcbThanhtoan.Columns.MaLuotkham).IsEqualTo(vMaLuotkham)
                .And(KcbThanhtoan.Columns.IdBenhnhan).IsEqualTo(vPatientId);
            if(sqlQuery.GetRecordCount()>0)
            {
                Utility.ShowMsg("Bệnh nhân đã có hóa đơn. Mời bạn qua hủy hóa đơn trước khi thực hiện xóa bệnh nhân", "Thông báo");
                return false;
            }
            sqlQuery = new Select().From(NghiomLog.Schema)
             .Where(NghiomLog.Columns.MaLuotkham).IsEqualTo(vMaLuotkham)
             .And(NghiomLog.Columns.IdBenhnhan).IsEqualTo(vPatientId)
             .And(NghiomLog.Columns.TrangThai).IsEqualTo(0);
            if (sqlQuery.GetRecordCount() > 0)
            {
                Utility.ShowMsg("Bệnh nhân đã có giấy nghỉ ốm. Mời bạn qua hủy giấy nghỉ ốm trước khi thực hiện xóa bệnh nhân", "Thông báo");
                return false;
            }
            sqlQuery = new Select().From(KcbPhieuchuyenvien.Schema)
           .Where(KcbPhieuchuyenvien.Columns.MaLuotkham).IsEqualTo(vMaLuotkham)
           .And(KcbPhieuchuyenvien.Columns.IdBenhnhan).IsEqualTo(vPatientId);
            if (sqlQuery.GetRecordCount() > 0)
            {
                Utility.ShowMsg("Bệnh nhân đã có giấy chuyển viện. Mời bạn qua hủy chuyển viện trước khi thực hiện xóa bệnh nhân", "Thông báo");
                return false;
            }
            return true;
        }
        /// <summary>
        /// ham thực hiện viecj in phiếu cỉnh định
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <summary>
        /// hàm thực hiện việc chọn kiểu khám bệnh
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cboKieuKham_ValueChanged(object sender, EventArgs e)
        {
            if (cboKieuKham.SelectedIndex >= 0)
            {
                DmucDichvukcb objDichvuKCB =
                    DmucDichvukcb.FetchByID(Utility.Int32Dbnull(cboKieuKham.Value));
                if (objDichvuKCB != null)
                {
                    Utility.SetMsg(lblDonGia, Utility.sDbnull(objDichvuKCB.DonGia), true);
                    Utility.SetMsg(lblPhuThu, Utility.sDbnull(objDichvuKCB.PhuthuDungtuyen), true);
                }
                else
                {
                    Utility.SetMsg(lblDonGia, Utility.sDbnull(0), true);
                    Utility.SetMsg(lblPhuThu, Utility.sDbnull(0), true);
                }
            }
        }
        /// <summary>
        /// hàm thực hiện viec lọc thông in trên lưới
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
        {
            ModifyCommand();
        }

        private void grdList_AddingRecord(object sender, CancelEventArgs e)
        {
            ModifyCommand();
        }

        private void lblDonGia_Click(object sender, EventArgs e)
        {

        }

        private void lblDonGia_TextChanged(object sender, EventArgs e)
        {
            Utility.FormatCurrencyHIS(lblDonGia);
        }

        private void lblPhuThu_TextChanged(object sender, EventArgs e)
        {
            Utility.FormatCurrencyHIS(lblPhuThu);
        }

        private void grdRegExam_SelectionChanged(object sender, EventArgs e)
        {
            ModifyButtonCommandRegExam();
        }

        private void grdAssignDetail_SelectionChanged(object sender, EventArgs e)
        {
            ModifycommandAssignDetail();
        }

        private void txtPatientCode_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                errorProvider1.Clear();
                var dtPatient = new DataTable();
                if (e.KeyCode == Keys.Enter && Utility.DoTrim(txtPatientCode.Text.Trim()) != "") 
                {
                    string _ID = txtPatient_ID.Text.Trim();
                    string patient_ID = Utility.GetYY(DateTime.Now) + Utility.FormatNumberToString(Utility.Int32Dbnull(txtPatientCode.Text, 0), "000000");
                    txtPatient_ID.Clear();
                    txtPatientCode.Text = patient_ID;
                    TimKiemThongTin(false);
                    if (grdList.RowCount == 1) grdList_SelectionChanged(grdList, new EventArgs());
                    txtPatient_ID.Text = _ID;
                }
            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin bệnh nhân");
                //throw;
            }
        }

        private void txtPatient_ID_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                errorProvider1.Clear();
                var dtPatient = new DataTable();
                if (e.KeyCode == Keys.Enter && Utility.DoTrim(txtPatient_ID.Text.Trim())!="") 
                {
                    string _code = txtPatientCode.Text.Trim();
                    txtPatientCode.Clear();
                    TimKiemThongTin(false);
                    if (grdList.RowCount == 1) grdList_SelectionChanged(grdList, new EventArgs());
                    txtPatientCode.Text = _code;
                }
            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin bệnh nhân");
                //throw;
            }
        }

       

        private void cmdCauhinh_Click(object sender, EventArgs e)
        {
            frm_Properties frm = new frm_Properties(PropertyLib._KCBProperties);
            frm.ShowDialog();
            CauHinh();
        }

        private void mnuUpdateMalankham_Click(object sender, EventArgs e)
        {
            VNS.HIS.UI.Forms.Dungchung.frmUpdateMaLanKham frm = new frmUpdateMaLanKham();
            frm.txtmabenhnhancu.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value);
            frm.txtidbenhnhancu.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.IdBenhnhan].Value);
            frm.ShowDialog();
        }

        private void mnuUpdateMaBenhAn_Click(object sender, EventArgs e)
        {
            var frm = new frmUpdateMaBenhAn();
            frm.txtmalankham.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value);
            frm.txtidbenhnhancu.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.IdBenhnhan].Value);
            frm.ShowDialog();
        }

        private void mnuUpdateMaBenhNhan_Click(object sender, EventArgs e)
        {
            var frm = new frmUpdateMaBenhNhan();
            frm.txtmabenhnhancu.Text = Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.IdBenhnhan].Value);
            frm.ShowDialog();
        }

        private void cmdNhapVien_Click(object sender, EventArgs e)
        {
            string eMessage = THU_VIEN_CHUNG.thamkham_soluong_khambenh_theobacsy(globalVariables.SysDate, globalVariables.gv_intIDNhanvien);
            if (eMessage != "")
            {
                Utility.ShowMsg(eMessage, "Cảnh báo", MessageBoxIcon.Warning);
            }
            if (objLuotkham.TrangthaiNoitru > 1)
            {
                Utility.ShowMsg(
                    "Bệnh nhân đã được điều trị nội trú nên bạn chỉ có thể xem và không được phép sửa các thông tin thăm khám");
                return;
            }
            var frm = new frm_Nhapvien();
            frm.id_kham = Utility.Int32Dbnull(grdRegExam.CurrentRow.Cells["id_kham"].Value);
            frm.objLuotkham = objLuotkham;
            frm.ShowDialog();
            if (frm.b_Cancel)
            {
                TimKiemThongTin(true);
            }
        }

        private void mnuupdatengaykham_Click(object sender, EventArgs e)
        {
            var frm = new FrmUpdateNgaykham(Utility.sDbnull(grdList.CurrentRow.Cells["ma_luotkham"].Value));
            frm.ShowDialog();
        }

        private void cmdInphieuravien_Click(object sender, EventArgs e)
        {
            try
            {
                string maLankham = Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value);
                Utility.WaitNow(this);
                DataTable dtData =
                    SPs.NoitruInphieuravien(Utility.DoTrim(maLankham)).GetDataSet().Tables[0];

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
                var objForm = new frmPrintPreview(tieude, crpt, true,
                    dtData.Rows.Count > 0);
                crpt.SetDataSource(dtData);

                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = "noitru_phieuravien";
                Utility.SetParameterValue(crpt, "StaffName", StaffName);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt, "sCurrentDate",
                    Utility.FormatDateTimeWithThanhPho(Convert.ToDateTime(dtData.Rows[0]["ngay_ravien"].ToString())));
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

        private void chkIntach_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIntach.Checked)
            {
                File.WriteAllText(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt", "1");
            }
            else
            {
                File.WriteAllText(Application.StartupPath + "\\CAUHINH\\chkintachphieu.txt", "0");
            }
        }

        private void cmdchidinhhangloat_Click(object sender, EventArgs e)
        {
            try
            {


                KcbLuotkham luotkham = CreatePatientExam();
                KcbDanhsachBenhnhan objbenhnhan = CreatePatientInfo();
                if (luotkham != null)
                {
                    var frm = new frm_KCB_CHIDINH_CLS("-GOI,-TIEN,-CHIPHITHEM", 0);
                    frm.Exam_ID = -1;
                    frm.txtAssign_ID.Text = "-100";
                    frm.objLuotkham = luotkham;
                    frm.objBenhnhan = objbenhnhan;
                    frm.txtidkham.Text = Utility.sDbnull(grdRegExam.GetValue("id_kham"), -1);
                    frm.m_eAction = action.Insert;
                    frm.HosStatus = 0;
                    frm.ShowDialog();
                    if (!frm.m_blnCancel)
                    {
                        LoadChiDinh();
                        UpdateSumOfChiDinh();
                    }
                    ModifycommandAssignDetail();
                }
                ModifyCommand();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
           
        }

        private void cmdnhapsinhton_Click(object sender, EventArgs e)
        {
            KcbLuotkham luotkham = CreatePatientExam();
            if (luotkham != null)
            {
                frmChisoSinhton frm = new frmChisoSinhton();
                frm.ObjLuotkham = luotkham;
                frm.idKham = -1;
                frm.idPhieuDtri = -1;
                frm.loaidieutri = "0";
                frm._menAction = action.Insert;
                frm.ShowDialog();
            }
          
        }

        private void tablist_SelectedTabChanged(object sender, Janus.Windows.UI.Tab.TabEventArgs e)
        {
            if (Utility.isValidGrid(grdList))
            {
                int idbenhnhan = Utility.Int32Dbnull(grdList.CurrentRow.Cells["id_benhnhan"].Value, -1);
                if (idbenhnhan > 0 && tablist.SelectedTab == tablichsu)
                {
                    if (kieukham.Contains("KTC"))
                    {
                        KcbDanhsachBenhnhan objBenhnhan = KcbDanhsachBenhnhan.FetchByID(idbenhnhan);
                        var ucLichsu = new Uc_Lichsu_TiemChungcs(objBenhnhan)
                        {
                            Dock = DockStyle.Fill,
                            Visible = true,
                        };
                        tablichsu.Controls.Clear();
                        tablichsu.Controls.Add(ucLichsu);
                    }
                    else
                    {
                        var ucLichsu = new Uc_lichsu_kcb(Utility.Int32Dbnull(objLuotkham.IdBenhnhan))
                        {
                            Dock = DockStyle.Fill,
                            Visible = true,
                        };
                        tablichsu.Controls.Clear();
                        tablichsu.Controls.Add(ucLichsu);
                    }
                 
                }
            }
       
        }

        private void cmdDangkygoi_Click(object sender, EventArgs e)
        {
            try
            {
                var frm = new frm_dangky_goikham();
                frm.PatientCode = Utility.sDbnull(grdList.GetValue("ma_luotkham"));
                frm.isCallForm = true;
                frm.ShowDialog();
                grdList_SelectionChanged(sender, e);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cboDanhSachGoi_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (_allowTextChanged)
                NapThongtinDichvuKcb();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdThemLanKham_Click_1(object sender, EventArgs e)
        {

        }

        private void cmdXoaBenhNhan_Click_1(object sender, EventArgs e)
        {

        }

        private void cmdCapnhapthuchien_Click(object sender, EventArgs e)
        {
            try
            {
                if (objLuotkham != null)
                {
                    FrmLuaChonBacsyThuchien frm = new FrmLuaChonBacsyThuchien();
                    frm.txtSoPhieu.Text = objLuotkham.MaLuotkham;
                    frm.txtSoPhieu.Enabled = false;
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cboPrintPreviewCLS_SelectedIndexChanged(object sender, EventArgs e)
        {
            PropertyLib._MayInProperties.PreviewInCLS = cboPrintPreviewCLS.SelectedIndex == 0;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

        private void cboA4Cls_SelectedIndexChanged(object sender, EventArgs e)
        {
            PropertyLib._MayInProperties.CoGiayInCLS = cboA4Cls.SelectedIndex == 0 ? Papersize.A4 : Papersize.A5;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

        private void cboPrinterThamkham_SelectedIndexChanged(object sender, EventArgs e)
        {
            SaveDefaultPrinter();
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
        private void LoadLaserPrintersCLS()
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
                    cboPrinterThamkham.Items.Clear();
                    for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
                    {
                        pkInstalledPrinters = PrinterSettings.InstalledPrinters[i];
                        cboPrinterThamkham.Items.Add(pkInstalledPrinters);
                    }
                }
                catch (Exception ex)
                {
                    Utility.CatchException(ex);
                }
                finally
                {
                    m_strDefaultLazerPrinterName = Utility.sDbnull(PropertyLib._MayInProperties.TenMayInBienlai);

                    cboPrinterThamkham.Text = m_strDefaultLazerPrinterName;
                }
            }
        }
    }
}
