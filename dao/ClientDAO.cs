using System.Collections.Generic;
using MySql.Data.MySqlClient;
using DAO_GestionCommerciale.modele;

namespace DAO_GestionCommerciale.dao
{
    public class ClientDAO
    {
        public static void Ajouter(Client c)
        {
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "INSERT INTO client (nom, email) VALUES (@nom, @email)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nom", c.Nom);
                cmd.Parameters.AddWithValue("@email", c.Email);
                cmd.ExecuteNonQuery();
            }
        }

        public static List<Client> Lister()
        {
            List<Client> clients = new List<Client>();
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "SELECT * FROM client";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    clients.Add(new Client(reader.GetInt32("id"), reader.GetString("nom"), reader.GetString("email")));
                }
            }
            return clients;
        }

        public static Client RechercherParId(int id)
        {
            Client client = null;
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "SELECT * FROM client WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    client = new Client(reader.GetInt32("id"), reader.GetString("nom"), reader.GetString("email"));
                }
            }
            return client;
        }
    }
}
