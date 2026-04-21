using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.NGHIEPVU.THUOC;
using VNS.HIS.UI.DANHMUC;
using VNS.HIS.UI.Forms.Cauhinh;
using VNS.HIS.UI.Forms.NGOAITRU;
using VNS.Libs;
using VNS.Libs.AppUI;
using VNS.Properties;

namespace VNS.HIS.UI.NGOAITRU
{
    public partial class frm_kedonthuoctaiquay : Form
    {
        public delegate void OnPayment(long idBn);

        private readonly bool APDUNG_GIATHUOC_DOITUONG = (Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("APDUNG_GIATHUOC_DOITUONG", "0", true), 0) == 1);

        private readonly KCB_KEDONTHUOC _KEDONTHUOC = new KCB_KEDONTHUOC();
        private readonly Dictionary<long, string> lstChangeData = new Dictionary<long, string>();
        private bool AllowDrugChanged;
        private bool AllowTextChanged;
        public CallActionKieuKeDon CallActionKeDon = CallActionKieuKeDon.TheoDoiTuong;
        private bool FilterAgain;
        private bool Giathuoc_quanhe = false;
        private long IdDonthuoc = -1;

        public string KIEU_THUOC_VT = "THUOC";
        private string LOAIKHOTHUOC = "KHO";
        private bool Manual;
        public short ObjectType_Id = -1;
        private bool Selected;
        private string TEN_BENHPHU = "";
        private bool _Found = false;
        private ActionResult _actionResult = ActionResult.Error;
        private DataTable _mDtqheCamchidinhChungphieu = new DataTable();
        private MoneyByLetter _moneyByLetter = new MoneyByLetter();
        public KcbLuotkham _objLuotkham = null;
        private string _rowFilter = "1=1";
        private ActionResult _temp = ActionResult.Success;
        private bool blnHasLoaded;

        private long currentIdthuockho = 0L;
        private DataTable dtStockList;
        public DataTable dt_ICD = new DataTable();
        public DataTable dt_ICD_PHU = new DataTable();

        public CallAction em_CallAction = CallAction.FromMenu;

        private bool hasChanged;
        private bool hasMorethanOne = true;
        public int id_kham = -1;
        private int id_thuockho = -1;
        private bool isLike = true;
        public bool isLoaded = false;
        private bool isSaved;
        private decimal m_Surcharge;
        public bool m_blnCancel = true;


        private bool m_blnGetDrugCodeFromList;
        private decimal m_decPrice;
        private DataTable m_dtCD_DVD = new DataTable();
        public DataTable m_dtDanhmucthuoc = new DataTable();
        public DataTable m_dtDonthuocChitiet = new DataTable();
        public DataTable m_dtDonthuocChitiet_View = new DataTable();
        private Logger _log;
        public DataTable m_dtPatients = new DataTable();
        public action m_enAct = action.Insert;

        private string m_strMaluotkham = "";
            //Lưu giá trị patientcode khi cập nhật để người dùng ko được phép gõ Patient_code lung tung

        public KcbDanhsachBenhnhan objBenhnhan = null;

        private QheDoituongThuoc objectPolicy = null;
        private QheDoituongThuoc objectPolicyTutuc = null;

        private string rowFilter = "1=2";

        private string strSaveandprintPath = (Application.StartupPath + @"\CAUHINH\SaveAndPrintConfigKedonthuoc.txt");

        private int tu_tuc;

        public string v_PatientCode = "";
        public int v_Patient_ID = -1;

        public frm_kedonthuoctaiquay()
        {
            InitializeComponent(); 
            Utility.SetVisualStyle(this);
            txtNgheNghiep._OnShowData += txtNgheNghiep__OnShowData;
            txtChiDanThem._OnShowData += txtChiDanThem__OnShowData;
            dtpBOD.TextChanged += dtpBOD_TextChanged;
            base.KeyPreview = true;
             dtpBOD.Value =  dtpCreatedDate.Value = dtNgayIn.Value = dtNgayKhamLai.Value = globalVariables.SysDate;
            _log = LogManager.GetCurrentClassLogger();
            chkAutoPaymentAfterSave.Visible = globalVariables.IsAdmin;
            InitEvents(); 
            CauHinh();
        }
        public byte Noi_tru { get; set; }
        public int PreType { get; set; }

        public int TrongGoi { get; set; }
        public event OnPayment _OnPayment;

        private void AddBenhphu()
        {
            Func<DataRow, bool> predicate = null;
            try
            {
                try
                {
                    if ((txtMaBenhphu.Text.TrimStart(new char[0]).TrimEnd(new char[0]) != "") &&
                        !(txtTenBenhPhu.Text.TrimStart(new char[0]).TrimEnd(new char[0]) == ""))
                    {
                        if (predicate == null)
                        {
                            predicate = benh => Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == txtMaBenhphu.Text;
                        }
                        if (!dt_ICD_PHU.AsEnumerable().Where(predicate).Any())
                        {
                            AddMaBenh(txtMaBenhphu.Text, TEN_BENHPHU);
                            txtMaBenhphu.ResetText();
                            txtTenBenhPhu.ResetText();
                            txtMaBenhphu.Focus();
                            txtMaBenhphu.SelectAll();
                            Selected = false;
                        }
                        else
                        {
                            txtMaBenhphu.ResetText();
                            txtTenBenhPhu.ResetText();
                            txtMaBenhphu.Focus();
                            txtMaBenhphu.SelectAll();
                        }
                    }
                }
                catch (Exception)
                {
                    Utility.ShowMsg("Có lỗi trong quá trình thêm thông tin vào lưới");
                }
            }
            finally
            {
            }
        }

        private void AddMaBenh(string MaBenh, string TenBenh)
        {
            Func<DataRow, bool> predicate = null;
            if (
                !dt_ICD_PHU.AsEnumerable()
                    .Where(benh => (Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == MaBenh))
                    .Any())
            {
                DataRow row = dt_ICD_PHU.NewRow();
                row[DmucBenh.Columns.MaBenh] = MaBenh;
                if (predicate == null)
                {
                    predicate = benh => Utility.sDbnull(benh[DmucBenh.Columns.MaBenh]) == MaBenh;
                }
                EnumerableRowCollection<string> source =
                    globalVariables.gv_dtDmucBenh.AsEnumerable()
                        .Where(predicate)
                        .Select(benh => Utility.sDbnull(benh[DmucBenh.Columns.TenBenh]));
                if (source.Any())
                {
                    row[DmucBenh.Columns.TenBenh] = Utility.sDbnull(source.FirstOrDefault());
                }
                dt_ICD_PHU.Rows.Add(row);
                dt_ICD_PHU.AcceptChanges();
                grd_ICD.AutoSizeColumns();
            }
        }

