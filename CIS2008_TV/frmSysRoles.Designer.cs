namespace VNSCore
{
    partial class frmSysRoles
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
            Janus.Windows.GridEX.GridEXLayout grdkhachhang_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSysRoles));
            this.grdkhachhang = new Janus.Windows.GridEX.GridEX();
            ((System.ComponentModel.ISupportInitialize)(this.grdkhachhang)).BeginInit();
            this.SuspendLayout();
            // 
            // grdkhachhang
            // 
            this.grdkhachhang.AlternatingColors = true;
            this.grdkhachhang.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc" +
    " thông tin khoa phòng</FilterRowInfoText></LocalizableData>";
            grdkhachhang_DesignTimeLayout.LayoutString = resources.GetString("grdkhachhang_DesignTimeLayout.LayoutString");
            this.grdkhachhang.DesignTimeLayout = grdkhachhang_DesignTimeLayout;
            this.grdkhachhang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdkhachhang.DynamicFiltering = true;
            this.grdkhachhang.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdkhachhang.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdkhachhang.FilterRowFormatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.grdkhachhang.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdkhachhang.Font = new System.Drawing.Font("Tahoma", 9F);
            this.grdkhachhang.GroupByBoxVisible = false;
            this.grdkhachhang.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdkhachhang.Location = new System.Drawing.Point(0, 0);
            this.grdkhachhang.Name = "grdkhachhang";
            this.grdkhachhang.RecordNavigator = true;
            this.grdkhachhang.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdkhachhang.Size = new System.Drawing.Size(773, 390);
            this.grdkhachhang.TabIndex = 32;
            this.grdkhachhang.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            this.grdkhachhang.CellValueChanged += new Janus.Windows.GridEX.ColumnActionEventHandler(this.grdkhachhang_CellValueChanged);
            // 
            // frmSysRoles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(773, 390);
            this.Controls.Add(this.grdkhachhang);
            this.Name = "frmSysRoles";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh sách chức năng";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmSysRoles_FormClosed);
            this.Load += new System.EventHandler(this.frmSysRoles_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdkhachhang)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.GridEX.GridEX grdkhachhang;
    }
}