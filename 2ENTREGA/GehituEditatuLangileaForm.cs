using System;
using System.Windows.Forms;

namespace _2ENTREGA
{
    public partial class GehituEditatuLangileaForm : Form
    {
        private Langilea lang;

        public GehituEditatuLangileaForm()
        {
            InitializeComponent();
            lang = new Langilea();
        }

        public GehituEditatuLangileaForm(Langilea exist) : this()
        {
            lang = exist;
            txtIzena.Text = lang.izena;
            txtAbizena.Text = lang.abizena;
            txtEmail.Text = lang.rol;
            txtErabiltzaileId.Text = lang.ErabiltzaileId.HasValue ? lang.ErabiltzaileId.Value.ToString() : "";
        }

        public Langilea GetLangilea()
        {
            return lang;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            lang.izena = txtIzena.Text.Trim();
            lang.abizena = txtAbizena.Text.Trim();
            lang.rol = txtEmail.Text.Trim();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}


    