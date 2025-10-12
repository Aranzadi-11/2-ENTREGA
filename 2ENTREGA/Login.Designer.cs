namespace _2ENTREGA
{
    partial class Login
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblErabiltzailea;
        private System.Windows.Forms.Label lblPasahitza;
        private System.Windows.Forms.TextBox txtErabiltzailea;
        private System.Windows.Forms.TextBox txtPasahitza;
        private System.Windows.Forms.Button btnSaioaHasi;

        private void InitializeComponent()
        {
            this.lblErabiltzailea = new System.Windows.Forms.Label();
            this.lblPasahitza = new System.Windows.Forms.Label();
            this.txtErabiltzailea = new System.Windows.Forms.TextBox();
            this.txtPasahitza = new System.Windows.Forms.TextBox();
            this.btnSaioaHasi = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblErabiltzailea
            this.lblErabiltzailea.AutoSize = true;
            this.lblErabiltzailea.Location = new System.Drawing.Point(30, 25);
            this.lblErabiltzailea.Name = "lblErabiltzailea";
            this.lblErabiltzailea.Size = new System.Drawing.Size(100, 13);
            this.lblErabiltzailea.Text = "Erabiltzailea:";

            // lblPasahitza
            this.lblPasahitza.AutoSize = true;
            this.lblPasahitza.Location = new System.Drawing.Point(30, 65);
            this.lblPasahitza.Name = "lblPasahitza";
            this.lblPasahitza.Size = new System.Drawing.Size(70, 13);
            this.lblPasahitza.Text = "Pasahitza:";

            // txtErabiltzailea
            this.txtErabiltzailea.Location = new System.Drawing.Point(140, 22);
            this.txtErabiltzailea.Name = "txtErabiltzailea";
            this.txtErabiltzailea.Size = new System.Drawing.Size(120, 20);

            // txtPasahitza
            this.txtPasahitza.Location = new System.Drawing.Point(140, 62);
            this.txtPasahitza.Name = "txtPasahitza";
            this.txtPasahitza.Size = new System.Drawing.Size(120, 20);
            this.txtPasahitza.PasswordChar = '*';

            // btnSaioaHasi
            this.btnSaioaHasi.Location = new System.Drawing.Point(140, 100);
            this.btnSaioaHasi.Name = "btnSaioaHasi";
            this.btnSaioaHasi.Size = new System.Drawing.Size(120, 23);
            this.btnSaioaHasi.Text = "Saioa hasi";
            this.btnSaioaHasi.Click += new System.EventHandler(this.btnSaioaHasi_Click);

            // login
            this.ClientSize = new System.Drawing.Size(300, 150);
            this.Controls.Add(this.lblErabiltzailea);
            this.Controls.Add(this.lblPasahitza);
            this.Controls.Add(this.txtErabiltzailea);
            this.Controls.Add(this.txtPasahitza);
            this.Controls.Add(this.btnSaioaHasi);
            this.Name = "login";
            this.Text = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}