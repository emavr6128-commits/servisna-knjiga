namespace servisna_knjiga
{
    partial class Glavna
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
            this.btnPrikaz = new System.Windows.Forms.Button();
            this.btnStats = new System.Windows.Forms.Button();
            this.btnZatvori = new System.Windows.Forms.Button();
            this.btnUnos = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnPrikaz
            // 
            this.btnPrikaz.Location = new System.Drawing.Point(30, 76);
            this.btnPrikaz.Name = "btnPrikaz";
            this.btnPrikaz.Size = new System.Drawing.Size(127, 34);
            this.btnPrikaz.TabIndex = 1;
            this.btnPrikaz.Text = "Prikaz servisa";
            this.btnPrikaz.UseVisualStyleBackColor = true;
            this.btnPrikaz.Click += new System.EventHandler(this.btnPrikaz_Click);
            // 
            // btnStats
            // 
            this.btnStats.Location = new System.Drawing.Point(30, 129);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(127, 34);
            this.btnStats.TabIndex = 2;
            this.btnStats.Text = "Statistika statusa";
            this.btnStats.UseVisualStyleBackColor = true;
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);
            // 
            // btnZatvori
            // 
            this.btnZatvori.Location = new System.Drawing.Point(30, 182);
            this.btnZatvori.Name = "btnZatvori";
            this.btnZatvori.Size = new System.Drawing.Size(127, 34);
            this.btnZatvori.TabIndex = 3;
            this.btnZatvori.Text = "Zatvori";
            this.btnZatvori.UseVisualStyleBackColor = true;
            this.btnZatvori.Click += new System.EventHandler(this.btnZatvori_Click);
            // 
            // btnUnos
            // 
            this.btnUnos.Location = new System.Drawing.Point(30, 23);
            this.btnUnos.Name = "btnUnos";
            this.btnUnos.Size = new System.Drawing.Size(127, 34);
            this.btnUnos.TabIndex = 4;
            this.btnUnos.Text = "Unos servisa";
            this.btnUnos.UseVisualStyleBackColor = true;
            this.btnUnos.Click += new System.EventHandler(this.btnUnos_Click_1);
            // 
            // Glavna
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(196, 247);
            this.Controls.Add(this.btnUnos);
            this.Controls.Add(this.btnZatvori);
            this.Controls.Add(this.btnStats);
            this.Controls.Add(this.btnPrikaz);
            this.Name = "Glavna";
            this.Text = "Glavna";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnPrikaz;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnZatvori;
        private System.Windows.Forms.Button btnUnos;
    }
}