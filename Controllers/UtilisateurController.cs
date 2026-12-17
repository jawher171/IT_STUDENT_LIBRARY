using System;
using System.Collections.Generic;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Controllers
{
    /// <summary>
    /// SPRINT4 (BF-60) : contrôleur de la gestion des utilisateurs et des rôles.
    /// Séquence "Gérer les utilisateurs et les rôles" :
    /// FrmUtilisateurs → UtilisateurController → ServiceUtilisateur → UTILISATEUR.
    /// Réservé à l'administrateur (revérifié à chaque appel, NF-05).
    /// L'administrateur qui agit est TOUJOURS celui de la session.
    /// </summary>
    public class UtilisateurController
    {
        private const int LongueurRechercheMax = 100;

        private readonly AuthController     _authController;
        private readonly ServiceUtilisateur _serviceUtilisateur;

        public UtilisateurController()
        {
            _authController     = new AuthController();
            _serviceUtilisateur = new ServiceUtilisateur();
        }

        /// <summary>
        /// SPRINT4 (BF-60) : liste des utilisateurs, filtrée par un texte (nom,
        /// email ou matricule) et/ou un rôle (null = tous les rôles).
        /// </summary>
        public (bool Succes, string Message, List<Utilisateur> Utilisateurs) ListerUtilisateurs(
            string recherche, Role? role)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.GestionUtilisateurs);
            if (!acces.Autorise)
                return (false, acces.Message, new List<Utilisateur>());

            string texte = ReglesLivre.Nettoyer(recherche);
            if (texte != null && texte.Length > LongueurRechercheMax)
                return (false, string.Format("La recherche ne doit pas dépasser {0} caractères.", LongueurRechercheMax),
                    new List<Utilisateur>());

            if (role.HasValue && !Enum.IsDefined(typeof(Role), role.Value))
                return (false, "Rôle invalide.", new List<Utilisateur>());

            try
            {
                string motif = texte == null ? null : ReglesLivre.MotifContient(texte);
                return (true, null, _serviceUtilisateur.ListerUtilisateurs(motif, role));
            }
            catch (Exception)
            {
                return (false, "Impossible de charger les utilisateurs. Vérifiez la connexion à la base.",
                    new List<Utilisateur>());
            }
        }

        /// <summary>
        /// SPRINT4 (BF-60) : "appliquerAction(id, action)". nouveauRole ne sert que
        /// pour le changement de rôle. Les règles (pas soi-même, dernier
        /// administrateur actif) sont contrôlées dans la transaction du service.
        /// </summary>
        public (bool Succes, string Message) AppliquerAction(int utilisateurId, ActionUtilisateur action,
            Role nouveauRole = Role.Etudiant)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.GestionUtilisateurs);
            if (!acces.Autorise)
                return (false, acces.Message);

            if (utilisateurId <= 0)
                return (false, "Sélectionnez d'abord un utilisateur.");

            if (!Enum.IsDefined(typeof(ActionUtilisateur), action)
                || !Enum.IsDefined(typeof(Role), nouveauRole))
                return (false, "Action invalide.");

            return _serviceUtilisateur.AppliquerAction(
                utilisateurId, action, nouveauRole, SessionCourante.Instance.UtilisateurId);
        }
    }
}
