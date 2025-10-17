namespace DAO_GestionCommerciale.modele
{
    public class Produit
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public double Prix { get; set; }
        public int IdCategorie { get; set; }

        public Produit() { }

        public Produit(int id, string nom, double prix, int idCategorie)
        {
            Id = id;
            Nom = nom;
            Prix = prix;
            IdCategorie = idCategorie;
        }

        public override string ToString()
        {
            return $"[{Id}] {Nom} - {Prix} TND (Catégorie ID: {IdCategorie})";
        }
    }
}
