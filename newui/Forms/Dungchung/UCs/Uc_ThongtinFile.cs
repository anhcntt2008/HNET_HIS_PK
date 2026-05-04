using newLib;
using Newtonsoft.Json;
using NLog;
using SubSonic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
    public partial class Uc_ThongtinFile : UserControl
    {
        KcbLuotkham objluotkham;
        public Uc_ThongtinFile()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            if (string.IsNullOrEmpty(globalVariables.FileWebPath))
            {
                var objWebPath = new Select().From(SysWebServicePath.Schema)
                  .Where(SysWebServicePath.Columns.WebPathCode).IsEqualTo(globalVariables.FileWebCode)
                  .ExecuteSingle<SysWebServicePath>();
                if (objWebPath != null)
                    globalVariables.FileWebPath = objWebPath.WebPathName;
            }
            txtPatientCode.Visible = btnSearch.Visible = globalVariables.IsAdmin;
            _log = LogManager.GetCurrentClassLogger();
            DeleteFileLocal();
        }
        public Uc_ThongtinFile(KcbLuotkham kcbLuotkham )
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            if (string.IsNullOrEmpty(globalVariables.FileWebPath))
            {
                var objWebPath = new Select().From(SysWebServicePath.Schema)
                  .Where(SysWebServicePath.Columns.WebPathCode).IsEqualTo(globalVariables.FileWebCode)
                  .ExecuteSingle<SysWebServicePath>();
                if (objWebPath != null)
                    globalVariables.FileWebPath = objWebPath.WebPathName;
            }
            txtPatientCode.Visible = btnSearch.Visible = globalVariables.IsAdmin;
            _log = LogManager.GetCurrentClassLogger();
            objluotkham = kcbLuotkham;
            PatientCode = kcbLuotkham.MaLuotkham;
            DeleteFileLocal();
        }
        public string PatientCode = "";
        private Logger _log;
        private string pathPdf = "";
        private void DeleteFileLocal()
        {
            string path = Application.StartupPath + "/PDFFile";
            if (Directory.Exists(path))
            {
                var di = new DirectoryInfo(path);
                foreach (System.IO.FileInfo file in di.GetFiles())
                {
                    file.Delete();
                }
                foreach (DirectoryInfo dir in di.GetDirectories())
                {
                    dir.Delete(true);
                }
                Directory.Delete(path);
            }
        }
        private void Loaddata()
        {
            DataTable dt = SPs.SpKcbLaythongtinFile(PatientCode, -1, -1, -1, 0,"ALL").GetDataSet().Tables[0];
            Utility.SetDataSourceForDataGridEx(grdThongTin, dt, true, true, "", "");
        }
        private void grdThongTin_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                pathPdf = "";
                if (!Utility.isValidGrid(grdThongTin)) return;
                FileData objFileinfo = new FileData();
                string url = globalVariables.FileWebPath;
                string maNhom = Utility.sDbnull(grdThongTin.CurrentRow.Cells["ma_phieu"].Value, "");
                string apiLink = url + "api/File/GetFileResult";
                const string contentType = "application/json";
                const string meThod = "POST";
                string filePath = Utility.sDbnull(grdThongTin.CurrentRow.Cells["duong_dan"].Value, "");
                string fileName = Path.GetFileName(Utility.sDbnull(grdThongTin.CurrentRow.Cells["duong_dan"].Value, ""));
                objFileinfo.FileGroup = maNhom;
                objFileinfo.FileName = fileName;
                objFileinfo.FilePath = filePath;
                string dataRequest = JsonConvert.SerializeObject(objFileinfo);
                _log.Trace(apiLink);
                _log.Trace(dataRequest);
                string result = CreateRequest.WebRequest(apiLink, dataRequest, "", meThod, contentType);
                if (!string.IsNullOrEmpty(result))
                {
                    var objFile = JsonConvert.DeserializeObject<ResponseFile>(result);
                    if (objFile != null && objFile.IsSuccess)
                    {
                        string spath = Application.StartupPath;
                        var obj = (objFile.data as Newtonsoft.Json.Linq.JObject)?.ToObject<FileDetail>();
                        if (obj == null || obj.fileByte == null) return;

                        byte[] bytesData = obj.fileByte;

                        if (!Directory.Exists(Path.Combine(spath, "PDFFile")))
                        {
                            Directory.CreateDirectory(Path.Combine(spath, "PDFFile"));
                        }
                        pathPdf = string.Format(@"{0}\{1}.pdf", Path.Combine(spath, "PDFFile"), fileName.Replace(".pdf", ""));
                        if (!File.Exists(pathPdf))
                        {
                            File.WriteAllBytes(pathPdf, bytesData);
                        }
                        webBrowser1.Navigate(pathPdf);
                    } 
                    else
                    {
                        webBrowser1.Navigate("about:blank"); // set trắng
                    }    
                }
                else
                {
                    webBrowser1.Navigate("about:blank"); // set trắng
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void Uc_ThongtinFile_Load(object sender, EventArgs e)
        {
            Loaddata();
        }

        private void btnOpenPDF_Click(object sender, EventArgs e)
        { 

            frm_themmoi_phieu frm = new frm_themmoi_phieu();
            frm.kcbLuotkham = objluotkham;
            frm.emr_No = "";
            frm.ShowDialog();
            if (frm._chapnhan)
            {
                grdThongTin_SelectionChanged(sender, e);
            }
        }
    }
}
