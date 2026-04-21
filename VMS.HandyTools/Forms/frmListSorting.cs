using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.GridEX;

namespace VMS.HandyTools.Forms
{
    public partial class frmListSorting : Form
    {
        private string tableName;
        //private GridColumnInfo colID;
        //private GridColumnInfo colName;
        //private GridColumnInfo colIntOrder;
        private GridColumnInfo[] colInfo;
        private GridColumnInfo[] colGroup;
        private GridColumnInfo colID;
        private GridColumnInfo colIntOrder;
        private string sQuery;
        private DataTable dtList;
        private bool bIdIsString = false;
        //private GridEXRow[] arrGridExRows;

        public frmListSorting(string TableName, GridColumnInfo[] ColumnInfo, GridColumnInfo[] ColumnGroup, string StrQuery, bool IdIsString)
        {
            InitializeComponent();
            tableName = TableName;
            //colID = ColumnID;
            //colName = ColumnName;
            //colIntOrder = ColumnIntOrder;
            colInfo = ColumnInfo;
            colGroup = ColumnGroup;
            sQuery = StrQuery;
            bIdIsString = IdIsString;
        }

        private void frmListSorting_Load(object sender, EventArgs e)
        {
            try
            {
                dtList = SqlUtility.GetDataSet(sQuery).Tables[0];
                //AddGrixExColumn(colID,true);
                //AddGrixExColumn(colName,true);
                //AddGrixExColumn(colIntOrder,true);
                foreach (GridColumnInfo info in colInfo)
                {
                    AddGrixExColumn(info, true,false);
                }
                List<string> lSort= new List<string>();
                foreach (GridColumnInfo info in colGroup)
                {
                    AddGrixExColumn(info,false,true);
                    lSort.Add(info.SqlName);
                }

                dtList.Columns.Add("colSelected", typeof(int));
                dtList.Columns.Add("colGroupListName", typeof (string));
                foreach (DataRow dr in dtList.Rows)
                {
                    dr["colGroupListName"] = GetListTypeName(dr);
                }
                AddGrixExColumn(new GridColumnInfo("colGroupListName","HIDE"),false,false);
                AddGrixExColumn(new GridColumnInfo("colSelected", "HIDE"), false, false);

                colID = colInfo[0];
                colIntOrder = colInfo[2];
                //dtList.DefaultView.Sort = colIntOrder.SqlName;
                //dtList.AcceptChanges();
                //dtList = dtList.DefaultView.ToTable();
                grdList.DataSource = dtList;
                //arrGridExRows = (from row in grdList.GetRows() where row.RowType == RowType.Record select row).ToArray();
            }
            catch (Exception ex)
            {
                Utility.ShowErrorMsg(ex);
            }
        }

        private void AddGrixExColumn(GridColumnInfo column, bool bVisible, bool bGroup)
        {
            GridEXColumn col= new GridEXColumn();
            col.Key = column.SqlName;
            col.BoundMode = ColumnBoundMode.Bound;
            col.DataMember = column.SqlName;
            col.Caption = string.IsNullOrEmpty(column.DisplayName) ? column.SqlName : column.DisplayName;
            col.Visible = bVisible;
            col.Width = column.Width;
            grdList.RootTable.Columns.Add(col);
            if (bGroup)
            {
                GridEXGroup gridExGroup = new GridEXGroup();
                gridExGroup.Column = col;
                gridExGroup.GroupPrefix = "";
                grdList.RootTable.Groups.Add(gridExGroup);
            }
        }

        private void frmListSorting_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Control)
                {
                    
                }
                else
                {
                    switch (e.KeyCode)
                    {
                        case Keys.Escape : Close(); break;
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowErrorMsg(ex);
            }
        }

