using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.Classess;
using VNS.HIS.UI.THANHTOAN;
using VNS.Libs;
using VNS.Libs.AppUI;

namespace VNS.HIS.UI.Forms.THANHTOAN
{
    public partial class FrmDanhsachhoadon : Form
    {
        public FrmDanhsachhoadon()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        private void radinrieng_CheckedChanged(object sender, EventArgs e)
        {
            if (radinrieng.Checked)
            {
                grdList.BringToFront();
                grdListIngop.SendToBack();
            }
            else
            {
                grdList.SendToBack();
                grdListIngop.BringToFront();
            }
        }
        private void LaydanhsachbacsiChidinh()
        {
            try
            {
                //   m_dtDoctorAssign = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, 0);
                txtnhanvien.Init(globalVariables.gv_dtDmucNhanvien,
                              new List<string>
                                  {
                                      DmucNhanvien.Columns.IdNhanvien,
                                      DmucNhanvien.Columns.MaNhanvien,
                                      DmucNhanvien.Columns.TenNhanvien
                                  });
                if (globalVariables.gv_intIDNhanvien <= 0)
                {
                    txtnhanvien.SetId(-1);
                }
                else
                {
                    txtnhanvien.SetId(globalVariables.gv_intIDNhanvien);
                }
                if (globalVariables.IsAdmin)
                {
                    txtnhanvien.Enabled = true;
                }
                else
                {
                    txtnhanvien.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi: " + ex.Message);
            }
        }
        private void radingop_CheckedChanged(object sender, EventArgs e)
        {
            if (radingop.Checked)
            {
                grdList.SendToBack();
                grdListIngop.BringToFront();
                
            }
            else
            {
                grdList.BringToFront();
                grdListIngop.SendToBack();
            }
        }

        private void FrmDanhsachhoadon_Load(object sender, EventArgs e)
        {
            LaydanhsachbacsiChidinh();
            dtTuNgay.Value = dtDenNgay.Value = globalVariables.SysDate;
            DataBinding.BindDataCombobox(cboDoituongKCB, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(),
                    DmucDoituongkcb.Columns.IdDoituongKcb,
                    DmucDoituongkcb.Columns.TenDoituongKcb, "Chọn đối tượng KCB", true);
        }
        KCB_THANHTOAN _THANHTOAN = new KCB_THANHTOAN();  
        DataTable dtDanhsach= new DataTable(); 
        DataTable dtChitiet  = new DataTable();
        private void cmdTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                grdList.DataSource = null;
                grdchitiet.DataSource = null;
                grdListIngop.DataSource = null;
                grdTrunggian.DataSource = null;
                int dagui = -1;
                if (radall.Checked) dagui = -1;
                if (radchuagui.Checked) dagui = 0;
                if (raddagui.Checked) dagui = 1;
                int ingop = 0;
                if (radinrieng.Checked) ingop = 0;
                if (radingop.Checked) ingop = 1;
                DataSet ds =
                    VNS.HIS.DAL.SPs.SpThanhtoanGetall(dtTuNgay.Value, dtDenNgay.Value, "-1",
                        Utility.Int32Dbnull(cboDoituongKCB.SelectedValue, -1),
                        Utility.Int32Dbnull(cbotutuc.SelectedValue, -1), dagui, Utility.Int32Dbnull(txtnhanvien.MyID,-1)).GetDataSet();
                 dtDanhsach = ds.Tables[0]; 
                 dtChitiet = ds.Tables[1];
                if (radingop.Checked)
                {
                    grdListIngop.DataSource = dtDanhsach;
                }
                else
                {
                    Utility.SetDataSourceForDataGridEx_Basic(grdList, dtDanhsach, true,true,"","");
                    Utility.SetDataSourceForDataGridEx_Basic(grdchitiet, dtChitiet, true, true, "", ""); 
                    //.DataSource = dtDanhsach;
                    //grdchitiet.DataSource = dtChitiet;
                }
                string eMessga = "";
                DataTable dtDanhsachDagui = _THANHTOAN._asiaInvoices.GetDataAll(dtTuNgay.Value, dtDenNgay.Value, -1, ref eMessga);
                //grdTrunggian.DataSource = dtDanhsachDagui;
                Utility.SetDataSourceForDataGridEx_Basic(grdTrunggian, dtDanhsachDagui, true, true, "", ""); 
                LogText(eMessga, Color.Blue);
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
          
        }
        public void LogText(string sLogText, Color sActionColor)
        {
            if (InvokeRequired)
            {
                Invoke(new frm_InGopBenhNhan.AddLog(LogText), new object[] { sLogText, sActionColor });
            }
            else
            {
                AddAction(sLogText, sActionColor);
                //rtxtLogs.AppendText(sLogText);
                rtxtLogs.AppendText(_sNewline);
                //TextBoxTraceListener.SendMessage(_richTextBoxLog.Handle, TextBoxTraceListener.WM_VSCROLL, TextBoxTraceListener.SB_BOTTOM, 0);
            }
        }
        public delegate void AddLog(string logText, Color sActionColor);
        private const string _sNewline = "\r\n";
        private void AddAction(string sLogText, Color color)
        {
            if (sLogText.Length > 0)
            {
                Color oldColor = rtxtLogs.SelectionColor;
                rtxtLogs.SelectionLength = 0;
                rtxtLogs.SelectionStart = rtxtLogs.Text.Length;
                rtxtLogs.SelectionColor = color;
                rtxtLogs.SelectionFont = new Font(rtxtLogs.SelectionFont, FontStyle.Bold);
                rtxtLogs.AppendText(sLogText);
                rtxtLogs.SelectionColor = oldColor;
            }
        }
        
