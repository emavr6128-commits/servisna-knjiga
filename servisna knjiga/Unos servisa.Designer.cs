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
            this.txtKlijent = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txtUredaj = new System.Windows.Forms.TextBox();
            this.cbKvar = new System.Windows.Forms.ComboBox();
            this.dtp1 = new System.Windows.Forms.DateTimePicker();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.chkGarantni = new System.Windows.Forms.CheckBox();
            this.btnSpremi = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtKlijent
            // 
            this.txtKlijent.Location = new System.Drawing.Point(26, 27);
            this.txtKlijent.Name = "txtKlijent";
            this.txtKlijent.Size = new System.Drawing.Size(125, 20);
            this.txtKlijent.TabIndex = 0;
            this.txtKlijent.TextChanged += new System.EventHandler(this.txtKlijent_TextChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txtUredaj
            // 
            this.txtUredaj.Location = new System.Drawing.Point(26, 67);
            this.txtUredaj.Name = "txtUredaj";
            this.txtUredaj.Size = new System.Drawing.Size(125, 20);
            this.txtUredaj.TabIndex = 2;
            this.txtUredaj.TextChanged += new System.EventHandler(this.txtUredaj_TextChanged);
            // 
            // cbKvar
            // 
            this.cbKvar.FormattingEnabled = true;
            this.cbKvar.Items.AddRange(new object[] {
            "ekran",
            "unutra "});
            this.cbKvar.Location = new System.Drawing.Point(30, 112);
            this.cbKvar.Name = "cbKvar";
            this.cbKvar.Size = new System.Drawing.Size(121, 21);
            this.cbKvar.TabIndex = 3;
            this.cbKvar.SelectedIndexChanged += new System.EventHandler(this.cbKvar_SelectedIndexChanged);
            // 
            // dtp1
            // 
            this.dtp1.Location = new System.Drawing.Point(30, 150);
            this.dtp1.Name = "dtp1";
            this.dtp1.Size = new System.Drawing.Size(200, 20);
            this.dtp1.TabIndex = 4;
            this.dtp1.ValueChanged += new System.EventHandler(this.dtp1_ValueChanged);
            // 
            // cbStatus
            // 
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Items.AddRange(new object[] {
            "gotovo",
            "u tijeku",
            "predano"});
            this.cbStatus.Location = new System.Drawing.Point(30, 190);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(121, 21);
            this.cbStatus.TabIndex = 5;
            this.cbStatus.SelectedIndexChanged += new System.EventHandler(this.cbStatus_SelectedIndexChanged);
            // 
            // chkGarantni
            // 
            this.chkGarantni.AutoSize = true;
            this.chkGarantni.Location = new System.Drawing.Point(30, 232);
            this.chkGarantni.Name = "chkGarantni";
            this.chkGarantni.Size = new System.Drawing.Size(66, 17);
            this.chkGarantni.TabIndex = 6;
            this.chkGarantni.Text = "Garantni";
            this.chkGarantni.UseVisualStyleBackColor = true;
            this.chkGarantni.CheckedChanged += new System.EventHandler(this.chkGarantni_CheckedChanged);
            // 
            // btnSpremi
            // 
            this.btnSpremi.Location = new System.Drawing.Point(118, 228);
            this.btnSpremi.Name = "btnSpremi";
            this.btnSpremi.Size = new System.Drawing.Size(75, 23);
            this.btnSpremi.TabIndex = 7;
            this.btnSpremi.Text = "Spremi";
            this.btnSpremi.UseVisualStyleBackColor = true;
            this.btnSpremi.Click += new System.EventHandler(this.btnSpremi_Click);
            // 
            // Unos_servisa
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Controls.Add(this.btnSpremi);
            this.Controls.Add(this.chkGarantni);
            this.Controls.Add(this.cbStatus);
            this.Controls.Add(this.dtp1);
            this.Controls.Add(this.cbKvar);
            this.Controls.Add(this.txtUredaj);
            this.Controls.Add(this.txtKlijent);
            this.Name = "Unos_servisa";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtKlijent;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox txtUredaj;
        private System.Windows.Forms.ComboBox cbKvar;
        private System.Windows.Forms.DateTimePicker dtp1;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.CheckBox chkGarantni;
        private System.Windows.Forms.Button btnSpremi;
    }
}