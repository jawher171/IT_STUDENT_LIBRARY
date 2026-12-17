using System.Data.SqlClient;

namespace ITStudentLibrary.Services
{
    /// <summary>
    /// SPRINT3 : reconnaissance des erreurs SQL Server que l'on sait traiter
    /// proprement (au lieu de les répéter dans chaque classe comme au Sprint 2).
    /// </summary>
    public static class ErreursSql
    {
        // Violation d'une contrainte UNIQUE ou d'un index unique.
        private const int ErreurUnique1 = 2627;
        private const int ErreurUnique2 = 2601;

        // Concurrence : deadlock, attente de verrou trop longue, timeout client.
        private const int ErreurDeadlock      = 1205;
        private const int ErreurLockTimeout   = 1222;
        private const int ErreurTimeoutClient = -2;

        // Violation d'une clé étrangère (ex : supprimer une ligne encore référencée).
        private const int ErreurContrainte = 547;

        public const string MessageServeurSollicite =
            "Le serveur est très sollicité en ce moment, l'opération n'a pas été enregistrée. " +
            "Réessayez dans quelques secondes.";

        public const string MessageErreurInattendue =
            "Une erreur inattendue s'est produite, l'opération n'a pas été enregistrée.";

        public static bool EstViolationUnicite(SqlException ex)
        {
            return ex.Number == ErreurUnique1 || ex.Number == ErreurUnique2;
        }

        public static bool EstConcurrence(SqlException ex)
        {
            return ex.Number == ErreurDeadlock
                || ex.Number == ErreurLockTimeout
                || ex.Number == ErreurTimeoutClient;
        }

        public static bool EstViolationContrainte(SqlException ex)
        {
            return ex.Number == ErreurContrainte;
        }
    }
}
