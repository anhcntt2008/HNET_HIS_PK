namespace VMS.HIS.KSK.Forms
{
    partial class Frm_ThemMoi_solo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_ThemMoi_solo));
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.label1 = new System.Windows.Forms.Label();
            this.txtsoluong = new MaskedTextBox.MaskedTextBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.cmdNew = new Janus.Windows.EditControls.UIButton();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.txtTenlo = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtMalo = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtId = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtkhachhang = new VNS.HIS.UCs.AutoCompleteTextbox();
            this.label5 = new System.Windows.Forms.Label();
            this.chkThemMoiLienTuc = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip1
            // 
            this.statusStrip1.Location = new System.Drawing.Point(0, 288);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 16, 0);
            this.statusStrip1.Size = new System.Drawing.Size(589, 22);
            this.statusStrip1.TabIndex = 0;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.chkThemMoiLienTuc);
            this.splitContainer1.Panel2.Controls.Add(this.label5);
            this.splitContainer1.Panel2.Controls.Add(this.txtkhachhang);
            this.splitContainer1.Panel2.Controls.Add(this.txtsoluong);
            this.splitContainer1.Panel2.Controls.Add(this.lblMessage);
            this.splitContainer1.Panel2.Controls.Add(this.cmdNew);
            this.splitContainer1.Panel2.Controls.Add(this.cmdSave);
            this.splitContainer1.Panel2.Controls.Add(this.cmdExit);
            this.splitContainer1.Panel2.Controls.Add(this.txtTenlo);
            this.splitContainer1.Panel2.Controls.Add(this.txtMalo);
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Panel2.Controls.Add(this.label2);
            this.splitContainer1.Panel2.Controls.Add(this.txtId);
            this.splitContainer1.Panel2.Controls.Add(this.label12);
            this.splitContainer1.Panel2.Controls.Add(this.label4);
            this.splitContainer1.Size = new System.Drawing.Size(589, 288);
            this.splitContainer1.SplitterDistance = 35;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(589, 35);
            this.label1.TabIndex = 1;
            this.label1.Text = "THÔNG TIN SỐ LÔ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtsoluong
            // 
            this.txtsoluong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsoluong.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsoluong.Location = new System.Drawing.Point(105, 100);
            this.txtsoluong.Masked = MaskedTextBox.Mask.Decimal;
            this.txtsoluong.Name = "txtsoluong";
            this.txtsoluong.Size = new System.Drawing.Size(163, 21);
            this.txtsoluong.TabIndex = 8;
            this.txtsoluong.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblMessage
            // 
            this.lblMessage.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.ForeColor = System.Drawing.Color.MediumBlue;
            this.lblMessage.Location = new System.Drawing.Point(9, 159);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(582, 19);
            this.lblMessage.TabIndex = 61;
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmdNew
            // 
            this.cmdNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdNew.Image = ((System.Drawing.Image)(resources.GetObject("cmdNew.Image")));
            this.cmdNew.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdNew.Location = new System.Drawing.Point(97, 190);
            this.cmdNew.Name = "cmdNew";
            this.cmdNew.Size = new System.Drawing.Size(138, 35);
            this.cmdNew.TabIndex = 57;
            this.cmdNew.TabStop = false;
            this.cmdNew.Text = "Thêm mới";
            this.cmdNew.Click += new System.EventHandler(this.cmdNew_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSave.Image = ((System.Drawing.Image)(resources.GetObject("cmdSave.Image")));
            this.cmdSave.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdSave.Location = new System.Drawing.Point(242, 190);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(138, 35);
            this.cmdSave.TabIndex = 10;
            this.cmdSave.Text = "Ghi (Ctrl+S)";
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExit.Image = ((System.Drawing.Image)(resources.GetObject("cmdExit.Image")));
            this.cmdExit.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdExit.Location = new System.Drawing.Point(387, 190);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(138, 35);
            this.cmdExit.TabIndex = 11;
            this.cmdExit.TabStop = false;
            this.cmdExit.Text = "Thoát(Esc)";
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // txtTenlo
            // 
            this.txtTenlo.Location = new System.Drawing.Point(105, 44);
            this.txtTenlo.Name = "txtTenlo";
            this.txtTenlo.Size = new System.Drawing.Size(451, 22);
            this.txtTenlo.TabIndex = 0;
            // 
            // txtMalo
            // 
            this.txtMalo.Location = new System.Drawing.Point(362, 16);
            this.txtMalo.Name = "txtMalo";
            this.txtMalo.Size = new System.Drawing.Size(194, 22);
            this.txtMalo.TabIndex = 0;
            this.txtMalo.TabStop = false;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(269, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "Mã lô:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(9, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Id ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtId
            // 
            this.txtId.Enabled = false;
            this.txtId.Location = new System.Drawing.Point(105, 16);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(163, 22);
            this.txtId.TabIndex = 0;
            this.txtId.TabStop = false;
            // 
            // label12
            // 
            this.label12.Location = new System.Drawing.Point(9, 102);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(93, 19);
            this.label12.TabIndex = 64;
            this.label12.Text = "Số lượng:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(9, 46);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 19);
            this.label4.TabIndex = 3;
            this.label4.Text = "Tên lô:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtkhachhang
            // 
            this.txtkhachhang._backcolor = System.Drawing.SystemColors.Control;
            this.txtkhachhang._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtkhachhang._TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtkhachhang.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtkhachhang.AutoCompleteList")));
            this.txtkhachhang.CaseSensitive = false;
            this.txtkhachhang.CompareNoID = true;
            this.txtkhachhang.DefaultCode = "-1";
            this.txtkhachhang.DefaultID = "-1";
            this.txtkhachhang.Drug_ID = null;
            this.txtkhachhang.ExtraWidth = 0;
            this.txtkhachhang.FillValueAfterSelect = false;
            this.txtkhachhang.Location = new System.Drawing.Point(105, 72);
            this.txtkhachhang.MaxHeight = -1;
            this.txtkhachhang.MinTypedCharacters = 2;
            this.txtkhachhang.MyCode = "-1";
            this.txtkhachhang.MyID = "-1";
            this.txtkhachhang.MyText = "";
            this.txtkhachhang.Name = "txtkhachhang";
            this.txtkhachhang.RaiseEvent = false;
            this.txtkhachhang.RaiseEventEnter = false;
            this.txtkhachhang.RaiseEventEnterWhenEmpty = false;
            this.txtkhachhang.SelectedIndex = -1;
            this.txtkhachhang.Size = new System.Drawing.Size(451, 22);
            this.txtkhachhang.splitChar = '@';
            this.txtkhachhang.splitCharIDAndCode = '#';
            this.txtkhachhang.TabIndex = 66;
            this.txtkhachhang.TakeCode = false;
            this.txtkhachhang.txtMyCode = null;
            this.txtkhachhang.txtMyCode_Edit = null;
            this.txtkhachhang.txtMyID = null;
            this.txtkhachhang.txtMyID_Edit = null;
            this.txtkhachhang.txtMyName = null;
            this.txtkhachhang.txtMyName_Edit = null;
            this.txtkhachhang.txtNext = null;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(9, 75);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(93, 19);
            this.label5.TabIndex = 67;
            this.label5.Text = "Công ty:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkThemMoiLienTuc
            // 
            this.chkThemMoiLienTuc.AutoSize = true;
            this.chkThemMoiLienTuc.Checked = true;
            this.chkThemMoiLienTuc.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkThemMoiLienTuc.Location = new System.Drawing.Point(362, 103);
            this.chkThemMoiLienTuc.Name = "chkThemMoiLienTuc";
            this.chkThemMoiLienTuc.Size = new System.Drawing.Size(125, 18);
            this.chkThemMoiLienTuc.TabIndex = 68;
            this.chkThemMoiLienTuc.TabStop = false;
            this.chkThemMoiLienTuc.Text = "Thêm mới liên tục";
            this.chkThemMoiLienTuc.UseVisualStyleBackColor = true;
            // 
            // Frm_ThemMoi_solo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(589, 310);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.statusStrip1);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Frm_ThemMoi_solo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin số lô";
            this.Load += new System.EventHandler(this.Frm_ThemMoi_solo_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Frm_ThemMoi_solo_KeyDown);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private Janus.Windows.GridEX.EditControls.EditBox txtTenlo;
        private Janus.Windows.GridEX.EditControls.EditBox txtMalo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Janus.Windows.EditControls.UIButton cmdNew;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private Janus.Windows.EditControls.UIButton cmdExit;
        public Janus.Windows.GridEX.EditControls.EditBox txtId;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label12;
        private MaskedTextBox.MaskedTextBox txtsoluong;
        private VNS.HIS.UCs.AutoCompleteTextbox txtkhachhang;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chkThemMoiLienTuc;
    }
}