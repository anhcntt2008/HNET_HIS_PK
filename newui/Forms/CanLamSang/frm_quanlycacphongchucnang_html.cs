using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Printing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Aspose.Words;
using Aspose.Words.Drawing;
using Aspose.Words.Reporting;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.GridEX;
using Janus.Windows.UI.Tab;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.HinhAnh;
using VNS.Libs;
using VNS.Properties;
using VNS.UCs;
using WPF.UCs;
using Application = System.Windows.Forms.Application;
using Cell = Aspose.Words.Tables.Cell;
using DataTable = System.Data.DataTable;
using Document = Aspose.Words.Document;
using Shape = Aspose.Words.Drawing.Shape;
using VNS.HIS.UI.NGOAITRU;
using VMS.API.Binding.Class;
using VMS.HIS.Sign;
using Newtonsoft.Json;

namespace VNS.HIS.UI.Forms.CanLamSang
{
    //0=Mới chỉ định;1=Đã chuyển CLS;2=Đang thực hiện;3= Đã có kết quả CLS;4=Đã xác nhận kết quả
    public partial class frm_quanlycacphongchucnang_html : Form
    {
        #region "biến thực hiện việc xử lý ảnh"

        private readonly string _mStrMaDichvu = "SA";
        public string SPatientCode = "";
        public int VPatientId = -1;
        private Logger _log;
        private DataTable _mDKcbChidinhclsChitiet = new DataTable();
        private KcbChidinhclsChitiet _objKcbChidinhclsChitiet;
        private int _vIdChitietchidinh = -1;
        #endregion
        private Document _doc;
        private Document _doc2;
        private DataTable _dtData;
        private bool _mBlnForced2GetImagesFromFtp;
        #region "Khởi tạo form thực hiện "
        public string DocChuan = "SA";
        public static string _Code = "SA";
        //public FTPclient FtpClient;
        //public string FtpClientCurrentDirectory;
        public string Mabaocao = "SA";

        public frm_quanlycacphongchucnang_html(string serviceCode)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            timer1.Start();
            _log = LogManager.GetCurrentClassLogger();
            LoadLaserPrinters();
            dtmFrom.Value = globalVariables.SysDate;
            dtmTo.Value = dtmFrom.Value;
            cboPatientSex.SelectedIndex = 0;
            _mStrMaDichvu = serviceCode;
            _Code = serviceCode;
            cmdExit.Click += cmdExit_Click;
            LoadDataSysConfigRadio();
            cmdConfig.Visible = globalVariables.IsAdmin;
            InitEvents();
            CauHinh();
            string thongtinsieuammat = THU_VIEN_CHUNG.Laygiatrithamsohethong("THONGSO_MAT", "0", false);
            lblmaysieuam.Visible = txtmaysieuam.Visible = THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_MAYSIEUAM", "0", false) == "1";
            if (_Code == "SA")
            {
                lbltrucnc.Visible = lbldichkinh.Visible = lblvongmac.Visible = txttrucnc.Visible = txtvongmac.Visible = txtdichkinh.Visible = thongtinsieuammat == "1";
            }
            grdList.RootTable.Columns["cmdtrangthai"].Visible = THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_CHOPHEP_XACNHAN", "0", false) == "1";
            grdList.RootTable.Columns["cmdThemThuocVT"].Visible = THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_CHOPHEPKETHUOCVATTU", "0", false) == "1";
            txtvongmac._OnSaveAs += txtvongmac__OnSaveAs;
            txtvongmac._OnShowData += txtvongmac__OnShowData;
            txtdichkinh._OnSaveAs += txtdichkinh__OnSaveAs;
            txtdichkinh._OnShowData += txtdichkinh__OnShowData;
            txtketluan._OnSaveAs += txtketluan__OnSaveAs;
            txtketluan._OnShowData += txtketluan__OnShowData;
            txtmaysieuam._OnShowData += txtmaysieuam__OnShowData;
            //txtNoiDung.Visible = globalVariables.IsAdmin;
            webBrowser1.Url = new Uri(Application.StartupPath + @"\editor\ckeditor.html");
            //timer2.Start();
            //timer2.Interval = 100000;
            txtthoigian.Visible =
                chkAutoSend.Visible = lbls.Visible =
                    THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_TUDONGLAY_DULIEU", "1", false) == "1";
            txtVitrithuchien._OnShowData += txtVitrithuchien__OnShowData;
            FlowHinhanh();
        }

        private void FlowHinhanh()
        {
            cmdCapture.Visible = PropertyLib._FTPProperties.IsChupAnh;
            switch (Utility.Int16Dbnull(PropertyLib._FTPProperties.SoluongAnh))
            {
                case 1:
                    pic1.Visible = true;
                    pic2.Visible = false;
                    pic3.Visible = false;
                    pic4.Visible = false;
                    break;
                case 2:
                    pic1.Visible = true;
                    pic2.Visible = true;
                    pic3.Visible = false;
                    pic4.Visible = false;
                    break;
                case 3:
                    pic1.Visible = true;
                    pic2.Visible = true;
                    pic3.Visible = true;
                    pic4.Visible = false;
                    break;
                case 4:
                    pic1.Visible = true;
                    pic2.Visible = true;
                    pic3.Visible = true;
                    pic4.Visible = true;
                    break;

            }
            pic1.Size = new Size(Utility.Int16Dbnull(PropertyLib._FTPProperties.ChieuRong), Utility.Int16Dbnull(PropertyLib._FTPProperties.ChieuDai));
            pic2.Size = new Size(Utility.Int16Dbnull(PropertyLib._FTPProperties.ChieuRong), Utility.Int16Dbnull(PropertyLib._FTPProperties.ChieuDai));
            pic3.Size = new Size(Utility.Int16Dbnull(PropertyLib._FTPProperties.ChieuRong), Utility.Int16Dbnull(PropertyLib._FTPProperties.ChieuDai));
            pic4.Size = new Size(Utility.Int16Dbnull(PropertyLib._FTPProperties.ChieuRong), Utility.Int16Dbnull(PropertyLib._FTPProperties.ChieuDai));
            //int height = (flowhinhanh.Height -20 )/4;
            //pic1.Height = pic3.Height = pic3.Height = pic4.Height = height;
        }


