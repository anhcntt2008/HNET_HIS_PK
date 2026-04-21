using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.GoiKham
{
    public partial class frm_DanhSachGoiKham : Form
    {
        private DataTable _dtGoiKham;
        private DataTable _dtChiTietGoiKham;
        private GoiKhamService _goiKhamService = new GoiKhamService();
        private bool hasLoad = false;
        public frm_DanhSachGoiKham()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        private void cmdThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdThemMoi_Click(object sender, EventArgs e)
        {
            try
            {
                var frm = new frm_AddUpdateGoiKham();
                frm.DtGoiKham = _dtGoiKham;
                //frm.DtDichVuDaChon = _dtChiTietGoiKham.Clone();
                frm.CS_Action = action.Insert;
                frm.ShowDialog();
                if (!frm.BCancel)
                {
                    grdGoiKham.MoveLast();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _dtGoiKham = _goiKhamService.LayDanhSachGoiKham("ALL");
                Utility.SetDataSourceForDataGridEx_Basic(grdGoiKham, _dtGoiKham, true, true, "", "");
                hasLoad = true; 
                grdGoiKham.MoveFirst();
                grdGoiKham.SelectionChanged += grdGoiKham_SelectionChanged;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdSua_Click(object sender, EventArgs e)
        {
            try
            {
                var frm = new frm_AddUpdateGoiKham();
                frm.DtGoiKham = _dtGoiKham;
                frm.CS_Action = action.Update;
                //frm.DtDichVuDaChon = _dtChiTietGoiKham;
                frm.IdGoiDVu = Utility.Int32Dbnull(grdGoiKham.GetValue("id_goikham"));
                frm.ShowDialog();
                if (frm.BCancel)
                {
                    frm.DtDichVuDaChon.RejectChanges();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdXoa_Click(object sender, EventArgs e)
        {
            try
            {
                int idGoiKham = Utility.Int32Dbnull(grdGoiKham.CurrentRow.Cells[GoikhamDanhsach.Columns.IdGoikham].Value, -1);
                if (idGoiKham > 0)
                {
                    if (!_goiKhamService.kiemtra_sudung_goikham(idGoiKham))
                    {
                        if (
                            Utility.AcceptQuestion(string.Format("Bạn có đồng ý xóa danh mục gói khám: {0} không? ",
                                Utility.sDbnull(grdGoiKham.CurrentRow.Cells[GoikhamDanhsach.Columns.TenGoikham].Value, "")), "Thông báo", true))
                        {
                            _goiKhamService.XoaGoiKham(idGoiKham);
                            grdGoiKham.CurrentRow.Delete();
                        }

                    }
                    else
                    {
                        Utility.ShowMsg("Gói đã được sử dụng nên không thể xóa", "Cảnh báo", MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void grdGoiKham_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                    var idGoiDvu = Utility.Int32Dbnull(grdGoiKham.GetValue("id_goikham"), -1);
                    _dtChiTietGoiKham = _goiKhamService.LayChiTietGoiKhamTheoIdGoi(idGoiDvu);
                    Utility.SetDataSourceForDataGridEx_Basic(grdChiTietGoiKham, _dtChiTietGoiKham, true, true, "", "");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    cmdThoat.PerformClick();
                    break; 
                case Keys.F5: 
                    cmdload.PerformClick();
                     break;
            }
        }

        private void grdGoiKham_RowDoubleClick(object sender, Janus.Windows.GridEX.RowActionEventArgs e)
        {
            cmdSua.PerformClick();
        }

        private void cmdload_Click(object sender, EventArgs e)
        {
            _dtGoiKham = _goiKhamService.LayDanhSachGoiKham("ALL");
            Utility.SetDataSourceForDataGridEx_Basic(grdGoiKham, _dtGoiKham, true, true, "", "");
        }
    }
}
