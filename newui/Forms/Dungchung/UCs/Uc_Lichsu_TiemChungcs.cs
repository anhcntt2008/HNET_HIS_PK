using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.HIS.UI.Classess;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung.UCs
{
    public partial class Uc_Lichsu_TiemChungcs : UserControl
    {
        private KcbDanhsachBenhnhan _objBenhnhan;
        public Uc_Lichsu_TiemChungcs(KcbDanhsachBenhnhan objBenhnhan)
        {
            InitializeComponent();
            _objBenhnhan = objBenhnhan;
        }
            DataTable dt = new DataTable();
        private void Uc_Lichsu_TiemChungcs_Load(object sender, EventArgs e)
        {
            if (_objBenhnhan != null)
            {
                txtidbenhnhan.Text = Utility.sDbnull(_objBenhnhan.IdBenhnhan, -1);
                txtTEN_BN.Text = Utility.sDbnull(_objBenhnhan.TenBenhnhan, "");
                txtgioitinh.Text = Utility.sDbnull(_objBenhnhan.GioiTinh);
                dtpBOD.Value = Convert.ToDateTime(_objBenhnhan.NgaySinh);
                txtdiachi.Text = Utility.sDbnull(_objBenhnhan.DiaChi);
                dt =
                    SPs.TiemchungLaylichsutiemchung(Utility.Int32Dbnull(_objBenhnhan.IdBenhnhan, -1))
                        .GetDataSet()
                        .Tables[0];

                if (dt.Rows.Count >0) 
                {
                    Utility.SetDataSourceForDataGridEx_Basic(grdLichsuPresDetail, dt, true,true,"","");
                }
                else
                {
                    grdLichsuPresDetail.DataSource = null;
                }
            }
            
        }

        private void cmdInTTDieuTri_Click(object sender, EventArgs e)
        {
            try
            {
                KcbInphieu.INPHIEU_TIEMCHUNG(dt, "LỊCH SỬ TIÊM CHỦNG");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        } 
    }
}
