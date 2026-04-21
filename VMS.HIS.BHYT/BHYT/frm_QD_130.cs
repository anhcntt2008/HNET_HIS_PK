using System;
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
using NLog;
using SubSonic;
using VMS.API.Binding;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;
using SortOrder = Janus.Windows.GridEX.SortOrder;
using VNS.HIS.BusRule.Class;

namespace VMS.HIS.BHYT
{
    public partial class frm_QD_130 : Form
    {
        public delegate void AddLog(string logText, Color sActionColor);

        private const string _sNewline = "\r\n";
        private bool _bHasloaded;
        private DataSet _dtXml = new DataSet();
        private DataTable _mDtTimKiem = new DataTable();
        private string _macskcb = "27025";
        private string _sFileName;
        private string _sLocalFilePath;
        private string _sLocalPath = Application.StartupPath + "XML";
        private XmlWriter _xmlWriter917;
        private XmlWriterSettings _xmlWriterSettings;
        private Logger log;

        public frm_QD_130()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            dtToDate.Value = dtFromDate.Value = globalVariables.SysDate;
            txtMaLanKham.LostFocus += txtMaLanKham_LostFocus;
            txtMaLanKham.KeyDown += txtMaLanKham_KeyDown;
            Utility.VisiableGridEx(grdList, KcbPhieuDct.Columns.IdPhieuDct, globalVariables.IsAdmin);
            dtptungay.Value = dtpdenngay.Value = THU_VIEN_CHUNG.GetSysDateTime();
            PropertyLib._xmlproperties = PropertyLib.GetXMLProperties();
            timer1.Interval = 24*3600*100; 
            timer1.Start();
            timer2.Interval = 24 * 3600 * 100;
            timer2.Start();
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

        private void frm_Danhsach_benhnhan_inphoi_BHYT_Load(object sender, EventArgs e)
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
            if (File.Exists(Application.StartupPath + "\\PathXMLcheckin.txt"))
            {
                string readText = File.ReadAllText(Application.StartupPath + "\\PathXMLcheckin.txt");
                txtPath_checkin.Text = readText.Trim();
            }
            else
            {
                txtPath_checkin.Text = @"C:";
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
            if (chkCheckin.Checked)
            {
                TimKiemThongTin_Checkin();
            }
            else
            {
                TimKiemThongTin();
            }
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
                _mDtTimKiem =
                    SPs.SpXmlThongTuBHYT130DanhSachBenhNhan(dtFromDate.Value, dtToDate.Value,
                        Utility.sDbnull(txtMaLanKham.Text, ""), Utility.Int16Dbnull(trangthai),
                        Utility.Int32Dbnull(tinhtrang)
                        , Utility.sDbnull(chuaketthuc, 0)).GetDataSet().
                        Tables[0];
                Utility.SetDataSourceForDataGridEx(grdList, _mDtTimKiem, true, true, "1=1", "");
                Utility.SetGridEXSortKey(grdList, KcbPhieuDct.Columns.IdPhieuDct, SortOrder.Ascending);
                _bHasloaded = true;
                ModifyCommand();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }
        private void TimKiemThongTin_Checkin()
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
                _mDtTimKiem =
                    SPs.SpXmlThongTuBHYT130DanhSachBenhNhan(dtFromDate.Value, dtToDate.Value,
                        Utility.sDbnull(txtMaLanKham.Text, ""), Utility.Int16Dbnull(trangthai),
                        Utility.Int32Dbnull(tinhtrang)
                        , Utility.sDbnull(2)).GetDataSet().
                        Tables[0];
                Utility.SetDataSourceForDataGridEx(grdList, _mDtTimKiem, true, true, "1=1", "");
                Utility.SetGridEXSortKey(grdList, KcbPhieuDct.Columns.IdPhieuDct, SortOrder.Ascending);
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
                    where Utility.Int32Dbnull(daxuatxml["trangthai_xml"]) == 1
                    select daxuatxml;
                EnumerableRowCollection<DataRow> query1 = from chuaxuatxml in _mDtTimKiem.AsEnumerable()
                    where Utility.Int32Dbnull(chuaxuatxml["trangthai_xml"]) == 0
                    select chuaxuatxml;
                Utility.SetMsg(lblDaKetThuc, string.Format("Đã xuất xml: {0} ", query.Count()), true);
                Utility.SetMsg(lblChuaKetThuc, string.Format("Chưa xuất xml: {0}", query1.Count()), true);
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

        private void frm_Danhsach_benhnhan_inphoi_BHYT_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F3) cmdTimKiem.PerformClick();
            if (e.KeyCode == Keys.Escape) Close();
            if (e.KeyCode == Keys.F2)
            {
                txtMaLanKham.Focus();
                txtMaLanKham.SelectAll();
            }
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

