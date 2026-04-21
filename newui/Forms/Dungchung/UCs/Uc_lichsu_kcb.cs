using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;
using WPF.UCs;

namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
    public partial class Uc_lichsu_kcb : UserControl
    {
        private Logger log;
        public int Idbenhnhan = -1;
        private DataTable _mDtAssignDetail;
        private DataTable _mDtPresDetail = new DataTable();
        private DataTable _mdtthongtinkham = new DataTable();
        private DataTable _mDtResult = new DataTable();
        private DataTable _mdtCDHA = new DataTable();
        private readonly KCB_THAMKHAM _kcbThamkham = new KCB_THAMKHAM();
        DataSet _ds = new DataSet();
        private string gioitinh = "";
        public FTPclient FtpClient;
        public string FtpClientCurrentDirectory;
        private string _baseDirectory = string.Format("{0}{1}", AppDomain.CurrentDomain.BaseDirectory, "Radio\\");
        public Uc_lichsu_kcb(int idBenhnhan)
        {
            InitializeComponent();
            Idbenhnhan = idBenhnhan;
            Utility.SetVisualStyle(this);
            //tabketquakham.TabVisible = THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_SUDUNG_TMH", "0", false) =="1";
            log = LogManager.GetCurrentClassLogger();
            CauHinh();
        }
        private void CauHinh()
        {
            try
            {
                FtpClient = new FTPclient(PropertyLib._FTPProperties.IPAddress, PropertyLib._FTPProperties.UID, PropertyLib._FTPProperties.PWD);
                FtpClientCurrentDirectory = FtpClient.CurrentDirectory;
                log.Trace("IPAddress: " + PropertyLib._FTPProperties.IPAddress);
                log.Trace("UID: " + PropertyLib._FTPProperties.UID);
                log.Trace("PWD: " + PropertyLib._FTPProperties.PWD); 

                _baseDirectory = Utility.DoTrim(PropertyLib._FTPProperties.ImageFolder);
                if (_baseDirectory.EndsWith(@"\"))
                    _baseDirectory = _baseDirectory.Substring(0, _baseDirectory.Length - 1);
                if (!Directory.Exists(_baseDirectory))
                {
                    Directory.CreateDirectory(_baseDirectory);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi: " + ex.Message);
            }
        }
        private void LoadData()
        {
            try
            {
                if (Idbenhnhan <= 0) return;
                DataTable dtData = _kcbThamkham.KcbLichsuKcbLuotkham(Idbenhnhan);
                if (dtData.Rows.Count > 0)
                {
                    txtTEN_BN.Text = Utility.sDbnull(dtData.Rows[0]["ten_benhnhan"], "");
                    txtmathe.Text = Utility.sDbnull(dtData.Rows[0]["mathe_bhyt"], "");
                    gioitinh = Utility.sDbnull(dtData.Rows[0]["gioi_tinh"], "");
                   
                }
               
                Utility.SetDataSourceForDataGridEx_Basic(grdListLuotkham, dtData, true, true, "", "");
                grdListLuotkham.MoveFirst();
                if (grdListLuotkham.GetDataRows().Any())
                {
                    LoadDataDetail(); 

                }
                   
            }
            catch (Exception exception)
            {
                if (globalVariables.IsAdmin)
                    Utility.ShowMsg(exception.ToString());
            }
        }
        private void frm_lichsu_kcb_Load(object sender, EventArgs e)
        {
            LoadData(); 
         
        }
        private KcbChandoanKetluan _KcbChandoanKetluan;
        private void LoadDataDetail()
        {
            if (!Utility.isValidGrid(grdListLuotkham)) return;
            string malankham = Utility.sDbnull(grdListLuotkham.CurrentRow.Cells["ma_luotkham"].Value);
            if (Idbenhnhan > 0 && !string.IsNullOrEmpty(malankham))
            {
                _ds =
              _kcbThamkham.LaythongtinCLSVaThuoc(Utility.Int32Dbnull(Idbenhnhan, -1), Utility.sDbnull(malankham, ""), Utility.Int32Dbnull(-1));
                _mDtAssignDetail = _ds.Tables[0];
                _mDtPresDetail = _ds.Tables[1];
                _mdtthongtinkham = _ds.Tables[3];
            }
            Utility.SetDataSourceForDataGridEx(grdLichsuAssignDetail, _mDtAssignDetail, true, true, "", "");
            Utility.SetDataSourceForDataGridEx(grdLichsuPresDetail, _mDtPresDetail, true, true, "", "");
            DataTable dtDonthuocngoai = new Select().From(KcbDonthuocNgoai.Schema)
              .Where(KcbDonthuocNgoai.Columns.IdBenhhan)
              .IsEqualTo(Idbenhnhan)
              .And(KcbDonthuocNgoai.Columns.MaLuotkham)
              .IsEqualTo(malankham)
              .ExecuteDataSet()
              .Tables[0];
            Utility.SetDataSourceForDataGridEx_Basic(grdDonThuocgoai, dtDonthuocngoai, true, true, "", "");

            if (_mdtthongtinkham.Rows.Count > 0)
            {
                dtpCreatedDate.Value = Convert.ToDateTime(_mdtthongtinkham.Rows[0]["ngay_tiepdon"]); 
                txtchandoan.Text = Utility.sDbnull(_mdtthongtinkham.Rows[0]["ten_benh"]);
                txthuongdieutri.Text = Utility.sDbnull(_mdtthongtinkham.Rows[0]["loai_dieutri"]);
            }
            _mDtResult =
                SPs.KcbThamkhamLayketqua(Utility.sDbnull(malankham, ""), Utility.Int32Dbnull(Idbenhnhan, -1))
                    .GetDataSet()
                    .Tables[0];
            THU_VIEN_CHUNG.ProcessNormalResult(ref _mDtResult, gioitinh);
            Utility.SetDataSourceForDataGridEx(grdKetqua, _mDtResult, true,true,"","");


            if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_SUDUNG_TMH", "0", false) == "1")
            {
                _mdtCDHA =
                    SPs.KcbLaythongtinKetquanoisoi(Utility.sDbnull(malankham, ""), Utility.Int32Dbnull(Idbenhnhan, -1))
                        .GetDataSet()
                        .Tables[0];
                Utility.SetDataSourceForDataGridEx(grdKetquanoisoi, _mdtCDHA, true, true, "", "");
            } 
            else
            {
                _mdtCDHA =
                   SPs.KcbLaythongtinKetquahinhanh(Utility.sDbnull(malankham, ""))
                       .GetDataSet()
                       .Tables[0];
                Utility.SetDataSourceForDataGridEx(grdKetquanoisoi, _mdtCDHA, true, true, "", "");
            }    
            _KcbChandoanKetluan = new Select().Top("1").From(KcbChandoanKetluan.Schema)
                                  .Where(KcbChandoanKetluan.Columns.MaLuotkham).IsEqualTo(malankham).
                                  ExecuteSingle
                                  <KcbChandoanKetluan>();
            if (_KcbChandoanKetluan != null)
            {
                txtidchandoan.Text = Utility.sDbnull(_KcbChandoanKetluan.IdChandoan, "-1");
                txtHa.Text = Utility.sDbnull(_KcbChandoanKetluan.Huyetap);
                txtTrieuChungBD._Text = Utility.sDbnull(_KcbChandoanKetluan.TrieuchungBandau);
                txtchandoansobo._Text = Utility.sDbnull(_KcbChandoanKetluan.Chandoan) ; 
                txtMach.Text = Utility.sDbnull(_KcbChandoanKetluan.Mach);
                txtNhipTim.Text = Utility.sDbnull(_KcbChandoanKetluan.Nhiptim);
                txtNhipTho.Text = Utility.sDbnull(_KcbChandoanKetluan.Nhiptho);
                txtNhietDo.Text = Utility.sDbnull(_KcbChandoanKetluan.Nhietdo);
                txtCannang.Text = Utility.sDbnull(_KcbChandoanKetluan.Cannang);
                txtChieucao.Text = Utility.sDbnull(_KcbChandoanKetluan.Chieucao);
                txtibm.Text = Utility.sDbnull(_KcbChandoanKetluan.ChisoIbm);
                txtthiluc_mp.Text = Utility.sDbnull(_KcbChandoanKetluan.ThilucMp);
                txtthiluc_mt.Text = Utility.sDbnull(_KcbChandoanKetluan.ThilucMt);
                txtnhanap_mp.Text = Utility.sDbnull(_KcbChandoanKetluan.NhanapMp);
                txtnhanap_mt.Text = Utility.sDbnull(_KcbChandoanKetluan.NhanapMt);
                txtNhanxet._Text = Utility.sDbnull(_KcbChandoanKetluan.NhanXet);
                txtCheDoAn._Text = Utility.sDbnull(_KcbChandoanKetluan.ChedoDinhduong, "");
                if (!string.IsNullOrEmpty(Utility.sDbnull(_KcbChandoanKetluan.Nhommau)) &&
                    Utility.sDbnull(_KcbChandoanKetluan.Nhommau) != "-1")
                    txtNhommau._Text = Utility.sDbnull(_KcbChandoanKetluan.Nhommau);
                string dataString = Utility.sDbnull(_KcbChandoanKetluan.MabenhPhu, "");
            }
            else
            {
                txtidchandoan.Text = "";
                txtHa.Text = "";
                txtTrieuChungBD._Text = "";
                txtMach.Text = "";
                txtNhipTim.Text = "";
                txtNhipTho.Text = "";
                txtNhietDo.Text = "";
                txtCannang.Text = "";
                txtChieucao.Text = "";
                txtibm.Text = "";
                txtthiluc_mp.Text = "";
                txtthiluc_mt.Text = "";
                txtnhanap_mp.Text = "";
                txtnhanap_mt.Text = "";
                txtNhanxet._Text = "";
                txtCheDoAn._Text = "";
                txtNhommau._Text = "";
            }
        }
        private void LoadDonNgoai()
        {
          
        }
        private void grdListLuotkham_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                LoadDataDetail();

            }
            catch (Exception ex)
            { 
                Utility.ShowMsg(ex.Message);
            }
           
        }

        private void grdListLuotkham_ColumnButtonClick(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            try
            {
               LoadDataDetail();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void imgBox1__OnDeleteImage(ImgBox imgBox)
        {
            pic1.Tag = "";
        }
        private void imgBox2__OnDeleteImage(ImgBox imgBox)
        {
            pic2.Tag = "";
        }

        private void imgBox3__OnDeleteImage(ImgBox imgBox)
        {
            pic3.Tag = "";
        }
        private void imgBox4__OnDeleteImage(ImgBox imgBox)
        {
            pic4.Tag = "";
        }
        private void ClearKetQua()
        {
            imgBox1._img.Source = null;
            imgBox2._img.Source = null;
            imgBox3._img.Source = null;
            imgBox4._img.Source = null;
          
           
            imgBox1._OnDeleteImage += imgBox1__OnDeleteImage;
            imgBox2._OnDeleteImage += imgBox2__OnDeleteImage;
            imgBox3._OnDeleteImage += imgBox3__OnDeleteImage;
            imgBox4._OnDeleteImage += imgBox4__OnDeleteImage;
            imgBox3._img.Source = null;
            imgBox3.Tag = "";
            pic1.Tag = "";
            pic2.Tag = "";
            pic3.Tag = "";
            pic4.Tag = "";
            imgBox1.Tag = "";
            imgBox2.Tag = "";
            imgBox3.Tag = "";
            imgBox4.Tag = "";
           
        }
        private void CheckImages(DataRow dr, int idKham)
        {
            try
            {
                if (1 == 1)
                {
                    //  var lstImgFiles = new List<string>();

                    THU_VIEN_CHUNG.Laygiatrithamsohethong("PACS_SHAREDFOLDER", "", true);
                    THU_VIEN_CHUNG.Laygiatrithamsohethong("PACS_IMAGEREPLACEPATH", "", true);
                    FtpClient.CurrentDirectory = string.Format("{0}{1}", FtpClientCurrentDirectory, idKham);

                    string strfile1 = Utility.sDbnull(dr[KcbChandoanKetluan.Columns.ImgPath1], "");
                    string localfile1 = string.Format(@"{0}\{1}\{2}", _baseDirectory, idKham,
                        Utility.sDbnull(dr[KcbChandoanKetluan.Columns.ImgPath1], ""));

                    if (strfile1 != "")
                    {
                        dr["Local1"] = localfile1;
                    }
                    string strfile2 = Utility.sDbnull(dr[KcbChandoanKetluan.Columns.ImgPath2], "");
                    string localfile2 = string.Format(@"{0}\{1}\{2}", _baseDirectory, idKham,
                        Utility.sDbnull(dr[KcbChandoanKetluan.Columns.ImgPath2], ""));

                    if (strfile2 != "")
                    {
                        dr["Local2"] = localfile2;
                    }
                    string strfile3 = Utility.sDbnull(dr[KcbChandoanKetluan.Columns.ImgPath3], "");
                    string localfile3 = string.Format(@"{0}\{1}\{2}", _baseDirectory, idKham,
                        Utility.sDbnull(dr[KcbChandoanKetluan.Columns.ImgPath3], ""));

                    if (strfile3 != "")
                    {
                        dr["Local3"] = localfile3;
                    }
                    string strfile4 = Utility.sDbnull(dr[KcbChandoanKetluan.Columns.ImgPath4], "");
                    string localfile4 = string.Format(@"{0}\{1}\{2}", _baseDirectory, idKham,
                        Utility.sDbnull(dr[KcbChandoanKetluan.Columns.ImgPath4], ""));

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
        private readonly string _path = Application.StartupPath;
        private void LoadImage(ImgBox pImage, string mylocalImage, string imgPath, int idkham)
        {
            try
            {
                if (File.Exists(mylocalImage))
                {
                    pImage.fullName = mylocalImage;
                    pImage.LoadIMg();
                    pImage.Tag = mylocalImage;
                    return;
                }
                if (!string.IsNullOrEmpty(imgPath))
                {
                    if (!PropertyLib._FTPProperties.IamLocal)
                    {
                        FtpClient.CurrentDirectory = string.Format("{0}{1}", FtpClientCurrentDirectory, idkham);
                        if (FtpClient.FtpFileExists(FtpClient.CurrentDirectory + imgPath))
                        {
                            string sPath1 = string.Format(@"{0}\{1}\{2}", _baseDirectory, idkham, imgPath);
                            Utility.CreateFolder(sPath1);
                            FtpClient.Download(imgPath, sPath1, true);
                            pImage.fullName = sPath1;
                            pImage.LoadIMg();
                            pImage.Tag = sPath1;
                        }
                        else
                        {
                            pImage.fullName = _path + @"\Path\noimage.jpg";
                            pImage.LoadIMg();
                            pImage.Tag = "";
                        }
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
        private void grdKetquanoisoi_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                ClearKetQua();
                if (Utility.isValidGrid(grdKetquanoisoi))
                {
                    try
                    {
                        FtpClient.CurrentDirectory = FtpClientCurrentDirectory;
                        DataTable dtchandoan = new DataTable();
                        if (THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_THAMKHAM_SUDUNG_TMH", "0", false) == "1")
                        {
                            dtchandoan =  SPs.KcbThamkhamLaythongtinChandoanketluan(Utility.sDbnull(grdKetquanoisoi.GetValue(KcbDangkyKcb.Columns.MaLuotkham), ""), Utility.Int32Dbnull(grdKetquanoisoi.GetValue(KcbLuotkham.Columns.IdBenhnhan), -1),
                         Utility.Int32Dbnull(grdKetquanoisoi.GetValue(KcbDangkyKcb.Columns.IdKham), -1)).GetDataSet().Tables[0];
                        }  
                        else
                        {
                            dtchandoan = _mdtCDHA.Copy();
                        }    

                        DataRow drchandoan = dtchandoan.Rows[0];
                        if (drchandoan != null)
                        {
                            CheckImages(drchandoan, Utility.Int32Dbnull(grdKetquanoisoi.CurrentRow.Cells["id_kham"].Value));
                            //Utility.SetMsg(lblMsg, "Đang download ảnh từ FTP...", false);
                            LoadImage(imgBox1, Utility.sDbnull(drchandoan["Local1"], ""), Utility.sDbnull(drchandoan[VKcbChidinhcl.Columns.ImgPath1], ""), Utility.Int32Dbnull(grdKetquanoisoi.GetValue(KcbDangkyKcb.Columns.IdKham), -1));
                            LoadImage(imgBox2, Utility.sDbnull(drchandoan["Local2"], ""), Utility.sDbnull(drchandoan[VKcbChidinhcl.Columns.ImgPath2], ""), Utility.Int32Dbnull(grdKetquanoisoi.GetValue(KcbDangkyKcb.Columns.IdKham), -1));
                            LoadImage(imgBox3, Utility.sDbnull(drchandoan["Local3"], ""), Utility.sDbnull(drchandoan[VKcbChidinhcl.Columns.ImgPath3], ""), Utility.Int32Dbnull(grdKetquanoisoi.GetValue(KcbDangkyKcb.Columns.IdKham), -1));
                            LoadImage(imgBox4, Utility.sDbnull(drchandoan["Local4"], ""), Utility.sDbnull(drchandoan[VKcbChidinhcl.Columns.ImgPath4], ""), Utility.Int32Dbnull(grdKetquanoisoi.GetValue(KcbDangkyKcb.Columns.IdKham), -1));
                        }
                        else
                        {
                           ClearKetQua();
                        }
                        pic1.Tag = imgBox1.Tag;
                        pic2.Tag = imgBox2.Tag;
                        pic3.Tag = imgBox3.Tag;
                        pic4.Tag = imgBox4.Tag;
                    }
                    catch (Exception)
                    {

                        throw;
                    }
                }
            }
            catch (Exception)
            {
                
                throw;
            }
           
        }

        private void grdKetquanoisoi_ColumnButtonClick(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            try
            {
                if (e.Column.Key == "cmdxemketqua")
                {
                    if (Utility.sDbnull(grdKetquanoisoi.GetValue(KcbDangkyKcb.Columns.MaLuotkham), "") != "")
                    {
                        KcbKetquaHa objKcbKetquaHa =
                        new Select().From(KcbKetquaHa.Schema)
                            .Where(KcbKetquaHa.Columns.MaLanKham)
                            .IsEqualTo(Utility.sDbnull(grdKetquanoisoi.GetValue(KcbDangkyKcb.Columns.MaLuotkham), "")).ExecuteSingle<KcbKetquaHa>();
                        if (objKcbKetquaHa != null)
                        {

                            if (!Directory.Exists(Application.StartupPath + @"\Ketqua"))
                            {
                                Directory.CreateDirectory(Application.StartupPath + @"\Ketqua");
                            }
                            string path = string.Format(@"{0}\{1}", Path.Combine(Application.StartupPath, "Ketqua"),
                               objKcbKetquaHa.NameFile);
                            System.IO.File.WriteAllBytes(path, objKcbKetquaHa.FileData);
                            Process.Start(path);

                        }
                    } 
                }
                
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
    }
}
