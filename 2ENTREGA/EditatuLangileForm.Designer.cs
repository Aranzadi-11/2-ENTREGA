namespace _2ENTREGA
{
    partial class EditatuLangileForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblIzena;
        private System.Windows.Forms.Label lblAbizena;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.TextBox txtIzena;
        private System.Windows.Forms.TextBox txtAbizena;
        private System.Windows.Forms.TextBox txtRol;
        private System.Windows.Forms.Button btnOnartu;
        private System.Windows.Forms.Button btnUtzi;

        private void InitializeComponent()
        {
            this.lblIzena = new System.Windows.Forms.Label();
            this.lblAbizena = new System.Windows.Forms.Label();
            this.lblRol = new System.Windows.Forms.Label();
            this.txtIzena = new System.Windows.Forms.TextBox();
            this.txtAbizena = new System.Windows.Forms.TextBox();
            this.txtRol = new System.Windows.Forms.TextBox();
            this.btnOnartu = new System.Windows.Forms.Button();
            this.btnUtzi = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblIzena
            this.lblIzena.AutoSize = true;
            this.lblIzena.Location = new System.Drawing.Point(20, 20);
            this.lblIzena.Name = "lblIzena";
            this.lblIzena.Size = new System.Drawing.Size(37, 13);
            this.lblIzena.Text = "Izena:";

            // lblAbizena
            this.lblAbizena.AutoSize = true;
            this.lblAbizena.Location = new System.Drawing.Point(20, 60);
            this.lblAbizena.Name = "lblAbizena";
            this.lblAbizena.Size = new System.Drawing.Size(49, 13);
            this.lblAbizena.Text = "Abizena:";

            // lblRol
            this.lblRol.AutoSize = true;
            this.lblRol.Location = new System.Drawing.Point(20, 100);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(27, 13);
            this.lblRol.Text = "Rol:";

            // txtIzena
            this.txtIzena.Location = new System.Drawing.Point(100, 17);
            this.txtIzena.Name = "txtIzena";
            this.txtIzena.Size = new System.Drawing.Size(120, 20);

            // txtAbizena
            this.txtAbizena.Location = new System.Drawing.Point(100, 57);
            this.txtAbizena.Name = "txtAbizena";
            this.txtAbizena.Size = new System.Drawing.Size(120, 20);

            // txtRol
            this.txtRol.Location = new System.Drawing.Point(100, 97);
            this.txtRol.Name = "txtRol";
            this.txtRol.Size = new System.Drawing.Size(120, 20);

            // btnOnartu
            this.btnOnartu.Location = new System.Drawing.Point(30, 140);
            this.btnOnartu.Name = "btnOnartu";
            this.btnOnartu.Size = new System.Drawing.Size(90, 30);
            this.btnOnartu.Text = "Onartu";
            this.btnOnartu.Click += new System.EventHandler(this.btnOnartu_Click);

            // btnUtzi
            this.btnUtzi.Location = new System.Drawing.Point(130, 140);
            this.btnUtzi.Name = "btnUtzi";
            this.btnUtzi.Size = new System.Drawing.Size(90, 30);
            this.btnUtzi.Text = "Utzi";
            this.btnUtzi.Click += new System.EventHandler(this.btnUtzi_Click);

            // EditatuLangileForm
            this.ClientSize = new System.Drawing.Size(250, 200);
            this.Controls.Add(this.lblIzena);
            this.Controls.Add(this.lblAbizena);
            this.Controls.Add(this.lblRol);
            this.Controls.Add(this.txtIzena);
            this.Controls.Add(this.txtAbizena);
            this.Controls.Add(this.txtRol);
            this.Controls.Add(this.btnOnartu);
            this.Controls.Add(this.btnUtzi);
            this.Name = "EditatuLangileForm";
            this.Text = "Langilea Editatu";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}