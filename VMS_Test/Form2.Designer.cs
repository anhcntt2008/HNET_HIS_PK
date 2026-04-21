namespace VMS_Test
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.txtdiachi = new VNS.HIS.UCs.AutoCompleteTextbox_Diachi();
            this.SuspendLayout();
            // 
            // txtdiachi
            // 
            this.txtdiachi._backcolor = System.Drawing.SystemColors.Control;
            this.txtdiachi._Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdiachi.AutoCompleteList = ((System.Collections.Generic.List<string>)(resources.GetObject("txtdiachi.AutoCompleteList")));
            this.txtdiachi.CaseSensitive = false;
            this.txtdiachi.Drug_ID = null;
            this.txtdiachi.ExtraWidth = 0;
            this.txtdiachi.FillValueAfterSelect = false;
            this.txtdiachi.Location = new System.Drawing.Point(308, 172);
            this.txtdiachi.MaxHeight = -1;
            this.txtdiachi.MinTypedCharacters = 2;
            this.txtdiachi.Name = "txtdiachi";
            this.txtdiachi.RaiseEvent = false;
            this.txtdiachi.SelectedIndex = -1;
            this.txtdiachi.Size = new System.Drawing.Size(478, 20);
            this.txtdiachi.splitChar = '@';
            this.txtdiachi.splitCharIDAndCode = '#';
            this.txtdiachi.TabIndex = 0;
            this.txtdiachi.txtMyCode = null;
            this.txtdiachi.txtMyCode_Edit = null;
            this.txtdiachi.txtMyID = null;
            this.txtdiachi.txtMyID_Edit = null;
            this.txtdiachi.txtMyName = null;
            this.txtdiachi.txtMyName_Edit = null;
            this.txtdiachi.txtNext = null;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 422);
            this.Controls.Add(this.txtdiachi);
            this.Name = "Form2";
            this.Text = "Form2";
            //this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VNS.HIS.UCs.AutoCompleteTextbox_Diachi txtdiachi;
    }
}