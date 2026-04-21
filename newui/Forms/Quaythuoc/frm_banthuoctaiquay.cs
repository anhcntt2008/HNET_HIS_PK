using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.Libs;
using VNS.HIS.DAL;
using AggregateFunction = Janus.Windows.GridEX.AggregateFunction;
using TextAlignment = Janus.Windows.GridEX.TextAlignment;
using VNS.Properties;
using VNS.HIS.UI.NGOAITRU;
using VNS.HIS.Classes;
using VNS.HIS.BusRule.Classes;
using CrystalDecisions.CrystalReports.Engine;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.DANHMUC;

namespace  VNS.HIS.UI.THANHTOAN
{
    public partial class frm_banthuoctaiquay : Form
    {
        //ClassAsiaInvoices _asiaInvoices = new ClassAsiaInvoices();
        KCB_THANHTOAN _THANHTOAN = new KCB_THANHTOAN(); 
        Quaythuoc _quaythuoc = new Quaythuoc();
        private readonly string FileName = string.Format("{0}/{1}", Application.StartupPath, "SplitterDistance.txt");
        private int Distance = 400;
        private int HOADON_CAPPHAT_ID = -1;
        private bool INPHIEU_CLICK;
        private bool m_blnHasloaded = false;
        private bool blnJustPayment;
        private DataTable dtCapPhat;
        private DataTable dtStockList = null;
        private DataTable dtPatientPayment;
        private DataTable m_dtChiPhiDaThanhToan = new DataTable();
        private TDmucKho objDKho;
        private string guiId = "frm_banthuoctaiquay";
        private DataTable m_dtChitietthanhtoan;
        /// <summary>
        ///     05-11-2013
        /// </summary>
        #region "khai báo biến "
        private DataTable m_dtSearchdata = new DataTable();
        private DataTable m_dtPayment,m_dtpaymentDetail,  m_dtPhieuChi = new DataTable();
        private DataTable m_dtReportPhieuThu;
      
        private string sFileName = "RedInvoicePrinterConfig.txt";
        private int v_Payment_ID = -1;
        #endregion
        public frm_banthuoctaiquay()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            KeyPreview = true;
            
            dtFromDate.Value =
                dtPaymentDate.Value = dtInput_Date.Value = dtToDate.Value = globalVariables.SysDate;
            Utility.grdExVisiableColName(grdPayment, "cmdHUY_PHIEUTHU", globalVariables.IsAdmin);
            if (grdPayment.RootTable.Columns.Contains(KcbThanhtoan.Columns.NgayThanhtoan))
                grdPayment.RootTable.Columns[KcbThanhtoan.Columns.NgayThanhtoan].Selectable =   Utility.Coquyen("quyen_suangay_thanhtoan") || globalVariables.IsAdmin;
            cmdCauHinh.Visible = globalVariables.IsAdmin;
            panthanhtoan.Visible = Utility.Coquyen("quaythuoc_chophep_thanhtoan");
            paneldonthuoc.Visible = Utility.Coquyen("quaythuoc_chophep_kedon");
            mnuxoabenhnhan.Visible = globalVariables.IsAdmin;
            LoadLaserPrinters();
            CauHinh();
            InitEvents();
            guiId = Guid.NewGuid().ToString();

        }

        private int _idkho = -1;
        public frm_banthuoctaiquay(string  idkho)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            KeyPreview = true;

