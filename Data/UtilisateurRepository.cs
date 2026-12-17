using System;
using System.Collections.Generic;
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
                SELECT id, nom, email, matricule, motDePasseHash, role, actif, dateCreation,
                       nombreEchecs, dateFinBlocage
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

        /// <summary>
        /// SPRINT3 (BF-34) : recherche un utilisateur par son matricule seulement
        /// (saisi au comptoir de prêt). Null s'il n'existe pas.
        /// </summary>
        public Utilisateur ChercherParMatricule(string matricule)
        {
            const string sql = @"
                SELECT id, nom, email, matricule, motDePasseHash, role, actif, dateCreation,
                       nombreEchecs, dateFinBlocage
                FROM   dbo.UTILISATEUR
                WHERE  matricule = @matricule";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@matricule", SqlDbType.NVarChar, 30).Value = matricule;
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
                SELECT id, nom, email, matricule, motDePasseHash, role, actif, dateCreation,
                       nombreEchecs, dateFinBlocage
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
        //  SPRINT2 (BF-09) : blocage après 5 échecs
        // ----------------------------------------------------------------

        /// <summary>
        /// SPRINT2 (BF-09) : enregistre un mot de passe raté pour cet utilisateur.
        /// Tout se fait dans UN SEUL UPDATE pour que deux tentatives simultanées
        /// ne puissent pas se marcher dessus (pas de lecture puis écriture en C#).
        /// Dans un UPDATE, SQL Server lit toujours les anciennes valeurs dans
        /// le SET, donc les CASE ci-dessous voient l'état avant la modification :
        ///   - l'ancien blocage est expiré      : on repart d'un nouveau cycle (1 échec) ;
        ///   - on atteint le seuil (5e échec)   : blocage de 15 min, compteur remis à 0 ;
        ///   - sinon                            : on ajoute simplement 1.
        /// Retourne vrai si cet échec vient de déclencher le blocage.
        /// </summary>
        public bool EnregistrerEchec(int utilisateurId, int seuil, int dureeBlocageMinutes)
        {
            const string sql = @"
                UPDATE dbo.UTILISATEUR
                SET nombreEchecs = CASE
                        WHEN dateFinBlocage IS NOT NULL AND dateFinBlocage <= SYSUTCDATETIME() THEN 1
                        WHEN nombreEchecs + 1 >= @seuil THEN 0
                        ELSE nombreEchecs + 1
                    END,
                    dateFinBlocage = CASE
                        WHEN dateFinBlocage IS NOT NULL AND dateFinBlocage <= SYSUTCDATETIME() THEN NULL
                        WHEN nombreEchecs + 1 >= @seuil THEN DATEADD(MINUTE, @duree, SYSUTCDATETIME())
                        ELSE dateFinBlocage
                    END
                OUTPUT inserted.dateFinBlocage
                WHERE id = @id
                  AND (dateFinBlocage IS NULL OR dateFinBlocage <= SYSUTCDATETIME());";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@id",    SqlDbType.Int).Value = utilisateurId;
                cmd.Parameters.Add("@seuil", SqlDbType.Int).Value = seuil;
                cmd.Parameters.Add("@duree", SqlDbType.Int).Value = dureeBlocageMinutes;

                // OUTPUT renvoie la nouvelle date de fin de blocage :
                // si elle est renseignée, c'est que ce 5e échec vient de bloquer le compte.
                object resultat = cmd.ExecuteScalar();
                return resultat != null && resultat != DBNull.Value;
            }
        }

        /// <summary>
        /// SPRINT2 (BF-09) : remet le compteur à zéro et lève le blocage.
        /// Appelé juste après un mot de passe correct, avant l'étape du code email.
        /// </summary>
        public void ReinitialiserEchecs(int utilisateurId)
        {
            const string sql = @"
                UPDATE dbo.UTILISATEUR
                SET    nombreEchecs   = 0,
                       dateFinBlocage = NULL
                WHERE  id = @id";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = utilisateurId;
                cmd.ExecuteNonQuery();
            }
        }

        // ----------------------------------------------------------------
        //  SPRINT4 (BF-60) : gestion des utilisateurs par l'administrateur
        // ----------------------------------------------------------------

        /// <summary>
        /// SPRINT4 (BF-60) : liste des utilisateurs pour l'écran d'administration,
        /// filtrée par un texte (nom, email ou matricule, "contient") et/ou un rôle.
        /// Le hash du mot de passe n'est PAS lu : l'écran n'en a aucun besoin.
        /// motif : déjà échappé pour LIKE (ReglesLivre.MotifContient), ou null.
        /// </summary>
        public List<Utilisateur> Lister(string motif, Role? role)
        {
            const string sql = @"
                SELECT id, nom, email, matricule, role, actif, dateCreation,
                       nombreEchecs, dateFinBlocage
                FROM   dbo.UTILISATEUR
                WHERE  (@motif IS NULL
                        OR nom       LIKE @motif ESCAPE N'\'
                        OR email     LIKE @motif ESCAPE N'\'
                        OR matricule LIKE @motif ESCAPE N'\')
                  AND  (@role IS NULL OR role = @role)
                ORDER BY nom, matricule";

            var liste = new List<Utilisateur>();
            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@motif", SqlDbType.NVarChar, 512).Value =
                    (object)motif ?? DBNull.Value;
                cmd.Parameters.Add("@role", SqlDbType.NVarChar, 20).Value =
                    role.HasValue ? (object)role.Value.ToString() : DBNull.Value;

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new Utilisateur
                        {
                            Id             = dr.GetInt32(0),
                            Nom            = dr.GetString(1),
                            Email          = dr.GetString(2),
                            Matricule      = dr.GetString(3),
                            MotDePasseHash = null,
                            Role           = (Role)Enum.Parse(typeof(Role), dr.GetString(4)),
                            Actif          = dr.GetBoolean(5),
                            DateCreation   = dr.GetDateTime(6),
                            NombreEchecs   = dr.GetInt32(7),
                            DateFinBlocage = dr.IsDBNull(8) ? (DateTime?)null : dr.GetDateTime(8)
                        });
                    }
                }
            }
            return liste;
        }

        /// <summary>
        /// SPRINT4 (BF-60) : nombre d'administrateurs actifs, en verrouillant ces
        /// lignes jusqu'à la fin de la transaction. Deux administrateurs qui se
        /// rétrogradent l'un l'autre au même instant passent donc l'un après
        /// l'autre : il reste toujours au moins un administrateur actif.
        /// À appeler AVANT de verrouiller l'utilisateur visé (même ordre partout).
        /// </summary>
        public int CompterAdministrateursActifs(SqlConnection cx, SqlTransaction tx)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM   dbo.UTILISATEUR WITH (UPDLOCK, HOLDLOCK)
                WHERE  role = N'Administrateur' AND actif = 1";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                return (int)cmd.ExecuteScalar();
            }
        }

        /// <summary>SPRINT4 (BF-60) : l'utilisateur, verrouillé jusqu'à la fin de la transaction.</summary>
        public Utilisateur ChercherPourMiseAJour(SqlConnection cx, SqlTransaction tx, int id)
        {
            const string sql = @"
                SELECT id, nom, email, matricule, motDePasseHash, role, actif, dateCreation,
                       nombreEchecs, dateFinBlocage
                FROM   dbo.UTILISATEUR WITH (UPDLOCK, HOLDLOCK)
                WHERE  id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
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

        /// <summary>SPRINT4 (BF-60) : nouveau rôle (pris en compte à la prochaine connexion).</summary>
        public void ChangerRole(SqlConnection cx, SqlTransaction tx, int id, Role role)
        {
            const string sql = "UPDATE dbo.UTILISATEUR SET role = @role WHERE id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@role", SqlDbType.NVarChar, 20).Value = role.ToString();
                cmd.Parameters.Add("@id",   SqlDbType.Int).Value          = id;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>SPRINT4 (BF-60) : active ou désactive le compte (jamais de suppression).</summary>
        public void ChangerActif(SqlConnection cx, SqlTransaction tx, int id, bool actif)
        {
            const string sql = "UPDATE dbo.UTILISATEUR SET actif = @actif WHERE id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@actif", SqlDbType.Bit).Value = actif;
                cmd.Parameters.Add("@id",    SqlDbType.Int).Value = id;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// SPRINT4 (BF-60) : débloquer = nombreEchecs à 0 et dateFinBlocage à NULL
        /// (même effet que ReinitialiserEchecs, mais dans la transaction de l'appelant).
        /// </summary>
        public void Debloquer(SqlConnection cx, SqlTransaction tx, int id)
        {
            const string sql = @"
                UPDATE dbo.UTILISATEUR
                SET    nombreEchecs   = 0,
                       dateFinBlocage = NULL
                WHERE  id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.ExecuteNonQuery();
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
                DateCreation   = dr.GetDateTime(7),
                // SPRINT2 (BF-09) : colonnes ajoutées par 02_Sprint2.sql
                NombreEchecs   = dr.GetInt32(8),
                DateFinBlocage = dr.IsDBNull(9) ? (DateTime?)null : dr.GetDateTime(9)
            };
        }
    }
}
