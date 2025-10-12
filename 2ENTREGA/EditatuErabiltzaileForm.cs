using System;
using System.Windows.Forms;

namespace _2ENTREGA
{
    public partial class EditatuErabiltzaileForm : Form
    {
        public int IdLangilea { get; private set; }
        public string ErabiltzaileIzena { get; private set; }
        public string Pasahitza { get; private set; }

        public EditatuErabiltzaileForm(int id, int idLangilea, string erabiltzaileIzena, string pasahitza)
        {
            InitializeComponent();
            txtIdLangilea.Text = idLangilea.ToString();
            txtErabiltzaileIzena.Text = erabiltzaileIzena;
            txtPasahitza.Text = pasahitza;
        }

        private void btnOnartu_Click(object sender, EventArgs e)
        {
            int idLangilea;
            if (int.TryParse(txtIdLangilea.Text, out idLangilea) && !string.IsNullOrWhiteSpace(txtErabiltzaileIzena.Text) && !string.IsNullOrWhiteSpace(txtPasahitza.Text))
            {
                IdLangilea = idLangilea;
                ErabiltzaileIzena = txtErabiltzaileIzena.Text;
                Pasahitza = txtPasahitza.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Datu guztiak bete behar dira eta id-langilea zenbaki zuzena izan behar da.", "Errorea", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUtzi_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}