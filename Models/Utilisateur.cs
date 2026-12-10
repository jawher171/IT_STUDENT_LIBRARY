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

       
        /// Vérifie si le mot de passe en clair correspond au hash stocké.
        /// Délègue à PasswordHasher pour rester découplé (BF-03).
        
        public bool VerifierMotDePasse(string motDePasseClair)
        {
            return Services.PasswordHasher.Verifier(motDePasseClair, MotDePasseHash);
        }
    }
}
