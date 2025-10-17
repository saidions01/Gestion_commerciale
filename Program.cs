using System;
using DAO_GestionCommerciale.modele;
using DAO_GestionCommerciale.dao;
using System.Collections.Generic;

namespace DAO_GestionCommerciale
{
    class Program
    {
        static void Main(string[] args)
        {
            int choix;
            do
            {
                Console.WriteLine("\n=== MENU GESTION COMMERCIALE ===");
                Console.WriteLine("1. Gérer les catégories");
                Console.WriteLine("2. Gérer les produits");
                Console.WriteLine("3. Gérer les clients");
                Console.WriteLine("4. Gérer les commandes");
                Console.WriteLine("0. Quitter");
                Console.Write("Votre choix : ");
                choix = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (choix)
                {
                    case 1:
                        MenuCategorie();
                        break;
                    case 2:
                        MenuProduit();
                        break;
                    case 3:
                        MenuClient();
                        break;
                    case 4:
                        MenuCommande();
                        break;
                    case 0:
                        Console.WriteLine(" Fin du programme !");
                        break;
                    default:
                        Console.WriteLine(" Choix invalide !");
                        break;
                }

            } while (choix != 0);
        }

        // ========== MENU CATÉGORIE ==========
        static void MenuCategorie()
        {
            int choix;
            do
            {
                Console.WriteLine("\n--- GESTION DES CATÉGORIES ---");
                Console.WriteLine("1. Lister les catégories");
                Console.WriteLine("2. Ajouter une catégorie");
                Console.WriteLine("3. Rechercher par ID");
                Console.WriteLine("0. Retour");
                Console.Write("Choix : ");
                choix = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (choix)
                {
                    case 1:
                        foreach (var c in CategorieDAO.Lister())
                            Console.WriteLine(c);
                        break;

                    case 2:
                        Console.Write("Nom de la catégorie : ");
                        string nomCat = Console.ReadLine();
                        CategorieDAO.Ajouter(new Categorie(0, nomCat));
                        Console.WriteLine(" Catégorie ajoutée !");
                        break;

                    case 3:
                        Console.Write("ID à rechercher : ");
                        int idC = int.Parse(Console.ReadLine());
                        var cat = CategorieDAO.RechercherParId(idC);
                        Console.WriteLine(cat != null ? cat.ToString() : " Catégorie non trouvée.");
                        break;
                }
            } while (choix != 0);
        }

        // ========== MENU PRODUIT ==========
        static void MenuProduit()
        {
            int choix;
            do
            {
                Console.WriteLine("\n--- GESTION DES PRODUITS ---");
                Console.WriteLine("1. Lister les produits");
                Console.WriteLine("2. Ajouter un produit");
                Console.WriteLine("3. Rechercher par ID");
                Console.WriteLine("0. Retour");
                Console.Write("Choix : ");
                choix = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (choix)
                {
                    case 1:
                        foreach (var p in ProduitDAO.Lister())
                            Console.WriteLine(p);
                        break;

                    case 2:
                        Console.Write("Nom du produit : ");
                        string nom = Console.ReadLine();
                        Console.Write("Prix : ");
                        double prix = double.Parse(Console.ReadLine());
                        Console.Write("ID Catégorie : ");
                        int idCat = int.Parse(Console.ReadLine());
                        ProduitDAO.Ajouter(new Produit(0, nom, prix, idCat));
                        Console.WriteLine(" Produit ajouté !");
                        break;

                    case 3:
                        Console.Write("ID à rechercher : ");
                        int idP = int.Parse(Console.ReadLine());
                        var prod = ProduitDAO.RechercherParId(idP);
                        Console.WriteLine(prod != null ? prod.ToString() : "❌ Produit non trouvé.");
                        break;
                }
            } while (choix != 0);
        }

        // ========== MENU CLIENT ==========
        static void MenuClient()
        {
            int choix;
            do
            {
                Console.WriteLine("\n--- GESTION DES CLIENTS ---");
                Console.WriteLine("1. Lister les clients");
                Console.WriteLine("2. Ajouter un client");
                Console.WriteLine("3. Rechercher par ID");
                Console.WriteLine("0. Retour");
                Console.Write("Choix : ");
                choix = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (choix)
                {
                    case 1:
                        foreach (var c in ClientDAO.Lister())
                            Console.WriteLine(c);
                        break;

                    case 2:
                        Console.Write("Nom : ");
                        string nom = Console.ReadLine();
                        Console.Write("Email : ");
                        string email = Console.ReadLine();
                        ClientDAO.Ajouter(new Client(0, nom, email));
                        Console.WriteLine(" Client ajouté !");
                        break;

                    case 3:
                        Console.Write("ID à rechercher : ");
                        int idC = int.Parse(Console.ReadLine());
                        var client = ClientDAO.RechercherParId(idC);
                        Console.WriteLine(client != null ? client.ToString() : "❌ Client non trouvé.");
                        break;
                }
            } while (choix != 0);
        }

        // ========== MENU COMMANDE ==========
        static void MenuCommande()
        {
            int choix;
            do
            {
                Console.WriteLine("\n--- GESTION DES COMMANDES ---");
                Console.WriteLine("1. Lister les commandes");
                Console.WriteLine("2. Ajouter une commande");
                Console.WriteLine("3. Rechercher par ID");
                Console.WriteLine("0. Retour");
                Console.Write("Choix : ");
                choix = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (choix)
                {
                    case 1:
                        foreach (var c in CommandeDAO.Lister())
                            Console.WriteLine(c);
                        break;

                    case 2:
                        Console.Write("ID du client : ");
                        int idClient = int.Parse(Console.ReadLine());
                        CommandeDAO.Ajouter(new Commande(0, DateTime.Now, idClient));
                        Console.WriteLine(" Commande ajoutée !");
                        break;

                    case 3:
                        Console.Write("ID commande : ");
                        int idCmd = int.Parse(Console.ReadLine());
                        var cmd = CommandeDAO.RechercherParId(idCmd);
                        Console.WriteLine(cmd != null ? cmd.ToString() : " Commande non trouvée.");
                        break;
                }
            } while (choix != 0);
        }
    }
}
