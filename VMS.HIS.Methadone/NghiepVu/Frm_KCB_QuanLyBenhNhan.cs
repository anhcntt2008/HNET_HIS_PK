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

namespace VNS.HIS.UI.Forms.NghiepVu
{
    public partial class Frm_KCB_QuanLyBenhNhan : Form
    {
        public Frm_KCB_QuanLyBenhNhan()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            dtptungay.Value = dtpdenngay.Value = globalVariables.SysDate;
        }
        void frm__OnActionSuccess()
        {
            //UpdateGroup();
        }
        private void cmdThemMoi_Click(object sender, EventArgs e)
        {
            var frm = new Frm_KCB_ThemMoiBenhNhan();
            frm.MEnAction = action.Insert;
            frm.MDtPatient = _dtDanhsach;
            //this.myTrace.FunctionID = globalVariables.FunctionID;
            //this.myTrace.FunctionName = globalVariables.FunctionName;
            //frm.myTrace = this.myTrace;
            //frm._OnActionSuccess += frm__OnActionSuccess;
            //frm.grdList = grdList;
            frm.ShowDialog();
            if (!frm.MBlnCancel)
            {
                //UpdateGroup();
                //grdList_SelectionChanged(grdList, new EventArgs());
            }
        }
        DataTable _dtDanhsach = new DataTable();
        void LoadData()
        {
            try
            {
                _dtDanhsach =
                    SPs.MethaLaydanhsachbenhnhan(dtptungay.Value, dtpdenngay.Value, Utility.sDbnull(txtma_dtri, ""),
                        Utility.sDbnull(txttenbenhnhan.Text, ""), globalVariables.MA_KHOA_THIEN, "").GetDataSet().Tables
                        [0];
                Utility.SetDataSourceForDataGridEx(grdList,_dtDanhsach,true,true,"","");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ ex.Message);
            }
        }

        private void cmdTimkiem_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
