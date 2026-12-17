using System;
using System.Configuration;
using System.Globalization;

namespace ITStudentLibrary.Services
{
    /// <summary>
    /// SPRINT2 (BF-20, BF-21) : règles métier d'un créneau de réservation de place.
    /// Le backlog parle d'"horaires d'ouverture" et de "durée maximale" sans
    /// donner de chiffres, donc on les lit dans App.config (appSettings) :
    ///   Reservation.OuvertureHeure = 08:00
    ///   Reservation.FermetureHeure = 20:00
    ///   Reservation.DureeMaxHeures = 4
    /// Si une clé manque ou est mal écrite, on retombe sur ces valeurs par défaut.
    /// La classe est volontairement indépendante des formulaires : le Sprint 3
    /// (modification d'une réservation, BF-23) pourra l'utiliser telle quelle.
    /// </summary>
    public static class ReglesReservation
    {
        private static readonly TimeSpan OuvertureParDefaut = new TimeSpan(8, 0, 0);
        private static readonly TimeSpan FermetureParDefaut = new TimeSpan(20, 0, 0);
        private const double DureeMaxParDefautHeures = 4;

        /// <summary>Heure d'ouverture de la bibliothèque.</summary>
        public static TimeSpan HeureOuverture
        {
            get { return LireHeure("Reservation.OuvertureHeure", OuvertureParDefaut); }
        }

        /// <summary>Heure de fermeture : un créneau doit finir au plus tard à cette heure.</summary>
        public static TimeSpan HeureFermeture
        {
            get { return LireHeure("Reservation.FermetureHeure", FermetureParDefaut); }
        }

        /// <summary>Durée maximale d'une réservation.</summary>
        public static TimeSpan DureeMaximale
        {
            get
            {
                string val = ConfigurationManager.AppSettings["Reservation.DureeMaxHeures"];
                if (double.TryParse(val, NumberStyles.Number, CultureInfo.InvariantCulture, out double h) && h > 0)
                    return TimeSpan.FromHours(h);
                return TimeSpan.FromHours(DureeMaxParDefautHeures);
            }
        }

        /// <summary>
        /// On travaille à la minute près : les secondes que les DateTimePicker
        /// traînent parfois avec eux sont retirées, sinon 10:00:37 - 11:00:00
        /// donnerait des comparaisons bizarres.
        /// </summary>
        public static TimeSpan ArrondirMinute(TimeSpan heure)
        {
            return new TimeSpan(heure.Hours, heure.Minutes, 0);
        }

        /// <summary>
        /// SPRINT2 (BF-20) : contrôle des filtres de la recherche de places.
        /// Plus souple que la réservation : on peut regarder n'importe quel
        /// créneau tant qu'il n'est pas dans le passé et qu'il a du sens.
        /// Renvoie null si tout va bien, sinon le message à afficher.
        /// </summary>
        public static string ValiderRecherche(DateTime date, TimeSpan debut, TimeSpan fin, DateTime maintenant)
        {
            if (date.Date < maintenant.Date)
                return "La date ne peut pas être dans le passé.";

            if (fin <= debut)
                return "L'heure de fin doit être après l'heure de début.";

            return null;
        }

        /// <summary>
        /// SPRINT2 (BF-21) : toutes les règles d'un créneau réservable.
        /// "maintenant" est passé en paramètre pour pouvoir tester facilement.
        /// Renvoie null si le créneau est accepté, sinon un message clair.
        /// (L'état actif de la place et de la salle est vérifié à part, dans la
        /// transaction, puisqu'il peut changer entre-temps.)
        /// </summary>
        public static string ValiderCreneau(DateTime date, TimeSpan debut, TimeSpan fin, DateTime maintenant)
        {
            if (date.Date < maintenant.Date)
                return "On ne peut pas réserver une date passée.";

            if (fin <= debut)
                return "L'heure de fin doit être après l'heure de début.";

            // Aujourd'hui : un créneau déjà commencé n'a pas de sens.
            if (date.Date == maintenant.Date && debut < ArrondirMinute(maintenant.TimeOfDay))
                return "Ce créneau a déjà commencé, choisissez une heure de début plus tard.";

            TimeSpan ouverture = HeureOuverture;
            TimeSpan fermeture = HeureFermeture;
            if (debut < ouverture || fin > fermeture)
                return string.Format(
                    "La bibliothèque est ouverte de {0:hh\\:mm} à {1:hh\\:mm} : le créneau doit tenir dans ces horaires.",
                    ouverture, fermeture);

            TimeSpan dureeMax = DureeMaximale;
            if (fin - debut > dureeMax)
                return string.Format(
                    "Une réservation ne peut pas dépasser {0} h.",
                    dureeMax.TotalHours.ToString("0.##", CultureInfo.CurrentCulture));

            return null;
        }

        /// <summary>
        /// SPRINT3 (BF-23) : une réservation ne peut être modifiée ou annulée
        /// qu'AVANT le début de son créneau (date + heure de début &gt; maintenant).
        /// Un créneau en cours ou terminé est figé.
        /// Renvoie null si c'est encore possible, sinon le message à afficher.
        /// </summary>
        public static string VerifierAvantDebut(DateTime date, TimeSpan heureDebut, DateTime maintenant)
        {
            if (date.Date + heureDebut <= maintenant)
                return "Ce créneau a déjà commencé (ou est terminé) : la réservation ne peut plus être modifiée ni annulée.";

            return null;
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private static TimeSpan LireHeure(string cle, TimeSpan parDefaut)
        {
            string val = ConfigurationManager.AppSettings[cle];
            if (TimeSpan.TryParseExact(val, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan h)
                && h >= TimeSpan.Zero && h < TimeSpan.FromDays(1))
                return h;
            return parDefaut;
        }
    }
}
