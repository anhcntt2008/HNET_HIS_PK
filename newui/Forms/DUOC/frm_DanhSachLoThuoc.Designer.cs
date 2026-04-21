namespace VNS.HIS.UI.THUOC
{
    partial class frm_DanhSachLoThuoc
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
            Janus.Windows.GridEX.GridEXLayout grdList_DesignTimeLayout = new Janus.Windows.GridEX.GridEXLayout();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_DanhSachLoThuoc));
            this.tabSoLuongThuocKho = new Janus.Windows.UI.Tab.UITab();
            this.TabPageThuocKho = new Janus.Windows.UI.Tab.UITabPage();
            this.uiGroupBox2 = new Janus.Windows.EditControls.UIGroupBox();
            this.grdList = new Janus.Windows.GridEX.GridEX();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmdChoXacNhan = new Janus.Windows.EditControls.UIButton();
            this.cmdSave = new Janus.Windows.EditControls.UIButton();
            ((System.ComponentModel.ISupportInitialize)(this.tabSoLuongThuocKho)).BeginInit();
            this.tabSoLuongThuocKho.SuspendLayout();
            this.TabPageThuocKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).BeginInit();
            this.uiGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdList)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabSoLuongThuocKho
            // 
            this.tabSoLuongThuocKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabSoLuongThuocKho.Location = new System.Drawing.Point(0, 0);
            this.tabSoLuongThuocKho.Name = "tabSoLuongThuocKho";
            this.tabSoLuongThuocKho.Size = new System.Drawing.Size(1054, 572);
            this.tabSoLuongThuocKho.TabIndex = 467;
            this.tabSoLuongThuocKho.TabPages.AddRange(new Janus.Windows.UI.Tab.UITabPage[] {
            this.TabPageThuocKho});
            // 
            // TabPageThuocKho
            // 
            this.TabPageThuocKho.Controls.Add(this.uiGroupBox2);
            this.TabPageThuocKho.Controls.Add(this.panel1);
            this.TabPageThuocKho.Location = new System.Drawing.Point(1, 21);
            this.TabPageThuocKho.Name = "TabPageThuocKho";
            this.TabPageThuocKho.Size = new System.Drawing.Size(1050, 548);
            this.TabPageThuocKho.TabStop = true;
            // 
            // uiGroupBox2
            // 
            this.uiGroupBox2.BackgroundStyle = Janus.Windows.EditControls.BackgroundStyle.Panel;
            this.uiGroupBox2.Controls.Add(this.grdList);
            this.uiGroupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiGroupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiGroupBox2.Location = new System.Drawing.Point(0, 0);
            this.uiGroupBox2.Name = "uiGroupBox2";
            this.uiGroupBox2.Size = new System.Drawing.Size(1050, 495);
            this.uiGroupBox2.TabIndex = 469;
            this.uiGroupBox2.Text = "&Thông tin số lượng tồn, dòng thuốc để thay thế";
            this.uiGroupBox2.VisualStyle = Janus.Windows.UI.Dock.PanelVisualStyle.Office2007;
            // 
            // grdList
            // 
            this.grdList.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Lọc" +
    " thông tin cập nhập số lượng tồn</FilterRowInfoText></LocalizableData>";
            grdList_DesignTimeLayout.LayoutString = resources.GetString("grdList_DesignTimeLayout.LayoutString");
            this.grdList.DesignTimeLayout = grdList_DesignTimeLayout;
            this.grdList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdList.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.grdList.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.grdList.FilterRowUpdateMode = Janus.Windows.GridEX.FilterRowUpdateMode.WhenValueChanges;
            this.grdList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.grdList.GroupByBoxVisible = false;
            this.grdList.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
            this.grdList.Location = new System.Drawing.Point(3, 19);
            this.grdList.Name = "grdList";
            this.grdList.RecordNavigator = true;
            this.grdList.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
            this.grdList.Size = new System.Drawing.Size(1044, 473);
            this.grdList.TabIndex = 0;
            this.grdList.VisualStyle = Janus.Windows.GridEX.VisualStyle.VS2005;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cmdChoXacNhan);
            this.panel1.Controls.Add(this.cmdSave);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 495);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1050, 53);
            this.panel1.TabIndex = 468;
            // 
            // cmdChoXacNhan
            // 
            this.cmdChoXacNhan.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.cmdChoXacNhan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdChoXacNhan.Location = new System.Drawing.Point(388, 13);
            this.cmdChoXacNhan.Name = "cmdChoXacNhan";
            this.cmdChoXacNhan.Size = new System.Drawing.Size(109, 31);
            this.cmdChoXacNhan.TabIndex = 469;
            this.cmdChoXacNhan.Text = "Thuốc chờ";
            this.cmdChoXacNhan.Click += new System.EventHandler(this.cmdChoXacNhan_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.cmdSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSave.Location = new System.Drawing.Point(545, 13);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(109, 31);
            this.cmdSave.TabIndex = 465;
            this.cmdSave.Text = "Lưu thông tin ";
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // frm_DanhSachLoThuoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1054, 572);
            this.Controls.Add(this.tabSoLuongThuocKho);
            this.Name = "frm_DanhSachLoThuoc";
            this.Text = "Danh sách thuốc";
            this.Load += new System.EventHandler(this.frm_DanhSachLoThuoc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tabSoLuongThuocKho)).EndInit();
            this.tabSoLuongThuocKho.ResumeLayout(false);
            this.TabPageThuocKho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiGroupBox2)).EndInit();
            this.uiGroupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdList)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.UI.Tab.UITab tabSoLuongThuocKho;
        private Janus.Windows.UI.Tab.UITabPage TabPageThuocKho;
        private Janus.Windows.EditControls.UIGroupBox uiGroupBox2;
        private Janus.Windows.GridEX.GridEX grdList;
        private System.Windows.Forms.Panel panel1;
        private Janus.Windows.EditControls.UIButton cmdChoXacNhan;
        private Janus.Windows.EditControls.UIButton cmdSave;
    }
}