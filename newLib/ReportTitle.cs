using System;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VNS.HIS.DAL;
using SubSonic;

namespace VNS.Libs
{
    public partial class ReportTitle : UserControl
    {
        public ReportTitle()
        {
            InitializeComponent(); 
            txtTieuDe.LostFocus += new EventHandler(txtTieuDe_LostFocus);
            txtTieuDe.GotFocus += new EventHandler(txtTieuDe_GotFocus);
            txtTieuDe.KeyDown += new KeyEventHandler(txtTieuDe_KeyDown);
            cmdSave.Visible = cmdSave.Visible = globalVariables.IsAdmin || (globalVariablesPrivate.objNhanvien != null && Utility.Coquyen("quyen_suatieudebaocao"));
            cmdSave.Click += new EventHandler(cmdSave_Click);
        }
        
        public string Phimtat
        {
            get { return lblPhimtat.Text; }
            set { lblPhimtat.Text = value; }
        }
        public bool showHelp
        {
            get { return lblPhimtat.Visible; }
            set { lblPhimtat.Visible = false; }
        }
       
        public Image PicImg
        {
            get { return pnlImg.BackgroundImage; }
            set { pnlImg.BackgroundImage = value; }
        }
        public Color BackGroundColor
        {
            set
            {
                this.BackColor = value;
                lblPhimtat.BackColor = value;
                txtTieuDe.BackColor = value;
                pnlImg.BackColor = value;
            }
        }
        public Font TitleFont
        {
            get { return txtTieuDe.Font; }
            set { txtTieuDe.Font = value; }
        }
        public Font ShortcutFont
        {
            get { return lblPhimtat.Font; }
            set { lblPhimtat.Font = value; }
        }
        public ContentAlignment ShortcutAlignment
        {
            get { return lblPhimtat.TextAlign; }
            set
            {
                lblPhimtat.TextAlign = value;
            }
        }
        public Point ShortcutLocation
        {
            set { lblPhimtat.Location = value; }
        }

        public string MA_BAOCAO
        {
            get;
            set;
        }
        public bool ShowSaveCommand
        {
            set { cmdSave.Visible = value; }
        }
        public string TIEUDE
        {
            get { return Utility.DoTrim(txtTieuDe.Text); }
            set { txtTieuDe.Text = value; }
        }
        void txtTieuDe_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && cmdSave.Visible)
                CapnhatgiatriTieudebaocao(MA_BAOCAO, Utility.DoTrim(txtTieuDe.Text));
        }
        void cmdSave_Click(object sender, EventArgs e)
        {
            CapnhatgiatriTieudebaocao(MA_BAOCAO, Utility.DoTrim(txtTieuDe.Text));
        }
        void txtTieuDe_GotFocus(object sender, EventArgs e)
        {
            if (cmdSave.Visible) txtTieuDe.ReadOnly = false;
        }

        void txtTieuDe_LostFocus(object sender, EventArgs e)
        {
            if (cmdSave.Visible) txtTieuDe.ReadOnly = true;
        }
        public void Init(string MA_BAOCAO)
        {
            this.MA_BAOCAO = MA_BAOCAO;
            txtTieuDe.Text = LaygiatriTieudebaocao(MA_BAOCAO, txtTieuDe.Text, false);
        }
        public void Init()
        {
            txtTieuDe.Text = LaygiatriTieudebaocao(MA_BAOCAO, txtTieuDe.Text, false);
        }
          void CapnhatgiatriTieudebaocao(string matieude, string value)
        {
            try
            {
                if (Utility.DoTrim(matieude) == "") return;
                DataRow[] arrDr = globalVariables.gv_dtSysTieude.Select(SysTieude.MaTieudeColumn.ColumnName + " ='" + matieude + "'");
                if (arrDr.Any())
                {
                    arrDr[0][SysTieude.NoiDungColumn.ColumnName] = value;
                    globalVariables.gv_dtSysTieude.AcceptChanges();
                    new Update(SysReport.Schema).Set(SysReport.TieuDeColumn).EqualTo(value).Where(SysReport.MaBaocaoColumn).IsEqualTo(matieude).Execute();
                }
                else
                {
                    SysReport newItem = new SysReport();
                    newItem.MaBaocao = matieude;
                    newItem.TieuDe = value;
                    newItem.Save();

                    DataRow newrow = globalVariables.gv_dtSysTieude.NewRow();
                    newrow[SysTieude.MaTieudeColumn.ColumnName] = matieude;
                    newrow[SysTieude.NoiDungColumn.ColumnName] = value;
                    globalVariables.gv_dtSysTieude.Rows.Add(newrow);
                    globalVariables.gv_dtSysTieude.AcceptChanges();
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi khi cập nhật giá trị tiêu đề báo cáo:\n" + ex.Message);
            }
        }
        string LaygiatriTieudebaocao(string matieude, string defaultval, bool fromDb)
        {
            try
            {
                string reval = defaultval;
                if (fromDb)
                {
                    SqlQuery sqlQuery =
                        new Select().From(SysReport.Schema).Where(SysReport.Columns.MaBaocao).IsEqualTo(
                            matieude);
                    var objSystemParameter = sqlQuery.ExecuteSingle<SysReport>();
                    if (objSystemParameter != null) reval = objSystemParameter.TieuDe;
                }
                else
                {
                    DataRow[] arrDr = globalVariables.gv_dtSysTieude.Select(SysTieude.MaTieudeColumn.ColumnName + " ='" + matieude + "'");
                    if (arrDr.Length > 0) reval = Utility.sDbnull(arrDr[0][SysTieude.NoiDungColumn.ColumnName]);
                }
                return reval;
            }
            catch
            {
                return defaultval;
            }
        }
    }
}
