using System.Configuration;
using System.Data.SqlClient;

namespace ITStudentLibrary.Data
{
    public static class DatabaseHelper
    {
        private static string _connectionString;

        private static string ConnectionString
        {
            get
            {
                if (_connectionString == null)
                {
                    var cs = ConfigurationManager.ConnectionStrings["ITLibraryDB"];
                    if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                        throw new System.InvalidOperationException(
                            "La chaîne de connexion 'ITLibraryDB' est absente de App.config.");
                    _connectionString = cs.ConnectionString;
                }
                return _connectionString;
            }
        }

        /// <summary>
        /// Crée et retourne une connexion SQL ouverte.
        /// L'appelant est responsable de la fermer (using).
        /// </summary>
        public static SqlConnection CreerConnexion()
        {
            var connexion = new SqlConnection(ConnectionString);
            connexion.Open();
            return connexion;
        }
    }
}
