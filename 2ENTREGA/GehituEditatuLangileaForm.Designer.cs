using System;
using System.Windows.Forms;

namespace _2ENTREGA
{ 
partial class GehituEditatuLangileaForm
{
    private System.ComponentModel.IContainer components = null;
    private TextBox txtIzena;
    private TextBox txtAbizena;
    private TextBox txtEmail;
    private TextBox txtErabiltzaileId;
    private Button btnOK;
    private Button btnCancel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.txtIzena = new TextBox() { Location = new System.Drawing.Point(120, 15), Width = 200 };
        this.txtAbizena = new TextBox() { Location = new System.Drawing.Point(120, 45), Width = 200 };
        this.txtEmail = new TextBox() { Location = new System.Drawing.Point(120, 75), Width = 200 };
        this.txtErabiltzaileId = new TextBox() { Location = new System.Drawing.Point(120, 105), Width = 200 };
        this.btnOK = new Button() { Location = new System.Drawing.Point(120, 140), Text = "Onartu", Width = 90 };
        this.btnCancel = new Button() { Location = new System.Drawing.Point(230, 140), Text = "Utzi", Width = 90 };

        this.btnOK.Click += new EventHandler(this.btnOK_Click);
        this.btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

        this.ClientSize = new System.Drawing.Size(350, 190);
        this.Controls.Add(new Label() { Text = "Izena:", Location = new System.Drawing.Point(20, 18) });
        this.Controls.Add(txtIzena);
        this.Controls.Add(new Label() { Text = "Abizena:", Location = new System.Drawing.Point(20, 48) });
        this.Controls.Add(txtAbizena);
        this.Controls.Add(new Label() { Text = "Email:", Location = new System.Drawing.Point(20, 78) });
        this.Controls.Add(txtEmail);
        this.Controls.Add(new Label() { Text = "Erabiltzaile ID:", Location = new System.Drawing.Point(20, 108) });
        this.Controls.Add(txtErabiltzaileId);
        this.Controls.Add(btnOK);
        this.Controls.Add(btnCancel);
        this.Text = "Gehitu / Eguneratu Langilea";
    }
}
}

