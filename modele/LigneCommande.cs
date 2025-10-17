namespace DAO_GestionCommerciale.modele
{
    public class LigneCommande
    {
        public int Id { get; set; }
        public int IdCommande { get; set; }
        public int IdProduit { get; set; }
        public int Quantite { get; set; }

        public LigneCommande() { }

        public LigneCommande(int id, int idCommande, int idProduit, int quantite)
        {
            Id = id;
            IdCommande = idCommande;
            IdProduit = idProduit;
            Quantite = quantite;
        }

        public override string ToString()
        {
            return $"[{Id}] Commande: {IdCommande} | Produit: {IdProduit} | Quantité: {Quantite}";
        }
    }
}
