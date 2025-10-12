using System;
using System.Windows.Forms;

namespace _2ENTREGA
{
    public partial class EditatuLangileForm : Form
    {
        public string Izena { get; private set; }
        public string Abizena { get; private set; }
        public string Rol { get; private set; }

        public EditatuLangileForm(int id, string izena, string abizena, string rol)
        {
            InitializeComponent();
            txtIzena.Text = izena;
            txtAbizena.Text = abizena;
            txtRol.Text = rol;
        }

        private void btnOnartu_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtIzena.Text) && !string.IsNullOrWhiteSpace(txtAbizena.Text) && !string.IsNullOrWhiteSpace(txtRol.Text))
            {
                Izena = txtIzena.Text;
                Abizena = txtAbizena.Text;
                Rol = txtRol.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Datu guztiak bete behar dira.", "Errorea", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUtzi_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}