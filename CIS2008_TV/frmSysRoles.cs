using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNSCore
{
    public partial class frmSysRoles : Form
    {
        public bool bHasChange = false; 
        public List<int> _lstRolesId = new List<int>();
        public string strRoles = "";
        public frmSysRoles()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }
        private void frmSysRoles_Load(object sender, EventArgs e)
        {
            DataTable dtSysRoles =
               SPs.SysGetroles(globalVariables.UserName, globalVariables.IsAdmin ? 1 : 0, globalVariables.Branch_ID)
                   .GetDataSet()
                   .Tables[0]; 
            //DataRow drRow = dtSysRoles.Select(")
            Utility.SetDataSourceForDataGridEx_Basic(grdkhachhang, dtSysRoles, true, true, "PK_iID >0", "");

         
            if (!string.IsNullOrEmpty(strRoles))
            { 
                List<string> lstRoles = strRoles.Split(',').ToList();
                DataTable dt = new DataTable();
                dt.Columns.Add("role", typeof (string));
                foreach (string lstRole in lstRoles)
                {
                    if (Utility.Int32Dbnull(lstRole, -1) > 0)
                    {
                        DataRow dr = dt.NewRow();
                        dr["role"] = lstRole;
                        dt.Rows.Add(dr);
                    }
                }
                dt.AcceptChanges();



                foreach (GridEXRow gridExRow in grdkhachhang.GetDataRows())
                {
                    gridExRow.BeginEdit();
                    IEnumerable<DataRow> query = from kho in dt.AsEnumerable()
                                                 where Utility.sDbnull(kho["role"], "-1")
                                                     == Utility.sDbnull(gridExRow.Cells["iRoleID"].Value)
                                                 select kho;
                    if (query.Count() > 0)
                    {
                        gridExRow.IsChecked = true;
                    }
                    else
                    {
                        gridExRow.IsChecked = false;
                    }

                    gridExRow.EndEdit();
                }




                //foreach (string role in lstRoles)
                //{
                //    if (Utility.Int32Dbnull(role, -1) > 0)
                //    {
                //        foreach (GridEXRow row in grdkhachhang.GetDataRows())
                //        {
                //            if (Utility.Int32Dbnull(row.Cells["iRoleID"], -1) == Utility.Int32Dbnull(role, -1))
                //            {
                //                row.BeginEdit();
                //                row.IsChecked = true;
                //                row.EndEdit();
                //            }
                //        }
                //    }
                //}
            }
        }

        private void grdkhachhang_CellValueChanged(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            if (grdkhachhang.CurrentRow.IsChecked || !grdkhachhang.CurrentRow.IsChecked)
            {
                bHasChange = true;
            }
        }

        private void frmSysRoles_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (bHasChange)
            {
                foreach (GridEXRow row in grdkhachhang.GetCheckedRows() )
                {
                    int rolesId = Utility.Int32Dbnull(row.Cells["iRoleID"].Value, -1);
                    if (rolesId > 0)
                    {
                        _lstRolesId.Add(rolesId);
                    }
                }
            }
        }
    }
}
