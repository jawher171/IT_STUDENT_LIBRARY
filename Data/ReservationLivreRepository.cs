using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Data
{
    /// <summary>
    /// SPRINT4 (BF-32, BF-33) : accès aux données de RESERVATION_LIVRE.
    /// Comme pour les prêts, les écritures se font dans la transaction de
    /// l'appelant (ServiceReservationLivre, ServicePret, ServiceLivre) : la file
    /// d'attente et le statut des exemplaires changent toujours ensemble.
    /// L'appelant verrouille d'abord la ligne du LIVRE (UPDLOCK + HOLDLOCK) :
    /// toutes les opérations sur la file d'un même livre passent donc l'une
    /// après l'autre. L'index unique filtré UX_RESLIVRE_ACTIF reste le dernier
    /// filet de sécurité contre les doublons actifs.
    /// </summary>
    public class ReservationLivreRepository
    {
        private const string Colonnes = @"
            r.id, r.livreId, r.utilisateurId, r.dateDemande, r.statut, r.positionFile,
            l.titre, u.nom";

        private const string Jointures = @"
            FROM   dbo.RESERVATION_LIVRE r
            JOIN   dbo.LIVRE       l ON l.id = r.livreId
            JOIN   dbo.UTILISATEUR u ON u.id = r.utilisateurId";

        // ----------------------------------------------------------------
        //  Lectures simples (hors transaction)
        // ----------------------------------------------------------------

        /// <summary>
        /// SPRINT4 (BF-33) : toutes les réservations de livres d'un étudiant
        /// (actives et historique). Les actives d'abord, puis les plus récentes.
        /// </summary>
        public List<ReservationLivre> ListerParUtilisateur(int utilisateurId)
        {
            string sql = "SELECT " + Colonnes + Jointures + @"
                WHERE  r.utilisateurId = @utilisateurId
                ORDER BY CASE WHEN r.statut IN (N'EnAttente', N'Attribuée') THEN 0 ELSE 1 END,
                         r.dateDemande DESC, r.id DESC";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@utilisateurId", SqlDbType.Int).Value = utilisateurId;
                return LireListe(cmd);
            }
        }

        /// <summary>
        /// SPRINT4 (BF-32) : la réservation active de cet étudiant pour ce livre
        /// (fiche du livre : bouton "Réserver" grisé). Null s'il n'en a pas.
        /// </summary>
        public ReservationLivre ChercherActive(int livreId, int utilisateurId)
        {
            using (var cx = DatabaseHelper.CreerConnexion())
            {
                return ChercherActive(cx, null, livreId, utilisateurId, false);
            }
        }

        // ----------------------------------------------------------------
        //  Dans la transaction de l'appelant
        // ----------------------------------------------------------------

        /// <summary>
        /// Lecture SANS verrou d'une réservation : sert seulement à savoir quel
        /// livre verrouiller avant de la relire "pour mise à jour".
        /// </summary>
        public ReservationLivre ChercherParId(SqlConnection cx, SqlTransaction tx, int id)
        {
            return ChercherUne(cx, tx, id, false);
        }

        /// <summary>La réservation, verrouillée jusqu'à la fin de la transaction.</summary>
        public ReservationLivre ChercherPourMiseAJour(SqlConnection cx, SqlTransaction tx, int id)
        {
            return ChercherUne(cx, tx, id, true);
        }

        /// <summary>
        /// Réservation active (EnAttente ou Attribuée) de cet étudiant pour ce
        /// livre, verrouillée. Null s'il n'en a pas.
        /// </summary>
        public ReservationLivre ChercherActivePourMiseAJour(SqlConnection cx, SqlTransaction tx,
            int livreId, int utilisateurId)
        {
            return ChercherActive(cx, tx, livreId, utilisateurId, true);
        }

        /// <summary>
        /// File d'attente du livre (réservations EnAttente), verrouillée, dans
        /// l'ordre de passage : positionFile, puis date de demande et id pour
        /// départager d'éventuelles anciennes données.
        /// </summary>
        public List<ReservationLivre> ListerEnAttentePourMiseAJour(SqlConnection cx, SqlTransaction tx, int livreId)
        {
            string sql = @"
                SELECT r.id, r.livreId, r.utilisateurId, r.dateDemande, r.statut, r.positionFile,
                       l.titre, u.nom
                FROM   dbo.RESERVATION_LIVRE r WITH (UPDLOCK, HOLDLOCK)
                JOIN   dbo.LIVRE       l ON l.id = r.livreId
                JOIN   dbo.UTILISATEUR u ON u.id = r.utilisateurId
                WHERE  r.livreId = @livreId AND r.statut = N'EnAttente'
                ORDER BY r.positionFile, r.dateDemande, r.id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@livreId", SqlDbType.Int).Value = livreId;
                return LireListe(cmd);
            }
        }

        /// <summary>Plus grande position de la file du livre (0 si la file est vide).</summary>
        public int PositionMax(SqlConnection cx, SqlTransaction tx, int livreId)
        {
            const string sql = @"
                SELECT ISNULL(MAX(positionFile), 0)
                FROM   dbo.RESERVATION_LIVRE WITH (UPDLOCK, HOLDLOCK)
                WHERE  livreId = @livreId AND statut = N'EnAttente'";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@livreId", SqlDbType.Int).Value = livreId;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>
        /// SPRINT4 (BF-37) : ce livre a-t-il au moins une réservation (active ou
        /// historique) ? Si oui, on refuse de le supprimer.
        /// </summary>
        public bool ExistePourLivre(SqlConnection cx, SqlTransaction tx, int livreId)
        {
            const string sql = @"
                SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.RESERVATION_LIVRE WHERE livreId = @livreId)
                       THEN 1 ELSE 0 END";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@livreId", SqlDbType.Int).Value = livreId;
                return (int)cmd.ExecuteScalar() == 1;
            }
        }

        /// <summary>
        /// Crée la réservation et renvoie son id. dateDemande est remplie par la
        /// base (DEFAULT SYSDATETIME()).
        /// </summary>
        public int Inserer(SqlConnection cx, SqlTransaction tx, ReservationLivre r)
        {
            const string sql = @"
                INSERT INTO dbo.RESERVATION_LIVRE (livreId, utilisateurId, statut, positionFile)
                VALUES (@livreId, @utilisateurId, @statut, @position);
                SELECT SCOPE_IDENTITY();";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@livreId",       SqlDbType.Int).Value          = r.LivreId;
                cmd.Parameters.Add("@utilisateurId", SqlDbType.Int).Value          = r.UtilisateurId;
                cmd.Parameters.Add("@statut",        SqlDbType.NVarChar, 20).Value = r.Statut;
                cmd.Parameters.Add("@position",      SqlDbType.Int).Value          = r.PositionFile;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>Change le statut et la position d'une réservation.</summary>
        public void ChangerStatut(SqlConnection cx, SqlTransaction tx, int id, string statut, int positionFile)
        {
            const string sql = @"
                UPDATE dbo.RESERVATION_LIVRE
                SET    statut = @statut, positionFile = @position
                WHERE  id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@statut",   SqlDbType.NVarChar, 20).Value = statut;
                cmd.Parameters.Add("@position", SqlDbType.Int).Value          = positionFile;
                cmd.Parameters.Add("@id",       SqlDbType.Int).Value          = id;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// SPRINT4 (BF-32, BF-33) : renumérote la file du livre 1, 2, 3...
        /// dans l'ordre actuel. Après le départ d'une demande (servie ou
        /// annulée), chaque demande suivante gagne donc une place (-1).
        /// Une seule requête : pas de lecture puis écriture en C#.
        /// (Le CTE ne s'appelle pas "file" : FILE est un mot réservé T-SQL.)
        /// </summary>
        public void RenumeroterFile(SqlConnection cx, SqlTransaction tx, int livreId)
        {
            const string sql = @"
                WITH fileAttente AS (
                    SELECT positionFile,
                           ROW_NUMBER() OVER (ORDER BY positionFile, dateDemande, id) AS rang
                    FROM   dbo.RESERVATION_LIVRE
                    WHERE  livreId = @livreId AND statut = N'EnAttente')
                UPDATE fileAttente SET positionFile = rang WHERE positionFile <> rang";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@livreId", SqlDbType.Int).Value = livreId;
                cmd.ExecuteNonQuery();
            }
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private static ReservationLivre ChercherUne(SqlConnection cx, SqlTransaction tx, int id, bool verrouiller)
        {
            string sql = @"
                SELECT r.id, r.livreId, r.utilisateurId, r.dateDemande, r.statut, r.positionFile,
                       l.titre, u.nom
                FROM   dbo.RESERVATION_LIVRE r" + (verrouiller ? " WITH (UPDLOCK, HOLDLOCK)" : "") + @"
                JOIN   dbo.LIVRE       l ON l.id = r.livreId
                JOIN   dbo.UTILISATEUR u ON u.id = r.utilisateurId
                WHERE  r.id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                List<ReservationLivre> res = LireListe(cmd);
                return res.Count > 0 ? res[0] : null;
            }
        }

        private static ReservationLivre ChercherActive(SqlConnection cx, SqlTransaction tx,
            int livreId, int utilisateurId, bool verrouiller)
        {
            string sql = @"
                SELECT r.id, r.livreId, r.utilisateurId, r.dateDemande, r.statut, r.positionFile,
                       l.titre, u.nom
                FROM   dbo.RESERVATION_LIVRE r" + (verrouiller ? " WITH (UPDLOCK, HOLDLOCK)" : "") + @"
                JOIN   dbo.LIVRE       l ON l.id = r.livreId
                JOIN   dbo.UTILISATEUR u ON u.id = r.utilisateurId
                WHERE  r.livreId = @livreId AND r.utilisateurId = @utilisateurId
                  AND  r.statut IN (N'EnAttente', N'Attribuée')";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@livreId",       SqlDbType.Int).Value = livreId;
                cmd.Parameters.Add("@utilisateurId", SqlDbType.Int).Value = utilisateurId;
                List<ReservationLivre> res = LireListe(cmd);
                return res.Count > 0 ? res[0] : null;
            }
        }

        private static List<ReservationLivre> LireListe(SqlCommand cmd)
        {
            var liste = new List<ReservationLivre>();
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    liste.Add(new ReservationLivre
                    {
                        Id             = dr.GetInt32(0),
                        LivreId        = dr.GetInt32(1),
                        UtilisateurId  = dr.GetInt32(2),
                        DateDemande    = dr.GetDateTime(3),
                        Statut         = dr.GetString(4),
                        PositionFile   = dr.GetInt32(5),
                        TitreLivre     = dr.GetString(6),
                        NomUtilisateur = dr.GetString(7)
                    });
                }
            }
            return liste;
        }
    }
}
