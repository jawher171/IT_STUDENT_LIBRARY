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
    /// SPRINT3 (BF-37, BF-30, BF-31) : logique du catalogue.
    /// Les écritures se font en UNE transaction (séquence
    /// "enregistrerLivreEtExemplaires") : soit le livre ET tous ses exemplaires
    /// sont enregistrés, soit rien ne l'est.
    /// Les saisies arrivent déjà validées par LivreController.
    /// </summary>
    public class ServiceLivre
    {
        private readonly LivreRepository            _livreRepo;
        private readonly ExemplaireRepository       _exemplaireRepo;
        private readonly PretRepository             _pretRepo;
        private readonly ReservationLivreRepository _reservationRepo;      // SPRINT4
        private readonly ServiceReservationLivre    _serviceReservation;   // SPRINT4

        public ServiceLivre()
        {
            _livreRepo          = new LivreRepository();
            _exemplaireRepo     = new ExemplaireRepository();
            _pretRepo           = new PretRepository();
            _reservationRepo    = new ReservationLivreRepository();
            _serviceReservation = new ServiceReservationLivre();
        }

        // ----------------------------------------------------------------
        //  Lectures
        // ----------------------------------------------------------------

        /// <summary>SPRINT3 (BF-30) : une page de résultats.</summary>
        public PageLivres RechercherLivres(CriteresRechercheLivre criteres, int page, int taillePage)
        {
            return _livreRepo.Rechercher(criteres, page, taillePage);
        }

        /// <summary>SPRINT3 (BF-37) : tous les livres (écran du bibliothécaire).</summary>
        public List<Livre> ListerLivres()
        {
            return _livreRepo.ListerTous();
        }

        /// <summary>
        /// SPRINT3 (BF-31) : le livre avec ses exemplaires, pour calculer
        /// "X disponibles sur Y". Null si le livre n'existe plus.
        /// </summary>
        public Livre ChargerFicheLivre(int livreId)
        {
            Livre livre = _livreRepo.ChercherParId(livreId);
            if (livre == null)
                return null;

            livre.Exemplaires = _exemplaireRepo.ListerParLivre(livreId);
            return livre;
        }

        // ----------------------------------------------------------------
        //  SPRINT3 (BF-37) : ajout / modification
        // ----------------------------------------------------------------

        /// <summary>
        /// Enregistre le livre (ajout si Id = 0, sinon modification), retire les
        /// exemplaires demandés et ajoute les nouveaux codes, tout dans une seule
        /// transaction. Un exemplaire ne peut être retiré que s'il est disponible
        /// et n'a jamais été prêté (on garde l'historique des prêts).
        /// SPRINT4 (BF-32) : un exemplaire "Réservé" ne peut pas être retiré ; si
        /// des exemplaires sont ajoutés et que le livre a une file d'attente, la
        /// file avance dans la même transaction (le premier est servi).
        /// </summary>
        public (bool Succes, string Message, int LivreId) EnregistrerLivreEtExemplaires(
            Livre livre, IList<string> codesAAjouter, IList<int> exemplairesARetirer)
        {
            if (livre == null) throw new ArgumentNullException("livre");

            var servis = new List<string>(); // SPRINT4 : étudiants servis par les nouveaux exemplaires
            try
            {
                using (SqlConnection cx = DatabaseHelper.CreerConnexion())
                using (SqlTransaction tx = cx.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    // 1. Le livre lui-même.
                    if (livre.Id == 0)
                    {
                        livre.Id = _livreRepo.Inserer(cx, tx, livre);
                    }
                    else
                    {
                        if (!_livreRepo.Verrouiller(cx, tx, livre.Id))
                        {
                            tx.Rollback();
                            return (false, "Ce livre n'existe plus (il a peut-être été supprimé depuis un autre poste).", 0);
                        }
                        _livreRepo.Modifier(cx, tx, livre);
                    }

                    // 2. Exemplaires retirés : verrouillés, puis contrôlés un par un.
                    if (exemplairesARetirer.Count > 0)
                    {
                        List<Exemplaire> actuels =
                            _exemplaireRepo.ListerParLivrePourMiseAJour(cx, tx, livre.Id);

                        foreach (int id in exemplairesARetirer)
                        {
                            Exemplaire ex = actuels.FirstOrDefault(e => e.Id == id);
                            if (ex == null)
                            {
                                tx.Rollback();
                                return (false, "Un des exemplaires à retirer n'existe plus. Rechargez la liste.", 0);
                            }
                            if (ex.EstReserve)
                            {
                                // SPRINT4 (BF-32) : mis de côté pour un étudiant.
                                tx.Rollback();
                                return (false, string.Format(
                                    "L'exemplaire « {0} » est réservé pour un étudiant : impossible de le retirer.", ex.Code), 0);
                            }
                            if (!ex.EstDisponible)
                            {
                                tx.Rollback();
                                return (false, string.Format(
                                    "L'exemplaire « {0} » est emprunté : impossible de le retirer.", ex.Code), 0);
                            }
                            if (_pretRepo.ExisteHistoriquePourExemplaire(cx, tx, ex.Id))
                            {
                                tx.Rollback();
                                return (false, string.Format(
                                    "L'exemplaire « {0} » a un historique de prêts : impossible de le retirer.", ex.Code), 0);
                            }
                            _exemplaireRepo.Supprimer(cx, tx, ex.Id);
                        }
                    }

                    // 3. Nouveaux exemplaires (statut Disponible).
                    foreach (string code in codesAAjouter)
                    {
                        if (_exemplaireRepo.CodeExiste(cx, tx, code))
                        {
                            tx.Rollback();
                            return (false, string.Format(
                                "Le code « {0} » est déjà utilisé par un autre exemplaire.", code), 0);
                        }
                        _exemplaireRepo.Inserer(cx, tx, new Exemplaire
                        {
                            LivreId = livre.Id,
                            Code    = code,
                            Statut  = Exemplaire.StatutDisponible
                        });
                    }

                    // 4. SPRINT4 (BF-32) : de nouveaux exemplaires servent la file
                    // d'attente du livre (le LIVRE est déjà verrouillé en 1. pour
                    // une modification ; un nouveau livre n'a pas de file).
                    if (codesAAjouter.Count > 0)
                        servis = _serviceReservation.AvancerFileAttente(cx, tx, livre.Id);

                    tx.Commit();
                }

                string message = "Livre et exemplaires enregistrés.";
                if (servis.Count > 0)
                    message += string.Format(" {0} réservation(s) en attente servie(s) : exemplaire(s) mis de côté pour {1}.",
                        servis.Count, string.Join(", ", servis));
                return (true, message, livre.Id);
            }
            catch (SqlException ex) when (ErreursSql.EstViolationUnicite(ex))
            {
                // Un autre poste a créé le même code entre notre contrôle et l'INSERT.
                return (false, "Un des codes d'exemplaire vient d'être utilisé ailleurs. Choisissez un autre code.", 0);
            }
            catch (SqlException ex) when (ErreursSql.EstConcurrence(ex))
            {
                return (false, ErreursSql.MessageServeurSollicite, 0);
            }
            catch (Exception)
            {
                return (false, ErreursSql.MessageErreurInattendue, 0);
            }
        }

        // ----------------------------------------------------------------
        //  SPRINT3 (BF-37) : suppression
        // ----------------------------------------------------------------

        /// <summary>
        /// Supprime un livre et ses exemplaires, sauf si :
        ///   - un de ses exemplaires est emprunté ;
        ///   - SPRINT4 (BF-37) : le livre a des réservations (actives ou historique) ;
        ///   - un de ses exemplaires a déjà été prêté (historique à conserver).
        /// Les exemplaires sont verrouillés pendant le contrôle : un prêt ne peut
        /// pas se glisser entre la vérification et le DELETE.
        /// </summary>
        public (bool Succes, string Message) SupprimerLivre(int livreId)
        {
            try
            {
                using (SqlConnection cx = DatabaseHelper.CreerConnexion())
                using (SqlTransaction tx = cx.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    if (!_livreRepo.Verrouiller(cx, tx, livreId))
                    {
                        tx.Rollback();
                        return (false, "Ce livre n'existe plus.");
                    }

                    List<Exemplaire> exemplaires =
                        _exemplaireRepo.ListerParLivrePourMiseAJour(cx, tx, livreId);

                    if (exemplaires.Any(e => e.EstEmprunte))
                    {
                        tx.Rollback();
                        return (false, "Suppression impossible : un exemplaire de ce livre est emprunté.");
                    }

                    // SPRINT4 (BF-37) : réservations actives ou passées (un exemplaire
                    // "Réservé" a toujours une réservation Attribuée derrière lui).
                    if (_reservationRepo.ExistePourLivre(cx, tx, livreId)
                        || exemplaires.Any(e => !e.EstDisponible))
                    {
                        tx.Rollback();
                        return (false, "Suppression impossible : ce livre a des réservations.");
                    }

                    if (_pretRepo.ExisteHistoriquePourLivre(cx, tx, livreId))
                    {
                        tx.Rollback();
                        return (false, "Suppression impossible : ce livre a un historique de prêts.");
                    }

                    _exemplaireRepo.SupprimerParLivre(cx, tx, livreId);
                    _livreRepo.Supprimer(cx, tx, livreId);
                    tx.Commit();
                }

                return (true, "Livre supprimé.");
            }
            catch (SqlException ex) when (ErreursSql.EstViolationContrainte(ex))
            {
                // Filet de sécurité : la base refuse si une ligne (prêt ou, au
                // Sprint 4, réservation) référence encore le livre.
                return (false, "Suppression impossible : ce livre a un historique de prêts ou des réservations.");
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
    }
}
