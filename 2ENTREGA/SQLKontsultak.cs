using MySql.Data.MySqlClient;
using System.Data;

namespace _2ENTREGA
{
    public class SQLKontsultak
    {
        private DatabaseConnection db;

        public SQLKontsultak()
        {
            db = new DatabaseConnection();
        }

        // ERABILTZAILEAK
        public DataTable GetErabiltzaileak(bool ezabatuta = false)
        {
            db.Open();
            string query = "SELECT * FROM erabiltzaileak WHERE ezabatu=@ezabatu";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@ezabatu", ezabatuta);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            db.Close();
            return dt;
        }

        public bool CheckLogin(string erabiltzailea, string pasahitza)
        {
            db.Open();
            string query = "SELECT COUNT(*) FROM erabiltzaileak WHERE erabiltzaile_izena=@erabiltzaile AND pasahitza=@pasahitza AND ezabatu=0";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@erabiltzaile", erabiltzailea);
            cmd.Parameters.AddWithValue("@pasahitza", pasahitza);
            int count = int.Parse(cmd.ExecuteScalar().ToString());
            db.Close();
            return count == 1;
        }

        public void AddErabiltzailea(int id_langilea, string erabiltzaile_izena, string pasahitza)
        {
            db.Open();
            string query = "INSERT INTO erabiltzaileak (id_langilea, erabiltzaile_izena, pasahitza, ezabatu) VALUES (@id_langilea, @erabiltzaile_izena, @pasahitza, 0)";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@id_langilea", id_langilea);
            cmd.Parameters.AddWithValue("@erabiltzaile_izena", erabiltzaile_izena);
            cmd.Parameters.AddWithValue("@pasahitza", pasahitza);
            cmd.ExecuteNonQuery();
            db.Close();
        }

        public void UpdateErabiltzailea(int id, int id_langilea, string erabiltzaile_izena, string pasahitza)
        {
            db.Open();
            string query = "UPDATE erabiltzaileak SET id_langilea=@id_langilea, erabiltzaile_izena=@erabiltzaile_izena, pasahitza=@pasahitza WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@id_langilea", id_langilea);
            cmd.Parameters.AddWithValue("@erabiltzaile_izena", erabiltzaile_izena);
            cmd.Parameters.AddWithValue("@pasahitza", pasahitza);
            cmd.ExecuteNonQuery();
            db.Close();
        }

        public void SoftDeleteErabiltzailea(int id)
        {
            db.Open();
            string query = "UPDATE erabiltzaileak SET ezabatu=1 WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            db.Close();
        }

        public void HardDeleteErabiltzailea(int id)
        {
            db.Open();
            string query = "DELETE FROM erabiltzaileak WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            db.Close();
        }

        public void RecoverErabiltzailea(int id)
        {
            db.Open();
            string query = "UPDATE erabiltzaileak SET ezabatu=0 WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            db.Close();
        }

        // LANGILEAK
        public DataTable GetLangileak(bool ezabatuta = false)
        {
            db.Open();
            string query = "SELECT * FROM langileak WHERE ezabatu=@ezabatu";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@ezabatu", ezabatuta);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            db.Close();
            return dt;
        }

        public void AddLangilea(string izena, string abizena, string rol)
        {
            db.Open();
            string query = "INSERT INTO langileak (izena, abizena, rol, ezabatu) VALUES (@izena, @abizena, @rol, 0)";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@izena", izena);
            cmd.Parameters.AddWithValue("@abizena", abizena);
            cmd.Parameters.AddWithValue("@rol", rol);
            cmd.ExecuteNonQuery();
            db.Close();
        }

        public void UpdateLangilea(int id, string izena, string abizena, string rol)
        {
            db.Open();
            string query = "UPDATE langileak SET izena=@izena, abizena=@abizena, rol=@rol WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@izena", izena);
            cmd.Parameters.AddWithValue("@abizena", abizena);
            cmd.Parameters.AddWithValue("@rol", rol);
            cmd.ExecuteNonQuery();
            db.Close();
        }

        public void SoftDeleteLangilea(int id)
        {
            db.Open();
            string query = "UPDATE langileak SET ezabatu=1 WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            db.Close();
        }

        public void HardDeleteLangilea(int id)
        {
            db.Open();
            string query = "DELETE FROM langileak WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            db.Close();
        }

        public void RecoverLangilea(int id)
        {
            db.Open();
            string query = "UPDATE langileak SET ezabatu=0 WHERE id=@id";
            MySqlCommand cmd = new MySqlCommand(query, db.GetConnection());
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            db.Close();
        }
    }
}