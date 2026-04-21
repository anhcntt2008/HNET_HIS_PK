using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using AggregateFunction = Janus.Windows.GridEX.AggregateFunction;

namespace VMS.HIS.BHYT
{
    public partial class frmViewDetail_130 : Form
    {
        private string PatientCode = "";
        public frmViewDetail_130(string maLk)
        {
            InitializeComponent();
            PatientCode = maLk;
            if (!Utility.Coquyen("QUYEN_SUA_XML"))
            {
                grdList.AllowEdit =
              gridThuoc.AllowEdit =
                  gridDVKT.AllowEdit = grdKetqua.AllowEdit = grdhoichan.AllowEdit = InheritableBoolean.False; 
            }
          
        }
        private void SetPropertiesCol(DataTable dt, GridEX gridEx, string colName, string colCaption)
        {
            if (!dt.Columns.Contains(colName))
                return;
            gridEx.RootTable.Columns[colName].Caption = colCaption;
            gridEx.RootTable.Columns[colName].AutoSizeMode = ColumnAutoSizeMode.AllCellsAndHeader;
            gridEx.RootTable.Columns[colName].FilterRowComparison = ConditionOperator.Contains;
            gridEx.RootTable.Columns[colName].AggregateFunction = AggregateFunction.None;
        }
        DataSet _dtXml = new DataSet();

        private void SetDataSourceGridEx(DataTable dt , GridEX gridEx)
        {
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                GridEXColumn grdCol = new GridEXColumn(dt.Columns[i].ColumnName);
                gridEx.RootTable.Columns.Add(grdCol);
            }
            gridEx.DataSource = dt;
            gridEx.AutoSizeColumns();
        }

        private void frmViewDetail_130_Load(object sender, EventArgs e)
        {
            
            _dtXml = SPs.SpXmlThongTuBHYT130GetData(Utility.sDbnull(PatientCode)).GetDataSet();
            if (_dtXml.Tables[0].Rows.Count > 0)
            {
                SetDataSourceGridEx(_dtXml.Tables[0], grdList);
            }
            if (_dtXml.Tables[1].Rows.Count > 0)
            {
                SetDataSourceGridEx(_dtXml.Tables[1], gridThuoc);
            }
            if (_dtXml.Tables[2].Rows.Count > 0)
            {
                SetDataSourceGridEx(_dtXml.Tables[2], gridDVKT);
            }
            if (_dtXml.Tables.Contains("Table3") &&  _dtXml.Tables[3] != null && _dtXml.Tables[3].Rows.Count > 0)
            {
                SetDataSourceGridEx(_dtXml.Tables[3], grdKetqua);
            }
            if (_dtXml.Tables.Contains("Table4") &&  _dtXml.Tables[4] != null && _dtXml.Tables[4].Rows.Count > 0)
            {
                SetDataSourceGridEx(_dtXml.Tables[4], grdhoichan);
            }
            if (_dtXml.Tables.Contains("Table5") && _dtXml.Tables[5] != null && _dtXml.Tables[5].Rows.Count > 0)
            {
                SetDataSourceGridEx(_dtXml.Tables[5], grdHivAids);
            }
            if (_dtXml.Tables.Contains("Table10") && _dtXml.Tables[10] != null && _dtXml.Tables[10].Rows.Count > 0)
            {
                SetDataSourceGridEx(_dtXml.Tables[10], grdnghiom);
            }
            if (_dtXml.Tables.Contains("Table12") && _dtXml.Tables[12] != null && _dtXml.Tables[12].Rows.Count > 0)
            {
                SetDataSourceGridEx(_dtXml.Tables[12], grdCheckin);
            }
        }

        private void grdList_CellUpdated(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            try
            {
                if (grdList.CurrentRow == null) return;
                if (Utility.sDbnull(grdList.GetValue("MA_LK"), "") != "")
                {
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void gridThuoc_CellUpdated(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            try
            {
                if (Utility.sDbnull(gridThuoc.GetValue("ID"), "") != "")
                {
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void gridDVKT_CellUpdated(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {

            try
            {
                if (Utility.sDbnull(gridDVKT.GetValue("ID"), "") != "")
                {
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void grdKetqua_CellUpdated(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            try
            {
                if (Utility.sDbnull(grdKetqua.GetValue("ID"), "") != "")
                {
                   
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void grdhoichan_CellUpdated(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            try
            {
                if (Utility.sDbnull(grdhoichan.GetValue("ID"), "") != "")
                {
                   
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
    }
}
