using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using System.Xml;
using Janus.Windows.GridEX;
using Newtonsoft.Json;
using NLog;
using SubSonic;
using VMS.API.Binding;
using VMS.API.Binding.Class;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;
using SortOrder = Janus.Windows.GridEX.SortOrder;
using VNS.HIS.BusRule.Class;

namespace VMS.HIS.BHYT
{
    public partial class frm_danhsach_donthuoc : Form
    {
        public delegate void AddLog(string logText, Color sActionColor);

        private const string _sNewline = "\r\n";
        private bool _bHasloaded;
        private DataSet _dtXml = new DataSet();
        private DataTable _mDtTimKiem = new DataTable();
        private DataTable _mDtTimKiemDaThanhToan = new DataTable();
        private string _macskcb = "";
        private string _sFileName;
        private string _sLocalFilePath;
        private string _sLocalPath = Application.StartupPath + "XML";
        private XmlWriter _xmlWriter917;
        private XmlWriterSettings _xmlWriterSettings;
        private Logger log;

        public frm_danhsach_donthuoc()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            dtToDate.Value = dtFromDate.Value = globalVariables.SysDate;
            txtMaLanKham.LostFocus += txtMaLanKham_LostFocus;
            txtMaLanKham.KeyDown += txtMaLanKham_KeyDown;
            Utility.VisiableGridEx(grdList, KcbPhieuDct.Columns.IdPhieuDct, globalVariables.IsAdmin);
            PropertyLib._xmlproperties = PropertyLib.GetXMLProperties();
            timer1.Interval = 24*3600*100; 
            timer1.Start();
        }

        private string MalanKam { get; set; }