        private void txtVitrithuchien__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtVitrithuchien.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtVitrithuchien.myCode;
                txtVitrithuchien.Init();
                txtVitrithuchien.SetCode(oldCode);
                txtVitrithuchien.Focus();
            }
        }
        private void txtmaysieuam__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtmaysieuam.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtmaysieuam.myCode;
                txtmaysieuam.Init();
                txtmaysieuam.SetCode(oldCode);
                txtmaysieuam.Focus();
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNoiDung.Text)) ClickData();

        }
        private void ClickData()
        {
            if (webBrowser1.Document != null) webBrowser1.Document.InvokeScript("setValue", new[] { txtNoiDung.Text });
            timer1.Stop();
        }

        private void txtketluan__OnSaveAs()
        {
            if (Utility.DoTrim(txtketluan.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtketluan.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtketluan.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtketluan.myCode;
                txtketluan.Init();
                txtketluan.SetCode(oldCode);
                txtketluan.Focus();
            }
        }
        private void txtketluan__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtketluan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtketluan.myCode;
                txtketluan.Init();
                txtketluan.SetCode(oldCode);
                txtketluan.Focus();
            }
        }
        private void txtdichkinh__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtdichkinh.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtdichkinh.myCode;
                txtdichkinh.Init();
                txtdichkinh.SetCode(oldCode);
                txtdichkinh.Focus();
            }
        }
        private void txtdichkinh__OnSaveAs()
        {
            if (Utility.DoTrim(txtdichkinh.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtdichkinh.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtdichkinh.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtdichkinh.myCode;
                txtdichkinh.Init();
                txtdichkinh.SetCode(oldCode);
                txtdichkinh.Focus();
            }
        }
        private void txtvongmac__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtvongmac.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtvongmac.myCode;
                txtvongmac.Init();
                txtvongmac.SetCode(oldCode);
                txtvongmac.Focus();
            }
        }
        private void txtvongmac__OnSaveAs()
        {
            if (Utility.DoTrim(txtvongmac.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtvongmac.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtvongmac.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtvongmac.myCode;
                txtvongmac.Init();
                txtvongmac.SetCode(oldCode);
                txtvongmac.Focus();
            }
        }
        private void InitEvents()
        {
            mnuBrowseImage.Click += mnuBrowseImage_Click;
            mnuDeleteImage.Click += mnuDeleteImage_Click;
            //txtVKS._OnEnterMe += new UCs.AutoCompleteTextbox.OnEnterMe(txtVKS__OnEnterMe);
            imgBox1._OnBrowseImage += imgBox1__OnBrowseImage;
            imgBox2._OnBrowseImage += imgBox2__OnBrowseImage;
            imgBox3._OnBrowseImage += imgBox3__OnBrowseImage;
            imgBox4._OnBrowseImage += imgBox4__OnBrowseImage;

            imgBox1._OnDeleteImage += imgBox1__OnDeleteImage;
            imgBox2._OnDeleteImage += imgBox2__OnDeleteImage;
            imgBox3._OnDeleteImage += imgBox3__OnDeleteImage;
            imgBox4._OnDeleteImage += imgBox4__OnDeleteImage;

            imgBox1._OnViewImage += imgBox__OnViewImage;
            imgBox4._OnViewImage += imgBox__OnViewImage;
            imgBox2._OnViewImage += imgBox__OnViewImage;
            imgBox3._OnViewImage += imgBox__OnViewImage;
            cmdBrowseMauChuan.Click += cmdBrowseMauChuan_Click;
            //mnuView.Click += mnuView_Click;
            chkPreview.CheckedChanged += chkPreview_CheckedChanged;
            chkInsaukhiluu.CheckedChanged += chkInsaukhiluu_CheckedChanged;
            //txtMauKQ._OnEnterMe += txtMauKQ__OnEnterMe;
            lnkAutoCorrect.Click += lnkAutoCorrect_Click;
            lnkDelFTPImages.Click += lnkDelFTPImages_Click;
            lnkGetImagesFromFTP.Click += lnkGetImagesFromFTP_Click;
            cboLaserPrinters.SelectedIndexChanged += cboLaserPrinters_SelectedIndexChanged;
            txtvongmac.Init();
            txtdichkinh.Init();

        }

        private void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmdPrintRadio.Enabled = cboLaserPrinters.Items.Count > 0 && cboLaserPrinters.SelectedIndex >= 0;
        }
        private void lnkGetImagesFromFTP_Click(object sender, EventArgs e)
        {
            GetImagesFromFtp();
        }
        private void lnkDelFTPImages_Click(object sender, EventArgs e)
        {
            DelFtpImages();
        }
        private void lnkAutoCorrect_Click(object sender, EventArgs e)
        {
            var dmucDchung = new DMUC_DCHUNG("AUTOCORRECT");
            dmucDchung.ShowDialog();
        }
        //private void txtMauKQ__OnEnterMe()
        //{
        //    txtMauchuan.Text = txtMauKQ.Text;
        //    DocChuan = txtMauchuan.Text;  
        //    FillDynamicValues();
        //}

        private void txtmauchuan__OnEnterMe()
        {
            txtMauchuan.Text = txtMauKQ.Text;
            DocChuan = txtMauchuan.Text;
            FillDynamicValues();
        }

        private void ContetWord(string path)
        {
            //ApplicationClass wordApp = new ApplicationClass();
            //path = @"F:\VMS\VMS_NEw\Running\MauCDHA\Bàn Chân.doc";
            //object file = path;

            //object nullobj = System.Reflection.Missing.Value;

            //Microsoft.Office.Interop.Word.Document doc = wordApp.Documents.Open(

            //ref file, ref nullobj, ref nullobj, ref nullobj, ref nullobj, ref nullobj,

            //                                      ref nullobj, ref nullobj, ref nullobj,

            //                                      ref nullobj, ref nullobj, ref nullobj);

            //doc.ActiveWindow.Selection.WholeStory();

            //doc.ActiveWindow.Selection.Copy();

            //IDataObject data = Clipboard.GetDataObject();

            //rtfNoidung.Rtf = data.GetData(DataFormats.Text).ToString();

            //doc.Close();
        }
        private void imgBox__OnViewImage(ImgBox imgBox)
        {
            if (File.Exists(Utility.sDbnull(imgBox.Tag, "")))
                Utility.OpenProcess(Utility.sDbnull(imgBox.Tag, ""));
        }
        private void cmdConfig_Click(object sender, EventArgs e)
        {
            var properties = new frm_Properties(PropertyLib._FTPProperties);
            properties.ShowDialog();
            SaveConfig();
            CauHinh();
        }
        private void chkInsaukhiluu_CheckedChanged(object sender, EventArgs e)
        {
            PropertyLib._FTPProperties.PrintAfterSave = chkInsaukhiluu.Checked;
            PropertyLib.SaveProperty(PropertyLib._FTPProperties);
        }
        private void chkPreview_CheckedChanged(object sender, EventArgs e)
        {
            PropertyLib._FTPProperties.PrintPreview = chkPreview.Checked;
            PropertyLib.SaveProperty(PropertyLib._FTPProperties);
        }
        private void mnuView_Click(object sender, EventArgs e)
        {
        }
        //private void lnkSize_Click(object sender, EventArgs e)
        //{
        //    var properties = new frm_Properties(PropertyLib._DynamicInputProperties);
        //    if (properties.ShowDialog() == DialogResult.OK)
        //    {
        //        FillDynamicValues();
        //    }
        //}

        private void lnkMore_Click(object sender, EventArgs e)
        {
            int idChitietdichvu = Utility.Int32Dbnull(txtIdDichvuChitiet.Text, -1);

            DmucDichvuclsChitiet objDichvuchitiet = DmucDichvuclsChitiet.FetchByID(idChitietdichvu);
            try
            {
                if (objDichvuchitiet == null)
                {
                    Utility.ShowMsg("Bạn cần chọn chỉ định chi tiết cần cập nhật kết quả");
                    return;
                }
                if (txtMauKQ.MyCode == "-1")
                {
                    Utility.ShowMsg("Bạn cần chọn mẫu kết quả của dịch vụ trước khi tạo thông tin nhập kết quả");
                    return;
                }
                var dynamicSetup = new frm_DynamicSetup
                {
                    objDichvuchitiet = objDichvuchitiet,
                    MafileDoc = txtMauKQ.MyCode,
                    ImageID = -1,
                    Id_chidinhchitiet = -1
                };
                if (dynamicSetup.ShowDialog() == DialogResult.OK)
                {
                    FillDynamicValues();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi: " + ex.Message);
            }
        }

        private void cmdBrowseMauChuan_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = false;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtMauchuan.Text = Path.GetFileName(openFileDialog.FileName);
                DocChuan = txtMauchuan.Text;
                new Update(DmucDichvuclsChitiet.Schema).Set(DmucDichvuclsChitiet.Columns.MauChuan)
                    .EqualTo(txtMauchuan.Text)
                    .Where(DmucDichvuclsChitiet.Columns.IdChitietdichvu)
                    .IsEqualTo(Utility.Int32Dbnull(txtIdDichvuChitiet.Text, -1))
                    .Execute();
            }
        }


        private void imgBox1__OnDeleteImage(ImgBox imgBox)
        {
            chkSaveImg.Checked = true;
            pic1.Tag = "";
        }

        private void imgBox2__OnDeleteImage(ImgBox imgBox)
        {
            chkSaveImg.Checked = true;
            pic2.Tag = "";
        }

        private void imgBox3__OnDeleteImage(ImgBox imgBox)
        {
            chkSaveImg.Checked = true;
            pic3.Tag = "";
        }

        private void imgBox4__OnDeleteImage(ImgBox imgBox)
        {
            chkSaveImg.Checked = true;
            pic4.Tag = "";
        }

        private void imgBox1__OnBrowseImage(ImgBox imgBox)
        {
            chkSaveImg.Checked = true;
            pic1.Tag = imgBox1.Tag;
        }

        private void imgBox2__OnBrowseImage(ImgBox imgBox)
        {
            chkSaveImg.Checked = true;
            pic2.Tag = imgBox2.Tag;
        }

        private void imgBox3__OnBrowseImage(ImgBox imgBox)
        {
            chkSaveImg.Checked = true;
            pic3.Tag = imgBox3.Tag;
        }

        private void imgBox4__OnBrowseImage(ImgBox imgBox)
        {
            chkSaveImg.Checked = true;
            pic4.Tag = imgBox4.Tag;
        }


        private void CauHinh()
        {
            try
            {
                chkPreview.Checked = PropertyLib._FTPProperties.PrintPreview;
                chkInsaukhiluu.Checked = PropertyLib._FTPProperties.PrintAfterSave;
                lnkGetImagesFromFTP.Enabled = PropertyLib._FTPProperties.Push2FTP;
                lnkDelFTPImages.Enabled = PropertyLib._FTPProperties.Push2FTP;
                //FtpClient = new FTPclient(PropertyLib._FTPProperties.IPAddress, PropertyLib._FTPProperties.UID, PropertyLib._FTPProperties.PWD);
                //FtpClientCurrentDirectory = FtpClient.CurrentDirectory;

                _baseDirectory = Utility.DoTrim(PropertyLib._FTPProperties.ImageFolder);
                if (_baseDirectory.EndsWith(@"\"))
                    _baseDirectory = _baseDirectory.Substring(0, _baseDirectory.Length - 1);
                if (!Directory.Exists(_baseDirectory))
                {
                    Directory.CreateDirectory(_baseDirectory);
                }
                FillDynamicValues();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi: " + ex.Message);
            }
        }

        #endregion
        public KcbLuotkham objLuotkham = null;
        public KcbDanhsachBenhnhan objBenhnhan = null;
        public int idchidinhchitiet = -1;
        public int IdDichvuChitiet = -1;
        private readonly KCB_THAMKHAM _KCB_THAMKHAM = new KCB_THAMKHAM();
        private readonly KCB_KEDONTHUOC _KCB_KEDONTHUOC = new KCB_KEDONTHUOC();
        private readonly FileBusiness fileBusiness = new FileBusiness();
        #region "hàm thực hiện sự kiện của form"

        /// <summary>
        ///     tìm kiếm thông tin tìm kiếm thông tin
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdSearch_Click(object sender, EventArgs e)
        {
            SearchData();
            // KcbChidinhclsChitiet.Columns.g
        }

        /// <summary>
        ///     tìm kiếm nhanh thông tin của form
        /// </summary>
        private void SearchData()
        {
            try
            {
                _objKcbChidinhclsChitiet = null;
                int id_benhnhan = -1;
                string maLuotkham = Utility.DoTrim(txtMaluotkham_tk.Text);
                if (maLuotkham == "") maLuotkham = "NULL";
                string tenBenhnhan = Utility.DoTrim(txtTenbenhnhan_tk.Text);
                if (tenBenhnhan == "") tenBenhnhan = "NULL";
                int trangthaiXacnhan = -1;
                if (radChuaXacNhan.Checked) trangthaiXacnhan = 1;
                if (radDaXacNhan.Checked) trangthaiXacnhan = 4;
                if (radChoXacNhan.Checked) trangthaiXacnhan = 3;
                _mDKcbChidinhclsChitiet =
                    SPs.HinhanhTimkiembnhan(id_benhnhan, maLuotkham, tenBenhnhan, trangthaiXacnhan, dtmFrom.Value, dtmTo.Value
                        , Utility.Int32Dbnull(cboObjectType.SelectedValue, -1),
                        Utility.Int32Dbnull(cboPatientSex.SelectedValue, -1), _mStrMaDichvu, -1, globalVariables.MA_COSO).GetDataSet().Tables[0];
                THU_VIEN_CHUNG.CreateXML(_mDKcbChidinhclsChitiet, "HINHANH.xml");
                Utility.SetDataSourceForDataGridEx(grdList, _mDKcbChidinhclsChitiet, true, true, "", "");
                if (grdList.RowCount > 0)
                {
                    Utility.SetMsg(lblMsg, "Mời bạn tiếp tục thực hiện công việc", false);
                    grdList.MoveFirst();
                }
                else
                {
                    Utility.SetMsg(lblMsg, "Không có dữ liệu theo điều kiện bạn chọn", true);
                }
                ModifyButtonCommand();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi: " + ex.Message);
            }
        }

        public void InphieuHa(DataTable mDtReport, DateTime ngayIn, int coHa)
        {
            string tieude = "", reportname = "";
            string reportCode = string.Format("{0}_{1}", _Code, coHa);
            if (mDtReport == null || mDtReport.Rows.Count <= 0)
            {
                Utility.ShowMsg("Không tìm thấy thông tin ", "Thông báo", MessageBoxIcon.Warning);
                return;
            }
            THU_VIEN_CHUNG.CreateXML(mDtReport, reportCode + ".XML");
            ReportDocument crpt = Utility.GetReport(reportCode, ref tieude, ref reportname);
            var objForm = new frmPrintPreview(tieude, crpt, true, mDtReport.Rows.Count > 0);
            Utility.UpdateLogotoDatatable(ref mDtReport);
            Utility.CreateBarcodeData(ref mDtReport, mDtReport.Rows[0]["ma_luotkham"].ToString());
            try
            {
                mDtReport.AcceptChanges();
                crpt.SetDataSource(mDtReport);
                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = reportCode;
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(ngayIn));
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "coHA", coHa);
                Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                objForm.crptViewer.ReportSource = crpt;
                string filenameKetqua = string.Format("{0}_{1}_{2}_{3}_{4}_{5}", globalVariables.SysDate.ToString("yyyyMMddHHmmss"),
                   Utility.Bodau(txtTenBN.Text.Trim()).Replace(" ", ""), Utility.sDbnull(txtMaluotkham.Text),
                   Utility.sDbnull(_objKcbChidinhclsChitiet.IdChitietchidinh),
                   Utility.sDbnull(_objKcbChidinhclsChitiet.IdChitietdichvu), Utility.sDbnull(txtMauchuan.Text.Trim()));
                //save kieu ftp 
                string fileurlKetqua = PropertyLib._FTPProperties.KetQuaFolder + "\\" + filenameKetqua;
                crpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, fileurlKetqua + ".pdf");
                frm_Preview_Sign frm = new frm_Preview_Sign(fileurlKetqua);
                frm.ShowDialog();
                //objForm.ShowDialog(); 

            }
            catch (Exception ex)
            {
                if (globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(ex.ToString());
                }
            }
        }

        private void chkBydate_CheckedChanged(object sender, EventArgs e)
        {
            dtmFrom.Enabled = chkByDate.Checked;
            dtmTo.Enabled = chkByDate.Checked;
            dtmFrom.Value = globalVariables.SysDate.AddYears(-1);
            dtmTo.Value = globalVariables.SysDate;
        }


        private void cmdExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frm_quanlycacphongchucnang_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) ProcessTabKey(true);
            if (e.KeyCode == Keys.Escape) cmdExit.PerformClick();
            if (e.KeyCode == Keys.F4) cmdPrintRadio.PerformClick();
            if (e.KeyCode == Keys.F3) cmdSearch.PerformClick();
            if (e.KeyCode == Keys.F5) BeginExam();
            if (e.KeyCode == Keys.F11 && PropertyLib._AppProperties.ShowActiveControl)
                Utility.ShowMsg(ActiveControl.Name);
        }


        /// <summary>
        ///     hàm thực hiện việc hiên thị các nút thông tin của trạng thía
        /// </summary>
        private void ModifyButtonCommand()
        {
            try
            {
                toolChooseBN.Enabled = Utility.isValidGrid(grdList);
                toolPrintRadio.Enabled = Utility.isValidGrid(grdList) &&
                                         Utility.Int32Dbnull(
                                             grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value) >=
                                         3;

                toolAccept.Enabled = Utility.isValidGrid(grdList) &&
                                     Utility.Int32Dbnull(
                                         grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value) == 3;
                toolUnAccept.Enabled = Utility.isValidGrid(grdList) &&
                                       Utility.Int32Dbnull(
                                           grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value) == 4;
                toolUnAccept.Visible = globalVariables.IsAdmin;
                if (TabInfo.SelectedTab == tabCapNhap)
                {
                    if (tabKetQua.SelectedTab == uiTabKetQuaChitiet)
                        webBrowser1.Visible = true;
                    else webBrowser1.Visible = false;
                }
                else
                {
                    webBrowser1.Visible = false;
                }

            }
            catch (Exception ex)
            {
                if (globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(ex.ToString());
                }
            }
        }

        /// <summary>
        ///     thực hienj việc load thông tin của Form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frm_quanlycacphongchucnang_Load(object sender, EventArgs e)
        { 
            try
            {
                InitData();
                ModifyCommand();
                _log = LogManager.GetCurrentClassLogger();
                _log.Trace("Form Load OK");
                TabInfo.SelectedTab = tabDanhsach;
                txtMaluotkham.Focus();
                txtMaluotkham.SelectAll();
                dtpPrintDate.Value = globalVariables.SysDate;
                ContetWord("");
            }
            catch(Exception ex)
            {
                _log.Trace(ex.Message);
            } 
            finally
            {
                    //= LoadConfig();
                LoadScreens();
            }
           
            //  cmdSearchListRadio.PerformClick();
        }
        AppConfig appConfig = new AppConfig();
        private static readonly string _pathConfig = "config.json";
        public static AppConfig LoadConfig()
        {
            if (!File.Exists(_pathConfig))
                return new AppConfig();

            var json = File.ReadAllText(_pathConfig);
            return JsonConvert.DeserializeObject<AppConfig>(json) ?? new AppConfig();
        }

        /// <summary>
        ///     hàm thực hiện việc load thông tin của phần config hình ảnh
        /// </summary>
        private void LoadDataSysConfigRadio()
        {
            SysConfigRadio objConfigRadio = SysConfigRadio.FetchByID(1);
            if (objConfigRadio != null)
            {
                PropertyLib._FTPProperties.UNCPath = Utility.sDbnull(objConfigRadio.PathUNC, "");
                PropertyLib._FTPProperties.PWD = Utility.sDbnull(objConfigRadio.PassWord, "");
                PropertyLib._FTPProperties.IPAddress = Utility.sDbnull(objConfigRadio.Domain, "");
                PropertyLib._FTPProperties.UID = Utility.sDbnull(objConfigRadio.UserName, "");
            }
        }
        private void LoadScreens()
        {
            cboScreenCapture.Items.Clear();

            foreach (Screen screen in Screen.AllScreens)
            {
                cboScreenCapture.Items.Add(new
                {
                    Display = $"{screen.DeviceName}",
                    Screen = screen
                });
            }

            cboScreenCapture.DisplayMember = "Display";
            cboScreenCapture.ValueMember = "Screen";
            for (int i = 0; i < cboScreenCapture.Items.Count; i++)
            {
                //var item = cboScreenCapture.Items[i];
                //var screen = (Screen)item.GetType()
                //    .GetProperty("Screen")
                //    .GetValue(item);

                //if (screen.DeviceName == saved)
                //{
                //    cboScreenCapture.SelectedIndex = i;
                //    return;
                //}
            }

            // fallback
            if (cboScreenCapture.Items.Count > 0)
                cboScreenCapture.SelectedIndex = 0;
        }

        private void grdList_ApplyingFilter(object sender, CancelEventArgs e)
        {
            ModifyButtonCommand();
        }

        private void TabInfo_TabIndexChanged(object sender, EventArgs e)
        {
            ModifyButtonCommand();
        }

        private void TabInfo_ChangingSelectedTab(object sender, TabCancelEventArgs e)
        {
            ModifyButtonCommand();
        }

        private void TabInfo_SelectedTabChanged(object sender, TabEventArgs e)
        {
            ModifyButtonCommand();
        }


        /// <summary>
        ///     hàm thực hiện chọn thông tin bệnh nhân
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void grdList_ColumnButtonClick(object sender, ColumnActionEventArgs e)
        {
            if (!Utility.isValidGrid(grdList)) return;
            if (e.Column.Key == "colChooseBN")
            {
                BeginExam();
            }
            if (e.Column.Key == "cmdThemThuocVT")
            {
                //kê thuốc vật tư cho bệnh nhân
                BeginDrug();

            }
            if (e.Column.Key == "cmdtrangthai")
            {
                int idChidinhchitiet =
                    Utility.Int32Dbnull(grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value,
                        -1);
                if (idChidinhchitiet > 0)
                {
                    _objKcbChidinhclsChitiet = KcbChidinhclsChitiet.FetchByID(idChidinhchitiet);
                    if (_objKcbChidinhclsChitiet != null)
                    {
                        _objKcbChidinhclsChitiet.IdKhoaThuchien = globalVariables.IdKhoaNhanvien;
                        _objKcbChidinhclsChitiet.IdPhongThuchien = globalVariables.gv_intPhongNhanvien;
                        _objKcbChidinhclsChitiet.IdBacsiThuchien = globalVariables.gv_intIDNhanvien;
                        _objKcbChidinhclsChitiet.KetQua = txtketluan.Text.Trim();
                        _objKcbChidinhclsChitiet.TrangThai = 4;
                        _objKcbChidinhclsChitiet.NguoiThuchien = globalVariables.UserName;
                        _objKcbChidinhclsChitiet.NgayThuchien = globalVariables.SysDate;
                        _objKcbChidinhclsChitiet.IsNew = false;
                        _objKcbChidinhclsChitiet.MarkOld();
                        _objKcbChidinhclsChitiet.Save();
                        grdList.CurrentRow.BeginEdit();
                        grdList.CurrentRow.Cells["ten_trangthai"].Value = "Đã thực hiện";
                        grdList.CurrentRow.Cells["trang_thai"].Value = 4;
                        grdList.CurrentRow.EndEdit();
                        grdList.CurrentRow.Delete();
                    }

                }



            }
        }

        private void BeginExam()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                TabInfo.SelectedTab = TabInfo.TabPages[0];
                Application.DoEvents();
                var dr = grdList.CurrentRow.DataRow as DataRowView;
                //Fill Infor
                Utility.SetMsg(lblMsg, "Đang nạp thông tin bệnh nhân...", false);
                txtMaluotkham.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.MaLuotkham], "");
                txtTenBN.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenBenhnhan], "");
                txtIdBenhnhan.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.IdBenhnhan], "");
                txtGioitinh.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.GioiTinh], "");
                txtTuoi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.Tuoi], "");
                txtdienthoai.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.DienThoai], "");
                txtDiaChi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.DiaChi], "");
                txtObjectType_Name.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenDoituongKcb], "");

                txtDiachiBHYT.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.DiachiBhyt], "");
                txtSoBHYT.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.MatheBhyt], "");
                txtPtram.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.PtramBhyt], "");
                dtpNgayhethanBHYT.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.NgayketthucBhyt], "");
                ResetImages();
                //Fill Detail
                txtIdKham.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.IdKham], "");
                txtidchidinhchitiet.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.IdChitietchidinh], "");
                txtIdDichvuChitiet.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.IdChitietdichvu], "");
                txtTendichvu.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.TenChitietdichvu], "");
                txtPhongchidinh.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.TenPhongchidinh], "");
                txtBSChidinh.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.TenBacsiChidinh], "");
                txtChanDoan.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.ChanDoan], "");
                txtmaysieuam.SetCode(Utility.sDbnull(dr[VKcbChidinhcl.Columns.TenMaytao], ""));
                txtnguoithuchien.SetCode(Utility.sDbnull(dr["nguoi_thuchien"], ""));

                if (Utility.sDbnull(dr["ngay_batdau_th"], "") != "")
                {
                    dtpNgayBatDauThucHien.Enabled = true;
                    dtpNgayBatDauThucHien.IsNullDate = false;
                    dtpNgayBatDauThucHien.Text = Utility.sDbnull(dr["ngay_batdau_th"], "");
                }

                else
                {
                    dtpNgayBatDauThucHien.Enabled = false;
                    dtpNgayBatDauThucHien.IsNullDate = true;
                }

                if (Utility.sDbnull(dr["ngay_thuchien"], "") != "")
                {
                    dtpNgayBatDauThucHien.Enabled = true;
                    dtpNgayThucHien.IsNullDate = false;
                    dtpNgayThucHien.Text = Utility.sDbnull(dr["ngay_thuchien"], "");
                }
                else
                {
                    dtpNgayBatDauThucHien.Enabled = false;
                    dtpNgayThucHien.IsNullDate = true;
                }
                //txtGhiChu.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.MotaThem], "");
                chkXacnhan.Checked = Utility.ByteDbnull(dr[VKcbChidinhcl.Columns.TrangThai], 0) == 4;
                //FtpClient.CurrentDirectory = FtpClientCurrentDirectory;
                if (dr != null)
                {
                    CheckImages(dr.Row);
                    Utility.SetMsg(lblMsg, "Đang download ảnh từ FTP...", false);
                    LoadImage(imgBox1, Utility.sDbnull(dr["Local1"], ""), Utility.sDbnull(dr[VKcbChidinhcl.Columns.ImgPath1], ""));
                    LoadImage(imgBox2, Utility.sDbnull(dr["Local2"], ""), Utility.sDbnull(dr[VKcbChidinhcl.Columns.ImgPath2], ""));
                    LoadImage(imgBox3, Utility.sDbnull(dr["Local3"], ""), Utility.sDbnull(dr[VKcbChidinhcl.Columns.ImgPath3], ""));
                    LoadImage(imgBox4, Utility.sDbnull(dr["Local4"], ""), Utility.sDbnull(dr[VKcbChidinhcl.Columns.ImgPath4], ""));
                }
                pic1.Tag = imgBox1.Tag;
                pic2.Tag = imgBox2.Tag;
                pic3.Tag = imgBox3.Tag;
                pic4.Tag = imgBox4.Tag;
                _objKcbChidinhclsChitiet = KcbChidinhclsChitiet.FetchByID(Utility.Int32Dbnull(txtidchidinhchitiet.Text, -1));
                DmucDichvuclsChitiet objDichvuchitiet = DmucDichvuclsChitiet.FetchByID(Utility.Int32Dbnull(txtIdDichvuChitiet.Text, -1));
                txtketluan._Text = _objKcbChidinhclsChitiet.KetQua;

                DataTable dtMauQk = clsHinhanh.HinhanhLaydanhsachMauKQtheoDichvuCLS(objDichvuchitiet.IdChitietdichvu);
                txtMauKQ.Init(dtMauQk,
                    new List<string>
                    {
                        QheDichvuMauketqua.Columns.MaMauKQ,
                        QheDichvuMauketqua.Columns.MaMauKQ,
                        DmucChung.Columns.Ten
                    });

                new KCB_HinhAnh().UpdateXacNhanDaThucHien(_vIdChitietchidinh, 2);
                ModifyButtonAssignDetail_Status();

            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:" + exception.Message);
            }
            finally
            {
                LoadFileKetQua(Utility.Int32Dbnull(txtidchidinhchitiet.Text, -1));
                LoadFilesForCurrentCase();
                LoadThongtinthuchien(Utility.Int32Dbnull(txtidchidinhchitiet.Text, -1));
                Utility.SetMsg(lblMsg, "Mời bạn tiếp tục làm việc...", false);
                Cursor = Cursors.Default;
                ModifyCommand();
            }
        }
        DataTable m_dtPresDetail = new DataTable();
        private void BeginDrug()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                TabInfo.SelectedTab = TabInfo.TabPages[2];
                Application.DoEvents();
                var dr = grdList.CurrentRow.DataRow as DataRowView;
                //Fill Infor
                Utility.SetMsg(lblMsg, "Đang nạp thông tin bệnh nhân...", false);
                txtMaluotkham.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.MaLuotkham], "");
                txtTenBN.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenBenhnhan], "");
                txtIdBenhnhan.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.IdBenhnhan], "");
                txtGioitinh.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.GioiTinh], "");
                txtTuoi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.Tuoi], "");
                txtDiaChi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.DiaChi], "");
                txtObjectType_Name.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenDoituongKcb], "");
                txtDiachiBHYT.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.DiachiBhyt], "");
                txtSoBHYT.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.MatheBhyt], "");
                txtPtram.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.PtramBhyt], "");
                dtpNgayhethanBHYT.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.NgayketthucBhyt], "");
                ResetImages();
                //Fill Detail
                txtIdKham.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.IdKham], "");
                txtidchidinhchitiet.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.IdChitietchidinh], "");
                txtIdDichvuChitiet.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.IdChitietdichvu], "");
                idchidinhchitiet = Utility.Int32Dbnull(dr[VKcbChidinhcl.Columns.IdChitietchidinh], "-1");
                IdDichvuChitiet = Utility.Int32Dbnull(dr[VKcbChidinhcl.Columns.IdChitietdichvu], "-1");
                txtTendichvu.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.TenChitietdichvu], "");
                txtPhongchidinh.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.TenPhongchidinh], "");
                txtBSChidinh.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.TenBacsiChidinh], "");
                txtChanDoan.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.ChanDoan], "");
                chkXacnhan.Checked = Utility.ByteDbnull(dr[VKcbChidinhcl.Columns.TrangThai], 0) == 4;
                //lấy thông tin kê đơn
                m_dtPresDetail = _KCB_THAMKHAM.LayDSachThuocTheoIdChidinhChitiet(Utility.Int32Dbnull(dr[VKcbLuotkham.Columns.IdBenhnhan], -1),
                                                  Utility.sDbnull(dr[VKcbLuotkham.Columns.MaLuotkham], ""),
                                                  idchidinhchitiet);


                Utility.SetDataSourceForDataGridEx(grdPresDetail, m_dtPresDetail, false, true, "",
                                               KcbDonthuocChitiet.Columns.SttIn);
                //kê đơn
                objLuotkham = new Select().From(KcbLuotkham.Schema)
                  .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(dr[VKcbLuotkham.Columns.MaLuotkham], ""))
                  .And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(dr[VKcbLuotkham.Columns.IdBenhnhan], "")).ExecuteSingle<KcbLuotkham>();

                //  DataTable dtkt = SPs.KcbGetthongtinLuotkham(Utility.sDbnull(dr[VKcbLuotkham.Columns.MaLuotkham], ""), Utility.Int64Dbnull (dr[VKcbLuotkham.Columns.IdBenhnhan], "")).GetDataSet().Tables[0];
                if (objLuotkham == null)
                {
                    Utility.ShowMsg("Không tồn tại bệnh nhân! Bạn cần nạp lại thông tin dữ liệu", "Thông Báo");
                    return;
                }
                objBenhnhan = KcbDanhsachBenhnhan.FetchByID(objLuotkham.IdBenhnhan);
                //kiểm tra bệnh nhân có đơn thuốc chưa, nếu co rồi cảnh báo sửa đơn
                ThemMoiDonThuoc();


            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:" + exception.Message);
            }
            finally
            {
                LoadFileKetQua(Utility.Int32Dbnull(txtidchidinhchitiet.Text, -1));
                Utility.SetMsg(lblMsg, "Mời bạn tiếp tục làm việc...", false);
                Cursor = Cursors.Default;
                ModifyCommand();
            }
        }

        private void ThemMoiDonThuoc()
        {
            try
            {

                if (objLuotkham != null && objBenhnhan != null)
                {
                    // KeDonThuocTheoDoiTuong();
                    var frm = new frm_KCB_KE_DONTHUOC("THUOC");
                    frm.em_Action = action.Insert;
                    frm.objLuotkham = objLuotkham;
                    frm._Chandoan = txtChanDoan.Text; ;
                    frm.id_kham = Utility.Int32Dbnull(-1);
                    frm.objRegExam = null;
                    frm.txtPatientCode.Text = Utility.sDbnull(objLuotkham.MaLuotkham);
                    frm.txtPatientID.Text = Utility.sDbnull(objLuotkham.IdBenhnhan, "-1");
                    frm.txtSoDT.Text = Utility.sDbnull(objBenhnhan.DienThoai, "");
                    frm.txtPatientName.Text = Utility.sDbnull(objBenhnhan.TenBenhnhan, "");
                    frm.txtYearBirth.Text = Utility.sDbnull(objBenhnhan.NamSinh, "");
                    frm.txtSex.Text = Utility.sDbnull(objBenhnhan.GioiTinh, "");
                    frm.txtPres_ID.Text = "-1";
                    frm.noitru = 0;
                    frm.v_id_chitietchidinh = idchidinhchitiet;
                    frm.v_id_chitietdichvu = IdDichvuChitiet;
                    frm.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
                    frm.ShowDialog();

                    if (!frm.m_blnCancel)
                    {
                        LayThongTinDonThuoc(Utility.Int32Dbnull(objLuotkham.IdBenhnhan), Utility.sDbnull(objLuotkham.MaLuotkham), Utility.Int32Dbnull(idchidinhchitiet));
                    }
                }

            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.ToString());
            }
            finally
            {

            }
        }
        private bool Donthuoc_DangXacnhan(int pres_id)
        {
            var _item =
                new Select().From(KcbDonthuoc.Schema).Where(KcbDonthuoc.IdDonthuocColumn).IsEqualTo(pres_id).And(
                    KcbDonthuoc.TrangThaiColumn).IsEqualTo(1).ExecuteSingle<KcbDonthuoc>();
            if (_item != null) return true;
            return false;
        }
        private void UpdateDonThuoc()
        {
            try
            {
                if (grdPresDetail.CurrentRow != null && grdPresDetail.CurrentRow.RowType == RowType.Record)
                {
                    if (objLuotkham != null)
                    {
                        int Pres_ID = Utility.Int32Dbnull(grdPresDetail.GetValue(KcbDonthuocChitiet.Columns.IdDonthuoc));
                        if (Donthuoc_DangXacnhan(Pres_ID))
                        {
                            Utility.ShowMsg(
                                "Đơn thuốc này đang ở trạng thái đã duyệt cho Bệnh nhân nên không thể chỉnh sửa. Đề nghị quay lại hỏi bộ phận cấp phát thuốc tại phòng Dược");
                            return;
                        }
                        var v_collect = new Select().From(KcbDonthuocChitiet.Schema.TableName)
                            .Where(KcbDonthuocChitiet.TrangthaiThanhtoanColumn.ColumnName).IsEqualTo(1)
                            .And(KcbDonthuocChitiet.IdDonthuocColumn.ColumnName).IsEqualTo(Pres_ID)
                            .ExecuteAsCollection<KcbDonthuocChitietCollection>();
                        if (v_collect.Count > 0)
                        {
                            Utility.ShowMsg(
                                "Đơn thuốc bạn đang chọn sửa đã được thanh toán. Muốn sửa lại đơn thuốc Bạn cần phải liên hệ với bộ phận Thanh toán để hủy thanh toán và Bộ phận cấp thuốc để hủy xác nhận đơn thuốc tại kho thuốc");
                            return;
                        }
                        KcbDonthuoc objPrescription = KcbDonthuoc.FetchByID(Pres_ID);
                        if (objPrescription != null)
                        {
                            var frm = new frm_KCB_KE_DONTHUOC("THUOC");
                            frm.em_Action = action.Update;
                            frm._Chandoan = txtChanDoan.Text;

                            frm.noitru = 0;
                            frm.objLuotkham = objLuotkham;
                            frm.id_kham = Utility.Int32Dbnull(-1);
                            frm.objRegExam = null;
                            frm.txtPatientCode.Text = Utility.sDbnull(objLuotkham.MaLuotkham);
                            frm.txtPatientID.Text = Utility.sDbnull(objBenhnhan.IdBenhnhan, "-1");
                            frm.txtSoDT.Text = Utility.sDbnull(objBenhnhan.DienThoai, "");
                            frm.txtPatientName.Text = Utility.sDbnull(objBenhnhan.TenBenhnhan, "");
                            frm.txtYearBirth.Text = Utility.sDbnull(objBenhnhan.NamSinh, "");
                            frm.txtSex.Text = Utility.sDbnull(objBenhnhan.GioiTinh, "");
                            frm.txtPres_ID.Text = Utility.sDbnull(objPrescription.IdDonthuoc);
                            frm.v_id_chitietchidinh = idchidinhchitiet;
                            frm.v_id_chitietdichvu = IdDichvuChitiet;
                            frm.CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
                            frm.ShowDialog();
                            if (!frm.m_blnCancel)
                            {
                                DataTable m_dtPresDetail = _KCB_THAMKHAM.LayDSachThuocTheoIdChidinhChitiet(Utility.Int32Dbnull(objLuotkham.IdBenhnhan, -1),
                                    Utility.sDbnull(objLuotkham.MaLuotkham, ""),
                                    idchidinhchitiet);
                                Utility.SetDataSourceForDataGridEx(grdPresDetail, m_dtPresDetail, false, true, "",
                                                               KcbDonthuocChitiet.Columns.SttIn);
                                Utility.GotoNewRowJanus(grdPresDetail, KcbDonthuocChitiet.Columns.IdDonthuoc,
                                                        Utility.sDbnull(frm.txtPres_ID.Text));

                            }
                        }
                    }
                }
            }
            catch
            {
            }
            finally
            {

            }
        }

        DataTable dtKetquaEkip = new DataTable();
        private void LoadThongtinthuchien(long idChiTietChiDinh)
        {
            try
            {
                dtKetquaEkip =
                    new Select().From(KcbKetquaEkip.Schema)
                        .Where(KcbKetquaEkip.Columns.IdChitietchidinh)
                        .IsEqualTo(idChiTietChiDinh)
                        .ExecuteDataSet()
                        .Tables[0];
                Utility.SetDataSourceForDataGridEx_Basic(grdEkip, dtKetquaEkip, true, true, "", "");

            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi: " + ex.Message);
            }
        }
        private void LoadFileKetQua(long idChiTietChiDinh)
        {
            try
            {
                KcbKetquaHa objKetquaHa =
                    new Select().From(KcbKetquaHa.Schema)
                        .Where(KcbKetquaHa.Columns.IdChiTietChiDinh)
                        .IsEqualTo(idChiTietChiDinh)
                        .ExecuteSingle<KcbKetquaHa>();
                if (objKetquaHa != null)
                {
                    if (Utility.sDbnull(objKetquaHa.NameFile, "") == "")
                    {
                        txtMauKQ._Text = objKetquaHa.NameFile;
                        txtMauchuan.Text = objKetquaHa.NameFile;
                    }
                    txttrucnc.Text = Utility.sDbnull(objKetquaHa.TrucNc, "");
                    txtvongmac.Text = Utility.sDbnull(objKetquaHa.MatVongmac, "");
                    txtdichkinh.Text = Utility.sDbnull(objKetquaHa.MatDichkinh, "");
                    txtdanhmucketqua.SetId(objKetquaHa.IdMauketqua);
                    DynamicValue objDynamicValue = DynamicValue.FetchByID(objKetquaHa.IdMauketqua);
                    if (objDynamicValue != null)
                    {
                        txtMauchuan.Text = objDynamicValue.MaDoc;
                        DocChuan = objDynamicValue.MaDoc;

                    }
                    txtNoiDung.Text = objKetquaHa.ContentHtml;
                }
                else
                {
                    txtdanhmucketqua.SetId(-1);
                    txtdanhmucketqua__OnEnterMe();
                    txtNoiDung.Text = null;
                }
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Không tồn tại File" + exception.Message);
            }

        }
        private void FillDynamicValues()
        {
            try
            {

                DataTable dtData = clsHinhanh.GetDynamicFieldsValues(Utility.Int32Dbnull(txtIdDichvuChitiet.Text),
                    txtMauKQ.MyCode, "", "", -1, Utility.Int32Dbnull(txtidchidinhchitiet.Text));

                foreach (DataRow dr in dtData.Select("1=1", "Stt_hthi"))
                {
                    dr[DynamicValue.Columns.IdChidinhchitiet] = Utility.Int32Dbnull(txtidchidinhchitiet.Text);
                    var ucTextSysparam = new ucDynamicParam(dr, true);

                    ucTextSysparam.TabStop = true;
                    ucTextSysparam.TabIndex = 10 +
                                              Utility.Int32Dbnull(dr[DynamicField.Columns.Stt],
                                                  10);

                    ucTextSysparam.Init();
                }
            }
            catch (Exception ex)
            {
                if (globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(ex.ToString());
                }
            }
        }
        private void CheckImages(DataRow dr)
        {
            try
            {
                if (Utility.Byte2Bool(dr[KcbChidinhclsChitiet.Columns.FTPImage]))
                {
                    //  var lstImgFiles = new List<string>();

                    //THU_VIEN_CHUNG.Laygiatrithamsohethong("PACS_SHAREDFOLDER", "", true);
                    //THU_VIEN_CHUNG.Laygiatrithamsohethong("PACS_IMAGEREPLACEPATH", "",  true);
                    //FtpClient.CurrentDirectory = string.Format("{0}{1}", FtpClientCurrentDirectory, txtidchidinhchitiet.Text);

                    string strfile1 = Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath1], "");
                    string localfile1 = string.Format(@"{0}\{1}\{2}", _baseDirectory, txtidchidinhchitiet.Text,
                        Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath1], ""));

                    if (strfile1 != "")
                    {
                        dr["Local1"] = localfile1;
                    }
                    string strfile2 = Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath2], "");
                    string localfile2 = string.Format(@"{0}\{1}\{2}", _baseDirectory, txtidchidinhchitiet.Text,
                        Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath2], ""));

                    if (strfile2 != "")
                    {
                        dr["Local2"] = localfile2;
                    }
                    string strfile3 = Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath3], "");
                    string localfile3 = string.Format(@"{0}\{1}\{2}", _baseDirectory, txtidchidinhchitiet.Text,
                        Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath3], ""));

                    if (strfile3 != "")
                    {
                        dr["Local3"] = localfile3;
                    }
                    string strfile4 = Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath4], "");
                    string localfile4 = string.Format(@"{0}\{1}\{2}", _baseDirectory, txtidchidinhchitiet.Text,
                        Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.ImgPath4], ""));

                    if (strfile4 != "")
                    {
                        dr["Local4"] = localfile4;
                    }
                }
                else
                {
                    dr["Local1"] = dr[KcbChidinhclsChitiet.Columns.ImgPath1];
                    dr["Local2"] = dr[KcbChidinhclsChitiet.Columns.ImgPath2];
                    dr["Local3"] = dr[KcbChidinhclsChitiet.Columns.ImgPath3];
                    dr["Local4"] = dr[KcbChidinhclsChitiet.Columns.ImgPath4];
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }


        /// <summary>
        ///     hàm thực hiện việc thông tin status
        /// </summary>
        private void ModifyButtonAssignDetail_Status()
        {
            try
            {
                if (Utility.Coquyen("hinhanh_chinhsuaketqua"))
                {
                    cmdSaveAndAccept.Enabled = true;
                    cmdSave.Enabled = true;
                    chkXacnhan.Checked = true;
                }
                else
                {
                    if (!Utility.isValidGrid(grdList)) return;
                    cmdSaveAndAccept.Enabled = Utility.Int32Dbnull(grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value, 0) <= 3;
                    cmdSave.Enabled = Utility.Int32Dbnull(grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value, 0) <= 3;
                    chkXacnhan.Checked = Utility.Int32Dbnull(grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value, 0) >= 2;
                }
            }
            catch (Exception ex)
            {

                Utility.ShowMsg(ex.ToString());
            }
        }

        /// <summary>
        ///     hàm thực hiện làm sách đường dẫn
        /// </summary>
        private void ResetImages()
        {
            imgBox1._img.Source = null;
            imgBox1.Tag = "";

            imgBox4._img.Source = null;
            imgBox4.Tag = "";

            imgBox2._img.Source = null;
            imgBox2.Tag = "";

            imgBox3._img.Source = null;
            imgBox3.Tag = "";
        }

        private void toolAccept_Click(object sender, EventArgs e)
        {
            try
            {
                _vIdChitietchidinh =
                    Utility.Int32Dbnull(grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value,
                        -1);

                ActionResult actionResult =
                    new KCB_HinhAnh().UpdateXacNhanDaThucHien(
                        _vIdChitietchidinh, 4);
                switch (actionResult)
                {
                    case ActionResult.Success:
                        grdList.CurrentRow.BeginEdit();
                        grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value = 4;
                        grdList.CurrentRow.Cells["ten_trangthai"].Value = GetAsssignDetailStatus(4);
                        grdList.CurrentRow.Cells["snguoi_thuchien"].Value = globalVariables.gv_strTenNhanvien;
                        grdList.CurrentRow.EndEdit();
                        grdList.UpdateData();
                        grdList.Refresh();
                        _mDKcbChidinhclsChitiet.AcceptChanges();
                        break;
                    case ActionResult.Error:
                        Utility.ShowMsg("Có lỗi trong quá trình xác nhận", "Thông báo", MessageBoxIcon.Error);
                        break;
                }
                ModifyButtonAssignDetail_Status();
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
        }

        /// <summary>
        ///     hàm thực hiện việc in phiếu kết quả
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolPrintRadio_Click(object sender, EventArgs e)
        {
            Int64 idchidinhchitiet = Utility.Int64Dbnull(grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, -1);
            DataSet ds = new Select().From(KcbKetquaHa.Schema).Where(KcbKetquaHa.Columns.IdChiTietChiDinh).IsEqualTo(idchidinhchitiet).ExecuteDataSet();
            if (ds.Tables[0].Rows.Count <= 0)
            {
                Utility.ShowMsg("Không có file kết quả để in");
            }
            else
            {
                cmdPrintRadio.PerformClick();
            }
        }

        /// <summary>
        ///     hàm thực hiện viêc hủy bỏ kết quả
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolUnAccept_Click(object sender, EventArgs e)
        {
            if (globalVariables.UserName == "ADMIN" ||
                Utility.sDbnull(grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.NguoiThuchien].Value, "") ==
                globalVariables.UserName)
            {
                ActionResult actionResult =
                    new KCB_HinhAnh().UpdateXacNhanDaThucHien(
                        _vIdChitietchidinh, 3); //Trạng thái đang nhập kết quả

                switch (actionResult)
                {
                    case ActionResult.Success:
                        grdList.CurrentRow.BeginEdit();
                        grdList.CurrentRow.Cells[KcbChidinhclsChitiet.Columns.TrangThai].Value = 3;
                        grdList.CurrentRow.Cells["ten_trangthai"].Value = GetAsssignDetailStatus(3);
                        grdList.CurrentRow.EndEdit();
                        grdList.UpdateData();
                        grdList.Refresh();
                        _mDKcbChidinhclsChitiet.AcceptChanges();
                        break;
                    case ActionResult.Error:
                        Utility.ShowMsg("Có lỗi trong quá trình xác nhận", "Thông báo", MessageBoxIcon.Error);
                        break;
                }
            }
            else
            {
                Utility.ShowMsg(
                    "Kết quả này được xác nhận bởi bác sĩ khác nên bạn không được phép hủy hoặc thay đổi. Muốn thay đổi bạn cần đăng nhập là Admin hoặc liên hệ bác sĩ xác nhận kết quả này");
            }
        }

        /// <summary>
        ///     nhan chuột phải thực hiện việc xử lý thông tin của phần chuẩn đoán đưa bệnh nhân vào chẩn đoán
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolChooseBN_Click(object sender, EventArgs e)
        {
            // if (!InValiRadio()) return;
            BeginExam();
        }

        #endregion

        #region "Khu vực xử lý thông tin ảnh"

        private readonly string _path = Application.StartupPath;
        private ActionResult _actionResult = ActionResult.Error;

        private string _baseDirectory = string.Format("{0}{1}", AppDomain.CurrentDomain.BaseDirectory, "Radio\\");

        private string _localpath1 = "";
        private string _localpath2 = "";
        private string _localpath3 = "";
        private string _localpath4 = "";

        // private Logger log;
        private string UploadFile(string sourcePath, string sFileName)
        {
            try
            {
                if (string.IsNullOrEmpty(sourcePath)) return "";
                if (File.Exists(sourcePath))
                {
                    string eMessage = "";
                    byte[] _byteFile = File.ReadAllBytes(sourcePath);
                    FileData objFileData = new FileData();
                    objFileData.FileGroup = "CDHA";
                    objFileData.FileName = Path.GetFileName(sourcePath);
                    objFileData.FilePath = string.Format("{0}/{1}", objLuotkham.MaLuotkham, txtidchidinhchitiet.Text);
                    objFileData.FileBase64 = Convert.ToBase64String(_byteFile, 0, _byteFile.Length,
                        Base64FormattingOptions.InsertLineBreaks);
                    bool kt = fileBusiness.WriteFileServer(objFileData, ref eMessage);
                    if (kt)
                    {
                        _log.Trace("Đẩy file thành công lên server: " + eMessage);
                    }
                    else
                    {
                        _log.Error("Đẩy file không thành công lên server: " + eMessage);
                    }
                    return objFileData.FilePath + "/" + objFileData.FileName;

                }
                else
                {
                    _log.Trace("Không tồn tại file theo url:  " + sourcePath);
                    return "";
                }

                //if (Utility.DoTrim(sourcePath) == "" || !File.Exists(sourcePath)) return "";
                //string newDirName = txtidchidinhchitiet.Text;
                //string ftpCurrentDirectory = FtpClientCurrentDirectory + newDirName;
                //if (!FtpClient.FtpDirectoryExists(ftpCurrentDirectory))
                //    FtpClient.FtpCreateDirectory(ftpCurrentDirectory);
                //string fileName = Guid.NewGuid() + Path.GetExtension(sFileName);
                //string uploadDirectory = string.Format("{0}/{1}", ftpCurrentDirectory, fileName);
                //FtpClient.CurrentDirectory = FtpClientCurrentDirectory;
                //FtpClient.Upload(sourcePath, uploadDirectory);

            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return "";
            }
        }
        private string UploadFileResult(string sourcePath, string sFileName)
        {
            try
            {
                string eMessage = "";
                byte[] _byteFile = File.ReadAllBytes(sourcePath);
                FileData objFileData = new FileData();
                objFileData.FileGroup = "CDHA";
                objFileData.FileName = sFileName;
                objFileData.FilePath = string.Format("{0}/{1}", objLuotkham.MaLuotkham, txtidchidinhchitiet.Text);
                objFileData.FileBase64 = Convert.ToBase64String(_byteFile, 0, _byteFile.Length,
                    Base64FormattingOptions.InsertLineBreaks);
                bool kt = fileBusiness.WriteFileServer(objFileData, ref eMessage);
                if (kt)
                {
                    _log.Trace("Đẩy file thành công lên server: " + eMessage);
                }
                else
                {
                    _log.Error("Đẩy file không thành công lên server: " + eMessage);
                }
                //if (Utility.DoTrim(sourcePath) == "" || !File.Exists(sourcePath)) return "";
                //string newDirName = txtidchidinhchitiet.Text;
                //string ftpCurrentDirectory = FtpClientCurrentDirectory + newDirName;
                //if (!FtpClient.FtpDirectoryExists(ftpCurrentDirectory))
                //    FtpClient.FtpCreateDirectory(ftpCurrentDirectory);
                //string fileName = sFileName;
                //string uploadDirectory = string.Format("{0}/{1}", ftpCurrentDirectory, fileName);
                //FtpClient.CurrentDirectory = FtpClientCurrentDirectory;
                //FtpClient.Upload(sourcePath, uploadDirectory);
                return objFileData.FilePath + "/" + objFileData.FileName;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return "";
            }
        }
        private void Try2DelImageOnFtpFolder()
        {
            if (!Directory.Exists(_baseDirectory)) return;
            foreach (string file in Directory.GetFiles(_baseDirectory))
            {
                try
                {
                    File.Delete(file);
                }
                catch (Exception ex)
                {
                    Utility.CatchException(ex);
                }
            }
        }
        private KcbChidinhclsChitiet CreateAssignDetail()
        {
            try
            {
                Utility.SetMsg(lblMsg, "", false);

                if (_objKcbChidinhclsChitiet == null)
                {
                    Utility.ShowMsg(
                        "Chỉ định cận lâm sàng này đã được người khác xóa hoặc sửa đổi. Đề nghị bạn nhấn lại nút tìm kiếm để kiểm tra lại");
                    return null;
                }
                _objKcbChidinhclsChitiet.FTPImage = Utility.Bool2byte(PropertyLib._FTPProperties.Push2FTP);
                if (chkSaveImg.Checked)
                {
                    if (PropertyLib._FTPProperties.Push2FTP)
                    {
                        Utility.SetMsg(lblMsg, "Đang xóa ảnh khỏi FTP...", false);
                        Try2DelImageOnFtp(_objKcbChidinhclsChitiet.ImgPath1);
                        Try2DelImageOnFtp(_objKcbChidinhclsChitiet.ImgPath2);
                        Try2DelImageOnFtp(_objKcbChidinhclsChitiet.ImgPath3);
                        Try2DelImageOnFtp(_objKcbChidinhclsChitiet.ImgPath4);

                        string local1 = _objKcbChidinhclsChitiet.ImgPath1;
                        string local2 = _objKcbChidinhclsChitiet.ImgPath2;
                        string local3 = _objKcbChidinhclsChitiet.ImgPath3;
                        string local4 = _objKcbChidinhclsChitiet.ImgPath4;

                        Utility.SetMsg(lblMsg, "Đang cập nhật lại ảnh trên FTP...", false);
                        _objKcbChidinhclsChitiet.ImgPath1 = UploadFile(Utility.sDbnull(pic1.Tag, ""), Utility.sDbnull(pic1.Tag, ""));
                        _objKcbChidinhclsChitiet.ImgPath2 = UploadFile(Utility.sDbnull(pic2.Tag, ""), Utility.sDbnull(pic2.Tag, ""));
                        _objKcbChidinhclsChitiet.ImgPath3 = UploadFile(Utility.sDbnull(pic3.Tag, ""), Utility.sDbnull(pic3.Tag, ""));
                        _objKcbChidinhclsChitiet.ImgPath4 = UploadFile(Utility.sDbnull(pic4.Tag, ""), Utility.sDbnull(pic4.Tag, ""));

                        Utility.SetMsg(lblMsg, "Đang cập nhật ảnh trên Local...", false);
                        Try2CopyImages2Local(Utility.sDbnull(pic1.Tag, ""), _objKcbChidinhclsChitiet.ImgPath1, ref _localpath1);
                        Try2CopyImages2Local(Utility.sDbnull(pic2.Tag, ""), _objKcbChidinhclsChitiet.ImgPath2, ref _localpath2);
                        Try2CopyImages2Local(Utility.sDbnull(pic3.Tag, ""), _objKcbChidinhclsChitiet.ImgPath3, ref _localpath3);
                        Try2CopyImages2Local(Utility.sDbnull(pic4.Tag, ""), _objKcbChidinhclsChitiet.ImgPath4, ref _localpath4);

                        imgBox1.Tag = _localpath1;
                        imgBox2.Tag = _localpath2;
                        imgBox3.Tag = _localpath3;
                        imgBox4.Tag = _localpath4;

                        Utility.SetMsg(lblMsg, "Đang xóa ảnh khỏi Local...", false);
                        Try2DelImageOnLocal(local1);
                        Try2DelImageOnLocal(local2);
                        Try2DelImageOnLocal(local3);
                        Try2DelImageOnLocal(local4);
                    }
                    else
                    {
                        _localpath1 = Utility.sDbnull(pic1.Tag, "");
                        _localpath2 = Utility.sDbnull(pic2.Tag, "");
                        _localpath3 = Utility.sDbnull(pic3.Tag, "");
                        _localpath4 = Utility.sDbnull(pic4.Tag, "");

                        _objKcbChidinhclsChitiet.ImgPath1 = Utility.sDbnull(pic1.Tag, "");
                        _objKcbChidinhclsChitiet.ImgPath2 = Utility.sDbnull(pic2.Tag, "");
                        _objKcbChidinhclsChitiet.ImgPath3 = Utility.sDbnull(pic3.Tag, "");
                        _objKcbChidinhclsChitiet.ImgPath4 = Utility.sDbnull(pic4.Tag, "");
                    }
                }

                pic1.Tag = imgBox1.Tag;
                pic2.Tag = imgBox2.Tag;
                pic3.Tag = imgBox3.Tag;
                pic4.Tag = imgBox4.Tag;
                _objKcbChidinhclsChitiet.IdKhoaThuchien = globalVariables.IdKhoaNhanvien;
                _objKcbChidinhclsChitiet.IdPhongThuchien = globalVariables.gv_intPhongNhanvien;
                _objKcbChidinhclsChitiet.IdBacsiThuchien = globalVariables.gv_intIDNhanvien;  // đây sẽ là người đọc kết quả 
                _objKcbChidinhclsChitiet.TenMaytao = Utility.sDbnull(txtmaysieuam.myCode, "");
                _objKcbChidinhclsChitiet.KetQua = txtketluan.Text.Trim();
                _objKcbChidinhclsChitiet.TrangThai = (byte?)(chkXacnhan.Checked ? 4 : 3);
                _objKcbChidinhclsChitiet.NguoiThuchien = Utility.sDbnull(txtnguoithuchien.MyCode);// đây sẽ là người thực hiện 
                _objKcbChidinhclsChitiet.NgayThuchien = _objKcbChidinhclsChitiet.NgayThuchien ?? THU_VIEN_CHUNG.GetSysDateTime();
                return _objKcbChidinhclsChitiet;
            }
            catch (Exception ex)
            {
                Utility.CatchException("Lỗi khi lưu kết quả hình ảnh", ex);
                return null;
            }
        }

        private bool IsValidData()
        {
            Utility.SetMsg(lblMsg, "", true);

            if (_objKcbChidinhclsChitiet == null)
            {
                Utility.SetMsg(lblMsg, "Bạn cần chọn dịch vụ cần nhập kết quả trước khi Lưu", true);
                TabInfo.SelectedTab = tabDanhsach;
                return false;
            }
            //if (_objKcbChidinhclsChitiet.NgayBatdauTh != null
            //    && (_objKcbChidinhclsChitiet.NgayBatdauTh - THU_VIEN_CHUNG.GetSysDateTime()).Value.TotalMinutes <= Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_THOIGIAN_THUCHIEN", "3", false)))
            //{
            //    Utility.SetMsg(lblMsg, "Thời gian thực hiện - thời gian bắt đầu chưa được 3 phút", true);
            //    TabInfo.SelectedTab = tabDanhsach;
            //    return false;
            ////}
            if (Utility.sDbnull(txtmaysieuam.myCode, "") == "" && THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_BUOC_NHAPMAMAY", "0", false) == "1")
            {
                Utility.SetMsg(lblMsg, "Bạn cần chọn máy siêu âm/Xquang... trước khi Lưu", true);
                txtmaysieuam.Focus();
                return false;
            }
            if (Utility.sDbnull(txtnguoithuchien.MyCode, "") == "" && THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_BUOC_NHAPNGUOITH", "0", false) == "1")
            {
                Utility.SetMsg(lblMsg, "Bạn cần chọn người thực hiện", true);
                txtnguoithuchien.Focus();
                return false;
            }
            if (Utility.sDbnull(txtketluan.Text, "") == "" && THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_BUOC_KETLUAN", "0", false) == "1")
            {
                Utility.SetMsg(lblMsg, "Bạn cần nhập kết luận trước khi Lưu", true);
                txtketluan.Focus();
                return false;
            }
            return true;
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                cmdBatdauthuchien.PerformClick();
                if (!IsValidData()) return;
                if (SaveResult())
                {
                    if (chkInsaukhiluu.Checked)
                        cmdPrintRadio_Click(cmdPrintRadio, e);
                    cmdsaveEkip.PerformClick();
                    BeginExam();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                throw;
            }
        }

        private bool SaveResult()
        {
            try
            {
                _localpath1 = "";
                _localpath2 = "";
                _localpath3 = "";
                _localpath4 = "";
                KcbChidinhclsChitiet objAssignDetail = CreateAssignDetail();
                if (objAssignDetail == null) return false;
                _actionResult = new KCB_HinhAnh().PerformActionUpdate(objAssignDetail);
                if (_actionResult == ActionResult.Success)
                {
                    UpdateDataTable(objAssignDetail);
                    UploadAndRegisterAllFiles();
                    string jSonString = Utility.MyClassToJson(objAssignDetail);
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Cập nhập thành công thông tin thực hiện CDHA: {0} ", jSonString), action.Update, "UI");
                }
                else
                    return false;
                return true;
            }
            catch (Exception ex)
            {
                _log.Trace("SaveResult: " + ex.Message);
                return false;
            }
            finally
            {
                Utility.SetMsg(lblMsg, "Mời bạn tiếp tục làm việc...", false);
                //chkSaveImg.Checked = false;
            }
        }
        private bool HasValue(FlowLayoutPanel pnlParent)
        {
            if (pnlParent.Controls.Count <= 0) return true;
            if (THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_BATNHAPKETQUA", "0", true) == "1")
            {
                return pnlParent.Controls.Cast<ucDynamicParam>().Any(ctrl => Utility.DoTrim(ctrl._Giatri) != "");
            }
            return true;
        }

        private void SaveNow(FlowLayoutPanel pnlParent)
        {
            foreach (ucDynamicParam ctrl in pnlParent.Controls)
            {
                if (!ctrl.isSaved)
                    ctrl.Save();
            }
        }

        private void UpdateDataTable(KcbChidinhclsChitiet objAssignDetail)
        {
            try
            {
                if (!Utility.isValidGrid(grdList)) return;

                DataRow dr = _mDKcbChidinhclsChitiet.Select(VKcbChidinhcl.Columns.IdChitietchidinh + "=" +
                                                   txtidchidinhchitiet.Text)[0];
                dr[VKcbChidinhcl.Columns.ImgPath1] = objAssignDetail.ImgPath1;
                dr[VKcbChidinhcl.Columns.ImgPath2] = objAssignDetail.ImgPath2;
                dr[VKcbChidinhcl.Columns.ImgPath3] = objAssignDetail.ImgPath3;
                dr[VKcbChidinhcl.Columns.ImgPath4] = objAssignDetail.ImgPath4;
                if (PropertyLib._FTPProperties.Push2FTP)
                {
                    dr["Local1"] = _localpath1;
                    dr["Local2"] = _localpath2;
                    dr["Local3"] = _localpath3;
                    dr["Local4"] = _localpath4;
                }
                else
                {
                    dr["Local1"] = objAssignDetail.ImgPath1;
                    dr["Local2"] = objAssignDetail.ImgPath2;
                    dr["Local3"] = objAssignDetail.ImgPath3;
                    dr["Local4"] = objAssignDetail.ImgPath4;
                }
                dr[KcbChidinhclsChitiet.Columns.NgayThuchien] = Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.NgayThuchien], "") == "" ? THU_VIEN_CHUNG.GetSysDateTime() : dr[KcbChidinhclsChitiet.Columns.NgayThuchien];
                dr[KcbChidinhclsChitiet.Columns.KetQua] = txtketluan.Text.Trim();
                dr[KcbChidinhclsChitiet.Columns.TrangThai] = chkXacnhan.Checked ? 4 : 3;
                dr["ten_trangthai"] = GetAsssignDetailStatus(chkXacnhan.Checked ? 4 : 3);
                dtpNgayThucHien.Value = Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.NgayThuchien], "") == "" ? THU_VIEN_CHUNG.GetSysDateTime() : Convert.ToDateTime(dr[KcbChidinhclsChitiet.Columns.NgayThuchien]);
                dr["snguoi_thuchien"] = txtnguoithuchien.Text;
                dr["nguoi_thuchien"] = txtnguoithuchien.MyCode;
                dr["ten_maytao"] = txtmaysieuam.myCode;

                //_mDKcbChidinhclsChitiet.AcceptChanges();
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
        }

        private void InitData()
        {
            try
            {
                DataTable data = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, -1);
                //VNS.Libs.DataBinding.BindDataCombobox(this.cboDoctorAssign, data, DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.TenNhanvien, "---Bác sỹ chỉ định---",true);
                //if (globalVariables.gv_intIDNhanvien <= 0)
                //{
                //    if (this.cboDoctorAssign.Items.Count > 0)
                //    {
                //        this.cboDoctorAssign.SelectedIndex = 0;
                //    }
                //}
                //else
                //{
                //    this.cboDoctorAssign.SelectedIndex = Utility.GetSelectedIndex(this.cboDoctorAssign, globalVariables.gv_intIDNhanvien.ToString());
                //}  
                txtketluan.Init();
                txtnguoithuchien.Init(globalVariables.gv_dtDmucNhanvien,
                              new List<string>
                                  {
                                      DmucNhanvien.Columns.IdNhanvien,
                                      DmucNhanvien.Columns.MaNhanvien,
                                      DmucNhanvien.Columns.TenNhanvien
                                  });
                DataBinding.BindDataCombobox(cboObjectType, THU_VIEN_CHUNG.LaydanhsachDoituongKcb(),
                DmucDoituongkcb.Columns.IdDoituongKcb, DmucDoituongkcb.Columns.TenDoituongKcb, "---Đối tượng KCB---",
                true);
                txtmaysieuam.Init();
                txtVitrithuchien.Init();
                txtNhanvien.Init(data, new List<string>() { DmucNhanvien.Columns.IdNhanvien, DmucNhanvien.Columns.MaNhanvien, DmucNhanvien.Columns.TenNhanvien });
                LoadMauKetQua();
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
        }

        private void LoadMauKetQua()
        {
            DataTable dt =
                   new Select().From(DynamicValue.Schema)
                       .Where(DynamicValue.Columns.TrangThai)
                       .IsEqualTo(1)
                       .ExecuteDataSet()
                       .Tables[0];
            txtdanhmucketqua.Init(dt, new List<string>() { DynamicValue.Columns.Id, DynamicValue.Columns.Ma, DynamicValue.Columns.Giatri });
            txtdanhmucketqua.SetId(-1);

        }
        private string GetAsssignDetailStatus(int assginDetailStatus)
        {
            string assginDetailStatusName = "Chưa thực hiện";
            switch (assginDetailStatus)
            {
                case 0:
                    assginDetailStatusName = "Chưa thực hiện";
                    break;
                case 1:
                    assginDetailStatusName = "Đã chuyển CLS";
                    break;
                case 2:
                    assginDetailStatusName = "Đang thực hiện";
                    break;
                case 3:
                    assginDetailStatusName = "Đã có kết quả";
                    break;
                case 4:
                    assginDetailStatusName = "Đã xác nhận";
                    break;
            }
            return assginDetailStatusName;
        }

        private void LoadImage(ImgBox pImage, string mylocalImage, string imgPath)
        {
            string eMessage = "";
            try
            {
                if (File.Exists(mylocalImage) && !_mBlnForced2GetImagesFromFtp)
                {
                    pImage.fullName = mylocalImage;
                    pImage.LoadIMg();
                    pImage.Tag = mylocalImage;
                    return;
                }
                if (!string.IsNullOrEmpty(imgPath))
                {
                    FileData objFileData = new FileData();
                    objFileData.FileGroup = "CDHA";
                    objFileData.FileName = Path.GetFileName(imgPath);
                    objFileData.FilePath = imgPath;
                    objFileData.FileBase64 = "";
                    FileDetail fileDetail = fileBusiness.GetFileServer(objFileData, ref eMessage);
                    if (fileDetail != null)
                    {
                        string sPath1 = string.Format(@"{0}\{1}", _baseDirectory, imgPath);
                        File.WriteAllBytes(sPath1, fileDetail.fileByte);
                        pImage.fullName = sPath1;
                        pImage.LoadIMg();
                        pImage.Tag = sPath1;
                        _log.Trace("load anh thu 1");
                    }
                    else //Ảnh trên chính máy tính này
                    {
                        pImage.fullName = imgPath;
                        pImage.LoadIMg();
                        pImage.Tag = imgPath;
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
            finally
            {
                if (pImage._img.Source == null)
                {
                    pImage.fullName = _path + @"\Path\noimage.jpg";
                    pImage.LoadIMg();
                    pImage.Tag = "";
                }
            }
        }

        //private void cmdPrint_Click(object sender, EventArgs e)
        //{
        //    InPhieuHinhAnh(Utility.Int32Dbnull(txtidchidinhchitiet.Text));
        //}

        private void mnuDeleteImage_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    imgBoxtureBox imgBox = ((ContextMenuStrip)((ToolStripMenuItem)sender).GetCurrentParent()).SourceControl as imgBoxtureBox;

            //    imgBox.Image = null;
            //    imgBox.Tag = "";


            //}
            //catch
            //{
            //}
        }

        private void Try2DelImageOnFtp(string imgPath)
        {
            try
            {
                if (!string.IsNullOrEmpty(imgPath))
                {
                    string eMessage = "";
                    FileData objFileData = new FileData();
                    objFileData.FileGroup = "CDHA";
                    objFileData.FileName = "";
                    objFileData.FilePath = imgPath;
                    objFileData.FileBase64 = "";
                    bool kt = fileBusiness.DeleteFileServer(objFileData, ref eMessage);
                    if (kt)
                    {
                        _log.Trace("Xóa file thành công lên server: " + eMessage);
                    }
                    else
                    {
                        _log.Error("Xóa file không thành công lên server: " + eMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
            }
        }

        private void Try2DelImageOnLocal(string imgPath)
        {
            try
            {
                if (!string.IsNullOrEmpty(imgPath))
                {
                    string sPath1 = string.Format(@"{0}\{1}", _baseDirectory, imgPath);
                    Utility.CreateFolder(sPath1);
                    if (File.Exists(sPath1))
                    {
                        File.Delete(sPath1);
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
        }

        private void Try2CopyImages2Local(string source, string des, ref string localpath)
        {
            try
            {
                if (!string.IsNullOrEmpty(source) && !string.IsNullOrEmpty(des))
                {
                    string destPath = Path.Combine(_baseDirectory, des);
                    localpath = destPath;

                    Directory.CreateDirectory(Path.GetDirectoryName(destPath));

                    string fullSource = Path.GetFullPath(source);
                    string fullDest = Path.GetFullPath(destPath);

                    if (!string.Equals(fullSource, fullDest, StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(fullSource, fullDest, true);
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
        }

        private void mnuBrowseImage_Click(object sender, EventArgs e)
        {
            try
            {
                ImgBox imgBox = null;// =(ImgBox) ((ContextMenuStrip)((ToolStripMenuItem)sender).GetCurrentParent()).SourceControl ;
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Multiselect = false;
                if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    imgBox.fullName = openFileDialog.FileName;
                    imgBox.LoadIMg();
                    imgBox.Tag = openFileDialog.FileName; //Guid.NewGuid() + "." + Path.GetExtension(_OpenFileDialog.FileName) + "|" + _OpenFileDialog.FileName;
                }
            }
            catch
            {
            }
        }


        private Image GetThumbnail(Image imgToResize, Size size)
        {
            int sourceWidth = imgToResize.Width;
            int sourceHeight = imgToResize.Height;

            float nPercentW = (size.Width / (float)sourceWidth);
            float nPercentH = (size.Height / (float)sourceHeight);

            float nPercent = nPercentH < nPercentW ? nPercentH : nPercentW;

            var destWidth = (int)(sourceWidth * nPercent);
            var destHeight = (int)(sourceHeight * nPercent);

            var b = new Bitmap(destWidth, destHeight);
            Graphics g = Graphics.FromImage(b);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.DrawImage(imgToResize, 0, 0, destWidth, destHeight);
            g.Dispose();

            return b;
        }


        /// <summary>
        ///     hàm thực hiện trạng thái của các nút
        /// </summary>
        private void ModifyCommand()
        {
            try
            {
                cmdSave.Enabled = !string.IsNullOrEmpty(txtMaluotkham.Text);
                cmdSaveAndAccept.Enabled = !string.IsNullOrEmpty(txtMaluotkham.Text);
                cmdPrintRadio.Enabled = !string.IsNullOrEmpty(txtMaluotkham.Text);
                cmdSaveBookMark.Enabled = !string.IsNullOrEmpty(txtMaluotkham.Text);
                ModifyButtonAssignDetail_Status();
            }
            catch (Exception exception)
            {
                _log.Error("loi trang thai cua cac nut :" + exception);
            }
        }

        #endregion

        //// private void InPhieuHinhAnh(int idChitietchidinh)
        // {
        //     //m_dtReportHinhanh =
        //     //    SPs.YhhqPhieuHinhAnh(id_chitietchidinh).GetDataSet().Tables[0];
        //     //if (m_dtReportHinhanh.Rows.Count <= 0)
        //     //{
        //     //    Utility.ShowMsg("Không tìm thấy thông tin của bản ghi", "Thông báo");
        //     //    return;
        //     //}
        //     //Utility.UpdateLogotoDatatable(ref m_dtReportHinhanh);
        //     //ProcessData_SIEUAM(ref m_dtReportHinhanh);
        //     //BC_HinhAnh.HA_PhieuKetQua(mabaocao, m_dtReportHinhanh,
        //     //    txtTieuDe.Text, globalVariables.SysDate);
        // }

        private void cmdSaveAndAccept_Click(object sender, EventArgs e)
        {
            if (!IsValidData()) return;
            chkXacnhan.Checked = true;
            if (SaveResult())
            {
                //if (chkInsaukhiluu.Checked)
                //    cmdPrintRadio_Click(cmdPrintRadio, e);
            }
        }
        private void frm_quanlycacphongchucnang_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopFolderWatcher();
            // SaveConfigCls();
        }
        private void radChuaXacNhan_CheckedChanged(object sender, EventArgs e)
        {
            if (radChuaXacNhan.Checked) SearchData();
        }

        private void radChoXacNhan_CheckedChanged(object sender, EventArgs e)
        {
            if (radChoXacNhan.Checked) SearchData();
        }

        private void radDaXacNhan_CheckedChanged(object sender, EventArgs e)
        {
            if (radDaXacNhan.Checked)
            {
                SearchData();
                grdList.RootTable.Columns["cmdtrangthai"].Visible = false;
            }
            else
            {
                grdList.RootTable.Columns["cmdtrangthai"].Visible = true;
            }
        }

        private void grdList_DoubleClick(object sender, EventArgs e)
        {
            if (!Utility.isValidGrid(grdList)) return;
            BeginExam();
        }

        private void txtPatient_Code_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string patientCode = Utility.AutoFullPatientCode(txtMaluotkham.Text);
                txtMaluotkham.Text = patientCode;
                cmdSearch.PerformClick();
            }
        }

        private void cmdPrintRadio_Click(object sender, EventArgs e)
        {
            try
            {
                Utility.SetMsg(lblMsg, "", false);
                if (cboLaserPrinters.Items.Count <= 0 || cboLaserPrinters.SelectedIndex < 0)
                {
                    Utility.SetMsg(lblMsg, "Bạn cần chọn máy in trước khi in", true);
                    cboLaserPrinters.Focus();
                    return;
                }
                DataRow[] arrDr = _mDKcbChidinhclsChitiet.Select("id_chitietchidinh=" + Utility.Int32Dbnull(txtidchidinhchitiet.Text, -1));
                _dtData = _mDKcbChidinhclsChitiet.Clone();
                if (arrDr.Length > 0)
                    _dtData = arrDr.CopyToDataTable();
                if (!_dtData.Columns.Contains("img1")) _dtData.Columns.Add("img1", typeof(byte[]));
                if (!_dtData.Columns.Contains("img2")) _dtData.Columns.Add("img2", typeof(byte[]));
                if (!_dtData.Columns.Contains("img3")) _dtData.Columns.Add("img3", typeof(byte[]));
                if (!_dtData.Columns.Contains("img4")) _dtData.Columns.Add("img4", typeof(byte[]));
                if (!_dtData.Columns.Contains("noi_dung")) _dtData.Columns.Add("noi_dung", typeof(string));
                if (!_dtData.Columns.Contains("ket_luan")) _dtData.Columns.Add("ket_luan", typeof(string));

                _dtData.Rows[0]["img1"] = Utility.bytGetImage(Utility.sDbnull(_dtData.Rows[0]["Local1"], ""));
                _dtData.Rows[0]["img2"] = Utility.bytGetImage(Utility.sDbnull(_dtData.Rows[0]["Local2"], ""));
                _dtData.Rows[0]["img3"] = Utility.bytGetImage(Utility.sDbnull(_dtData.Rows[0]["Local3"], ""));
                _dtData.Rows[0]["img4"] = Utility.bytGetImage(Utility.sDbnull(_dtData.Rows[0]["Local4"], ""));
                //SwapImage(_dtData.Rows[0]);

                int coHa = _dtData.Rows[0]["img1"] != DBNull.Value ? 1 : 0;
                if (coHa == 0) coHa = _dtData.Rows[0]["img2"] != DBNull.Value ? 2 : 0;
                if (coHa == 0) coHa = _dtData.Rows[0]["img3"] != DBNull.Value ? 3 : 0;
                if (coHa == 0) coHa = _dtData.Rows[0]["img4"] != DBNull.Value ? 4 : 0;


                if (webBrowser1.Document != null)
                {
                    _dtData.Rows[0]["noi_dung"] = webBrowser1.Document.InvokeScript("getValue").ToString();
                    _dtData.Rows[0]["ket_luan"] = txtketluan.Text;

                    if (THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_SUDUNG_REPORT", "1", false) == "1")
                    {
                        SqlQuery sqlQuery =
                            new Select().From(KcbKetquaHa.Schema)
                                .Where(KcbKetquaHa.Columns.IdChiTietChiDinh)
                                .IsEqualTo(_objKcbChidinhclsChitiet.IdChitietchidinh);
                        var objKetquaHa = new KcbKetquaHa();
                        if (sqlQuery.GetRecordCount() > 0)
                        {
                            objKetquaHa.IsNew = false;
                            objKetquaHa.MarkOld();
                        }
                        else
                        {
                            objKetquaHa.IsNew = true;
                        }
                        objKetquaHa.NameFile = _Code;
                        objKetquaHa.FileData = null;
                        objKetquaHa.IdChiTietChiDinh = _objKcbChidinhclsChitiet.IdChitietchidinh;
                        objKetquaHa.MaLanKham = _objKcbChidinhclsChitiet.MaLuotkham;
                        objKetquaHa.UploadDate = globalVariables.SysDate;
                        objKetquaHa.DisplayName = Utility.sDbnull(txtTendichvu.Text);
                        objKetquaHa.UrlfileResult = null;
                        objKetquaHa.ContentHtml = webBrowser1.Document.InvokeScript("getValue").ToString();
                        objKetquaHa.IdMauketqua = -1;
                        objKetquaHa.TrucNc = Utility.sDbnull(txttrucnc.Text);
                        objKetquaHa.MatVongmac = Utility.sDbnull(txtvongmac.Text);
                        objKetquaHa.MatDichkinh = Utility.sDbnull(txtdichkinh.Text);
                        objKetquaHa.Save();
                        if (!_dtData.Columns.Contains("Rtf")) _dtData.Columns.Add("Rtf", typeof(string));
                        if (!_dtData.Columns.Contains("ket_luan")) _dtData.Columns.Add("ket_luan", typeof(string));
                        //_dtData.Rows[0]["Rtf"] = rtfNoidung.Rtf;
                        _dtData.Rows[0]["ket_luan"] = txtketluan.Text;
                        InphieuHa(_dtData, dtpPrintDate.Value, coHa);
                    }
                    else
                    {
                        PrintMau(_dtData.Rows[0]);
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
        }

        private void PrintMau(DataRow drData)
        {
            try
            {
                if (Utility.DoTrim(PropertyLib._FTPProperties.TenmayInPhieutraKQ).ToUpper() !=
                    Utility.DoTrim(cboLaserPrinters.Text).ToUpper())
                {
                    PropertyLib._FTPProperties.TenmayInPhieutraKQ = Utility.DoTrim(cboLaserPrinters.Text);
                    PropertyLib.SaveProperty(PropertyLib._FTPProperties);
                }
                var fieldNames = new List<string>
                {
                    "TEN_SO_YTE",
                    "TEN_BENHVIEN",
                    "DIACHI_BENHVIEN",
                    "DIENTHOAI_BENHVIEN",
                    "MA_LUOTKHAM",
                    "ID_BENHNHAN",
                    "TEN_BENHNHAN",
                    "DIA_CHI",
                    "DOITUONG_KCB",
                    "NGHE_NGHIEP",
                    "DIEN_THOAI",
                    "NOI_CHIDINH",
                    "BACSY_CHIDINH",
                    "BACSY_THUCHIEN",
                    "CHAN_DOAN",
                    "ID_PHIEU",
                    "ten_chitietdichvu",
                    "NAM_SINH",
                    "TUOI",
                    "GIOI_TINH",
                    "MATHE_BHYT",
                    "Ket_qua",
                    "KET_LUAN",
                    "DE_NGHI",
                    "NGAYTHANGNAM",
                    "NGAYTHUCHIEN",
                    "sNGAYTHUCHIEN",
                    "DIADIEM_THOIGIAN",
                    "img1",
                    "img2",
                    "img3",
                    "img4"
                };
                var values = new List<string>
                {
                    globalVariables.ParentBranch_Name,
                    globalVariables.Branch_Name,
                    globalVariables.Branch_Address,
                    globalVariables.Branch_Phone,
                    Utility.sDbnull(drData["MA_LUOTKHAM"], ""),
                    Utility.sDbnull(drData["ID_BENHNHAN"], ""),
                    Utility.sDbnull(drData["TEN_BENHNHAN"], ""),
                    Utility.sDbnull(drData["dia_chi"], ""),
                    Utility.sDbnull(drData["ten_doituong_kcb"], ""),
                    Utility.sDbnull(drData["nghe_nghiep"], ""),
                    Utility.sDbnull(drData["dien_thoai"], ""),
                    Utility.sDbnull(drData["ten_phongchidinh"], ""),
                    Utility.sDbnull(drData["BACSY_CHIDINH"]),
                    globalVariables.gv_strTenNhanvien,
                    Utility.sDbnull(drData["CHAN_DOAN"], ""),
                    Utility.sDbnull(drData["id_chidinh"], ""),
                    Utility.sDbnull(drData["ten_chitietdichvu"], ""),
                    Utility.sDbnull(drData["nam_sinh"], ""),
                    Utility.sDbnull(drData["Tuoi"], ""),
                    Utility.sDbnull(drData["gioi_tinh"], ""),
                    Utility.sDbnull(drData["mathe_bhyt"], ""),
                    webBrowser1.Document.InvokeScript("getValue").ToString(),
                    txtketluan.Text,
                    "",
                    Utility.FormatDateTime(globalVariables.SysDate),
                    Utility.FormatDateTime(Convert.ToDateTime(drData["ngay_thuchien"])),
                    Utility.FormatTimeWithLocation(Convert.ToDateTime(drData["ngay_thuchien"]), globalVariables.gv_strDiadiem),
                    Utility.FormatTimeWithLocation(globalVariables.SysDate, globalVariables.gv_strDiadiem),
                    Utility.sDbnull(drData["img1"], ""),
                    Utility.sDbnull(drData["img2"], ""),
                    Utility.sDbnull(drData["img3"], ""),
                    Utility.sDbnull(drData["img4"], "")
                };

                DmucDichvuclsChitiet objDichvuchitiet = DmucDichvuclsChitiet.FetchByID(Utility.Int32Dbnull(txtIdDichvuChitiet.Text, -1));
                if (objDichvuchitiet == null)
                {
                    Utility.ShowMsg("Không lấy được thông tin dịch vụ CĐHA từ chi tiết chỉ định");
                    return;
                }

                string maubaocao = string.Format(@"{0}\MauCDHA\{1}", Application.StartupPath, DocChuan);
                string fileketqua = "";
                if (!File.Exists(maubaocao))
                {
                    Utility.ShowMsg("Chưa có mẫu báo cáo cho dịch vụ đang chọn. Bạn cần tạo mẫu và nhấn nút chọn mẫu để cập nhật cho dịch vụ đang thực hiện");
                    cmdBrowseMauChuan.Focus();
                    return;
                }
                string filenameKetqua = string.Format("{0}_{1}_{2}_{3}_{4}_{5}", globalVariables.SysDate.ToString("yyyyMMddHHmmss"),
                    Utility.Bodau(txtTenBN.Text.Trim()).Replace(" ", ""), Utility.sDbnull(txtMaluotkham.Text),
                    Utility.sDbnull(_objKcbChidinhclsChitiet.IdChitietchidinh),
                    Utility.sDbnull(_objKcbChidinhclsChitiet.IdChitietdichvu), Utility.sDbnull(txtMauchuan.Text.Trim()));
                //save kieu ftp 
                string fileurlKetqua = PropertyLib._FTPProperties.KetQuaFolder + "\\" + filenameKetqua;
                if (File.Exists(maubaocao))
                {
                    _doc = new Document(maubaocao);
                    if (_doc == null)
                    {
                        Utility.ShowMsg("Không nạp được file word.");
                        return;
                    }
                    DocumentBuilder builder = new DocumentBuilder(_doc);
                    string contentStr = webBrowser1.Document.InvokeScript("getValue").ToString();
                    if (builder.MoveToMergeField("Ket_qua"))
                        builder.InsertHtml(contentStr);
                    _doc.MailMerge.MergeImageField += MailMerge_MergeImageField;
                    _doc.MailMerge.MergeField += MailMerge_MergeField;
                    _doc.MailMerge.Execute(fieldNames.ToArray(), values.ToArray());
                    if (!Directory.Exists(PropertyLib._FTPProperties.KetQuaFolder))
                    {
                        Directory.CreateDirectory(PropertyLib._FTPProperties.KetQuaFolder);
                    }
                    if (File.Exists(fileurlKetqua))
                    {
                        File.Delete(fileurlKetqua);
                    }
                    if (THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_DOC_READONLY", "0", false) == "1") _doc.Protect(ProtectionType.ReadOnly);
                    _doc.Save(fileurlKetqua, SaveFormat.Doc);
                    string pdfFile = "";
                    try
                    {
                        pdfFile = fileurlKetqua.Replace(".doc", ".pdf");
                        ConvertDocToPdfUsingWord(fileurlKetqua, pdfFile);
                    }
                    catch (Exception ex)
                    {
                        _log.Trace(ex);
                        Utility.ShowMsg("Lỗi convert PDF: " + ex.Message);
                    }
                    // upload file kết quả lên server 
                    string filepathServer = "";
                    try
                    {
                        //filepathServer =  UploadFileResult(fileurlKetqua, Path.GetFileName(fileurlKetqua));
                        filepathServer = UploadFileResult(pdfFile, Path.GetFileName(pdfFile));
                    }
                    catch (Exception ex)
                    {
                        _log.Trace(ex);
                    }

                    #region Ghi file kết quả word vào CSDL
                    string filePath = pdfFile;
                    string filename = Path.GetFileName(filePath);
                    SqlQuery sqlQuery = new Select().From(KcbKetquaHa.Schema).Where(KcbKetquaHa.Columns.IdChiTietChiDinh).IsEqualTo(_objKcbChidinhclsChitiet.IdChitietchidinh);
                    var objKetquaHa = new KcbKetquaHa();
                    if (sqlQuery.GetRecordCount() > 0)
                    {
                        objKetquaHa = sqlQuery.ExecuteSingle<KcbKetquaHa>();
                        objKetquaHa.IsNew = false;
                        objKetquaHa.MarkOld();
                    }
                    else
                    {
                        objKetquaHa.IsNew = true;
                    }
                    objKetquaHa.IdMauketqua = Utility.Int32Dbnull(txtdanhmucketqua.MyID);
                    objKetquaHa.NameFile = filename;
                    objKetquaHa.FileData = null;
                    objKetquaHa.IdChiTietChiDinh = _objKcbChidinhclsChitiet.IdChitietchidinh;
                    objKetquaHa.MaLanKham = _objKcbChidinhclsChitiet.MaLuotkham;
                    objKetquaHa.UploadDate = globalVariables.SysDate;
                    objKetquaHa.DisplayName = Utility.sDbnull(txtTendichvu.Text);
                    objKetquaHa.UrlfileResult = filepathServer;
                    objKetquaHa.ContentHtml = webBrowser1.Document.InvokeScript("getValue").ToString();
                    objKetquaHa.TrucNc = Utility.sDbnull(txttrucnc.Text);
                    objKetquaHa.MatVongmac = Utility.sDbnull(txtvongmac.Text);
                    objKetquaHa.MatDichkinh = Utility.sDbnull(txtdichkinh.Text);
                    objKetquaHa.Save();
                    #endregion 
                    if (chkPreview.Checked)
                    {
                        if (File.Exists(filePath))
                        {
                            frm_Preview_Sign frm = new frm_Preview_Sign(filePath);
                            frm.ShowDialog();
                            //var attributes = File.GetAttributes(filePath);
                            //File.SetAttributes(filePath, attributes | FileAttributes.ReadOnly);
                            //Process.Start(filePath);
                            //File.SetAttributes(filePath, attributes);
                        }
                    }
                    else
                    {
                        string oldDefaultPrinter = LocalPrintServer.GetDefaultPrintQueue().FullName;
                        Try2SetDefaultPrinter4Computer(cboLaserPrinters.Text);
                        var info = new ProcessStartInfo(filePath);
                        info.Verb = "Print";
                        info.CreateNoWindow = false;
                        info.WindowStyle = ProcessWindowStyle.Hidden;
                        Process.Start(info);
                        Try2SetDefaultPrinter4Computer(oldDefaultPrinter);
                    }
                }
                else
                {
                    MessageBox.Show(@"Không tìm thấy biểu mẫu", @"TThông báo", MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }
        private bool ConvertDocToPdfUsingWord(string docPath, string pdfPath)
        {
            Microsoft.Office.Interop.Word.Application wordApp = null;
            Microsoft.Office.Interop.Word.Document wordDoc = null;
            try
            {
                wordApp = new Microsoft.Office.Interop.Word.Application();
                wordApp.Visible = false;
                wordApp.DisplayAlerts = Microsoft.Office.Interop.Word.WdAlertLevel.wdAlertsNone;

                wordDoc = wordApp.Documents.Open(docPath, ReadOnly: true, Visible: false);
                wordDoc.ExportAsFixedFormat(pdfPath, Microsoft.Office.Interop.Word.WdExportFormat.wdExportFormatPDF);

                return File.Exists(pdfPath);
            }
            catch (Exception ex)
            {
                _log.Trace(ex);
                return false;
            }
            finally
            {
                if (wordDoc != null)
                {
                    wordDoc.Close(false);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(wordDoc);
                }
                if (wordApp != null)
                {
                    wordApp.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(wordApp);
                }
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }
     
        
        
        private void Try2SetDefaultPrinter4Computer(string printerName)
        {
            SetDefaultPrinter(printerName);
        }

        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool SetDefaultPrinter(string name);

        private void LoadLaserPrinters()
        {
            try
            {
                //khoi tao may in
                cboLaserPrinters.Items.Clear();
                for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
                {
                    String pkInstalledPrinters = PrinterSettings.InstalledPrinters[i];
                    cboLaserPrinters.Items.Add(pkInstalledPrinters);
                }
                if (cboLaserPrinters.Items.Count <= 0)
                    Utility.ShowMsg("no printers found on your computer", "warning");
                else
                {
                    if (Utility.DoTrim(PropertyLib._FTPProperties.TenmayInPhieutraKQ) == "")
                        cboLaserPrinters.SelectedIndex = 0;
                    else
                        cboLaserPrinters.Text = Utility.DoTrim(PropertyLib._FTPProperties.TenmayInPhieutraKQ);
                }
                cmdPrintRadio.Enabled = cboLaserPrinters.Items.Count > 0 && cboLaserPrinters.SelectedIndex >= 0;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        private void MailMerge_MergeField(object sender, MergeFieldEventArgs e)
        {
            if (e.FieldName.Contains("img"))
            {
                var builder = new DocumentBuilder(e.Document);

                // The code below should be adapted to your application specifics.
                byte[] imageData = GetImgFile(e.FieldName);

                InsertImage(e.FieldName, imageData, builder);
            }
        }

        private void MailMerge_MergeImageField(object sender, MergeImageFieldEventArgs e)
        {
            var builder = new DocumentBuilder(e.Document);

            // The code below should be adapted to your application specifics.
            byte[] imageData = GetImgFile(e.FieldName);

            InsertImage(e.FieldName, imageData, builder);
        }

        private byte[] GetImgFile(string fieldName)
        {
            try
            {
                if (_dtData.Rows[0][fieldName.ToLower().Replace("imgpath", "img")] == null ||
                    _dtData.Rows[0][fieldName.ToLower().Replace("imgpath", "img")].Equals(DBNull.Value))
                    return null;
                return (byte[])_dtData.Rows[0][fieldName.ToLower().Replace("imgpath", "img")];
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
                return null;
            }
        }

        //private bool InsertImage(string mergeFieldName, string imageFileName, DocumentBuilder builder)
        //{
        //    if (File.Exists(imageFileName))
        //    {
        //        // Move builder to merge field (merge field is automatically removed).
        //        if (builder.MoveToMergeField(mergeFieldName))
        //        {
        //            // No image resize by default.
        //            // (Setting size to negative values makes image to be inserted without resizing.)
        //            double width = -1;
        //            double height = -1;

        //            // Check if the image is inserted into table cell.
        //            var cell = (Cell) builder.CurrentParagraph.GetAncestor(typeof (Cell));

        //            if (cell != null)
        //            {
        //                // Set the cell properties so that the inserted image could occupy the cell space exactly.
        //                cell.CellFormat.LeftPadding = 0;
        //                cell.CellFormat.RightPadding = 0;
        //                cell.CellFormat.TopPadding = 0;
        //                cell.CellFormat.BottomPadding = 0;
        //                cell.CellFormat.WrapText = false;
        //                cell.CellFormat.FitText = true;

        //                // Get cell dimensions.
        //                width = cell.CellFormat.Width;
        //                height = cell.ParentRow.RowFormat.Height;
        //            }

        //            // Check if the image is inserted into a textbox.
        //            var shape = (Shape) builder.CurrentParagraph.GetAncestor(typeof (Shape));

        //            if ((shape != null) && (shape.ShapeType == ShapeType.TextBox))
        //            {
        //                // Set the textbox properties so that the inserted image could occupy the textbox space exactly.
        //                shape.TextBox.InternalMarginTop = 0;
        //                shape.TextBox.InternalMarginLeft = 0;
        //                shape.TextBox.InternalMarginBottom = 0;
        //                shape.TextBox.InternalMarginRight = 0;

        //                // Get cell dimensions.
        //                width = shape.Width;
        //                height = shape.Height;
        //            }

        //            // Insert image with or without rescaling, based on the previously done analysis.
        //            builder.InsertImage(imageFileName, width, height);

        //            // Signal the caller that the image was succesfully inserted at merge field position.
        //            return true;
        //        }
        //        // Signal the caller that no merge field with the specified name could be found in the document.
        //        return false;
        //    }
        //    return true;
        //}

        private void InsertImage(string mergeFieldName, byte[] imagedata, DocumentBuilder builder)
        {
            if (imagedata != null)
            {
                // Move builder to merge field (merge field is automatically removed).
                if (builder.MoveToMergeField(mergeFieldName))
                {
                    // No image resize by default.
                    // (Setting size to negative values makes image to be inserted without resizing.)
                    double width = -1;
                    double height = -1;

                    // Check if the image is inserted into table cell.
                    var cell = (Cell)builder.CurrentParagraph.GetAncestor(typeof(Cell));

                    if (cell != null)
                    {
                        // Set the cell properties so that the inserted image could occupy the cell space exactly.
                        cell.CellFormat.LeftPadding = 0;
                        cell.CellFormat.RightPadding = 0;
                        cell.CellFormat.TopPadding = 0;
                        cell.CellFormat.BottomPadding = 0;
                        cell.CellFormat.WrapText = false;
                        cell.CellFormat.FitText = true;

                        // Get cell dimensions.
                        width = cell.CellFormat.Width;
                        height = cell.ParentRow.RowFormat.Height;
                    }

                    // Check if the image is inserted into a textbox.
                    var shape = (Shape)builder.CurrentParagraph.GetAncestor(typeof(Shape));

                    if ((shape != null) && (shape.ShapeType == ShapeType.TextBox))
                    {
                        // Set the textbox properties so that the inserted image could occupy the textbox space exactly.
                        shape.TextBox.InternalMarginTop = 0;
                        shape.TextBox.InternalMarginLeft = 0;
                        shape.TextBox.InternalMarginBottom = 0;
                        shape.TextBox.InternalMarginRight = 0;

                        // Get cell dimensions.
                        //width = shape.Width;
                        //height = shape.Height;
                    }

                    // Insert image with or without rescaling, based on the previously done analysis.
                    builder.InsertImage(imagedata, width, height);

                    // Signal the caller that the image was succesfully inserted at merge field position.
                }
                // Signal the caller that no merge field with the specified name could be found in the document.
            }
        }

        private void SwapImage(DataRow dr)
        {
            try
            {
                if (dr["img1"] != DBNull.Value && dr["img2"] != DBNull.Value && dr["img3"] != DBNull.Value && dr["img4"] != DBNull.Value)
                    return;

                if (dr["img1"] == DBNull.Value)
                    dr["img1"] = FindNextNotNull(new List<string> { "img2", "img3", "img4" }, dr);

                if (dr["img2"] == DBNull.Value) dr["img2"] = FindNextNotNull(new List<string> { "img3", "img4" }, dr);

                if (dr["img3"] == DBNull.Value) dr["img3"] = FindNextNotNull(new List<string> { "img4" }, dr);

                if (dr["img4"] != DBNull.Value)
                {
                    if (dr["img1"] == DBNull.Value)
                    {
                        dr["img1"] = dr["img4"];
                        dr["img4"] = DBNull.Value;
                    }
                    if (dr["img2"] == DBNull.Value)
                    {
                        dr["img2"] = dr["img4"];
                        dr["img4"] = DBNull.Value;
                    }
                    if (dr["img3"] == DBNull.Value)
                    {
                        dr["img3"] = dr["img4"];
                        dr["img4"] = DBNull.Value;
                    }
                }

                if (dr["Local1"] != DBNull.Value && dr["Local2"] != DBNull.Value && dr["Local3"] != DBNull.Value &&
                    dr["Local4"] != DBNull.Value) return;
                if (dr["Local1"] == DBNull.Value)
                    dr["Local1"] = FindNextNotNull(new List<string> { "Local2", "Local3", "Local4" }, dr);
                if (dr["Local2"] == DBNull.Value)
                    dr["Local2"] = FindNextNotNull(new List<string> { "Local3", "Local4" }, dr);
                if (dr["Local3"] == DBNull.Value) dr["Local3"] = FindNextNotNull(new List<string> { "Local4" }, dr);
                if (dr["Local4"] != DBNull.Value)
                {
                    if (dr["Local1"] == DBNull.Value)
                    {
                        dr["Local1"] = dr["Local4"];
                    }
                    if (dr["Local2"] == DBNull.Value)
                    {
                        dr["Local2"] = dr["Local4"];
                        dr["Local4"] = DBNull.Value;
                    }
                    if (dr["Local3"] == DBNull.Value)
                    {
                        dr["Local3"] = dr["Local4"];
                        dr["Local4"] = DBNull.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        private byte[] FindNextNotNull(IEnumerable<string> lstFields, DataRow dr)
        {
            try
            {
                foreach (string field in lstFields)
                {
                    if (dr[field] != DBNull.Value)
                    {
                        var byt = dr[field] as byte[];
                        dr[field] = DBNull.Value;
                        return byt;
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        private void GetImagesFromFtp()
        {
            _mBlnForced2GetImagesFromFtp = true;
            BeginExam();
            _mBlnForced2GetImagesFromFtp = false;
        }

        private void DelFtpImages()
        {
            if (!Directory.Exists(_baseDirectory)) return;
            List<string> lstFiles = Directory.GetFiles(_baseDirectory).ToList();
            if (lstFiles.Count > 0)
            {
                if (Utility.AcceptQuestion("Bạn có chắc chắn muốn xóa bớt các ảnh đã download từ FTP về không",
                    "Xác nhận", true))
                {
                    Cursor = Cursors.WaitCursor;
                    Try2DelImageOnFtpFolder();
                    Cursor = Cursors.Default;
                }
            }
        }

        private void chkPush2FTP_CheckedChanged(object sender, EventArgs e)
        {
            lnkGetImagesFromFTP.Enabled = PropertyLib._FTPProperties.Push2FTP;
            lnkDelFTPImages.Enabled = PropertyLib._FTPProperties.Push2FTP;
            PropertyLib._FTPProperties.Push2FTP = PropertyLib._FTPProperties.Push2FTP;
            PropertyLib.SaveProperty(PropertyLib._FTPProperties);
        }

        private void txtMaluotkham_tk_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string patientCode = Utility.AutoFullPatientCode(txtMaluotkham_tk.Text);
                txtMaluotkham_tk.Text = patientCode;
                cmdSearch.PerformClick();
            }
        }

        #region "Hàm thực hiện việc kiểm tra config"

        /// <summary>
        ///     hàm thực hiện việc conect thông tin của Unc
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdConnect_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    //Set FTP
            //    FtpClient = new FTPclient(PropertyLib._FTPProperties.IPAddress, PropertyLib._FTPProperties.UID, PropertyLib._FTPProperties.PWD);

            //    foreach (FTPfileInfo folder in FtpClient.ListDirectoryDetail("/"))
            //    {
            //        var item = new ListViewItem();
            //        item.Text = folder.Filename;
            //        if (folder.FileType == FTPfileInfo.DirectoryEntryTypes.Directory)
            //            item.SubItems.Add("Folder");
            //        else
            //            item.SubItems.Add("File");

            //        item.SubItems.Add(folder.FullName);
            //        item.SubItems.Add(folder.Permission);
            //        item.SubItems.Add(folder.FileDateTime.ToShortTimeString() + folder.FileDateTime.ToShortDateString());
            //        item.SubItems.Add(GetFileSize(folder.Size));
            //        lstRemoteSiteFiles.Items.Add(item);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Utility.CatchException(ex);
            //}
        }

        private string GetFileSize(double byteCount)
        {
            string size = "0 Bytes";
            if (byteCount >= 1073741824.0)
                size = String.Format("{0:##.##}", byteCount / 1073741824.0) + " GB";
            else if (byteCount >= 1048576.0)
                size = String.Format("{0:##.##}", byteCount / 1048576.0) + " MB";
            else if (byteCount >= 1024.0)
                size = String.Format("{0:##.##}", byteCount / 1024.0) + " KB";
            else if (byteCount > 0 && byteCount < 1024.0)
                size = byteCount + " Bytes";

            return size;
        }

        /// <summary>
        ///     hàm thực hện luưu lại thông tin của hàm
        /// </summary>
        /// <param name="e"></param>
        private void SaveConfig()
        {
            _baseDirectory = Utility.DoTrim(PropertyLib._FTPProperties.ImageFolder);
            if (_baseDirectory.EndsWith(@"\")) _baseDirectory = _baseDirectory.Substring(0, _baseDirectory.Length - 1);
            _actionResult = new KCB_HinhAnh().UpdateSysConfigRadio(CreateNewSysRadio());
            switch (_actionResult)
            {
                case ActionResult.Success:
                    Utility.ShowMsg("Bạn thực hiện lưu thông tin thành công", "Thông báo thành công");
                    break;
                case ActionResult.Error:
                    Utility.ShowMsg("Lỗi trong quá trình lưu thông tin", "Thông báo lỗi", MessageBoxIcon.Error);
                    break;
            }
        }

        /// <summary>
        ///     khởi tạo thông tin của đối tượng cấu hình
        /// </summary>
        /// <returns></returns>
        private SysConfigRadio CreateNewSysRadio()
        {
            var objConfigRadio = new SysConfigRadio
            {
                PassWord = PropertyLib._FTPProperties.PWD,
                UserName = PropertyLib._FTPProperties.UID,
                Domain = PropertyLib._FTPProperties.IPAddress,
                PathUNC = PropertyLib._FTPProperties.UNCPath
            };
            return objConfigRadio;
        }

        #endregion

        private void cmdPrintOld_Click(object sender, EventArgs e)
        {
            KcbKetquaHa objKetQuaha = new Select().From(KcbKetquaHa.Schema).ExecuteSingle<KcbKetquaHa>();
            //  string fileName = Path.GetTempFileName() + ".doc";
            String connStr = "Data Source=.; Initial Catalog=VMS_2408; User ID=sa;Password=123456;";
            SqlConnection cn = new SqlConnection(connStr);
            SqlDataAdapter adap = new SqlDataAdapter("select * from kcb_ketqua_ha", cn);
            var ds = new DataSet();
            adap.Fill(ds);
            byte[] FileData = (byte[])ds.Tables[0].Rows[0]["FileData"];
            string fileName = ds.Tables[0].Rows[0]["NameFile"].ToString();
            using (FileStream fs = new FileStream(fileName, FileMode.Create))
            {
                fs.Write(FileData, 0, FileData.Length);
                fs.Close();
            }
            Process prc = new Process();
            prc.StartInfo.FileName = fileName;
            prc.Start();
        }

        private void txtdanhmucketqua__OnEnterMe()
        {
            if (Utility.Int32Dbnull(txtdanhmucketqua.MyID, -1) > 0)
            {
                DynamicValue objDynamicValue = DynamicValue.FetchByID(Utility.Int32Dbnull(txtdanhmucketqua.MyID, -1));
                if (objDynamicValue != null)
                {
                    ClickData();
                    txtNoiDung.Text = objDynamicValue.Html;
                    timer1.Start();
                    txtMauchuan.Text = objDynamicValue.MaDoc;
                    DocChuan = objDynamicValue.MaDoc;
                    txtketluan._Text = Utility.sDbnull(objDynamicValue.KetLuan, "");
                }
            }
        }

        private void lnkMore_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frm_DynanicValues frm = new frm_DynanicValues();
            frm.kieu = "HTML";
            frm.ShowDialog();
            LoadMauKetQua();
        }

        private void grpChiDinhCLS_Click(object sender, EventArgs e)
        {

        }

        private void txtNoiDung_TextChanged(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void cmdCreateNewPres_Click(object sender, EventArgs e)
        {
            if (objLuotkham != null)
                ThemMoiDonThuoc();
        }

        private void cmdUpdatePres_Click(object sender, EventArgs e)
        {

            UpdateDonThuoc();
        }

        private void cmdDeletePres_Click(object sender, EventArgs e)
        {
            if (!KiemtraThuocTruockhixoa()) return;
            PerformActionDeletePres();
        }
        private List<int> GetIdChitiet(int IdDonthuoc, int id_thuoc, decimal don_gia, ref string s)
        {
            DataRow[] arrDr =
                m_dtPresDetail.Select(KcbDonthuocChitiet.Columns.IdDonthuoc + "=" + IdDonthuoc.ToString() + " AND " +
                                      KcbDonthuocChitiet.Columns.IdThuoc + "=" + id_thuoc.ToString()
                                      + "AND " + KcbDonthuocChitiet.Columns.DonGia + "=" + don_gia.ToString());
            if (arrDr.Length > 0)
            {
                IEnumerable<string> p1 = (from q in arrDr.AsEnumerable()
                                          select Utility.sDbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).
                    Distinct();
                s = string.Join(",", p1.ToArray());
                IEnumerable<int> p = (from q in arrDr.AsEnumerable()
                                      select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).
                    Distinct();
                return p.ToList();
            }
            return new List<int>();
        }
        private void PerformActionDeletePres()
        {
            string s = "";
            var lstIdchitiet = new List<int>();
            foreach (GridEXRow gridExRow in grdPresDetail.GetCheckedRows())
            {
                string stempt = "";
                int id_thuoc = Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, 0m);
                int IdDonthuoc = Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdDonthuoc].Value, 0m);
                decimal dongia = Utility.DecimaltoDbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, 0m);
                List<int> _temp = GetIdChitiet(IdDonthuoc, id_thuoc, dongia, ref stempt);
                s += "," + stempt;
                lstIdchitiet.AddRange(_temp);
                gridExRow.Delete();
                grdPresDetail.UpdateData();
            }
            _KCB_KEDONTHUOC.XoaChitietDonthuoc(s);
            DeletefromDatatable(lstIdchitiet);
            m_dtPresDetail.AcceptChanges();
        }
        private void DeletefromDatatable(List<int> lstIdChitietDonthuoc)
        {
            try
            {
                DataRow[] p = (from q in m_dtPresDetail.Select("1=1").AsEnumerable()
                               where
                                   lstIdChitietDonthuoc.Contains(
                                       Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]))
                               select q).ToArray<DataRow>();
                for (int i = 0; i <= p.Length - 1; i++)
                    m_dtPresDetail.Rows.Remove(p[i]);
                m_dtPresDetail.AcceptChanges();
            }
            catch
            {
            }
        }
        private bool KiemtraThuocTruockhixoa()
        {
            bool b_Cancel = false;
            if (grdPresDetail.GetCheckedRows().Length <= 0)
            {
                Utility.ShowMsg("Bạn phải chọn một bản ghi thực hiện việc xóa thông tin thuốc ", "Thông báo",
                                MessageBoxIcon.Warning);
                grdPresDetail.Focus();
                return false;
            }


            foreach (GridEXRow gridExRow in grdPresDetail.GetCheckedRows())
            {
                if (gridExRow.RowType == RowType.Record)
                {
                    int vIdChitietdonthuoc =
                        Utility.Int32Dbnull(gridExRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
                    KcbDonthuocChitiet kcbDonthuocChitiet = KcbDonthuocChitiet.FetchByID(vIdChitietdonthuoc);
                    if (kcbDonthuocChitiet != null && (Utility.Byte2Bool(kcbDonthuocChitiet.TrangthaiThanhtoan) ||
                         Utility.Byte2Bool(kcbDonthuocChitiet.TrangThai)))
                    {
                        b_Cancel = true;
                        break;
                    }
                }
            }
            if (b_Cancel)
            {
                Utility.ShowMsg(
                    "Một số thuốc bạn chọn đã thanh toán hoặc đã phát thuốc cho Bệnh nhân nên bạn không được phép xóa. Mời bạn kiểm tra lại ",
                    "Thông báo",
                    MessageBoxIcon.Warning);
                grdPresDetail.Focus();
                return false;
            }
            return true;
        }
        private void cmdCreateNewPresTuTuc_Click(object sender, EventArgs e)
        {

        }

        private void grdList_SelectionChanged(object sender, EventArgs e)
        {
            if (!Utility.isValidGrid(grdList)) return;
            var dr = grdList.CurrentRow.DataRow as DataRowView;
            //Fill Infor
            Utility.SetMsg(lblMsg, "Đang nạp thông tin bệnh nhân...", false);
            txtMaluotkham.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.MaLuotkham], "");
            txtTenBN.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenBenhnhan], "");
            txtIdBenhnhan.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.IdBenhnhan], "");
            txtGioitinh.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.GioiTinh], "");
            txtTuoi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.Tuoi], "");
            txtDiaChi.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.DiaChi], "");
            txtObjectType_Name.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.TenDoituongKcb], "");
            txtDiachiBHYT.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.DiachiBhyt], "");
            txtSoBHYT.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.MatheBhyt], "");
            txtPtram.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.PtramBhyt], "");
            dtpNgayhethanBHYT.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.NgayketthucBhyt], "");
            ResetImages();
            txtIdKham.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.IdKham], "");
            txtidchidinhchitiet.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.IdChitietchidinh], "");
            txtIdDichvuChitiet.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.IdChitietdichvu], "");
            idchidinhchitiet = Utility.Int32Dbnull(dr[VKcbChidinhcl.Columns.IdChitietchidinh], "-1");
            IdDichvuChitiet = Utility.Int32Dbnull(dr[VKcbChidinhcl.Columns.IdChitietdichvu], "-1");
            txtTendichvu.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.TenChitietdichvu], "");
            txtPhongchidinh.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.TenPhongchidinh], "");
            txtBSChidinh.Text = Utility.sDbnull(dr[VKcbChidinhcl.Columns.TenBacsiChidinh], "");
            txtChanDoan.Text = Utility.sDbnull(dr[VKcbLuotkham.Columns.ChanDoan], "");
            chkXacnhan.Checked = Utility.ByteDbnull(dr[VKcbChidinhcl.Columns.TrangThai], 0) == 4;
            LayThongTinDonThuoc(Utility.Int32Dbnull(dr[VKcbLuotkham.Columns.IdBenhnhan], -1),
                                              Utility.sDbnull(dr[VKcbLuotkham.Columns.MaLuotkham], ""),
                                              idchidinhchitiet);
            //kê đơn phòng chức năng
            objLuotkham = new Select().From(KcbLuotkham.Schema)
              .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(Utility.sDbnull(dr[VKcbLuotkham.Columns.MaLuotkham], ""))
              .And(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(Utility.Int64Dbnull(dr[VKcbLuotkham.Columns.IdBenhnhan], "")).ExecuteSingle<KcbLuotkham>();
            if (objLuotkham == null)
            {
                Utility.ShowMsg("Không tồn tại bệnh nhân! Bạn cần nạp lại thông tin dữ liệu", "Thông Báo");
                return;
            }
            objBenhnhan = KcbDanhsachBenhnhan.FetchByID(objLuotkham.IdBenhnhan);
        }
        private void LayThongTinDonThuoc(int IdBenhnhan, string MaLuotkham, int idchidinhchitiet)
        {
            m_dtPresDetail = _KCB_THAMKHAM.LayDSachThuocTheoIdChidinhChitiet(IdBenhnhan, MaLuotkham, idchidinhchitiet);
            Utility.SetDataSourceForDataGridEx(grdPresDetail, m_dtPresDetail, false, true, "", KcbDonthuocChitiet.Columns.SttIn);
        }

        private void radAll_CheckedChanged(object sender, EventArgs e)
        {
            SearchData();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            //if (THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_TUDONGLAY_DULIEU", "1", false) == "1")
            //{
            //    SearchData();
            //}

        }

        private void chkAutoSend_CheckedChanged(object sender, EventArgs e)
        {
            //int thoigian = Utility.Int32Dbnull(txtthoigian.Text)*1000; 

            //if (thoigian < 10000)
            //    thoigian = 10000;
            //timer2.Interval = thoigian ;
            //timer2.Start();
        }

        private void cmdLuuNgayBatDau_Click(object sender, EventArgs e)
        {
            //cmdBatdauthuchien.PerformClick();
            if (_objKcbChidinhclsChitiet != null)
            {
                if (_objKcbChidinhclsChitiet.NgayBatdauTh == null)
                {
                    dtpNgayBatDauThucHien.Value = dtpNgayBatDauThucHien.IsNullDate
                      ? THU_VIEN_CHUNG.GetSysDateTime()
                      : dtpNgayBatDauThucHien.Value;

                    new Update(KcbChidinhclsChitiet.Schema)
                        .Set(KcbChidinhclsChitiet.Columns.NgayBatdauTh).EqualTo(dtpNgayBatDauThucHien.Value)
                        .Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(txtnguoithuchien.MyCode)
                        .Set(KcbChidinhclsChitiet.Columns.TenMaytao).EqualTo(txtmaysieuam.myCode)
                        .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(_objKcbChidinhclsChitiet.IdChitietchidinh)
                        .Execute();
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format(
                        "Lưu thông tin bắt đầu thực hiện dịch vụ:{0}, mã lần khám: {1}, id dịch vụ chi tiết: {2}  ",
                        txtTendichvu.Text, _objKcbChidinhclsChitiet.MaLuotkham,
                        _objKcbChidinhclsChitiet.IdChitietchidinh, globalVariables.UserName),
                        action.Update);

                    DataRow dr = _mDKcbChidinhclsChitiet.Select(VKcbChidinhcl.Columns.IdChitietchidinh + "=" +
                                                 txtidchidinhchitiet.Text)[0];
                    dr[KcbChidinhclsChitiet.Columns.NgayBatdauTh] = Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.NgayBatdauTh], "") == "" ? THU_VIEN_CHUNG.GetSysDateTime() : dr[KcbChidinhclsChitiet.Columns.NgayBatdauTh];
                    dr[KcbChidinhclsChitiet.Columns.TenMaytao] = Utility.sDbnull(txtmaysieuam.MyCode);
                    dr[KcbChidinhclsChitiet.Columns.NguoiThuchien] = Utility.sDbnull(txtnguoithuchien.MyCode);
                    dr["snguoi_thuchien"] = Utility.sDbnull(txtnguoithuchien.Text);

                    //_mDKcbChidinhclsChitiet.AcceptChanges();
                    _objKcbChidinhclsChitiet.NgayBatdauTh = dtpNgayBatDauThucHien.Value;
                    _objKcbChidinhclsChitiet.NguoiThuchien = Utility.sDbnull(txtnguoithuchien.MyCode);
                    _objKcbChidinhclsChitiet.TenMaytao = Utility.sDbnull(txtmaysieuam.MyCode);
                    //_objKcbChidinhclsChitiet = KcbChidinhclsChitiet.FetchByID(_objKcbChidinhclsChitiet.IdChitietchidinh);
                }
                else
                {
                    dtpNgayBatDauThucHien.Value = dtpNgayBatDauThucHien.IsNullDate
                     ? THU_VIEN_CHUNG.GetSysDateTime()
                     : dtpNgayBatDauThucHien.Value;

                    new Update(KcbChidinhclsChitiet.Schema)
                        .Set(KcbChidinhclsChitiet.Columns.NgayBatdauTh).EqualTo(dtpNgayBatDauThucHien.Value)
                        .Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(txtnguoithuchien.MyCode)
                        .Set(KcbChidinhclsChitiet.Columns.TenMaytao).EqualTo(txtmaysieuam.myCode)
                        .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(_objKcbChidinhclsChitiet.IdChitietchidinh)
                        .Execute();
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format(
                                                  "Update lại thông tin bắt đầu thực hiện dịch vụ:{0}, mã lần khám: {1}, id dịch vụ chi tiết: {2}  ",
                                                  txtTendichvu.Text, _objKcbChidinhclsChitiet.MaLuotkham, _objKcbChidinhclsChitiet.IdChitietchidinh, globalVariables.UserName),
                                              action.Update);
                    _objKcbChidinhclsChitiet.NgayBatdauTh = dtpNgayBatDauThucHien.Value;
                    _objKcbChidinhclsChitiet.NguoiThuchien = Utility.sDbnull(txtnguoithuchien.MyCode);
                    _objKcbChidinhclsChitiet.TenMaytao = Utility.sDbnull(txtmaysieuam.MyCode);
                }
            }


        }

        private void cmdBatdauthuchien_Click(object sender, EventArgs e)
        {
            if (_objKcbChidinhclsChitiet != null)
            {
                if (_objKcbChidinhclsChitiet.NgayBatdauTh == null)
                {
                    dtpNgayBatDauThucHien.Value = dtpNgayBatDauThucHien.IsNullDate
                      ? THU_VIEN_CHUNG.GetSysDateTime()
                      : dtpNgayBatDauThucHien.Value;

                    new Update(KcbChidinhclsChitiet.Schema)
                        .Set(KcbChidinhclsChitiet.Columns.NgayBatdauTh).EqualTo(dtpNgayBatDauThucHien.Value)
                         .Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(txtnguoithuchien.MyCode)
                        .Set(KcbChidinhclsChitiet.Columns.TenMaytao).EqualTo(txtmaysieuam.myCode)
                        .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh)
                        .IsEqualTo(_objKcbChidinhclsChitiet.IdChitietchidinh)
                        .Execute();
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format(
                        "Lưu thông tin bắt đầu thực hiện dịch vụ:{0}, mã lần khám: {1}, id dịch vụ chi tiết: {2}  ",
                        txtTendichvu.Text, _objKcbChidinhclsChitiet.MaLuotkham,
                        _objKcbChidinhclsChitiet.IdChitietchidinh, globalVariables.UserName),
                        action.Update);

                    DataRow dr = _mDKcbChidinhclsChitiet.Select(VKcbChidinhcl.Columns.IdChitietchidinh + "=" +
                                                 txtidchidinhchitiet.Text)[0];
                    dr[KcbChidinhclsChitiet.Columns.NgayBatdauTh] = Utility.sDbnull(dr[KcbChidinhclsChitiet.Columns.NgayBatdauTh], "") == "" ? THU_VIEN_CHUNG.GetSysDateTime() : dr[KcbChidinhclsChitiet.Columns.NgayBatdauTh];
                    dr[KcbChidinhclsChitiet.Columns.TenMaytao] = Utility.sDbnull(txtmaysieuam.MyCode);
                    dr[KcbChidinhclsChitiet.Columns.NguoiThuchien] = Utility.sDbnull(txtnguoithuchien.MyCode);
                    dr["snguoi_thuchien"] = Utility.sDbnull(txtnguoithuchien.Text);
                    //_mDKcbChidinhclsChitiet.AcceptChanges();
                    _objKcbChidinhclsChitiet.NgayBatdauTh = dtpNgayBatDauThucHien.Value;
                    _objKcbChidinhclsChitiet.NguoiThuchien = Utility.sDbnull(txtnguoithuchien.MyCode);
                    _objKcbChidinhclsChitiet.TenMaytao = Utility.sDbnull(txtmaysieuam.MyCode);

                    //_objKcbChidinhclsChitiet = KcbChidinhclsChitiet.FetchByID(_objKcbChidinhclsChitiet.IdChitietchidinh);
                }
                else
                {
                    dtpNgayBatDauThucHien.Value = dtpNgayBatDauThucHien.IsNullDate
                     ? THU_VIEN_CHUNG.GetSysDateTime()
                     : dtpNgayBatDauThucHien.Value;

                    new Update(KcbChidinhclsChitiet.Schema)
                        .Set(KcbChidinhclsChitiet.Columns.NgayBatdauTh).EqualTo(dtpNgayBatDauThucHien.Value)
                        .Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(txtnguoithuchien.MyCode)
                        .Set(KcbChidinhclsChitiet.Columns.TenMaytao).EqualTo(txtmaysieuam.myCode)
                        .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh)
                        .IsEqualTo(_objKcbChidinhclsChitiet.IdChitietchidinh)
                        .Execute();
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format(
                                                  "Update lại thông tin bắt đầu thực hiện dịch vụ:{0}, mã lần khám: {1}, id dịch vụ chi tiết: {2}  ",
                                                  txtTendichvu.Text, _objKcbChidinhclsChitiet.MaLuotkham, _objKcbChidinhclsChitiet.IdChitietchidinh, globalVariables.UserName),
                                              action.Update);
                    _objKcbChidinhclsChitiet.NgayBatdauTh = dtpNgayBatDauThucHien.Value;
                    _objKcbChidinhclsChitiet.NguoiThuchien = Utility.sDbnull(txtnguoithuchien.MyCode);
                    _objKcbChidinhclsChitiet.TenMaytao = Utility.sDbnull(txtmaysieuam.MyCode);
                }
            }

        }

        private void cmdCapture_Click(object sender, EventArgs e)
        {
            try
            {
                long idChitiet = Utility.Int64Dbnull(txtidchidinhchitiet.Text, 0);
                if (idChitiet <= 0)
                {
                    Utility.ShowMsg("Chưa chọn ca chỉ định!");
                    return;
                }

                // 1) Xác định màn hình cần chụp
                //    - PrimaryScreen: màn hình chính
                //    - Nếu máy siêu âm ở màn thứ 2, dùng Screen.AllScreens[1]
                //    - Hoặc đưa vào SysConfig "MANHINH_CHUP" để cấu hình được
                Screen targetScreen = Screen.PrimaryScreen;
                int configMonitor = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("HINHANH_MONITORINDEX", "0", true), 0);
                if (configMonitor >= 0 && configMonitor < Screen.AllScreens.Length)
                    targetScreen = Screen.AllScreens[configMonitor];

                // 2) Chụp màn hình
                Bitmap captured = CaptureScreen(targetScreen);

                // 3) Lưu vào folder ca với tên theo timestamp
                string folder = GetCaseFolder(idChitiet);
                EnsureFolderExists(folder);

                string fileName = $"capture_{DateTime.Now:yyyyMMdd_HHmmss_fff}.jpg";
                string fullPath = Path.Combine(folder, fileName);

                // Lưu JPEG chất lượng 90 để giảm size
                SaveJpeg(captured, fullPath, quality: 90);
                captured.Dispose();

                // 4) Chuyển sang tab hình ảnh để user thấy ngay
                tabKetQua.SelectedTab = uiTabHinhanh;

                // FileSystemWatcher đã start trong LoadFilesForCurrentCase() sẽ tự
                // bắt sự kiện Created và gọi AddThumbFromPath().
                // Nhưng để chắc chắn (watcher có độ trễ), add thủ công luôn:
                System.Threading.Thread.Sleep(150); // đợi file flush xong
                var dbFiles = GetDbFiles(idChitiet);
                AddThumbFromPath(fullPath, dbFiles);

                Utility.SetMsg(lblMsg, $"Đã chụp: {fileName}", false);
            }
            catch (Exception ex)
            {
                _log.Trace("cmdCapture_Click: " + ex.Message);
                Utility.ShowMsg("Lỗi chụp màn hình: " + ex.Message);
            }
        }

        /// <summary>Chụp snapshot 1 Screen dưới dạng Bitmap</summary>
        private static Bitmap CaptureScreen(Screen screen)
        {
            var bounds = screen.Bounds;
            var bmp = new Bitmap(bounds.Width, bounds.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(bounds.X, bounds.Y, 0, 0, bounds.Size,
                                 CopyPixelOperation.SourceCopy);
            }
            return bmp;
        }

        /// <summary>Save JPEG với quality chỉ định (0-100)</summary>
        private static void SaveJpeg(Bitmap bmp, string path, long quality)
        {
            var jpegEncoder = System.Drawing.Imaging.ImageCodecInfo
                .GetImageEncoders()
                .First(c => c.FormatID == System.Drawing.Imaging.ImageFormat.Jpeg.Guid);

            var encoderParams = new System.Drawing.Imaging.EncoderParameters(1);
            encoderParams.Param[0] = new System.Drawing.Imaging.EncoderParameter(
                System.Drawing.Imaging.Encoder.Quality, quality);

            bmp.Save(path, jpegEncoder, encoderParams);
        }
        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void cmdaddekip_Click(object sender, EventArgs e)
        {
            try
            {
                if (!InValidDataEkip()) return;

                DataRow drRow = dtKetquaEkip.NewRow();
                drRow["id_ekip"] = "-1";
                drRow["id_chitietchidinh"] = txtidchidinhchitiet.Text;
                drRow["id_nhanvien"] = Utility.Int32Dbnull(txtNhanvien.MyID, -1);
                drRow["ten_nhanvien"] = Utility.sDbnull(txtNhanvien.Text, "");
                drRow["ma_cchn"] = Utility.sDbnull(objNhanvien.MaChungchi, "");
                drRow["vitri_thuchien"] = Utility.sDbnull(txtVitrithuchien.MyCode, "");
                drRow["ten_vitri"] = Utility.sDbnull(txtVitrithuchien.Text, "");
                drRow["stt_thuchien"] = 1;
                dtKetquaEkip.Rows.Add(drRow);
                dtKetquaEkip.AcceptChanges();
                txtNhanvien.Clear();
                txtVitrithuchien.Init();
                txtNhanvien.Focus();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private bool InValidDataEkip()
        {
            if (Utility.Int32Dbnull(txtidchidinhchitiet.Text, -1) <= 0)
            {
                Utility.ShowMsg("Không tồn tại dịch vụ chỉ định!", "Cảnh báo", MessageBoxIcon.Warning);
                return false;
            }
            if (objNhanvien == null)
            {
                Utility.ShowMsg("Không tồn tại nhân viên trong hệ thống!", "Cảnh báo", MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void cmdXoaekip_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridEXRow row in grdEkip.GetCheckedRows())
                {
                    if (Utility.Int32Dbnull(row.Cells[KcbKetquaEkip.Columns.IdEkip].Value, -1) > 0)
                    {
                        new Delete().From(KcbKetquaEkip.Schema)
                            .Where(KcbKetquaEkip.Columns.IdEkip)
                            .IsEqualTo(Utility.Int32Dbnull(row.Cells[KcbKetquaEkip.Columns.IdEkip].Value, -1))
                            .Execute();
                    }
                    row.Delete();

                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        DmucNhanvien objNhanvien = new DmucNhanvien();
        private void txtNhanvien__OnEnterMe()
        {
            try
            {
                if (Utility.Int32Dbnull(txtNhanvien.MyID, -1) > 0)
                {
                    objNhanvien = DmucNhanvien.FetchByID(Utility.Int32Dbnull(txtNhanvien.MyID, -1));
                    txtVitrithuchien.Focus();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdsaveEkip_Click(object sender, EventArgs e)
        {
            try
            {
                List<KcbKetquaEkip> lstList = new List<KcbKetquaEkip>();
                string eMessage = "";
                foreach (GridEXRow gridExRow in grdEkip.GetDataRows())
                {
                    KcbKetquaEkip objEkip = new KcbKetquaEkip();
                    objEkip.IdEkip = Utility.Int32Dbnull(gridExRow.Cells[KcbKetquaEkip.Columns.IdEkip].Value, -1);
                    objEkip.IdChitietchidinh = Utility.Int32Dbnull(gridExRow.Cells[KcbKetquaEkip.Columns.IdChitietchidinh].Value, -1);
                    objEkip.IdNhanvien = Utility.Int32Dbnull(gridExRow.Cells[KcbKetquaEkip.Columns.IdNhanvien].Value, -1);
                    objEkip.TenNhanvien = Utility.sDbnull(gridExRow.Cells[KcbKetquaEkip.Columns.TenNhanvien].Value, -1);
                    objEkip.MaCchn = Utility.sDbnull(gridExRow.Cells[KcbKetquaEkip.Columns.MaCchn].Value, -1);
                    objEkip.VitriThuchien = Utility.sDbnull(gridExRow.Cells[KcbKetquaEkip.Columns.VitriThuchien].Value, -1);
                    objEkip.TenVitri = Utility.sDbnull(gridExRow.Cells[KcbKetquaEkip.Columns.TenVitri].Value, -1);
                    objEkip.SttThuchien = Utility.Int32Dbnull(gridExRow.Cells[KcbKetquaEkip.Columns.SttThuchien].Value, -1);
                    lstList.Add(objEkip);
                }
                if (!grdEkip.GetDataRows().Any())
                {
                    new Delete().From(KcbKetquaEkip.Schema)
                           .Where(KcbKetquaEkip.Columns.IdChitietchidinh)
                           .IsEqualTo(Utility.Int32Dbnull(txtidchidinhchitiet.Text))
                           .Execute();
                }
                ActionResult _actionResult = new KCB_HinhAnh().InsertEkipThuchien(lstList, ref eMessage);
                if (_actionResult == ActionResult.Success)
                {
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, "Thêm mới thành công Ekip cho dịch vụ có ID chi tiết chỉ định: " + txtidchidinhchitiet.Text, action.Add, "UI");
                    LoadThongtinthuchien(Utility.Int32Dbnull(txtidchidinhchitiet.Text));
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void txtVitrithuchien__OnEnterMe()
        {
            cmdaddekip.Focus();
        }

        private void tabKetQua_SelectedTabChanged(object sender, TabEventArgs e)
        {
            if (tabKetQua.SelectedTab == uiTabKetQuaChitiet)
                webBrowser1.Visible = true;
            else webBrowser1.Visible = false;
        }


        #region Các field cần khai báo thêm trong class (đặt gần txtPath.Text)
        // -----------------------------------------------------------------------------
        /// <summary>Panel chứa thumbnail — tự tạo trong code hoặc kéo từ designer vào uiTabHinhanh</summary>
        //private FlowLayoutPanel flowThumbs;

        /// <summary>Watcher theo dõi folder của id_chitietchidinh hiện tại</summary>
        private FileSystemWatcher _folderWatcher;

        /// <summary>Giới hạn số ảnh in lên phiếu (khớp với 4 pic sẵn có)</summary>
        private const int MAX_PRINT_IMAGES = 4;

        /// <summary>Kích thước thumbnail (có thể đưa vào SysConfig sau này)</summary>
        private static readonly Size THUMB_SIZE = new Size(160, 120);

        /// <summary>Id ca đang xem — cập nhật mỗi khi chọn bệnh nhân</summary>
        private long _currentIdChitietchidinh;
        #endregion
       
        #region 1) HANDLER CHECKBOX UPLOAD (mới)
        /// <summary>
        /// User tick/bỏ tick checkbox Upload trên thumbnail.
        /// Không cần làm gì ngay — khi Save sẽ dựa vào trạng thái checkbox này.
        /// Có thể log hoặc cập nhật counter hiển thị trên toolbar nếu muốn.
        /// </summary>
        private void Thumb_UploadCheckedChanged(object sender, EventArgs e)
        {
            // Optional: hiển thị số lượng được chọn upload
            int uploadCount = flowThumbs.Controls.OfType<ucThumbFile>()
                                                 .Count(t => t.IsPickedForUpload && !t.IsUploaded);
            Utility.SetMsg(lblMsg, $"Đã chọn {uploadCount} file để đẩy lên server", false);
        }


        //#region 2) SAVE - UPLOAD CÁC ẢNH ĐƯỢC TICK + INSERT DB
        ///// <summary>
        ///// Gọi trong SaveResult() sau khi PerformActionUpdate thành công.
        ///// CHỈ upload những thumb có chkUpload = true và chưa IsUploaded.
        ///// Dùng hàm UploadFile() SẴN CÓ trong form (không viết lại FTP).
        ///// </summary>
        //private void UploadAndRegisterAllFiles()
        //{
        //    long idChitiet = Utility.Int64Dbnull(txtidchidinhchitiet.Text, 0);
        //    if (idChitiet <= 0) return;

        //    var toUpload = flowThumbs.Controls.OfType<ucThumbFile>()
        //        .Where(t => t.IsPickedForUpload && !t.IsUploaded)
        //        .ToList();

        //    if (toUpload.Count == 0) return;

        //    Cursor = Cursors.WaitCursor;
        //    int done = 0, total = toUpload.Count, failed = 0;
        //    try
        //    {
        //        foreach (var thumb in toUpload)
        //        {
        //            try
        //            {
        //                // ---- a) Upload qua hàm sẵn có của form ----
        //                //    UploadFile trả về link dạng "{MaLuotkham}/{id_chitietchidinh}/{filename}"
        //                //    hoặc chuỗi rỗng nếu thất bại.
        //                string remoteLink = UploadFile(thumb.FilePath, thumb.FileName);
        //                if (string.IsNullOrEmpty(remoteLink))
        //                {
        //                    failed++;
        //                    _log.Trace($"Upload thất bại: {thumb.FilePath}");
        //                    continue;
        //                }
        //                thumb.LinkUrl = remoteLink;

        //                // ---- b) Insert record vào kcb_hinhanh_file ----
        //                long newId = InsertHinhanhFileRecord(
        //                    idChitiet: idChitiet,
        //                    filePath: thumb.FilePath,
        //                    fileName: thumb.FileName,
        //                    fileType: GetFileType(thumb.FilePath),
        //                    linkUrl: remoteLink,
        //                    nguoiTao: globalVariables.UserName
        //                );
        //                thumb.IdFile = newId;
        //                thumb.IsUploaded = true; // đổi label "Đã đẩy ✓" + disable

        //                done++;
        //                Utility.SetMsg(lblMsg, $"Đang đẩy file... {done}/{total}", false);
        //                Application.DoEvents(); // cho UI cập nhật
        //            }
        //            catch (Exception ex)
        //            {
        //                failed++;
        //                _log.Trace($"Upload 1 file lỗi: {thumb.FilePath} - {ex.Message}");
        //            }
        //        }

        //        string summary = $"Đã đẩy {done}/{total} file lên server";
        //        if (failed > 0) summary += $" (thất bại {failed})";
        //        Utility.SetMsg(lblMsg, summary, false);
        //    }
        //    finally
        //    {
        //        Cursor = Cursors.Default;
        //    }
        //}

        //private static string GetFileType(string path)
        //{
        //    string ext = Path.GetExtension(path).ToLowerInvariant().TrimStart('.');
        //    if (ucThumbFile.IsVideoFile(path)) return "VIDEO/" + ext.ToUpper();
        //    if (ucThumbFile.IsImageFile(path)) return "IMAGE/" + ext.ToUpper();
        //    return ext.ToUpper();
        //}
        //#endregion

        private static string EscapeSql(string s) => (s ?? "").Replace("'", "''");
        #endregion


        #region 2) LOAD THUMBNAIL TỪ FOLDER THEO id_chitietchidinh
        /// <summary>
        /// Gọi hàm này mỗi khi người dùng chọn 1 ca khác trong grid.
        /// Thường đặt trong handler chọn dòng grdList, ngay sau khi đã set txtidchidinhchitiet.Text.
        /// </summary>
        private void LoadFilesForCurrentCase()
        {
            _currentIdChitietchidinh = Utility.Int64Dbnull(txtidchidinhchitiet.Text, 0);
            if (_currentIdChitietchidinh <= 0)
            {
                ClearThumbs();
                StopFolderWatcher();
                return;
            }

            string folder = GetCaseFolder(_currentIdChitietchidinh);
            EnsureFolderExists(folder);

            // 1. Clear UI cũ trước
            ClearThumbs();

            // 2. Load file local — chấp nhận cả ảnh + video
            var files = Directory.EnumerateFiles(folder)
                .Where(ucThumbFile.IsSupportedFile)
                .OrderBy(f => File.GetCreationTime(f)) // cũ → mới (có thể đảo nếu thích)
                .ToList();

            // 3. Load các record đã có trong DB để đồng bộ IdFile + LinkUrl
            //    (tránh insert trùng khi Save lại)
            var dbFiles = GetDbFiles(_currentIdChitietchidinh);

            foreach (string path in files)
                AddThumbFromPath(path, dbFiles);

            // 4. Khôi phục trạng thái "đã chọn in" từ pic1..pic4 (nếu có)
            RestorePrintSelectionFromPictureBoxes();

            // 5. Start watcher cho folder này
            StartFolderWatcher(folder);

            Utility.SetMsg(lblMsg, $"Đã load {files.Count} file từ {folder}", false);
        }

        private string GetCaseFolder(long idChitiet)
            => Path.Combine(txtPath.Text, idChitiet.ToString());

        private void EnsureFolderExists(string folder)
        {
            try { if (!Directory.Exists(folder)) Directory.CreateDirectory(folder); }
            catch (Exception ex) { _log.Trace("EnsureFolderExists: " + ex.Message); }
        }

        private void ClearThumbs()
        {
            foreach (Control c in flowThumbs.Controls) c.Dispose();
            flowThumbs.Controls.Clear();
        }

        private void AddThumbFromPath(string path, DataTable dbFiles)
        {
            // Nếu đã có thumb cho path này thì bỏ qua (chống duplicate từ watcher)
            foreach (ucThumbFile existing in flowThumbs.Controls.OfType<ucThumbFile>())
                if (string.Equals(existing.FilePath, path, StringComparison.OrdinalIgnoreCase))
                    return;

            var thumb = new ucThumbFile(path, THUMB_SIZE);

            // Ghép DB info (nếu đã từng upload)
            if (dbFiles != null)
            {
                DataRow[] match = dbFiles.Select($"file_name = '{EscapeSql(thumb.FileName)}'");
                if (match.Length > 0)
                {
                    thumb.IdFile = Utility.Int64Dbnull(match[0]["id_file"], 0);
                    thumb.LinkUrl = Utility.sDbnull(match[0]["link_url"], "");
                }
            }

            thumb.PrintCheckedChanged += Thumb_PrintCheckedChanged;
            thumb.DoubleClicked += Thumb_DoubleClicked;
            thumb.UploadCheckedChanged += Thumb_UploadCheckedChanged;
            flowThumbs.Controls.Add(thumb);
        }

        #endregion 
       
        
        #region 3) FileSystemWatcher - tự bắt file mới khi máy siêu âm chụp thêm
        private void StartFolderWatcher(string folder)
        {
            StopFolderWatcher();
            if (!Directory.Exists(folder)) return;

            _folderWatcher = new FileSystemWatcher(folder)
            {
                IncludeSubdirectories = false,
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size,
                InternalBufferSize = 64 * 1024 // max cho phép — tránh mất event khi chụp liên tục
            };
            _folderWatcher.Created += OnFileCreated;
            _folderWatcher.Deleted += OnFileDeleted;
            _folderWatcher.Renamed += OnFileRenamed;
            _folderWatcher.EnableRaisingEvents = true;
        }

        private void StopFolderWatcher()
        {
            if (_folderWatcher == null) return;
            _folderWatcher.EnableRaisingEvents = false;
            _folderWatcher.Created -= OnFileCreated;
            _folderWatcher.Deleted -= OnFileDeleted;
            _folderWatcher.Renamed -= OnFileRenamed;
            _folderWatcher.Dispose();
            _folderWatcher = null;
        }

        // LƯU Ý: Event watcher chạy trên thread khác UI → phải BeginInvoke
        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => OnFileCreated(sender, e))); return; }
            if (!ucThumbFile.IsSupportedFile(e.FullPath)) return;

            // Đợi file ghi xong rồi mới load — máy chụp có thể mất vài giây ghi JPEG/video lớn
            if (!WaitForFileReady(e.FullPath, 10000)) return;

            var dbFiles = GetDbFiles(_currentIdChitietchidinh);
            AddThumbFromPath(e.FullPath, dbFiles);
        }

        private void OnFileDeleted(object sender, FileSystemEventArgs e)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => OnFileDeleted(sender, e))); return; }
            RemoveThumbByPath(e.FullPath);
        }

        private void OnFileRenamed(object sender, RenamedEventArgs e)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => OnFileRenamed(sender, e))); return; }
            RemoveThumbByPath(e.OldFullPath);
            if (ucThumbFile.IsSupportedFile(e.FullPath))
            {
                var dbFiles = GetDbFiles(_currentIdChitietchidinh);
                AddThumbFromPath(e.FullPath, dbFiles);
            }
        }

        private void RemoveThumbByPath(string path)
        {
            var thumb = flowThumbs.Controls.OfType<ucThumbFile>()
                .FirstOrDefault(t => string.Equals(t.FilePath, path, StringComparison.OrdinalIgnoreCase));
            if (thumb != null)
            {
                flowThumbs.Controls.Remove(thumb);
                thumb.Dispose();
            }
        }

        /// <summary>Đợi file được ghi xong (không còn bị lock exclusive)</summary>
        private static bool WaitForFileReady(string path, int timeoutMs)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                try
                {
                    using (var fs = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
                        return fs.Length > 0;
                }
                catch (IOException) { System.Threading.Thread.Sleep(250); }
                catch (UnauthorizedAccessException) { System.Threading.Thread.Sleep(250); }
            }
            return false;
        }
        #endregion


        #region 4) CHỌN TỐI ĐA 4 ẢNH ĐỂ IN — gán vào pic1..pic4
        private void Thumb_PrintCheckedChanged(object sender, EventArgs e)
        {
            var thumb = (ucThumbFile)sender;

            // Không cho tick video để in (hoặc bỏ check này nếu report hỗ trợ video)
            if (thumb.IsPickedForPrint && thumb.IsVideo)
            {
                thumb.IsPickedForPrint = false;
                Utility.ShowMsg("Không thể chọn video để in lên phiếu. Chỉ chọn ảnh.");
                return;
            }

            // Đếm số lượng ảnh đang chọn (không kể chính nó nếu vừa bỏ)
            var picked = flowThumbs.Controls.OfType<ucThumbFile>()
                                            .Where(t => t.IsPickedForPrint)
                                            .ToList();

            if (picked.Count > MAX_PRINT_IMAGES)
            {
                thumb.IsPickedForPrint = false;
                Utility.ShowMsg($"Chỉ được chọn tối đa {MAX_PRINT_IMAGES} ảnh để in lên phiếu.");
                return;
            }

            // Đánh số thứ tự 1..4 cho các ảnh được chọn
            for (int i = 0; i < picked.Count; i++)
                picked[i].PrintOrder = i + 1;

            // Bỏ badge cho ảnh vừa bị untick
            if (!thumb.IsPickedForPrint) thumb.PrintOrder = 0;

            // Đổ ảnh đã chọn vào pic1..pic4 (giữ nguyên logic in cũ)
            ApplyPickedImagesToPictureBoxes(picked);
        }

        private void ApplyPickedImagesToPictureBoxes(System.Collections.Generic.List<ucThumbFile> picked)
        {
            // Ghép pic (ElementHost) với imgBox (WPF ImgBox là Child của pic)
            var pics = new[] { pic1, pic2, pic3, pic4 };
            var boxes = new[] { imgBox1, imgBox2, imgBox3, imgBox4 };

            for (int i = 0; i < pics.Length; i++)
            {
                if (i < picked.Count)
                {
                    string path = picked[i].FilePath;

                    // 1) Load ảnh vào WPF ImgBox đúng theo pattern LoadImage() sẵn có
                    boxes[i].fullName = path;
                    boxes[i].LoadIMg();
                    boxes[i].Tag = path;

                    // 2) Lưu path vào Tag của ElementHost (code save đang đọc pic.Tag)
                    pics[i].Tag = path;
                }
                else
                {
                    // Clear ô trống
                    boxes[i]._img.Source = null;  // xóa ảnh WPF
                    boxes[i].Tag = "";
                    pics[i].Tag = "";
                }
            }

            chkSaveImg.Checked = true;
        }

        /// <summary>Khi load lại ca cũ, khôi phục trạng thái chọn dựa vào pic1..pic4.Tag</summary>
        private void RestorePrintSelectionFromPictureBoxes()
        {
            var existing = new[] { pic1.Tag, pic2.Tag, pic3.Tag, pic4.Tag }
                           .Select(o => Utility.sDbnull(o, ""))
                           .Where(s => !string.IsNullOrEmpty(s))
                           .ToList();

            int order = 1;
            foreach (string path in existing)
            {
                var thumb = flowThumbs.Controls.OfType<ucThumbFile>()
                    .FirstOrDefault(t => string.Equals(Path.GetFileName(t.FilePath),
                                                       Path.GetFileName(path),
                                                       StringComparison.OrdinalIgnoreCase));
                if (thumb != null)
                {
                    thumb.IsPickedForPrint = true;
                    thumb.PrintOrder = order++;
                }
            }
        }
        #endregion


        #region 5) DOUBLE-CLICK MỞ FILE GỐC
        private void Thumb_DoubleClicked(object sender, EventArgs e)
        {
            var thumb = (ucThumbFile)sender;
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = thumb.FilePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex) { Utility.ShowMsg("Không mở được file: " + ex.Message); }
        }
        #endregion


        #region 6) UPLOAD TẤT CẢ FILE + INSERT vào kcb_hinhanh_file
        /// <summary>
        /// Gọi hàm này trong quy trình Save (sau khi PerformActionUpdate thành công).
        /// Upload mọi file local chưa có LinkUrl và insert record DB.
        /// </summary>
        private void UploadAndRegisterAllFiles()
        {
            if (_currentIdChitietchidinh <= 0) return;

            var thumbs = flowThumbs.Controls.OfType<ucThumbFile>().ToList();
            if (thumbs.Count == 0) return;

            Cursor = Cursors.WaitCursor;
            try
            {
                int done = 0, total = thumbs.Count;
                foreach (var thumb in thumbs)
                {
                    // File đã có IdFile → bỏ qua (đã sync trước đó)
                    if (thumb.IdFile.HasValue && thumb.IdFile.Value > 0) { done++; continue; }

                    // 1) Upload lên FTP/UNC — dùng lại logic sẵn có của form
                    string remoteUrl = UploadFileToStorage(thumb.FilePath, _currentIdChitietchidinh);
                    if (string.IsNullOrEmpty(remoteUrl))
                    {
                        _log.Trace($"Upload thất bại: {thumb.FilePath}");
                        continue;
                    }
                    thumb.LinkUrl = remoteUrl;

                    // 2) Insert record vào kcb_hinhanh_file
                    long newId = InsertHinhanhFileRecord(
                        idChitiet: _currentIdChitietchidinh,
                        filePath: thumb.FilePath,
                        fileName: thumb.FileName,
                        fileType: GetFileType(thumb.FilePath),
                        linkUrl: remoteUrl,
                        nguoiTao: globalVariables.UserName
                    );
                    thumb.IdFile = newId;

                    done++;
                    Utility.SetMsg(lblMsg, $"Đang đồng bộ hình ảnh... {done}/{total}", false);
                }
                Utility.SetMsg(lblMsg, $"Đã đồng bộ {done}/{total} file lên server", false);
            }
            catch (Exception ex)
            {
                _log.Trace("UploadAndRegisterAllFiles: " + ex.Message);
                Utility.ShowMsg("Lỗi đồng bộ file: " + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private static string GetFileType(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant().TrimStart('.');
            if (ucThumbFile.IsVideoFile(path)) return "VIDEO/" + ext.ToUpper();
            if (ucThumbFile.IsImageFile(path)) return "IMAGE/" + ext.ToUpper();
            return ext.ToUpper();
        }

        /// <summary>
        /// Upload 1 file lên FTP/UNC dựa vào config sẵn có (PropertyLib._FTPProperties).
        /// Trả về URL/đường dẫn remote (lưu vào link_url). Thay implementation thực tế
        /// bằng hàm upload FTP đã có trong dự án của bạn.
        /// </summary>
        private string UploadFileToStorage(string localPath, long idChitiet)
        {
            try
            {
                string fileName = Path.GetFileName(localPath);

                // --- CASE 1: dùng UNC share (đơn giản nhất, nhiều BV xài) -----------
                if (!string.IsNullOrEmpty(PropertyLib._FTPProperties.UNCPath))
                {
                    string remoteDir = Path.Combine(PropertyLib._FTPProperties.UNCPath,
                                                    idChitiet.ToString());
                    if (!Directory.Exists(remoteDir)) Directory.CreateDirectory(remoteDir);

                    string dest = Path.Combine(remoteDir, fileName);
                    if (!File.Exists(dest))
                        File.Copy(localPath, dest, overwrite: false);
                    return dest; // link_url = đường dẫn UNC
                }

                // --- CASE 2: dùng FTP -----------------------------------------------
                // TODO: thay bằng hàm FTP của dự án (FTPclient.Upload...). Ví dụ khung:
                /*
                using (var ftp = new FTPclient(PropertyLib._FTPProperties.IPAddress,
                                               PropertyLib._FTPProperties.UID,
                                               PropertyLib._FTPProperties.PWD))
                {
                    string remoteDir = $"/{idChitiet}";
                    ftp.EnsureDirectory(remoteDir);
                    string remotePath = $"{remoteDir}/{fileName}";
                    ftp.UploadFile(localPath, remotePath);
                    return $"ftp://{PropertyLib._FTPProperties.IPAddress}{remotePath}";
                }
                */

                return null;
            }
            catch (Exception ex)
            {
                _log.Trace("UploadFileToStorage: " + ex.Message);
                return null;
            }
        }

        /// <summary>Insert 1 record vào kcb_hinhanh_file qua stored procedure spHinhanhFile_Insert</summary>
        private long InsertHinhanhFileRecord(long idChitiet, string filePath, string fileName,
                                             string fileType, string linkUrl, string nguoiTao)
        {
            int id_file = -1;
            StoredProcedure sp = SPs.SpHinhanhFileInsert(idChitiet, filePath, fileName, fileType, linkUrl, nguoiTao, id_file);
            return sp.Execute();

            // ADAPT: gọi đúng cách dự án đang dùng (SubSonic / Dapper / ADO.NET...)
            // Ví dụ SubSonic (pattern thường thấy trong codebase VNS):
            /*
            using (var cmd = new SubSonic.StoredProcedure("spHinhanhFile_Insert"))
            {
                cmd.Command.AddParameter("@id_chitietchidinh", idChitiet, DbType.Int64);
                cmd.Command.AddParameter("@file_path", filePath, DbType.String);
                cmd.Command.AddParameter("@file_name", fileName, DbType.String);
                cmd.Command.AddParameter("@file_type", fileType, DbType.String);
                cmd.Command.AddParameter("@link_url",  linkUrl,  DbType.String);
                cmd.Command.AddParameter("@nguoi_tao", nguoiTao, DbType.String);
                cmd.Command.AddOutputParameter("@id_file", DbType.Int64);
                cmd.Execute();
                return Convert.ToInt64(cmd.Command.Parameters["@id_file"].ParameterValue);
            }
            */

            // Hoặc nếu bạn muốn đi qua BLL KCB_HinhAnh, thêm method trong đó rồi gọi:
            // ActionResult actionResult =  new KCB_HinhAnh().InsertHinhanhFile(idChitiet, filePath, fileName, fileType, linkUrl, nguoiTao); 
            //switch actionResult
            //return 0; // placeholder — bạn nối vào DAL/BLL thực tế của dự án
        }

        /// <summary>Lấy danh sách file đã lưu trong DB cho ca này (match theo file_name)</summary>
        private DataTable GetDbFiles(long idChitiet)
        {
            if (idChitiet <= 0) return null;
            try
            {
                return SPs.SpHinhanhFileGetByIdChitiet(idChitiet).GetDataSet().Tables[0];
            }
            catch (Exception ex) { _log.Trace("GetDbFiles: " + ex.Message); return null; }
        }

        #endregion

        #region 7) TÍCH HỢP VÀO FORM LIFECYCLE
        // (A) Trong hàm khởi tạo form, sau dòng FlowHinhanh(); thêm:
        //     InitThumbPanel();
        //
        // (B) Trong handler chọn dòng grid (nơi đang set txtidchidinhchitiet.Text),
        //     thêm cuối hàm:
        //     LoadFilesForCurrentCase();
        //
        // (C) Trong hàm SaveResult (hoặc nơi bấm Save), sau khi
        //     _actionResult == ActionResult.Success, gọi:
        //     UploadAndRegisterAllFiles();
        //
        // (D) Trong FormClosing / Dispose, gọi:
        //     StopFolderWatcher();
        #endregion

        private void cmdPath_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtPath.Text = folderBrowserDialog1.SelectedPath;
                var file = new StreamWriter(Application.StartupPath + "\\PathCDHA.txt");
                file.WriteLine(txtPath.Text.Trim());
                file.Close();
            }
        }

        private void cmdOpenFolder_Click(object sender, EventArgs e)
        {
            string duongdan = File.ReadAllText(Application.StartupPath + "\\PathCDHA.txt");
            if (!File.Exists(duongdan))
            {
                Process.Start("explorer.exe", duongdan);
            }
        }

        private void cboScreenCapture_SelectedIndexChanged(object sender, EventArgs e)
        {
            appConfig.SelectedScreen = Utility.sDbnull(cboScreenCapture.SelectedIndex,0); 
           var json = JsonConvert.SerializeObject(appConfig, Formatting.Indented);
            File.WriteAllText(_pathConfig, json);
        }
    }
}