using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using C1.C1Excel;
using Janus.Windows.GridEX;
using SubSonic;
using VMS.HIS.KSK.Classess;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.KSK.BaoCao
{
    public partial class frm_BaocaoKetQuaKham : Form
    {
        private BussinessKsk _bussinessKsk = new BussinessKsk();
        private DataTable _dtDmucKhachHang = new DataTable();
        private DataTable _dtsolo = new DataTable();
        private NLog.Logger _log;
        private DataTable dtList;
        private DataTable dtChiso;
        public frm_BaocaoKetQuaKham()
        {
            InitializeComponent(); 
            Utility.SetVisualStyle(this);
            dtFromDate.Value = dtToDate.Value = globalVariables.SysDate;
        }
        private void txtDoanhNghiep__OnEnterMe()
        {
            if (Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1) <= 0) return;
            _dtsolo = new Select().From(KskDanhmucSolo.Schema).Where(KskDanhmucSolo.Columns.IdKhachhang).IsEqualTo(Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1)).ExecuteDataSet().Tables[0];
            txtsolo.Init(_dtsolo,
                 new List<string>
                    {
                        KskDanhmucSolo.Columns.Id,
                        KskDanhmucSolo.Columns.MaSolo,
                        KskDanhmucSolo.Columns.TenSolo
                    });
            txtsolo.SetId(-1);
        }

        private void txtDoanhNghiep_Leave(object sender, EventArgs e)
        {
            if (Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1) <= 0) return;
            _dtsolo = new Select().From(KskDanhmucSolo.Schema).Where(KskDanhmucSolo.Columns.IdKhachhang).IsEqualTo(Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1)).ExecuteDataSet().Tables[0];
            txtsolo.Init(_dtsolo,
                 new List<string>
                    {
                        KskDanhmucSolo.Columns.Id,
                        KskDanhmucSolo.Columns.MaSolo,
                        KskDanhmucSolo.Columns.TenSolo
                    });
            txtsolo.SetId(-1);
        }

        private void cmdSearch_Click(object sender, EventArgs e)
        {
            try
            {
               DataSet dsDataSet = _bussinessKsk.Timkiemdanhsachketqua(dtFromDate.Value, dtToDate.Value,
                   Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1), Utility.sDbnull(txtsolo.MyCode, ""));
                dtList = dsDataSet.Tables[0];
                dtChiso = dsDataSet.Tables[1];
                Utility.SetDataSourceForDataGridEx_Basic(grdList, dtList, true, true, "", "");
                Utility.SetDataSourceForDataGridEx_Basic(grdChiso, dtChiso, true, true, "", ""); 

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            } 
        }

        private void frm_BaocaoKetQuaKham_Load(object sender, EventArgs e)
        {
            _dtDmucKhachHang = new Select().From(KskDmucKhachhang.Schema).ExecuteDataSet().Tables[0];
            txtDoanhNghiep.Init(_dtDmucKhachHang,
                new List<string>
                    {
                        KskDmucKhachhang.Columns.IdKhachHang,
                        KskDmucKhachhang.Columns.MaKhachHang,
                        KskDmucKhachhang.Columns.TenKhachHang
                    });
            txtDoanhNghiep.SetId(-1);
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            try
            {
                dtList = _bussinessKsk.Timkiemdanhsachketqua(dtFromDate.Value, dtToDate.Value,
                    Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1), Utility.sDbnull(txtsolo.MyCode, "")).Tables[0];
                Utility.SetDataSourceForDataGridEx_Basic(grdList, dtList, true, true, "", "");
                string reportcode = "";
                string duongdan = "";
                string codintion = "";
                DataTable dt = new DataTable();
                int idxRow = 0;
                int idxColSh = 0;
                var book = new C1XLBook();
                XLSheet sheet = book.Sheets[0];
                string getTime = "";
                string pathDirectory = "";  
                reportcode = "ksk_baocao_ketquakham";
                duongdan = Utility.GetPathExcel(reportcode);
                book = new C1XLBook();
                book.Load(duongdan);
                book.DefaultFont = new Font("Time New Roman", 11, FontStyle.Regular);
                sheet = book.Sheets[0]; 
                dt = dtList;
                string tenCongty = Utility.sDbnull(dt.Rows[0]["ten_congty"]);
                string mst = "MST: " +  Utility.sDbnull(dt.Rows[0]["MaSoThue"]);
                string diachi = Utility.sDbnull(dt.Rows[0]["DiaChi"]);
                idxRow = 10;
                idxColSh = 0;
                codintion = string.Format("Khám năm {0} ", globalVariables.SysDate.Year.ToString());
                sheet[5, idxColSh].SetValue(Convert.ToString(codintion), HamDungChung.styleStringCenter(book));
                sheet[0, 12].SetValue(Convert.ToString(tenCongty), HamDungChung.styleStringCenter(book));
                sheet[1, 12].SetValue(Convert.ToString(mst), HamDungChung.styleStringCenter(book));
                sheet[2, 12].SetValue(Convert.ToString(diachi), HamDungChung.styleStringCenter(book));
                int iCot = 17;
                //foreach (GridEXRow row in grdChiso.GetDataRows())
                //{
                //    sheet[idxRow - 2, iCot + 1].SetValue(row.Cells["ten_chiso"].Value, HamDungChung.styleStringCenter_Bold(book));
                //    sheet[idxRow - 1, iCot + 1].SetValue("(" + (iCot + 1 + 1).ToString() + ")", HamDungChung.styleStringCenter_Bold(book));
                //    iCot = iCot + 1;
                //}
                //sheet[idxRow - 2, iCot + 1].SetValue("Phân loại sức khỏe", HamDungChung.styleStringCenter_Bold(book));
                //sheet[idxRow - 1, iCot + 1].SetValue("(" + (iCot + 1 + 1).ToString() + ")", HamDungChung.styleStringCenter_Bold(book));
                //iCot = iCot + 1;

                //sheet[idxRow - 2, iCot + 1].SetValue("Ngày khám", HamDungChung.styleStringCenter_Bold(book));
                //sheet[idxRow - 1, iCot + 1].SetValue("(" + (iCot + 1 + 1).ToString() + ")", HamDungChung.styleStringCenter_Bold(book));

                //iCot = iCot + 1;
                //sheet[idxRow - 2, iCot + 1].SetValue("Số hồ sơ", HamDungChung.styleStringCenter_Bold(book));
                //sheet[idxRow - 1, iCot + 1].SetValue("(" + (iCot + 1 + 1).ToString() + ")", HamDungChung.styleStringCenter_Bold(book));
                
                
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sheet[idxRow, idxColSh].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(book));
                    sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(dt.Rows[i]["ma_benhnhan"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 3].SetValue(Convert.ToString(dt.Rows[i]["bo_phan"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 4].SetValue(Convert.ToString(dt.Rows[i]["ngay_kham"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 5].SetValue(Convert.ToString(dt.Rows[i]["nam_sinh"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString(dt.Rows[i]["gioi_tinh"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 7].SetValue(Convert.ToString(dt.Rows[i]["theluc_chieucao"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 8].SetValue(Convert.ToString(dt.Rows[i]["theluc_cannang"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 9].SetValue(Convert.ToString(dt.Rows[i]["theluc_mach"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 10].SetValue(Convert.ToString(dt.Rows[i]["theluc_huyetap"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 11].SetValue(Convert.ToString(dt.Rows[i]["noi_tuanhoan"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 12].SetValue(Convert.ToString(dt.Rows[i]["ngoaikhoa"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 13].SetValue(Convert.ToString(dt.Rows[i]["sankhoa"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 14].SetValue(Convert.ToString(dt.Rows[i]["mat_benh"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 15].SetValue(Convert.ToString(dt.Rows[i]["tmh_benh"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 16].SetValue(Convert.ToString(dt.Rows[i]["rhm_benh"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 17].SetValue(Convert.ToString(dt.Rows[i]["dalieu"]), HamDungChung.styleStringLeft(book));

                    sheet[idxRow, idxColSh + 18].SetValue(Convert.ToString(dt.Rows[i]["hh_danhgia"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 19].SetValue(Convert.ToString(dt.Rows[i]["nt_danhgia"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 20].SetValue(Convert.ToString(dt.Rows[i]["sh_viemganB"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 21].SetValue(Convert.ToString(dt.Rows[i]["sh_viemganA"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 22].SetValue(Convert.ToString(dt.Rows[i]["sh_viemganE"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 23].SetValue(Convert.ToString(dt.Rows[i]["sh_Morphine"]), HamDungChung.styleStringLeft(book));   
                    sheet[idxRow, idxColSh + 24].SetValue(Convert.ToString(dt.Rows[i]["sh_URE"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 25].SetValue(Convert.ToString(dt.Rows[i]["sh_cre"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 26].SetValue(Convert.ToString(dt.Rows[i]["kl_than"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 27].SetValue(Convert.ToString(dt.Rows[i]["sh_glucose"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 28].SetValue(Convert.ToString(dt.Rows[i]["kl_duong"]), HamDungChung.styleStringLeft(book));
                   

                    sheet[idxRow, idxColSh + 29].SetValue(Convert.ToString(dt.Rows[i]["sh_cho"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 30].SetValue(Convert.ToString(dt.Rows[i]["sh_tri"]), HamDungChung.styleStringLeft(book));

                    sheet[idxRow, idxColSh + 31].SetValue(Convert.ToString(dt.Rows[i]["sh_hdl"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 32].SetValue(Convert.ToString(dt.Rows[i]["sh_ldl"]), HamDungChung.styleStringLeft(book));

                    sheet[idxRow, idxColSh + 33].SetValue(Convert.ToString(dt.Rows[i]["kl_mo"]), HamDungChung.styleStringLeft(book));

                    sheet[idxRow, idxColSh + 34].SetValue(Convert.ToString(dt.Rows[i]["sh_AcidUric"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 35].SetValue(Convert.ToString(dt.Rows[i]["kl_AcidUric"]), HamDungChung.styleStringLeft(book));  

                    sheet[idxRow, idxColSh + 36].SetValue(Convert.ToString(dt.Rows[i]["sh_GPT"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 37].SetValue(Convert.ToString(dt.Rows[i]["sh_GOT"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 38].SetValue(Convert.ToString(dt.Rows[i]["sh_ggt"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 39].SetValue(Convert.ToString(dt.Rows[i]["kl_mengan"]), HamDungChung.styleStringLeft(book));

                    sheet[idxRow, idxColSh + 40].SetValue(Convert.ToString(dt.Rows[i]["sh_danhgia"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 41].SetValue(Convert.ToString(dt.Rows[i]["pap_smear"]), HamDungChung.styleStringLeft(book)); 

                    sheet[idxRow, idxColSh + 42].SetValue(Convert.ToString(dt.Rows[i]["sieuam_ketqua"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 43].SetValue(Convert.ToString(dt.Rows[i]["dientim_ketqua"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 44].SetValue(Convert.ToString(dt.Rows[i]["xquang_ketqua"]), HamDungChung.styleStringLeft(book));  

                    sheet[idxRow, idxColSh + 45].SetValue(Convert.ToString(dt.Rows[i]["phanloaisuckhoe"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 46].SetValue(Convert.ToString(dt.Rows[i]["ngay_kham"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 47].SetValue(Convert.ToString(dt.Rows[i]["so_hoso"]), HamDungChung.styleStringLeft(book));

                    idxRow = idxRow + 1;
                }
                getTime = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
                pathDirectory = AppDomain.CurrentDomain.BaseDirectory +"TemplateExcel\\ExportExcel\\";
                if (!Directory.Exists(pathDirectory))
                {
                    Directory.CreateDirectory(pathDirectory);
                }
                book.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\" + reportcode + getTime + ".xls");
                Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory +"\\TemplateExcel\\ExportExcel\\" + reportcode + getTime + ".xls"));

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
           
        }

        private void cmdtonghop_Click(object sender, EventArgs e)
        {
              try
              {
                  dtList = _bussinessKsk.Timkiemdanhsachketqua(dtFromDate.Value, dtToDate.Value,
                   Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1), Utility.sDbnull(txtsolo.MyCode, "")).Tables[0];
                  Utility.SetDataSourceForDataGridEx_Basic(grdList, dtList, true, true, "", ""); 

                  DataSet dsList = _bussinessKsk.BaocaoTongHop(dtFromDate.Value, dtToDate.Value,
                      Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1), Utility.sDbnull(txtsolo.MyCode, ""));
                  //Utility.SetDataSourceForDataGridEx_Basic(grdList, dtList, true, true, "", "");
                  string reportcode = "";
                  string duongdan = "";
                  string codintion = "";
                  DataTable dt = new DataTable();
                  DataTable dt2 = new DataTable();
                  int idxRow = 0;
                  int idxColSh = 0;
                  var book = new C1XLBook();
                  XLSheet sheet = book.Sheets[0];
                  string getTime = "";
                  string pathDirectory = "";
                  reportcode = "ksk_baocao_tonghop";
                  duongdan = Utility.GetPathExcel(reportcode);
                  book = new C1XLBook();
                  book.Load(duongdan);
                  book.DefaultFont = new Font("Time New Roman", 11, FontStyle.Regular);
                  sheet = book.Sheets[0];
                  dt = dsList.Tables[0];
                  dt2 = dsList.Tables[1];
                  idxRow = 15;
                  idxColSh = 0; 
                  // xử lý phần in tổng hợp 

                  decimal tongso = Convert.ToDecimal(dt.Compute("Sum(so_luong)", "1=1"));
                  decimal tongI = Convert.ToDecimal(dt.Compute("Sum(soluong_I)", "1=1"));
                  decimal tongII = Convert.ToDecimal(dt.Compute("Sum(soluong_II)", "1=1"));
                  decimal tongIII = Convert.ToDecimal(dt.Compute("Sum(soluong_III)", "1=1"));
                  decimal tongIV = Convert.ToDecimal(dt.Compute("Sum(soluong_IV)", "1=1"));
                  string pttongI = string.Format("{0}%", Utility.DecimaltoDbnull(tongI / tongso * 100).ToString("N"));
                  string pttongII = string.Format("{0}%", Utility.DecimaltoDbnull(tongII / tongso * 100).ToString("N"));
                  string pttongIII = string.Format("{0}%", Utility.DecimaltoDbnull(tongIII / tongso * 100).ToString("N"));
                  string pttongIV = string.Format("{0}%", Utility.DecimaltoDbnull(tongIV / tongso * 100).ToString("N")); 
                  sheet[1, 10].SetValue(tongso, HamDungChung.styleNumber(book));
                  for (int i = 0; i < dt.Rows.Count; i++)
                  {
                      sheet[idxRow, idxColSh].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(book));
                      sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt.Rows[i]["bo_phan"]), HamDungChung.styleStringLeft(book));
                      sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(dt.Rows[i]["donvitinh"]), HamDungChung.styleStringLeft(book));
                      sheet[idxRow, idxColSh + 3].SetValue(Convert.ToInt32(dt.Rows[i]["so_luong"]), HamDungChung.styleNumber(book));
                      sheet[idxRow, idxColSh + 4].SetValue(Convert.ToInt32(dt.Rows[i]["gt_nam"]), HamDungChung.styleNumber(book));
                      sheet[idxRow, idxColSh + 5].SetValue(Convert.ToInt32(dt.Rows[i]["gt_nu"]), HamDungChung.styleNumber(book));
                      sheet[idxRow, idxColSh + 6].SetValue(Convert.ToInt32(dt.Rows[i]["soluong_I"]), HamDungChung.styleNumber(book));
                      sheet[idxRow, idxColSh + 7].SetValue(Convert.ToInt32(dt.Rows[i]["soluong_II"]), HamDungChung.styleNumber(book));
                      sheet[idxRow, idxColSh + 8].SetValue(Convert.ToInt32(dt.Rows[i]["soluong_III"]), HamDungChung.styleNumber(book));
                      sheet[idxRow, idxColSh + 9].SetValue(Convert.ToInt32(dt.Rows[i]["soluong_IV"]), HamDungChung.styleNumber(book));
                      idxRow = idxRow + 1;
                  }
                  sheet[idxRow, idxColSh + 2].SetValue("CỘNG: ", HamDungChung.styleStringLeft_Bold(book));
                  sheet[idxRow, idxColSh + 3].SetValue(Convert.ToDecimal(dt.Compute("Sum(so_luong)", "1=1")), HamDungChung.styleNumber_Bold(book));
                  sheet[idxRow, idxColSh + 4].SetValue(Convert.ToDecimal(dt.Compute("Sum(gt_nam)", "1=1")), HamDungChung.styleNumber_Bold(book));
                  sheet[idxRow, idxColSh + 5].SetValue(Convert.ToDecimal(dt.Compute("Sum(gt_nu)", "1=1")), HamDungChung.styleNumber_Bold(book));
                  sheet[idxRow, idxColSh + 6].SetValue(Convert.ToDecimal(dt.Compute("Sum(soluong_I)", "1=1")), HamDungChung.styleNumber_Bold(book));
                  sheet[idxRow, idxColSh + 7].SetValue(Convert.ToDecimal(dt.Compute("Sum(soluong_II)", "1=1")), HamDungChung.styleNumber_Bold(book));
                  sheet[idxRow, idxColSh + 8].SetValue(Convert.ToDecimal(dt.Compute("Sum(soluong_III)", "1=1")), HamDungChung.styleNumber_Bold(book));
                  sheet[idxRow, idxColSh + 9].SetValue(Convert.ToDecimal(dt.Compute("Sum(soluong_IV)", "1=1")), HamDungChung.styleNumber_Bold(book));
                  idxRow = idxRow + 1;
                  sheet[idxRow, idxColSh + 5].SetValue("Tỷ lệ %: ", HamDungChung.styleStringLeft_Bold(book));
                  sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString(pttongI), HamDungChung.styleStringAllBorder(book));
                  sheet[idxRow, idxColSh + 7].SetValue(Convert.ToString(pttongII), HamDungChung.styleStringAllBorder(book));
                  sheet[idxRow, idxColSh + 8].SetValue(Convert.ToString(pttongIII), HamDungChung.styleStringAllBorder(book));
                  sheet[idxRow, idxColSh + 9].SetValue(Convert.ToString(pttongIV), HamDungChung.styleStringAllBorder(book));
                  // xu lý in tình hình bệnh 
                  idxRow = idxRow + 1; 
                  // add  row column 
                  sheet[idxRow, 0].SetValue("II. Tình hình bệnh tật", HamDungChung.styleStringLeft_Bold(book));
                  idxRow = idxRow + 1;
                  sheet[idxRow, 0].SetValue("STT", HamDungChung.styleStringLeft_Bold(book));
                  sheet[idxRow, 1].SetValue("Tình trạng bệnh", HamDungChung.styleStringLeft_Bold(book));
                  idxColSh = 1;
                  DataTable dtColumn = new DataTable(); 
                  if(!dtColumn.Columns.Contains("bo_phan")) dtColumn.Columns.Add("bo_phan", typeof (string));
                  for (int i = 2; i < dt2.Columns.Count; i++)
                  {
                      sheet[idxRow, idxColSh + 1].SetValue(dt2.Columns[i].ColumnName, HamDungChung.styleStringLeft_Bold(book));
                      idxColSh = idxColSh + 1;
                      DataRow  drColumn = dtColumn.NewRow();
                      drColumn["bo_phan"] = Utility.sDbnull(dt2.Columns[i].ColumnName);
                      dtColumn.Rows.Add(drColumn);
                  }
                  sheet[idxRow, idxColSh +1].SetValue("Tổng cộng", HamDungChung.styleStringLeft_Bold(book));
                  sheet[idxRow, idxColSh + 2].SetValue("Tỷ lệ %", HamDungChung.styleStringLeft_Bold(book));
                  idxRow = idxRow + 1;
                  idxColSh = 0; 
                  // add row value 
                  for (int i = 0; i < dt2.Rows.Count; i++)
                  {
                      idxColSh = 0;
                      if (i == 0)
                      {
                         
                          sheet[idxRow, idxColSh +1].SetValue(Convert.ToString(dt2.Rows[i]["loai"]), HamDungChung.styleStringLeft_Bold(book));
                          decimal tongloai = 0;
                          foreach (DataRow row in dtColumn.AsEnumerable())
                          {
                              decimal tong = Convert.ToDecimal(dt2.Compute("sum(" + Utility.sDbnull(row["bo_phan"]) + ")","loai  = '" + Convert.ToString(dt2.Rows[i]["loai"]) + "'"));
                              sheet[idxRow, idxColSh + 2].SetValue(tong, HamDungChung.styleNumber(book));
                              tongloai = tongloai + tong;
                              idxColSh = idxColSh + 1; 
                          }
                          sheet[idxRow, idxColSh + 2].SetValue(tongloai, HamDungChung.styleNumber(book));
                          decimal ptramloat = Convert.ToDecimal(tongloai / tongso * 100);
                          sheet[idxRow, idxColSh + 3].SetValue(ptramloat.ToString("N") + "%", HamDungChung.styleNumber(book));
                          idxColSh = 0;
                          idxRow = idxRow + 1;
                          sheet[idxRow, idxColSh].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(book));
                          sheet[idxRow, idxColSh +1 ].SetValue(Convert.ToString(dt2.Rows[i]["benh"]), HamDungChung.styleStringLeft(book));
                          foreach (DataRow row in dtColumn.AsEnumerable())
                          {
                              sheet[idxRow, idxColSh + 2].SetValue(Convert.ToDecimal(dt2.Rows[i]["" + Utility.sDbnull(row["bo_phan"]) + ""]), HamDungChung.styleNumber(book));
                              idxColSh = idxColSh + 1;
                          }
                          idxRow = idxRow + 1;
                      }
                      else
                      {
                          if (dt2.Rows[i]["loai"].ToString() != dt2.Rows[i - 1]["loai"].ToString())
                          {
                              decimal tongloai = 0;
                              foreach (DataRow row in dtColumn.AsEnumerable())
                              {
                                  decimal tong = Convert.ToDecimal(dt2.Compute("sum(" + Utility.sDbnull(row["bo_phan"]) + ")", "loai  = '" + Convert.ToString(dt2.Rows[i]["loai"]) + "'"));
                                  sheet[idxRow, idxColSh + 2].SetValue(tong, HamDungChung.styleNumber(book));
                                  tongloai = tongloai + tong;
                                  idxColSh = idxColSh + 1;
                              }
                              sheet[idxRow, idxColSh + 2].SetValue(tongloai, HamDungChung.styleNumber(book));
                              decimal ptramloat = Convert.ToDecimal(tongloai/tongso*100);
                              sheet[idxRow, idxColSh + 3].SetValue(ptramloat.ToString("N") + "%", HamDungChung.styleNumber(book));
                              idxColSh = 0;
                              sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt2.Rows[i]["loai"]), HamDungChung.styleStringLeft_Bold(book));
                              idxRow = idxRow + 1;
                              sheet[idxRow, idxColSh].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(book));
                              sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt2.Rows[i]["benh"]), HamDungChung.styleStringLeft(book));
                              foreach (DataRow row in dtColumn.AsEnumerable())
                              {
                                  sheet[idxRow, idxColSh + 2].SetValue(Convert.ToDecimal(dt2.Rows[i]["" + Utility.sDbnull(row["bo_phan"]) + ""]), HamDungChung.styleNumber(book));
                                  idxColSh = idxColSh + 1;
                              }
                              idxRow = idxRow + 1;
                          }
                          else
                          {
                              sheet[idxRow, idxColSh].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(book));
                              sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt2.Rows[i]["benh"]), HamDungChung.styleStringLeft(book));
                              foreach (DataRow row in dtColumn.AsEnumerable())
                              {
                                  sheet[idxRow, idxColSh + 2].SetValue(Convert.ToDecimal(dt2.Rows[i]["" + Utility.sDbnull(row["bo_phan"]) + ""]), HamDungChung.styleNumber(book));
                                  idxColSh = idxColSh + 1;
                              }
                              idxRow = idxRow + 1;
                          }
                      }
                  }
                  idxColSh = 1;
                  sheet[idxRow, idxColSh].SetValue("III. Nhận xét", HamDungChung.styleStringCenter_Bold(book));
                  idxRow = idxRow + 1;
                  sheet[idxRow  , idxColSh].SetValue("Sức khỏe loại I:  ", HamDungChung.styleStringCenter(book));
                  sheet[idxRow , idxColSh + 1].SetValue(pttongI, HamDungChung.styleStringCenter(book));
                  idxRow = idxRow + 1;
                  sheet[idxRow, idxColSh].SetValue("Sức khỏe loại II:  ", HamDungChung.styleStringCenter(book));
                  sheet[idxRow , idxColSh + 1].SetValue(pttongII, HamDungChung.styleStringCenter(book));
                  idxRow = idxRow + 1;
                  sheet[idxRow, idxColSh].SetValue("Sức khỏe loại III:  ", HamDungChung.styleStringCenter(book));
                  sheet[idxRow, idxColSh + 1].SetValue(pttongIII, HamDungChung.styleStringCenter(book));
                  idxRow = idxRow + 1;
                  sheet[idxRow, idxColSh].SetValue("Sức khỏe loại IV:  ", HamDungChung.styleStringCenter(book));
                  sheet[idxRow, idxColSh + 1].SetValue(pttongIV, HamDungChung.styleStringCenter(book)); 



                  getTime = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
                  pathDirectory = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
                  if (!Directory.Exists(pathDirectory))
                  {
                      Directory.CreateDirectory(pathDirectory);
                  }
                  book.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\" + reportcode + getTime + ".xls");
                  Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\" + reportcode + getTime + ".xls"));

              }
              catch (Exception ex)
              {
                  Utility.ShowMsg(ex.Message);
              }
        }

        private void cmdtinhtrang_Click(object sender, EventArgs e)
        {
            try
            {
                dtList = _bussinessKsk.Timkiemdanhsachketqua(dtFromDate.Value, dtToDate.Value,
                  Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1), Utility.sDbnull(txtsolo.MyCode, "")).Tables[0];
                Utility.SetDataSourceForDataGridEx_Basic(grdList, dtList, true, true, "", "");

                DataSet dsList = _bussinessKsk.baocao_danhgia_ketqua(dtFromDate.Value, dtToDate.Value,
                      Utility.Int32Dbnull(txtDoanhNghiep.MyID, -1), Utility.sDbnull(txtsolo.MyCode, ""));
                //Utility.SetDataSourceForDataGridEx_Basic(grdList, dtList, true, true, "", "");
                string reportcode = "";
                string duongdan = "";
                DataTable dt = new DataTable();
                DataTable dt2 = new DataTable();
                int idxRow = 0;
                int idxColSh = 0;
                var book = new C1XLBook();
                XLSheet sheet = book.Sheets[0];
                string getTime = "";
                string pathDirectory = "";
                reportcode = "ksk_baocao_danhgia";
                duongdan = Utility.GetPathExcel(reportcode);
                book = new C1XLBook();
                book.Load(duongdan);
                book.DefaultFont = new Font("Time New Roman", 11, FontStyle.Regular);
                sheet = book.Sheets[0];
                dt = dsList.Tables[0];
               
                string tenCongty = Utility.sDbnull(dt.Rows[0]["ten_congty"]);
                string mst = "MST: " + Utility.sDbnull(dt.Rows[0]["MaSoThue"]);
                string diachi = Utility.sDbnull(dt.Rows[0]["DiaChi"]);
                string codintion = string.Format("Khám năm {0} ", globalVariables.SysDate.Year.ToString());
                sheet[4, idxColSh].SetValue(Convert.ToString(codintion), HamDungChung.styleStringCenter(book));
                sheet[0, 0].SetValue(Convert.ToString(tenCongty), HamDungChung.styleStringCenter(book));
                sheet[1, 0].SetValue(Convert.ToString(mst), HamDungChung.styleStringCenter(book));
                sheet[2, 0].SetValue(Convert.ToString(diachi), HamDungChung.styleStringCenter(book));
                idxRow = 7;
                idxColSh = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sheet[idxRow, idxColSh].SetValue(Convert.ToString(i + 1), HamDungChung.styleStringCenter(book));
                    sheet[idxRow, idxColSh + 1].SetValue(Convert.ToString(dt.Rows[i]["ten_benhnhan"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 2].SetValue(Convert.ToString(dt.Rows[i]["nam_sinh"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 3].SetValue(Convert.ToString(dt.Rows[i]["ma_benhnhan"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 4].SetValue(Convert.ToString(dt.Rows[i]["gt_nam"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 5].SetValue(Convert.ToString(dt.Rows[i]["gt_nu"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 6].SetValue(Convert.ToString(dt.Rows[i]["bo_phan"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 7].SetValue(Convert.ToString(dt.Rows[i]["phanloai_I"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 8].SetValue(Convert.ToString(dt.Rows[i]["phanloai_II"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 9].SetValue(Convert.ToString(dt.Rows[i]["phanloai_III"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 10].SetValue(Convert.ToString(dt.Rows[i]["phanloai_IV"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 11].SetValue(Convert.ToString(dt.Rows[i]["phanloai_V"]), HamDungChung.styleStringLeft(book));
                    sheet[idxRow, idxColSh + 12].SetValue(Convert.ToString(dt.Rows[i]["cacbenhtat"]), HamDungChung.styleStringLeft(book));
                    idxRow = idxRow + 1;
                }
                getTime = Convert.ToString(DateTime.Now.ToString("yyyyMMddhhmmss"));
                pathDirectory = AppDomain.CurrentDomain.BaseDirectory + "TemplateExcel\\ExportExcel\\";
                if (!Directory.Exists(pathDirectory))
                {
                    Directory.CreateDirectory(pathDirectory);
                }
                book.Save(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\" + reportcode + getTime + ".xls");
                Process.Start(new ProcessStartInfo(AppDomain.CurrentDomain.BaseDirectory + "\\TemplateExcel\\ExportExcel\\" + reportcode + getTime + ".xls"));

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
    }
}