        private void btnSortAll_Click(object sender, EventArgs e)
        {
            try
            {
                if ( dtList.Rows.Count <= 0) return;
                grdList.MoveFirst();
                int vIdx = 0;
                GridEXRow[] arrGridExRows = grdList.GetDataRows();
                string sType = Utility.sDbnull(arrGridExRows[0].Cells["colGroupListName"].Value);
                for (int i = 0; i < dtList.Rows.Count; i++)
                {
                    if (sType != Utility.sDbnull(arrGridExRows[i].Cells["colGroupListName"].Value))
                    {
                        vIdx = 0;
                        sType = Utility.sDbnull(arrGridExRows[i].Cells["colGroupListName"].Value);
                    }
                    vIdx++;
                    arrGridExRows[i].BeginEdit();
                    arrGridExRows[i].Cells[colIntOrder.SqlName].Value = vIdx;
                    arrGridExRows[i].EndEdit();
                    
                }
                grdList.UpdateData();
                dtList.AcceptChanges();
                //for (int i = 0; i < dtList.Rows.Count; i++)
                //{
                //    if (sType != GetListTypeName(dtList.Rows[vIdx]))
                //    {
                //        vIdx = 0;
                //        sType = GetListTypeName(dtList.Rows[vIdx]);
                //    }
                //    vIdx++;
                //    //arrGridExRows[i].BeginEdit();
                //    //arrGridExRows[i].Cells[colIntOrder.SqlName].Value = vIdx;
                //    //arrGridExRows[i].EndEdit();
                //    dtList.Rows[i][colIntOrder.SqlName] = vIdx;

                //}
                ////grdList.UpdateData();
                //dtList.AcceptChanges();
            }
            catch (Exception ex)
            {
                Utility.ShowErrorMsg(ex);
            }
        }

        private string GetListTypeName(DataRow dr)
        {
            List<string> lName = new List<string>();
            foreach (GridColumnInfo info in colGroup)
            {
                lName.Add(Utility.sDbnull(dr[info.SqlName]));
            }
            return string.Join("|", lName.ToArray());
        }

        private string GetListTypeName(GridEXRow row)
        {
            List<string> lName = new List<string>();
            foreach (GridColumnInfo info in colGroup)
            {
                lName.Add(Utility.sDbnull(row.Cells[info.SqlName].Value));
            }
            return string.Join("|", lName.ToArray());
        }

