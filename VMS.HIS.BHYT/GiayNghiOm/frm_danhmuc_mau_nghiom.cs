using System;
using System.Data;
using System.Windows.Forms;
using VNS.Libs;
using VNS.HIS.DAL;
using SubSonic;
namespace VMS.HIS.BHYT
{
    public partial class frm_danhmuc_mau_nghiom : Form
    {
        private DataTable dtList;
        private DataTable dtCapPhat;
        private SqlQuery queryList;

        public frm_danhmuc_mau_nghiom()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            grdList.DoubleClick += grdList_DoubleClick;
        }

        private void frm_danhmuc_mau_nghiom_Load(object sender, EventArgs e)
        {
            try
            {
                LayDanhSachMauNghiOm();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void LayDanhSachMauNghiOm()
        {
            queryList = new Select("*, " +
                                   "(case when getdate() between nghiom_mau.ngay_batdau and nghiom_mau.ngay_ketthuc then 1 else 0 end) as Expired").
                From(NghiomMau.Schema).OrderDesc(NghiomMau.Columns.NgayBatdau);
            dtList = queryList.ExecuteDataSet().Tables[0];
            //dtList = new Select("*").From(NghiomMau.Schema).OrderDesc(NghiomMau.Columns.NgayHhluc).ExecuteDataSet().Tables[0];
            Utility.SetDataSourceForDataGridEx(grdList,dtList,true,true,"","",true);
        }

        private void cmdNew_Click(object sender, EventArgs e)
        {
            try
            {
                frm_themmoi_mau_nghiom oFrom = new frm_themmoi_mau_nghiom();
                oFrom.dtList = dtList;
                oFrom.ShowDialog();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidData()) return;

                frm_themmoi_mau_nghiom oFrom = new frm_themmoi_mau_nghiom();
                oFrom.txtmau.Text = Utility.sDbnull(grdList.GetValue(NghiomMau.Columns.MauNghiom));
                oFrom.txtKi_Hieu.Text = Utility.sDbnull(grdList.GetValue(NghiomMau.Columns.KiHieu));
                oFrom.dtList = dtList;
                oFrom.ShowDialog();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private bool ValidData()
        {
            if (grdList.CurrentRow == null) return false;

            if (NghiomMau.CreateQuery().WHERE(NghiomMau.Columns.IdMau, 
                Utility.Int32Dbnull(grdList.GetValue(NghiomMau.Columns.IdMau))).AND(NghiomMau.Columns.TrangThai, Comparison.GreaterThan, 0).GetRecordCount() > 0)
            {
                Utility.ShowMsg("Mẫu nghỉ ốm đã được sử dụng. Không được sửa hoặc xóa.");
                return false;
            }

            return true;
        }

        private void frm_danhmuc_mau_nghiom_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Control)
                {
                    switch (e.KeyCode)
                    {
                        case Keys.N:
                            cmdNew.PerformClick();
                            break;
                        case Keys.E:
                            cmdEdit.PerformClick();
                            break;
                        case Keys.D:
                            cmdDelete.PerformClick();
                            break;
                    }
                }
                else
                    switch (e.KeyCode)
                    {
                        case Keys.Escape:
                            cmdThoat.PerformClick();
                            break;
                        case Keys.F4:
                            cmdPrint.PerformClick();
                            break;
                        case Keys.F5:
                            LayDanhSachMauNghiOm();
                            break;
                    }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdThoat_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void grdList_DoubleClick(object sender, EventArgs e)
        {
            cmdEdit.PerformClick();
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            if (!ValidData()) return;

            try
            {
                if (Utility.AcceptQuestion(string.Format("Thực hiện xóa mẫu nghỉ ốm {0} với ký hiệu {1}", Utility.sDbnull(grdList.GetValue(NghiomMau.Columns.MauNghiom)), Utility.sDbnull(grdList.GetValue(NghiomMau.Columns.KiHieu))), "THông báo", false))
                {
                    new Delete().From(NghiomMau.Schema).Where(NghiomMau.Columns.MauNghiom).IsEqualTo(Utility.sDbnull(grdList.GetValue(NghiomMau.Columns.MauNghiom))).
                        And(NghiomMau.Columns.KiHieu).IsEqualTo(Utility.sDbnull(grdList.GetValue(NghiomMau.Columns.KiHieu))).
                        Execute();
                    grdList.CurrentRow.Delete();
                    grdList.UpdateData();
                    dtList.AcceptChanges();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void tsmHetHieuLuc_Click(object sender, EventArgs e)
        {
            try
            {
                if(!Utility.AcceptQuestion("Bạn có chắc chắn muốn hủy hiệu lực của bản ghi này không ?", "Xác nhận", true))
                    return;
                int record = new Update(NghiomCapphat.Schema).Set(NghiomCapphat.Columns.TrangThai).EqualTo(2)
                    .Where(NghiomCapphat.Columns.IdCapphat).IsEqualTo(Utility.Int32Dbnull(grdCapPhat.GetValue(NghiomCapphat.Columns.IdCapphat)))
                    .Execute();
                if(record > 0)
                {
                    Utility.ShowMsg("Đã cập nhật thông tin thành công.");
                    grdList_SelectionChanged(sender, new EventArgs());
                }
            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình update thông tin");                
            }
        }

        private void tsmKichHoat_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Utility.AcceptQuestion("Bạn có chắc chắn muốn kích hoạt hiệu lực của bản ghi này không ?", "Xác nhận", true))
                    return;

                int record = new Update(NghiomCapphat.Schema).Set(NghiomCapphat.Columns.TrangThai).EqualTo(1)
                    .Where(NghiomCapphat.Columns.IdCapphat).IsEqualTo(Utility.Int32Dbnull(grdCapPhat.GetValue(NghiomCapphat.Columns.IdCapphat)))
                    .Execute();
                if (record > 0)
                {
                    Utility.ShowMsg("Đã cập nhật thông tin thành công.");
                    grdList_SelectionChanged(sender, new EventArgs());
                }
            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình update thông tin");
                
            }
        }

        private void grdList_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (grdList.CurrentRow == null) return;

                dtCapPhat =
                    new Select(
                        "*, Case when trang_thai = 0  then N'Mới cấp phát' when  trang_thai = 1  then N'Đã kích hoạt' else N'Hết hạn' end  as Trang_Thai_Message," +
                        "(select top 1 su.sFullName from Sys_Users su where su.PK_sUID = ma_nhanvien) as TEN_NVIEN").
                        From(NghiomCapphat.Schema).Where(NghiomCapphat.Columns.IdMau).IsEqualTo(
                            Utility.sDbnull(grdList.GetValue(NghiomCapphat.Columns.IdMau)))
                       .ExecuteDataSet().Tables[0];
                Utility.SetDataSourceForDataGridEx(grdCapPhat, dtCapPhat, true, true, "", "", true);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdAllocate_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdList.CurrentRow == null) return;
                frm_capphat_nghiom oForm = new frm_capphat_nghiom();
                oForm.HDON_MAU_ID = Utility.Int32Dbnull(grdList.GetValue(NghiomMau.Columns.IdMau));
                oForm.dtCapPhat = dtCapPhat;
                oForm.ShowDialog();
                grdList_SelectionChanged(sender, e);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void grdCapPhat_ColumnButtonClick(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            try
            {
                switch (grdCapPhat.CurrentColumn.Key)
                {
                    case "btnEdit":
                        SuaCapPhat();
                        break;
                    case "btnDel":
                        XoaCapPhat();
                        break;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void SuaCapPhat()
        {
            try
            {
                if (grdCapPhat.CurrentRow == null)
                    return;
                frm_capphat_nghiom oForm = new frm_capphat_nghiom();
                oForm.HDON_MAU_ID = Utility.Int32Dbnull(grdList.GetValue(NghiomCapphat.Columns.IdMau));
                oForm.dtCapPhat = dtCapPhat;
                oForm.id_capphat = Utility.Int32Dbnull(grdCapPhat.GetValue(NghiomCapphat.Columns.IdCapphat));
                oForm.ShowDialog();
                grdList_SelectionChanged(new object(), new EventArgs());
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void XoaCapPhat()
        {
            try
            {
                NghiomLog nghiomLog =
                    new Select().From(NghiomLog.Schema).Where(NghiomLog.Columns.IdCapphat).IsEqualTo(
                        grdCapPhat.GetValue(NghiomLog.Columns.IdCapphat)).ExecuteSingle<NghiomLog>();
                if (nghiomLog != null)
                {
                    Utility.ShowMsg("Đã có số serie của mẫu nghỉ ốm này được in trong khoảng cấp phát này. Bạn không thể xóa");
                    return;
                }
                if (Utility.AcceptQuestion(string.Format("Thực hiện xóa mẫu nghỉ ốm {0} với ký hiệu {1} từ serie {2} đến {3} của {4}",
                    Utility.sDbnull(grdList.GetValue(NghiomCapphat.Columns.MauNghiom)), Utility.sDbnull(grdList.GetValue(NghiomCapphat.Columns.KiHieu)),
                    Utility.sDbnull(grdCapPhat.GetValue(NghiomCapphat.Columns.SerieDau)), Utility.sDbnull(grdCapPhat.GetValue(NghiomCapphat.Columns.SerieCuoi)),
                    Utility.sDbnull(grdCapPhat.GetValue(NghiomCapphat.Columns.MaNhanvien))), "Thông báo", false))
                {
                    new Delete().From(NghiomCapphat.Schema).Where(NghiomCapphat.Columns.IdCapphat).
                        IsEqualTo(Utility.sDbnull(grdCapPhat.GetValue(NghiomCapphat.Columns.IdCapphat))).Execute();

                    if (NghiomCapphat.CreateQuery().WHERE(NghiomCapphat.Columns.IdMau, Utility.Int32Dbnull(grdList.GetValue(NghiomCapphat.Columns.IdMau))).GetRecordCount() <= 0)
                        new Update(NghiomMau.Schema).Set(NghiomMau.Columns.TrangThai).EqualTo(0).Where(
                            NghiomMau.Columns.IdMau).IsEqualTo(Utility.Int32Dbnull(grdList.GetValue(NghiomCapphat.Columns.IdMau)))
                            .Execute();
                    grdCapPhat.CurrentRow.Delete();
                    grdCapPhat.UpdateData();
                    dtCapPhat.AcceptChanges();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
    }
}
