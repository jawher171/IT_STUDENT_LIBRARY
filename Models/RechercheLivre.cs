using System;
using System.Collections.Generic;

namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT3 (BF-30) : critères de recherche d'un livre. Tous facultatifs,
    /// combinés avec ET. Une valeur null = critère non utilisé.
    /// L'ISBN est déjà normalisé (sans tirets ni espaces) par le contrôleur.
    /// </summary>
    public class CriteresRechercheLivre
    {
        public string Titre     { get; set; }
        public string Auteur    { get; set; }
        public string Categorie { get; set; }
        public string ISBN      { get; set; }
    }

    /// <summary>
    /// SPRINT3 (BF-30) : une page de résultats de recherche, avec ce qu'il faut
    /// pour afficher "page X / Y" et activer Précédent / Suivant.
    /// </summary>
    public class PageLivres
    {
        public List<Livre> Livres    { get; set; } = new List<Livre>();
        public int         Total     { get; set; }
        public int         Page      { get; set; } = 1;
        public int         TaillePage { get; set; } = 10;

        /// <summary>Toujours au moins 1 page, même sans résultat ("page 1 / 1").</summary>
        public int NbPages
        {
            get
            {
                if (Total <= 0 || TaillePage <= 0) return 1;
                return (int)Math.Ceiling(Total / (double)TaillePage);
            }
        }
    }
}
