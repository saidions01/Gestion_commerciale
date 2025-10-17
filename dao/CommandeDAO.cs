using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using DAO_GestionCommerciale.modele;

namespace DAO_GestionCommerciale.dao
{
    public class CommandeDAO
    {
        public static void Ajouter(Commande c)
        {
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "INSERT INTO commande (date_commande, id_client) VALUES (@date, @id_client)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@date", c.DateCommande);
                cmd.Parameters.AddWithValue("@id_client", c.IdClient);
                cmd.ExecuteNonQuery();
            }
        }

        public static List<Commande> Lister()
        {
            List<Commande> commandes = new List<Commande>();
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "SELECT * FROM commande";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    commandes.Add(new Commande(reader.GetInt32("id"), reader.GetDateTime("date_commande"), reader.GetInt32("id_client")));
                }
            }
            return commandes;
        }

        public static Commande RechercherParId(int id)
        {
            Commande commande = null;
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "SELECT * FROM commande WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    commande = new Commande(reader.GetInt32("id"), reader.GetDateTime("date_commande"), reader.GetInt32("id_client"));
                }
            }
            return commande;
        }
    }
}
