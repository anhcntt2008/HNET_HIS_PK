using VNS.HIS.UI.Forms.Dungchung.UCs;

namespace VNS.HIS.UI.Forms.Dungchung
{
    partial class frmCapNhat_DieuTri_HIV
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
            this.ribbonStatusBar1 = new Janus.Windows.Ribbon.RibbonStatusBar();
            this.ucPatientInfo = new VNS.HIS.UI.Forms.Dungchung.UCs.ucPatientInfo();
            this.ucHIV_AIDS1 = new VNS.HIS.UI.Forms.Dungchung.UCs.ucHIV_AIDS();
            this.SuspendLayout();
            // 
            // ribbonStatusBar1
            // 
            this.ribbonStatusBar1.ImageSize = new System.Drawing.Size(16, 16);
            this.ribbonStatusBar1.Location = new System.Drawing.Point(0, 623);
            this.ribbonStatusBar1.Name = "ribbonStatusBar1";
            this.ribbonStatusBar1.Office2007CustomColor = System.Drawing.Color.Empty;
            this.ribbonStatusBar1.ShowToolTips = false;
            this.ribbonStatusBar1.Size = new System.Drawing.Size(1056, 23);
            // 
            // 
            // 
            this.ribbonStatusBar1.SuperTipComponent.AutoPopDelay = 2000;
            this.ribbonStatusBar1.SuperTipComponent.ImageList = null;
            this.ribbonStatusBar1.TabIndex = 2;
            this.ribbonStatusBar1.Text = "ribbonStatusBar1";
            this.ribbonStatusBar1.UseCompatibleTextRendering = false;
            // 
            // ucPatientInfo
            // 
            this.ucPatientInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ucPatientInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.ucPatientInfo.Location = new System.Drawing.Point(0, 0);
            this.ucPatientInfo.Name = "ucPatientInfo";
            this.ucPatientInfo.Size = new System.Drawing.Size(1056, 233);
            this.ucPatientInfo.TabIndex = 0;
            // 
            // ucHIV_AIDS1
            // 
            this.ucHIV_AIDS1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ucHIV_AIDS1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucHIV_AIDS1.Location = new System.Drawing.Point(0, 233);
            this.ucHIV_AIDS1.Name = "ucHIV_AIDS1";
            this.ucHIV_AIDS1.Size = new System.Drawing.Size(1056, 390);
            this.ucHIV_AIDS1.TabIndex = 3;
            // 
            // frmCapNhat_DieuTri_HIV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1056, 646);
            this.Controls.Add(this.ucHIV_AIDS1);
            this.Controls.Add(this.ucPatientInfo);
            this.Controls.Add(this.ribbonStatusBar1);
            this.Font = new System.Drawing.Font("Arial", 9F);
            this.Name = "frmCapNhat_DieuTri_HIV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cập nhật Chăm sóc và điều trị HIV/AIDS";
            this.Load += new System.EventHandler(this.frmCapNhat_DieuTri_HIV_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCapNhat_DieuTri_HIV_KeyDown);
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.Ribbon.RibbonStatusBar ribbonStatusBar1;
        private ucPatientInfo ucPatientInfo;
        private ucHIV_AIDS ucHIV_AIDS1;
    }
}