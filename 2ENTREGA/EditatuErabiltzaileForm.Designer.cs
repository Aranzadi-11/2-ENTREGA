namespace _2ENTREGA
{
    partial class EditatuErabiltzaileForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblIdLangilea;
        private System.Windows.Forms.Label lblErabiltzaileIzena;
        private System.Windows.Forms.Label lblPasahitza;
        private System.Windows.Forms.TextBox txtIdLangilea;
        private System.Windows.Forms.TextBox txtErabiltzaileIzena;
        private System.Windows.Forms.TextBox txtPasahitza;
        private System.Windows.Forms.Button btnOnartu;
        private System.Windows.Forms.Button btnUtzi;

        private void InitializeComponent()
        {
            this.lblIdLangilea = new System.Windows.Forms.Label();
            this.lblErabiltzaileIzena = new System.Windows.Forms.Label();
            this.lblPasahitza = new System.Windows.Forms.Label();
            this.txtIdLangilea = new System.Windows.Forms.TextBox();
            this.txtErabiltzaileIzena = new System.Windows.Forms.TextBox();
            this.txtPasahitza = new System.Windows.Forms.TextBox();
            this.btnOnartu = new System.Windows.Forms.Button();
            this.btnUtzi = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblIdLangilea
            this.lblIdLangilea.AutoSize = true;
            this.lblIdLangilea.Location = new System.Drawing.Point(20, 20);
            this.lblIdLangilea.Name = "lblIdLangilea";
            this.lblIdLangilea.Size = new System.Drawing.Size(70, 13);
            this.lblIdLangilea.Text = "Id langilea:";

            // lblErabiltzaileIzena
            this.lblErabiltzaileIzena.AutoSize = true;
            this.lblErabiltzaileIzena.Location = new System.Drawing.Point(20, 60);
            this.lblErabiltzaileIzena.Name = "lblErabiltzaileIzena";
            this.lblErabiltzaileIzena.Size = new System.Drawing.Size(95, 13);
            this.lblErabiltzaileIzena.Text = "Erabiltzaile izena:";

            // lblPasahitza
            this.lblPasahitza.AutoSize = true;
            this.lblPasahitza.Location = new System.Drawing.Point(20, 100);
            this.lblPasahitza.Name = "lblPasahitza";
            this.lblPasahitza.Size = new System.Drawing.Size(60, 13);
            this.lblPasahitza.Text = "Pasahitza:";

            // txtIdLangilea
            this.txtIdLangilea.Location = new System.Drawing.Point(130, 17);
            this.txtIdLangilea.Name = "txtIdLangilea";
            this.txtIdLangilea.Size = new System.Drawing.Size(120, 20);

            // txtErabiltzaileIzena
            this.txtErabiltzaileIzena.Location = new System.Drawing.Point(130, 57);
            this.txtErabiltzaileIzena.Name = "txtErabiltzaileIzena";
            this.txtErabiltzaileIzena.Size = new System.Drawing.Size(120, 20);

            // txtPasahitza
            this.txtPasahitza.Location = new System.Drawing.Point(130, 97);
            this.txtPasahitza.Name = "txtPasahitza";
            this.txtPasahitza.Size = new System.Drawing.Size(120, 20);
            this.txtPasahitza.PasswordChar = '*';

            // btnOnartu
            this.btnOnartu.Location = new System.Drawing.Point(30, 140);
            this.btnOnartu.Name = "btnOnartu";
            this.btnOnartu.Size = new System.Drawing.Size(90, 30);
            this.btnOnartu.Text = "Onartu";
            this.btnOnartu.Click += new System.EventHandler(this.btnOnartu_Click);

            // btnUtzi
            this.btnUtzi.Location = new System.Drawing.Point(150, 140);
            this.btnUtzi.Name = "btnUtzi";
            this.btnUtzi.Size = new System.Drawing.Size(90, 30);
            this.btnUtzi.Text = "Utzi";
            this.btnUtzi.Click += new System.EventHandler(this.btnUtzi_Click);

            // EditatuErabiltzaileForm
            this.ClientSize = new System.Drawing.Size(280, 200);
            this.Controls.Add(this.lblIdLangilea);
            this.Controls.Add(this.lblErabiltzaileIzena);
            this.Controls.Add(this.lblPasahitza);
            this.Controls.Add(this.txtIdLangilea);
            this.Controls.Add(this.txtErabiltzaileIzena);
            this.Controls.Add(this.txtPasahitza);
            this.Controls.Add(this.btnOnartu);
            this.Controls.Add(this.btnUtzi);
            this.Name = "EditatuErabiltzaileForm";
            this.Text = "Erabiltzailea Editatu";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}