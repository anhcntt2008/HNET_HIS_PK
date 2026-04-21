namespace VMS.QMS.GoiLoa
{
    partial class Test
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
            this.cmdGoiSo = new Janus.Windows.EditControls.UIButton();
            this.SuspendLayout();
            // 
            // cmdGoiSo
            // 
            this.cmdGoiSo.Location = new System.Drawing.Point(311, 195);
            this.cmdGoiSo.Name = "cmdGoiSo";
            this.cmdGoiSo.Size = new System.Drawing.Size(417, 104);
            this.cmdGoiSo.TabIndex = 1;
            this.cmdGoiSo.Text = "Gọi số";
            this.cmdGoiSo.VisualStyle = Janus.Windows.UI.VisualStyle.VS2005;
            this.cmdGoiSo.Click += new System.EventHandler(this.cmdGoiSo_Click);
            // 
            // Test
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(988, 390);
            this.Controls.Add(this.cmdGoiSo);
            this.Name = "Test";
            this.Text = "Test";
            this.ResumeLayout(false);

        }

        #endregion

        private Janus.Windows.EditControls.UIButton cmdGoiSo;
    }
}