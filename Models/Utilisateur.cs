using System;

namespace ITStudentLibrary.Models
{

    /// Entité métier correspondant à la table UTILISATEUR (BF-01 M).
    /// Unicité de l'email et du matricule garantie en base et vérifiée en contrôleur.

    public class Utilisateur
    {
        public int      Id              { get; set; }
        public string   Nom             { get; set; }
        public string   Email           { get; set; }
        public string   Matricule       { get; set; }
        public string   MotDePasseHash  { get; set; }
        public Role     Role            { get; set; }
        public bool     Actif           { get; set; }
        public DateTime DateCreation    { get; set; }

        // SPRINT2 (BF-09) : nombre de mots de passe ratés à la suite.
        // Il repasse à 0 dès qu'un blocage est posé ou qu'une connexion réussit.
        public int      NombreEchecs    { get; set; }

        // SPRINT2 (BF-09) : jusqu'à quand le compte reste bloqué (UTC).
        // Null tant que le compte n'a jamais été bloqué ou après une connexion réussie.
        public DateTime? DateFinBlocage { get; set; }


        /// Vérifie si le mot de passe en clair correspond au hash stocké.
        /// Délègue à PasswordHasher pour rester découplé (BF-03).

        public bool VerifierMotDePasse(string motDePasseClair)
        {
            return Services.PasswordHasher.Verifier(motDePasseClair, MotDePasseHash);
        }

        /// <summary>
        /// SPRINT2 (BF-09) : le compte est-il bloqué en ce moment ?
        /// On compare en UTC des deux côtés, puisque la base écrit la date
        /// avec SYSUTCDATETIME(). Une fois la date dépassée, le compte se
        /// débloque tout seul, pas besoin de tâche planifiée.
        /// </summary>
        public bool EstBloque()
        {
            return DateFinBlocage.HasValue && DateFinBlocage.Value > DateTime.UtcNow;
        }
    }
}
