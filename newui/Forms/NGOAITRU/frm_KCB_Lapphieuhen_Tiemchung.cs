using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.NGOAITRU
{
    public partial class frm_KCB_Lapphieuhen_Tiemchung : Form
    {
        private bool AllowedChangedEvents;
        private DataSet dsData = new DataSet();
        public KcbDanhsachBenhnhan objBN = null;
        public KcbLuotkham objLuotkham = null;
        //private bool quyen_chonmui_hentiemchung;
        //private bool quyencapnhatketqua;

        public frm_KCB_Lapphieuhen_Tiemchung()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            InitEvents();
        }

        private void InitEvents()
        {
            Load += frm_KCB_Lapphieuhen_Tiemchung_Load;
            KeyDown += frm_KCB_Lapphieuhen_Tiemchung_KeyDown;
            chkMuithu1.CheckedChanged += _CheckedChanged;
            chkMuithu2.CheckedChanged += _CheckedChanged;
            chkMuithu3.CheckedChanged += _CheckedChanged;
            chkMuithu4.CheckedChanged += _CheckedChanged;
            chkMuithu5.CheckedChanged += _CheckedChanged;
            cmdSave.Click += cmdSave_Click;
            cmdExit.Click += cmdExit_Click;
            cmdPrint.Click += cmdPrint_Click;

            grdList.SelectionChanged += grdList_SelectionChanged;
            txtDichvuTiemchung._OnEnterMe += txtDichvuTiemchung__OnEnterMe;
            txtNguoitiem1._OnEnterMe += txtNguoitiem1__OnEnterMe;
            txtNguoitiem2._OnEnterMe += txtNguoitiem2__OnEnterMe;
            txtNguoitiem3._OnEnterMe += txtNguoitiem3__OnEnterMe;
            txtNguoitiem4._OnEnterMe += txtNguoitiem4__OnEnterMe;
            txtNguoitiem5._OnEnterMe += txtNguoitiem5__OnEnterMe;
            dtpNgayhen1.ValueChanged += datetime_ValueChanged;
            dtpNgayhen2.ValueChanged += datetime_ValueChanged;
            dtpNgayhen3.ValueChanged += datetime_ValueChanged;
            dtpNgayhen4.ValueChanged += datetime_ValueChanged;
            dtpNgayhen5.ValueChanged += datetime_ValueChanged;

            dtpNgaytiem1.ValueChanged += datetime_ValueChanged;
            dtpNgaytiem2.ValueChanged += datetime_ValueChanged;
            dtpNgaytiem3.ValueChanged += datetime_ValueChanged;
            dtpNgaytiem4.ValueChanged += datetime_ValueChanged;
            dtpNgaytiem5.ValueChanged += datetime_ValueChanged;

            mnuDelete.Click += mnuDelete_Click;
            txtDichvuTiemchung._OnShowData += txtDichvuTiemchung__OnShowData;
            chkMuihen.CheckedChanged += chkMuihen_CheckedChanged;

            cmdDatiem1.Click += Datiem_Click;
            cmdDatiem2.Click += Datiem_Click;
            cmdDatiem3.Click += Datiem_Click;
            cmdDatiem4.Click += Datiem_Click;
            cmdDatiem5.Click += Datiem_Click;

            cmdChuatiem1.Click += Chuatiem_Click;
            cmdChuatiem2.Click += Chuatiem_Click;
            cmdChuatiem3.Click += Chuatiem_Click;
            cmdChuatiem4.Click += Chuatiem_Click;
            cmdChuatiem5.Click += Chuatiem_Click;
            txtMaluotkham.KeyDown += txtMaluotkham_KeyDown;
            txttest._OnSaveAs +=txttest__OnSaveAs;
            txttest._OnShowData+=txttest__OnShowData;
        }
        void txttest__OnShowData()
        {
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txttest.LOAI_DANHMUC);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txttest.myCode;
                txttest.Init();
                txttest.SetCode(oldCode);
                txttest.Focus();
            }
        }
        void txttest__OnSaveAs()
        {
            if (Utility.DoTrim(txttest.Text) == "") return;
            DMUC_DCHUNG _DMUC_DCHUNG = new DMUC_DCHUNG(txttest.LOAI_DANHMUC);
            _DMUC_DCHUNG.SetStatus(true, txttest.Text);
            _DMUC_DCHUNG.ShowDialog();
            if (!_DMUC_DCHUNG.m_blnCancel)
            {
                string oldCode = txttest.myCode;
                txttest.Init();
                txttest.SetCode(oldCode);
                txttest.Focus();
            }
        }
        private void txtMaluotkham_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string fullCode = Utility.AutoFullPatientCode(Utility.DoTrim(txtMaluotkham.Text));
                objLuotkham = KcbLuotkham.FetchByID(fullCode);
                txtMaluotkham.Text = fullCode;
                if (objLuotkham == null)
                {
                    Text = @"Mời bạn nhập lại mã lượt khám đúng để tìm Bệnh nhân cần hẹn tiêm chủng";
                    dsData.Clear();
                    txtNguoitiem1.SetId(-1);
                    txtNguoitiem2.SetId(-1);
                    txtNguoitiem3.SetId(-1);
                    txtNguoitiem4.SetId(-1);
                    txtNguoitiem5.SetId(-1);
                    chkMuithu1.Checked =
                        chkMuithu2.Checked = chkMuithu3.Checked = chkMuithu4.Checked = chkMuithu5.Checked = false;
                    dtpNgayhen1.Value = dtpNgayhen2.Value = dtpNgayhen3.Value = dtpNgayhen4.Value = dtpNgayhen5.Value
                        =
                        dtpNgaytiem1.Value =
                            dtpNgaytiem2.Value =
                                dtpNgaytiem3.Value = dtpNgaytiem4.Value = dtpNgaytiem5.Value = globalVariables.SysDate;
                    cmdDatiem1.Enabled =
                        cmdDatiem2.Enabled = cmdDatiem3.Enabled = cmdDatiem4.Enabled = cmdDatiem5.Enabled
                            =
                            cmdChuatiem1.Enabled =
                                cmdChuatiem2.Enabled =
                                    cmdChuatiem3.Enabled = cmdChuatiem4.Enabled = cmdChuatiem5.Enabled = false;
                    txtMaluotkham.SelectAll();
                    txtMaluotkham.Focus();
                }
                else
                {
                    objBN = KcbDanhsachBenhnhan.FetchByID(objLuotkham.IdBenhnhan);
                    Text = string.Format("Lập phiếu hẹn tiêm chủng cho Bệnh nhân {0} - {1}", objLuotkham.MaLuotkham,
                        objBN.TenBenhnhan);
                    Getdata();
                }
                chkMuithu1.Enabled =
                    chkMuithu2.Enabled =
                        chkMuithu3.Enabled =
                            chkMuithu4.Enabled =
                                chkMuithu5.Enabled = Utility.isValidGrid(grdList);
            }
        }

        private void Chuatiem_Click(object sender, EventArgs e)
        {
            var cmd = sender as UIButton;
            if (cmd.Name == cmdChuatiem1.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=1 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
                    dsData.Tables[1].AcceptChanges();
                    cmdChuatiem1.Enabled = false;
                    cmdDatiem1.Enabled = !cmdChuatiem1.Enabled;
                    chkMuithu1.Enabled = txtNguoitiem1.Enabled = dtpNgaytiem1.Enabled = dtpNgayhen1.Enabled = true;
                }
                else
                {
                    cmdChuatiem1.Enabled = cmdDatiem1.Enabled = false;
                }
            }
            else if (cmd.Name == cmdChuatiem2.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=2 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
                    dsData.Tables[1].AcceptChanges();
                    cmdChuatiem2.Enabled = false;
                    cmdDatiem2.Enabled = !cmdChuatiem2.Enabled;
                    chkMuithu2.Enabled = txtNguoitiem2.Enabled = dtpNgaytiem2.Enabled = dtpNgayhen2.Enabled = true;
                }
                else
                {
                    cmdChuatiem2.Enabled = cmdDatiem2.Enabled = false;
                }
            }
            else if (cmd.Name == cmdChuatiem3.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=3 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
                    dsData.Tables[1].AcceptChanges();
                    cmdChuatiem3.Enabled = false;
                    cmdDatiem3.Enabled = !cmdChuatiem3.Enabled;
                    chkMuithu3.Enabled = txtNguoitiem3.Enabled = dtpNgaytiem3.Enabled = dtpNgayhen3.Enabled = true;
                }
                else
                {
                    cmdChuatiem3.Enabled = cmdDatiem3.Enabled = false;
                }
            }
            else if (cmd.Name == cmdChuatiem4.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=4 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
                    dsData.Tables[1].AcceptChanges();
                    cmdChuatiem4.Enabled = false;
                    cmdDatiem4.Enabled = !cmdChuatiem4.Enabled;
                    chkMuithu4.Enabled = txtNguoitiem4.Enabled = dtpNgaytiem4.Enabled = dtpNgayhen4.Enabled = true;
                }
                else
                {
                    cmdChuatiem4.Enabled = cmdDatiem1.Enabled = false;
                }
            }
            else if (cmd.Name == cmdChuatiem5.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=5 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
                    dsData.Tables[1].AcceptChanges();
                    cmdChuatiem5.Enabled = false;
                    cmdDatiem5.Enabled = !cmdChuatiem5.Enabled;
                    chkMuithu5.Enabled = txtNguoitiem5.Enabled = dtpNgaytiem5.Enabled = dtpNgayhen5.Enabled = true;
                }
                else
                {
                    cmdChuatiem5.Enabled = cmdDatiem5.Enabled = false;
                }
            }
        }

        private void Datiem_Click(object sender, EventArgs e)
        {
            var cmd = sender as UIButton;
            if (cmd.Name == cmdDatiem1.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=1 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 1;
                    dsData.Tables[1].AcceptChanges();
                    cmdChuatiem1.Enabled = true;
                    cmdDatiem1.Enabled = !cmdChuatiem1.Enabled;
                    txtNguoitiem1.Enabled = dtpNgaytiem1.Enabled = dtpNgayhen1.Enabled = false;
                    chkMuithu1.Enabled = true;
                }
                else
                {
                    cmdChuatiem1.Enabled = cmdDatiem1.Enabled = false;
                }
            }
            else if (cmd.Name == cmdDatiem2.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=2 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 1;
                    dsData.Tables[1].AcceptChanges();
                    cmdChuatiem2.Enabled = true;
                    cmdDatiem2.Enabled = !cmdChuatiem2.Enabled;
                   txtNguoitiem2.Enabled = dtpNgaytiem2.Enabled = dtpNgayhen2.Enabled = false;
                    chkMuithu2.Enabled = true;
                }
                else
                {
                    cmdChuatiem2.Enabled = cmdDatiem2.Enabled = false;
                }
            }
            else if (cmd.Name == cmdDatiem3.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=3 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 1;
                    dsData.Tables[1].AcceptChanges();
                    cmdChuatiem3.Enabled = true;
                    cmdDatiem3.Enabled = !cmdChuatiem3.Enabled;
                    dtpNgayhen3.Enabled = false;
                    txtNguoitiem3.Enabled = dtpNgaytiem3.Enabled = dtpNgayhen3.Enabled = false;
                    chkMuithu3.Enabled = true;
                }
                else
                {
                    cmdChuatiem3.Enabled = cmdDatiem3.Enabled = false;
                }
            }
            else if (cmd.Name == cmdDatiem4.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=4 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 1;
                    dsData.Tables[1].AcceptChanges();
                    cmdChuatiem4.Enabled = true;
                    cmdDatiem4.Enabled = !cmdChuatiem4.Enabled;
                    dtpNgayhen4.Enabled = false;
                    txtNguoitiem4.Enabled = dtpNgaytiem4.Enabled = dtpNgayhen4.Enabled = false;
                    chkMuithu4.Enabled = true;
                }
                else
                {
                    cmdChuatiem4.Enabled = cmdDatiem4.Enabled = false;
                }
            }
            else if (cmd.Name == cmdDatiem5.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=5 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 1;
                    dsData.Tables[1].AcceptChanges();
                    cmdChuatiem5.Enabled = true;
                    cmdDatiem5.Enabled = !cmdChuatiem5.Enabled;
                    dtpNgayhen5.Enabled = false;
                     txtNguoitiem5.Enabled = dtpNgaytiem5.Enabled = dtpNgayhen5.Enabled = false;
                    chkMuithu5.Enabled = true;
                }
                else
                {
                    cmdChuatiem5.Enabled = cmdDatiem5.Enabled = false;
                }
            }
        }

        private void grdList_SelectionChanged(object sender, EventArgs e)
        {
            LoadDetails();
        }

        private void chkMuihen_CheckedChanged(object sender, EventArgs e)
        {
            txtSongay.Enabled = chkMuihen.Checked;
            var songay = (int) Utility.DecimaltoDbnull(txtSongay.Text, 0);
            if (chkMuihen.Checked)
            {
                AllowedChangedEvents = false;
                dtpNgayhen2.Value = dtpNgayhen1.Value.AddDays(songay);
                dtpNgayhen3.Value = dtpNgayhen2.Value.AddDays(songay);
                dtpNgayhen4.Value = dtpNgayhen3.Value.AddDays(songay);
                dtpNgayhen5.Value = dtpNgayhen4.Value.AddDays(songay);
                AllowedChangedEvents = true;
            }
        }

        private void txtDichvuTiemchung__OnShowData()
        {
            var dmucDchung = new DMUC_DCHUNG(txtDichvuTiemchung.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtDichvuTiemchung.myCode;
                txtDichvuTiemchung.Init();
                txtDichvuTiemchung.SetCode(oldCode);
                txtDichvuTiemchung.Focus();
            }
        }

        private void mnuDelete_Click(object sender, EventArgs e)
        {
            if (objLuotkham == null || !Utility.isValidGrid(grdList)) return;
            string ErrMsg = "";
            if (
                Utility.AcceptQuestion(
                    string.Format("Bạn có chắc chắn muốn xóa phiếu hẹn tiêm chủng cho dịch vụ {0} hay không?",
                        Utility.getValueOfGridCell(grdList, "ten_loaidvu_tiemchung")), "Xác nhận xóa", true))
            {
                long id = Utility.Int64Dbnull(Utility.getValueOfGridCell(grdList, KcbPhieuhenTiemchung.Columns.Id), -1);
                ActionResult act = KCB_TIEMCHUNG.Xoaphieuhen(id, ref ErrMsg);
                if (act == ActionResult.Success)
                {
                    //Xóa khỏi bảng
                    DataRow[] arrDr = dsData.Tables[0].Select(KcbPhieuhenTiemchung.Columns.Id + "=" + id);
                    if (arrDr.Length > 0)
                        dsData.Tables[0].Rows.Remove(arrDr[0]);
                    arrDr = dsData.Tables[1].Select(KcbPhieuhenTiemchung.Columns.Id + "=" + id);
                    int count = arrDr.Length;
                    int idx = 0;
                    foreach (DataRow dr in dsData.Tables[1].Rows)
                    {
                        if (dr[KcbPhieuhenTiemchung.Columns.Id].ToString() == id.ToString())
                        {
                            idx++;
                            dsData.Tables[1].Rows.Remove(dr);
                            dsData.Tables[1].AcceptChanges();
                        }
                        if (idx < count)
                        {
                        }
                        else
                        {
                            break;    
                        }
                        
                    }
                    chkMuithu1.Enabled =
                        chkMuithu2.Enabled =
                            chkMuithu3.Enabled =
                                chkMuithu4.Enabled =
                                    chkMuithu5.Enabled = Utility.isValidGrid(grdList);
                }
            }
        }

        private void datetime_ValueChanged(object sender, EventArgs e)
        {
            if (!AllowedChangedEvents || objLuotkham == null || !Utility.isValidGrid(grdList)) return;
            var dtp = sender as DateTimePicker;
            if (dtp.Name == dtpNgayhen1.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=1 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dtp.Value;
                    arrDr[0]["sngay_hen"] = dtp.Text;
                    dsData.Tables[1].AcceptChanges();
                }
            }
            else if (dtp.Name == dtpNgayhen2.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=2 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dtp.Value;
                    arrDr[0]["sngay_hen"] = dtp.Text;
                    dsData.Tables[1].AcceptChanges();
                }
            }
            else if (dtp.Name == dtpNgayhen3.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=3 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dtp.Value;
                    arrDr[0]["sngay_hen"] = dtp.Text;
                    dsData.Tables[1].AcceptChanges();
                }
            }
            else if (dtp.Name == dtpNgayhen4.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=4 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dtp.Value;
                    arrDr[0]["sngay_hen"] = dtp.Text;
                    dsData.Tables[1].AcceptChanges();
                }
            }
            else if (dtp.Name == dtpNgayhen5.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=5 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dtp.Value;
                    arrDr[0]["sngay_hen"] = dtp.Text;
                    dsData.Tables[1].AcceptChanges();
                }
            }
            else if (dtp.Name == dtpNgaytiem1.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=1 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = dtp.Value;
                    arrDr[0]["sngay_tiem"] = dtp.Text;
                    dsData.Tables[1].AcceptChanges();
                }
            }
            else if (dtp.Name == dtpNgaytiem2.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=2 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = dtp.Value;
                    arrDr[0]["sngay_tiem"] = dtp.Text;
                    dsData.Tables[1].AcceptChanges();
                }
            }
            else if (dtp.Name == dtpNgaytiem3.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=3 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = dtp.Value;
                    arrDr[0]["sngay_tiem"] = dtp.Text;
                    dsData.Tables[1].AcceptChanges();
                }
            }
            else if (dtp.Name == dtpNgaytiem4.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=4 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = dtp.Value;
                    arrDr[0]["sngay_tiem"] = dtp.Text;
                    dsData.Tables[1].AcceptChanges();
                }
            }
            else if (dtp.Name == dtpNgaytiem5.Name)
            {
                DataRow[] arrDr =
                    dsData.Tables[1].Select("mui_thu=5 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
                if (arrDr.Length > 0)
                {
                    arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = dtp.Value;
                    arrDr[0]["sngay_tiem"] = dtp.Text;
                    dsData.Tables[1].AcceptChanges();
                }
            }
        }

        private void txtNguoitiem1__OnEnterMe()
        {
            DataRow[] arrDr =
                dsData.Tables[1].Select("mui_thu=1 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
            if (objLuotkham != null && Utility.Int32Dbnull(txtNguoitiem1.MyID, -1) > 0 && arrDr.Length > 0)
            {
                arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = txtNguoitiem1.MyID;
                dsData.Tables[1].AcceptChanges();
            }
        }

        private void txtNguoitiem2__OnEnterMe()
        {
            DataRow[] arrDr =
                dsData.Tables[1].Select("mui_thu=2 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
            if (objLuotkham != null && Utility.Int32Dbnull(txtNguoitiem2.MyID, -1) > 0 && arrDr.Length > 0)
            {
                arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = txtNguoitiem2.MyID;
                dsData.Tables[1].AcceptChanges();
            }
        }

        private void txtNguoitiem3__OnEnterMe()
        {
            DataRow[] arrDr =
                dsData.Tables[1].Select("mui_thu=3 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
            if (objLuotkham != null && Utility.Int32Dbnull(txtNguoitiem3.MyID, -1) > 0 && arrDr.Length > 0)
            {
                arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = txtNguoitiem3.MyID;
                dsData.Tables[1].AcceptChanges();
            }
        }

        private void txtNguoitiem4__OnEnterMe()
        {
            DataRow[] arrDr =
                dsData.Tables[1].Select("mui_thu=4 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
            if (objLuotkham != null && Utility.Int32Dbnull(txtNguoitiem4.MyID, -1) > 0 && arrDr.Length > 0)
            {
                arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = txtNguoitiem4.MyID;
                dsData.Tables[1].AcceptChanges();
            }
        }

        private void txtNguoitiem5__OnEnterMe()
        {
            DataRow[] arrDr =
                dsData.Tables[1].Select("mui_thu=5 AND ma_loaidvu_tiemchung='" + txtDichvuTiemchung.myCode + "'");
            if (objLuotkham != null && Utility.Int32Dbnull(txtNguoitiem5.MyID, -1) > 0 && arrDr.Length > 0)
            {
                arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = txtNguoitiem5.MyID;
                dsData.Tables[1].AcceptChanges();
            }
        }


        private void txtDichvuTiemchung__OnEnterMe()
        {
            if (objLuotkham == null || txtDichvuTiemchung.myCode == "-1") return;
            if (
                dsData.Tables[0].Select(KcbPhieuhenTiemchung.Columns.MaLoaidvuTiemchung + "='" +
                                        txtDichvuTiemchung.myCode + "'").Length > 0)
            {
                Utility.GotoNewRowJanus(grdList, KcbPhieuhenTiemchung.Columns.MaLoaidvuTiemchung,
                    txtDichvuTiemchung.myCode);
                LoadDetails();
            }
            else
            {
                var newItems = new KcbPhieuhenTiemchung();
                newItems.IdBenhnhan = objLuotkham.IdBenhnhan;
                newItems.MaLuotkham = objLuotkham.MaLuotkham;
                newItems.MaLoaidvuTiemchung = txtDichvuTiemchung.myCode;
                newItems.NgayTao = globalVariables.SysDate;
                newItems.NguoiTao = globalVariables.UserName;
                newItems.IsNew = true;
                newItems.Save();
                DataRow newDr = dsData.Tables[0].NewRow();
                newDr[KcbPhieuhenTiemchung.Columns.Id] = newItems.Id;
                newDr[KcbPhieuhenTiemchung.Columns.IdBenhnhan] = objLuotkham.IdBenhnhan;
                newDr[KcbPhieuhenTiemchung.Columns.MaLuotkham] = objLuotkham.MaLuotkham;
                newDr[KcbPhieuhenTiemchung.Columns.MaLoaidvuTiemchung] = txtDichvuTiemchung.myCode;
                newDr["ten_loaidvu_tiemchung"] = txtDichvuTiemchung.Text;
                newDr[KcbPhieuhenTiemchung.Columns.NgayTao] = globalVariables.SysDate;
                newDr[KcbPhieuhenTiemchung.Columns.NguoiTao] = globalVariables.UserName;
                dsData.Tables[0].Rows.Add(newDr);
                dsData.AcceptChanges();
                Utility.GotoNewRowJanus(grdList, KcbPhieuhenTiemchung.Columns.MaLoaidvuTiemchung,
                    txtDichvuTiemchung.myCode);
                LoadDetails();
            }
            chkMuithu1.Enabled =
                chkMuithu2.Enabled =
                    chkMuithu3.Enabled =
                        chkMuithu4.Enabled =
                            chkMuithu5.Enabled = Utility.isValidGrid(grdList);
        }

        private void LoadDetails()
        {
            try
            {
                if (!Utility.isValidGrid(grdList)) return;
                string id = Utility.GetValueFromGridColumn(grdList, KcbPhieuhenTiemchungChitiet.Columns.Id);
                chkMuithu1.Enabled =
                    chkMuithu2.Enabled =
                        chkMuithu3.Enabled =
                            chkMuithu4.Enabled =
                                chkMuithu5.Enabled = Utility.isValidGrid(grdList);
                txtDichvuTiemchung.SetCode(Utility.GetValueFromGridColumn(grdList,
                    KcbPhieuhenTiemchung.Columns.MaLoaidvuTiemchung));
                DataRow[] arrDr = dsData.Tables[1].Select("id='" + id + "'");
                if (arrDr.Length > 0)
                {
                    IEnumerable<DataRow> q = from p in arrDr.AsEnumerable()
                        where Utility.sDbnull(p[KcbPhieuhenTiemchungChitiet.Columns.MuiThu], "0") == "1"
                        select p;
                    if (q.Any())
                    {
                        chkMuithu1.Checked = true;
                        dtpNgayhen1.Text = Utility.sDbnull(q.FirstOrDefault()["sngay_hen"]);
                        txtNguoitiem1.SetId(q.FirstOrDefault()["nguoi_tiem"]);
                        dtpNgaytiem1.Text = Utility.sDbnull(q.FirstOrDefault()["sngay_tiem"]);
                        cmdDatiem1.Enabled = q.FirstOrDefault()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai].ToString() == "0";
                        cmdChuatiem1.Enabled = !cmdDatiem1.Enabled;
                        chkMuithu1.Enabled = cmdDatiem1.Enabled; 
                    }
                    else
                    {
                        chkMuithu1.Checked = false;
                        dtpNgayhen1.Value = globalVariables.SysDate;
                        txtNguoitiem1.Enabled = true;
                        txtNguoitiem1.SetId(-1);
                        dtpNgaytiem1.Value = globalVariables.SysDate;
                        chkMuithu1.Enabled = cmdDatiem1.Enabled = cmdChuatiem1.Enabled = false;
                    }
                    dtpNgayhen1.Enabled = !q.Any() ||
                                          Utility.ByteDbnull(
                                              q.FirstOrDefault()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]) <= 0;
                    q = from p in arrDr.AsEnumerable()
                        where Utility.sDbnull(p[KcbPhieuhenTiemchungChitiet.Columns.MuiThu], "0") == "2"
                        select p;
                    if (q.Any())
                    {
                        chkMuithu2.Checked = true;
                        dtpNgayhen2.Text = Utility.sDbnull(q.FirstOrDefault()["sngay_hen"]);
                        txtNguoitiem2.SetId(q.FirstOrDefault()["nguoi_tiem"]);
                        dtpNgaytiem2.Text = Utility.sDbnull(q.FirstOrDefault()["sngay_tiem"]);
                        cmdDatiem2.Enabled =
                            q.FirstOrDefault()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai].ToString() == "0";
                        cmdChuatiem2.Enabled = !cmdDatiem2.Enabled;
                        chkMuithu2.Enabled = cmdDatiem2.Enabled; 
                    }
                    else
                    {
                        chkMuithu2.Checked = false;
                        dtpNgayhen2.Value = globalVariables.SysDate;
                        txtNguoitiem2.SetId(-1);
                        txtNguoitiem2.Enabled = true;
                        dtpNgaytiem2.Value = globalVariables.SysDate;
                        chkMuithu2.Enabled = true;
                        cmdDatiem2.Enabled = cmdChuatiem2.Enabled = false;
                    }
                    dtpNgayhen2.Enabled = !q.Any() ||
                                          Utility.ByteDbnull(
                                              q.FirstOrDefault()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]) <= 0;
                    q = from p in arrDr.AsEnumerable()
                        where Utility.sDbnull(p[KcbPhieuhenTiemchungChitiet.Columns.MuiThu], "0") == "3"
                        select p;
                    if (q.Any())
                    {
                        chkMuithu3.Checked = true;
                        dtpNgayhen3.Text = Utility.sDbnull(q.FirstOrDefault()["sngay_hen"]);
                        txtNguoitiem3.SetId(q.FirstOrDefault()["nguoi_tiem"]);
                        dtpNgaytiem3.Text = Utility.sDbnull(q.FirstOrDefault()["sngay_tiem"]);
                        cmdDatiem3.Enabled =
                            q.FirstOrDefault()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai].ToString() == "0";
                        cmdChuatiem3.Enabled = !cmdDatiem3.Enabled;
                        chkMuithu3.Enabled = cmdDatiem3.Enabled; 
                    }
                    else
                    {
                        chkMuithu3.Checked = false;
                        dtpNgayhen3.Value = globalVariables.SysDate;
                        txtNguoitiem3.SetId(-1);
                        txtNguoitiem3.Enabled = true;
                        dtpNgaytiem3.Value = globalVariables.SysDate;
                        chkMuithu3.Enabled = true;
                         cmdDatiem3.Enabled = cmdChuatiem2.Enabled = false;
                    }
                    dtpNgayhen3.Enabled = !q.Any() ||
                                          Utility.ByteDbnull(
                                              q.FirstOrDefault()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]) <= 0;
                    q = from p in arrDr.AsEnumerable()
                        where Utility.sDbnull(p[KcbPhieuhenTiemchungChitiet.Columns.MuiThu], "0") == "4"
                        select p;
                    if (q.Any())
                    {
                        chkMuithu4.Checked = true;
                        dtpNgayhen4.Text = Utility.sDbnull(q.FirstOrDefault()["sngay_hen"]);
                        txtNguoitiem4.SetId(q.FirstOrDefault()["nguoi_tiem"]);
                        dtpNgaytiem4.Text = Utility.sDbnull(q.FirstOrDefault()["sngay_tiem"]);
                        cmdDatiem4.Enabled =
                            q.FirstOrDefault()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai].ToString() == "0";
                         cmdChuatiem4.Enabled = !cmdDatiem4.Enabled;
                         chkMuithu4.Enabled = cmdDatiem4.Enabled; 
                    }
                    else
                    {
                        chkMuithu4.Checked = false;
                        dtpNgayhen4.Value = globalVariables.SysDate;
                        txtNguoitiem4.SetId(-1);
                        txtNguoitiem4.Enabled = true;
                        dtpNgaytiem4.Value = globalVariables.SysDate;
                        chkMuithu4.Enabled = true;
                      cmdDatiem4.Enabled = cmdChuatiem4.Enabled = false;
                    }
                    dtpNgayhen4.Enabled = !q.Any() ||
                                          Utility.ByteDbnull(
                                              q.FirstOrDefault()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]) <= 0;
                    q = from p in arrDr.AsEnumerable()
                        where Utility.sDbnull(p[KcbPhieuhenTiemchungChitiet.Columns.MuiThu], "0") == "5"
                        select p;
                    if (q.Any())
                    {
                        chkMuithu5.Checked = true;
                        dtpNgayhen5.Text = Utility.sDbnull(q.FirstOrDefault()["sngay_hen"]);
                        txtNguoitiem5.SetId(q.FirstOrDefault()["nguoi_tiem"]);
                        dtpNgaytiem5.Text = Utility.sDbnull(q.FirstOrDefault()["sngay_tiem"]);
                        cmdDatiem5.Enabled =
                            q.FirstOrDefault()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai].ToString() == "0";
                      cmdChuatiem5.Enabled = !cmdDatiem5.Enabled;
                      chkMuithu5.Enabled = cmdDatiem5.Enabled; 
                    }
                    else
                    {
                        chkMuithu5.Checked = false;
                        dtpNgayhen5.Value = globalVariables.SysDate;
                        txtNguoitiem5.SetId(-1);
                        txtNguoitiem5.Enabled = true;
                        dtpNgaytiem5.Value = globalVariables.SysDate;
                        chkMuithu5.Enabled = true;
                         cmdDatiem5.Enabled = cmdChuatiem5.Enabled = false;
                    }
                    dtpNgayhen5.Enabled = !q.Any() ||
                                          Utility.ByteDbnull(
                                              q.FirstOrDefault()[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]) <= 0;
                }
                else
                {
                    ResetView();
                }
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
        }

        private void ResetView()
        {
            chkMuithu1.Checked = false;
            chkMuithu2.Checked = false;
            chkMuithu3.Checked = false;
            chkMuithu4.Checked = false;
            chkMuithu5.Checked = false;

            dtpNgayhen1.Value =
            dtpNgayhen2.Value = dtpNgayhen3.Value = dtpNgayhen4.Value = dtpNgayhen5.Value = globalVariables.SysDate;
            cmdDatiem1.Enabled = cmdChuatiem1.Enabled = txtNguoitiem1.Enabled = dtpNgaytiem1.Enabled
                = cmdDatiem2.Enabled = cmdChuatiem2.Enabled = txtNguoitiem2.Enabled = dtpNgaytiem2.Enabled
                    = cmdDatiem3.Enabled = cmdChuatiem3.Enabled = txtNguoitiem3.Enabled = dtpNgaytiem3.Enabled
                        = cmdDatiem4.Enabled = cmdChuatiem4.Enabled = txtNguoitiem4.Enabled = dtpNgaytiem4.Enabled
                            =
                            cmdDatiem5.Enabled =
                                cmdChuatiem5.Enabled = txtNguoitiem5.Enabled = dtpNgaytiem5.Enabled = false;
        }


        private void cmdPrint_Click(object sender, EventArgs e)
        {

        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                cmdSave.Enabled = false;
                Utility.SetMsg(lblMsg, "", false);
                bool notAnyChecked = !chkMuithu1.Checked && !chkMuithu2.Checked && !chkMuithu3.Checked &&
                                     !chkMuithu4.Checked && !chkMuithu5.Checked;
                if (notAnyChecked && Utility.isValidGrid(grdList))
                {
                    Utility.ShowMsg(
                        "Bạn phải chọn ít nhất một mũi hẹn tiêm chủng. Nếu muốn xóa dịch vụ hẹn tiêm chủng, bạn nháy chuột phải vào lưới danh sách và chọn mục Xóa");
                    return;
                }
                if (objLuotkham == null || !Utility.isValidGrid(grdList) || notAnyChecked) return;
                var lstItems = new List<KcbPhieuhenTiemchungChitiet>();
                var lstDeleID = new List<long>();
                foreach (DataRow dr in dsData.Tables[1].Rows)
                {
                    if (dr[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1") //Insert
                    {
                        var newItem = new KcbPhieuhenTiemchungChitiet();
                        newItem.IsNew = true;
                        newItem.Id = Utility.Int64Dbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.Id]);
                        newItem.MuiThu = Utility.ByteDbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.MuiThu]);
                        newItem.NgayHen = (DateTime)dr[KcbPhieuhenTiemchungChitiet.Columns.NgayHen];
                        newItem.NguoiTiem = Utility.Int16Dbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem]);
                        if (dr[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] == DBNull.Value)
                            newItem.NgayTiem = null;
                        else
                            newItem.NgayTiem = (DateTime)dr[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem];
                        newItem.TrangThai = Utility.ByteDbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]);
                        newItem.GhiChu = "";
                        lstItems.Add(newItem);
                    }
                    else
                    {
                        if (dr["del"].ToString() == "1") //Delete
                        {
                            lstDeleID.Add((Int64)dr[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet]);
                        }
                        else //Update
                        {
                            KcbPhieuhenTiemchungChitiet newItem =
                                KcbPhieuhenTiemchungChitiet.FetchByID(
                                    dr[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString());
                            newItem.IsNew = false;
                            newItem.Id = Utility.Int64Dbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.Id]);
                            newItem.MuiThu = Utility.ByteDbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.MuiThu]);
                            newItem.NgayHen = (DateTime)dr[KcbPhieuhenTiemchungChitiet.Columns.NgayHen];
                            newItem.NguoiTiem = Utility.Int16Dbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem]);
                            if (dr[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] == DBNull.Value)
                                newItem.NgayTiem = null;
                            else
                                newItem.NgayTiem = (DateTime)dr[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem];
                            newItem.TrangThai = Utility.ByteDbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.TrangThai]);
                            newItem.GhiChu = "";
                            lstItems.Add(newItem);
                        }
                    }
                }
                string errMsg = "";
                ActionResult act = KCB_TIEMCHUNG.CapnhatPhieuhen(lstItems, lstDeleID, ref errMsg);
                if (act != ActionResult.Success)
                {
                    Utility.SetMsg(lblMsg, "Lỗi khi cập nhật phiếu hẹn tiêm chủng!", true);
                    Utility.ShowMsg(errMsg);
                }
                else
                {
                    int count = lstDeleID.Count;
                    int idx = 0;
                    foreach (DataRow dr in dsData.Tables[1].Rows)
                    {
                        if (lstDeleID.Contains(Utility.Int64Dbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet], -1)))
                        {
                            idx++;
                            dsData.Tables[1].Rows.Remove(dr);
                            dsData.Tables[1].AcceptChanges();
                        }
                        if (idx < count)
                        {
                        }
                        else
                        {
                            break; 
                        }
                     
                    }

                    foreach (DataRow dr in dsData.Tables[1].Rows)
                    {
                        IEnumerable<KcbPhieuhenTiemchungChitiet> q = from p in lstItems
                                                                     where p.Id == Utility.Int32Dbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.Id], -1)
                                                                           && p.MuiThu == Utility.Int32Dbnull(dr[KcbPhieuhenTiemchungChitiet.Columns.MuiThu], -1)
                                                                     select p;
                        if (q.Any())
                        {
                            dr[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet] = q.FirstOrDefault().IdChitiet;
                        }
                    }
                    Utility.SetMsg(lblMsg, "Cập nhật phiếu hẹn tiêm chủng thành công!", false);
                    cmdSave.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
                cmdSave.Enabled = true;
            }
           
        }

        private void _CheckedChanged(object sender, EventArgs e)
        {
            if (!AllowedChangedEvents || !Utility.isValidGrid(grdList)) return;
            var chk = sender as UICheckBox;
            if (chk == null) return;
            int tag = Utility.Int32Dbnull(chk.Tag, -1);
            int idPhieuhen = Utility.Int32Dbnull(Utility.getValueOfGridCell(grdList, KcbPhieuhenTiemchung.Columns.Id),
                -1);
            DataRow[] arrDr =
                dsData.Tables[1].Select("mui_thu = " + tag + " AND ma_loaidvu_tiemchung = '" + txtDichvuTiemchung.myCode +
                                        "'");
            switch (tag)
            {
                case 1:
                    if (arrDr.Length > 0) //Có dữ liệu mũi tương ứng
                    {
                        if (!chk.Checked) //bỏ mũi
                        {
                            if (arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
                            {
                                dsData.Tables[1].Rows.Remove(arrDr[0]);
                                cmdChuatiem1.Enabled = cmdDatiem1.Enabled = false;
                            }
                            else
                            {
                                if (Utility.Int32Dbnull(arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai], 0) > 0)
                                {
                                    Utility.ShowMsg(
                                        "Mũi 1 đã được đánh dấu hoặc xác nhận trạng thái đã tiêm nên bạn không thể bỏ mũi. Muốn bỏ mũi thì đánh dấu là chưa tiêm");
                                    chk.Checked = true;
                                }
                                arrDr[0]["del"] = 1; 
                                txtNguoitiem1.Enabled = false;
                            }
                        }
                        else //Hẹn mũi-->
                        {
                            if (arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
                                //99.99% ko bao giờ vào nhánh này
                            {
                            }
                            else
                            {
                                arrDr[0]["del"] = 0; //Khôi phục mũi đánh dấu  xóa thành ko xóa-->Sẽ update
                            }
                            dsData.Tables[1].AcceptChanges();
                            dtpNgaytiem1.Text = Utility.sDbnull(arrDr[0]["sngay_hen"]);
                            txtNguoitiem1.SetId(Utility.sDbnull(arrDr[0]["nguoi_tiem"]));
                            dtpNgaytiem1.Text = Utility.sDbnull(arrDr[0]["ngay_tiem"]);
                            cmdDatiem1.Enabled = Utility.sDbnull(arrDr[0]["trang_thai"], "0") == "0";
                            cmdChuatiem1.Enabled = !cmdDatiem1.Enabled;
                            txtNguoitiem1.Enabled = true;
                            //txtNguoitiem1.Enabled = dtpNgaytiem1.Enabled = false;
                        }
                    }
                    else //Chưa có mũi nào ứng với dịch vụ tiêm chủng đang chọn-->thêm mới vào DataTable
                    {
                        dtpNgayhen1.Enabled = chk.Enabled && chk.Checked;
                        if (chk.Checked) //Add to DataTable
                        {
                            DataRow newDr = dsData.Tables[1].NewRow();
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet] = -1;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.Id] = idPhieuhen;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.MuiThu] = 1;
                            newDr["ma_loaidvu_tiemchung"] = txtDichvuTiemchung.myCode;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dtpNgayhen1.Value;
                            newDr["sngay_hen"] = dtpNgayhen1.Text;
                            newDr["sngay_tiem"] = "";
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = -1;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = DBNull.Value;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.GhiChu] = "";
                            dsData.Tables[1].Rows.Add(newDr);
                            dsData.Tables[1].AcceptChanges();
                            cmdDatiem1.Enabled = true;
                            cmdChuatiem1.Enabled = !cmdDatiem1.Enabled;
                            txtNguoitiem1.Enabled = dtpNgaytiem1.Enabled = true;
                        }
                    }

                    break;
                case 2:
                    if (arrDr.Length > 0) //Có dữ liệu mũi tương ứng
                    {
                        if (!chk.Checked) //bỏ mũi
                        {
                            if (arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
                            {
                                dsData.Tables[1].Rows.Remove(arrDr[0]);
                                cmdChuatiem2.Enabled = cmdDatiem2.Enabled = false;
                            }
                            else
                            {
                                if (Utility.Int32Dbnull(arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai], 0) > 0)
                                {
                                    Utility.ShowMsg(
                                        "Mũi 2 đã được đánh dấu hoặc xác nhận trạng thái đã tiêm nên bạn không thể bỏ mũi. Muốn bỏ mũi thì đánh dấu là chưa tiêm");
                                    chk.Checked = true;
                                }
                                arrDr[0]["del"] = 1;
                                txtNguoitiem2.Enabled = false;
                            }
                        }
                        else //Hẹn mũi-->
                        {
                            if (arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
                            {
                            }
                            else
                            {
                                arrDr[0]["del"] = 0; //Khôi phục mũi đánh dấu  xóa thành ko xóa-->Sẽ update
                            }
                            dsData.Tables[1].AcceptChanges();
                            dtpNgaytiem2.Text = Utility.sDbnull(arrDr[0]["sngay_hen"]);
                            txtNguoitiem2.SetId(Utility.sDbnull(arrDr[0]["nguoi_tiem"]));
                            dtpNgaytiem2.Text = Utility.sDbnull(arrDr[0]["ngay_tiem"]);
                            cmdDatiem2.Enabled = Utility.sDbnull(arrDr[0]["trang_thai"], "0") == "0";
                            cmdChuatiem2.Enabled = !cmdDatiem2.Enabled;
                            txtNguoitiem2.Enabled = true;
                        }
                    }
                    else //Chưa có mũi nào ứng với dịch vụ tiêm chủng đang chọn-->thêm mới vào DataTable
                    {
                        dtpNgayhen2.Enabled = chk.Enabled && chk.Checked;
                        if (chk.Checked) //Add to DataTable
                        {
                            DataRow newDr = dsData.Tables[1].NewRow();
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet] = -1;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.Id] = idPhieuhen;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.MuiThu] = 2;
                            newDr["ma_loaidvu_tiemchung"] = txtDichvuTiemchung.myCode;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dtpNgayhen2.Value;
                            newDr["sngay_hen"] = dtpNgayhen2.Text;
                            newDr["sngay_tiem"] = "";
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = -1;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = DBNull.Value;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.GhiChu] = "";
                            dsData.Tables[1].Rows.Add(newDr);
                            dsData.Tables[1].AcceptChanges();
                            cmdDatiem2.Enabled = true;
                            cmdChuatiem2.Enabled = !cmdDatiem2.Enabled;
                            txtNguoitiem2.Enabled = dtpNgaytiem2.Enabled = true;
                        }
                    }
                    break;
                case 3:
                    if (arrDr.Length > 0) //Có dữ liệu mũi tương ứng
                    {
                        if (!chk.Checked) //bỏ mũi
                        {
                            if (arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
                            {
                                dsData.Tables[1].Rows.Remove(arrDr[0]);
                                cmdChuatiem3.Enabled = cmdDatiem3.Enabled = false;
                            }
                            else
                            {
                                if (Utility.Int32Dbnull(arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai], 0) > 0)
                                {
                                    Utility.ShowMsg(
                                        "Mũi 3 đã được đánh dấu hoặc xác nhận trạng thái đã tiêm nên bạn không thể bỏ mũi. Muốn bỏ mũi thì đánh dấu là chưa tiêm");
                                    chk.Checked = true;
                                }
                                arrDr[0]["del"] = 1;
                                txtNguoitiem3.Enabled = false;
                            }
                        }
                        else //Hẹn mũi-->
                        {
                            if (arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
                            {
                            }
                            else
                            {
                                arrDr[0]["del"] = 0; //Khôi phục mũi đánh dấu  xóa thành ko xóa-->Sẽ update
                            }
                            dsData.Tables[1].AcceptChanges();
                            dtpNgaytiem3.Text = Utility.sDbnull(arrDr[0]["sngay_hen"]);
                            txtNguoitiem3.SetId(Utility.sDbnull(arrDr[0]["nguoi_tiem"]));
                            dtpNgaytiem3.Text = Utility.sDbnull(arrDr[0]["ngay_tiem"]);
                            cmdDatiem3.Enabled = Utility.sDbnull(arrDr[0]["trang_thai"], "0") == "0";
                            cmdChuatiem3.Enabled = !cmdDatiem3.Enabled;
                            txtNguoitiem3.Enabled = true;
                        }
                    }
                    else //Chưa có mũi nào ứng với dịch vụ tiêm chủng đang chọn-->thêm mới vào DataTable
                    {
                        dtpNgayhen3.Enabled = chk.Enabled && chk.Checked;
                        if (chk.Checked) //Add to DataTable
                        {
                            DataRow newDr = dsData.Tables[1].NewRow();
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet] = -1;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.Id] = idPhieuhen;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.MuiThu] = 3;
                            newDr["ma_loaidvu_tiemchung"] = txtDichvuTiemchung.myCode;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dtpNgayhen3.Value;
                            newDr["sngay_hen"] = dtpNgayhen3.Text;
                            newDr["sngay_tiem"] = "";
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = -1;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = DBNull.Value;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.GhiChu] = "";
                            dsData.Tables[1].Rows.Add(newDr);
                            dsData.Tables[1].AcceptChanges();
                            cmdDatiem3.Enabled = true;
                            cmdChuatiem3.Enabled = !cmdDatiem3.Enabled;
                            txtNguoitiem3.Enabled = dtpNgaytiem3.Enabled = true;
                        }
                    }

                    break;
                case 4:
                    if (arrDr.Length > 0) //Có dữ liệu mũi tương ứng
                    {
                        if (!chk.Checked) //bỏ mũi
                        {
                            if (arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
                            {
                                dsData.Tables[1].Rows.Remove(arrDr[0]);
                                cmdChuatiem4.Enabled = cmdDatiem4.Enabled = false;
                            }
                            else
                            {
                                if (Utility.Int32Dbnull(arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai], 0) > 0)
                                {
                                    Utility.ShowMsg(
                                        "Mũi 4 đã được đánh dấu hoặc xác nhận trạng thái đã tiêm nên bạn không thể bỏ mũi. Muốn bỏ mũi thì đánh dấu là chưa tiêm");
                                    chk.Checked = true;
                                }
                                arrDr[0]["del"] = 1;
                                txtNguoitiem4.Enabled = false;
                            }
                        }
                        else //Hẹn mũi-->
                        {
                            if (arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
                            {
                            }
                            else
                            {
                                arrDr[0]["del"] = 0; //Khôi phục mũi đánh dấu  xóa thành ko xóa-->Sẽ update
                            }
                            dsData.Tables[1].AcceptChanges();
                            dtpNgaytiem4.Text = Utility.sDbnull(arrDr[0]["sngay_hen"]);
                            txtNguoitiem4.SetId(Utility.sDbnull(arrDr[0]["nguoi_tiem"]));
                            dtpNgaytiem4.Text = Utility.sDbnull(arrDr[0]["ngay_tiem"]);
                            cmdDatiem4.Enabled = Utility.sDbnull(arrDr[0]["trang_thai"], "0") == "0";
                            cmdChuatiem4.Enabled = !cmdDatiem4.Enabled;
                            txtNguoitiem4.Enabled = true;
                        }
                    }
                    else //Chưa có mũi nào ứng với dịch vụ tiêm chủng đang chọn-->thêm mới vào DataTable
                    {
                        dtpNgayhen4.Enabled = chk.Enabled && chk.Checked;
                        if (chk.Checked) //Add to DataTable
                        {
                            DataRow newDr = dsData.Tables[1].NewRow();
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet] = -1;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.Id] = idPhieuhen;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.MuiThu] = 4;
                            newDr["ma_loaidvu_tiemchung"] = txtDichvuTiemchung.myCode;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dtpNgayhen4.Value;
                            newDr["sngay_hen"] = dtpNgayhen4.Text;
                            newDr["sngay_tiem"] = "";
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = -1;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = DBNull.Value;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.GhiChu] = "";
                            dsData.Tables[1].Rows.Add(newDr);
                            dsData.Tables[1].AcceptChanges();
                            cmdDatiem4.Enabled = true;
                            cmdChuatiem4.Enabled = !cmdDatiem4.Enabled;
                            txtNguoitiem4.Enabled = dtpNgaytiem4.Enabled = true;
                        }
                    }

                    break;
                case 5:
                    if (arrDr.Length > 0) //Có dữ liệu mũi tương ứng
                    {
                        if (!chk.Checked) //bỏ mũi
                        {
                            if (arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
                            {
                                dsData.Tables[1].Rows.Remove(arrDr[0]);
                                cmdChuatiem5.Enabled = cmdDatiem5.Enabled = false;
                            }
                            else
                            {
                                if (Utility.Int32Dbnull(arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.TrangThai], 0) > 0)
                                {
                                    Utility.ShowMsg(
                                        "Mũi 5 đã được đánh dấu hoặc xác nhận trạng thái đã tiêm nên bạn không thể bỏ mũi. Muốn bỏ mũi thì đánh dấu là chưa tiêm");
                                    chk.Checked = true;
                                }
                                arrDr[0]["del"] = 1;
                                txtNguoitiem5.Enabled = false;
                            }
                        }
                        else //Hẹn mũi-->
                        {
                            if (arrDr[0][KcbPhieuhenTiemchungChitiet.Columns.IdChitiet].ToString() == "-1")
                            {
                            }
                            else
                            {
                                arrDr[0]["del"] = 0; //Khôi phục mũi đánh dấu  xóa thành ko xóa-->Sẽ update
                            }
                            dsData.Tables[1].AcceptChanges();
                            dtpNgaytiem5.Text = Utility.sDbnull(arrDr[0]["sngay_hen"]);
                            txtNguoitiem5.SetId(Utility.sDbnull(arrDr[0]["nguoi_tiem"]));
                            dtpNgaytiem5.Text = Utility.sDbnull(arrDr[0]["ngay_tiem"]);
                            cmdDatiem5.Enabled = Utility.sDbnull(arrDr[0]["trang_thai"], "0") == "0";
                            cmdChuatiem5.Enabled = !cmdDatiem5.Enabled;
                            txtNguoitiem5.Enabled = true;
                        }
                    }
                    else //Chưa có mũi nào ứng với dịch vụ tiêm chủng đang chọn-->thêm mới vào DataTable
                    {
                        dtpNgayhen5.Enabled = chk.Enabled && chk.Checked;
                        if (chk.Checked) //Add to DataTable
                        {
                            DataRow newDr = dsData.Tables[1].NewRow();
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.IdChitiet] = -1;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.Id] = idPhieuhen;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.MuiThu] = 5;
                            newDr["ma_loaidvu_tiemchung"] = txtDichvuTiemchung.myCode;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NgayHen] = dtpNgayhen5.Value;
                            newDr["sngay_hen"] = dtpNgayhen5.Text;
                            newDr["sngay_tiem"] = "";
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NguoiTiem] = -1;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.NgayTiem] = DBNull.Value;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.TrangThai] = 0;
                            newDr[KcbPhieuhenTiemchungChitiet.Columns.GhiChu] = "";
                            dsData.Tables[1].Rows.Add(newDr);
                            dsData.Tables[1].AcceptChanges();
                            cmdDatiem5.Enabled = true;
                            cmdChuatiem5.Enabled = !cmdDatiem5.Enabled;
                            txtNguoitiem5.Enabled = dtpNgaytiem5.Enabled = true;
                        }
                    }

                    break;
                default:
                    break;
            }
        }

        private void frm_KCB_Lapphieuhen_Tiemchung_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ProcessTabKey(true);
                return;
            }
            if (e.KeyCode == Keys.Escape)
            {
                Close();
                return;
            }
            if (e.KeyCode == Keys.F1)
            {
                _CheckedChanged(chkMuithu1, e);
                return;
            }
            if (e.KeyCode == Keys.F2)
            {
                _CheckedChanged(chkMuithu1, e);
                return;
            }
            if (e.KeyCode == Keys.F3)
            {
                _CheckedChanged(chkMuithu1, e);
                return;
            }
            if (e.KeyCode == Keys.F4)
            {
                _CheckedChanged(chkMuithu1, e);
                return;
            }
            if (e.KeyCode == Keys.F5)
            {
                _CheckedChanged(chkMuithu1, e);
            }
        }

        private void frm_KCB_Lapphieuhen_Tiemchung_Load(object sender, EventArgs e)
        {
            try
            {
                //quyencapnhatketqua = Utility.Coquyen("quyen_capnhat_ketqua_hentiemchung");
                //quyen_chonmui_hentiemchung = Utility.Coquyen("quyen_chonmui_hentiemchung");
                //cmdDatiem1.Visible = cmdChuatiem1.Visible
                //    = cmdDatiem2.Visible = cmdChuatiem2.Visible
                //        = cmdDatiem3.Visible = cmdChuatiem3.Visible
                //            = cmdDatiem4.Visible = cmdChuatiem4.Visible
                //                = cmdDatiem5.Visible = cmdChuatiem5.Visible
                //                    = quyencapnhatketqua;

                InitView();
                Getdata();
                //chkMuithu1.Enabled =
                //    chkMuithu2.Enabled =
                //        chkMuithu3.Enabled =
                //            chkMuithu4.Enabled =
                //                chkMuithu5.Enabled = Utility.isValidGrid(grdList) && quyen_chonmui_hentiemchung;
            }
            catch (Exception ex)
            {
                Utility.CatchException(ex);
            }
            finally
            {
                AllowedChangedEvents = true;
            }
        }

        private void InitView()
        {
            txtDichvuTiemchung.Init();
            txttest.Init();
            DataTable nguoitiem = THU_VIEN_CHUNG.Laydanhsachnhanvien("NGUOITIEM");
            txtNguoitiem1.Init(nguoitiem,
                new List<string>
                {
                    DmucNhanvien.Columns.IdNhanvien,
                    DmucNhanvien.Columns.MaNhanvien,
                    DmucNhanvien.Columns.TenNhanvien
                });
            txtNguoitiem2.Init(nguoitiem,
                new List<string>
                {
                    DmucNhanvien.Columns.IdNhanvien,
                    DmucNhanvien.Columns.MaNhanvien,
                    DmucNhanvien.Columns.TenNhanvien
                });
            txtNguoitiem3.Init(nguoitiem,
                new List<string>
                {
                    DmucNhanvien.Columns.IdNhanvien,
                    DmucNhanvien.Columns.MaNhanvien,
                    DmucNhanvien.Columns.TenNhanvien
                });
            txtNguoitiem4.Init(nguoitiem,
                new List<string>
                {
                    DmucNhanvien.Columns.IdNhanvien,
                    DmucNhanvien.Columns.MaNhanvien,
                    DmucNhanvien.Columns.TenNhanvien
                });
            txtNguoitiem5.Init(nguoitiem,
                new List<string>
                {
                    DmucNhanvien.Columns.IdNhanvien,
                    DmucNhanvien.Columns.MaNhanvien,
                    DmucNhanvien.Columns.TenNhanvien
                });
        }

        private void Getdata()
        {
            if (objLuotkham != null && objBN == null)
                objBN = KcbDanhsachBenhnhan.FetchByID(objLuotkham.IdBenhnhan);
            if (objLuotkham != null && objBN != null)
            {
                Text = string.Format("Lập phiếu hẹn tiêm chủng cho Bệnh nhân {0} - {1}", objLuotkham.MaLuotkham,
                    objBN.TenBenhnhan);
                txtMaluotkham.Text = objLuotkham.MaLuotkham;
                dsData = KCB_TIEMCHUNG.KcbTiemchungPhieuhen(objLuotkham.IdBenhnhan, objLuotkham.MaLuotkham);
                Utility.SetDataSourceForDataGridEx(grdList, dsData.Tables[0], false, true, "","");
                grdList.MoveFirst();
            }
        }

        private void grdList_FormattingRow(object sender, RowLoadEventArgs e)
        {
        }

        private void txtSongay_TextChanged(object sender, EventArgs e)
        {
            int songay = Utility.Int32Dbnull(txtSongay.Text, 0);
            if (chkMuihen.Checked)
            {
                AllowedChangedEvents = false;
                dtpNgayhen2.Value = dtpNgayhen1.Value.AddDays(songay);
                dtpNgayhen3.Value = dtpNgayhen2.Value.AddDays(songay);
                dtpNgayhen4.Value = dtpNgayhen3.Value.AddDays(songay);
                dtpNgayhen5.Value = dtpNgayhen4.Value.AddDays(songay);
                AllowedChangedEvents = true;
            }
        }
    }
}