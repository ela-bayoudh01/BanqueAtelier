using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanqueAtelier
{
    public static class BanqueExtensions
    {
        public static decimal SoldeTotal(this IEnumerable<Compte<int>> comptes)
        {
            return comptes.Sum(c => c.Solde);
        }
    }
}
