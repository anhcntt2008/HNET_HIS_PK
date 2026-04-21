namespace VMS_Test
{
    partial class Frm_test_token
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
            Janus.Windows.ButtonBar.ButtonBarGroup buttonBar1_Group_0 = new Janus.Windows.ButtonBar.ButtonBarGroup();
            Janus.Windows.ButtonBar.ButtonBarItem buttonBar1_Item_0_0 = new Janus.Windows.ButtonBar.ButtonBarItem();
            Janus.Windows.ButtonBar.ButtonBarItem buttonBar1_Item_0_1 = new Janus.Windows.ButtonBar.ButtonBarItem();
            Janus.Windows.ButtonBar.ButtonBarItem buttonBar1_Item_0_2 = new Janus.Windows.ButtonBar.ButtonBarItem();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.buttonBar1 = new Janus.Windows.ButtonBar.ButtonBar();
            this.uiButton1 = new Janus.Windows.EditControls.UIButton();
            ((System.ComponentModel.ISupportInitialize)(this.buttonBar1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(724, 174);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(284, 101);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(648, 49);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(284, 101);
            this.button2.TabIndex = 1;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(688, 281);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(284, 101);
            this.button3.TabIndex = 2;
            this.button3.Text = "button3";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // buttonBar1
            // 
            buttonBar1_Item_0_0.Key = "Item1";
            buttonBar1_Item_0_0.Text = "New Item";
            buttonBar1_Item_0_1.Key = "Item2";
            buttonBar1_Item_0_1.Text = "New Item";
            buttonBar1_Item_0_2.Key = "Item3";
            buttonBar1_Item_0_2.Text = "New Item";
            buttonBar1_Group_0.Items.AddRange(new Janus.Windows.ButtonBar.ButtonBarItem[] {
            buttonBar1_Item_0_0,
            buttonBar1_Item_0_1,
            buttonBar1_Item_0_2});
            buttonBar1_Group_0.Key = "Group1";
            buttonBar1_Group_0.Text = "New Group";
            this.buttonBar1.Groups.AddRange(new Janus.Windows.ButtonBar.ButtonBarGroup[] {
            buttonBar1_Group_0});
            this.buttonBar1.Location = new System.Drawing.Point(62, 93);
            this.buttonBar1.Name = "buttonBar1";
            this.buttonBar1.Size = new System.Drawing.Size(208, 147);
            this.buttonBar1.TabIndex = 3;
            this.buttonBar1.Text = "buttonBar1";
            // 
            // uiButton1
            // 
            this.uiButton1.ButtonStyle = Janus.Windows.EditControls.ButtonStyle.DropDownButton;
            this.uiButton1.Location = new System.Drawing.Point(134, 261);
            this.uiButton1.Name = "uiButton1";
            this.uiButton1.Size = new System.Drawing.Size(194, 92);
            this.uiButton1.TabIndex = 4;
            this.uiButton1.Text = "uiButton1";
            // 
            // Frm_test_token
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(998, 390);
            this.Controls.Add(this.uiButton1);
            this.Controls.Add(this.buttonBar1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "Frm_test_token";
            this.Text = "Frm_test_token";
            ((System.ComponentModel.ISupportInitialize)(this.buttonBar1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private Janus.Windows.ButtonBar.ButtonBar buttonBar1;
        private Janus.Windows.EditControls.UIButton uiButton1;
    }
}