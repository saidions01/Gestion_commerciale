using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using DAO_GestionCommerciale.modele;

namespace DAO_GestionCommerciale.dao
{
    public class CategorieDAO
    {
        public static void Ajouter(Categorie cat)
        {
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "INSERT INTO categorie (nom) VALUES (@nom)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nom", cat.Nom);
                cmd.ExecuteNonQuery();
            }
        }

        public static List<Categorie> Lister()
        {
            List<Categorie> categories = new List<Categorie>();
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "SELECT * FROM categorie";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    categories.Add(new Categorie(reader.GetInt32("id"), reader.GetString("nom")));
                }
            }
            return categories;
        }

        public static Categorie RechercherParId(int id)
        {
            Categorie cat = null;
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "SELECT * FROM categorie WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    cat = new Categorie(reader.GetInt32("id"), reader.GetString("nom"));
                }
            }
            return cat;
        }
    }
}
