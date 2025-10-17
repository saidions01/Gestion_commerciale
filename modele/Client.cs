namespace DAO_GestionCommerciale.modele
{
    public class Client
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Email { get; set; }

        public Client() { }

        public Client(int id, string nom, string email)
        {
            Id = id;
            Nom = nom;
            Email = email;
        }

        public override string ToString()
        {
            return $"[{Id}] {Nom} - {Email}";
        }
    }
}
