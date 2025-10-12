using System;
using System.Windows.Forms;

namespace _2ENTREGA
{
    public partial class Login : Form
    {
        SQLKontsultak sql = new SQLKontsultak();
        int saiakerak = 0;

        public Login()
        {
            InitializeComponent();
        }

        private void btnSaioaHasi_Click(object sender, EventArgs e)
        {
            string erabiltzailea = txtErabiltzailea.Text;
            string pasahitza = txtPasahitza.Text;

            if (sql.CheckLogin(erabiltzailea, pasahitza))
            {
                loginErregistroa.ErregistroaGorde(erabiltzailea);

                this.Hide();
                taulaAukeraketa taulaForm = new taulaAukeraketa();
                taulaForm.ShowDialog();
                this.Close();
            }
            else
            {
                saiakerak++;
                if (saiakerak >= 3)
                {
                    MessageBox.Show("Erabiltzailea edo pasahitza ez dira zuzenak. Saiakerak agortu dira. Programa itxiko da.", "Errorea", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show($"Erabiltzailea edo pasahitza ez dira zuzenak. {3 - saiakerak} saiakera geratzen dira.", "Errorea", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}