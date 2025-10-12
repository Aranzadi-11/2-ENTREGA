using _2ENTREGA;
using System;
using System.Data;
using System.Windows.Forms;

namespace _2ENTREGA
{
    public partial class ZaborOntziaLangileak : Form
    {
        SQLKontsultak sql = new SQLKontsultak();

        public ZaborOntziaLangileak()
        {
            InitializeComponent();
            LoadLangileak();
        }

        private void LoadLangileak()
        {
            dataGridView1.DataSource = sql.GetLangileak(true);
        }

        private void btnBerreskuratu_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                sql.RecoverLangilea(id);
                LoadLangileak();
            }
        }

        private void btnEzabatuBetiko_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                sql.HardDeleteLangilea(id);
                LoadLangileak();
            }
        }

        private void btnItxi_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}