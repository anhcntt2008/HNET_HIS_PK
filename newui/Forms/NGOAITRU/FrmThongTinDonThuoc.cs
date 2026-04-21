using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.Libs;
using NLog;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
    public partial class FrmThongTinDonThuoc : Form
    {
        public int idkhosaochep = -1;
        public int id_kham = -1;
        private long IdDonthuoc = -1;
        public DateTime ngaykedon = new DateTime();
        public DataTable DtIcd = new DataTable();
        public DataTable dt_ICD_PHU = new DataTable();
        public CallAction em_CallAction = CallAction.FromMenu;
        private string madoituong_gia = "DV";
        public Janus.Windows.GridEX.GridEX grd_ICD;
        public DataTable m_dtDanhmucthuoc = new DataTable();
        public KcbChandoanKetluan KcbChandoanKetluan = null;
        public DataTable m_dtDonthuocChitiet_View = new DataTable();
        private TDmucKho objDKho = null;
        private KcbLuotkham objLuotkham = null;
        public FrmThongTinDonThuoc(string kt_vatu)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }
        private readonly KCB_KEDONTHUOC _kedonthuoc = new KCB_KEDONTHUOC();
        public DataTable m_dtDonthuocChitiet = null;

        private void LoadThongTinChanDoan(string maBenh)
        {
            var objMaBenh = new Select().From(DmucBenh.Schema).Where(DmucBenh.Columns.MaBenh).IsEqualTo(maBenh).ExecuteSingle<DmucBenh>();
            if (objMaBenh != null)
            {
                txtChanDoan.Text = Utility.sDbnull(objMaBenh.TenBenh, "");
            }
            else
            {
                var objchandoan =
                    new Select().From(KcbChandoanKetluan.Schema)
                        .Where(KcbChandoanKetluan.Columns.MaLuotkham)
                        .IsEqualTo(objLuotkham.MaLuotkham)
                        .And(KcbChandoanKetluan.Columns.IdBenhnhan)
                        .IsEqualTo(objLuotkham.IdBenhnhan)
                        .ExecuteSingle<KcbChandoanKetluan>();
                if (objchandoan != null)
                {
                    txtChanDoan.Text = Utility.sDbnull(objchandoan.KPL6, objchandoan.Chandoan);
                }
               
            }
          
        }
        private void FrmThongTinDonThuoc_Load(object sender, EventArgs e)
        {
            // 
             objDKho =
                new Select().From(TDmucKho.Schema)
                    .Where(TDmucKho.Columns.IdKho)
                    .IsEqualTo(idkhosaochep)
                    .ExecuteSingle<TDmucKho>();
             objLuotkham =
                new Select().From(KcbLuotkham.Schema)
                    .Where(KcbLuotkham.Columns.MaLuotkham)
                    .IsEqualTo(txtPatientCode.Text.Trim())
                    .ExecuteSingle<KcbLuotkham>();
            if(!string.IsNullOrEmpty(txtMaBenhChinh.Text.Trim()))  LoadThongTinChanDoan(txtMaBenhChinh.Text);
            m_dtDonthuocChitiet = _kedonthuoc.LaythongtinchitietdonthuocDeSaoChep(Utility.Int64Dbnull(txtPres_ID.Text));
            if (m_dtDonthuocChitiet.Rows.Count > 0)
            {
                Utility.SetDataSourceForDataGridEx(grdPresDetail, m_dtDonthuocChitiet, false, true, "", "");
                grdPresDetail.CheckAllRecords();
                m_dtDonthuocChitiet_View = m_dtDonthuocChitiet.Clone();
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
        private ActionResult _temp = ActionResult.Success;
        private bool hasChanged;
        public bool isSaved;
        private readonly Logger log;
        public action em_Action = action.Insert;
        private void cmdSavePres_Click(object sender, EventArgs e)
        {
            isSaved = true;
            this.Close();
        }
        private void chkTutuc_CheckedChanged(object sender, EventArgs e)
        {
        }
    }
}
