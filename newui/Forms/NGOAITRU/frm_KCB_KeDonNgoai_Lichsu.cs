using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Input;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using KeyEventArgs = System.Windows.Forms.KeyEventArgs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
    public partial class frm_KCB_KeDonNgoai_Lichsu : Form
    {
        public KcbLuotkham ObjKcbLuotkham;
        public DataTable dtDonthuocngoai = new DataTable();
        public action _Action = action.Update;
        public bool m_blnCancel = true;
        public frm_KCB_KeDonNgoai_Lichsu()
        {
            InitializeComponent(); 
            Utility.SetVisualStyle(this);
            txtCachDung._OnShowData += txtCachDung__OnShowData;
        }
        private void txtCachDung__OnShowData()
        {
            var _DMUC_DCHUNG = new DMUC_DCHUNG(txtCachDung.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txtCachDung.myCode;
                txtCachDung.Init();
                txtCachDung.SetCode(oldCode);
                txtCachDung.Focus();
            }
        }
        private void Initdungchung()
        {
            DataRow [] dRows = globalVariables.gv_dtDanhMucThuoc.Select("ma_loaithuoc = 'THUOCNGOAI'");
            if (dRows.Any())
            {
                txtthuoc.Init(dRows.CopyToDataTable(), new List<string>() { DmucThuoc.Columns.IdThuoc, DmucThuoc.Columns.MaThuoc, DmucThuoc.Columns.TenThuoc });
                txtCachDung.Init();
                txthamluong.Init();
                txthoatchat.Init();
                txtdonvitinh.Init();
                txtid.Text = "-1"; 
            }
            else
            {
                txtthuoc.Init(globalVariables.gv_dtDanhMucThuoc, new List<string>() { DmucThuoc.Columns.IdThuoc, DmucThuoc.Columns.MaThuoc, DmucThuoc.Columns.TenThuoc });
                txtCachDung.Init();
                txthamluong.Init();
                txthoatchat.Init();
                txtdonvitinh.Init();
                txtid.Text = "-1"; 
            }
          
        }

        private void LoadData()
        {
            dtDonthuocngoai =
              new Select().From(KcbDonthuocNgoai.Schema)
                  .Where(KcbDonthuocNgoai.Columns.IdBenhhan)
                  .IsEqualTo(ObjKcbLuotkham.IdBenhnhan)
                  .And(KcbDonthuocNgoai.Columns.MaLuotkham)
                  .IsEqualTo(ObjKcbLuotkham.MaLuotkham)
                  .ExecuteJoinedDataSet()
                  .Tables[0];
            Utility.SetDataSourceForDataGridEx_Basic(grdPresDetail, dtDonthuocngoai, true, true, "", ""); 
        }
        private void frm_KCB_KeDonNgoai_Lichsu_Load(object sender, EventArgs e)
        {
            try
            {
                Initdungchung(); 
                LoadData();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        
          
        }

        private bool IsvalidData()
        {
            if (string.IsNullOrEmpty(txtthuoc.Text))
            {
                Utility.ShowMsg("Tên thuốc không được để trống", "Cảnh báo", MessageBoxIcon.Warning);
                txtthuoc.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtSoLuong.Text))
            {
                Utility.ShowMsg("Số lượng không được để trống", "Cảnh báo", MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtCachDung.Text))
            {
                Utility.ShowMsg("Cách dùng không được để trống", "Cảnh báo", MessageBoxIcon.Warning);
                txtCachDung.Focus();
                return false;
            }
            foreach (GridEXRow  row in grdPresDetail.GetDataRows())
            {
                if (Utility.sDbnull(row.Cells[KcbDonthuocNgoai.Columns.TenThuoc].Value) == txtthuoc.Text.Trim())
                {
                    if (!Utility.AcceptQuestion(
                            string.Format("Đã tồn tại thuốc {0} trong đơn thuốc ngoài", txtthuoc.Text.Trim()),
                            "Cảnh báo", true))
                    {
                        txtthuoc.Focus();
                        return false;
                    }
                }
            }
            return true;
        }

        private List<KcbDonthuocNgoai> TaomoiDonThuocNgoai()
        {
            var list = new List<KcbDonthuocNgoai>();
            foreach (GridEXRow dRow in grdPresDetail.GetDataRows())
            {
                KcbDonthuocNgoai objDonthuocNgoai = new KcbDonthuocNgoai();
                objDonthuocNgoai.Id = Utility.Int32Dbnull(dRow.Cells[KcbDonthuocNgoai.Columns.Id].Value, -1);
                objDonthuocNgoai.IdBenhhan = Utility.Int32Dbnull(ObjKcbLuotkham.IdBenhnhan, -1);
                objDonthuocNgoai.MaLuotkham = Utility.sDbnull(ObjKcbLuotkham.MaLuotkham, -1);
                objDonthuocNgoai.TenThuoc = Utility.sDbnull(dRow.Cells[KcbDonthuocNgoai.Columns.TenThuoc].Value, -1);
                objDonthuocNgoai.HoatChat = Utility.sDbnull(dRow.Cells[KcbDonthuocNgoai.Columns.HoatChat].Value, -1);
                objDonthuocNgoai.HamLuong = Utility.sDbnull(dRow.Cells[KcbDonthuocNgoai.Columns.HamLuong].Value, -1);
                objDonthuocNgoai.SoLuong = Utility.DecimaltoDbnull(dRow.Cells[KcbDonthuocNgoai.Columns.SoLuong].Value, -1);
                objDonthuocNgoai.DonviTinh = Utility.sDbnull(dRow.Cells[KcbDonthuocNgoai.Columns.DonviTinh].Value, -1);
                objDonthuocNgoai.SoluongDung = Utility.sDbnull(dRow.Cells[KcbDonthuocNgoai.Columns.SoluongDung].Value, -1);
                objDonthuocNgoai.SolanDung = Utility.sDbnull(dRow.Cells[KcbDonthuocNgoai.Columns.SolanDung].Value, -1);
                objDonthuocNgoai.CachDung = Utility.sDbnull(dRow.Cells[KcbDonthuocNgoai.Columns.CachDung].Value, -1);
                objDonthuocNgoai.ChiDan = Utility.sDbnull(dRow.Cells[KcbDonthuocNgoai.Columns.ChiDan].Value, -1);
                objDonthuocNgoai.SttIn = Utility.Int16Dbnull(dRow.Cells[KcbDonthuocNgoai.Columns.SttIn].Value, -1);
                list.Add(objDonthuocNgoai);
            }
            return list; 
        }
        private int GetMaxSTT(DataTable dataTable)
        {
            try
            {
                return
                    (Utility.Int32Dbnull(
                        dataTable.AsEnumerable().Max(c => c.Field<short>(KcbDonthuocNgoai.Columns.SttIn)), 0) + 1);
            }
            catch (Exception)
            {
                return 1;
            }
        }

        private void AddDetail()
        {
            if (Utility.Int32Dbnull(txtid.Text, -1) > 0)
            {
                DataRow[] drRow = dtDonthuocngoai.Select(KcbDonthuocNgoai.Columns.Id + "=" + Utility.Int32Dbnull(txtid.Text, -1));
                if (drRow.Length > 0)
                {
                    drRow[0]["id"] = txtid.Text;
                    drRow[0]["id_benhhan"] = ObjKcbLuotkham.IdBenhnhan;
                    drRow[0]["ma_luotkham"] = ObjKcbLuotkham.MaLuotkham;
                    drRow[0]["ten_thuoc"] = txtthuoc.Text;
                    drRow[0]["hoat_chat"] = txthoatchat.Text;
                    drRow[0]["ham_luong"] = txthamluong.Text;
                    drRow[0]["so_luong"] = txtSoLuong.Text;
                    drRow[0]["donvi_tinh"] = txtdonvitinh.Text;
                    drRow[0]["soluong_dung"] = txtsoluongdung.Text;
                    drRow[0]["solan_dung"] = txtSolan.Text;
                    drRow[0]["cach_dung"] = txtCachDung.Text; 
                    drRow[0]["chi_dan"] = txtChiDanDungThuoc.Text;
                    drRow[0]["stt_in"] = GetMaxSTT(dtDonthuocngoai);
                }
            }
            else
            {
                DataRow drRow = dtDonthuocngoai.NewRow();
                drRow["id"] = -1;
                drRow["id_benhhan"] = ObjKcbLuotkham.IdBenhnhan;
                drRow["ma_luotkham"] = ObjKcbLuotkham.MaLuotkham;
                drRow["ten_thuoc"] = txtthuoc.Text;
                drRow["hoat_chat"] = txthoatchat.Text;
                drRow["ham_luong"] = txthamluong.Text;
                drRow["so_luong"] = txtSoLuong.Text;
                drRow["donvi_tinh"] = txtdonvitinh.Text;
                drRow["soluong_dung"] = txtsoluongdung.Text;
                drRow["solan_dung"] = txtSolan.Text;
                drRow["cach_dung"] = txtCachDung.Text;
                drRow["chi_dan"] = txtChiDanDungThuoc.Text;
                drRow["stt_in"] = GetMaxSTT(dtDonthuocngoai);
                dtDonthuocngoai.Rows.Add(drRow);
            }
            dtDonthuocngoai.AcceptChanges();
               
        }
        private void cmdAddDetail_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsvalidData()) return;
                 AddDetail();
                      
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message, "Cảnh báo", MessageBoxIcon.Error); 
            }
        }

        private void cmdSavePres_Click(object sender, EventArgs e)
        {
            try
            {
                string eMessa = "";
                ActionResult actionResult = new KCB_KEDONTHUOC().ThemDonThuocNgoai(TaomoiDonThuocNgoai(), ref eMessa);
                switch (actionResult)
                {
                    case ActionResult.Success: 
                        LoadData();
                        m_blnCancel = false; 
                        dtDonthuocngoai.AcceptChanges();
                        Close();
                        break;
                    case ActionResult.Error:
                        Utility.ShowMsg(eMessa, "Cảnh báo", MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
          
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frm_KCB_KeDonNgoai_Lichsu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) SendKeys.Send("{TAB}"); 
            if(e.Control && e.KeyCode == Keys.A) 
                cmdAddDetail.PerformClick();
            if (e.Control && e.KeyCode == Keys.S)
                cmdSavePres.PerformClick();
            if (e.KeyCode == Keys.F3)
            {
                txtthuoc.Focus(); 
                txtthuoc.SelectAll();
            } 
            if(e.KeyCode == Keys.Escape) 
                cmdExit.PerformClick();
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            try
            { 
                if(Utility.isValidGrid(grdPresDetail)) return;
                foreach (GridEXRow  row in grdPresDetail.GetCheckedRows())
                {
                    row.BeginEdit(); 
                    row.Delete();
                    row.EndEdit();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        //private void chkdanhmuc_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkdanhmuc.Checked)
        //    {
        //        txtthuoc.Init(globalVariables.gv_dtDanhMucThuoc, new List<string>() { DmucThuoc.Columns.IdThuoc, DmucThuoc.Columns.TenThuoc, DmucThuoc.Columns.TenThuoc });
        //    }
        //    else
        //    {
        //        txtthuoc.Init();
        //    }
            
        //}

        private void txtthuoc__OnEnterMe()
        {
            if (Utility.Int32Dbnull(txtthuoc.MyID, -1) > 0)
            {
                DmucThuoc obj = DmucThuoc.FetchByID(Utility.Int32Dbnull(txtthuoc.MyID, -1));
                if (obj != null)
                {
                    txthoatchat.Text = Utility.sDbnull(obj.HoatChat,"");
                    txthamluong.Text = Utility.sDbnull(obj.HamLuong, "");
                    txtdonvitinh.SetCode(Utility.sDbnull(obj.MaDonvitinh, ""));
                }
            }
        }

        private void grdPresDetail_CellUpdated(object sender, ColumnActionEventArgs e)
        {
           
        }

        private void grdPresDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
        {
            if (e.Column.Key == "so_luong")
            {
                decimal num3 = Utility.DecimaltoDbnull(e.Value, 0);
                decimal num2 = Utility.DecimaltoDbnull(e.InitialValue, 0);
                if (num3 <= 0)
                {
                    Utility.ShowMsg(
                        "Nhập số lượng =0 hoặc để trống tương đương với việc xóa chi tiết thuốc. Bạn nên nháy chuột phải và chọn Xóa để thực hiện điều này");
                    e.Value = num2;
                    e.Cancel = true;
                    grdPresDetail.Invalidate();
                    return;
                }
                grdPresDetail.UpdateData();
            }
        }
        private void ChiDanThuoc()
        {
            string containGuide = GetContainGuide();
            txtChiDanDungThuoc.Text = containGuide;
        }
        private void txtCachDung_TextChanged(object sender, EventArgs e)
        {
            ChiDanThuoc(); 
        }
        private string GetContainGuide()
        {
            try
            {
                string yourString = "";
                //   yourString = yourString + this.txtCachDung.Text + " ";
                if (!string.IsNullOrEmpty(txtsoluongdung.Text))
                {
                    yourString = "Mỗi ngày dùng " + txtsoluongdung.Text.Trim() + " " + txtdonvitinh.Text;
                }
                if (!string.IsNullOrEmpty(txtSolan.Text))
                {
                    string str3 = yourString;
                    yourString = yourString + " chia làm  " + txtSolan.Text + " lần";
                }
                yourString = yourString + " " + txtCachDung.Text;
                //if (!string.IsNullOrEmpty(this.txtChiDanThem.Text))
                //{
                //    yourString = yourString + ". " + this.txtChiDanThem.Text;
                //}
                return Utility.ReplaceString(yourString);
            }
            catch (Exception exception)
            {
                return exception.ToString();
            }
        }

        private void txtCachDung__OnSelectionChanged()
        {
            ChiDanThuoc();
        }

        private void cmdPrintPres_Click(object sender, EventArgs e)
        {

        }
    }
}
