using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanqueAtelier
{
    public class Client
    {
        public int Id { get; set; }  
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public DateTime DateNaissance { get; set; }

        // Constructeur avec id
        public Client(int id, string nom, string prenom, DateTime dateNaissance)
        {
            Id = id;
            Nom = nom ?? throw new ArgumentNullException(nameof(nom));
            Prenom = prenom ?? throw new ArgumentNullException(nameof(prenom));
            DateNaissance = dateNaissance;
        }

        // Propriété calculée Age
        public int Age => DateTime.Today.Year - DateNaissance.Year -
                          (DateTime.Today.DayOfYear < DateNaissance.DayOfYear ? 1 : 0);

        public override string ToString()
        {
            return $"{Id} - {Prenom} {Nom} ({Age} ans)";
        }
    }
}

