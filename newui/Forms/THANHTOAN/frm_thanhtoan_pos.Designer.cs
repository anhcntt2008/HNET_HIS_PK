namespace VNS.HIS.UI.Forms.THANHTOAN
{
    partial class frm_thanhtoan_pos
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
            this.cmdchapnhan = new Janus.Windows.EditControls.UIButton();
            this.cmdThoat = new Janus.Windows.EditControls.UIButton();
            this.txthovaten = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtnamsinh = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtgioitinh = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtdiachi = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtpos = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtBNPhaiTra = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.rtxketqua = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // cmdchapnhan
            // 
            this.cmdchapnhan.Location = new System.Drawing.Point(137, 171);
            this.cmdchapnhan.Name = "cmdchapnhan";
            this.cmdchapnhan.Size = new System.Drawing.Size(131, 39);
            this.cmdchapnhan.TabIndex = 1;
            this.cmdchapnhan.Text = "Chấp nhận";
            this.cmdchapnhan.Click += new System.EventHandler(this.cmdchapnhan_Click);
            // 
            // cmdThoat
            // 
            this.cmdThoat.Location = new System.Drawing.Point(274, 171);
            this.cmdThoat.Name = "cmdThoat";
            this.cmdThoat.Size = new System.Drawing.Size(131, 39);
            this.cmdThoat.TabIndex = 2;
            this.cmdThoat.Text = "Thoát";
            this.cmdThoat.Click += new System.EventHandler(this.cmdThoat_Click);
            // 
            // txthovaten
            // 
            this.txthovaten.Font = new System.Drawing.Font("Arial", 12F);
            this.txthovaten.Location = new System.Drawing.Point(117, 24);
            this.txthovaten.Name = "txthovaten";
            this.txthovaten.ReadOnly = true;
            this.txthovaten.Size = new System.Drawing.Size(212, 26);
            this.txthovaten.TabIndex = 2;
            this.txthovaten.TabStop = false;
            // 
            // txtnamsinh
            // 
            this.txtnamsinh.Font = new System.Drawing.Font("Arial", 12F);
            this.txtnamsinh.Location = new System.Drawing.Point(335, 24);
            this.txtnamsinh.Name = "txtnamsinh";
            this.txtnamsinh.ReadOnly = true;
            this.txtnamsinh.Size = new System.Drawing.Size(61, 26);
            this.txtnamsinh.TabIndex = 3;
            this.txtnamsinh.TabStop = false;
            // 
            // txtgioitinh
            // 
            this.txtgioitinh.Font = new System.Drawing.Font("Arial", 12F);
            this.txtgioitinh.Location = new System.Drawing.Point(402, 24);
            this.txtgioitinh.Name = "txtgioitinh";
            this.txtgioitinh.ReadOnly = true;
            this.txtgioitinh.Size = new System.Drawing.Size(61, 26);
            this.txtgioitinh.TabIndex = 4;
            this.txtgioitinh.TabStop = false;
            // 
            // txtdiachi
            // 
            this.txtdiachi.Font = new System.Drawing.Font("Arial", 12F);
            this.txtdiachi.Location = new System.Drawing.Point(117, 56);
            this.txtdiachi.Name = "txtdiachi";
            this.txtdiachi.ReadOnly = true;
            this.txtdiachi.Size = new System.Drawing.Size(346, 26);
            this.txtdiachi.TabIndex = 5;
            this.txtdiachi.TabStop = false;
            // 
            // txtpos
            // 
            this.txtpos.Font = new System.Drawing.Font("Arial", 12F);
            this.txtpos.Location = new System.Drawing.Point(117, 132);
            this.txtpos.Name = "txtpos";
            this.txtpos.ReadOnly = true;
            this.txtpos.Size = new System.Drawing.Size(346, 26);
            this.txtpos.TabIndex = 6;
            this.txtpos.TabStop = false;
            // 
            // txtBNPhaiTra
            // 
            this.txtBNPhaiTra.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBNPhaiTra.BackColor = System.Drawing.Color.Honeydew;
            this.txtBNPhaiTra.ButtonFont = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.txtBNPhaiTra.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.txtBNPhaiTra.Location = new System.Drawing.Point(117, 88);
            this.txtBNPhaiTra.Name = "txtBNPhaiTra";
            this.txtBNPhaiTra.Size = new System.Drawing.Size(212, 38);
            this.txtBNPhaiTra.TabIndex = 0;
            this.txtBNPhaiTra.TextAlignment = Janus.Windows.GridEX.TextAlignment.Far;
            this.txtBNPhaiTra.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            this.txtBNPhaiTra.TextChanged += new System.EventHandler(this.txtBNPhaiTra_TextChanged);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(12, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 19);
            this.label1.TabIndex = 349;
            this.label1.Text = "Họ và tên:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(12, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 19);
            this.label2.TabIndex = 350;
            this.label2.Text = "Địa chỉ:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(12, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 19);
            this.label3.TabIndex = 351;
            this.label3.Text = "Tổng tiền:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(12, 138);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 19);
            this.label4.TabIndex = 352;
            this.label4.Text = "POS:";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // rtxketqua
            // 
            this.rtxketqua.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.rtxketqua.Location = new System.Drawing.Point(0, 216);
            this.rtxketqua.Name = "rtxketqua";
            this.rtxketqua.Size = new System.Drawing.Size(533, 167);
            this.rtxketqua.TabIndex = 353;
            this.rtxketqua.Text = "";
            // 
            // frm_thanhtoan_pos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(533, 383);
            this.Controls.Add(this.rtxketqua);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtBNPhaiTra);
            this.Controls.Add(this.txtpos);
            this.Controls.Add(this.txtdiachi);
            this.Controls.Add(this.txtgioitinh);
            this.Controls.Add(this.txtnamsinh);
            this.Controls.Add(this.txthovaten);
            this.Controls.Add(this.cmdThoat);
            this.Controls.Add(this.cmdchapnhan);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_thanhtoan_pos";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thanh toán qua POS";
            this.Load += new System.EventHandler(this.frm_thanhtoan_pos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Janus.Windows.EditControls.UIButton cmdchapnhan;
        private Janus.Windows.EditControls.UIButton cmdThoat;
        private Janus.Windows.GridEX.EditControls.EditBox txthovaten;
        private Janus.Windows.GridEX.EditControls.EditBox txtnamsinh;
        private Janus.Windows.GridEX.EditControls.EditBox txtgioitinh;
        private Janus.Windows.GridEX.EditControls.EditBox txtdiachi;
        private Janus.Windows.GridEX.EditControls.EditBox txtpos;
        private Janus.Windows.GridEX.EditControls.EditBox txtBNPhaiTra;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RichTextBox rtxketqua;
    }
}