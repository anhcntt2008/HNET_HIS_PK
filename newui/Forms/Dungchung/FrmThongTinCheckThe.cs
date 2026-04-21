using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using VMS.API.Binding;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
    public partial class FrmThongTinCheckThe : Form
    {
        public KQLichSuKCB Kcbnhanlichsu = new KQLichSuKCB();
        public bool Chapnhan = false;
        private DataTable dtLichSuKCB = new DataTable();
        private DataTable _dtLicSuKt2018_utm = null;
        public FrmThongTinCheckThe()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            lblMessega.Text = "";
        }

        private void FrmThongTinCheckThe_Load(object sender, EventArgs e)
        {
            try
            {
                if (Kcbnhanlichsu != null)
                {
                    if (Kcbnhanlichsu != null)
                    {
                        if (Kcbnhanlichsu.maKetQua == "000")
                        {
                            lblMessega.ForeColor = Color.Blue;
                        }
                        else
                        {
                            lblMessega.ForeColor = Color.Red;
                        }
                        lblMessega.Text = string.Format("{0} - {1}", Kcbnhanlichsu.maKetQua, Kcbnhanlichsu.ghiChu);
                        //lblMessega.Text = string.Format("Mã kết quả: {0}, {1} ", Kcbnhanlichsu.maloi, Kcbnhanlichsu.maKetQua);
                        txthovaten.Text = Kcbnhanlichsu.hoTen;
                        txtnamsinh.Text = Kcbnhanlichsu.ngaySinh;
                        if (Utility.Int32Dbnull(Kcbnhanlichsu.gioiTinh) == 1 ||
                            Utility.sDbnull(Kcbnhanlichsu.gioiTinh).ToUpper() == "NAM")
                        {
                            txtgioitinh.Text = "Nam";
                        }
                        else
                        {
                            txtgioitinh.Text = "Nữ";
                        }
                        //txtgioitinh.Text = Utility.Int32Dbnull(Kcbnhanlichsu.gioiTinh) == 1? "Nam" : "Nữ";
                        txtdiachi.Text = Kcbnhanlichsu.diaChi;
                        txtsobhxh.Text = Kcbnhanlichsu.maSoBHXH;
                        txtmathe.Text = Kcbnhanlichsu.maThe;
                        txtnoikcbbd.Text = Kcbnhanlichsu.maDKBD;
                        txtcoquanbh.Text = Kcbnhanlichsu.cqBHXH;
                        txtmakhuvuc.Text = Kcbnhanlichsu.maKV;
                        if (Utility.sDbnull(Kcbnhanlichsu.gtTheTu, "") != "")
                        {
                            dtptungay.Value = Convert.ToDateTime(Kcbnhanlichsu.gtTheTu);
                        }
                        else
                        {
                            dtptungay.IsNullDate = true;
                        }
                        if (Utility.sDbnull(Kcbnhanlichsu.gtTheDen, "") != "")
                        {
                            dtpdenngay.Value = Convert.ToDateTime(Kcbnhanlichsu.gtTheDen);
                        }
                        else
                        {
                            dtpdenngay.IsNullDate = true;
                        }
                        if (Utility.sDbnull(Kcbnhanlichsu.ngayDu5Nam, "") != "")
                        {
                            dtpngaydu5nam.Value = Convert.ToDateTime(Kcbnhanlichsu.ngayDu5Nam);
                        }
                        else
                        {
                            dtpngaydu5nam.IsNullDate = true;
                        }
                        txtmathemoi.Text = Kcbnhanlichsu.maTheMoi;
                        if (Utility.sDbnull(Kcbnhanlichsu.gtTheTuMoi, "") != "")
                        {
                            dtptungaymoi.Value = Convert.ToDateTime(Kcbnhanlichsu.gtTheTuMoi);
                        }
                        else
                        {
                            dtptungaymoi.IsNullDate = true;
                        }
                        if (Utility.sDbnull(Kcbnhanlichsu.gtTheDenMoi, "") != "")
                        {
                            dtpdenngaymoi.Value = Convert.ToDateTime(Kcbnhanlichsu.gtTheDenMoi);
                        }
                        else
                        {
                            dtpdenngaymoi.IsNullDate = true;
                        } 
                        // load lịch sử khám chữa bệnh 
                        if (Kcbnhanlichsu.dsLichSuKCB2018 != null)
                        {
                            dtLichSuKCB = ConvertTableToList.DtLichSuKcb(Kcbnhanlichsu.dsLichSuKCB2018);
                            grdLichSuKCB.DataSource = dtLichSuKCB;
                        } 
                        // load lịch sử kiểm tra thông tuyến 
                        if (Kcbnhanlichsu.dsLichSuKT2018 != null)
                        {
                            DataTable dtLicSuKt2018 = ConvertTableToList.ToDataTable(Kcbnhanlichsu.dsLichSuKT2018);
                            if (!dtLicSuKt2018.Columns.Contains("TenCSKCB"))
                            {
                                dtLicSuKt2018.Columns.Add("TenCSKCB");
                            }
                            var result = (from row1 in dtLicSuKt2018.AsEnumerable()
                                          select new
                                          {
                                              maLoi = row1.Field<string>("maLoi"),
                                              userKT = row1.Field<string>("userKT"),
                                              thongBao = row1.Field<string>("thongBao"),
                                              thoiGianKT = DateTime.ParseExact(row1.Field<string>("thoiGianKT"), "yyyyMMddHHmm", CultureInfo.InvariantCulture)
                                          }).ToList();
                            if (result.Any())
                            {
                                grdkiemtrathe.DataSource = result;
                                _dtLicSuKt2018_utm = ConvertTableToList.ToDataTable(result);
                            }

                        }

                    }
                }
            }
            catch (Exception)
            {
                
            }
          
        }

        private void cmdChapNhan_Click(object sender, EventArgs e)
        {
            Chapnhan = true;
            this.Dispose();
        }

        private void cmdThoat_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
    public static class ConvertTableToList
    {
        private static string GetTenKetquaDtri(string sketqua)
        {
            string ten = "";
            switch (sketqua)
            {
                case "1":
                    ten = "Khỏi";
                    break;
                case "2":
                    ten = "Đỡ";
                    break;
                case "3":
                    ten = "Không thay đổi";
                    break;
                case "4":
                    ten = "Nặng hơn";
                    break;
                case "5":
                    ten = "Tử vong";
                    break;
                default:
                    ten = "Khỏi";
                    break;
            }
            return ten;
        }
        private static string GetTenLyDoVaoVien(string slydo)
        {
            string ten = "";
            switch (slydo)
            {
                case "1":
                    ten = "Đúng tuyến";
                    break;
                case "2":
                    ten = "Cấp cứu";
                    break;
                case "3":
                    ten = "Trái tuyến";
                    break;
                case "4":
                    ten = "Thông tuyến";
                    break;
                default:
                    ten = "Đúng tuyến";
                    break;
            }
            return ten;
        }
        private static string GetTenTinhTrang(string stinhTrang)
        {
            string ten = "";
            switch (stinhTrang)
            {
                case "1":
                    ten = "Ra viện";
                    break;
                case "2":
                    ten = "Chuyển viện";
                    break;
                case "3":
                    ten = "Trốn viện";
                    break;
                case "4":
                    ten = "Xin ra viện";
                    break;
                default:
                    ten = "Ra viện";
                    break;
            }
            return ten;
        }

        private static string GetTenBenhVien(string sMacoso)
        {
            try
            {
                if (!string.IsNullOrEmpty(sMacoso))
                {
                    string tenbv = (from bv in globalVariables.gv_dtDmucNoiKCBBD.AsEnumerable()
                                    where bv.Field<string>("mota_them") == sMacoso
                                    select bv.Field<string>("ten_kcbbd")).First<string>();
                    return tenbv;
                }
                else
                {
                    return "";
                }
            }
            catch (Exception)
            {
                return "";
            }

        }
        public static DataTable ToDataTable<T>(IList<T> data)
        {
            PropertyDescriptorCollection props =
                TypeDescriptor.GetProperties(typeof(T));
            var table = new DataTable();
            for (int i = 0; i < props.Count; i++)
            {
                PropertyDescriptor prop = props[i];
                table.Columns.Add(prop.Name, prop.PropertyType);
            }
            var values = new object[props.Count];
            foreach (T item in data)
            {
                for (int i = 0; i < values.Length; i++)
                {
                    values[i] = props[i].GetValue(item);
                }
                table.Rows.Add(values);
            }
            return table;
        }
        public static DataTable DtLichSuKcb(List<LichSuKCB2018> dtLichSuKcb2018)
        {
            DataTable dtLicSuThongTuyen2018 = ToDataTable(dtLichSuKcb2018);
            if (!dtLicSuThongTuyen2018.Columns.Contains("TenCSKCB"))
            {
                dtLicSuThongTuyen2018.Columns.Add("TenCSKCB");
            }
            var result = (from row1 in dtLicSuThongTuyen2018.AsEnumerable()
                          select new
                          {
                              maHoSo = row1.Field<long>("maHoSo"),
                              maCSKCB = row1.Field<string>("maCSKCB"),
                              TenCSKCB = GetTenBenhVien(row1.Field<string>("maCSKCB")),
                              ngayVao = DateTime.ParseExact(row1.Field<string>("ngayVao"), "yyyyMMddHHmm", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy HH:mm"),
                              ngayRa = DateTime.ParseExact(row1.Field<string>("ngayRa"), "yyyyMMddHHmm", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy HH:mm"),
                              tenBenh = row1.Field<string>("tenBenh"),
                              tinhTrang = GetTenTinhTrang(row1.Field<string>("tinhTrang")),
                              kqDieuTri = GetTenKetquaDtri(row1.Field<string>("kqDieuTri")),
                              lydoVV = GetTenLyDoVaoVien(row1.Field<string>("lydoVV"))
                          }).ToList();
            return ToDataTable(result);
        }
    }
}
