using VNS.HIS.UCs;

namespace VNS.HIS.UI.DANHMUC
{
    partial class frm_themmoi_thiebiyte
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_themmoi_thiebiyte));
            this.grpControl = new System.Windows.Forms.GroupBox();
            this.txtnuocsanxuat = new VNS.HIS.UCs.AutoCompleteTextbox_Danhmucchung();
            this.txttenthietbi = new System.Windows.Forms.RichTextBox();
            this.dthieuluchopdongden = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.dthieuluchopdongtu = new Janus.Windows.CalendarCombo.CalendarCombo();
            this.txtnamsd = new System.Windows.Forms.TextBox();
            this.txtsoluuhanh = new System.Windows.Forms.TextBox();
            this.txtmamay = new System.Windows.Forms.TextBox();
            this.txtcongtysx = new System.Windows.Forms.TextBox();
            this.txtnamsx = new System.Windows.Forms.TextBox();
            this.txtkyhieu = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.tx = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtstt = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblServiceDetail = new System.Windows.Forms.Label();
            this.btnNew = new Janus.Windows.EditControls.UIButton();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.cmdClear = new System.Windows.Forms.LinkLabel();
            this.grpControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtstt)).BeginInit();
            this.SuspendLayout();
            // 
            // grpControl
            // 
            this.grpControl.Controls.Add(this.txtnuocsanxuat);
            this.grpControl.Controls.Add(this.txttenthietbi);
            this.grpControl.Controls.Add(this.dthieuluchopdongden);
            this.grpControl.Controls.Add(this.dthieuluchopdongtu);
            this.grpControl.Controls.Add(this.txtnamsd);
            this.grpControl.Controls.Add(this.txtsoluuhanh);
            this.grpControl.Controls.Add(this.txtmamay);
            this.grpControl.Controls.Add(this.txtcongtysx);
            this.grpControl.Controls.Add(this.txtnamsx);
            this.grpControl.Controls.Add(this.txtkyhieu);
            this.grpControl.Controls.Add(this.label27);
            this.grpControl.Controls.Add(this.label21);
            this.grpControl.Controls.Add(this.label20);
            this.grpControl.Controls.Add(this.tx);
            this.grpControl.Controls.Add(this.lblMessage);
            this.grpControl.Controls.Add(this.label17);
            this.grpControl.Controls.Add(this.label8);
            this.grpControl.Controls.Add(this.label6);
            this.grpControl.Controls.Add(this.label4);
            this.grpControl.Controls.Add(this.label7);
            this.grpControl.Controls.Add(this.txtID);
            this.grpControl.Controls.Add(this.label14);
            this.grpControl.Controls.Add(this.txtstt);
            this.grpControl.Controls.Add(this.label9);
            this.grpControl.Controls.Add(this.label2);
            this.grpControl.Controls.Add(this.lblServiceDetail);
            this.grpControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpControl.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpControl.Location = new System.Drawing.Point(0, 0);
            this.grpControl.Name = "grpControl";
            this.grpControl.Size = new System.Drawing.Size(865, 332);
            this.grpControl.TabIndex = 1;
            this.grpControl.TabStop = false;
            this.grpControl.Text = "Thông tin chi tiết";
            // 
            // txtnuocsanxuat
            // 
            this.txtnuocsanxuat._backcolor = System.Drawing.SystemColors.Control;
            this.txtnuocsanxuat._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnuocsanxuat._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtnuocsanxuat.AddValues = true;
            this.txtnuocsanxuat.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtnuocsanxuat.AutoCompleteList")));
            this.txtnuocsanxuat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnuocsanxuat.CaseSensitive = false;
            this.txtnuocsanxuat.CompareNoID = true;
            this.txtnuocsanxuat.DefaultCode = "-1";
            this.txtnuocsanxuat.DefaultID = "-1";
            this.txtnuocsanxuat.Drug_ID = null;
            this.txtnuocsanxuat.ExtraWidth = 100;
            this.txtnuocsanxuat.FillValueAfterSelect = false;
            this.txtnuocsanxuat.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnuocsanxuat.LOAI_DANHMUC = "NUOCSX";
            this.txtnuocsanxuat.Location = new System.Drawing.Point(167, 194);
            this.txtnuocsanxuat.MaxHeight = -1;
            this.txtnuocsanxuat.MinTypedCharacters = 2;
            this.txtnuocsanxuat.MyCode = "-1";
            this.txtnuocsanxuat.MyID = "-1";
            this.txtnuocsanxuat.Name = "txtnuocsanxuat";
            this.txtnuocsanxuat.RaiseEvent = false;
            this.txtnuocsanxuat.RaiseEventEnter = false;
            this.txtnuocsanxuat.RaiseEventEnterWhenEmpty = false;
            this.txtnuocsanxuat.SelectedIndex = -1;
            this.txtnuocsanxuat.Size = new System.Drawing.Size(198, 21);
            this.txtnuocsanxuat.splitChar = '@';
            this.txtnuocsanxuat.splitCharIDAndCode = '#';
            this.txtnuocsanxuat.TabIndex = 134;
            this.txtnuocsanxuat.TakeCode = false;
            this.txtnuocsanxuat.txtMyCode = null;
            this.txtnuocsanxuat.txtMyCode_Edit = null;
            this.txtnuocsanxuat.txtMyID = null;
            this.txtnuocsanxuat.txtMyID_Edit = null;
            this.txtnuocsanxuat.txtMyName = null;
            this.txtnuocsanxuat.txtMyName_Edit = null;
            this.txtnuocsanxuat.txtNext = null;
            // 
            // txttenthietbi
            // 
            this.txttenthietbi.Location = new System.Drawing.Point(167, 88);
            this.txttenthietbi.Name = "txttenthietbi";
            this.txttenthietbi.Size = new System.Drawing.Size(662, 37);
            this.txttenthietbi.TabIndex = 133;
            this.txttenthietbi.Text = "";
            // 
            // dthieuluchopdongden
            // 
            this.dthieuluchopdongden.CustomFormat = "dd/MM/yyyy";
            this.dthieuluchopdongden.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dthieuluchopdongden.DropDownCalendar.Name = "";
            this.dthieuluchopdongden.Location = new System.Drawing.Point(639, 292);
            this.dthieuluchopdongden.Name = "dthieuluchopdongden";
            this.dthieuluchopdongden.ShowUpDown = true;
            this.dthieuluchopdongden.Size = new System.Drawing.Size(190, 21);
            this.dthieuluchopdongden.TabIndex = 132;
            // 
            // dthieuluchopdongtu
            // 
            this.dthieuluchopdongtu.CustomFormat = "dd/MM/yyyy";
            this.dthieuluchopdongtu.DateFormat = Janus.Windows.CalendarCombo.DateFormat.Custom;
            // 
            // 
            // 
            this.dthieuluchopdongtu.DropDownCalendar.Name = "";
            this.dthieuluchopdongtu.Location = new System.Drawing.Point(167, 292);
            this.dthieuluchopdongtu.Name = "dthieuluchopdongtu";
            this.dthieuluchopdongtu.ShowUpDown = true;
            this.dthieuluchopdongtu.Size = new System.Drawing.Size(198, 21);
            this.dthieuluchopdongtu.TabIndex = 131;
            // 
            // txtnamsd
            // 
            this.txtnamsd.BackColor = System.Drawing.Color.White;
            this.txtnamsd.Location = new System.Drawing.Point(708, 194);
            this.txtnamsd.Name = "txtnamsd";
            this.txtnamsd.Size = new System.Drawing.Size(121, 21);
            this.txtnamsd.TabIndex = 73;
            // 
            // txtsoluuhanh
            // 
            this.txtsoluuhanh.BackColor = System.Drawing.Color.White;
            this.txtsoluuhanh.Location = new System.Drawing.Point(167, 254);
            this.txtsoluuhanh.Name = "txtsoluuhanh";
            this.txtsoluuhanh.Size = new System.Drawing.Size(662, 21);
            this.txtsoluuhanh.TabIndex = 71;
            // 
            // txtmamay
            // 
            this.txtmamay.BackColor = System.Drawing.Color.White;
            this.txtmamay.Location = new System.Drawing.Point(167, 223);
            this.txtmamay.Name = "txtmamay";
            this.txtmamay.Size = new System.Drawing.Size(662, 21);
            this.txtmamay.TabIndex = 70;
            // 
            // txtcongtysx
            // 
            this.txtcongtysx.BackColor = System.Drawing.Color.White;
            this.txtcongtysx.Location = new System.Drawing.Point(167, 164);
            this.txtcongtysx.Name = "txtcongtysx";
            this.txtcongtysx.Size = new System.Drawing.Size(662, 21);
            this.txtcongtysx.TabIndex = 68;
            // 
            // txtnamsx
            // 
            this.txtnamsx.BackColor = System.Drawing.Color.White;
            this.txtnamsx.Location = new System.Drawing.Point(476, 194);
            this.txtnamsx.Name = "txtnamsx";
            this.txtnamsx.Size = new System.Drawing.Size(121, 21);
            this.txtnamsx.TabIndex = 68;
            // 
            // txtkyhieu
            // 
            this.txtkyhieu.BackColor = System.Drawing.Color.White;
            this.txtkyhieu.Location = new System.Drawing.Point(167, 133);
            this.txtkyhieu.Name = "txtkyhieu";
            this.txtkyhieu.Size = new System.Drawing.Size(662, 21);
            this.txtkyhieu.TabIndex = 67;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.ForeColor = System.Drawing.Color.Red;
            this.label27.Location = new System.Drawing.Point(836, 92);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(12, 15);
            this.label27.TabIndex = 42;
            this.label27.Text = "*";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(604, 197);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(83, 15);
            this.label21.TabIndex = 51;
            this.label21.Text = "Năm sử dụng";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(58, 202);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(87, 15);
            this.label20.TabIndex = 49;
            this.label20.Text = "Nước sản xuất";
            // 
            // tx
            // 
            this.tx.AutoSize = true;
            this.tx.Location = new System.Drawing.Point(103, 227);
            this.tx.Name = "tx";
            this.tx.Size = new System.Drawing.Size(49, 15);
            this.tx.TabIndex = 52;
            this.tx.Text = "Mã máy";
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblMessage.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.ForeColor = System.Drawing.Color.Red;
            this.lblMessage.Location = new System.Drawing.Point(376, 27);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(454, 27);
            this.lblMessage.TabIndex = 39;
            this.lblMessage.Text = "lblMessage";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblMessage.Visible = false;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(372, 197);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(83, 15);
            this.label17.TabIndex = 50;
            this.label17.Text = "Năm sản xuất";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(47, 167);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(97, 15);
            this.label8.TabIndex = 48;
            this.label8.Text = "Công ty sản xuất";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(479, 297);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(131, 15);
            this.label6.TabIndex = 56;
            this.label6.Text = "Hiệu lực hợp đồng đến";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 297);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(123, 15);
            this.label4.TabIndex = 55;
            this.label4.Text = "Hiệu lực hợp đồng từ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(73, 257);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 15);
            this.label7.TabIndex = 53;
            this.label7.Text = "Số lưu hành";
            // 
            // txtID
            // 
            this.txtID.Enabled = false;
            this.txtID.Location = new System.Drawing.Point(167, 28);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(198, 21);
            this.txtID.TabIndex = 0;
            this.txtID.TabStop = false;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(138, 36);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(19, 15);
            this.label14.TabIndex = 44;
            this.label14.Text = "ID";
            // 
            // txtstt
            // 
            this.txtstt.Location = new System.Drawing.Point(167, 57);
            this.txtstt.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtstt.Name = "txtstt";
            this.txtstt.Size = new System.Drawing.Size(198, 21);
            this.txtstt.TabIndex = 15;
            this.txtstt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(76, 61);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(72, 15);
            this.label9.TabIndex = 66;
            this.label9.Text = "STT hiển thị";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(82, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 46;
            this.label2.Text = "Tên thiết bị";
            // 
            // lblServiceDetail
            // 
            this.lblServiceDetail.AutoSize = true;
            this.lblServiceDetail.Location = new System.Drawing.Point(105, 137);
            this.lblServiceDetail.Name = "lblServiceDetail";
            this.lblServiceDetail.Size = new System.Drawing.Size(47, 15);
            this.lblServiceDetail.TabIndex = 47;
            this.lblServiceDetail.Text = "Ký hiệu";
            // 
            // btnNew
            // 
            this.btnNew.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnNew.Font = new System.Drawing.Font("Arial", 9F);
            this.btnNew.Image = ((System.Drawing.Image)(resources.GetObject("btnNew.Image")));
            this.btnNew.Location = new System.Drawing.Point(232, 343);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(188, 46);
            this.btnNew.TabIndex = 4;
            this.btnNew.Text = "Lưu lại (Ctrl+S)";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.cmdExit.Font = new System.Drawing.Font("Arial", 9F);
            this.cmdExit.Image = ((System.Drawing.Image)(resources.GetObject("cmdExit.Image")));
            this.cmdExit.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdExit.Location = new System.Drawing.Point(428, 343);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(175, 46);
            this.cmdExit.TabIndex = 6;
            this.cmdExit.Text = "Thoát(Esc)";
            // 
            // cmdClear
            // 
            this.cmdClear.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.cmdClear.AutoSize = true;
            this.cmdClear.Location = new System.Drawing.Point(95, 358);
            this.cmdClear.Name = "cmdClear";
            this.cmdClear.Size = new System.Drawing.Size(89, 15);
            this.cmdClear.TabIndex = 5;
            this.cmdClear.TabStop = true;
            this.cmdClear.Text = "&Thêm mới (F5)";
            // 
            // frm_themmoi_thiebiyte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(865, 403);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdClear);
            this.Controls.Add(this.grpControl);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.Name = "frm_themmoi_thiebiyte";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chi tiết thiết bị y tế";
            this.Load += new System.EventHandler(this.frm_themmoi_thiebiyte_Load);
            this.grpControl.ResumeLayout(false);
            this.grpControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtstt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpControl;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label tx;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        internal System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown txtstt;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblServiceDetail;
        private Janus.Windows.EditControls.UIButton btnNew;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private System.Windows.Forms.LinkLabel cmdClear;
        private System.Windows.Forms.TextBox txtnamsd;
        private System.Windows.Forms.TextBox txtsoluuhanh;
        private System.Windows.Forms.TextBox txtmamay;
        private System.Windows.Forms.TextBox txtcongtysx;
        private System.Windows.Forms.TextBox txtnamsx;
        private System.Windows.Forms.TextBox txtkyhieu;
        private Janus.Windows.CalendarCombo.CalendarCombo dthieuluchopdongden;
        private Janus.Windows.CalendarCombo.CalendarCombo dthieuluchopdongtu;
        private System.Windows.Forms.RichTextBox txttenthietbi;
        private AutoCompleteTextbox_Danhmucchung txtnuocsanxuat;
    }
}