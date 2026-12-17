using System;
using System.Data;
using System.Data.SqlClient;
using ITStudentLibrary.Data;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Services
{
    // SPRINT3 (BF-23) : ajout de Modifier() et Annuler() en fin de classe.
    /// <summary>
    /// SPRINT2 (BF-21, BF-22) : enregistrement d'une réservation de place sans
    /// double réservation possible.
    /// Le point clé : le contrôle "la place est-elle déjà prise ?" et l'INSERT
    /// sont dans UNE SEULE transaction SERIALIZABLE, avec en plus un verrou
    /// UPDLOCK sur la ligne de la place. Résultat : si deux instances de l'appli
    /// cliquent sur "Réserver" en même temps pour la même place, la deuxième
    /// attend la fin de la première, voit le conflit et repart bredouille.
    /// </summary>
    public class ServiceReservationPlace
    {
        public const string MessageConflit =
            "Cette place est déjà réservée sur ce créneau.";

        // Codes d'erreur SQL Server qu'on sait traiter proprement.
        private const int ErreurDeadlock      = 1205;
        private const int ErreurLockTimeout   = 1222;
        private const int ErreurTimeoutClient = -2;

        private readonly ReservationPlaceRepository _reservationRepo;

        public ServiceReservationPlace()
            : this(new ReservationPlaceRepository())
        {
        }

        public ServiceReservationPlace(ReservationPlaceRepository reservationRepo)
        {
            _reservationRepo = reservationRepo;
        }

        /// <summary>
        /// Tente d'enregistrer la réservation. Le créneau doit déjà avoir été
        /// validé par ReglesReservation (c'est le contrôleur qui s'en charge).
        /// Renvoie Conflit = true si la place était déjà prise, pour que l'écran
        /// puisse proposer de revenir à la liste des places.
        /// </summary>
        public (bool Succes, bool Conflit, string Message) Reserver(ReservationPlace reservation)
        {
            if (reservation == null) throw new ArgumentNullException("reservation");

            try
            {
                // using partout : connexion et transaction sont libérées même si
                // une exception tombe au milieu (le Dispose d'une transaction non
                // validée fait un rollback automatique).
                using (SqlConnection cx = DatabaseHelper.CreerConnexion())
                using (SqlTransaction tx = cx.BeginTransaction(IsolationLevel.Serializable))
                {
                    // 1. On pose un verrou sur la place et on vérifie qu'elle est toujours
                    //    proposée (l'admin a pu la désactiver depuis la recherche).
                    bool? reservable = _reservationRepo.VerrouillerPlaceReservable(
                        cx, tx, reservation.PlaceId);

                    if (reservable == null)
                    {
                        tx.Rollback();
                        return (false, false, "Cette place n'existe pas.");
                    }
                    if (reservable == false)
                    {
                        tx.Rollback();
                        return (false, false,
                            "Cette place (ou sa salle) n'est plus disponible à la réservation.");
                    }

                    // 2. Contrôle de chevauchement sur la même place.
                    if (_reservationRepo.ExisteChevauchement(cx, tx,
                            reservation.PlaceId, reservation.Date,
                            reservation.HeureDebut, reservation.HeureFin))
                    {
                        tx.Rollback();
                        return (false, true, MessageConflit);
                    }

                    // 3. Tout est bon : on enregistre puis on valide.
                    reservation.Statut = ReservationPlace.StatutActive;
                    reservation.Id     = _reservationRepo.Inserer(cx, tx, reservation);
                    tx.Commit();
                }

                return (true, false, string.Format(
                    "Réservation confirmée le {0:dd/MM/yyyy} de {1:hh\\:mm} à {2:hh\\:mm}.",
                    reservation.Date, reservation.HeureDebut, reservation.HeureFin));
            }
            catch (SqlException ex) when (ex.Number == ErreurDeadlock
                                       || ex.Number == ErreurLockTimeout
                                       || ex.Number == ErreurTimeoutClient)
            {
                // Beaucoup de monde sur la même place au même moment : pas grave,
                // la transaction a été annulée, l'utilisateur peut simplement réessayer.
                return (false, false,
                    "Le serveur est très sollicité en ce moment, la réservation n'a pas été enregistrée. " +
                    "Réessayez dans quelques secondes.");
            }
            catch (Exception)
            {
                // Message volontairement vague : on n'affiche jamais de détail
                // technique (chaîne de connexion, requête...) à l'utilisateur.
                return (false, false,
                    "Une erreur inattendue s'est produite, la réservation n'a pas été enregistrée.");
            }
        }

        // ================================================================
        //  SPRINT3 (BF-23) : modifier / annuler une réservation
        // ================================================================

        /// <summary>
        /// SPRINT3 (BF-23) : déplace la réservation "id" sur un nouveau créneau de
        /// la MÊME place. Le nouveau créneau a déjà été validé par ReglesReservation
        /// (horaires, durée, date) dans le contrôleur. Ici, dans une transaction
        /// SERIALIZABLE comme au Sprint 2 :
        ///   1. la réservation appartient bien à l'utilisateur de la session ;
        ///   2. elle est encore active et son créneau n'a pas commencé ;
        ///   3. la place est toujours réservable ;
        ///   4. aucun chevauchement, en ignorant la réservation elle-même ;
        ///   5. mise à jour.
        /// </summary>
        public (bool Succes, bool Conflit, string Message) Modifier(
            int reservationId, int utilisateurId,
            DateTime date, TimeSpan heureDebut, TimeSpan heureFin, DateTime maintenant)
        {
            try
            {
                ReservationPlace r;
                using (SqlConnection cx = DatabaseHelper.CreerConnexion())
                using (SqlTransaction tx = cx.BeginTransaction(IsolationLevel.Serializable))
                {
                    r = _reservationRepo.ChargerPourMiseAJour(cx, tx, reservationId);

                    string refus = ControlerModifiable(r, utilisateurId, maintenant);
                    if (refus != null)
                    {
                        tx.Rollback();
                        return (false, false, refus);
                    }

                    bool? reservable = _reservationRepo.VerrouillerPlaceReservable(cx, tx, r.PlaceId);
                    if (reservable != true)
                    {
                        tx.Rollback();
                        return (false, false,
                            "Cette place (ou sa salle) n'est plus disponible à la réservation : " +
                            "annulez la réservation et réservez une autre place.");
                    }

                    if (_reservationRepo.ExisteChevauchement(cx, tx,
                            r.PlaceId, date, heureDebut, heureFin, r.Id))
                    {
                        tx.Rollback();
                        return (false, true, MessageConflit);
                    }

                    r.Modifier(date, heureDebut, heureFin);
                    _reservationRepo.ModifierCreneau(cx, tx, r);
                    tx.Commit();
                }

                return (true, false, string.Format(
                    "Réservation modifiée : le {0:dd/MM/yyyy} de {1:hh\\:mm} à {2:hh\\:mm}.",
                    r.Date, r.HeureDebut, r.HeureFin));
            }
            catch (SqlException ex) when (ex.Number == ErreurDeadlock
                                       || ex.Number == ErreurLockTimeout
                                       || ex.Number == ErreurTimeoutClient)
            {
                return (false, false,
                    "Le serveur est très sollicité en ce moment, la modification n'a pas été enregistrée. " +
                    "Réessayez dans quelques secondes.");
            }
            catch (Exception)
            {
                return (false, false,
                    "Une erreur inattendue s'est produite, la modification n'a pas été enregistrée.");
            }
        }

        /// <summary>
        /// SPRINT3 (BF-23) : passe la réservation au statut "Annulée" (jamais de
        /// DELETE). La place est libérée tout de suite pour les autres, puisque
        /// le contrôle de chevauchement et la consultation ignorent les
        /// réservations qui ne sont pas "Active".
        /// </summary>
        public (bool Succes, string Message) Annuler(int reservationId, int utilisateurId, DateTime maintenant)
        {
            try
            {
                using (SqlConnection cx = DatabaseHelper.CreerConnexion())
                using (SqlTransaction tx = cx.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    ReservationPlace r = _reservationRepo.ChargerPourMiseAJour(cx, tx, reservationId);

                    string refus = ControlerModifiable(r, utilisateurId, maintenant);
                    if (refus != null)
                    {
                        tx.Rollback();
                        return (false, refus);
                    }

                    r.Annuler();
                    _reservationRepo.ChangerStatut(cx, tx, r.Id, r.Statut);
                    tx.Commit();
                }

                return (true, "Réservation annulée : la place est de nouveau libre pour les autres étudiants.");
            }
            catch (SqlException ex) when (ex.Number == ErreurDeadlock
                                       || ex.Number == ErreurLockTimeout
                                       || ex.Number == ErreurTimeoutClient)
            {
                return (false,
                    "Le serveur est très sollicité en ce moment, l'annulation n'a pas été enregistrée. " +
                    "Réessayez dans quelques secondes.");
            }
            catch (Exception)
            {
                return (false, "Une erreur inattendue s'est produite, l'annulation n'a pas été enregistrée.");
            }
        }

        /// <summary>
        /// SPRINT3 (BF-23) : contrôles communs à la modification et à l'annulation.
        /// L'utilisateur vient de la session (jamais du formulaire).
        /// Renvoie null si l'opération est permise, sinon le message de refus.
        /// </summary>
        private static string ControlerModifiable(ReservationPlace r, int utilisateurId, DateTime maintenant)
        {
            if (r == null)
                return "Cette réservation n'existe pas.";

            if (r.UtilisateurId != utilisateurId)
                return "Vous ne pouvez modifier ou annuler que vos propres réservations.";

            if (r.Statut != ReservationPlace.StatutActive)
                return "Cette réservation est déjà annulée.";

            return ReglesReservation.VerifierAvantDebut(r.Date, r.HeureDebut, maintenant);
        }
    }
}
