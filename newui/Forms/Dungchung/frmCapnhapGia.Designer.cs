namespace VNS.HIS.UI.Forms.Dungchung
{
    partial class frmCapnhapGia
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCapnhapGia));
            this.txttendichvu = new System.Windows.Forms.TextBox();
            this.lblServiceDetail = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtidchitietdichvu = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtDongia = new MaskedTextBox.MaskedTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtphuthu = new MaskedTextBox.MaskedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtphuthumoi = new MaskedTextBox.MaskedTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtdongiamoi = new MaskedTextBox.MaskedTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmdsave = new Janus.Windows.EditControls.UIButton();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.SuspendLayout();
            // 
            // txttendichvu
            // 
            this.txttendichvu.BackColor = System.Drawing.Color.White;
            this.txttendichvu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttendichvu.Location = new System.Drawing.Point(104, 39);
            this.txttendichvu.Name = "txttendichvu";
            this.txttendichvu.Size = new System.Drawing.Size(416, 21);
            this.txttendichvu.TabIndex = 1649;
            // 
            // lblServiceDetail
            // 
            this.lblServiceDetail.ForeColor = System.Drawing.Color.Red;
            this.lblServiceDetail.Location = new System.Drawing.Point(24, 38);
            this.lblServiceDetail.Name = "lblServiceDetail";
            this.lblServiceDetail.Size = new System.Drawing.Size(78, 23);
            this.lblServiceDetail.TabIndex = 1650;
            this.lblServiceDetail.Text = "Tên dịch vụ:";
            this.lblServiceDetail.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(79, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(19, 15);
            this.label1.TabIndex = 1652;
            this.label1.Text = "ID";
            // 
            // txtidchitietdichvu
            // 
            this.txtidchitietdichvu.Enabled = false;
            this.txtidchitietdichvu.Location = new System.Drawing.Point(104, 12);
            this.txtidchitietdichvu.Name = "txtidchitietdichvu";
            this.txtidchitietdichvu.Size = new System.Drawing.Size(165, 21);
            this.txtidchitietdichvu.TabIndex = 1651;
            // 
            // txtDongia
            // 
            this.txtDongia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDongia.Font = new System.Drawing.Font("Arial", 12F);
            this.txtDongia.Location = new System.Drawing.Point(104, 64);
            this.txtDongia.Masked = MaskedTextBox.Mask.Decimal;
            this.txtDongia.Name = "txtDongia";
            this.txtDongia.ReadOnly = true;
            this.txtDongia.Size = new System.Drawing.Size(165, 26);
            this.txtDongia.TabIndex = 1653;
            this.txtDongia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(28, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 23);
            this.label3.TabIndex = 1654;
            this.label3.Text = "Giá dịch vụ:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtphuthu
            // 
            this.txtphuthu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtphuthu.Font = new System.Drawing.Font("Arial", 12F);
            this.txtphuthu.Location = new System.Drawing.Point(104, 93);
            this.txtphuthu.Masked = MaskedTextBox.Mask.Decimal;
            this.txtphuthu.Name = "txtphuthu";
            this.txtphuthu.ReadOnly = true;
            this.txtphuthu.Size = new System.Drawing.Size(165, 26);
            this.txtphuthu.TabIndex = 1655;
            this.txtphuthu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(12, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 23);
            this.label2.TabIndex = 1656;
            this.label2.Text = "Phụ thu:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(-1, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(488, 23);
            this.label4.TabIndex = 1657;
            this.label4.Text = "Thông tin giá mới _____________________________________________________";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtphuthumoi
            // 
            this.txtphuthumoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtphuthumoi.Font = new System.Drawing.Font("Arial", 12F);
            this.txtphuthumoi.Location = new System.Drawing.Point(103, 187);
            this.txtphuthumoi.Masked = MaskedTextBox.Mask.Decimal;
            this.txtphuthumoi.Name = "txtphuthumoi";
            this.txtphuthumoi.Size = new System.Drawing.Size(166, 26);
            this.txtphuthumoi.TabIndex = 1660;
            this.txtphuthumoi.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(9, 189);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 23);
            this.label5.TabIndex = 1661;
            this.label5.Text = "Phụ thu mới:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtdongiamoi
            // 
            this.txtdongiamoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdongiamoi.Font = new System.Drawing.Font("Arial", 12F);
            this.txtdongiamoi.Location = new System.Drawing.Point(103, 157);
            this.txtdongiamoi.Masked = MaskedTextBox.Mask.Decimal;
            this.txtdongiamoi.Name = "txtdongiamoi";
            this.txtdongiamoi.Size = new System.Drawing.Size(166, 26);
            this.txtdongiamoi.TabIndex = 1658;
            this.txtdongiamoi.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(16, 159);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 23);
            this.label6.TabIndex = 1659;
            this.label6.Text = "Giá mới:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmdsave
            // 
            this.cmdsave.Font = new System.Drawing.Font("Arial", 10F);
            this.cmdsave.Image = ((System.Drawing.Image)(resources.GetObject("cmdsave.Image")));
            this.cmdsave.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdsave.Location = new System.Drawing.Point(133, 231);
            this.cmdsave.Name = "cmdsave";
            this.cmdsave.Size = new System.Drawing.Size(136, 35);
            this.cmdsave.TabIndex = 1662;
            this.cmdsave.Text = "Ghi (Ctrl+S)";
            this.cmdsave.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            this.cmdsave.Click += new System.EventHandler(this.cmdsave_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.Font = new System.Drawing.Font("Arial", 10F);
            this.cmdExit.Image = ((System.Drawing.Image)(resources.GetObject("cmdExit.Image")));
            this.cmdExit.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdExit.Location = new System.Drawing.Point(275, 231);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(127, 35);
            this.cmdExit.TabIndex = 1663;
            this.cmdExit.Text = "Thoát(Esc)";
            this.cmdExit.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
            // 
            // frmCapnhapGia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(530, 295);
            this.Controls.Add(this.cmdsave);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.txtphuthumoi);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtdongiamoi);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtphuthu);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtDongia);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtidchitietdichvu);
            this.Controls.Add(this.txttendichvu);
            this.Controls.Add(this.lblServiceDetail);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.Name = "frmCapnhapGia";
            this.Text = "frmCapnhapGia";
            this.Load += new System.EventHandler(this.frmCapnhapGia_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblServiceDetail;
        private System.Windows.Forms.Label label1;
        public Janus.Windows.GridEX.EditControls.EditBox txtidchitietdichvu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private MaskedTextBox.MaskedTextBox txtphuthumoi;
        private System.Windows.Forms.Label label5;
        private MaskedTextBox.MaskedTextBox txtdongiamoi;
        private System.Windows.Forms.Label label6;
        private Janus.Windows.EditControls.UIButton cmdsave;
        private Janus.Windows.EditControls.UIButton cmdExit;
        public MaskedTextBox.MaskedTextBox txtDongia;
        public MaskedTextBox.MaskedTextBox txtphuthu;
        public System.Windows.Forms.TextBox txttendichvu;
    }
}