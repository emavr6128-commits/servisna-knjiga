using System;
using System.Windows.Forms;


namespace servisna_knjiga
{
    public partial class Prikaz_servisa : Form
    {
        public Prikaz_servisa()
        {
            InitializeComponent();
        }

        private void txtKIU(object sender, EventArgs e)  //ne zeli mi se prikazat txtKIU, nemogu promjenit changes u properties
        {

        }

        private void btnPtretrazi_Click(object sender, EventArgs e)
        {
            string upit = txtKIU.Text;
            lstServisi.DataSource = Admin.SearchByClientOrDevice(upit);
        }

        private void btnOsvjezi_Click(object sender, EventArgs e)
        {
            lstServisi.DataSource = Admin.GetAllAsStrings();
        }

        private void lstServisi_DoubleClick(object sender, EventArgs e)
        {
            if (lstServisi.SelectedItem != null)
            {
                MessageBox.Show(lstServisi.SelectedItem.ToString(), "Detalji servisa");
            }
        }
    }
}
