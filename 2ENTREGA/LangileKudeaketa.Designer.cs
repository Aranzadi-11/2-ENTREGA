using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _2ENTREGA
{
    partial class LangileKudeaketa
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvLangileak;
        private Button btnGehitu;
        private Button btnEguneratu;
        private Button btnSoftEzabatu;
        private Button btnHardEzabatu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvLangileak = new System.Windows.Forms.DataGridView();
            this.btnGehitu = new System.Windows.Forms.Button();
            this.btnEguneratu = new System.Windows.Forms.Button();
            this.btnSoftEzabatu = new System.Windows.Forms.Button();
            this.btnHardEzabatu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLangileak)).BeginInit();
            this.SuspendLayout();
            // dgvLangileak
            this.dgvLangileak.Location = new System.Drawing.Point(12, 12);
            this.dgvLangileak.Size = new System.Drawing.Size(660, 300);
            this.dgvLangileak.ReadOnly = true;
            this.dgvLangileak.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // btnGehitu
            this.btnGehitu.Location = new System.Drawing.Point(12, 330);
            this.btnGehitu.Size = new System.Drawing.Size(120, 30);
            this.btnGehitu.Text = "Gehitu";
            this.btnGehitu.Click += new EventHandler(this.btnGehitu_Click);
            // btnEguneratu
            this.btnEguneratu.Location = new System.Drawing.Point(150, 330);
            this.btnEguneratu.Size = new System.Drawing.Size(120, 30);
            this.btnEguneratu.Text = "Eguneratu";
            this.btnEguneratu.Click += new EventHandler(this.btnEguneratu_Click);
            // btnSoftEzabatu
            this.btnSoftEzabatu.Location = new System.Drawing.Point(288, 330);
            this.btnSoftEzabatu.Size = new System.Drawing.Size(140, 30);
            this.btnSoftEzabatu.Text = "Ezabatu (Soft)";
            this.btnSoftEzabatu.Click += new EventHandler(this.btnSoftEzabatu_Click);
            // btnHardEzabatu
            this.btnHardEzabatu.Location = new System.Drawing.Point(446, 330);
            this.btnHardEzabatu.Size = new System.Drawing.Size(140, 30);
            this.btnHardEzabatu.Text = "Ezabatu Betiko";
            this.btnHardEzabatu.Click += new EventHandler(this.btnHardEzabatu_Click);
            // Form
            this.ClientSize = new System.Drawing.Size(684, 381);
            this.Controls.Add(this.dgvLangileak);
            this.Controls.Add(this.btnGehitu);
            this.Controls.Add(this.btnEguneratu);
            this.Controls.Add(this.btnSoftEzabatu);
            this.Controls.Add(this.btnHardEzabatu);
            this.Name = "LangileKudeaketa";
            this.Text = "Langile Kudeaketa";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLangileak)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
