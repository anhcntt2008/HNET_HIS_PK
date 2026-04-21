using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Transactions;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VMS.HIS.GoiKham
{
    public partial class frm_AddUpdateGoiKham : Form
    {
        public action CS_Action = action.Insert;
        public DataTable DtDichVuDaChon;
        public DataTable DtGoiKham;
        public int IdGoiDVu;
        private GoiKhamService _goiKhamService;
        private DataSet _dsDanhMucDichVu;
        private string _rowFilter = "1=1";
        private GridEX _currentGrid;
        private bool _isSaved;
        public bool BCancel;
        public frm_AddUpdateGoiKham()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            _goiKhamService = new GoiKhamService();
            txtTienGoi.LostFocus += txtTienGoi_LostFocus;
            txtMienGiam.LostFocus += txtMienGiam_LostFocus;
            txtGiamtruBHYT.LostFocus += txtGiamtruBHYT_LostFocus;
            dtpHieuLucTuNgay.Value = globalVariables.SysDate;
            dtpHieuLucDenNgay.Value = globalVariables.SysDate.AddYears(5);
            CauHinh();
        }

        private void CauHinh()
        {
            if (PropertyLib._ThamKhamProperties != null)
            {
                chkChiDinhNhanh.Checked = PropertyLib._ThamKhamProperties.Chidinhnhanh;
            }
        }
        private void frm_AddUpdateGoiKham_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    btnThoat.PerformClick();
                    break;
            }
        }

        private void frm_AddUpdateGoiKham_Load(object sender, EventArgs e)
        {
            try
            {
                txtMaGoi.Focus();
                this.Text = CS_Action == action.Insert ? "Thêm Mới Gói Khám" : "Chỉnh sửa Gói Khám";
       

                _dsDanhMucDichVu = _goiKhamService.LayDanhMucDichVu();


                Utility.SetDataSourceForDataGridEx_Basic(grdKham, _dsDanhMucDichVu.Tables[0], true,true,"","");
                Utility.SetDataSourceForDataGridEx_Basic(grdCLS, _dsDanhMucDichVu.Tables[1], true, true, "", "");
                Utility.SetDataSourceForDataGridEx_Basic(grdThuoc, _dsDanhMucDichVu.Tables[2], true, true, "", "");
                Utility.SetDataSourceForDataGridEx_Basic(grdGiuong, _dsDanhMucDichVu.Tables[3], true, true, "", "");
                Utility.SetDataSourceForDataGridEx_Basic(grdVTu, _dsDanhMucDichVu.Tables[4], true, true, "", "");
                AddUnsignedColumn(_dsDanhMucDichVu);
                DtDichVuDaChon = _goiKhamService.LayChiTietGoiKhamTheoIdGoi(IdGoiDVu);
                if (!DtDichVuDaChon.Columns.Contains("IsNew"))
                {
                    DtDichVuDaChon.Columns.Add("IsNew");
                }
                Utility.SetDataSourceForDataGridEx_Basic(grdDichVuDaChon, DtDichVuDaChon, true, true, "", "");
                txtID.Text = "-1";
                if (CS_Action == action.Update)
                {
                    Getdata();
                    TinhThanhTien();
                }
                LoadNhomChiDinh();
                ModifyButtonCommand();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        void txtGiamtruBHYT_LostFocus(object sender, EventArgs e)
        {
            TinhThanhTien();
        }

        void txtMienGiam_LostFocus(object sender, EventArgs e)
        {
            TinhThanhTien();
        }

        void txtTienGoi_LostFocus(object sender, EventArgs e)
        {
            TinhThanhTien();
        }

        private void AddUnsignedColumn(DataSet ds)
        {
            try
            {
                foreach (DataTable table in ds.Tables)
                {
                    if(!table.Columns.Contains("UnsignedServiceDetail_Name"))
                    {
                        table.Columns.Add("UnsignedServiceDetail_Name");
                    }
                    foreach (DataRow row in table.Rows)
                    {
                        row["UnsignedServiceDetail_Name"] =
                            Utility.UnSignedCharacter(Utility.sDbnull(row["ServiceDetail_Name"]));
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void Getdata()
        {
            try
            {
                txtID.Text = Utility.sDbnull(IdGoiDVu);
                var dtGoi = _goiKhamService.LayThongTinGoiKham(IdGoiDVu);
                if (dtGoi != null)
                {
                    
                    txtMaGoi.Text = Utility.sDbnull(dtGoi.Rows[0]["ma_goikham"]);
                    txtTenGoi.Text = Utility.sDbnull(dtGoi.Rows[0]["ten_goikham"]);
                    txtTienGoi.Text = Utility.sDbnull(dtGoi.Rows[0]["tien_goikham"]);
                    txtMienGiam.Text = Utility.sDbnull(dtGoi.Rows[0]["chiet_khau"]);
                    txtGiamtruBHYT.Text = Utility.sDbnull(dtGoi.Rows[0]["giamtru_bhyt"]);
                    if (!string.IsNullOrEmpty(Utility.sDbnull(dtGoi.Rows[0]["hieuluc_tungay"])))
                    {
                        dtpHieuLucTuNgay.Value = Convert.ToDateTime(dtGoi.Rows[0]["hieuluc_denngay"]);
                        chkHieuLucTuNgay.Checked = true;
                    }
                    else
                    {
                        chkHieuLucTuNgay.Checked = false;
                    }

                    if (!string.IsNullOrEmpty(Utility.sDbnull(dtGoi.Rows[0]["hieuluc_denngay"])))
                    {
                        dtpHieuLucDenNgay.Value = Convert.ToDateTime(dtGoi.Rows[0]["hieuluc_denngay"]);
                        chkHieuLucDenNgay.Checked = true;
                    }
                    else
                    {
                        chkHieuLucDenNgay.Checked = false;
                    }
                    chkHieuLuc.Checked = Utility.Int32Dbnull(dtGoi.Rows[0]["hieu_luc"]) == 1;
                }
                else
                {
                    Utility.ShowMsg("Bạn chưa chọn thông tin cần chỉnh sủa", "Thông báo", MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void btnXoaDichVu_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.AcceptQuestion(string.Format("Bạn có chắc chắn muốn xóa {0} dịch vụ khỏi gói không?", grdDichVuDaChon.GetCheckedRows().Count()), "Thông báo", false))
                {
                    foreach (GridEXRow row in grdDichVuDaChon.GetCheckedRows())
                    {
                        var idChiTiet = Utility.Int32Dbnull(row.Cells["id_chitiet"].Value, -1);
                        var str = _goiKhamService.XoaDichVuTrongGoi(idChiTiet);
                        if (str == "OK")
                        {
                            row.Delete();
                            grdDichVuDaChon.UpdateData();
                            grdDichVuDaChon.Refresh();
                            DtDichVuDaChon.AcceptChanges();
                            TinhThanhTien();
                        }
                        else
                        {
                            Utility.ShowMsg(str);
                            return;
                        }
                    }
                    ModifyButtonCommand();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            BCancel = true;
            Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValid()) return;
                _isSaved = true;
                PerformAction();
            }
            catch (Exception ex)
            { 
                Utility.ShowMsg(ex.Message);
            }
         
        }

        private void PerformAction()
        {
            switch (CS_Action)
            {
                case action.Insert:
                    InsertDataGoiKham();
                    var newRow = DtGoiKham.NewRow();
                    newRow["id_goikham"] = IdGoiDVu;
                    UpdateRowDataTable(newRow);
                    DtGoiKham.Rows.Add(newRow);
                    break;
                    
                case action.Update:
                    InsertDataGoiKham();
                    var currentRow = (from row in DtGoiKham.AsEnumerable()
                                      where Utility.Int32Dbnull(IdGoiDVu) == Utility.Int32Dbnull(row["id_goikham"])
                                      select row).FirstOrDefault();
                    if(currentRow != null)
                    {
                        UpdateRowDataTable(currentRow);
                    }
                    break;
            }
            BCancel = false;
            Close();
        }

        private void UpdateRowDataTable(DataRow dr)
        {
            try
            {
                dr["ma_goikham"] = txtMaGoi.Text;
                dr["ten_goikham"] = txtTenGoi.Text;
                dr["tien_goikham"] = Utility.DoubletoDbnull(txtTienGoi.Text);
                dr["chiet_khau"] = Utility.DoubletoDbnull(txtMienGiam.Text);
                dr["GIAMTRU_BHYT"] = Utility.DoubletoDbnull(txtGiamtruBHYT.Text);
                dr["hieuluc_tungay"] = chkHieuLucTuNgay.Checked ? (object) dtpHieuLucTuNgay.Value : DBNull.Value;
                dr["hieuluc_denngay"] = chkHieuLucDenNgay.Checked ? (object)dtpHieuLucDenNgay.Value : DBNull.Value;
                dr["hieu_luc"] = Utility.ByteDbnull(chkHieuLuc.Checked);
                dr["thanh_tien"] = Utility.DecimaltoDbnull(txtThanhTien.Text);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);   
            }
        }

        //private void UpdateDataGoiKham()
        //{
        //    try
        //    {
        //        var option = new TransactionOptions();
        //        option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
        //        option.Timeout = TimeSpan.FromMinutes(55);
        //        using (var scope = new TransactionScope(TransactionScopeOption.Required, option))
        //        {
        //            IdGoiDVu = _goiKhamService.ThemSuaGoiKham(Utility.Int32Dbnull(txtID.Text), txtMaGoi.Text,
        //                                                      txtTenGoi.Text, chkHieuLuc.Checked);
        //            InsertDichVuVaoGoi(IdGoiDVu);
        //            scope.Complete();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Utility.ShowMsg(ex.Message);
        //    }
        //}

        private void InsertDataGoiKham()
        {
            try
            {
                var option = new TransactionOptions();
                option.IsolationLevel = System.Transactions.IsolationLevel.Snapshot;
                option.Timeout = TimeSpan.FromMinutes(55);
                using (var scope = new TransactionScope(TransactionScopeOption.Required, option))
                {
                    DateTime? hieuLucTuNgay;
                    DateTime? hieuLucDenNgay;
                    if(chkHieuLucTuNgay.Checked)
                    {
                        hieuLucTuNgay = dtpHieuLucTuNgay.Value;
                    }
                    else
                    {
                        hieuLucTuNgay = null;
                    }

                    if (chkHieuLucDenNgay.Checked)
                    {
                        hieuLucDenNgay = dtpHieuLucDenNgay.Value;
                    }
                    else
                    {
                        hieuLucDenNgay = null;
                    }

                    IdGoiDVu = _goiKhamService.ThemSuaGoiKham(Utility.Int32Dbnull(txtID.Text), txtMaGoi.Text,
                                                              txtTenGoi.Text, Utility.DecimaltoDbnull(txtTienGoi.Text),
                                                              Utility.DecimaltoDbnull(txtMienGiam.Text),
                                                              Utility.DecimaltoDbnull(txtGiamtruBHYT.Text),
                                                              hieuLucTuNgay,
                                                              hieuLucDenNgay,
                                                              chkHieuLuc.Checked);
                    InsertDichVuVaoGoi(IdGoiDVu);
                    scope.Complete();
                }
                
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void InsertDichVuVaoGoi(int idGoiDVu)
        {
            try
            {
                foreach (GridEXRow row in grdDichVuDaChon.GetDataRows())
                {
                    var isNew = Utility.Int32Dbnull(row.Cells["IsNew"].Value);
                    if (isNew != 1) continue;
                    var serviceId = Utility.Int32Dbnull(row.Cells["id_dichvu"].Value);
                    var serviceDetailId = Utility.Int32Dbnull(row.Cells["id_chitiet_dichvu"].Value);
                    var serviceDetailName = Utility.sDbnull(row.Cells["ten_dichvu"].Value);
                    var loaiDv = Utility.Int16Dbnull(row.Cells["loai_dichvu"].Value);
                    var soLanThucHien = Utility.Int16Dbnull(row.Cells["SO_LUONG"].Value);
                    var idChiTiet = Utility.Int32Dbnull(row.Cells["ID_CHITIET"].Value);
                    decimal  donGia = Utility.DecimaltoDbnull(row.Cells["GIA_DV"].Value);
                    if(idChiTiet <= 0)
                    {
                        idChiTiet = _goiKhamService.ThemChiTietGoiKham(idGoiDVu, serviceId, serviceDetailId, serviceDetailName, soLanThucHien, loaiDv, donGia);
                    }
                    else
                    {
                        _goiKhamService.SuaChiTietGoiKham(idChiTiet, soLanThucHien);
                    }

                    row.BeginEdit();
                    row.Cells["id_chitiet"].Value = idChiTiet;
                    row.EndEdit();
                }
                grdDichVuDaChon.UpdateData();
                grdDichVuDaChon.Refresh();
                DtDichVuDaChon.AcceptChanges();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private bool IsValid()
        {
            if(string.IsNullOrEmpty(txtMaGoi.Text))
            {
                Utility.ShowMsg("Bạn phải nhập mã gói");
                txtMaGoi.Focus();
                return false;
            }
            if(string.IsNullOrEmpty(txtTenGoi.Text))
            {
                Utility.ShowMsg("Bạn phải nhập tên gói");
                txtTenGoi.Focus();
                return false;
            }
            return true;
        }

        private void grdKham_CellValueChanged(object sender, ColumnActionEventArgs e)
        {
            PerformCellValueChanged(grdKham);
            TinhThanhTien();
        }

        private void grdCLS_CellValueChanged(object sender, ColumnActionEventArgs e)
        {
            PerformCellValueChanged(grdCLS);
            TinhThanhTien();
        }

        private void grdThuoc_CellValueChanged(object sender, ColumnActionEventArgs e)
        {
            PerformCellValueChanged(grdThuoc);
        }

        private void grdGiuong_CellValueChanged(object sender, ColumnActionEventArgs e)
        {
            PerformCellValueChanged(grdGiuong);
        }

        private void grdVTu_CellValueChanged(object sender, ColumnActionEventArgs e)
        {
            PerformCellValueChanged(grdVTu);
        }

        private void PerformCellValueChanged(GridEX grd)
        {
            if(chkChiDinhNhanh.Checked)
            {
                if (grd.CurrentRow.IsChecked)
                {
                    ThemDichVuVaoGoi(grd);
                }
            }
            
        }

        private void ModifyButtonCommand()
        {
            btnLuu.Enabled = grdDichVuDaChon.RowCount > 0;
        }

        private void ThemDichVuVaoGoi(GridEX grd)
        {
            try
            {
                if(!chkChiDinhNhanh.Checked)
                {
                    foreach (GridEXRow row in grd.GetCheckedRows())
                    {
                        ThemDongVaoLuoi(row);
                    }
                }
                else
                {
                    ThemDongVaoLuoi(grd.CurrentRow);
                }

                
                ModifyButtonCommand();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void ThemDongVaoLuoi(GridEXRow currentRow)
        {
            try
            {
                
                var serviceDetailId = Utility.sDbnull(currentRow.Cells["ServiceDetail_ID"].Value);
                var loaiDv = tabControl.SelectedTab.Key;
                var query = from r in DtDichVuDaChon.AsEnumerable()
                            where Utility.sDbnull(r["id_chitiet_dichvu"]) == serviceDetailId & Utility.sDbnull(r["loai_dichvu"]) == loaiDv
                            select r;
                if (!query.Any())
                {
                    var newRow = DtDichVuDaChon.NewRow();
                    newRow["id_chitiet_dichvu"] = Utility.sDbnull(currentRow.Cells["ServiceDetail_ID"].Value);
                    newRow["id_dichvu"] = Utility.Int32Dbnull(currentRow.Cells["Service_ID"].Value);
                    newRow["ten_dichvu"] = Utility.sDbnull(currentRow.Cells["ServiceDetail_Name"].Value);
                    newRow["loai_dichvu"] = tabControl.SelectedTab.Key;
                    newRow["SO_LUONG"] = 1;
                    newRow["Ten_Loai_DV"] = tabControl.SelectedTab.Text;
                    newRow["Gia_DV"] = Utility.sDbnull(currentRow.Cells["Gia_DV"].Value);
                    newRow["IsNew"] = 1;
                    DtDichVuDaChon.Rows.Add(newRow);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            
        }

        private void TinhThanhTien()
        {
            try
            {
                txtThanhTien.Text = string.Format("{0:#,##0}",
                                                  Utility.DecimaltoDbnull(txtTienGoi.Text) -
                                                  Utility.DecimaltoDbnull(txtMienGiam.Text) -
                                                  Utility.DecimaltoDbnull(txtGiamtruBHYT.Text));
                txtThanhTienThamChieu.Text = string.Format("{0:#,##0}",(from row in grdDichVuDaChon.GetDataRows()
                                              select
                                                  Utility.DecimaltoDbnull(row.Cells["SO_LUONG"].Value)*
                                                  Utility.DecimaltoDbnull(row.Cells["Gia_DV"].Value)).Sum());

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void grdDichVuDaChon_CellUpdated(object sender, ColumnActionEventArgs e)
        {
            if ( e.Column.Key == "SO_LUONG" || e.Column.Key == "Gia_DV")
            {
                TinhThanhTien();
                grdDichVuDaChon.SetValue("IsNew",1);
            }
            
        }

        private void txtFilterName_TextChanged(object sender, EventArgs e)
        {
            Filter((DataTable)_currentGrid.DataSource);
        }

        private void Filter(DataTable dt)
        {
            try
            {
                _rowFilter = "(ServiceDetail_Name like '%" + txtFilterName.Text.ToUpper().Trim() +
                             "%' or UnsignedServiceDetail_Name like '%" + txtFilterName.Text.ToUpper().Trim() + "%' )";
                dt.DefaultView.RowFilter = "1=1";
                dt.DefaultView.RowFilter = _rowFilter;
                dt.AcceptChanges();
                _currentGrid.MoveFirst();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void btnThemDichVu_Click(object sender, EventArgs e)
        {
            ThemDichVuVaoGoi(_currentGrid);
        }

        private void tabControl_SelectedTabChanged(object sender, Janus.Windows.UI.Tab.TabEventArgs e)
        {
            switch (e.Page.Key)
            {
                case "1":
                    _currentGrid = grdKham;
                    break;
                case "2":
                    _currentGrid = grdCLS;
                    break;
                case "3":
                    _currentGrid = grdThuoc;
                    break;
                case "4":
                    _currentGrid = grdGiuong;
                    break;
                case "5":
                    _currentGrid = grdVTu;
                    break;
            }
        }

        private void chkChiDinhNhanh_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                _currentGrid.UnCheckAllRecords();
                PropertyLib._ThamKhamProperties.Chidinhnhanh = chkChiDinhNhanh.Checked;
                PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void grdDichVuDaChon_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if(grdDichVuDaChon.CurrentRow == null || grdDichVuDaChon.CurrentRow.RowType != RowType.Record) return;
                var loaiDv = Utility.Int32Dbnull(grdDichVuDaChon.GetValue("loai_dichvu"));
                tabControl.SelectedTab = tabControl.TabPages[loaiDv - 1];
                Utility.GotoNewRowJanus(_currentGrid,"ServiceDetail_ID",Utility.sDbnull(grdDichVuDaChon.GetValue("id_chitiet_dichvu")));
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void grdDichVuDaChon_RowCheckStateChanged(object sender, RowCheckStateChangeEventArgs e)
        {
            ModifyButtonCommand();
        }

        private void OnlyNumber(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtTienGoi_KeyPress(object sender, KeyPressEventArgs e)
        {
            OnlyNumber(sender, e);
        }

        private void txtMienGiam_KeyPress(object sender, KeyPressEventArgs e)
        {
            OnlyNumber(sender, e);
        }

        private void txtGiamtruBHYT_KeyPress(object sender, KeyPressEventArgs e)
        {
            OnlyNumber(sender, e);
        }

        private void chkHieuLucTuNgay_CheckedChanged(object sender, EventArgs e)
        {
            dtpHieuLucTuNgay.Enabled = chkHieuLucTuNgay.Checked;
        }

        private void chkHieuLucDenNgay_CheckedChanged(object sender, EventArgs e)
        {
            dtpHieuLucDenNgay.Enabled = chkHieuLucDenNgay.Checked;
        }

        private void txtTienGoi_TextChanged(object sender, EventArgs e)
        {
            Utility.FormatCurrencyHIS(txtTienGoi);
        }

        private void txtMienGiam_TextChanged(object sender, EventArgs e)
        {
            Utility.FormatCurrencyHIS(txtMienGiam); 
        }

        private void txtGiamtruBHYT_TextChanged(object sender, EventArgs e)
        {
            Utility.FormatCurrencyHIS(txtGiamtruBHYT);
        }
        private void LoadNhomChiDinh()
        {
            if (globalVariables.gv_dtNhomDichVuCLS.Rows.Count > 0)
            {
                string chuoi = " " + DmucNhomcanlamsang.Columns.NguoiTao + " IN ('ADMIN', '" + globalVariables.UserName + "')";
                DataRow[] dtNhom = globalVariables.gv_dtNhomDichVuCLS.Select(chuoi);
                if (dtNhom.Any())
                {
                    txtnhomchidinh.Init(dtNhom.CopyToDataTable(),
              new List<string>()
                    {
                        DmucNhomcanlamsang.Columns.Id,
                        DmucNhomcanlamsang.Columns.MaNhom,
                        DmucNhomcanlamsang.Columns.TenNhom
                    });
                }

            }
        }
        void txtnhomchidinh__OnEnterMe()
        {
            txtFilterName.Clear();
            //if (chkChiDinhNhanh.Checked)
            AddDetailbySelectedGroup();
        }
        void AddDetailbySelectedGroup()
        {
        }
        private void UncheckItems()
        {
            if (grdCLS.RowCount <= 0) return;
            foreach (GridEXRow _item in grdCLS.GetCheckedRows())
            {
              _item.IsChecked = false;
            }
        }

        private void cmdNhomChidinh_Click(object sender, EventArgs e)
        {
            
        }
    }
}
