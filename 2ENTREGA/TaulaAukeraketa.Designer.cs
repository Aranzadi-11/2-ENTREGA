using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _2ENTREGA
{
    partial class TaulaAukeraketa
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnLangileak;
        private Button btnErabiltzaileak;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnLangileak = new System.Windows.Forms.Button();
            this.btnErabiltzaileak = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // btnLangileak
            this.btnLangileak.Location = new System.Drawing.Point(50, 30);
            this.btnLangileak.Name = "btnLangileak";
            this.btnLangileak.Size = new System.Drawing.Size(200, 50);
            this.btnLangileak.Text = "Langileak editatu";
            this.btnLangileak.Click += new EventHandler(this.btnLangileak_Click);
            // btnErabiltzaileak
            this.btnErabiltzaileak.Location = new System.Drawing.Point(50, 100);
            this.btnErabiltzaileak.Name = "btnErabiltzaileak";
            this.btnErabiltzaileak.Size = new System.Drawing.Size(200, 50);
            this.btnErabiltzaileak.Text = "Erabiltzaileak editatu";
            this.btnErabiltzaileak.Click += new EventHandler(this.btnErabiltzaileak_Click);
            // TaulaAukeraketa
            this.ClientSize = new System.Drawing.Size(300, 200);
            this.Controls.Add(this.btnLangileak);
            this.Controls.Add(this.btnErabiltzaileak);
            this.Name = "TaulaAukeraketa";
            this.Text = "Aukeratu taula";
            this.ResumeLayout(false);
        }
    }
}