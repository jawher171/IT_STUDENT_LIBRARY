using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace ITStudentLibrary.Services
{
    /// <summary>
    /// Politique de mot de passe et générateur de mots de passe temporaires (BF-03).
    /// Règles : minimum 8 caractères, au moins une majuscule, au moins un chiffre.
    /// </summary>
    public static class PasswordPolicy
    {
        // ----------------------------------------------------------------
        //  Validation
        // ----------------------------------------------------------------

        private static readonly Regex RegexMajuscule = new Regex(@"[A-Z]",    RegexOptions.Compiled);
        private static readonly Regex RegexChiffre   = new Regex(@"\d",       RegexOptions.Compiled);

        public static bool ContientAuMoins8Caracteres(string motDePasse)
        {
            return !string.IsNullOrEmpty(motDePasse) && motDePasse.Length >= 8;
        }

        public static bool ContientMajuscule(string motDePasse)
        {
            return !string.IsNullOrEmpty(motDePasse) && RegexMajuscule.IsMatch(motDePasse);
        }

        public static bool ContientChiffre(string motDePasse)
        {
            return !string.IsNullOrEmpty(motDePasse) && RegexChiffre.IsMatch(motDePasse);
        }

        /// <summary>
        /// Valide qu'un mot de passe respecte la politique.
        /// Retourne null si valide, sinon un message d'erreur en français.
        /// </summary>
        public static string Valider(string motDePasse)
        {
            if (!ContientAuMoins8Caracteres(motDePasse))
                return "Le mot de passe doit contenir au moins 8 caractères.";

            if (!ContientMajuscule(motDePasse))
                return "Le mot de passe doit contenir au moins une lettre majuscule.";

            if (!ContientChiffre(motDePasse))
                return "Le mot de passe doit contenir au moins un chiffre.";

            return null; // valide
        }

        /// <summary>
        /// Indique si le mot de passe est conforme à la politique.
        /// </summary>
        public static bool EstConforme(string motDePasse)
        {
            return Valider(motDePasse) == null;
        }

        
        //  Génération d'un mot de passe temporaire
    

        private const string Majuscules  = "ABCDEFGHJKLMNPQRSTUVWXYZ";   
        private const string Minuscules  = "abcdefghjkmnpqrstuvwxyz";    
        private const string Chiffres    = "23456789";                   
        private const string Speciaux    = "#@!$%^&*";
        private const int    LongueurMdp = 12;

        /// <summary>
        /// Génère un mot de passe temporaire aléatoire qui satisfait la politique.
        /// Utilise RandomNumberGenerator (cryptographiquement sûr).
        /// </summary>
        public static string GenererMotDePasseTemporaire()
        {
            char[] mdp = new char[LongueurMdp];

            // Garantir au moins un caractère de chaque catégorie obligatoire
            mdp[0] = TirerCaractere(Majuscules);
            mdp[1] = TirerCaractere(Chiffres);
            mdp[2] = TirerCaractere(Speciaux);

            // Remplir le reste
            string tous = Majuscules + Minuscules + Chiffres + Speciaux;
            for (int i = 3; i < LongueurMdp; i++)
                mdp[i] = TirerCaractere(tous);

            // Mélanger (Fisher-Yates avec RNG)
            MelangerTableau(mdp);

            string resultat = new string(mdp);

            // Vérification défensive
            if (!EstConforme(resultat))
                return GenererMotDePasseTemporaire(); // très improbable, récursion unique
            return resultat;
        }

        
       //  Helpers
        

        private static char TirerCaractere(string alphabet)
        {
            byte[] buf = new byte[4];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(buf);
            }
            uint index = BitConverter.ToUInt32(buf, 0) % (uint)alphabet.Length;
            return alphabet[(int)index];
        }

        private static void MelangerTableau(char[] tableau)
        {
            byte[] buf = new byte[4];
            using (var rng = new RNGCryptoServiceProvider())
            {
                for (int i = tableau.Length - 1; i > 0; i--)
                {
                    rng.GetBytes(buf);
                    uint j = BitConverter.ToUInt32(buf, 0) % (uint)(i + 1);
                    char tmp = tableau[i];
                    tableau[i] = tableau[(int)j];
                    tableau[(int)j] = tmp;
                }
            }
        }
    }
}