        private void AddPreDetail()
        {
            try
            {
                _log.Trace("_______________Begin___________");

                string errMsg = string.Empty;
                string errMsg_temp = string.Empty;
                setMsg(lblMsg, "", false);
                tu_tuc = chkTutuc.Checked ? 1 : 0;
                if (Utility.Int32Dbnull(txtDrugID.Text) < 0)
                {
                    txtdrug.Focus();
                    txtdrug.SelectAll();
                }
                else if (Utility.DecimaltoDbnull(txtSoluong.Text) <= 0)
                {
                    setMsg(lblMsg, "Số lượng thuốc phải lớn hơn 0", true);
                    txtSoluong.Focus();
                }
                else
                {
                    DmucThuoc objThuoc = DmucThuoc.FetchByID(Utility.Int32Dbnull(txtDrugID.Text, -1));
                    if (objThuoc != null)
                    {
                        if (Utility.sDbnull(objThuoc.CanhBao, "") != "")
                        {
                            if (
                                !Utility.AcceptQuestion(
                                    string.Format("Thuốc được cảnh báo: {0}. \n Bạn có muốn tiếp tục thêm thuốc không? ",
                                        Utility.sDbnull(objThuoc.MotaThem, "")), "Cảnh báo", true))
                            {
                                return;
                            }
                            //Utility.ShowMsg(string.Format("Thuốc được cảnh báo: {0}", Utility.sDbnull(objThuoc.MotaThem, "")), "Cảnh báo", MessageBoxIcon.Warning);
                        }
                    }

                    if (CommonLoadDuoc.IsKiemTraTonKho(Utility.Int32Dbnull(cboStock.SelectedValue, 0)))
                    {
                        decimal num = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(cboStock.SelectedValue),
                            Utility.Int32Dbnull(txtDrugID.Text, -1),
                            txtdrug.GridView ? id_thuockho : txtdrug.id_thuockho,
                            Utility.Int32Dbnull(
                                THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1), 0);
                        if (Utility.DecimaltoDbnull(txtSoluong.Text, 0) > num)
                        {
                            Utility.ShowMsg(
                                string.Format(
                                    "Số lượng thuốc cấp phát {0} vượt quá số lượng thuốc trong kho {1}.\nCó thể trong lúc bạn chọn thuốc chưa kịp đưa vào đơn, các Bác sĩ khác hoặc Dược sĩ đã kê hoặc cấp phát mất một lượng thuốc so với thời điểm bạn chọn.\nMời bạn liên hệ phòng Dược kiểm tra lại",
                                    txtSoluong.Text, num), "Cảnh báo", MessageBoxIcon.Hand);
                            txtSoluong.Focus();
                            return;
                        }
                    }

                    _log.Trace(string.Format("IDThuocKho: {0}", id_thuockho));
                    DataTable listdata =
                        new XuatThuoc().GetObjThuocKhoCollection(Utility.Int32Dbnull(cboStock.SelectedValue, 0),
                            Utility.Int32Dbnull(txtDrugID.Text, -1),txtdrug.GridView ? id_thuockho : txtdrug.id_thuockho, Utility.DecimaltoDbnull(txtSoluong.Text, 0), 1, 0, 0, 0);
                    THU_VIEN_CHUNG.CreateXML(listdata, "listdata.xml");
                    var list2 = new List<KcbDonthuocChitiet>();
                    foreach (DataRow thuockho in listdata.Rows)
                    {
                        decimal _soluong = Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.SoLuong], 0);
                        if (_soluong > 0)
                        {
                            DataRow[] rowArray =
                                m_dtDonthuocChitiet.Select(TThuockho.Columns.IdThuockho + "=" +
                                                           Utility.sDbnull(thuockho[TThuockho.Columns.IdThuockho]));
                            if (rowArray.Length > 0)
                            {
                                rowArray[0][KcbDonthuocChitiet.Columns.SoLuong] =
                                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) + _soluong;
                                rowArray[0][KcbDonthuocChitiet.Columns.SluongMua] =
                                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SluongMua]) + _soluong;
                                rowArray[0]["TT_KHONG_PHUTHU"] =
                                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong])*
                                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.DonGia]);
                                rowArray[0]["TT"] =
                                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                    (Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.DonGia]) +
                                     Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.PhuThu]));
                                rowArray[0]["TT_BHYT"] =
                                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.BhytChitra]);
                                rowArray[0]["TT_BN"] =
                                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                    (Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) +
                                     Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
                                rowArray[0]["TT_PHUTHU"] =
                                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
                                rowArray[0]["TT_BN_KHONG_PHUTHU"] =
                                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
                                AddtoView(rowArray[0], _soluong);
                                list2.Add(GetNewItem(rowArray[0]));
                            }
                            else
                            {
                                byte? nullable;
                                DataRow row = m_dtDonthuocChitiet.NewRow();
                                row[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(txtDrug_Name.Text, "");
                                row[KcbDonthuocChitiet.Columns.SoLuong] = _soluong;
                                row[KcbDonthuocChitiet.Columns.SluongMua] = _soluong;
                                row[KcbDonthuocChitiet.Columns.PhuThu] = 0;
                                // !this.Giathuoc_quanhe ? 0M : Utility.DecimaltoDbnull(this.txtSurcharge.Text, 0);
                                row[KcbDonthuocChitiet.Columns.IdThuoc] = Utility.Int32Dbnull(txtDrugID.Text, -1);
                                row[KcbDonthuocChitiet.Columns.IdDonthuoc] = IdDonthuoc;
                                row["IsNew"] = 1;
                                row[KcbDonthuocChitiet.Columns.IdThuockho] = Utility.Int64Dbnull(thuockho[TThuockho.Columns.IdThuockho], -1);
                                row[KcbDonthuocChitiet.Columns.GiaNhap] = Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.GiaNhap], 0);
                                row[KcbDonthuocChitiet.Columns.DonGia] = Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.GiaBan], 0);
                                row[KcbDonthuocChitiet.Columns.GiaBan] = Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.GiaBan], 0);
                                row[KcbDonthuocChitiet.Columns.GiaBhyt] = Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.GiaBhyt], 0);
                                row[KcbDonthuocChitiet.Columns.Vat] = Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.Vat], 0);
                                row[KcbDonthuocChitiet.Columns.SoLo] = Utility.sDbnull(thuockho[TThuockho.Columns.SoLo], "");
                                row[KcbDonthuocChitiet.Columns.SoDky] = Utility.sDbnull(thuockho[TThuockho.Columns.SoDky], "");
                                row[KcbDonthuocChitiet.Columns.SoQdinhthau] = Utility.sDbnull(thuockho[TThuockho.Columns.SoQdinhthau], "");
                                row[KcbDonthuocChitiet.Columns.MaNhacungcap] =  Utility.sDbnull(thuockho[TThuockho.Columns.MaNhacungcap], "");
                                row["ten_donvitinh"] = txtDonViDung.Text;
                                row["sNgay_hethan"] = Utility.sDbnull(thuockho["sNgay_hethan"]);
                                row[KcbDonthuocChitiet.Columns.NgayHethan] = Convert.ToDateTime(thuockho[TThuockho.Columns.NgayHethan]);
                                row[KcbDonthuocChitiet.Columns.IdKho] = Utility.Int32Dbnull(cboStock.SelectedValue, -1);
                                row[TDmucKho.Columns.TenKho] = Utility.sDbnull(cboStock.Text, -1);
                                row[KcbDonthuocChitiet.Columns.DonviTinh] = txtDonViDung.Text;
                                row[DmucThuoc.Columns.HoatChat] = txtBietduoc.Text;
                                row[KcbDonthuocChitiet.Columns.ChidanThem] = txtChiDanThem.Text;
                                row[KcbDonthuocChitiet.Columns.MotaThem] = Utility.sDbnull(txtChiDanThem.Text);
                                row["mota_them_chitiet"] = Utility.sDbnull(txtChiDanDungThuoc.Text);
                                row[KcbDonthuocChitiet.Columns.CachDung] = Utility.sDbnull(txtCachDung.Text);
                                row[KcbDonthuocChitiet.Columns.SoluongDung] = Utility.sDbnull(txtSoLuongDung.Text);
                                row[KcbDonthuocChitiet.Columns.SolanDung] = Utility.sDbnull(txtSolan.Text);
                                row["ma_loaithuoc"] = txtdrugtypeCode.Text;
                                row[KcbDonthuocChitiet.Columns.TrangthaiThanhtoan] = 0;
                                row[KcbDonthuocChitiet.Columns.SttIn] = GetMaxSTT(m_dtDonthuocChitiet);
                                row[KcbDonthuocChitiet.Columns.TuTuc] = 0;
                                row[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
                                row[KcbDonthuocChitiet.Columns.MaDoituongKcb] = "DV";
                                row[KcbDonthuocChitiet.Columns.PhuthuDungtuyen] = 0;
                                row[KcbDonthuocChitiet.Columns.PhuthuTraituyen] = 0;
                                row[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
                                row[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
                                row[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
                                row[KcbDonthuocChitiet.Columns.BnhanChitra] = Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.GiaBan], 0);
                                row[KcbDonthuocChitiet.Columns.KieuBiendong] = thuockho["kieubiendong"];

                                row["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong])* Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.GiaBan], 0);
                                row["TT"] = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.GiaBan], 0) +
                                             Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu]));
                                row["TT_BHYT"] = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BhytChitra]);
                                row["TT_BN"] = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) * (Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BnhanChitra], 0) +
                                                Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu], 0));
                                row["TT_PHUTHU"] = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) *
                                                   Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu], 0);
                                row["TT_BN_KHONG_PHUTHU"] =
                                    Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) *
                                    Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BnhanChitra], 0);

                                errMsg_temp =
                                    KiemtraCamchidinhchungphieu(
                                        Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.IdThuoc], 0),
                                        Utility.sDbnull(row[DmucThuoc.Columns.TenThuoc], ""));
                                if (errMsg_temp != string.Empty)
                                {
                                    errMsg += errMsg_temp;
                                }
                                else
                                {
                                    m_dtDonthuocChitiet.Rows.Add(row);
                                    AddtoView(row, _soluong);
                                    list2.Add(GetNewItem(row));
                                }
                            }
                        }
                    }
                 
                    if (errMsg != string.Empty)
                    {
                        if (errMsg.Contains("Single-Service:"))
                        {
                            Utility.ShowMsg(
                                "Thuốc sau được đánh dấu không được phép kê chung đơn bất kỳ Thuốc nào. Đề nghị bạn kiểm tra lại:\n" +
                                Utility.DoTrim(errMsg.Replace("Single-Service:", "")));
                        }
                        else
                            Utility.ShowMsg(
                                "Các cặp Thuốc sau đã được thiết lập chống kê chung đơn. Đề nghị bạn kiểm tra lại:\n" +
                                errMsg);
                    }
                    else
                    {
                        PerformAction(list2.ToArray());
                        Utility.GotoNewRowJanus(grdPresDetail, KcbDonthuocChitiet.Columns.IdThuoc, txtDrugID.Text);
                        UpdateDataWhenChanged();
                    }
                    if (chkAutoSaveSotaydonthuoc.Checked)
                    {
                        cmdLuuchidan_Click(cmdLuuchidan, new EventArgs());
                    }
                    ClearControl();
                    txtdrug.Focus();
                    txtdrug.SelectAll();
                    m_dtDanhmucthuoc.DefaultView.RowFilter = "1=2";
                    m_dtDanhmucthuoc.AcceptChanges();
                    _log.Trace("______________End________________");
                }
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.ToString());
            }
            finally
            {
                cboStock.Enabled = false;
            }
        }

        private string KiemtraCamchidinhchungphieu(int id_thuoc, string ten_chitiet)
        {
            string _reval = "";
            string _tempt = "";
            var lstKey = new List<string>();
            string _key = "";
            //Kiểm tra dịch vụ đang thêm có phải là dạng Single-Service hay không?
            DataRow[] _arrSingle =
                m_dtDanhmucthuoc.Select(DmucThuoc.Columns.SingleService + "=1 AND " + DmucThuoc.Columns.IdThuoc + "=" +
                                        id_thuoc);
            if (_arrSingle.Length > 0 &&
                m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdThuoc + "<>" + id_thuoc).Length > 0)
            {
                return string.Format("Single-Service: {0}", ten_chitiet);
            }
            //Kiểm tra các dịch vụ đã thêm có cái nào là Single-Service hay không?
            List<int> lstID =
                m_dtDonthuocChitiet.AsEnumerable()
                    .Select(c => Utility.Int32Dbnull(c[KcbDonthuocChitiet.Columns.IdThuoc], 0))
                    .Distinct()
                    .ToList();
            EnumerableRowCollection<DataRow> q = from p in m_dtDanhmucthuoc.AsEnumerable()
                where Utility.ByteDbnull(p[DmucThuoc.Columns.SingleService], 0) == 1
                      && lstID.Contains(Utility.Int32Dbnull(p[DmucThuoc.Columns.IdThuoc], 0))
                select p;
            if (q.Any())
            {
                return string.Format("Single-Service: {0}",
                    Utility.sDbnull(q.FirstOrDefault()[DmucThuoc.Columns.TenThuoc], ""));
            }
            //Lấy các cặp cấm chỉ định chung cùng nhau
            DataRow[] arrDr =
                _mDtqheCamchidinhChungphieu.Select(QheCamchidinhChungphieu.Columns.IdDichvu + "=" + id_thuoc);
            DataRow[] arrDr1 =
                _mDtqheCamchidinhChungphieu.Select(QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung + "=" +
                                                   id_thuoc);
            foreach (DataRow dr in arrDr)
            {
                DataRow[] arrtemp =
                    m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" +
                                               Utility.sDbnull(
                                                   dr[QheCamchidinhChungphieu.Columns.IdDichvuCamchidinhchung]));
                if (arrtemp.Length > 0)
                {
                    foreach (DataRow dr1 in arrtemp)
                    {
                        _tempt = string.Empty;
                        _key = id_thuoc + "-" + Utility.sDbnull(dr1[KcbDonthuocChitiet.Columns.IdThuoc], "");
                        if (!lstKey.Contains(_key))
                        {
                            lstKey.Add(_key);
                            _tempt = string.Format("{0} - {1}", ten_chitiet,
                                Utility.sDbnull(dr1[DmucThuoc.Columns.IdThuoc], ""));
                        }
                        if (_tempt != string.Empty)
                            _reval += _tempt + "\n";
                    }
                }
            }
            foreach (DataRow dr in arrDr1)
            {
                DataRow[] arrtemp =
                    m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" +
                                               Utility.sDbnull(dr[QheCamchidinhChungphieu.Columns.IdDichvu]));
                if (arrtemp.Length > 0)
                {
                    foreach (DataRow dr1 in arrtemp)
                    {
                        _tempt = string.Empty;
                        _key = id_thuoc + "-" + Utility.sDbnull(dr1[KcbDonthuocChitiet.Columns.IdThuoc], "");
                        if (!lstKey.Contains(_key))
                        {
                            lstKey.Add(_key);
                            _tempt = string.Format("{0} - {1}", ten_chitiet,
                                Utility.sDbnull(dr1[DmucThuoc.Columns.TenThuoc], ""));
                        }
                        if (_tempt != string.Empty)
                            _reval += _tempt + "\n";
                    }
                }
            }
            return _reval;
        }

        private void AddQuantity(int id_thuoc, int id_thuockho, decimal newQuantity)
        {
            try
            {
                tu_tuc = chkTutuc.Checked ? 1 : 0;
                setMsg(lblMsg, "", false);
                if (CommonLoadDuoc.IsKiemTraTonKho(Utility.Int32Dbnull(cboStock.SelectedValue, 0)))
                {
                    decimal num = CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(cboStock.SelectedValue),
                        id_thuoc, id_thuockho,
                        Utility.Int32Dbnull(
                            THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1),
                        0);
                    if (newQuantity > num)
                    {
                        Utility.ShowMsg(
                            "Số lượng thuốc cấp phát vượt quá số lượng thuốc trong kho. Mời bạn kiểm tra lại",
                            "Cảnh báo", MessageBoxIcon.Hand);
                        txtSoluong.Focus();
                        return;
                    }
                }
                DataTable listdata =
                    new XuatThuoc().GetObjThuocKhoCollection(Utility.Int32Dbnull(cboStock.SelectedValue, 0), id_thuoc,
                        id_thuockho, newQuantity, 1, 0, 0, 0);
                var list2 = new List<KcbDonthuocChitiet>();
                foreach (DataRow thuockho in listdata.Rows)
                {
                    decimal _soluong = Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.SoLuong], 0);
                    if (_soluong > 0)
                    {
                        DataRow[] rowArray =
                            m_dtDonthuocChitiet.Select(TThuockho.Columns.IdThuockho + "=" +
                                                       Utility.sDbnull(thuockho[TThuockho.Columns.IdThuockho]));
                        if (rowArray.Length > 0)
                        {
                            rowArray[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) + _soluong;
                            newQuantity -= _soluong;
                            rowArray[0]["TT_KHONG_PHUTHU"] =
                                Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.DonGia]);
                            rowArray[0]["TT"] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                                (Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.DonGia]) +
                                                 Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.PhuThu]));
                            rowArray[0]["TT_BHYT"] =
                                Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.BhytChitra]);
                            rowArray[0]["TT_BN"] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                                   (Utility.DecimaltoDbnull(
                                                       rowArray[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) +
                                                    Utility.DecimaltoDbnull(
                                                        rowArray[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
                            rowArray[0]["TT_PHUTHU"] =
                                Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
                            rowArray[0]["TT_BN_KHONG_PHUTHU"] =
                                Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
                            AddtoView(rowArray[0], _soluong);
                            list2.Add(GetNewItem(rowArray[0]));
                        }
                        else
                        {
                            byte? nullable;
                            DataRow row = m_dtDonthuocChitiet.NewRow();
                            string donviTinh = "";
                            string chidanThem = "";
                            string motaThem = "";
                            string cachDung = "";
                            string soluongDung = "";
                            string solanDung = "";
                            string tenthuoc = "";
                            string str8 = "";
                            string hoatchat = "";
                            GetInfor(id_thuoc, ref tenthuoc, ref str8, ref hoatchat, ref donviTinh, ref chidanThem,
                                ref motaThem, ref cachDung, ref soluongDung, ref solanDung);
                            txtDrugID.Text = id_thuoc.ToString();
                            txtDrugID_TextChanged(txtDrugID, new EventArgs());
                            row[DmucThuoc.Columns.TenThuoc] = Utility.sDbnull(txtDrug_Name.Text, "");
                            row[KcbDonthuocChitiet.Columns.SoLuong] = _soluong;
                            row[KcbDonthuocChitiet.Columns.PhuThu] = 0;
                                // !this.Giathuoc_quanhe ? 0M : Utility.DecimaltoDbnull(this.txtSurcharge.Text, 0);
                            row[KcbDonthuocChitiet.Columns.IdThuoc] = id_thuoc;
                            row[KcbDonthuocChitiet.Columns.IdDonthuoc] = IdDonthuoc;
                            row["IsNew"] = 1;
                            row[KcbDonthuocChitiet.Columns.IdThuockho] =
                                Utility.Int64Dbnull(thuockho[TThuockho.Columns.IdThuockho], 0);
                            row[KcbDonthuocChitiet.Columns.GiaNhap] =
                                Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.GiaNhap], 0);
                            row[KcbDonthuocChitiet.Columns.GiaBan] =
                                Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.GiaBan], 0);
                            row[KcbDonthuocChitiet.Columns.GiaBhyt] =
                                Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.GiaBhyt], 0);
                            row[KcbDonthuocChitiet.Columns.Vat] =
                                Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.Vat], 0);
                            row[KcbDonthuocChitiet.Columns.SoLo] = Utility.sDbnull(thuockho[TThuockho.Columns.SoLo], "");
                            row[KcbDonthuocChitiet.Columns.MaNhacungcap] =
                                Utility.sDbnull(thuockho[TThuockho.Columns.MaNhacungcap], "");
                            row["ten_donvitinh"] = txtDonViDung.Text;
                            row["sNgay_hethan"] = Utility.sDbnull(thuockho["sNgay_hethan"]);
                            row[KcbDonthuocChitiet.Columns.NgayHethan] = thuockho[TThuockho.Columns.NgayHethan];
                            row[KcbDonthuocChitiet.Columns.IdKho] = Utility.Int32Dbnull(cboStock.SelectedValue, -1);
                            row[TDmucKho.Columns.TenKho] = Utility.sDbnull(cboStock.Text, -1);
                            row[KcbDonthuocChitiet.Columns.DonviTinh] = donviTinh;
                            row[DmucThuoc.Columns.HoatChat] = hoatchat;
                            row[KcbDonthuocChitiet.Columns.ChidanThem] = chidanThem;
                            row["mota_them_chitiet"] = chidanThem;
                            row[KcbDonthuocChitiet.Columns.MotaThem] = motaThem;
                            row[KcbDonthuocChitiet.Columns.CachDung] = cachDung;
                            row[KcbDonthuocChitiet.Columns.SoluongDung] = soluongDung;
                            row[KcbDonthuocChitiet.Columns.SolanDung] = solanDung;
                            row["ma_loaithuoc"] = txtdrugtypeCode.Text;
                            row[KcbDonthuocChitiet.Columns.TrangthaiThanhtoan] = 0;
                            row[KcbDonthuocChitiet.Columns.SttIn] = GetMaxSTT(m_dtDonthuocChitiet);
                            row[KcbDonthuocChitiet.Columns.TuTuc] = 0;
                            row[KcbDonthuocChitiet.Columns.DonGia] = (APDUNG_GIATHUOC_DOITUONG || Giathuoc_quanhe)
                                ? Utility.DecimaltoDbnull(txtPrice.Text, 0)
                                : Utility.DecimaltoDbnull(thuockho[TThuockho.Columns.GiaBan], 0);
                            row[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
                            row[KcbDonthuocChitiet.Columns.MaDoituongKcb] = "DV";
                            row[KcbDonthuocChitiet.Columns.PtramBhyt] = 0;
                            row[KcbDonthuocChitiet.Columns.BhytChitra] = 0;
                            row[KcbDonthuocChitiet.Columns.BnhanChitra] =
                                Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia], 0);
                            row["TT_KHONG_PHUTHU"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong])*
                                                     Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia]);
                            row["TT"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong])*
                                        (Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia]) +
                                         Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu]));
                            row["TT_BHYT"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong])*
                                             Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BhytChitra]);
                            row["TT_BN"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong])*
                                           (Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BnhanChitra], 0) +
                                            Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu], 0));
                            row["TT_PHUTHU"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong])*
                                               Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu], 0);
                            row["TT_BN_KHONG_PHUTHU"] = Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SoLuong])*
                                                        Utility.DecimaltoDbnull(
                                                            row[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
                            m_dtDonthuocChitiet.Rows.Add(row);
                            decimal num4 = newQuantity - _soluong;
                            AddtoView(row, (num4 > 0) ? _soluong : newQuantity);
                            list2.Add(GetNewItem(row));
                        }
                    }
                }
                //this.PerformAction(list2.ToArray());
                Utility.GotoNewRowJanus(grdPresDetail, KcbDonthuocChitiet.Columns.IdThuoc, txtDrugID.Text);
                UpdateDataWhenChanged();
                ClearControl();
                txtdrug.Focus();
                txtdrug.SelectAll();
                m_dtDanhmucthuoc.DefaultView.RowFilter = "1=2";
                m_dtDanhmucthuoc.AcceptChanges();
            }
            catch (Exception exception)
            {
                if (globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(exception.ToString());
                }
            }
        }

        private void AddtoView(DataRow newDr, decimal newQuantity)
        {
            DataRow[] rowArray =
                m_dtDonthuocChitiet_View.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" +
                                                Utility.sDbnull(newDr[KcbDonthuocChitiet.Columns.IdThuoc], "-1") +
                                                "AND " + KcbDonthuocChitiet.Columns.DonGia + "=" +
                                                Utility.sDbnull(newDr[KcbDonthuocChitiet.Columns.DonGia], "-1"));
            if (rowArray.Length <= 0)
            {
                m_dtDonthuocChitiet_View.ImportRow(newDr);
            }
            else
            {
                rowArray[0][KcbDonthuocChitiet.Columns.SoLuong] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong], 0) + newQuantity;
                rowArray[0][KcbDonthuocChitiet.Columns.SluongMua] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SluongMua], 0) + newQuantity;
                rowArray[0]["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                                 Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.DonGia]);
                rowArray[0]["TT"] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                    (Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.DonGia]) +
                                     Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.PhuThu]));
                rowArray[0]["TT_BHYT"] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                         Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.BhytChitra]);
                rowArray[0]["TT_BN"] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                       (Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) +
                                        Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.PhuThu], 0));
                rowArray[0]["TT_PHUTHU"] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                           Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
                rowArray[0]["TT_BN_KHONG_PHUTHU"] =
                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                    Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
                rowArray[0][KcbDonthuocChitiet.Columns.SttIn] = Math.Min(Utility.Int32Dbnull(newDr[KcbDonthuocChitiet.Columns.SttIn], 0),
                        Utility.Int32Dbnull(rowArray[0][KcbDonthuocChitiet.Columns.SttIn], 0));
                m_dtDonthuocChitiet_View.AcceptChanges();
            }
        }


        private void AutoloadSaveAndPrintConfig()
        {
            try
            {
                AllowTextChanged = false;
                PropertyLib._MayInProperties.InDonthuocsaukhiluu = chkSaveAndPrint.Checked;
                PropertyLib.SaveProperty(PropertyLib._MayInProperties);
            }
            catch
            {
            }
            finally
            {
                AllowTextChanged = true;
            }
        }

        private void BindDoctorAssignInfo()
        {
            try
            {
                DataTable data = THU_VIEN_CHUNG.LaydanhsachBacsi(-1, 0);
                txtBacsi.Init(data,
                    new List<string>
                    {
                        DmucNhanvien.Columns.IdNhanvien,
                        DmucNhanvien.Columns.MaNhanvien,
                        DmucNhanvien.Columns.TenNhanvien
                    });
                if (globalVariables.gv_intIDNhanvien <= 0)
                {
                    txtBacsi.SetId(-1);
                }
                else
                {
                    txtBacsi.SetId(globalVariables.gv_intIDNhanvien);
                }
            }
            catch (Exception)
            {
            }
        }

        private void CauHinh()
        {
            if (PropertyLib._ThamKhamProperties != null)
            {
                cboA4.Text = (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4) ? "A4" : "A5";
            }
            chkAutoPaymentAfterSave.Checked = PropertyLib._QuaythuocProperties.Tudongthanhtoan;
            chkAutoSaveSotaydonthuoc.Checked = PropertyLib._QuaythuocProperties.TuDongLuusotay;
            chkBoquachidanthem.Checked = PropertyLib._QuaythuocProperties.BoquaChidanthem;
            chkThoatsaukhiluu.Checked = PropertyLib._QuaythuocProperties.CloseAfterSave;
            chkAskbeforeDeletedrug.Checked = PropertyLib._QuaythuocProperties.QuestionDelete;
            cboPrintPreview.SelectedIndex = PropertyLib._MayInProperties.PreviewInDonthuoc ? 0 : 1;
            cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
            if (PropertyLib._ThamKhamProperties != null)
            {
                pnlPrint.Visible = PropertyLib._ThamKhamProperties.ChophepIndonthuoc;
                chkSaveAndPrint.Checked = PropertyLib._MayInProperties.InDonthuocsaukhiluu;
                chkHienthithuoctheonhom.Checked = PropertyLib._ThamKhamProperties.Hienthinhomthuoc;
                globalVariables.KHOKEDON = PropertyLib._ThamKhamProperties.IDKho;
            }
            txtChiDanThem.TabStop = !PropertyLib._QuaythuocProperties.BoquaChidanthem;
            ModifyButton();
        }

        private void cboA4_SelectedIndexChanged(object sender, EventArgs e)
        {
            PropertyLib._MayInProperties.CoGiayInDonthuoc = (cboA4.SelectedIndex == 0) ? Papersize.A4 : Papersize.A5;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

        private void cboLaserPrinters_SelectedIndexChanged(object sender, EventArgs e)
        {
            SaveDefaultPrinter();
        }

        private void cboPrintPreview_SelectedIndexChanged(object sender, EventArgs e)
        {
            PropertyLib._MayInProperties.PreviewInDonthuoc = cboPrintPreview.SelectedIndex == 0;
            PropertyLib.SaveProperty(PropertyLib._MayInProperties);
        }

        private void cboStock_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if ((blnHasLoaded && (cboStock.Items.Count > 0)) &&
                    ((cboStock.SelectedValue == null) || (cboStock.SelectedValue.ToString() != "-1")))
                {
                    globalVariables.KHOKEDON = Utility.Int32Dbnull(cboStock.SelectedValue, -1);
                    PropertyLib._ThamKhamProperties.IDKho = globalVariables.KHOKEDON;
                    PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
                    int num = Utility.Int32Dbnull(cboStock.SelectedValue, -1);
                    if ((num > 0) && (blnHasLoaded && (cboStock.Items.Count > 0)))
                    {
                        m_dtDanhmucthuoc = _KEDONTHUOC.LayThuoctrongkhokedon(num, "THUOC", "DV", 0, 0,
                            globalVariables.MA_KHOA_THIEN);
                        ProcessData();
                        TDmucKho kho = ReadOnlyRecord<TDmucKho>.FetchByID(num);
                        rowFilter = "1=1";
                        txtdrug.AllowedSelectPrice = Utility.Byte2Bool(kho.ChophepChongia.Value);
                        txtdrug.dtData = m_dtDanhmucthuoc;
                        txtdrug.ChangeDataSource();
                        txtdrug.Focus();
                        txtdrug.SelectAll();
                    }
                }
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
        }

        private void ChiDanThuoc()
        {
            string containGuide = GetContainGuide();
            txtChiDanDungThuoc.Text = containGuide;
        }

        private void chkAskbeforeDeletedrug_CheckedChanged(object sender, EventArgs e)
        {
            PropertyLib._ThamKhamProperties.Hoitruockhixoathuoc = chkAskbeforeDeletedrug.Checked;
            PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
        }

        private void chkHienthithuoctheonhom_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                PropertyLib._ThamKhamProperties.Hienthinhomthuoc = chkHienthithuoctheonhom.Checked;
                PropertyLib.SaveProperty(PropertyLib._ThamKhamProperties);
                grdPresDetail.RootTable.Groups.Clear();
                if (chkHienthithuoctheonhom.Checked)
                {
                    GridEXColumn column = grdPresDetail.RootTable.Columns["ma_loaithuoc"];
                    var group = new GridEXGroup(column)
                    {
                        GroupPrefix = "Loại thuốc: "
                    };
                    grdPresDetail.RootTable.Groups.Add(group);
                }
            }
            catch
            {
            }
        }

        private void chkNgayTaiKham_CheckedChanged(object sender, EventArgs e)
        {
            dtNgayKhamLai.Enabled = chkNgayTaiKham.Checked;
        }

        private void chkSaveAndPrint_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                PropertyLib._MayInProperties.InDonthuocsaukhiluu = chkSaveAndPrint.Checked;
                PropertyLib.SaveProperty(PropertyLib._MayInProperties);
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi khi lưu trạng th\x00e1i-->" + exception.Message);
            }
        }

        private void ClearControl()
        {
            foreach (Control control in pnlKedon.Controls)
            {
                if (control is EditBox)
                {
                    ((EditBox) control).Clear();
                }
                if (control is TextBox)
                {
                    ((TextBox) control).Clear();
                }
                txtSoluong.Text = "1";
                txtChiDanDungThuoc.Clear();
            }
            ModifyButton();
        }

        private void cmdAddDetail_Click(object sender, EventArgs e)
        {
            AddPreDetail();
            
            Manual = true;
        }

        private void cmdCauHinh_Click(object sender, EventArgs e)
        {
            new frm_Properties(PropertyLib._ThamKhamProperties).ShowDialog();
            CauHinh();
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            try
            {
                setMsg(lblMsg, "", false);
                if (grdPresDetail.GetCheckedRows().Length <= 0)
                {
                    setMsg(lblMsg, "Bạn phải chọn thuốc để xóa", true);
                    grdPresDetail.Focus();
                }
                else
                {
                    int num;
                    string s = "";
                    foreach (GridEXRow row in grdPresDetail.GetCheckedRows())
                    {
                        num = Utility.Int32Dbnull(row.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
                        if ((num > 0) &&
                            (new Select().From(KcbDonthuocChitiet.Schema)
                                .Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc)
                                .IsEqualTo(num)
                                .And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan)
                                .IsEqualTo(1)
                                .GetRecordCount() > 0))
                        {
                            setMsg(lblMsg, "Bản ghi đã thanh toán, bạn không thể xóa", true);
                            grdPresDetail.Focus();
                            return;
                        }
                    }
                    if (!PropertyLib._QuaythuocProperties.QuestionDelete ||
                        Utility.AcceptQuestion("Bạn Có muốn xóa các thuốc đang chọn hay không?", "thông báo xóa", true))
                    {
                        foreach (GridEXRow row in grdPresDetail.GetCheckedRows())
                        {
                            List<int> vals =
                                 this.GetIdChitiet(
                         Utility.Int32Dbnull(
                            row.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1),
                         Utility.DecimaltoDbnull(
                             row.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, -1), ref s);
                            num = Utility.Int32Dbnull(row.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
                            if (num > 0)
                            {
                                _KEDONTHUOC.XoaChitietDonthuoc(num);
                            }
                            row.Delete();
                            this.DeletefromDatatable(vals);
                            grdPresDetail.UpdateData();
                            m_dtDonthuocChitiet.AcceptChanges();
                        }
                       
                        m_dtDonthuocChitiet.AcceptChanges();
                        m_blnCancel = true;
                        UpdateDataWhenChanged();
                    }
                }
            }
            catch (Exception exception)
            {
                
                    Utility.ShowMsg(exception.ToString());
            }
        }
       
        private void cmdDonThuocDaKe_Click(object sender, EventArgs e)
        {
            try
            {
            }
            catch (Exception exception)
            {
                if (globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(exception.ToString());
                }
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            base.Close();
        }


        private void cmdPrintPres_Click(object sender, EventArgs e)
        {
            cmdPrintPres.Enabled = false;
            cmdSavePres.PerformClick();
            PrintPres(Utility.Int32Dbnull(txtPres_ID.Text));
            cmdPrintPres.Enabled = true;
        }

        private void cmdSavePres_Click(object sender, EventArgs e)
        {
            try
            {
                cmdSavePres.Enabled = false;
                isSaved = true;
                if (grdPresDetail.RowCount <= 0)
                {
                    setMsg(lblMsg, "Bạn cần kê ít nhất một chi tiết thuốc trong đơn", true);
                    txtdrug.Focus();
                    txtdrug.SelectAll();
                }
                else
                {
                    List<KcbDonthuocChitiet> changedData = GetChangedData();
                    if (changedData == null) return;
                    PerformAction(changedData.ToArray());
                }
                
                if (PropertyLib._QuaythuocProperties.Tudongthanhtoan && _OnPayment != null)
                {
                    m_blnCancel = true;
                    if (_OnPayment != null) _OnPayment(objBenhnhan.IdBenhnhan);
                }
              
                Manual = false;
                hasChanged = false;
                if (PropertyLib._QuaythuocProperties.CloseAfterSave)
                {
                    Close();
                }
            }
            catch (Exception ex)
            {
                cmdSavePres.Enabled = true;
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        private void cmdUpdateChiDan_Click(object sender, EventArgs e)
        {
            UpdateChiDanThem();
        }
        private KcbDonthuoc CreateNewPres()
        {
            var donthuoc = new KcbDonthuoc
            {
                MaLuotkham = "",
                IdBenhnhan = -1,
                MaKhoaThuchien = globalVariables.MA_KHOA_THIEN
            };

            if (chktaikham.Checked)
            {
                donthuoc.NgayTaikham = dtpNgaytaikham.Value;
            }
            else
            {
                donthuoc.NgayTaikham = null;
            }
            donthuoc.NgayKedon = dtpCreatedDate.Value;
            donthuoc.MaDoituongKcb = "DV";
            donthuoc.TenDonthuoc = "Đơn thuốc tại quầy";
            donthuoc.IdPhongkham = -1;
            donthuoc.IdGiuongNoitru = -1;
            donthuoc.IdKhoadieutri = globalVariables.idKhoatheoMay;
            donthuoc.TrangthaiThanhtoan = 0;
            donthuoc.IdBacsiChidinh = Utility.Int16Dbnull(txtBacsi.MyID, -1);
            donthuoc.TrangThai = 0;
            donthuoc.NguoiTao = globalVariables.UserName;
            donthuoc.NgayTao = globalVariables.SysDate;
            donthuoc.IdDonthuocthaythe = -1;
            donthuoc.IdKham = id_kham;
            donthuoc.NgayTao = globalVariables.SysDate;
            donthuoc.NguoiTao = globalVariables.UserName;
            donthuoc.Noitru = Noi_tru;
            donthuoc.TaiKham = txtdoanbenh.Text;
            donthuoc.LoidanBacsi = txtdando.Text;
            donthuoc.KieuDonthuoc = 2; //0= Đơn thuốc thường;1= Đơn thuốc bổ sung;2=Đơn thuốc tại quầy;3=Đơn tiêm chủng
            donthuoc.KieuThuocvattu = KIEU_THUOC_VT;
            if (m_enAct == action.Update)
            {
                donthuoc.IdDonthuoc = Utility.Int32Dbnull(txtPres_ID.Text, -1);
            }
            if (m_enAct == action.Update)
            {
                donthuoc.NguoiSua = globalVariables.UserName;
                donthuoc.NgaySua = globalVariables.SysDate;
            }
            return donthuoc;
        }

        private void CreateViewTable()
        {
            try
            {
                m_dtDonthuocChitiet_View = m_dtDonthuocChitiet.Clone();
                foreach (DataRow row in m_dtDonthuocChitiet.Rows)
                {
                    row["CHON"] = 0;
                    DataRow[] rowArray =
                        m_dtDonthuocChitiet_View.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" +
                                                        Utility.sDbnull(row[KcbDonthuocChitiet.Columns.IdThuoc], "-1") +
                                                        "AND " + KcbDonthuocChitiet.Columns.DonGia + "=" +
                                                        Utility.sDbnull(row[KcbDonthuocChitiet.Columns.DonGia], "-1"));
                    if (rowArray.Length <= 0)
                    {
                        row["TT_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) *
                                                 Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia]);
                        row["TT"] = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) *
                                    (Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.DonGia]) +
                                     Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu]));
                        row["TT_BHYT"] = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) *
                                         Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BhytChitra]);
                        row["TT_BN"] = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) *
                                       (Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.BnhanChitra], 0) +
                                        Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu], 0));
                        row["TT_PHUTHU"] = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) *
                                           Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.PhuThu], 0);
                        row["TT_BN_KHONG_PHUTHU"] = Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong]) *
                                                    Utility.DecimaltoDbnull(
                                                        row[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
                        m_dtDonthuocChitiet_View.ImportRow(row);
                    }
                    else
                    {
                        rowArray[0][KcbDonthuocChitiet.Columns.SoLuong] =
                            Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong], 0) +
                            Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong], 0);
                        rowArray[0]["TT_KHONG_PHUTHU"] =
                            Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                            Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.DonGia]);
                        rowArray[0]["TT"] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                            (Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.DonGia]) +
                                             Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.PhuThu]));
                        rowArray[0]["TT_BHYT"] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                                 Utility.DecimaltoDbnull(
                                                     rowArray[0][KcbDonthuocChitiet.Columns.BhytChitra]);
                        rowArray[0]["TT_BN"] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                               (Utility.DecimaltoDbnull(
                                                   rowArray[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0) +
                                                Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.PhuThu],
                                                    0));
                        rowArray[0]["TT_PHUTHU"] = Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                                                   Utility.DecimaltoDbnull(
                                                       rowArray[0][KcbDonthuocChitiet.Columns.PhuThu], 0);
                        rowArray[0]["TT_BN_KHONG_PHUTHU"] =
                            Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoLuong]) *
                            Utility.DecimaltoDbnull(rowArray[0][KcbDonthuocChitiet.Columns.BnhanChitra], 0);
                        rowArray[0][KcbDonthuocChitiet.Columns.SttIn] =
                            Math.Min(Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.SttIn], 0),
                                Utility.Int32Dbnull(rowArray[0][KcbDonthuocChitiet.Columns.SttIn], 0));
                        m_dtDonthuocChitiet_View.AcceptChanges();
                    }
                }
                m_dtDonthuocChitiet_View.AcceptChanges();
                Utility.SetDataSourceForDataGridEx_Basic(grdPresDetail, m_dtDonthuocChitiet_View, false, true, "1=1",
                    KcbDonthuocChitiet.Columns.SttIn);
            }
            catch
            {
            }
        }

        private void DeletefromDatatable(List<int> lstIdChitietDonthuoc)
        {
            Func<DataRow, bool> predicate = null;
            try
            {
                if (predicate == null)
                {
                    predicate =
                        q =>
                            lstIdChitietDonthuoc.Contains(
                                Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]));
                }
                DataRow[] rowArray =
                    m_dtDonthuocChitiet.Select("1=1").AsEnumerable().Where(predicate).ToArray<DataRow>();
                for (int i = 0; i <= (rowArray.Length - 1); i++)
                {
                    m_dtDonthuocChitiet.Rows.Remove(rowArray[i]);
                }
                m_dtDonthuocChitiet.AcceptChanges();
            }
            catch
            {
            }
        }

        private void DeletefromDatatable(List<int> lstDeleteId, int lastdetailid, decimal soluong)
        {
            Func<DataRow, bool> predicate = null;
            Func<DataRow, bool> func2 = null;
            try
            {
                int num;
                if (predicate == null)
                {
                    predicate =
                        q => Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc]) == lastdetailid;
                }
                DataRow[] rowArray =
                    m_dtDonthuocChitiet.Select("1=1").AsEnumerable().Where(predicate).ToArray<DataRow>();
                for (num = 0; num <= (rowArray.Length - 1); num++)
                {
                    if (soluong <= 0)
                    {
                        m_dtDonthuocChitiet.Rows.Remove(rowArray[num]);
                    }
                    else
                    {
                        rowArray[num][KcbDonthuocChitiet.Columns.SoLuong] = soluong;
                    }
                }
                if (func2 == null)
                {
                    func2 =
                        q =>
                            lstDeleteId.Contains(Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc], 0));
                }
                rowArray = m_dtDonthuocChitiet.Select("1=1").AsEnumerable().Where(func2).ToArray<DataRow>();
                for (num = 0; num <= (rowArray.Length - 1); num++)
                {
                    m_dtDonthuocChitiet.Rows.Remove(rowArray[num]);
                }
                m_dtDonthuocChitiet.AcceptChanges();
            }
            catch
            {
            }
        }


        private void DSACH_ICD(EditBox tEditBox, string LOAITIMKIEM, int CP)
        {
            try
            {
                Selected = false;
                string filterExpression = "";
                if (LOAITIMKIEM.ToUpper() == DmucChung.Columns.Ten)
                {
                    filterExpression = " Disease_Name like '%" + tEditBox.Text + "%' OR FirstChar LIKE '%" +
                                       tEditBox.Text + "%'";
                }
                else if (LOAITIMKIEM == DmucChung.Columns.Ma)
                {
                    filterExpression = DmucBenh.Columns.MaBenh + " LIKE '%" + tEditBox.Text + "%'";
                }
                DataRow[] source = dt_ICD.Select(filterExpression);
                if (source.Length == 1)
                {
                    if (CP == 0)
                    {
                        txtMaBenhChinh.Text = "";
                        txtMaBenhChinh.Text = Utility.sDbnull(source[0][DmucBenh.Columns.MaBenh], "");
                        hasMorethanOne = false;
                        txtMaBenhChinh_TextChanged(txtMaBenhChinh, new EventArgs());
                        txtMaBenhChinh.Focus();
                    }
                    else if (CP == 1)
                    {
                        txtMaBenhphu.Text = Utility.sDbnull(source[0][DmucBenh.Columns.MaBenh], "");
                        hasMorethanOne = false;
                        txtMaBenhphu_TextChanged(txtMaBenhphu, new EventArgs());
                        txtMaBenhphu_KeyDown(txtMaBenhphu, new KeyEventArgs(Keys.Enter));
                        Selected = false;
                    }
                }
                else if (source.Length > 1)
                {
                    var h_icd = new frm_DanhSach_ICD(CP)
                    {
                        dt_ICD = source.CopyToDataTable()
                    };
                    h_icd.ShowDialog();
                    if (!h_icd.has_Cancel)
                    {
                        List<GridEXRow> lstSelectedRows = h_icd.lstSelectedRows;
                        if (CP == 0)
                        {
                            isLike = false;
                            txtMaBenhChinh.Text = "";
                            txtMaBenhChinh.Text =
                                Utility.sDbnull(lstSelectedRows[0].Cells[DmucBenh.Columns.MaBenh].Value, "");
                            hasMorethanOne = false;
                            txtMaBenhChinh_TextChanged(txtMaBenhChinh, new EventArgs());
                            txtMaBenhChinh_KeyDown(txtMaBenhChinh, new KeyEventArgs(Keys.Enter));
                            Selected = false;
                        }
                        else if (CP == 1)
                        {
                            if (lstSelectedRows.Count == 1)
                            {
                                isLike = false;
                                txtMaBenhphu.Text = "";
                                txtMaBenhphu.Text =
                                    Utility.sDbnull(lstSelectedRows[0].Cells[DmucBenh.Columns.MaBenh].Value, "");
                                hasMorethanOne = false;
                                txtMaBenhphu_TextChanged(txtMaBenhphu, new EventArgs());
                                txtMaBenhphu_KeyDown(txtMaBenhphu, new KeyEventArgs(Keys.Enter));
                                Selected = false;
                            }
                            else
                            {
                                foreach (GridEXRow row in lstSelectedRows)
                                {
                                    isLike = false;
                                    txtMaBenhphu.Text = "";
                                    txtMaBenhphu.Text = Utility.sDbnull(row.Cells[DmucBenh.Columns.MaBenh].Value, "");
                                    hasMorethanOne = false;
                                    txtMaBenhphu_TextChanged(txtMaBenhphu, new EventArgs());
                                    txtMaBenhphu_KeyDown(txtMaBenhphu, new KeyEventArgs(Keys.Enter));
                                    Selected = false;
                                }
                                hasMorethanOne = true;
                            }
                        }
                        tEditBox.Focus();
                    }
                    else
                    {
                        hasMorethanOne = true;
                        tEditBox.Focus();
                    }
                }
                else
                {
                    hasMorethanOne = true;
                    tEditBox.SelectAll();
                }
            }
            catch
            {
            }
            finally
            {
                isLike = true;
            }
        }

        private void frm_KE_DONTHUOC_BN_NEW_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isSaved)
            {
                List<KcbDonthuocChitiet> changedData = GetChangedData();
                if (((changedData != null) && (changedData.Count > 0)) &&
                    Utility.AcceptQuestion(
                        "Bạn đã thay đổi đơn thuốc nhưng chưa lưu lại. Bạn Có muốn lưu đơn thuốc trước khi tho\x00e1t hay không? Nhấn Yes để lưu đơn thuốc. Nhấn No để không lưu đơn thuốc",
                        "Cảnh báo", true))
                {
                    cmdSavePres_Click(cmdSavePres, new EventArgs());
                }
            }
            Utility.FreeLockObject(m_strMaluotkham);
            //Trả lại mã lượt khám nếu chưa được dùng đến
            ResetLuotkham();
        }
        void ResetLuotkham()
        {
            new Update(KcbDmucLuotkham.Schema)
                      .Set(KcbDmucLuotkham.Columns.TrangThai).EqualTo(0)
                      .Set(KcbDmucLuotkham.Columns.UsedBy).EqualTo(DBNull.Value)
                      .Set(KcbDmucLuotkham.Columns.StartTime).EqualTo(DBNull.Value)
                      .Set(KcbDmucLuotkham.Columns.EndTime).EqualTo(null)
                      .Where(KcbDmucLuotkham.Columns.MaLuotkham).IsEqualTo(m_strMaluotkham)
                      .And(KcbDmucLuotkham.Columns.TrangThai).IsEqualTo(1)
                      .And(KcbDmucLuotkham.Columns.UsedBy).IsEqualTo(globalVariables.UserName)
                      .And(KcbDmucLuotkham.Columns.Nam).IsEqualTo(globalVariables.SysDate.Year).Execute();
        }
        private void AutoFindLastExamandFetchIntoControls(string patientId, string sobhyt, string noiDangky)
        {
            try
            {
                if (!Utility.CheckLockObject(m_strMaluotkham, "Tiếp đón", "TD"))
                    return;
                SqlQuery sqlQuery = new Select().From(KcbLuotkham.Schema)
                    .Where(KcbLuotkham.Columns.IdBenhnhan).IsEqualTo(patientId);
                sqlQuery.OrderDesc(KcbLuotkham.Columns.NgayTiepdon);
                var objLuotkham = sqlQuery.ExecuteSingle<KcbLuotkham>();
                if (objLuotkham != null)
                {
                    txtMaBN.Text = patientId;
                    txtMaLankham.Text = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM((byte)( 0));
                    m_strMaluotkham = txtMaLankham.Text;
                    AllowTextChanged = false;
                    LoadThongtinBenhnhan();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void LoadThongtinBenhnhan()
        {
              objBenhnhan = KcbDanhsachBenhnhan.FetchByID(txtMaBN.Text);
            if (objBenhnhan != null)
            {
                txtMaBN.Text = Utility.sDbnull(objBenhnhan.IdBenhnhan);
                txtTEN_BN.Text = Utility.sDbnull(objBenhnhan.TenBenhnhan);
                txtPhone.Text = Utility.sDbnull(objBenhnhan.DienThoai);
                txtDiachi._Text = Utility.sDbnull(objBenhnhan.DiaChi);
                txtnguoilienhe.Text = Utility.sDbnull(objBenhnhan.NguoiLienhe);
                txtNgheNghiep._Text = Utility.sDbnull(objBenhnhan.NgheNghiep);
                _allowAgeChanged = false;
                if (objBenhnhan.NgaySinh != null) dtpBOD.Value = objBenhnhan.NgaySinh.Value;
                else if (objBenhnhan.NamSinh != null) dtpBOD.Value = new DateTime((int) objBenhnhan.NamSinh, 1, 1);
                cboPatientSex.SelectedIndex = Utility.GetSelectedIndex(cboPatientSex, Utility.sDbnull(objBenhnhan.IdGioitinh));
               
            }
        }
        private void FindPatient(string patientID)
        {
            try
            {
                QueryCommand cmd = KcbDanhsachBenhnhan.CreateQuery().BuildCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandSql =
                    "Select id_benhnhan,ten_benhnhan,gioi_tinh from kcb_danhsach_benhnhan where id_benhnhan like '%" +
                    patientID + "%'";

                DataTable temdt = DataService.GetDataSet(cmd).Tables[0];
                if (temdt.Rows.Count == 1)
                {
                    AutoFindLastExamandFetchIntoControls(temdt.Rows[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), string.Empty, string.Empty);
                }
                else //Show dialog for select
                {
                    DataRow[] arrDr = temdt.Select("id_benhnhan=" + patientID);
                    if (arrDr.Length == 1)
                        AutoFindLastExamandFetchIntoControls(arrDr[0][KcbDanhsachBenhnhan.Columns.IdBenhnhan].ToString(), string.Empty, string.Empty);
                    else
                    {
                        var _ChonBN = new frm_CHON_BENHNHAN();
                        _ChonBN.temdt = temdt;
                        _ChonBN.ShowDialog();
                        if (!_ChonBN.mv_bCancel)
                        {
                            AutoFindLastExamandFetchIntoControls(_ChonBN.Patient_ID, string.Empty, string.Empty);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("FindPatient().Exception-->" + ex.Message);
            }
        }
        private bool isAutoFinding;
        private void frm_KE_DONTHUOC_BN_NEW_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F11)
            {
                Utility.ShowMsg(base.ActiveControl.Name);
            }
            else if (e.KeyCode == Keys.F4 || (e.Control && e.KeyCode == Keys.P))
            {
                cmdPrintPres.PerformClick();
            }
            else if (e.KeyCode == Keys.S && e.Control)
            {
                cmdSavePres.PerformClick();
            }
            else if (e.KeyCode == Keys.F2)
            {
                txtdrug.Focus();
                txtdrug.SelectAll();
            }
            else if (e.KeyCode == Keys.F3 && this.ActiveControl != null && this.ActiveControl.Name == txtPhone.Name)
            {
                frm_DSACH_BN_TKIEM Timkiem_Benhnhan = new frm_DSACH_BN_TKIEM("ALL");
                Timkiem_Benhnhan.AutoSearch = true;
                Timkiem_Benhnhan.FillAndSearchData(false, "", "", Utility.DoTrim(txtTEN_BN.Text), "", txtPhone.Text.Trim(), "-1");
                if (Timkiem_Benhnhan.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    isAutoFinding = true;
                    FindPatient(Timkiem_Benhnhan.IdBenhnhan.ToString());
                    isAutoFinding = false;
                }
            }
            else if (e.KeyCode == Keys.F3 && this.ActiveControl != null && this.ActiveControl.Name == txtTEN_BN.Name)
            {
                frm_DSACH_BN_TKIEM Timkiem_Benhnhan = new frm_DSACH_BN_TKIEM("ALL");
                Timkiem_Benhnhan.AutoSearch = true;
                Timkiem_Benhnhan.FillAndSearchData(false, "", "", Utility.DoTrim(txtTEN_BN.Text), "", txtPhone.Text.Trim(), "-1");
                if (Timkiem_Benhnhan.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    isAutoFinding = true;
                    FindPatient(Timkiem_Benhnhan.IdBenhnhan.ToString());
                    isAutoFinding = false;
                }
            }
            else
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (uiTabPage1.ActiveControl != null && uiTabPage1.ActiveControl.Name == txtdrug.Name )
                    {
                      
                            if (globalVariables.gv_intChophepChinhgiathuocKhiKedon == 0)
                            {
                               txtSoluong.Focus();
                               txtSoluong.SelectAll();
                            }
                            else
                            {
                                txtPrice.Focus();
                                txtPrice.SelectAll();
                            }
                     

                    }
                    else   if (uiTabPage1.ActiveControl != null && uiTabPage1.ActiveControl.Name == txtSoluong.Name ) 
                    {
                        if (!_Found)
                        {
                        if (Utility.DecimaltoDbnull(txtSoluong.Text, 0) > 0)
                        {
                            if (PropertyLib._QuaythuocProperties.BoquaChidanthem)
                            {
                                cmdAddDetail_Click(cmdAddDetail, new EventArgs());
                            }
                            else
                            {
                                txtChiDanThem.Focus();
                                txtChiDanThem.SelectAll();
                            }
                        }
                        else
                        {
                            txtSoluong.Focus();
                            txtSoluong.SelectAll();
                        }
                        }
                        else
                        {
                            cmdAddDetail_Click(cmdAddDetail, new EventArgs());
                        }
                    }
                    else
                    {
                        SendKeys.Send("{TAB}");
                    }
                }
            }
            if (e.KeyCode == Keys.F5)
            {
                cboStock_SelectedIndexChanged(cboStock, new EventArgs());
            }
            if (e.KeyCode == Keys.Escape)
            {
                cmdExit_Click(cmdExit, new EventArgs());
            }
        }
        private void SinhMaLanKham()
        {
            if (m_enAct == action.Insert)
            {
                txtMaBN.Text = @"Tự sinh";
                txtMaLankham.Text = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM(0);
            }
            m_strMaluotkham = txtMaLankham.Text;
        }

        private void frm_KE_DONTHUOC_BN_NEW_Load(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    txtMaBN.Text = "-1";
                    SinhMaLanKham();
                    cboPatientSex.SelectedIndex = 0;
                    AutoloadSaveAndPrintConfig();
                    BindDoctorAssignInfo();
                    GetStockRelatedToDoctor();
                    txtNgheNghiep.Init();
                    txtdando.Init();
                    txtdoanbenh.Init();
                    txtChanDoan.Init();
                    txtCachDung.Init();
                    txtChiDanThem.Init();
                    AddAutoCompleteDiaChi();
                    LoadLaserPrinters();
                    dtpBOD.CustomFormat = PropertyLib._KCBProperties.Nhapngaythangnamsinh ? "dd/MM/yyyy" : "yyyy";
                    txtTuoi.Enabled = dtpBOD.CustomFormat == @"yyyy";
                    lblLoaituoi.Visible = dtpBOD.CustomFormat != @"yyyy";
                    dtpBOD_TextChanged(dtpBOD, e);
                    GetData();
                    GetDataPresDetail();
                    _mDtqheCamchidinhChungphieu =
                        new Select().From(QheCamchidinhChungphieu.Schema)
                            .Where(QheCamchidinhChungphieu.Columns.Loai)
                            .IsEqualTo(1)
                            .ExecuteDataSet()
                            .Tables[0];
                    bool gridView =
                        Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KEDONTHUOC_SUDUNGLUOI", "0", true), 0) ==
                        1;
                    if (!gridView)
                    {
                        gridView = PropertyLib._AppProperties.GridView;
                    }
                    txtdrug.GridView = gridView;
                    isLoaded = true;
                    AllowTextChanged = true;
                    blnHasLoaded = true;
                    if (m_enAct == action.Insert)
                    {
                        if (dtStockList.Select(TDmucKho.Columns.IdKho + "= " + globalVariables.KHOKEDON).Length > 0)
                        {
                            cboStock.SelectedIndex = Utility.GetSelectedIndex(cboStock, globalVariables.KHOKEDON.ToString());
                            cboStock_SelectedIndexChanged(cboStock, new EventArgs());
                        }
                        else
                        {
                            cboStock.SelectedIndex = -1;
                        }
                        if (cboStock.Items.Count == 0)
                        {
                            Utility.ShowMsg(string.Format("Bệnh nhân {0} thuộc đối tượng {1} chưa Có kho thuốc để kê đơn",
                                txtTEN_BN.Text.Trim(), txtObjectName.Text.Trim()));
                            base.Close();
                        }
                    }
                    else
                    {
                        if (m_dtDonthuocChitiet.Rows.Count > 0)
                        {
                            int idKho = Utility.Int32Dbnull(m_dtDonthuocChitiet.Rows[0]["id_kho"]);
                            cboStock.SelectedValue = idKho;
                            cboStock_SelectedIndexChanged(cboStock, new EventArgs());
                        }
                    }
                    if (m_enAct == action.Add)
                    {
                        pnlCusInfor.Enabled = false;
                        if (dtStockList.Select(TDmucKho.Columns.IdKho + "= " + globalVariables.KHOKEDON).Length > 0)
                        {
                            cboStock.SelectedIndex = Utility.GetSelectedIndex(cboStock, globalVariables.KHOKEDON.ToString());
                            cboStock_SelectedIndexChanged(cboStock, new EventArgs());
                        }
                        else
                        {
                            cboStock.SelectedIndex = -1;
                        }
                        if (cboStock.Items.Count == 0)
                        {
                            Utility.ShowMsg(string.Format("Bệnh nhân {0} thuộc đối tượng {1} chưa Có kho thuốc để kê đơn",
                                txtTEN_BN.Text.Trim(), txtObjectName.Text.Trim()));
                            base.Close();
                        }
                    }
                    grdPresDetail.RootTable.Groups.Clear();
                    if (chkHienthithuoctheonhom.Checked)
                    {
                        GridEXColumn column = grdPresDetail.RootTable.Columns["ma_loaithuoc"];
                        var group = new GridEXGroup(column)
                        {
                            GroupPrefix = "Loại thuốc: "
                        };
                        grdPresDetail.RootTable.Groups.Add(group);
                    }
                    if (m_enAct == action.Update)
                    {
                        cboStock.Enabled = false;
                    }
                }
                catch (Exception ex)
                {
                    Utility.ShowMsg("Lỗi:" + ex.Message);
                }
            }
            finally
            {
                txtTEN_BN.Focus();
            }
        }

        private List<KcbDonthuocChitiet> GetChangedData()
        {
            var list = new List<KcbDonthuocChitiet>();
            _temp = ActionResult.Success;
            var chitietArray = new KcbDonthuocChitiet[m_dtDonthuocChitiet.DefaultView.Count];
            try
            {
                foreach (DataRow row in m_dtDonthuocChitiet.Rows)
                {
                    long key = Utility.Int64Dbnull(row[KcbDonthuocChitiet.Columns.IdThuockho], -1);
                    //if (this.lstChangeData.ContainsKey(key))
                    //{
                    //string str = this.lstChangeData[key].ToString();
                    //if (this.isChanged(str))
                    //{
                    decimal num3 = CommonLoadDuoc.SoLuongTonTrongKho(-1L,
                        Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.IdKho], -1),
                        Utility.Int16Dbnull(row[KcbDonthuocChitiet.Columns.IdThuoc], -1), key,
                        Utility.Int32Dbnull(
                            THU_VIEN_CHUNG.Laygiatrithamsohethong("KIEMTRATHUOC_CHOXACNHAN", "1", false), 1), 0);
                    if (m_enAct == action.Update)
                    {
                        decimal soLuong = 0;
                        var chitiet =
                            new Select(new[] {KcbDonthuocChitiet.SoLuongColumn}).From(KcbDonthuocChitiet.Schema)
                                .Where(KcbDonthuocChitiet.IdChitietdonthuocColumn)
                                .IsEqualTo(Utility.Int32Dbnull(row[KcbDonthuocChitiet.Columns.IdChitietdonthuoc], -1))
                                .ExecuteSingle<KcbDonthuocChitiet>();
                        if (chitiet != null)
                        {
                            soLuong = chitiet.SoLuong;
                        }
                        num3 += soLuong;
                    }
                    if (Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong], 0) > num3)
                    {
                        Utility.ShowMsg(
                            string.Format(
                                "Số lượng thuốc {0}({1}) vượt quá số lượng tồn trong kho{2}({3}) \nBạn cần chỉnh lại số lượng thuốc!",
                                new object[]
                                {
                                    Utility.sDbnull(row[DmucThuoc.Columns.TenThuoc], ""),
                                    Utility.DecimaltoDbnull(row[KcbDonthuocChitiet.Columns.SoLuong], 0).ToString(),
                                    Utility.sDbnull(row[TDmucKho.Columns.TenKho], ""), num3.ToString()
                                }));
                        _temp = ActionResult.NotEnoughDrugInStock;
                        return null;
                    }
                    hasChanged = true;
                    list.Add(GetNewItem(row));
                }
                return list;
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi khi lấy dữ liệu cập nhật đơn thuốc:\n" + exception.Message);
                return null;
            }
        }

        private string GetContainGuide()
        {
            try
            {
                string yourString = "";
                yourString = yourString + txtCachDung.Text + " ";
                if (!string.IsNullOrEmpty(txtSoLuongDung.Text))
                {
                    string str3 = yourString;
                    yourString = str3 + "Mỗi ngày dùng " + txtSoLuongDung.Text.Trim() + " " + txtDonViDung.Text;
                }
                if (!string.IsNullOrEmpty(txtSolan.Text))
                {
                    yourString = yourString + " chia làm  " + txtSolan.Text + " lần";
                }
                if (!string.IsNullOrEmpty(txtChiDanThem.Text))
                {
                    yourString = yourString + ". " + txtChiDanThem.Text;
                }
                return Utility.ReplaceString(yourString);
            }
            catch (Exception exception)
            {
                return exception.ToString();
            }
        }

        private void GetData()
        {
            if (objBenhnhan != null)
            {
                txtMaBN.Text = Utility.sDbnull(objBenhnhan.IdBenhnhan, -1);
                txtMaLankham.Text = Utility.sDbnull(_objLuotkham.MaLuotkham, -1);
                m_strMaluotkham = Utility.sDbnull(_objLuotkham.MaLuotkham, -1); 
                txtDiachi._Text = Utility.sDbnull(objBenhnhan.DiaChi, "");
                txtObjectName.Text = @"Khách hàng mua lẻ";
                txtPhone.Text = Utility.sDbnull(objBenhnhan.DienThoai, "");
                txtTEN_BN.Text = Utility.sDbnull(objBenhnhan.TenBenhnhan);
                txtYearBirth.Text = Utility.sDbnull(objBenhnhan.NamSinh);
                txtNgheNghiep._Text = Utility.sDbnull(objBenhnhan.NgheNghiep, "");
                txtTuoi.Text = Utility.sDbnull(globalVariables.SysDate.Year - Utility.Int16Dbnull(objBenhnhan.NamSinh));
            }
            else
            {
                txtMaBN.Text = "-1";
            }
        }

        private void GetDataPresDetail()
        {
            KcbDonthuoc donthuoc = ReadOnlyRecord<KcbDonthuoc>.FetchByID(Utility.Int32Dbnull(txtPres_ID.Text));
            if (donthuoc != null)
            {
                IdDonthuoc = Utility.Int32Dbnull(donthuoc.IdDonthuoc);
                txtBacsi.SetId(Utility.Int16Dbnull(donthuoc.IdBacsiChidinh));
                dtpCreatedDate.Value = Convert.ToDateTime(donthuoc.NgayKedon);

                txtLoiDanBS.Text = Utility.sDbnull(donthuoc.LoidanBacsi);
                txtKhamLai.Text = Utility.sDbnull(donthuoc.TaiKham);
                if (!string.IsNullOrEmpty(Utility.sDbnull(donthuoc.NgayTaikham)))
                {
                    chkNgayTaiKham.Checked = true;
                    dtNgayKhamLai.Value = Convert.ToDateTime(donthuoc.NgayTaikham);
                }
            }
            m_dtDonthuocChitiet = _KEDONTHUOC.Laythongtinchitietdonthuoc(IdDonthuoc);
            CreateViewTable();
            if (!m_dtDonthuocChitiet.Columns.Contains("CHON"))
            {
                m_dtDonthuocChitiet.Columns.Add("CHON", typeof (int));
            }
            UpdateDataWhenChanged();
        }

        private List<int> GetIdChitiet(int id_thuoc, decimal don_gia, ref string s)
        {
            DataRow[] source =
                m_dtDonthuocChitiet.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" + id_thuoc + "AND " +
                                           KcbDonthuocChitiet.Columns.DonGia + "=" + don_gia);
            if (source.Length > 0)
            {
                IEnumerable<string> enumerable =
                    (from q in source.AsEnumerable()
                        select Utility.sDbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<string>();
                s = string.Join(",", enumerable.ToArray());
                return
                    (from q in source.AsEnumerable()
                        select Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdChitietdonthuoc])).Distinct<int>()
                        .ToList<int>();
            }
            return new List<int>();
        }

        private void GetInfor(int idThuoc, ref string tenthuoc, ref string tenDonvitinh, ref string hoatchat,
            ref string donviTinh, ref string chidanThem, ref string motaThem, ref string cachDung,
            ref string soluongDung, ref string solanDung)
        {
            try
            {
                DataRow[] rowArray = m_dtDonthuocChitiet.Select("id_thuoc=" + idThuoc);
                if (rowArray.Length > 0)
                {
                    tenthuoc = Utility.sDbnull(rowArray[0][DmucThuoc.Columns.TenThuoc], "");
                    tenDonvitinh = Utility.sDbnull(rowArray[0]["ten_donvitinh"], "");
                    donviTinh = Utility.sDbnull(rowArray[0][KcbDonthuocChitiet.Columns.DonviTinh], "");
                    chidanThem = Utility.sDbnull(rowArray[0][KcbDonthuocChitiet.Columns.ChidanThem], "");
                    motaThem = Utility.sDbnull(rowArray[0]["mota_them_chitiet"], "");
                    hoatchat = Utility.sDbnull(rowArray[0][DmucThuoc.Columns.HoatChat], "");
                    cachDung = Utility.sDbnull(rowArray[0][KcbDonthuocChitiet.Columns.CachDung], "");
                    soluongDung = Utility.sDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SoluongDung], "");
                    solanDung = Utility.sDbnull(rowArray[0][KcbDonthuocChitiet.Columns.SolanDung], "");
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        private int GetMaxSTT(DataTable dataTable)
        {
            try
            {
                return
                    (Utility.Int32Dbnull(
                        dataTable.AsEnumerable().Max(c => c.Field<short>(KcbDonthuocChitiet.Columns.SttIn)), 0) + 1);
            }
            catch (Exception)
            {
                return 1;
            }
        }

        private KcbDonthuocChitiet GetNewItem(DataRow drv)
        {
            KcbDonthuocChitiet chitiet;
            return new KcbDonthuocChitiet
            {
                IdDonthuoc = IdDonthuoc,
                IdChitietdonthuoc = Utility.Int32Dbnull(drv[KcbDonthuocChitiet.Columns.IdChitietdonthuoc], -1),
                IdKham = id_kham,
                IdKho = Utility.Int32Dbnull(drv[KcbDonthuocChitiet.Columns.IdKho], -1),
                IdThuoc = Utility.Int32Dbnull(drv[KcbDonthuocChitiet.Columns.IdThuoc], -1),
                TrangthaiThanhtoan = Utility.ByteDbnull(drv[KcbDonthuocChitiet.Columns.TrangthaiThanhtoan], 0),
                SttIn = Utility.Int16Dbnull(drv[KcbDonthuocChitiet.Columns.SttIn], 1),
                TrangthaiHuy = 0,
                IdThuockho = Utility.Int32Dbnull(drv[KcbDonthuocChitiet.Columns.IdThuockho], -1),
                GiaNhap = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.GiaNhap], -1),
                GiaBan = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.GiaBan], -1),
                GiaBhyt = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.GiaBhyt], -1),
                Vat = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.Vat], -1),
                SoLo = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.SoLo], -1),
                MaNhacungcap = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.MaNhacungcap], -1),
                NgayHethan = Convert.ToDateTime(drv["sngay_hethan"].ToString()).Date,
                SoluongHuy = 0,
                SluongLinh = 0,
                SluongMua = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.SluongMua], 0),
                IdThanhtoan = -1,
                TuTuc = Utility.ByteDbnull(drv[KcbDonthuocChitiet.Columns.TuTuc], 0),
                SoLuong = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.SoLuong], 0),
                DonGia = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.DonGia], 0),
                PhuThu = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.PhuThu], 0),
                MotaThem = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.MotaThem], ""),
                TrangthaiBhyt = Utility.ByteDbnull(drv[KcbDonthuocChitiet.Columns.TuTuc], 0),
                TrangThai = 0,
                DaDung = 0,
                ChidanThem = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.ChidanThem], ""),
                CachDung = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.CachDung], ""),
                DonviTinh = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.DonviTinh], ""),
                SolanDung = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.SolanDung], null),
                SoluongDung = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.SoluongDung], null),
                NgayTao = THU_VIEN_CHUNG.GetSysDateTime(),
                NguoiTao = globalVariables.UserName,
                BhytChitra = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.BhytChitra], 0),
                BnhanChitra = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.BnhanChitra], 0),
                PtramBhyt = Utility.DecimaltoDbnull(drv[KcbDonthuocChitiet.Columns.PtramBhyt], 0),
                MaDoituongKcb = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.MaDoituongKcb], "DV"),
                KieuBiendong = Utility.sDbnull(drv[KcbDonthuocChitiet.Columns.KieuBiendong], "EXP")
            };
        }

        private void GetStockRelatedToDoctor()
        {
            try
            {
                dtStockList = new DataTable();
                dtStockList = CommonLoadDuoc.LAYTHONGTIN_QUAYTHUOC();
                DataBinding.BindDataCombobox(cboStock, dtStockList, TDmucKho.Columns.IdKho, TDmucKho.Columns.TenKho);
                cboStock.SelectedIndex = Utility.GetSelectedIndex(cboStock,
                    PropertyLib._ThamKhamProperties.IDKho.ToString());
            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình lấy thông tin combobox");
            }
        }

        private void grdPresDetail_CellEdited(object sender, ColumnActionEventArgs e)
        {
            //CreateViewTable();
        }

        private void grdPresDetail_CellUpdated(object sender, ColumnActionEventArgs e)
        {
        }

        private void grdPresDetail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                mnuDelele_Click(mnuDelele, new EventArgs());
            }
        }

        private void grdPresDetail_SelectionChanged(object sender, EventArgs e)
        {
            if(!Utility.isValidGrid(grdPresDetail)) return;
            int idThuoc = Utility.Int32Dbnull(grdPresDetail.CurrentRow.Cells["id_thuoc"].Value);
            DmucThuoc objThuoc = DmucThuoc.FetchByID(idThuoc);
            if (objThuoc != null)
            {
              
                if (Utility.sDbnull(objThuoc.Img) != "")
                {
                    imgAnh.Visible = true;
                    Byte[] data = new Byte[0];
                    data = (Byte[])(objThuoc.Img);
                    MemoryStream mem = new MemoryStream(data);
                    imgAnh.Image = Image.FromStream(mem);
                }
                else
                {
                    imgAnh.Visible = false;
                    imgAnh.Image = null; 
                }
            }
            else
            {
                imgAnh.Visible = false;
                imgAnh.Image = null; 
            }
            ModifyButton();
        }

        private void grdPresDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
        {
            try
            {
                if ((e.Column.Key != KcbDonthuocChitiet.Columns.TuTuc) &&
                    (e.Column.Key == KcbDonthuocChitiet.Columns.SoLuong))
                {
                    Func<DataRow, bool> predicate = null;
                    GridEXRow currentRow = grdPresDetail.CurrentRow;
                    int id_thuoc = Utility.Int32Dbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, 0);
                    int num = Utility.Int32Dbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.IdThuockho].Value, 0);
                    decimal don_gia = Utility.DecimaltoDbnull(currentRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, 0M);
                    hasChanged = true;
                    decimal num2 = Utility.DecimaltoDbnull(e.InitialValue, 0);
                    decimal num3 = Utility.DecimaltoDbnull(e.Value, 0);
                    decimal num4 = num3 - num2;
                    if (num3 != num2)
                    {
                        if (num3 > num2)
                        {
                            AddQuantity(id_thuoc, num, num3 - num2);
                        }
                        else
                        {
                            if (predicate == null)
                            {
                                predicate =
                                    q =>
                                        (Utility.Int32Dbnull(q[KcbDonthuocChitiet.Columns.IdThuoc], 0) == id_thuoc) &&
                                        (Utility.DecimaltoDbnull(q[KcbDonthuocChitiet.Columns.DonGia], 0) == don_gia);
                            }
                            DataRow[] rowArray =
                                (from q in m_dtDonthuocChitiet.Select("1=1").AsEnumerable().Where(predicate)
                                    orderby q[KcbDonthuocChitiet.Columns.SttIn] descending
                                    select q).ToArray<DataRow>();
                            decimal num5 = num2 - num3;
                            var dictionary = new Dictionary<int, decimal>();
                            var lstDeleteId = new List<int>();
                            int iddetail = -1;
                            string lstIdChitietDonthuoc = "";
                            for (int i = 0; i <= (rowArray.Length - 1); i++)
                            {
                                if (num5 > 0)
                                {
                                    decimal num8 = Utility.DecimaltoDbnull(rowArray[i][KcbDonthuocChitiet.Columns.SoLuong], 0);
                                    if (num8 >= num5)
                                    {
                                        rowArray[i][KcbDonthuocChitiet.Columns.SoLuong] = num8 - num5;
                                        num5 = num8 - num5;
                                        dictionary.Add(  Utility.Int32Dbnull(rowArray[i][KcbDonthuocChitiet.Columns.IdChitietdonthuoc]), num5);
                                        iddetail =
                                            Utility.Int32Dbnull(
                                                rowArray[i][KcbDonthuocChitiet.Columns.IdChitietdonthuoc]);
                                        if (num5 <= 0)
                                        {
                                            lstIdChitietDonthuoc = lstIdChitietDonthuoc +
                                                                   Utility.sDbnull(
                                                                       rowArray[i][
                                                                           KcbDonthuocChitiet.Columns.IdChitietdonthuoc],
                                                                       "-1") + ",";
                                        }
                                        break;
                                    }
                                    rowArray[i][KcbDonthuocChitiet.Columns.SoLuong] = 0;
                                    lstIdChitietDonthuoc = lstIdChitietDonthuoc +
                                                           Utility.sDbnull(
                                                               rowArray[i][KcbDonthuocChitiet.Columns.IdChitietdonthuoc],
                                                               "-1") + ",";
                                    lstDeleteId.Add(
                                        Utility.Int32Dbnull(rowArray[i][KcbDonthuocChitiet.Columns.IdChitietdonthuoc]));
                                    num5 -= num8;
                                }
                            }
                            _KEDONTHUOC.XoaChitietDonthuoc(lstIdChitietDonthuoc, iddetail, num5);
                            grdPresDetail.UpdateData();
                            DeletefromDatatable(lstDeleteId, iddetail, num5);
                        }
                        decimal num9 =
                            Utility.DecimaltoDbnull(
                                m_dtDonthuocChitiet_View.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" + id_thuoc + " AND " + KcbDonthuocChitiet.Columns.DonGia + "=" +don_gia)[0][KcbDonthuocChitiet.Columns.SoLuong], 0);
                        if (num4 > 0)
                        {
                            e.Value = num9;
                        }
                        else
                        {
                            num9 = Utility.DecimaltoDbnull(e.Value, 0);
                            e.Value = e.Value;
                        }
                        DataRow[] rowArray2 =
                            m_dtDonthuocChitiet_View.Select(KcbDonthuocChitiet.Columns.IdThuoc + "=" + id_thuoc);
                        foreach (DataRow row2 in rowArray2)
                        {
                            if ((row2[KcbDonthuocChitiet.Columns.IdThuoc].ToString() == id_thuoc.ToString()) &&
                                (Utility.DecimaltoDbnull(row2[KcbDonthuocChitiet.Columns.DonGia], 0M) == don_gia))
                            {
                                row2[KcbDonthuocChitiet.Columns.SoLuong] = num9;
                            }
                            decimal num10 = Utility.DecimaltoDbnull(row2[KcbDonthuocChitiet.Columns.SoLuong], 0);
                            if (num10 > 0)
                            {
                                row2["TT_KHONG_PHUTHU"] = num10*
                                                          Utility.DecimaltoDbnull(
                                                              row2[KcbDonthuocChitiet.Columns.DonGia]);
                                row2["TT"] = num10*
                                             (Utility.DecimaltoDbnull(row2[KcbDonthuocChitiet.Columns.DonGia]) +
                                              Utility.DecimaltoDbnull(row2[KcbDonthuocChitiet.Columns.PhuThu]));
                                row2["TT_BHYT"] = num10*
                                                  Utility.DecimaltoDbnull(row2[KcbDonthuocChitiet.Columns.BhytChitra]);
                                row2["TT_BN"] = num10*
                                                (Utility.DecimaltoDbnull(row2[KcbDonthuocChitiet.Columns.BnhanChitra], 0) +
                                                 Utility.DecimaltoDbnull(row2[KcbDonthuocChitiet.Columns.PhuThu], 0));
                                row2["TT_PHUTHU"] = num10*
                                                    Utility.DecimaltoDbnull(row2[KcbDonthuocChitiet.Columns.PhuThu], 0);
                                row2["TT_BN_KHONG_PHUTHU"] = num10*
                                                             Utility.DecimaltoDbnull(
                                                                 row2[KcbDonthuocChitiet.Columns.BnhanChitra], 0);
                            }
                            else
                            {
                                m_dtDonthuocChitiet_View.Rows.Remove(row2);
                            }
                        }
                        m_dtDonthuocChitiet_View.AcceptChanges();
                    }
                }
            }
            catch
            {
            }
        }

        private void InitEvents()
        {
            base.Load += frm_KE_DONTHUOC_BN_NEW_Load;
            base.KeyDown += frm_KE_DONTHUOC_BN_NEW_KeyDown;
            base.FormClosing += frm_KE_DONTHUOC_BN_NEW_FormClosing;
            grdPresDetail.KeyDown += grdPresDetail_KeyDown;
            grdPresDetail.UpdatingCell += grdPresDetail_UpdatingCell;
            grdPresDetail.CellEdited += grdPresDetail_CellEdited;
            grdPresDetail.CellUpdated += grdPresDetail_CellUpdated;
            grdPresDetail.SelectionChanged += grdPresDetail_SelectionChanged;
            txtSoluong.TextChanged += txtSoluong_TextChanged;
            //txtDrugID.TextChanged += txtDrugID_TextChanged;
            txtSolan.TextChanged += txtSolan_TextChanged;
            txtSoLuongDung.TextChanged += txtSoLuongDung_TextChanged;
            txtCachDung._OnSelectionChanged += txtCachDung__OnSelectionChanged;
            txtCachDung.TextChanged += txtCachDung_TextChanged;
            chkSaveAndPrint.CheckedChanged += chkSaveAndPrint_CheckedChanged;
            chkNgayTaiKham.CheckedChanged += chkNgayTaiKham_CheckedChanged;
            mnuDelele.Click += mnuDelele_Click;
            cmdSavePres.Click += cmdSavePres_Click;
            cmdExit.Click += cmdExit_Click;
            cmdDelete.Click += cmdDelete_Click;
            cmdDonThuocDaKe.Click += cmdDonThuocDaKe_Click;
            cmdUpdaeChiDan.Click += cmdUpdateChiDan_Click;
            cmdPrintPres.Click += cmdPrintPres_Click;
            cmdAddDetail.Click += cmdAddDetail_Click;
            cmdCauHinh.Click += cmdCauHinh_Click;
            cboStock.SelectedIndexChanged += cboStock_SelectedIndexChanged;
            txtdrug._OnGridSelectionChanged += txtdrug__OnGridSelectionChanged;
            cboPrintPreview.SelectedIndexChanged += cboPrintPreview_SelectedIndexChanged;
            cboA4.SelectedIndexChanged += cboA4_SelectedIndexChanged;
            cboLaserPrinters.SelectedIndexChanged += cboLaserPrinters_SelectedIndexChanged;
            chkHienthithuoctheonhom.CheckedChanged += chkHienthithuoctheonhom_CheckedChanged;
            chkAskbeforeDeletedrug.CheckedChanged += chkAskbeforeDeletedrug_CheckedChanged;
            txtMaBenhChinh.KeyDown += txtMaBenhChinh_KeyDown;
            txtMaBenhChinh.TextChanged += txtMaBenhChinh_TextChanged;
            txtMaBenhphu.GotFocus += txtMaBenhphu_GotFocus;
            txtMaBenhphu.KeyDown += txtMaBenhphu_KeyDown;
            txtMaBenhphu.TextChanged += txtMaBenhphu_TextChanged;
            txtCachDung._OnShowData += txtCachDung__OnShowData;
            txtCachDung._OnSaveAs += txtCachDung__OnSaveAs;
            txtdando._OnShowData += txtdando__OnShowData;
            txtdando._OnSaveAs += txtdando__OnSaveAs;
            txtdoanbenh._OnShowData += txtdoanbenh__OnShowData;
            txtdoanbenh._OnSaveAs += txtdoanbenh__OnSaveAs;
            txtdrug._OnChangedView += txtdrug__OnChangedView;
            txtdrug._OnEnterMe += txtdrug__OnEnterMe;
            grd_ICD.ColumnButtonClick += grd_ICD_ColumnButtonClick;
            cmdSearchBenhChinh.Click += cmdSearchBenhChinh_Click;
            cmdSearchBenhPhu.Click += cmdSearchBenhPhu_Click;
            chkAutoPaymentAfterSave.CheckedChanged += chkAutoPaymentAfterSave_CheckedChanged;
            chkBoquachidanthem.CheckedChanged += chkBoquachidanthem_CheckedChanged;
        }

        private void txtCachDung__OnSaveAs()
        {
            txtCachDung.Init();
        }

        private void txtdoanbenh__OnSaveAs()
        {
            txtdoanbenh.Init();
        }

        private void txtdando__OnSaveAs()
        {
            txtdando.Init();
        }

        private void chkBoquachidanthem_CheckedChanged(object sender, EventArgs e)
        {
            PropertyLib._QuaythuocProperties.BoquaChidanthem = chkBoquachidanthem.Checked;
            PropertyLib.SaveProperty(PropertyLib._QuaythuocProperties);
            txtChiDanThem.TabStop = !PropertyLib._QuaythuocProperties.BoquaChidanthem;
        }
        private void chkAutoPaymentAfterSave_CheckedChanged(object sender, EventArgs e)
        {
            PropertyLib._QuaythuocProperties.Tudongthanhtoan = chkAutoPaymentAfterSave.Checked;
            PropertyLib.SaveProperty(PropertyLib._QuaythuocProperties);
        }

        private void cmdSearchBenhChinh_Click(object sender, EventArgs e)
        {
            ShowDiseaseList(txtMaBenhphu);
        }

        private void cmdSearchBenhPhu_Click(object sender, EventArgs e)
        {
            ShowDiseaseList(txtMaBenhphu);
        }

        private void ShowDiseaseList(EditBox txt)
        {
            try
            {
                var frm = new frm_QuickSearchDiseases();
                frm.DiseaseType_ID = -1;
                frm.ShowDialog();
                if (frm.m_blnCancel)
                {
                    txt.Text = frm.v_DiseasesCode;
                    txt.Focus();
                    txt.SelectAll();
                }
            }
            catch (Exception exception)
            {
                if (globalVariables.IsAdmin)
                {
                    Utility.ShowMsg(exception.ToString());
                }
            }
        }
        private void AutoFill_Chidandungthuoc()
        {
            try
            {
                _Found = false;
                var objChidan =
                    new Select().From(DmucChidanKedonthuoc.Schema)
                        .Where(DmucChidanKedonthuoc.Columns.IdThuoc)
                        .IsEqualTo(txtDrugID.Text)
                        .And(DmucChidanKedonthuoc.Columns.IdBacsi)
                        .IsEqualTo(globalVariables.gv_intIDNhanvien)
                        .ExecuteSingle<DmucChidanKedonthuoc>();
                if (objChidan != null)
                {
                    _Found = true;
                    txtSoluong.Text = objChidan.SoLuong.ToString();
                    txtSoLuongDung.Text = objChidan.SoluongDung;
                    txtSolan.Text = objChidan.SolanDung;
                    txtCachDung._Text = objChidan.CachDung;
                    txtChiDanThem.Text = objChidan.ChidanThem;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void txtdrug__OnEnterMe()
        {
            if (Utility.Int32Dbnull(txtdrug.MyID, -1) <= 0) return;
            AllowDrugChanged = true;
            txtDrugID_TextChanged(txtDrugID, new EventArgs());
            AutoFill_Chidandungthuoc();
            txtSoluong.Focus();
            txtSoluong.SelectAll();
            //int _idthuoc = Utility.Int32Dbnull(txtdrug.MyID, -1);
            //txtDrugID.Text = _idthuoc.ToString();
        }

        private void grd_ICD_ColumnButtonClick(object sender, ColumnActionEventArgs e)
        {
            try
            {
                if (e.Column.Key == "XOA")
                {
                    grd_ICD.CurrentRow.Delete();
                    dt_ICD_PHU.AcceptChanges();
                    grd_ICD.Refetch();
                    grd_ICD.AutoSizeColumns();
                }
            }
            catch (Exception)
            {
                Utility.ShowMsg("Có lỗi trong quá trình xóa thông tin Mã ICD");
                throw;
            }
            finally
            {
            }
        }

        private void AddAutoCompleteDiaChi()
        {
            txtDiachi.dtData = globalVariables.dtAutocompleteAddress.Copy();
            txtDiachi.AutoCompleteList = globalVariables.LstAutocompleteAddressSource;
            txtDiachi.CaseSensitive = false;
            txtDiachi.MinTypedCharacters = 1;
        }

        private void txtNgheNghiep__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtNgheNghiep.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtNgheNghiep.myCode;
                txtNgheNghiep.Init();
                txtNgheNghiep.SetCode(oldCode);
                txtNgheNghiep.Focus();
            }
        }

        private void txtChiDanThem__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtChiDanThem.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtChiDanThem.myCode;
                txtChiDanThem.Init();
                txtChiDanThem.SetCode(oldCode);
                txtChiDanThem.Focus();
            }
        }

        private void txtdando__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtdando.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtdando.myCode;
                txtdando.Init();
                txtdando.SetCode(oldCode);
                txtdando.Focus();
            }
        }

        private void txtdoanbenh__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtdoanbenh.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtdoanbenh.myCode;
                txtdoanbenh.Init();
                txtdoanbenh.SetCode(oldCode);
                txtdoanbenh.Focus();
            }
        }

        private KcbDanhsachBenhnhan CreatePatientInfo()
        {
            if (txtMaBN.Text == "-1")
            {
                objBenhnhan = new KcbDanhsachBenhnhan();
                objBenhnhan.IdBenhnhan = Utility.Int64Dbnull(txtMaBN.Text, -1);
            }
            else
            {
                objBenhnhan.IdBenhnhan = Utility.Int64Dbnull(txtMaBN.Text, -1);
            }
            objBenhnhan.TenBenhnhan = txtTEN_BN.Text;
            objBenhnhan.KieuBenhnhan = 0;
            objBenhnhan.DiaChi = txtDiachi.Text;
            objBenhnhan.DiachiBhyt = objBenhnhan.DiaChi;
            objBenhnhan.DienThoai = txtPhone.Text;
            // objBenhnhan.Email = Utility.sDbnull(txtEmail.Text, "");
            //objBenhnhan.Locked = 0;
            objBenhnhan.NgayTao = globalVariables.SysDate;
            objBenhnhan.NguoiTao = globalVariables.UserName;
            objBenhnhan.NguonGoc = "QUAYTHUOC";
            //objBenhnhan.Cmt = Utility.sDbnull(txtCMT.Text, "");
            objBenhnhan.NguoiLienhe = txtnguoilienhe.Text.Trim();
            objBenhnhan.CoQuan = string.Empty;
            objBenhnhan.NgheNghiep = txtNgheNghiep.Text;
            objBenhnhan.GioiTinh = cboPatientSex.Text;
            objBenhnhan.IdGioitinh = Utility.ByteDbnull(cboPatientSex.SelectedValue, 0);
            objBenhnhan.NamSinh = Utility.Int16Dbnull(dtpBOD.Value.Year, null);
            objBenhnhan.NgaySinh = dtpBOD.Value.Date;
            objBenhnhan.NgheNghiep = Utility.sDbnull(txtNgheNghiep.myCode, "");
            if (txtMaBN.Text == "-1")
            {
                objBenhnhan.IsNew = true;
                objBenhnhan.NgayTiepdon = dtpCreatedDate.Value;
                objBenhnhan.NguoiTao = globalVariables.UserName;
            }
            else
            {
                objBenhnhan.IsNew = false;
                objBenhnhan.MarkOld();
                objBenhnhan.NgaySua = globalVariables.SysDate;
                objBenhnhan.NguoiSua = globalVariables.UserName;
                objBenhnhan.NgayTiepdon = dtpCreatedDate.Value;
            }
            return objBenhnhan;
        }

        private bool Invalidata()
        {
            if (string.IsNullOrEmpty(txtTEN_BN.Text))
            {
                Utility.ShowMsg("Tên khách hàng không được bỏ trống");
                txtTEN_BN.Focus();
                txtTEN_BN.SelectAll();
                return false;
            }
            return true;
        }

    
        private void LoadLaserPrinters()
        {
            if (!string.IsNullOrEmpty(PropertyLib._MayInProperties.TenMayInBienlai))
            {
                PropertyLib._MayInProperties.TenMayInBienlai = Utility.GetDefaultPrinter();
            }
            if (PropertyLib._ThamKhamProperties != null)
            {
                try
                {
                    cboLaserPrinters.Items.Clear();
                    for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
                    {
                        string item = PrinterSettings.InstalledPrinters[i];
                        cboLaserPrinters.Items.Add(item);
                    }
                }
                catch
                {
                }
                finally
                {
                    cboLaserPrinters.Text = PropertyLib._MayInProperties.TenMayInBienlai;
                }
            }
        }

        private void mnuDelele_Click(object sender, EventArgs e)
        {
            try
            {
                setMsg(lblMsg, "", false);
                if ((grdPresDetail.RowCount <= 0) || (grdPresDetail.CurrentRow.RowType != RowType.Record))
                {
                    setMsg(lblMsg, "Bạn phải chọn thuốc để xóa", true);
                    grdPresDetail.Focus();
                }
                else
                {
                    int num = Utility.Int32Dbnull(
                            grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdChitietdonthuoc].Value, -1);
                    string s = "";
                    List<int> vals =
                        GetIdChitiet(
                            Utility.Int32Dbnull(
                                grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.IdThuoc].Value, -1),
                            Utility.DecimaltoDbnull(
                                grdPresDetail.CurrentRow.Cells[KcbDonthuocChitiet.Columns.DonGia].Value, -1), ref s);
                    if (
                        new Select().From(KcbDonthuocChitiet.Schema)
                            .Where(KcbDonthuocChitiet.Columns.IdChitietdonthuoc)
                            .In(vals)
                            .And(KcbDonthuocChitiet.Columns.TrangthaiThanhtoan)
                            .IsEqualTo(1)
                            .GetRecordCount() > 0)
                    {
                        setMsg(lblMsg, "Bản ghi đã thanh toán, bạn không thể xóa", true);
                        grdPresDetail.Focus();
                    }
                    else if (!PropertyLib._ThamKhamProperties.Hoitruockhixoathuoc ||
                             Utility.AcceptQuestion("Bạn Có muốn xóa các thuốc đang chọn hay không?", "thông báo xóa",
                                 true))
                    {
                        _KEDONTHUOC.XoaChitietDonthuoc(num);
                        grdPresDetail.CurrentRow.Delete();
                        grdPresDetail.UpdateData();
                        DeletefromDatatable(vals);
                        m_blnCancel = true;
                        UpdateDataWhenChanged();
                    }
                }
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.ToString());
            }
            finally
            {
                if (grdPresDetail.RowCount <= 0)
                {
                    m_enAct = action.Insert;
                }
            }
        }


        private void ModifyButton()
        {
            try
            {
                cmdSavePres.Enabled = grdPresDetail.RowCount > 0;
                cmdPrintPres.Enabled = grdPresDetail.RowCount > 0;
                cmdDelete.Enabled = grdPresDetail.RowCount > 0;
                cmdAddDetail.Enabled = Utility.Int32Dbnull(txtDrugID.Text) > 0; 
               
            }
            catch (Exception)
            {
            }
        }

        private KcbLuotkham TaoLuotkham()
        {
            try
            {
                if (m_enAct == action.Insert)
                {
                    _objLuotkham = new KcbLuotkham();
                    _objLuotkham.IsNew = true;
                }
                else
                {
                    if (_objLuotkham == null)
                        _objLuotkham = KcbLuotkham.FetchByID(m_strMaluotkham);
                    _objLuotkham.MarkOld();
                    _objLuotkham.IsNew = false;
                }
                _objLuotkham.KieuKham = "QT";
                _objLuotkham.NhomBenhnhan = _objLuotkham.KieuKham;
                _objLuotkham.MaKhoaThuchien = globalVariables.MA_KHOA_THIEN;
                _objLuotkham.Noitru = 0;
                var objDoituongkcb = new Select().From(DmucDoituongkcb.Schema)
                        .Where(DmucDoituongkcb.Columns.MaDoituongKcb)
                        .IsEqualTo("DV").ExecuteSingle<DmucDoituongkcb>();
                _objLuotkham.IdDoituongKcb = objDoituongkcb.IdDoituongKcb;
                _objLuotkham.IdLoaidoituongKcb = objDoituongkcb.IdLoaidoituongKcb;
                _objLuotkham.MaDoituongKcb = objDoituongkcb.MaDoituongKcb;
                _objLuotkham.Locked = 0;
                _objLuotkham.HienthiBaocao = 1;
                _objLuotkham.TrangthaiCapcuu = 0;
                _objLuotkham.IdKhoatiepnhan = globalVariables.idKhoatheoMay;
                _objLuotkham.NguoiTao = globalVariables.UserName;
                _objLuotkham.NgayTao = globalVariables.SysDate;
                _objLuotkham.Cmt = Utility.sDbnull("");
                _objLuotkham.DiaChi = txtDiachi.Text;
                _objLuotkham.CachTao = 0;
                _objLuotkham.SoBenhAn = Utility.sDbnull("-1");
                _objLuotkham.Email = Utility.sDbnull("");
                _objLuotkham.NoiGioithieu = "";
                long week = Microsoft.VisualBasic.DateAndTime.DateDiff(Microsoft.VisualBasic.DateInterval.WeekOfYear, dtpBOD.Value, dtpCreatedDate.Value);
                long month = Microsoft.VisualBasic.DateAndTime.DateDiff(Microsoft.VisualBasic.DateInterval.Month, dtpBOD.Value, dtpCreatedDate.Value);
                long year = Microsoft.VisualBasic.DateAndTime.DateDiff(Microsoft.VisualBasic.DateInterval.Year, dtpBOD.Value, dtpCreatedDate.Value);
                int tinhtuoitheotuan = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTUAN", "6", false));
                int tinhtuoitheothang = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTHANG", "17", false));
                _objLuotkham.Tuoi = (int)(dtpBOD.CustomFormat == "yyyy" ? year : (month <= tinhtuoitheotuan ? week : (month <= tinhtuoitheothang ? month : year)));
                _objLuotkham.LoaiTuoi = (byte)(dtpBOD.CustomFormat == "yyyy" ? 0 : (month <= tinhtuoitheotuan ? 2 : (month <= tinhtuoitheothang ? 1 : 0)));
                //_objLuotkham.Tuoi = Utility.Int32Dbnull(txtTuoi.Text);
                //_objLuotkham.LoaiTuoi = 0;
                _objLuotkham.IdBenhvienDen = -1;
                _objLuotkham.TthaiChuyenden = 0;
                _objLuotkham.ChandoanChuyenden = "";
                _objLuotkham.GiayBhyt = 0;
                _objLuotkham.MadtuongSinhsong = "";
                _objLuotkham.MaKcbbd = "";
                _objLuotkham.NoiDongtrusoKcbbd = "";
                _objLuotkham.MaNoicapBhyt = "";
                _objLuotkham.LuongCoban = globalVariables.LUONGCOBAN;
                _objLuotkham.MatheBhyt = "";
                _objLuotkham.MaDoituongBhyt = "";
                _objLuotkham.MaQuyenloi = -1;
                _objLuotkham.DungTuyen = 0;
                _objLuotkham.NgayketthucBhyt = null;
                _objLuotkham.NgaybatdauBhyt = null;
                _objLuotkham.NgayDu5nam = null;
                _objLuotkham.NoicapBhyt = "";
                _objLuotkham.DiachiBhyt = "";
                _objLuotkham.PtramBhytGoc = Utility.DecimaltoDbnull(0);
                _objLuotkham.PtramBhyt = Utility.DecimaltoDbnull(0);
                _objLuotkham.SolanKham = Utility.Int16Dbnull(0);
                _objLuotkham.TrieuChung = Utility.ReplaceStr(txtChanDoan.Text);
                _objLuotkham.TrangthaiNgoaitru = 0;
                _objLuotkham.TrangthaiNoitru = 0;
                //Tránh lỗi khi update người dùng nhập mã lần khám lung tung
                if (m_enAct == action.Update) txtMaLankham.Text = m_strMaluotkham;
                _objLuotkham.MaLuotkham = Utility.sDbnull(txtMaLankham.Text, "");
                _objLuotkham.IdBenhnhan = Utility.Int64Dbnull(txtMaBN.Text, -1);
                _objLuotkham.MotaThem = Utility.sDbnull("");
                _objLuotkham.LastActionName = action.Add.ToString();
                if (m_enAct == action.Update)
                {
                    _objLuotkham.NgayTiepdon = dtpCreatedDate.Value;
                    _objLuotkham.NguoiSua = globalVariables.UserName;
                    _objLuotkham.NgaySua = globalVariables.SysDate;
                    _objLuotkham.IpMaysua = globalVariables.gv_strIPAddress;
                    _objLuotkham.TenMaysua = globalVariables.gv_strComputerName;
                }
                if (m_enAct == action.Add || m_enAct == action.Insert)
                {
                    _objLuotkham.NgayTiepdon = dtpCreatedDate.Value;
                    _objLuotkham.NguoiTiepdon = globalVariables.UserName;

                    _objLuotkham.IpMaytao = globalVariables.gv_strIPAddress;
                    _objLuotkham.TenMaytao = globalVariables.gv_strComputerName;
                }

                return _objLuotkham;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi khi tạo thông tin lượt khám" + ex.Message);
                return null;
            }
        }
        private void UpdatePres(KcbDonthuocChitiet[] arrPresDetail)
        {
            var lstChitietDonthuoc = new Dictionary<long, long>();
            if (arrPresDetail != null)
            {
                KcbDanhsachBenhnhan _objBenhnhan = CreatePatientInfo();
                TaoLuotkham();
                _actionResult = _KEDONTHUOC.CapnhatDonthuoc(_objBenhnhan, _objLuotkham, CreateNewPres(), arrPresDetail,
                    ref IdDonthuoc, ref lstChitietDonthuoc);
                switch (_actionResult)
                {
                    case ActionResult.Error:
                        setMsg(lblMsg, "Lỗi trong quá trình lưu đơn thuốc", true);
                        break;

                    case ActionResult.Success:
                        m_strMaluotkham = _objLuotkham.MaLuotkham;
                        UpdateChiDanThem();
                        DataRow[] arrDr =
                            m_dtPatients.Select(KcbDanhsachBenhnhan.Columns.IdBenhnhan + "=" + objBenhnhan.IdBenhnhan);
                        if (arrDr.Any())
                        {
                            var lstBn = new KcbDanhsachBenhnhanCollection();
                            lstBn.Add(objBenhnhan);
                            var _temp = new DataTable();
                            _temp = lstBn.ToDataTable();
                            Utility.CopyData(_temp.Rows[0], ref arrDr[0]);
                            m_dtPatients.AcceptChanges();
                        }
                        setMsg(lblMsg, "Bạn thực hiện lưu đơn thuốc thành công", false);
                        UpdateDetailID(lstChitietDonthuoc);
                        m_blnCancel = false;
                        break;
                }
            }
        }
        private void AddPres(KcbDonthuocChitiet[] arrPresDetail)
        {
            var lstChitietDonthuoc = new Dictionary<long, long>();
            if (arrPresDetail != null)
            {
                KcbDanhsachBenhnhan _objBenhnhan = CreatePatientInfo();
                TaoLuotkham();
                _actionResult = _KEDONTHUOC.AddDonthuoc(_objBenhnhan, _objLuotkham, CreateNewPres(), arrPresDetail,ref IdDonthuoc, ref lstChitietDonthuoc);
                switch (_actionResult)
                {
                    case ActionResult.Error:
                        setMsg(lblMsg, "Lỗi trong quá trình lưu đơn thuốc", true);
                        break;

                    case ActionResult.Success:
                        m_strMaluotkham = _objLuotkham.MaLuotkham;
                        UpdateChiDanThem();
                        DataRow[] arrDr =
                            m_dtPatients.Select(KcbDanhsachBenhnhan.Columns.IdBenhnhan + "=" + objBenhnhan.IdBenhnhan);
                        if (arrDr.Any())
                        {
                            var lstBn = new KcbDanhsachBenhnhanCollection();
                            lstBn.Add(objBenhnhan);
                            var _temp = new DataTable();
                            _temp = lstBn.ToDataTable();
                            Utility.CopyData(_temp.Rows[0], ref arrDr[0]);
                            m_dtPatients.AcceptChanges();
                        }
                        txtPres_ID.Text = IdDonthuoc.ToString();
                        setMsg(lblMsg, "Bạn thực hiện lưu đơn thuốc thành công", false);
                        UpdateDetailID(lstChitietDonthuoc);
                        m_enAct = action.Update;
                        m_blnCancel = false;
                        break;
                }
            }
        }
        private void InsertPres(KcbDonthuocChitiet[] arrPresDetail)
        {
            try
            {
                var lstChitietDonthuoc = new Dictionary<long, long>();
                if (arrPresDetail.Any())
                {
                    if (!Invalidata()) return;
                    KcbDanhsachBenhnhan _objBenhnhan = CreatePatientInfo();
                    _objLuotkham = TaoLuotkham();
                    _actionResult = _KEDONTHUOC.ThemDonThuoc(_objBenhnhan, _objLuotkham, CreateNewPres(), arrPresDetail,
                        ref IdDonthuoc, ref lstChitietDonthuoc);
                    switch (_actionResult)
                    {
                        case ActionResult.Error:
                            setMsg(lblMsg, "Lỗi trong quá trình lưu đơn thuốc", true);
                            break;
                        case ActionResult.Success:
                            txtMaBN.Text = Utility.sDbnull(_objBenhnhan.IdBenhnhan);
                            txtMaLankham.Text = Utility.sDbnull(_objLuotkham.MaLuotkham);
                            m_strMaluotkham = Utility.sDbnull(_objLuotkham.MaLuotkham); 
                            UpdateChiDanThem();
                            DataRow dr = m_dtPatients.NewRow();
                            var lstBN = new KcbDanhsachBenhnhanCollection();
                            lstBN.Add(_objBenhnhan);
                            var _temp = new DataTable();
                            _temp = lstBN.ToDataTable();
                            Utility.CopyData(_temp.Rows[0], ref dr);
                            dr[KcbDonthuoc.Columns.IdDonthuoc] = IdDonthuoc;
                            dr[KcbDonthuoc.Columns.MaLuotkham] = _objLuotkham.MaLuotkham;
                            m_dtPatients.Rows.Add(dr);
                            txtPres_ID.Text = IdDonthuoc.ToString();
                            m_enAct = action.Update;
                            setMsg(lblMsg, "Bạn thực hiện lưu đơn thuốc thành công", false);
                            UpdateDetailID(lstChitietDonthuoc);
                            m_blnCancel = false;
                            break;
                    }
                }
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.ToString());
            }
            finally
            {
                if (Manual)
                {
                    m_enAct = action.Update;
                }
            }
        }

        private void PerformAction(KcbDonthuocChitiet[] arrPresDetail)
        {
            isSaved = true;
            switch (m_enAct)
            {
                case action.Insert:
                    InsertPres(arrPresDetail);
                    break;
                case action.Add:
                    AddPres(arrPresDetail);
                    break;
                case action.Update:
                    UpdatePres(arrPresDetail);
                    break;
            }
        }

        private void PrintPres(int presID)
        {
            try
            {
                DataTable dataTable = SPs.QuaythuocLaythongtinDein(presID).GetDataSet().Tables[0];
                if (dataTable.Rows.Count <= 0)
                {
                    Utility.ShowMsg("không tìm  thấy thuốc, Có thể bạn chưa lưu được thuốc, \nMời bạn kiểm tra lại",
                        "thông báo", MessageBoxIcon.Exclamation);
                    return;
                }
                Utility.AddColumToDataTable(ref dataTable, "BarCode", typeof (byte[]));
                THU_VIEN_CHUNG.CreateXML(dataTable, "thamkham_InDonthuocA4.xml");
                Utility.CreateBarcodeData(ref dataTable, presID.ToString());
                string str = "";
                string str2 = "";
                if ((dataTable != null) && (dataTable.Rows.Count > 0))
                {
                }
                foreach (DataRow row in dataTable.Rows)
                {
                    row["chan_doan"] = (Utility.sDbnull(row["chan_doan"]).Trim() == "")
                        ? str
                        : (Utility.sDbnull(row["chan_doan"]) + ";" + str);
                    row["ma_icd"] = str2;
                }
                dataTable.AcceptChanges();
                Utility.UpdateLogotoDatatable(ref dataTable);
                string tieude = "",
                    reportname = "",
                    reportcode = "";
                string khoGiay = "A5";
                if (PropertyLib._MayInProperties.CoGiayInDonthuoc == Papersize.A4) khoGiay = "A4";
                switch (khoGiay)
                {
                    case "A5":
                        reportcode = "Quaythuoc_indonthuoc_A5";
                        break;
                    case "A4":
                        reportcode = "Quaythuoc_indonthuoc_A4";
                        break;
                    default:
                        reportcode = "Quaythuoc_indonthuoc_A5";
                        break;
                }

                ReportDocument crpt = Utility.GetReport("Quaythuoc_indonthuoc_A5", ref tieude, ref reportname);
                if (crpt == null) return;
                var objForm = new frmPrintPreview("IN ĐƠN THUỐC", crpt, true, true);
                try
                {
                    objForm.mv_sReportFileName = Path.GetFileName(reportname);
                    objForm.mv_sReportCode = reportcode;
                    crpt.SetDataSource(dataTable);
                    Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                    Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                    Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                    Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                    Utility.SetParameterValue(crpt, "ReportTitle", tieude);
                    Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTime(globalVariables.SysDate));
                    Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                    objForm.crptViewer.ReportSource = crpt;
                    if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai,
                        PropertyLib._MayInProperties.PreviewInDonthuoc))
                    {
                        objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
                        objForm.ShowDialog();
                    }
                    else
                    {
                        objForm.addTrinhKy_OnFormLoad();
                        crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
                        crpt.PrintToPrinter(1, false, 0, 0);
                    }
                    Utility.DefaultNow(this);
                }
                catch (Exception ex)
                {
                    Utility.DefaultNow(this);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void ProcessData()
        {
        }

        private void SaveDefaultPrinter()
        {
            try
            {
                PropertyLib._MayInProperties.TenMayInBienlai = Utility.sDbnull(cboLaserPrinters.Text);
                PropertyLib.SaveProperty(PropertyLib._MayInProperties);
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi khi lưu trạng th\x00e1i-->" + exception.Message);
            }
        }

        private void setMsg(Label item, string msg, bool isError)
        {
            try
            {
                item.Text = msg;
                if (isError)
                {
                    item.ForeColor = Color.Red;
                }
                else
                {
                    item.ForeColor = Color.DarkBlue;
                }
                Application.DoEvents();
            }
            catch
            {
            }
        }


        private void txtCachDung__OnSelectionChanged()
        {
            ChiDanThuoc();
        }

        private void txtCachDung__OnShowData()
        {
        }

        private void txtCachDung_TextChanged(object sender, EventArgs e)
        {
            ChiDanThuoc();
        }

        private void txtdrug__OnChangedView(bool gridview)
        {
            PropertyLib._AppProperties.GridView = gridview;
            PropertyLib.SaveProperty(PropertyLib._AppProperties);
        }

        private void txtdrug__OnGridSelectionChanged(string ID, int id_thuockho, string _name, string Dongia, string phuthu, int tutuc)
        {
            this.id_thuockho = id_thuockho;
            AllowDrugChanged = false;
            txtDrugID.Text = ID;
            txtIdThuocKho.Text = Utility.sDbnull(id_thuockho);
            txtPrice.Text = Dongia;
        }

        private void txtDrugID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!AllowDrugChanged) return;
                m_decPrice = 0M;
                m_Surcharge = 0M;
                AllowTextChanged = false;
                DmucThuoc objThuoc = DmucThuoc.FetchByID(Utility.Int32Dbnull(txtDrugID.Text, -1));
                if (objThuoc != null)
                {
                    if (Utility.sDbnull(objThuoc.Img) != "")
                    {
                        imgAnh.Visible = true;
                        Byte[] data = new Byte[0];
                        data = (Byte[])(objThuoc.Img);
                        MemoryStream mem = new MemoryStream(data);
                        imgAnh.Image = Image.FromStream(mem);
                    }
                    else
                    {
                        imgAnh.Visible = false;
                        imgAnh.Image = null;
                    }
                }
                else
                {
                    imgAnh.Visible = false;
                    imgAnh.Image = null;
                }
                if ((Utility.DoTrim(txtDrugID.Text) == "") || (Utility.Int32Dbnull(txtDrugID.Text, -1) < 0))
                {
                    m_decPrice = 0M;
                    tu_tuc = 0;
                    txtDrugID.Text = "";
                    txtDrug_Name.Text = "";
                    txtBietduoc.Clear();
                    txtDonViDung.Clear();
                    txtPrice.Text = "0";
                    txtdrugtypeCode.Clear();
                    cmdAddDetail.Enabled = false;
                    return;
                }
               
                DataRow[] rowArray;
                int idthuockho2 = txtdrug.GridView ? id_thuockho : txtdrug.id_thuockho;
                if (idthuockho2 > 0)
                {
                     rowArray = m_dtDanhmucthuoc.Select(DmucThuoc.Columns.IdThuoc + "=" + txtDrugID.Text + " and id_thuockho =  " + idthuockho2);
                }
                else
                {
                    rowArray = m_dtDanhmucthuoc.Select(DmucThuoc.Columns.IdThuoc + "=" + txtDrugID.Text );
                }
                if (rowArray.Length > 0)
                {
                    txtTonKho.Text =
                        CommonLoadDuoc.SoLuongTonTrongKho(-1L, Utility.Int32Dbnull(cboStock.SelectedValue),
                            Utility.Int32Dbnull(txtDrugID.Text, -1),
                            txtdrug.GridView
                                ? id_thuockho
                                : txtdrug.id_thuockho,
                            Utility.Int32Dbnull(
                                THU_VIEN_CHUNG.Laygiatrithamsohethong(
                                    "KIEMTRATHUOC_CHOXACNHAN", "1", false), 1),
                            0).ToString();
                    if (Utility.DecimaltoDbnull(txtTonKho.Text) <= 200)
                        txtTonKho.BackColor = Color.OrangeRed;
                    else txtTonKho.BackColor = Color.White;

                    txtDonViDung.Text = rowArray[0]["ten_donvitinh"].ToString();
                    txtDrug_Name.Text = rowArray[0][DmucThuoc.Columns.TenThuoc].ToString();
                    txtBietduoc.Text = rowArray[0][DmucThuoc.Columns.HoatChat].ToString();
                    txtPrice.Text = rowArray[0]["GIA_BAN"].ToString();
                    tu_tuc = Utility.Int32Dbnull(rowArray[0]["tu_tuc"], 0);
                    dtExpire_Date.Value = Utility.sDbnull(rowArray[0]["ngay_hethan"], "") != "" ? Convert.ToDateTime(rowArray[0]["ngay_hethan"]) : globalVariables.SysDate;
                    txtdrugtypeCode.Text = rowArray[0][DmucLoaithuoc.Columns.MaLoaithuoc].ToString();
                    txtTinhchat.Text = rowArray[0][DmucThuoc.Columns.TinhChat].ToString();
                    if (txtTinhchat.Text == "1")
                        if (THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NOIDUNGCANHBAO_THUOCDOCHAI", "0", false) == "1")
                            Utility.SetMsg(lblMsg,
                                THU_VIEN_CHUNG.Laygiatrithamsohethong("THUOC_NOIDUNGCANHBAO_THUOCDOCHAI",
                                    Utility.DoTrim("") == ""
                                        ? "Chú ý: THUỐC CÓ TÍNH CHẤT ĐỘC HẠI"
                                        : Utility.DoTrim(""), false), true);
                        else
                            Utility.SetMsg(lblMsg, "", false);
                    if (Utility.DecimaltoDbnull(txtSoluong.Text) > 0)
                    cmdAddDetail.Enabled = true;
                }
                else
                {
                    m_decPrice = 0M;
                    tu_tuc = 0;
                    txtDrugID.Text = "";
                    txtDrug_Name.Text = "";
                    txtDonViDung.Clear();
                    txtPrice.Text = "0";
                    cmdAddDetail.Enabled = false;
                }
                m_blnGetDrugCodeFromList = false;
            }
            catch (Exception exception)
            {
               Utility.ShowMsg(exception.ToString());
            }
            finally
            {
                //chkTutuc.Checked = tu_tuc == 1;
                AllowTextChanged = true;
            }
            ModifyButton();
        }

        private void txtMaBenhChinh_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Enter) && hasMorethanOne)
            {
                DSACH_ICD(txtMaBenhChinh, DmucChung.Columns.Ma, 0);
                hasMorethanOne = false;
            }
        }

        private void txtMaBenhChinh_TextChanged(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    DataRow[] rowArray;
                    hasMorethanOne = true;
                    if (isLike)
                    {
                        rowArray =
                            globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " like '" +
                                                                 Utility.sDbnull(txtMaBenhChinh.Text, "") + "%'");
                    }
                    else
                    {
                        rowArray =
                            globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " = '" +
                                                                 Utility.sDbnull(txtMaBenhChinh.Text, "") + "'");
                    }
                    if (!string.IsNullOrEmpty(txtMaBenhChinh.Text))
                    {
                        if (rowArray.GetLength(0) == 1)
                        {
                            hasMorethanOne = false;
                            txtMaBenhChinh.Text = rowArray[0][DmucBenh.Columns.MaBenh].ToString();
                            txtTenBenhChinh.Text = Utility.sDbnull(rowArray[0][DmucBenh.Columns.TenBenh], "");
                        }
                        else
                        {
                            txtTenBenhChinh.Text = "";
                        }
                    }
                    else
                    {
                        txtTenBenhChinh.Text = "";
                    }
                }
                catch
                {
                }
            }
            finally
            {
            }
        }

        private void txtMaBenhphu_GotFocus(object sender, EventArgs e)
        {
            txtMaBenhphu_TextChanged(txtMaBenhphu, e);
        }

        private void txtMaBenhphu_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (hasMorethanOne)
                    {
                        DSACH_ICD(txtMaBenhphu, DmucChung.Columns.Ma, 1);
                        txtMaBenhphu.SelectAll();
                    }
                    else
                    {
                        AddBenhphu();
                        txtMaBenhphu.SelectAll();
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private void txtMaBenhphu_TextChanged(object sender, EventArgs e)
        {
            DataRow[] rowArray;
            hasMorethanOne = true;
            if (isLike)
            {
                rowArray =
                    globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " like '" +
                                                         Utility.sDbnull(txtMaBenhphu.Text, "") + "%'");
            }
            else
            {
                rowArray =
                    globalVariables.gv_dtDmucBenh.Select(DmucBenh.Columns.MaBenh + " = '" +
                                                         Utility.sDbnull(txtMaBenhphu.Text, "") + "'");
            }
            if (!string.IsNullOrEmpty(txtMaBenhphu.Text))
            {
                if (rowArray.GetLength(0) == 1)
                {
                    hasMorethanOne = false;
                    txtMaBenhphu.Text = rowArray[0][DmucBenh.Columns.MaBenh].ToString();
                    txtTenBenhPhu.Text = Utility.sDbnull(rowArray[0][DmucBenh.Columns.TenBenh], "");
                    TEN_BENHPHU = txtTenBenhPhu.Text;
                }
                else
                {
                    txtTenBenhPhu.Text = "";
                    TEN_BENHPHU = "";
                }
            }
            else
            {
                txtMaBenhphu.Text = "";
                TEN_BENHPHU = "";
            }
        }


        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
            Utility.FormatCurrencyHIS(txtPrice);
            txtThanhtien.Text = Utility.sDbnull(Utility.DecimaltoDbnull(txtSoluong.Text, 0)*
                                                Utility.DecimaltoDbnull(txtPrice.Text, 0));
        }

        private void txtSoluong_KeyDown(object sender, KeyEventArgs e)
        {
            //if ((Utility.DecimaltoDbnull(txtSoluong.Text) > 0) && (e.KeyCode == Keys.Enter))
            //{
            //    if (!_Found)
            //    {
            //        if (globalVariables.gv_intChophepChinhgiathuocKhiKedon == 0)
            //        {
            //            txtChiDanThem.Focus();
            //            txtChiDanThem.SelectAll();
            //        }
            //        else
            //        {
            //            txtPrice.Focus();
            //            txtPrice.SelectAll();
            //        }
            //    }
            //    else
            //    {
            //        cmdAddDetail_Click(cmdAddDetail, new EventArgs());
            //    }
                
            //}
        }

        private void txtSoluong_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Utility.ResetMessageError(errorProvider1);
                if (CommonLoadDuoc.IsKiemTraTonKho(Utility.Int32Dbnull(cboStock.SelectedValue, 0)) &&
                    (Utility.DecimaltoDbnull(txtSoluong.Text, 0) > Utility.DecimaltoDbnull(txtTonKho.Text, 0)))
                {
                    Utility.SetMsgError(errorProvider1, txtSoluong,
                        "Số lượng thuốc cấp phát vượt quá số lượng thuốc trong kho. Mời bạn kiểm tra lại");
                    txtSoluong.Focus();
                }
                else
                {
                    txtThanhtien.Text = Utility.sDbnull(Utility.DecimaltoDbnull(txtSoluong.Text, 0)*
                                                        Utility.DecimaltoDbnull(txtPrice.Text, 0));
                }
            }
            catch (Exception)
            {
            }
        }

        private void txtSolan_TextChanged(object sender, EventArgs e)
        {
            ChiDanThuoc();
        }

        private void txtSoLuongDung_TextChanged(object sender, EventArgs e)
        {
            ChiDanThuoc();
        }
        private void UpdateChiDanThem()
        {
            //if (!string.IsNullOrEmpty(txtChiDanThem.Text))
            //{
            //    new Delete().From(DmucChung.Schema)
            //        .Where(DmucChung.Columns.Loai).IsEqualTo("CDDT")
            //        .And(DmucChung.Columns.NguoiTao).IsEqualTo(globalVariables.UserName)
            //        .And(DmucChung.Columns.Ma).IsEqualTo(Utility.UnSignedCharacter(txtChiDanThem.Text.ToUpper())).Execute();
            //    DmucChung objDmucChung = new DmucChung();
            //    objDmucChung.NguoiTao = globalVariables.UserName;
            //    objDmucChung.NgayTao = globalVariables.SysDate;
            //    objDmucChung.Ten = Utility.sDbnull(Utility.chuanhoachuoi(txtChiDanThem.Text.Trim()));
            //    objDmucChung.TrangThai = 1;
            //    objDmucChung.MotaThem = Utility.sDbnull(Utility.chuanhoachuoi(txtChiDanThem.Text.Trim()));
            //    objDmucChung.Ma = Utility.UnSignedCharacter(objDmucChung.Ten.ToUpper());
            //    objDmucChung.Loai = "CDDT";
            //    objDmucChung.IsNew = true;
            //    objDmucChung.Save();

            //}
        }
        private void UpdateDataWhenChanged()
        {
            try
            {
                decimal tongtien = Utility.DecimaltoDbnull(m_dtDonthuocChitiet.Compute("SUM(TT_BN)", "1=1"), "0");
                Utility.SetMsg(StatusBar.Panels["Tongtien"], "Tổng tiền BN: " + String.Format(Utility.FormatDecimal(), tongtien));
            }
            catch (Exception ex)
            {
            }
        }

        private void UpdateDetailID(Dictionary<long, long> lstPresDetail)
        {
            if (lstPresDetail.Count > 0)
            {
                foreach (DataRow row in m_dtDonthuocChitiet.Rows)
                {
                    if (lstPresDetail.ContainsKey(Utility.Int64Dbnull(row[KcbDonthuocChitiet.Columns.IdThuockho])))
                    {
                        row[KcbDonthuocChitiet.Columns.IdChitietdonthuoc] =
                            lstPresDetail[Utility.Int64Dbnull(row[KcbDonthuocChitiet.Columns.IdThuockho])];
                    }
                }
                m_dtDonthuocChitiet.AcceptChanges();

                CreateViewTable();
            }
        }

    

        private void txtTuoi_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!_allowAgeChanged) return;
                if (!string.IsNullOrEmpty(txtTuoi.Text))
                {
                    if (dtpBOD.CustomFormat == "yyyy")
                    {
                        dtpBOD.Value =
                            new DateTime(
                                Utility.Int32Dbnull(globalVariables.SysDate.Year - Utility.Int32Dbnull(txtTuoi.Text, 0)),
                                dtpBOD.Value.Month, dtpBOD.Value.Day, dtpBOD.Value.Hour, dtpBOD.Value.Minute, 0);
                    }
                    else
                    {
                        if (objBenhnhan != null && _objLuotkham != null)
                        {
                            dtpBOD.Value = Convert.ToDateTime(objBenhnhan.NgaySinh);
                            UIAction.SetText(lblLoaituoi, _objLuotkham.LoaiTuoi == 0 ? "" : (_objLuotkham.LoaiTuoi == 1 ? "Tháng" : "Tuần"));
                        }

                    }
                }
            }
            catch (Exception exception)
            {
            }
        }
        private void chktaikham_CheckedChanged(object sender, EventArgs e)
        {
            if (chktaikham.Checked)
            {
                dtpNgaytaikham.Enabled = true;
                dtpNgaytaikham.Value = globalVariables.SysDate;
            }
            else
            {
                dtpNgaytaikham.Enabled = false;
            }
        }

        private void txtTEN_BN_Leave(object sender, EventArgs e)
        {
            string[] result = txtTEN_BN.Text.Split(',');
            if (Utility.Int64Dbnull(result[0]) > 0)
            {
                objBenhnhan =
                    new Select().From(KcbDanhsachBenhnhan.Schema)
                        .Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan)
                        .IsEqualTo(Utility.Int64Dbnull(result[0])).ExecuteSingle<KcbDanhsachBenhnhan>();
                if (objBenhnhan != null)
                {
                    txtMaBN.Text = Utility.sDbnull(objBenhnhan.IdBenhnhan, "-1");
                    txtTEN_BN.Text = Utility.sDbnull(objBenhnhan.TenBenhnhan, "");
                    cboPatientSex.SelectedValue = Utility.Int16Dbnull(objBenhnhan.IdGioitinh, 0);
                    txtTuoi.Text = Utility.sDbnull(globalVariables.SysDate.Year - objBenhnhan.NamSinh);
                    txtDiachi.Text = Utility.sDbnull(objBenhnhan.DiaChi);
                    txtSoDT.Text = Utility.sDbnull(objBenhnhan.DienThoai);
                    txtNgheNghiep.Text = Utility.sDbnull(objBenhnhan.NgheNghiep);
                    txtdrug.Focus();

                    return;
                }
            }

            txtTEN_BN.Text = Utility.CapitalizeWords(txtTEN_BN.Text.Trim());
        }
        private void chkAutoSaveSotaydonthuoc_CheckedChanged(object sender, EventArgs e)
        {
            PropertyLib._QuaythuocProperties.TuDongLuusotay = chkAutoSaveSotaydonthuoc.Checked;
            PropertyLib.SaveProperty(PropertyLib._QuaythuocProperties);
        }

        private void cmdLuuchidan_Click(object sender, EventArgs e)
        {
            Utility.SetMsg(lblMsg, "", false);
            if (txtdrug.MyCode == "-1")
            {
                Utility.SetMsg(lblMsg, "Bạn cần chọn thuốc trước khi lưu chỉ dẫn dùng thuốc", true);
                txtdrug.Focus();
                return;
            }
            try
            {
                var objChidan =
                    new Select().From(DmucChidanKedonthuoc.Schema)
                        .Where(DmucChidanKedonthuoc.Columns.IdThuoc)
                        .IsEqualTo(txtDrugID.Text)
                        .And(DmucChidanKedonthuoc.Columns.IdBacsi)
                        .IsEqualTo(globalVariables.gv_intIDNhanvien)
                        .ExecuteSingle<DmucChidanKedonthuoc>();
                if (objChidan == null)
                {
                    objChidan = new DmucChidanKedonthuoc();
                    objChidan.IsNew = true;
                }
                else
                {
                    objChidan.IsNew = false;
                    objChidan.MarkOld();
                }
                objChidan.IdBacsi = globalVariables.gv_intIDNhanvien;
                objChidan.IdThuoc = Utility.Int32Dbnull(txtdrug.MyID, -1);
                objChidan.SolanDung = Utility.DoTrim(txtSolan.Text);
                objChidan.SoluongDung = Utility.DoTrim(txtSoLuongDung.Text);
                objChidan.SoLuong = Utility.Int32Dbnull(txtSoluong.Text, 0);
                objChidan.ChidanThem = Utility.DoTrim(txtChiDanThem.Text);
                objChidan.CachDung = Utility.DoTrim(txtCachDung.Text);
                objChidan.Save();
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void mnuBOD_Click(object sender, EventArgs e)
        {
            dtpBOD.CustomFormat = mnuBOD.Checked ? "dd/MM/yyyy" : "yyyy";
            txtTuoi.Enabled = dtpBOD.CustomFormat == "yyyy";
            lblLoaituoi.Visible = dtpBOD.CustomFormat != "yyyy";
            dtpBOD_TextChanged(dtpBOD, e);
        }
        bool _allowAgeChanged = true;
        void dtpBOD_TextChanged(object sender, EventArgs e)
        {

            _allowAgeChanged = false;
            long week = Microsoft.VisualBasic.DateAndTime.DateDiff(Microsoft.VisualBasic.DateInterval.WeekOfYear, dtpBOD.Value, dtpCreatedDate.Value);
            long month = Microsoft.VisualBasic.DateAndTime.DateDiff(Microsoft.VisualBasic.DateInterval.Month, dtpBOD.Value, dtpCreatedDate.Value);
            long year = Microsoft.VisualBasic.DateAndTime.DateDiff(Microsoft.VisualBasic.DateInterval.Year, dtpBOD.Value, dtpCreatedDate.Value);
            int tinhtuoitheotuan = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTUAN", "6", false));
            int tinhtuoitheothang = Utility.Int32Dbnull(THU_VIEN_CHUNG.Laygiatrithamsohethong("KCB_TIEPDON_TINHTUOI_THEOTHANG", "17", false));
            int tuoi = (int)(month <= tinhtuoitheotuan ? week : (month <= tinhtuoitheothang ? month : year));
            string loaituoi = (month <= tinhtuoitheotuan ? "Tuần" : (month <= tinhtuoitheothang ? "Tháng" : ""));
            if (dtpBOD.CustomFormat == "yyyy")
            {
                tuoi = (int)year;
            }
            txtTuoi.Text = tuoi.ToString();
            UIAction.SetText(lblLoaituoi, loaituoi);
            _allowAgeChanged = true;
        }

        private void chkThoatsaukhiluu_CheckedChanged(object sender, EventArgs e)
        {
            PropertyLib._QuaythuocProperties.CloseAfterSave = chkThoatsaukhiluu.Checked;
            PropertyLib.SaveProperty(PropertyLib._QuaythuocProperties);
        }
        private void txtMaBN_TextChanged(object sender, EventArgs e)
        {
            if (Utility.Int64Dbnull(txtMaBN.Text, -1) > 0)
            {
                DataTable dtListDonThuoc =
                    SPs.KcbLaydanhsachDonthuocOld(Utility.Int64Dbnull(txtMaBN.Text, -1), globalVariables.MA_COSO).GetDataSet().Tables[0];
                Utility.SetDataSourceForDataGridEx(grdListDonThuocCu, dtListDonThuoc, false, true, "", "");
            }
        }

        private void grdListDonThuocCu_ColumnButtonClick(object sender, ColumnActionEventArgs e)
        {
            if (e.Column.Key == "Chon")
            {
                var frm = new FrmThongTinDonThuoc(KIEU_THUOC_VT);
                frm.txtPatientCode.Text = Utility.sDbnull(txtMaLankham.Text);
                frm.txtPatientID.Text = Utility.sDbnull(txtMaBN.Text);
                frm.txtPatientName.Text = Utility.sDbnull(txtTEN_BN.Text);
                frm.txtSex.Text = Utility.sDbnull(cboPatientSex.Text);
                frm.txtPres_ID.Text = Utility.sDbnull(grdListDonThuocCu.GetValue(KcbDonthuoc.Columns.IdDonthuoc));
                frm.txtYearBirth.Text = Utility.sDbnull(txtYearBirth.Text);
                frm.txtMaBenhChinh.Text = Utility.sDbnull(grdListDonThuocCu.GetValue("mabenh_chinh"));
                frm.idkhosaochep = Utility.Int16Dbnull(cboStock.SelectedValue, -1);
                frm.id_kham = Utility.Int32Dbnull(id_kham, -1);
                frm.m_dtDanhmucthuoc = m_dtDanhmucthuoc;
                frm.grd_ICD = grd_ICD;
                frm.txtTenBenhChinh.Text = Utility.sDbnull(txtTenBenhChinh.Text);
                frm.txtchandoan_new.Text = Utility.sDbnull(txtChanDoan.Text);
                frm.ngaykedon = Convert.ToDateTime(dtpCreatedDate.Value);
                frm.ShowDialog();
                if (frm.isSaved)
                {
                    DataTable dtChiTietDonThuocCu = frm.m_dtDonthuocChitiet;
                    txtChanDoan.Text = frm.txtChanDoan.Text;
                    if (dtChiTietDonThuocCu.Rows.Count > 0)
                    {
                        prgBar.BringToFront();
                        dtChiTietDonThuocCu.DefaultView.Sort = "stt_in";
                        dtChiTietDonThuocCu = dtChiTietDonThuocCu.DefaultView.ToTable();
                        Utility.ResetProgressBar(prgBar, dtChiTietDonThuocCu.Rows.Count, true);
                        foreach (DataRow row in dtChiTietDonThuocCu.AsEnumerable())
                        {
                            int idThuoc = Utility.Int32Dbnull(row["id_thuoc"]);
                            DataRow[] drv = m_dtDanhmucthuoc.Select("id_thuoc = " + idThuoc + " ");
                            if (drv.Any())
                            {
                                DataTable dtThuoc1 = drv.Take(1).CopyToDataTable();
                                foreach (DataRow row2 in dtThuoc1.AsEnumerable())
                                {
                                    AllowDrugChanged = false;
                                    txtDrugID.Text = idThuoc.ToString();
                                    txtPrice.Text = row2["GIA_BAN"].ToString();
                                    //txtSurcharge.Text = row2["PHU_THU"].ToString();
                                    txtDrug_Name.Text = row[DmucThuoc.Columns.TenThuoc].ToString();
                                    txtDonViDung.Text = row[DmucDonthuocmauChitiet.Columns.DonviTinh].ToString();
                                    txtSoluong.Text = row[KcbDonthuocChitiet.Columns.SoLuong].ToString();
                                    txtSoLuongDung.Text = row[KcbDonthuocChitiet.Columns.SoluongDung].ToString();
                                    txtSolan.Text = row[KcbDonthuocChitiet.Columns.SolanDung].ToString();
                                    txtCachDung.Text = row[KcbDonthuocChitiet.Columns.CachDung].ToString();
                                    txtChiDanDungThuoc.Text = row["mota_them_chitiet"].ToString();
                                    AllowDrugChanged = true;
                                }
                                cmdAddDetail_Click(cmdAddDetail, new EventArgs());
                                Thread.Sleep(250);
                            }
                            else
                            {
                                Utility.ShowMsg("Thuốc không có trong kho để kê đơn");
                            }
                            UIAction.SetValue4Prg(prgBar, 1);
                            Application.DoEvents();
                        }

                    }
                    prgBar.Visible = false;
                }
            }
        }

    }
}