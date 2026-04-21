using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.UI.QMS
{
    public partial class frm_QMS_PhongKham : Form
    {
        public bool _ktUrl = false;
        private string _messgaUrl = "";
        private readonly Logger _log; 
        private  KCB_QMS _kcbQms = new KCB_QMS();
        private HISQMSProperties _hisqmsProperties;
        public frm_QMS_PhongKham()
        {
            InitializeComponent();
            timer1.Tick += new System.EventHandler(OnTimerEvent); 
            CauHinh();
            _log = LogManager.GetLogger("frm_QMS_PhongKham");
        }
        private void CauHinh()
        {
            _hisqmsProperties = PropertyLib.GetHISQMSProperties();
            if (_hisqmsProperties != null)
            {

                if (_hisqmsProperties.ThoiGianTuDongLay <= 0) _hisqmsProperties.ThoiGianTuDongLay = 5000;

                timer1.Interval = _hisqmsProperties.ThoiGianTuDongLay;
                timer1.Enabled = true;
                timer1.Start();

            }
            else
            {
                timer1.Enabled = true;
                timer1.Start();
                timer1.Interval = 2000;
            }
        }

        private DataTable _mDtDanhSachChoKham = new DataTable();
        private void LoadDanhSach()
        {
            try
            {
                _mDtDanhSachChoKham = _kcbQms.QmsLayDanhsachchokham(_hisqmsProperties.MaPhongKham, "", 5);
                var rowHienthi = _mDtDanhSachChoKham.Select("trang_thai = 1 OR trang_thai = 0 ");
                var mDtDanhSachChoKhamNext = new DataTable();
                if (rowHienthi.Length != 0)
                {
                    mDtDanhSachChoKhamNext = rowHienthi.CopyToDataTable();
                    //mDtDanhSachChoKhamNext = mDtDanhSachChoKhamNext.AsEnumerable().Take(5).CopyToDataTable();
                }
                var rowNho = _mDtDanhSachChoKham.Select("trang_thai = 3");
                var mDtDanhSachChoKhamPass = new DataTable();
                if (rowNho.Length != 0)
                {
                    mDtDanhSachChoKhamPass = rowNho.CopyToDataTable();
                    mDtDanhSachChoKhamPass = mDtDanhSachChoKhamPass.AsEnumerable().Take(5).CopyToDataTable();
                }
                string nhacnho = "";
                if (mDtDanhSachChoKhamPass.Rows.Count > 0)
                {
                    nhacnho = "Danh sách bệnh nhân nhỡ: ";
                    foreach (var row in mDtDanhSachChoKhamPass.AsEnumerable())
                    {
                        nhacnho = nhacnho +
                                  string.Format("{0} - {1};  ", row["So_Kham"], row["TEN_BN"]);
                    }
                }

                if (mDtDanhSachChoKhamNext.Rows.Count > 0)
                {
                    var rowDangkham  = mDtDanhSachChoKhamNext.Select("trang_thai = 1");
                    if (rowDangkham.Length != 0)
                    {
                        DataTable dtDangkham = rowDangkham.AsEnumerable().Take(1).CopyToDataTable();
                        grdDangkham.DataSource = dtDangkham;
                        grdDangkham.RootTable.RowHeight = grdDangkham.Size.Height;
                        //foreach (DataRow row in dtDangkham.AsEnumerable())
                        //{
                        //    lblSoDangKham.Text = string.Format("ĐANG KHÁM SỐ: {0}", row["So_Kham"]);
                        //    lblTenDangKham.Text = string.Format("{0}", row["TEN_BN"]);
                        //    lblTenDangKham.ForeColor = Color.Red;
                        //    lblSoDangKham.ForeColor = Color.Red;
                        //}

                    }
                    else
                    {
                        lblSoDangKham.Text = string.Format("ĐANG KHÁM SỐ:");
                        //lblTenDangKham.Text = string.Format("{0}", "");
                        //lblTenDangKham.ForeColor = Color.Red;
                        lblSoDangKham.ForeColor = Color.Red;
                    }
                    var rowChokham = mDtDanhSachChoKhamNext.Select("trang_thai = 0");
                    if (rowChokham.Length != 0)
                    {
                        DataTable dtChokham = rowChokham.AsEnumerable().Take(5).CopyToDataTable();
                        grdList.RootTable.RowHeight = grdList.Size.Height / _hisqmsProperties.SoLuongHienThi;
                        grdList.DataSource = dtChokham;
                        lbldanhsachchokham.ForeColor = Color.DarkBlue;
                    }
                   
                }
                else
                {
                    grdList.DataSource = null;
                      lblSoDangKham.Text = string.Format("ĐANG KHÁM SỐ:");
                        //lblTenDangKham.Text = string.Format("{0}", "");
                        //lblTenDangKham.ForeColor = Color.Red;
                        lblSoDangKham.ForeColor = Color.Red;
                }
                if (nhacnho.Length <= 0)
                {
                    lbldanhsachnho.Visible = false;
                }
                else
                {
                    lbldanhsachnho.Visible = true;
                    Utility.SetMsg(lbldanhsachnho, Utility.sDbnull(string.Format("{0} {1}", nhacnho, "               ")), true);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }

        }

        public void ConfigColor()
        {
            lbldanhsachnho.ForeColor = ColorTranslator.FromHtml(_hisqmsProperties.ForeColorNho);
            lblSoDangKham.ForeColor = Color.Red; //  ColorTranslator.FromHtml(_hisqmsProperties.ForeColorNho); //
            lbltenbacsy.ForeColor = ColorTranslator.FromHtml(_hisqmsProperties.ForeColorBacSy);//Color.DarkBlue;
            lblphongkham.ForeColor = Color.Red;
            lbltenbacsy.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);
            lblphongkham.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);

            lblSoDangKham.BackColor = ColorTranslator.FromHtml(_hisqmsProperties.ForeColorDangPhucVu);
            grdDangkham.RootTable.Columns["So_kham"].CellStyle.BackColor = ColorTranslator.FromHtml(_hisqmsProperties.ForeColorDangPhucVu);
            grdDangkham.RootTable.Columns["ten_BN"].CellStyle.BackColor = ColorTranslator.FromHtml(_hisqmsProperties.ForeColorDangPhucVu);

            //lblTenDangKham.BackColor = ColorTranslator.FromHtml(_hisqmsProperties.ForeColorDangPhucVu);
            //lblTenDangKham.Font = _hisqmsProperties.FontChuDangPhucVu;
            grdDangkham.Font = _hisqmsProperties.FontChuDangPhucVu;

            lbldanhsachchokham.BackColor = ColorTranslator.FromHtml(_hisqmsProperties.ForeColorList);
            grdList.RootTable.Columns["So_kham"].CellStyle.BackColor = ColorTranslator.FromHtml(_hisqmsProperties.ForeColorList);
            grdList.RootTable.Columns["ten_BN"].CellStyle.BackColor = ColorTranslator.FromHtml(_hisqmsProperties.ForeColorList);
            grdList.Font = _hisqmsProperties.FontChu;

            splitContainer1.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);
            splitContainer2.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);
            splitContainer3.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);
            splitContainer4.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);
            splitContainer5.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);
            splitContainer6.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);
            lbldanhsachnho.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);
            this.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);
            splitContainer3.Panel2.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);
            splitContainer6.Panel2.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);
            splitContainer6.Panel1.BackColor = ColorTranslator.FromHtml(_hisqmsProperties._backColor);
           
        }
        private void LoadThongTinKhoaPhong()
        {
            lblphongkham.Text = "";
            lbltenbacsy.Text = "";
            var bacSyMoTa = _hisqmsProperties.TenBacSyHienThi;
            if (bacSyMoTa.Length < 50)
            {
                string mota = "";
                for (int i = 0; i < 50 - bacSyMoTa.Length; i++)
                {
                    mota = mota + " ";
                }
                bacSyMoTa = string.Format("{0}{1}", bacSyMoTa, mota);
            }
            //lbltenbacsy.Text = string.Format("{0} - {1} {2} ", Utility.sDbnull(globalVariables.gv_sStaffName, ""), bacSyMoTa, "                  ");
            Utility.SetMsg(lbltenbacsy, Utility.sDbnull(string.Format("{0}", bacSyMoTa)), true);

            var tenkhoaphong = new Select("ten_khoaphong").Top("1").From(DmucKhoaphong.Schema).Where(DmucKhoaphong.Columns.MaPhongStt).IsEqualTo(_hisqmsProperties.MaPhongKham)
                .ExecuteScalar();
            if (_hisqmsProperties != null && _hisqmsProperties.maKhoa == "KYC")
            {
                lblphongkham.Text = string.Format("KHOA YÊU CẦU - {0}",tenkhoaphong.ToString());
            }
            else
            {
                lblphongkham.Text = string.Format("KHOA KHÁM BỆNH - {0}", tenkhoaphong.ToString());
            }
           
        }
        private void frm_QMS_PhongKham_Load(object sender, EventArgs e)
        {
            ConfigColor();
            LoadThongTinKhoaPhong();
           //if(_ktUrl) LoadDanhSach();
            
        }
        public void OnTimerEvent(object source, EventArgs e)
        {
            LoadDanhSach();
        }
    }
}
