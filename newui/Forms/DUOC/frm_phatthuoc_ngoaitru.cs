using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.GridEX;
using VNS.HIS.BusRule.Classes;
using VNS.Libs;
using SubSonic;
using VNS.HIS.DAL;
using System.IO;
using VNS.Libs.AppUI;
using VNS.Properties;
using VNS.HIS.NGHIEPVU.THUOC;

namespace VNS.HIS.UI.THUOC
{


    public partial class frm_phatthuoc_ngoaitru : Form
    {
        private int Distance = 488;
        private NLog.Logger log;
        private string _fileName = string.Format("{0}/{1}", Application.StartupPath, string.Format("SplitterDistancefrm_PhieuXuatBN.txt"));
        private DataTable _mDtDataDonThuoc = new DataTable();
        private DataTable _mDtDataPresDetail = new DataTable();
        string kieuthuoc_vt = "THUOC";
        string tutruc = "0";
        private int SplitterDistance
        {
            get { return Distance; }
            set { Distance = value; }
        }
        public frm_phatthuoc_ngoaitru(string kieuthuocVt)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            if (!kieuthuocVt.Contains(';'))
            {
                this.kieuthuoc_vt = kieuthuocVt;
            }
            else
            {
                this.kieuthuoc_vt = kieuthuocVt.Split(';').ToList()[0];
                this.tutruc = kieuthuocVt.Split(';').ToList()[1];
            }
           
