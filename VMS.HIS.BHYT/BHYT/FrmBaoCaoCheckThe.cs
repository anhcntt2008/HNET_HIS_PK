using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.BHYT.BHYT
{
    public partial class FrmBaoCaoCheckThe : Form
    {
        public FrmBaoCaoCheckThe()
        {
            InitializeComponent(); 
            Utility.SetVisualStyle(this);
            dtFromDate.Value = dtToDate.Value = globalVariables.SysDate;
        }
        DataTable dttong = new DataTable( );
        private void cmdExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {

                saveFileDialog1.Filter = "Excel File(*.xls)|*.xls";
                saveFileDialog1.FileName = string.Format("{0}.xls", "baocao_ketqua_checkthe");
                //saveFileDialog1.ShowDialog();
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string sPath = saveFileDialog1.FileName;
                    FileStream fs = new FileStream(sPath, FileMode.Create);
                    fs.CanWrite.CompareTo(true);
                    fs.CanRead.CompareTo(true);
                    gridEXExporter1.Export(fs);
                    fs.Dispose();
                }
                saveFileDialog1.Dispose();
                saveFileDialog1.Reset();

            }
            catch (Exception exception)
            {

            }
        }

        private void cmdInPhieuXN_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtthongtin = new DataTable();
                if (!dtthongtin.Columns.Contains("stt"))
                    dtthongtin.Columns.Add("stt", typeof(int));
                if (!dtthongtin.Columns.Contains("ho_ten"))
                    dtthongtin.Columns.Add("ho_ten", typeof(string));

                if (!dtthongtin.Columns.Contains("ma_the"))
                    dtthongtin.Columns.Add("ma_the", typeof(string));
                if (!dtthongtin.Columns.Contains("can_cuoc"))
                    dtthongtin.Columns.Add("can_cuoc", typeof(string)); 

                if (!dtthongtin.Columns.Contains("nam_sinh"))
                    dtthongtin.Columns.Add("nam_sinh", typeof(string));
                if (!dtthongtin.Columns.Contains("loai"))
                    dtthongtin.Columns.Add("loai", typeof(string));

                if (!dtthongtin.Columns.Contains("ketqua"))
                    dtthongtin.Columns.Add("ketqua", typeof(string)); 

                if (!dtthongtin.Columns.Contains("ngay_kham"))
                    dtthongtin.Columns.Add("ngay_kham", typeof(string));


                DataTable dt = SPs.BhytChecktheKetqua(dtFromDate.Value, dtToDate.Value).GetDataSet().Tables[0];
                if (dt.Rows.Count > 0)
                {
                    int i = 0;
                    foreach (DataRow row in dt.AsEnumerable())
                    {
                        string _thongtin = Utility.sDbnull(row["thong_tin"], "");
                        if (_thongtin != "")
                        {
                            i = i + 1;
                            string[] thongtin = _thongtin.Split('|');
                            DataRow dr = dtthongtin.NewRow();
                            dr["stt"] = i;
                            dr["ketqua"] = thongtin[0];
                            if (thongtin[4] == "BHYT")
                            {
                                if (thongtin[1].Length == 15)
                                {
                                    dr["ma_the"] = thongtin[1].Substring(5, 10);
                                }
                                else
                                {
                                    dr["ma_the"] = thongtin[1];
                                }
                            }
                            else
                            {
                                dr["can_cuoc"] = thongtin[1];
                            }
                            dr["ho_ten"] = thongtin[2];
                            dr["nam_sinh"] = thongtin[3];
                            dr["loai"] = thongtin[4];
                            dr["ngay_kham"] = row["ngay_check"];
                            dtthongtin.Rows.Add(dr);
                        }
                    } 
                    dtthongtin.AcceptChanges();
                }
                Utility.SetDataSourceForDataGridEx(grdChitiet, dtthongtin, true, true, "", "");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {

        }
    }
}
