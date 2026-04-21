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
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using  VNS.UCs;


namespace VNS.HIS.UI.THUOC
{
    public partial class frm_themmoi_PhieuDuTru : Form
    {
        private DataTable m_Thuoc = new DataTable();
        public string KieuThuocVt = "THUOC";
        public GridEX grdList;
        public action m_enAction = action.Insert;
        public DataTable p_mDataPhieuNhapKho = new DataTable();
        private DataTable m_dtKhoXuat, m_dtKhoLinh, m_KhoaLinh = new DataTable();
        public bool b_Cancel = true;
        bool hasLoaded = false;
        public int id_phieu_dutru = -1;
        public frm_themmoi_PhieuDuTru(string KIEU_THUOC_VT)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            this.KieuThuocVt = KIEU_THUOC_VT;
            txtthuoc._OnEnterMe += new UCs.AutoCompleteTextbox_Thuoc.OnEnterMe(txtthuoc__OnEnterMe);
            txtSoluongdutru.KeyDown += new KeyEventHandler(txtSoluongdutru_KeyDown);
            txtthuoc._OnSelectionChanged += new UCs.AutoCompleteTextbox_Thuoc.OnSelectionChanged(txtthuoc__OnSelectionChanged);
            grdListChiTiet.SelectionChanged += new EventHandler(grdListChiTiet_SelectionChanged);
            this.KeyDown += new KeyEventHandler(frm_themmoi_PhieuDuTru_KeyDown);
            mnuHuy.Click += new EventHandler(mnuHuy_Click);
            mnuHuyAll.Click += new EventHandler(mnuHuyAll_Click);
            chkUpdate.CheckedChanged += new EventHandler(chkUpdate_CheckedChanged);
            chkHienthithuoccoDutru.CheckedChanged += new EventHandler(chkHienthithuoccoDutru_CheckedChanged);
            dtNgayNhap.Value = globalVariables.SysDate; 
        }

        void chkHienthithuoccoDutru_CheckedChanged(object sender, EventArgs e)
        {
            m_Thuoc.DefaultView.Sort = chkHienthithuoccoDutru.Checked ? "COQUANHE desc,ten_thuoc,ten_donvitinh" : "ten_thuoc,ten_donvitinh"; 
        }

        void chkUpdate_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        void grdListChiTiet_SelectionChanged(object sender, EventArgs e)
        {
            if (!Utility.isValidGrid(grdListChiTiet))
            {
                mnuHuy.Enabled = false;

            }
            else
            {
                decimal soluong = Utility.DecimaltoDbnull(grdListChiTiet.GetValue("SO_LUONG"), 0);
                mnuHuy.Enabled = soluong > 0;
            }
        }

        void mnuHuyAll_Click(object sender, EventArgs e)
        {
            Huydutru();

        }

        void mnuHuy_Click(object sender, EventArgs e)
        {
            Huydutru();
        }

