namespace _2ENTREGA
{
    partial class erabiltzaileKudeaketa
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnGehitu;
        private System.Windows.Forms.Button btnEditatu;
        private System.Windows.Forms.Button btnEzabatu;
        private System.Windows.Forms.Button btnZaborOntzia;
        private System.Windows.Forms.Button btnAtzera;

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnGehitu = new System.Windows.Forms.Button();
            this.btnEditatu = new System.Windows.Forms.Button();
            this.btnEzabatu = new System.Windows.Forms.Button();
            this.btnZaborOntzia = new System.Windows.Forms.Button();
            this.btnAtzera = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // dataGridView1
            this.dataGridView1.Location = new System.Drawing.Point(20, 20);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(540, 240);
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.MultiSelect = false;

            // btnGehitu
            this.btnGehitu.Location = new System.Drawing.Point(20, 270);
            this.btnGehitu.Name = "btnGehitu";
            this.btnGehitu.Size = new System.Drawing.Size(100, 30);
            this.btnGehitu.Text = "Gehitu";
            this.btnGehitu.Click += new System.EventHandler(this.btnGehitu_Click);

            // btnEditatu
            this.btnEditatu.Location = new System.Drawing.Point(130, 270);
            this.btnEditatu.Name = "btnEditatu";
            this.btnEditatu.Size = new System.Drawing.Size(100, 30);
            this.btnEditatu.Text = "Editatu";
            this.btnEditatu.Click += new System.EventHandler(this.btnEditatu_Click);

            // btnEzabatu
            this.btnEzabatu.Location = new System.Drawing.Point(240, 270);
            this.btnEzabatu.Name = "btnEzabatu";
            this.btnEzabatu.Size = new System.Drawing.Size(100, 30);
            this.btnEzabatu.Text = "Ezabatu";
            this.btnEzabatu.Click += new System.EventHandler(this.btnEzabatu_Click);

            // btnZaborOntzia
            this.btnZaborOntzia.Location = new System.Drawing.Point(350, 270);
            this.btnZaborOntzia.Name = "btnZaborOntzia";
            this.btnZaborOntzia.Size = new System.Drawing.Size(110, 30);
            this.btnZaborOntzia.Text = "Zabor Ontzia";
            this.btnZaborOntzia.Click += new System.EventHandler(this.btnZaborOntzia_Click);

            // btnAtzera
            this.btnAtzera.Location = new System.Drawing.Point(470, 270);
            this.btnAtzera.Name = "btnAtzera";
            this.btnAtzera.Size = new System.Drawing.Size(90, 30);
            this.btnAtzera.Text = "Atzera";
            this.btnAtzera.Click += new System.EventHandler(this.btnAtzera_Click);

            // erabiltzaileKudeaketa
            this.ClientSize = new System.Drawing.Size(580, 320);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnGehitu);
            this.Controls.Add(this.btnEditatu);
            this.Controls.Add(this.btnEzabatu);
            this.Controls.Add(this.btnZaborOntzia);
            this.Controls.Add(this.btnAtzera);
            this.Name = "erabiltzaileKudeaketa";
            this.Text = "Erabiltzaileen Kudeaketa";
            this.ResumeLayout(false);
        }
    }
}