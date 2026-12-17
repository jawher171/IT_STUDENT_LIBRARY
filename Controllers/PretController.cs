using System;
using System.Collections.Generic;
using ITStudentLibrary.Data;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Controllers
{
    /// <summary>
    /// SPRINT3 (BF-34) : contrôleur des prêts et retours (Bibliothécaire).
    /// Séquences "Enregistrer un prêt" et "Enregistrer un retour" :
    /// FrmPrets → PretController → ServicePret → EXEMPLAIRE / PRET.
    /// </summary>
    public class PretController
    {
        private const int LongueurMatricule = 30;

        private readonly AuthController        _authController;
        private readonly UtilisateurRepository _utilisateurRepo;
        private readonly ServicePret           _servicePret;

        public PretController()
        {
            _authController  = new AuthController();
            _utilisateurRepo = new UtilisateurRepository();
            _servicePret     = new ServicePret();
        }

        /// <summary>
        /// SPRINT3 (BF-34) : prête l'exemplaire "code" à l'utilisateur "matricule".
        /// L'utilisateur doit exister et être actif ; l'exemplaire doit exister
        /// et être disponible (contrôlé dans la transaction, voir ServicePret).
        /// </summary>
        public (bool Succes, string Message) EnregistrerPret(string matricule, string code)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.PretsRetours);
            if (!acces.Autorise)
                return (false, acces.Message);

            string matriculePropre = ReglesLivre.Nettoyer(matricule);
            if (matriculePropre == null)
                return (false, "Saisissez le matricule de l'emprunteur.");
            if (matriculePropre.Length > LongueurMatricule)
                return (false, string.Format("Le matricule ne doit pas dépasser {0} caractères.", LongueurMatricule));

            string codePropre = ReglesLivre.Nettoyer(code);
            string erreur = ReglesLivre.ValiderCodeExemplaire(codePropre);
            if (erreur != null)
                return (false, erreur);

            Utilisateur emprunteur;
            try
            {
                emprunteur = _utilisateurRepo.ChercherParMatricule(matriculePropre);
            }
            catch (Exception)
            {
                return (false, "Impossible de vérifier l'emprunteur. Vérifiez la connexion à la base.");
            }

            if (emprunteur == null)
                return (false, "Aucun utilisateur ne porte ce matricule.");
            if (!emprunteur.Actif)
                return (false, "Ce compte utilisateur est désactivé : prêt impossible.");

            return _servicePret.EnregistrerPret(emprunteur.Id, codePropre, DateTime.Today);
        }

        /// <summary>SPRINT3 (BF-34) : enregistre le retour de l'exemplaire "code".</summary>
        public (bool Succes, string Message) EnregistrerRetour(string code)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.PretsRetours);
            if (!acces.Autorise)
                return (false, acces.Message);

            string codePropre = ReglesLivre.Nettoyer(code);
            string erreur = ReglesLivre.ValiderCodeExemplaire(codePropre);
            if (erreur != null)
                return (false, erreur);

            return _servicePret.EnregistrerRetour(codePropre, DateTime.Today);
        }

        /// <summary>SPRINT3 (BF-34) : prêts en cours, pour la grille de l'écran.</summary>
        public (bool Succes, string Message, List<Pret> Prets) ListerPretsActifs()
        {
            var acces = _authController.VerifierAcces(MatriceRoles.PretsRetours);
            if (!acces.Autorise)
                return (false, acces.Message, new List<Pret>());

            try
            {
                return (true, null, _servicePret.ListerPretsActifs());
            }
            catch (Exception)
            {
                return (false, "Impossible de charger les prêts en cours. Vérifiez la connexion à la base.", new List<Pret>());
            }
        }
    }
}
