using System;

namespace DAO_GestionCommerciale.modele
{
    public class Commande
    {
        public int Id { get; set; }
        public DateTime DateCommande { get; set; }
        public int IdClient { get; set; }

        public Commande() { }

        public Commande(int id, DateTime dateCommande, int idClient)
        {
            Id = id;
            DateCommande = dateCommande;
            IdClient = idClient;
        }

        public override string ToString()
        {
            return $"[{Id}] Commande du {DateCommande.ToShortDateString()} (Client ID: {IdClient})";
        }
    }
}
