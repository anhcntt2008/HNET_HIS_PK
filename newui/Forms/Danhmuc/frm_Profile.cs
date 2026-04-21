using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SubSonic;
using VNS.HIS.UCs;
using VNS.Libs;
using VNS.HIS.DAL;
namespace VNS.HIS.UI.DANHMUC
{
    public partial class frm_Profile : Form
    {
        public int IdNhanvien = -1;
        public frm_Profile()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            dtpngaycapcchn.Value = dtpngaysinh.Value = globalVariables.SysDate;
            cbogioitinh.SelectedIndex = 0;
            if (IdNhanvien <= 0)
                IdNhanvien = globalVariables.gv_intIDNhanvien;
            txtchucdanh._OnShowData += txtchucdanh__OnShowData;
            txtchucdanh._OnSaveAs += txtchucdanh__OnSaveAs;
            txtcskcb._OnShowData += txtcskcb__OnShowData;
            txtcskcb._OnSaveAs += txtcskcb__OnSaveAs;
            txtcskcbkhac._OnShowData += txtcskcbkhac__OnShowData;
            txtcskcbkhac._OnSaveAs += txtcskcbkhac__OnSaveAs;
            txttenkhoa._OnShowData += txttenkhoa__OnShowData;
            txttenkhoa._OnSaveAs += txttenkhoa__OnSaveAs;
            txtvitri._OnShowData += txtvitri__OnShowData;
            txtvitri._OnSaveAs += txtvitri__OnSaveAs;
            txtvbphancong._OnShowData += txtvbphancong__OnShowData;
            txtvbphancong._OnSaveAs += txtvbphancong__OnSaveAs;
            txtthoigiantuan._OnShowData += txtthoigiantuan__OnShowData;
            txtthoigiantuan._OnSaveAs += txtthoigiantuan__OnSaveAs;
            txtthoigianngay._OnShowData += txtthoigianngay__OnShowData;
            txtthoigianngay._OnSaveAs += txtthoigianngay__OnSaveAs;
            txtnoicapcchn._OnShowData += txtnoicapcchn__OnShowData;
            txtnoicapcchn._OnSaveAs += txtnoicapcchn__OnSaveAs;
            txtphamvicm._OnShowData += txtphamvicm__OnShowData;
            txtphamvicm._OnSaveAs += txtphamvicm__OnSaveAs;
            txtphamvicmbs._OnShowData += txtphamvicmbs__OnShowData;
            txtphamvicmbs._OnSaveAs += txtphamvicmbs__OnSaveAs;
            txtqdcgkt._OnShowData += txtqdcgkt__OnShowData;
            txtqdcgkt._OnSaveAs += txtqdcgkt__OnSaveAs;
            txtdvktkhac._OnShowData += txtdvktkhac__OnShowData;
            txtdvktkhac._OnSaveAs += txtdvktkhac__OnSaveAs;
        }
        void txtdvktkhac__OnSaveAs()
        {
            if (Utility.DoTrim(txtdvktkhac.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtdvktkhac.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtdvktkhac.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtdvktkhac.myCode;
                txtdvktkhac.Init();
                txtdvktkhac.SetCode(oldCode);
                txtdvktkhac.Focus();
            }
        }

        private void txtdvktkhac__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtdvktkhac.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtdvktkhac.myCode;
                txtdvktkhac.Init();
                txtdvktkhac.SetCode(oldCode);
                txtdvktkhac.Focus();
            }
        }
        void txtqdcgkt__OnSaveAs()
        {
            if (Utility.DoTrim(txtqdcgkt.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtqdcgkt.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtqdcgkt.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtqdcgkt.myCode;
                txtqdcgkt.Init();
                txtqdcgkt.SetCode(oldCode);
                txtqdcgkt.Focus();
            }
        }

        private void txtqdcgkt__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtqdcgkt.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtqdcgkt.myCode;
                txtqdcgkt.Init();
                txtqdcgkt.SetCode(oldCode);
                txtqdcgkt.Focus();
            }
        }
        void txtphamvicmbs__OnSaveAs()
        {
            if (Utility.DoTrim(txtphamvicmbs.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtphamvicmbs.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtphamvicmbs.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtphamvicmbs.myCode;
                txtphamvicmbs.Init();
                txtphamvicmbs.SetCode(oldCode);
                txtphamvicmbs.Focus();
            }
        }

        private void txtphamvicmbs__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtphamvicmbs.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtphamvicmbs.myCode;
                txtphamvicmbs.Init();
                txtphamvicmbs.SetCode(oldCode);
                txtphamvicmbs.Focus();
            }
        }
        void txtphamvicm__OnSaveAs()
        {
            if (Utility.DoTrim(txtphamvicm.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtphamvicm.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtphamvicm.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtphamvicm.myCode;
                txtphamvicm.Init();
                txtphamvicm.SetCode(oldCode);
                txtphamvicm.Focus();
            }
        }

        private void txtphamvicm__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtphamvicm.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtphamvicm.myCode;
                txtphamvicm.Init();
                txtphamvicm.SetCode(oldCode);
                txtphamvicm.Focus();
            }
        }
        void txtnoicapcchn__OnSaveAs()
        {
            if (Utility.DoTrim(txtnoicapcchn.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtnoicapcchn.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtnoicapcchn.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtnoicapcchn.myCode;
                txtnoicapcchn.Init();
                txtnoicapcchn.SetCode(oldCode);
                txtnoicapcchn.Focus();
            }
        }

        private void txtnoicapcchn__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtnoicapcchn.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtnoicapcchn.myCode;
                txtnoicapcchn.Init();
                txtnoicapcchn.SetCode(oldCode);
                txtnoicapcchn.Focus();
            }
        }
        void txtthoigianngay__OnSaveAs()
        {
            if (Utility.DoTrim(txtthoigianngay.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtthoigianngay.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtthoigianngay.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtthoigianngay.myCode;
                txtthoigianngay.Init();
                txtthoigianngay.SetCode(oldCode);
                txtthoigianngay.Focus();
            }
        }

        private void txtthoigianngay__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtthoigianngay.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtthoigianngay.myCode;
                txtthoigianngay.Init();
                txtthoigianngay.SetCode(oldCode);
                txtthoigianngay.Focus();
            }
        }
        void txtthoigiantuan__OnSaveAs()
        {
            if (Utility.DoTrim(txtthoigiantuan.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtthoigiantuan.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtthoigiantuan.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtthoigiantuan.myCode;
                txtthoigiantuan.Init();
                txtthoigiantuan.SetCode(oldCode);
                txtthoigiantuan.Focus();
            }
        }

        private void txtthoigiantuan__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtthoigiantuan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtthoigiantuan.myCode;
                txtthoigiantuan.Init();
                txtthoigiantuan.SetCode(oldCode);
                txtthoigiantuan.Focus();
            }
        }
        void txtvbphancong__OnSaveAs()
        {
            if (Utility.DoTrim(txtvbphancong.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtvbphancong.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtvbphancong.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtvbphancong.myCode;
                txtvbphancong.Init();
                txtvbphancong.SetCode(oldCode);
                txtvbphancong.Focus();
            }
        }

        private void txtvbphancong__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtvbphancong.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtvbphancong.myCode;
                txtvbphancong.Init();
                txtvbphancong.SetCode(oldCode);
                txtvbphancong.Focus();
            }
        }
        void txtvitri__OnSaveAs()
        {
            if (Utility.DoTrim(txtvitri.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtvitri.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtvitri.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtvitri.myCode;
                txtvitri.Init();
                txtvitri.SetCode(oldCode);
                txtvitri.Focus();
            }
        }

        private void txtvitri__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtvitri.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtvitri.myCode;
                txtvitri.Init();
                txtvitri.SetCode(oldCode);
                txtvitri.Focus();
            }
        }
        void txttenkhoa__OnSaveAs()
        {
            if (Utility.DoTrim(txttenkhoa.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txttenkhoa.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txttenkhoa.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttenkhoa.myCode;
                txttenkhoa.Init();
                txttenkhoa.SetCode(oldCode);
                txttenkhoa.Focus();
            }
        }

        private void txttenkhoa__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txttenkhoa.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttenkhoa.myCode;
                txttenkhoa.Init();
                txttenkhoa.SetCode(oldCode);
                txttenkhoa.Focus();
            }
        }
        void txtcskcbkhac__OnSaveAs()
        {
            if (Utility.DoTrim(txtcskcbkhac.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtcskcbkhac.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtcskcbkhac.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtcskcbkhac.myCode;
                txtcskcbkhac.Init();
                txtcskcbkhac.SetCode(oldCode);
                txtcskcbkhac.Focus();
            }
        }

        private void txtcskcbkhac__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtcskcbkhac.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtcskcbkhac.myCode;
                txtcskcbkhac.Init();
                txtcskcbkhac.SetCode(oldCode);
                txtcskcbkhac.Focus();
            }
        }
    
        void txtcskcb__OnSaveAs()
        {
            if (Utility.DoTrim(txtcskcb.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtcskcb.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtcskcb.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtcskcb.myCode;
                txtcskcb.Init();
                txtcskcb.SetCode(oldCode);
                txtcskcb.Focus();
            }
        }

        private void txtcskcb__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtcskcb.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtcskcb.myCode;
                txtcskcb.Init();
                txtcskcb.SetCode(oldCode);
                txtcskcb.Focus();
            }
        }
    


        void txtchucdanh__OnSaveAs()
        {
            if (Utility.DoTrim(txtchucdanh.Text) == "") return;
            var dmucDchung = new DMUC_DCHUNG(txtchucdanh.LOAI_DANHMUC);
            dmucDchung.SetStatus(true, txtchucdanh.Text);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtchucdanh.myCode;
                txtchucdanh.Init();
                txtchucdanh.SetCode(oldCode);
                txtchucdanh.Focus();
            }   
        }


        private void txtchucdanh__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtchucdanh.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtchucdanh.myCode;
                txtchucdanh.Init();
                txtchucdanh.SetCode(oldCode);
                txtchucdanh.Focus();
            }
        }
       private void InitData()
       {
           txtchucdanh.Init(); 
           txttenkhoa.Init();
           txtvitri.Init(); 
           txttenkhoa.Init(); 
           txtnoicapcchn.Init();
           txtphamvicm.Init(); 
           txtphamvicmbs.Init();
           txtvbphancong.Init(); 
           txtdvktkhac.Init(); 
           txtcskcb.Init(); 
           txtcskcbkhac.Init(); 
           txtqdcgkt.Init();
           txtthoigianngay.Init(); 
           txtthoigiantuan.Init();
       }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void frm_Profile_Load(object sender, EventArgs e)
        {
            try
            {
                InitData();
                var objNhanvien =
                    new Select().From(DmucNhanvien.Schema)
                        .Where(DmucNhanvien.Columns.IdNhanvien)
                        .IsEqualTo(IdNhanvien)
                        .ExecuteSingle<DmucNhanvien>();
                if (objNhanvien != null)
                {
                    txtidnhanvien.Text = Utility.sDbnull(IdNhanvien);
                    txtMa_NHANVIEN.Text = Utility.sDbnull(objNhanvien.UserName);
                    txtTEN_NHANVIEN.Text = Utility.sDbnull(objNhanvien.TenNhanvien);
                    txtdienthoai.Text = Utility.sDbnull(objNhanvien.DienThoai);
                    txtTTgioihan.Text = Utility.sDbnull(objNhanvien.GioihanKham);
                    dtpngaysinh.Value = objNhanvien.NgaySinh != null? Convert.ToDateTime(objNhanvien.NgaySinh) : globalVariables.SysDate;
                    cbogioitinh.SelectedValue = Utility.sDbnull(objNhanvien.GioiTinh);
                    cbomaloaikcb.SelectedValue = Utility.sDbnull(objNhanvien.MaLoaiKcb);
                    txtcchn.Text = Utility.sDbnull(objNhanvien.MaChungchi, "");
                    txtmabhxh.Text = Utility.sDbnull(objNhanvien.MaBhxh);
                    txtmakhoa.Text = Utility.sDbnull(objNhanvien.MaKhoa); 
                    txtvitri.SetCode( Utility.sDbnull(objNhanvien.ViTri));
                    txttenkhoa._Text = Utility.sDbnull(objNhanvien.TenKhoa);
                    txtchucdanh._Text = Utility.sDbnull(objNhanvien.ChucdanhNn);
                    dtpngaycapcchn.Value = objNhanvien.NgaycapCchn != null ? Convert.ToDateTime(objNhanvien.NgaycapCchn) : globalVariables.SysDate;
                    txtnoicapcchn._Text = Utility.sDbnull(objNhanvien.NoicapCchn);
                    txtphamvicm._Text = Utility.sDbnull(objNhanvien.PhamviCm);
                    txtphamvicmbs._Text = Utility.sDbnull(objNhanvien.PhamviCmbs);
                    txtvbphancong._Text = Utility.sDbnull(objNhanvien.VbPhancong);
                    txtdvktkhac._Text = Utility.sDbnull(objNhanvien.DvktKhac);
                    txtthoigianngay._Text = Utility.sDbnull(objNhanvien.ThoigianNgay);
                    txtthoigiantuan._Text = Utility.sDbnull(objNhanvien.ThoigianTuan);
                    cbothoigiandk.SelectedValue = Utility.sDbnull(objNhanvien.ThoigianDk);
                    txtcskcb._Text = Utility.sDbnull(objNhanvien.CskcbCgkt);
                    txtcskcbkhac._Text = Utility.sDbnull(objNhanvien.CskcbKhac);
                    txtqdcgkt._Text = Utility.sDbnull(objNhanvien.QdCgkt);
                    txtUserKey.Text = Utility.sDbnull(objNhanvien.SignUser);
                    txtPassKey.Text = Utility.sDbnull(objNhanvien.SignPass);
                    txtcts.Text = Utility.sDbnull(objNhanvien.UserCts);
                    byte[] imageData = objNhanvien.SignImage;
                    Image newImage = Utility.ByteArrayToImage(imageData);
                    picturesign.Image = newImage;


                    byte[] cardImage = objNhanvien.CardImage;
                    Image newCardImage = Utility.ByteArrayToImage(cardImage);
                    pictureStaff.Image = newCardImage; 


                }
                else
                {
                    Utility.ShowMsg("Không tồn tại nhân viên với ID: " + IdNhanvien);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            cmdSave.Enabled = false;
            try
            {
                var objNhanvien =
                    new Select().From(DmucNhanvien.Schema)
                        .Where(DmucNhanvien.Columns.IdNhanvien)
                        .IsEqualTo(IdNhanvien)
                        .ExecuteSingle<DmucNhanvien>();
                if (objNhanvien != null)
                {
                    objNhanvien.NgaySinh = dtpngaysinh.Value;
                    objNhanvien.GioiTinh = Utility.sDbnull(cbogioitinh.SelectedValue, 0);
                    objNhanvien.DienThoai = Utility.sDbnull(txtdienthoai.Text, "");
                    objNhanvien.MaBhxh = Utility.sDbnull(txtmabhxh.Text, "");
                    objNhanvien.MaKhoa = Utility.sDbnull(txtmakhoa.Text, "");


                    objNhanvien.ChucdanhNn = Utility.sDbnull(txtchucdanh.Text, "");
                    objNhanvien.ViTri = Utility.sDbnull(txtvitri.MyCode, "");
                    objNhanvien.TenKhoa = Utility.sDbnull(txttenkhoa.Text, "");

                    objNhanvien.MaLoaiKcb = Utility.sDbnull(cbomaloaikcb.SelectedValue, "");
                    objNhanvien.GioihanKham = Utility.DecimaltoDbnull(txtTTgioihan.Text, 0);
                    objNhanvien.MaChungchi = Utility.sDbnull(txtcchn.Text, "");
                    objNhanvien.NgaycapCchn = dtpngaycapcchn.Value;
                    objNhanvien.NoicapCchn = Utility.sDbnull(txtnoicapcchn.Text);
                    objNhanvien.PhamviCm = Utility.sDbnull(txtphamvicm.Text);
                    objNhanvien.PhamviCmbs = Utility.sDbnull(txtphamvicmbs.Text);
                    objNhanvien.VbPhancong = Utility.sDbnull(txtvbphancong.Text);
                    objNhanvien.DvktKhac = Utility.sDbnull(txtdvktkhac.Text);
                    objNhanvien.CskcbCgkt = Utility.sDbnull(txtcskcb.Text);
                    objNhanvien.CskcbKhac = Utility.sDbnull(txtcskcbkhac.Text);
                    objNhanvien.QdCgkt = Utility.sDbnull(txtqdcgkt.Text);
                    objNhanvien.ThoigianNgay = Utility.sDbnull(txtthoigianngay.Text);
                    objNhanvien.ThoigianTuan = Utility.sDbnull(txtthoigiantuan.Text);
                    objNhanvien.ThoigianDk = Utility.sDbnull(cbothoigiandk.SelectedValue);
                    objNhanvien.SignUser = Utility.sDbnull(txtUserKey.Text);
                    objNhanvien.SignPass = Utility.sDbnull(txtPassKey.Text);
                    objNhanvien.UserCts = Utility.sDbnull(txtcts.Text);
                    byte[] arrImageSign = Utility.ConvertImageToByteArray(picturesign.Image,
                        System.Drawing.Imaging.ImageFormat.Jpeg);
                    byte[] arrImageCard = Utility.ConvertImageToByteArray(pictureStaff.Image,
                        System.Drawing.Imaging.ImageFormat.Jpeg);

                    objNhanvien.SignImage = arrImageSign;
                    objNhanvien.CardImage = arrImageCard;
                    objNhanvien.MarkOld();
                    objNhanvien.IsNew = false;
                    objNhanvien.Save();
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                        string.Format("Cập nhập thông tin BHYT nhân viên với ID nhân viên là: {0}", IdNhanvien));
                }
                else
                {
                    Utility.ShowMsg("Không tồn tại nhân viên với ID: " + IdNhanvien);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            finally
            {
                cmdSave.Enabled = true;
            }
           
        }

        private void cmdchonchuky_Click(object sender, EventArgs e)
        {
            try
            {
                string strFileName = "";
                var dialog = new OpenFileDialog();
                dialog.Title = @"Mời bạn chọn file";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    strFileName = dialog.FileName;
                    Bitmap objBitmap = new Bitmap(strFileName);
                    picturesign.Image = objBitmap;
                    picturesign.SizeMode = PictureBoxSizeMode.StretchImage;
                }

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdxoachuky_Click(object sender, EventArgs e)
        {
            Image iOld = this.picturesign.Image;
            this.picturesign.Image = null;
            if (iOld != null)
                iOld.Dispose();
        }

        private void cmdchonanh_Click(object sender, EventArgs e)
        {
            try
            {
                string strFileName = "";
                var dialog = new OpenFileDialog();
                dialog.Title = @"Mời bạn chọn file";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    strFileName = dialog.FileName;
                    Bitmap objBitmap = new Bitmap(strFileName);
                    pictureStaff.Image = objBitmap;
                    pictureStaff.SizeMode = PictureBoxSizeMode.StretchImage;
                }

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            Image iOld = this.pictureStaff.Image;
            this.pictureStaff.Image = null;
            if (iOld != null)
                iOld.Dispose();
        }
    }
}
