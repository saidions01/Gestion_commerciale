using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using DAO_GestionCommerciale.modele;

namespace DAO_GestionCommerciale.dao
{
    public class ProduitDAO
    {
        public static void Ajouter(Produit p)
        {
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "INSERT INTO produit (nom, prix, id_categorie) VALUES (@nom, @prix, @id_categorie)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nom", p.Nom);
                cmd.Parameters.AddWithValue("@prix", p.Prix);
                cmd.Parameters.AddWithValue("@id_categorie", p.IdCategorie);
                cmd.ExecuteNonQuery();
            }
        }

        public static List<Produit> Lister()
        {
            List<Produit> produits = new List<Produit>();
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "SELECT * FROM produit";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    produits.Add(new Produit(reader.GetInt32("id"), reader.GetString("nom"),
                                             reader.GetDouble("prix"), reader.GetInt32("id_categorie")));
                }
            }
            return produits;
        }

        public static Produit RechercherParId(int id)
        {
            Produit p = null;
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "SELECT * FROM produit WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    p = new Produit(reader.GetInt32("id"), reader.GetString("nom"),
                                    reader.GetDouble("prix"), reader.GetInt32("id_categorie"));
                }
            }
            return p;
        }
    }
}
