using System;
using System.Collections.Generic;
using System.Linq;
using ITStudentLibrary.Data;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Services
{
    /// <summary>
    /// SPRINT4 (BF-61) : indicateurs du tableau de bord (classe du diagramme
    /// de classes S4). Tout est calculé, rien n'est stocké.
    ///   - Occupation des places d'une date : minutes réservées /
    ///     (places actives × minutes d'ouverture du jour), plafonnée à 100 %.
    ///     Les heures d'ouverture sont celles de App.config
    ///     (Reservation.OuvertureHeure / FermetureHeure, lues par ReglesReservation).
    ///   - Livres les plus empruntés : nombre de prêts par livre sur la période.
    /// </summary>
    public class ServiceTableauDeBord
    {
        public const int NombreLivresClassement = 10;

        private readonly TableauDeBordRepository _repo;

        public ServiceTableauDeBord()
        {
            _repo = new TableauDeBordRepository();
        }

        /// <summary>SPRINT4 (BF-61) : "calculerOccupationPlaces(date)", par salle.</summary>
        public List<OccupationSalle> CalculerOccupationPlaces(DateTime date)
        {
            int minutesOuverture = MinutesOuverture();
            List<OccupationSalle> salles = _repo.OccupationParSalle(date);
            foreach (OccupationSalle s in salles)
                s.TauxOccupation = CalculerTaux(s.MinutesReservees, s.PlacesActives, minutesOuverture);
            return salles;
        }

        /// <summary>Taux global de la date : toutes salles actives confondues.</summary>
        public decimal CalculerTauxGlobal(IEnumerable<OccupationSalle> salles)
        {
            List<OccupationSalle> liste = salles.ToList();
            return CalculerTaux(liste.Sum(s => s.MinutesReservees), liste.Sum(s => s.PlacesActives),
                MinutesOuverture());
        }

        /// <summary>SPRINT4 (BF-61) : "livresLesPlusEmpruntes(n, période)".</summary>
        public List<LivreEmprunte> LivresLesPlusEmpruntes(int nombre, PeriodeEmprunts periode, DateTime aujourdhui)
        {
            return _repo.LivresLesPlusEmpruntes(nombre, DebutPeriode(periode, aujourdhui));
        }

        // ----------------------------------------------------------------
        //  Règles de calcul (statiques : testables sans base)
        // ----------------------------------------------------------------

        /// <summary>
        /// Taux d'occupation en % (une décimale), plafonné à 100.
        /// 0 si la salle n'a aucune place active ou si l'ouverture est nulle.
        /// </summary>
        public static decimal CalculerTaux(int minutesReservees, int placesActives, int minutesOuverture)
        {
            if (placesActives <= 0 || minutesOuverture <= 0 || minutesReservees <= 0)
                return 0m;

            decimal taux = minutesReservees * 100m / ((decimal)placesActives * minutesOuverture);
            return Math.Round(Math.Min(100m, taux), 1);
        }

        /// <summary>Premier jour pris en compte (null = depuis toujours).</summary>
        public static DateTime? DebutPeriode(PeriodeEmprunts periode, DateTime aujourdhui)
        {
            switch (periode)
            {
                case PeriodeEmprunts.Derniers30Jours: return aujourdhui.Date.AddDays(-30);
                case PeriodeEmprunts.Derniers12Mois:  return aujourdhui.Date.AddMonths(-12);
                default:                              return null;
            }
        }

        /// <summary>Minutes d'ouverture d'une journée (fermeture - ouverture).</summary>
        public static int MinutesOuverture()
        {
            TimeSpan duree = ReglesReservation.HeureFermeture - ReglesReservation.HeureOuverture;
            return duree > TimeSpan.Zero ? (int)duree.TotalMinutes : 0;
        }
    }
}
