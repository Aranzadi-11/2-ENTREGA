namespace _2ENTREGA
{
    partial class ZaborOntziaErabiltzaileak
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnBerreskuratu;
        private System.Windows.Forms.Button btnEzabatuBetiko;
        private System.Windows.Forms.Button btnItxi;

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnBerreskuratu = new System.Windows.Forms.Button();
            this.btnEzabatuBetiko = new System.Windows.Forms.Button();
            this.btnItxi = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // dataGridView1
            this.dataGridView1.Location = new System.Drawing.Point(20, 20);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(500, 200);
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.ReadOnly = true;

            // btnBerreskuratu
            this.btnBerreskuratu.Location = new System.Drawing.Point(30, 230);
            this.btnBerreskuratu.Name = "btnBerreskuratu";
            this.btnBerreskuratu.Size = new System.Drawing.Size(120, 30);
            this.btnBerreskuratu.Text = "Berreskuratu";
            this.btnBerreskuratu.Click += new System.EventHandler(this.btnBerreskuratu_Click);

            // btnEzabatuBetiko
            this.btnEzabatuBetiko.Location = new System.Drawing.Point(180, 230);
            this.btnEzabatuBetiko.Name = "btnEzabatuBetiko";
            this.btnEzabatuBetiko.Size = new System.Drawing.Size(120, 30);
            this.btnEzabatuBetiko.Text = "Ezabatu betiko";
            this.btnEzabatuBetiko.Click += new System.EventHandler(this.btnEzabatuBetiko_Click);

            // btnItxi
            this.btnItxi.Location = new System.Drawing.Point(330, 230);
            this.btnItxi.Name = "btnItxi";
            this.btnItxi.Size = new System.Drawing.Size(120, 30);
            this.btnItxi.Text = "Itxi";
            this.btnItxi.Click += new System.EventHandler(this.btnItxi_Click);

            // ZaborOntziaErabiltzaileak
            this.ClientSize = new System.Drawing.Size(540, 280);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnBerreskuratu);
            this.Controls.Add(this.btnEzabatuBetiko);
            this.Controls.Add(this.btnItxi);
            this.Name = "ZaborOntziaErabiltzaileak";
            this.Text = "Erabiltzaileen Zabor Ontzia";
            this.ResumeLayout(false);
        }
    }
}