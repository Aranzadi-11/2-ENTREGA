using System;
using System.Windows.Forms;

namespace _2ENTREGA
{
    public partial class TaulaAukeraketa : Form
    {
        public TaulaAukeraketa()
        {
            InitializeComponent();
        }

        private void btnLangileak_Click(object sender, EventArgs e)
        {
            LangileKudeaketa lk = new LangileKudeaketa();
            lk.ShowDialog();
        }

        private void btnErabiltzaileak_Click(object sender, EventArgs e)
        {
            ErabiltzaileKudeaketa ek = new ErabiltzaileKudeaketa();
            ek.ShowDialog();
        }
    }