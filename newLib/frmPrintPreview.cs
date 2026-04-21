using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.security;
using newLib;
using Newtonsoft.Json;
using NLog;
using NPOI.HSSF.Record.Formula.Functions;
using Org.BouncyCastle.Security;
using SubSonic;
using Telerik.WinControls.UI;
using Telerik.Windows.Documents.Fixed.FormatProviders.Pdf;
using Telerik.Windows.Documents.Fixed.Model;
using Microsoft.VisualBasic;
using VNS.HIS.DAL;
using VNS.Properties;

namespace VNS.Libs
{
    public partial class frmPrintPreview : Form
    {
        public string mv_sReportFileName { get; set; }
        public string mv_sReportCode { get; set; }
        ReportDocument RptDoc;
        string errTrinhky = "";
        //private bool MustCreate;
        //private string RType;
        //private bool OE;
        //private bool bSetMargin = false;
        //private int TopMargin;
        //private int LeftMargin;
        //private int BottomMargin;
        //private int RightMargin;
        //private DataRow ORow;
        //private DataRow ERow;
        public int vPageCopy = 1;
        public DateTime NGAY = globalVariables.SysDate;
        private PageMargins margins;
        private bool bCanhLe = false;
        cls_SignInfor _mvONguoiKy;
        ParameterField _mvORptFieldObj;
        ParameterFields mv_oRptPara;
        bool mv_bNgayQToan = false;
        private Logger log;
        private bool PrintCopy = true;
        bool mv_bAdded = false;
        public bool AutoClose = false; 
        private bool _isSignPdf = false;
        private KcbLuotkham objLuotkham = null;
        private string _soPhieu = "";
        private SysReport _objReport;
        public frmPrintPreview()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            cmdTrinhKy.Visible = false;
            this.crptViewer.ShowRefreshButton = true;
            InitializeEvents();
           
        }
        private bool DeleteFile(FileData objFileData)
        {
            try
            {
                string url = globalVariables.FileWebPath;
                string apiLink = url + "/api/File/DeleteFileResult";
                const string contentType = "application/json";
                const string meThod = "POST";
                string stringData = JsonConvert.SerializeObject(objFileData);
                string result = CreateRequest.WebRequest(apiLink, stringData, "", meThod, contentType);
                if (!string.IsNullOrEmpty(result))
                {
                    var response = JsonConvert.DeserializeObject<ResponseFile>(result);
                    if (response != null && response.IsSuccess)
                    {
                        return true;
                    }
                    else
                    {
                        log.Trace(result);
                        return false;
                    }
                }
                else
                {
                    log.Trace("result is null ");
                    return false;
                }

            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
                return false;
            }
        }

        private bool WriteFileData(FileData objFileData)
        {
            try
            {
                string url = globalVariables.FileWebPath;
                string apiLink = url + "/api/File/WriteFileResult";
                const string contentType = "application/json";
                const string meThod = "POST";
                string stringData = JsonConvert.SerializeObject(objFileData);
                string result = CreateRequest.WebRequest(apiLink, stringData, "", meThod, contentType);
                if (!string.IsNullOrEmpty(result))
                {
                    var response = JsonConvert.DeserializeObject<ResponseFile>(result);
                    if (response != null && response.IsSuccess)
                    {
                        return true;
                    }
                    else
                    { 
                        log.Trace(result);
                        return false;
                    }
                }
                else
                {
                    log.Trace("result is null ");
                    return false;
                }
               
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
                return false;
            }
        }


        private FileDetail GetFileData(FileData objFileData)
        {
            FileDetail objFileDetail = new FileDetail();
            try
            { 
                string url = globalVariables.FileWebPath;
                string apiLink = url + "/api/File/GetFileResult";
                const string contentType = "application/json";
                const string meThod = "POST";
                string stringData = JsonConvert.SerializeObject(objFileData);
                string result = CreateRequest.WebRequest(apiLink, stringData, "", meThod, contentType);
                log.Trace(result);
                byte[] bytesFile = null;
                if (!string.IsNullOrEmpty(result))
                {
                    var response = JsonConvert.DeserializeObject<ResponseFile>(result);
                    if (response != null)
                    {
                        objFileDetail = JsonConvert.DeserializeObject<FileDetail>(response.data.ToString());
                    }
                }
                return objFileDetail;
            }
            catch (Exception ex)
            {
                return objFileDetail;
            }
        }

        private void LoadWwebPath()
        {
        
            if (string.IsNullOrEmpty(globalVariables.FileWebPath))
            {
                var objWebPath = new Select().From(SysWebServicePath.Schema)
                  .Where(SysWebServicePath.Columns.WebPathCode)
                  .IsEqualTo(globalVariables.FileWebCode).ExecuteSingle<SysWebServicePath>();
                if (objWebPath != null)
                    globalVariables.FileWebPath = objWebPath.WebPathName;
            }
            log.Trace("Load URL FILE DATA = " + globalVariables.FileWebPath);
        }

