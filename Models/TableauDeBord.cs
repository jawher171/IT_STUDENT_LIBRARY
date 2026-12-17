using System;
using System.Collections.Generic;

namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT4 (BF-61) : période de calcul des "livres les plus empruntés"
    /// (filtre sur PRET.dateEmprunt).
    /// </summary>
    public enum PeriodeEmprunts
    {
        Derniers30Jours,
        Derniers12Mois,
        Toujours
    }

    /// <summary>
    /// SPRINT4 (BF-61) : occupation des places d'une salle pour une date.
    /// Valeurs calculées par requête agrégée : rien n'est stocké en base.
    /// </summary>
    public class OccupationSalle
    {
        public int     SalleId          { get; set; }
        public string  NomSalle         { get; set; }
        public int     PlacesActives    { get; set; }
        public int     NbReservations   { get; set; }   // réservations "Active" de la date
        public int     MinutesReservees { get; set; }
        public decimal TauxOccupation   { get; set; }   // en %, plafonné à 100
    }

    /// <summary>SPRINT4 (BF-61) : un livre et son nombre de prêts sur la période.</summary>
    public class LivreEmprunte
    {
        public int    LivreId { get; set; }
        public string Titre   { get; set; }
        public string Auteur  { get; set; }
        public int    NbPrets { get; set; }
    }

    /// <summary>SPRINT4 (BF-61) : tout ce qu'affiche le tableau de bord.</summary>
    public class TableauDeBord
    {
        public DateTime              DateOccupation  { get; set; }
        public TimeSpan              HeureOuverture  { get; set; }
        public TimeSpan              HeureFermeture  { get; set; }
        public List<OccupationSalle> Occupation      { get; set; } = new List<OccupationSalle>();
        public decimal               TauxGlobal      { get; set; }
        public PeriodeEmprunts       Periode         { get; set; }
        public List<LivreEmprunte>   LivresPlusEmpruntes { get; set; } = new List<LivreEmprunte>();
    }
}
