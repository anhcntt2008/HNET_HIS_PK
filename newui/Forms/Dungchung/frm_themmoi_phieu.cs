using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using newLib;
using Newtonsoft.Json;
using NLog;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using SubSonic;
using VNS.HIS.DAL;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
    public partial class frm_themmoi_phieu : Form
    {
        public DataTable p_dtData;
        public string loaiphieu = "";
        public string id_phieu = "";
        public string maphieuhis = "";
        public bool _chapnhan = false;
        public action _action = action.Insert;
        private DataRow dataRow;
        public KcbLuotkham kcbLuotkham; 
        public string emr_No = "";
        private Logger log;
        public frm_themmoi_phieu()
        {
            InitializeComponent(); 
            Utility.SetVisualStyle(this);
            log = LogManager.GetLogger("frm_themmoi_phieu");
            //txtemrmaphieu._OnShowData+=txtemrmaphieu__OnShowData; 
            //txtemrmaphieu._OnSaveAs+=txtemrmaphieu__OnSaveAs;
            txtloaiphieu._OnShowData += txtloaiphieu__OnShowData;
            txtloaiphieu._OnSaveAs += txtloaiphieu__OnSaveAs;
            txtloaiphieu.Enabled = _action == action.Insert;
            dtInput_Date.Value = globalVariables.SysDate;
            txtidFile.Text = "-1";
            LoadWwebPath();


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

        private void txtloaiphieu__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtloaiphieu.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtloaiphieu.myCode;
                txtloaiphieu.Init();
                txtloaiphieu.SetCode(oldCode);
                txtloaiphieu.Focus();
            }
        }
        private void txtloaiphieu__OnSaveAs()
        {
            if (Utility.DoTrim(txtloaiphieu.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtloaiphieu.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtloaiphieu.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtloaiphieu.myCode;
                txtloaiphieu.Init();
                txtloaiphieu.SetCode(oldCode);
                txtloaiphieu.Focus();
            }
        }
        //private void txtemrmaphieu__OnShowData()
        //{
        //    var dmucDchung = new DMUC_DCHUNG(txtemrmaphieu.LOAI_DANHMUC);
        //    dmucDchung.ShowDialog();
        //    if (!dmucDchung.m_blnCancel)
        //    {
        //        string oldCode = txtemrmaphieu.myCode;
        //        txtemrmaphieu.Init();
        //        txtemrmaphieu.SetCode(oldCode);
        //        txtemrmaphieu.Focus();
        //    }
        //}
        //private void txtemrmaphieu__OnSaveAs()
        //{
        //    if (Utility.DoTrim(txtemrmaphieu.Text) == "") return;
        //    var dmucDchung = new DMUC_DCHUNG(txtemrmaphieu.LOAI_DANHMUC);
        //    dmucDchung.SetStatus(true, txtemrmaphieu.Text);
        //    dmucDchung.ShowDialog();
        //    if (!dmucDchung.m_blnCancel)
        //    {
        //        string oldCode = txtemrmaphieu.myCode;
        //        txtemrmaphieu.Init();
        //        txtemrmaphieu.SetCode(oldCode);
        //        txtemrmaphieu.Focus();
        //    }
        //}
        private void LoadDungChung()
        {
            txtloaiphieu.Init();
            //txtemrmaphieu.Init();
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            Close();
            Dispose();
        }

        private void ClearControl()
        {
            foreach (Control ctrl in grpControl.Controls)
            {
                if (ctrl is EditBox) ctrl.Text = string.Empty;
                if (ctrl is TextBox) ctrl.Text = string.Empty;
            }
            _action = action.Insert;
        }

        private void frm_themmoi_phieu_Load(object sender, EventArgs e)
        {
            LoadDungChung();
        }

        private void cmdNew_Click(object sender, EventArgs e)
        {
            ClearControl(); 
        }

        private bool IsvalidData()
        {
            if (Utility.sDbnull(txtloaiphieu.MyCode, "") == "")
            {
                Utility.ShowMsg("Thông tin loại phiếu không tồn tại", "Cảnh báo", MessageBoxIcon.Warning);
                txtloaiphieu.Focus(); 
                return false;
            }
            if (Utility.sDbnull(txtemrmaphieu.MyCode, "") == "")
            {
                Utility.ShowMsg("Mã phiếu EMR không tồn tại", "Cảnh báo", MessageBoxIcon.Warning);
                txtemrmaphieu.Focus();
                return false;
            }  
            if(Utility.sDbnull(txtPathFile.Text) != "")
            {
                if (!File.Exists(Utility.sDbnull(txtPathFile.Text)))
                {
                    Utility.ShowMsg("File import không tồn tại trong thư mục chọn", "Cảnh báo", MessageBoxIcon.Warning);
                    cmdChoose.Focus();
                    return false;
                } 
            }  
            else
            {
                Utility.ShowMsg("Chưa chọn File để import", "Cảnh báo", MessageBoxIcon.Warning);
                cmdChoose.Focus();
                return false;
            }    
            return true;
        }
        byte[] _selectedPdfBytes;
         
        private byte [] converttoPDF(string pathFile, ref string pathFilePdf)
        { 
            try
            {

                string extension = Path.GetExtension(pathFile).ToLower();
                string outputPdf = Path.ChangeExtension(pathFile, ".pdf");
                pathFilePdf = outputPdf;
                switch (extension) 
                {
                    case ".doc":
                    case ".docx":
                        ConvertDocxToPdf(pathFile, outputPdf);
                        _selectedPdfBytes = File.ReadAllBytes(outputPdf);
                        break;
                    case ".txt":
                        ConvertTextToPdf(pathFile, outputPdf);
                        _selectedPdfBytes = File.ReadAllBytes(outputPdf);
                        break;
                    case ".jpg":
                    case ".jpeg":
                    case ".png":
                        ConvertImageToPdf(pathFile, outputPdf);
                        _selectedPdfBytes = File.ReadAllBytes(outputPdf);
                        break;
                    case ".pdf":
                        //ConvertImageToPdf(pathFile, outputPdf);
                        _selectedPdfBytes = File.ReadAllBytes(pathFile);
                        break;
                    default:
                        Utility.ShowMsg($"Định dạnh format: {pathFile} không được hỗ trợ!","Cảnh báo", MessageBoxIcon.Warning);
                        break;
                }
                return _selectedPdfBytes;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                return null;
            } 
            
           
        }
        static void ConvertTextToPdf(string inputPath, string outputPath)
        {
            string content = File.ReadAllText(inputPath);
            PdfDocument pdf = new PdfDocument();
            PdfPage page = pdf.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);
            XFont font = new XFont("Verdana", 12);
            gfx.DrawString(content, font, XBrushes.Black,
                new XRect(20, 20, page.Width - 40, page.Height - 40),
                XStringFormats.TopLeft);
            pdf.Save(outputPath);
        }
        void ConvertDocxToPdf(string inputPath, string outputPath)
        {
            var wordApp = new Microsoft.Office.Interop.Word.Application();
            var doc = wordApp.Documents.Open(inputPath);
            doc.SaveAs2(outputPath, Microsoft.Office.Interop.Word.WdSaveFormat.wdFormatPDF); // Save as .doc
            doc.Close();
            wordApp.Quit();
        }
         void ConvertImageToPdf(string inputPath, string outputPath)
        {
            PdfDocument pdf = new PdfDocument();
            PdfPage page = pdf.AddPage();

            using (XImage image = XImage.FromFile(inputPath))
            {
                page.Width = image.PixelWidth;
                page.Height = image.PixelHeight;
                XGraphics gfx = XGraphics.FromPdfPage(page);
                gfx.DrawImage(image, 0, 0);
            }

            pdf.Save(outputPath);
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsvalidData()) return;

                bool importFile = false;
                string filePathPdf = "";
                _selectedPdfBytes = converttoPDF(Utility.sDbnull(txtPathFile.Text,""), ref filePathPdf);
                 
                if(_selectedPdfBytes == null)
                {
                    Utility.ShowMsg("Không tồn tại file: _selectedPdfBytes is null", "Cảnh bảo", MessageBoxIcon.Warning);
                    return; 
                } 
                DataRow [] dataRow = dtPhieu.Select(" ma_baocao = '" + Utility.sDbnull(txtemrmaphieu.MyCode, "") + "' ");
                if (dataRow.Any())
                {
                    string fileName = Path.GetFileName(filePathPdf);
                    string duong_dan = string.Format("{0}/{1}/{2}/{3}", dtInput_Date.Value.ToString("yyyy"),
                                  dtInput_Date.Value.ToString("MM"), dtInput_Date.Value.ToString("dd"),
                                 kcbLuotkham.MaLuotkham);
                    string FilePath = string.Format("{0}/{1}", duong_dan, Path.GetFileName(filePathPdf)); ;
                    // import file vào trong bảng kcb_thongtin_file   
                    DataRow _drphieu = dataRow.FirstOrDefault();
                    new Update(KcbThongtinFile.Schema)
                        .Set(KcbThongtinFile.Columns.TrangThai).EqualTo(1)
                        .Where(KcbThongtinFile.Columns.IdFile).IsEqualTo(Utility.Int32Dbnull(txtidFile.Text, -1)).Execute();
                    KcbThongtinFile thongtinFile = new KcbThongtinFile();
                    thongtinFile.MaLuotkham = Utility.sDbnull(kcbLuotkham.MaLuotkham, "");
                    thongtinFile.ReportCode = Utility.sDbnull(_drphieu["ma_baocao"], "");
                    thongtinFile.ReportName = fileName;
                    thongtinFile.IdPhieu = Utility.sDbnull(kcbLuotkham.MaLuotkham, "");
                    thongtinFile.MaPhieu = "FILE"; // Utility.sDbnull(_drphieu["ma_nhom"], "");
                    thongtinFile.DuongDan = Utility.sDbnull(FilePath, "");
                    thongtinFile.DaKy = Utility.ByteDbnull(0);
                    thongtinFile.NguoiKy = Utility.sDbnull("");
                    thongtinFile.NgayKy = null;
                    thongtinFile.DuongdanDaky = Utility.sDbnull( "");
                    thongtinFile.TrangThai = 0;
                    thongtinFile.NguoiTao = globalVariables.UserName;
                    thongtinFile.NgayTao = dtInput_Date.Value;
                    thongtinFile.MotaThem = filePathPdf;
                    thongtinFile.IsNew = true;
                    thongtinFile.Save();
                    txtidFile.Text = Utility.sDbnull(thongtinFile.IdFile, -1);
                    int id_File = Utility.Int32Dbnull( txtidFile.Text,-1);
                    if(id_File > 0)
                    {
                      
                        // insert File lên server 
                        FileData fileData = new FileData();
                        fileData.FileName = fileName;
                        fileData.FilePath = duong_dan;
                        fileData.FileBase64 = Convert.ToBase64String(_selectedPdfBytes, 0, _selectedPdfBytes.Length, Base64FormattingOptions.InsertLineBreaks);
                        fileData.FileGroup = "FILE";
                        bool kt = WriteFileData(fileData);
                        if (kt)
                        {
                            importFile = true;
                            Utility.ShowMsg("Import File thành công", "Thông báo", MessageBoxIcon.Information);
                            log.Trace(string.Format("Push File Success: Thông tin của File {0}  với id File {1}", JsonConvert.SerializeObject(fileData), id_File));
                        }
                        else
                        {
                            new Update(KcbThongtinFile.Schema).Set(KcbThongtinFile.Columns.TrangThai).EqualTo(1)
                                         .Where(KcbThongtinFile.Columns.IdFile).IsEqualTo(id_File).Execute();
                            Utility.ShowMsg("Đẩy File vào server không thành công", "Cảnh báo", MessageBoxIcon.Warning);
                            log.Trace(string.Format("Push File Error: Thông tin của File {0}  với id File {1}", JsonConvert.SerializeObject(fileData), id_File));
                            return;
                        }
                    } 
                    else
                    {
                        Utility.ShowMsg("Import File vào database không thành công: id_File <=0 ", "Cảnh báo", MessageBoxIcon.Warning);
                        return;
                    }
                    //if (importFile)
                    //{
                    //    //SPs.KcbThongtinFileInsert(thongtinFile.MaLuotkham, thongtinFile.ReportCode, thongtinFile.ReportName, thongtinFile.IdPhieu,
                    //    //    thongtinFile.MaPhieu, thongtinFile.DuongDan, thongtinFile.DaKy, thongtinFile.NguoiKy, thongtinFile.NgayKy, thongtinFile.DuongdanDaky,
                    //    //      thongtinFile.TrangThai, thongtinFile.NguoiTao, thongtinFile.NgayTao, thongtinFile.MotaThem).Execute();   
                    //    // lấy thông tin phiếu emr_document_his 
                    //    DataTable dtEmrDocumentHis = SPs.EmrDocumentHisAddFile(thongtinFile.IdPhieu, thongtinFile.ReportCode, thongtinFile.MaPhieu).GetDataSet().Tables[0];
                    //    if (dtEmrDocumentHis.Rows.Count > 0)
                    //    {
                    //        // import vào trong bảng emr_document_his 
                    //        string maphieuEmr = "";
                    //        foreach (DataRow row in dtEmrDocumentHis.AsEnumerable())
                    //        {
                    //            EmrDocumentHi objDocumentHis = new EmrDocumentHi();
                    //            objDocumentHis.PatientId = Utility.Int32Dbnull(row["id_benhnhan"]);
                    //            objDocumentHis.PatientCode = Utility.sDbnull(row["ma_luotkham"]);
                    //            objDocumentHis.EmrNo = emr_No;
                    //            objDocumentHis.IdPhieu = Utility.Int32Dbnull(row["id_phieu"]);
                    //            objDocumentHis.LoaiPhieu = Utility.sDbnull(row["loai_phieu"]);
                    //            objDocumentHis.MaPhieuHis = Utility.sDbnull(row["ma_phieu_his"]);
                    //            objDocumentHis.EmrMauphieu = Utility.sDbnull(row["ma_phieu_emr"]);
                    //            objDocumentHis.GhiChu = Utility.sDbnull(row["ghi_chu"]);
                    //            objDocumentHis.TrangThai = 0;
                    //            objDocumentHis.TrangThaihuy = 0;
                    //            objDocumentHis.DocumentId = -1;
                    //            objDocumentHis.OldDocumentId = -1;
                    //            objDocumentHis.NguoiTao = globalVariables.UserName;
                    //            objDocumentHis.NgayTao = dtInput_Date.Value;
                    //            objDocumentHis.MayTao = globalVariables.gv_strIPAddress;
                    //            objDocumentHis.IsNew = true;
                    //            objDocumentHis.Save();
                    //            maphieuEmr = maphieuEmr + ";" + Utility.sDbnull(row["ma_phieu_emr"]);
                    //        }
                    //        Utility.ShowMsg("Thêm thành công phiếu");
                    //        _chapnhan = true;
                    //        THU_VIEN_CHUNG.Log("EmrDocument", globalVariables.UserName, string.Format("Thêm mới thành công {0} phiếu. Danh sách phiếu{1} của bệnh nhân có patientCode: {2}",
                    //            dtEmrDocumentHis.Rows.Count, maphieuEmr, dtEmrDocumentHis.Rows[0]["ma_luotkham"]),
                    //                        action.Insert, "EMR");
                    //    }
                    //    else
                    //    {
                    //        Utility.ShowMsg("Không tồn tại bản ghi để insert vào bệnh án", "Cảnh báo", MessageBoxIcon.Warning);
                    //    }
                    //} 
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);   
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
                //objFileData.FileGroup = "FILE";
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


        private void cmdChoose_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog();
            ofd.Filter = @"All Files (*.*)|*.*";
            ofd.Multiselect = true;
            ofd.RestoreDirectory = true;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtPathFile.Text = ofd.FileName;
            }
        }
        DataTable dtPhieu; 
        private void txtloaiphieu__OnEnterMe()
        {
            if (Utility.sDbnull(txtloaiphieu.MyCode, "") != "")
            {
                dtPhieu = SPs.EmrLaydanhsachphieuTheoloaibaocao(Utility.sDbnull(txtloaiphieu.MyCode, "")).GetDataSet().Tables[0];
                txtemrmaphieu.Init(dtPhieu, new List<string> { SysReport.Columns.MaBaocao, SysReport.Columns.MaBaocao, SysReport.Columns.TieuDe });
            }
            else
            {
                dtPhieu = SPs.EmrLaydanhsachphieuTheoloaibaocao("-100").GetDataSet().Tables[0];
            }

        }

        private void dtInput_Date_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
