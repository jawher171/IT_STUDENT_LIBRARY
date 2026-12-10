using System;

namespace ITStudentLibrary.Models
{
    /// <summary>
    /// Entité métier correspondant à la table CODE_VERIFICATION (A-1 M).
    /// Règles : code à 6 chiffres, expire après 5 min, max 5 essais, usage unique.
    /// </summary>
    public class CodeVerification
    {
        public int      Id              { get; set; }
        public int      UtilisateurId   { get; set; }
        public string   CodeHash        { get; set; }
        public DateTime DateExpiration  { get; set; }
        public int      Essais          { get; set; }
        public bool     Utilise         { get; set; }

        /// <summary>
        /// Retourne vrai si la date d'expiration est dépassée.
        /// </summary>
        public bool EstExpire()
        {
            return DateTime.UtcNow >= DateExpiration;
        }

        /// <summary>
        /// Retourne vrai si le code est encore utilisable :
        /// non utilisé, non expiré, et moins de 5 essais.
        /// </summary>
        public bool EstValide()
        {
            return !Utilise && !EstExpire() && Essais < 5;
        }
    }
}