        KetNoiHoaDonDienTu _ketNoi = new KetNoiHoaDonDienTu();
        private void cmdSend_Click(object sender, EventArgs e)
        {
            try
            {
                cmdSend.Enabled = cmdTimKiem.Enabled = false;
                if (THU_VIEN_CHUNG.Laygiatrithamsohethong("HOADON_DIENTU", "0", true) == "0")
                {
                    Utility.ResetProgressBar(prgBar, grdchitiet.GetCheckedRows().Count(), true);
                    foreach (GridEXRow row in grdchitiet.GetCheckedRows())
                    {
                        var listobjInvoices = new List<TblInvoice>();
                        var objInvoice = new TblInvoice();
                        objInvoice.MaKh = Utility.sDbnull(row.Cells["ma_luotkham"].Value, "");
                        objInvoice.TenKhVat = Utility.sDbnull(row.Cells["ten_benhnhan"].Value, "");
                        objInvoice.DiaChiVat = Utility.sDbnull(row.Cells["dia_chi"].Value, "");
                        objInvoice.SoCtChitiet = Utility.sDbnull(row.Cells["so_ct_chitiet"].Value, "");
                        objInvoice.SoCt = Utility.sDbnull(row.Cells["so_ct"].Value, "");
                        objInvoice.NgayCt = Convert.ToDateTime(row.Cells["ngay_ct"].Value);
                        objInvoice.MaHang = Utility.sDbnull(row.Cells["ma_hang"].Value, "");
                        objInvoice.TenHang = Utility.sDbnull(row.Cells["TEN_hang"].Value, "");
                        objInvoice.Kho = Utility.sDbnull(row.Cells["kho"].Value, "");
                        objInvoice.DonVitinh = Utility.sDbnull(row.Cells["donvi_tinh"].Value, "");
                        objInvoice.SoLuong = Utility.DecimaltoDbnull(row.Cells["so_luong"].Value, "");
                        objInvoice.GiaTruoc = Utility.DecimaltoDbnull(row.Cells["gia_truoc"].Value, "");
                        objInvoice.TienTruocthue = Utility.DecimaltoDbnull(row.Cells["tien_truocthue"].Value, "");
                        objInvoice.ThueSuat = Utility.DecimaltoDbnull(row.Cells["thue_suat"].Value, "");
                        objInvoice.TienSauthue = Utility.DecimaltoDbnull(row.Cells["tien_sauthue"].Value, "");
                        objInvoice.Chietkhau = Utility.DecimaltoDbnull(row.Cells["chietkhau"].Value, "");
                        objInvoice.TienChietkhau = Utility.DecimaltoDbnull(row.Cells["tien_chietkhau"].Value, "");
                        objInvoice.Pttt = Utility.sDbnull(row.Cells["pttt"].Value, "");
                        objInvoice.Bhyt = Utility.ByteDbnull(row.Cells["bhyt"].Value, "");
                        objInvoice.Tutuc = Utility.ByteDbnull(row.Cells["tutuc"].Value, "");
                        objInvoice.TenNguoigiao = Utility.sDbnull(row.Cells["ten_nguoigiao"].Value, "");
                        objInvoice.TrangThai = Utility.Int16Dbnull(0);
                        objInvoice.NguoiTao = globalVariables.UserName;
                        objInvoice.NgayTao = globalVariables.SysDate;
                        objInvoice.NguoiSua = "";
                        objInvoice.NgaySua = null;
                        objInvoice.IpMaytao = globalVariables.gv_strIPAddress;
                        objInvoice.IpMacsua = "";
                        objInvoice.IpMactao = globalVariables.gv_strMacAddress;
                        objInvoice.IpMacsua = "";
                        listobjInvoices.Add(objInvoice);
                        bool kt =
                            _THANHTOAN._asiaInvoices.InvoicesAsiaInsert(listobjInvoices);
                        if (kt)
                        {
                            LogText(
                                string.Format("Sent: {0} success", Utility.sDbnull(row.Cells["ma_luotkham"].Value)),
                                Color.DarkBlue);
                            row.BeginEdit();
                            row.Cells["trang_thai"].Value = 1;
                            row.EndEdit();
                            row.IsChecked = false;
                        }
                        else
                        {
                            LogText(
                                string.Format("Sent: {0} Error", Utility.sDbnull(row.Cells["ma_luotkham"].Value)),
                                Color.Red);
                        }
                        UIAction.SetValue4Prg(prgBar, 1);
                        Application.DoEvents();
                    }
                }
                    #region Gui hoa don viettel

                else
                {

                    if (radinrieng.Checked)
                    {
                        int i = 0;
                        int j = 0;
                        Utility.ResetProgressBar(prgBar, grdList.GetCheckedRows().Count(), true);
                        foreach (GridEXRow row in grdList.GetCheckedRows())
                        {
                            string sohoadon = Utility.sDbnull(row.Cells["serie"].Value);
                            bool kt = _ketNoi.SendInvoice(sohoadon, 0);
                            if (kt)
                            {
                                LogText(
                                    string.Format("Gửi thành công số hóa đơn {0} lên cổng hóa đơn điện tử", sohoadon),
                                    Color.DarkBlue);
                                new Update(HoadonLog.Schema).Set(HoadonLog.Columns.DaGui)
                                    .EqualTo(1)
                                    .Where(HoadonLog.Columns.Serie)
                                    .IsEqualTo(sohoadon);
                                i = i + 1;
                            }
                            else
                            {
                                LogText(
                                    string.Format("Gửi không thành công số hóa đơn {0} lên cổng hóa đơn điện tử",
                                        sohoadon), Color.Red);
                                j = j + 1;
                            }
                            UIAction.SetValue4Prg(prgBar, 1);
                            Application.DoEvents();
                            row.IsChecked = false;
                            Thread.Sleep(10);
                        }
                        LogText(string.Format("------------------------------------------------"), Color.DarkBlue);
                        LogText(
                            string.Format("Gửi thành công tổng cộng: {0} --- Gửi không thành công tổng cộng: {1}", i, j),
                            Color.DarkBlue);
                        //}
                    }
                    else
                    {
                        int i = 0;
                        int j = 0;
                        Utility.ResetProgressBar(prgBar, grdListIngop.GetCheckedRows().Count(), true);
                        foreach (GridEXRow row in grdListIngop.GetCheckedRows())
                        {
                            string sohoadon = Utility.sDbnull(row.Cells["serie"].Value);
                            bool kt = _ketNoi.SendInvoice(sohoadon, 1);
                            if (kt)
                            {
                                LogText(
                                    string.Format("Gửi thành công số hóa đơn {0} lên cổng hóa đơn điện tử", sohoadon),
                                    Color.DarkBlue);
                                new Update(HoadonLog.Schema).Set(HoadonLog.Columns.DaGui)
                                    .EqualTo(1)
                                    .Where(HoadonLog.Columns.Serie)
                                    .IsEqualTo(sohoadon);
                                i = i + 1;
                            }
                            else
                            {
                                LogText(
                                    string.Format("Gửi không thành công số hóa đơn {0} lên cổng hóa đơn điện tử",
                                        sohoadon), Color.Red);
                                j = j + 1;
                            }
                            UIAction.SetValue4Prg(prgBar, 1);
                            Application.DoEvents();
                            row.IsChecked = false;
                            Thread.Sleep(10);
                        }
                        LogText(string.Format("------------------------------------------------"), Color.DarkBlue);
                        LogText(
                            string.Format("Ghép thành công tổng cộng: {0} --- Ghép không thành công tổng cộng: {1}", i,
                                j), Color.DarkBlue);
                        //}
                    }
                }

                #endregion
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            finally
            {
                cmdSend.Enabled = cmdTimKiem.Enabled = true;
            }
           

        }

        private void mnuDelLog_Click(object sender, EventArgs e)
        {
            rtxtLogs.Clear();
        }

        private void cmdexcel_Click(object sender, EventArgs e)
        {
            ExcelUtlity.ExportGridEx(grdList);
        }

        private void cmdexcel1_Click(object sender, EventArgs e)
        {
            ExcelUtlity.ExportGridEx(grdTrunggian);
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void grdList_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkloc.Checked)
                {
                    if (!Utility.isValidGrid(grdList)) return;
                    string maluotkham = Utility.sDbnull(grdList.CurrentRow.Cells[KcbLuotkham.Columns.MaLuotkham].Value);
                    DataRow[] drRows = dtChitiet.Select("ma_luotkham = '" + maluotkham + "'");
                    if (drRows.Any())
                    {
                        Utility.SetDataSourceForDataGridEx(grdchitiet, drRows.CopyToDataTable(), true, true, "", "");
                    }
                    else
                    {
                        Utility.SetDataSourceForDataGridEx(grdchitiet, dtChitiet.Clone(), true, true, "", "");
                    }
                }
                else
                {
                    Utility.SetDataSourceForDataGridEx(grdchitiet, dtChitiet, true, true, "", "");
                }

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
          
        }
    }
}
