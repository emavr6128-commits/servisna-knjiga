using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace servisna_knjiga
{
    public partial class Unos_servisa : Form
    {
        public Unos_servisa()
        {
            InitializeComponent();
        }

        private void txtKlijent_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUredaj_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbKvar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dtp1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void chkGarantni_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnSpremi_Click(object sender, EventArgs e)
        {
            string klijent = txtKlijent.Text;
            string uredaj = txtUredaj.Text;
            string kvar = cbKvar.Text;
            string datum = dtp1.Value.ToShortDateString();
            string status = cbStatus.Text;
            string garantni;
            string zapis = klijent + "|" + uredaj + "|" + kvar + "|" + datum + "|" + status + "|" + garantni;

            Admin.SaveService(zapis);
            MessageBox.Show("Servis spremčljen. ")
        
        }
    }
}


