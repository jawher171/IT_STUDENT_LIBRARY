using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Data
{
    /// <summary>
    /// SPRINT4 (BF-61) : requêtes agrégées du tableau de bord. Lecture seule,
    /// aucune table de tableau de bord : tout est calculé à partir de SALLE,
    /// PLACE, RESERVATION_PLACE, PRET, EXEMPLAIRE et LIVRE.
    /// </summary>
    public class TableauDeBordRepository
    {
        /// <summary>
        /// Par salle active : nombre de places actives, nombre de réservations
        /// "Active" à cette date et total des minutes réservées. Les salles sans
        /// réservation apparaissent aussi (avec 0).
        /// </summary>
        public List<OccupationSalle> OccupationParSalle(DateTime date)
        {
            const string sql = @"
                SELECT s.id, s.nom,
                       (SELECT COUNT(1) FROM dbo.PLACE pa
                        WHERE  pa.salleId = s.id AND pa.active = 1)                     AS placesActives,
                       COUNT(r.id)                                                       AS nbReservations,
                       ISNULL(SUM(DATEDIFF(MINUTE, r.heureDebut, r.heureFin)), 0)        AS minutes
                FROM   dbo.SALLE s
                LEFT JOIN dbo.PLACE p             ON p.salleId = s.id
                LEFT JOIN dbo.RESERVATION_PLACE r ON r.placeId = p.id
                                                 AND r.[date]  = @date
                                                 AND r.statut  = N'Active'
                WHERE  s.active = 1
                GROUP BY s.id, s.nom
                ORDER BY s.nom";

            var liste = new List<OccupationSalle>();
            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@date", SqlDbType.Date).Value = date.Date;
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new OccupationSalle
                        {
                            SalleId          = dr.GetInt32(0),
                            NomSalle         = dr.GetString(1),
                            PlacesActives    = dr.GetInt32(2),
                            NbReservations   = dr.GetInt32(3),
                            MinutesReservees = dr.GetInt32(4)
                        });
                    }
                }
            }
            return liste;
        }

        /// <summary>
        /// Les "nombre" livres les plus prêtés (prêts comptés via EXEMPLAIRE),
        /// depuis la date donnée (null = depuis toujours). Égalité : par titre.
        /// </summary>
        public List<LivreEmprunte> LivresLesPlusEmpruntes(int nombre, DateTime? depuis)
        {
            const string sql = @"
                SELECT TOP (@nombre) l.id, l.titre, l.auteur, COUNT(p.id) AS nbPrets
                FROM   dbo.PRET p
                JOIN   dbo.EXEMPLAIRE e ON e.id = p.exemplaireId
                JOIN   dbo.LIVRE      l ON l.id = e.livreId
                WHERE  (@depuis IS NULL OR p.dateEmprunt >= @depuis)
                GROUP BY l.id, l.titre, l.auteur
                ORDER BY nbPrets DESC, l.titre";

            var liste = new List<LivreEmprunte>();
            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@nombre", SqlDbType.Int).Value  = nombre;
                cmd.Parameters.Add("@depuis", SqlDbType.Date).Value =
                    depuis.HasValue ? (object)depuis.Value.Date : DBNull.Value;
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new LivreEmprunte
                        {
                            LivreId = dr.GetInt32(0),
                            Titre   = dr.GetString(1),
                            Auteur  = dr.GetString(2),
                            NbPrets = dr.GetInt32(3)
                        });
                    }
                }
            }
            return liste;
        }
    }
}
