using MySql.Data.MySqlClient;

namespace DAO_GestionCommerciale.dao
{
    public class Connexion
    {
        private static string connectionString = "Server=localhost;Database=gestion_commerciale;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            conn.Open();
            return conn;
        }
    }
}
