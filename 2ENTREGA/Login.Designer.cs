namespace _2ENTREGA
{
    partial class Login
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtErabiltzailea;
        private System.Windows.Forms.TextBox txtPasahitza;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblErabiltzailea;
        private System.Windows.Forms.Label lblPasahitza;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtErabiltzailea = new System.Windows.Forms.TextBox();
            this.txtPasahitza = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblErabiltzailea = new System.Windows.Forms.Label();
            this.lblPasahitza = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblErabiltzailea
            this.lblErabiltzailea.AutoSize = true;
            this.lblErabiltzailea.Location = new System.Drawing.Point(50, 50);
            this.lblErabiltzailea.Name = "lblErabiltzailea";
            this.lblErabiltzailea.Size = new System.Drawing.Size(80, 13);
            this.lblErabiltzailea.Text = "Erabiltzailea:";
             
            // txtErabiltzailea
            this.txtErabiltzailea.Location = new System.Drawing.Point(150, 47);
            this.txtErabiltzailea.Name = "txtErabiltzailea";
            this.txtErabiltzailea.Size = new System.Drawing.Size(200, 20);
             
            // lblPasahitza
            this.lblPasahitza.AutoSize = true;
            this.lblPasahitza.Location = new System.Drawing.Point(50, 100);
            this.lblPasahitza.Name = "lblPasahitza";
            this.lblPasahitza.Size = new System.Drawing.Size(60, 13);
            this.lblPasahitza.Text = "Pasahitza:";
             
            // txtPasahitza
            this.txtPasahitza.Location = new System.Drawing.Point(150, 97);
            this.txtPasahitza.Name = "txtPasahitza";
            this.txtPasahitza.Size = new System.Drawing.Size(200, 20);
            this.txtPasahitza.UseSystemPasswordChar = true;
            
            // btnLogin
            this.btnLogin.Location = new System.Drawing.Point(150, 150);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(100, 30);
            this.btnLogin.Text = "Sartu";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
             
            // Login
            this.ClientSize = new System.Drawing.Size(400, 250);
            this.Controls.Add(this.lblErabiltzailea);
            this.Controls.Add(this.txtErabiltzailea);
            this.Controls.Add(this.lblPasahitza);
            this.Controls.Add(this.txtPasahitza);
            this.Controls.Add(this.btnLogin);
            this.Name = "Login";
            this.Text = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
