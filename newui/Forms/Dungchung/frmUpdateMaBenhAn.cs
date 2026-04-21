using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;
using SubSonic;

namespace VNS.HIS.UI.Forms.Dungchung
{
    public partial class frmUpdateMaBenhAn : Form
    {
        public frmUpdateMaBenhAn()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.sDbnull(txtbenhan.MyCode, "") == "" || Utility.sDbnull(txtbenhan.MyCode, "") == "-1")
                {
                    Utility.ShowMsg("Bạn phải chọn loại bệnh án");
                    txtbenhan.Focus();
                    return;
                }
                SqlQuery sqlkt =
                    new Select().From(KcbBenhAn.Schema)
                        .Where(KcbBenhAn.Columns.SoBenhAn)
                        .IsEqualTo(txtmabenhanmoi.Text)
                        .And(KcbBenhAn.Columns.LoaiBa)
                        .IsEqualTo(Utility.sDbnull(txtbenhan.MyCode));
                if(sqlkt.GetRecordCount()>0)
                {
                    Utility.ShowMsg("Mã bệnh án này đang được sử dụng cho bệnh nhân khác! Bạn cần check lại mã bệnh án khác");
                    txtmabenhanmoi.Focus();
                    return;
                }
                var sp = SPs.SpUpdateMaBenhAn(Utility.sDbnull(txtmalankham.Text), Utility.sDbnull(txtmabenhanmoi.Text));
                sp.Execute();
                THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Update thành công bệnh án {0} với số bệnh án là {1} của người bệnh {2}",
                    txtbenhan.Text, txtmabenhanmoi.Text, txtmalankham.Text));
                Utility.ShowMsg("Bạn update số bệnh án thành công!");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ ex.Message);
            }
           
        }


        private void cmdThoat_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }
        DataTable m_dtBenhAn = new DataTable();
        private void frmUpdateMaBenhAn_Load(object sender, EventArgs e)
        {
            try
            {
                m_dtBenhAn = globalVariables.gv_danhmucbenhan;
                txtbenhan.Init(m_dtBenhAn, new List<string>() { DmucBenhan.Columns.NhomBa, DmucBenhan.Columns.MaBenhan, DmucBenhan.Columns.TenBenhan });
                txtbenhan.SetId(-1);
                if (Utility.Int64Dbnull(txtidbenhnhancu.Text) > 0)
                {
                    KcbDanhsachBenhnhan objBenhNhan =
                        new Select().From(KcbDanhsachBenhnhan.Schema)
                            .Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan)
                            .IsEqualTo(Utility.Int64Dbnull(txtidbenhnhancu.Text))
                            .ExecuteSingle<KcbDanhsachBenhnhan>();
                    if (objBenhNhan != null)
                    {
                        txttenbenhnhancu.Text = Utility.sDbnull(objBenhNhan.TenBenhnhan);
                        txtnamsinhcu.Text = Utility.sDbnull(objBenhNhan.NamSinh);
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
