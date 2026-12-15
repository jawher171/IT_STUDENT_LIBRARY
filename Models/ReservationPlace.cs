using System;

namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT2 (BF-21) : réservation d'une place sur un créneau (table RESERVATION_PLACE).
    /// Seuls deux statuts existent pour l'instant : "Active" et "Annulée".
    /// L'annulation elle-même arrive au Sprint 3 (BF-23).
    /// </summary>
    public class ReservationPlace
    {
        public const string StatutActive  = "Active";
        public const string StatutAnnulee = "Annulée";

        public int      Id            { get; set; }
        public int      UtilisateurId { get; set; }
        public int      PlaceId       { get; set; }
        public DateTime Date          { get; set; }
        public TimeSpan HeureDebut    { get; set; }
        public TimeSpan HeureFin      { get; set; }
        public string   Statut        { get; set; }

        /// <summary>
        /// SPRINT2 (BF-22) : règle de chevauchement, la même que dans la requête SQL.
        /// Deux créneaux du même jour se chevauchent si l'un commence avant que
        /// l'autre ne finisse, et inversement. Les bornes sont strictes : 10h-11h
        /// et 11h-12h ne se chevauchent PAS, on peut donc enchaîner deux réservations.
        /// </summary>
        public bool Chevauche(DateTime date, TimeSpan debut, TimeSpan fin)
        {
            return Statut == StatutActive
                && Date.Date == date.Date
                && HeureDebut < fin
                && HeureFin   > debut;
        }
    }
}
