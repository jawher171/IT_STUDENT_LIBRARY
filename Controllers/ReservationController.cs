using System;
using System.Collections.Generic;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Controllers
{
    /// <summary>
    /// SPRINT4 (BF-32, BF-33) : contrôleur des réservations de livres (Étudiant).
    /// Séquences "Réserver un livre" et "Annuler une réservation de livre" :
    /// FrmFicheLivre / FrmMesReservations → ReservationController
    ///   → ServiceReservationLivre → RESERVATION_LIVRE / EXEMPLAIRE.
    /// L'identifiant de l'étudiant vient TOUJOURS de la session, jamais de
    /// l'écran : on ne peut ni réserver ni annuler pour quelqu'un d'autre.
    /// L'avancement de la file au retour d'un exemplaire (séquence "attribution
    /// au retour") se fait dans la transaction du retour (ServicePret), pas ici.
    /// </summary>
    public class ReservationController
    {
        private readonly AuthController          _authController;
        private readonly ServiceReservationLivre _serviceReservation;

        public ReservationController()
        {
            _authController     = new AuthController();
            _serviceReservation = new ServiceReservationLivre();
        }

        /// <summary>
        /// SPRINT4 (BF-32) : "reserverLivre(livreId)". Renvoie la réservation créée
        /// (statut Attribuée, ou EnAttente avec sa position dans la file).
        /// </summary>
        public (bool Succes, string Message, ReservationLivre Reservation) ReserverLivre(int livreId)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.ReservationLivres);
            if (!acces.Autorise)
                return (false, acces.Message, null);

            if (livreId <= 0)
                return (false, "Livre invalide.", null);

            return _serviceReservation.ReserverSansDoublon(livreId, SessionCourante.Instance.UtilisateurId);
        }

        /// <summary>
        /// SPRINT4 (BF-32) : réservation active de l'étudiant connecté pour ce livre
        /// (null s'il n'en a pas). Sert à griser le bouton "Réserver" de la fiche.
        /// </summary>
        public (bool Succes, string Message, ReservationLivre Reservation) ChargerMaReservationActive(int livreId)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.ReservationLivres);
            if (!acces.Autorise)
                return (false, acces.Message, null);

            if (livreId <= 0)
                return (false, "Livre invalide.", null);

            try
            {
                return (true, null, _serviceReservation.ChercherReservationActive(
                    livreId, SessionCourante.Instance.UtilisateurId));
            }
            catch (Exception)
            {
                return (false, "Impossible de vérifier vos réservations. Vérifiez la connexion à la base.", null);
            }
        }

        /// <summary>SPRINT4 (BF-33) : les réservations de livres de l'étudiant connecté.</summary>
        public (bool Succes, string Message, List<ReservationLivre> Reservations) ListerMesReservationsLivres()
        {
            var acces = _authController.VerifierAcces(MatriceRoles.ReservationLivres);
            if (!acces.Autorise)
                return (false, acces.Message, new List<ReservationLivre>());

            try
            {
                return (true, null, _serviceReservation.ListerReservationsUtilisateur(
                    SessionCourante.Instance.UtilisateurId));
            }
            catch (Exception)
            {
                return (false, "Impossible de charger vos réservations de livres. Vérifiez la connexion à la base.",
                    new List<ReservationLivre>());
            }
        }

        /// <summary>
        /// SPRINT4 (BF-33) : "annulerReservationLivre(id)". Le service revérifie que
        /// la réservation appartient à l'étudiant connecté et qu'elle est active.
        /// </summary>
        public (bool Succes, string Message) AnnulerReservationLivre(int reservationId)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.ReservationLivres);
            if (!acces.Autorise)
                return (false, acces.Message);

            if (reservationId <= 0)
                return (false, "Sélectionnez d'abord une réservation.");

            return _serviceReservation.AnnulerReservation(reservationId, SessionCourante.Instance.UtilisateurId);
        }
    }
}
