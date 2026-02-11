using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanqueAtelier
{
    public class CompteEpargne : Compte<int>
    {
        public decimal TauxInteret { get; set; }

        public CompteEpargne(int numero, Client titulaire, decimal soldeInitial, decimal tauxInteret)
            : base(numero, titulaire, soldeInitial)
        {
            TauxInteret = tauxInteret;
        }

        public void AppliquerInterets()
        {
            decimal interets = Solde * TauxInteret;
            Solde += interets;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[Épargne] Compte {Numero} - {Titulaire} - Solde : {Solde:C} - Taux : {TauxInteret:P}");
        }
    }
}
