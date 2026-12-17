using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
    /// </summary>
    public class ServicePret
    {
        public const string MessageIndisponible =
            "Exemplaire indisponible : il est déjà emprunté.";

        private readonly ExemplaireRepository _exemplaireRepo;
        private readonly PretRepository       _pretRepo;

        public ServicePret()
        {
            _exemplaireRepo = new ExemplaireRepository();
            _pretRepo       = new PretRepository();
        }

        /// <summary>SPRINT3 (BF-34) : prêts non rendus.</summary>
        public List<Pret> ListerPretsActifs()
        {
            return _pretRepo.ListerActifs();
        }

        /// <summary>
        /// Prête l'exemplaire "code" à l'utilisateur (déjà contrôlé : existe et actif).
        /// Date de retour prévue = aujourd'hui + DureePretJours.
        /// </summary>
        public (bool Succes, string Message) EnregistrerPret(int utilisateurId, string code, DateTime aujourdhui)
        {
            try
            {
                Pret pret;
                using (SqlConnection cx = DatabaseHelper.CreerConnexion())
                using (SqlTransaction tx = cx.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    Exemplaire ex = _exemplaireRepo.VerrouillerParCode(cx, tx, code);
                    if (ex == null)
                    {
                        tx.Rollback();
                        return (false, MessageCodeInconnu(code));
                    }
                    if (!ex.EstDisponible)
                    {
                        tx.Rollback();
                        return (false, MessageIndisponible);
                    }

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

                    tx.Commit();
                }

                return (true, string.Format(
                    "Prêt enregistré. Retour prévu le {0:dd/MM/yyyy}.", pret.DateRetourPrevue));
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
        /// </summary>
        public (bool Succes, string Message) EnregistrerRetour(string code, DateTime aujourdhui)
        {
            try
            {
                Pret pret;
                using (SqlConnection cx = DatabaseHelper.CreerConnexion())
                using (SqlTransaction tx = cx.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    Exemplaire ex = _exemplaireRepo.VerrouillerParCode(cx, tx, code);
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

                    tx.Commit();
                }

                int joursRetard = (aujourdhui.Date - pret.DateRetourPrevue.Date).Days;
                return (true, joursRetard > 0
                    ? string.Format("Retour enregistré ({0} jour(s) après la date prévue).", joursRetard)
                    : "Retour enregistré. L'exemplaire est de nouveau disponible.");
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

        private static string MessageCodeInconnu(string code)
        {
            return string.Format("Aucun exemplaire ne porte le code « {0} ».", code);
        }
    }
}
