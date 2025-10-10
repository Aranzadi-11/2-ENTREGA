using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace _2ENTREGA
{
    public partial class LangileKudeaketa : Form
    {
        private DatabaseConnection db;

        public LangileKudeaketa()
        {
            InitializeComponent();
            db = new DatabaseConnection();
            KargatuLangileak();
        }

        private void KargatuLangileak()
        {
            // Agertzen ditugu deleted=0 direnak lehenik
            string query = "SELECT id, izena, abizena, rol, ezabatuta FROM langileak";
            DataTable dt = db.ExecuteSelect(query);
            dgvLangileak.DataSource = dt;
            // ez erakutsi kolumna teknikoak bezalako deleted bidezkoak ezeztatzeko edo ikuskapenerako soilik
            // baina utzi hemen datuak ikusi ahal izateko
        }

        private void btnGehitu_Click(object sender, EventArgs e)
        {
            // Erraza: dialog modal mini-insert (prompt) edo formulario bereizia. Hemen prompt erraza:
            using (GehituEditatuLangileaForm gehitu = new GehituEditatuLangileaForm())
            {
                if (gehitu.ShowDialog() == DialogResult.OK)
                {
                    Langilea n = gehitu.GetLangilea();
                    string q = "INSERT INTO langileak (izena, abizena, rol, ezabatuta) VALUES (@izena,@abizena,@rol, 0)";
                    MySqlParameter[] ps = {
                        new MySqlParameter("@izena", n.izena),
                        new MySqlParameter("@abizena", n.abizena),
                        new MySqlParameter("@rol", n.rol),
                    };
                    int af = db.ExecuteNonQuery(q, ps);
                    if (af > 0) KargatuLangileak();
                    else MessageBox.Show("Errorea gehitzean.");
                }
            }
        }

        private Langilea GetSelectedLangileaFromGrid()
        {
            if (dgvLangileak.CurrentRow == null) return null;
            try
            {
                var row = dgvLangileak.CurrentRow;
                Langilea l = new Langilea
                {
                    id = Convert.ToInt32(row.Cells["id"].Value),
                    izena = row.Cells["izena"].Value?.ToString(),
                    abizena = row.Cells["abizena"].Value?.ToString(),
                    rol = row.Cells["rol"].Value?.ToString(),
                    ezabatuta = Convert.ToInt32(row.Cells["ezabatuta"].Value) == 1
                };
                return l;
            }
            catch
            {
                return null;
            }
        }

        private void btnEguneratu_Click(object sender, EventArgs e)
        {
            Langilea sel = GetSelectedLangileaFromGrid();
            if (sel == null) { MessageBox.Show("Langilea aukeratu."); return; }

            using (GehituEditatuLangileaForm edit = new GehituEditatuLangileaForm(sel))
            {
                if (edit.ShowDialog() == DialogResult.OK)
                {
                    Langilea n = edit.GetLangilea();
                    string q = "UPDATE langileak SET izena=@izena, abizena=@abizena, rol=@rol WHERE id=@id";
                    MySqlParameter[] ps = {
                        new MySqlParameter("@izena", n.izena),
                        new MySqlParameter("@abizena", n.abizena),
                        new MySqlParameter("@rol", n.rol),
                        new MySqlParameter("@id", n.id)
                    };
                    int af = db.ExecuteNonQuery(q, ps);
                    if (af > 0) KargatuLangileak();
                    else MessageBox.Show("Errorea eguneratzean.");
                }
            }
        }

        private void btnSoftEzabatu_Click(object sender, EventArgs e)
        {
            Langilea sel = GetSelectedLangileaFromGrid();
            if (sel == null) { MessageBox.Show("Langilea aukeratu."); return; }
            if (sel.ezabatuta) { MessageBox.Show("Jadanik soft-ezabatuta dago."); return; }

            if (MessageBox.Show("Benetan egin nahi duzu soft-ezabatzea?", "Konfirmatu", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string q = "UPDATE langileak SET ezabatuta=1 WHERE id=@id";
                int af = db.ExecuteNonQuery(q, new MySqlParameter("@id", sel.id));
                if (af > 0) KargatuLangileak();
            }
        }

        private void btnHardEzabatu_Click(object sender, EventArgs e)
        {
            Langilea sel = GetSelectedLangileaFromGrid();
            if (sel == null) { MessageBox.Show("Langilea aukeratu."); return; }

            if (MessageBox.Show("Ezabatze hau betikoa izango da (langilea eta lotutako erabiltzailea). Jarraitu?", "Kontuz", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Hard delete: bai langile-tik bai erabiltzaile-tik
                // Hemen transakzio txiki bat erabilita
                string deleteLangile = "DELETE FROM langileak WHERE id=@id";
                int af1 = 0;
                try
                {
                    // Ireki konekzioa eta hasi transakzioa
                    if (!db.IrekiKonexioa()) { MessageBox.Show("Konexio errorea."); return; }
                    using (MySqlCommand cmd = db.GetConnection().CreateCommand())
                    {
                        var trans = cmd.Connection.BeginTransaction();
                        cmd.Transaction = trans;
                        try
                        {
                            // 1) hartu erabiltzaile_id
                            int? erzId = sel.ErabiltzaileId;
                            cmd.CommandText = "DELETE FROM langileak WHERE id=@id";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@id", sel.Id);
                            af1 = cmd.ExecuteNonQuery();

                            if (erzId.HasValue)
                            {
                                // 2) borratu erabiltzailea bakarrik baldin eta beste loturarik ez badago
                                // Kontatu langile kopurua erabiltzailearekin
                                cmd.CommandText = "SELECT COUNT(*) FROM langileak WHERE erabiltzaile_id=@erzId";
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@erzId", erzId.Value);
                                long count = Convert.ToInt64(cmd.ExecuteScalar());

                                // Orain, count==0 => ez dago langilerik bestearekin, har dezagun ezaugarri gisa : ezabatu erabiltzailea
                                if (count == 0)
                                {
                                    cmd.CommandText = "DELETE FROM erabiltzaileak WHERE id=@erzId";
                                    cmd.Parameters.Clear();
                                    cmd.Parameters.AddWithValue("@erzId", erzId.Value);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            trans.Commit();
                            MessageBox.Show("Ezabatua egin da.");
                        }
                        catch (Exception exTx)
                        {
                            trans.Rollback();
                            MessageBox.Show("Errorea transakzioan: " + exTx.Message);
                        }
                        finally
                        {
                            db.ItxiKonexioa();
                        }
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show("Errorea: " + e.Message);
                }
                finally
                {
                    KargatuLangileak();
                }
            }
        }
    }