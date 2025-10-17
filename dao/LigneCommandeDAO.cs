using System.Collections.Generic;
using MySql.Data.MySqlClient;
using DAO_GestionCommerciale.modele;

namespace DAO_GestionCommerciale.dao
{
    public class LigneCommandeDAO
    {
        public static void Ajouter(LigneCommande l)
        {
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "INSERT INTO ligne_commande (id_commande, id_produit, quantite) VALUES (@id_commande, @id_produit, @quantite)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id_commande", l.IdCommande);
                cmd.Parameters.AddWithValue("@id_produit", l.IdProduit);
                cmd.Parameters.AddWithValue("@quantite", l.Quantite);
                cmd.ExecuteNonQuery();
            }
        }

        public static List<LigneCommande> Lister()
        {
            List<LigneCommande> lignes = new List<LigneCommande>();
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "SELECT * FROM ligne_commande";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lignes.Add(new LigneCommande(reader.GetInt32("id"), reader.GetInt32("id_commande"),
                                                 reader.GetInt32("id_produit"), reader.GetInt32("quantite")));
                }
            }
            return lignes;
        }

        public static LigneCommande RechercherParId(int id)
        {
            LigneCommande ligne = null;
            using (MySqlConnection conn = Connexion.GetConnection())
            {
                string sql = "SELECT * FROM ligne_commande WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    ligne = new LigneCommande(reader.GetInt32("id"), reader.GetInt32("id_commande"),
                                              reader.GetInt32("id_produit"), reader.GetInt32("quantite"));
                }
            }
            return ligne;
        }
    }
}
