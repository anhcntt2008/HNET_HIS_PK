using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VMS.HandyTools.Forms
{
    public partial class frmTest : Form
    {
        public frmTest()
        {
            InitializeComponent();
        }

        private void frmTest_Load(object sender, EventArgs e)
        {
            Form o = new frmListSorting("L_ServiceListV2", new GridColumnInfo[] { new GridColumnInfo("Service_ID","ID"), new GridColumnInfo("VnService_Name","Tên DV",300),new GridColumnInfo("Service_Sequence","STT",80)}
                ,new GridColumnInfo[] {new GridColumnInfo("ServiceType_Name","Loại DV")},
                "select *,(select top 1 ServiceType_Name from L_ServiceTypeList lstl where lsl.ServiceType_ID = lstl.ServiceType_ID) ServiceType_Name from L_ServiceListV2 lsl where lsl.ServiceType_ID = 1 or lsl.ServiceType_ID = 8 order by Service_Sequence",true);
            o.ShowDialog();
        }

        private void frmTest_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                 Close();
        }
    }
}
