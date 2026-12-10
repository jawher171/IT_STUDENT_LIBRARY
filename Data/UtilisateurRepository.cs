using System;
using System.Data;
using System.Data.SqlClient;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Data
{
    /// <summary>
    /// Accès aux données de la table UTILISATEUR
    /// </summary>
    public class UtilisateurRepository
    {
       

        /// <summary>
        /// Recherche un utilisateur par son email OU son matricule.
        /// Hypothèse A-ID-1 : les deux colonnes sont uniques — un seul résultat possible.
        /// </summary>
        public Utilisateur ChercherParIdentifiant(string identifiant)
        {
            const string sql = @"
                SELECT id, nom, email, matricule, motDePasseHash, role, actif, dateCreation
                FROM   dbo.UTILISATEUR
                WHERE  email = @id OR matricule = @id";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@id", SqlDbType.NVarChar, 256).Value = identifiant;
                using (var dr = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (dr.Read())
                        return Mapper(dr);
                }
            }
            return null;
        }

        /// <summary>Recherche un utilisateur par son identifiant primaire.</summary>
        public Utilisateur ChercherParId(int id)
        {
            const string sql = @"
                SELECT id, nom, email, matricule, motDePasseHash, role, actif, dateCreation
                FROM   dbo.UTILISATEUR
                WHERE  id = @id";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                using (var dr = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (dr.Read())
                        return Mapper(dr);
                }
            }
            return null;
        }

        /// <summary>Vérifie qu'aucun autre utilisateur n'utilise déjà cet email.</summary>
        public bool EmailExiste(string email, int excluId = 0)
        {
            const string sql = @"
                SELECT COUNT(1) FROM dbo.UTILISATEUR
                WHERE email = @email AND id <> @excluId";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@email",   SqlDbType.NVarChar, 256).Value = email;
                cmd.Parameters.Add("@excluId", SqlDbType.Int).Value           = excluId;
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        /// <summary>Vérifie qu'aucun autre utilisateur n'utilise déjà ce matricule.</summary>
        public bool MatriculeExiste(string matricule, int excluId = 0)
        {
            const string sql = @"
                SELECT COUNT(1) FROM dbo.UTILISATEUR
                WHERE matricule = @matricule AND id <> @excluId";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@matricule", SqlDbType.NVarChar, 30).Value = matricule;
                cmd.Parameters.Add("@excluId",   SqlDbType.Int).Value          = excluId;
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        

        /// <summary>
        /// Insère un nouvel utilisateur et retourne l'identifiant généré.
        /// </summary>
        public int Inserer(Utilisateur u)
        {
            const string sql = @"
                INSERT INTO dbo.UTILISATEUR
                    (nom, email, matricule, motDePasseHash, role, actif, dateCreation)
                VALUES
                    (@nom, @email, @matricule, @hash, @role, @actif, @dateCreation);
                SELECT SCOPE_IDENTITY();";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@nom",          SqlDbType.NVarChar, 100).Value  = u.Nom;
                cmd.Parameters.Add("@email",        SqlDbType.NVarChar, 256).Value  = u.Email;
                cmd.Parameters.Add("@matricule",    SqlDbType.NVarChar, 30).Value   = u.Matricule;
                cmd.Parameters.Add("@hash",         SqlDbType.NVarChar, 256).Value  = u.MotDePasseHash;
                cmd.Parameters.Add("@role",         SqlDbType.NVarChar, 20).Value   = u.Role.ToString();
                cmd.Parameters.Add("@actif",        SqlDbType.Bit).Value            = u.Actif;
                cmd.Parameters.Add("@dateCreation", SqlDbType.DateTime2).Value      = u.DateCreation;

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // NEW MODIFICATION : Suppression compensatoire si l'envoi d'e-mail échoue lors de la création
        /// <summary>
        /// Supprime un utilisateur par son identifiant (suppression compensatoire en cas d'échec).
        /// </summary>
        public bool Supprimer(int id)
        {
            const string sql = @"
                DELETE FROM dbo.UTILISATEUR
                WHERE  id = @id;";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ----------------------------------------------------------------
        //  Mapping
        // ----------------------------------------------------------------

        private static Utilisateur Mapper(IDataRecord dr)
        {
            return new Utilisateur
            {
                Id             = dr.GetInt32(0),
                Nom            = dr.GetString(1),
                Email          = dr.GetString(2),
                Matricule      = dr.GetString(3),
                MotDePasseHash = dr.GetString(4),
                Role           = (Role)Enum.Parse(typeof(Role), dr.GetString(5)),
                Actif          = dr.GetBoolean(6),
                DateCreation   = dr.GetDateTime(7)
            };
        }
    }
}
