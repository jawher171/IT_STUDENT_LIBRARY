using System;
using System.Collections.Generic;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Controllers
{
    /// <summary>
    /// SPRINT3 : contrôleur du catalogue.
    ///   - BF-37 : gestion des livres et exemplaires (Bibliothécaire) ;
    ///   - BF-30 : recherche paginée (rôles de MatriceRoles.Catalogue) ;
    ///   - BF-31 : fiche d'un livre (mêmes rôles).
    /// Comme au Sprint 2 : chaque méthode publique revérifie la session et le
    /// rôle, et revalide les saisies, même si l'écran l'a déjà fait.
    /// </summary>
    public class LivreController
    {
        private readonly AuthController _authController;
        private readonly ServiceLivre   _serviceLivre;

        public LivreController()
        {
            _authController = new AuthController();
            _serviceLivre   = new ServiceLivre();
        }

        // ================================================================
        //  SPRINT3 (BF-30) : recherche
        // ================================================================

        /// <summary>
        /// Recherche par titre, auteur, catégorie et/ou ISBN (tous facultatifs,
        /// combinés avec ET). Aucun critère = tout le catalogue, page par page.
        /// </summary>
        public (bool Succes, string Message, PageLivres Resultat) RechercherLivres(
            string titre, string auteur, string categorie, string isbn, int page)
        {
            var vide = new PageLivres { TaillePage = ReglesLivre.TaillePageRecherche };

            var acces = _authController.VerifierAcces(MatriceRoles.Catalogue);
            if (!acces.Autorise)
                return (false, acces.Message, vide);

            var criteres = new CriteresRechercheLivre
            {
                Titre     = ReglesLivre.Nettoyer(titre),
                Auteur    = ReglesLivre.Nettoyer(auteur),
                Categorie = ReglesLivre.Nettoyer(categorie),
                ISBN      = ReglesLivre.NormaliserIsbn(isbn)
            };

            string erreur =
                   VerifierLongueur(criteres.Titre,     ReglesLivre.LongueurTitre,      "Le titre recherché")
                ?? VerifierLongueur(criteres.Auteur,    ReglesLivre.LongueurAuteur,     "L'auteur recherché")
                ?? VerifierLongueur(criteres.Categorie, ReglesLivre.LongueurCategorie,  "La catégorie recherchée")
                ?? VerifierLongueur(criteres.ISBN,      ReglesLivre.LongueurIsbnSaisie, "L'ISBN recherché")
                ?? ReglesLivre.ValiderIsbnRecherche(criteres.ISBN);
            if (erreur != null)
                return (false, erreur, vide);

            int taille = ReglesLivre.TaillePageRecherche;
            return Executer(
                () => _serviceLivre.RechercherLivres(criteres, Math.Max(1, page), taille),
                vide);
        }

        // ================================================================
        //  SPRINT3 (BF-31) : fiche d'un livre
        // ================================================================

        /// <summary>
        /// Le livre et ses exemplaires. Si le livre a été supprimé entre-temps :
        /// Succes = false avec un message, et Livre = null.
        /// </summary>
        public (bool Succes, string Message, Livre Livre) ChargerFicheLivre(int livreId)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.Catalogue);
            if (!acces.Autorise)
                return (false, acces.Message, null);

            return ChargerLivre(livreId);
        }

        // ================================================================
        //  SPRINT3 (BF-37) : gestion — Bibliothécaire
        // ================================================================

        /// <summary>Liste de tous les livres pour l'écran de gestion.</summary>
        public (bool Succes, string Message, List<Livre> Livres) ListerLivres()
        {
            var acces = _authController.VerifierAcces(MatriceRoles.GestionLivres);
            if (!acces.Autorise)
                return (false, acces.Message, new List<Livre>());

            return Executer(() => _serviceLivre.ListerLivres(), new List<Livre>());
        }

        /// <summary>Le livre sélectionné avec ses exemplaires (écran de gestion).</summary>
        public (bool Succes, string Message, Livre Livre) ChargerLivrePourGestion(int livreId)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.GestionLivres);
            if (!acces.Autorise)
                return (false, acces.Message, null);

            return ChargerLivre(livreId);
        }

        /// <summary>
        /// Ajoute (id = 0) ou modifie un livre, et dans la même transaction ajoute
        /// les nouveaux exemplaires et retire ceux demandés.
        /// Règles : titre, auteur, catégorie, localisation obligatoires ; ISBN
        /// facultatif mais, s'il est saisi, 10 ou 13 caractères une fois les
        /// tirets / espaces retirés ; codes d'exemplaire obligatoires et uniques.
        /// </summary>
        public (bool Succes, string Message, int LivreId) EnregistrerLivre(
            int id, string titre, string auteur, string isbn, string categorie,
            string resume, string localisation,
            IList<string> codesAAjouter, IList<int> exemplairesARetirer)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.GestionLivres);
            if (!acces.Autorise)
                return (false, acces.Message, 0);

            if (id < 0)
                return (false, "Livre invalide.", 0);

            var livre = new Livre
            {
                Id           = id,
                Titre        = ReglesLivre.Nettoyer(titre),
                Auteur       = ReglesLivre.Nettoyer(auteur),
                ISBN         = ReglesLivre.NormaliserIsbn(isbn),
                Categorie    = ReglesLivre.Nettoyer(categorie),
                Resume       = ReglesLivre.Nettoyer(resume),
                Localisation = ReglesLivre.Nettoyer(localisation)
            };

            string erreur = ReglesLivre.ValiderLivre(livre);
            if (erreur != null)
                return (false, erreur, 0);

            // Codes à ajouter : nettoyés, valides et sans doublon dans la saisie.
            // (SQL Server compare sans tenir compte de la casse : on fait pareil.)
            var codes = new List<string>();
            var dejaVus = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string saisie in codesAAjouter ?? new List<string>())
            {
                string code = ReglesLivre.Nettoyer(saisie);
                erreur = ReglesLivre.ValiderCodeExemplaire(code);
                if (erreur != null)
                    return (false, erreur, 0);
                if (!dejaVus.Add(code))
                    return (false, string.Format("Le code « {0} » est saisi deux fois.", code), 0);
                codes.Add(code);
            }

            var aRetirer = new List<int>();
            foreach (int exemplaireId in exemplairesARetirer ?? new List<int>())
            {
                if (exemplaireId <= 0)
                    return (false, "Exemplaire à retirer invalide.", 0);
                if (!aRetirer.Contains(exemplaireId))
                    aRetirer.Add(exemplaireId);
            }
            if (id == 0 && aRetirer.Count > 0)
                return (false, "Un nouveau livre n'a pas encore d'exemplaire à retirer.", 0);

            return _serviceLivre.EnregistrerLivreEtExemplaires(livre, codes, aRetirer);
        }

        /// <summary>
        /// Supprime un livre et ses exemplaires. Refusé si un exemplaire est
        /// emprunté ou si le livre a un historique de prêts.
        /// SPRINT4 (BF-37) : refusé aussi si le livre a des réservations.
        /// </summary>
        public (bool Succes, string Message) SupprimerLivre(int livreId)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.GestionLivres);
            if (!acces.Autorise)
                return (false, acces.Message);

            if (livreId <= 0)
                return (false, "Sélectionnez d'abord un livre.");

            return _serviceLivre.SupprimerLivre(livreId);
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private (bool, string, Livre) ChargerLivre(int livreId)
        {
            if (livreId <= 0)
                return (false, "Livre invalide.", null);

            var resultat = Executer(() => _serviceLivre.ChargerFicheLivre(livreId), (Livre)null);
            if (resultat.Item1 && resultat.Item3 == null)
                return (false, "Ce livre n'existe plus (il a peut-être été supprimé).", null);
            return resultat;
        }

        private static string VerifierLongueur(string valeur, int max, string libelle)
        {
            if (valeur != null && valeur.Length > max)
                return string.Format("{0} ne doit pas dépasser {1} caractères.", libelle, max);
            return null;
        }

        /// <summary>Lecture protégée : message simple au lieu de faire planter l'écran.</summary>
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
