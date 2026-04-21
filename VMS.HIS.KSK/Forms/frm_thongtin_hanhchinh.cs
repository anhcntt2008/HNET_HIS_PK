using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.KSK.Forms
{
    public partial class frm_thongtin_hanhchinh : Form
    {

        private int _sttRec = -1;
        private KcbDanhsachBenhnhan objBenhnhan = new KcbDanhsachBenhnhan();
        public frm_thongtin_hanhchinh(int sttRec)
        {
            InitializeComponent();  
            Utility.SetVisualStyle(this);
            _sttRec = sttRec;
        }

        private void ClearControl()
        {
            foreach (Control ctrl in Controls)
            {
                if (ctrl is EditBox)
                {
                    ((EditBox)(ctrl)).Clear();
                }
            }
        }
        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void frm_thongtin_hanhchinh_Load(object sender, EventArgs e)
        {
            try
            {
                ClearControl();
                KskThongtu14 objThongtu14 = KskThongtu14.FetchByID(_sttRec);
                if (objThongtu14 != null)
                {
                    objBenhnhan = KcbDanhsachBenhnhan.FetchByID(objThongtu14.IdBenhnhan); 
                    if (Utility.sDbnull(objThongtu14.AnhThe) != "")
                    {
                        Byte[] data = new Byte[0];
                        data = (Byte[])(objThongtu14.AnhThe);
                        MemoryStream mem = new MemoryStream(data);
                        imgAnhThe.Image = Image.FromStream(mem);
                    }
                    txthovaten.Text = Utility.sDbnull(objThongtu14.HoTen);
                    if (Utility.sDbnull(objThongtu14.SoCancuoc) == "")
                        txtcccd.Text = objBenhnhan.Cmt; 
                    else 
                    txtcccd.Text = Utility.sDbnull(objThongtu14.SoCancuoc); 

                    dtpngaycap.Value = Convert.ToDateTime(objThongtu14.NgayCap);
                    txttuoi.Text = Utility.sDbnull(objThongtu14.Tuoi);
                    txtgioitinh.Text = Utility.sDbnull(objThongtu14.GioiTinh);
                    txtdiachi.Text = Utility.sDbnull(objThongtu14.DiaChi);
                    txtdonvicongtac.Text = Utility.sDbnull(objThongtu14.DonviCongtac);
                    txttiensu_banthan.Text = Utility.sDbnull(objThongtu14.TiensuBanthan);
                    txttiensu_giadinh.Text = Utility.sDbnull(objThongtu14.TiensuGiadinh);
                    txtnghenghiep.Text = Utility.sDbnull(objThongtu14.NgheNghiep);
                    txtnghenghieptruoc.Text = Utility.sDbnull(objThongtu14.NghenghiepTruocday);
                    dtpngaylamviec.Value =Convert.ToDateTime(objThongtu14.NgayCongtac);
                   

                }
              
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
            
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                new Update(KcbDanhsachBenhnhan.Schema)
                    .Set(KcbDanhsachBenhnhan.Columns.TenBenhnhan).EqualTo(txthovaten.Text.Trim())
                    .Set(KcbDanhsachBenhnhan.Columns.GioiTinh).EqualTo(txtgioitinh.Text)
                    .Set(KcbDanhsachBenhnhan.Columns.Cmt).EqualTo(txtcccd.Text) 
                    .Set(KcbDanhsachBenhnhan.Columns.NamSinh).EqualTo(globalVariables.SysDate.Year - Utility.Int32Dbnull(txttuoi.Text))
                    .Set(KcbDanhsachBenhnhan.Columns.NgaySinh).EqualTo(Convert.ToDateTime(objBenhnhan.NgaySinh).AddYears(-Utility.Int32Dbnull(txttuoi.Text)))
                    .Set(KcbDanhsachBenhnhan.Columns.IdGioitinh).EqualTo(txtgioitinh.Text.Trim().ToUpper() == "NAM" ? 1 : 0)
                    .Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(objBenhnhan.IdBenhnhan).Execute(); 
                new Update(KskThongtu14.Schema)
                    .Set(KskThongtu14.Columns.HoTen).EqualTo(txthovaten.Text.Trim())
                    .Set(KskThongtu14.Columns.GioiTinh).EqualTo(txtgioitinh.Text)
                    .Set(KskThongtu14.Columns.SoCancuoc).EqualTo(txtcccd.Text)
                    .Set(KskThongtu14.Columns.Tuoi).EqualTo(Utility.sDbnull(txttuoi.Text))
                    .Where(KskThongtu14.Columns.SttRec).IsEqualTo(_sttRec).Execute();
                THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("update thông tin khám sức khỏe của {0} thành công", objBenhnhan.TenBenhnhan),action.Update, "UI");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }
    }
}
