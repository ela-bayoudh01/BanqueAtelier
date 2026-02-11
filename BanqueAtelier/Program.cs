using System;
using System.Linq;

namespace BanqueAtelier
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Banque banque = new Banque();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Gestion Bancaire - Atelier POO Avancé ===");
                Console.WriteLine("1. Ajouter un client");
                Console.WriteLine("2. Ajouter un compte courant");
                Console.WriteLine("3. Ajouter un compte épargne");
                Console.WriteLine("4. Créditer un compte");
                Console.WriteLine("5. Débiter un compte");
                Console.WriteLine("6. Appliquer intérêts sur compte épargne");
                Console.WriteLine("7. Effectuer un virement");
                Console.WriteLine("8. Afficher tous les comptes");
                Console.WriteLine("9. Afficher comptes avec solde > montant");
                Console.WriteLine("10. Afficher solde total d'un client");
                Console.WriteLine("11. Afficher comptes triés par solde croissant");
                Console.WriteLine("0. Quitter");
                Console.Write("\nVotre choix : ");

                if (!int.TryParse(Console.ReadLine(), out int choix))
                {
                    Console.WriteLine("Choix invalide.");
                    Console.ReadKey();
                    continue;
                }

                switch (choix)
                {
                    case 1: AjouterClient(banque); break;
                    case 2: AjouterCompteCourant(banque); break;
                    case 3: AjouterCompteEpargne(banque); break;
                    case 4: Operation(banque, true); break;
                    case 5: Operation(banque, false); break;
                    case 6: AppliquerInterets(banque); break;
                    case 7: Virement(banque); break;
                    case 8: banque.AfficherTousLesComptes(); break;
                    case 9: ComptesSoldeSuperieur(banque); break;
                    case 10: SoldeClient(banque); break;
                    case 11: ComptesTriesParSolde(banque); break;
                    case 0:
                        Console.WriteLine("Au revoir !");
                        return;
                    default:
                        Console.WriteLine("Choix invalide.");
                        break;
                }

                Console.WriteLine("\nAppuyez sur une touche pour continuer...");
                Console.ReadKey();
            }
        }

        static void AjouterClient(Banque banque)
        {
            Console.Write("ID client : "); int id = int.Parse(Console.ReadLine());
            Console.Write("Nom : "); string nom = Console.ReadLine();
            Console.Write("Prénom : "); string prenom = Console.ReadLine();
            Console.Write("Date naissance (jj/mm/aaaa) : "); DateTime dn = DateTime.Parse(Console.ReadLine());

            var client = new Client(id, nom, prenom, dn);
            banque.AjouterClient(client);
        }

        static void AjouterCompteCourant(Banque banque)
        {
            Console.Write("Numéro compte : "); int num = int.Parse(Console.ReadLine());
            Console.Write("ID client : "); int idClient = int.Parse(Console.ReadLine());
            Console.Write("Solde initial : "); decimal solde = decimal.Parse(Console.ReadLine());

            var client = banque._clients.FirstOrDefault(c => c.Id == idClient);
            if (client == null) { Console.WriteLine("Client introuvable."); return; }

            var compte = new Compte<int>(num, client, solde);
            banque.AjouterCompte(compte);
        }

        static void AjouterCompteEpargne(Banque banque)
        {
            Console.Write("Numéro compte : "); int num = int.Parse(Console.ReadLine());
            Console.Write("ID client : "); int idClient = int.Parse(Console.ReadLine());
            Console.Write("Solde initial : "); decimal solde = decimal.Parse(Console.ReadLine());
            Console.Write("Taux intérêt (ex 0.02 pour 2%) : "); decimal taux = decimal.Parse(Console.ReadLine());

            var client = banque._clients.FirstOrDefault(c => c.Id == idClient);
            if (client == null) { Console.WriteLine("Client introuvable."); return; }

            var compte = new CompteEpargne(num, client, solde, taux);
            banque.AjouterCompte(compte);
        }

        static void Operation(Banque banque, bool estCredit)
        {
            Console.Write("Numéro compte : "); int num = int.Parse(Console.ReadLine());
            Console.Write("Montant : "); decimal m = decimal.Parse(Console.ReadLine());

            var compte = banque.ChercherCompte(num);
            if (compte == null) { Console.WriteLine("Compte introuvable."); return; }

            try
            {
                if (estCredit) compte.Crediter(m);
                else compte.Debiter(m);
                Console.WriteLine("Opération réussie.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
            }
        }

        static void AppliquerInterets(Banque banque)
        {
            Console.Write("Numéro compte épargne : "); int num = int.Parse(Console.ReadLine());
            var compte = banque.ChercherCompte(num) as CompteEpargne;

            if (compte == null)
            {
                Console.WriteLine("Compte épargne introuvable.");
                return;
            }

            compte.AppliquerInterets();
            Console.WriteLine("Intérêts appliqués.");
        }

        static void Virement(Banque banque)
        {
            Console.Write("Numéro source : "); int src = int.Parse(Console.ReadLine());
            Console.Write("Numéro destination : "); int dest = int.Parse(Console.ReadLine());
            Console.Write("Montant : "); decimal m = decimal.Parse(Console.ReadLine());

            try
            {
                banque.Virement(src, dest, m);
                Console.WriteLine("Virement effectué.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur : {ex.Message}");
            }
        }

        static void ComptesSoldeSuperieur(Banque banque)
        {
            Console.Write("Seuil minimum : "); decimal seuil = decimal.Parse(Console.ReadLine());
            var resultat = banque.ComptesAvecSoldeSuperieur(seuil);

            Console.WriteLine($"\nComptes avec solde > {seuil:C} :");
            foreach (var c in resultat)
            {
                c.AfficherDetails();
            }
        }

        static void SoldeClient(Banque banque)
        {
            Console.Write("ID client : "); int id = int.Parse(Console.ReadLine());
            var comptes = banque.ObtenirComptesClient(id);
            decimal total = comptes.SoldeTotal();

            Console.WriteLine($"Solde total du client {id} : {total:C}");
        }

        static void ComptesTriesParSolde(Banque banque)
        {
            var tous = banque._comptes.OrderBy(c => c.Solde);
            Console.WriteLine("\nComptes triés par solde croissant :");
            foreach (var c in tous)
            {
                c.AfficherDetails();
            }
        }
    }
}