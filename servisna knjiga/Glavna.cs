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
    public partial class Glavna : Form
    {
        public Glavna()
        {
            InitializeComponent();
        }

    
        private void btnPrikaz_Click(object sender, EventArgs e)
        {
            Prikaz_servisa f = new Prikaz_servisa();
            f.ShowDialog();
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
        statistika_status f = new statistika_status();
            f.ShowDialog();
        }

        private void btnZatvori_Click(object sender, EventArgs e)
        {

        }

        private void btnUnos_Click_1(object sender, EventArgs e)
        {
            Unos_servisa f = new Unos_servisa();
            f.ShowDialog();
        }
    }
}


