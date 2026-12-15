using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Data
{
    /// <summary>
    /// SPRINT2 (BF-28, BF-20) : accès aux données de la table PLACE.
    /// Comme pour les salles, pas de DELETE : on désactive.
    /// On y trouve aussi la requête de disponibilité, puisqu'elle part des places.
    /// </summary>
    public class PlaceRepository
    {
        // Colonnes communes à toutes les lectures, avec les infos de la salle.
        private const string SelectPlaces = @"
                SELECT p.id, p.numero, p.salleId, p.active, s.nom, s.active
                FROM   dbo.PLACE p
                JOIN   dbo.SALLE s ON s.id = p.salleId";

        /// <summary>
        /// Liste des places pour l'écran d'administration.
        /// salleId null = toutes les salles.
        /// </summary>
        public List<Place> Lister(int? salleId, bool inclureInactives)
        {
            string sql = SelectPlaces + @"
                WHERE  (@salleId IS NULL OR p.salleId = @salleId)
                  AND  (@toutes = 1 OR p.active = 1)
                ORDER BY s.nom, p.numero";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@salleId", SqlDbType.Int).Value =
                    salleId.HasValue ? (object)salleId.Value : DBNull.Value;
                cmd.Parameters.Add("@toutes", SqlDbType.Bit).Value = inclureInactives;
                return LireListe(cmd);
            }
        }

        /// <summary>
        /// Places que l'on peut réserver : place active dans une salle active.
        /// Sert à remplir la liste de FrmReservation quand on l'ouvre sans place choisie.
        /// </summary>
        public List<Place> ListerReservables()
        {
            string sql = SelectPlaces + @"
                WHERE  p.active = 1 AND s.active = 1
                ORDER BY s.nom, p.numero";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                return LireListe(cmd);
            }
        }

        /// <summary>Charge une place (avec sa salle) par son id.</summary>
        public Place ChercherParId(int id)
        {
            string sql = SelectPlaces + @"
                WHERE  p.id = @id";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                List<Place> res = LireListe(cmd);
                return res.Count > 0 ? res[0] : null;
            }
        }

        /// <summary>
        /// Vérifie qu'aucune AUTRE place de la même salle ne porte déjà ce numéro.
        /// (excluId sert pendant une modification, pour ne pas se comparer à soi-même.)
        /// La contrainte UNIQUE en base reste le dernier filet de sécurité.
        /// </summary>
        public bool NumeroExiste(int salleId, string numero, int excluId = 0)
        {
            const string sql = @"
                SELECT COUNT(1) FROM dbo.PLACE
                WHERE  salleId = @salleId AND numero = @numero AND id <> @excluId";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@salleId", SqlDbType.Int).Value          = salleId;
                cmd.Parameters.Add("@numero",  SqlDbType.NVarChar, 20).Value = numero;
                cmd.Parameters.Add("@excluId", SqlDbType.Int).Value          = excluId;
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        /// <summary>Ajoute une place et renvoie son id.</summary>
        public int Inserer(Place place)
        {
            const string sql = @"
                INSERT INTO dbo.PLACE (numero, salleId, active)
                VALUES (@numero, @salleId, @active);
                SELECT SCOPE_IDENTITY();";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@numero",  SqlDbType.NVarChar, 20).Value = place.Numero;
                cmd.Parameters.Add("@salleId", SqlDbType.Int).Value          = place.SalleId;
                cmd.Parameters.Add("@active",  SqlDbType.Bit).Value          = place.Active;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>Change le numéro et/ou la salle d'une place.</summary>
        public void Modifier(Place place)
        {
            const string sql = @"
                UPDATE dbo.PLACE
                SET    numero = @numero, salleId = @salleId
                WHERE  id = @id";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@numero",  SqlDbType.NVarChar, 20).Value = place.Numero;
                cmd.Parameters.Add("@salleId", SqlDbType.Int).Value          = place.SalleId;
                cmd.Parameters.Add("@id",      SqlDbType.Int).Value          = place.Id;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Active ou désactive une place (jamais de suppression).</summary>
        public void ChangerActivation(int id, bool active)
        {
            const string sql = @"
                UPDATE dbo.PLACE
                SET    active = @active
                WHERE  id = @id";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@active", SqlDbType.Bit).Value = active;
                cmd.Parameters.Add("@id",     SqlDbType.Int).Value = id;
                cmd.ExecuteNonQuery();
            }
        }

        // ----------------------------------------------------------------
        //  SPRINT2 (BF-20) : disponibilité calculée
        // ----------------------------------------------------------------

        /// <summary>
        /// SPRINT2 (BF-20) : toutes les places réservables (place ET salle actives)
        /// avec un indicateur "occupée" si une réservation active chevauche le
        /// créneau demandé. Rien n'est stocké : c'est recalculé à chaque recherche.
        /// Règle de chevauchement (bornes strictes, donc 10h-11h puis 11h-12h passe) :
        ///   existant.heureDebut &lt; demandé.heureFin ET existant.heureFin &gt; demandé.heureDebut
        /// </summary>
        public List<DisponibilitePlace> ChercherDisponibilites(
            DateTime date, TimeSpan heureDebut, TimeSpan heureFin, int? salleId)
        {
            const string sql = @"
                SELECT p.id, s.id, s.nom, s.etage, p.numero,
                       CASE WHEN EXISTS (
                                SELECT 1
                                FROM   dbo.RESERVATION_PLACE r
                                WHERE  r.placeId    = p.id
                                  AND  r.[date]     = @date
                                  AND  r.statut     = N'Active'
                                  AND  r.heureDebut < @fin
                                  AND  r.heureFin   > @debut)
                            THEN 1 ELSE 0 END AS occupee
                FROM   dbo.PLACE p
                JOIN   dbo.SALLE s ON s.id = p.salleId
                WHERE  p.active = 1
                  AND  s.active = 1
                  AND  (@salleId IS NULL OR s.id = @salleId)
                ORDER BY s.nom, p.numero";

            var resultats = new List<DisponibilitePlace>();

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@date",  SqlDbType.Date).Value = date.Date;
                cmd.Parameters.Add("@debut", SqlDbType.Time).Value = heureDebut;
                cmd.Parameters.Add("@fin",   SqlDbType.Time).Value = heureFin;
                cmd.Parameters.Add("@salleId", SqlDbType.Int).Value =
                    salleId.HasValue ? (object)salleId.Value : DBNull.Value;

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        resultats.Add(new DisponibilitePlace
                        {
                            PlaceId  = dr.GetInt32(0),
                            SalleId  = dr.GetInt32(1),
                            NomSalle = dr.GetString(2),
                            Etage    = dr.GetInt32(3),
                            Numero   = dr.GetString(4),
                            Occupee  = dr.GetInt32(5) == 1
                        });
                    }
                }
            }
            return resultats;
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private static List<Place> LireListe(SqlCommand cmd)
        {
            var places = new List<Place>();
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    places.Add(new Place
                    {
                        Id          = dr.GetInt32(0),
                        Numero      = dr.GetString(1),
                        SalleId     = dr.GetInt32(2),
                        Active      = dr.GetBoolean(3),
                        NomSalle    = dr.GetString(4),
                        SalleActive = dr.GetBoolean(5)
                    });
                }
            }
            return places;
        }
    }
}
