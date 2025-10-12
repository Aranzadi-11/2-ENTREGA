using _2ENTREGA;
using System;
using System.Data;
using System.Windows.Forms;

namespace _2ENTREGA
{
    public partial class ZaborOntziaErabiltzaileak : Form
    {
        SQLKontsultak sql = new SQLKontsultak();

        public ZaborOntziaErabiltzaileak()
        {
            InitializeComponent();
            LoadErabiltzaileak();
        }

        private void LoadErabiltzaileak()
        {
            dataGridView1.DataSource = sql.GetErabiltzaileak(true);
        }

        private void btnBerreskuratu_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                sql.RecoverErabiltzailea(id);
                LoadErabiltzaileak();
            }
        }

        private void btnEzabatuBetiko_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
                sql.HardDeleteErabiltzailea(id);
                LoadErabiltzaileak();
            }
        }

        private void btnItxi_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}