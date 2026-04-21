using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.Libs;
using VNS.HIS.DAL;
using VNS.Properties;

namespace newLib
{
    public partial class Frm_Language_Control : Form
    {
        private Control _control;
        public string dll = "";
        public string form = "";
        public Frm_Language_Control (Control control)
        {
            InitializeComponent();
            _control = control;
        }
        public Frm_Language_Control()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }
        DataTable dt = new DataTable();
        private void LoadControlInForm()
        {
            string type = "Japan"; // PropertyLib._AppProperties.Language.ToString().Trim();
            dt = SPs.SysGetAllLanguage(dll, form, "", "", -1, type).GetDataSet().Tables[0];
        }
        private void LoadControlParent(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if(ctrl.Name == "" ) return;
                Control ctrl1 = ctrl;
                if (ctrl1.Visible == true)
                {
                    var results = from DataRow myRow in dt.Rows
                                  where myRow["ctl_dll"].Equals(dll)
                                        && myRow["ctl_form"].Equals(form)
                                        && myRow["ctl_name"].Equals(ctrl1.Name)
                                        && myRow["ctl_type"].Equals(ctrl1.GetType().ToString())
                                  select myRow;
                    if (!results.Any())
                    {
                        DataRow drRow = dt.NewRow();
                        drRow["id"] = -1;
                        drRow["ctl_dll"] = dll;
                        drRow["ctl_form"] = form;
                        drRow["parent"] = "";
                        drRow["ctl_name"] = ctrl.Name;
                        drRow["ctl_type"] = ctrl.GetType().ToString();
                        drRow["ctl_vietnam"] = ctrl.Text;
                        drRow["ctl_english"] = "";
                        drRow["ctl_japan"] = "";
                        drRow["ctl_other"] = "";
                        if (ctrl1 is GridEX)
                        {
                            var gridEx = (GridEX)ctrl;
                            foreach (GridEXColumn doiTuongForm in gridEx.RootTable.Columns)
                            {
                                Control ctrl2 = ctrl;
                                GridEXColumn tuongForm = doiTuongForm;
                                if (tuongForm.Visible)
                                {
                                    IEnumerable<DataRow> results2 = from DataRow myRow in dt.Rows
                                                                    where myRow["ctl_dll"].Equals(dll)
                                                                          && myRow["ctl_form"].Equals(form)
                                                                          && myRow["ctl_name"].Equals(tuongForm.Key)
                                                                          && myRow["ctl_type"].Equals(tuongForm.GetType().ToString())
                                                                          && myRow["parent"].Equals(ctrl2.Name)
                                                                    select myRow;
                                    if (!results2.Any())
                                    {
                                        drRow = dt.NewRow();
                                        drRow["id"] = -1;
                                        drRow["ctl_dll"] = dll;
                                        drRow["ctl_form"] = form;
                                        drRow["parent"] = ctrl.Name;
                                        drRow["ctl_name"] = tuongForm.Key;
                                        drRow["ctl_type"] = tuongForm.GetType().ToString();
                                        drRow["ctl_vietnam"] = tuongForm.Caption;
                                        drRow["ctl_english"] = "";
                                        drRow["ctl_japan"] = "";
                                        drRow["ctl_other"] = "";
                                        drRow["hasChild"] = 1;
                                        dt.Rows.Add(drRow);
                                    }
                                }

                            }
                        }
                        else if (ctrl1 is ToolStrip)
                        {
                            var toolStrip = (ToolStrip)ctrl;
                            foreach (ToolStripButton doiTuongForm in toolStrip.Items)
                            {
                                Control ctrl2 = ctrl;
                                ToolStripButton tuongForm = doiTuongForm;
                                if (tuongForm.Visible)
                                {
                                    IEnumerable<DataRow> results2 = from DataRow myRow in dt.Rows
                                                                    where myRow["ctl_dll"].Equals(dll)
                                                                          && myRow["ctl_form"].Equals(form)
                                                                          && myRow["ctl_name"].Equals(tuongForm.Name)
                                                                          && myRow["ctl_type"].Equals(tuongForm.GetType().ToString())
                                                                          && myRow["parent"].Equals(ctrl2.Name)
                                                                    select myRow;
                                    if (!results2.Any())
                                    {
                                        drRow = dt.NewRow();
                                        drRow["id"] = -1;
                                        drRow["ctl_dll"] = dll;
                                        drRow["ctl_form"] = form;
                                        drRow["parent"] = ctrl.Name;
                                        drRow["ctl_name"] = tuongForm.Name;
                                        drRow["ctl_type"] = tuongForm.GetType().ToString();
                                        drRow["ctl_vietnam"] = tuongForm.Text;
                                        drRow["ctl_english"] = "";
                                        drRow["ctl_japan"] = "";
                                        drRow["ctl_other"] = "";
                                        drRow["hasChild"] = 1;
                                        dt.Rows.Add(drRow);
                                    }
                                }

                            }
                        }
                        else
                        {
                              drRow["hasChild"] = 0;
                                dt.Rows.Add(drRow);
                        }
                    }
                    LoadControlParent(ctrl1);
                }
               
            }
        }
        private void LoadControl()
        {
            LoadControlInForm();
            LoadControlParent(_control);
            grdList.DataSource = dt;
        }
        private void grdList_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (Utility.isValidGrid(grdList))
                {
                    int id = Utility.Int32Dbnull(grdList.CurrentRow.Cells["ID"].Value, -1);
                    if (id > 0)
                    {
                        SysLanguage objLanguage = SysLanguage.FetchByID(id);
                        if (objLanguage != null)
                        {
                            txtControlName.Text = objLanguage.CtlName;
                            txtEnglish.Text = objLanguage.CtlEnglish;
                            txtJapan.Text = objLanguage.CtlJapan;
                            txtvietnam.Text = objLanguage.CtlVietnam;
                            txtother.Text = objLanguage.CtlOther;
                        }
                    }
                    else
                    {
                        txtControlName.Text = Utility.sDbnull(grdList.CurrentRow.Cells["ctl_name"].Value, "");
                        txtEnglish.Text = Utility.sDbnull(grdList.CurrentRow.Cells["ctl_english"].Value, "");
                        txtJapan.Text = Utility.sDbnull(grdList.CurrentRow.Cells["ctl_japan"].Value, "");
                        txtvietnam.Text = Utility.sDbnull(grdList.CurrentRow.Cells["ctl_vietnam"].Value, "");
                        txtother.Text = Utility.sDbnull(grdList.CurrentRow.Cells["ctl_other"].Value, "");
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void Frm_Language_Control_Load(object sender, EventArgs e)
        {
            try
            {
                LoadControl();
                foreach (GridEXRow row in grdList.GetDataRows())
                {
                    SqlQuery sqlQuery = new Select().From(SysLanguage.Schema)
                        .Where(SysLanguage.Columns.CtlDll).IsEqualTo(Utility.sDbnull(row.Cells[SysLanguage.Columns.CtlDll].Value, ""))
                        .And(SysLanguage.Columns.CtlForm).IsEqualTo(Utility.sDbnull(row.Cells[SysLanguage.Columns.CtlForm].Value, ""))
                        .And(SysLanguage.Columns.CtlName).IsEqualTo(Utility.sDbnull(row.Cells[SysLanguage.Columns.CtlName].Value, ""))
                        .And(SysLanguage.Columns.CtlType).IsEqualTo(Utility.sDbnull(row.Cells[SysLanguage.Columns.CtlType].Value, ""))
                        .And(SysLanguage.Columns.HasChild).IsEqualTo(Utility.ByteDbnull(row.Cells[SysLanguage.Columns.HasChild].Value, 0))
                        .And(SysLanguage.Columns.Parent).IsEqualTo(Utility.sDbnull(row.Cells[SysLanguage.Columns.Parent].Value, ""));

                    if (sqlQuery.GetRecordCount() <= 0)
                    {
                        SysLanguage obj = new SysLanguage();
                        obj.Id = Utility.Int32Dbnull(row.Cells[SysLanguage.Columns.Id].Value, -1);
                        obj.CtlDll = Utility.sDbnull(row.Cells[SysLanguage.Columns.CtlDll].Value, "");
                        obj.CtlForm = Utility.sDbnull(row.Cells[SysLanguage.Columns.CtlForm].Value, "");
                        obj.CtlName = Utility.sDbnull(row.Cells[SysLanguage.Columns.CtlName].Value, "");
                        obj.CtlType = Utility.sDbnull(row.Cells[SysLanguage.Columns.CtlType].Value, "");
                        obj.CtlVietnam = Utility.sDbnull(row.Cells[SysLanguage.Columns.CtlVietnam].Value, "");
                        obj.CtlJapan = Utility.sDbnull(row.Cells[SysLanguage.Columns.CtlJapan].Value, "");
                        obj.CtlEnglish = Utility.sDbnull(row.Cells[SysLanguage.Columns.CtlEnglish].Value, "");
                        obj.CtlOther = Utility.sDbnull(row.Cells[SysLanguage.Columns.CtlOther].Value, "");
                        obj.HasChild = Utility.ByteDbnull(row.Cells[SysLanguage.Columns.HasChild].Value, 0);
                        obj.Parent = Utility.sDbnull(row.Cells[SysLanguage.Columns.Parent].Value, "");
                        obj.IsNew = true;
                        obj.Save();
                        row.BeginEdit();
                        row.Cells[SysLanguage.Columns.Id].Value = obj.Id;
                        row.EndEdit();
                    }
                    else
                    {
                        SysLanguage objLanguage = sqlQuery.ExecuteSingle<SysLanguage>();
                        if (objLanguage != null)
                        {
                            row.BeginEdit();
                            row.Cells[SysLanguage.Columns.Id].Value = objLanguage.Id;
                            row.Cells[SysLanguage.Columns.CtlEnglish].Value = objLanguage.CtlEnglish;
                            row.Cells[SysLanguage.Columns.CtlJapan].Value = objLanguage.CtlJapan;
                            row.Cells[SysLanguage.Columns.CtlVietnam].Value = objLanguage.CtlVietnam;
                            row.Cells[SysLanguage.Columns.CtlOther].Value = objLanguage.CtlOther;
                            row.EndEdit();
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
           
        }

        private void grdList_UpdatingCell(object sender, UpdatingCellEventArgs e)
        {
            try
            {
                if (e.Column.Key.ToUpper() == SysLanguage.Columns.CtlVietnam.ToUpper())
                {
                    string noidung = Utility.sDbnull(e.Value);
                    int id = Utility.Int32Dbnull(grdList.CurrentRow.Cells[SysLanguage.Columns.Id].Value);
                    new Update(SysLanguage.Schema)
                          .Set(SysLanguage.Columns.CtlVietnam).EqualTo(noidung)
                          .Where(SysLanguage.Columns.Id).IsEqualTo(id)
                          .Execute();
                }
                if (e.Column.Key.ToUpper() == SysLanguage.Columns.CtlEnglish.ToUpper())
                {
                    string noidung = Utility.sDbnull(e.Value);
                    int id = Utility.Int32Dbnull(grdList.CurrentRow.Cells[SysLanguage.Columns.Id].Value);
                    new Update(SysLanguage.Schema)
                          .Set(SysLanguage.Columns.CtlEnglish).EqualTo(noidung)
                          .Where(SysLanguage.Columns.Id).IsEqualTo(id)
                          .Execute();
                }
                if (e.Column.Key.ToUpper() == SysLanguage.Columns.CtlJapan.ToUpper())
                {
                    string noidung = Utility.sDbnull(e.Value);
                    int id = Utility.Int32Dbnull(grdList.CurrentRow.Cells[SysLanguage.Columns.Id].Value);
                    new Update(SysLanguage.Schema)
                          .Set(SysLanguage.Columns.CtlJapan).EqualTo(noidung)
                          .Where(SysLanguage.Columns.Id).IsEqualTo(id)
                          .Execute();
                }
                if (e.Column.Key.ToUpper() == SysLanguage.Columns.CtlOther.ToUpper())
                {
                    string noidung = Utility.sDbnull(e.Value);
                    int id = Utility.Int32Dbnull(grdList.CurrentRow.Cells[SysLanguage.Columns.Id].Value);
                    new Update(SysLanguage.Schema)
                          .Set(SysLanguage.Columns.CtlJapan).EqualTo(noidung)
                          .Where(SysLanguage.Columns.Id).IsEqualTo(id)
                          .Execute();
                }

            }
            catch (Exception ex)
            {
                  Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {

        }
    }
}
