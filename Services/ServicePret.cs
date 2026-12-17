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
    /// SPRINT3 (BF-34) : enregistrement des prêts et des retours.
    /// Chaque opération tient dans UNE transaction : le prêt (ou le retour) et
    /// le statut de l'exemplaire changent ensemble, jamais l'un sans l'autre.
    /// Concurrence : l'exemplaire est lu avec UPDLOCK + HOLDLOCK, donc si deux
    /// bibliothécaires prêtent le même exemplaire au même instant, le second
    /// attend le premier puis voit "Emprunté". L'index unique filtré
    /// UX_PRET_EXEMPLAIRE_ACTIF reste le dernier filet de sécurité.
    /// SPRINT4 (BF-32) : le prêt et le retour touchent aussi à la file d'attente
    /// du livre. On verrouille donc d'abord la ligne du LIVRE, puis l'exemplaire
    /// (même ordre que ServiceReservationLivre : pas d'interblocage), et tout
    /// reste dans la MÊME transaction.
    /// </summary>
    public class ServicePret
    {
        public const string MessageIndisponible =
            "Exemplaire indisponible : il est déjà emprunté.";

        // SPRINT4 (BF-32)
        public const string MessageReserveAutre =
            "Exemplaire réservé pour un autre étudiant.";

        private readonly ExemplaireRepository    _exemplaireRepo;
        private readonly PretRepository          _pretRepo;
        private readonly LivreRepository         _livreRepo;            // SPRINT4
        private readonly ServiceReservationLivre _serviceReservation;   // SPRINT4

        public ServicePret()
        {
            _exemplaireRepo     = new ExemplaireRepository();
            _pretRepo           = new PretRepository();
            _livreRepo          = new LivreRepository();
            _serviceReservation = new ServiceReservationLivre();
        }

        /// <summary>SPRINT3 (BF-34) : prêts non rendus.</summary>
        public List<Pret> ListerPretsActifs()
        {
            return _pretRepo.ListerActifs();
        }

        /// <summary>
        /// Prête l'exemplaire "code" à l'utilisateur (déjà contrôlé : existe et actif).
        /// Date de retour prévue = aujourd'hui + DureePretJours.
        /// SPRINT4 (BF-32) : statut accepté = Disponible, ou Réservé SEULEMENT si
        /// l'emprunteur a la réservation Attribuée de ce livre (elle passe alors à
        /// Terminée). Emprunté : refusé comme avant.
        /// </summary>
        public (bool Succes, string Message) EnregistrerPret(int utilisateurId, string code, DateTime aujourdhui)
        {
            try
            {
                Pret pret;
                bool reservationHonoree;
                using (SqlConnection cx = DatabaseHelper.CreerConnexion())
                using (SqlTransaction tx = cx.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    Exemplaire ex = VerrouillerLivrePuisExemplaire(cx, tx, code);
                    if (ex == null)
                    {
                        tx.Rollback();
                        return (false, MessageCodeInconnu(code));
                    }
                    if (ex.EstEmprunte)
                    {
                        tx.Rollback();
                        return (false, MessageIndisponible);
                    }

                    // SPRINT4 (BF-32) : un exemplaire mis de côté ne part qu'avec
                    // l'étudiant dont la réservation est Attribuée.
                    reservationHonoree = _serviceReservation.TerminerReservationAttribuee(
                        cx, tx, ex.LivreId, utilisateurId);

                    if (ex.EstReserve && !reservationHonoree)
                    {
                        tx.Rollback();
                        return (false, MessageReserveAutre);
                    }

                    // L'étudiant prend un AUTRE exemplaire disponible que celui mis
                    // de côté pour lui : il faudra libérer celui-là (fait plus bas,
                    // une fois l'exemplaire prêté passé à Emprunté).
                    bool libererAutreReserve = !ex.EstReserve && reservationHonoree;

                    pret = new Pret
                    {
                        ExemplaireId     = ex.Id,
                        UtilisateurId    = utilisateurId,
                        DateEmprunt      = aujourdhui.Date,
                        DateRetourPrevue = ReglesPret.CalculerDateRetourPrevue(aujourdhui)
                    };
                    pret.Id = _pretRepo.Inserer(cx, tx, pret);

                    ex.MarquerEmprunte();
                    _exemplaireRepo.ChangerStatut(cx, tx, ex.Id, ex.Statut);

                    // SPRINT4 (BF-32) : invariant "Réservé = Attribuée" maintenu.
                    if (libererAutreReserve)
                        LibererUnExemplaireReserve(cx, tx, ex.LivreId, ex.Id);

                    tx.Commit();
                }

                return (true, string.Format(
                    "Prêt enregistré{0}. Retour prévu le {1:dd/MM/yyyy}.",
                    reservationHonoree ? " (la réservation de l'étudiant est terminée)" : "",
                    pret.DateRetourPrevue));
            }
            catch (SqlException ex) when (ErreursSql.EstViolationUnicite(ex))
            {
                // Index unique filtré : un autre poste vient de prêter cet exemplaire.
                return (false, MessageIndisponible);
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

        /// <summary>
        /// Clôture le prêt actif de l'exemplaire "code" (dateRetour = aujourd'hui)
        /// et remet l'exemplaire à Disponible. La ligne de prêt est conservée.
        /// Un retour en retard est accepté normalement (pas de pénalité au Sprint 3).
        /// SPRINT4 (BF-32) : dans la même transaction, la file du livre avance :
        /// s'il y a une demande en attente, l'exemplaire rendu passe à "Réservé"
        /// pour le premier de la file (Attribuée) et les suivants gagnent une place.
        /// </summary>
        public (bool Succes, string Message) EnregistrerRetour(string code, DateTime aujourdhui)
        {
            try
            {
                Pret pret;
                List<string> servis;
                using (SqlConnection cx = DatabaseHelper.CreerConnexion())
                using (SqlTransaction tx = cx.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    Exemplaire ex = VerrouillerLivrePuisExemplaire(cx, tx, code);
                    if (ex == null)
                    {
                        tx.Rollback();
                        return (false, MessageCodeInconnu(code));
                    }

                    pret = _pretRepo.ChercherActifPourMiseAJour(cx, tx, ex.Id);
                    if (pret == null)
                    {
                        tx.Rollback();
                        return (false, "Aucun prêt actif pour cet exemplaire.");
                    }

                    pret.EnregistrerRetour(aujourdhui);
                    _pretRepo.EnregistrerRetour(cx, tx, pret.Id, pret.DateRetour.Value);

                    ex.MarquerDisponible();
                    _exemplaireRepo.ChangerStatut(cx, tx, ex.Id, ex.Statut);

                    // SPRINT4 (BF-32) : la file avance (l'exemplaire rendu en priorité).
                    servis = _serviceReservation.AvancerFileAttente(cx, tx, ex.LivreId, ex.Id);

                    tx.Commit();
                }

                int joursRetard = (aujourdhui.Date - pret.DateRetourPrevue.Date).Days;
                string retard = joursRetard > 0
                    ? string.Format(" ({0} jour(s) après la date prévue)", joursRetard)
                    : "";

                return (true, servis.Count > 0
                    ? string.Format("Retour enregistré{0}. Exemplaire réservé pour {1} (premier de la file d'attente).",
                        retard, servis[0])
                    : string.Format("Retour enregistré{0}. L'exemplaire est de nouveau disponible.", retard));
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

        /// <summary>
        /// SPRINT4 : verrouille la ligne du LIVRE puis l'exemplaire qui porte ce
        /// code (même ordre de verrous que ServiceReservationLivre). Null si le
        /// code est inconnu (ou l'exemplaire supprimé entre les deux lectures).
        /// </summary>
        private Exemplaire VerrouillerLivrePuisExemplaire(SqlConnection cx, SqlTransaction tx, string code)
        {
            int? livreId = _exemplaireRepo.ChercherLivreIdParCode(cx, tx, code);
            if (livreId == null)
                return null;

            _livreRepo.Verrouiller(cx, tx, livreId.Value);
            return _exemplaireRepo.VerrouillerParCode(cx, tx, code);
        }

        /// <summary>
        /// SPRINT4 (BF-32) : remet à Disponible un exemplaire "Réservé" du livre
        /// (autre que celui qu'on prête), puis fait avancer la file.
        /// </summary>
        private void LibererUnExemplaireReserve(SqlConnection cx, SqlTransaction tx, int livreId, int exemplairePreteId)
        {
            Exemplaire reserve = _exemplaireRepo
                .ListerParLivrePourMiseAJour(cx, tx, livreId)
                .Where(e => e.EstReserve && e.Id != exemplairePreteId)
                .OrderBy(e => e.Code, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault();

            if (reserve == null)
                return;

            reserve.MarquerDisponible();
            _exemplaireRepo.ChangerStatut(cx, tx, reserve.Id, reserve.Statut);
            _serviceReservation.AvancerFileAttente(cx, tx, livreId, reserve.Id);
        }

        private static string MessageCodeInconnu(string code)
        {
            return string.Format("Aucun exemplaire ne porte le code « {0} ».", code);
        }
    }
}
