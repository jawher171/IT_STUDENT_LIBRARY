using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ITStudentLibrary.Data;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Services
{
    /// <summary>
    /// SPRINT4 (BF-60) : gestion des utilisateurs et des rôles par l'administrateur
    /// ("UtilisateurService" des diagrammes). Aucune table : on modifie UTILISATEUR.
    /// Règles de sécurité, vérifiées DANS la transaction :
    ///   - on ne supprime jamais un compte (désactivation seulement) ;
    ///   - un administrateur ne peut ni désactiver ni rétrograder son propre compte ;
    ///   - il reste toujours au moins un administrateur actif.
    /// </summary>
    public class ServiceUtilisateur
    {
        public const string MessageDernierAdmin =
            "Action refusée : l'application doit toujours garder au moins un administrateur actif.";

        private readonly UtilisateurRepository _utilisateurRepo;

        public ServiceUtilisateur()
        {
            _utilisateurRepo = new UtilisateurRepository();
        }

        /// <summary>SPRINT4 (BF-60) : liste filtrée (motif LIKE déjà échappé, ou null).</summary>
        public List<Utilisateur> ListerUtilisateurs(string motif, Role? role)
        {
            return _utilisateurRepo.Lister(motif, role);
        }

        /// <summary>
        /// SPRINT4 (BF-60) : applique une action sur le compte "cibleId".
        /// adminId = l'administrateur connecté (lu dans la session par le contrôleur).
        /// nouveauRole n'est utilisé que pour ActionUtilisateur.ChangerRole.
        /// </summary>
        public (bool Succes, string Message) AppliquerAction(int cibleId, ActionUtilisateur action,
            Role nouveauRole, int adminId)
        {
            try
            {
                string message;
                using (SqlConnection cx = DatabaseHelper.CreerConnexion())
                using (SqlTransaction tx = cx.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    // 1. Les administrateurs actifs d'abord (même ordre de verrous partout).
                    int adminsActifs = _utilisateurRepo.CompterAdministrateursActifs(cx, tx);

                    // 2. Puis le compte visé.
                    Utilisateur cible = _utilisateurRepo.ChercherPourMiseAJour(cx, tx, cibleId);
                    if (cible == null)
                    {
                        tx.Rollback();
                        return (false, "Cet utilisateur n'existe plus.");
                    }

                    bool estSoiMeme       = cible.Id == adminId;
                    bool estAdminActif    = cible.Role == Role.Administrateur && cible.Actif;
                    bool dernierAdminActif = estAdminActif && adminsActifs <= 1;

                    string refus = null;
                    switch (action)
                    {
                        case ActionUtilisateur.ChangerRole:
                            if (cible.Role == nouveauRole)
                                refus = string.Format("{0} a déjà ce rôle.", cible.Nom);
                            else if (estSoiMeme && nouveauRole != Role.Administrateur)
                                refus = "Vous ne pouvez pas retirer votre propre rôle d'administrateur.";
                            else if (dernierAdminActif && nouveauRole != Role.Administrateur)
                                refus = MessageDernierAdmin;
                            break;

                        case ActionUtilisateur.Desactiver:
                            if (!cible.Actif)
                                refus = "Ce compte est déjà désactivé.";
                            else if (estSoiMeme)
                                refus = "Vous ne pouvez pas désactiver votre propre compte.";
                            else if (dernierAdminActif)
                                refus = MessageDernierAdmin;
                            break;

                        case ActionUtilisateur.Activer:
                            if (cible.Actif)
                                refus = "Ce compte est déjà actif.";
                            break;

                        case ActionUtilisateur.Debloquer:
                            if (!cible.EstBloque() && cible.NombreEchecs == 0)
                                refus = "Ce compte n'est pas bloqué.";
                            break;

                        default:
                            refus = "Action inconnue.";
                            break;
                    }

                    if (refus != null)
                    {
                        tx.Rollback();
                        return (false, refus);
                    }

                    switch (action)
                    {
                        case ActionUtilisateur.ChangerRole:
                            _utilisateurRepo.ChangerRole(cx, tx, cible.Id, nouveauRole);
                            message = string.Format(
                                "Rôle de {0} modifié. Le nouveau rôle s'appliquera à sa prochaine connexion.", cible.Nom);
                            break;

                        case ActionUtilisateur.Desactiver:
                            _utilisateurRepo.ChangerActif(cx, tx, cible.Id, false);
                            message = string.Format(
                                "Compte de {0} désactivé : il ne pourra plus se connecter.", cible.Nom);
                            break;

                        case ActionUtilisateur.Activer:
                            _utilisateurRepo.ChangerActif(cx, tx, cible.Id, true);
                            message = string.Format("Compte de {0} activé.", cible.Nom);
                            break;

                        default: // Debloquer
                            _utilisateurRepo.Debloquer(cx, tx, cible.Id);
                            message = string.Format("Compte de {0} débloqué.", cible.Nom);
                            break;
                    }

                    tx.Commit();
                }
                return (true, message);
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