        private void txtMaLanKham_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                MalanKam = Utility.sDbnull(txtMaLanKham.Text.Trim());
                if (!string.IsNullOrEmpty(MalanKam) && txtMaLanKham.Text.Length < 8)
                {
                    MalanKam = Utility.GetYY(globalVariables.SysDate) +
                               Utility.FormatNumberToString(Utility.Int32Dbnull(txtMaLanKham.Text, 0), "000000");
                    txtMaLanKham.Text = MalanKam;
                    txtMaLanKham.Select(txtMaLanKham.Text.Length, txtMaLanKham.Text.Length);
                }
                if (!string.IsNullOrEmpty(txtMaLanKham.Text))
                {
                    cmdTimKiem.PerformClick();
                }
            }
        }

        private void chkByDate_CheckedChanged(object sender, EventArgs e)
        {
            dtToDate.Enabled = dtFromDate.Enabled = chkByDate.Checked;
        }
        DataTable _mDtStaffList = new DataTable();
        private void LoadData()
        {
            SqlQuery sqlquery = new Select().From(VDmucNhanvien.Schema).Where(DmucNhanvien.Columns.TrangThai).IsEqualTo(1);
            _mDtStaffList = sqlquery.ExecuteDataSet().Tables[0];
            Utility.SetDataSourceForDataGridEx(grdStaffList, _mDtStaffList, true, true, "", "");

        }
        private void frm_danhsach_donthuoc_Load(object sender, EventArgs e)
        {
            try
            {
                ModifyCommand();
                txtMaLanKham.Focus();
                txtMaLanKham.SelectAll();
                _macskcb = globalVariables.gv_strNoicapBHYT + globalVariables.gv_strNoiDKKCBBD;
                if (File.Exists(Application.StartupPath + "\\PathXML.txt"))
                {
                    string readText = File.ReadAllText(Application.StartupPath + "\\PathXML.txt");
                    txtPath.Text = readText.Trim();
                }
                else
                {
                    txtPath.Text = @"C:";
                }
                LoadData();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
           
        }

        private void txtMaLanKham_LostFocus(object sender, EventArgs eventArgs)
        {
            MalanKam = Utility.sDbnull(txtMaLanKham.Text.Trim());
            if (!string.IsNullOrEmpty(MalanKam) && txtMaLanKham.Text.Length < 8)
            {
                MalanKam = Utility.GetYY(globalVariables.SysDate) +
                           Utility.FormatNumberToString(Utility.Int32Dbnull(txtMaLanKham.Text, 0), "000000");
                txtMaLanKham.Text = MalanKam;
            }
        }

        private void cmdTimKiem_Click(object sender, EventArgs e)
        {


            if (chkDuLieuDaTao.Checked)
            {
                int tinhtrang = -1;
                if (chkAllTinhTrang.Checked) tinhtrang = -1;
                else
                {
                    tinhtrang = radNgoaiTru.Checked ? 0 : 1;
                }
                DataSet dataSet  = SPs.ThongtuLaydanhsachDonthuoc(dtFromDate.Value, dtToDate.Value, txtMaLanKham.Text, 1, tinhtrang, "").GetDataSet();
                _mDtTimKiem = dataSet.Tables[0];
                _mDtTimKiemDaThanhToan = dataSet.Tables[1]; 
                Utility.SetDataSourceForDataGridEx(grdList, _mDtTimKiem, true, true, "1=1", "");
                Utility.SetDataSourceForDataGridEx(grdDondaban, _mDtTimKiemDaThanhToan, true, true, "1=1", "");
                Utility.SetGridEXSortKey(grdList, KcbPhieuDct.Columns.IdPhieuDct, SortOrder.Ascending);
                Utility.SetGridEXSortKey(grdDondaban, KcbPhieuDct.Columns.IdPhieuDct, SortOrder.Ascending);
                _bHasloaded = true;
                ModifyCommand();
            }
            else
            {
                TimKiemThongTin();
            }

            //if (tabThuocQuocGia.SelectedTab == tabDonthuoc)
            //{
                
            //}
            //else if (tabThuocQuocGia.SelectedTab == tabDonthuocthanhtoan)
            //{
            //    int tinhtrang = -1;
            //    if (chkAllTinhTrang.Checked) tinhtrang = -1;
            //    else
            //    {
            //        tinhtrang = radNgoaiTru.Checked ? 0 : 1;
            //    }
            //       _mDtTimKiem = SPs.ThongtuLaydanhsachDonthuoc(dtFromDate.Value, dtToDate.Value, txtMaLanKham.Text, 1, tinhtrang, "").GetDataSet().Tables[1];
            //        Utility.SetDataSourceForDataGridEx(grdList, _mDtTimKiem, true, true, "1=1", "");
            //        Utility.SetGridEXSortKey(grdList, KcbPhieuDct.Columns.IdPhieuDct, SortOrder.Ascending);
            //        _bHasloaded = true;
            //        ModifyCommand();
            //}
           
        }

        private void TimKiemThongTin()
        {
            try
            {
                int tinhtrang, trangthai, chuaketthuc;
                if (chkAllTinhTrang.Checked) tinhtrang = -1;
                else
                {
                    tinhtrang = radNgoaiTru.Checked ? 0 : 1;
                }
                if (chkAllTrangThai.Checked) trangthai = -1;
                else
                {
                    trangthai = radDaduyet.Checked ? 1 : 0;
                }
                if (chkChuaKetThuc.Checked) chuaketthuc = 1;
                else
                {
                    chuaketthuc = 0;
                }
                if (!chkByDate.Checked) dtFromDate.Value = Convert.ToDateTime("1900-01-01");
                 DataSet  ds   =
                    SPs.ThongtuLaydanhsachDonthuoc(dtFromDate.Value, dtToDate.Value,
                        Utility.sDbnull(txtMaLanKham.Text, ""), Utility.Int16Dbnull(trangthai),
                        Utility.Int32Dbnull(tinhtrang)
                        , Utility.sDbnull(chuaketthuc, 0)).GetDataSet();


                _mDtTimKiem = ds.Tables[0];
                _mDtTimKiemDaThanhToan = ds.Tables[1];
                Utility.SetDataSourceForDataGridEx(grdList, _mDtTimKiem, true, true, "1=1", "");
                Utility.SetGridEXSortKey(grdList, KcbPhieuDct.Columns.IdPhieuDct, SortOrder.Ascending);


                Utility.SetDataSourceForDataGridEx(grdDondaban, _mDtTimKiemDaThanhToan, true, true, "1=1", "");
                Utility.SetGridEXSortKey(grdDondaban, KcbPhieuDct.Columns.IdPhieuDct, SortOrder.Ascending);

                _bHasloaded = true;
                ModifyCommand();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        private void ModifyCommand()
        {
            if (_bHasloaded)
            {
                EnumerableRowCollection<DataRow> query = from daxuatxml in _mDtTimKiem.AsEnumerable()
                    where Utility.Int32Dbnull(daxuatxml["trang_thai"]) == 1
                    select daxuatxml;
                EnumerableRowCollection<DataRow> query1 = from chuaxuatxml in _mDtTimKiem.AsEnumerable()
                                                          where Utility.Int32Dbnull(chuaxuatxml["trang_thai"]) == 0
                    select chuaxuatxml;
                Utility.SetMsg(lblDaKetThuc, string.Format("Đã xuất: {0} ", query.Count()), true);
                Utility.SetMsg(lblChuaKetThuc, string.Format("Chưa xuất: {0}", query1.Count()), true);
            }

            cmdXuatExcel.Enabled = grdList.RowCount > 0;
        }

        private void cmdXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdList.RowCount <= 0)
                {
                    Utility.ShowMsg("Không có dữ liệu", "Thông báo");
                    grdList.Focus();
                    return;
                }
                ExcelUtlity.ExportGridEx(grdList);
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:" + exception.Message);
            }
        }

        private void frm_danhsach_donthuoc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F3) cmdTimKiem.PerformClick();
            if (e.KeyCode == Keys.Escape) Close();
            if (e.KeyCode == Keys.F2)
            {
                txtMaLanKham.Focus();
                txtMaLanKham.SelectAll();
            }
        }

        /// <summary>
        ///     hàm thực hiện việc thay đổi thông tin của phần mã lần khám
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtMaLanKham_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtMaLanKham.Text)) chkByDate.Checked = false;
        }

        private void radNgoaiTru_CheckedChanged(object sender, EventArgs e)
        {
            ModifyCommand();
        }

        private void radNoiTru_CheckedChanged(object sender, EventArgs e)
        {
            ModifyCommand();
        }

        private void radChuaduyet_CheckedChanged(object sender, EventArgs e)
        {
            ModifyCommand();
        }

        private void radDaduyet_CheckedChanged(object sender, EventArgs e)
        {
            ModifyCommand();
        }

        private void cmdConfig_Click(object sender, EventArgs e)
        {
            if (PropertyLib._xmlproperties != null)
            {
                var frm = new frm_Properties(PropertyLib._xmlproperties);
                frm.ShowDialog();
            }
        }

        private void cmdqd808_Click(object sender, EventArgs e)
        {
            rtxtLogs.Clear();
        }

        public void LogText(string sLogText, Color sActionColor)
        {
                if (InvokeRequired)
                {
                    Invoke(new AddLog(LogText), new object[] {sLogText, sActionColor});
                }
                else
                {
                    AddAction(sLogText, sActionColor);
                    //rtxtLogs.AppendText(sLogText);
                    rtxtLogs.AppendText(_sNewline);
                    //TextBoxTraceListener.SendMessage(_richTextBoxLog.Handle, TextBoxTraceListener.WM_VSCROLL, TextBoxTraceListener.SB_BOTTOM, 0);
                }
        }
        public void LogTextDaBan(string sLogText, Color sActionColor)
        {
            if (InvokeRequired)
            {
                Invoke(new AddLog(LogText), new object[] { sLogText, sActionColor });
            }
            else
            {
                AddActionDaBan(sLogText, sActionColor);
                //rtxtLogs.AppendText(sLogText);
                rtxtLogsDaBan.AppendText(_sNewline);
                //TextBoxTraceListener.SendMessage(_richTextBoxLog.Handle, TextBoxTraceListener.WM_VSCROLL, TextBoxTraceListener.SB_BOTTOM, 0);
            }
        }
        private void AddActionDaBan(string sLogText, Color color)
        {
            if (sLogText.Length > 0)
            {
                Color oldColor = rtxtLogsDaBan.SelectionColor;
                rtxtLogsDaBan.SelectionLength = 0;
                rtxtLogsDaBan.SelectionStart = rtxtLogsDaBan.Text.Length;
                rtxtLogsDaBan.SelectionColor = color;
                rtxtLogsDaBan.SelectionFont = new Font(rtxtLogsDaBan.SelectionFont, FontStyle.Bold);
                rtxtLogsDaBan.AppendText(sLogText);
                rtxtLogsDaBan.SelectionColor = oldColor;
            }
        }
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


        private bool InvalidDataDaBan(capnhatsoluongban objCapnhatsoluongban, ref string message)
        {
            if (objCapnhatsoluongban != null)
            {
                foreach (thongTinDonThuocDake objDonThuocDake in objCapnhatsoluongban.thong_tin_thuoc)
                {
                    if (objDonThuocDake.ma_thuoc == "")
                    {
                        message = "Mã thuốc đang trống";
                        return false;
                    }
                    if (objDonThuocDake.ten_thuoc == "")
                    {
                        message = "Tên thuốc đang trống";
                        return false;
                    }
                    if (objDonThuocDake.biet_duoc == "")
                    {
                        message = "Biệt dược đang trống";
                        return false;
                    }
                    if (objDonThuocDake.don_vi_tinh == "")
                    {
                        message = "Đơn vị tính đang trống";
                        return false;
                    }
                    if (objDonThuocDake.cach_dung == "")
                    {
                        message = "Cách dùng đang trống";
                        return false;
                    }
                }
            }
            else
            {
                message = "Thông tin đơn thuốc đang null";
                return false;
            }
            return true;
        }



        private bool InvalidData(thongtin_donthuoc objDonthuoc, ref string message )
        {
            if (objDonthuoc != null)
            {
                foreach (Chan_doan rowchandoan in objDonthuoc.chan_doan)
                {
                    if (string.IsNullOrEmpty(rowchandoan.ma_chan_doan) ||
                        string.IsNullOrEmpty(rowchandoan.ten_chan_doan) ||
                        string.IsNullOrEmpty(rowchandoan.ket_luan))
                    {
                        message = "Chẩn đoán đơn thuốc hoặc kết luận đang trống";
                        return false;
                    }
                }
                if (string.IsNullOrEmpty(objDonthuoc.so_dien_thoai_nguoi_kham_benh))
                {
                    message = "Điện thoại liên hệ không được bỏ trống";
                    return false;
                }
                if (!string.IsNullOrEmpty(objDonthuoc.ma_dinh_danh_cong_dan) && objDonthuoc.ma_dinh_danh_cong_dan.Length != 12)
                {
                    message = "Mã định danh công dân phải tồn tại 12 ký tự";
                    return false;
                }
                if (!string.IsNullOrEmpty(objDonthuoc.ma_dinh_danh_y_te) && objDonthuoc.ma_dinh_danh_y_te.Length != 10)
                {
                    message = "Mã định danh y tế không đúng quy tắc 10 ký tự";
                    return false;
                }
                if (!string.IsNullOrEmpty(objDonthuoc.so_dien_thoai_nguoi_kham_benh) && objDonthuoc.so_dien_thoai_nguoi_kham_benh.Length > 12)
                {
                    message = "Điện thoại của người bệnh không đúng quy tắc 12 ký tự";
                    return false;
                }
                if (objDonthuoc.ma_don_thuoc.Length != 14)
                {
                    message = "Mã đơn thuốc đang không đúng quy tắc là gồm 14 ký tự";
                    return false;
                }
                string loaidonthuoc = "c,h,n,y";
                if (!loaidonthuoc.Contains(objDonthuoc.loai_don_thuoc)) 
                {
                    message = "Loại đơn thuốc đang không thuộc 4 loại đơn thuốc [c,h,n,y]";
                    return false;
                }
                if (string.IsNullOrEmpty(objDonthuoc.dia_chi))
                {
                    message = "Địa chỉ bệnh nhân không được để trống";
                    return false;
                }
                if (objDonthuoc.thong_tin_don_thuoc != null)
                {
                    if (objDonthuoc.thong_tin_don_thuoc.Count <= 0)
                    {
                        message = "Chi tiết đơn thuốc không được trống";
                        return false;
                    } 
                }
                else
                {
                    message = "Thông tin chi tiết đơn thuốc đang không có";
                    return false;
                }
               
            }
            else
            {
                message = "Thông tin đơn thuốc đang null";
                return false;
            }

            return true;
        }


        private void cmdtt27_Click(object sender, EventArgs e)
        {
            try
            {
                rtxtLogs.Clear();
                // Reset dữ liệu bảng tạm
                int i = 0, j = 0;
                Utility.ResetProgressBar(prgBar, grdList.GetCheckedRows().Count(), true);
                foreach (GridEXRow row in grdList.GetCheckedRows())
                {
                    string maluotKham = Utility.sDbnull(row.Cells["ma_luotkham"].Value);
                    long idBenhnhan = Utility.Int32Dbnull(row.Cells["id_benhnhan"].Value);
                    long idDonthuocTt = Utility.Int64Dbnull(row.Cells["id_donthuoc_tt"].Value, -1); 
                    long idDonthuoc = Utility.Int64Dbnull(row.Cells["id_donthuoc"].Value, -1);
                    string malienthong = Utility.sDbnull(row.Cells["ma_lienthong"].Value);
                    if (string.IsNullOrEmpty(malienthong))
                    {
                        LogText(string.Format("{0}. {1}", maluotKham, "Mã liên thông không bỏ trống"), Color.Red);
                        continue;
                    }  
                    SqlQuery sqlkt = new Select().From(ThongtuDonthuoc.Schema).Where(ThongtuDonthuoc.Columns.IdDonthuocTt).IsEqualTo(idDonthuocTt).And(ThongtuDonthuoc.Columns.TrangThai).IsEqualTo(2);
                    if (sqlkt.GetRecordCount() > 0)
                    {
                        LogText(string.Format("{0}. {1}", maluotKham, "Đơn thuốc đã được gửi thành công"), Color.DarkBlue);
                        continue;
                    }
                    if (idDonthuocTt > 0)
                    { 
                        StoredProcedure sp = SPs.ThongtuLaythongtinDonthuoc(idDonthuocTt, idDonthuoc, idBenhnhan, maluotKham);
                        DataTable dt = sp.GetDataSet().Tables[0];
                        if (dt.Rows.Count > 0)
                        {
                            bool ketqua = false;
                            string messga = "";
                            string data = Utility.sDbnull(dt.Rows[0]["data1"]);
                            var objthongtin = JsonConvert.DeserializeObject<thongtin_donthuoc>(data);
                            bool ktra = InvalidData(objthongtin, ref messga);
                            if (!ktra)
                            {
                                LogText(string.Format("{0}. {1}", maluotKham, messga), Color.Red); 
                                continue;
                            }
                           string  response  = "";
                           string result = new DuocTT27().Guidonthuoc(data, ref ketqua, ref messga, ref response);
                           //log.Trace("result gui don thuoc: " + result);
                           if (ketqua)
                           {
                               new Update(ThongtuDonthuoc.Schema)
                                   .Set(ThongtuDonthuoc.Columns.JsonMessga).EqualTo(response)
                                   .Set(ThongtuDonthuoc.Columns.JsonData).EqualTo(data)
                                   .Set(ThongtuDonthuoc.Columns.NguoiGui).EqualTo(globalVariables.UserName)
                                   .Set(ThongtuDonthuoc.Columns.NgayGui).EqualTo(THU_VIEN_CHUNG.GetSysDateTime())
                                   .Set(ThongtuDonthuoc.Columns.IpMaygui).EqualTo(THU_VIEN_CHUNG.GetMACAddress())
                                   .Set(ThongtuDonthuoc.Columns.TrangThai)
                                   .EqualTo(2) // 1: gửi không thành công, 2: Gửi thành công 
                                   .Where(ThongtuDonthuoc.Columns.IdDonthuocTt).IsEqualTo(idDonthuocTt).Execute();
                               row.BeginEdit();
                               row.Cells[ThongtuDonthuoc.Columns.TrangThai].Value = "2"; 
                               row.EndEdit();
                               i = i + 1;
                               LogText(string.Format("{0}. Gửi dữ liệu thành công", maluotKham), Color.DarkBlue);
                           }
                            else
                           {
                               new Update(ThongtuDonthuoc.Schema)
                                   .Set(ThongtuDonthuoc.Columns.JsonMessga).EqualTo(response)
                                   .Set(ThongtuDonthuoc.Columns.JsonData).EqualTo(data)
                                   .Set(ThongtuDonthuoc.Columns.NguoiGui).EqualTo(globalVariables.UserName)
                                   .Set(ThongtuDonthuoc.Columns.NgayGui).EqualTo(THU_VIEN_CHUNG.GetSysDateTime())
                                   .Set(ThongtuDonthuoc.Columns.IpMaygui).EqualTo(THU_VIEN_CHUNG.GetMACAddress())
                                   .Set(ThongtuDonthuoc.Columns.TrangThai)
                                   .EqualTo(1) // 1: gửi không thành công, 2: Gửi thành công 
                                   .Where(ThongtuDonthuoc.Columns.IdDonthuocTt).IsEqualTo(idDonthuocTt).Execute();
                               row.BeginEdit();
                               row.Cells[ThongtuDonthuoc.Columns.TrangThai].Value = "1";
                               row.EndEdit();
                               LogText(string.Format("{0}. Gửi dữ liệu không thành công", maluotKham), Color.Red);
                               j = j + 1;
                           }
                            THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Gửi thông tin đơn thuốc: {0}  - Message: {1} ", idDonthuocTt, ""), action.ConfirmData, "UI");
                        }
                        else
                        {
                            j = j + 1;
                            LogText(string.Format("{0}. Không tồn tại dữ liệu đơn thuốc", maluotKham), Color.Red);
                        }
                    }
                    else
                    {
                        j = j + 1;
                        LogText(string.Format("{0}. Không tồn tại dữ liệu đơn thuốc", maluotKham), Color.Red);
                    }
                    UIAction.SetValue4Prg(prgBar, 1);
                    Application.DoEvents();
                    row.IsChecked = false;
                }
                LogText( string.Format("Tạo dữ liệu thành công {0} hồ sơ, thất bại {1} hồ sơ", i, j  ), Color.DarkBlue);
            }
            catch (Exception ex )
            {
                LogText(string.Format("Lỗi khi tạo dữ liệu" + ex.Message), Color.Red);
            }
        }


        private void mnuDelLog_Click(object sender, EventArgs e)
        {
            rtxtLogs.Clear();
        }

        private void cmdPath_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = folderBrowserDialog1.SelectedPath;
                var file = new StreamWriter(Application.StartupPath + "\\PathXML.txt");
                file.WriteLine(txtPath.Text.Trim());
                file.Close();
            }
        }

        private void cmdOpenFolder_Click(object sender, EventArgs e)
        {
            string duongdan = File.ReadAllText(Application.StartupPath + "\\PathXML.txt");
            if (!File.Exists(duongdan))
            {
                Process.Start("explorer.exe", duongdan);
            }
        }

        private void grdList_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                 long  id_donthuoc = Utility.Int64Dbnull(grdList.GetValue(KcbDonthuoc.Columns.IdDonthuoc), -1);
                if (id_donthuoc > 0)
                {
                    frm_donthuoc_chitiet frm = new frm_donthuoc_chitiet("");
                    frm.txtPres_ID.Text = id_donthuoc.ToString();
                    frm.txtMaBenhChinh.Text = Utility.sDbnull(grdList.GetValue("mabenh_chinh"), "");
                    frm.txtPatientCode.Text = Utility.sDbnull(grdList.GetValue("ma_luotkham"), "");
                    frm.txtPatientName.Text = Utility.sDbnull(grdList.GetValue("ten_benhnhan"), "");
                    frm.txtYearBirth.Text = Utility.sDbnull(grdList.GetValue("nam_sinh"), "");
                    frm.txtSex.Text = Utility.sDbnull(grdList.GetValue("gioi_tinh"), "");
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
           
        }
        private void chkAutoSend_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoSend.Checked)
            {
                cmdTimKiem.Enabled = false;
                txtthoigian.Enabled = true;
            }
            else
            {
                 cmdTimKiem.Enabled = true;
                txtthoigian.Enabled = false;
            }
            timer1.Interval = Utility.Int32Dbnull(txtthoigian.Text, 5) *60*100; 
            timer1.Start();
        }
        private bool hasSuccess = true; // flag để tránh tình trạng chưa xuất xong lại tìm kiếm tiếp
        private void timer1_Tick(object sender, EventArgs e)
        {
            log = LogManager.GetLogger("AutoSendXML4210_Log");
            try
            {
                if (chkAutoSend.Checked && hasSuccess)
                {
                    hasSuccess = false;
                    string path = txtPath.Text;
                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);
                    DataTable dt = SPs.Xml4210LaydanhsachNguoibenh(dtFromDate.Value, dtToDate.Value, 0).GetDataSet().Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        log.Debug("________________________Begin_________________________");
                        log.Debug("Tong so: " + dt.Rows.Count + "row");
                        foreach (DataRow row in dt.AsEnumerable())
                        {
                            string eMeessga = "";
                            string maluotKham = Utility.sDbnull(row["ma_luotkham"]);
                            int idBenhnhan = Utility.Int32Dbnull(row["id_benhnhan"]);
                            log.Debug(string.Format("Ma lan kham: {0} - Ma Benh nhan: {1} ", maluotKham, idBenhnhan));
                            log.Trace(eMeessga);
                        }
                        log.Debug("________________________End_________________________");
                        cmdTimKiem.PerformClick();
                    }
                    hasSuccess = true;
                }
               
               
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
            }
        }

        private void txtthoigian_TextChanged(object sender, EventArgs e)
        {
            if (Utility.Int32Dbnull(txtthoigian.Text) < 5)
                txtthoigian.Text = "5";
        }

        private void cmdThemBacSy_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridEXRow row in grdStaffList.GetCheckedRows())
                {
                    string signUser = Utility.sDbnull(row.Cells["sign_user"].Value);
                    bool ketqua = false;
                    string messga = "";
                    string result = new DuocTT27().ThemBacSy(signUser, ref ketqua, ref messga);
                    if (!string.IsNullOrEmpty(result))
                    {
                        if (ketqua)
                        {
                            LogText(string.Format("{0}. Thêm mới bác sỹ thành công. ", signUser), Color.DarkBlue);
                        }
                        else
                        {
                            LogText(string.Format("{0}. Thêm mới bác sỹ không thành công. ", signUser), Color.Red);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
            }
          
        }
        private void cmdDondaban_Click(object sender, EventArgs e)
        {
            try
            {
                rtxtLogsDaBan.Clear();
                // Reset dữ liệu bảng tạm
                int i = 0, j = 0;
                Utility.ResetProgressBar(prgBar, grdDondaban.GetCheckedRows().Count(), true);
                foreach (GridEXRow row in grdDondaban.GetCheckedRows())
                {
                    string maluotKham = Utility.sDbnull(row.Cells["ma_luotkham"].Value);
                    long idBenhnhan = Utility.Int32Dbnull(row.Cells["id_benhnhan"].Value);
                    long idDonthuocTt = Utility.Int64Dbnull(row.Cells["id_donthuoc_tt"].Value, -1);
                    long idDonthuoc = Utility.Int64Dbnull(row.Cells["id_donthuoc"].Value, -1);
                    string malienthong = Utility.sDbnull(row.Cells["ma_lienthong"].Value);
                    if (string.IsNullOrEmpty(malienthong))
                    {
                        LogTextDaBan(string.Format("{0}. {1}", maluotKham, "Mã liên thông không bỏ trống"), Color.Red);
                        continue;
                    }
                    SqlQuery sqlkt = new Select().From(ThongtuDonthuoc.Schema).Where(ThongtuDonthuoc.Columns.IdDonthuocTt).IsEqualTo(idDonthuocTt).And(ThongtuDonthuoc.Columns.TrangThai).IsLessThanOrEqualTo(1);
                    if (sqlkt.GetRecordCount() > 0)
                    {
                        LogTextDaBan(string.Format("{0}. {1}", maluotKham, "Đơn thuốc chưa được gửi thành công nên không thể gửi bán"), Color.DarkBlue);
                        continue;
                    }
                    if (idDonthuocTt > 0)
                    {
                        StoredProcedure sp = SPs.ThongtuLaythongtinDonthuocDaban(idDonthuocTt, idDonthuoc, idBenhnhan, maluotKham);
                        DataTable dt = sp.GetDataSet().Tables[0];
                        if (dt.Rows.Count > 0)
                        {
                            bool ketqua = false;
                            string messga = "";
                            string data = Utility.sDbnull(dt.Rows[0]["data1"]);
                            var objthongtin = JsonConvert.DeserializeObject<capnhatsoluongban>(data);
                            bool ktra = InvalidDataDaBan(objthongtin, ref messga);
                            if (!ktra)
                            {
                                LogTextDaBan(string.Format("{0}. {1}", maluotKham, messga), Color.Red);
                                continue;
                            }
                            string response = "";
                            string result = new DuocTT27().CapnhapSoluongBan(data, ref ketqua, ref messga, ref response);
                            //log.Trace("result gui don thuoc: " + messga);
                            if (ketqua)
                            {
                                new Update(ThongtuDonthuoc.Schema)
                                    .Set(ThongtuDonthuoc.Columns.JsonMessga).EqualTo(response)
                                    .Set(ThongtuDonthuoc.Columns.JsonData).EqualTo(data)
                                    .Set(ThongtuDonthuoc.Columns.NguoiGui).EqualTo(globalVariables.UserName)
                                    .Set(ThongtuDonthuoc.Columns.NgayGui).EqualTo(THU_VIEN_CHUNG.GetSysDateTime())
                                    .Set(ThongtuDonthuoc.Columns.IpMaygui).EqualTo(THU_VIEN_CHUNG.GetMACAddress())
                                    .Set(ThongtuDonthuoc.Columns.TrangthaiDaban)
                                    .EqualTo(2) // 1: gửi không thành công, 2: Gửi thành công 
                                    .Where(ThongtuDonthuoc.Columns.IdDonthuocTt).IsEqualTo(idDonthuocTt).Execute(); 

                                row.BeginEdit();
                                row.Cells[ThongtuDonthuoc.Columns.TrangthaiDaban].Value = "2"; 
                                row.EndEdit();
                                i = i + 1;
                                LogTextDaBan(string.Format("{0}. Gửi dữ liệu thành công", maluotKham), Color.DarkBlue);
                            }
                            else
                            {
                                new Update(ThongtuDonthuoc.Schema)
                                    .Set(ThongtuDonthuoc.Columns.JsonMessga).EqualTo(response)
                                    .Set(ThongtuDonthuoc.Columns.JsonData).EqualTo(data)
                                    .Set(ThongtuDonthuoc.Columns.NguoiGui).EqualTo(globalVariables.UserName)
                                    .Set(ThongtuDonthuoc.Columns.NgayGui).EqualTo(THU_VIEN_CHUNG.GetSysDateTime())
                                    .Set(ThongtuDonthuoc.Columns.IpMaygui).EqualTo(THU_VIEN_CHUNG.GetMACAddress())
                                    .Set(ThongtuDonthuoc.Columns.TrangthaiDaban)
                                    .EqualTo(1) // 1: gửi không thành công, 2: Gửi thành công 
                                    .Where(ThongtuDonthuoc.Columns.IdDonthuocTt).IsEqualTo(idDonthuocTt).Execute();
                                LogTextDaBan(string.Format("{0}. Gửi dữ liệu không thành công", maluotKham), Color.Red);
                                j = j + 1;
                            }
                            THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Gửi thông tin đơn thuốc đã bán: {0}  - Message: {1} ", idDonthuocTt, ""), action.ConfirmData, "UI");
                        }
                        else
                        {
                            j = j + 1;
                            LogTextDaBan(string.Format("{0}. Không tồn tại dữ liệu đơn thuốc", maluotKham), Color.Red);
                        }
                    }
                    else
                    {
                        j = j + 1;
                        LogTextDaBan(string.Format("{0}. Không tồn tại dữ liệu đơn thuốc", maluotKham), Color.Red);
                    }
                    UIAction.SetValue4Prg(prgBar, 1);
                    Application.DoEvents();
                    row.IsChecked = false;
                }
                LogTextDaBan(string.Format("Tạo dữ liệu thành công {0} hồ sơ, thất bại {1} hồ sơ", i, j), Color.DarkBlue);
            }
            catch (Exception ex)
            {
                LogTextDaBan(string.Format("Lỗi khi tạo dữ liệu" + ex.Message), Color.Red);
            }
        }

        private void tabThuocQuocGia_SelectedTabChanged(object sender, Janus.Windows.UI.Tab.TabEventArgs e)
        {
            if (tabThuocQuocGia.SelectedTab == tabDonthuoc)
            {
                cmdtt27.Enabled = true;
                cmdDondaban.Enabled = false;
                cmdXuatExcel.Enabled = true;
            }
            else if (tabThuocQuocGia.SelectedTab == tabDonthuocthanhtoan)
            {
                cmdtt27.Enabled = false;
                cmdDondaban.Enabled = true;
                cmdXuatExcel.Enabled = true;
            }
            else
            {
                cmdtt27.Enabled = false;
                cmdDondaban.Enabled = false;
                cmdXuatExcel.Enabled = false;
            }
        }

        private void grdDondaban_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                long id_donthuoc = Utility.Int64Dbnull(grdDondaban.CurrentRow.Cells[KcbDonthuoc.Columns.IdDonthuoc].Value, -1);
                if (id_donthuoc > 0)
                {
                    frm_donthuoc_chitiet frm = new frm_donthuoc_chitiet("");
                    frm.txtPres_ID.Text = id_donthuoc.ToString();
                    frm.txtMaBenhChinh.Text = Utility.sDbnull(grdDondaban.CurrentRow.Cells["mabenh_chinh"].Value, "");
                    frm.txtPatientCode.Text = Utility.sDbnull(grdDondaban.CurrentRow.Cells["ma_luotkham"].Value, "");
                    frm.txtPatientName.Text = Utility.sDbnull(grdDondaban.CurrentRow.Cells["ten_benhnhan"].Value, "");
                    frm.txtYearBirth.Text = Utility.sDbnull(grdDondaban.CurrentRow.Cells["nam_sinh"].Value, "");
                    frm.txtSex.Text = Utility.sDbnull(grdDondaban.CurrentRow.Cells["gioi_tinh"].Value, "");
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
    }

    public class capnhatsoluongban
    {
        public string ma_don_thuoc { get; set; }
        public List<thongTinDonThuocDake> thong_tin_thuoc { get; set; }
        public string ma_dinh_danh_co_so_cung_ung_thuoc { get; set; }
        public string ten_co_so_cung_ung_thuoc { get; set; }
        public string so_dien_thoai_co_so_cung_ung_thuoc { get; set; }
        public string dia_chi_co_so_cung_ung_thuoc { get; set; }
        public string ma_hoa_don { get; set; }
    }
    public class thongTinDonThuocDake
    {
        public string ma_thuoc_da_ke_don { get; set; }
        public string ma_thuoc { get; set; }
        public string biet_duoc { get; set; }
        public string ten_thuoc { get; set; }
        public string don_vi_tinh { get; set; }
        public string so_luong { get; set; }
        public string cach_dung { get; set; }
    }
    public class thongtin_donthuoc
    {
        public int id_donthuoc_tt { get; set; }
        public string ma_lien_thong_bac_si { get; set; }
        public string password { get; set; }
        public string ma_lien_thong_co_so_kham_chua_benh { get; set; }
        public string loai_don_thuoc { get; set; }
        public string ma_don_thuoc { get; set; }
        public string ho_ten_benh_nhan { get; set; }
        public string ma_dinh_danh_y_te { get; set; }
        public string ma_dinh_danh_cong_dan { get; set; }
        public string ngay_sinh_benh_nhan { get; set; }
        public decimal can_nang { get; set; }
        public int gioi_tinh { get; set; }
        public string ma_so_the_bao_hiem_y_te { get; set; }
        public string thong_tin_nguoi_giam_ho { get; set; }
        public string dia_chi { get; set; }
        public List<Chan_doan> chan_doan { get; set; }
        public string luu_y { get; set; }
        public int hinh_thuc_dieu_tri { get; set; }
        public List<dot_dung_thuoc> dot_dung_thuoc { get; set; }
        public List<thong_tin_don_thuoc> thong_tin_don_thuoc { get; set; }
        public string loi_dan { get; set; }
        public string so_dien_thoai_nguoi_kham_benh { get; set; }
        public string ngay_tai_kham { get; set; }
        public string ngay_gio_ke_don { get; set; }
        public string signature { get; set; }

    }

    public class thong_tin_don_thuoc
    {
        public string ma_thuoc { get; set; }
        public string biet_duoc { get; set; }
        public string ten_thuoc { get; set; }
        public string don_vi_tinh { get; set; }
        public decimal so_luong { get; set; }
        public string cach_dung { get; set; }
    }

    public class dot_dung_thuoc
    {
        public string dot { get; set; }
        public string tu_ngay { get; set; }
        public string den_ngay { get; set; }
    }

    public class Chan_doan
    {
        public string ma_chan_doan { get; set; }
        public string ten_chan_doan { get; set; }
        public string ket_luan { get; set; }
    }
}