            InitEvents();
            dtFromdate.Value = globalVariables.SysDate;
            dtToDate.Value = globalVariables.SysDate;
            log = NLog.LogManager.GetLogger(this.Name);
            dtNgayPhatThuoc.Value = globalVariables.SysDate;
            CauHinh();
            cmdConfig.Visible = uiButton1.Visible = globalVariables.IsAdmin; 
        }
        void InitEvents()
        {
            
            this.Load += new System.EventHandler(this.frm_phatthuoc_ngoaitru_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_phatthuoc_ngoaitru_KeyDown);
            this.txtPres_ID.Click += new System.EventHandler(this.txtPres_ID_Click);
            this.txtPres_ID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPres_ID_KeyDown);
            this.txtPID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPID_KeyDown_1);
            
            this.radTatCa.CheckedChanged += new System.EventHandler(this.radTatCa_CheckedChanged);
            this.radChuaXacNhan.CheckedChanged += new System.EventHandler(this.radChuaXacNhan_CheckedChanged);
            this.radDaXacNhan.CheckedChanged += new System.EventHandler(this.radDaXacNhan_CheckedChanged);
            this.cmdSearch.Click += new System.EventHandler(this.cmdSearch_Click);
            this.chkByDate.CheckedChanged += new System.EventHandler(this.chkByDate_CheckedChanged);
            cmdKiemTraSoLuong.Click+=new EventHandler(cmdKiemTraSoLuong_Click);
            grdPres.ApplyingFilter+=new CancelEventHandler(grdPres_ApplyingFilter);
           
        }

       
        private void CauHinh()
        {
            cmdHuyDonThuoc.Visible = PropertyLib._HisDuocProperties.HuyXacNhan;
            dtNgayPhatThuoc.Enabled = PropertyLib._HisDuocProperties.ChoPhepChinhNgayDuyet;
            grdPresDetail.RootTable.Groups.Clear();
            if (PropertyLib._ThamKhamProperties.Hienthinhomthuoc)
            {
                GridEXColumn gridExColumn = grdPresDetail.RootTable.Columns["ma_loaithuoc"];
                var gridExGroup = new GridEXGroup(gridExColumn);
                gridExGroup.GroupPrefix = "Loại thuốc: ";
                grdPresDetail.RootTable.Groups.Add(gridExGroup);
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private DataTable m_dtKhothuoc=new DataTable();
        private void frm_phatthuoc_ngoaitru_Load(object sender, EventArgs e)
        {
            if (kieuthuoc_vt == "THUOC")
                m_dtKhothuoc = CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_LE();
            else
                m_dtKhothuoc = CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_LE(new List<string> { "TATCA", "NGOAITRU" });
            DataRow[] dtRows = m_dtKhothuoc.Select("chophep_kedon = 1 and la_quaythuoc = 0");
           
            if (dtRows.Any())
            {
                m_dtKhothuoc = dtRows.CopyToDataTable();
            } 
            if (tutruc == "1")
            {
                 dtRows = m_dtKhothuoc.Select("la_tuthuoc = 1");
                 if (dtRows.Any())
                 {
                     m_dtKhothuoc = dtRows.CopyToDataTable();
                 } 
            }
            
            DataBinding.BindData(cboKho, m_dtKhothuoc,
                                     TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
            dtNgayPhatThuoc.Value = globalVariables.SysDate;
            TimKiemThongTinDonThuoc();
            txtPID.Focus();
            txtPID.SelectAll();

        }
        /// <summary>
        /// hàm thực hiện việc trạng thái thông tin của đơn thuốc
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chkByDate_CheckedChanged(object sender, EventArgs e)
        {
            dtToDate.Enabled = dtFromdate.Enabled = chkByDate.Checked;
        }
        /// <summary>
        /// hàm thực hiện việc tìm kiếm thông tin 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdSearch_Click(object sender, EventArgs e)
        {
            TimKiemThongTinDonThuoc();
        }
        private void TimKiemThongTinDonThuoc()
        {
            try
            {
                int Status = -1;
                if (radChuaXacNhan.Checked) Status = 0;
                if (radDaXacNhan.Checked) Status = 1;
                int NoiTru = 0;
                _mDtDataDonThuoc =
                    SPs.ThuocTimkiemdonthuocCapphatngoaitru(Utility.Int32Dbnull(txtPres_ID.Text, -1), txtPID.Text,
                                                           Utility.sDbnull(txtTenBN.Text),"ALL",
                                                           chkByDate.Checked ? dtFromdate.Value.ToString("dd/MM/yyyy") : "01/01/1900",
                                                           chkByDate.Checked ? dtToDate.Value.ToString("dd/MM/yyyy") : "01/01/1900", Status,
                                                            Utility.Int32Dbnull(cboKho.SelectedValue),kieuthuoc_vt).
                        GetDataSet().Tables[0];

                Utility.SetDataSourceForDataGridEx(grdPres, _mDtDataDonThuoc, true, true, "1=1", "ten_benhnhan");
                grdPres.AutoSizeColumns();
                RowFilterView();
                if (grdPres.GetDataRows().Length <= 0)
               {
                   _mDtDataPresDetail.Rows.Clear();
               }
              //  ModifyCommand();
            }
            catch (Exception exception)
            {
                if(globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(exception.ToString());
                }
               
            }
            finally
            {
                ModifyCommand();
            }
           
        }
        /// <summary>
        /// hàm thực hiện việc lọc filter của dược
        /// </summary>
        private void RowFilterView()
        {
            if (PropertyLib._HisDuocProperties.LocDonThuocKhiDuyet)
            {
                string rowFilter = "1=1";

                if (radChuaXacNhan.Checked) rowFilter = string.Format("{0}={1}", KcbDonthuoc.Columns.TrangThai, 0);
                if (radDaXacNhan.Checked) rowFilter = string.Format("{0}={1}", KcbDonthuoc.Columns.TrangThai, 1);
                    _mDtDataDonThuoc.DefaultView.RowFilter = rowFilter;
                    _mDtDataDonThuoc.AcceptChanges();
            }
            
        }
        /// <summary>
        /// hàm thực hiện viecj tìm kiếm thông tin đơn thuốc
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtPres_ID_Click(object sender, EventArgs e)
        {

        }

        private void txtPres_ID_KeyDown(object sender, KeyEventArgs e)
        {
            if(Utility.Int32Dbnull(txtPres_ID.Text)>0)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    cmdSearch.PerformClick();
                }
            }
           
        }
        /// <summary>
        /// hàm thực hiện việc dichuyeen thông tin đơn thuốc
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdPres_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                
                if (Utility.isValidGrid(grdPres))
                {
                  
                    Pres_ID = Utility.Int32Dbnull(grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
                    string ngaythanhtoan = Utility.sDbnull(grdPres.GetValue("ngay_thanhtoan"),"");
                    GetDataPresDetail();
                    dtNgayPhatThuoc.Value = ngaythanhtoan == "" ? globalVariables.SysDate : Convert.ToDateTime(ngaythanhtoan);
                }
                else
                {
                    grdPresDetail.DataSource = null;
                }
              
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ex.Message);
                
            }
            ModifyCommand();
        }
        private void ModifyCommand()
        {
            if (!Utility.isValidGrid(grdPres) || !Utility.isValidGrid(grdPresDetail))
            {
                cmdPhatThuoc.Enabled = false;
                cmdHuyDonThuoc.Enabled = false;
                cmdKiemTraSoLuong.Enabled = false;
            }
            else
            {
                int _daphat = _mDtDataPresDetail.Select(KcbDonthuocChitiet.Columns.TrangThai + "=1").Length;
                    // Utility.Int32Dbnull(grdPres.GetValue(KcbDonthuoc.Columns.TrangThai));
                cmdHuyDonThuoc.Enabled = !cmdPhatThuoc.Enabled;
                cmdHuyDonThuoc.Enabled = Utility.Coquyen("quyen_huycapphatthuoc_ngoaitru");
                cmdKiemTraSoLuong.Enabled = _daphat <= 0;
                Thread.Sleep(400);
                cmdPhatThuoc.Enabled = _daphat <= 0;
            }
        }
        private int Pres_ID=-1;
        private void GetDataPresDetail()
        {
            _mDtDataPresDetail = SPs.DonthuocLaychitietCapphat(Pres_ID,Utility.Int32Dbnull(cboKho.SelectedValue,-1),kieuthuoc_vt).GetDataSet().Tables[0];
            if (!_mDtDataPresDetail.Columns.Contains("CHON")) 
                _mDtDataPresDetail.Columns.Add("CHON", typeof(int));
            foreach (DataRow dr in _mDtDataPresDetail.Rows)
            {
                dr["CHON"] = 0;
            }
            _mDtDataPresDetail.AcceptChanges();
            Utility.SetDataSourceForDataGridEx(grdPresDetail, _mDtDataPresDetail, false, true, "1=1",
                                                 KcbDonthuocChitiet.Columns.SttIn);
        }
      
        /// <summary>
        /// hàm thực hiện việc cho phím tắt thực hiện tìm kiếm thông tin 
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frm_phatthuoc_ngoaitru_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if (e.KeyCode == Keys.F3) cmdSearch.PerformClick();
            if (e.KeyCode == Keys.F2) 
            {
                txtPID.Clear();
                txtPID.Focus();
            }
            if (e.KeyCode == Keys.F5)
            {
                grdPres_SelectionChanged(grdPres, new EventArgs());
            }
            if (e.Control && e.KeyCode == Keys.S) cmdPhatThuoc_Click(cmdPhatThuoc, new EventArgs());
        }
        /// <summary>
        /// hàm thực hiện việc cập nhập thông tin theo đơn thuốc
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdPhatThuoc_Click(object sender, EventArgs e)
        {
            Utility.SetMsg(uiStatusBar2.Panels[1], "", false);
          
            if (!InValiKiemTraDonThuoc()) return;
            Utility.EnableButton(cmdPhatThuoc, false);
            cmdPhatThuoc.Cursor = Cursors.WaitCursor;
            long presId = Utility.Int64Dbnull(grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc), -1);
            Int16 stockId = Utility.Int16Dbnull(_mDtDataPresDetail.Rows[0][KcbDonthuocChitiet.Columns.IdKho]);
            if (presId > 0 && stockId > 0)
            {
                try
                {
                    ActionResult actionResult = new XuatThuoc().LinhThuocBenhNhan(presId, stockId, dtNgayPhatThuoc.Value);

                    switch (actionResult)
                    {
                        case ActionResult.Success:
                            UpdateHasConfirm();
                            Utility.SetMsg(uiStatusBar2.Panels[1], "Bạn thực hiện việc phát thuốc thành công", false);
                            break;
                        case ActionResult.NotEnoughDrugInStock:
                            Utility.SetMsg(uiStatusBar2.Panels[1], "Thuốc không đủ cấp phát. Mời bạn kiểm tra lại", true);
                            break;
                        case ActionResult.Error:
                            Utility.SetMsg(uiStatusBar2.Panels[1], "Lỗi trong quá trình phát thuốc cho bệnh nhân", true);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Utility.ShowMsg("Lỗi trong quá trình phát thuốc"+ ex.Message);
                }
            }
            cmdPhatThuoc.Cursor = Cursors.Default;
        }

        private void UpdateHasConfirm()
        {
                foreach (GridEXRow gridExRow in grdPresDetail.GetDataRows())
                {
                    gridExRow.BeginEdit();
                    gridExRow.Cells[KcbDonthuocChitiet.Columns.TrangThai].Value = 1;
                    gridExRow.EndEdit();
                }
                grdPresDetail.UpdateData();
                _mDtDataPresDetail.AcceptChanges();
                var query = from donthuoc in grdPresDetail.GetDataRows().AsEnumerable()
                            where
                                Utility.Int32Dbnull(donthuoc.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value) == Pres_ID
                            select donthuoc;
                if (query.Any())
                {
                    Pres_ID = Utility.Int32Dbnull(grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
                    SqlQuery sqlQuery1 = new Select().From(KcbDonthuocChitiet.Schema)
                        .Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(Pres_ID)
                        .And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
                    int status = sqlQuery1.GetRecordCount() <= 0 ? 1 : 0;
                    if (PropertyLib._HisDuocProperties.KieuDuyetDonThuoc == "DONTHUOC")
                    {
                        grdPres.CurrentRow.BeginEdit();
                        grdPres.CurrentRow.Cells[KcbDonthuoc.Columns.TrangThai].Value = status;
                        grdPres.CurrentRow.EndEdit();
                        grdPres.UpdateData();
                        _mDtDataDonThuoc.AcceptChanges();
                    }
                    else
                    {
                        grdPres.CurrentRow.BeginEdit();
                        grdPres.CurrentRow.Cells[KcbDonthuoc.Columns.TrangThai].Value = status;
                        grdPres.CurrentRow.EndEdit();
                        grdPres.UpdateData();
                        _mDtDataDonThuoc.AcceptChanges();
                    }
                }
        }
        /// <summary>
        /// hàm thực hiện việc update thông tin hủy
        /// </summary>
        private void UpdateHuyHasConfirm()
        {
                foreach (Janus.Windows.GridEX.GridEXRow gridExRow in grdPresDetail.GetDataRows())
                {
                    gridExRow.BeginEdit();
                    gridExRow.Cells[KcbDonthuocChitiet.Columns.TrangThai].Value = 0;
                    gridExRow.EndEdit();
                }
                grdPresDetail.UpdateData();
                _mDtDataPresDetail.AcceptChanges();
                var query = from donthuoc in grdPresDetail.GetDataRows().AsEnumerable()
                            where
                                Utility.Int32Dbnull(donthuoc.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value) == Pres_ID
                            select donthuoc;
                if (query.Any())
                {
                    Pres_ID = Utility.Int32Dbnull(grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
                    SqlQuery sqlQuery1 = new Select().From(KcbDonthuocChitiet.Schema)
                        .Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(Pres_ID)
                        .And(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(0);
                    int status = sqlQuery1.GetRecordCount() <= 0 ? 1 : 0;
                    if (PropertyLib._HisDuocProperties.KieuDuyetDonThuoc == "DONTHUOC")
                    {
                        grdPres.CurrentRow.BeginEdit();
                        grdPres.CurrentRow.Cells[KcbDonthuoc.Columns.TrangThai].Value = status;
                        grdPres.CurrentRow.EndEdit();
                        grdPres.UpdateData();
                        _mDtDataDonThuoc.AcceptChanges();
                    }
                    else
                    {
                        grdPres.CurrentRow.BeginEdit();
                        grdPres.CurrentRow.Cells[KcbDonthuoc.Columns.TrangThai].Value = status;
                        grdPres.CurrentRow.EndEdit();
                        grdPres.UpdateData();
                        _mDtDataDonThuoc.AcceptChanges();
                    }
                }

        }
        private bool InValiDonthuoc()
        {
            
            int Pres_ID = Utility.Int32Dbnull(grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc), -1);
            SqlQuery sqlQuery = new Select().From(KcbDonthuoc.Schema)
                .Where(KcbDonthuoc.Columns.TrangThai).IsEqualTo(1)
                .And(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(Pres_ID);
            if(sqlQuery.GetRecordCount()>0)
            {
                Utility.ShowMsg("Đơn thuốc đã phát thuốc, Mời bạn xem lại thông tin ","Thông báo",MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private bool InValiHuyDonthuoc()
        {
            if (grdPresDetail.GetDataRows().Length <= 0)
            {
                Utility.ShowMsg("Không tìm thấy chi tiết đơn thuốc. Bạn cần chọn ít nhất 1 đơn thuốc có chi tiết để thao tác", "Thông báo", MessageBoxIcon.Error);

                return false;
            }
            int tthai_chot = Utility.Int32Dbnull(grdPres.GetValue("tthai_chot"), -1);
            if (tthai_chot == 1)
            {
                Utility.ShowMsg("Đơn thuốc đã được chốt nên không thể hủy. Đề nghị bạn kiểm tra lại", "Thông báo", MessageBoxIcon.Warning);
                return false;
            }
            if (_mDtDataPresDetail.Select(KcbDonthuocChitiet.Columns.TrangThai + "=1").Length<=0)
            {
                Utility.ShowMsg("Đơn thuốc chưa phát thuốc nên không thể hủy. Đề nghị bạn kiểm tra lại", "Thông báo", MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        /// <summary>
        /// /hàm thực hiện việc khởi tạo thông tin của phiếu xuất cho bệnh nhân
        /// </summary>
        /// <param name="objPrescription"></param>
        /// <returns></returns>
       
        private TPhieuXuatthuocBenhnhanChitiet []CreatePhieuXuaChiTiet()
        {
            int length = 0;
            int idx = 0;
            var arrPhieuXuatCT = new TPhieuXuatthuocBenhnhanChitiet[length];
            foreach (Janus.Windows.GridEX.GridEXRow gridExRow in grdPresDetail.GetDataRows())
            {
                if(gridExRow.RowType==RowType.Record)
                {
                    arrPhieuXuatCT[idx]=new TPhieuXuatthuocBenhnhanChitiet();
                    arrPhieuXuatCT[idx].ChiDan =Utility.sDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.MotaThem].Value);
                    arrPhieuXuatCT[idx].SoLuong = Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.SoLuong].Value);
                    arrPhieuXuatCT[idx].IdThuoc = Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value,-1);
                    arrPhieuXuatCT[idx].DonGia = Utility.DecimaltoDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value);
                 
                    
                    idx++;
                }
            }
            return arrPhieuXuatCT;
        }
        /// <summary>
        /// hàm thưc hiện việc kiểm tra thông tin của kho có đủ thuốc không 
        /// Nếu không đủ không cho phát thuốc
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdKiemTraSoLuong_Click(object sender, EventArgs e)
        {
            if(!InValiKiemTraDonThuoc())return;
            else
            {
                Utility.ShowMsg("Bạn có thể xác nhận phiếu lĩnh thuốc của bệnh nhân\n Mời bạn phát thuốc","Thông báo",MessageBoxIcon.Information);
            }
        }

        private bool InValiKiemTraDonThuoc()
        {
            try
            {
                if (!radChuaXacNhan.Checked && !grdPres.GetDataRows().Any()) return false;
                string idLoaidoituongKcb = Utility.GetValueFromGridColumn(grdPres, "id_loaidoituong_kcb");
                string inphieuDct = Utility.sDbnull(grdPres.GetValue("id_phieu_dct"), "0");
                string dathanhtoan = Utility.GetValueFromGridColumn(grdPres, "dathanhtoan");
                long  presId = Utility.Int32Dbnull(grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
                string maLuotkham = Utility.sDbnull(grdPres.GetValue(KcbDonthuoc.Columns.MaLuotkham));
                string  tenBenhnhan = Utility.sDbnull(grdPres.GetValue(KcbDanhsachBenhnhan.Columns.TenBenhnhan));

                DataSet dskiemtra = SPs.KcbNgoaitruKiemtraCapphatthuoc(presId, maLuotkham).GetDataSet();
                //SqlQuery sqlkt = new Select().From(TPhieuXuatthuocBenhnhan.Schema).Where(TPhieuXuatthuocBenhnhan.Columns.IdDonthuoc).IsEqualTo(presId);
                //SqlQuery sqlktdonthuoc = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(presId);


                if (dskiemtra.Tables[0].Rows.Count <= 0)
                {
                    Utility.ShowMsg(string.Format("Đơn thuốc của bệnh nhân {0} không tồn tại nữa! Bạn cần tìm kiếm lại thông tin đơn thuốc", tenBenhnhan));
                    log.Trace(string.Format("Đơn thuốc của bệnh nhân {0} không tồn tại nữa! Bạn cần tìm kiếm lại thông tin đơn thuốc", tenBenhnhan));
                    return false;
                }
                if (dskiemtra.Tables[1].Rows.Count > 0)
                {
                    Utility.ShowMsg(string.Format("Đơn thuốc của bệnh nhân {0} đã được cấp phát!", tenBenhnhan));
                    log.Trace(string.Format("Đơn thuốc của bệnh nhân {0} đã được cấp phát!", tenBenhnhan));
                    return false;
                }
                    if (idLoaidoituongKcb == "1")
                    {
                        if (dskiemtra.Tables[2].Rows.Count > 0)
                        {
                            Utility.ShowMsg(
                          string.Format(
                              "Đối tượng bệnh nhân Dịch vụ đang chọn chưa thanh toán đơn thuốc nên bạn không thể thực hiện cấp phát." +
                              "\nĐề nghị bệnh nhân đi nộp tiền thanh toán trước khi quay lại lĩnh thuốc"));
                            return false;
                        }
                    }
                    else
                    {
                        if (dskiemtra.Tables[2].Rows.Count <= 0)
                        {
                            Utility.ShowMsg(string.Format("Đối tượng bệnh nhân BHYT đang chọn chưa in phôi BHYT nên bạn không thể thực hiện cấp phát thuốc." +
                              "\nĐề nghị bệnh nhân đến quầy thanh toán in phôi BHYT trước khi quay lại lĩnh thuốc"));
                            return false;
                        }

                    }
                if (idLoaidoituongKcb == "0")
                {

                    if (dskiemtra.Tables[3].Rows.Count > 0)
                    {
                        Utility.ShowMsg(string.Format("Trong đơn thuốc có thuốc chưa được thanh toán hết bản ghi." +
                          "\nĐề nghị bệnh nhân đến quầy thanh toán để xem lại số lượng thuốc cấp phát"));
                        return false;
                    } 
                }
                foreach (DataRow dr in _mDtDataPresDetail.Rows)
                {
                    long idDonthuoc = Utility.Int32Dbnull(dr[KcbDonthuocChitiet.Columns.IdDonthuoc]);
                    int idThuoc = Utility.Int32Dbnull(dr[KcbDonthuocChitiet.Columns.IdThuoc]);
                    string drugName = Utility.sDbnull(dr["tenthuoc_bietduoc"]);
                    int idKho = Utility.Int32Dbnull(dr[KcbDonthuocChitiet.Columns.IdKho]);
                    int idThuockho = Utility.Int32Dbnull(dr[KcbDonthuocChitiet.Columns.IdThuockho]);
                    decimal soLuong = Utility.DecimaltoDbnull(dr[KcbDonthuocChitiet.Columns.SoLuong]);
                    decimal soLuongTon = CommonLoadDuoc.SoLuongTonTrongKho(idDonthuoc, idKho, idThuoc, idThuockho, 0, (byte)0);//Ko cần kiểm tra chờ xác nhận
                    if (soLuongTon < soLuong)
                    {
                        Utility.ShowMsg(string.Format("Bạn không thể xác nhận đơn thuốc, Vì thuốc :{0} số lượng tồn hiện tại trong kho không đủ\n Mời bạn xem lại số lượng", drugName));
                        Utility.GonewRowJanus(grdPresDetail, KcbDonthuocChitiet.Columns.IdThuoc, idThuoc.ToString());
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                return false;
            }
        }
        /// <summary>
        /// hàm thực hiện việc di chuyển thôn gtin trên đơn thuốc
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdPres_ApplyingFilter(object sender, CancelEventArgs e)
        {
            ModifyCommand();
        }
        /// <summary>
        /// hàm thực hiện viecj cấu hình 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdConfig_Click(object sender, EventArgs e)
        {
            try
            {
                frm_Properties frm = new frm_Properties( PropertyLib._HisDuocProperties);
                frm.ShowDialog();
                CauHinh();
            }
            catch(Exception exception)
            {
                Utility.ShowMsg("Lỗi"+ exception.Message);
            }
          
        }

        private void LoadLayout()
        {

            string layoutDir = GetLayoutDirectory() + @"\GridEXLayout.gxl";

            if (File.Exists(layoutDir))
            {

                FileStream layoutStream;

                layoutStream = new FileStream(layoutDir, FileMode.Open);

                grdPresDetail.LoadLayoutFile(layoutStream);

                layoutStream.Close();

            }

        }
        private string GetLayoutDirectory()
        {
            DirectoryInfo dInfo;
            dInfo = new DirectoryInfo(Application.ExecutablePath).Parent;

            dInfo = new DirectoryInfo(dInfo.FullName + @"\LayoutData");
            if (!dInfo.Exists) dInfo.Create();
            return dInfo.FullName;
        }

        private void cboKho_SelectedIndexChanged(object sender, EventArgs e)
        {
            grdPres_SelectionChanged(grdPres, e);
        }
        /// <summary>
        /// hàm thực hiện việc hủy thông tin đơn thuốc
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdHuyDonThuoc_Click(object sender, EventArgs e)
        {
            if (Utility.AcceptQuestion("Bạn có muốn thực hiện hủy phát thuốc cho bệnh nhân \n Dữ liệu hủy sẽ được trả lại kho phát thuốc", "Thông báo", true))
            {

                if (!InValiHuyDonthuoc()) return;

                frm_NhaplydoHuy _NhaplydoHuy = new frm_NhaplydoHuy("LYDOHUYXACNHAN", "HỦY XÁC NHẬN ĐƠN THUỐC", "Chọn lý do hủy xác nhận trước khi thực hiện...", "Lý do hủy","Ngày hủy");
                _NhaplydoHuy.ShowDialog();
                if (!_NhaplydoHuy.m_blnCancel)
                {
                    int Pres_ID = Utility.Int32Dbnull(grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc), -1);
                    Int16 stockID = Utility.Int16Dbnull(_mDtDataPresDetail.Rows[0][KcbDonthuocChitiet.Columns.IdKho]);
                    dtNgayPhatThuoc.Value = globalVariables.SysDate;
                    try
                    {
                        ActionResult actionResult =
                           new XuatThuoc().HuyXacNhanDonThuocBN(Pres_ID, stockID, _NhaplydoHuy.ngay_thuchien, _NhaplydoHuy.ten);
                        switch (actionResult)
                        {
                            case ActionResult.DataUsed:
                                Utility.ShowMsg("Một trong các thuốc bạn chọn đã được sử dụng nên bạn không thể thực hiện hủy xác nhận", "thông báo", MessageBoxIcon.Information);
                                break;
                            case ActionResult.Success:
                                UpdateHuyHasConfirm();
                                THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                                                   string.Format(
                                                       "Hủy phát thuốc của bệnh nhân có mã lần khám {0} và mã bệnh nhân là: {1}. Đơn thuốc {2} bởi {3}",
                                                       Utility.sDbnull(grdPres.CurrentRow.Cells["ma_luotkham"].Value),
                                                       Utility.sDbnull(grdPres.CurrentRow.Cells["id_benhnhan"].Value),
                                                       Utility.sDbnull(grdPres.CurrentRow.Cells["id_donthuoc"].Value),
                                                       globalVariables.UserName), action.Delete);
                                Utility.ShowMsg("Bạn thực hiện việc hủy phát thuốc thành công", "thông báo", MessageBoxIcon.Information);
                                break;
                            case ActionResult.Error:
                                Utility.ShowMsg("Lỗi trong quá trình hủy phát thuốc cho bệnh nhân", "Thông báo", MessageBoxIcon.Error);
                                break;
                        }

                    }
                    catch (Exception ex)
                    {
                        Utility.ShowMsg("Lỗi trong quá trình hủy đơn thuốc"+ ex.Message);
                    }
                    
                }
            }
        }
        private KcbDonthuocChitiet []CreatePresDetail()
        {
            int idx = 0;
            int length = 0;
            var query = from chitiet in grdPresDetail.GetDataRows()
                        let y = chitiet.RowType == RowType.Record
                        select y;
            length = query.Count();
            var arrDetail = new KcbDonthuocChitiet[length];
            foreach (Janus.Windows.GridEX.GridEXRow gridExRow in grdPresDetail.GetDataRows())
            {
                arrDetail[idx]=new KcbDonthuocChitiet();
              
                arrDetail[idx].IdDonthuoc = Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value);
                arrDetail[idx].IdThuoc = Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value);
                arrDetail[idx].IdChitietdonthuoc = Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value);
                arrDetail[idx].IdKho = Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdKho].Value);
                arrDetail[idx].DonGia = Utility.DecimaltoDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value);
                arrDetail[idx].PhuThu = Utility.DecimaltoDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.PhuThu].Value);
                arrDetail[idx].SoLuong = Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.SoLuong].Value);
                arrDetail[idx].MotaThem = Utility.sDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.MotaThem].Value);
                arrDetail[idx].ChidanThem = Utility.sDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.ChidanThem].Value);
                arrDetail[idx].CachDung = Utility.sDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.CachDung].Value);
                arrDetail[idx].DonviTinh = Utility.sDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.DonviTinh].Value);
                arrDetail[idx].SoluongDung = Utility.sDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.SoluongDung].Value);
                arrDetail[idx].SolanDung = Utility.sDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.SolanDung].Value);
                arrDetail[idx].IdThanhtoan = Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdThanhtoan].Value);
                arrDetail[idx].TuTuc = Utility.ByteDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.TuTuc].Value);
                idx++;
            }
            return arrDetail;
        }
        private bool InValiXoaThongTin()
        {
            if (grdPresDetail.GetDataRows().Length <= 0)
            {
                Utility.ShowMsg("Bạn phải chọn một bản ghi để thực hiện việc xóa thông tin đơn thuốc", "Thông báo", MessageBoxIcon.Warning);
                return false;
            }
            foreach (Janus.Windows.GridEX.GridEXRow gridExRow in grdPresDetail.GetCheckedRows())
            {
                SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema)
                    .Where(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1)
                    .And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(
                        Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value));
                if (sqlQuery.GetRecordCount() > 0)
                {
                    Utility.ShowMsg("Bản ghi đã thanh toán, bạn không thể xóa thông tin ", "Thông báo", MessageBoxIcon.Warning);
                    return false;
                }
            }
            foreach (Janus.Windows.GridEX.GridEXRow gridExRow in grdPresDetail.GetCheckedRows())
            {
                SqlQuery sqlQuery = new Select().From(KcbDonthuocChitiet.Schema)
                    .Where(KcbDonthuocChitiet.Columns.TrangThai).IsEqualTo(1)
                    .And(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(
                        Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value));
                if (sqlQuery.GetRecordCount() > 0)
                {
                    Utility.ShowMsg("Bạn phải chọn những bản ghi chưa xác nhận", "Thông báo", MessageBoxIcon.Warning);
                    return false;
                }
            }
            return true;
        }
       
       

        private void radTatCa_CheckedChanged(object sender, EventArgs e)
        {
            RowFilterView();
        }

        private void radChuaXacNhan_CheckedChanged(object sender, EventArgs e)
        {
            RowFilterView();
        }

        private void radDaXacNhan_CheckedChanged(object sender, EventArgs e)
        {
            RowFilterView();
        }
        private void txtPID_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (txtPID.Text.Trim() != "" && Utility.Int32Dbnull(txtPID.Text) > 0)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    try
                    {
                        string patient_ID = Utility.GetYY(globalVariables.SysDate) + Utility.FormatNumberToString(Utility.Int32Dbnull(txtPID.Text, 0), "000000");
                        txtPID.Text = patient_ID;
                        int Status = -1;
                        int NoiTru = 0;
                        _mDtDataDonThuoc =
                            SPs.ThuocTimkiemdonthuocCapphatngoaitru(-1, txtPID.Text,"","ALL",
                                                                   "01/01/1900","01/01/1900", Status,
                                                                    Utility.Int32Dbnull(cboKho.SelectedValue), kieuthuoc_vt).
                                GetDataSet().Tables[0];

                        Utility.SetDataSourceForDataGridEx(grdPres, _mDtDataDonThuoc, true, true, "1=1", "ten_benhnhan asc");
                        RowFilterView();
                     //   ModifyCommand();
                    }
                    catch (Exception exception)
                    {
                        if (globalVariables.IsAdmin)
                        {
                            Utility.ShowMsg(exception.ToString());
                        }

                    }
                    finally
                    {
                        ModifyCommand();
                    }
                }
            }
        }
        private void GetChanDoan(string icdChinh, string idcPhu, ref string icdName, ref string icdCode)
        {
            try
            {
                List<string> lstIcd = icdChinh.Split(',').ToList();
                DmucBenhCollection list =
                    new DmucBenhController().FetchByQuery(
                        DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, lstIcd));
                foreach (DmucBenh item in list)
                {
                    icdName += item.TenBenh + "; ";
                    icdCode += item.MaBenh + "; ";
                }
                lstIcd = idcPhu.Split(',').ToList();
                list =
                    new DmucBenhController().FetchByQuery(
                        DmucBenh.CreateQuery().AddWhere(DmucBenh.MaBenhColumn.ColumnName, Comparison.In, lstIcd));
                foreach (DmucBenh _item in list)
                {
                    icdName += _item.TenBenh + "; ";
                    icdCode += _item.MaBenh + "; ";
                }
                if (icdName.Trim() != "") icdName = icdName.Substring(0, icdName.Length - 1);
                if (icdCode.Trim() != "") icdCode = icdCode.Substring(0, icdCode.Length - 1);
            }
            catch (Exception ex)
            {
                if (globalVariables.IsAdmin) Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }
        private readonly KCB_KEDONTHUOC _kcbKedonthuoc = new KCB_KEDONTHUOC();
        private void cmdPrintPres_Click(object sender, EventArgs e)
        {
            try
            {
                long presId = Utility.Int32Dbnull(grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
                string maLuotkham = Utility.sDbnull(grdPres.GetValue(KcbDonthuoc.Columns.MaLuotkham));
                DataSet dskiemtra = SPs.KcbNgoaitruKiemtraCapphatthuoc(presId, maLuotkham).GetDataSet();
                if (dskiemtra.Tables[1].Rows.Count > 0)
                {

                    DataTable v_dtData = _kcbKedonthuoc.LaythongtinDonthuoc_In(Utility.Int32Dbnull(presId));
                    Utility.AddColumToDataTable(ref v_dtData, "trangthai_indon", typeof(string));
                    Utility.AddColumToDataTable(ref v_dtData, "BarCode", typeof(byte[]));
                    Utility.CreateBarcodeData(ref v_dtData, presId.ToString(CultureInfo.InvariantCulture));
                    string icdName = "";
                    string icdCode = "";
                    if (v_dtData != null && v_dtData.Rows.Count > 0)
                        GetChanDoan(Utility.sDbnull(v_dtData.Rows[0]["mabenh_chinh"], ""),
                                    Utility.sDbnull(v_dtData.Rows[0]["mabenh_phu"], ""), ref icdName, ref icdCode);

                    if (v_dtData != null)
                    {
                        foreach (DataRow drv in v_dtData.Rows)
                        {
                            drv["chan_doan"] = Utility.sDbnull(drv["chan_doan"]).Trim() == "" ? icdName : Utility.sDbnull(drv["chan_doan"]) + ";" + icdName;
                            drv["ma_icd"] = icdCode;
                            drv["trangthai_indon"] = "Đơn thuốc đã cấp phát";
                        }
                        v_dtData.AcceptChanges();
                        THU_VIEN_CHUNG.CreateXML(v_dtData, "thamkham_InDonthuocA5.xml");
                        Utility.UpdateLogotoDatatable(ref v_dtData);
                        string khoGiay = "A5";
                        if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4) khoGiay = "A4";
                        ReportDocument reportDocument;
                        string tieude = "", reportname = "", reportCode = "";
                        switch (khoGiay)
                        {
                            case "A5":
                                reportCode = "thamkham_InDonthuocA5";
                                reportDocument = Utility.GetReport("thamkham_InDonthuocA5", ref tieude, ref reportname);
                                break;
                            case "A4":
                                reportCode = "thamkham_InDonthuocA4";
                                reportDocument = Utility.GetReport("thamkham_InDonthuocA4", ref tieude, ref reportname);
                                break;
                            default:
                                reportCode = "thamkham_InDonthuocA5";
                                reportDocument = Utility.GetReport("thamkham_InDonthuocA5", ref tieude, ref reportname);
                                break;
                        }
                        if (reportDocument == null) return;
                        Utility.WaitNow(this);
                        ReportDocument crpt = reportDocument;
                        var objForm = new frmPrintPreview("IN ĐƠN THUỐC BỆNH NHÂN", crpt, true, true);
                        try
                        {
                            objForm.mv_sReportFileName = Path.GetFileName(reportname);
                            objForm.mv_sReportCode = reportCode;
                            crpt.SetDataSource(v_dtData);
                            Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                            Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                            Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                            Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                            Utility.SetParameterValue(crpt, "ReportTitle", tieude);
                            Utility.SetParameterValue(crpt, "CurrentDate",
                                Utility.FormatDateTime(globalVariables.SysDate));
                            Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                            objForm.crptViewer.ReportSource = crpt;
                            if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai,
                                PropertyLib._MayInProperties.PreviewInDonthuoc))
                            {
                                objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
                                objForm.ShowDialog();
                            }
                            else
                            {
                                objForm.addTrinhKy_OnFormLoad();
                                crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
                                crpt.PrintToPrinter(1, false, 0, 0);
                            }
                            Utility.DefaultNow(this);
                        }
                        catch (Exception ex)
                        {
                            Utility.DefaultNow(this);
                            Utility.ShowMsg("Lỗi: " + ex.Message);
                        }
                        finally
                        {
                            Utility.FreeMemory(crpt);
                        }
                    }
                    
                }
                else
                {
                    Utility.ShowMsg("Đơn thuốc chưa cấp phát! \n Nên bạn không thể in được đơn thuốc");
                }
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:"+ exception.Message);
            }
            

        }

        private void cmdcauhinh_Click(object sender, EventArgs e)
        {
            try
            {
                frm_Properties frm = new frm_Properties(PropertyLib._MayInProperties);
                frm.ShowDialog();
                CauHinh();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi" + exception.Message);
            }
        }
        private void cmdChuyenLoThuoc_Click(object sender, EventArgs e)
        {
            int id_kho = Utility.Int32Dbnull(grdPresDetail.GetValue("id_kho"));
            int id_thuockho = Utility.Int32Dbnull(grdPresDetail.GetValue("id_thuockho"));
            int id_thuoc = Utility.Int32Dbnull(grdPresDetail.GetValue("id_thuoc"));
            double sl_ke = Utility.DoubletoDbnull(grdPresDetail.GetValue("so_luong"));
            double dongia = Utility.DoubletoDbnull(grdPresDetail.GetValue("don_gia"));
            double phuthu = Utility.DoubletoDbnull(grdPresDetail.GetValue("phu_thu"));
            int iddonthuocct = Utility.Int32Dbnull(grdPresDetail.GetValue("id_chitietdonthuoc"));
            string patient_code = Utility.sDbnull(grdPres.GetValue("ma_luotkham"));
            string tenthuoc = Utility.sDbnull(grdPresDetail.GetValue("tenthuoc_bietduoc"));
            KcbDonthuocChitiet objPrescriptiondetail = KcbDonthuocChitiet.FetchByID(Utility.Int32Dbnull(iddonthuocct));

            if (objPrescriptiondetail != null && Utility.Int32Dbnull(objPrescriptiondetail.TrangthaiTonghop, 0) == 0)
            {
                KcbDonthuoc objPrescription = KcbDonthuoc.FetchByID(Utility.Int32Dbnull(objPrescriptiondetail.IdDonthuoc));
                frm_DanhSachLoThuoc frm = new frm_DanhSachLoThuoc();
                frm.id_kho = id_kho;
                frm.id_thuockho = id_thuockho;
                frm.id_thuoc = id_thuoc;
                frm.sl_ke = sl_ke;
                frm.iddonthuocct = iddonthuocct;
                frm.patient_code = patient_code;
                frm.tenthuoc = tenthuoc;
                frm.dongia = dongia;
                frm.phuthu = phuthu;
                frm.objPrescriptiondetail = objPrescriptiondetail;
                frm.objPrescriptiond = objPrescription;
                frm.ShowDialog();
            }

            try
            {
                if (grdPres.CurrentRow != null && grdPres.CurrentRow.RowType == RowType.Record)
                {
                    Pres_ID = Utility.Int32Dbnull(grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
                    id_kho = Utility.Int32Dbnull(grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdKho));
                    GetDataPresDetail();
                }
                else
                {
                    grdPresDetail.DataSource = null;
                }

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            ModifyCommand();
        }

        private void cmdinphieucapphat_Click(object sender, EventArgs e)
        {
            try
            {
                int presId = Utility.Int32Dbnull(grdPres.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
                string maLuotkham = Utility.sDbnull(grdPres.GetValue(KcbDonthuoc.Columns.MaLuotkham));
                long idBenhnhan = Utility.Int32Dbnull(grdPres.GetValue(KcbDonthuoc.Columns.IdBenhnhan));
               
                DataTable dtchitiet = _kcbKedonthuoc.LaythongtinDonthuoc_InPhieuCapPhat(maLuotkham, idBenhnhan, -1, -1, presId);
                Utility.UpdateLogotoDatatable(ref dtchitiet);
                Utility.CreateBarcodeData(ref dtchitiet, dtchitiet.Rows[0]["ma_luotkham"].ToString());
                THU_VIEN_CHUNG.CreateXML(dtchitiet, "thamkham_Inphieucapphatngoaitru_A4.XML");
                string reportcode = "";
                string tieude = "";
                string reportname = "";
                reportcode = "thamkham_Inphieucapphatngoaitru_A4";
                ReportDocument crpt1 = Utility.GetReport(reportcode, ref tieude, ref reportname);

                if (PropertyLib._MayInProperties.CoGiayInTomtatDieutriNgoaitru == Papersize.A5)
                {
                    reportcode = "thamkham_Inphieucapphatngoaitru_A5";
                    crpt1 = Utility.GetReport(reportcode, ref tieude, ref reportname);
                }

                if (crpt1 == null) return;

                var objForm1 = new frmPrintPreview("PHIẾU CẤP PHÁT THUỐC NGOẠI TRÚ", crpt1, true, true);
                crpt1.SetDataSource(dtchitiet);
                objForm1.mv_sReportFileName = Path.GetFileName(reportname);
                objForm1.mv_sReportCode = reportcode;
                crpt1.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
                crpt1.SetParameterValue("ReportTitle", tieude);
                crpt1.SetParameterValue("BranchName", globalVariables.Branch_Name);
                crpt1.SetParameterValue("NGAY_KEDON", Convert.ToDateTime(dtchitiet.Rows[0]["ngay_kedon"]));
                Utility.SetParameterValue(crpt1, "txtTrinhky", Utility.getTrinhky(objForm1.mv_sReportFileName, globalVariables.SysDate));
                objForm1.crptViewer.ReportSource = crpt1;
                objForm1.addTrinhKy_OnFormLoad();
                if (Utility.isPrintPreview(PropertyLib._MayInProperties.Tenmayincuoicung,
                    PropertyLib._MayInProperties.PreviewInTomtatDieutriNgoaitru))
                {
                    objForm1.SetDefaultPrinter(PropertyLib._MayInProperties.Tenmayincuoicung, 0, 2);
                    objForm1.ShowDialog();
                    Utility.DefaultNow(this);
                }
                else
                {
                    crpt1.PrintOptions.PrinterName = PropertyLib._MayInProperties.Tenmayincuoicung;
                    crpt1.PrintToPrinter(1, false, 0, 0);
                }
                Utility.FreeMemory(crpt1);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
           
        }
        private bool InValiKiemTraDonThuocrow(GridEXRow row)
        {
            try
            {
                if (!radChuaXacNhan.Checked && !grdPres.GetDataRows().Any()) return false;
                string idLoaidoituongKcb = Utility.sDbnull(row.Cells["id_loaidoituong_kcb"].Value);
                string inphieuDct = Utility.sDbnull(row.Cells["id_phieu_dct"].Value, "0");
                string dathanhtoan = Utility.GetValueFromGridColumn(grdPres, "dathanhtoan");
                long presId = Utility.Int32Dbnull(row.Cells[KcbDonthuoc.Columns.IdDonthuoc].Value);
                string maLuotkham = Utility.sDbnull(row.Cells[KcbDonthuoc.Columns.MaLuotkham].Value);
                string tenBenhnhan = Utility.sDbnull(row.Cells[KcbDanhsachBenhnhan.Columns.TenBenhnhan].Value);

                DataSet dskiemtra = SPs.KcbNgoaitruKiemtraCapphatthuoc(presId, maLuotkham).GetDataSet();
                //SqlQuery sqlkt = new Select().From(TPhieuXuatthuocBenhnhan.Schema).Where(TPhieuXuatthuocBenhnhan.Columns.IdDonthuoc).IsEqualTo(presId);
                //SqlQuery sqlktdonthuoc = new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.Columns.IdDonthuoc).IsEqualTo(presId);


                if (dskiemtra.Tables[0].Rows.Count <= 0)
                {
                    Utility.ShowMsg(string.Format("Đơn thuốc của bệnh nhân {0} không tồn tại nữa! Bạn cần tìm kiếm lại thông tin đơn thuốc", tenBenhnhan));
                    log.Trace(string.Format("Đơn thuốc của bệnh nhân {0} không tồn tại nữa! Bạn cần tìm kiếm lại thông tin đơn thuốc", tenBenhnhan));
                    return false;
                }
                if (dskiemtra.Tables[1].Rows.Count > 0)
                {
                    Utility.ShowMsg(string.Format("Đơn thuốc của bệnh nhân {0} đã được cấp phát!", tenBenhnhan));
                    log.Trace(string.Format("Đơn thuốc của bệnh nhân {0} đã được cấp phát!", tenBenhnhan));
                    return false;
                }
                if (idLoaidoituongKcb == "1")
                {
                    if (dskiemtra.Tables[2].Rows.Count > 0)
                    {
                        Utility.ShowMsg(
                      string.Format(
                          "Đối tượng bệnh nhân Dịch vụ đang chọn chưa thanh toán đơn thuốc nên bạn không thể thực hiện cấp phát." +
                          "\nĐề nghị bệnh nhân đi nộp tiền thanh toán trước khi quay lại lĩnh thuốc"));
                        return false;
                    }
                }
                else
                {
                    if (dskiemtra.Tables[2].Rows.Count <= 0)
                    {
                        Utility.ShowMsg(string.Format("Đối tượng bệnh nhân BHYT đang chọn chưa in phôi BHYT nên bạn không thể thực hiện cấp phát thuốc." +
                          "\nĐề nghị bệnh nhân đến quầy thanh toán in phôi BHYT trước khi quay lại lĩnh thuốc"));
                        return false;
                    }

                }
                if (idLoaidoituongKcb == "0")
                {

                    if (dskiemtra.Tables[3].Rows.Count > 0)
                    {
                        Utility.ShowMsg(string.Format("Trong đơn thuốc có thuốc chưa được thanh toán hết bản ghi." +
                          "\nĐề nghị bệnh nhân đến quầy thanh toán để xem lại số lượng thuốc cấp phát"));
                        return false;
                    }
                }
                foreach (DataRow dr in _mDtDataPresDetail.Rows)
                {
                    long idDonthuoc = Utility.Int32Dbnull(dr[KcbDonthuocChitiet.Columns.IdDonthuoc]);
                    int idThuoc = Utility.Int32Dbnull(dr[KcbDonthuocChitiet.Columns.IdThuoc]);
                    string drugName = Utility.sDbnull(dr["tenthuoc_bietduoc"]);
                    int idKho = Utility.Int32Dbnull(dr[KcbDonthuocChitiet.Columns.IdKho]);
                    int idThuockho = Utility.Int32Dbnull(dr[KcbDonthuocChitiet.Columns.IdThuockho]);
                    decimal soLuong = Utility.DecimaltoDbnull(dr[KcbDonthuocChitiet.Columns.SoLuong]);
                    decimal soLuongTon = CommonLoadDuoc.SoLuongTonTrongKho(idDonthuoc, idKho, idThuoc, idThuockho, 0, (byte)0);//Ko cần kiểm tra chờ xác nhận
                    if (soLuongTon < soLuong)
                    {
                        //Utility.ShowMsg(string.Format("Bạn không thể xác nhận đơn thuốc, Vì thuốc :{0} số lượng tồn hiện tại trong kho không đủ\n Mời bạn xem lại số lượng", drugName));
                        Utility.GonewRowJanus(grdPresDetail, KcbDonthuocChitiet.Columns.IdThuoc, idThuoc.ToString());
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                return false;
            }
        }
        private void uiButton1_Click(object sender, EventArgs e)
        {
            try
            {
                Utility.ResetProgressBar(prgBar, grdPres.GetCheckedRows().Count(), true);
                foreach (GridEXRow row in grdPres.GetCheckedRows())
                {
                    int status = 1;
                    Utility.SetMsg(uiStatusBar2.Panels[1], "", false);
                    grdPres.MoveTo(row);
                    if (!InValiKiemTraDonThuocrow(row))
                    {
                        UIAction.SetValue4Prg(prgBar, 1);
                        Application.DoEvents();
                        row.IsChecked = false;  
                        row.BeginEdit();
                        row.Cells["trang_thai"].Value = status; 
                        row.EndEdit();
                        continue;
                    }
                    cmdPhatThuoc.Enabled = false;
                    //Utility.EnableButton(cmdPhatThuoc, false);
                    cmdPhatThuoc.Cursor = Cursors.WaitCursor;
                    long presId = Utility.Int64Dbnull(row.Cells[KcbDonthuoc.Columns.IdDonthuoc].Value, -1);
                    Int16 stockId = Utility.Int16Dbnull(_mDtDataPresDetail.Rows[0][KcbDonthuocChitiet.Columns.IdKho]);
                    if (presId > 0 && stockId > 0)
                    {
                        try
                        {
                            ActionResult actionResult = new XuatThuoc().LinhThuocBenhNhan(presId, stockId, dtNgayPhatThuoc.Value);

                            switch (actionResult)
                            {
                                case ActionResult.Success:
                                    //UpdateHasConfirm(); 
                                      row.IsChecked = false;  
                                      row.BeginEdit();
                                      row.Cells["trang_thai"].Value = status; 
                                      row.EndEdit();
                                    Utility.SetMsg(uiStatusBar2.Panels[1], "Bạn thực hiện việc phát thuốc thành công", false);
                                    break;
                                case ActionResult.NotEnoughDrugInStock:
                                    Utility.SetMsg(uiStatusBar2.Panels[1], "Thuốc không đủ cấp phát. Mời bạn kiểm tra lại", true);
                                    break;
                                case ActionResult.Error:
                                    Utility.SetMsg(uiStatusBar2.Panels[1], "Lỗi trong quá trình phát thuốc cho bệnh nhân", true);
                                    break;
                            }
                        }
                        catch (Exception ex)
                        {
                            Utility.ShowMsg("Lỗi trong quá trình phát thuốc" + ex.Message);
                        }
                    }
                    UIAction.SetValue4Prg(prgBar, 1);
                    Application.DoEvents();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                
            }
        }
    }
}
