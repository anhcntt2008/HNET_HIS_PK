using System;
using System.Data;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.UI.Forms.Dungchung
{
    public partial class frmCapNhat_DieuTri_HIV : Form
    {
        int _patientID = -1;
        string _patientCode = "";
        int _idKSK = -1;
        int _regID = -1;
        int _examID = -1;
        KcbDanhsachBenhnhan objPatientInfo;
        KcbLuotkham objPatientExam;

        public delegate void timkiem();
        public timkiem MyGetData;
        public DataTable dtListBaoTu;

        #region Form events
        public frmCapNhat_DieuTri_HIV()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
        }
        public frmCapNhat_DieuTri_HIV(string patientCode)
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            _patientCode = patientCode;
        }
        private void frmCapNhat_DieuTri_HIV_Load(object sender, EventArgs e)
        {
            try
            {
                ucPatientInfo._MaLuotkham = _patientCode;
                ucPatientInfo.fillData = receivePatientInfo;
                ucPatientInfo.Init();

                fillData2Control();
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
        }
        private void frmCapNhat_DieuTri_HIV_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) ProcessTabKey(true);
        }

        void receivePatientInfo()
        {
            _patientID = ucPatientInfo._IdBenhnhan;
            _patientCode = ucPatientInfo._MaLuotkham;
            objPatientInfo = ucPatientInfo.objPatientInfo;
            objPatientExam = ucPatientInfo.objPatientExam;

            fillData2Control();
        }

        void fillData2Control()
        {
            ucHIV_AIDS1._IdBenhan = _idKSK;
            ucHIV_AIDS1._patientID = _patientID;
            ucHIV_AIDS1._patientCode = _patientCode;
            ucHIV_AIDS1.objPatientInfo = objPatientInfo;
            ucHIV_AIDS1.objPatientExam = objPatientExam;
            ucHIV_AIDS1._reloadData = reloadData;
            ucHIV_AIDS1.Init();
        }
        void reloadData()
        {
            if (MyGetData != null)
            {
                MyGetData();
            }
        }
        #endregion
    }
}
