using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Janus.Windows.GridEX;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.UI.Forms.Dungchung
{
    public partial class frm_phieukham_chuyenkhoasan : Form
    {
        public bool _hidePatientInfo = false;
        private string _loai = "ALL";
        public KcbLuotkham ObjLuotkham;
        public KcbDangkyKcb ObjDangkyKcb;
        public KcbDanhsachBenhnhan ObjDanhsachBenhnhan;
        DataTable dtPhieukhamThaiChitiet = new DataTable();
        private bool _hasLoadForm = false;
        public frm_phieukham_chuyenkhoasan()
        {
            InitializeComponent(); 
            Utility.SetVisualStyle(this);
            int height = Screen.PrimaryScreen.Bounds.Height; 
            this.Size= new Size(this.Size.Width, height -100);
            if (_hidePatientInfo)
            {
                splitContainer1.Panel1Collapsed = true;
            }
            txtidphieukham.Visible = globalVariables.IsAdmin;
            KeyEventControl();
        }


        public frm_phieukham_chuyenkhoasan(string loai)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            int height = Screen.PrimaryScreen.Bounds.Height;
            this.Size = new Size(this.Size.Width, height - 100);
            _loai = loai;
            switch (_loai)
            {
                case "KT":
                    tabkhamphukhoa.TabVisible = false;
                    tabkhamtongquat.TabVisible = false;
                    tabkhamthai.TabVisible = true;
                    break;
                case "TQ":
                    tabkhamphukhoa.TabVisible = false;
                    tabkhamtongquat.TabVisible = true;
                    tabkhamthai.TabVisible = false;
                    break;

                case "PK":
                    tabkhamphukhoa.TabVisible = true;
                    tabkhamtongquat.TabVisible = false;
                    tabkhamthai.TabVisible = false;
                    break;
            }
            if (_hidePatientInfo)
            {
                splitContainer1.Panel1Collapsed = true;
            }
            dtpNgaykinhcuoi.Value = globalVariables.SysDate;
            txtidphieukham.Visible = globalVariables.IsAdmin;
            KeyEventControl();
        }


        private void KeyEventControl()
        {
            // Key event của tab thông tin khám thai 
            txtlydodenkham._OnShowData += txtlydodenkham__OnShowData;
            txttiensubanthan._OnShowData+=txttiensubanthan__OnShowData;
            txtbenhbanthan._OnShowData += txtbenhbanthan__OnShowData;
            txttiensugiadinh._OnShowData+=txttiensugiadinh__OnShowData; 
            txttiensusankhoa._OnShowData+=txttiensusankhoa__OnShowData;
            txttiensusankhoa_tiensu._OnShowData+=txttiensusankhoa_tiensu__OnShowData; 
            txttiensusankhoa_lydo._OnShowData+=txttiensusankhoa_lydo__OnShowData; 
            txttiensusankhoa_suckhoebe._OnShowData+=txttiensusankhoa_suckhoebe__OnShowData; 
            txtkham_toanthan._OnShowData +=txtkham_toanthan__OnShowData; 
            txtkham_nuoctieu._OnShowData +=txtkham_nuoctieu__OnShowData;
            txtkham_ngoithai._OnShowData +=txtkham_ngoithai__OnShowData; 
            txtkham_coquankhac._OnShowData +=txtkham_coquankhac__OnShowData; 
            txtketqua_sieuam._OnShowData +=txtketqua_sieuam__OnShowData; 
            txtketqua_xetnghiem._OnShowData+=txtketqua_xetnghiem__OnShowData; 
            txtketqua_tamsoat._OnShowData+=txtketqua_tamsoat__OnShowData;  
            txtketluan._OnShowData+=txtketluan__OnShowData; 
            txtketluan_loikhuyen._OnShowData+=txtketluan_loikhuyen__OnShowData;
            txtkhamphu._OnShowData+=txtkhamphu__OnShowData; 
            txtbenhsu._OnShowData+=txtbenhsu__OnShowData;
            // Key event của tab thông tin khám phụ khoa  


            txtPK_khamamdao._OnShowData+=txtPK_khamamdao__OnShowData; 
            txtPK_khamamho._OnShowData+=txtPK_khamamho__OnShowData; 
            txtPK_khamcotucung._OnShowData+=txtPK_khamcotucung__OnShowData; 
            txtPK_khamtucung._OnShowData+=txtPK_khamtucung__OnShowData;
            txtPK_khamphanphuphai._OnShowData+=txtPK_khamphanphuphai__OnShowData; 
            txtPK_khamphanphutrai._OnShowData+=txtPK_khamphanphutrai__OnShowData;
            txtPK_khamcoquankhac._OnShowData+=txtPK_khamcoquankhac__OnShowData;
            txtPK_khamkichthuoc._OnShowData+=txtPK_khamkichthuoc__OnShowData; 

            txtTQ_khamthankinh._OnShowData+=txtTQ_khamthankinh__OnShowData;  
            txtTQ_khamtimmach._OnShowData+=txtTQ_khamtimmach__OnShowData;
            txtTQ_khamhohap._OnShowData+=txtTQ_khamhohap__OnShowData; 
            txtTQ_khamtietnieu._OnShowData+=txtTQ_khamtietnieu__OnShowData; 
            txtTQ_khamtieuhoa._OnShowData+=txtTQ_khamtieuhoa__OnShowData;
            txtTQ_khamtoanthan._OnShowData += txtkham_toanthan__OnShowData;  

            txtTQ_ketquasieuam._OnShowData+=txtTQ_ketquasieuam__OnShowData;
            txtTQ_ketquaxetnghiem._OnShowData+=txtTQ_ketquaxetnghiem__OnShowData;
            txtTQ_ketluan._OnShowData+=txtTQ_ketluan__OnShowData; 
            txtTQ_loikhuyen._OnShowData+=txtTQ_loikhuyen__OnShowData; 

            txtPK_ketluan._OnShowData+=txtPK_ketluan__OnShowData;
            txtPK_loikhuyen._OnShowData+=txtPK_loikhuyen__OnShowData; 
            txtPK_ketquasieuam._OnShowData+=txtPK_ketquasieuam__OnShowData;
            txtPK_ketquaxetnghiem._OnShowData+=txtPK_ketquaxetnghiem__OnShowData;
            txtPK_Soicotucung._OnShowData += txtPK_Soicotucung__OnShowData;


            txtTQ_lydo._OnShowData+=txtTQ_lydo__OnShowData;
            txtTQ_tiensubanthan._OnShowData+=txtTQ_tiensubanthan__OnShowData;
            txtTQ_tiensugiadinh._OnShowData+=txtTQ_tiensugiadinh__OnShowData;
            txtPK_lydo._OnShowData+=txtPK_lydo__OnShowData;
            txtPK_benhsu._OnShowData+=txtPK_benhsu__OnShowData;
            txtPK_tiensubanthan._OnShowData+=txtPK_tiensubanthan__OnShowData;
            txtPK_tiensusankhoa._OnShowData += txtPK_tiensusankhoa__OnShowData;  
            txtPK_tiensubenh._OnShowData+=txtPK_tiensubenh__OnShowData;


        }
        void txtbenhsu__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtbenhsu.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtbenhsu.myCode;
                txtbenhsu.Init();
                txtbenhsu.SetCode(oldCode);
                txtbenhsu.Focus();
            }
        }
        void txtPK_tiensubenh__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_tiensubenh.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_tiensubenh.myCode;
                txtPK_tiensubenh.Init();
                txtPK_tiensubenh.SetCode(oldCode);
                txtPK_tiensubenh.Focus();
            }
        }
        void txtPK_benhsu__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_benhsu.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_benhsu.myCode;
                txtPK_benhsu.Init();
                txtPK_benhsu.SetCode(oldCode);
                txtPK_benhsu.Focus();
            }
        }
        void txtPK_lydo__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_lydo.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_lydo.myCode;
                txtPK_lydo.Init();
                txtPK_lydo.SetCode(oldCode);
                txtPK_lydo.Focus();
            }
        }
        void txtTQ_tiensugiadinh__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtTQ_tiensugiadinh.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtTQ_tiensugiadinh.myCode;
                txtTQ_tiensugiadinh.Init();
                txtTQ_tiensugiadinh.SetCode(oldCode);
                txtTQ_tiensugiadinh.Focus();
            }
        }
        void txtTQ_tiensubanthan__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtTQ_tiensubanthan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtTQ_tiensubanthan.myCode;
                txtTQ_tiensubanthan.Init();
                txtTQ_tiensubanthan.SetCode(oldCode);
                txtTQ_tiensubanthan.Focus();
            }
        }
        void txtTQ_lydo__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtTQ_lydo.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtTQ_lydo.myCode;
                txtTQ_lydo.Init();
                txtTQ_lydo.SetCode(oldCode);
                txtTQ_lydo.Focus();
            }
        }
        void txtPK_ketquaxetnghiem__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_ketquaxetnghiem.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_ketquaxetnghiem.myCode;
                txtPK_ketquaxetnghiem.Init();
                txtPK_ketquaxetnghiem.SetCode(oldCode);
                txtPK_ketquaxetnghiem.Focus();
            }
        }
        void txtPK_Soicotucung__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_Soicotucung.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_Soicotucung.myCode;
                txtPK_Soicotucung.Init();
                txtPK_Soicotucung.SetCode(oldCode);
                txtPK_Soicotucung.Focus();
            }
        }

        void txtPK_ketquasieuam__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_ketquasieuam.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_ketquasieuam.myCode;
                txtPK_ketquasieuam.Init();
                txtPK_ketquasieuam.SetCode(oldCode);
                txtPK_ketquasieuam.Focus();
            }
        }
     
     
        void txtPK_loikhuyen__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_loikhuyen.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_loikhuyen.myCode;
                txtPK_loikhuyen.Init();
                txtPK_loikhuyen.SetCode(oldCode);
                txtPK_loikhuyen.Focus();
            }
        }

        void txtPK_ketluan__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_ketluan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_ketluan.myCode;
                txtPK_ketluan.Init();
                txtPK_ketluan.SetCode(oldCode);
                txtPK_ketluan.Focus();
            }
        }

        void txtTQ_loikhuyen__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtTQ_loikhuyen.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtTQ_loikhuyen.myCode;
                txtTQ_loikhuyen.Init();
                txtTQ_loikhuyen.SetCode(oldCode);
                txtTQ_loikhuyen.Focus();
            }
        }

        void txtTQ_ketluan__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtTQ_ketluan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtTQ_ketluan.myCode;
                txtTQ_ketluan.Init();
                txtTQ_ketluan.SetCode(oldCode);
                txtTQ_ketluan.Focus();
            }
        }

        void txtTQ_ketquaxetnghiem__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtTQ_ketquaxetnghiem.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtTQ_ketquaxetnghiem.myCode;
                txtTQ_ketquaxetnghiem.Init();
                txtTQ_ketquaxetnghiem.SetCode(oldCode);
                txtTQ_ketquaxetnghiem.Focus();
            }
        }

        void txtTQ_ketquasieuam__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtTQ_ketquasieuam.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtTQ_ketquasieuam.myCode;
                txtTQ_ketquasieuam.Init();
                txtTQ_ketquasieuam.SetCode(oldCode);
                txtTQ_ketquasieuam.Focus();
            }
        }

        void txtTQ_khamtieuhoa__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtTQ_khamtieuhoa.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtTQ_khamtieuhoa.myCode;
                txtTQ_khamtieuhoa.Init();
                txtTQ_khamtieuhoa.SetCode(oldCode);
                txtTQ_khamtieuhoa.Focus();
            }
        }
        void txtTQ_khamtietnieu__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtTQ_khamtietnieu.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtTQ_khamtietnieu.myCode;
                txtTQ_khamtietnieu.Init();
                txtTQ_khamtietnieu.SetCode(oldCode);
                txtTQ_khamtietnieu.Focus();
            }
        }
        void txtTQ_khamtimmach__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtTQ_khamtimmach.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtTQ_khamtimmach.myCode;
                txtTQ_khamtimmach.Init();
                txtTQ_khamtimmach.SetCode(oldCode);
                txtTQ_khamtimmach.Focus();
            }
        }
        void txtTQ_khamhohap__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtTQ_khamhohap.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtTQ_khamhohap.myCode;
                txtTQ_khamhohap.Init();
                txtTQ_khamhohap.SetCode(oldCode);
                txtTQ_khamhohap.Focus();
            }
        }
        void txtTQ_khamthankinh__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtTQ_khamthankinh.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtTQ_khamthankinh.myCode;
                txtTQ_khamthankinh.Init();
                txtTQ_khamthankinh.SetCode(oldCode);
                txtTQ_khamthankinh.Focus();
            }
        }
        void txtPK_khamkichthuoc__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_khamkichthuoc.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_khamkichthuoc.myCode;
                txtPK_khamkichthuoc.Init();
                txtPK_khamkichthuoc.SetCode(oldCode);
                txtPK_khamkichthuoc.Focus();
            }
        }
        void txtPK_khamcoquankhac__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_khamcoquankhac.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_khamcoquankhac.myCode;
                txtPK_khamcoquankhac.Init();
                txtPK_khamcoquankhac.SetCode(oldCode);
                txtPK_khamcoquankhac.Focus();
            }
        }
        void txtPK_khamphanphutrai__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_khamphanphutrai.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_khamphanphutrai.myCode;
                txtPK_khamphanphutrai.Init();
                txtPK_khamphanphutrai.SetCode(oldCode);
                txtPK_khamphanphutrai.Focus();
            }
        }
        void txtPK_khamphanphuphai__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_khamphanphuphai.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_khamphanphuphai.myCode;
                txtPK_khamphanphuphai.Init();
                txtPK_khamphanphuphai.SetCode(oldCode);
                txtPK_khamphanphuphai.Focus();
            }
        }
        void txtPK_khamtucung__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_khamtucung.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_khamtucung.myCode;
                txtPK_khamtucung.Init();
                txtPK_khamtucung.SetCode(oldCode);
                txtPK_khamtucung.Focus(); 
            }
        }
        void txtPK_khamcotucung__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_khamcotucung.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_khamcotucung.myCode;
                txtPK_khamcotucung.Init();
                txtPK_khamcotucung.SetCode(oldCode);
                txtPK_khamcotucung.Focus();
            }
        }
        void txtPK_khamamho__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_khamamho.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_khamamho.myCode;
                txtPK_khamamho.Init();
                txtPK_khamamho.SetCode(oldCode);
                txtPK_khamamho.Focus();
            }
        }
        void txtPK_khamamdao__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_khamamdao.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_khamamdao.myCode;
                txtPK_khamamdao.Init();
                txtPK_khamamdao.SetCode(oldCode);
                txtPK_khamamdao.Focus();
            }
        }
        void txtPK_tiensusankhoa__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_tiensusankhoa.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_tiensusankhoa.myCode;
                txtPK_tiensusankhoa.Init();
                txtPK_tiensusankhoa.SetCode(oldCode);
                txtPK_tiensusankhoa.Focus();
            }
        }
        void txtPK_tiensubanthan__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtPK_tiensubanthan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtPK_tiensubanthan.myCode;
                txtPK_tiensubanthan.Init();
                txtPK_tiensubanthan.SetCode(oldCode);
                txtPK_tiensubanthan.Focus();
            }
        }
           void txtkhamphu__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtkhamphu.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtkhamphu.myCode;
                txtkhamphu.Init();
                txtkhamphu.SetCode(oldCode);
                txtkhamphu.Focus();
            }
        }
            void txtketluan_loikhuyen__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtketluan_loikhuyen.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtketluan_loikhuyen.myCode;
                txtketluan_loikhuyen.Init();
                txtketluan_loikhuyen.SetCode(oldCode);
                txtketluan_loikhuyen.Focus();
            }
        }
         void txtketluan__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtketluan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtketluan.myCode;
                txtketluan.Init();
                txtketluan.SetCode(oldCode);
                txtketluan.Focus();
            }
        }
         void txtketqua_tamsoat__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtketqua_tamsoat.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtketqua_tamsoat.myCode;
                txtketqua_tamsoat.Init();
                txtketqua_tamsoat.SetCode(oldCode);
                txtketqua_tamsoat.Focus();
            }
        }
                 void txtketqua_xetnghiem__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtketqua_xetnghiem.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtketqua_xetnghiem.myCode;
                txtketqua_xetnghiem.Init();
                txtketqua_xetnghiem.SetCode(oldCode);
                txtketqua_xetnghiem.Focus();
            }
        }
                void txtketqua_sieuam__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtketqua_sieuam.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtketqua_sieuam.myCode;
                txtketqua_sieuam.Init();
                txtketqua_sieuam.SetCode(oldCode);
                txtketqua_sieuam.Focus();
            }
        }
            void txtkham_coquankhac__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtkham_coquankhac.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtkham_coquankhac.myCode;
                txtkham_coquankhac.Init();
                txtkham_coquankhac.SetCode(oldCode);
                txtkham_coquankhac.Focus();
            }
        }
         void txtkham_ngoithai__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtkham_ngoithai.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtkham_ngoithai.myCode;
                txtkham_ngoithai.Init();
                txtkham_ngoithai.SetCode(oldCode);
                txtkham_ngoithai.Focus();
            }
        }
            void txtkham_nuoctieu__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtkham_nuoctieu.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtkham_nuoctieu.myCode;
                txtkham_nuoctieu.Init();
                txtkham_nuoctieu.SetCode(oldCode);
                txtkham_nuoctieu.Focus();
            }
        }
           void txtkham_toanthan__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtkham_toanthan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtkham_toanthan.myCode;
                txtkham_toanthan.Init();
                txtkham_toanthan.SetCode(oldCode);
                txtkham_toanthan.Focus();
            }
        }
       void txttiensusankhoa_suckhoebe__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttiensusankhoa_suckhoebe.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttiensusankhoa_suckhoebe.myCode;
                txttiensusankhoa_suckhoebe.Init();
                txttiensusankhoa_suckhoebe.SetCode(oldCode);
                txttiensusankhoa_suckhoebe.Focus();
            }
        }
         void txttiensusankhoa_lydo__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttiensusankhoa_lydo.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttiensusankhoa_lydo.myCode;
                txttiensusankhoa_lydo.Init();
                txttiensusankhoa_lydo.SetCode(oldCode);
                txttiensusankhoa_lydo.Focus();
            }
        }
         void txttiensusankhoa_tiensu__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttiensusankhoa_tiensu.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttiensusankhoa_tiensu.myCode;
                txttiensusankhoa_tiensu.Init();
                txttiensusankhoa_tiensu.SetCode(oldCode);
                txttiensusankhoa_tiensu.Focus();
            }
        }
         void txttiensusankhoa__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttiensusankhoa.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttiensusankhoa.myCode;
                txttiensusankhoa.Init();
                txttiensusankhoa.SetCode(oldCode);
                txttiensusankhoa.Focus();
            }
        }
         void txttiensugiadinh__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttiensugiadinh.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttiensugiadinh.myCode;
                txttiensugiadinh.Init();
                txttiensugiadinh.SetCode(oldCode);
                txttiensugiadinh.Focus();
            }
        }
          void txtbenhbanthan__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtbenhbanthan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtbenhbanthan.myCode;
                txtbenhbanthan.Init();
                txtbenhbanthan.SetCode(oldCode);
                txtbenhbanthan.Focus();
            }
        }
        void txttiensubanthan__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txttiensubanthan.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txttiensubanthan.myCode;
                txttiensubanthan.Init();
                txttiensubanthan.SetCode(oldCode);
                txttiensubanthan.Focus();
            }
        }
        void txtlydodenkham__OnShowData()
        {
            DMUC_DCHUNG dmucDchung = new DMUC_DCHUNG(txtlydodenkham.LOAI_DANHMUC);
            dmucDchung.ShowDialog();
            if (!dmucDchung.m_blnCancel)
            {
                string oldCode = txtlydodenkham.myCode;
                txtlydodenkham.Init();
                txtlydodenkham.SetCode(oldCode);
                txtlydodenkham.Focus();
            }
        }
      
        private void LoadThongtin()
        {
            try
            {
                // load thong tin hanh chinh benh nhan 
                txtHoTen.Text = Utility.sDbnull(ObjDanhsachBenhnhan.TenBenhnhan);
                txtNamSinh.Text = Utility.sDbnull(ObjDanhsachBenhnhan.NamSinh);
                txtDiaChi.Text = Utility.sDbnull(ObjDanhsachBenhnhan.DiaChi);
                txtSoDT.Text = Utility.sDbnull(ObjDanhsachBenhnhan.DienThoai);
                cboPatientSex.SelectedValue = Utility.Int16Dbnull(ObjDanhsachBenhnhan.IdGioitinh);
                // load thong tin phieu kham  
                switch (uiTab1.SelectedTab.Name)
                {
                    case "tabkhamthai":
                        LoadThongtinPhieukhamThai();
                        break;
                    case "tabkhamphukhoa":
                        LoadThongtinPhieukhamPhuKhoa();
                        break;
                    case "tabkhamtongquat": 
                        LoadThongtinPhieukhamTongQuat();
                        break;
                }
            } 
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void LoadThongtinPhieukhamThai()
        {
            try
            {

                var objPhieukham =
                    new Select().From(KcbPhieukhamThai.Schema)
                        .Where(KcbPhieukhamThai.Columns.MaLuotkham)
                        .IsEqualTo(ObjLuotkham.MaLuotkham)
                        .ExecuteSingle<KcbPhieukhamThai>();

                if (objPhieukham == null)
                {
                    objPhieukham =
                        new Select().OrderDesc(KcbPhieukhamThai.Columns.IdPhieukham).From(KcbPhieukhamThai.Schema)
                            .Where(KcbPhieukhamThai.Columns.IdBenhnhan)
                            .IsEqualTo(ObjLuotkham.IdBenhnhan)
                            .ExecuteSingle<KcbPhieukhamThai>();
                }
                if (objPhieukham != null)
                {
                    txtidphieukham.Text = Utility.sDbnull(objPhieukham.IdPhieukham,-1);
                    // load thong tin hanh chinh benh nhan 
                    txtlydodenkham._Text = Utility.sDbnull(objPhieukham.LydoDenkham);
                    if (objPhieukham.NgayKinhcuoi != null)
                    {
                        dtpNgaykinhcuoi.Value = Convert.ToDateTime(objPhieukham.NgayKinhcuoi);
                        dtpngaydusinh.Value = Convert.ToDateTime(objPhieukham.NgayDusinhKcc);
                    }
                    else
                    {
                        dtpNgaykinhcuoi.IsNullDate = true;
                        dtpngaydusinh.IsNullDate = true;
                    }
                    txtbenhsu._Text = Utility.sDbnull(objPhieukham.BenhSu);
                    txttiensubanthan._Text = Utility.sDbnull(objPhieukham.TiensuBanthan);
                    txtbenhbanthan._Text = Utility.sDbnull(objPhieukham.TiensuBenh);
                    txttiensugiadinh._Text = Utility.sDbnull(objPhieukham.TiensuGiadinh);
                    txttiensusankhoa._Text = Utility.sDbnull(objPhieukham.TiensuSankhoa);
                    txtkham_toanthan._Text = Utility.sDbnull(objPhieukham.KhamToanthan);
                    txtMach.Text = Utility.sDbnull(objPhieukham.KhamMach);
                    txtNhietDo.Text = Utility.sDbnull(objPhieukham.KhamNhietdo);
                    txtNhipTho.Text = Utility.sDbnull(objPhieukham.KhamNhiptho);
                    txtHa.Text = Utility.sDbnull(objPhieukham.KhamHuyetap);
                    txtChieucao.Text = Utility.sDbnull(objPhieukham.KhamChieucao);
                    txtCannang.Text = Utility.sDbnull(objPhieukham.KhamCannang);
                    txtbmi.Text = Utility.sDbnull(objPhieukham.KhamBmi);
                    txtkham_nuoctieu._Text = Utility.sDbnull(objPhieukham.KhamNuoctieu);
                    txtkhamphu._Text = Utility.sDbnull(objPhieukham.KhamPhu);
                    txtkham_chieucaotucung.Text = Utility.sDbnull(objPhieukham.KhamChieucaoTc);
                    txtkham_vongbung.Text = Utility.sDbnull(objPhieukham.KhamVongbung);
                    txtkham_timthai.Text = Utility.sDbnull(objPhieukham.KhamTimthai);
                    txtkham_tuoithai.Text = Utility.sDbnull(objPhieukham.KhamTuoithai);
                    txtkham_ngoithai._Text = Utility.sDbnull(objPhieukham.KhamNgoithai);
                    txtkham_coquankhac._Text = Utility.sDbnull(objPhieukham.KhamCoquankhac);
                    txtketqua_sieuam._Text = Utility.sDbnull(objPhieukham.KetquaSieuam);
                    txtketqua_xetnghiem._Text = Utility.sDbnull(objPhieukham.KetquaXetnghiem);
                    txtketqua_dusinh._Text = Utility.sDbnull(objPhieukham.KetquaDusinh);
                    txtketqua_tamsoat._Text = Utility.sDbnull(objPhieukham.KetquaTamsoat);
                    txtketluan._Text = Utility.sDbnull(objPhieukham.KetLuan);
                    dtpketluan_ngaydusinh.Value = Convert.ToDateTime(objPhieukham.KetluanDusinh);
                    txtketluan_loikhuyen._Text = Utility.sDbnull(objPhieukham.KetluanLoikhuyen);
                    dtpketluan_ngayhen.Value = Convert.ToDateTime(objPhieukham.KetluanNgaytaikham);
                    dtPhieukhamThaiChitiet =
                     new Select().From(KcbPhieukhamThaichitiet.Schema)
                         .Where(KcbPhieukhamThaichitiet.Columns.IdPhieukham)
                         .IsEqualTo(Utility.Int32Dbnull(objPhieukham.IdPhieukham, -1))
                         .ExecuteDataSet()
                         .Tables[0];
                   
                }
                else
                {
                    txtidphieukham.Text = "-1";
                    txtlydodenkham.Init();
                    dtpNgaykinhcuoi.Value = globalVariables.SysDate;
                    dtpngaydusinh.Value = globalVariables.SysDate;
                    txttiensubanthan.Init();
                    txtbenhbanthan.Init();
                    txttiensugiadinh.Init();
                    txttiensusankhoa.Init();
                    txtkham_toanthan.Init();
                    txtMach.Text = "";
                    txtNhietDo.Text = "";
                    txtNhipTho.Text = "";
                    txtHa.Text = "";
                    txtCannang.Text = "";
                    txtbmi.Text = "";
                    txtkham_nuoctieu.Init(); 
                    txtkhamphu.Init();
                    txtkham_chieucaotucung.Text = "";
                    txtkham_vongbung.Text = "";
                    txtkham_timthai.Text = "";
                    txtkham_tuoithai.Text = "";
                    txtkham_ngoithai.Init();
                    txtkham_coquankhac.Init();
                    txtketqua_sieuam.Init();
                    txtketqua_xetnghiem.Init();
                    txtketluan.Init(); 
                    txtketqua_tamsoat.Init();
                    dtpketluan_ngaydusinh.Value = globalVariables.SysDate;
                    txtketluan_loikhuyen.Init();
                    dtpketluan_ngayhen.Value = globalVariables.SysDate;
                    dtPhieukhamThaiChitiet =
                    new Select().From(KcbPhieukhamThaichitiet.Schema)
                        .Where(KcbPhieukhamThaichitiet.Columns.IdPhieukham)
                        .IsEqualTo(Utility.Int32Dbnull(-1))
                        .ExecuteDataSet()
                        .Tables[0];
                    KcbChandoanKetluan objChandoanKetluan =
                        new Select().From(KcbChandoanKetluan.Schema)
                            .Where(KcbChandoanKetluan.Columns.IdKham)
                            .IsEqualTo(ObjDangkyKcb.IdKham)
                            .ExecuteSingle<KcbChandoanKetluan>();
                    if (objChandoanKetluan != null)
                    {
                        txtMach.Text = Utility.sDbnull(objChandoanKetluan.Mach,"");
                        txtChieucao.Text = Utility.sDbnull(objChandoanKetluan.Chieucao,"");
                        txtNhietDo.Text = Utility.sDbnull(objChandoanKetluan.Nhietdo, "");
                        txtNhipTho.Text = Utility.sDbnull(objChandoanKetluan.Nhiptho, "");
                        txtHa.Text = Utility.sDbnull(objChandoanKetluan.Huyetap, "");
                        txtCannang.Text = Utility.sDbnull(objChandoanKetluan.Cannang, "");
                        txtbmi.Text = Utility.sDbnull(objChandoanKetluan.ChisoIbm, "").Substring(0,5);
                    }
                }
                
                Utility.SetDataSourceForDataGridEx_Basic(grdtiensusankhoa, dtPhieukhamThaiChitiet, false, true, "", "");
                // load thong tin phieu kham  

            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void LoadThongtinPhieukhamTongQuat()
        {
            try
            {

                var objPhieukham =
              new Select().From(KcbPhieukhamTongquat.Schema)
                  .Where(KcbPhieukhamTongquat.Columns.MaLuotkham)
                  .IsEqualTo(ObjLuotkham.MaLuotkham)
                  .ExecuteSingle<KcbPhieukhamTongquat>();
                if (objPhieukham == null)
                {
                    objPhieukham =
                        new Select().OrderDesc(KcbPhieukhamTongquat.Columns.IdPhieukham).From(KcbPhieukhamTongquat.Schema)
                            .Where(KcbPhieukhamTongquat.Columns.IdBenhnhan)
                            .IsEqualTo(ObjLuotkham.IdBenhnhan)
                            .ExecuteSingle<KcbPhieukhamTongquat>();
                }
                
                if (objPhieukham != null)
                {
                    txtidphieukham.Text = Utility.sDbnull(objPhieukham.IdPhieukham, -1);
                    // load thong tin hanh chinh benh nhan 
                    txtTQ_lydo._Text = Utility.sDbnull(objPhieukham.LydoDenkham);
                    txtTQ_benhsu._Text = Utility.sDbnull(objPhieukham.Benhsu);
                    txtTQ_tiensubanthan._Text = Utility.sDbnull(objPhieukham.TiensuBanthan);
                    txtTQ_tiensugiadinh._Text = Utility.sDbnull(objPhieukham.TiensuGiadinh);
                    txtTQ_khamtoanthan._Text = Utility.sDbnull(objPhieukham.KhamToanthan);
                    txtTQ_khammach.Text = Utility.sDbnull(objPhieukham.KhamMach);
                    txtTQ_khamnhietdo.Text = Utility.sDbnull(objPhieukham.KhamNhietdo);
                    txtTQ_nhiptho.Text = Utility.sDbnull(objPhieukham.KhamNhiptho);
                    txtTQ_huyetap.Text = Utility.sDbnull(objPhieukham.KhamHuyetap);
                    txtTQ_cannang.Text = Utility.sDbnull(objPhieukham.KhamCannang);
                    txtTQ_bmi.Text = Utility.sDbnull(objPhieukham.KhamBmi);

                    txtTQ_khamthankinh._Text = Utility.sDbnull(objPhieukham.KhamThankinh);
                    txtTQ_khamtimmach._Text = Utility.sDbnull(objPhieukham.KhamTimmach);
                    txtTQ_khamhohap._Text = Utility.sDbnull(objPhieukham.KhamHohap);
                    txtTQ_khamtieuhoa._Text = Utility.sDbnull(objPhieukham.KhamTieuhoa);
                    txtTQ_khamtietnieu._Text = Utility.sDbnull(objPhieukham.KhamTietnieu);
                    txtTQ_khamcoquan._Text = Utility.sDbnull(objPhieukham.KhamCoquankhac);
                    txtTQ_ketquasieuam._Text = Utility.sDbnull(objPhieukham.KetquaSieuam);
                    txtTQ_ketquaxetnghiem._Text = Utility.sDbnull(objPhieukham.KetquaXetnghiem);
                    txtTQ_ketluan._Text = Utility.sDbnull(objPhieukham.KetLuan);
                    txtTQ_loikhuyen._Text = Utility.sDbnull(objPhieukham.KetluanLoikhuyen);
                    txtTQ_ngayhen.Value = Convert.ToDateTime(objPhieukham.KetluanNgaytaikham);
                }
                else
                {
                    txtTQ_lydo.Init();
                    txtTQ_benhsu.Init();
                    txtTQ_tiensubanthan.Init();
                    txtTQ_tiensugiadinh.Init();
                    txtTQ_khamtoanthan.Init();
                    txtTQ_khammach.Text = "";
                    txtTQ_khamnhietdo.Text = "";
                    txtTQ_nhiptho.Text = "";
                    txtTQ_huyetap.Text = "";
                    txtTQ_cannang.Text = "";
                    txtTQ_bmi.Text = "";

                    txtTQ_khamthankinh.Init();
                    txtTQ_khamtimmach.Init();
                    txtTQ_khamhohap.Init();
                    txtTQ_khamtieuhoa.Init();
                    txtTQ_khamtietnieu.Init();
                    txtTQ_khamcoquan.Init();
                    txtTQ_khamcoquan.Init();
                    txtTQ_ketquasieuam.Init();
                    txtTQ_ketquaxetnghiem.Init();
                    txtTQ_loikhuyen.Init();
                    txtTQ_ketluan.Init();
                    txtTQ_ngayhen.Value = globalVariables.SysDate;
                    KcbChandoanKetluan objChandoanKetluan =
                      new Select().From(KcbChandoanKetluan.Schema)
                          .Where(KcbChandoanKetluan.Columns.IdKham)
                          .IsEqualTo(ObjDangkyKcb.IdKham)
                          .ExecuteSingle<KcbChandoanKetluan>();
                    if (objChandoanKetluan != null)
                    {
                        txtTQ_khammach.Text = Utility.sDbnull(objChandoanKetluan.Mach, "");
                        txtTQ_khamnhietdo.Text = Utility.sDbnull(objChandoanKetluan.Nhietdo, "");
                        txtChieucao.Text = Utility.sDbnull(objChandoanKetluan.Chieucao, "");
                        txtTQ_nhiptho.Text = Utility.sDbnull(objChandoanKetluan.Nhiptho, "");
                        txtTQ_huyetap.Text = Utility.sDbnull(objChandoanKetluan.Huyetap, "");
                        txtTQ_cannang.Text = Utility.sDbnull(objChandoanKetluan.Cannang, "");
                        txtTQ_bmi.Text = Utility.sDbnull(objChandoanKetluan.ChisoIbm, "").Substring(0, 5);
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void LoadThongtinPhieukhamPhuKhoa()
        {
            try
            {

                var objPhieukham =
              new Select().From(KcbPhieukhamPhukhoa.Schema)
                  .Where(KcbPhieukhamPhukhoa.Columns.MaLuotkham)
                  .IsEqualTo(ObjLuotkham.MaLuotkham)
                  .ExecuteSingle<KcbPhieukhamPhukhoa>();
                if (objPhieukham == null)
                {
                    objPhieukham =
                        new Select().OrderDesc(KcbPhieukhamPhukhoa.Columns.IdPhieukham).From(KcbPhieukhamPhukhoa.Schema)
                            .Where(KcbPhieukhamPhukhoa.Columns.IdBenhnhan)
                            .IsEqualTo(ObjLuotkham.IdBenhnhan)
                            .ExecuteSingle<KcbPhieukhamPhukhoa>();
                }
                
                if (objPhieukham != null)
                {
                    txtidphieukham.Text = Utility.sDbnull(objPhieukham.IdPhieukham, -1);
                    // load thong tin hanh chinh benh nhan 
                    txtPK_lydo._Text = Utility.sDbnull(objPhieukham.LydoDenkham);
                    txtPK_benhsu._Text = Utility.sDbnull(objPhieukham.BenhSu);
                    txtPK_tiensubanthan._Text = Utility.sDbnull(objPhieukham.TiensuBanthan);
                    txtPK_kinhcuoicung._Text = Utility.sDbnull(objPhieukham.TiensuKinhcuoicung);
                    txtPK_tiensubenh._Text = Utility.sDbnull(objPhieukham.TiensuBenh);
                    txtPK_tiensugiadinh._Text = Utility.sDbnull(objPhieukham.TiensuGiadinh);
                    txtPK_tiensusankhoa._Text = Utility.sDbnull(objPhieukham.TiensuSankhoa);
                    txtPK_khamtoanthan._Text = Utility.sDbnull(objPhieukham.KhamToanthan);
                    txtPK_khammach.Text = Utility.sDbnull(objPhieukham.KhamMach);
                    txtPK_khamnhietdo.Text = Utility.sDbnull(objPhieukham.KhamNhietdo);
                    txtPK_khamnhiptho.Text = Utility.sDbnull(objPhieukham.KhamNhiptho);
                    txtPK_khamhuyetap.Text = Utility.sDbnull(objPhieukham.KhamHuyetap);
                    txtPK_khamcannang.Text = Utility.sDbnull(objPhieukham.KhamCannang);
                    txtPK_khambmi.Text = Utility.sDbnull(objPhieukham.KhamBmi);

                    txtPK_khamamho._Text = Utility.sDbnull(objPhieukham.KhamAmho);
                    txtPK_khamamdao._Text = Utility.sDbnull(objPhieukham.KhamAmdao);
                    txtPK_khamcotucung._Text = Utility.sDbnull(objPhieukham.KhamCotucung);
                    txtPK_khamtucung._Text = Utility.sDbnull(objPhieukham.KhamTucung);
                    txtPK_khamkichthuoc._Text = Utility.sDbnull(objPhieukham.KhamKichthuoc);
                    txtPK_khamphanphutrai._Text = Utility.sDbnull(objPhieukham.KhamPhanphutrai);
                    txtPK_khamphanphuphai._Text = Utility.sDbnull(objPhieukham.KhamPhanphuphai);
                    txtPK_khamcoquankhac._Text = Utility.sDbnull(objPhieukham.KhamCoquankhac);
                    txtPK_ketquasieuam._Text = Utility.sDbnull(objPhieukham.KetquaSieuam);
                    txtPK_ketquaxetnghiem._Text = Utility.sDbnull(objPhieukham.KetquaXetnghiem);
                    txtPK_Soicotucung._Text = Utility.sDbnull(objPhieukham.KetquaSoicotucung);
                    txtPK_ketluan._Text = Utility.sDbnull(objPhieukham.KetLuan);
                    txtPK_loikhuyen._Text = Utility.sDbnull(objPhieukham.KetluanLoikhuyen);
                    txtPK_ngayhen.Value = Convert.ToDateTime(objPhieukham.KetluanNgaytaikham);
                }
                else
                {
                    txtPK_lydo.Init(); 
                    txtPK_benhsu.Init();
                    txtPK_tiensubanthan.Init();
                    txtPK_tiensubenh.Init();
                    txtPK_tiensugiadinh.Init();
                    txtPK_tiensusankhoa.Init();
                    txtPK_khamtoanthan.Init();
                    txtPK_kinhcuoicung.Clear();
                    txtPK_khammach.Text = "";
                    txtPK_khamnhietdo.Text = "";
                    txtPK_khamnhiptho.Text = "";
                    txtPK_khamhuyetap.Text = "";
                    txtPK_khamcannang.Text = "";
                    txtPK_khambmi.Text = "";

                    txtPK_khamamho.Init();
                    txtPK_khamamdao.Init();
                    txtPK_khamcotucung.Init();
                    txtPK_khamtucung.Init();
                    txtPK_khamkichthuoc.Init();
                    txtPK_khamphanphutrai.Init();
                    txtPK_khamphanphuphai.Init();
                    txtPK_khamcoquankhac.Init();
                    txtPK_ketquasieuam.Init();
                    txtPK_ketquaxetnghiem.Init();
                    txtPK_Soicotucung.Init();
                    txtPK_ketluan.Init();
                    txtPK_loikhuyen.Init();
                    txtPK_ngayhen.Value = globalVariables.SysDate;
                    KcbChandoanKetluan objChandoanKetluan =
                    new Select().From(KcbChandoanKetluan.Schema)
                        .Where(KcbChandoanKetluan.Columns.IdKham)
                        .IsEqualTo(ObjDangkyKcb.IdKham)
                        .ExecuteSingle<KcbChandoanKetluan>();
                    if (objChandoanKetluan != null)
                    {
                        txtPK_khammach.Text = Utility.sDbnull(objChandoanKetluan.Mach, "");
                        txtPK_khamnhietdo.Text = Utility.sDbnull(objChandoanKetluan.Nhietdo, "");
                        txtChieucao.Text = Utility.sDbnull(objChandoanKetluan.Chieucao, "");
                        txtPK_khamnhiptho.Text = Utility.sDbnull(objChandoanKetluan.Nhiptho, "");
                        txtPK_khamhuyetap.Text = Utility.sDbnull(objChandoanKetluan.Huyetap, "");
                        txtPK_khamcannang.Text = Utility.sDbnull(objChandoanKetluan.Cannang, "");
                        txtPK_khambmi.Text = Utility.sDbnull(objChandoanKetluan.ChisoIbm, "").Substring(0, 5);
                    }
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }
        private void InitDungchung()
        { 
            // control dành cho tab khám thai 
            txtlydodenkham.Init();
            txttiensubanthan.Init();
            txtbenhbanthan.Init();
            txttiensugiadinh.Init();
            txttiensusankhoa.Init();
            txttiensusankhoa_tiensu.Init();
            txttiensusankhoa_lydo.Init();
            txttiensusankhoa_suckhoebe.Init();
            txtkham_toanthan.Init();
            txtkham_nuoctieu.Init();
            txtkhamphu.Init();
            txtkham_ngoithai.Init();
            txtkham_coquankhac.Init();
            txtketqua_sieuam.Init();
            txtketqua_xetnghiem.Init();
            txtketqua_tamsoat.Init();
            txtketluan.Init();
            txtketluan_loikhuyen.Init(); 
            // control dành cho tab khám phụ khoa 
            txtPK_lydo.Init();
            txtPK_benhsu.Init();
            txtPK_tiensubanthan.Init();
            txtPK_tiensubenh.Init();
            txtPK_tiensugiadinh.Init();
            txtPK_tiensusankhoa.Init();
            txtPK_khamtoanthan.Init();
            txtPK_khamamho.Init();
            txtPK_khamcotucung.Init();
            txtPK_khamamdao.Init();
            txtPK_khamtucung.Init();
            txtPK_khamkichthuoc.Init();
            txtPK_khamphanphuphai.Init();
            txtPK_khamphanphutrai.Init();
            txtPK_khamcoquankhac.Init();
            txtPK_ketquasieuam.Init();
            txtPK_ketquaxetnghiem.Init();
            txtPK_Soicotucung.Init();
            txtPK_ketluan.Init();
            txtPK_loikhuyen.Init();
  
            // control dành cho khám tổng quát 
            txtTQ_lydo.Init();
            txtTQ_benhsu.Init();
            txtTQ_tiensubanthan.Init();
            txtTQ_tiensugiadinh.Init();
            txtTQ_khamtoanthan.Init();
            txtTQ_khamthankinh.Init();
            txtTQ_khamtimmach.Init();
            txtTQ_khamhohap.Init();
            txtTQ_khamtieuhoa.Init();
            txtTQ_khamtietnieu.Init();
            txtTQ_khamcoquan.Init();
            txtTQ_ketquasieuam.Init();
            txtTQ_ketquaxetnghiem.Init();
            txtTQ_ketluan.Init();
            txtTQ_loikhuyen.Init();

        }

        private List<KcbPhieukhamThaichitiet>  TaomoiKcbPhieukhamThaiChitiet()
        {
            List<KcbPhieukhamThaichitiet> lstpPhieukhamThaichitiet = new List<KcbPhieukhamThaichitiet>();
            foreach (GridEXRow row in grdtiensusankhoa.GetDataRows())
            {
                KcbPhieukhamThaichitiet kcbPhieukhamThaichitiet = new KcbPhieukhamThaichitiet();
                kcbPhieukhamThaichitiet.IdPhieukhamChitiet = Utility.Int32Dbnull(row.Cells["id_phieukham_chitiet"].Value, -1);
                kcbPhieukhamThaichitiet.NamTiensu = Utility.sDbnull(row.Cells["nam_tiensu"].Value, "");
                kcbPhieukhamThaichitiet.IdPhieukham = Utility.Int32Dbnull(txtidphieukham.Text, -1);
                kcbPhieukhamThaichitiet.IdBenhnhan = Utility.Int32Dbnull(ObjLuotkham.IdBenhnhan, -1);
                kcbPhieukhamThaichitiet.MaLuotkham = Utility.sDbnull(ObjLuotkham.MaLuotkham, "");
                kcbPhieukhamThaichitiet.TienSu = Utility.sDbnull(row.Cells["tien_su"].Value, "");
                kcbPhieukhamThaichitiet.LyDo = Utility.sDbnull(row.Cells["ly_do"].Value, "");
                kcbPhieukhamThaichitiet.CanNang = Utility.sDbnull(row.Cells["can_nang"].Value,"");
                kcbPhieukhamThaichitiet.SuckhoeBe = Utility.sDbnull(row.Cells["suckhoe_be"].Value, "");
                lstpPhieukhamThaichitiet.Add(kcbPhieukhamThaichitiet);
            }
            return lstpPhieukhamThaichitiet;
        }

        private KcbPhieukhamThai TaomoiKcbPhieukhamThai()
        {
             var objPhieukham =
                new Select().From(KcbPhieukhamThai.Schema)
                    .Where(KcbPhieukhamThai.Columns.MaLuotkham)
                    .IsEqualTo(ObjLuotkham.MaLuotkham)
                    .ExecuteSingle<KcbPhieukhamThai>();
            if (objPhieukham == null)
            {
                objPhieukham = new KcbPhieukhamThai();
                objPhieukham.IsNew = true;
                objPhieukham.IdPhieukham = -1;
                objPhieukham.NgayTao = THU_VIEN_CHUNG.GetSysDateTime();
                objPhieukham.NguoiTao = globalVariables.UserName; 
            }
            else
            {
                objPhieukham.IsNew = false;
                objPhieukham.MarkOld();
                objPhieukham.IdPhieukham = Utility.Int32Dbnull(objPhieukham.IdPhieukham, -1);
                objPhieukham.NguoiSua = globalVariables.UserName;
                objPhieukham.NgaySua = globalVariables.SysDate;
                objPhieukham.IpMaysua = globalVariables.gv_strIPAddress;
            }
            objPhieukham.IdBenhnhan = Utility.Int32Dbnull(ObjLuotkham.IdBenhnhan, -1);
            objPhieukham.MaLuotkham = Utility.sDbnull(ObjLuotkham.MaLuotkham, "");
            objPhieukham.LydoDenkham = txtlydodenkham.Text;
            objPhieukham.BenhSu = txtbenhsu.Text;
            if (chkkhongnho.Checked)
            {
                objPhieukham.NgayKinhcuoi = null;
                objPhieukham.NgayDusinhKcc = null;
            }
            else
            {
                objPhieukham.NgayKinhcuoi = dtpNgaykinhcuoi.Value;
                objPhieukham.NgayDusinhKcc = dtpngaydusinh.Value;
            }
            objPhieukham.TiensuBanthan = txttiensubanthan.Text;
            objPhieukham.TiensuBenh = txtbenhbanthan.Text;
            objPhieukham.TiensuGiadinh = txttiensugiadinh.Text;
            objPhieukham.TiensuSankhoa = txttiensusankhoa.Text;
            objPhieukham.KhamToanthan = txtkham_toanthan.Text;
            objPhieukham.KhamMach = txtMach.Text;
            objPhieukham.KhamNhietdo = txtNhietDo.Text;
            objPhieukham.KhamNhiptho = txtNhipTho.Text;
            objPhieukham.KhamHuyetap = txtHa.Text;
            objPhieukham.KhamHuyetap = txtHa.Text;
            objPhieukham.KhamCannang = txtCannang.Text;
            objPhieukham.KhamChieucao = txtChieucao.Text;
            objPhieukham.KhamBmi = txtbmi.Text;
            objPhieukham.KhamNuoctieu = txtkham_nuoctieu.Text;
            objPhieukham.KhamPhu = txtkhamphu.Text;
            objPhieukham.KhamChieucaoTc = txtkham_chieucaotucung.Text;
            objPhieukham.KhamVongbung = txtkham_vongbung.Text;
            objPhieukham.KhamTimthai = txtkham_timthai.Text;
            objPhieukham.KhamTuoithai = txtkham_tuoithai.Text;
            objPhieukham.KhamNgoithai = txtkham_ngoithai.Text;
            objPhieukham.KhamCoquankhac = txtkham_coquankhac.Text; 

            objPhieukham.KetquaSieuam = txtketqua_sieuam.Text;
            objPhieukham.KetquaDusinh = txtketqua_dusinh.Text;
            objPhieukham.KetquaXetnghiem = txtketqua_xetnghiem.Text;
            objPhieukham.KetquaTamsoat = txtketqua_tamsoat.Text;
            objPhieukham.KetLuan = txtketluan.Text;
            objPhieukham.KetluanDusinh = dtpketluan_ngaydusinh.Value;
            objPhieukham.KetluanLoikhuyen = txtketluan_loikhuyen.Text;
            objPhieukham.KetluanNgaytaikham = dtpketluan_ngayhen.Value;
            return objPhieukham;
        }
        private KcbPhieukhamPhukhoa TaomoiKcbPhieukhamPhuKhoa()
        {
            var objPhieukham =
               new Select().From(KcbPhieukhamPhukhoa.Schema)
                   .Where(KcbPhieukhamPhukhoa.Columns.MaLuotkham)
                   .IsEqualTo(ObjLuotkham.MaLuotkham)
                   .ExecuteSingle<KcbPhieukhamPhukhoa>();
            if (objPhieukham == null)
            {
                objPhieukham = new KcbPhieukhamPhukhoa();
                objPhieukham.IsNew = true;
                objPhieukham.IdPhieukham = -1;
                objPhieukham.NgayTao = THU_VIEN_CHUNG.GetSysDateTime();
                objPhieukham.NguoiTao = globalVariables.UserName;
            }
            else
            {
                objPhieukham.IsNew = false;
                objPhieukham.MarkOld();
                objPhieukham.IdPhieukham = Utility.Int32Dbnull(objPhieukham.IdPhieukham, -1);
                objPhieukham.NguoiSua = globalVariables.UserName;
                objPhieukham.NgaySua = globalVariables.SysDate;
                objPhieukham.IpMaysua = globalVariables.gv_strIPAddress;
            }
            objPhieukham.IdBenhnhan = Utility.Int32Dbnull(ObjLuotkham.IdBenhnhan, -1);
            objPhieukham.MaLuotkham = Utility.sDbnull(ObjLuotkham.MaLuotkham, "");
            objPhieukham.LydoDenkham = txtPK_lydo.Text;
            objPhieukham.BenhSu = txtPK_benhsu.Text;
            objPhieukham.TiensuBanthan = txtPK_tiensubanthan.Text;
            objPhieukham.TiensuKinhcuoicung = txtPK_kinhcuoicung.Text;
            objPhieukham.TiensuBenh = txtPK_tiensubenh.Text;
            objPhieukham.TiensuGiadinh = txtPK_tiensugiadinh.Text;
            objPhieukham.TiensuSankhoa = txtPK_tiensusankhoa.Text;
            objPhieukham.KhamToanthan = txtPK_khamtoanthan.Text;
            objPhieukham.KhamMach = txtPK_khammach.Text;
            objPhieukham.KhamNhietdo = txtPK_khamnhietdo.Text;

            objPhieukham.KhamNhiptho = txtPK_khamnhiptho.Text;
            objPhieukham.KhamHuyetap = txtPK_khamhuyetap.Text;
            objPhieukham.KhamCannang = txtPK_khamcannang.Text;
            objPhieukham.KhamChieucao = txtPK_khamchieucao.Text;
            objPhieukham.KhamBmi = txtPK_khambmi.Text;
            objPhieukham.KhamAmho = txtPK_khamamho.Text;
            objPhieukham.KhamAmdao = txtPK_khamamdao.Text;
            objPhieukham.KhamTucung = txtPK_khamtucung.Text;
            objPhieukham.KhamCotucung = txtPK_khamcotucung.Text;
            objPhieukham.KhamKichthuoc = txtPK_khamkichthuoc.Text;
            objPhieukham.KhamPhanphuphai = txtPK_khamphanphuphai.Text;
            objPhieukham.KhamPhanphutrai = txtPK_khamphanphutrai.Text;
            objPhieukham.KhamCoquankhac = txtPK_khamcoquankhac.Text;
            objPhieukham.KetquaSieuam = txtPK_ketquasieuam.Text;
            objPhieukham.KetquaXetnghiem = txtPK_ketquaxetnghiem.Text;
            objPhieukham.KetquaSoicotucung = txtPK_Soicotucung.Text;
            objPhieukham.KetLuan = txtPK_ketluan.Text;
            objPhieukham.KetluanLoikhuyen = txtPK_loikhuyen.Text;
            objPhieukham.KetluanNgaytaikham = txtPK_ngayhen.Value;
            return objPhieukham;
        }

        private KcbPhieukhamTongquat TaomoiKcbPhieukhamTongQuat()
        {
            var objPhieukham =
               new Select().From(KcbPhieukhamTongquat.Schema)
                   .Where(KcbPhieukhamTongquat.Columns.MaLuotkham)
                   .IsEqualTo(ObjLuotkham.MaLuotkham)
                   .ExecuteSingle<KcbPhieukhamTongquat>();
            if (objPhieukham == null)
            {
                objPhieukham = new KcbPhieukhamTongquat();
                objPhieukham.IsNew = true;
                objPhieukham.IdPhieukham = -1;
                objPhieukham.NgayTao = THU_VIEN_CHUNG.GetSysDateTime();
                objPhieukham.NguoiTao = globalVariables.UserName;
            }
            else
            {
                objPhieukham.IsNew = false;
                objPhieukham.MarkOld();
                objPhieukham.IdPhieukham = Utility.Int32Dbnull(objPhieukham.IdPhieukham, -1);
                objPhieukham.NguoiSua = globalVariables.UserName;
                objPhieukham.NgaySua = globalVariables.SysDate;
                objPhieukham.IpMaysua = globalVariables.gv_strIPAddress;
            }
            objPhieukham.IdBenhnhan = Utility.Int32Dbnull(ObjLuotkham.IdBenhnhan, -1);
            objPhieukham.MaLuotkham = Utility.sDbnull(ObjLuotkham.MaLuotkham, "");
            objPhieukham.LydoDenkham = txtTQ_lydo.Text;
            objPhieukham.Benhsu = txtTQ_benhsu.Text;
            objPhieukham.TiensuBanthan = txtTQ_tiensubanthan.Text;
            objPhieukham.TiensuGiadinh = txtTQ_tiensugiadinh.Text;
            objPhieukham.KhamToanthan = txtTQ_khamtoanthan.Text;
            objPhieukham.KhamMach = txtTQ_khammach.Text;
            objPhieukham.KhamNhietdo = txtTQ_khamnhietdo.Text;

            objPhieukham.KhamNhiptho = txtTQ_nhiptho.Text;
            objPhieukham.KhamHuyetap = txtTQ_huyetap.Text;
            objPhieukham.KhamCannang = txtTQ_cannang.Text;
            objPhieukham.KhamChieucao = txtTQ_chieucao.Text;
            objPhieukham.KhamBmi = txtTQ_bmi.Text;
            objPhieukham.KhamThankinh = txtTQ_khamthankinh.Text;
            objPhieukham.KhamTimmach = txtTQ_khamtimmach.Text;
            objPhieukham.KhamHohap = txtTQ_khamhohap.Text;
            objPhieukham.KhamTieuhoa = txtTQ_khamtieuhoa.Text;
            objPhieukham.KhamTietnieu = txtTQ_khamtietnieu.Text;
            objPhieukham.KhamCoquankhac = txtTQ_khamcoquan.Text;
            objPhieukham.KetquaSieuam = txtTQ_ketquasieuam.Text;
            objPhieukham.KetquaXetnghiem = txtTQ_ketquaxetnghiem.Text;
            objPhieukham.KetLuan = txtTQ_ketluan.Text;
            objPhieukham.KetluanLoikhuyen = txtTQ_loikhuyen.Text;
            objPhieukham.KetluanNgaytaikham = txtTQ_ngayhen.Value;
            return objPhieukham;
        } 

        private void frm_phieukham_chuyenkhoasan_Load(object sender, EventArgs e)
        {
            try
            {
                InitDungchung();
                LoadThongtin();
                _hasLoadForm = true;
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            ActionResult acctionResult = ActionResult.Error;
            string eMessage = "";
            try
            {
                switch (uiTab1.SelectedTab.Name)
                {
                    case "tabkhamthai":
                        acctionResult = new KCB_THAMKHAM().CapNhapPhieukhamThai(TaomoiKcbPhieukhamThai(),
                            TaomoiKcbPhieukhamThaiChitiet(), ref eMessage);
                        if (acctionResult == ActionResult.Success)
                        {
                            LoadThongtinPhieukhamThai(); 
                            Utility.SetMsg(lblMsg,"Cập nhập thông tin thành công Phiếu khám thai!",false);
                        }
                        else
                        {
                            Utility.ShowMsg("Lỗi lưu phiếu: " + eMessage);
                        }
                        break;
                    case "tabkhamphukhoa":
                        acctionResult = new KCB_THAMKHAM().CapNhapPhieukhamPhukhoa(TaomoiKcbPhieukhamPhuKhoa(), ref eMessage);
                        if (acctionResult == ActionResult.Success)
                        {
                            LoadThongtinPhieukhamPhuKhoa();
                            Utility.SetMsg(lblMsg, "Cập nhập thông tin thành công Phiếu khám phụ khoa!", false);
                        }
                        else
                        {
                            Utility.ShowMsg("Lỗi lưu phiếu: " + eMessage);
                        }
                        break;
                    case "tabkhamtongquat":
                        acctionResult = new KCB_THAMKHAM().CapNhapPhieukhamTongQuat(TaomoiKcbPhieukhamTongQuat(), ref eMessage);
                        if (acctionResult == ActionResult.Success)
                        {
                            LoadThongtinPhieukhamTongQuat();
                            Utility.SetMsg(lblMsg, "Cập nhập thông tin thành công Phiếu khám tổng quát!", false);
                        }
                        else
                        {
                            Utility.ShowMsg("Lỗi lưu phiếu: " + eMessage);
                        }
                        break;
                }
              
 
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void cmdSearchBenhChinh_Click(object sender, EventArgs e)
        {
            DataRow drphieukhamthaichitiet = dtPhieukhamThaiChitiet.NewRow();
            drphieukhamthaichitiet["id_phieukham_chitiet"] = -1;
            drphieukhamthaichitiet["id_phieukham"] = txtidphieukham.Text;
            drphieukhamthaichitiet["ma_luotkham"] = ObjLuotkham.MaLuotkham;
            drphieukhamthaichitiet["id_benhnhan"] = ObjLuotkham.IdBenhnhan;
            drphieukhamthaichitiet["nam_tiensu"] = txttiensusankhoa_nam.Text;
            drphieukhamthaichitiet["tien_su"] = txttiensusankhoa_tiensu.Text;
            drphieukhamthaichitiet["ly_do"] = txttiensusankhoa_lydo.Text;
            drphieukhamthaichitiet["can_nang"] = txttiensusankhoa_cannang.Text;
            drphieukhamthaichitiet["suckhoe_be"] = txttiensusankhoa_suckhoebe.Text;
            dtPhieukhamThaiChitiet.Rows.Add(drphieukhamthaichitiet);
            dtPhieukhamThaiChitiet.AcceptChanges();
            txttiensusankhoa_nam.Text = "";
            txttiensusankhoa_tiensu.Text = "";
            txttiensusankhoa_lydo.Text = "";
            txttiensusankhoa_cannang.Text = "";
            txttiensusankhoa_suckhoebe.Text = "";
        }

        private void grdtiensusankhoa_ColumnButtonClick(object sender, ColumnActionEventArgs e)
        {
            if (e.Column.Key == "cmdXoa")
            {
                grdtiensusankhoa.CurrentRow.Delete();
            }
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void uiTab1_SelectedTabChanged(object sender, Janus.Windows.UI.Tab.TabEventArgs e)
        {
            if (_hasLoadForm) LoadThongtin();
        }

        private void txtCannang_Leave(object sender, EventArgs e)
        {
            if (Utility.DecimaltoDbnull(txtCannang.Text, 0) > 0 && Utility.DecimaltoDbnull(txtChieucao.Text, 0) > 0)
            {
                txtbmi.Text =
                    Utility.sDbnull((Utility.DecimaltoDbnull(txtCannang.Text, 0) / ((Utility.DecimaltoDbnull(txtChieucao.Text, 0) / 100) *
                                   (Utility.DecimaltoDbnull(txtChieucao.Text, 0) / 100))).ToString("F")).Substring(0, 5);
            }
        }

        private void txtChieucao_Leave(object sender, EventArgs e)
        {
            if (Utility.DecimaltoDbnull(txtCannang.Text, 0) > 0 && Utility.DecimaltoDbnull(txtChieucao.Text, 0) > 0)
            {
                txtbmi.Text =
                    Utility.sDbnull((Utility.DecimaltoDbnull(txtCannang.Text, 0) / ((Utility.DecimaltoDbnull(txtChieucao.Text, 0) / 100) *
                                   (Utility.DecimaltoDbnull(txtChieucao.Text, 0) / 100))).ToString("F")).Substring(0, 5);
            }
        }

        private void txtPK_khamcannang_Leave(object sender, EventArgs e)
        {
            if (Utility.DecimaltoDbnull(txtPK_khamcannang.Text, 0) > 0 && Utility.DecimaltoDbnull(txtPK_khamchieucao.Text, 0) > 0)
            {
                txtPK_khambmi.Text =
                    Utility.sDbnull((Utility.DecimaltoDbnull(txtPK_khamcannang.Text, 0) / ((Utility.DecimaltoDbnull(txtPK_khamchieucao.Text, 0) / 100) *
                                   (Utility.DecimaltoDbnull(txtPK_khamchieucao.Text, 0) / 100))).ToString("F")).Substring(0, 5);
            }
        }

        private void txtPK_khamchieucao_Leave(object sender, EventArgs e)
        {
            if (Utility.DecimaltoDbnull(txtPK_khamcannang.Text, 0) > 0 && Utility.DecimaltoDbnull(txtPK_khamchieucao.Text, 0) > 0)
            {
                txtPK_khambmi.Text =
                    Utility.sDbnull((Utility.DecimaltoDbnull(txtPK_khamcannang.Text, 0) / ((Utility.DecimaltoDbnull(txtPK_khamchieucao.Text, 0) / 100) *
                                   (Utility.DecimaltoDbnull(txtPK_khamchieucao.Text, 0) / 100))).ToString("F")).Substring(0, 5);
            }
        }

        private void txtTQ_chieucao_Leave(object sender, EventArgs e)
        {
            if (Utility.DecimaltoDbnull(txtPK_khamcannang.Text, 0) > 0 && Utility.DecimaltoDbnull(txtTQ_chieucao.Text, 0) > 0)
            {
                txtTQ_bmi.Text =
                    Utility.sDbnull((Utility.DecimaltoDbnull(txtPK_khamcannang.Text, 0) / ((Utility.DecimaltoDbnull(txtTQ_chieucao.Text, 0) / 100) *
                                   (Utility.DecimaltoDbnull(txtTQ_chieucao.Text, 0) / 100))).ToString("N")).Substring(0, 5);
            }
        }

        private void txtTQ_cannang_Leave(object sender, EventArgs e)
        {
            if (Utility.DecimaltoDbnull(txtTQ_cannang.Text, 0) > 0 && Utility.DecimaltoDbnull(txtTQ_chieucao.Text, 0) > 0)
            {
                txtTQ_bmi.Text =
                    Utility.sDbnull((Utility.DecimaltoDbnull(txtTQ_cannang.Text, 0) / ((Utility.DecimaltoDbnull(txtTQ_chieucao.Text, 0) / 100) *
                                   (Utility.DecimaltoDbnull(txtTQ_chieucao.Text, 0) / 100))).ToString("N")).Substring(0, 5);
            }
        }
        private void InphieukhamTongQuat()
        {
            DataSet dsPhieu =
                SPs.KcbLaythongtinPhieukhamTongquat(Utility.Int32Dbnull(ObjLuotkham.IdBenhnhan), ObjLuotkham.MaLuotkham,
                    Utility.Int32Dbnull(txtidphieukham.Text)).GetDataSet();
            DataTable dtPhieukham = dsPhieu.Tables[0];
            Utility.UpdateLogotoDatatable(ref dtPhieukham);
            string tieude = "",
                reportname = "";
            string reportcode = "kcb_phieukham_tongquat";
            ReportDocument crpt = Utility.GetReport("kcb_phieukham_tongquat", ref tieude,
                ref reportname);
            THU_VIEN_CHUNG.CreateXML(dsPhieu, "kcb_phieukham_tongquat.xml");
            if (dtPhieukham.Rows.Count > 0)
            {
                if (crpt == null) return;
                var objForm = new frmPrintPreview("PHIẾU KHÁM TỔNG QUÁT", crpt, true, true);
                crpt.SetDataSource(dtPhieukham);
                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = reportcode;
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                Utility.SetParameterValue(crpt, "CurrentDate", globalVariables.SysDate);
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
                objForm.crptViewer.ReportSource = crpt;
                crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
                if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai,
                    PropertyLib._MayInProperties.PreviewInTomtatDieutriNgoaitru))
                {
                    objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0, 1);
                    objForm.ShowDialog();
                }
                else
                {
                    crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
                    int soluongin = 1;
                    string userPrintNumberFile = Application.StartupPath + @"\UserPrintNumber\" +
                                                 globalVariables.UserName + "_" + objForm.mv_sReportFileName +
                                                 ".txt";
                    soluongin = File.Exists(userPrintNumberFile)
                        ? Utility.Int32Dbnull(File.ReadAllText(userPrintNumberFile))
                        : 1;
                    crpt.PrintToPrinter(soluongin, false, 0, 0);
                }
                Utility.FreeMemory(crpt);
            }
            else
            {
                Utility.ShowMsg("Không có dữ liệu dể in");
            }
        }
        private void InphieukhamPhuKhoa()
        {
            DataSet dsPhieu =
                SPs.KcbLaythongtinPhieukhamPhukhoa(Utility.Int32Dbnull(ObjLuotkham.IdBenhnhan), ObjLuotkham.MaLuotkham,
                    Utility.Int32Dbnull(txtidphieukham.Text)).GetDataSet();
            DataTable dtPhieukham = dsPhieu.Tables[0];
            Utility.UpdateLogotoDatatable(ref dtPhieukham);
            string tieude = "",
                reportname = "";
            string reportcode = "kcb_phieukham_phukhoa";
            ReportDocument crpt = Utility.GetReport("kcb_phieukham_phukhoa", ref tieude,
                ref reportname);
            THU_VIEN_CHUNG.CreateXML(dsPhieu, "kcb_phieukham_phukhoa.xml");
            if (dtPhieukham.Rows.Count > 0)
            {
                if (crpt == null) return;
                var objForm = new frmPrintPreview("PHIẾU KHÁM PHỤ KHOA", crpt, true, true);
                crpt.SetDataSource(dtPhieukham);
                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = reportcode;
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone);
                Utility.SetParameterValue(crpt, "CurrentDate", globalVariables.SysDate);
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky",
                    Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
                objForm.crptViewer.ReportSource = crpt;
                crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
                if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai,
                    PropertyLib._MayInProperties.PreviewInTomtatDieutriNgoaitru))
                {
                    objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0, 1);
                    objForm.ShowDialog();
                }
                else
                {
                    crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
                    int soluongin = 1;
                    string userPrintNumberFile = Application.StartupPath + @"\UserPrintNumber\" +
                                                 globalVariables.UserName + "_" + objForm.mv_sReportFileName +
                                                 ".txt";
                    soluongin = File.Exists(userPrintNumberFile)
                        ? Utility.Int32Dbnull(File.ReadAllText(userPrintNumberFile))
                        : 1;
                    crpt.PrintToPrinter(soluongin, false, 0, 0);
                }
                Utility.FreeMemory(crpt);
            }
            else
            {
                Utility.ShowMsg("Không có dữ liệu để in");
            }
        }
        private void InphieukhamThai()
        {
            DataSet dsPhieu =
                SPs.KcbLaythongtinPhieukhamThai(Utility.Int32Dbnull(ObjLuotkham.IdBenhnhan), ObjLuotkham.MaLuotkham,
                    Utility.Int32Dbnull(txtidphieukham.Text)).GetDataSet();
            DataTable dtPhieukham = dsPhieu.Tables[0];
            DataTable dtPhieukhamchitiet = dsPhieu.Tables[1];
            Utility.UpdateLogotoDatatable(ref dtPhieukham);
            string tieude = "",
                reportname = "";
           string  reportcode = "kcb_phieukham_thai";
            ReportDocument crpt = Utility.GetReport("kcb_phieukham_thai", ref tieude,
                ref reportname);
            THU_VIEN_CHUNG.CreateXML(dsPhieu, "kcb_phieukham_thai.xml");
            if (dtPhieukham.Rows.Count > 0)
            {
                if (crpt == null) return ;
                var objForm = new frmPrintPreview("PHIẾU KHÁM THAI", crpt, true, true);
                crpt.SetDataSource(dtPhieukham);
                //crpt.Subreports[0].SetDataSource(dtPhieukhamchitiet);
                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = reportcode;
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt, "Phone", globalVariables.Branch_Phone); 
                Utility.SetParameterValue(crpt, "CurrentDate", Utility.FormatDateTimeWithThanhPho(globalVariables.SysDate));
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky",
                    Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
                objForm.crptViewer.ReportSource = crpt;
                crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
                if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai,
                    PropertyLib._MayInProperties.PreviewInTomtatDieutriNgoaitru))
                {
                    objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0, 1);
                    objForm.ShowDialog();
                }
                else
                {
                    crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
                    int soluongin = 1;
                    string userPrintNumberFile = Application.StartupPath + @"\UserPrintNumber\" +
                                                 globalVariables.UserName + "_" + objForm.mv_sReportFileName +
                                                 ".txt";
                    soluongin = File.Exists(userPrintNumberFile)
                        ? Utility.Int32Dbnull(File.ReadAllText(userPrintNumberFile))
                        : 1;
                    crpt.PrintToPrinter(soluongin, false, 0, 0);
                }
                Utility.FreeMemory(crpt);
            }
            else
            {
                Utility.ShowMsg("Không có dữ liệu để in");
            }
        }
        private void cmdInPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                switch (uiTab1.SelectedTab.Name)
                {
                    case "tabkhamthai":
                        InphieukhamThai();
                        break;
                    case "tabkhamphukhoa":
                        InphieukhamPhuKhoa();
                        break;
                    case "tabkhamtongquat": 
                        InphieukhamTongQuat();
                        break;
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
        }

        private void txtPK_khamchieucao_TextChanged(object sender, EventArgs e)
        {

        }

        private void frm_phieukham_chuyenkhoasan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ProcessTabKey(true);
            }
        }

        private void label50_Click(object sender, EventArgs e)
        {

        }

        private void txtbmi_Click(object sender, EventArgs e)
        {

        }

        private void chkkhongnho_CheckedChanged(object sender, EventArgs e)
        {
            if (_hasLoadForm)
            {
                if (chkkhongnho.Checked)
                {
                    dtpNgaykinhcuoi.IsNullDate = true;
                    dtpngaydusinh.IsNullDate = true;
                }
                else
                {
                    dtpNgaykinhcuoi.IsNullDate = false;
                    dtpngaydusinh.IsNullDate = false;
                    dtpNgaykinhcuoi.Value = globalVariables.SysDate;

                }
            }
           
        }

        private void dtpNgaykinhcuoi_ValueChanged(object sender, EventArgs e)
        {
            if (_hasLoadForm)
            {
                if(!chkkhongnho.Checked)
                dtpngaydusinh.Value = dtpNgaykinhcuoi.Value.AddMonths(9).AddDays(7);
            }
        }

    }
}
