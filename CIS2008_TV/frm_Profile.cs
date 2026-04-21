using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SubSonic;
using VNS.Libs;
using VNS.HIS.DAL;
using System.Drawing.Imaging;

namespace CIS.CoreApp
{
    public partial class frm_Profile : Form
    {
        public int idNhanvien = -1;
        public frm_Profile()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        DmucNhanvien nhanvien; 
        private void frm_Profile_Load(object sender, EventArgs e)
        {
            try
            {
                 nhanvien = DmucNhanvien.FetchByID(idNhanvien);
                if(nhanvien != null)
                {
                    txtMa_NHANVIEN.Text = Utility.sDbnull(nhanvien.MaNhanvien);
                    txtidnhanvien.Text = Utility.sDbnull(nhanvien.IdNhanvien);
                    txtTEN_NHANVIEN.Text = Utility.sDbnull(nhanvien.TenNhanvien); 
                    if(nhanvien.SignImage != null)
                    {
                        byte[] imageData = nhanvien.SignImage;
                        Image newImage = Utility.ByteArrayToImage(imageData);
                        picturesign.Image = newImage;
                    }    
                } 
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {

                if (nhanvien != null)
                {
                    byte[] arrImageSign = Utility.ConvertImageToByteArray(picturesign.Image,
                      System.Drawing.Imaging.ImageFormat.Jpeg);
                    nhanvien.SignImage = arrImageSign;
                    nhanvien.MarkOld();
                    nhanvien.IsNew = false;
                    nhanvien.Save();
                    Utility.ShowMsg("Update thông tin hình ảnh chữ ký thành công!", "Thông báo", MessageBoxIcon.Information);

                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        } 

        public void RemoveBlackBackground(string inputPath, string outputPath)
        {
            Bitmap bmp = new Bitmap(inputPath);
            Bitmap result = new Bitmap(bmp.Width, bmp.Height, PixelFormat.Format32bppArgb);

            for (int x = 0; x < bmp.Width; x++)
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    Color c = bmp.GetPixel(x, y);

                    // Nếu gần màu đen → cho trong suốt
                    if (c.R < 50 && c.G < 50 && c.B < 50)
                    {
                        result.SetPixel(x, y, Color.Transparent);
                    }
                    else
                    {
                        result.SetPixel(x, y, c);
                    }
                }
            }

            result.Save(outputPath, ImageFormat.Png); // LƯU PNG để giữ transparency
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
                    string strFileName_sign = strFileName.Replace(".jpg", "_sign.png").Replace(".png", "_sign.png");
                    RemoveBlackBackground(strFileName, strFileName_sign);
                    Bitmap objBitmap = new Bitmap(strFileName_sign);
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
    }
}
