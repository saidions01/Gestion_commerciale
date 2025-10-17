namespace DAO_GestionCommerciale.modele
{
    public class Categorie
    {
        public int Id { get; set; }
        public string Nom { get; set; }

        public Categorie() {}
        public Categorie(int id, string nom)
        {
            Id = id;
            Nom = nom;
        }

        public override string ToString()
        {
            return $"[{Id}] {Nom}";
        }
    }
}
