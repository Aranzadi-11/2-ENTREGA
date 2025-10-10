using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace _2ENTREGA
{
    internal class DatabaseConnection
    {
        // Konfigurazioak (aldatu behar izanez gero hemen)
        private string host = "localhost";
        private string datuBasea = "kudeaketa";
        private string erabiltzaileaDB = "root";
        private string pasahitzaDB = "abc123ABC";

        // MySQL konexioa
        private MySqlConnection konexioa;

        // Konstruktorea: konexio-katea sortzen du
        public DatabaseConnection()
        {
            string konexioKatea = $"Server={host};Database={datuBasea};User ID={erabiltzaileaDB};Password={pasahitzaDB};";
            konexioa = new MySqlConnection(konexioKatea);
        }

        // Konexioa ireki (publikoa, transakzioetarako erabil daiteke)
        public bool IrekiKonexioa()
        {
            try
            {
                if (konexioa == null)
                {
                    string konexioKatea = $"Server={host};Database={datuBasea};User ID={erabiltzaileaDB};Password={pasahitzaDB};";
                    konexioa = new MySqlConnection(konexioKatea);
                }

                if (konexioa.State != ConnectionState.Open)
                    konexioa.Open();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine("Errorea konexioa irekitzean: " + e.Message);
                return false;
            }
        }

        // Konexioa itxi
        public void ItxiKonexioa()
        {
            try
            {
                if (konexioa != null && konexioa.State == ConnectionState.Open)
                {
                    konexioa.Close();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Errorea konexioa itxiterakoan: " + e.Message);
            }
        }

        // GetConnection: konexioa eskuragarri utzi transakzioetarako
        public MySqlConnection GetConnection()
        {
            return konexioa;
        }

        // Execute query that returns a DataTable
        public DataTable ExecuteSelect(string query, params MySqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                if (!IrekiKonexioa()) return dt;

                using (MySqlCommand cmd = new MySqlCommand(query, konexioa))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Errorea ExecuteSelect-en: " + e.Message);
            }
            finally
            {
                ItxiKonexioa();
            }
            return dt;
        }

        // Execute non-query (INSERT, UPDATE, DELETE)
        public int ExecuteNonQuery(string query, params MySqlParameter[] parameters)
        {
            int affected = 0;
            try
            {
                if (!IrekiKonexioa()) return affected;

                using (MySqlCommand cmd = new MySqlCommand(query, konexioa))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    affected = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Errorea ExecuteNonQuery-n: " + e.Message);
            }
            finally
            {
                ItxiKonexioa();
            }
            return affected;
        }

        // Execute scalar (adibidez: COUNT(*))
        public object ExecuteScalar(string query, params MySqlParameter[] parameters)
        {
            object result = null;
            try
            {
                if (!IrekiKonexioa()) return result;

                using (MySqlCommand cmd = new MySqlCommand(query, konexioa))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    result = cmd.ExecuteScalar();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Errorea ExecuteScalar-en: " + e.Message);
            }
            finally
            {
                ItxiKonexioa();
            }
            return result;
        }

        // Login metodo erraza (egon zure lehengo Login-ekin bat datorrela ziurtatu)
        public bool Login(string erabiltzailea, string pasahitza)
        {
            bool ondo = false;
            try
            {
                if (!IrekiKonexioa()) return false;

                string query = "SELECT COUNT(*) FROM erabiltzaileak WHERE erabiltzaile_izena=@erabiltzailea AND pasahitza=@pasahitza";
                using (MySqlCommand cmd = new MySqlCommand(query, konexioa))
                {
                    cmd.Parameters.AddWithValue("@erabiltzailea", erabiltzailea);
                    cmd.Parameters.AddWithValue("@pasahitza", pasahitza);

                    object res = cmd.ExecuteScalar();
                    int emaitza = 0;
                    if (res != null && int.TryParse(res.ToString(), out emaitza))
                    {
                        if (emaitza > 0) ondo = true;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Errorea login-ean: " + e.Message);
            }
            finally
            {
                ItxiKonexioa();
            }
            return ondo;
        }
    }
}