            dtFromDate.Value =
                dtPaymentDate.Value = dtInput_Date.Value = dtToDate.Value = globalVariables.SysDate;
            Utility.grdExVisiableColName(grdPayment, "cmdHUY_PHIEUTHU", globalVariables.IsAdmin);
            if (grdPayment.RootTable.Columns.Contains(KcbThanhtoan.Columns.NgayThanhtoan))
                grdPayment.RootTable.Columns[KcbThanhtoan.Columns.NgayThanhtoan].Selectable = Utility.Coquyen("quyen_suangay_thanhtoan") || globalVariables.IsAdmin;
            cmdCauHinh.Visible = globalVariables.IsAdmin;
            panthanhtoan.Visible = Utility.Coquyen("quaythuoc_chophep_thanhtoan");
            paneldonthuoc.Visible = Utility.Coquyen("quaythuoc_chophep_kedon");
            mnuxoabenhnhan.Visible = globalVariables.IsAdmin;
            LoadLaserPrinters();
            CauHinh();
            InitEvents();
            guiId = Guid.NewGuid().ToString();
            cboStock.Enabled = false;
            _idkho = Utility.Int16Dbnull(idkho);
        }
        void InitEvents()
        {
            Load += new EventHandler(frm_THANHTOAN_NGOAITRU_Load);
            KeyDown += new KeyEventHandler(frm_THANHTOAN_NGOAITRU_KeyDown);
            txtTenBenhNhan.KeyDown += new KeyEventHandler(txtTenBenhNhan_KeyDown);
            cmdSearch.Click += new EventHandler(cmdSearch_Click);
            grdPayment.CellUpdated += grdPayment_CellUpdated;
            grdPayment.ColumnButtonClick += grdPayment_ColumnButtonClick;
            grdPayment.SelectionChanged += grdPayment_SelectionChanged;
            cmdInhoadon.Click += new EventHandler(cmdInhoadon_Click);
            chkCreateDate.CheckedChanged += new EventHandler(chkCreateDate_CheckedChanged);
            tsmSuaSoBienLai.Click += new EventHandler(tsmSuaSoBienLai_Click);
            tsmInLaiBienLai.Click += new EventHandler(tsmInLaiBienLai_Click);
            tmsHuyHoaDon.Click += new EventHandler(tmsHuyHoaDon_Click);
            grdList.DoubleClick += new EventHandler(grdList_DoubleClick);
            grdList.ColumnButtonClick += new Janus.Windows.GridEX.ColumnActionEventHandler(grdList_ColumnButtonClick);
            grdList.FormattingRow += new Janus.Windows.GridEX.RowLoadEventHandler(grdList_FormattingRow);
            grdList.KeyDown += new KeyEventHandler(grdList_KeyDown);
            cmdPrintProperties.Click += new EventHandler(cmdPrintProperties_Click);
            cmdCauHinh.Click += new EventHandler(this.cmdCauHinh_Click);
            dtFromDate.Enabled = dtToDate.Enabled = chkCreateDate.Checked;
            chkHoixacnhanhuythanhtoan.CheckedChanged += new EventHandler(chkHoixacnhanhuythanhtoan_CheckedChanged);
            chkHoixacnhanthanhtoan.CheckedChanged += new EventHandler(chkHoixacnhanthanhtoan_CheckedChanged);
            chkPreviewHoadon.CheckedChanged += new EventHandler(chkPreviewHoadon_CheckedChanged);
            chkPreviewInBienlai.CheckedChanged += new EventHandler(chkPreviewInBienlai_CheckedChanged);
            chkTudonginhoadonsauthanhtoan.CheckedChanged += new EventHandler(chkTudonginhoadonsauthanhtoan_CheckedChanged);
            chkViewtruockhihuythanhtoan.CheckedChanged += new EventHandler(chkViewtruockhihuythanhtoan_CheckedChanged);
            cbomayinphoiBHYT.SelectedIndexChanged += new EventHandler(cbomayinphoiBHYT_SelectedIndexChanged);
            chkHienthiDichvusaukhinhannutthanhtoan.CheckedChanged += new EventHandler(chkHienthichuathanhtoan_CheckedChanged);
            chkAutoPayment.CheckedChanged += new EventHandler(chkAutoPayment_CheckedChanged);
            cmdSaveforNext.Click += new EventHandler(cmdSaveforNext_Click);
            cmdInBienlai.Click += new EventHandler(cmdInBienlai_Click);
            mnuHuyChietkhau.Click += new EventHandler(mnuHuyChietkhau_Click);
            //cmdNew.Click += new EventHandler(cmdNew_Click);
            //cmdUpdate.Click += new EventHandler(cmdUpdate_Click);
            //cmdDelete.Click += new EventHandler(cmdDelete_Click);
            grdChitiet.UpdatingCell += new Janus.Windows.GridEX.UpdatingCellEventHandler(grdChitiet_UpdatingCell);
            grdChitiet.CellUpdated += new Janus.Windows.GridEX.ColumnActionEventHandler(grdChitiet_CellUpdated);
            grdChitiet.ColumnHeaderClick += new Janus.Windows.GridEX.ColumnActionEventHandler(grdChitiet_ColumnHeaderClick);
            grdChitiet.RowCheckStateChanged += new RowCheckStateChangeEventHandler(grdChitiet_RowCheckStateChanged);
            grdChitiet.GroupsChanged += new Janus.Windows.GridEX.GroupsChangedEventHandler(grdChitiet_GroupsChanged);
            grdChitiet.EditingCell += new EditingCellEventHandler(grdChitiet_EditingCell);
            txtPttt._OnShowData += txtPttt__OnShowData;
        }
        void txtPttt__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txtPttt.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtPttt.myCode;
                txtPttt.Init();
                txtPttt.SetCode(oldCode);
                txtPttt.Focus();
            }
        }
        void chkAutoPayment_CheckedChanged(object sender, EventArgs e)
        {
            PropertyLib._QuaythuocProperties.Tudongthanhtoan = chkAutoPayment.Checked;
            PropertyLib.SaveProperty(PropertyLib._QuaythuocProperties);
        }

        void cmdDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Utility.isValidGrid(grdChitiet))
                {
                    Utility.ShowMsg("Bạn cần chọn ít nhất một Bệnh nhân để thực hiện xóa đơn thuốc");
                    return;
                }
                if (!isValidPres(Utility.Int32Dbnull(grdChitiet.CurrentRow.Cells[KcbThanhtoanChitiet.Columns.IdPhieu].Value, -1))) return;
                if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa đơn thuốc ra khỏi hệ thống\n.Lưu ý: Toàn bộ đơn thuốc cũng bị xóa theo", "Cảnh báo", true))
                {
                    string maLuotkham = Utility.sDbnull(grdList.CurrentRow.Cells[KcbDonthuoc.Columns.MaLuotkham].Value, "");
                    long idBenhNhan = Utility.Int64Dbnull(grdList.CurrentRow.Cells[KcbDonthuoc.Columns.IdBenhnhan].Value, -1);
                    long idDonThuoc = Utility.Int64Dbnull(grdChitiet.CurrentRow.Cells[KcbThanhtoanChitiet.Columns.IdPhieu].Value, -1);
                    ActionResult result = new KCB_KEDONTHUOC().XoaDonthuoctaiquay(idBenhNhan,maLuotkham,idDonThuoc);
                    if (result == ActionResult.Success)
                    {
                        THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Xóa đơn thuốc tại quầy của bệnh nhân có mã lần khám {0} và mã bệnh nhân là: {1}. Đơn thuốc {2} bởi {3}",
                                  maLuotkham, idBenhNhan, idDonThuoc, globalVariables.UserName), action.Delete, "UI"); 
                        GetDataChiTiet();
                        ClearControl();
                        ModifyPresCommand();
                        ModifyCommand();
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private readonly KCB_KEDONTHUOC _KCB_KEDONTHUOC = new KCB_KEDONTHUOC();
        private void PrintPres(int presID, string forcedTitle)
        {
            DataTable vDtData = _KCB_KEDONTHUOC.LaythongtinDonthuoc_In(presID);
            THU_VIEN_CHUNG.CreateXML(vDtData, "thamkham_InDonthuocA5.xml");
            Utility.CreateBarcodeData(ref vDtData, presID.ToString());
            vDtData.AcceptChanges();
            Utility.UpdateLogotoDatatable(ref vDtData);
            string khoGiay = "A5";
            if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4) khoGiay = "A4";
            if (vDtData.Rows.Count <= 0) return;
            var listtutuc = new List<string>();
            var listReportCode = new List<string>();
            foreach (DataRow row in vDtData.AsEnumerable())
            {
                if (Utility.Int64Dbnull(row[KcbDonthuoc.Columns.IdDonthuoc]) == presID)
                {
                    if (!listtutuc.Contains(Utility.sDbnull(row["tu_tuc"])))
                    {
                        listtutuc.Add(Utility.sDbnull(row["tu_tuc"]));
                    }

                    if (!listReportCode.Contains(Utility.sDbnull(row["report_code"])))
                    {
                        listReportCode.Add(Utility.sDbnull(row["report_code"], "thamkham_InDonthuoc"));
                    }
                }

            }
            foreach (string row in listtutuc)
            {
                int tutuc = Utility.Int32Dbnull(row);
                foreach (string rowreportCode in listReportCode)
                {
                    string reportCode = Utility.sDbnull(rowreportCode);
                    string tieude = "", reportname = "";
                    reportCode = string.Format("{0}{1}", reportCode, khoGiay);
                    reportCode = tutuc == 0 ? reportCode : string.Format("{0}_tutuc", reportCode);
                    ReportDocument reportDocument = Utility.GetReport(reportCode, ref tieude, ref reportname);
                    DataRow[] dtRows = vDtData.Select(" tu_tuc = " + tutuc + " ");
                    if (dtRows.Any())
                    {
                        DataTable dtPrint = dtRows.CopyToDataTable();
                        if (reportDocument == null) return;
                        Utility.WaitNow(this);
                        ReportDocument crpt = reportDocument;
                        var objForm = new frmPrintPreview("IN ĐƠN THUỐC BỆNH NHÂN", crpt, true, true);
                        try
                        {
                            objForm.mv_sReportFileName = Path.GetFileName(reportname);
                            objForm.mv_sReportCode = reportCode;
                            crpt.SetDataSource(dtPrint);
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
                                cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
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
                        }
                    }
                }

            }
        }
        private bool Donthuoc_DangXacnhan(int pres_id)
        {
            var _item =
                new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.IdDonthuocColumn).IsEqualTo(pres_id).And(
                    KcbDonthuoc.TrangThaiColumn).IsEqualTo(1).ExecuteSingle<KcbDonthuoc>();
            if (_item != null) return true;
            return false;
        }
        bool isValidPres(int Pres_ID)
        {
            try
            {
                if (Donthuoc_DangXacnhan(Pres_ID))
                {
                    Utility.ShowMsg(
                        "Đơn thuốc này đang ở trạng thái đã duyệt cho Bệnh nhân nên không thể chỉnh sửa. Đề nghị hủy thanh toán để hủy xác nhận trước khi thực hiện sửa");
                     return false;;
                }
                var vCollect = new Select().From(KcbDonthuocChitiet.Schema.TableName)
                    .Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1)
                    .And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(Pres_ID)
                    .ExecuteAsCollection<KcbDonthuocChitietCollection>();
                if (vCollect.Count > 0)
                {
                    Utility.ShowMsg(
                        "Đơn thuốc bạn đang chọn sửa đã được thanh toán. Muốn sửa lại đơn thuốc bạn phải hủy thanh toán");
                    return false;
                }
                foreach (GridEXRow gridExRow in grdChitiet.GetCheckedRows())
                {
                    if (Utility.Coquyen("quyen_suadonthuoc") ||
                        Utility.sDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.NguoiTao].Value, "") ==
                        globalVariables.UserName)
                    {

                    }
                    else
                    {
                     
                       Utility.ShowMsg(
                           string.Format("Trong các thuốc bạn chọn xóa, có một số thuốc được kê bởi tài khoản: {0}, tài khoản đăng nhập là: {1}  nên bạn không được phép xóa. Mời bạn chọn các thuốc do chính bạn kê để thực hiện xóa", Utility.sDbnull(gridExRow.Cells[KcbChidinhclsChitiet.Columns.NguoiTao].Value, ""), globalVariables.UserName));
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
        KcbDanhsachBenhnhan objBenhnhan=null;
        private KcbLuotkham objLuotkham = null;
        void cmdUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Utility.isValidGrid(grdList))
                {
                    Utility.ShowMsg("Bạn cần chọn ít nhất một Bệnh nhân để thực hiện xóa đơn thuốc");
                    return;
                }
                objBenhnhan = KcbDanhsachBenhnhan.FetchByID(Utility.Int32Dbnull(grdList.GetValue(KcbDanhsachBenhnhan.Columns.IdBenhnhan)));
                objLuotkham = new Select().From(KcbLuotkham.Schema)
                     .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham)))
                     .And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(objBenhnhan.IdBenhnhan).ExecuteSingle<KcbLuotkham>();
                if (objBenhnhan != null)
                    {
                      int presID = Utility.Int32Dbnull(grdChitiet.GetValue("id_phieu"));
                      if( !isValidPres( presID)) return;
                        KcbDonthuoc objPrescription = KcbDonthuoc.FetchByID(presID);
                        if (objPrescription != null)
                        {
                            frm_kedonthuoctaiquay frm = new frm_kedonthuoctaiquay();
                            frm.m_dtPatients = m_dtSearchdata;
                            frm.m_enAct = action.Update;
                            frm._OnPayment += new frm_kedonthuoctaiquay.OnPayment(frm__OnPayment);
                            frm.Noi_tru = 0;
                            frm.objBenhnhan = objBenhnhan;
                            frm._objLuotkham = objLuotkham;
                            frm.id_kham = -1;
                            frm.txtPres_ID.Text = Utility.sDbnull(objPrescription.IdDonthuoc);
                            frm.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
                            frm.ShowDialog();
                            if (!frm.m_blnCancel)
                            {
                                GetData();
                                THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Cập nhật đơn thuốc tại quầy của bệnh nhân có mã lần khám {0} và mã bệnh nhân là: {1}. Đơn thuốc {2} bởi {3}",
                                 objLuotkham.MaLuotkham, objLuotkham.IdBenhnhan, presID, globalVariables.UserName), action.Delete, "UI");
                                cmdThanhToan.Focus();
                                ModifyPresCommand();
                            }
                        }
                    }
                
            }
            catch(Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        void frm__OnPayment(long idBn)
        {
            Utility.GotoNewRowJanus(grdList, KcbDanhsachBenhnhan.Columns.IdBenhnhan,
                                          idBn.ToString());
            GetData();
            cmdThanhToan.PerformClick();
        }
        void ModifyPresCommand()
        {
            cmdUpdate.Enabled = Utility.isValidGrid(grdChitiet);
            cmdDelete.Enabled = Utility.isValidGrid(grdChitiet);
            cmdindonthuoc.Enabled =  Utility.isValidGrid(grdChitiet);
        }
        void cmdNew_Click(object sender, EventArgs e)
        {
            try
            {
                // KeDonThuocTheoDoiTuong();
                frm_kedonthuoctaiquay frm = new frm_kedonthuoctaiquay();
                frm.m_enAct = action.Insert;
                frm.m_dtPatients = m_dtSearchdata;
                frm._OnPayment+=new frm_kedonthuoctaiquay.OnPayment(frm__OnPayment);
                frm.objBenhnhan = null;
                frm._objLuotkham = null;
                frm.id_kham = -1;
                frm.txtPres_ID.Text = "-1";
                frm.Noi_tru = 0;
                frm.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
                frm.ShowDialog();
                if (!frm.m_blnCancel)
                {
                    Utility.GotoNewRowJanus(grdList, KcbDanhsachBenhnhan.Columns.IdBenhnhan, Utility.sDbnull(frm.objBenhnhan.IdBenhnhan));
                    GetData();
                    cmdThanhToan.Focus();
                    ModifyPresCommand();
                }
            }
            catch (Exception exception)
            {

                Utility.ShowMsg(exception.Message);
               
            }
          
        }

        void cmdPrintProperties_Click(object sender, EventArgs e)
        {
            frm_Properties frm = new frm_Properties(PropertyLib._MayInProperties);
            frm.ShowDialog();
            CauHinh();
        }

        void chkPreviewInBienlai_CheckedChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            PropertyLib._MayInProperties.PreviewInBienlai = chkPreviewInBienlai.Checked;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

        void grdChitiet_EditingCell(object sender, EditingCellEventArgs e)
        {
            if (grdChitiet.CurrentColumn != null) grdChitiet.CurrentColumn.InputMask = "";
        }

       
        void grdChitiet_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
        {
            TinhToanSoTienPhaithu();
            ModifyCommand();
        }

        void mnuHuyChietkhau_Click(object sender, EventArgs e)
        {
            try
            {
                
                foreach (GridEXRow _row in grdChitiet.GetDataRows())
                {
                    if (Utility.Int64Dbnull(_row.Cells["trangthai_thanhtoan"].Value, 1) == 0)//Chỉ reset các mục chưa thanh toán
                    {
                        _row.BeginEdit();
                        _row.Cells["tile_chietkhau"].Value = 0;
                        _row.Cells["tien_chietkhau"].Value = 0;
                        _row.EndEdit();
                    }
                }
            }
            catch
            {
            }
            finally
            {
                TinhToanSoTienPhaithu();
            }
        }

        

        void grdList_KeyDown(object sender, KeyEventArgs e)
        {
            if (Utility.isValidGrid(grdList) && e.KeyCode == Keys.Enter)
            {
                GetData();
            }
        }

       

        
        void cmdInBienlaiTonghop_Click(object sender, EventArgs e)
        {
            int _Payment_ID = Utility.Int32Dbnull(grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
            new INPHIEU_THANHTOAN_NGOAITRU().InBienlaiQuaythuoc(true, _Payment_ID);
        }

        void cmdInBienlai_Click(object sender, EventArgs e)
        {
            int _Payment_ID = Utility.Int32Dbnull(grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
            new INPHIEU_THANHTOAN_NGOAITRU().InBienlaiQuaythuoc(false, _Payment_ID);
            cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
        }

      

        void chkHienthichuathanhtoan_CheckedChanged(object sender, EventArgs e)
        {
            if (m_blnHasloaded && m_dtChitietthanhtoan != null && m_dtChitietthanhtoan.Columns.Count > 0 && m_dtChitietthanhtoan.Rows.Count > 0)
                m_dtChitietthanhtoan.DefaultView.RowFilter = "trangthai_huy=0" + (PropertyLib._ThanhtoanProperties.Hienthidichvuchuathanhtoan ? " and trangthai_thanhtoan=0" : "");
            
            PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhithanhtoan = chkHienthiDichvusaukhinhannutthanhtoan.Checked;
            PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
        }

        void cmdSaveforNext_Click(object sender, EventArgs e)
        {
            PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

        void cbomayinphoiBHYT_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            PropertyLib._MayInProperties.TenMayInBienlai = cbomayinphoiBHYT.Text;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

       

        void chkViewtruockhihuythanhtoan_CheckedChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan = chkViewtruockhihuythanhtoan.Checked;
            PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
        }

        void chkTudonginhoadonsauthanhtoan_CheckedChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan = chkTudonginhoadonsauthanhtoan.Checked;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

        

        void chkPreviewHoadon_CheckedChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            PropertyLib._MayInProperties.PreviewInHoadon = chkPreviewHoadon.Checked;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

        void chkHoixacnhanthanhtoan_CheckedChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            PropertyLib._ThanhtoanProperties.Hoitruockhithanhtoan = chkHoixacnhanthanhtoan.Checked;
            PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
        }

        void chkHoixacnhanhuythanhtoan_CheckedChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan = chkHoixacnhanhuythanhtoan.Checked;
            PropertyLib.SaveProperty(PropertyLib._ThanhtoanProperties);
        }
        private int SplitterDistance
        {
            get { return Distance; }
            set { Distance = value; }
        }

        /// <summary>
        ///     hàm thực hiện việc lấy thông tin
        /// </summary>
        private GridEXRow gridExRow { set; get; }

        private Color getColorMessage { get; set; }
        private string Maluotkham { get; set; }


        private void CauHinh()
        {
            try
            {
                dtPaymentDate.Enabled =  Utility.Coquyen("quyen_suangay_thanhtoan");
                chkHoixacnhanhuythanhtoan.Checked = PropertyLib._ThanhtoanProperties.Hoitruockhihuythanhtoan;
                chkHienthiDichvusaukhinhannutthanhtoan.Checked = PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhithanhtoan;
                chkHoixacnhanthanhtoan.Checked = PropertyLib._ThanhtoanProperties.Hoitruockhithanhtoan;
                chkPreviewHoadon.Checked = PropertyLib._MayInProperties.PreviewInHoadon;
                chkPreviewInBienlai.Checked = PropertyLib._MayInProperties.PreviewInBienlai;
                chkTudonginhoadonsauthanhtoan.Checked = PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan;
                chkViewtruockhihuythanhtoan.Checked = PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan;
                cbomayinphoiBHYT.Text = PropertyLib._MayInProperties.TenMayInBienlai;
                grdPayment.RootTable.Columns[KcbThanhtoan.Columns.Serie].Visible = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false) == "1";
               // if (!hasLoadedRedInvoice && THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false)=="1") LoadInvoiceInfo();
                uiStatusBar1.Visible = !PropertyLib._ThanhtoanProperties.HideStatusBar;
                
                grdPayment.ContextMenuStrip = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false)=="1" ? ctxBienlai : null;
                
                grdChitiet.RootTable.Columns[KcbThanhtoanChitiet.Columns.TileChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
                grdChitiet.RootTable.Columns[KcbThanhtoanChitiet.Columns.TienChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;
                grdChitiet.RootTable.Columns[KcbThanhtoanChitiet.Columns.KieuChietkhau].Visible = PropertyLib._ThanhtoanProperties.HienthiChietkhauChitiet;

                grdChitiet.RootTable.Columns[KcbThanhtoanChitiet.Columns.BnhanChitra].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
                grdChitiet.RootTable.Columns[KcbThanhtoanChitiet.Columns.BhytChitra].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
                grdChitiet.RootTable.Columns["TT_BN"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
                grdChitiet.RootTable.Columns["TT_BHYT"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
                grdChitiet.RootTable.Columns["TT_BN_KHONG_PHUTHU"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;
                grdChitiet.RootTable.Columns["TT_KHONG_PHUTHU"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;

                //----------------------------------------------------------------------------------------
                grdChitiet.RootTable.Columns[KcbThanhtoanChitiet.Columns.PhuThu].Visible = PropertyLib._ThanhtoanProperties.Hienthiphuthu;
                grdChitiet.RootTable.Columns["TT_PHUTHU"].Visible = PropertyLib._ThanhtoanProperties.HienthiChiTra;

              
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
        }

        private void LoadLaserPrinters()
        {
            try
            {
                //khoi tao may in
                String pkInstalledPrinters;
                cbomayinphoiBHYT.Items.Clear();
                for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
                {
                    pkInstalledPrinters = PrinterSettings.InstalledPrinters[i];
                    cbomayinphoiBHYT.Items.Add(pkInstalledPrinters);
                }
            }
            catch(Exception ex)
            {
                Utility.ShowMsg("Lỗi kho nạp danh sách máy in \n" + ex.Message);
            }
            finally
            {
                if (cbomayinphoiBHYT.Items.Count <= 0)
                    Utility.ShowMsg("Không tìm thấy máy in cài đặt trong máy tính của bạn", "Cảnh báo");

               
            }
        }

        private void setProperties()
        {
            try
            {
                foreach (Control control in pnlThongtintien.Controls)
                {
                    if (control is EditBox)
                    {
                        var txtFormantTongTien = new EditBox();
                        txtFormantTongTien = ((EditBox) (control));
                        txtFormantTongTien.Clear();
                        txtFormantTongTien.ReadOnly = true;
                        //if (txtFormantTongTien.Font.Size < 9)
                        //    txtFormantTongTien.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold,
                        //        GraphicsUnit.Point, 0);
                        txtFormantTongTien.TextAlignment = TextAlignment.Far;
                        txtFormantTongTien.KeyPress += txtEventTongTien_KeyPress;
                        txtFormantTongTien.TextChanged += txtEventTongTien_TextChanged;
                    }
                }
                foreach (Control control in pnlThongtinBN.Controls)
                {
                    if (control is EditBox)
                    {
                        var txtControl = new EditBox();
                        if (txtControl.Tag != "NO")//Đánh dấu một số Control cho phép chỉnh sửa. Ví dụ Hạn thẻ BHYT 
                            //để người dùng có thể sửa nếu phía Tiếp đón gõ sai
                        {
                            txtControl = ((EditBox) (control));
                            txtControl.ReadOnly = true;
                            txtControl.BackColor = Color.White;
                        }
                        txtControl.ForeColor = Color.Black;
                    }

                    if (control is UICheckBox)
                    {
                        var chkControl = new UICheckBox();
                        if (chkControl.Tag != "NO")
                        {
                            chkControl = (UICheckBox) control;
                            chkControl.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception exception)
            {
            }
        }

        private void ModifyCommand()
        {
            try
            {
                cmdHuyThanhToan.Enabled = grdPayment.GetDataRows().Length > 0 && objBenhnhan != null;
                cmdThanhToan.Enabled = grdChitiet.GetCheckedRows().Length > 0 && objBenhnhan != null;
                cmdInhoadon.Enabled = grdPayment.GetDataRows().Length > 0 && grdPayment.CurrentRow != null && grdPayment.CurrentRow.RowType == RowType.Record && objBenhnhan != null;
                cmdInBienlai.Visible = grdPayment.GetDataRows().Length > 0 && grdPayment.CurrentRow != null && grdPayment.CurrentRow.RowType == RowType.Record && objBenhnhan != null;
                if (grdList.GetDataRows().Count() < 0)
                {
                    GetData();
                }
            }
            catch (Exception)
            {
                //throw;
            }
        }

        private void txtEventTongTien_KeyPress(Object sender, KeyPressEventArgs e)
        {
            Utility.OnlyDigit(e);
        }

        private void txtEventTongTien_TextChanged(Object sender, EventArgs e)
        {
            var txtTongTien = ((EditBox) (sender));
            Utility.FormatCurrencyHIS(txtTongTien);
        }

       

       

        private void chkCreateDate_CheckedChanged(object sender, EventArgs e)
        {
            dtFromDate.Enabled = dtToDate.Enabled = chkCreateDate.Checked;
        }

        /// <summary>
        ///     hàm thực hiện việc tìm kiếm thông tin
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdSearch_Click(object sender, EventArgs e)
        {
            TimKiemBenhNhan();
        }
        private void TimKiemBenhNhan()
        {
            try
            {
                int kieuTimkiem = -1;
                if (radTatca.Checked) kieuTimkiem = -1;
                if (radTaiQuay.Checked) kieuTimkiem = 2;
                if (radPhongkham.Checked) kieuTimkiem = 0; 


                int isthanhtoan = -1;
                if (radalltt.Checked) isthanhtoan = -1;
                if (raddathanhtoan.Checked) isthanhtoan = 1;
                if (radchuathanhtoan.Checked) isthanhtoan = 0;

                m_dtSearchdata =
                    Quaythuoc.QuaythuocLaydanhsachkhachhang(Utility.Int32Dbnull(txtIdBN.Text,-1),Utility.sDbnull(txtTenBenhNhan.Text),
                        chkCreateDate.Checked ? dtFromDate.Value : Convert.ToDateTime("01/01/1900"),
                        chkCreateDate.Checked ? dtToDate.Value : globalVariables.SysDate,Utility.Int32Dbnull(cboStock.SelectedValue,-1), kieuTimkiem);
                Utility.AddColumToDataTable(ref m_dtSearchdata, "CHON", typeof(Int32));
                string fillter = "1=1";
                if (isthanhtoan != -1)
                {
                    fillter = string.Format("trangthai_donthuoc = {0}", isthanhtoan);
                }
                Utility.SetDataSourceForDataGridEx(grdList, m_dtSearchdata, true, true, fillter, "");
                ClearControl();
                grdList.MoveFirst();
                UpdateGroup();
                grdList.MoveFirst();
                ModifyCommand();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        /// <summary>
        ///     hàm thực hiện việc lấy thông tin
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdList_ColumnButtonClick(object sender, ColumnActionEventArgs e)
        {
            if (e.Column.Key == "CHONBN")
            {
                GetData();
               
            }
        }
        void UpdateGroup()
        {
            try
            {
                var counts = m_dtSearchdata.AsEnumerable().GroupBy(x => x.Field<string>("ma_doituong_kcb"))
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
            catch
            {
            }
        }
        private void ClearControl()
        {
            try
            {
                foreach (Control control in pnlThongtintien.Controls)
                {
                    if (control is EditBox)
                    {
                        ((EditBox) (control)).Clear();
                    }
                }
                foreach (Control control in pnlThongtinBN.Controls)
                {
                    if (control is EditBox)
                    {
                        ((EditBox)(control)).Clear();
                    }
                }
                dtPaymentDate.Value =  globalVariables.SysDate;
                grdChitiet.DataSource = null;
                grdPayment.DataSource = null;
                grdThongTinDaThanhToan.DataSource = null;
                txtPttt.Init();
            }
            catch (Exception)
            {
            }
        }

        private int id_donthuoc = -1;
        private void GetData()
        {
            try
            {
                ClearControl();
                if (!Utility.isValidGrid(grdList))
                {
                    return;
                }
                txtPatient_ID.Text = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1);
                objBenhnhan = KcbDanhsachBenhnhan.FetchByID(Utility.Int32Dbnull(grdList.GetValue(KcbDanhsachBenhnhan.Columns.IdBenhnhan)));
                objLuotkham = KcbLuotkham.FetchByID(Utility.Int32Dbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham)));
                id_donthuoc = Utility.Int32Dbnull(grdList.GetValue(KcbDonthuoc.Columns.IdDonthuoc), -1);
                gridExRow = grdList.GetRow();
                if (objBenhnhan != null && objLuotkham != null)
                {
                    if (objBenhnhan != null)
                    {
                        dtInput_Date.Value = objLuotkham.NgayTiepdon;
                        txtPatient_ID.Text = objBenhnhan.IdBenhnhan.ToString();
                        txtMaLankham.Text = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
                        txtYear_Of_Birth.Text = Utility.sDbnull(objBenhnhan.NamSinh, "");
                        txtPatientName.Text = objBenhnhan.TenBenhnhan;
                        txtDiaChi.Text = objBenhnhan.DiaChi;
                    }
                    GetDataChiTiet();
                    LaydanhsachLichsuthanhtoan();
                }
                else
                {
                    grdPayment.DataSource = null;
                    grdChitiet.DataSource = null;

                }
            }
            catch(Exception exception)
            {
                Utility.ShowMsg("Loi:" + exception.Message);
            }
            finally
            {
                ModifyPresCommand();
                ModifyCommand();
                tabThongTinCanThanhToan.SelectedIndex = 0;
            }
        }

        private void TinhTienTraLai()
        {
            var query = (from thuoc in grdThongTinDaThanhToan.GetDataRows().AsEnumerable()
                         //where Utility.DecimaltoDbnull(thuoc.Cells["SLUONG_TRALAI"].Value) > 0
                         select thuoc).ToList();
            decimal thanhtien = query.Sum(c => Utility.DecimaltoDbnull(c.Cells["TT_TRALAI"].Value));
            txttongtientralai.Text = Utility.sDbnull(thanhtien.ToString("N"));

        }
        private void LaydanhsachLichsuthanhtoan()
        {
            try
            {
                long iddonthuoc = Utility.Int64Dbnull(grdList.GetValue("id_donthuoc"));
                long id_thanhtoan = Utility.Int64Dbnull(grdChitiet.GetValue("id_thanhtoan"),-1);
                m_dtPayment =_THANHTOAN.LaythongtinCacLanthanhtoan(Utility.sDbnull(objLuotkham.MaLuotkham,""), Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1),4,0,0,"-1");
                Utility.SetDataSourceForDataGridEx(grdPayment, m_dtPayment, false, true, "id_thanhtoan = "+id_thanhtoan+" ", "");
                m_dtPhieuChi = _THANHTOAN.LaythongtinCacLanthanhtoan(Utility.sDbnull(objLuotkham.MaLuotkham, ""), Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1), 4, 0, 1, "-1");
                //Utility.SetDataSourceForDataGridEx(grdPayment, m_dtPayment, false, true, "1=1", "");
                Utility.SetDataSourceForDataGridEx(grdPhieuChi, m_dtPhieuChi, false, true, "1=1", "");
                if (grdPayment.RowCount <= 0)
                {
                    txtsotiendathu.Text = "0";
                    txtDachietkhau.Text = "0";
                }
                else
                {
                    dtPaymentDate.Value = Convert.ToDateTime(m_dtPayment.Rows[0]["ngay_thanhtoan"].ToString());
                    int paymentId = Utility.Int32Dbnull(grdPayment.CurrentRow.Cells["id_thanhtoan"].Value);
                    m_dtpaymentDetail = _THANHTOAN.QuayThuocLayThongtindonthuocdathanhtoan(iddonthuoc, objDKho.IdKho, 0, paymentId);
                    Utility.SetDataSourceForDataGridEx(grdThongTinDaThanhToan, m_dtpaymentDetail, false, true, "1=1", "");
                    txtDachietkhau.Text = m_dtPayment.Compute("SUM(tongtien_chietkhau)", "id_thanhtoan = " + id_thanhtoan + " ").ToString();
                    txtsotiendathu.Text = (Utility.DecimaltoDbnull(m_dtpaymentDetail.Compute("SUM(TT_BN)", "1=1"), 0)  
                                            - Utility.DecimaltoDbnull( txtDachietkhau.Text)).ToString();
                }
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
                // throw;
            }
        }
   

        private void GetDataChiTiet()
        {
            try
            {
                int kieuTimkiem = -1;
                if (radTatca.Checked) kieuTimkiem = -1;
                if (radTaiQuay.Checked) kieuTimkiem = 2;
                if (radPhongkham.Checked) kieuTimkiem = 0; 
                string  maLuotkham = Utility.sDbnull(grdList.GetValue("ma_luotkham"));
                int  idBenhnhan = Utility.Int32Dbnull(grdList.GetValue("id_benhnhan"));
                int iddonthuoc = Utility.Int32Dbnull(grdList.GetValue("id_donthuoc"));
                m_dtChitietthanhtoan = Quaythuoc.QuaythuocLaydonthuockhachhang(iddonthuoc);
                m_dtChitietthanhtoan.AcceptChanges();
                Utility.SetDataSourceForDataGridEx(grdChitiet, m_dtChitietthanhtoan, false, true, "" + (PropertyLib._ThanhtoanProperties.Hienthidichvuchuathanhtoan ? " and trangthai_thanhtoan=0" : ""), "");
                if (grdChitiet.GetDataRows().Any())
                {
                    int idKho = Utility.Int32Dbnull(grdChitiet.GetValue(KcbDonthuocChitiet.Columns.IdKho));
                    objDKho = ReadOnlyRecord<TDmucKho>.FetchByID(idKho);
                }
                UpdateTuCheckKhiChuaThanhToan();
                SetSumTotalProperties();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Loi:" + exception.Message);
            }
        }

       
      
        private void UpdateTuCheckKhiChuaThanhToan()
        {
            try
            {
                foreach (GridEXRow gridExRow in grdChitiet.GetDataRows())
                {
                    if (gridExRow.RowType == RowType.Record)
                    {
                        gridExRow.IsChecked = Utility.Int32Dbnull(gridExRow.Cells["trangthai_thanhtoan"].Value, 0) == 0 && Utility.Int32Dbnull(gridExRow.Cells["trangthai_huy"].Value, 0) == 0;
                        if (Utility.Int32Dbnull(gridExRow.Cells["trangthai_thanhtoan"].Value, 0) == 1)
                        {
                            gridExRow.Cells["sluong_mua"].Column.EditType = EditType.NoEdit;
                        }
                        else
                        {
                            gridExRow.Cells["sluong_mua"].Column.EditType = EditType.TextBox;
                        }
                        
                    }
                }
                grdChitiet.UpdateData();
            }
            catch (Exception)
            {
            }
        }
        decimal Chuathanhtoan = 0m;
        private void SetSumTotalProperties()
        {
            try
            {
               
                GridEXColumn gridExColumntrangthaithanhtoan = getGridExColumn(grdChitiet, "trangthai_thanhtoan");
                GridEXColumn gridExColumn = getGridExColumn(grdChitiet, "TT_KHONG_PHUTHU");
                GridEXColumn gridExColumnTutuc = getGridExColumn(grdChitiet, "TT_BN_KHONG_TUTUC");
                GridEXColumn gridExColumnTt = getGridExColumn(grdChitiet, "TT");
                GridEXColumn gridExColumnTtChietkhau = getGridExColumn(grdChitiet, KcbThanhtoanChitiet.Columns.TienChietkhau);
                GridEXColumn gridExColumnBhyt = getGridExColumn(grdChitiet, "TT_BHYT");
                GridEXColumn gridExColumnTtbn = getGridExColumn(grdChitiet, "TT_BN");
                GridEXColumn gridExColumntutuc = getGridExColumn(grdChitiet, "tu_tuc");
                GridEXColumn gridExColumntrangthaiHuy = getGridExColumn(grdChitiet, "trangthai_huy");
                GridEXColumn gridExColumnPhuThu = getGridExColumn(grdChitiet, "TT_PHUTHU");
                var gridExFilterConditionKhongTutuc =   new GridEXFilterCondition(gridExColumntutuc, ConditionOperator.Equal, 0);
                var gridExFilterConditionTutuc =  new GridEXFilterCondition(gridExColumntutuc, ConditionOperator.Equal, 1);
                var gridExFilterChuathanhtoan =  new GridEXFilterCondition(gridExColumntrangthaithanhtoan, ConditionOperator.Equal, 0);
                var gridExFilterDathanhtoan = new GridEXFilterCondition(gridExColumntrangthaithanhtoan, ConditionOperator.Equal, 1);
                var gridExFilterConditionTuTuc =  new GridEXFilterCondition(gridExColumntutuc, ConditionOperator.Equal, 1);
                var gridExFilterConditionKhongTuTuc =   new GridEXFilterCondition(gridExColumntutuc, ConditionOperator.Equal, 0);
                var gridExFilterConditiontrangthaiHuy =  new GridEXFilterCondition(gridExColumntrangthaiHuy, ConditionOperator.Equal, 0);
                var gridExFilterConditiontrangthaiHuyVaKhongtutuc = new GridEXFilterCondition(gridExColumntrangthaiHuy, ConditionOperator.Equal, 0);
                gridExFilterConditiontrangthaiHuyVaKhongtutuc.AddCondition(gridExFilterConditionKhongTuTuc);
                GridEXColumn gridExColumnBnct = getGridExColumn(grdChitiet,"bnhan_chitra");
                decimal bnKhongtutuc =Utility.DecimaltoDbnull(grdChitiet.GetTotal(gridExColumnTutuc, AggregateFunction.Sum),gridExFilterConditionKhongTutuc);
                decimal tt = Utility.DecimaltoDbnull(grdChitiet.GetTotal(gridExColumnTt, AggregateFunction.Sum), gridExFilterConditiontrangthaiHuy);
                decimal ttChietkhau = Utility.DecimaltoDbnull(grdChitiet.GetTotal(gridExColumnTtChietkhau, AggregateFunction.Sum),  gridExFilterConditiontrangthaiHuy);
                decimal ttBhyt =  Utility.DecimaltoDbnull(grdChitiet.GetTotal(gridExColumnBhyt, AggregateFunction.Sum, gridExFilterConditiontrangthaiHuy));
                decimal ttBN = Utility.DecimaltoDbnull(grdChitiet.GetTotal(gridExColumnTtbn, AggregateFunction.Sum, gridExFilterConditiontrangthaiHuy));
                Chuathanhtoan = Utility.DecimaltoDbnull(grdChitiet.GetTotal(gridExColumnTtbn, AggregateFunction.Sum, gridExFilterChuathanhtoan));
                //Tạm bỏ
                //decimal PtramBHYT = 0;
                //_THANHTOAN.LayThongPtramBHYT(TongChiphiBHYT, objLuotkham, ref PtramBHYT);
                decimal phuThu =  Utility.DecimaltoDbnull(grdChitiet.GetTotal(gridExColumnPhuThu, AggregateFunction.Sum));
                decimal tuTuc = Utility.DecimaltoDbnull(grdChitiet.GetTotal(gridExColumnBnct, AggregateFunction.Sum,gridExFilterConditionTutuc));
                //txtPtramBHChiTra.Text = Utility.sDbnull(PtramBHYT);
                decimal bnct = bnKhongtutuc;
                decimal bnPhaiTra = bnct ;
                txtSoTienCanNop.Text = Utility.sDbnull(Chuathanhtoan);
                TinhToanSoTienPhaithu();
                ModifyCommand();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Loi:" + exception.Message);
            }
        }

        private void TinhToanSoTienPhaithu()
        {
            try
            {
                List<GridEXRow> query = (from thanhtoan in grdChitiet.GetCheckedRows()
                                         where Utility.Int32Dbnull(thanhtoan.Cells["trangthai_huy"].Value) == 0
                                               && Utility.Int32Dbnull(thanhtoan.Cells["trangthai_thanhtoan"].Value) == 0
                                               //&& Utility.Int32Dbnull(thanhtoan.Cells["trang_thai"].Value) == 0
                                         select thanhtoan).ToList();

                List<GridEXRow> query1 = (from thanhtoan in grdChitiet.GetCheckedRows()
                                         where Utility.Int32Dbnull(thanhtoan.Cells["trangthai_huy"].Value) == 0
                                         select thanhtoan).ToList();
               
                decimal thanhtien = query.Sum(c => Utility.DecimaltoDbnull(c.Cells["TT_BN"].Value));
                decimal chietkhauchitiet = query1.Sum(c => Utility.DecimaltoDbnull(c.Cells["tien_chietkhau"].Value));
                txtSoTienCanNop.Text = Utility.sDbnull(thanhtien - chietkhauchitiet);
                txtTienChietkhau.Text = Utility.sDbnull( chietkhauchitiet);
                ModifyCommand();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Loi:" + exception.Message);
            }
            //decimal thanhtien =
        }

        private GridEXColumn getGridExColumn(GridEX gridEx, string colName)
        {
            return gridEx.RootTable.Columns[colName];
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void GetStockRelatedToDoctor()
        {
            try
            {
                this.dtStockList = new DataTable();
                this.dtStockList = CommonLoadDuoc.LAYTHONGTIN_QUAYTHUOC();
                VNS.Libs.DataBinding.BindDataCombobox(this.cboStock, this.dtStockList, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
                this.cboStock.SelectedIndex = Utility.GetSelectedIndex(this.cboStock, PropertyLib._ThamKhamProperties.IDKho.ToString());
                if (_idkho > 0) cboStock.SelectedValue = _idkho;

            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin combobox");
            }
        }
        private void frm_THANHTOAN_NGOAITRU_Load(object sender, EventArgs e)
        {
            setProperties();
            this.GetStockRelatedToDoctor();
            ClearControl();
           
            //if (PropertyLib._ThanhtoanProperties.SearchWhenStart)
            cmdSearch_Click(cmdSearch, e);
            
            ModifyPresCommand();
            ModifyCommand();
            m_blnHasloaded = true;
            txtPttt.Init();
        }
        bool hasLoadedRedInvoice = false;
        /// <summary>
        ///     hàm thực hiện việc thanh toán bản ghi đang chọn trên lưới
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
                cmdThanhToan.Enabled = false;
                if (blnJustPayment) return;
                blnJustPayment = true;
                if (!IsValidata()) return;
                if (Utility.Coquyen("quyen_suangay_thanhtoan")) PayCheckDate(dtInput_Date.Value);
                PerformAction();
                blnJustPayment = false;
            }
            catch
            {
                blnJustPayment = false;
            }
            finally
            {
                cmdThanhToan.Enabled = true;
                ModifyCommand();
                blnJustPayment = false;
            }
        }

       

        public decimal TongtienCK = 0m;
        public decimal TongtienCK_Hoadon = 0m;
        public decimal TongtienCK_chitiet = 0m;
        public string ma_ldoCk = "";
        private void PerformAction()
        {
            try
            {
                decimal tongtien = Utility.DecimaltoDbnull(txtSoTienCanNop.Text);
                objLuotkham  = new Select().From(KcbLuotkham.Schema)
                    .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(txtMaLankham.Text,""))
                    .And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(txtPatient_ID.Text, -1)).ExecuteSingle<KcbLuotkham>();
                if (objLuotkham == null)
                {
                    Utility.ShowMsg("Không tồn tại bệnh nhân!");
                    return;
                }
                if (objBenhnhan != null)
                {
                    if (INPHIEU_CLICK)
                    {
                        goto INPHIEU;
                    }
                    if (PropertyLib._ThanhtoanProperties.Hoitruockhithanhtoan)
                        if (!Utility.AcceptQuestion("Bạn có muốn thanh toán cho bệnh nhân này không", "Thông báo thanh toán", true))
                        {
                            return;
                        }

                    //Nếu thanh toán khi in phôi thì không cần hỏi
                    INPHIEU:
                    bool inHoadon = false;
                    string errMsg = "";
                    long idHdonLog = -1;
                    inHoadon = Utility.DecimaltoDbnull(txtSoTienCanNop.Text, 0) > 0;
                    if (inHoadon)
                    {
                      
                    }

                    List<KcbThanhtoanChitiet> lstItems = Taodulieuthanhtoanchitiet(ref errMsg);
                    if (lstItems == null)
                    {
                        Utility.ShowMsg("Lỗi khi tạo dữ liệu thanh toán chi tiết. Liên hệ đơn vị cung cấp phần mềm để được hỗ trợ\n" + errMsg);
                        return;
                    }
                    TongtienCK_chitiet = Utility.DecimaltoDbnull(txtTienChietkhau.Text);
                    if (chkChietkhauthem.Checked || TongtienCK_chitiet > 0)
                    {
                        var chietkhauTrenHoadon = new frm_ChietkhauTrenHoadon();
                        chietkhauTrenHoadon.TongCKChitiet = Utility.DecimaltoDbnull(txtTienChietkhau.Text);
                        chietkhauTrenHoadon.TongtienBN = Utility.DecimaltoDbnull(txtSoTienCanNop.Text) + Utility.DecimaltoDbnull(txtTienChietkhau.Text);
                        chietkhauTrenHoadon.ShowDialog();
                        if (!chietkhauTrenHoadon.m_blnCancel)
                        {
                            TongtienCK = chietkhauTrenHoadon.TongtienCK;
                            TongtienCK_Hoadon = chietkhauTrenHoadon.TongCKHoadon;
                            ma_ldoCk = chietkhauTrenHoadon.ma_ldoCk;
                        }
                        else
                        {
                            if (TongtienCK_chitiet > 0)
                            {
                                Utility.ShowMsg("Bạn vừa thực hiện hủy thao tác nhập thông tin chiết khấu. Yêu cầu bạn nhập lý do chiết khấu(Do tiền chiết khấu >0). Mời bạn bấm lại nút thanh toán để bắt đầu lại");
                                return;
                            }
                            else
                            {
                                if (!Utility.AcceptQuestion("Bạn vừa thực hiện hủy thao tác nhập thông tin chiết khấu. Bạn có muốn tiếp tục thanh toán không cần chiết khấu hay không?"))
                                {
                                    return;
                                }
                            }
                        }
                    }
                    ActionResult actionResult = _THANHTOAN.ThanhtoanDonthuoctaiquay(CreatePayment(), objBenhnhan, lstItems, ref v_Payment_ID, -1, false);

                    switch (actionResult)
                    {
                        case ActionResult.Success:
                            grdList.CurrentRow.BeginEdit();
                            grdList.CurrentRow.Cells["trangthai_donthuoc"].Value = 1;
                            grdList.CurrentRow.EndEdit();
                            GetDataChiTiet();
                            LaydanhsachLichsuthanhtoan();
                            Utility.GotoNewRowJanus(grdPayment, KcbThanhtoan.Columns.IdThanhtoan, v_Payment_ID.ToString());
                            if (v_Payment_ID <= 0)
                            {
                                grdPayment.MoveFirst();
                            }
                            //Tạm rem phần hóa đơn đỏ lại
                            if (inHoadon && PropertyLib._MayInProperties.TudonginhoadonSaukhiThanhtoan)
                            {
                                int kcbThanhtoanKieuinhoadon = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_KIEUINHOADON", "1", false));
                                if (kcbThanhtoanKieuinhoadon == 1 || kcbThanhtoanKieuinhoadon == 3)
                                    InHoadon();
                                if (kcbThanhtoanKieuinhoadon == 2 || kcbThanhtoanKieuinhoadon == 3)
                                    new INPHIEU_THANHTOAN_NGOAITRU().InBienlaiQuaythuoc(false, v_Payment_ID);
                            }
                            if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false)=="1")
                            {
                               
                            }
                            if (PropertyLib._ThanhtoanProperties.HienthidichvuNgaysaukhithanhtoan)
                            {
                                ShowPaymentDetail(v_Payment_ID);
                            }
                            break;
                        case ActionResult.Error:
                            Utility.ShowMsg("Lỗi trong quá trình thanh toán", "Thông báo lỗi", MessageBoxIcon.Error);
                            break;
                    }
                    inHoadon = false;
                    INPHIEU_CLICK = false;
                }
            }
            catch (Exception exception)
            {
               
            }
            finally
            {
                TongtienCK = 0m;
                TongtienCK_chitiet = 0m;
                TongtienCK_Hoadon = 0m;
                ma_ldoCk = "";
                ModifyPresCommand();
                ModifyCommand();
            }
        }
        void ShowPaymentDetail(int v_Payment_ID)
        {

            if (objBenhnhan != null)
            {
                frm_HuyThanhtoan_Quaythuoc frm = new frm_HuyThanhtoan_Quaythuoc();
                frm.v_Payment_Id = v_Payment_ID;
                frm.Chuathanhtoan = Chuathanhtoan;
                frm.txtSoTienCanNop.Text = txtSoTienCanNop.Text;
                frm.TotalPayment = grdPayment.GetDataRows().Length;
                frm.ShowCancel = false;
                frm.ShowDialog();
            }
        }
        /// <summary>
        ///     hàm thực hiện mảng của chi tiết thanh toán chi tiết
        /// </summary>
        /// <returns></returns>
        private List< KcbThanhtoanChitiet> Taodulieuthanhtoanchitiet(ref string errMsg)
        {
            try
            {
                List<KcbThanhtoanChitiet> lstItems = new List<KcbThanhtoanChitiet>();
                foreach (GridEXRow exRow in grdChitiet.GetCheckedRows())
                {
                   KcbThanhtoanChitiet newItem = new KcbThanhtoanChitiet();
                    newItem.IdThanhtoan = -1;
                    newItem.IdChitiet = -1;
                    newItem.PtramBhyt = Utility.Int16Dbnull(objLuotkham.PtramBhyt);
                    newItem.SoLuong = Utility.Int32Dbnull(exRow.Cells[KcbDonthuocChitiet.Columns.SluongMua].Value, 0);
                    newItem.PtramBhytGoc = objLuotkham.PtramBhytGoc;
                    //Phần tiền BHYT chi trả,BN chi trả sẽ tính lại theo % mới nhất của bệnh nhân trong phần Business
                    newItem.BnhanChitra = Utility.DecimaltoDbnull(exRow.Cells["don_gia"].Value, 0);
                    newItem.BhytChitra = 0;
                    newItem.DonGia =Utility.DecimaltoDbnull(exRow.Cells["don_gia"].Value, 0);
                    newItem.PhuThu = Utility.DecimaltoDbnull(exRow.Cells["PHU_THU"].Value, 0);
                    newItem.TuTuc = Utility.ByteDbnull(exRow.Cells["tu_tuc"].Value, 0);
                    newItem.IdPhieu = Utility.Int32Dbnull(exRow.Cells["id_phieu"].Value);
                    newItem.IdKham = Utility.Int32Dbnull(exRow.Cells["Id_Kham"].Value);
                    newItem.IdPhieuChitiet = Utility.Int32Dbnull(exRow.Cells["Id_Phieu_Chitiet"].Value, -1);
                    newItem.IdDichvu = Utility.Int16Dbnull(exRow.Cells["Id_dichvu"].Value, -1);
                    newItem.IdChitietdichvu = Utility.Int16Dbnull(exRow.Cells["Id_Chitietdichvu"].Value, -1);
                    newItem.TenChitietdichvu = Utility.sDbnull(exRow.Cells["Ten_Chitietdichvu"].Value, "Không xác định").Trim();
                    newItem.TenBhyt = Utility.sDbnull(exRow.Cells["ten_bhyt"].Value, "Không xác định").Trim();
                    newItem.DonviTinh =Utility.chuanhoachuoi(Utility.sDbnull(exRow.Cells["Ten_donvitinh"].Value, "Lượt"));
                    newItem.SttIn = Utility.Int16Dbnull(exRow.Cells["stt_in"].Value, 0);
                    newItem.IdPhongkham = Utility.Int16Dbnull(exRow.Cells["id_phongkham"].Value, -1);
                    newItem.IdBacsiChidinh = Utility.Int16Dbnull(exRow.Cells[KcbThanhtoanChitiet.Columns.IdBacsiChidinh].Value, -1);
                    newItem.IdLoaithanhtoan = Utility.ByteDbnull(exRow.Cells["Id_Loaithanhtoan"].Value, -1);
                    newItem.TenLoaithanhtoan = THU_VIEN_CHUNG.MaKieuThanhToan(Utility.Int32Dbnull(exRow.Cells["Id_Loaithanhtoan"].Value, -1));
                    newItem.TienChietkhau = Utility.DecimaltoDbnull(exRow.Cells[KcbThanhtoanChitiet.Columns.TienChietkhau].Value, 0m);
                    newItem.TileChietkhau = Utility.DecimaltoDbnull(exRow.Cells[KcbThanhtoanChitiet.Columns.TileChietkhau].Value, 0m);
                    newItem.MaDoituongKcb ="DV";
                    newItem.KieuChietkhau = "%";
                    newItem.IdThanhtoanhuy = -1;
                    newItem.TrangthaiHuy = 0;
                    newItem.TrangthaiBhyt = 0;
                    newItem.TrangthaiChuyen = 0;
                    newItem.IdKhoakcb = globalVariables.IdKhoaNhanvien;
                    newItem.TinhChiphi = 1;
                    newItem.IdLichsuDoituongKcb = objLuotkham.IdLichsuDoituongKcb;
                    newItem.MatheBhyt = "-1";
                    newItem.TyleTt = 100;
                    newItem.NoiTru = 0;
                    newItem.NguonGoc = (byte)0;
                    newItem.NgayTao = globalVariables.SysDate;
                    newItem.NguoiTao = globalVariables.UserName;
                    lstItems.Add(newItem);
                }
                return lstItems;
            }
            catch(Exception ex)
            {
                errMsg = ex.Message;
                return null;
            }
        }

        private void PayCheckDate(DateTime InputDate)
        {
            if (globalVariables.SysDate.Date != InputDate.Date)
            {
                frm_ChonngayThanhtoan frm = new frm_ChonngayThanhtoan();
                frm.pdt_InputDate = dtInput_Date.Value;
                frm.ShowDialog();
                if (frm.b_Cancel)
                {
                    dtPaymentDate.Value = frm.pdt_InputDate;
                }
            }
        }

        private KcbThanhtoan CreatePayment()
        {
            KcbThanhtoan objPayment = new KcbThanhtoan();
            objPayment.IdThanhtoan = -1;
            objPayment.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham,"");
            objPayment.IdBenhnhan = Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1);
            objPayment.MaDoituongKcb = objLuotkham.MaDoituongKcb;
            objPayment.IdDoituongKcb = objLuotkham.IdDoituongKcb;
            objPayment.IdLoaidoituongKcb = objLuotkham.IdLoaidoituongKcb;
            objPayment.NgayThanhtoan = dtPaymentDate.Value;
            objPayment.IdNhanvienThanhtoan = globalVariables.gv_intIDNhanvien;
            objPayment.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
            objPayment.KieuThanhtoan =(byte)(KieuThanhToan.QuayThuoc); 
            objPayment.TrangthaiIn = 0;
            objPayment.NoiTru = 0;
            objPayment.NgayIn = null;
            objPayment.NguoiIn = string.Empty;
            objPayment.NgayTonghop = null;
            objPayment.NguoiTonghop = string.Empty;
            objPayment.NgayChot = null;
            objPayment.TrangthaiChot = 0;
            objPayment.TongTien = Utility.DecimaltoDbnull(txtSoTienCanNop.Text, 0);
            objPayment.PtramBhyt = Utility.Int16Dbnull(objLuotkham.PtramBhyt);
            objPayment.MaPttt = "TM";
            //2 mục này được tính lại ở Business
            objPayment.BnhanChitra = -1;
            objPayment.BhytChitra = -1;
            objPayment.TileChietkhau = 0;
            objPayment.KieuChietkhau = "T";
            objPayment.TongtienChietkhau = TongtienCK;
            objPayment.TongtienChietkhauChitiet = TongtienCK_chitiet;
            objPayment.TongtienChietkhauHoadon = TongtienCK_Hoadon;
            objPayment.MauHoadon = "";
            objPayment.KiHieu = "";
            objPayment.IdCapphat = -1;
            objPayment.MaQuyen = "";
            objPayment.Serie = "";
            objPayment.MaLydoChietkhau = ma_ldoCk;
            objPayment.NgayTao = globalVariables.SysDate;
            objPayment.NguoiTao = globalVariables.UserName;
            objPayment.IpMaytao = globalVariables.gv_strIPAddress;
            objPayment.MaCoso = globalVariables.MA_COSO;
            objPayment.MaPttt = txtPttt.myCode;
            return objPayment;
        }

        private bool IsValidata()
        {
            SqlQuery sqlQuery;
           
            bool bCheckPayment = false;
            if (Utility.sDbnull(txtMaLankham.Text, "") == "")
            {
                Utility.ShowMsg("Không tồn tại đơn thuốc để thanh toán", "Thông báo", MessageBoxIcon.Warning);
                return false;
            }
            if (Utility.Int64Dbnull(txtPatient_ID.Text, -1) <=0)
            {
                Utility.ShowMsg("Không tồn tại bệnh nhân để thanh toán", "Thông báo", MessageBoxIcon.Warning);
                return false;
            }
            if (grdChitiet.GetCheckedRows().Length <= 0)
            {
                Utility.ShowMsg("Bạn phải chọn ít nhất một dịch vụ chưa thanh toán để thực hiện thanh toán", "Thông báo", MessageBoxIcon.Warning);
                grdChitiet.Focus();
                return false;
            }
            if (txtPttt.myCode == "-1")
            {
                Utility.ShowMsg("Bạn phải chọn phương thức thanh toán trước khi thực hiện thanh toán");
                txtPttt.Focus();
                return false;
            }
            foreach (GridEXRow gridExRow in grdChitiet.GetCheckedRows())
            {
                if (gridExRow.Cells["trangthai_thanhtoan"].Value.ToString() == "1")
                {
                    bCheckPayment = true;
                    break;
                }
            }
            if (bCheckPayment)
            {
                Utility.ShowMsg("Bạn phải chọn các bản ghi chưa thực hiện thanh toán mới thanh toán được", "Thông báo", MessageBoxIcon.Warning);
                grdChitiet.Focus();
                return false;
            }
            foreach (GridEXRow gridExRow in grdChitiet.GetCheckedRows())
            {
                if (gridExRow.Cells["trangthai_huy"].Value.ToString() == "1")
                {
                    bCheckPayment = true;
                    break;
                }
            }
            if (bCheckPayment)
            {
                Utility.ShowMsg("Bạn phải chọn bản ghi chưa được hủy mới thanh toán", "Thông báo",
                    MessageBoxIcon.Warning);
                grdChitiet.Focus();
                return false;
            }
            bool bCancelVali = false;
            foreach (GridEXRow row in grdChitiet.GetCheckedRows())
            {
                switch (Utility.Int32Dbnull(row.Cells["Id_Loaithanhtoan"].Value))
                {
                    case 1:
                        int idKham = Utility.Int32Dbnull(row.Cells["id_phieu"].Value);
                        sqlQuery = new Select().From(KcbDangkyKcb.Schema)
                            .Where(KcbDangkyKcb.Columns.IdKham).IsEqualTo(idKham);
                        if (sqlQuery.GetRecordCount() <= 0)
                        {
                            //b_CancelVali = true;
                            Utility.ShowMsg(
                                "Bản ghi liên quan đến tiền khám đã bị người khác xóa. Đề nghị bạn chọn lại Bệnh nhân(hoặc nhấn F5) để hệ thống lấy lại dữ liệu cho bạn xem\n.Cần liên hệ lại với các nhân viên phòng ban khác để xem ai xóa",
                                "Thông báo", MessageBoxIcon.Warning);
                            return false;
                            //   break;
                        }
                        break;
                    case 2:
                        int assignDetail = Utility.Int32Dbnull(row.Cells["Id_Phieu_Chitiet"].Value);
                        sqlQuery = new Select().From(KcbChidinhclsChitiet.Schema)
                            .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(assignDetail);
                        if (sqlQuery.GetRecordCount() <= 0)
                        {
                            Utility.ShowMsg(
                                "Bản ghi liên quan đến dịch vụ Cận lâm sàng đã bị người khác xóa. Đề nghị bạn chọn lại Bệnh nhân(hoặc nhấn F5) để hệ thống lấy lại dữ liệu cho bạn xem\n.Cần liên hệ lại với các nhân viên phòng ban khác để xem ai xóa",
                                "Thông báo", MessageBoxIcon.Warning);
                            return false;
                        }
                        break;
                    case 3:
                        int presID = Utility.Int32Dbnull(row.Cells["id_phieu"].Value);
                        int drugID = Utility.Int32Dbnull(row.Cells[KcbThanhtoanChitiet.Columns.IdDichvu].Value);
                        int idChitietDonThuoc = Utility.Int32Dbnull(row.Cells[KcbThanhtoanChitiet.Columns.IdPhieuChitiet].Value);
                        sqlQuery = new Select().From(KcbDonthuocChitiet.Schema)
                            .Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(presID)
                            .And(KcbDonthuocChitiet.Columns.IdThuoc).IsEqualTo(drugID);
                        if (sqlQuery.GetRecordCount() <= 0)
                        {
                            Utility.ShowMsg(
                                "Bản ghi liên quan đến đơn thuốc đã bị người khác xóa. Đề nghị bạn chọn lại Bệnh nhân(hoặc nhấn F5) để hệ thống lấy lại dữ liệu cho bạn xem\n.Cần liên hệ lại với các nhân viên phòng ban khác để xem ai xóa",
                                "Thông báo", MessageBoxIcon.Warning);
                            return false;
                        }
                        sqlQuery = new Select().From(KcbDonthuocChitiet.Schema)
                            .Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(idChitietDonThuoc)
                            .And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan).IsEqualTo(1);
                        if (sqlQuery.GetRecordCount() >0 )
                        {
                            Utility.ShowMsg(
                                "Bản ghi liên quan đến đơn thuốc đã bị người thanh toán . Đề nghị bạn chọn lại đơn thuốc để hệ thống lấy lại dữ liệu cho bạn xem\n.Cần liên hệ lại với các nhân viên phòng ban khác để xem ai đã thanh toán",
                                "Thông báo", MessageBoxIcon.Warning);
                            return false;
                        }
                        break;
                }
            }

            return true;
        }
        /// <summary>
        ///     hàm thực hiện việc khởi tọa sự kiện của lưới thanh toán
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdPayment_ColumnButtonClick(object sender, ColumnActionEventArgs e)
        {
            if (e.Column.Key == "cmdPHIEU_THU")
            {
                CallPhieuThu();
            }
            if (e.Column.Key == "cmdHUY_PHIEUTHU")
            {
                HuyThanhtoan();
            }
        }
        string _maLydohuy = "";
        
        private void HuyThanhtoan()
        {
            if (THU_VIEN_CHUNG.Laygiatrithamsohethong_off("QUAYTHUOC_THANHTOAN_TUDONG_CAPPHAT", "0", false) == "0")
            {
                int vPaymentId = Utility.Int32Dbnull(grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
                DataTable dtKTra = _THANHTOAN.KiemtraTrangthaidonthuocTruockhihuythanhtoan(vPaymentId);
                if (dtKTra.Rows.Count > 0)
                {
                    Utility.ShowMsg("Đã có thuốc được duyệt cấp phát. Bạn không thể hủy thanh toán.");
                    return;
                }
            }
            _maLydohuy = "";
            if (!Utility.isValidGrid(grdPayment)) return;
            if (grdPayment.CurrentRow != null)
            {
                
                v_Payment_ID = Utility.Int32Dbnull(grdPayment.CurrentRow.Cells[KcbThanhtoan.Columns.IdThanhtoan].Value, -1);
                string maLuotkham = Utility.sDbnull(grdPayment.CurrentRow.Cells[KcbThanhtoan.Columns.MaLuotkham].Value, "");
                long idBenhNhan = Utility.Int64Dbnull(grdPayment.CurrentRow.Cells[KcbThanhtoan.Columns.IdBenhnhan].Value, -1);
                long idDonThuoc = Utility.Int64Dbnull(grdList.CurrentRow.Cells[KcbDonthuoc.Columns.IdDonthuoc].Value, -1);
                KcbThanhtoan objPayment = KcbThanhtoan.FetchByID(v_Payment_ID);

                if (objPayment != null)
                {
                    //Kiểm tra ngày hủy
                    int SONGAY_HUYTHANHTOAN = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SONGAY_HUYTHANHTOAN", "0", true), 0);
                    int Chenhlech = (int)Math.Ceiling((globalVariables.SysDate.Date - objPayment.NgayThanhtoan.Date).TotalDays);
                    if (Chenhlech > SONGAY_HUYTHANHTOAN)
                    {
                        Utility.ShowMsg("Hệ thống không cho phép bạn hủy thanh toán đã quá ngày. Cần liên hệ quản trị hệ thống để được trợ giúp");
                        return;
                    }
                    if (PropertyLib._ThanhtoanProperties.Hienthihuythanhtoan)
                    {
                        frm_HuyThanhtoan_Quaythuoc frm = new frm_HuyThanhtoan_Quaythuoc();
                        frm.v_Payment_Id = Utility.Int32Dbnull(objPayment.IdThanhtoan, -1);
                        frm.Chuathanhtoan = Chuathanhtoan;
                        frm.TotalPayment = grdPayment.GetDataRows().Length;
                        frm.txtSoTienCanNop.Text = txtSoTienCanNop.Text;
                        frm.ShowCancel = true;
                        frm.ShowDialog();
                        if (!frm.m_blnCancel)
                        {
                            GetData();
                        }
                    }
                    else
                    {
                        if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_BATNHAPLYDO_HUYTHANHTOAN", "1", false) == "1")
                        {
                            frm_Chondanhmucdungchung _Nhaplydohuythanhtoan = new frm_Chondanhmucdungchung("LYDOHUYTHANHTOAN", "Hủy thanh toán tiền Bệnh nhân", "Nhập lý do hủy thanh toán trước khi thực hiện...", "Lý do hủy thanh toán");
                            _Nhaplydohuythanhtoan.ShowDialog();
                            if (_Nhaplydohuythanhtoan.m_blnCancel) return;
                            _maLydohuy = _Nhaplydohuythanhtoan.ma;
                        }
                       int IdHdonLog = Utility.Int32Dbnull(grdPayment.CurrentRow.Cells[HoadonLog.Columns.IdHdonLog].Value, -1);
                       bool HUYTHANHTOAN_HUYBIENLAI = THU_VIEN_CHUNG.Laygiatrithamsohethong("HUYTHANHTOAN_HUYBIENLAI", "1", true) == "1";
                       ActionResult actionResult = _THANHTOAN.HuyThanhtoanDonthuoctaiquay(Utility.Int32Dbnull(objPayment.IdThanhtoan, -1), null, _maLydohuy, IdHdonLog, HUYTHANHTOAN_HUYBIENLAI);
                        switch (actionResult)
                        {
                            case ActionResult.Success:
                                grdList.CurrentRow.BeginEdit();
                                grdList.CurrentRow.Cells["trangthai_donthuoc"].Value = 0;
                                grdList.CurrentRow.EndEdit();
                                GetData();
                                THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Hủy thanh toán đơn thuốc tại quầy của bệnh nhân có mã lần khám {0} và mã bệnh nhân là: {1}. Đơn thuốc {2} bởi {3}",
                                    maLuotkham, idBenhNhan, idDonThuoc, globalVariables.UserName), action.Delete, "UI");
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
        }
        /// <summary>
        ///     hàm thực hiện việc gọi phiếu thu
        /// </summary>
        private void CallPhieuThu()
        {
            if (grdPayment.CurrentRow != null)
            {
                v_Payment_ID = Utility.Int32Dbnull(grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
               

                KcbThanhtoan objPayment = KcbThanhtoan.FetchByID(v_Payment_ID);
               
                if (objPayment != null)
                {
                    
                        frm_HuyThanhtoan_Quaythuoc frm = new frm_HuyThanhtoan_Quaythuoc();
                        frm.v_Payment_Id = Utility.Int32Dbnull(objPayment.IdThanhtoan, -1);
                        frm.Chuathanhtoan = Chuathanhtoan;
                        frm.TotalPayment = grdPayment.GetDataRows().Length;
                        frm.txtSoTienCanNop.Text = txtSoTienCanNop.Text;
                        frm.ShowCancel = false;
                        frm.ShowDialog();
                    
                }
            }
        }
       
        private void cmdHuyThanhToan_Click(object sender, EventArgs e)
        {
            HuyThanhtoan();
        }

        private void grdPayment_CellUpdated(object sender, ColumnActionEventArgs e)
        {
            if (e.Column.Key == KcbThanhtoan.Columns.NgayThanhtoan)
            {
                UpdatePaymentDate();
            }
        }

        /// <summary>
        ///     hàm thực hiện việc update thông tin ngày thanh toán
        /// </summary>
        private void UpdatePaymentDate()
        {
            if (
                Utility.AcceptQuestion(
                    "Bạn có muốn thay đổi thông tin chỉnh ngày thanh toán,Nếu bạn chỉnh ngày thanh toán, sẽ ảnh hưởng tới báo cáo",
                    "Thông báo", true))
            {
                v_Payment_ID = Utility.Int32Dbnull(grdPayment.CurrentRow.Cells["Id_thanhtoan"].Value, -1);
                KcbThanhtoan objPayment = KcbThanhtoan.FetchByID(v_Payment_ID);
                if (objPayment != null)
                {
                    objPayment.NgayThanhtoan = Convert.ToDateTime(grdPayment.GetValue(KcbThanhtoan.Columns.NgayThanhtoan));
                    ActionResult actionResult = _THANHTOAN.UpdateNgayThanhtoan(objPayment);
                    switch (actionResult)
                    {
                        case ActionResult.Success:
                            Utility.ShowMsg("Bạn chỉnh sửa ngày thanh toán thành công", "Thông báo");
                            break;
                        case ActionResult.Error:
                            Utility.ShowMsg("Lỗi trong quá trình thanh toán", "Thông báo lỗi", MessageBoxIcon.Error);
                            break;
                    }
                }
            }
        }
        private void frm_THANHTOAN_NGOAITRU_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
            if (e.KeyCode == Keys.F3 ||(e.Control && e.KeyCode==Keys.F))
            {
                cmdSearch.PerformClick();
            }
            if (e.KeyCode == Keys.F5) GetData();
            if (e.KeyCode == Keys.T && e.Control) cmdThanhToan.PerformClick();
            if (e.KeyCode == Keys.F1) tabThongTinCanThanhToan.SelectedIndex = 0;
            if (e.KeyCode == Keys.F2) tabThongTinCanThanhToan.SelectedIndex = 1;
        }

        private void cmdLaylaiThongTin_Click(object sender, EventArgs e)
        {
            GetData();
        }


        /// <summary>
        ///     hàm thực hiện viecj trạng thái của grid header
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdChitiet_ColumnHeaderClick(object sender, ColumnActionEventArgs e)
        {
            try
            {
                grdChitiet.RowCheckStateChanged -= grdChitiet_RowCheckStateChanged;
                TinhToanSoTienPhaithu();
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
                grdChitiet.RowCheckStateChanged += grdChitiet_RowCheckStateChanged;
            }
        }

       
       

        private void grdList_FormattingRow(object sender, RowLoadEventArgs e)
        {
        }

        /// <summary>
        ///     hàm thực hiện việc dổi trạng thái của chưa thanh toán
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdChitiet_GroupsChanged(object sender, GroupsChangedEventArgs e)
        {
            ModifyCommand();
        }

        private void grdChitiet_UpdatingCell(object sender, UpdatingCellEventArgs e)
        {
            if (e.Column.Key == "sluong_mua")
            {
                
                int paymentStatus = Utility.Int32Dbnull(grdChitiet.GetValue(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan));
                int status = Utility.Int32Dbnull(grdChitiet.GetValue(KcbDonthuocChitiet.Columns.TrangThai));
                decimal soluongsuacu = Convert.ToDecimal(e.InitialValue);
                if (paymentStatus == 1)
                {
                    Utility.ShowMsg("Bản ghi đã được thanh toán. \n Nên bản không thể sửa được số lượng mua");
                    e.Value = soluongsuacu;
                    e.Cancel = true;
                    return;
                }
                if (status == 1)
                {
                    Utility.ShowMsg("Bản ghi đã được cấp phát. \n Nên bản không thể sửa được số lượng mua");
                    e.Value = soluongsuacu;
                    e.Cancel = true;
                    return;
                }
                if (paymentStatus == 0 || status == 0)
                {
                    int presIdDetail = Utility.Int32Dbnull(grdChitiet.GetValue(KcbThanhtoanChitiet.Columns.IdPhieuChitiet));
                    int presID = Utility.Int32Dbnull(grdChitiet.GetValue(KcbThanhtoanChitiet.Columns.IdPhieu)); 
                    decimal soluong = Utility.Int32Dbnull(grdChitiet.GetValue(KcbDonthuocChitiet.Columns.SoLuong));
                    int idThuocKho = Utility.Int32Dbnull(grdChitiet.GetValue(KcbDonthuocChitiet.Columns.IdThuockho));
                    int drugId = Utility.Int32Dbnull(grdChitiet.GetValue(KcbThanhtoanChitiet.Columns.IdChitietdichvu));
                    int stockId = Utility.Int32Dbnull(grdChitiet.GetValue(KcbDonthuocChitiet.Columns.IdKho));
                    KcbDonthuocChitiet objDonthuocChitiet = KcbDonthuocChitiet.FetchByID(presIdDetail);
                    decimal soluongmua = Utility.DecimaltoDbnull(e.Value);
                    if (objDKho != null && Utility.Int32Dbnull(objDKho.KtraTon) == 1)
                    {
                        decimal num = CommonLoadDuoc.SoLuongTonTrongKho(-1L, stockId, drugId, idThuocKho,
                            Utility.Int32Dbnull(
                                THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1),
                            Utility.ByteDbnull(objLuotkham.Noitru, 0));
                        if (soluongmua - (objDonthuocChitiet.SluongMua) > num)
                        {
                            Utility.ShowMsg(
                                "Số lượng " +
                                " kê vượt quá số lượng " +
                                " trong kho. Mời bạn kiểm tra lại", "Cảnh báo", MessageBoxIcon.Hand);
                            e.Cancel = true;
                            return;
                        }
                    }
                    int record = new Update(KcbDonthuocChitiet.Schema)
                            .Set(KcbDonthuocChitiet.Columns.SluongMua).EqualTo(soluongmua)
                            .Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc).IsEqualTo(presIdDetail)
                            .AndExpression(KcbDonthuocChitiet.Columns.TrangThai)
                            .IsEqualTo(0)
                            .Or(KcbDonthuocChitiet.Columns.TrangThai)
                            .IsNull()
                            .CloseExpression()
                            .Execute();
                    if (record > 0)
                    {
                        SPs.KcbTblKedonthuocTemptInsert(presIdDetail, presID, stockId, drugId, idThuocKho,
                                  0, globalVariables.SysDate, soluongmua, Utility.Int16Dbnull(LoaiPhieu.PhieuXuatKhoBenhNhan), guiId).Execute();

                        decimal thanhtien = Utility.DecimaltoDbnull(soluongmua) *
                                            (Utility.DecimaltoDbnull(grdChitiet.GetValue("don_gia")) +
                                             Utility.DecimaltoDbnull(grdChitiet.GetValue("phu_thu")));

                        grdChitiet.CurrentRow.BeginEdit();
                        grdChitiet.CurrentRow.Cells["TT"].Value = thanhtien;
                        grdChitiet.CurrentRow.Cells["TT_BN"].Value = thanhtien;
                        grdChitiet.CurrentRow.Cells["bnhan_chitra"].Value = thanhtien;
                        grdChitiet.CurrentRow.BeginEdit();
                    }
                }
            }
            if (e.Column.Key == "tile_chietkhau" || e.Column.Key == "tien_chietkhau")
            {
                if (Utility.isValidGrid(grdChitiet) && Utility.Int64Dbnull(grdChitiet.CurrentRow.Cells["trangthai_thanhtoan"].Value, 1) == 1)
                {
                    Utility.ShowMsg("Chi tiết bạn chọn đã được thanh toán nên bạn không thể chiết khấu được nữa. Mời bạn kiểm tra lại");
                    //e.Cancel = true;
                    return;
                }
                else
                {
                    if (e.Column.Key == "tile_chietkhau")
                    {
                        //Tính lại tiền chiết khấu theo tỉ lệ %
                        if (Utility.DecimaltoDbnull(e.Value, 0) > 100)
                        {
                            Utility.ShowMsg("Tỉ lệ chiết khấu không được phép vượt quá 100 %. Mời bạn kiểm tra lại");
                            e.Cancel = true;
                            return;
                        }
                        grdChitiet.CurrentRow.Cells["tien_chietkhau"].Value = string.Format("{0:F2}", Utility.DecimaltoDbnull(grdChitiet.CurrentRow.Cells["TT_BN"].Value, 0) * Utility.DecimaltoDbnull(e.Value, 0) / 100);

                    }
                    else
                    {

                        if (Utility.DecimaltoDbnull(e.Value, 0) > Utility.DecimaltoDbnull(grdChitiet.CurrentRow.Cells["TT_BN"].Value, 0))
                        {
                            Utility.ShowMsg("Tiền chiết khấu không được lớn hơn(>) tiền Bệnh nhân chi trả("+ Utility.DecimaltoDbnull(grdChitiet.CurrentRow.Cells["TT_BN"].Value, 0).ToString()+"). Mời bạn kiểm tra lại");
                            e.Cancel = true;
                            return;
                        }
                        grdChitiet.CurrentRow.Cells["tile_chietkhau"].Value = string.Format("{0:F2}", (Utility.DecimaltoDbnull(e.Value, 0) / Utility.DecimaltoDbnull(grdChitiet.CurrentRow.Cells["TT_BN"].Value, 0)) * 100);
                    }
                }
            }
            ModifyCommand();
        }

        private void grdList_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                GetData();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            //grdList_ColumnButtonClick(grdList,col);
        }

        /// <summary>
        ///     hàm thực hiện việc format thông tin số tiền cần nợp
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdChitiet_CellUpdated(object sender, ColumnActionEventArgs e)
        {
            TinhToanSoTienPhaithu();
            e.Column.InputMask = "{0:#,#.##}";
        }

        /// <summary>
        ///     hàm thực hiện việc hiển thị tên bệnh nhân
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtTenBenhNhan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cmdSearch_Click(cmdSearch, new EventArgs());
                if (grdList.RowCount == 1)
                {
                    grdList.MoveFirst();
                    grdList_DoubleClick(grdList, new EventArgs());
                }
            }
        }

        /// <summary>
        ///     hàm thực hiện sửa số biên lai
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tsmSuaSoBienLai_Click(object sender, EventArgs e)
        {
            SuaSoBienLai();
        }

        /// <summary>
        ///     hàm thực hiện việc sửa số biên lai của viện
        /// </summary>
        private void SuaSoBienLai()
        {
            try
            {
                v_Payment_ID = Utility.Int32Dbnull(grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
                var tHoadonLog =
                    new Select().From(HoadonLog.Schema).Where(HoadonLog.Columns.IdThanhtoan).IsEqualTo(v_Payment_ID).
                        And(HoadonLog.Columns.TrangThai).IsEqualTo(0).
                        ExecuteSingle<HoadonLog>();
                if (tHoadonLog != null)
                {
                    var frm = new frm_SUA_SOBIENLAI();
                    frm._HoadonLog = tHoadonLog;
                    frm.ShowDialog();
                    if (!frm.m_blnCancel)
                    {
                        grdPayment.CurrentRow.BeginEdit();
                        grdPayment.CurrentRow.Cells[HoadonLog.Columns.MauHoadon].Value = frm._HoadonLog.MauHoadon;
                        grdPayment.CurrentRow.Cells[HoadonLog.Columns.KiHieu].Value = frm._HoadonLog.KiHieu;
                        grdPayment.CurrentRow.Cells[HoadonLog.Columns.MaQuyen].Value = frm._HoadonLog.MaQuyen;
                        grdPayment.CurrentRow.Cells[HoadonLog.Columns.Serie].Value = frm._HoadonLog.Serie;
                        grdPayment.CurrentRow.EndEdit();
                    }
                }
            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình sửa số biên lai");
            }
        }

        private void tsmInLaiBienLai_Click(object sender, EventArgs e)
        {
            try
            {
                v_Payment_ID = Utility.Int32Dbnull(grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
                DataTable dtPatientPayment = _THANHTOAN.Laythongtinhoadondo(v_Payment_ID);
                 string tieude="", reportname = "";
                ReportDocument report = Utility.GetReport("thanhtoan_RedInvoice",ref tieude,ref reportname);
                if (report == null) return;
                if (printDialog1.ShowDialog() == DialogResult.OK)
                {
                    report.PrintOptions.PrinterName = Utility.sDbnull(printDialog1.PrinterSettings.PrinterName);
                    report.SetDataSource(dtPatientPayment);
                    report.PrintToPrinter(0, true, 0, 0);
                }
            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình in phiếu");
                throw;
            }
        }

        private void tmsHuyHoaDon_Click(object sender, EventArgs e)
        {
            try
            {
                int IdHdonLog = -1;
                if (!Utility.isValidGrid(grdPayment)) return;

                if (
                       !Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy hóa đơn này không. Chú ý: Hủy hóa đơn đồng nghĩa với việc bạn hủy thanh toán?", "Xác nhận hủy hóa đơn", true))
                    return;
                IdHdonLog = Utility.Int32Dbnull(grdPayment.CurrentRow.Cells[HoadonLog.Columns.IdHdonLog].Value, -1);
                if (IdHdonLog > 0)
                {
                    int v_Payment_Id = Utility.Int32Dbnull(grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
                    DataTable dtKTra = _THANHTOAN.KiemtraTrangthaidonthuocTruockhihuythanhtoan(v_Payment_Id);
                    if (dtKTra.Rows.Count > 0)
                    {
                        Utility.ShowMsg("Đã có thuốc được duyệt cấp phát. Bạn không thể hủy thanh toán.");
                        return;
                    }
                    bool HUYHOADON_XOABIENLAI = THU_VIEN_CHUNG.Laygiatrithamsohethong("HUYHOADON_XOABIENLAI", "0", true) == "1";
                    ActionResult actionResult = _THANHTOAN.HuyThongTinLanThanhToan(KcbThanhtoan.FetchByID( v_Payment_Id), null, "", IdHdonLog, HUYHOADON_XOABIENLAI);
                    //nếu hủy hóa đơn và hủy lần thanh toán thành công thì thông báo
                    if (actionResult == ActionResult.Success)
                    {
                        HuyThanhtoan();
                        Utility.ShowMsg("Đã hủy hóa đơn thành công");
                        GetData();
                    }
                    else if (actionResult == ActionResult.Error) // hủy lần thanh toán bị lỗi
                    {
                        Utility.ShowMsg("Có lỗi trong quá trình hủy thanh toán");
                    }
                    else // Hủy hóa đơn và thanh toán bị lỗi
                    {
                        Utility.ShowMsg("Có lỗi trong quá trình hủy hóa đơn thanh toán.");
                    }
                }

            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình hủy hóa đơn");
                throw;
            }
        }

        void ModifyContextMenu()
        {
            try
            {
                if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THANHTOAN_SUDUNGHOADONDO", "0", false)!="1") return;
                int IdHdonLog = Utility.Int32Dbnull(grdPayment.GetValue(HoadonLog.Columns.IdHdonLog), -1);
                int TrangthaiChot = Utility.Int32Dbnull(grdPayment.GetValue(KcbThanhtoan.Columns.TrangthaiChot), 0);
                tsmSuaSoBienLai.Visible = IdHdonLog > 0;
                tmsHuyHoaDon.Visible = IdHdonLog > 0 && TrangthaiChot == 0;
                tsmInLaiBienLai.Visible = IdHdonLog > 0;
                if (TrangthaiChot == 0)
                    if (IdHdonLog > 0)
                    {
                        mnuLayhoadondo.Text = "Bỏ hóa đơn đỏ cho thanh toán đang chọn";
                        mnuLayhoadondo.Tag = 0;
                    }
                    else
                    {
                        mnuLayhoadondo.Text = "Lấy hóa đơn đỏ cho thanh toán đang chọn";
                        mnuLayhoadondo.Tag = 1;
                    }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void grdPayment_SelectionChanged(object sender, EventArgs e)
        {
            ModifyContextMenu();
        }

        /// <summary>
        ///     hàm thực hiện việc cấu hình
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdCauHinh_Click(object sender, EventArgs e)
        {
            frm_Properties frm = new frm_Properties(PropertyLib._QuaythuocProperties);
            frm.ShowDialog();
            CauHinh();
        }

        private void cmdInhoadon_Click(object sender, EventArgs e)
        {
            if (!Utility.isValidGrid(grdPayment))
            {
                Utility.ShowMsg("Bạn phải chọn ít nhất một phiếu thanh toán để in hóa đơn trong lưới bên dưới","thông báo");
                return;
            }
            InHoadon();
        }
      
        void InHoadon()
        {
            try
            {
                long paymentID = Utility.Int32Dbnull(grdPayment.GetValue(KcbThanhtoan.Columns.IdThanhtoan), -1);
                ActionResult actionResult = new KCB_THANHTOAN().Capnhattrangthaithanhtoan(paymentID);
                switch (actionResult)
                {
                    case ActionResult.Success:
                        new INPHIEU_THANHTOAN_NGOAITRU().IN_HOADON(Utility.Int32Dbnull(paymentID));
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
        private KcbPhieuthu CreatePhieuThu(int _Payment_ID, decimal TONG_TIEN)
        {
            var objPhieuThu = new KcbPhieuthu();
            objPhieuThu.IdThanhtoan = _Payment_ID;
            objPhieuThu.MaPhieuthu = THU_VIEN_CHUNG.GetMaPhieuThu(globalVariables.SysDate, 0);
            objPhieuThu.SoluongChungtugoc = 1;
            objPhieuThu.LoaiPhieuthu = Convert.ToByte(0);
            objPhieuThu.NgayThuchien = globalVariables.SysDate;
            objPhieuThu.SoTien = TONG_TIEN;
            objPhieuThu.SotienGoc = TONG_TIEN;
            objPhieuThu.NguoiNop = globalVariables.UserName;
            objPhieuThu.TaikhoanCo = "";
            objPhieuThu.TaikhoanNo = "";
            objPhieuThu.LydoNop = "Thu tiền bệnh nhân";
            return objPhieuThu;
        }
        
        private void cmdindonthuoc_Click(object sender, EventArgs e)
        {
            try
            {
                int presId = Utility.Int32Dbnull(grdChitiet.GetValue("Id_phieu"));
                PrintPres(presId, "");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdxoabenhnhan_Click(object sender, EventArgs e)
        {
            if (!grdChitiet.GetDataRows().Any() && Utility.Int32Dbnull(txtPatient_ID.Text) > 0 && !string.IsNullOrEmpty(txtMaLankham.Text))
            {
                //KcbLuotkham.Delete(Utility.sDbnull(txtMaLankham.Text)); 
                //grdList.CurrentRow.Delete();
                //KcbDanhsachBenhnhan.Delete(Utility.Int32Dbnull(Utility.Int32Dbnull(txtPatient_ID.Text)));
            }
        }

        private void mnuxoabenhnhan_Opening(object sender, CancelEventArgs e)
        {

        }

        private void grdThongTinDaThanhToan_UpdatingCell(object sender, UpdatingCellEventArgs e)
        {
            if(e.Column.Key == "SLUONG_TRALAI")
            {
                decimal sluongtralai = Utility.DecimaltoDbnull(e.Value);
                decimal thanhtien = Utility.DecimaltoDbnull(sluongtralai) * (Utility.DecimaltoDbnull(grdThongTinDaThanhToan.GetValue("don_gia")) + Utility.DecimaltoDbnull(grdThongTinDaThanhToan.GetValue("phu_thu")));

                grdThongTinDaThanhToan.CurrentRow.BeginEdit();
                grdThongTinDaThanhToan.CurrentRow.Cells["TT_TRALAI"].Value = thanhtien;
                grdThongTinDaThanhToan.CurrentRow.BeginEdit();
                TinhTienTraLai();
            }
        }
        public static bool KiemTraDaTraLai(int presId)
        {

            SqlQuery sqlQuery = new Select().From<KcbDonthuocChitiet>()
                .Where(KcbDonthuocChitiet.Columns.IdDonthuoc).IsEqualTo(presId)
                .And(KcbDonthuocChitiet.Columns.SluongTralai).IsGreaterThan(0);

            if (sqlQuery.GetRecordCount() > 0)
            {
                Utility.ShowMsg("Đơn thuốc đã có dữ liệu trả lại, không thể trả lại nhiều lần\n Mời bạn xem lại",
                    "Thông báo", MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private KcbLuotkham CreatePatientExam()
        {
            objLuotkham = new Select().From(KcbLuotkham.Schema)
                .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(txtMaLankham.Text)
                .And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int32Dbnull(txtPatient_ID.Text)).ExecuteSingle<KcbLuotkham>();
            return objLuotkham;
        }

        private void cmdTraLaiTien_Click(object sender, EventArgs e)
        {
            try
            {
                KiemTraDaTraLai(id_donthuoc);
                bool isTralai = false;
                foreach (GridEXRow exRow in grdThongTinDaThanhToan.GetDataRows())
                {
                    if (Utility.DoubletoDbnull(exRow.Cells["SLUONG_TRALAI"].Value) > 0) isTralai = true;
                }
                if (isTralai == false)
                {
                    Utility.ShowMsg(
                        "Bạn chưa nhập số lượng thuốc trả lại\n Mời bạn xem lại",
                        "Thông báo", MessageBoxIcon.Warning);
                    return;
                }
                if (!grdThongTinDaThanhToan.GetCheckedRows().Any())
                {
                    Utility.ShowMsg( "Bạn chưa chọn thuốc thuốc trả lại\n Mời bạn xem lại",
                      "Thông báo", MessageBoxIcon.Warning);
                    return;
                }
                foreach (GridEXRow row in grdThongTinDaThanhToan.GetCheckedRows())
                {
                    int iddonthuocchitiet = Utility.Int32Dbnull(row.Cells["id_phieu_chitiet"].Value);
                    double soluongTralai = Utility.DoubletoDbnull(row.Cells["SLUONG_TRALAI"].Value);
                    double soluong = Utility.DoubletoDbnull(row.Cells["so_luong"].Value);
                    if (soluongTralai > soluong)
                    {
                        Utility.ShowMsg(
                            "Bạn không thể trả số lượng thuốc lớn hơn số lượng thuốc đã phát, Vui lòng kiểm tra lại");
                        return;
                    }
                    int record = new Update(KcbDonthuocChitiet.Schema)
                        .Set(KcbDonthuocChitiet.Columns.SluongTralai).EqualTo(soluongTralai)
                        .Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc)
                        .IsEqualTo(iddonthuocchitiet)
                        .Execute();
                    if (record < 0)
                    {
                        Utility.ShowMsg("Bản ghi đã bị thay đổi\n Mời bạn lấy lại dữ liệu", "Thông báo");
                        return;
                    }
                }
                if (Utility.AcceptQuestion("Bạn có chắc chắn muốn trả lại tiền các thuốc đang được chọn cho Bệnh nhân hay không?", "Thông báo", true))
                {
                    if (objLuotkham == null)
                    {
                        objLuotkham = CreatePatientExam();
                    }
                    KcbThanhtoan objPayment = TaophieuThanhtoanHuy();
                    string[] query = (from p in grdThongTinDaThanhToan.GetCheckedRows()
                                      select Utility.sDbnull(p.Cells["ten_chitietdichvu"].Value, "")).ToArray();
                    string noidung = string.Join(";", query);
                    var chondanhmucdungchung = new frm_Chondanhmucdungchung("LYDOTRATIEN", "TRẢ TIỀN LẠI CHO BỆNH NHÂN", "Chọn lý do trả trước khi thực hiện", "Lý do trả tiền");
                    chondanhmucdungchung.ShowDialog();
                    if (chondanhmucdungchung.m_blnCancel) return;
                    ActionResult actionResult = _quaythuoc.TralaiThuoc(objPayment, objLuotkham, ListintIdChitiet(), TaodulieuthanhtoanchitietHuy(), chondanhmucdungchung.ma, noidung, chondanhmucdungchung.ten, Utility.DecimaltoDbnull(txttongtientralai.Text));
                    switch (actionResult)
                    {
                        case ActionResult.Success:
                            LaydanhsachLichsuthanhtoan_phieuchi();
                            //row.IsChecked = false;
                            break;
                        case ActionResult.DataChanged:
                            Utility.ShowMsg("Dữ liệu thanh toán đã bị thay đổi. Bạn không thể trả lại tiền!", "Thông báo");
                            break;
                        case ActionResult.AssignIsConfirmed:
                            Utility.ShowMsg("Đã có dịch vụ được thực hiện rồi. Bạn không thể trả lại tiền !", "Thông báo");
                            break;
                        case ActionResult.Exception:
                            Utility.ShowMsg("Lỗi trong quá trình trả thuốc !", "Thông báo");
                            break;
                        case ActionResult.PresIsConfirmed:
                            Utility.ShowMsg("Đã có thuốc chưa được cấp phát. Bạn không thể trả lại tiền !", "Thông báo");
                            break;
                        case ActionResult.Error:
                            Utility.ShowMsg("Lỗi trong quá trình cập nhập thông tin", "Thông báo");
                            break;
                    }
                }
            }
            catch
                (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void LaydanhsachLichsuthanhtoan_phieuchi()
        {
            try
            {
                m_dtPayment = null;
                m_dtPhieuChi = null;
                m_dtPayment = _THANHTOAN.LaythongtinCacLanthanhtoan(Utility.sDbnull(objLuotkham.MaLuotkham, ""), Utility.Int32Dbnull(txtPatient_ID.Text, -1), 4, 0, 0,
                        globalVariables.MA_KHOA_THIEN);
                m_dtPhieuChi = _THANHTOAN.LaythongtinCacLanthanhtoan(Utility.sDbnull(objLuotkham.MaLuotkham, ""), Utility.Int32Dbnull(txtPatient_ID.Text, -1), 4, 0, 1,
                        globalVariables.MA_KHOA_THIEN);
                Utility.SetDataSourceForDataGridEx(grdPayment, m_dtPayment, false, true, "1=1", "");
                Utility.SetDataSourceForDataGridEx(grdPhieuChi, m_dtPhieuChi, false, true, "1=1", "");
                if (m_dtPayment.Rows.Count <= 0)
                {
                    txtsotiendathu.Text = "0";
                    txtDachietkhau.Text = "0";
                }
                else
                {
                    txtDachietkhau.Text = m_dtPayment.Compute("SUM(tongtien_chietkhau)", "1=1").ToString();
                    txtsotiendathu.Text = (Utility.DecimaltoDbnull(m_dtPayment.Compute("SUM(TT_BN)", "1=1"), 0) - Utility.DecimaltoDbnull(txtDachietkhau.Text, 0)).ToString();
                }
            }
            catch (Exception exception)
            {
                Utility.CatchException("Lỗi khi lấy thông tin lịch sử thanh toán của bệnh nhân", exception);
            }
        }

        private List<Int64> ListintIdChitiet()
        {
            List<Int64> lstItems = new List<Int64>();
            foreach (GridEXRow row in grdThongTinDaThanhToan.GetCheckedRows())
            {
                if (Utility.DecimaltoDbnull(row.Cells["SLUONG_TRALAI"].Value, 0) > 0) 
                    lstItems.Add(Utility.Int64Dbnull(row.Cells[KcbThanhtoanChitiet.Columns.IdChitiet].Value, -1));
            }
            return lstItems;
        }

        private   List<KcbThanhtoanChitiet> TaodulieuthanhtoanchitietHuy()
        {
            List<KcbThanhtoanChitiet> lstItems = new List<KcbThanhtoanChitiet>();
            foreach (GridEXRow row in grdThongTinDaThanhToan.GetCheckedRows())
            {
                if (Utility.DecimaltoDbnull(row.Cells["sluong_tralai"].Value, 0) > 0)
                {
                    KcbThanhtoanChitiet newItem = new KcbThanhtoanChitiet();
                    newItem.IdThanhtoan = -1;
                    newItem.IdChitiet = -1;
                    newItem.TinhChiphi = Utility.ByteDbnull(row.Cells[KcbThanhtoanChitiet.Columns.TinhChiphi].Value, 1);
                    if (objLuotkham.PtramBhyt != null) newItem.PtramBhyt = objLuotkham.PtramBhyt.Value;
                    if (objLuotkham.PtramBhytGoc != null) newItem.PtramBhytGoc = objLuotkham.PtramBhytGoc.Value;
                    newItem.SoLuong = Utility.DecimaltoDbnull(row.Cells["sluong_tralai"].Value, 0);
                    newItem.BnhanChitra = 0m;
                    newItem.BhytChitra = 0m;
                    newItem.DonGia = Utility.DecimaltoDbnull(row.Cells[KcbThanhtoanChitiet.Columns.DonGia].Value, 0);
                    newItem.TyleTt = Utility.DecimaltoDbnull(row.Cells[KcbThanhtoanChitiet.Columns.TyleTt].Value, 0);
                    newItem.PhuThu = Utility.DecimaltoDbnull(row.Cells[KcbThanhtoanChitiet.Columns.PhuThu].Value, 0);
                    newItem.TienChietkhau = 0m;
                    newItem.TileChietkhau = 0m;
                    newItem.TrongGoi = Utility.ByteDbnull(row.Cells["trong_goi"].Value, 0);
                    newItem.TuTuc = Utility.ByteDbnull(row.Cells[KcbThanhtoanChitiet.Columns.TuTuc].Value, 0);
                    newItem.IdPhieu = Utility.Int32Dbnull(row.Cells["id_phieu"].Value);
                    newItem.IdKham = Utility.Int32Dbnull(row.Cells["Id_Kham"].Value);
                    newItem.IdPhieuChitiet = Utility.Int32Dbnull(row.Cells["Id_Phieu_Chitiet"].Value, -1);
                    newItem.IdDichvu = Utility.Int16Dbnull(row.Cells["Id_dichvu"].Value, -1);
                    newItem.IdChitietdichvu = Utility.Int16Dbnull(row.Cells["Id_Chitietdichvu"].Value, -1);
                    newItem.TenChitietdichvu = Utility.sDbnull(row.Cells["Ten_Chitietdichvu"].Value, "Không xác định").Trim();
                    newItem.TenBhyt = Utility.sDbnull(row.Cells["ten_bhyt"].Value, "Không xác định").Trim();
                    newItem.DonviTinh = Utility.chuanhoachuoi(Utility.sDbnull(row.Cells["Ten_donvitinh"].Value, "Lượt"));
                    newItem.SttIn = Utility.Int16Dbnull(row.Cells["stt_in"].Value, 0);
                    newItem.IdKhoakcb = Utility.Int16Dbnull(row.Cells["id_khoakcb"].Value, -1);
                    newItem.IdPhongkham = Utility.Int16Dbnull(row.Cells["id_phongkham"].Value, -1);
                    newItem.IdBacsiChidinh = Utility.Int16Dbnull(row.Cells[KcbThanhtoanChitiet.Columns.IdBacsiChidinh].Value, -1);
                    newItem.IdLoaithanhtoan = Utility.ByteDbnull(row.Cells["Id_Loaithanhtoan"].Value, -1);
                    newItem.IdLichsuDoituongKcb = Utility.Int64Dbnull(row.Cells[KcbThanhtoanChitiet.Columns.IdLichsuDoituongKcb].Value, -1);
                    newItem.MatheBhyt = Utility.sDbnull(row.Cells[KcbThanhtoanChitiet.Columns.MatheBhyt].Value, -1);
                    newItem.TenLoaithanhtoan = THU_VIEN_CHUNG.MaKieuThanhToan(Utility.Int32Dbnull(row.Cells["Id_Loaithanhtoan"].Value, -1));
                    newItem.MaDoituongKcb = objLuotkham.MaDoituongKcb;
                    newItem.KieuChietkhau = "%";
                    newItem.IdThanhtoanhuy = -1;
                    newItem.TrangthaiHuy = 1;
                    newItem.TrangthaiBhyt = 0;
                    newItem.TrangthaiChuyen = 0;
                    newItem.NoiTru = 0;
                    newItem.NguonGoc = (byte)0;
                    newItem.NgayTao = globalVariables.SysDate;
                    newItem.NguoiTao = globalVariables.UserName;
                    lstItems.Add(newItem);
                }
            }
            return lstItems;
        }
        private KcbThanhtoan TaophieuThanhtoanHuy()
        {

            KcbThanhtoan objPayment = new KcbThanhtoan();
            objPayment.MaLuotkham = Utility.sDbnull(txtMaLankham.Text, "");
            objPayment.IdBenhnhan = Utility.Int32Dbnull(txtPatient_ID.Text, -1);
            objPayment.MaDoituongKcb = Utility.sDbnull(objLuotkham.MaDoituongKcb, "");
            objPayment.IdDoituongKcb = Utility.Int16Dbnull(objLuotkham.IdDoituongKcb, "");
            objPayment.IdLoaidoituongKcb = Utility.Int16Dbnull(objLuotkham.IdLoaidoituongKcb, "");
            objPayment.NgayTao = globalVariables.SysDate;
            objPayment.NguoiTao = globalVariables.UserName;
            objPayment.KieuThanhtoan = (byte) KieuThanhToan.QuayThuoc; //0=Thanh toán ngoại trú ;1= thanh toán nội trú ;2= thanh toán bỏ viện; 4: quầy thuốc
            objPayment.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
            objPayment.NoiTru = 0;
            objPayment.TrangthaiIn = 0;
            objPayment.MaPttt = "TM";
            objPayment.KieuChietkhau = "T";
            objPayment.PtramBhyt = 0;
            objPayment.NgayIn = null;
            objPayment.NguoiIn = string.Empty;
            objPayment.NgayTonghop = null;
            objPayment.NguoiTonghop = string.Empty;
            objPayment.NgayChot = null;
            objPayment.TrangthaiChot = 0;
            objPayment.MaThanhtoan = THU_VIEN_CHUNG.TaoMathanhtoan(globalVariables.SysDate);
            objPayment.NgayThanhtoan = globalVariables.SysDate;
            objPayment.IdNhanvienThanhtoan = globalVariables.gv_intIDNhanvien;
            objPayment.IpMaytao = globalVariables.gv_strIPAddress;
            objPayment.TenMaytao = globalVariables.gv_strComputerName;
            return objPayment;
        }

        private void cboStock_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            globalVariables.KHOKEDON = Utility.Int32Dbnull(cboStock.SelectedValue, -1);
            TimKiemBenhNhan();
            PropertyLib._ThamKhamProperties.IDKho = globalVariables.KHOKEDON;
            PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);

        }

        private void cmdSearch_Click_1(object sender, EventArgs e)
        {

        }

        private void raddathanhtoan_CheckedChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded)  return;
            TimKiemBenhNhan();
        }

        private void radTatca_CheckedChanged(object sender, EventArgs e)
        {

            if (!m_blnHasloaded) return;
            TimKiemBenhNhan();
        }

        private void radTaiQuay_CheckedChanged(object sender, EventArgs e)
        {

            if (!m_blnHasloaded) return;
            TimKiemBenhNhan();
        }

        private void radPhongkham_CheckedChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            TimKiemBenhNhan();
        }

        private void radalltt_CheckedChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            TimKiemBenhNhan();
        }

        private void radchuathanhtoan_CheckedChanged(object sender, EventArgs e)
        {
            if (!m_blnHasloaded) return;
            TimKiemBenhNhan();
        }

        private void cmdthemdon_Click(object sender, EventArgs e)
        {
            try
            {

                objLuotkham = CreatePatientExam();
                if (objLuotkham != null)

                {
                    frm_kedonthuoctaiquay frm = new frm_kedonthuoctaiquay();
                    frm.m_enAct = action.Add;
                    frm.m_dtPatients = m_dtSearchdata;
                    frm._OnPayment += new frm_kedonthuoctaiquay.OnPayment(frm__OnPayment);
                    frm.objBenhnhan = objBenhnhan = KcbDanhsachBenhnhan.FetchByID(Utility.Int32Dbnull(grdList.GetValue(KcbDanhsachBenhnhan.Columns.IdBenhnhan)));
                    frm._objLuotkham = CreatePatientExam();
                    frm.id_kham = -1;
                    frm.txtPres_ID.Text = "-1";
                    frm.Noi_tru = 0;
                    frm.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
                    frm.ShowDialog();
                    if (!frm.m_blnCancel)
                    {
                        Utility.GotoNewRowJanus(grdList, KcbDanhsachBenhnhan.Columns.IdBenhnhan, Utility.sDbnull(frm.objBenhnhan.IdBenhnhan));
                        GetData();
                        cmdThanhToan.Focus();
                        ModifyPresCommand();
                    }
                }

            }
            catch (Exception exception)
            {

                Utility.ShowMsg(exception.Message);

            }
          
        }
    }
}