        private void btnSortGroupPosition_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CheckSelection())
                {
                    Utility.ShowStopMsg("Lựa chọn không hợp lệ\r\nNhiều nhóm hoặc không phải bản ghi");
                    return;
                }
                ////GridEXSortKey sortKey = new GridEXSortKey();
                //grdList.RootTable.SortKeys.Clear();    
                //GridEXRow[] arrRow = (from row in grdList.GetDataRows() where Utility.sDbnull(row.Cells["colGroupListName"].Value) == Utility.sDbnull(grdList.GetValue("colGroupListName"))select row).ToArray();
                //int vSelectedCount = grdList.SelectedItems.Count;
                ////GridEXSelectedItemCollection items = grdList.SelectedItems;
                //int vIdx = 0;
                //for (int i = 0; i < arrRow.Count(); i++)
                //    if (arrRow[i].Selected)
                //    {
                //        vIdx++;
                //        arrRow[i].BeginEdit();
                //        arrRow[i].Cells[colIntOrder.SqlName].Value = vIdx;
                //        arrRow[i].EndEdit();
                //    }
                //for (int i = 0; i < arrRow.Count(); i++)
                //    if (!arrRow[i].Selected)
                //    {
                //        if (vIdx + 1 < nmrPosition.Value | vIdx >= vSelectedCount + nmrPosition.Value) vIdx++;
                //        else vIdx = nmrPosition.Value + vSelectedCount;
                //        arrRow[i].BeginEdit();
                //        arrRow[i].Cells[colIntOrder.SqlName].Value = vIdx;
                //        arrRow[i].EndEdit();
                //    }
                //grdList.RootTable.SortKeys.Add(colIntOrder.SqlName);
                //grdList = new GridEX();
                ////grdList.UpdateData();
                ////dtList.AcceptChanges();
                GridEXSelectedItemCollection items = grdList.SelectedItems;
                foreach (GridEXSelectedItem item in items)
                {
                    item.GetRow().BeginEdit();
                    item.GetRow().Cells["colSelected"].Value = 1;
                    item.GetRow().EndEdit();
                }
                grdList.UpdateData();
                dtList.DefaultView.Sort = "";
                DataRow[] dtRow = (from dr in dtList.AsEnumerable()
                    where
                        Utility.sDbnull(dr.Field<object>("colGroupListName")) ==
                        Utility.sDbnull(grdList.GetValue("colGroupListName"))
                    select dr).ToArray();
                int vSelectedCount = grdList.SelectedItems.Count;
                //GridEXSelectedItemCollection items = grdList.SelectedItems;
                int vIdx = 0;
                for (int i = 0; i < dtRow.Count(); i++)
                    if (Utility.Int32Dbnull(dtRow[i]["colSelected"]) > 0)
                    {
                        dtRow[i][colIntOrder.SqlName] = vIdx + nmrPosition.Value;
                        vIdx++;
                    }
                vIdx = 1;
                for (int i = 0; i < dtRow.Count(); i++)
                    if (Utility.Int32Dbnull(dtRow[i]["colSelected"]) <= 0)
                    {
                        dtRow[i][colIntOrder.SqlName] = vIdx;
                        if (vIdx + 1 < nmrPosition.Value | vIdx >= vSelectedCount + nmrPosition.Value) vIdx++;
                        else vIdx = nmrPosition.Value + vSelectedCount;
                        
                    }
                dtList.DefaultView.Sort = colIntOrder.SqlName;
                dtList.AcceptChanges();
                dtList = dtList.DefaultView.ToTable();
                dtList.DefaultView.Sort = "";
                //DataTable dt = dtList.Clone();
                //dtList.DefaultView.Sort = "";
                //foreach (DataRow dr in dtList.Rows)
                //{
                //    dt.ImportRow(dr);
                //}
                //dtList.DefaultView.Sort = "";
                //dtList.Clear();
                //dtList = dt.Copy();
                grdList.DataSource = dtList;
                foreach (GridEXRow row in grdList.GetDataRows())
                {
                    if (Utility.Int32Dbnull(row.Cells["colSelected"].Value) == 1)
                    {
                        row.BeginEdit();
                        row.Cells["colSelected"].Value = 0;
                        row.EndEdit();
                    }
                }
                grdList.UpdateData();
                dtList.AcceptChanges();
                grdList.MoveFirst();
            }
            catch (Exception ex)
            {
                Utility.ShowErrorMsg(ex);
            }
        }

        private bool CheckSelection()
        {
            GridEXSelectedItemCollection items = grdList.SelectedItems;
            if (items.Count <= 0) return false;
            string sType = Utility.sDbnull(items[0].GetRow().Cells["colGroupListName"].Value);
            foreach (GridEXSelectedItem item in items)
            {
                if (item.RowType != RowType.Record) return false;
                if (sType != Utility.sDbnull(item.GetRow().Cells["colGroupListName"].Value)) return false;
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (GridEXRow row in grdList.GetDataRows())
                {
                    SqlUtility.ExecuteQuery(string.Format("update {0} set {1} = {2} where {3} = {4}", tableName,
                        colIntOrder.SqlName, Utility.Int32Dbnull(row.Cells[colIntOrder.SqlName].Value),colID.SqlName,
                        bIdIsString ? SqlUtility.SetValueText(Utility.sDbnull(row.Cells[colID.SqlName].Value))
                            : row.Cells[colID.SqlName].Value));
                }
                Utility.ShowMsg("Cập nhập thành công !");
            }
            catch (Exception ex)
            {
                Utility.ShowErrorMsg(ex);
            }
        }
    }
}
