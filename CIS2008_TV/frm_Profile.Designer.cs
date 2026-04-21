namespace CIS.CoreApp
{
    partial class frm_Profile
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Profile));
            this.uiGroupBox1 = new Janus.Windows.EditControls.UIGroupBox();
            this.picturesign = new System.Windows.Forms.PictureBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.cmdchonchuky = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.cmdxoachuky = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTEN_NHANVIEN = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtidnhanvien = new Janus.Windows.GridEX.EditControls.EditBox();
            this.txtMa_NHANVIEN = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).BeginInit();
            this.uiGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picturesign)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiGroupBox1
            // 
            this.uiGroupBox1.Controls.Add(this.picturesign);
            this.uiGroupBox1.Controls.Add(this.label5);
            this.uiGroupBox1.Controls.Add(this.txtTEN_NHANVIEN);
            this.uiGroupBox1.Controls.Add(this.txtidnhanvien);
            this.uiGroupBox1.Controls.Add(this.txtMa_NHANVIEN);
            this.uiGroupBox1.Controls.Add(this.label1);
            this.uiGroupBox1.Controls.Add(this.label3);
            this.uiGroupBox1.Controls.Add(this.label2);
            this.uiGroupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiGroupBox1.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox1.Name = "uiGroupBox1";
            this.uiGroupBox1.Size = new System.Drawing.Size(528, 299);
            this.uiGroupBox1.TabIndex = 0;
            // 
            // picturesign
            // 
            this.picturesign.BackColor = System.Drawing.Color.OldLace;
            this.picturesign.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picturesign.ContextMenuStrip = this.contextMenuStrip1;
            this.picturesign.Location = new System.Drawing.Point(115, 99);
            this.picturesign.Name = "picturesign";
            this.picturesign.Size = new System.Drawing.Size(297, 174);
            this.picturesign.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picturesign.TabIndex = 12;
            this.picturesign.TabStop = false;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.cmdchonchuky,
            this.toolStripMenuItem2,
            this.cmdxoachuky,
            this.toolStripMenuItem3});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(165, 66);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(161, 6);
            // 
            // cmdchonchuky
            // 
            this.cmdchonchuky.Image = ((System.Drawing.Image)(resources.GetObject("cmdchonchuky.Image")));
            this.cmdchonchuky.Name = "cmdchonchuky";
            this.cmdchonchuky.Size = new System.Drawing.Size(164, 22);
            this.cmdchonchuky.Text = "Chọn chữ ký";
            this.cmdchonchuky.Click += new System.EventHandler(this.cmdchonchuky_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(161, 6);
            // 
            // cmdxoachuky
            // 
            this.cmdxoachuky.Image = ((System.Drawing.Image)(resources.GetObject("cmdxoachuky.Image")));
            this.cmdxoachuky.Name = "cmdxoachuky";
            this.cmdxoachuky.Size = new System.Drawing.Size(164, 22);
            this.cmdxoachuky.Text = "Xóa chữ ký";
            this.cmdxoachuky.Click += new System.EventHandler(this.cmdxoachuky_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(161, 6);
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(111, 80);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(301, 22);
            this.label5.TabIndex = 13;
            this.label5.Text = "Ảnh chữ ký (chỉ nhận ảnh .jpg, .png) ";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtTEN_NHANVIEN
            // 
            this.txtTEN_NHANVIEN.Location = new System.Drawing.Point(115, 57);
            this.txtTEN_NHANVIEN.Name = "txtTEN_NHANVIEN";
            this.txtTEN_NHANVIEN.Size = new System.Drawing.Size(297, 21);
            this.txtTEN_NHANVIEN.TabIndex = 5;
            // 
            // txtidnhanvien
            // 
            this.txtidnhanvien.Location = new System.Drawing.Point(115, 26);
            this.txtidnhanvien.MaxLength = 10;
            this.txtidnhanvien.Name = "txtidnhanvien";
            this.txtidnhanvien.Size = new System.Drawing.Size(84, 21);
            this.txtidnhanvien.TabIndex = 4;
            this.txtidnhanvien.TabStop = false;
            // 
            // txtMa_NHANVIEN
            // 
            this.txtMa_NHANVIEN.Location = new System.Drawing.Point(293, 26);
            this.txtMa_NHANVIEN.MaxLength = 10;
            this.txtMa_NHANVIEN.Name = "txtMa_NHANVIEN";
            this.txtMa_NHANVIEN.Size = new System.Drawing.Size(119, 21);
            this.txtMa_NHANVIEN.TabIndex = 4;
            this.txtMa_NHANVIEN.TabStop = false;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(199, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 22);
            this.label1.TabIndex = 6;
            this.label1.Text = "Mã nhân viên";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(18, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 22);
            this.label3.TabIndex = 7;
            this.label3.Text = "Id nhân viên";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(18, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 22);
            this.label2.TabIndex = 7;
            this.label2.Text = "Tên nhân viên";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmdExit
            // 
            this.cmdExit.Font = new System.Drawing.Font("Arial", 9F);
            this.cmdExit.Image = ((System.Drawing.Image)(resources.GetObject("cmdExit.Image")));
            this.cmdExit.Location = new System.Drawing.Point(245, 310);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(112, 46);
            this.cmdExit.TabIndex = 10;
            this.cmdExit.Text = "&Thoát(Esc)";
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.Font = new System.Drawing.Font("Arial", 9F);
            this.cmdSave.Image = ((System.Drawing.Image)(resources.GetObject("cmdSave.Image")));
            this.cmdSave.Location = new System.Drawing.Point(126, 310);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(112, 46);
            this.cmdSave.TabIndex = 9;
            this.cmdSave.Text = "&Lưu lại";
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // frm_Profile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(528, 363);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.uiGroupBox1);
            this.Controls.Add(this.cmdSave);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Profile";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông tin tài khoản";
            this.Load += new System.EventHandler(this.frm_Profile_Load);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox1)).EndInit();
            this.uiGroupBox1.ResumeLayout(false);
            this.uiGroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picturesign)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.EditControls.UIGroupBox uiGroupBox1;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private System.Windows.Forms.Label label2;
        private Janus.Windows.GridEX.EditControls.EditBox txtTEN_NHANVIEN;
        private System.Windows.Forms.Label label1;
        internal Janus.Windows.GridEX.EditControls.EditBox txtMa_NHANVIEN;
        internal Janus.Windows.GridEX.EditControls.EditBox txtidnhanvien;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox picturesign;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem cmdchonchuky;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem cmdxoachuky;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
    }
}