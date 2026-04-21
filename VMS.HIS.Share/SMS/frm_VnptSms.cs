using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Newtonsoft.Json;
using VMS.API.Binding.Class;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.Share
{
    public partial class frm_VnptSms : Form
    {
        private VMS.API.Binding.Class.SMSVnptBrandname _smsVnptBrandname = new SMSVnptBrandname();
        private   DataTable dt = new DataTable(); 
        DataTable dtSendSMS = new DataTable();
        List<string> lstString = new List<string>(); 
        
        public frm_VnptSms()
        {
            InitializeComponent(); 
            Utility.SetVisualStyle(this);
            dtFromDate.Value = dtToDate.Value = globalVariables.SysDate;
            txtNoidung.Init();
        }
        private void cmdSearch_Click(object sender, EventArgs e)
        {
            try
            {
                dt = SPs.SmsLaydanhsachKhachhang(dtFromDate.Value, dtToDate.Value, Utility.Int32Dbnull(cboloai.SelectedValue, -1)).GetDataSet().Tables[0];
                Utility.SetDataSourceForDataGridEx_Basic(grdList, dt, true, true, "", "");
            }
            catch (Exception exception)
            {
                Utility.ShowMsg(exception.Message);
            }
         
        }
        public delegate void AddLog(string logText, Color sActionColor);
        private const string _sNewline = "\r\n";
        public void LogText(string sLogText, Color sActionColor)
        {
            if (InvokeRequired)
            {
                Invoke(new AddLog(LogText), new object[] { sLogText, sActionColor });
            }
            else
            {
                AddAction(sLogText, sActionColor);
                //rtxtLogs.AppendText(sLogText);
                rtxtLogs.AppendText(_sNewline);
                //TextBoxTraceListener.SendMessage(_richTextBoxLog.Handle, TextBoxTraceListener.WM_VSCROLL, TextBoxTraceListener.SB_BOTTOM, 0);
            }
        }

        private void AddAction(string sLogText, Color color)
        {
            if (sLogText.Length > 0)
            {
                Color oldColor = rtxtLogs.SelectionColor;
                rtxtLogs.SelectionLength = 0;
                rtxtLogs.SelectionStart = rtxtLogs.Text.Length;
                rtxtLogs.SelectionColor = color;
                rtxtLogs.SelectionFont = new Font(rtxtLogs.SelectionFont, FontStyle.Bold);
                rtxtLogs.AppendText(sLogText);
                rtxtLogs.SelectionColor = oldColor;
            }
        }

        private void cmdsendSMS_Click(object sender, EventArgs e)
        {
            try
            {
                
                
                foreach (GridEXRow gridExRow in grdSendSMS.GetCheckedRows())
                {
                    string eMessage = "";
                    SMSContent objContent = new SMSContent();
                    RQST objRqst = new RQST();
                    List<PARAM> lstParams = new List<PARAM>();
                    string noidung = Utility.sDbnull(gridExRow.Cells["noi_dung"].Value);
                    string sms_templete = Utility.sDbnull(gridExRow.Cells["sms_templete"].Value);
                    string ma_luotkham = Utility.sDbnull(gridExRow.Cells["ma_luotkham"].Value); 
                    string dienthoai = Utility.sDbnull(gridExRow.Cells["dien_thoai"].Value);
                    string ten_khachhang = Utility.sDbnull(gridExRow.Cells["ten_benhnhan"].Value);
                    if (!string.IsNullOrEmpty(sms_templete))
                    {
                        int i = 1;
                        if (sms_templete.Contains("{ten_khachhang,100}"))
                        {
                            PARAM param = new PARAM();
                            param.NUM = i.ToString();
                            param.CONTENT = Utility.sDbnull(ten_khachhang);
                            lstParams.Add(param);
                            i++;
                        }
                        if (sms_templete.Contains("{A,20}"))
                        {
                            PARAM param = new PARAM();
                            param.NUM = i.ToString();
                            param.CONTENT = Utility.sDbnull(noidung);
                            lstParams.Add(param); 
                             i++;
                        }
                         if (sms_templete.Contains("{dien_thoai,20}"))
                        {
                            PARAM param = new PARAM();
                            param.NUM = i.ToString();
                            param.CONTENT = Utility.sDbnull(dienthoai);
                            lstParams.Add(param); 
                             i++;
                        }
                        if (dienthoai.StartsWith("0"))
                            dienthoai = "84" + dienthoai.Substring(1);
                        objRqst.REQID = ma_luotkham + dienthoai + globalVariables.SysDate.ToString("fff"); 

                        objRqst.TEMPLATEID = txtNoidung.MyCode.Trim();
                        objRqst.PARAMS = lstParams;
                        objRqst.SCHEDULETIME = ""; // globalVariables.SysDate.ToString("g");
                        objRqst.MOBILELIST = dienthoai;
                        objRqst.ISTELCOSUB = "0";
                        objRqst.DATACODING = "0";
                        objRqst.SALEORDERID = "";
                        objRqst.PACKAGEID = "";
                        objContent.RQST = objRqst; 
                        bool kt = _smsVnptBrandname.SendSms(objContent, ref eMessage);
                        if (kt)
                        { 
                            string jsonData =  JsonConvert.SerializeObject(objContent);
                            gridExRow.IsChecked = false;
                            THU_VIEN_CHUNG.Log(this.Name, globalVariables.UserName, string.Format("{0}. Gửi tin nhắn thành công: {1} - {2}. Nội dung tin nhắn: {3}",
                                ma_luotkham, DateTime.Now.ToString("HH:MM:ss"), eMessage, jsonData), action.Insert, "UI");
                            LogText(string.Format("{0}. Gửi tin nhắn thành công: {1} - {2}", ma_luotkham, DateTime.Now.ToString("HH:MM:ss"), eMessage), Color.DarkBlue);
                        }
                        else
                        {
                            LogText(string.Format("{0}. Gửi tin nhắn không thành công: {1} - {2}", ma_luotkham, DateTime.Now.ToString("HH:MM:ss"), eMessage), Color.Red);
                        }
                       
                    } 
                  
                }
               
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
         
        }

        private void cmdChapnhan_Click(object sender, EventArgs e)
        {
            try
            {
                if (!grdList.GetCheckedRows().Any())
                {
                    Utility.ShowMsg("Chưa chọn khách hàng để chấp nhận!","Cảnh báo", MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(txtNoidung.Text))
                {
                    Utility.ShowMsg("Chưa chọn mẫu nội dung tin nhắn!", "Cảnh báo", MessageBoxIcon.Warning);
                    return;
                }
                lstString = new List<string>();
                string aa = "";
                foreach (char c in txtNoidung.Text) 
                {
                    if (c.ToString() == "{")
                    {
                        aa = "";
                        aa = "{";
                    }
                    else if (c.ToString() == "}")
                    { 
                        aa = aa + "}"; 
                        lstString.Add(aa.Trim());
                    }
                    else
                    {
                         aa = aa +  c.ToString();
                    }
                }

                foreach (GridEXRow gridExRow in grdList.GetCheckedRows())
                {
                    DataRow dtRow = dtSendSMS.NewRow();
                    dtRow["ma_luotkham"] = Utility.sDbnull(gridExRow.Cells["ma_luotkham"].Value);
                    dtRow["ten_benhnhan"] = Utility.sDbnull(gridExRow.Cells["ten_benhnhan"].Value);
                    dtRow["dien_thoai"] = Utility.sDbnull(gridExRow.Cells["dien_thoai"].Value);
                    dtRow["noi_dung"] =  Utility.sDbnull(gridExRow.Cells["noi_dung"].Value);
                    dtRow["sms_templete"] = txtNoidung.Text;
                    dtSendSMS.Rows.Add(dtRow);
                }
                Utility.SetDataSourceForDataGridEx_Basic(grdSendSMS, dtSendSMS, true, true, "", "");
            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            
        }

        private void frm_VnptSms_Load(object sender, EventArgs e)
        {
            try
            {
                dtSendSMS = new DataTable();
                if (!dtSendSMS.Columns.Contains("ma_luotkham"))
                    dtSendSMS.Columns.Add("ma_luotkham", typeof(string));
                if (!dtSendSMS.Columns.Contains("ten_benhnhan"))
                    dtSendSMS.Columns.Add("ten_benhnhan", typeof(string));
                if (!dtSendSMS.Columns.Contains("dien_thoai"))
                    dtSendSMS.Columns.Add("dien_thoai", typeof(string));
                if (!dtSendSMS.Columns.Contains("noi_dung"))
                    dtSendSMS.Columns.Add("noi_dung", typeof(string));
                if (!dtSendSMS.Columns.Contains("sms_templete"))
                    dtSendSMS.Columns.Add("sms_templete", typeof(string));


            }
            catch (Exception ex)
            {
                Utility.ShowMsg(ex.Message);
            }
            
        }

        private void cmdXoabanghi_Click(object sender, EventArgs e)
        {
            foreach (GridEXRow gridExRow in grdSendSMS.GetCheckedRows())
            {
                gridExRow.Delete();
            }
         }
    }
}
