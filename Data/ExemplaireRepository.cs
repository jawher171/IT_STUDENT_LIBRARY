using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Data
{
    /// <summary>
    /// SPRINT3 (BF-37, BF-31, BF-34) : accès aux données de la table EXEMPLAIRE.
    /// Les méthodes "pour mise à jour" posent UPDLOCK + HOLDLOCK : tant que la
    /// transaction n'est pas terminée, personne d'autre ne peut prêter, rendre
    /// ou supprimer le même exemplaire. C'est ce qui sérialise deux
    /// bibliothécaires qui scannent le même code en même temps.
    /// </summary>
    public class ExemplaireRepository
    {
        private const string Colonnes = "id, livreId, code, statut";

        // ----------------------------------------------------------------
        //  Lectures simples
        // ----------------------------------------------------------------

        /// <summary>SPRINT3 (BF-37, BF-31) : exemplaires d'un livre, triés par code.</summary>
        public List<Exemplaire> ListerParLivre(int livreId)
        {
            string sql = "SELECT " + Colonnes + " FROM dbo.EXEMPLAIRE WHERE livreId = @livreId ORDER BY code";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@livreId", SqlDbType.Int).Value = livreId;
                return LireListe(cmd);
            }
        }

        // ----------------------------------------------------------------
        //  Dans la transaction de l'appelant
        // ----------------------------------------------------------------

        /// <summary>Exemplaires d'un livre, verrouillés jusqu'à la fin de la transaction.</summary>
        public List<Exemplaire> ListerParLivrePourMiseAJour(SqlConnection cx, SqlTransaction tx, int livreId)
        {
            string sql = "SELECT " + Colonnes +
                         " FROM dbo.EXEMPLAIRE WITH (UPDLOCK, HOLDLOCK) WHERE livreId = @livreId";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@livreId", SqlDbType.Int).Value = livreId;
                return LireListe(cmd);
            }
        }

        /// <summary>
        /// SPRINT3 (BF-34) : charge et verrouille l'exemplaire qui porte ce code.
        /// Null si le code est inconnu.
        /// </summary>
        public Exemplaire VerrouillerParCode(SqlConnection cx, SqlTransaction tx, string code)
        {
            string sql = "SELECT " + Colonnes +
                         " FROM dbo.EXEMPLAIRE WITH (UPDLOCK, HOLDLOCK) WHERE code = @code";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@code", SqlDbType.NVarChar, 30).Value = code;
                List<Exemplaire> res = LireListe(cmd);
                return res.Count > 0 ? res[0] : null;
            }
        }

        /// <summary>
        /// SPRINT4 (BF-32) : livre de l'exemplaire qui porte ce code, lu SANS
        /// verrou. Sert seulement à verrouiller le LIVRE en premier (même ordre
        /// de verrous partout : livre, puis exemplaires / réservations, ce qui
        /// évite les interblocages). livreId ne change jamais pour un exemplaire.
        /// Null si le code est inconnu.
        /// </summary>
        public int? ChercherLivreIdParCode(SqlConnection cx, SqlTransaction tx, string code)
        {
            const string sql = "SELECT livreId FROM dbo.EXEMPLAIRE WHERE code = @code";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@code", SqlDbType.NVarChar, 30).Value = code;
                object res = cmd.ExecuteScalar();
                return res == null || res == DBNull.Value ? (int?)null : Convert.ToInt32(res);
            }
        }

        /// <summary>
        /// Un AUTRE exemplaire porte-t-il déjà ce code ? (L'index unique reste
        /// le dernier filet de sécurité si deux postes créent le même code.)
        /// </summary>
        public bool CodeExiste(SqlConnection cx, SqlTransaction tx, string code)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.EXEMPLAIRE WHERE code = @code";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@code", SqlDbType.NVarChar, 30).Value = code;
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        /// <summary>Ajoute un exemplaire (statut Disponible) et renvoie son id.</summary>
        public int Inserer(SqlConnection cx, SqlTransaction tx, Exemplaire e)
        {
            const string sql = @"
                INSERT INTO dbo.EXEMPLAIRE (livreId, code, statut)
                VALUES (@livreId, @code, @statut);
                SELECT SCOPE_IDENTITY();";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@livreId", SqlDbType.Int).Value          = e.LivreId;
                cmd.Parameters.Add("@code",    SqlDbType.NVarChar, 30).Value = e.Code;
                cmd.Parameters.Add("@statut",  SqlDbType.NVarChar, 20).Value = e.Statut;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>SPRINT3 (BF-34) : passe l'exemplaire à Disponible ou Emprunté (SPRINT4 : ou Réservé).</summary>
        public void ChangerStatut(SqlConnection cx, SqlTransaction tx, int id, string statut)
        {
            const string sql = "UPDATE dbo.EXEMPLAIRE SET statut = @statut WHERE id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@statut", SqlDbType.NVarChar, 20).Value = statut;
                cmd.Parameters.Add("@id",     SqlDbType.Int).Value          = id;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Supprime un exemplaire (contrôles faits par ServiceLivre avant).</summary>
        public void Supprimer(SqlConnection cx, SqlTransaction tx, int id)
        {
            const string sql = "DELETE FROM dbo.EXEMPLAIRE WHERE id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Supprime tous les exemplaires d'un livre (avant de supprimer le livre).</summary>
        public void SupprimerParLivre(SqlConnection cx, SqlTransaction tx, int livreId)
        {
            const string sql = "DELETE FROM dbo.EXEMPLAIRE WHERE livreId = @livreId";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@livreId", SqlDbType.Int).Value = livreId;
                cmd.ExecuteNonQuery();
            }
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private static List<Exemplaire> LireListe(SqlCommand cmd)
        {
            var exemplaires = new List<Exemplaire>();
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    exemplaires.Add(new Exemplaire
                    {
                        Id      = dr.GetInt32(0),
                        LivreId = dr.GetInt32(1),
                        Code    = dr.GetString(2),
                        Statut  = dr.GetString(3)
                    });
                }
            }
            return exemplaires;
        }
    }
}
