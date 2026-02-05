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
    public partial class statistika_status : Form
    {
        public statistika_status()
        {
            InitializeComponent();
        }

        private void btnBrZapisa_Click(object sender, EventArgs e)
        {
            lstStats.DataSource = Admin.GetCountByStatus();
        }

        private void lstStats_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
