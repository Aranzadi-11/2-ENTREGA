using MySql.Data.MySqlClient;

namespace _2ENTREGA
{
    public class DatabaseConnection
    {
        private string host = "localhost";
        private string datuBasea = "kudeaketa";
        private string erabiltzaileaDB = "root";
        private string pasahitzaDB = "abc123ABC";
        private MySqlConnection connection;

        public DatabaseConnection()
        {
            var connectionString = $"Server={host};Database={datuBasea};Uid={erabiltzaileaDB};Pwd={pasahitzaDB};";
            connection = new MySqlConnection(connectionString);
        }

        public MySqlConnection GetConnection()
        {
            return connection;
        }

        public void Open()
        {
            if (connection.State == System.Data.ConnectionState.Closed)
                connection.Open();
        }

        public void Close()
        {
            if (connection.State == System.Data.ConnectionState.Open)
                connection.Close();
        }
    }
}