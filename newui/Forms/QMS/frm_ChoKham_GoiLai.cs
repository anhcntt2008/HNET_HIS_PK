using System;
using System.Data;
using System.Windows.Forms;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.UI.QMS
{
    public partial class frm_ChoKham_GoiLai : Form
    {
        private DataTable _mDtData=new DataTable();
        public delegate void OnActiveQMS();
        public event OnActiveQMS OnActiveQms;
        public HISQMSProperties HisqmsProperties; 
        private  KCB_QMS _kcbQms = new KCB_QMS();
        public frm_ChoKham_GoiLai()
        {
            InitializeComponent();
            cmdReset.Click+=cmdReset_Click;
            grdListGoiLaiSoKham.ColumnHeaderClick += grdListGoiLaiSoKham_ColumnHeaderClick;
            grdListGoiLaiSoKham.RowCheckStateChanged += grdListGoiLaiSoKham_RowCheckStateChanged;
          
        }

        void grdListGoiLaiSoKham_RowCheckStateChanged(object sender, Janus.Windows.GridEX.RowCheckStateChangeEventArgs e)
        {
            ModifyCommands();
        }

        void grdListGoiLaiSoKham_ColumnHeaderClick(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            ModifyCommands();
        }
        private void ModifyCommands()
        {
            cmdReset.Enabled = grdListGoiLaiSoKham.GetCheckedRows().Length>0;
        }
        private void cmdReset_Click(object sender, EventArgs e)
        {
            try
            {
                if (grdListGoiLaiSoKham.GetCheckedRows().Length <= 0 && Utility.isValidGrid(grdListGoiLaiSoKham))
                {
                    grdListGoiLaiSoKham.CurrentRow.BeginEdit();
                    grdListGoiLaiSoKham.CurrentRow.IsChecked = true;
                    grdListGoiLaiSoKham.CurrentRow.EndEdit();
                }
                foreach (Janus.Windows.GridEX.GridEXRow gridExRow in grdListGoiLaiSoKham.GetCheckedRows())
                {
                    string mess = "";
                    int id = Utility.Int32Dbnull(gridExRow.Cells[KcbQmsChokham.Columns.IdKham].Value);
                    _kcbQms.QmsUpdateChoKham(Utility.Int32Dbnull(id),1,0);
                    DataRow[] arrdr = _mDtData.Select(KcbQmsChokham.Columns.IdKham + "=" + id);
                    if (arrdr.Length > 0)
                    {
                        arrdr[0][KcbQmsChokham.Columns.TrangThai] = 0;
                    }
                }
                if (OnActiveQms != null) OnActiveQms();
                _mDtData.AcceptChanges();
                ModifyCommands();
                Close();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void frm_ChoKham_GoiLai_Load(object sender, EventArgs e)
        {
            GetData();
            ModifyCommands();
        }

        private void GetData()
        {
            _mDtData = _kcbQms.QmsChokhamDanhSachGoiLai(HisqmsProperties.MaPhongKham, HisqmsProperties.maKhoa);
            Utility.SetDataSourceForDataGridEx(grdListGoiLaiSoKham, _mDtData, true, true, "", "");
        }
    }
}
