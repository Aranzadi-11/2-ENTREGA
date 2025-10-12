using System;
using System.Data;
using System.Windows.Forms;

namespace _2ENTREGA
{
    public partial class langileKudeaketa : Form
    {
        SQLKontsultak sql = new SQLKontsultak();

        public langileKudeaketa()
        {
            InitializeComponent();
            LoadLangileak();
        }

        private void LoadLangileak()
        {
            dataGridView1.DataSource = sql.GetLangileak(false);
        }

        private void btnGehitu_Click(object sender, EventArgs e)
        {
            GehituLangileForm f = new GehituLangileForm();
            if (f.ShowDialog() == DialogResult.OK)
            {
                sql.AddLangilea(f.Izena, f.Abizena, f.Rol);
                LoadLangileak();
            }
        }

        private void btnEditatu_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                string izena = dataGridView1.SelectedRows[0].Cells["izena"].Value.ToString();
                string abizena = dataGridView1.SelectedRows[0].Cells["abizena"].Value.ToString();
                string rol = dataGridView1.SelectedRows[0].Cells["rol"].Value.ToString();
                EditatuLangileForm f = new EditatuLangileForm(id, izena, abizena, rol);
                if (f.ShowDialog() == DialogResult.OK)
                {
                    sql.UpdateLangilea(id, f.Izena, f.Abizena, f.Rol);
                    LoadLangileak();
                }
            }
        }

        private void btnEzabatu_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                sql.SoftDeleteLangilea(id);
                LoadLangileak();
            }
        }

        private void btnZaborOntzia_Click(object sender, EventArgs e)
        {
            ZaborOntziaLangileak f = new ZaborOntziaLangileak();
            f.ShowDialog();
            LoadLangileak();
        }

        private void btnAtzera_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}