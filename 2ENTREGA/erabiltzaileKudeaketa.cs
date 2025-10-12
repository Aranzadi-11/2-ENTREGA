using _2ENTREGA;
using System;
using System.Data;
using System.Windows.Forms;

namespace _2ENTREGA
{
    public partial class erabiltzaileKudeaketa : Form
    {
        SQLKontsultak sql = new SQLKontsultak();

        public erabiltzaileKudeaketa()
        {
            InitializeComponent();
            LoadErabiltzaileak();
        }

        private void LoadErabiltzaileak()
        {
            dataGridView1.DataSource = sql.GetErabiltzaileak(false);
        }

        private void btnGehitu_Click(object sender, EventArgs e)
        {
            GehituErabiltzaileForm f = new GehituErabiltzaileForm();
            if (f.ShowDialog() == DialogResult.OK)
            {
                sql.AddErabiltzailea(f.IdLangilea, f.ErabiltzaileIzena, f.Pasahitza);
                LoadErabiltzaileak();
            }
        }

        private void btnEditatu_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                int id_langilea = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id_langilea"].Value);
                string erabiltzaile_izena = dataGridView1.SelectedRows[0].Cells["erabiltzaile_izena"].Value.ToString();
                string pasahitza = dataGridView1.SelectedRows[0].Cells["pasahitza"].Value.ToString();
                EditatuErabiltzaileForm f = new EditatuErabiltzaileForm(id, id_langilea, erabiltzaile_izena, pasahitza);
                if (f.ShowDialog() == DialogResult.OK)
                {
                    sql.UpdateErabiltzailea(id, f.IdLangilea, f.ErabiltzaileIzena, f.Pasahitza);
                    LoadErabiltzaileak();
                }
            }
        }

        private void btnEzabatu_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                sql.SoftDeleteErabiltzailea(id);
                LoadErabiltzaileak();
            }
        }

        private void btnZaborOntzia_Click(object sender, EventArgs e)
        {
            ZaborOntziaErabiltzaileak f = new ZaborOntziaErabiltzaileak();
            f.ShowDialog();
            LoadErabiltzaileak();
        }

        private void btnAtzera_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}