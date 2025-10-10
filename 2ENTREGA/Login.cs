using System;
using System.Windows.Forms;

namespace _2ENTREGA
{
    public partial class Login : Form
    {
        private DatabaseConnection db;
        private int saiakerak = 0;

        public Login()
        {
            InitializeComponent();
            db = new DatabaseConnection();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string erabiltzailea = txtErabiltzailea.Text.Trim();
            string pasahitza = txtPasahitza.Text.Trim();

            if (db.Login(erabiltzailea, pasahitza))
            {
                MessageBox.Show("Ongi etorri!", "Arrakasta", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Abre la ventana de selección de tabla
                TaulaAukeraketa taulaAuk = new TaulaAukeraketa();
                taulaAuk.Show();

                // Oculta y cierra el login
                this.Hide();
            }
            else
            {
                saiakerak++;
                if (saiakerak < 3)
                {
                    MessageBox.Show(
                        $"Erabiltzaile edo pasahitza okerra! ({saiakerak}/3) Saiatu berriro.",
                        "Errorea",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
                else
                {
                    MessageBox.Show(
                        "Hiru saiakera oker! Programa itxiko da.",
                        "Errorea",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    Application.Exit();
                }
            }
        }
    }
}