        public frmPrintPreview(string formTitle, ReportDocument rptDoc, bool pvBSetContent, bool pvBDisplayPrintButton)
        {
            //This call is required by the Windows Form Designer.
            InitializeComponent();
            Utility.SetVisualStyle(this);
            log = LogManager.GetCurrentClassLogger();
            this.Text = formTitle;
            this.RptDoc = rptDoc;
            cmdTrinhKy.Visible = pvBSetContent;
            this.crptViewer.ShowRefreshButton = false;
            this.crptViewer.ShowPrintButton = pvBDisplayPrintButton;
            InitializeEvents();
            CauHinh();
        }
        //private Logger log;
        public frmPrintPreview(string formTitle, ReportDocument rptDoc, bool pvBSetContent, bool pvBDisplayPrintButton, KcbLuotkham _objLuotkham, string soPhieu, bool isSignPdf)
        {

            //This call is required by the Windows Form Designer.
            InitializeComponent();
            Utility.SetVisualStyle(this);
            log = LogManager.GetCurrentClassLogger();
            this.Text = formTitle;
            this.RptDoc = rptDoc;
            cmdTrinhKy.Visible = pvBSetContent;
            this.crptViewer.ShowRefreshButton = false;
            this.crptViewer.ShowPrintButton = pvBDisplayPrintButton;
            InitializeEvents();
            _isSignPdf = isSignPdf;
            _soPhieu = soPhieu;
            objLuotkham = _objLuotkham;
            LoadWwebPath();
            CauHinh();
        }
        int printype = 0;//0: Máy in biên lai,phiếu CLS, Đơn thuốc;1=Máy in hóa đơn;2=Máy in phiếu KCB
        public void SetDefaultPrinter(string printerName,int printype)
        {
            this.printype = printype;
            bool _found = false;
            for (int i = 0; i <= cboPrinter.Items.Count - 1; i++)
            {
                if (Utility.DoTrim(cboPrinter.Items[i].Text).ToUpper() == Utility.DoTrim(printerName).ToUpper())
                {
                    _found = true;
                    cboPrinter.SelectedIndex = i;
                    return;
                } 
            }
            if (!_found)
            {
                cboPrinter.Text = @"Chọn máy in";
                cboPrinter.SelectedIndex = -1;
            }
        }
        public void SetDefaultPrinter(string printerName, int printype,int numofcopies)
        {
            this.printype = printype;
            txtCopyPage.Text = numofcopies.ToString();
            bool _found = false;
            try
            {
                for (int i = 0; i <= cboPrinter.Items.Count - 1; i++)
                    if (Utility.DoTrim(cboPrinter.Items[i].Text).ToUpper() == Utility.DoTrim(printerName).ToUpper())
                    {
                        _found = true;
                        cboPrinter.SelectedIndex = i;
                        return;
                    }
                if (!_found)
                {
                    cboPrinter.Text = @"Chọn máy in";
                    cboPrinter.SelectedIndex = -1;
                }
            }
            catch
            {
            }
        }
        private void CauHinh()
        { 
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            LoadLaserPrinters();
            _vHasloaded = true;
        }
        private void InitializeEvents()
        {
            cmdTrinhKy.Click += new EventHandler(cmdTrinhKy_Click);
            cmdExcel.Click += new EventHandler(cmdExcel_Click);
            this.Load += new EventHandler(frmPrintPreview_Load);
            this.KeyDown += new KeyEventHandler(frmPrintPreview_KeyDown);

        }
        private void frmPrintPreview_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) this.Close();

            if (e.Modifiers == Keys.Control && e.KeyCode == Keys.P)
            {
                if (PrintCopy)
                    cmdPrint.PerformClick();
                else
                    crptViewer.PrintReport();
                return;
            }
            if (e.Control && (e.KeyCode == Keys.E || e.KeyCode == Keys.S))
            {
                cmdExcel.PerformClick();
                return;
            }
        }
        private byte[] _selectedPdfBytes;
        private string path = Application.StartupPath + "/PDFFile";
        private RadFixedDocument _document;

        private void LoadPdfFile(string _path)
        {
            _selectedPdfBytes = File.ReadAllBytes(_path);
            var stream = new MemoryStream(_selectedPdfBytes);
             _document = new PdfFormatProvider().Import(stream); 
            this.radPdfViewer1.LoadDocument(stream);
        }

        private string duong_dan = "";
        private long id_File = -1;
        private void frmPrintPreview_Load(object sender, System.EventArgs e)
        {
            try
            {
                crptViewer.ReportSource = RptDoc;
                 _objReport =
                    SPs.SysGetReportByReportCode(mv_sReportCode).ExecuteTypedList<SysReport>().FirstOrDefault();
                reportTitle1.Init(mv_sReportCode);
                if (_isSignPdf)
                {
                    tabinphieu.SelectedTab = tabPdf;
                }
                else
                {
                    tabinphieu.SelectedTab = tabReport;
                }
                addTrinhKy_OnFormLoad();
                if (_isSignPdf)
                {
                    string reportName = "";
                    if (_objReport != null  && objLuotkham != null)
                    {
                        duong_dan = string.Format("{0}/{1}/{2}/{3}", objLuotkham.NgayTiepdon.ToString("yyyy"),
                               objLuotkham.NgayTiepdon.ToString("MM"), objLuotkham.NgayTiepdon.ToString("dd"),
                               objLuotkham.MaLuotkham);
                        if (!Directory.Exists(string.Format("{0}/{1}", path, duong_dan)))
                        {
                            Directory.CreateDirectory(string.Format("{0}/{1}", path, duong_dan));
                        }
                        string pathFile = string.Format(@"{0}/{1}/{2}_{3}.pdf", path, duong_dan,
                            mv_sReportCode, _soPhieu);
                            reportName = Utility.sDbnull(_objReport.FileRieng, "") == ""
                            ? Utility.sDbnull(_objReport.FileChuan, "")
                            : Utility.sDbnull(_objReport.FileRieng, "");

                        KcbThongtinFile objThongtinFile =
                            SPs.FileLaythongtinFile(objLuotkham.MaLuotkham, _objReport.MaBaocao, reportName, _soPhieu)
                                .ExecuteTypedList<KcbThongtinFile>()
                                .FirstOrDefault();
                        if (objThongtinFile != null)
                        {
                            id_File = Utility.Int64Dbnull(objThongtinFile.IdFile);
                            var objFileData = new FileData();
                            objFileData.FilePath = Utility.sDbnull(objThongtinFile.DuongdanDaky,
                                objThongtinFile.DuongDan);
                            objFileData.FileName = Utility.sDbnull(objThongtinFile.ReportName);
                            objFileData.FileGroup = Utility.sDbnull(objThongtinFile.MaPhieu);
                            FileDetail objFileDetail = GetFileData(objFileData);
                            if (objFileDetail != null)
                            {
                                var stream = new MemoryStream(objFileDetail.fileByte);
                                _document = new PdfFormatProvider().Import(stream);
                                this.radPdfViewer1.LoadDocument(stream);
                                File.WriteAllBytes(pathFile,objFileDetail.fileByte);
                            }
                        }
                        else
                        {
                           
                            RptDoc.ExportToDisk(ExportFormatType.PortableDocFormat, pathFile);
                            radPdfViewer1.PdfViewerElement.AllowSignSignatureDialog = false;
                            radPdfViewer1.PdfViewerElement.AllowSignatureDialog = false;
                            LoadPdfFile(pathFile);
                            if (_objReport != null && _objReport.IsSign == 1 && objLuotkham != null)
                            {

                                // update trạng thái 
                                new Update(KcbThongtinFile.Schema)
                                    .Set(KcbThongtinFile.Columns.TrangThai).EqualTo(1)
                                    .Where(KcbThongtinFile.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham)
                                    .And(KcbThongtinFile.Columns.ReportCode).IsEqualTo(_objReport.MaBaocao)
                                    .And(KcbThongtinFile.Columns.ReportName).IsEqualTo(reportName)
                                    .And(KcbThongtinFile.Columns.IdPhieu).IsEqualTo(_soPhieu)
                                    .Execute();
                                // tiep tuc insert thong tin File 
                                var objFile = new KcbThongtinFile();
                                objFile.MaLuotkham = objLuotkham.MaLuotkham;
                                objFile.ReportCode = _objReport.MaBaocao;
                                objFile.ReportName = reportName;
                                objFile.IdPhieu = _soPhieu;
                                objFile.MaPhieu = "FILE";
                                objFile.DuongDan = string.Format(@"{0}/{1}_{2}.pdf", duong_dan, mv_sReportCode, _soPhieu);
                                objFile.TrangThai = 0;
                                objFile.NguoiTao = globalVariables.UserName;
                                objFile.NgayTao = globalVariables.SysDate;
                                objFile.MotaThem = _soPhieu;
                                objFile.IsNew = true;
                                objFile.Save();
                                id_File = objFile.IdFile;
                            }
                        }
                    }
                  
                  
                }
                else
                {
                    cmdPrint.Focus();
                }
                //CleanTemporaryFolders(); 
             
                if (AutoClose) this.Close();
            }
            catch (Exception ex)
            { 
                Utility.ShowMsg(ex.Message);
            }
            
        }
        void LoadPrintNumberByReportCode()
        {
            try
            {
                if(Utility.Laygiatrithamsohethong("PRINTSOLUONGTHEOMAY_NGUOISUDUNG","1",true) == "1")
                {
                    string userPrintNumberFile = Application.StartupPath + @"\UserPrintNumber\" + globalVariables.UserName + "_" + mv_sReportFileName + ".txt";
                    if (File.Exists(userPrintNumberFile))
                    {
                        txtCopyPage.Text = File.ReadAllText(userPrintNumberFile);
                    }
                    else
                    {
                        txtCopyPage.Text = "1";
                    }
                }
                else
                {
                    SysReport objReport = new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(mv_sReportCode).ExecuteSingle<SysReport>();
                    if (objReport != null)
                        txtCopyPage.Text = Utility.Int16Dbnull(objReport.PrintNumber, 1).ToString();
                    else
                    {
                        DataTable dtReports = SPs.SysGetReport(mv_sReportFileName).GetDataSet().Tables[0];
                        if (dtReports != null && dtReports.Rows.Count > 0)
                            txtCopyPage.Text = Utility.Int16Dbnull(dtReports.Rows[0][SysReport.Columns.PrintNumber], 1).ToString();
                        else
                            txtCopyPage.Text = "1";
                    }
                }
                
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
            }
        }
        public static string GetFirstValueFromFile(string fileName)
        {
            try
            {
                if (!File.Exists(fileName)) return "-1";
                using (StreamReader _Reader = new StreamReader(fileName))
                {
                    object obj = _Reader.ReadLine();
                    if (obj == null) return "-1";
                    return obj.ToString().Trim();
                }
                return "-1";
            }
            catch
            {
                return "-1";
            }
        }
        public void Hide_Control()
        {
            cmdTrinhKy.Visible = false;
        }
        private void cmdTrinhKy_Click(object sender, System.EventArgs e)
        {
            addTrinhKy_OnButtonClick();
        }

        public void addTrinhKy_OnFormLoad()
        {
            try
            {
                LoadPrintNumberByReportCode();
                _mvORptFieldObj = GetTrinhky(this.crptViewer.ParameterFieldInfo);
                _mvONguoiKy = new cls_SignInfor(string.IsNullOrEmpty(mv_sReportFileName) ? RptDoc.ToString() : mv_sReportFileName, "");
                if (_mvONguoiKy != null)
                {
                    if (_mvONguoiKy._TonTai)
                    {
                        Text += @" Ton tai TK";
                        SetParamAgain();
                    }
                    else
                    {
                        Text += @" Ko Ton tai TK";
                        Utility.SetParameterValue(RptDoc, "txtTrinhky", "");
                    }
                }
                else
                {
                    Utility.ShowMsg("Không trình ký");
                }
                crptViewer.ReportSource = RptDoc;
            }
            catch (Exception ex)
            {
                Utility.CatchException("addTrinhKy_OnFormLoad-->", ex);
                this.cmdTrinhKy.Visible = false;
            }
        }
       
        public void addTrinhKy_OnButtonClick()
        {
            if (_mvORptFieldObj == null)
            {
                Utility.ShowMsg("Hệ thống không phát hiện trình ký trên báo cáo này. Mời bạn kiểm tra lại");
                return;
            }

            try
            {
                var svFTuyChonKy = new frm_SignInfor();
                svFTuyChonKy.txtBaoCao.Text = Utility.DoTrim(_mvONguoiKy.mv_TEN_BIEUBC) == "" ? mv_sReportFileName : Utility.DoTrim(_mvONguoiKy.mv_TEN_BIEUBC);
                svFTuyChonKy.txttenbaocao.Text = _objReport != null ? Utility.sDbnull(_objReport.FileRieng) == "" ? Utility.sDbnull(_objReport.FileChuan) : Utility.sDbnull(_objReport.FileRieng) 
                                                                    : svFTuyChonKy.txtBaoCao.Text;
                svFTuyChonKy.txtTrinhky.Rtf = _mvONguoiKy.mv_NOI_DUNG;
                svFTuyChonKy.mv_sFontName = _mvONguoiKy.mv_FONT_CHU;
                svFTuyChonKy.mv_sFontSize = _mvONguoiKy.mv_CO_CHU.ToString();
                svFTuyChonKy.mv_sFontStyle = _mvONguoiKy.mv_KIEU_CHU;
                svFTuyChonKy.ShowDialog();
                if (svFTuyChonKy.mv_bChapNhan)
                {
                    this._mvONguoiKy.mv_TEN_BIEUBC = svFTuyChonKy.txtBaoCao.Text.Trim();
                    if (!mv_bAdded)
                    {
                        this._mvONguoiKy.mv_NOI_DUNG = svFTuyChonKy.txtTrinhky.Rtf;
                    }
                    else
                    {
                        this._mvONguoiKy.mv_NOI_DUNG = svFTuyChonKy.txtTrinhky.Rtf;
                    }
                    if (svFTuyChonKy.chkGhiLai.Checked == true)
                    {
                        this._mvONguoiKy.updateRPTtoDB();
                    }
                    SetParamAgain();
                   
                    this.crptViewer.ReportSource = RptDoc;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ ex.Message);
            }
        }
        ParameterField GetTrinhky(ParameterFields p)
        {
            try
            {
                
                for (int i = 0; i <= p.Count - 1; i++)
                {
                    if (Utility.DoTrim( p[i].ParameterFieldName.ToUpper()) == "txtTrinhky".ToUpper())
                    {
                        this.Text = this.Text + @" Có TK";
                        return p[i];
                    }

                }
                this.Text = this.Text + @"- Không có TK";
                return null;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("GetTrinhky-->" + ex.Message);
                return null;
            }
        }
        private void SetParamAgain()
        {
            if (_mvONguoiKy!=null)
            {
                string noidungTk = _mvONguoiKy.mv_NOI_DUNG;
                noidungTk = noidungTk.Replace("&DIADIEM", Utility.GetRtfUnicodeEscapedString(Utility.Laygiatrithamsohethong("DIA_DIEM", "Địa điểm", false)));
                noidungTk = noidungTk.Replace("&NHANVIEN", Utility.GetRtfUnicodeEscapedString(globalVariables.gv_strTenNhanvien));
                noidungTk = noidungTk.Replace("&NGAYIN", Utility.GetRtfUnicodeEscapedString(Utility.FormatDateTimeWithLocation(globalVariables.SysDate, globalVariables.gv_strDiadiem)));
                noidungTk = noidungTk.Replace("&NGUOIIN", Utility.GetRtfUnicodeEscapedString(globalVariables.gv_strTenNhanvien));
                noidungTk = noidungTk.Replace("&PHUT", Strings.Right("0" + NGAY.Minute, 2))
                        .Replace("&GIO", Strings.Right("0" + NGAY.Hour, 2)).Replace("&NGAY", Strings.Right("0" + NGAY.Day.ToString(), 2)).Replace("&THANG", Strings.Right("0" + NGAY.Month.ToString(), 2)).Replace("&NAM", NGAY.Year.ToString());
                Utility.SetParameterValueNoCheckExists(RptDoc, "txtTrinhky", noidungTk);
            }
        }
        private void cmdExcel_Click(object sender, EventArgs e)
        {
            try
            {
                var saveFileDlg = new SaveFileDialog();
                saveFileDlg.Title = @"VSS-->Save to Excel file";
                saveFileDlg.Filter = @"Excel files|*.XLS";
                if (saveFileDlg.ShowDialog() == DialogResult.OK)
                {
                    string sFileName = saveFileDlg.FileName;
                    if (sFileName.Contains(".XLS"))
                    {
                    }
                    else
                    {
                        sFileName += ".XLS";
                    }
                    this.Text = @"Đang lưu dữ liệu ra file: " + sFileName;
                    RptDoc.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.Excel, sFileName);
                    this.Text = @"In dữ liệu";
                    if (Utility.AcceptQuestion("Đã xuất dữ liệu thành công ra file Excel ở đường dẫn: " + sFileName + Constants.vbCrLf + "Bạn có muốn mở file Excel ra xem không?", "Thông báo", true))
                    {
                        Process.Start(sFileName);
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        void LoadLaserPrinters()
        {
            try
            {
                cboPrinter.Items.Clear();
                cboPrint2.Items.Clear();
                for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
                {
                    String pkInstalledPrinters = PrinterSettings.InstalledPrinters[i];
                    cboPrinter.Items.Add(pkInstalledPrinters);
                    cboPrint2.Items.Add(pkInstalledPrinters);
                }
            }
            catch(Exception ex)
            {
                log.Trace(ex.Message);
            }
            finally
            {
                if (cboPrinter.Items.Count <= 0)
                    Utility.ShowMsg("no printers found on your computer", "warning");
                cboPrinter.Text = PropertyLib._MayInProperties.Tenmayincuoicung;
                cboPrint2.Text = PropertyLib._MayInProperties.Tenmayincuoicung;
            }
        }
        private void cmdPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.Int32Dbnull(txtCopyPage.Text) <= 0)
                {
                    txtCopyPage.Focus();
                    txtCopyPage.SelectAll();
                    txtCopyPage.Text = "1";
                    return;
                }
                WritePrintNumber(txtCopyPage.Text);
                log.Trace(DateTime.Now.ToString);
                if (cboPrinter.SelectedIndex > -1)
                {
                    RptDoc.PrintOptions.PrinterName = cboPrinter.Text;
                    log.Trace(DateTime.Now.ToString);
                    RptDoc.PrintToPrinter(Utility.Int32Dbnull(txtCopyPage.Text, 1), true, 0, 0);
                    log.Trace(DateTime.Now.ToString);
                    switch (printype)
                    {
                        case 0:
                            PropertyLib._MayInProperties.TenMayInBienlai = cboPrinter.Text;
                            break;
                        case 1:
                            PropertyLib._MayInProperties.TenMayInHoadon = cboPrinter.Text;
                            break;
                        case 2:
                            PropertyLib._MayInProperties.TenMayInPhieuKCB = cboPrinter.Text;
                            break;
                        default:
                            PropertyLib._MayInProperties.TenMayInBienlai = cboPrinter.Text;
                            break;
                    }
                    PropertyLib.SaveProperty(PropertyLib._MayInProperties);
                    log.Trace(DateTime.Now.ToString);
                    this.Close();
                }
                else
                {
                    Utility.ShowMsg("Bạn cần chọn máy in", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
            }
        }
          void WritePrintNumber(string number)
        {
            try
            {

                string userPrintNumberFile = Application.StartupPath + @"\UserPrintNumber\" + globalVariables.UserName + "_" + mv_sReportFileName + ".txt";
                string parentFolder = Path.GetDirectoryName(userPrintNumberFile);
                File.Delete(userPrintNumberFile);
                if (parentFolder != null && !Directory.Exists(parentFolder)) Directory.CreateDirectory(parentFolder);
                bool isAppend = File.Exists(userPrintNumberFile);
                using (var writer = new StreamWriter(userPrintNumberFile, isAppend))
                {
                    writer.WriteLine(number);
                    writer.Flush();
                    writer.Close();
                }
            }
            catch(Exception ex)
            {
                log.Trace(ex.Message);
            }

        }
        /// <summary>
        /// hàm thực hiện việc 
        /// </summary>
        private void CleanTemporaryFolders()
        {
            try
            {
                String tempFolder = Environment.ExpandEnvironmentVariables("%TEMP%");
                EmptyFolderContents(tempFolder);
                return;
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
            }
        }
        private void EmptyFolderContents(string folderName)
        {
            foreach (string folder in Directory.GetDirectories(folderName))
            {
                try
                {
                    Directory.Delete(folder, true);
                }
                catch (Exception excep)
                {
                    Debug.WriteLine(excep);
                }
            }
            foreach (string file in Directory.GetFiles(folderName))
            {
                try
                {
                    File.Delete(file);
                }
                catch (Exception excep)
                {
                    Debug.WriteLine(excep);
                }
            }
        }
        private void txtCopyPage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) cmdPrint.Focus();
        }

        private void frmPrintPreview_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                var directory = new DirectoryInfo(string.Format("{0}/{1}", path, duong_dan));
                FileInfo[]  fileinfo = directory.GetFiles();
                foreach (FileInfo fileDetail in fileinfo)
                {
                    FileData objFileData = new FileData();
                    objFileData.FileGroup = "FILE";
                    objFileData.FileName = fileDetail.Name;
                    objFileData.FilePath = duong_dan;
                    objFileData.FileBase64 = Convert.ToBase64String(_selectedPdfBytes,0, _selectedPdfBytes.Length,
                                Base64FormattingOptions.InsertLineBreaks);  
                    bool kt = WriteFileData(objFileData);
                    if (kt)
                    {
                        fileDetail.Delete();
                        log.Trace(string.Format("Push File Success: Thông tin của bệnh nhân {0}  với id File {1}", objLuotkham.MaLuotkham, id_File));
                    }
                    else
                    {
                        fileDetail.Delete();
                        new Delete().From(KcbThongtinFile.Schema)
                            .Where(KcbThongtinFile.Columns.IdFile).IsEqualTo(id_File).Execute();
                        log.Trace(string.Format("Push File Error: Thông tin của bệnh nhân {0}  với id File {1}", objLuotkham.MaLuotkham, id_File));
                    }
                }
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
            }
            finally
            { 
                Dispose();
                Utility.FreeMemory(RptDoc);
            }
          

        }

        private bool _vHasloaded = false;
        void SaveDefaultPrinter()
        {
            try
            {
                PropertyLib._MayInProperties.Tenmayincuoicung = Utility.sDbnull(cboPrinter.Text);
                PropertyLib.SaveProperty(PropertyLib._MayInProperties);

            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi khi lưu trạng thái-->" + ex.Message);
            }
        }

        private void cboPrinter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_vHasloaded) return;
             SaveDefaultPrinter();
        }

        private void cmdCalculator_Click(object sender, EventArgs e)
        {
            Utility.OpenProcess("Calc");
        }
      
        private void radPdfViewer1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                var mouseLocation = ((MouseEventArgs)e).Location;
                var a = radPdfViewer1.ElementTree.GetElementAtPoint(mouseLocation);
                if (a is RadFixedPageElement)
                {
                    var element = (RadFixedPageElement)a;
                    if (element != null)
                    {
                        //Utility.ShowMsg(string.Format("X: {0} ; Y: {1}", mouseLocation.X, mouseLocation.Y));
                        var tt = element.TotalTransform;
                        tt.Scale(radPdfViewer1.ScaleFactor, radPdfViewer1.ScaleFactor);
                        tt.Invert();
                        var c = element.DesiredSize.Width / radPdfViewer1.ScaleFactor;
                        var d = element.DesiredSize.Height / radPdfViewer1.ScaleFactor;
                        var page = element.Page.PageNo;
                        var pointInDoc = tt.TransformPoint(mouseLocation);
                        var lstSignatureLocation = new List<DigitalSignatureLocation>();
                        var location = new DigitalSignatureLocation();
                        location.pageSign = page;
                        var startX = Convert.ToInt32((pointInDoc.X - PropertyLib._SignProperties.startX) * 72 / 96);
                        var startY = Convert.ToInt32((d - pointInDoc.Y + PropertyLib._SignProperties.startY) * 72 / 96);
                        var endX = Convert.ToInt32((pointInDoc.X + PropertyLib._SignProperties.endX) * 72 / 96);
                        var endY = Convert.ToInt32((d - (pointInDoc.Y + PropertyLib._SignProperties.endY)) * 72 / 96);
                        location.StartX = startX;
                        location.StartY = startY;
                        location.EndX = endX;
                        location.EndY = endY;
                        lstSignatureLocation.Add(location);
                        string pathFile = string.Format(@"{0}/{1}/{2}_{3}.pdf", path,duong_dan, mv_sReportCode,_soPhieu);
                        string newFilePdf = pathFile.ToLower().Replace(".pdf", "_signed.pdf");
                        X509Store store = new X509Store(StoreLocation.CurrentUser);
                        store.Open(OpenFlags.ReadOnly);
                        X509Certificate2Collection sel = X509Certificate2UI.SelectFromCollection(store.Certificates, "Signed", null, X509SelectionFlag.SingleSelection);
                        X509Certificate2 cert = sel[0];
                        Org.BouncyCastle.X509.X509CertificateParser cp = new Org.BouncyCastle.X509.X509CertificateParser();
                        Org.BouncyCastle.X509.X509Certificate[] chain = { cp.ReadCertificate(cert.RawData) };
                        IExternalSignature externalSignature = new X509Certificate2Signature(cert, "SHA-1");
                        PdfReader pdfReader = new PdfReader(pathFile);
                        FileStream signedPdf = new FileStream(newFilePdf, FileMode.Create);
                        PdfStamper pdfStamper = PdfStamper.CreateSignature(pdfReader, signedPdf, '\0');
                        PdfSignatureAppearance signatureAppearance = pdfStamper.SignatureAppearance;
                        BaseFont bf = BaseFont.CreateFont(Environment.GetEnvironmentVariable("windir") + @"\fonts\ariali.TTF", BaseFont.IDENTITY_H, true);
                        var normalFont = new Font(bf, PropertyLib._SignProperties.FontCoChu, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);
                        signatureAppearance.SetVisibleSignature(new iTextSharp.text.Rectangle(location.StartX, location.StartY, location.EndX, location.EndY), pdfReader.NumberOfPages, "Signature");
                        byte[] imgSign = null; 
                        if (globalVariablesPrivate.objNhanvien == null || globalVariablesPrivate.objNhanvien.SignImage == null)
                        {
                            string pathImageSign = Application.StartupPath + "/logo/sign.png";
                            imgSign = File.ReadAllBytes(pathImageSign);
                        }
                        else
                        {
                            imgSign = globalVariablesPrivate.objNhanvien.SignImage;
                        }
                        iTextSharp.text.Image instance2 = iTextSharp.text.Image.GetInstance(imgSign);
                        instance2.ScalePercent(50);
                        instance2.SetAbsolutePosition(100f, 150f);
                        signatureAppearance.SignatureGraphic = instance2;
                        signatureAppearance.Layer2Font = normalFont;
                        string noidung = "Người ký: " + globalVariables.gv_strTenNhanvien + "\n";
                        noidung += "Ngày ký: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                        signatureAppearance.Layer2Text = noidung;
                        // ReSharper disable once ReturnValueOfPureMethodIsNotUsed
                        signatureAppearance.Layer2Text.PadLeft(PropertyLib._SignProperties.PadLeft);
                        signatureAppearance.SignatureRenderingMode = PdfSignatureAppearance.RenderingMode.GRAPHIC_AND_DESCRIPTION;
                        signatureAppearance.ImageScale = 0.3f;
                        MakeSignature.SignDetached(signatureAppearance, externalSignature, chain, null, null, null, 0, CryptoStandard.CMS);
                        LoadPdfFile(newFilePdf);

                        new Update(KcbThongtinFile.Schema)
                            .Set(KcbThongtinFile.Columns.DaKy).EqualTo(1)
                            .Set(KcbThongtinFile.Columns.NguoiKy).EqualTo(globalVariables.UserName)
                            .Set(KcbThongtinFile.Columns.NgayKy).EqualTo(globalVariables.SysDate)
                            .Set(KcbThongtinFile.Columns.DuongdanDaky).EqualTo(string.Format(@"{0}/{1}_{2}_signed.pdf",  duong_dan, mv_sReportCode, _soPhieu))
                            .Where(KcbThongtinFile.Columns.IdFile).IsEqualTo(id_File).Execute();

                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
          
        }

        private void cmdPrint2_Click(object sender, EventArgs e)
        {
            try
            {
                var rpd = new RadPrintDocument();
                string selectedPrinter = Utility.sDbnull(cboPrint2.SelectedValue);
                rpd.PrinterSettings.PrinterName = selectedPrinter;
                rpd.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                var a = rpd.PrinterSettings.PaperSizes;
                radPdfViewer1.Print(false, rpd); 
                this.Close();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
          
        }

        private void cmdConfigKySo_Click(object sender, EventArgs e)
        {
            var frm = new frm_Properties(PropertyLib._SignProperties);
            frm.ShowDialog();
            PropertyLib._SignProperties = PropertyLib.GetSignProperties();
        }

        private void cmdKySolai_Click(object sender, EventArgs e)
        {
            try
            {
                bool kt = false;
                KcbThongtinFile objThongtinFile = KcbThongtinFile.FetchByID(id_File);
                if (objThongtinFile != null)
                {
                    if (Utility.sDbnull(objThongtinFile.DuongdanDaky, "") != "")
                    {
                        FileData objFileData = new FileData();
                        objFileData.FileGroup = "FILE";
                        objFileData.FileName = "";
                        objFileData.FilePath = objThongtinFile.DuongdanDaky;
                        objFileData.FileBase64 = "";
                        kt = DeleteFile(objFileData);
                    }
                    if (Utility.sDbnull(objThongtinFile.DuongDan, "") != "")
                    {
                        FileData objFileData = new FileData();
                        objFileData.FileGroup = "FILE";
                        objFileData.FileName = "";
                        objFileData.FilePath = objThongtinFile.DuongDan;
                        objFileData.FileBase64 = "";
                        kt = DeleteFile(objFileData);
                    } 
                }
                if (kt)
                {  

                    string reportName = "";
                    reportName = Utility.sDbnull(_objReport.FileRieng, "") == ""
                         ? Utility.sDbnull(_objReport.FileChuan, "")
                         : Utility.sDbnull(_objReport.FileRieng, "");
                    duong_dan = string.Format("{0}/{1}/{2}/{3}", objLuotkham.NgayTiepdon.ToString("yyyy"),
                               objLuotkham.NgayTiepdon.ToString("MM"), objLuotkham.NgayTiepdon.ToString("dd"),
                               objLuotkham.MaLuotkham);
                    if (!Directory.Exists(string.Format("{0}/{1}", path, duong_dan)))
                    {
                        Directory.CreateDirectory(string.Format("{0}/{1}", path, duong_dan));
                    }
                    string pathFile = string.Format(@"{0}/{1}/{2}_{3}.pdf", path, duong_dan,
                        mv_sReportCode, _soPhieu);
                    RptDoc.ExportToDisk(ExportFormatType.PortableDocFormat, pathFile);
                    radPdfViewer1.PdfViewerElement.AllowSignSignatureDialog = false;
                    radPdfViewer1.PdfViewerElement.AllowSignatureDialog = false;
                    LoadPdfFile(pathFile);
                    if (_objReport != null && _objReport.IsSign == 1 && objLuotkham != null)
                    {

                        // update trạng thái 
                        new Update(KcbThongtinFile.Schema)
                            .Set(KcbThongtinFile.Columns.TrangThai).EqualTo(1)  
                            .Where(KcbThongtinFile.Columns.MaLuotkham).IsEqualTo(objLuotkham.MaLuotkham)
                            .And(KcbThongtinFile.Columns.ReportCode).IsEqualTo(_objReport.MaBaocao)
                            .And(KcbThongtinFile.Columns.ReportName).IsEqualTo(reportName)
                            .And(KcbThongtinFile.Columns.IdPhieu).IsEqualTo(_soPhieu)
                            .Execute();
                        // tiep tuc insert thong tin File 
                        var objFile = new KcbThongtinFile();
                        objFile.MaLuotkham = objLuotkham.MaLuotkham;
                        objFile.ReportCode = _objReport.MaBaocao;
                        objFile.ReportName = reportName;
                        objFile.IdPhieu = _soPhieu;
                        objFile.MaPhieu = "FILE";
                        objFile.DuongDan = string.Format(@"{0}/{1}_{2}.pdf", duong_dan, mv_sReportCode, _soPhieu);
                        objFile.TrangThai = 0;
                        objFile.NguoiTao = globalVariables.UserName;
                        objFile.NgayTao = globalVariables.SysDate;
                        objFile.MotaThem = _soPhieu;
                        objFile.IsNew = true;
                        objFile.Save();
                        id_File = objFile.IdFile;
                    }
                }
             
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
            }
           
        }
        public static List<UsbTokenCert> GetUsbTokenCertificate()
        {
            var lst = new List<UsbTokenCert>();
          
            //Get Sertifiacte
            X509Certificate2 certClient = null;
            X509Store st = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            st.Open(OpenFlags.MaxAllowed);

            //var dtUsbTokenInfo = new Select("*")
            //    .From(LDigitalSignatureUsbToken.Schema)
            //    .Where(LDigitalSignatureUsbToken.Columns.UsbTokenIsActive).IsEqualTo(1)
            //    .ExecuteDataSet().Tables[0];

            //var lstProvider = (from p in dtUsbTokenInfo.AsEnumerable()
            //                   select Utility.sDbnull(p[LDigitalSignatureUsbToken.Columns.UsbTokenProvider])).Distinct().ToList();
            //var lstUsbTokenUsers = (from p in dtUsbTokenInfo.AsEnumerable()
            //                        select Utility.sDbnull(p[LDigitalSignatureUsbToken.Columns.UsbTokenName])).Distinct().ToList();

            //Utility.ShowMsg(string.Join(",", lstProvider.ToArray()));
            //Utility.ShowMsg(string.Join(",", lstUsbTokenUsers.ToArray()));
            //Utility.ShowMsg(st.Certificates.Count.ToString());

            //foreach (DriveInfo d in DriveInfo.GetDrives())
            //{
            //    Utility.ShowMsg(d.VolumeLabel);
            //    Utility.ShowMsg(d.IsReady.ToString());
            //}

            var drives = DriveInfo.GetDrives();
            if (!drives.Any()) return null;

            foreach (X509Certificate2 certificate in st.Certificates)
            {
                var usbTokenCert = new UsbTokenCert();
                  var csp = (RSACryptoServiceProvider)certificate.PrivateKey;
                    if (csp != null)
                  {
                        certClient = certificate;
                    }
                //Utility.ShowMsg(certificate.Subject);
                //var lstCertWithUsers = (from u in lstUsbTokenUsers
                //                        where certificate.Subject.Contains(u)
                //                        select u).ToList();
                //Utility.ShowMsg($"lstCertWithUsers count: {lstCertWithUsers.Count}");
                //if (lstCertWithUsers.Any())
                //{
                //    var csp = (RSACryptoServiceProvider)certificate.PrivateKey;
                //    if (csp != null)
                //    {
                //        certClient = certificate;
                //        break;
                //    }
                //}
            }
            if (certClient == null) return null;

            st.Close();
            ////Get Cert Chain
            //IList<X509Certificate> chain = new List<X509Certificate>();
            //X509Chain x509Chain = new X509Chain();

            //x509Chain.Build(certClient);

            //foreach (X509ChainElement x509ChainElement in x509Chain.ChainElements)
            //{
            //    chain.Add(DotNetUtilities.FromX509Certificate(x509ChainElement.Certificate));
            //}
            //usbTokenCert.certClient = certClient;
            //usbTokenCert.chainCertificate = chain;
            return lst;
        }
    }

    public class UsbTokenCert
    {
        public X509Certificate2 certClient { get; set; }
        public IList<X509Certificate> chainCertificate { get; set; }
    }
    public class DigitalSignatureLocation
    {
        public int pageSign { get; set; }
        public int StartX { get; set; }
        public int StartY { get; set; }
        public int EndX { get; set; }
        public int EndY { get; set; }
    }

    public class FileData
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string FileGroup { get; set; }
        public string FileBase64 { get; set; }
    }

    public class FileDetail
    {

        // Properties
        public byte[] fileByte { get; set; }
        public string fileName { get; set; }
    }

    public class ResponseFile
    {
        public bool IsSuccess { get; set; }
        public string Messge { get; set; }
        public object data { get; set; }
    }
}
