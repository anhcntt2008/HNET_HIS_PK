namespace VNS.HIS.UI.Forms.Dungchung
{
    partial class frmDanhSachKiemKe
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDanhSachKiemKe));
            this.label21 = new System.Windows.Forms.Label();
            this.rtbkiemke = new System.Windows.Forms.RichTextBox();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            this.cmdClear = new Janus.Windows.EditControls.UIButton();
            this.chkPortrait = new Janus.Windows.EditControls.UICheckBox();
            this.SuspendLayout();
            // 
            // label21
            // 
            this.label21.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(1, 19);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(525, 21);
            this.label21.TabIndex = 445;
            this.label21.Text = "Thành phần kiểm kê bao gồm:__________________________________";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rtbkiemke
            // 
            this.rtbkiemke.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbkiemke.Location = new System.Drawing.Point(12, 47);
            this.rtbkiemke.Name = "rtbkiemke";
            this.rtbkiemke.Size = new System.Drawing.Size(835, 268);
            this.rtbkiemke.TabIndex = 446;
            this.rtbkiemke.Text = "";
            // 
            // cmdSave
            // 
            this.cmdSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdSave.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSave.Image = ((System.Drawing.Image)(resources.GetObject("cmdSave.Image")));
            this.cmdSave.ImageSize = new System.Drawing.Size(24, 24);
            this.cmdSave.Location = new System.Drawing.Point(320, 328);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(109, 31);
            this.cmdSave.TabIndex = 447;
            this.cmdSave.Text = "Cập Nhật";
            this.cmdSave.ToolTipText = "Nhấn vào đây để lưu thông tin bệnh nhân";
            this.cmdSave.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // cmdClear
            // 
            this.cmdClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmdClear.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdClear.Image = ((System.Drawing.Image)(resources.GetObject("cmdClear.Image")));
            this.cmdClear.Location = new System.Drawing.Point(435, 327);
            this.cmdClear.Name = "cmdClear";
            this.cmdClear.Size = new System.Drawing.Size(109, 31);
            this.cmdClear.TabIndex = 448;
            this.cmdClear.TabStop = false;
            this.cmdClear.Text = "Xóa trắng";
            this.cmdClear.ToolTipText = "Nhấn vào đây để xóa phiếu khám";
            this.cmdClear.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdClear.Click += new System.EventHandler(this.cmdClear_Click);
            // 
            // chkPortrait
            // 
            this.chkPortrait.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkPortrait.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPortrait.ForeColor = System.Drawing.Color.Navy;
            this.chkPortrait.Location = new System.Drawing.Point(750, 334);
            this.chkPortrait.Name = "chkPortrait";
            this.chkPortrait.Size = new System.Drawing.Size(97, 23);
            this.chkPortrait.TabIndex = 449;
            this.chkPortrait.Text = "Portrait?";
            this.chkPortrait.ToolTipText = "Thông tin sẽ được lưu lại cho báo cáo trên";
            this.chkPortrait.CheckedChanged += new System.EventHandler(this.chkPortrait_CheckedChanged);
            // 
            // frmDanhSachKiemKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(859, 368);
            this.Controls.Add(this.chkPortrait);
            this.Controls.Add(this.cmdClear);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.rtbkiemke);
            this.Controls.Add(this.label21);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.Name = "frmDanhSachKiemKe";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thành phần kiểm kê kho";
            this.Load += new System.EventHandler(this.frmDanhSachKiemKe_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.RichTextBox rtbkiemke;
        private Janus.Windows.EditControls.UIButton cmdSave;
        private Janus.Windows.EditControls.UIButton cmdClear;
        public Janus.Windows.EditControls.UICheckBox chkPortrait;
    }
}