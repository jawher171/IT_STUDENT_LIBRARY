using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace ITStudentLibrary.Services
{
    /// <summary>
    /// Hachage et vérification de mots de passe sécurisés avec PBKDF2 (SHA-256).
    /// Format : iterations:selBase64:hashBase64
    /// </summary>
    public static class PasswordHasher
    {
        private const int Iterations = 100_000;
        private const int SaltBytes  = 16;
        private const int HashBytes  = 32;
        private const char Separateur = ':';

        /// <summary>
        /// Hache un mot de passe en clair et retourne la chaîne à stocker.
        /// </summary>
        public static string Hacher(string motDePasseClair)
        {
            if (string.IsNullOrEmpty(motDePasseClair))
                throw new ArgumentNullException("motDePasseClair");

            byte[] sel = GenererSel();
            byte[] hash = Deriver(motDePasseClair, sel, Iterations);

            return string.Concat(
                Iterations, Separateur,
                Convert.ToBase64String(sel), Separateur,
                Convert.ToBase64String(hash));
        }

        /// <summary>
        /// Vérifie qu'un mot de passe en clair correspond au hash stocké.
        /// Retourne faux si le format est invalide (pas d'exception).
        /// </summary>
        public static bool Verifier(string motDePasseClair, string hashStocke)
        {
            if (string.IsNullOrEmpty(motDePasseClair) || string.IsNullOrEmpty(hashStocke))
                return false;

            string[] parties = hashStocke.Split(Separateur);
            if (parties.Length != 3)
                return false;

            if (!int.TryParse(parties[0], out int iterations) || iterations <= 0)
                return false;

            byte[] sel;
            byte[] hashAttendu;
            try
            {
                sel          = Convert.FromBase64String(parties[1]);
                hashAttendu  = Convert.FromBase64String(parties[2]);
            }
            catch
            {
                return false;
            }

            byte[] hashCalcule = Deriver(motDePasseClair, sel, iterations);
            return CompareraTempsConstant(hashCalcule, hashAttendu);
        }

        // ----------------------------------------------------------------
        //  Méthodes privées
        // ----------------------------------------------------------------

        private static byte[] GenererSel()
        {
            byte[] sel = new byte[SaltBytes];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(sel);
            return sel;
        }

        private static byte[] Deriver(string motDePasse, byte[] sel, int iterations)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                       motDePasse,
                       sel,
                       iterations,
                       HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(HashBytes);
            }
        }

        /// <summary>
        /// Comparaison en temps constant (longueur fixe) pour éviter
        /// les attaques par canal auxiliaire temporel.
        /// </summary>
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static bool CompareraTempsConstant(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
                diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
