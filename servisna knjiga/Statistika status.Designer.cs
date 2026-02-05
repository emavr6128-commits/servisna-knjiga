namespace servisna_knjiga
{
    partial class statistika_status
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
            this.btnBrZapisa = new System.Windows.Forms.Button();
            this.lstStats = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // btnBrZapisa
            // 
            this.btnBrZapisa.Location = new System.Drawing.Point(26, 22);
            this.btnBrZapisa.Name = "btnBrZapisa";
            this.btnBrZapisa.Size = new System.Drawing.Size(187, 24);
            this.btnBrZapisa.TabIndex = 0;
            this.btnBrZapisa.Text = "Broj zapisa po statusu";
            this.btnBrZapisa.UseVisualStyleBackColor = true;
            this.btnBrZapisa.Click += new System.EventHandler(this.btnBrZapisa_Click);
            // 
            // lstStats
            // 
            this.lstStats.FormattingEnabled = true;
            this.lstStats.Location = new System.Drawing.Point(26, 62);
            this.lstStats.Name = "lstStats";
            this.lstStats.Size = new System.Drawing.Size(187, 82);
            this.lstStats.TabIndex = 1;
            this.lstStats.SelectedIndexChanged += new System.EventHandler(this.lstStats_SelectedIndexChanged);
            // 
            // Prikaz_servisa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(240, 178);
            this.Controls.Add(this.lstStats);
            this.Controls.Add(this.btnBrZapisa);
            this.Name = "Prikaz_servisa";
            this.Text = "Prikaz_servisa";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnBrZapisa;
        private System.Windows.Forms.ListBox lstStats;
    }
}