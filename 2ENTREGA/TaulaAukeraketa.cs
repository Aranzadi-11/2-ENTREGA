using System;
using System.Windows.Forms;

namespace _2ENTREGA
{
    public partial class taulaAukeraketa : Form
    {
        public taulaAukeraketa()
        {
            InitializeComponent();
        }

        private void btnLangileak_Click(object sender, EventArgs e)
        {
            langileKudeaketa f = new langileKudeaketa();
            f.ShowDialog();
        }

        private void btnErabiltzaileak_Click(object sender, EventArgs e)
        {
            erabiltzaileKudeaketa f = new erabiltzaileKudeaketa();
            f.ShowDialog();
        }

        private void btnItxi_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}