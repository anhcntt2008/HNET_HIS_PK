namespace VNS.UI.QMS
{
    partial class frm_ChoKham_GoiLai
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
            Janus.Windows.GridEX.GridEXLayout grdListGoiLaiSoKham_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_ChoKham_GoiLai));
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmdReset = new System.Windows.Forms.Button();
            this.grdListGoiLaiSoKham = new Janus.Windows.GridEX.GridEX();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdListGoiLaiSoKham)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cmdReset);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 493);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(552, 56);
            this.panel1.TabIndex = 4;
            // 
            // cmdReset
            // 
            this.cmdReset.Dock = System.Windows.Forms.DockStyle.Left;
            this.cmdReset.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.cmdReset.Location = new System.Drawing.Point(0, 0);
            this.cmdReset.Name = "cmdReset";
            this.cmdReset.Size = new System.Drawing.Size(552, 56);
            this.cmdReset.TabIndex = 3;
            this.cmdReset.Text = "Click để kích hoạt bệnh nhân trở về  \r\ntrạng thái khám bệnh";
            this.toolTip1.SetToolTip(this.cmdReset, "Kích hoạt bệnh nhân trở về trạng thái khám bệnh");
            this.cmdReset.UseVisualStyleBackColor = true;
            // 
            // grdListGoiLaiSoKham
            // 
            this.grdListGoiLaiSoKham.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            grdListGoiLaiSoKham_DesignTimeLayout.LayoutString = resources.GetString("grdListGoiLaiSoKham_DesignTimeLayout.LayoutString");
            this.grdListGoiLaiSoKham.DesignTimeLayout = grdListGoiLaiSoKham_DesignTimeLayout;
            this.grdListGoiLaiSoKham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdListGoiLaiSoKham.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grdListGoiLaiSoKham.GroupByBoxVisible = false;
            this.grdListGoiLaiSoKham.Location = new System.Drawing.Point(0, 0);
            this.grdListGoiLaiSoKham.Name = "grdListGoiLaiSoKham";
            this.grdListGoiLaiSoKham.RecordNavigator = true;
            this.grdListGoiLaiSoKham.Size = new System.Drawing.Size(552, 493);
            this.grdListGoiLaiSoKham.TabIndex = 5;
            this.grdListGoiLaiSoKham.UseGroupRowSelector = true;
            this.grdListGoiLaiSoKham.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            // 
            // toolTip1
            // 
            this.toolTip1.IsBalloon = true;
            this.toolTip1.ToolTipTitle = "Trợ giúp";
            // 
            // frm_ChoKham_GoiLai
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(552, 549);
            this.Controls.Add(this.grdListGoiLaiSoKham);
            this.Controls.Add(this.panel1);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_ChoKham_GoiLai";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gọi lại số khám bị hủy hoặc bỏ qua";
            this.Load += new System.EventHandler(this.frm_ChoKham_GoiLai_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdListGoiLaiSoKham)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button cmdReset;
        private Janus.Windows.GridEX.GridEX grdListGoiLaiSoKham;
        private System.Windows.Forms.ToolTip toolTip1;


    }
}