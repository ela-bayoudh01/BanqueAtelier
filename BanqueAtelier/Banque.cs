using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanqueAtelier
{
    public class Banque
    {
        internal readonly List<Client> _clients = new();
        internal readonly List<Compte<int>> _comptes = new();

        public void AjouterClient(Client client)
        {
            if (client == null) throw new ArgumentNullException(nameof(client));
            _clients.Add(client);
            Console.WriteLine($"Client {client} ajouté.");
        }

        public void AjouterCompte(Compte<int> compte)
        {
            if (compte == null) throw new ArgumentNullException(nameof(compte));
            _comptes.Add(compte);
            Console.WriteLine($"Compte {compte.Numero} ajouté pour {compte.Titulaire}.");
        }

        public IEnumerable<Compte<int>> ObtenirComptesClient(int clientId)
        {
            return _comptes.Where(c => c.Titulaire.Id == clientId);
        }

        public Compte<int>? ChercherCompte(int numero)
        {
            return _comptes.FirstOrDefault(c => c.Numero.Equals(numero));
        }

        public void Virement(int numSource, int numDestination, decimal montant)
        {
            var source = ChercherCompte(numSource);
            var destination = ChercherCompte(numDestination);

            if (source == null || destination == null)
                throw new InvalidOperationException("Un des comptes n'existe pas.");

            source.Debiter(montant);
            destination.Crediter(montant);

            Console.WriteLine($"Virement de {montant:C} effectué de {numSource} vers {numDestination}.");
        }

        public IEnumerable<Compte<int>> ComptesAvecSoldeSuperieur(decimal montant)
        {
            return _comptes.Where(c => c.Solde > montant);
        }

        public void AfficherTousLesComptes()
        {
            if (!_comptes.Any())
            {
                Console.WriteLine("Aucun compte dans la banque.");
                return;
            }

            foreach (var compte in _comptes)
            {
                compte.AfficherDetails();
                Console.WriteLine("-----------------------------");
            }
        }
    }
}
