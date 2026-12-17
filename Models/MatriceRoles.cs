namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT3 (NF-05) : qui a le droit d'utiliser quel écran du Sprint 3.
    /// SPRINT4 : mêmes règles pour les écrans du Sprint 4.
    /// C'est le SEUL endroit à modifier pour changer ces droits : le menu
    /// principal, la garde de chaque formulaire et chaque méthode de contrôleur
    /// lisent ces listes (défense en profondeur).
    /// On renvoie un nouveau tableau à chaque appel pour que personne ne puisse
    /// modifier la matrice par erreur depuis l'extérieur.
    /// (Les écrans des Sprints 1 et 2 gardent leurs propres contrôles.)
    /// </summary>
    public static class MatriceRoles
    {
        /// <summary>
        /// BF-30 / BF-31 : recherche et fiche d'un livre.
        /// Le diagramme de cas d'utilisation S3 ne cite que l'étudiant ; on
        /// l'ouvre aussi au bibliothécaire (il en a besoin au comptoir) et à
        /// l'administrateur (consultation seule).
        /// </summary>
        public static Role[] Catalogue
        {
            get { return new[] { Role.Etudiant, Role.Bibliothecaire, Role.Administrateur }; }
        }

        /// <summary>BF-37 : ajout / modification / suppression des livres et exemplaires.</summary>
        public static Role[] GestionLivres
        {
            get { return new[] { Role.Bibliothecaire }; }
        }

        /// <summary>BF-34 : enregistrement des prêts et des retours.</summary>
        public static Role[] PretsRetours
        {
            get { return new[] { Role.Bibliothecaire }; }
        }

        /// <summary>BF-23 : modifier / annuler ses propres réservations de place.</summary>
        public static Role[] MesReservations
        {
            get { return new[] { Role.Etudiant }; }
        }

        /// <summary>SPRINT4 (BF-32, BF-33) : réserver un livre / annuler sa réservation.</summary>
        public static Role[] ReservationLivres
        {
            get { return new[] { Role.Etudiant }; }
        }

        /// <summary>SPRINT4 (BF-60) : gestion des utilisateurs et des rôles.</summary>
        public static Role[] GestionUtilisateurs
        {
            get { return new[] { Role.Administrateur }; }
        }

        /// <summary>SPRINT4 (BF-61) : tableau de bord.</summary>
        public static Role[] TableauDeBord
        {
            get { return new[] { Role.Administrateur }; }
        }

        /// <summary>Le rôle donné fait-il partie de la liste ?</summary>
        public static bool Autorise(Role role, Role[] rolesAutorises)
        {
            foreach (Role r in rolesAutorises)
            {
                if (r == role) return true;
            }
            return false;
        }
    }
}
