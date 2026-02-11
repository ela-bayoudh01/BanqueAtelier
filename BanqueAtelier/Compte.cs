using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanqueAtelier
{
    public class Compte<TNumero>
    {
        public TNumero Numero { get; protected set; }
        public decimal Solde { get; protected set; }
        public Client Titulaire { get; protected set; }

        public Compte(TNumero numero, Client titulaire, decimal soldeInitial = 0m)
        {
            Numero = numero;
            Titulaire = titulaire ?? throw new ArgumentNullException(nameof(titulaire));
            Solde = soldeInitial >= 0 ? soldeInitial : 0m;
        }

        public virtual void Crediter(decimal montant)
        {
            if (montant <= 0)
            {
                throw new ArgumentException("Le montant à créditer doit être strictement positif.", nameof(montant));
            }

            Solde += montant;
        }

        public virtual void Debiter(decimal montant)
        {
            if (montant <= 0)
            {
                throw new ArgumentException("Le montant à débiter doit être strictement positif.", nameof(montant));
            }

            if (montant > Solde)
            {
                throw new InvalidOperationException("Solde insuffisant pour effectuer ce débit.");
            }

            Solde -= montant;
        }

        public virtual void AfficherDetails()
        {
            Console.WriteLine($"Compte {Numero} - Titulaire : {Titulaire} - Solde : {Solde:C}");
        }
    }
}
