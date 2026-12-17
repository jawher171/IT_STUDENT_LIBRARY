using System;

namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT4 (BF-32, BF-33) : réservation d'un livre par un étudiant
    /// (table RESERVATION_LIVRE).
    /// Statuts (décision D1) :
    ///   - EnAttente : dans la file, aucun exemplaire mis de côté ;
    ///   - Attribuée : un exemplaire est mis de côté (statut "Réservé") ;
    ///   - Terminée  : l'étudiant a emprunté le livre ;
    ///   - Annulée.
    /// "Active" = EnAttente ou Attribuée.
    /// positionFile (D3) : 1..n pour les EnAttente d'un livre, 0 sinon.
    /// Pas d'exemplaireId (D4) : le nombre d'exemplaires "Réservé" d'un livre
    /// est égal au nombre de ses réservations "Attribuée".
    /// </summary>
    public class ReservationLivre
    {
        public const string StatutEnAttente = "EnAttente";
        public const string StatutAttribuee = "Attribuée";
        public const string StatutTerminee  = "Terminée";
        public const string StatutAnnulee   = "Annulée";

        public int      Id            { get; set; }
        public int      LivreId       { get; set; }
        public int      UtilisateurId { get; set; }
        public DateTime DateDemande   { get; set; }
        public string   Statut        { get; set; } = StatutEnAttente;
        public int      PositionFile  { get; set; }

        // Infos d'affichage remplies par les jointures (pas des colonnes de
        // RESERVATION_LIVRE).
        public string TitreLivre     { get; set; }
        public string NomUtilisateur { get; set; }

        public bool EstActive
        {
            get { return Statut == StatutEnAttente || Statut == StatutAttribuee; }
        }

        public bool EstEnAttente
        {
            get { return Statut == StatutEnAttente; }
        }

        public bool EstAttribuee
        {
            get { return Statut == StatutAttribuee; }
        }

        /// <summary>SPRINT4 (BF-33) : méthode du diagramme de classes.</summary>
        public void Annuler()
        {
            Statut       = StatutAnnulee;
            PositionFile = 0;
        }

        /// <summary>Texte affiché à l'étudiant (fiche du livre, "Mes réservations").</summary>
        public string LibelleEtat()
        {
            switch (Statut)
            {
                case StatutAttribuee:
                    return "Attribuée : un exemplaire est mis de côté pour vous";
                case StatutEnAttente:
                    return string.Format("En attente, position {0} dans la file", PositionFile);
                default:
                    return Statut;
            }
        }
    }
}
