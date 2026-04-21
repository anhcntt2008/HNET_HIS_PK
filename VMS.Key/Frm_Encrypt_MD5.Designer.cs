namespace VMS.Key_Demo
{
    partial class Frm_Encrypt_MD5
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
            this.cmdCapNhap = new Janus.Windows.EditControls.UIButton();
            this.txtKey = new Janus.Windows.GridEX.EditControls.EditBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtmd5 = new Janus.Windows.GridEX.EditControls.EditBox();
            this.SuspendLayout();
            // 
            // cmdCapNhap
            // 
            this.cmdCapNhap.Location = new System.Drawing.Point(267, 308);
            this.cmdCapNhap.Name = "cmdCapNhap";
            this.cmdCapNhap.Size = new System.Drawing.Size(110, 41);
            this.cmdCapNhap.TabIndex = 1;
            this.cmdCapNhap.Text = "Create";
            this.cmdCapNhap.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdCapNhap.Click += new System.EventHandler(this.cmdCapNhap_Click);
            // 
            // txtKey
            // 
            this.txtKey.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKey.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.txtKey.ForeColor = System.Drawing.Color.DarkCyan;
            this.txtKey.Location = new System.Drawing.Point(52, 75);
            this.txtKey.Multiline = true;
            this.txtKey.Name = "txtKey";
            this.txtKey.Size = new System.Drawing.Size(803, 50);
            this.txtKey.TabIndex = 3;
            this.txtKey.Text = "Data Source=.; Initial Catalog=VMS_QUEVO; User ID=sa;Password=Cntt@@;MultipleActi" +
    "veResultSets=True";
            this.txtKey.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(23, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Key:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(18, 131);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "MD5:";
            // 
            // txtmd5
            // 
            this.txtmd5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtmd5.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.txtmd5.ForeColor = System.Drawing.Color.DarkCyan;
            this.txtmd5.Location = new System.Drawing.Point(52, 131);
            this.txtmd5.Multiline = true;
            this.txtmd5.Name = "txtmd5";
            this.txtmd5.Size = new System.Drawing.Size(803, 154);
            this.txtmd5.TabIndex = 3;
            this.txtmd5.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // Frm_Encrypt_MD5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(891, 363);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtmd5);
            this.Controls.Add(this.txtKey);
            this.Controls.Add(this.cmdCapNhap);
            this.Controls.Add(this.label2);
            this.Name = "Frm_Encrypt_MD5";
            this.Text = "Encrypt or Decrypt MD5";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Janus.Windows.EditControls.UIButton cmdCapNhap;
        private Janus.Windows.GridEX.EditControls.EditBox txtKey;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Janus.Windows.GridEX.EditControls.EditBox txtmd5;
    }
}