        void frm_themmoi_PhieuDuTru_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) SendKeys.Send("{TAB}");
            if (e.KeyCode == Keys.Escape) this.Close();
            if (e.KeyCode == Keys.S && e.Control) cmdSave_Click(cmdSave, new EventArgs());
        }

        void txtthuoc__OnSelectionChanged()
        {
            try
            {
                int _idthuoc = Utility.Int32Dbnull(txtthuoc.MyID, -1);
                if (_idthuoc > 0)
                {
                    var q = from p in grdListChiTiet.GetDataRows()
                            where Utility.Int32Dbnull(p.Cells[DmucThuoc.Columns.IdThuoc].Value, 0) == _idthuoc
                            select p;
                    if (q.Count() > 0)
                    {
                        grdListChiTiet.MoveTo(q.First());
                    }
                }
                else
                {
                    grdListChiTiet.MoveFirst();
                }
            }
            catch
            {
            }
        }

        void txtSoluongdutru_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter && Utility.Int32Dbnull(txtthuoc.MyID, -1) > 0)
                {
                    int idthuoc = Utility.Int32Dbnull(txtthuoc.MyID, -1);
                    int soluong = Utility.Int32Dbnull(Utility.DecimaltoDbnull(txtSoluongdutru.Text, 0));
                    var q = from p in grdListChiTiet.GetDataRows()
                            where Utility.Int32Dbnull(p.Cells[DmucThuoc.Columns.IdThuoc].Value, 0) == idthuoc
                            select p;

                    if (q.Any())
                    {
                        new Update(TPhieuNhapxuatthuocChitiet.Schema)
                           .Set(TPhieuNhapxuatthuocChitiet.Columns.SoLuong).EqualTo(soluong)
                          .Where(TPhieuNhapxuatthuocChitiet.Columns.IdThuoc).IsEqualTo(idthuoc).Execute();
                    }
                    else
                    {
                        TPhieuNhapxuatthuocChitiet objThongTin = new TPhieuNhapxuatthuocChitiet();
                        objThongTin.IdPhieuchitiet = -1;
                        objThongTin.IdPhieuchitiet = id_phieu_dutru;
                        objThongTin.IdThuoc = idthuoc;
                        objThongTin.SoLuong = Utility.DecimaltoDbnull(txtSoluongdutru.Text, 0);
                        objThongTin.SoLo = "";
                        objThongTin.MaNhacungcap = Utility.sDbnull(txtNhacungcap.MyCode, "");
                        objThongTin.IdThuockho = -1;
                        objThongTin.IsNew = true;
                        objThongTin.Save();
                    }
                    txtthuoc.ResetText();
                    txtthuoc.Focus();
                }
            }
            catch(Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        void txtthuoc__OnEnterMe()
        {
            int _idthuoc = Utility.Int32Dbnull(txtthuoc.MyID, -1);
            if (_idthuoc > 0)
            {
                if (m_Thuoc != null && m_Thuoc.Columns.Count > 0)
                {
                    DataRow[] dr = m_Thuoc.Select(DmucThuoc.Columns.IdThuoc + "=" + _idthuoc.ToString());
                    if (dr.Length > 0)
                    {
                        txtSoluongdutru.Text = Utility.sDbnull(dr[0]["SO_LUONG"], "0");
                    }
                }

                txtSoluongdutru.Focus();
                txtSoluongdutru.SelectAll();
            }
            else
            {
                txtSoluongdutru.Clear();
            }
        }
        private void LoadKho()
        {
            m_dtKhoXuat = KieuThuocVt == "THUOC" ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
            txtKhonhap.Init(m_dtKhoXuat, new List<string>() { TDmucKho.Columns.IdKho, TDmucKho.Columns.MaKho, TDmucKho.Columns.TenKho });
        }
        private void frm_themmoi_PhieuDuTru_Load(object sender, EventArgs e)
        {
            AutocompleteThuoc();
            LoadKho();
            hasLoaded = true;
            LoadThongTinThuoc();
            txtNhanvien.Init(CommonLoadDuoc.LAYTHONGTIN_NHANVIEN());
            if (globalVariables.gv_intIDNhanvien <= 0)
            {
                txtNhanvien.SetId(-1);
            }
            else
            {
                txtNhanvien.SetId(globalVariables.gv_intIDNhanvien);
            }
        }
        private void AutocompleteThuoc()
        {

            try
            {
                DataTable _dataThuoc = new Select().From(DmucThuoc.Schema).Where(DmucThuoc.KieuThuocvattuColumn).IsEqualTo(KieuThuocVt).And(DmucThuoc.TrangThaiColumn).IsEqualTo(1).ExecuteDataSet().Tables[0];
                if (_dataThuoc == null)
                {
                    txtthuoc.dtData = null;
                    return;
                }
                txtthuoc.dtData = _dataThuoc;
                txtthuoc.ChangeDataSource();
            }
            catch
            {
            }
        }
        private void LoadThongTinThuoc()
        {
            if (!hasLoaded || Utility.Int16Dbnull(txtKhonhap.MyID, -1) <= 0)
            {
                m_Thuoc.Rows.Clear();
                return;
            }
            else
                m_Thuoc = SPs.ThuocLaythongtinDutruthuoc(Utility.Int16Dbnull(txtKhonhap.MyID,-1), KieuThuocVt,-1).GetDataSet().Tables[0];
            Utility.SetDataSourceForDataGridEx_Basic(grdListChiTiet, m_Thuoc, true, true, "1=1", "COQUANHE desc,ten_thuoc,ten_donvitinh");
        }
        private void grdListChiTiet_CellUpdated(object sender, ColumnActionEventArgs e)
        {
            try
            {
                if (grdListChiTiet.CurrentRow != null && grdListChiTiet.CurrentRow.RowType == RowType.Record)
                {
                  
                    grdListChiTiet.UpdateData();
                    grdListChiTiet.Refetch();
                    m_Thuoc.AcceptChanges();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:", ex.Message);
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Utility.AcceptQuestion("Bạn có chắc chắn muốn lưu lại toàn bộ thông tin dự trù thuốc/vật tư trong kho?", "Thông báo", true)) 
                    return;
                foreach (GridEXRow _row in grdListChiTiet.GetDataRows())
                {
                    int idthuoc = Utility.Int32Dbnull(_row.Cells[DmucThuoc.Columns.IdThuoc], 0);
                    Int16 idkho = Utility.Int16Dbnull(txtKhonhap.MyID);
                    decimal soluong = Utility.DecimaltoDbnull(grdListChiTiet.GetValue("soluong_yeucau"), 0);

                    if (soluong <= 0)
                    {
                        new Delete().From(TPhieuDutruChitiet.Schema)
                            .Where(TPhieuDutruChitiet.Columns.IdThuoc)
                            .IsEqualTo(idthuoc)
                            .And(TPhieuDutruChitiet.Columns.IdPhieuDutru).IsEqualTo(id_phieu_dutru).Execute();
                    }
                    else
                    {
                        new Update(TPhieuDutruChitiet.Schema)
                            .Set(TPhieuDutruChitiet.Columns.SoluongYeucau).EqualTo(soluong) 
                            .Where(TPhieuDutruChitiet.Columns.IdThuoc).IsEqualTo(idthuoc)
                            .And(TPhieuDutruChitiet.Columns.IdPhieuDutru).IsEqualTo(id_phieu_dutru).Execute();
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:", ex.Message);
            }
        }
        private void cmdHuydutru_all_Click(object sender, EventArgs e)
        {
            Huydutru();
        }
        void Huydutru()
        {
            try
            {
                foreach (GridEXRow _row in grdListChiTiet.GetDataRows())
                {
                    int idthuoc = Utility.Int32Dbnull(_row.Cells[TPhieuDutruChitiet.Columns.IdThuoc], 0);
                    int idChitietDutru = Utility.Int32Dbnull(_row.Cells[TPhieuDutruChitiet.Columns.IdChitietDutru], 0);
                     new Delete().From(TPhieuDutruChitiet.Schema).Where(TPhieuDutruChitiet.Columns.IdThuoc).IsEqualTo(idthuoc)
                            .And(TPhieuDutruChitiet.Columns.IdChitietDutru).IsEqualTo(idChitietDutru).Execute();
                }
            }
            catch(Exception ex)
            {
                Utility.ShowMsg("Lỗi:", ex.Message);
            }
        }

        private void cmdPrint_Click(object sender, EventArgs e)
        {
            try
            {
               
                //Truyền dữ liệu vào datatable
                DataTable mDtReport = BAOCAO_THUOC.ThuocLaythongtinInphieuDutruthuoc(Utility.Int16Dbnull(txtKhonhap.MyID, -1), KieuThuocVt);
                THU_VIEN_CHUNG.CreateXML(mDtReport, "thuoc_PhieuDutru.xml");
                
                if (mDtReport.Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không tìm thấy dữ liệu cho báo cáo", "Thông báo", MessageBoxIcon.Warning);
                    return;
                }
                
                //Add logo vào datatable
                Utility.UpdateLogotoDatatable(ref mDtReport);
                string tieude = "", reportname = "";
                string mabaocao =  "thuoc_PhieuDutru";
                var crpt = Utility.GetReport(mabaocao, ref tieude, ref reportname);
                if (crpt == null) return;

                //baocaO_TIEUDE1.TIEUDE
                frmPrintPreview objForm = new frmPrintPreview(tieude, crpt, true, mDtReport.Rows.Count <= 0 ? false : true);
                crpt.SetDataSource(mDtReport);

                objForm.mv_sReportFileName = System.IO.Path.GetFileName(reportname);
                objForm.mv_sReportCode = mabaocao;
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(globalVariables.SysDate));
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky", "");
                Utility.SetParameterValue(crpt, "tenkho", txtKhonhap.Text);


                objForm.crptViewer.ReportSource = crpt;
                objForm.ShowDialog();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:"+ exception.Message);
            }
        }
      
    }
}
