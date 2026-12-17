using System.Collections.Generic;
using System.Linq;

namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT3 (BF-37) : un livre du catalogue (table LIVRE).
    /// Un livre est une "fiche" : les objets physiques que l'on prête sont ses
    /// exemplaires (table EXEMPLAIRE). L'ISBN est facultatif et n'est pas unique.
    /// </summary>
    public class Livre
    {
        public int    Id           { get; set; }
        public string Titre        { get; set; }
        public string Auteur       { get; set; }
        public string ISBN         { get; set; }
        public string Categorie    { get; set; }
        public string Resume       { get; set; }
        public string Localisation { get; set; }

        /// <summary>
        /// Exemplaires du livre. Rempli seulement quand on en a besoin
        /// (fiche du livre, écran de gestion) : les listes et la recherche
        /// ne les chargent pas.
        /// </summary>
        public List<Exemplaire> Exemplaires { get; set; } = new List<Exemplaire>();

        /// <summary>
        /// SPRINT3 (BF-31) : nombre d'exemplaires au statut "Disponible".
        /// Calculé à partir des exemplaires chargés : aucune colonne ni table
        /// de disponibilité n'est stockée en base.
        /// </summary>
        public int NbExemplairesDisponibles()
        {
            return Exemplaires.Count(e => e.EstDisponible);
        }

        /// <summary>SPRINT3 (BF-31) : nombre total d'exemplaires du livre.</summary>
        public int NbExemplaires()
        {
            return Exemplaires.Count;
        }

        public override string ToString()
        {
            return string.Format("{0} - {1}", Titre, Auteur);
        }
    }
}
