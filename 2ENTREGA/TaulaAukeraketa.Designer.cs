namespace _2ENTREGA
{
    partial class taulaAukeraketa
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnLangileak;
        private System.Windows.Forms.Button btnErabiltzaileak;
        private System.Windows.Forms.Button btnItxi;

        private void InitializeComponent()
        {
            this.btnLangileak = new System.Windows.Forms.Button();
            this.btnErabiltzaileak = new System.Windows.Forms.Button();
            this.btnItxi = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // btnLangileak
            this.btnLangileak.Location = new System.Drawing.Point(50, 30);
            this.btnLangileak.Name = "btnLangileak";
            this.btnLangileak.Size = new System.Drawing.Size(180, 40);
            this.btnLangileak.Text = "Langileak kudeatu";
            this.btnLangileak.Click += new System.EventHandler(this.btnLangileak_Click);

            // btnErabiltzaileak
            this.btnErabiltzaileak.Location = new System.Drawing.Point(50, 80);
            this.btnErabiltzaileak.Name = "btnErabiltzaileak";
            this.btnErabiltzaileak.Size = new System.Drawing.Size(180, 40);
            this.btnErabiltzaileak.Text = "Erabiltzaileak kudeatu";
            this.btnErabiltzaileak.Click += new System.EventHandler(this.btnErabiltzaileak_Click);

            // btnItxi
            this.btnItxi.Location = new System.Drawing.Point(50, 130);
            this.btnItxi.Name = "btnItxi";
            this.btnItxi.Size = new System.Drawing.Size(180, 35);
            this.btnItxi.Text = "Itxi";
            this.btnItxi.Click += new System.EventHandler(this.btnItxi_Click);

            // taulaKudeaketa
            this.ClientSize = new System.Drawing.Size(280, 190);
            this.Controls.Add(this.btnLangileak);
            this.Controls.Add(this.btnErabiltzaileak);
            this.Controls.Add(this.btnItxi);
            this.Name = "taulaKudeaketa";
            this.Text = "Taula Aukeraketa";
            this.ResumeLayout(false);
        }
    }
}