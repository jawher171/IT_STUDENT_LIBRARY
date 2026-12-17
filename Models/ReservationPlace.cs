using System;

namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT2 (BF-21) : réservation d'une place sur un créneau (table RESERVATION_PLACE).
    /// Seuls deux statuts existent : "Active" et "Annulée".
    /// SPRINT3 (BF-23) : modification et annulation par l'étudiant.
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

        // SPRINT3 (BF-23) : infos d'affichage pour "Mes réservations",
        // remplies par jointure (pas des colonnes de RESERVATION_PLACE).
        public string   NomSalle      { get; set; }
        public string   NumeroPlace   { get; set; }

        /// <summary>
        /// SPRINT3 (BF-23) : l'étudiant peut-il encore modifier ou annuler ?
        /// Il faut que la réservation soit active et que le créneau n'ait pas
        /// encore commencé (règle partagée dans ReglesReservation).
        /// </summary>
        public bool EstModifiable(DateTime maintenant)
        {
            return Statut == StatutActive
                && Services.ReglesReservation.VerifierAvantDebut(Date, HeureDebut, maintenant) == null;
        }

        /// <summary>SPRINT3 (BF-23) : nouveau créneau (même place).</summary>
        public void Modifier(DateTime date, TimeSpan debut, TimeSpan fin)
        {
            Date       = date.Date;
            HeureDebut = debut;
            HeureFin   = fin;
        }

        /// <summary>
        /// SPRINT3 (BF-23) : annulation. On ne supprime jamais la ligne : elle
        /// passe au statut "Annulée" et ne bloque plus la place, puisque toutes
        /// les requêtes de chevauchement / disponibilité ne regardent que "Active".
        /// </summary>
        public void Annuler()
        {
            Statut = StatutAnnulee;
        }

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
