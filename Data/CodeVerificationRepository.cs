using System;
using System.Data;
using System.Data.SqlClient;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Data
{
    /// <summary>
    /// Accès aux données de la table CODE_VERIFICATION
    /// </summary>
    public class CodeVerificationRepository
    {
        
        /// <summary>
        /// Retourne le dernier code non utilisé d'un utilisateur.
        /// L'expiration et le nombre d'essais sont vérifiés par le service métier.
        /// </summary>
        public CodeVerification ChercherActif(int utilisateurId)
        {
            const string sql = @"
                SELECT TOP 1
                    id, utilisateurId, codeHash, dateExpiration, essais, utilise
                FROM  dbo.CODE_VERIFICATION
                WHERE utilisateurId = @uid
                  AND utilise       = 0
                ORDER BY id DESC";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = utilisateurId;
                using (var dr = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (dr.Read())
                        return Mapper(dr);
                }
            }
            return null;
        }

        /// <summary>Charge un code par sa clé primaire.</summary>
        public CodeVerification ChercherParId(int id)
        {
            const string sql = @"
                SELECT id, utilisateurId, codeHash, dateExpiration, essais, utilise
                FROM   dbo.CODE_VERIFICATION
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


        /// <summary>Insère un nouveau code de vérification et retourne son id.</summary>
        public int Inserer(CodeVerification cv)
        {
            const string sql = @"
                INSERT INTO dbo.CODE_VERIFICATION
                    (utilisateurId, codeHash, dateExpiration, essais, utilise)
                VALUES
                    (@uid, @hash, @expiration, @essais, @utilise);
                SELECT SCOPE_IDENTITY();";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@uid",        SqlDbType.Int).Value           = cv.UtilisateurId;
                cmd.Parameters.Add("@hash",       SqlDbType.NVarChar, 256).Value = cv.CodeHash;
                cmd.Parameters.Add("@expiration", SqlDbType.DateTime2).Value     = cv.DateExpiration;
                cmd.Parameters.Add("@essais",     SqlDbType.Int).Value           = cv.Essais;
                cmd.Parameters.Add("@utilise",    SqlDbType.Bit).Value           = cv.Utilise;

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>Incrémente le compteur d'essais d'un code.</summary>
        public void IncrementerEssais(int codeId)
        {
            const string sql = @"
                UPDATE dbo.CODE_VERIFICATION
                SET    essais = essais + 1
                WHERE  id = @id";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = codeId;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Marque un code comme utilisé (utilise = 1).</summary>
        public void MarquerUtilise(int codeId)
        {
            const string sql = @"
                UPDATE dbo.CODE_VERIFICATION
                SET    utilise = 1
                WHERE  id = @id";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = codeId;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Invalide tous les codes actifs d'un utilisateur (utilise = 1).
        /// Utilisé avant d'envoyer un nouveau code (A-3).
        /// </summary>
        public void InvaliderTousActifs(int utilisateurId)
        {
            const string sql = @"
                UPDATE dbo.CODE_VERIFICATION
                SET    utilise = 1
                WHERE  utilisateurId = @uid
                  AND  utilise       = 0";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = utilisateurId;
                cmd.ExecuteNonQuery();
            }
        }

        // ----------------------------------------------------------------
        //  Mapping
        // ----------------------------------------------------------------

        private static CodeVerification Mapper(IDataRecord dr)
        {
            return new CodeVerification
            {
                Id             = dr.GetInt32(0),
                UtilisateurId  = dr.GetInt32(1),
                CodeHash       = dr.GetString(2),
                DateExpiration = dr.GetDateTime(3),
                Essais         = dr.GetInt32(4),
                Utilise        = dr.GetBoolean(5)
            };
        }
    }
}
