using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Data
{
    /// <summary>
    /// SPRINT3 (BF-34, BF-37) : accès aux données de la table PRET.
    /// Un prêt n'est jamais supprimé : le retour remplit dateRetour.
    /// L'index unique filtré UX_PRET_EXEMPLAIRE_ACTIF garantit en base qu'un
    /// exemplaire n'a jamais deux prêts actifs.
    /// </summary>
    public class PretRepository
    {
        // ----------------------------------------------------------------
        //  Lecture : prêts en cours (écran du bibliothécaire)
        // ----------------------------------------------------------------

        /// <summary>
        /// SPRINT3 (BF-34) : prêts non rendus, avec le code de l'exemplaire,
        /// le titre du livre et l'emprunteur. Les plus anciens retours prévus
        /// d'abord (les retards remontent en haut).
        /// </summary>
        public List<Pret> ListerActifs()
        {
            const string sql = @"
                SELECT p.id, p.exemplaireId, p.utilisateurId, p.dateEmprunt, p.dateRetourPrevue,
                       e.code, l.titre, u.matricule, u.nom
                FROM   dbo.PRET p
                JOIN   dbo.EXEMPLAIRE  e ON e.id = p.exemplaireId
                JOIN   dbo.LIVRE       l ON l.id = e.livreId
                JOIN   dbo.UTILISATEUR u ON u.id = p.utilisateurId
                WHERE  p.dateRetour IS NULL
                ORDER BY p.dateRetourPrevue, e.code";

            var prets = new List<Pret>();

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    prets.Add(new Pret
                    {
                        Id                   = dr.GetInt32(0),
                        ExemplaireId         = dr.GetInt32(1),
                        UtilisateurId        = dr.GetInt32(2),
                        DateEmprunt          = dr.GetDateTime(3),
                        DateRetourPrevue     = dr.GetDateTime(4),
                        DateRetour           = null,
                        CodeExemplaire       = dr.GetString(5),
                        TitreLivre           = dr.GetString(6),
                        MatriculeUtilisateur = dr.GetString(7),
                        NomUtilisateur       = dr.GetString(8)
                    });
                }
            }
            return prets;
        }

        // ----------------------------------------------------------------
        //  Dans la transaction de l'appelant
        // ----------------------------------------------------------------

        /// <summary>
        /// SPRINT3 (BF-34) : prêt actif (dateRetour vide) de cet exemplaire,
        /// verrouillé jusqu'à la fin de la transaction. Null s'il n'y en a pas.
        /// </summary>
        public Pret ChercherActifPourMiseAJour(SqlConnection cx, SqlTransaction tx, int exemplaireId)
        {
            const string sql = @"
                SELECT id, exemplaireId, utilisateurId, dateEmprunt, dateRetourPrevue
                FROM   dbo.PRET WITH (UPDLOCK, HOLDLOCK)
                WHERE  exemplaireId = @exemplaireId AND dateRetour IS NULL";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@exemplaireId", SqlDbType.Int).Value = exemplaireId;
                using (var dr = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!dr.Read())
                        return null;

                    return new Pret
                    {
                        Id               = dr.GetInt32(0),
                        ExemplaireId     = dr.GetInt32(1),
                        UtilisateurId    = dr.GetInt32(2),
                        DateEmprunt      = dr.GetDateTime(3),
                        DateRetourPrevue = dr.GetDateTime(4)
                    };
                }
            }
        }

        /// <summary>SPRINT3 (BF-34) : enregistre un nouveau prêt et renvoie son id.</summary>
        public int Inserer(SqlConnection cx, SqlTransaction tx, Pret pret)
        {
            const string sql = @"
                INSERT INTO dbo.PRET (exemplaireId, utilisateurId, dateEmprunt, dateRetourPrevue, dateRetour)
                VALUES (@exemplaireId, @utilisateurId, @dateEmprunt, @dateRetourPrevue, NULL);
                SELECT SCOPE_IDENTITY();";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@exemplaireId",     SqlDbType.Int).Value  = pret.ExemplaireId;
                cmd.Parameters.Add("@utilisateurId",    SqlDbType.Int).Value  = pret.UtilisateurId;
                cmd.Parameters.Add("@dateEmprunt",      SqlDbType.Date).Value = pret.DateEmprunt.Date;
                cmd.Parameters.Add("@dateRetourPrevue", SqlDbType.Date).Value = pret.DateRetourPrevue.Date;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>SPRINT3 (BF-34) : clôture le prêt. La ligne est conservée (historique).</summary>
        public void EnregistrerRetour(SqlConnection cx, SqlTransaction tx, int pretId, DateTime dateRetour)
        {
            const string sql = @"
                UPDATE dbo.PRET
                SET    dateRetour = @dateRetour
                WHERE  id = @id AND dateRetour IS NULL";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@dateRetour", SqlDbType.Date).Value = dateRetour.Date;
                cmd.Parameters.Add("@id",         SqlDbType.Int).Value  = pretId;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// SPRINT3 (BF-37) : un des exemplaires de ce livre a-t-il déjà été prêté
        /// (prêt actif ou rendu) ? Si oui, on refuse la suppression du livre pour
        /// garder l'historique.
        /// </summary>
        public bool ExisteHistoriquePourLivre(SqlConnection cx, SqlTransaction tx, int livreId)
        {
            const string sql = @"
                SELECT CASE WHEN EXISTS (
                           SELECT 1
                           FROM   dbo.PRET p
                           JOIN   dbo.EXEMPLAIRE e ON e.id = p.exemplaireId
                           WHERE  e.livreId = @livreId)
                       THEN 1 ELSE 0 END";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@livreId", SqlDbType.Int).Value = livreId;
                return (int)cmd.ExecuteScalar() == 1;
            }
        }

        /// <summary>SPRINT3 (BF-37) : cet exemplaire a-t-il déjà été prêté ?</summary>
        public bool ExisteHistoriquePourExemplaire(SqlConnection cx, SqlTransaction tx, int exemplaireId)
        {
            const string sql = @"
                SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.PRET WHERE exemplaireId = @exemplaireId)
                       THEN 1 ELSE 0 END";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@exemplaireId", SqlDbType.Int).Value = exemplaireId;
                return (int)cmd.ExecuteScalar() == 1;
            }
        }
    }
}