        KCB_BHYT _kcbBhyt = new KCB_BHYT();
        private void cmdExportXML_Click(object sender, EventArgs e)
        {
            rtxtLogs.Clear();
            if (radChitiet.Checked)
            {
                try
                {
                    if(chkCheckin.Checked) // xuất dữ liệu bảng check in
                    {
                        int i = 0, j = 0;
                        Utility.ResetProgressBar(prgBar, grdList.GetCheckedRows().Count(), true);
                        foreach (GridEXRow row in grdList.GetCheckedRows())
                        {

                            string eMessga = "";
                            string maluotKham = Utility.sDbnull(row.Cells["ma_luotkham"].Value);
                            int idBenhnhan = Utility.Int32Dbnull(row.Cells["id_benhnhan"].Value);
                            string istao = Utility.sDbnull(row.Cells["IsTao"].Value);
                            if (istao != "N")
                            {
                                bool kt = _kcbBhyt.ProcessCreateXml130_Checkin(maluotKham, Utility.sDbnull(txtPath_checkin.Text.Trim()), chkGuicong.Checked, ref eMessga);
                                if (kt)
                                {
                                    new Update(XmlQD130CheckIn.Schema).Set(XmlQD130CheckIn.Columns.DaGui)
                                        .EqualTo(1).Where(XmlQD130CheckIn.Columns.MaLk).IsEqualTo(maluotKham).Execute();
                                    i = i + 1;
                                    LogText(string.Format("{0}. Xuất dữ liệu thành công bệnh nhân: {1} - {2}", maluotKham, DateTime.Now.ToString("HH:MM:ss"), eMessga),
                                        Color.DarkBlue);
                                    row.BeginEdit();
                                    row.Cells["IsTao"].Value = "S";
                                    row.Cells["dien_giai"].Value = "Tạo XML thành công";
                                    row.Cells["dien_giai"].Column.CellStyle.ForeColor = Color.Green ;
                                    row.EndEdit();
                                }
                                else
                                {
                                    j = j + 1;
                                    LogText(
                                        string.Format("{0}. Xuất dữ liệu không thành công bệnh nhân: {1} ", maluotKham, DateTime.Now.ToString("HH:MM:ss")),
                                        Color.Red);
                                }

                            }
                            else
                            {
                                j = j + 1;
                                LogText(
                                      string.Format("{0}. Bệnh nhân chưa được tạo dữ liệu", maluotKham),
                                      Color.Black);
                            }

                            UIAction.SetValue4Prg(prgBar, 1);
                            Application.DoEvents();
                            row.IsChecked = false;
                        }
                        LogText(string.Format("Tạo thành công {0} file XML, {1} không thành công!  ", i, j),
                                     Color.LightSeaGreen);
                        Utility.SetMsg(lblmsg, string.Format("Tổng số File XML là {0} file", i), false);
                    }
                    else // xuất dữ liệu bệnh nhân
                    {
                        int i = 0, j = 0;
                        Utility.ResetProgressBar(prgBar, grdList.GetCheckedRows().Count(), true);
                        foreach (GridEXRow row in grdList.GetCheckedRows())
                        {

                            string eMessga = "";
                            string maluotKham = Utility.sDbnull(row.Cells["ma_luotkham"].Value);
                            int idBenhnhan = Utility.Int32Dbnull(row.Cells["id_benhnhan"].Value);
                            string istao = Utility.sDbnull(row.Cells["IsTao"].Value);
                            if (istao != "N")
                            {
                                bool kt = _kcbBhyt.ProcessCreateXml130(maluotKham, Utility.sDbnull(txtPath.Text.Trim()), chkGuicong.Checked, ref eMessga);
                                if (kt)
                                {
                                    new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.TrangthaiXml)
                                        .EqualTo(2).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(maluotKham).Execute();
                                    i = i + 1;
                                    LogText(string.Format("{0}. Xuất dữ liệu thành công bệnh nhân: {1} - {2}", maluotKham, DateTime.Now.ToString("HH:MM:ss"), eMessga),
                                        Color.DarkBlue);
                                    row.BeginEdit();
                                    row.Cells["IsTao"].Value = "S";
                                    row.Cells["dien_giai"].Value = "Tạo XML thành công";
                                    row.Cells["dien_giai"].Column.CellStyle.ForeColor = Color.Green;
                                    row.EndEdit();
                                }
                                else
                                {
                                    j = j + 1;
                                    LogText(
                                        string.Format("{0}. Xuất dữ liệu không thành công bệnh nhân: {1} ", maluotKham, DateTime.Now.ToString("HH:MM:ss")),
                                        Color.Red);
                                }

                            }
                            else
                            {
                                j = j + 1;
                                LogText(
                                      string.Format("{0}. Bệnh nhân chưa được tạo dữ liệu", maluotKham),
                                      Color.Black);
                            }

                            UIAction.SetValue4Prg(prgBar, 1);
                            Application.DoEvents();
                            row.IsChecked = false;
                        }
                        LogText(string.Format("Tạo thành công {0} file XML, {1} không thành công!  ", i, j),
                                     Color.LightSeaGreen);
                        Utility.SetMsg(lblmsg, string.Format("Tổng số File XML là {0} file", i), false);
                    }
                    
                }
                catch (Exception ex)
                {
                    Utility.ShowMsg("Lỗi:" + ex.Message);
                }
                finally
                {
                    if (_xmlWriter917 != null)
                    {
                        _xmlWriter917.Close();
                        txtPath.Text = folderBrowserDialog1.SelectedPath;
                        var file = new StreamWriter(Application.StartupPath + "\\PathXML.txt");
                        file.WriteLine(txtPath.Text.Trim());
                        file.Close();
                    }
                }
            }
            #region Ghi File tổng hợp
            else
            {
                Utility.ResetProgressBar(prgBar, grdList.GetCheckedRows().Count(), true);
                _sLocalPath = Utility.sDbnull(PropertyLib._xmlproperties.ChonduongdanFileTonghop);
                _xmlWriterSettings = new XmlWriterSettings
                {
                    Encoding = new UnicodeEncoding(false, false),
                    Indent = true,
                    IndentChars = "\t",
                    OmitXmlDeclaration = true
                };
                if (!grdList.GetCheckedRows().Any()) return;

                _sFileName = Utility.sDbnull(_macskcb) + "_" +
                             Utility.sDbnull(DateTime.Now.ToString("yyyyMMdd")) + "_CheckOut.xml";
                string sDirectoryxml1 = _sLocalPath;
                if (!Directory.Exists(sDirectoryxml1)) Directory.CreateDirectory(sDirectoryxml1);
                _sLocalFilePath = _sLocalPath + "\\" + _sFileName;

                using (XmlWriter xmlWriter917Tonghop = XmlWriter.Create(_sLocalFilePath, _xmlWriterSettings))
                {
                    try
                    {
                        _sLocalFilePath = _sLocalPath + "\\" + _sFileName;
                        xmlWriter917Tonghop.WriteProcessingInstruction("xml",
                            string.Format("version={0}1.0{0}", ((char)34)));
                        xmlWriter917Tonghop.WriteStartElement("GIAMDINHHS");
                        xmlWriter917Tonghop.WriteStartElement("THONGTINDONVI");
                        xmlWriter917Tonghop.WriteElementString("MACSKCB", Utility.sDbnull(_macskcb));
                        xmlWriter917Tonghop.WriteEndElement();
                        xmlWriter917Tonghop.WriteStartElement("THONGTINHOSO");
                        xmlWriter917Tonghop.WriteElementString("NGAYLAP",
                            Utility.sDbnull(DateTime.Now.ToString("yyyyMMdd")));
                        xmlWriter917Tonghop.WriteElementString("SOLUONGHOSO",
                            Utility.sDbnull(grdList.GetCheckedRows().Count()));
                        xmlWriter917Tonghop.WriteStartElement("DANHSACHHOSO");
                        Utility.ResetProgressBar(prgBar, grdList.GetCheckedRows().Count(), true);
                        int i = 0;
                        foreach (GridEXRow row in grdList.GetCheckedRows())
                        {
                            string maluotKham = Utility.sDbnull(row.Cells["ma_luotkham"].Value);
                            int idBenhnhan = Utility.Int32Dbnull(row.Cells["id_benhnhan"].Value);
                            _dtXml = SPs.SpXmlThongTuBHYT917GetData(Utility.sDbnull(maluotKham)).GetDataSet();
                            //var sbXmLhoso = new StringBuilder();
                            //using (XmlWriter xmlWriter917Hoso = XmlWriter.Create(sbXmLhoso, _xmlWriterSettings))
                            //{
                            xmlWriter917Tonghop.WriteStartElement("HOSO");

                            xmlWriter917Tonghop.WriteStartElement("FILEHOSO");
                            xmlWriter917Tonghop.WriteElementString("LOAIHOSO", Utility.sDbnull("XML1"));

                            #region Ghi XML1

                            var sbXml1 = new StringBuilder();
                            using (XmlWriter xmlWriter917Xml1 = XmlWriter.Create(sbXml1, _xmlWriterSettings))
                            {
                                //Nội dung File XML số 1 
                                xmlWriter917Xml1.WriteProcessingInstruction("xml",
                                    string.Format("version={0}1.0{0}", ((char)34)));
                                xmlWriter917Xml1.WriteStartElement("TONG_HOP");
                                xmlWriter917Xml1.WriteElementString("MA_LK",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LK"]));
                                xmlWriter917Xml1.WriteElementString("STT",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["STT"]));
                                xmlWriter917Xml1.WriteElementString("MA_BN", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_BN"]));
                                xmlWriter917Xml1.WriteStartElement("HO_TEN");
                                xmlWriter917Xml1.WriteCData(Utility.sDbnull(_dtXml.Tables[0].Rows[0]["HO_TEN"]));
                                xmlWriter917Xml1.WriteEndElement();
                                //xmlWriter917Xml1.WriteElementString("HO_TEN",
                                //    string.Format("<![CDATA[{0}]]>",
                                //        Utility.sDbnull(_dtXml.Tables[0].Rows[0]["HO_TEN"])));

                                xmlWriter917Xml1.WriteElementString("NGAY_SINH",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_SINH"]));
                                xmlWriter917Xml1.WriteElementString("GIOI_TINH",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["GIOI_TINH"]));
                                xmlWriter917Xml1.WriteStartElement("DIA_CHI");
                                xmlWriter917Xml1.WriteCData(Utility.sDbnull(_dtXml.Tables[0].Rows[0]["DIA_CHI"]));
                                xmlWriter917Xml1.WriteEndElement();
                                //xmlWriter917Xml1.WriteElementString("DIA_CHI",
                                //    string.Format("<![CDATA[{0}]]>",
                                //        Utility.sDbnull(_dtXml.Tables[0].Rows[0]["DIA_CHI"])));
                                xmlWriter917Xml1.WriteElementString("MA_THE",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_THE"]));
                                xmlWriter917Xml1.WriteElementString("MA_DKBD",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_DKBD"]));
                                xmlWriter917Xml1.WriteElementString("GT_THE_TU",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["GT_THE_TU"]));
                                xmlWriter917Xml1.WriteElementString("GT_THE_DEN",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["GT_THE_DEN"]));
                                xmlWriter917Xml1.WriteElementString("MA_BENH",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_BENH"]));
                                xmlWriter917Xml1.WriteElementString("MA_BENHKHAC",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_BENHKHAC"]));
                                xmlWriter917Xml1.WriteStartElement("TEN_BENH");
                                xmlWriter917Xml1.WriteCData(Utility.sDbnull(_dtXml.Tables[0].Rows[0]["TEN_BENH"]));
                                xmlWriter917Xml1.WriteEndElement();
                                //xmlWriter917Xml1.WriteElementString("TEN_BENH",
                                //    string.Format("<![CDATA[{0}]]>",
                                //        Utility.sDbnull(_dtXml.Tables[0].Rows[0]["TEN_BENH"])));
                                xmlWriter917Xml1.WriteElementString("MA_LYDO_VVIEN",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LYDO_VVIEN"]));
                                xmlWriter917Xml1.WriteElementString("MA_NOI_CHUYEN",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_NOI_CHUYEN"]));
                                xmlWriter917Xml1.WriteElementString("MA_TAI_NAN",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_TAI_NAN"]));
                                xmlWriter917Xml1.WriteElementString("NGAY_VAO",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_VAO"]));
                                xmlWriter917Xml1.WriteElementString("NGAY_RA",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_RA"]));
                                xmlWriter917Xml1.WriteElementString("SO_NGAY_DTRI",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["SO_NGAY_DTRI"]));
                                xmlWriter917Xml1.WriteElementString("KET_QUA_DTRI",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["KET_QUA_DTRI"]));
                                xmlWriter917Xml1.WriteElementString("TINH_TRANG_RV",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["TINH_TRANG_RV"]));
                                xmlWriter917Xml1.WriteElementString("NGAY_TTOAN",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_TTOAN"]));
                                xmlWriter917Xml1.WriteElementString("MUC_HUONG",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MUC_HUONG"]));
                                xmlWriter917Xml1.WriteElementString("T_THUOC",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_THUOC"]));
                                xmlWriter917Xml1.WriteElementString("T_VTYT",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_VTYT"]));
                                xmlWriter917Xml1.WriteElementString("T_TONGCHI",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_TONGCHI"]));
                                xmlWriter917Xml1.WriteElementString("T_BNTT",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_BNTT"]));
                                xmlWriter917Xml1.WriteElementString("T_BHTT",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_BHTT"]));
                                xmlWriter917Xml1.WriteElementString("T_NGUONKHAC",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_NGUONKHAC"]));
                                xmlWriter917Xml1.WriteElementString("T_NGOAIDS",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_NGOAIDS"]));
                                xmlWriter917Xml1.WriteElementString("NAM_QT",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NAM_QT"]));
                                xmlWriter917Xml1.WriteElementString("THANG_QT",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["THANG_QT"]));
                                xmlWriter917Xml1.WriteElementString("MA_LOAI_KCB",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LOAI_KCB"]));
                                xmlWriter917Xml1.WriteElementString("MA_KHOA",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_KHOA"]));
                                xmlWriter917Xml1.WriteElementString("MA_CSKCB",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_CSKCB"]));
                                xmlWriter917Xml1.WriteElementString("MA_KHUVUC",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_KHUVUC"], "_"));
                                xmlWriter917Xml1.WriteElementString("MA_PTTT_QT",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_PTTT_QT"], "_"));
                                xmlWriter917Xml1.WriteElementString("CAN_NANG",
                                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["CAN_NANG"]));
                                xmlWriter917Xml1.WriteEndElement();
                                xmlWriter917Xml1.Flush();
                            }

                            #endregion

                            var encodingXml1 = new UnicodeEncoding();
                            string sXml1 = Convert.ToBase64String(encodingXml1.GetBytes(sbXml1.ToString()));
                            xmlWriter917Tonghop.WriteElementString("NOIDUNGFILE", sXml1);
                            xmlWriter917Tonghop.WriteEndElement(); // Đóng file hồ sơ

                            #region Ghi XML2

                            if (_dtXml.Tables[1].Rows.Count > 0)
                            {
                                xmlWriter917Tonghop.WriteStartElement("FILEHOSO");
                                xmlWriter917Tonghop.WriteElementString("LOAIHOSO", Utility.sDbnull("XML2"));
                                var sbXml2 = new StringBuilder();
                                using (XmlWriter xmlWriter917Xml2 = XmlWriter.Create(sbXml2, _xmlWriterSettings))
                                {
                                    if (_dtXml.Tables[1].Rows.Count > 0)
                                        xmlWriter917Xml2.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", ((char)34)));
                                    xmlWriter917Xml2.WriteStartElement("DSACH_CHI_TIET_THUOC");
                                    foreach (DataRow rowDichvu in _dtXml.Tables[1].Rows)
                                    {
                                        xmlWriter917Xml2.WriteStartElement("CHI_TIET_THUOC");
                                        xmlWriter917Xml2.WriteElementString("MA_LK", Utility.sDbnull(rowDichvu["MA_LK"]));
                                        xmlWriter917Xml2.WriteElementString("STT", Utility.sDbnull(rowDichvu["STT"]));
                                        xmlWriter917Xml2.WriteElementString("MA_THUOC", Utility.sDbnull(rowDichvu["MA_THUOC"]));
                                        xmlWriter917Xml2.WriteElementString("MA_NHOM", Utility.sDbnull(rowDichvu["MA_NHOM"]));
                                        xmlWriter917Xml2.WriteStartElement("TEN_THUOC");
                                        xmlWriter917Xml2.WriteCData(Utility.sDbnull(rowDichvu["TEN_THUOC"]));
                                        xmlWriter917Xml2.WriteEndElement();
                                        //xmlWriter917Xml2.WriteElementString("TEN_THUOC", string.Format("<![CDATA[{0}]]>", Utility.sDbnull(rowDichvu["TEN_THUOC"])));
                                        xmlWriter917Xml2.WriteElementString("DON_VI_TINH", Utility.sDbnull(rowDichvu["DON_VI_TINH"]));
                                        xmlWriter917Xml2.WriteStartElement("HAM_LUONG");
                                        xmlWriter917Xml2.WriteCData(Utility.sDbnull(rowDichvu["HAM_LUONG"]));
                                        xmlWriter917Xml2.WriteEndElement();
                                        //   xmlWriter917Xml2.WriteElementString("HAM_LUONG", string.Format("<![CDATA[{0}]]>", Utility.sDbnull(rowDichvu["HAM_LUONG"])));
                                        xmlWriter917Xml2.WriteElementString("DUONG_DUNG", Utility.sDbnull(rowDichvu["DUONG_DUNG"]));
                                        xmlWriter917Xml2.WriteStartElement("LIEU_DUNG");
                                        xmlWriter917Xml2.WriteCData(Utility.sDbnull(rowDichvu["LIEU_DUNG"]));
                                        xmlWriter917Xml2.WriteEndElement();
                                        //  xmlWriter917Xml2.WriteElementString("LIEU_DUNG", string.Format("<![CDATA[{0}]]>", Utility.sDbnull(rowDichvu["LIEU_DUNG"])));
                                        xmlWriter917Xml2.WriteElementString("SO_DANG_KY", Utility.sDbnull(rowDichvu["SO_DANG_KY"]));
                                        xmlWriter917Xml2.WriteElementString("SO_LUONG", Utility.sDbnull(rowDichvu["SO_LUONG"]));
                                        xmlWriter917Xml2.WriteElementString("DON_GIA", Utility.sDbnull(rowDichvu["DON_GIA"]));
                                        xmlWriter917Xml2.WriteElementString("TYLE_TT", Utility.sDbnull(rowDichvu["TYLE_TT"]));
                                        xmlWriter917Xml2.WriteElementString("THANH_TIEN", Utility.sDbnull(rowDichvu["THANH_TIEN"]));
                                        xmlWriter917Xml2.WriteElementString("MA_KHOA", Utility.sDbnull(rowDichvu["MA_KHOA"]));
                                        xmlWriter917Xml2.WriteElementString("MA_BAC_SI", Utility.sDbnull(rowDichvu["MA_BAC_SI"]));
                                        xmlWriter917Xml2.WriteElementString("MA_BENH", Utility.sDbnull(rowDichvu["MA_BENH"]));
                                        xmlWriter917Xml2.WriteElementString("NGAY_YL", Utility.sDbnull(rowDichvu["NGAY_YL"]));
                                        xmlWriter917Xml2.WriteElementString("MA_PTTT", Utility.sDbnull(rowDichvu["MA_PTTT"]));
                                        xmlWriter917Xml2.WriteEndElement();
                                    }
                                    xmlWriter917Xml2.WriteEndElement();
                                    xmlWriter917Xml2.Flush();
                                }
                                var encodingXml2 = new UnicodeEncoding();
                                string sXml2 = Convert.ToBase64String(encodingXml2.GetBytes(sbXml2.ToString()));
                                xmlWriter917Tonghop.WriteElementString("NOIDUNGFILE", sXml2);
                                xmlWriter917Tonghop.WriteEndElement();

                            #endregion

                            }

                            xmlWriter917Tonghop.WriteStartElement("FILEHOSO");
                            xmlWriter917Tonghop.WriteElementString("LOAIHOSO", Utility.sDbnull("XML3"));

                            #  region  Ghi XML3

                            var sbXml3 = new StringBuilder();
                            using (XmlWriter xmlWriter917Xml3 = XmlWriter.Create(sbXml3, _xmlWriterSettings))
                            {
                                xmlWriter917Xml3.WriteProcessingInstruction("xml",
                                    string.Format("version={0}1.0{0}", ((char)34)));
                                xmlWriter917Xml3.WriteStartElement("DSACH_CHI_TIET_DVKT");
                                foreach (DataRow rowThuoc in _dtXml.Tables[2].Rows)
                                {
                                    xmlWriter917Xml3.WriteStartElement("CHI_TIET_DVKT");
                                    xmlWriter917Xml3.WriteElementString("MA_LK",
                                        Utility.sDbnull(rowThuoc["MA_LK"]));
                                    xmlWriter917Xml3.WriteElementString("STT", Utility.sDbnull(rowThuoc["STT"]));
                                    xmlWriter917Xml3.WriteElementString("MA_DICH_VU", Utility.sDbnull(rowThuoc["MA_DICH_VU"]));
                                    xmlWriter917Xml3.WriteElementString("MA_VAT_TU", Utility.sDbnull(rowThuoc["MA_VAT_TU"]));
                                    xmlWriter917Xml3.WriteElementString("MA_NHOM",
                                        Utility.sDbnull(rowThuoc["MA_NHOM"]));
                                    xmlWriter917Xml3.WriteStartElement("TEN_DICH_VU");
                                    xmlWriter917Xml3.WriteCData(Utility.sDbnull(rowThuoc["TEN_DICH_VU"]));
                                    xmlWriter917Xml3.WriteEndElement();
                                    //xmlWriter917Xml3.WriteElementString("TEN_DICH_VU",
                                    //          string.Format("<![CDATA[{0}]]>",
                                    //    Utility.sDbnull(rowThuoc["TEN_DICH_VU"])));
                                    xmlWriter917Xml3.WriteElementString("DON_VI_TINH",
                                        Utility.sDbnull(rowThuoc["DON_VI_TINH"]));
                                    xmlWriter917Xml3.WriteElementString("SO_LUONG",
                                        Utility.sDbnull(rowThuoc["SO_LUONG"]));
                                    xmlWriter917Xml3.WriteElementString("DON_GIA",
                                        Utility.sDbnull(rowThuoc["DON_GIA"]));
                                    xmlWriter917Xml3.WriteElementString("TYLE_TT",
                                        Utility.sDbnull(rowThuoc["TYLE_TT"]));
                                    xmlWriter917Xml3.WriteElementString("THANH_TIEN",
                                        Utility.sDbnull(rowThuoc["THANH_TIEN"]));
                                    xmlWriter917Xml3.WriteElementString("MA_KHOA",
                                        Utility.sDbnull(rowThuoc["MA_KHOA"]));
                                    xmlWriter917Xml3.WriteElementString("MA_BAC_SI",
                                        Utility.sDbnull(rowThuoc["MA_BAC_SI"]));
                                    xmlWriter917Xml3.WriteElementString("MA_BENH",
                                        Utility.sDbnull(rowThuoc["MA_BENH"]));
                                    xmlWriter917Xml3.WriteElementString("NGAY_YL",
                                        Utility.sDbnull(rowThuoc["NGAY_YL"]));
                                    xmlWriter917Xml3.WriteElementString("NGAY_KQ",
                                        Utility.sDbnull(rowThuoc["NGAY_KQ"]));
                                    xmlWriter917Xml3.WriteElementString("MA_PTTT",
                                        Utility.sDbnull(rowThuoc["MA_PTTT"]));
                                    xmlWriter917Xml3.WriteEndElement();
                                }
                                xmlWriter917Xml3.WriteEndElement();
                                xmlWriter917Xml3.Flush();
                            }

                            #endregion

                            var encodingXml3 = new UnicodeEncoding();
                            string sXml3 = Convert.ToBase64String(encodingXml3.GetBytes(sbXml3.ToString()));
                            xmlWriter917Tonghop.WriteElementString("NOIDUNGFILE", sXml3);
                            xmlWriter917Tonghop.WriteEndElement();
                            xmlWriter917Tonghop.WriteEndElement(); // Đóng hồ sơ


                            new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.TrangthaiXml).EqualTo(1).Where(
                                KcbPhieuDct.Columns.IdBenhnhan)
                                .IsEqualTo(idBenhnhan)
                                .And(KcbPhieuDct.Columns.MaLuotkham)
                                .
                                IsEqualTo(maluotKham).Execute();
                            UIAction.SetValue4Prg(prgBar, 1);
                            i = i + 1;
                            LogText(string.Format("{0}. Ghi dữ liệu XML thành công bệnh nhân {1} vào File tổng hợp", i, maluotKham), Color.DarkBlue);
                            // }
                        }
                        xmlWriter917Tonghop.WriteEndElement(); // Đóng Danh sách hồ sơ
                        xmlWriter917Tonghop.WriteEndElement(); // Đóng thông tin hồ sơ
                        xmlWriter917Tonghop.WriteEndDocument();
                        xmlWriter917Tonghop.Flush();
                    }
                    catch (Exception ex)
                    {
                        log.Trace("Lỗi " + ex.Message);
                        LogText(string.Format(" Ghi dữ liệu XML không thành công bệnh nhân vào File tổng hợp"), Color.Red);
                    }
                    finally
                    {
                        if (xmlWriter917Tonghop != null)
                        {
                            xmlWriter917Tonghop.Close();
                        }
                    }
                }
            }
            #endregion 
        }
        private bool CreateTempTable(string ma_lankham, long id_benhnhan)
        {
            try
            {
                using (var sp = new TransactionScope())
                {
                    using (var sh = new SharedDbConnectionScope())
                    {
                        SPs.SpXmlThongTuBHYT130(ma_lankham, id_benhnhan).Execute();
                        sh.Dispose();
                    }
                    sp.Complete();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        private bool CreateTempTableCheckin(string ma_lankham, long id_benhnhan)
        {
            try
            {
                using (var sp = new TransactionScope())
                {
                    using (var sh = new SharedDbConnectionScope())
                    {
                        SPs.SpXmlThongTuBHYT130Checkin(ma_lankham, id_benhnhan).Execute();
                        sh.Dispose();
                    }
                    sp.Complete();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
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

        private void cmdTaoDuLieu_Click(object sender, EventArgs e)
        {
            try
            {
                rtxtLogs.Clear();
                // Reset dữ liệu bảng tạm
               
              if(chkCheckin.Checked) // tạo dữ liệu check in
                {
                    int i = 0, j = 0;
                    Utility.ResetProgressBar(prgBar, grdList.GetCheckedRows().Count(), true);
                    foreach (GridEXRow row in grdList.GetCheckedRows())
                    {
                        string maluotKham = Utility.sDbnull(row.Cells["ma_luotkham"].Value);
                        long idBenhnhan = Utility.Int32Dbnull(row.Cells["id_benhnhan"].Value);
                       
                            SPs.SpXmlThongTuBHYT130ResetCheckin(maluotKham).Execute();
                            bool kt = CreateTempTableCheckin(maluotKham, idBenhnhan);

                            if (kt)
                            {
                                i = i + 1;
                                LogText(
                                    string.Format("{0}. Insert thành công bệnh nhân vào bảng tạm: {1}",
                                        maluotKham, DateTime.Now.ToString("HH:MM:ss")), Color.DarkBlue);
                                //new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.TrangthaiXml)
                                //    .EqualTo(1)
                                //    .Where(KcbPhieuDct.Columns.MaLuotkham)
                                //    .IsEqualTo(maluotKham)
                                //    .Execute();
                                row.BeginEdit();
                            row.Cells["dien_giai"].Value = "Tạo dữ liệu thành công";
                            row.Cells["dien_giai"].Column.CellStyle.ForeColor = Color.DarkBlue;
                            row.Cells["IsTao"].Value = "Y";
                                row.EndEdit();
                            }
                            else
                            {
                                j = j + 1;
                                LogText(
                                    string.Format("{0}. Insert không thành công bệnh nhân vào bảng tạm: {1} ",
                                        maluotKham, DateTime.Now.ToString("HH:MM:ss")), Color.Red);
                            }
                       

                        UIAction.SetValue4Prg(prgBar, 1);
                        Application.DoEvents();
                        row.IsChecked = false;
                    }
                    LogText(string.Format("Tạo dữ liệu thành công {0} hồ sơ, thất bại {1} hồ sơ", i, j
                                        ), Color.DarkBlue);
                }
              else // xuất dữ liệu bệnh nhân
                {
                    int i = 0, j = 0;
                    Utility.ResetProgressBar(prgBar, grdList.GetCheckedRows().Count(), true);
                    foreach (GridEXRow row in grdList.GetCheckedRows())
                    {
                        string maluotKham = Utility.sDbnull(row.Cells["ma_luotkham"].Value);
                        long idBenhnhan = Utility.Int32Dbnull(row.Cells["id_benhnhan"].Value);
                        string maphieudongttra = Utility.sDbnull(row.Cells["ma_phieu_dct"].Value);
                        if (!string.IsNullOrEmpty(maphieudongttra))
                        {
                            SPs.SpXmlThongTuBHYT130Reset(maluotKham).Execute();
                            bool kt = CreateTempTable(maluotKham, idBenhnhan);

                            if (kt)
                            {
                                i = i + 1;
                                LogText(
                                    string.Format("{0}. Insert thành công bệnh nhân vào bảng tạm: {1}",
                                        maluotKham, DateTime.Now.ToString("HH:MM:ss")), Color.DarkBlue);
                                new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.TrangthaiXml)
                                    .EqualTo(1)
                                    .Where(KcbPhieuDct.Columns.MaLuotkham)
                                    .IsEqualTo(maluotKham)
                                    .Execute();
                                row.BeginEdit();
                                row.Cells["IsTao"].Value = "Y";
                                row.Cells["dien_giai"].Value = "Kiểm tra thành công";
                                row.Cells["dien_giai"].Column.CellStyle.ForeColor = Color.DarkBlue;
                                row.EndEdit();
                            }
                            else
                            {
                                j = j + 1;
                                LogText(
                                    string.Format("{0}. Insert không thành công bệnh nhân vào bảng tạm: {1} ",
                                        maluotKham, DateTime.Now.ToString("HH:MM:ss")), Color.Red);
                            }
                        }
                        else
                        {
                            j = j + 1;
                            LogText(
                                    string.Format("{0}. Bệnh nhân chưa được in phôi BHYT ",
                                        maluotKham), Color.Red);
                        }

                        UIAction.SetValue4Prg(prgBar, 1);
                        Application.DoEvents();
                        row.IsChecked = false;
                    }
                    LogText(string.Format("Tạo dữ liệu thành công {0} hồ sơ, thất bại {1} hồ sơ", i, j
                                        ), Color.DarkBlue);
                }
               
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

        private void mnuTaoDuLieu_Click(object sender, EventArgs e)
        {
            cmdTaoDuLieu.PerformClick();
        }

        private void mnuXuatDuLieu_Click(object sender, EventArgs e)
        {
            cmdExportXML.PerformClick();
        }

        private void mnuXuatExcel_Click(object sender, EventArgs e)
        {
            cmdXuatExcel.PerformClick();
        }

        private void mnuKiemtradulieu_Click(object sender, EventArgs e)
        {
            try
            {
                _dtCheckError = new DataTable("dtError");
                if (!_dtCheckError.Columns.Contains("ma_lk")) _dtCheckError.Columns.Add("ma_lk", typeof (string));
                if (!_dtCheckError.Columns.Contains("ho_ten")) _dtCheckError.Columns.Add("ho_ten", typeof (string));
                if (!_dtCheckError.Columns.Contains("ma_the")) _dtCheckError.Columns.Add("ma_the", typeof (string));
                if (!_dtCheckError.Columns.Contains("ma_dkkcb")) _dtCheckError.Columns.Add("ma_dkkcb", typeof (string));
                if (!_dtCheckError.Columns.Contains("gioi_tinh")) _dtCheckError.Columns.Add("gioi_tinh", typeof (string));
                if (!_dtCheckError.Columns.Contains("nam_sinh")) _dtCheckError.Columns.Add("nam_sinh", typeof (string));
                if (!_dtCheckError.Columns.Contains("dien_giai")) _dtCheckError.Columns.Add("dien_giai", typeof (string));
                if (!_dtCheckError.Columns.Contains("ma_loi")) _dtCheckError.Columns.Add("ma_loi", typeof (string));

                bool kt = true;
                Utility.ResetProgressBar(prgBar, grdList.GetCheckedRows().Count(), true);
                foreach (var row in grdList.GetCheckedRows())
                {
                      string maLk = Utility.sDbnull(row.Cells["ma_luotkham"].Value);
                      string hoTen = Utility.sDbnull(row.Cells["ten_benhnhan"].Value);
                      string namSinh = Utility.sDbnull(row.Cells["nam_sinh"].Value);
                      short gioiTinh = (short) (Utility.sDbnull(row.Cells["ten_benhnhan"].Value) == "Nam"? 2:1);
                      string matheBHYT = Utility.sDbnull(row.Cells["mathe_bhyt"].Value);
                      string maKcbbd = Utility.sDbnull(row.Cells["ma_kcbbd"].Value);
                      if (!string.IsNullOrEmpty(maLk) && THU_VIEN_CHUNG.Laygiatrithamsohethong("XML_CHECK_STRUCTURE", "1",false) == "1")
                      {
                          CheckDataError_structure(maLk, hoTen, matheBHYT, maKcbbd, gioiTinh, namSinh, "", "");
                          if (THU_VIEN_CHUNG.Laygiatrithamsohethong("XML_CHECK_DATA", "0", false) == "1")
                          {
                              CheckDataError_Data(maLk);
                          }
                      
                      }
                    row.IsChecked = false;
                    UIAction.SetValue4Prg(prgBar, 1);
                }
                FrmListError frm = new FrmListError();
                frm.dtError = _dtCheckError;
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
       
        DataTable _dtCheckError = new DataTable();

        private bool CheckDataError_structure(string maLk, string hoTen, string maThe, string maDkbd, short gioiTinh, string ngaySinh, string messge, string maloi)
        {
            DataSet ds = SPs.XmlCheckData(maLk).GetDataSet();
            // Check tong tien xml1 = xml2+ xml3  ?
            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = _dtCheckError.NewRow();
                row["ma_lk"] = maLk;
                row["ho_ten"] = hoTen;
                row["ma_the"] = maThe;
                row["ma_dkkcb"] = maDkbd;
                row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                row["nam_sinh"] = ngaySinh;
                row["dien_giai"] = "Tổng tiền trong XML1 không bằng tổng tiền trong XML2 và XML3";
                row["ma_loi"] = "1.01";
                _dtCheckError.Rows.Add(row);
                LogText(string.Format("{0}. {1}", maLk, "Tổng tiền trong XML1 không bằng tổng tiền trong XML2 và XML3"), Color.Red);
                return false;
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                DataRow row = _dtCheckError.NewRow();
                row["ma_lk"] = maLk;
                row["ho_ten"] = hoTen;
                row["ma_the"] = maThe;
                row["ma_dkkcb"] = maDkbd;
                row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                row["nam_sinh"] = ngaySinh;
                row["dien_giai"] = "Tổng tiền thuốc XML2 không bằng tiền thuốc trong XML1";
                row["ma_loi"] = "1.02";
                _dtCheckError.Rows.Add(row);
                LogText(string.Format("{0}. {1}", maLk, "Tổng tiền thuốc XML2 không bằng tiền thuốc trong XML1"), Color.Red);
                return false;
            }
            if (ds.Tables[2].Rows.Count > 0)
            {
                DataRow row = _dtCheckError.NewRow();
                row["ma_lk"] = maLk;
                row["ho_ten"] = hoTen;
                row["ma_the"] = maThe;
                row["ma_dkkcb"] = maDkbd;
                row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                row["nam_sinh"] = ngaySinh;
                row["dien_giai"] = "Tổng tiền VTYT nhóm (10,11) trong XML3 không bằng tiền VTYT trong XML1";
                row["ma_loi"] = "1.03";
                _dtCheckError.Rows.Add(row);
                LogText(string.Format("{0}. {1}", maLk, "Tổng tiền VTYT nhóm (10,11) trong XML3 không bằng tiền VTYT trong XML1"), Color.Red);
                return false;
            }
            if (ds.Tables[3].Rows.Count > 0)
            {
                
                DataRow row = _dtCheckError.NewRow();
                row["ma_lk"] = maLk;
                row["ho_ten"] = hoTen;
                row["ma_the"] = maThe;
                row["ma_dkkcb"] = maDkbd;
                row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                row["nam_sinh"] = ngaySinh;
                row["dien_giai"] = string.Format("Không tồn tại mã cơ sở khám chữa bệnh ({0}) trong hệ thống", ds.Tables[3].Rows[0]["MA_DKBD"].ToString());
                row["ma_loi"] = "1.04";
                _dtCheckError.Rows.Add(row);
                LogText(string.Format("{0}. {1}", maLk, string.Format("Không tồn tại mã cơ sở khám chữa bệnh ({0}) trong hệ thống", ds.Tables[3].Rows[0]["MA_DKBD"].ToString())), Color.Red);
                return false;
            }
            if (ds.Tables[4].Rows.Count > 0)
            {
                DataRow row = _dtCheckError.NewRow();
                row["ma_lk"] = maLk;
                row["ho_ten"] = hoTen;
                row["ma_the"] = maThe;
                row["ma_dkkcb"] = maDkbd;
                row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                row["nam_sinh"] = ngaySinh;
                row["dien_giai"] = string.Format("Mã nơi chuyển ({0}) không có trong hệ thống", ds.Tables[4].Rows[0]["MA_NOI_CHUYEN"].ToString());
                row["ma_loi"] = "1.05";
                _dtCheckError.Rows.Add(row);
                LogText(string.Format("{0}. {1}", maLk, string.Format("Mã nơi chuyển ({0}) không có trong hệ thống", ds.Tables[4].Rows[0]["MA_NOI_CHUYEN"].ToString())), Color.Red);
                return false;
            }
            if (ds.Tables[5].Rows.Count > 0)
            {
                DataRow row = _dtCheckError.NewRow();
                row["ma_lk"] = maLk;
                row["ho_ten"] = hoTen;
                row["ma_the"] = maThe;
                row["ma_dkkcb"] = maDkbd;
                row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                row["nam_sinh"] = ngaySinh;
                row["dien_giai"] = "Tỷ lệ chi trả BHYT không đúng với mức hưởng";
                row["ma_loi"] = "1.06";
                _dtCheckError.Rows.Add(row);
                LogText(string.Format("{0}. {1}", maLk, string.Format("Tỷ lệ chi trả BHYT không đúng với mức hưởng")), Color.Red);
                return false;
            }
            if (ds.Tables[6].Rows.Count > 0)
            {
                DataRow row = _dtCheckError.NewRow();
                row["ma_lk"] = maLk;
                row["ho_ten"] = hoTen;
                row["ma_the"] = maThe;
                row["ma_dkkcb"] = maDkbd;
                row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                row["nam_sinh"] = ngaySinh;
                row["dien_giai"] = "Ngày giờ vào viện không thể lớn hơn ngày ra viện";
                row["ma_loi"] = "1.07";
                _dtCheckError.Rows.Add(row);
                LogText(string.Format("{0}. {1}", maLk, string.Format("Ngày giờ vào viện không thể lớn hơn ngày ra viện")), Color.Red);
                return false;
            }
            if (ds.Tables[7].Rows.Count > 0)
            {
                DataRow row = _dtCheckError.NewRow();
                row["ma_lk"] = maLk;
                row["ho_ten"] = hoTen;
                row["ma_the"] = maThe;
                row["ma_dkkcb"] = maDkbd;
                row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                row["nam_sinh"] = ngaySinh;
                row["dien_giai"] = "Ngày thanh toán không thể nhỏ hơn ngày ra hoặc ngày vào viện";
                row["ma_loi"] = "1.08";
                _dtCheckError.Rows.Add(row);
                LogText(string.Format("{0}. {1}", maLk, string.Format("Ngày thanh toán không thể nhỏ hơn ngày ra hoặc ngày vào viện")), Color.Red);
                return false;
            }
            if (ds.Tables[8].Rows.Count > 0)
            {
                string tenDichvu = "";
                tenDichvu = ds.Tables[8].Rows.Cast<DataRow>().Aggregate("", (current, r) => current + r["TEN_DICH_VU"].ToString() + "; ");

                //foreach (DataRow r in ds.Tables[8].Rows)
                //{
                //    tenDichvu = tenDichvu + r["TEN_DICH_VU"].ToString() + "; "; 
                //}
                DataRow row = _dtCheckError.NewRow();
                row["ma_lk"] = maLk;
                row["ho_ten"] = hoTen;
                row["ma_the"] = maThe;
                row["ma_dkkcb"] = maDkbd;
                row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                row["nam_sinh"] = ngaySinh;
                row["dien_giai"] = string.Format("Dịch vụ kỹ thuật {0} chưa được phê duyệt", tenDichvu);
                row["ma_loi"] = "1.09";
                _dtCheckError.Rows.Add(row);
                LogText(string.Format("{0}. {1}", maLk, string.Format("Mã dịch vụ kỹ thuật {0} chưa được phê duyệt", tenDichvu)), Color.Red);
                return false;
            }
            if (ds.Tables[9].Rows.Count > 0)
            {
                string tenVtyt = "";
                tenVtyt = ds.Tables[9].Rows.Cast<DataRow>().Aggregate("", (current, r) => current + r["TEN_DICH_VU"].ToString() + "; ");
                DataRow row = _dtCheckError.NewRow();
                row["ma_lk"] = maLk;
                row["ho_ten"] = hoTen;
                row["ma_the"] = maThe;
                row["ma_dkkcb"] = maDkbd;
                row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                row["nam_sinh"] = ngaySinh;
                row["dien_giai"] = string.Format("VTYT {0} chưa được phê duyệt", tenVtyt);
                row["ma_loi"] = "1.10";
                _dtCheckError.Rows.Add(row);
                LogText(string.Format("{0}. {1}", maLk, string.Format("VTYT {0} chưa được phê duyệt", tenVtyt)), Color.Red);
                return false;
            }
            if (ds.Tables[10].Rows.Count > 0)
            {
                string tenThuoc = "";
                tenThuoc = ds.Tables[10].Rows.Cast<DataRow>().Aggregate("", (current, r) => current + r["TEN_DICH_VU"].ToString() + "; ");
                DataRow row = _dtCheckError.NewRow();
                row["ma_lk"] = maLk;
                row["ho_ten"] = hoTen;
                row["ma_the"] = maThe;
                row["ma_dkkcb"] = maDkbd;
                row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                row["nam_sinh"] = ngaySinh;
                row["dien_giai"] = string.Format("Thuốc {0} chưa được phê duyệt", tenThuoc);
                row["ma_loi"] = "1.05";
                _dtCheckError.Rows.Add(row);
                LogText(string.Format("{0}. {1}", maLk, string.Format("Thuốc {0} chưa được phê duyệt", tenThuoc)), Color.Red);
                return false;
            }
            return true;
        }
        private bool CheckDataError_Data(string ma_lk)
        {
            DataTable dt = new Select().From(Xml1917.Schema).Where(Xml1917.Columns.MaLk).IsEqualTo(ma_lk).ExecuteDataSet().Tables[0];
            if (dt.Rows.Count > 0)
            {
                string maThe = dt.Rows[0]["ma_the"].ToString();
                string hoTen = dt.Rows[0]["ho_ten"].ToString();
                string ngaySinh = dt.Rows[0]["ngay_sinh"].ToString().Substring(0, 4);
                short gioiTinh = Convert.ToSByte(dt.Rows[0]["gioi_tinh"]);
                string maDkbd = dt.Rows[0]["ma_dkbd"].ToString();
                string gtTheTu = dt.Rows[0]["gt_the_tu"].ToString();
                string gtTheDen = dt.Rows[0]["gt_the_den"].ToString();
                string messge = "";
                string maloi = "";
                bool ketqua = false;
                var objApiTheBhyt = new TheBHYT();
                objApiTheBhyt.maThe = maThe;
                objApiTheBhyt.hoTen = hoTen;
                objApiTheBhyt.ngaySinh = ngaySinh;
                 messge = new CheckCard_BHYT().kiemtra_thongtin_bhyt(objApiTheBhyt, ref ObjLichSuKcb2018, ref ketqua,  Guid.NewGuid().ToString());
                if (ObjLichSuKcb2018.maKetQua == "000")
                {
                    if (Convert.ToDateTime(ObjLichSuKcb2018.gtTheTu) != new DateTime(Utility.Int32Dbnull(dt.Rows[0]["gt_the_tu"].ToString().Substring(0, 4)),
                        Utility.Int32Dbnull(dt.Rows[0]["gt_the_tu"].ToString().Substring(4, 2)),
                        Utility.Int32Dbnull(dt.Rows[0]["gt_the_tu"].ToString().Substring(6, 2))))
                    {
                        DataRow row = _dtCheckError.NewRow();
                        row["ma_lk"] = ma_lk;
                        row["ho_ten"] = hoTen;
                        row["ma_the"] = maThe;
                        row["ma_dkkcb"] = maDkbd;
                        row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                        row["nam_sinh"] = ngaySinh;
                        row["dien_giai"] = messge;
                        row["ma_loi"] = "Giá trị thẻ từ chưa chính xác";
                        _dtCheckError.Rows.Add(row);
                        LogText(string.Format("{0}. {1}", ma_lk, messge), Color.Red);
                        return false;
                    }
                    if (Convert.ToDateTime(ObjLichSuKcb2018.gtTheDen) != new DateTime(Utility.Int32Dbnull(dt.Rows[0]["gt_the_den"].ToString().Substring(0, 4)),
                        Utility.Int32Dbnull(dt.Rows[0]["gt_the_den"].ToString().Substring(4, 2)),
                        Utility.Int32Dbnull(dt.Rows[0]["gt_the_den"].ToString().Substring(6, 2))))
                    {
                        DataRow row = _dtCheckError.NewRow();
                        row["ma_lk"] = ma_lk;
                        row["ho_ten"] = hoTen;
                        row["ma_the"] = maThe;
                        row["ma_dkkcb"] = maDkbd;
                        row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                        row["nam_sinh"] = ngaySinh;
                        row["dien_giai"] = messge;
                        row["ma_loi"] = "Giá trị thẻ đến chưa chính xác";
                        _dtCheckError.Rows.Add(row);
                        LogText(string.Format("{0}. {1}", ma_lk, messge), Color.Red);
                        return false;
                    }
                }
                if (ObjLichSuKcb2018.maKetQua != "000")
                {
                    DataRow row = _dtCheckError.NewRow();
                    row["ma_lk"] = ma_lk;
                    row["ho_ten"] = hoTen;
                    row["ma_the"] = maThe;
                    row["ma_dkkcb"] = maDkbd;
                    row["gioi_tinh"] = gioiTinh == 2 ? "Nữ" : "Nam";
                    row["nam_sinh"] = ngaySinh;
                    row["dien_giai"] = messge;
                    row["ma_loi"] = Utility.sDbnull(ObjLichSuKcb2018.ghiChu, "");
                    _dtCheckError.Rows.Add(row);
                    LogText(string.Format("{0}. {1}", ma_lk, messge), Color.Red);
                    return false;
                }
            }
            return true;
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
            string maLk = Utility.sDbnull(grdList.GetValue(KcbLuotkham.Columns.MaLuotkham));
            string isTao = Utility.sDbnull(grdList.GetValue("IsTao"));
            if (!string.IsNullOrEmpty(maLk) && isTao != "N")
            {
                frmViewDetail_130 frm = new frmViewDetail_130(maLk);
                frm.ShowDialog();
            }
            else
            {
                Utility.ShowMsg("Bệnh nhân chưa có dữ liệu XML");
            }
        }
        public KQLichSuKCB ObjLichSuKcb2018;
        private string maketqua = "";
        private void cmdkiemtradulieuthe_Click(object sender, EventArgs e)
        {
            Utility.ResetProgressBar(prgBar, grdList.GetCheckedRows().Count(), true);
            foreach (var row in grdList.GetCheckedRows())
            {
                bool ketqua = false;
                var objApiTheBhyt = new TheBHYT();
                objApiTheBhyt.maThe = Utility.sDbnull(row.Cells["mathe_bhyt"].Value);
                string malankham = Utility.sDbnull(row.Cells["ma_luotkham"].Value);
                objApiTheBhyt.hoTen = Utility.sDbnull(row.Cells["ten_benhnhan"].Value);
                objApiTheBhyt.ngaySinh = Utility.sDbnull(row.Cells["nam_sinh"].Value);
                string thongtin = new CheckCard_BHYT().kiemtra_thongtin_bhyt(objApiTheBhyt, ref ObjLichSuKcb2018, ref ketqua, Guid.NewGuid().ToString());
                maketqua = ObjLichSuKcb2018.maKetQua;
                if (ObjLichSuKcb2018.maKetQua == "000")
                {
                    LogText(string.Format("{0}-{1}", malankham, ObjLichSuKcb2018.ghiChu), Color.DarkBlue);
                }
                else
                {
                    LogText(string.Format("{0}-{1}", malankham, Utility.sDbnull(ObjLichSuKcb2018.ghiChu, ObjLichSuKcb2018.maKetQua)), Color.Red);
                }
                 row.IsChecked = false;
                 UIAction.SetValue4Prg(prgBar, 1);
              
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
                    string path = txtPath.Text;
                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);
                    DataTable dt = SPs.SpXmlThongTuBHYT130DanhSachBenhNhan(dtFromDate.Value, dtToDate.Value,
                        Utility.sDbnull(txtMaLanKham.Text, ""), Utility.Int16Dbnull(trangthai),
                        Utility.Int32Dbnull(tinhtrang)
                        , Utility.sDbnull(chuaketthuc, 0)).GetDataSet().
                        Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        hasSuccess = false;
                        log.Debug("________________________Begin_________________________");
                        log.Debug("Tong so: " + dt.Rows.Count + "row");
                        foreach (DataRow row in dt.AsEnumerable())
                        {
                            string eMeessga = "";
                            string maluotKham = Utility.sDbnull(row["ma_luotkham"]);
                            int idBenhnhan = Utility.Int32Dbnull(row["id_benhnhan"]);
                            log.Debug(string.Format("Ma lan kham: {0} - Ma Benh nhan: {1} ", maluotKham, idBenhnhan));
                            bool kt = _kcbBhyt.ProcessCreateTemp(maluotKham, idBenhnhan);
                            if (kt)
                            {
                                bool kttao = _kcbBhyt.ProcessCreateXml130(maluotKham, path, chkGuicong.Checked, ref eMeessga);
                                if (kttao && !chkGuicong.Checked)
                                {
                                    new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.TrangthaiXml)
                                      .EqualTo(2).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(maluotKham).Execute();
                                }
                                else
                                {
                                    
                                }
                                LogText(string.Format("{0}. Xuất dữ liệu thành công bệnh nhân: {1} - {2}", maluotKham, DateTime.Now.ToString("HH:MM:ss"), eMeessga), Color.DarkBlue);
                            }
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

        private void cmdhuyxml_Click(object sender, EventArgs e)
        {

        }

        private void cmdPath_checkin_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtPath_checkin.Text = folderBrowserDialog1.SelectedPath;
                var file = new StreamWriter(Application.StartupPath + "\\PathXMLcheckin.txt");
                file.WriteLine(txtPath_checkin.Text.Trim());
                file.Close();
            }
        }

        private void cmdOpenFolder_checkin_Click(object sender, EventArgs e)
        {
            string duongdan = File.ReadAllText(Application.StartupPath + "\\PathXMLcheckin.txt");
            if (!File.Exists(duongdan))
            {
                Process.Start("explorer.exe", duongdan);
            }
        }

        private void chkAutoSend_checkin_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoSend_checkin.Checked)
            {
                cmdTimKiem.Enabled = false;
                txtthoigian_checkin.Enabled = true;
            }
            else
            {
                cmdTimKiem.Enabled = true;
                txtthoigian_checkin.Enabled = false;
            }
            timer2.Interval = Utility.Int32Dbnull(txtthoigian_checkin.Text, 5) * 60 * 100;
            timer2.Start();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            log = LogManager.GetLogger("AutoSendXML130_Log");
            try
            {
                if (chkAutoSend_checkin.Checked && hasSuccess)
                {
                    string path = txtPath_checkin.Text;
                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);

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
                    DataTable dt =
                     SPs.Xml130LaydanhsachNguoibenh(dtFromDate.Value, dtToDate.Value,
                            Utility.Int16Dbnull(trangthai)).GetDataSet().
                             Tables[0];
            
                    if (dt.Rows.Count > 0)
                    {
                        hasSuccess = false;
                        log.Debug("________________________Begin_________________________");
                        log.Debug("Tong so: " + dt.Rows.Count + "row");
                        foreach (DataRow row in dt.AsEnumerable())
                        {
                           
                            string maluotKham = Utility.sDbnull(row["ma_luotkham"]);
                            int idBenhnhan = Utility.Int32Dbnull(row["id_benhnhan"]);
                            bool kt = CreateTempTableCheckin(maluotKham, idBenhnhan);

                            if (kt)
                            {
                                string eMessga = "";
                                bool kt1 = _kcbBhyt.ProcessCreateXml130_Checkin(maluotKham, Utility.sDbnull(txtPath_checkin.Text.Trim()), chkGuicong.Checked, ref eMessga);
                                if (kt1)
                                {
                                    new Update(XmlQD130CheckIn.Schema).Set(XmlQD130CheckIn.Columns.DaGui)
                                        .EqualTo(2).Where(XmlQD130CheckIn.Columns.MaLk).IsEqualTo(maluotKham).Execute();
                                }
                                else
                                {
                                    LogText(
                                       string.Format("{0}. Xuất dữ liệu không thành công bệnh nhân: {1} ", maluotKham, DateTime.Now.ToString("HH:MM:ss")),
                                       Color.Red);

                                }
                            }

                        }

                    }
                    log.Debug("________________________End_________________________");
                    cmdTimKiem.PerformClick();
                }
                hasSuccess = true;
            }



            catch (Exception ex)
            {
                log.Trace(ex.Message);
            }
        }
        private void SetDataSourceGridEx(DataTable dt, GridEX gridEx)
        {
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                GridEXColumn grdCol = new GridEXColumn(dt.Columns[i].ColumnName);
                if (!gridEx.RootTable.Columns.Contains(grdCol))
                {
                    gridEx.RootTable.Columns.Add(grdCol);
                }
                //grdList.RootTable.Columns[grdCol.Key].AggregateFunction = AggregateFunction.ValueCount;
            }
            gridEx.DataSource = dt;
            gridEx.AutoSizeColumns();
        }
        private void cmdExportData_Click(object sender, EventArgs e)
        {
            try
            {
                grdData.RootTable.Columns.Clear();
                DataTable dtData = SPs.SpXmlLaydulieuXml130(dtptungay.Value, dtpdenngay.Value).GetDataSet().Tables[0];
                if (dtData.Rows.Count > 0)
                {
                    SetDataSourceGridEx(dtData, grdData);
                }
                if (grdData.RowCount <= 0)
                {
                    Utility.ShowMsg("Không có dữ liệu", "Thông báo");
                    grdData.Focus();
                    return;
                }
                ExcelUtlity.ExportGridEx(grdData);
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
            }
        }
    }
}