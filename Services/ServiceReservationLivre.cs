using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using ITStudentLibrary.Data;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Services
{
    /// <summary>
    /// SPRINT4 (BF-32, BF-33) : réservation de livres et file d'attente
    /// ("ReservationService" des diagrammes ; nommé comme les autres services
    /// du projet : ServicePret, ServiceLivre, ServiceReservationPlace).
    ///
    /// Règle de concurrence, la même pour TOUTE opération qui touche à la file
    /// d'un livre (réserver, annuler, prêter, rendre, ajouter ou retirer un
    /// exemplaire, supprimer le livre) :
    ///   1. on verrouille d'abord la ligne du LIVRE (UPDLOCK + HOLDLOCK) ;
    ///   2. ensuite seulement ses exemplaires et ses réservations.
    /// Deux opérations sur le même livre passent donc l'une après l'autre, et
    /// l'ordre des verrous est partout le même (pas d'interblocage). Les autres
    /// livres ne sont pas bloqués.
    ///
    /// Invariant maintenu (décision D4) : pour un livre,
    ///   nombre d'exemplaires "Réservé" = nombre de réservations "Attribuée",
    /// et tant qu'il reste une demande EnAttente, aucun exemplaire n'est "Disponible".
    /// </summary>
    public class ServiceReservationLivre
    {
        public const string MessageDejaReserve =
            "Vous avez déjà une réservation active pour ce livre.";

        public const string MessageIntrouvable =
            "Réservation introuvable.";

        private readonly LivreRepository            _livreRepo;
        private readonly ExemplaireRepository       _exemplaireRepo;
        private readonly ReservationLivreRepository _reservationRepo;

        public ServiceReservationLivre()
        {
            _livreRepo       = new LivreRepository();
            _exemplaireRepo  = new ExemplaireRepository();
            _reservationRepo = new ReservationLivreRepository();
        }

        // ----------------------------------------------------------------
        //  Lectures
        // ----------------------------------------------------------------

        /// <summary>SPRINT4 (BF-33) : réservations de livres de l'étudiant.</summary>
        public List<ReservationLivre> ListerReservationsUtilisateur(int utilisateurId)
        {
            return _reservationRepo.ListerParUtilisateur(utilisateurId);
        }

        /// <summary>SPRINT4 (BF-32) : réservation active de l'étudiant pour ce livre (ou null).</summary>
        public ReservationLivre ChercherReservationActive(int livreId, int utilisateurId)
        {
            return _reservationRepo.ChercherActive(livreId, utilisateurId);
        }

        // ----------------------------------------------------------------
        //  SPRINT4 (BF-32) : réserver un livre
        // ----------------------------------------------------------------

        /// <summary>
        /// Séquence "reserverSansDoublon(livreId)", en UNE transaction :
        ///   - doublon actif (même étudiant, même livre) : refus ;
        ///   - un exemplaire Disponible : réservation Attribuée (position 0) et
        ///     l'exemplaire passe à Réservé ;
        ///   - sinon : réservation EnAttente en fin de file (position max + 1).
        /// </summary>
        public (bool Succes, string Message, ReservationLivre Reservation) ReserverSansDoublon(
            int livreId, int utilisateurId)
        {
            try
            {
                ReservationLivre reservation;
                using (SqlConnection cx = DatabaseHelper.CreerConnexion())
                using (SqlTransaction tx = cx.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    // 1. Le livre (sert de verrou pour toute sa file).
                    if (!_livreRepo.Verrouiller(cx, tx, livreId))
                    {
                        tx.Rollback();
                        return (false, "Ce livre n'existe plus (il a peut-être été supprimé).", null);
                    }

                    // 2. Pas de doublon actif.
                    if (_reservationRepo.ChercherActivePourMiseAJour(cx, tx, livreId, utilisateurId) != null)
                    {
                        tx.Rollback();
                        return (false, MessageDejaReserve, null);
                    }

                    // 3. Un exemplaire disponible ? (verrouillé avec les autres)
                    Exemplaire disponible = _exemplaireRepo
                        .ListerParLivrePourMiseAJour(cx, tx, livreId)
                        .Where(e => e.EstDisponible)
                        .OrderBy(e => e.Code, StringComparer.OrdinalIgnoreCase)
                        .FirstOrDefault();

                    reservation = new ReservationLivre
                    {
                        LivreId       = livreId,
                        UtilisateurId = utilisateurId
                    };

                    if (disponible != null)
                    {
                        reservation.Statut       = ReservationLivre.StatutAttribuee;
                        reservation.PositionFile = 0;
                        reservation.Id = _reservationRepo.Inserer(cx, tx, reservation);

                        disponible.MarquerReserve();
                        _exemplaireRepo.ChangerStatut(cx, tx, disponible.Id, disponible.Statut);
                    }
                    else
                    {
                        reservation.Statut       = ReservationLivre.StatutEnAttente;
                        reservation.PositionFile = _reservationRepo.PositionMax(cx, tx, livreId) + 1;
                        reservation.Id = _reservationRepo.Inserer(cx, tx, reservation);
                    }

                    tx.Commit();
                }

                return (true, reservation.EstAttribuee
                    ? "Réservation attribuée : un exemplaire est mis de côté pour vous."
                    : string.Format("En attente, position {0} dans la file.", reservation.PositionFile),
                    reservation);
            }
            catch (SqlException ex) when (ErreursSql.EstViolationUnicite(ex))
            {
                // UX_RESLIVRE_ACTIF : double clic ou deux postes en même temps.
                return (false, MessageDejaReserve, null);
            }
            catch (SqlException ex) when (ErreursSql.EstConcurrence(ex))
            {
                return (false, ErreursSql.MessageServeurSollicite, null);
            }
            catch (Exception)
            {
                return (false, ErreursSql.MessageErreurInattendue, null);
            }
        }

        // ----------------------------------------------------------------
        //  SPRINT4 (BF-33) : annuler une réservation de livre
        // ----------------------------------------------------------------

        /// <summary>
        /// Séquence "annulerReservation(id)", en UNE transaction :
        ///   - la réservation doit appartenir à l'utilisateur et être active ;
        ///   - statut Annulée, position 0 ;
        ///   - EnAttente : les demandes suivantes gagnent une place ;
        ///   - Attribuée : l'exemplaire mis de côté est libéré puis donné au
        ///     premier de la file (il reste alors "Réservé"), ou redevient
        ///     Disponible si la file est vide.
        /// utilisateurId vient TOUJOURS de la session (jamais de l'écran).
        /// </summary>
        public (bool Succes, string Message) AnnulerReservation(int reservationId, int utilisateurId)
        {
            try
            {
                using (SqlConnection cx = DatabaseHelper.CreerConnexion())
                using (SqlTransaction tx = cx.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    // Lecture sans verrou pour connaître le livre à verrouiller en premier.
                    ReservationLivre apercu = _reservationRepo.ChercherParId(cx, tx, reservationId);
                    if (apercu == null || apercu.UtilisateurId != utilisateurId)
                    {
                        // Même message si elle appartient à un autre : on ne dit rien de plus.
                        tx.Rollback();
                        return (false, MessageIntrouvable);
                    }

                    _livreRepo.Verrouiller(cx, tx, apercu.LivreId);

                    // Relecture verrouillée : elle a pu changer entre-temps
                    // (servie par un retour, prêtée, annulée depuis un autre poste).
                    ReservationLivre r = _reservationRepo.ChercherPourMiseAJour(cx, tx, reservationId);
                    if (r == null || r.UtilisateurId != utilisateurId)
                    {
                        tx.Rollback();
                        return (false, MessageIntrouvable);
                    }
                    if (!r.EstActive)
                    {
                        tx.Rollback();
                        return (false, string.Format(
                            "Cette réservation n'est plus active (statut : {0}) : elle ne peut pas être annulée.", r.Statut));
                    }

                    bool etaitAttribuee = r.EstAttribuee;
                    r.Annuler();
                    _reservationRepo.ChangerStatut(cx, tx, r.Id, r.Statut, r.PositionFile);

                    if (etaitAttribuee)
                    {
                        // On libère un exemplaire "Réservé" du livre (lien par comptage, D4),
                        // puis la file avance : il est aussitôt redonné au suivant s'il y en a un.
                        Exemplaire libere = _exemplaireRepo
                            .ListerParLivrePourMiseAJour(cx, tx, r.LivreId)
                            .Where(e => e.EstReserve)
                            .OrderBy(e => e.Code, StringComparer.OrdinalIgnoreCase)
                            .FirstOrDefault();

                        if (libere != null)
                        {
                            libere.MarquerDisponible();
                            _exemplaireRepo.ChangerStatut(cx, tx, libere.Id, libere.Statut);
                        }
                        AvancerFileAttente(cx, tx, r.LivreId, libere != null ? libere.Id : 0);
                    }
                    else
                    {
                        _reservationRepo.RenumeroterFile(cx, tx, r.LivreId);
                    }

                    tx.Commit();
                }

                return (true, "Réservation annulée.");
            }
            catch (SqlException ex) when (ErreursSql.EstConcurrence(ex))
            {
                return (false, ErreursSql.MessageServeurSollicite);
            }
            catch (Exception)
            {
                return (false, ErreursSql.MessageErreurInattendue);
            }
        }

        // ----------------------------------------------------------------
        //  SPRINT4 (BF-32) : faire avancer la file (dans la transaction de l'appelant)
        // ----------------------------------------------------------------

        /// <summary>
        /// "avancerFileAttente(livreId)" : chaque exemplaire Disponible du livre
        /// est donné, dans l'ordre de la file, à une demande EnAttente (qui devient
        /// Attribuée, position 0) et passe à "Réservé" ; les demandes restantes
        /// sont renumérotées 1..n. Sans demande en attente, rien ne change :
        /// l'exemplaire reste Disponible.
        /// Appelée après un retour (BF-34), l'ajout d'un exemplaire (BF-37) et
        /// l'annulation d'une réservation Attribuée (BF-33).
        /// PRÉCONDITION : l'appelant a déjà verrouillé la ligne du LIVRE.
        /// exemplairePrefereId : l'exemplaire à donner en premier (celui qui
        /// vient d'être rendu), 0 si aucun.
        /// Renvoie les noms des étudiants servis (pour le message à l'écran).
        /// </summary>
        public List<string> AvancerFileAttente(SqlConnection cx, SqlTransaction tx,
            int livreId, int exemplairePrefereId = 0)
        {
            var servis = new List<string>();

            List<ReservationLivre> file = _reservationRepo.ListerEnAttentePourMiseAJour(cx, tx, livreId);
            if (file.Count == 0)
                return servis;

            List<Exemplaire> disponibles = _exemplaireRepo
                .ListerParLivrePourMiseAJour(cx, tx, livreId)
                .Where(e => e.EstDisponible)
                .OrderBy(e => e.Id == exemplairePrefereId ? 0 : 1)
                .ThenBy(e => e.Code, StringComparer.OrdinalIgnoreCase)
                .ToList();

            int nb = Math.Min(file.Count, disponibles.Count);
            for (int i = 0; i < nb; i++)
            {
                _reservationRepo.ChangerStatut(cx, tx, file[i].Id, ReservationLivre.StatutAttribuee, 0);

                disponibles[i].MarquerReserve();
                _exemplaireRepo.ChangerStatut(cx, tx, disponibles[i].Id, disponibles[i].Statut);

                servis.Add(file[i].NomUtilisateur);
            }

            // Les demandes restantes avancent (1, 2, 3...).
            _reservationRepo.RenumeroterFile(cx, tx, livreId);
            return servis;
        }

        /// <summary>
        /// SPRINT4 (BF-34 modifié) : au prêt, si l'emprunteur a une réservation
        /// Attribuée pour ce livre, elle passe à Terminée (position 0).
        /// Renvoie vrai si une réservation a été terminée.
        /// PRÉCONDITION : l'appelant a déjà verrouillé la ligne du LIVRE.
        /// </summary>
        public bool TerminerReservationAttribuee(SqlConnection cx, SqlTransaction tx,
            int livreId, int utilisateurId)
        {
            ReservationLivre r = _reservationRepo.ChercherActivePourMiseAJour(cx, tx, livreId, utilisateurId);
            if (r == null || !r.EstAttribuee)
                return false;

            _reservationRepo.ChangerStatut(cx, tx, r.Id, ReservationLivre.StatutTerminee, 0);
            return true;
        }
    }
}
