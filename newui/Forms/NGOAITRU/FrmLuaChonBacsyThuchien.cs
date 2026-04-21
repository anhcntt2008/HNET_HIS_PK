using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Input;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using KeyEventArgs = System.Windows.Forms.KeyEventArgs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
    public partial class FrmLuaChonBacsyThuchien : Form
    {
        public FrmLuaChonBacsyThuchien()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            dtpngaythuchien.Value = globalVariables.SysDate;
        }

        private KcbLuotkham objLuotkham = null;
        private void txtSoPhieu_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    //string sophieu = txtSoPhieu.Text;
                    //sophieu = sophieu.Insert(6, ".");
                    grdChidinh.DataSource = null; 
                    if(string.IsNullOrEmpty(txtSoPhieu.Text)) return;
                    objLuotkham  = new Select().From(KcbLuotkham.Schema)
                    .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(txtSoPhieu.Text)
                    .ExecuteSingle<KcbLuotkham>();
                    if (objLuotkham != null)
                    {
                        DataTable dt = SPs.KcbLaythongtinchidinhTheosophieu(Utility.sDbnull(txtSoPhieu.Text), "").GetDataSet().Tables[0];
                        if (dt.Rows.Count <= 0)
                        {
                            Utility.ShowMsg("Số phiếu không tồn tại! \n Mời bạn check lại với phòng khám");
                        }
                        else
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                txtidbenhnhan.Text = Utility.sDbnull(row["id_benhnhan"], "");
                                txtmathebhyt.Text = Utility.sDbnull(row["mathe_bhyt"], "");
                                txthovaten.Text = Utility.sDbnull(row["ten_benhnhan"], "");
                                txtgioitinh.Text = Utility.sDbnull(row["gioi_tinh"], "");
                                txtnamsinh.Text = Utility.sDbnull(row["nam_sinh"], "");
                            }
                            grdChidinh.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:"+ ex.Message);
            }
        }

        public bool Kiemtrangayylenh(GridEXRow row )
        {
            if (Convert.ToDateTime(row.Cells["ngay_chidinh"].Value) > dtpngaythuchien.Value)
            {
                Utility.ShowMsg("Ngày thực hiện đang nhỏ hơn ngày chỉ định. \n Bạn cần xem lại thông tin!", "Cảnh báo" , MessageBoxIcon.Warning); 
                return false;
            } 
            return true;
        }
        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (objLuotkham != null)
                {
                    foreach (GridEXRow row in grdChidinh.GetCheckedRows())
                    {
                        if (!Kiemtrangayylenh(row))
                        {
                            continue;
                        }
                        else
                        {
                          new Update(KcbChidinhclsChitiet.Schema)
                          .Set(KcbChidinhclsChitiet.Columns.IdBacsiThuchien).EqualTo(Utility.Int32Dbnull(txtnhanvien.MyID, -1))
                          .Set(KcbChidinhclsChitiet.Columns.NgayThuchien).EqualTo(dtpngaythuchien.Value)
                          .Set(KcbChidinhclsChitiet.Columns.KetQua).EqualTo(Utility.sDbnull(row.Cells["ket_qua"].Value))
                          .Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(Utility.sDbnull(txtnhanvien.MyCode))
                          .Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(4)
                          .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh)
                          .IsEqualTo(Utility.Int32Dbnull(row.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, ""))
                          .Execute(); 
                          THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                                string.Format("Cập nhật người thực hiện cho dịch vụ: {0} - {2} cho người bệnh {1}",
                                Utility.Int32Dbnull(row.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, ""),
                                objLuotkham.MaLuotkham, Utility.sDbnull(row.Cells["ten_chitietdichvu"].Value, "")), action.Update, "UI"); 
                            row.BeginEdit();
                            row.Cells["nguoi_thuchien"].Value = txtnhanvien.Text;
                            row.Cells["ngay_thuchien"].Value = dtpngaythuchien.Value;
                            row.EndEdit();
                        }
                       
                    }
                    txtThongbao.Text = @"Cập nhật thành công!"; 
                }
                                        
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void FrmLuaChonBacsyThuchien_Load(object sender, EventArgs e)
        {
            try
            {
                txtnhanvien.Init(globalVariables.gv_dtDmucNhanvien,
                             new List<string>
                                  {
                                      DmucNhanvien.Columns.IdNhanvien,
                                      DmucNhanvien.Columns.MaNhanvien,
                                      DmucNhanvien.Columns.TenNhanvien
                                  });
                if (globalVariables.gv_intIDNhanvien <= 0)
                {
                    txtnhanvien.SetId(-1);
                }
                else
                {
                    txtnhanvien.SetId(globalVariables.gv_intIDNhanvien);
                }
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            bool kt = true;
            foreach (GridEXRow row in grdChidinh.GetDataRows())
            {
                if (Utility.sDbnull(row.Cells["nguoi_thuchien"].Value,"") == "")
                {
                    kt = false;
                    break;
                }
            }
            if (!kt)
            {
                if (Utility.AcceptQuestion( "Danh sách dịch vụ chưa được chọn thực hiện hết. /n Bạn có đồng ý thoát không?","Cảnh báo", true))
                {
                    this.Close();
                    this.Dispose();
                    objLuotkham = null;
                }
            }
            else
            {
                this.Close();
                this.Dispose();
                objLuotkham = null;
            }
          
        }

        private void txtSoPhieu_TextChanged(object sender, EventArgs e)
        {
            if (txtSoPhieu.Text.Length >= 8)
            {
                grdChidinh.DataSource = null;
                if (string.IsNullOrEmpty(txtSoPhieu.Text)) return;
                 objLuotkham = new Select().From(KcbLuotkham.Schema)
                .Where(KcbLuotkham.Columns.MaLuotkham).IsEqualTo(txtSoPhieu.Text)
                .ExecuteSingle<KcbLuotkham>();
                if (objLuotkham != null)
                {
                    DataTable dt =  SPs.KcbLaythongtinchidinhTheosophieu(Utility.sDbnull(txtSoPhieu.Text),"").GetDataSet().Tables[0];
                    if (dt.Rows.Count <= 0)
                    {
                        Utility.ShowMsg("Số phiếu không tồn tại! \n Mời bạn check lại với phòng khám");
                    }
                    else
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            txtidbenhnhan.Text = Utility.sDbnull(row["id_benhnhan"], "");
                            txtmathebhyt.Text = Utility.sDbnull(row["mathe_bhyt"], "");
                            txthovaten.Text = Utility.sDbnull(row["ten_benhnhan"], "");
                            txtgioitinh.Text = Utility.sDbnull(row["gioi_tinh"], "");
                            txtnamsinh.Text = Utility.sDbnull(row["nam_sinh"], "");
                        }
                        grdChidinh.DataSource = dt;
                    }
                }
            }
        }

        private void ctxDelDrug_Opening(object sender, CancelEventArgs e)
        {
            try
            {
                if (objLuotkham != null)
                {
                    foreach (GridEXRow row in grdChidinh.GetCheckedRows())
                    {
                        new Update(KcbChidinhclsChitiet.Schema)
                            .Set(KcbChidinhclsChitiet.Columns.IdBacsiThuchien).EqualTo(Utility.Int32Dbnull(-1))
                            .Set(KcbChidinhclsChitiet.Columns.NgayThuchien).EqualTo(null)
                            .Set(KcbChidinhclsChitiet.Columns.KetQua).EqualTo("")
                            .Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo("")
                            .Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(0)
                            .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh)
                            .IsEqualTo(Utility.Int32Dbnull(row.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, ""))
                            .Execute();
                        THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                            string.Format("Hủy thực hiện cho dịch vụ: {0} - {2} cho người bệnh {1}", Utility.Int32Dbnull(row.Cells[KcbChidinhclsChitiet.Columns.IdChitietchidinh].Value, ""),
                            objLuotkham.MaLuotkham, Utility.sDbnull(row.Cells["ten_chitietdichvu"].Value, "")), action.Update, "UI");

                    }
                    txtThongbao.Text = @"Cập nhật thành công!";
                }

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void FrmLuaChonBacsyThuchien_FormClosed(object sender, FormClosedEventArgs e)
        {
            cmdExit.PerformClick();
        }
    }
}
