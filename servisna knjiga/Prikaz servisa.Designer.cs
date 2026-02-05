namespace servisna_knjiga
{
    partial class Unos_servisa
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
            this.tbKlijent = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnPtretrazi = new System.Windows.Forms.Button();
            this.btnOsvjezi = new System.Windows.Forms.Button();
            this.lstServisi = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // tbKlijent
            // 
            this.tbKlijent.Location = new System.Drawing.Point(30, 25);
            this.tbKlijent.Name = "tbKlijent";
            this.tbKlijent.Size = new System.Drawing.Size(100, 20);
            this.tbKlijent.TabIndex = 0;
            this.tbKlijent.Text = "Klijent ili uređaj";
            this.tbKlijent.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // btnPtretrazi
            // 
            this.btnPtretrazi.Location = new System.Drawing.Point(158, 25);
            this.btnPtretrazi.Name = "btnPtretrazi";
            this.btnPtretrazi.Size = new System.Drawing.Size(75, 23);
            this.btnPtretrazi.TabIndex = 2;
            this.btnPtretrazi.Text = "Pretraži";
            this.btnPtretrazi.UseVisualStyleBackColor = true;
            this.btnPtretrazi.Click += new System.EventHandler(this.btnPtretrazi_Click);
            // 
            // btnOsvjezi
            // 
            this.btnOsvjezi.Location = new System.Drawing.Point(249, 25);
            this.btnOsvjezi.Name = "btnOsvjezi";
            this.btnOsvjezi.Size = new System.Drawing.Size(75, 23);
            this.btnOsvjezi.TabIndex = 3;
            this.btnOsvjezi.Text = "Osvjezi";
            this.btnOsvjezi.UseVisualStyleBackColor = true;
            // 
            // lstServisi
            // 
            this.lstServisi.FormattingEnabled = true;
            this.lstServisi.Location = new System.Drawing.Point(30, 62);
            this.lstServisi.Name = "lstServisi";
            this.lstServisi.Size = new System.Drawing.Size(294, 95);
            this.lstServisi.TabIndex = 4;
            // 
            // Unos_servisa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(349, 182);
            this.Controls.Add(this.lstServisi);
            this.Controls.Add(this.btnOsvjezi);
            this.Controls.Add(this.btnPtretrazi);
            this.Controls.Add(this.tbKlijent);
            this.Name = "Unos_servisa";
            this.Text = "Unos_servisa";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbKlijent;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Button btnPtretrazi;
        private System.Windows.Forms.Button btnOsvjezi;
        private System.Windows.Forms.ListBox lstServisi;
    }
}