using MySql.Data.MySqlClient;
using System;
using System.Data.SqlClient;

namespace _2ENTREGA
{
    internal class DatabaseConnection
    {
        // Parametroak
        private string host = "localhost";
        private string datuBasea = "kudeaketa";
        private string erabiltzaileaDB = "root";
        private string pasahitzaDB = "abc123ABC";
        private MySqlConnection konexioa;

        // Konstruktorea: konexioa sortzen du
        public DatabaseConnection()
        {
            string konexioKatea = $"Server={host};Database={datuBasea};User ID={erabiltzaileaDB};Password={pasahitzaDB};";
            konexioa = new MySqlConnection(konexioKatea);
        }

        // Konexioa ireki
        public bool IrekiKonexioa()
        {
            try
            {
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
            if (konexioa.State == System.Data.ConnectionState.Open)
            {
                konexioa.Close();
            }
        }

        // Login metodoa
        public bool Login(string erabiltzailea, string pasahitza)
        {
            bool ondo = false;

            try
            {
                if (!IrekiKonexioa())
                    return false;

                string query = "SELECT COUNT(*) FROM erabiltzaileak WHERE erabiltzaile_izena=@erabiltzailea AND pasahitza=@pasahitza";
                MySqlCommand cmd = new MySqlCommand(query, konexioa);
                cmd.Parameters.AddWithValue("@erabiltzailea", erabiltzailea);
                cmd.Parameters.AddWithValue("@pasahitza", pasahitza);

                int emaitza = Convert.ToInt32(cmd.ExecuteScalar());
                if (emaitza > 0)
                    ondo = true;

                ItxiKonexioa();
            }
            catch (Exception e)
            {
                Console.WriteLine("Errorea login-ean: " + e.Message);
            }

            return ondo;
        }
    }
}
