using System;
using System.Data;
using System.Data.SqlClient;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Data
{
    /// <summary>
    /// SPRINT2 (BF-21, BF-22) : accès aux données de RESERVATION_PLACE.
    /// Particularité : ces méthodes ne créent PAS leur propre connexion.
    /// Elles reçoivent la connexion et la transaction de l'appelant, parce que
    /// le contrôle de chevauchement et l'INSERT doivent se faire dans la même
    /// transaction (voir ServiceReservationPlace). Sinon deux étudiants
    /// pourraient passer le contrôle en même temps et réserver tous les deux.
    /// </summary>
    public class ReservationPlaceRepository
    {
        /// <summary>
        /// SPRINT2 (BF-28/BF-21) : verrouille la ligne de la place pour la durée de
        /// la transaction et dit si elle est réservable (place + salle actives).
        /// UPDLOCK + HOLDLOCK : le 2e étudiant qui réserve la MÊME place attend
        /// ici que le 1er ait terminé, puis il verra sa réservation. Les autres
        /// places ne sont pas bloquées.
        /// Renvoie null si la place n'existe pas.
        /// </summary>
        public bool? VerrouillerPlaceReservable(SqlConnection cx, SqlTransaction tx, int placeId)
        {
            const string sql = @"
                SELECT CASE WHEN p.active = 1 AND s.active = 1 THEN 1 ELSE 0 END
                FROM   dbo.PLACE p WITH (UPDLOCK, HOLDLOCK)
                JOIN   dbo.SALLE s ON s.id = p.salleId
                WHERE  p.id = @placeId";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@placeId", SqlDbType.Int).Value = placeId;
                object res = cmd.ExecuteScalar();
                if (res == null || res == DBNull.Value)
                    return null;
                return Convert.ToInt32(res) == 1;
            }
        }

        /// <summary>
        /// SPRINT2 (BF-22) : y a-t-il déjà une réservation ACTIVE sur cette place
        /// qui chevauche le créneau ? Même règle que pour la consultation.
        /// Les verrous de plage (HOLDLOCK) empêchent qu'une autre transaction
        /// glisse une réservation entre ce contrôle et notre INSERT.
        /// </summary>
        public bool ExisteChevauchement(SqlConnection cx, SqlTransaction tx,
            int placeId, DateTime date, TimeSpan heureDebut, TimeSpan heureFin)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM   dbo.RESERVATION_PLACE WITH (UPDLOCK, HOLDLOCK)
                WHERE  placeId    = @placeId
                  AND  [date]     = @date
                  AND  statut     = N'Active'
                  AND  heureDebut < @fin
                  AND  heureFin   > @debut";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@placeId", SqlDbType.Int).Value  = placeId;
                cmd.Parameters.Add("@date",    SqlDbType.Date).Value = date.Date;
                cmd.Parameters.Add("@debut",   SqlDbType.Time).Value = heureDebut;
                cmd.Parameters.Add("@fin",     SqlDbType.Time).Value = heureFin;
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        /// <summary>SPRINT2 (BF-21) : enregistre la réservation et renvoie son id.</summary>
        public int Inserer(SqlConnection cx, SqlTransaction tx, ReservationPlace r)
        {
            const string sql = @"
                INSERT INTO dbo.RESERVATION_PLACE
                    (utilisateurId, placeId, [date], heureDebut, heureFin, statut)
                VALUES
                    (@uid, @placeId, @date, @debut, @fin, @statut);
                SELECT SCOPE_IDENTITY();";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@uid",     SqlDbType.Int).Value           = r.UtilisateurId;
                cmd.Parameters.Add("@placeId", SqlDbType.Int).Value           = r.PlaceId;
                cmd.Parameters.Add("@date",    SqlDbType.Date).Value          = r.Date.Date;
                cmd.Parameters.Add("@debut",   SqlDbType.Time).Value          = r.HeureDebut;
                cmd.Parameters.Add("@fin",     SqlDbType.Time).Value          = r.HeureFin;
                cmd.Parameters.Add("@statut",  SqlDbType.NVarChar, 20).Value  = r.Statut;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
