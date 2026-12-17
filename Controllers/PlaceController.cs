using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using ITStudentLibrary.Data;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Controllers
{
    /// <summary>
    /// SPRINT2 : contrôleur du module "places de révision".
    ///   - BF-28 : gestion des salles et des places (Administrateur) ;
    ///   - BF-20 : consultation des places libres / occupées (tous les rôles) ;
    ///   - BF-21 / BF-22 : réservation d'une place (Étudiant).
    /// Chaque méthode publique revérifie la session et le rôle, même si le
    /// formulaire l'a déjà fait : on ne fait jamais confiance à l'interface seule.
    /// Les saisies sont aussi revalidées ici, pas seulement dans les écrans.
    /// </summary>
    public class PlaceController
    {
        private readonly AuthController          _authController;
        private readonly SalleRepository         _salleRepo;
        private readonly PlaceRepository         _placeRepo;
        private readonly ServiceReservationPlace _serviceReservation;

        // Erreurs SQL Server de violation d'unicité (contrainte / index unique).
        private const int ErreurUnique1 = 2627;
        private const int ErreurUnique2 = 2601;

        public PlaceController()
        {
            _authController     = new AuthController();
            _salleRepo          = new SalleRepository();
            _placeRepo          = new PlaceRepository();
            _serviceReservation = new ServiceReservationPlace();
        }

        
        //  SPRINT2 (BF-28) : salles — réservé à l'Administrateur
        

        /// <summary>Liste des salles pour l'écran d'administration.</summary>
        public (bool Succes, string Message, List<Salle> Salles) ListerSalles(bool inclureInactives)
        {
            var acces = _authController.VerifierAcces(Role.Administrateur);
            if (!acces.Autorise)
                return (false, acces.Message, new List<Salle>());

            return Executer(() => _salleRepo.Lister(inclureInactives), new List<Salle>());
        }

        /// <summary>
        /// Ajoute (id = 0) ou modifie une salle.
        /// Règles : nom obligatoire (100 caractères max), capacité &gt; 0.
        /// </summary>
        public (bool Succes, string Message) EnregistrerSalle(int id, string nom, int etage, int capacite)
        {
            var acces = _authController.VerifierAcces(Role.Administrateur);
            if (!acces.Autorise)
                return (false, acces.Message);

            string nomPropre = nom?.Trim();
            if (string.IsNullOrEmpty(nomPropre))
                return (false, "Le nom de la salle est obligatoire.");
            if (nomPropre.Length > 100)
                return (false, "Le nom de la salle ne doit pas dépasser 100 caractères.");
            if (capacite <= 0)
                return (false, "La capacité doit être supérieure à 0.");

            try
            {
                var salle = new Salle
                {
                    Id       = id,
                    Nom      = nomPropre,
                    Etage    = etage,
                    Capacite = capacite,
                    Active   = true
                };

                if (id == 0)
                {
                    _salleRepo.Inserer(salle);
                    return (true, "Salle ajoutée.");
                }

                if (_salleRepo.ChercherParId(id) == null)
                    return (false, "Cette salle n'existe plus.");

                _salleRepo.Modifier(salle);
                return (true, "Salle modifiée.");
            }
            catch (Exception)
            {
                return (false, "Impossible d'enregistrer la salle. Réessayez.");
            }
        }

        /// <summary>
        /// Désactive ou réactive une salle. Pas de suppression : les réservations
        /// passées gardent ainsi une salle valide à laquelle se rattacher.
        /// </summary>
        public (bool Succes, string Message) ChangerActivationSalle(int id, bool active)
        {
            var acces = _authController.VerifierAcces(Role.Administrateur);
            if (!acces.Autorise)
                return (false, acces.Message);

            try
            {
                if (_salleRepo.ChercherParId(id) == null)
                    return (false, "Cette salle n'existe plus.");

                _salleRepo.ChangerActivation(id, active);
                return (true, active
                    ? "Salle réactivée."
                    : "Salle désactivée : ses places ne sont plus proposées à la réservation.");
            }
            catch (Exception)
            {
                return (false, "Impossible de modifier l'état de la salle.");
            }
        }

        // ================================================================
        //  SPRINT2 (BF-28) : places — réservé à l'Administrateur
        // ================================================================

        /// <summary>Liste des places pour l'écran d'administration.</summary>
        public (bool Succes, string Message, List<Place> Places) ListerPlaces(int? salleId, bool inclureInactives)
        {
            var acces = _authController.VerifierAcces(Role.Administrateur);
            if (!acces.Autorise)
                return (false, acces.Message, new List<Place>());

            return Executer(() => _placeRepo.Lister(salleId, inclureInactives), new List<Place>());
        }

        /// <summary>
        /// Ajoute (id = 0) ou modifie une place.
        /// Règles : numéro obligatoire (20 caractères max), salle existante,
        /// numéro unique dans la salle.
        /// </summary>
        public (bool Succes, string Message) EnregistrerPlace(int id, string numero, int salleId)
        {
            var acces = _authController.VerifierAcces(Role.Administrateur);
            if (!acces.Autorise)
                return (false, acces.Message);

            string numeroPropre = numero?.Trim();
            if (string.IsNullOrEmpty(numeroPropre))
                return (false, "Le numéro de la place est obligatoire.");
            if (numeroPropre.Length > 20)
                return (false, "Le numéro de la place ne doit pas dépasser 20 caractères.");

            try
            {
                if (_salleRepo.ChercherParId(salleId) == null)
                    return (false, "Veuillez choisir une salle valide.");

                if (_placeRepo.NumeroExiste(salleId, numeroPropre, id))
                    return (false, string.Format(
                        "La place '{0}' existe déjà dans cette salle.", numeroPropre));

                var place = new Place
                {
                    Id      = id,
                    Numero  = numeroPropre,
                    SalleId = salleId,
                    Active  = true
                };

                if (id == 0)
                {
                    _placeRepo.Inserer(place);
                    return (true, "Place ajoutée.");
                }

                if (_placeRepo.ChercherParId(id) == null)
                    return (false, "Cette place n'existe plus.");

                _placeRepo.Modifier(place);
                return (true, "Place modifiée.");
            }
            catch (SqlException ex) when (ex.Number == ErreurUnique1 || ex.Number == ErreurUnique2)
            {
                // Cas rare : un autre admin a créé le même numéro entre notre
                // vérification et l'INSERT. La contrainte UNIQUE nous protège.
                return (false, "Ce numéro de place existe déjà dans cette salle.");
            }
            catch (Exception)
            {
                return (false, "Impossible d'enregistrer la place. Réessayez.");
            }
        }

        /// <summary>Désactive ou réactive une place (jamais de suppression).</summary>
        public (bool Succes, string Message) ChangerActivationPlace(int id, bool active)
        {
            var acces = _authController.VerifierAcces(Role.Administrateur);
            if (!acces.Autorise)
                return (false, acces.Message);

            try
            {
                if (_placeRepo.ChercherParId(id) == null)
                    return (false, "Cette place n'existe plus.");

                _placeRepo.ChangerActivation(id, active);
                return (true, active ? "Place réactivée." : "Place désactivée.");
            }
            catch (Exception)
            {
                return (false, "Impossible de modifier l'état de la place.");
            }
        }

        // ================================================================
        //  SPRINT2 (BF-20) : consultation — tous les rôles connectés
        // ================================================================

        /// <summary>Salles actives, pour la liste déroulante du filtre.</summary>
        public (bool Succes, string Message, List<Salle> Salles) ListerSallesActives()
        {
            var acces = _authController.VerifierAcces(
                Role.Etudiant, Role.Bibliothecaire, Role.Administrateur);
            if (!acces.Autorise)
                return (false, acces.Message, new List<Salle>());

            return Executer(() => _salleRepo.Lister(false), new List<Salle>());
        }

        /// <summary>
        /// SPRINT2 (BF-20) : état libre / occupé de chaque place réservable
        /// pour une date et un créneau, éventuellement limité à une salle.
        /// </summary>
        public (bool Succes, string Message, List<DisponibilitePlace> Places) RechercherDisponibilites(
            DateTime date, TimeSpan heureDebut, TimeSpan heureFin, int? salleId)
        {
            var acces = _authController.VerifierAcces(
                Role.Etudiant, Role.Bibliothecaire, Role.Administrateur);
            if (!acces.Autorise)
                return (false, acces.Message, new List<DisponibilitePlace>());

            TimeSpan debut = ReglesReservation.ArrondirMinute(heureDebut);
            TimeSpan fin   = ReglesReservation.ArrondirMinute(heureFin);

            string erreur = ReglesReservation.ValiderRecherche(date, debut, fin, DateTime.Now);
            if (erreur != null)
                return (false, erreur, new List<DisponibilitePlace>());

            return Executer(
                () => _placeRepo.ChercherDisponibilites(date.Date, debut, fin, salleId),
                new List<DisponibilitePlace>());
        }

        // ================================================================
        //  SPRINT2 (BF-21 / BF-22) : réservation — Étudiant uniquement
        // ================================================================

        /// <summary>Places proposées dans FrmReservation (place et salle actives).</summary>
        public (bool Succes, string Message, List<Place> Places) ListerPlacesReservables()
        {
            var acces = _authController.VerifierAcces(Role.Etudiant);
            if (!acces.Autorise)
                return (false, acces.Message, new List<Place>());

            return Executer(() => _placeRepo.ListerReservables(), new List<Place>());
        }

        /// <summary>
        /// SPRINT2 (BF-21) : réserve une place pour l'étudiant connecté.
        /// L'id de l'utilisateur vient TOUJOURS de la session, jamais du formulaire :
        /// impossible de réserver au nom de quelqu'un d'autre.
        /// Conflit = true quand la place est déjà prise (BF-22), pour que l'écran
        /// propose de revenir à la liste des places.
        /// </summary>
        public (bool Succes, bool Conflit, string Message) ReserverPlace(
            int placeId, DateTime date, TimeSpan heureDebut, TimeSpan heureFin)
        {
            var acces = _authController.VerifierAcces(Role.Etudiant);
            if (!acces.Autorise)
                return (false, false, acces.Message);

            if (placeId <= 0)
                return (false, false, "Veuillez choisir une place.");

            TimeSpan debut = ReglesReservation.ArrondirMinute(heureDebut);
            TimeSpan fin   = ReglesReservation.ArrondirMinute(heureFin);

            string erreur = ReglesReservation.ValiderCreneau(date, debut, fin, DateTime.Now);
            if (erreur != null)
                return (false, false, erreur);

            var reservation = new ReservationPlace
            {
                UtilisateurId = SessionCourante.Instance.UtilisateurId,
                PlaceId       = placeId,
                Date          = date.Date,
                HeureDebut    = debut,
                HeureFin      = fin,
                Statut        = ReservationPlace.StatutActive
            };

            // Le contrôle de chevauchement + l'INSERT se font dans la même
            // transaction, à l'intérieur du service (BF-22).
            return _serviceReservation.Reserver(reservation);
        }

        // ================================================================
        //  SPRINT3 (BF-23) : mes réservations — Étudiant uniquement
        // ================================================================

        /// <summary>
        /// SPRINT3 (BF-23) : les réservations de l'étudiant CONNECTÉ (id lu dans
        /// la session, jamais dans le formulaire).
        /// </summary>
        public (bool Succes, string Message, List<ReservationPlace> Reservations) ListerMesReservations()
        {
            var acces = _authController.VerifierAcces(MatriceRoles.MesReservations);
            if (!acces.Autorise)
                return (false, acces.Message, new List<ReservationPlace>());

            int uid = SessionCourante.Instance.UtilisateurId;
            return Executer(() => new ReservationPlaceRepository().ListerParUtilisateur(uid),
                new List<ReservationPlace>());
        }

        /// <summary>
        /// SPRINT3 (BF-23) : nouveau créneau (même place) pour une réservation de
        /// l'étudiant connecté. Le créneau repasse par les règles du Sprint 2
        /// (horaires d'ouverture, durée max, pas dans le passé), puis le service
        /// refait le contrôle de chevauchement en transaction.
        /// </summary>
        public (bool Succes, bool Conflit, string Message) ModifierReservation(
            int reservationId, DateTime date, TimeSpan heureDebut, TimeSpan heureFin)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.MesReservations);
            if (!acces.Autorise)
                return (false, false, acces.Message);

            if (reservationId <= 0)
                return (false, false, "Sélectionnez d'abord une réservation.");

            TimeSpan debut = ReglesReservation.ArrondirMinute(heureDebut);
            TimeSpan fin   = ReglesReservation.ArrondirMinute(heureFin);
            DateTime maintenant = DateTime.Now;

            string erreur = ReglesReservation.ValiderCreneau(date, debut, fin, maintenant);
            if (erreur != null)
                return (false, false, erreur);

            return _serviceReservation.Modifier(reservationId, SessionCourante.Instance.UtilisateurId,
                date.Date, debut, fin, maintenant);
        }

        /// <summary>SPRINT3 (BF-23) : annule une réservation de l'étudiant connecté.</summary>
        public (bool Succes, string Message) AnnulerReservation(int reservationId)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.MesReservations);
            if (!acces.Autorise)
                return (false, acces.Message);

            if (reservationId <= 0)
                return (false, "Sélectionnez d'abord une réservation.");

            return _serviceReservation.Annuler(reservationId, SessionCourante.Instance.UtilisateurId, DateTime.Now);
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        /// <summary>
        /// Petit utilitaire pour les lectures : on attrape l'erreur et on renvoie
        /// un message simple au lieu de laisser planter l'écran.
        /// </summary>
        private static (bool, string, T) Executer<T>(Func<T> lecture, T valeurVide)
        {
            try
            {
                return (true, null, lecture());
            }
            catch (Exception)
            {
                return (false, "Impossible de charger les données. Vérifiez la connexion à la base.", valeurVide);
            }
        }
    }
}
