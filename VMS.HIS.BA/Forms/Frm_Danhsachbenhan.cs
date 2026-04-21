using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.BA.Forms
{
    public partial class Frm_Danhsachbenhan : Form
    {
        public KcbDanhsachBenhnhan ObjDanhsachBenhnhan;
        public KcbLuotkham ObjLuotkham;
        public DataTable Dtbenhan = new DataTable();
        public bool bcancel = false;
        public Frm_Danhsachbenhan()
        {
            InitializeComponent();
            Utility.SetVisualStyle(this);
            if(ObjDanhsachBenhnhan != null)
            this.Name = string.Format("Danh sách bệnh án của bệnh nhân: {0}", ObjDanhsachBenhnhan.TenBenhnhan);
        }

        private void Frm_Danhsachbenhan_Load(object sender, EventArgs e)
        {
            if (ObjDanhsachBenhnhan != null)
            {
                DataTable dt = SPs.KcbDanhsachBenhan(ObjDanhsachBenhnhan.IdBenhnhan).GetDataSet().Tables[0];
                Utility.SetDataSourceForDataGridEx_Basic(grdList, dt, true,true,"","");
            }
        }

        private void grdList_ColumnButtonClick(object sender, Janus.Windows.GridEX.ColumnActionEventArgs e)
        {
            long id = Utility.Int64Dbnull(grdList.CurrentRow.Cells[KcbBenhAn.Columns.Id].Value);
            
            if (e.Column.Key == "Khoa" && Utility.Int16Dbnull(grdList.CurrentRow.Cells[KcbBenhAn.Columns.TrangThai].Value) == 1)
            {
                if (Utility.AcceptQuestion("Bạn có chắc chắn muốn mở khóa bệnh án không?", "Question", true))
                {
                    SPs.KcbBenhanKhoasudung(id, Utility.sDbnull(grdList.CurrentRow.Cells["LOAI_BA"].Value),0).Execute();
                    grdList.CurrentRow.BeginEdit();
                    grdList.CurrentRow.Cells["trang_thai"].Value = 0;
                    grdList.CurrentRow.EndEdit();
                    bcancel = true;
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Mở khóa bệnh án {0} của người bệnh {1} - {2}", Utility.sDbnull(grdList.CurrentRow.Cells["LOAI_BA"].Value),
                        ObjDanhsachBenhnhan.IdBenhnhan, ObjDanhsachBenhnhan.TenBenhnhan),action.Update, "UI");
                }
            }
            else if (e.Column.Key == "Khoa" &&
                     Utility.Int16Dbnull(grdList.CurrentRow.Cells[KcbBenhAn.Columns.TrangThai].Value) == 0)
            {
                if (Utility.AcceptQuestion("Bạn có chắc chắn muốn khóa bệnh án không?", "Question", true))
                {
                    SPs.KcbBenhanKhoasudung(id, Utility.sDbnull(grdList.CurrentRow.Cells["LOAI_BA"].Value), 1).Execute();
                    grdList.CurrentRow.BeginEdit();
                    grdList.CurrentRow.Cells["trang_thai"].Value = 1;
                    grdList.CurrentRow.EndEdit();
                    bcancel = true;
                    THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("Khóa bệnh án {0} của người bệnh {1} - {2}", Utility.sDbnull(grdList.CurrentRow.Cells["LOAI_BA"].Value),
                      ObjDanhsachBenhnhan.IdBenhnhan, ObjDanhsachBenhnhan.TenBenhnhan), action.Update, "UI");
                }
            }

        }
    }
}
