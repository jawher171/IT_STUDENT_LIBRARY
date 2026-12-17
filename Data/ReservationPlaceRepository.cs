using System;
using System.Collections.Generic;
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
        /// SPRINT3 (BF-23) : excluId permet d'ignorer la réservation que l'on est
        /// en train de modifier (son ancien créneau ne doit pas entrer en conflit
        /// avec le nouveau). 0 = aucune exclusion (cas de la création, Sprint 2).
        /// </summary>
        public bool ExisteChevauchement(SqlConnection cx, SqlTransaction tx,
            int placeId, DateTime date, TimeSpan heureDebut, TimeSpan heureFin, int excluId = 0)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM   dbo.RESERVATION_PLACE WITH (UPDLOCK, HOLDLOCK)
                WHERE  placeId    = @placeId
                  AND  [date]     = @date
                  AND  statut     = N'Active'
                  AND  heureDebut < @fin
                  AND  heureFin   > @debut
                  AND  id        <> @excluId";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@placeId", SqlDbType.Int).Value  = placeId;
                cmd.Parameters.Add("@date",    SqlDbType.Date).Value = date.Date;
                cmd.Parameters.Add("@debut",   SqlDbType.Time).Value = heureDebut;
                cmd.Parameters.Add("@fin",     SqlDbType.Time).Value = heureFin;
                cmd.Parameters.Add("@excluId", SqlDbType.Int).Value  = excluId;
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        // ----------------------------------------------------------------
        //  SPRINT3 (BF-23) : modifier / annuler une réservation
        // ----------------------------------------------------------------

        /// <summary>
        /// SPRINT3 (BF-23) : charge une réservation et la verrouille jusqu'à la fin
        /// de la transaction (deux clics "Annuler" simultanés ne se marchent pas
        /// dessus). Null si elle n'existe pas.
        /// </summary>
        public ReservationPlace ChargerPourMiseAJour(SqlConnection cx, SqlTransaction tx, int id)
        {
            const string sql = @"
                SELECT id, utilisateurId, placeId, [date], heureDebut, heureFin, statut
                FROM   dbo.RESERVATION_PLACE WITH (UPDLOCK, HOLDLOCK)
                WHERE  id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                using (var dr = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!dr.Read())
                        return null;

                    return new ReservationPlace
                    {
                        Id            = dr.GetInt32(0),
                        UtilisateurId = dr.GetInt32(1),
                        PlaceId       = dr.GetInt32(2),
                        Date          = dr.GetDateTime(3),
                        HeureDebut    = dr.GetTimeSpan(4),
                        HeureFin      = dr.GetTimeSpan(5),
                        Statut        = dr.GetString(6)
                    };
                }
            }
        }

        /// <summary>SPRINT3 (BF-23) : nouveau créneau pour la même place.</summary>
        public void ModifierCreneau(SqlConnection cx, SqlTransaction tx, ReservationPlace r)
        {
            const string sql = @"
                UPDATE dbo.RESERVATION_PLACE
                SET    [date] = @date, heureDebut = @debut, heureFin = @fin
                WHERE  id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@date",  SqlDbType.Date).Value = r.Date.Date;
                cmd.Parameters.Add("@debut", SqlDbType.Time).Value = r.HeureDebut;
                cmd.Parameters.Add("@fin",   SqlDbType.Time).Value = r.HeureFin;
                cmd.Parameters.Add("@id",    SqlDbType.Int).Value  = r.Id;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>SPRINT3 (BF-23) : change le statut (annulation : jamais de DELETE).</summary>
        public void ChangerStatut(SqlConnection cx, SqlTransaction tx, int id, string statut)
        {
            const string sql = "UPDATE dbo.RESERVATION_PLACE SET statut = @statut WHERE id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@statut", SqlDbType.NVarChar, 20).Value = statut;
                cmd.Parameters.Add("@id",     SqlDbType.Int).Value          = id;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// SPRINT3 (BF-23) : toutes les réservations d'un utilisateur, avec la salle
        /// et le numéro de place pour l'affichage.
        /// Exception à la règle de cette classe : simple lecture, elle ouvre donc
        /// sa propre connexion.
        /// </summary>
        public List<ReservationPlace> ListerParUtilisateur(int utilisateurId)
        {
            const string sql = @"
                SELECT r.id, r.utilisateurId, r.placeId, r.[date], r.heureDebut, r.heureFin, r.statut,
                       s.nom, p.numero
                FROM   dbo.RESERVATION_PLACE r
                JOIN   dbo.PLACE p ON p.id = r.placeId
                JOIN   dbo.SALLE s ON s.id = p.salleId
                WHERE  r.utilisateurId = @uid
                ORDER BY r.[date] DESC, r.heureDebut DESC";

            var reservations = new List<ReservationPlace>();

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@uid", SqlDbType.Int).Value = utilisateurId;
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        reservations.Add(new ReservationPlace
                        {
                            Id            = dr.GetInt32(0),
                            UtilisateurId = dr.GetInt32(1),
                            PlaceId       = dr.GetInt32(2),
                            Date          = dr.GetDateTime(3),
                            HeureDebut    = dr.GetTimeSpan(4),
                            HeureFin      = dr.GetTimeSpan(5),
                            Statut        = dr.GetString(6),
                            NomSalle      = dr.GetString(7),
                            NumeroPlace   = dr.GetString(8)
                        });
                    }
                }
            }
            return reservations;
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
