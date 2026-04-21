namespace VMS.Key
{
    partial class FrmKey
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmKey));
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem1 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem2 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem3 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem4 = new Janus.Windows.EditControls.UIComboBoxItem();
            Janus.Windows.EditControls.UIComboBoxItem uiComboBoxItem5 = new Janus.Windows.EditControls.UIComboBoxItem();
            this.cmdCapNhap = new Janus.Windows.EditControls.UIButton();
            this.txtKey = new Janus.Windows.GridEX.EditControls.EditBox();
            this.cmdGenerate = new Janus.Windows.EditControls.UIButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmdExit = new Janus.Windows.EditControls.UIButton();
            this.lblMessage = new System.Windows.Forms.Label();
            this.cboLicenseType = new Janus.Windows.EditControls.UIComboBox();
            this.SuspendLayout();
            // 
            // cmdCapNhap
            // 
            resources.ApplyResources(this.cmdCapNhap, "cmdCapNhap");
            this.cmdCapNhap.Name = "cmdCapNhap";
            this.cmdCapNhap.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdCapNhap.Click += new System.EventHandler(this.cmdCapNhap_Click);
            // 
            // txtKey
            // 
            resources.ApplyResources(this.txtKey, "txtKey");
            this.txtKey.ForeColor = System.Drawing.Color.DarkCyan;
            this.txtKey.Name = "txtKey";
            this.txtKey.ReadOnly = true;
            this.txtKey.TextAlignment = Janus.Windows.GridEX.TextAlignment.Center;
            this.txtKey.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
            // 
            // cmdGenerate
            // 
            resources.ApplyResources(this.cmdGenerate, "cmdGenerate");
            this.cmdGenerate.Name = "cmdGenerate";
            this.cmdGenerate.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdGenerate.Click += new System.EventHandler(this.cmdGenerate_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Name = "label2";
            // 
            // cmdExit
            // 
            this.cmdExit.ActiveFormatStyle.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            resources.ApplyResources(this.cmdExit, "cmdExit");
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // lblMessage
            // 
            resources.ApplyResources(this.lblMessage, "lblMessage");
            this.lblMessage.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblMessage.Name = "lblMessage";
            // 
            // cboLicenseType
            // 
            this.cboLicenseType.BorderStyle = Janus.Windows.UI.BorderStyle.Sunken;
            this.cboLicenseType.ImageHorizontalAlignment = Janus.Windows.EditControls.ImageHorizontalAlignment.Center;
            uiComboBoxItem1.FormatStyle.Alpha = 0;
            uiComboBoxItem1.IsSeparator = false;
            resources.ApplyResources(uiComboBoxItem1, "uiComboBoxItem1");
            uiComboBoxItem2.FormatStyle.Alpha = 0;
            uiComboBoxItem2.IsSeparator = false;
            resources.ApplyResources(uiComboBoxItem2, "uiComboBoxItem2");
            uiComboBoxItem3.FormatStyle.Alpha = 0;
            uiComboBoxItem3.IsSeparator = false;
            resources.ApplyResources(uiComboBoxItem3, "uiComboBoxItem3");
            uiComboBoxItem4.FormatStyle.Alpha = 0;
            uiComboBoxItem4.IsSeparator = false;
            resources.ApplyResources(uiComboBoxItem4, "uiComboBoxItem4");
            uiComboBoxItem5.FormatStyle.Alpha = 0;
            uiComboBoxItem5.IsSeparator = false;
            resources.ApplyResources(uiComboBoxItem5, "uiComboBoxItem5");
            this.cboLicenseType.Items.AddRange(new Janus.Windows.EditControls.UIComboBoxItem[] {
            uiComboBoxItem1,
            uiComboBoxItem2,
            uiComboBoxItem3,
            uiComboBoxItem4,
            uiComboBoxItem5});
            resources.ApplyResources(this.cboLicenseType, "cboLicenseType");
            this.cboLicenseType.Name = "cboLicenseType";
            this.cboLicenseType.TextAlignment = Janus.Windows.EditControls.TextAlignment.Center;
            // 
            // FrmKey
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ControlBox = false;
            this.Controls.Add(this.cboLicenseType);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmdGenerate);
            this.Controls.Add(this.txtKey);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdCapNhap);
            this.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmKey";
            this.ShowIcon = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Load += new System.EventHandler(this.FrmKey_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Janus.Windows.EditControls.UIButton cmdCapNhap;
        private Janus.Windows.GridEX.EditControls.EditBox txtKey;
        private Janus.Windows.EditControls.UIButton cmdGenerate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Janus.Windows.EditControls.UIButton cmdExit;
        private System.Windows.Forms.Label lblMessage;
        private Janus.Windows.EditControls.UIComboBox cboLicenseType;

    }
}

