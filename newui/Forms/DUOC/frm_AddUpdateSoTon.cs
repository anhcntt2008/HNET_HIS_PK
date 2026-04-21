using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using SubSonic;
using VNS.Libs;
using VNS.HIS.DAL;
using VNS.Properties;

namespace VNS.HIS.UI.THUOC
{
    public partial class frm_AddUpdateSoTon : Form
    {
        public bool b_Cancel = false;

        public delegate void laythongtin();

        private string KIEU_THUOC_VT = "THUOC";
        public laythongtin MyGetData;
        public frm_AddUpdateSoTon()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            dtNgayHetHan.Value = globalVariables.SysDate;
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void InitStocks()
        {
            _mDtDataKhoNhap = KIEU_THUOC_VT == "THUOC" ? CommonLoadDuoc.LAYTHONGTIN_KHOTHUOC_CHAN() : CommonLoadDuoc.LAYTHONGTIN_KHOVATTU_CHAN();
            txtKhonhap.Init(_mDtDataKhoNhap, new List<string>() { TDmucKho.Columns.IdKho, TDmucKho.Columns.MaKho, TDmucKho.Columns.TenKho });
        }
        private DataTable _mDtDataKhoNhap = new DataTable();
        private DataTable _mDtDataNhaCungCap = new DataTable();
        private void frm_AddUpdateSoTon_Load(object sender, EventArgs e)
        {
            InitStocks();
            txtnhacungcap.Init();
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            if(dtNgayHetHan.Value< globalVariables.SysDate)
            {
                Utility.ShowMsg("Ngày hết hạn không được nhỏ hơn ngày hiện tại","Thông báo",MessageBoxIcon.Error);
                dtNgayHetHan.Focus();
                return;
            }
            if(Utility.Int32Dbnull(txtSoLuong.Text)<=0)
            {
                Utility.ShowMsg("Số lượng không thể >0\n Mời bạn xem lại", "Thông báo", MessageBoxIcon.Error);
                txtSoLuong.Focus();
                return;
            }
            SqlQuery sqlQuery = new Select().From(TDmucKho.Schema)
                .Where(TDmucKho.Columns.IdKho).IsEqualTo(Utility.Int32Dbnull(txtKhonhap.MyID));
            if(sqlQuery.GetRecordCount()<=0)
            {
                Utility.ShowMsg("Bạn phải chọn kho thuốc để thực hiện", "Thông báo", MessageBoxIcon.Error);
                txtKhonhap.Focus();
                return;
            }

            int soluong = Utility.Int32Dbnull(txtSoLuong.Text);
            int IdThuoc = Utility.Int32Dbnull(txtID_Thuoc.Text);
            int id_kho = Utility.Int32Dbnull(txtKhonhap.MyID);
            decimal vat = Utility.DecimaltoDbnull(txtVAT.Text);
            decimal dongia = Utility.DecimaltoDbnull(txtGiaNhap.Text);
            decimal giaban = Utility.DecimaltoDbnull(txtGiaBan.Text);
            decimal giabhyt = Utility.DecimaltoDbnull(txtgiabhyt.Text);
            decimal phuthutt = Utility.DecimaltoDbnull(txtphuthudt.Text);
            decimal phuthudt = Utility.DecimaltoDbnull(txtphuthutt.Text);
            DateTime ngayhethan = dtNgayHetHan.Value.Date;
            long idthuockho = -1;
            StoredProcedure sp = SPs.ThuocNhapkhoOutput(ngayhethan,
                dongia, giaban,
               soluong, Utility.DecimaltoDbnull(vat),
                IdThuoc, id_kho, txtnhacungcap.myCode,
                txtsolo.Text.Trim(), txtsodangky.Text.Trim(), txtttthau.Text.Trim(),
                -1, idthuockho, globalVariables.SysDate, giabhyt, phuthutt,
              phuthudt,KIEU_THUOC_VT    , "", "", "", "");

            sp.Execute();
            idthuockho = Utility.Int64Dbnull(sp.OutputValues[0], -1);
            if(MyGetData!=null)
            {
                MyGetData();
            }
            b_Cancel = true;
            this.Close();
          
        }
    }
}
