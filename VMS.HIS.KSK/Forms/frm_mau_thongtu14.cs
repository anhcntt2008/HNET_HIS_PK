using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using SubSonic;
using VMS.HIS.KSK.Classess;
using VNS.HIS.DAL;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VMS.HIS.KSK.Forms
{
    public partial class frm_mau_thongtu14 : Form
    {
        private string _maLk = "";
        private  KcbLuotkham objLuotkham = new KcbLuotkham();
        public frm_mau_thongtu14(string maLuotkham)
        {
            InitializeComponent();
            _maLk = maLuotkham;
            Utility.SetVisualStyle(this);
            EventAutocomplete();
        }

        #region eventDanhmucdungchung 
        void txttuanhoan__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttuanhoan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttuanhoan.myCode;
                txttuanhoan.Init();
                txttuanhoan.SetCode(oldCode);
                txttuanhoan.Focus();
            }
        }
        void txtnoitiet__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtnoitiet.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtnoitiet.myCode;
                txtnoitiet.Init();
                txtnoitiet.SetCode(oldCode);
                txtnoitiet.Focus();
            }
        }
        void txtcoxuongkhop_pl__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtcoxuongkhop_pl.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtcoxuongkhop_pl.myCode;
                txtcoxuongkhop_pl.Init();
                txtcoxuongkhop_pl.SetCode(oldCode);
                txtcoxuongkhop_pl.Focus();
            }
        }

        void txttuanhoan_pl__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttuanhoan_pl.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttuanhoan_pl.myCode;
                txttuanhoan_pl.Init();
                txttuanhoan_pl.SetCode(oldCode);
                txttuanhoan_pl.Focus();
            }
        }

        void txthohap__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txthohap.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txthohap.myCode;
                txthohap.Init();
                txthohap.SetCode(oldCode);
                txthohap.Focus();
            }
        }
        void txttieuhoa__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttieuhoa.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttieuhoa.myCode;
                txttieuhoa.Init();
                txttieuhoa.SetCode(oldCode);
                txttieuhoa.Focus();
            }
        }
        void txtthantietnieu__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtthantietnieu.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtthantietnieu.myCode;
                txtthantietnieu.Init();
                txtthantietnieu.SetCode(oldCode);
                txtthantietnieu.Focus();
            }
        }
        void txtcoxuongkhop__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtcoxuongkhop.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtcoxuongkhop.myCode;
                txtcoxuongkhop.Init();
                txtcoxuongkhop.SetCode(oldCode);
                txtcoxuongkhop.Focus();
            }
        }
        void txttamthan__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttamthan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttamthan.myCode;
                txttamthan.Init();
                txttamthan.SetCode(oldCode);
                txttamthan.Focus();
            }
        }
        void txtthankinh__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtthankinh.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtcoxuongkhop.myCode;
                txtthankinh.Init();
                txtthankinh.SetCode(oldCode);
                txtthankinh.Focus();
            }
        }
        void txtngoaikhoa__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtngoaikhoa.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtngoaikhoa.myCode;
                txtngoaikhoa.Init();
                txtngoaikhoa.SetCode(oldCode);
                txtngoaikhoa.Focus();
            }
        }
        void txtsankhoa__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtsankhoa.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtsankhoa.myCode;
                txtsankhoa.Init();
                txtsankhoa.SetCode(oldCode);
                txtsankhoa.Focus();
            }
        }
        void txtkhongkinh_mt__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtkhongkinh_mt.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtkhongkinh_mt.myCode;
                txtkhongkinh_mt.Init();
                txtkhongkinh_mt.SetCode(oldCode);
                txtkhongkinh_mt.Focus();
            }
        }
        void txtkhongkinh_mp__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtkhongkinh_mp.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtkhongkinh_mp.myCode;
                txtkhongkinh_mp.Init();
                txtkhongkinh_mp.SetCode(oldCode);
                txtkhongkinh_mp.Focus();
            }
        }

        void txtcokinh_mt__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtcokinh_mt.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtcokinh_mt.myCode;
                txtcokinh_mt.Init();
                txtcokinh_mt.SetCode(oldCode);
                txtcokinh_mt.Focus();
            }
        }
        void txtcokinh_mp__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtcokinh_mp.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtcokinh_mp.myCode;
                txtcokinh_mp.Init();
                txtcokinh_mp.SetCode(oldCode);
                txtcokinh_mp.Focus();
            }
        }
        void txtkinhtrai__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtkinhtrai.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtkinhtrai.myCode;
                txtkinhtrai.Init();
                txtkinhtrai.SetCode(oldCode);
                txtkinhtrai.Focus();
            }
        }
        void txtkinhphai__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtkinhphai.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtkinhphai.myCode;
                txtkinhphai.Init();
                txtkinhphai.SetCode(oldCode);
                txtkinhphai.Focus();
            }
        }
        void txttmhnoitham_phai__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttmhnoitham_phai.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttmhnoitham_phai.myCode;
                txttmhnoitham_phai.Init();
                txttmhnoitham_phai.SetCode(oldCode);
                txttmhnoitham_phai.Focus();
            }
        }
        void txtbenhmat__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtbenhmat.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtkinhphai.myCode;
                txtbenhmat.Init();
                txtbenhmat.SetCode(oldCode);
                txtbenhmat.Focus();
            }
        }
        void txttmhnoitham_trai__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttmhnoitham_trai.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttmhnoitham_trai.myCode;
                txttmhnoitham_trai.Init();
                txttmhnoitham_trai.SetCode(oldCode);
                txttmhnoitham_trai.Focus();
            }
        }
        void txttmh_benh__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttmh_benh.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttmh_benh.myCode;
                txttmh_benh.Init();
                txttmh_benh.SetCode(oldCode);
                txttmh_benh.Focus();
            }
        }
        void txttmhnoithuong_phai__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttmhnoithuong_phai.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttmhnoithuong_phai.myCode;
                txttmhnoithuong_phai.Init();
                txttmhnoithuong_phai.SetCode(oldCode);
                txttmhnoithuong_phai.Focus();
            }
        }
        void txttmhnoithuong_trai__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttmhnoithuong_trai.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttmh_benh.myCode;
                txttmhnoithuong_trai.Init();
                txttmhnoithuong_trai.SetCode(oldCode);
                txttmhnoithuong_trai.Focus();
            }
        }
        void txtrhm_hamduoi__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtrhm_hamduoi.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtrhm_hamduoi.myCode;
                txtrhm_hamduoi.Init();
                txtrhm_hamduoi.SetCode(oldCode);
                txtrhm_hamduoi.Focus();
            }
        }
        void txtrhm_benh__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtrhm_benh.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtrhm_benh.myCode;
                txtrhm_benh.Init();
                txtrhm_benh.SetCode(oldCode);
                txtrhm_benh.Focus();
            }
        }
        void txtdalieu_benh__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtdalieu_benh.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtdalieu_benh.myCode;
                txtdalieu_benh.Init();
                txtdalieu_benh.SetCode(oldCode);
                txtdalieu_benh.Focus();
            }
        }
        void txtrhm_hamtren__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtrhm_hamtren.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtrhm_benh.myCode;
                txtrhm_hamtren.Init();
                txtrhm_hamtren.SetCode(oldCode);
                txtrhm_hamtren.Focus();
            }
        }
        void txtdanhgia__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtdanhgia.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtdanhgia.myCode;
                txtdanhgia.Init();
                txtdanhgia.SetCode(oldCode);
                txtdanhgia.Focus();
            }
        }
        void txtketqua_xn__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtketqua_xn.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtketqua_xn.myCode;
                txtketqua_xn.Init();
                txtketqua_xn.SetCode(oldCode);
                txtketqua_xn.Focus();
            }
        }
        void txt_ketluanhuongxuly__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txt_ketluanhuongxuly.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txt_ketluanhuongxuly.myCode;
                txt_ketluanhuongxuly.Init();
                txt_ketluanhuongxuly.SetCode(oldCode);
                txt_ketluanhuongxuly.Focus();
            }
        }
        void txt_ketluanbenhtat__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txt_ketluanbenhtat.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txt_ketluanbenhtat.myCode;
                txt_ketluanbenhtat.Init();
                txt_ketluanbenhtat.SetCode(oldCode);
                txt_ketluanbenhtat.Focus();
            }
        }
        void txtketquaxquang__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtketquaxquang.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtketquaxquang.myCode;
                txtketquaxquang.Init();
                txtketquaxquang.SetCode(oldCode);
                txtketquaxquang.Focus();
            }
        }
        void txtketquadientim__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtketquadientim.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtketquadientim.myCode;
                txtketquadientim.Init();
                txtketquadientim.SetCode(oldCode);
                txtketquadientim.Focus();
            }
        }

        void txtketquasieuam__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtketquasieuam.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtketquasieuam.myCode;
                txtketquasieuam.Init();
                txtketquasieuam.SetCode(oldCode);
                txtketquasieuam.Focus();
            }
        }
        void txtHuyetAp__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtHuyetAp.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtHuyetAp.myCode;
                txtHuyetAp.Init();
                txtHuyetAp.SetCode(oldCode);
                txtHuyetAp.Focus();
            }
        }
        private void EventAutocomplete()
        {
            txtketquasieuam._OnShowData += txtketquasieuam__OnShowData;
            txtketquaxquang._OnShowData += txtketquaxquang__OnShowData;
            txtketquadientim._OnShowData += txtketquadientim__OnShowData;

            txt_ketluanhuongxuly._OnShowData += txt_ketluanhuongxuly__OnShowData;
            txt_ketluanbenhtat._OnShowData += txt_ketluanbenhtat__OnShowData;

            txtdanhgia._OnShowData += txtdanhgia__OnShowData;
            txtketqua_xn._OnShowData += txtketqua_xn__OnShowData;


            txtdalieu_benh._OnShowData += txtdalieu_benh__OnShowData;
            txtrhm_hamtren._OnShowData += txtrhm_hamtren__OnShowData;


            txtrhm_hamduoi._OnShowData += txtrhm_hamduoi__OnShowData;
            txtrhm_benh._OnShowData += txtrhm_benh__OnShowData;


            txttmhnoitham_trai._OnShowData += txttmhnoithuong_phai__OnShowData;
            txttmhnoithuong_trai._OnShowData += txttmhnoithuong_trai__OnShowData;


            txttmhnoitham_trai._OnShowData += txttmhnoitham_trai__OnShowData;
            txttmh_benh._OnShowData += txttmh_benh__OnShowData;


            txttmhnoitham_phai._OnShowData += txttmhnoitham_phai__OnShowData;
            txtbenhmat._OnShowData += txtbenhmat__OnShowData;


            txtkinhtrai._OnShowData += txtkinhtrai__OnShowData;
            txtkinhphai._OnShowData += txtkinhphai__OnShowData;

            txtcokinh_mt._OnShowData += txtcokinh_mt__OnShowData;
            txtcokinh_mp._OnShowData += txtcokinh_mp__OnShowData;


            txtkhongkinh_mt._OnShowData += txtkhongkinh_mt__OnShowData;
            txtkhongkinh_mp._OnShowData += txtkhongkinh_mp__OnShowData;



            txtngoaikhoa._OnShowData += txtngoaikhoa__OnShowData;
            txtsankhoa._OnShowData += txtsankhoa__OnShowData;


            txttuanhoan._OnShowData += txttuanhoan__OnShowData;
            txtnoitiet._OnShowData += txtnoitiet__OnShowData; 
            txtthantietnieu._OnShowData +=txtthantietnieu__OnShowData;
            txtcoxuongkhop._OnShowData += txtcoxuongkhop__OnShowData;
            txttieuhoa._OnShowData += txttieuhoa__OnShowData;
            txthohap._OnShowData += txthohap__OnShowData;
            txttamthan._OnShowData += txttamthan__OnShowData;
            txtthankinh._OnShowData += txtthankinh__OnShowData;


            // load phân loại sức khỏe 
            txttuanhoan_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txtnoitiet_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txthohap_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txttieuhoa_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txtthantietnieu_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txtcoxuongkhop_pl._OnShowData += txtcoxuongkhop_pl__OnShowData;
            txtthankinh_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txttamthan_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txtngoaikhoa_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txtsankhoa_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txtmat_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txttmh_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txtrhm_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txtdalieu_pl._OnShowData += txttuanhoan_pl__OnShowData;
            txtphanloai_suckhoe._OnShowData += txttuanhoan_pl__OnShowData;
            txtHuyetAp._OnShowData += txtHuyetAp__OnShowData;

        }
        #endregion

        private void ClearData()
        {
            foreach (Control ctrl in Controls)
            {
                if (ctrl is EditBox)
                {
                    ((EditBox)(ctrl)).Clear();
                }
            }
        }
        private void InitDanhMuc()
        {
            txtHuyetAp.Init();
            txttheluc_phanloai.Init();
            // load danh mục khám lâm sàng
            txttuanhoan.Init();
            txttuanhoan_pl.Init();
            txtnoitiet.Init();
            txtnoitiet_pl.Init(); 
            txthohap.Init();
            txthohap_pl.Init(); 
            txttieuhoa.Init();
            txttieuhoa_pl.Init(); 
            txtthantietnieu.Init();
            txtthantietnieu_pl.Init(); 
            txtcoxuongkhop.Init();
            txtcoxuongkhop_pl.Init(); 
            txtthankinh.Init();
            txtthankinh_pl.Init(); 
            txttamthan.Init();
            txttamthan_pl.Init(); 

            // load danh mục ngoại khoa 
            txtngoaikhoa.Init(); 
            txtngoaikhoa_pl.Init();
            // load danh muc sản phụ khoa 
            txtsankhoa.Init();
            txtsankhoa_pl.Init(); 
            // load danh mục về mắt 
            txtkhongkinh_mp.Init();
            txtkhongkinh_mt.Init();
            txtcokinh_mp.Init(); 
            txtcokinh_mt.Init(); 
            txtkinhphai.Init();
            txtkinhtrai.Init();
            txtmat_pl.Init(); 
            txtbenhmat.Init(); 
            // load danh mục về tai mũi họng 
            txttmhnoitham_phai.Init(); 
            txttmh_benh.Init();
            txttmh_pl.Init(); 
            txttmhnoitham_trai.Init(); 
            txttmhnoithuong_phai.Init(); 
            txttmhnoithuong_trai.Init();
            // load danh muc về rhm 
            txtrhm_benh.Init(); 
            txtrhm_hamduoi.Init(); 
            txtrhm_hamtren.Init(); 
            txtrhm_pl.Init(); 
            // load danh mục về da liễu 
            txtdalieu_benh.Init( ); 
            txtdalieu_pl.Init(); 
            // load danh mục về cận lâm sàng
             txtketqua_xn.Init(); 
            txtdanhgia.Init();  
            txtketquasieuam.Init();
            txtketquaxquang.Init();

            txtphanloai_suckhoe.Init(); 
            txt_ketluanbenhtat.Init(); 
            txt_ketluanhuongxuly.Init(); 
            txtnhanvien.Init();

        }

        private void LoadQuyen()
        {
            if (!globalVariables.IsAdmin)
            {
                DataTable dtkt =  new Select().From(QheNhanvienNhomksk.Schema)
                 .Where(QheNhanvienNhomksk.Columns.IdNhanvien)
                 .IsEqualTo(globalVariables.gv_intIDNhanvien)
                 .ExecuteJoinedDataSet()
                 .Tables[0];
                //grpthongtinhanhchinh.Enabled = (from hd in dtkt.AsEnumerable().AsEnumerable() where Utility.sDbnull(hd["Department_Code"]) == "PKNOI1" || Utility.sDbnull(hd["Department_Code"]) == "PKNOI2" select hd).Any();
            
                grptiensubenhtat.Enabled = (from hd in dtkt.AsEnumerable().AsEnumerable() where Utility.sDbnull(hd["MA"]) == grptiensubenhtat.Name select hd).Any();
                grpkhamtheluc.Enabled = (from hd in dtkt.AsEnumerable().AsEnumerable() where Utility.sDbnull(hd["MA"]) == grpkhamtheluc.Name select hd).Any();
                grpnoikhoa.Enabled = (from hd in dtkt.AsEnumerable().AsEnumerable() where Utility.sDbnull(hd["MA"]) == grpnoikhoa.Name select hd).Any();
                grpngoaikhoa.Enabled = (from hd in dtkt.AsEnumerable().AsEnumerable() where Utility.sDbnull(hd["MA"]) == grpngoaikhoa.Name select hd).Any();
                grpsankhoa.Enabled = (from hd in dtkt.AsEnumerable().AsEnumerable() where Utility.sDbnull(hd["MA"]) == grpsankhoa.Name select hd).Any();
                grpranghammat.Enabled = (from hd in dtkt.AsEnumerable().AsEnumerable() where Utility.sDbnull(hd["MA"]) == grpranghammat.Name select hd).Any();
                grptaimuihong.Enabled = (from hd in dtkt.AsEnumerable().AsEnumerable() where Utility.sDbnull(hd["MA"]) == grptaimuihong.Name select hd).Any();
                grpdalieu.Enabled = (from hd in dtkt.AsEnumerable().AsEnumerable() where Utility.sDbnull(hd["MA"]) == grpdalieu.Name select hd).Any();
                grpmat.Enabled = (from hd in dtkt.AsEnumerable().AsEnumerable() where Utility.sDbnull(hd["MA"]) == grpmat.Name select hd).Any();
                grpcanlamsang.Enabled = (from hd in dtkt.AsEnumerable().AsEnumerable() where Utility.sDbnull(hd["MA"]) == grpcanlamsang.Name select hd).Any();
                grpketluan.Enabled = (from hd in dtkt.AsEnumerable().AsEnumerable() where Utility.sDbnull(hd["MA"]) == grpketluan.Name select hd).Any();
            }
          
        }
        private void frm_mau_thongtu14_Load(object sender, EventArgs e)
        {
            try
            {
                ClearData();
                InitDanhMuc();
                var objkskThongtu14 =
                    new Select().From(KskThongtu14.Schema)
                        .Where(KskThongtu14.Columns.MaLuotkham)
                        .IsEqualTo(_maLk)
                        .ExecuteSingle<KskThongtu14>();
                if (objkskThongtu14 != null)
                {
                    if (Utility.sDbnull(objkskThongtu14.AnhThe) != "")
                    {
                        Byte[] data = new Byte[0];
                        data = (Byte[])(objkskThongtu14.AnhThe);
                        MemoryStream mem = new MemoryStream(data);
                        imgAnhThe.Image = Image.FromStream(mem);
                    }
                    objLuotkham.MaLuotkham = objkskThongtu14.MaLuotkham;
                    objLuotkham.IdBenhnhan = Utility.Int32Dbnull(objkskThongtu14.IdBenhnhan);
                    txtstt_rec.Text = Utility.sDbnull(objkskThongtu14.SttRec);
                    txthovaten.Text = Utility.sDbnull(objkskThongtu14.HoTen);
                    txtgioitinh.Text = Utility.sDbnull(objkskThongtu14.GioiTinh);
                    txttuoi.Text = Utility.sDbnull(objkskThongtu14.Tuoi);
                    txtdiachi.Text = Utility.sDbnull(objkskThongtu14.DiaChi);
                    txtdonvicongtac.Text = Utility.sDbnull(objkskThongtu14.DonviCongtac);
                    txttiensu_banthan._Text = Utility.sDbnull(objkskThongtu14.TiensuBanthan);
                    txttiensu_giadinh._Text = Utility.sDbnull(objkskThongtu14.TiensuGiadinh);
                    txttiensubenh._Text = Utility.sDbnull(objkskThongtu14.Cacbenhtat);

                    txtCanNang.Text = Utility.sDbnull(objkskThongtu14.ThelucCannang);
                    txtChieuCao.Text = Utility.sDbnull(objkskThongtu14.ThelucChieucao);
                    txtBMI.Text = Utility.sDbnull(objkskThongtu14.ThelucBmi);
                    txtMach.Text = Utility.sDbnull(objkskThongtu14.ThelucMach);
                    txtNhietDo.Text = Utility.sDbnull(objkskThongtu14.ThelucNhietdo);
                    txtHuyetAp._Text = Utility.sDbnull(objkskThongtu14.ThelucHuyetap);
                    txttheluc_phanloai._Text = Utility.sDbnull(objkskThongtu14.ThelucPhanloai);

                    txttuanhoan._Text = Utility.sDbnull(objkskThongtu14.NoiTuanhoan);
                    txthohap._Text = Utility.sDbnull(objkskThongtu14.NoiHohap);
                    txttieuhoa._Text = Utility.sDbnull(objkskThongtu14.NoiTieuhoa);
                    txtthantietnieu._Text = Utility.sDbnull(objkskThongtu14.NoiThantietnieu);
                    txtcoxuongkhop._Text = Utility.sDbnull(objkskThongtu14.NoiCxk);
                    txtthankinh._Text = Utility.sDbnull(objkskThongtu14.NoiThankinh);
                    txttamthan._Text = Utility.sDbnull(objkskThongtu14.NoiTamthan);
                    txtnoitiet._Text = Utility.sDbnull(objkskThongtu14.NoiNoitiet);

                    txttuanhoan_pl._Text = Utility.sDbnull(objkskThongtu14.NoiTuanhoanPhanloai);
                    txthohap_pl._Text = Utility.sDbnull(objkskThongtu14.NoiHohapPhanloai);
                    txttieuhoa_pl._Text = Utility.sDbnull(objkskThongtu14.NoiTieuhoaPhanloai);
                    txtthantietnieu_pl._Text = Utility.sDbnull(objkskThongtu14.NoiThantietnieuPhanloai);
                    txtcoxuongkhop_pl._Text = Utility.sDbnull(objkskThongtu14.NoiCxkPhanloai);
                    txtthankinh_pl._Text = Utility.sDbnull(objkskThongtu14.NoiThankinhPhanloai);
                    txttamthan_pl._Text = Utility.sDbnull(objkskThongtu14.NoiTamthanPhanloai);
                    txtnoitiet_pl._Text = Utility.sDbnull(objkskThongtu14.NoiNoitietPhanloai);

                    txtngoaikhoa._Text = Utility.sDbnull(objkskThongtu14.Ngoaikhoa);
                    txtngoaikhoa_pl._Text = Utility.sDbnull(objkskThongtu14.NgoaikhoaPhanloai);

                    txtsankhoa._Text = Utility.sDbnull(objkskThongtu14.Sankhoa);
                    txtsankhoa_pl._Text = Utility.sDbnull(objkskThongtu14.SankhoaPhanloai);

                   
                    txtkhongkinh_mp._Text = Utility.sDbnull(objkskThongtu14.MatPhaiKk); 
                    txtkhongkinh_mt._Text = Utility.sDbnull(objkskThongtu14.MatTraiKk); 
                    txtcokinh_mp._Text = Utility.sDbnull(objkskThongtu14.MatPhaiCk);
                    txtcokinh_mt._Text = Utility.sDbnull(objkskThongtu14.MatTraiCk); 
                    txtkinhphai._Text = Utility.sDbnull(objkskThongtu14.MatTraiKinh); 
                    txtkinhtrai._Text = Utility.sDbnull(objkskThongtu14.MatTraiKinh);
                    txtbenhmat._Text = Utility.sDbnull(objkskThongtu14.MatBenh);
                    txtmat_pl._Text = Utility.sDbnull(objkskThongtu14.MatPhanloai);

                    txttmhnoitham_phai._Text = Utility.sDbnull(objkskThongtu14.TmhPhaiNtham);
                    txttmhnoitham_trai._Text = Utility.sDbnull(objkskThongtu14.TmhTraiNtham);
                    txttmhnoithuong_phai._Text = Utility.sDbnull(objkskThongtu14.TmhPhaiNthuong);
                    txttmhnoithuong_trai._Text = Utility.sDbnull(objkskThongtu14.TmhTraiNthuong);
                    txttmh_benh._Text = Utility.sDbnull(objkskThongtu14.TmhBenh);
                    txttmh_pl._Text = Utility.sDbnull(objkskThongtu14.TmhPhanloai);
                    txtrhm_hamtren._Text = Utility.sDbnull(objkskThongtu14.RhmHamtren);
                    txtrhm_hamduoi._Text = Utility.sDbnull(objkskThongtu14.RhmHamduoi);
                    txtrhm_benh._Text = Utility.sDbnull(objkskThongtu14.RhmBenh);
                    txtrhm_pl._Text = Utility.sDbnull(objkskThongtu14.RhmPhanloai);

                    txtdalieu_benh._Text = Utility.sDbnull(objkskThongtu14.Dalieu);
                    txtdalieu_pl._Text = Utility.sDbnull(objkskThongtu14.DalieuPhanloai);

                    txtketqua_xn._Text = Utility.sDbnull(objkskThongtu14.XnKetqua);
                    txtdanhgia._Text = Utility.sDbnull(objkskThongtu14.XnDanhgia);
                    txtketquasieuam._Text = Utility.sDbnull(objkskThongtu14.SieuamKetqua);
                    txtketquaxquang._Text = Utility.sDbnull(objkskThongtu14.XquangKetqua);
                    txtketquadientim.Text = Utility.sDbnull(objkskThongtu14.DientimKetqua); 
                    
                    txtphanloai_suckhoe._Text = Utility.sDbnull(objkskThongtu14.Phanloaisuckhoe);
                    txt_ketluanbenhtat._Text = Utility.sDbnull(objkskThongtu14.Cacbenhtat);
                    txt_ketluanhuongxuly._Text = Utility.sDbnull(objkskThongtu14.HuongXutri);
                    txtnhanvien.SetId(Utility.sDbnull(objkskThongtu14.NguoiDanhgia));
                    dtpngayketluan.Value = Convert.ToDateTime(objkskThongtu14.NgayDanhgia);
                }
                else
                {
                    txtstt_rec.Text = @"-1";
                    DataTable dt = SPs.KcbGetthongtinNgaykham(_maLk).GetDataSet().Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        objLuotkham.MaLuotkham = _maLk;
                        objLuotkham.IdBenhnhan = Utility.Int32Dbnull(dt.Rows[0]["id_benhnhan"]);
                        txthovaten.Text = Utility.sDbnull(dt.Rows[0]["ten_benhnhan"]);
                        txtgioitinh.Text = Utility.sDbnull(dt.Rows[0]["gioi_tinh"]);
                        txttuoi.Text = Utility.sDbnull(dt.Rows[0]["tuoi"]);
                        txtdiachi.Text = Utility.sDbnull(dt.Rows[0]["dia_chi"]);
                        txtdonvicongtac.Text = Utility.sDbnull(dt.Rows[0]["co_quan"]);
                    }
                }
                LoadQuyen();
             
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            finally
            {
                //grptiensubenhtat.Focus();
                //txttiensubenh.Focus();
                txtChieuCao.Focus();
              
            }
        }

        private void frm_mau_thongtu14_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                ProcessTabKey(true); 
            if(e.KeyCode == Keys.S && e.Control) 
                cmdluu.PerformClick();
            if(e.KeyCode == Keys.Escape) 
                cmdthoat.PerformClick();
        }

        private void cmdthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuTimAnh_Click(object sender, EventArgs e)
        {
            try
            {
                var open = new OpenFileDialog();
                // image filters  
                open.Filter = @"Image Files(*.jpg; *.jpeg; *.gif; *.bmp; *.png)|*.jpg; *.jpeg; *.gif; *.bmp; *.png";
                if (open.ShowDialog() == DialogResult.OK)
                {
                    // display image in picture box  
                    imgAnhThe.Image = new Bitmap(open.FileName);
                    // image file path  
                    txtImgFile.Text = open.FileName;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
        }

        private void mnuXoaAnh_Click(object sender, EventArgs e)
        {
            try
            {
                if (Utility.AcceptQuestion("Bạn có muốn xóa ảnh của khách hàng này không?", "Thông Báo", true))
                {
                    imgAnhThe.Image = null;
                    txtImgFile.Clear();
                }

            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:" + exception.Message);
            }
        }

        private void mnuLuuAnh_Click(object sender, EventArgs e)
        {
           
            if (imgAnhThe.Image != null )
            {
               
            }
            else
            {
                Utility.ShowMsg("Không tồn tại khách hàng hoặc không tồn tại ảnh", "Thông báo", MessageBoxIcon.Warning);
            }
        }

        private void mnuLammoianh_Click(object sender, EventArgs e)
        {
            imgAnhThe.Image = null;
            txtImgFile.Clear();
        }

        private KskThongtu14 TaomoiKskThongtu14()
        {
            KskThongtu14 objkskThongtu14 = KskThongtu14.FetchByID(Utility.Int32Dbnull(txtstt_rec.Text, -1));
            if (objkskThongtu14 == null)
            {
                objkskThongtu14 = new KskThongtu14();
                objkskThongtu14.NguoiTao = globalVariables.UserName;
                objkskThongtu14.NgayTao = THU_VIEN_CHUNG.GetSysDateTime();
                objkskThongtu14.IsNew = true;
            }
            else
            {
                objkskThongtu14.IsLoaded = true;
                objkskThongtu14.NguoiSua = globalVariables.UserName;
                objkskThongtu14.NgaySua = THU_VIEN_CHUNG.GetSysDateTime();
                objkskThongtu14.MarkOld();
            }
            //KskThongtu14 objkskThongtu14 = new KskThongtu14();
            objkskThongtu14.SttRec = Utility.Int32Dbnull(txtstt_rec.Text, -1);
            objkskThongtu14.IdBenhnhan = Utility.Int32Dbnull(objLuotkham.IdBenhnhan);
            objkskThongtu14.MaLuotkham = Utility.sDbnull(objLuotkham.MaLuotkham);
            objkskThongtu14.HoTen = Utility.sDbnull(txthovaten.Text);
            objkskThongtu14.GioiTinh = Utility.sDbnull(txtgioitinh.Text);
            objkskThongtu14.Tuoi = Utility.sDbnull(txttuoi.Text);
            objkskThongtu14.DiaChi = Utility.sDbnull(txtdiachi.Text);
            if (imgAnhThe.Image != null)
            {
                byte[] arrPatientImage = Utility.ConvertImageToByteArray(imgAnhThe.Image, System.Drawing.Imaging.ImageFormat.Jpeg);
                objkskThongtu14.AnhThe = arrPatientImage;
            }
            objkskThongtu14.DonviCongtac = Utility.sDbnull(txtdonvicongtac.Text);
            objkskThongtu14.Cacbenhtat = Utility.sDbnull(txttiensubenh.Text);
            objkskThongtu14.TiensuBanthan = Utility.sDbnull(txttiensu_banthan.Text);
            objkskThongtu14.TiensuGiadinh = Utility.sDbnull(txttiensu_giadinh.Text);
            objkskThongtu14.ThelucCannang = Utility.sDbnull(txtCanNang.Text);
            objkskThongtu14.ThelucChieucao = Utility.sDbnull(txtChieuCao.Text);
            objkskThongtu14.ThelucBmi = Utility.sDbnull(txtBMI.Text);
            objkskThongtu14.ThelucHuyetap = Utility.sDbnull(txtHuyetAp.Text);
            objkskThongtu14.ThelucMach = Utility.sDbnull(txtMach.Text);
            objkskThongtu14.ThelucNhietdo = Utility.sDbnull(txtNhietDo.Text);
            objkskThongtu14.ThelucPhanloai = Utility.sDbnull(txttheluc_phanloai.Text);
            objkskThongtu14.NoiCxk = Utility.sDbnull(txtcoxuongkhop.Text);
            objkskThongtu14.NoiCxkPhanloai = Utility.sDbnull(txtcoxuongkhop_pl.Text);
            objkskThongtu14.NoiHohap = Utility.sDbnull(txthohap.Text);
            objkskThongtu14.NoiHohapPhanloai = Utility.sDbnull(txthohap_pl.Text);
            objkskThongtu14.NoiTamthan = Utility.sDbnull(txttamthan.Text);
            objkskThongtu14.NoiTamthanPhanloai = Utility.sDbnull(txttamthan_pl.Text);
            objkskThongtu14.NoiThankinh = Utility.sDbnull(txtthankinh.Text);
            objkskThongtu14.NoiThankinhPhanloai = Utility.sDbnull(txtthankinh_pl.Text);
            objkskThongtu14.NoiThantietnieu = Utility.sDbnull(txtthantietnieu.Text);
            objkskThongtu14.NoiThantietnieuPhanloai = Utility.sDbnull(txtthantietnieu_pl.Text);
            objkskThongtu14.NoiTieuhoa = Utility.sDbnull(txttieuhoa.Text);
            objkskThongtu14.NoiTieuhoaPhanloai = Utility.sDbnull(txttieuhoa_pl.Text);
            objkskThongtu14.NoiTuanhoan = Utility.sDbnull(txttuanhoan.Text);
            objkskThongtu14.NoiTuanhoanPhanloai = Utility.sDbnull(txttuanhoan_pl.Text);
            objkskThongtu14.NoiNoitiet = Utility.sDbnull(txtnoitiet.Text);
            objkskThongtu14.NoiNoitietPhanloai = Utility.sDbnull(txtnoitiet_pl.Text);


            objkskThongtu14.Ngoaikhoa = Utility.sDbnull(txtngoaikhoa.Text);
            objkskThongtu14.NgoaikhoaPhanloai = Utility.sDbnull(txtngoaikhoa_pl.Text);
            objkskThongtu14.Sankhoa = Utility.sDbnull(txtsankhoa.Text);
            objkskThongtu14.SankhoaPhanloai = Utility.sDbnull(txtsankhoa_pl.Text);
            
            objkskThongtu14.MatBenh = Utility.sDbnull(txtbenhmat.Text);
            objkskThongtu14.MatPhaiCk = Utility.sDbnull(txtcokinh_mp.Text);
            objkskThongtu14.MatPhaiKinh = Utility.sDbnull(txtkinhphai.Text);
            objkskThongtu14.MatPhaiKk = Utility.sDbnull(txtkhongkinh_mp.Text);
            objkskThongtu14.MatPhanloai = Utility.sDbnull(txtmat_pl.Text);
            objkskThongtu14.MatTraiCk = Utility.sDbnull(txtcokinh_mt.Text);
            objkskThongtu14.MatTraiKinh = Utility.sDbnull(txtkinhtrai.Text);
            objkskThongtu14.MatTraiKk = Utility.sDbnull(txtkhongkinh_mt.Text);

            objkskThongtu14.TmhBenh = Utility.sDbnull(txttmh_benh.Text);
            objkskThongtu14.TmhPhaiNtham = Utility.sDbnull(txttmhnoitham_phai.Text);
            objkskThongtu14.TmhPhaiNthuong = Utility.sDbnull(txttmhnoithuong_phai.Text);
            objkskThongtu14.TmhPhanloai = Utility.sDbnull(txttmh_pl.Text);
            objkskThongtu14.TmhTraiNtham = Utility.sDbnull(txttmhnoitham_trai.Text);
            objkskThongtu14.TmhTraiNthuong = Utility.sDbnull(txttmhnoithuong_trai.Text); 

            objkskThongtu14.RhmBenh = Utility.sDbnull(txtrhm_benh.Text);
            objkskThongtu14.RhmHamduoi = Utility.sDbnull(txtrhm_hamduoi.Text);
            objkskThongtu14.RhmHamtren = Utility.sDbnull(txtrhm_hamtren.Text);
            objkskThongtu14.RhmPhanloai = Utility.sDbnull(txtrhm_pl.Text); 

            objkskThongtu14.Dalieu = Utility.sDbnull(txtdalieu_benh.Text);
            objkskThongtu14.DalieuPhanloai = Utility.sDbnull(txtdalieu_pl.Text);

            objkskThongtu14.XnKetqua = Utility.sDbnull(txtketqua_xn.Text);
            objkskThongtu14.XnDanhgia = Utility.sDbnull(txtdanhgia.Text);
            objkskThongtu14.XquangKetqua = Utility.sDbnull(txtketquaxquang.Text);
            objkskThongtu14.SieuamKetqua = Utility.sDbnull(txtketquasieuam.Text);
            objkskThongtu14.DientimKetqua = Utility.sDbnull(txtketquadientim.Text);   

            objkskThongtu14.Phanloaisuckhoe = Utility.sDbnull(txtphanloai_suckhoe.Text);
            objkskThongtu14.HuongXutri = Utility.sDbnull(txt_ketluanhuongxuly.Text);
            objkskThongtu14.Cacbenhtat = Utility.sDbnull(txt_ketluanbenhtat.Text);
            objkskThongtu14.NguoiDanhgia = Utility.Int32Dbnull(txtnhanvien.MyID,-1);
            objkskThongtu14.NgayDanhgia = dtpngayketluan.Value;
            return objkskThongtu14;
        }


        private void cmdluu_Click(object sender, EventArgs e)
        {
            try
            {
                string message = "";
                int sttRec = -1;
                ActionResult actionResult = new BussinessKsk().CapNhapKsKthongtu14(TaomoiKskThongtu14(), ref message, ref sttRec);
                switch (actionResult)
                {
                    case  ActionResult.Success:
                        txtstt_rec.Text = sttRec.ToString();
                        Utility.ShowMsg("Cập nhập thông tin thành công","Thông báo",MessageBoxIcon.Information);
                        THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                            string.Format(
                                "Cập nhập thông tin thành công khám sức khỏe theo thông tư 14 cho mã lượt khám : {0}",
                                objLuotkham.MaLuotkham), action.ConfirmData, "UI0");
                        break;
                    case  ActionResult.Error: 
                        Utility.ShowMsg("Cập nhập thông tin không thành công","Thông báo",MessageBoxIcon.Stop);
                        THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName,
                            string.Format(
                                "Cập nhập thông tin không thành công khám sức khỏe theo thông tư 14 cho mã lượt khám : {0}",
                                objLuotkham.MaLuotkham), action.Error, "UI0");
                        break;
                }
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:" + exception.Message);
            }
        }

        private void txtCanNang_TextChanged(object sender, EventArgs e)
        {
            if (Utility.Int32Dbnull(txtCanNang.Text, 0) > 0 && Utility.Int32Dbnull(txtChieuCao.Text, 0) > 0)
            {
                txtBMI.Text =
                   Utility.sDbnull((Utility.DecimaltoDbnull(txtCanNang.Text, 0) / ((Utility.DecimaltoDbnull(txtChieuCao.Text, 0) / 100) *
                                  (Utility.DecimaltoDbnull(txtChieuCao.Text, 0) / 100))).ToString("N"));
            }
            else
                txtBMI.Text = string.Empty;
        }

        private void txtChieuCao_TextChanged(object sender, EventArgs e)
        {
            if (Utility.Int32Dbnull(txtCanNang.Text, 0) > 0 && Utility.Int32Dbnull(txtChieuCao.Text, 0) > 0)
            {
                txtBMI.Text =
                    Utility.sDbnull((Utility.DecimaltoDbnull(txtCanNang.Text, 0) / ((Utility.DecimaltoDbnull(txtChieuCao.Text, 0) / 100) *
                                   (Utility.DecimaltoDbnull(txtChieuCao.Text, 0) / 100))).ToString("N"));
            }
            else
                txtBMI.Text = string.Empty;
        }

        private void cmdInphieu_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt =
                    new Select().From(KskThongtu14.Schema)
                        .Where(KskThongtu14.Columns.MaLuotkham)
                        .IsEqualTo(objLuotkham.MaLuotkham).ExecuteDataSet().Tables[0];
                if (dt.Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không có dữ liệu để in", "Cảnh báo", MessageBoxIcon.Warning);
                    return;
                }
                THU_VIEN_CHUNG.CreateXML(dt, "KSK_THONGTU_14.xml");
                new BussinessKsk().InPhieuThongTu14(dt, dtpngayketluan.Value);
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:" + exception.Message);
            }
        }

        private void imgAnhThe_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if(Utility.Int32Dbnull(txtstt_rec.Text, "-1") <= 0) return;
                frm_thongtin_hanhchinh frm = new frm_thongtin_hanhchinh(Utility.Int32Dbnull(txtstt_rec.Text, "-1"));
                frm.ShowDialog();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg("Lỗi:" + exception.Message);
            }
        }

        private void label49_Click(object sender, EventArgs e)
        {

        }
    }
}
