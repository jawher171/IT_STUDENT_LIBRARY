using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Data
{
    /// <summary>
    /// SPRINT2 (BF-28) : accès aux données de la table SALLE.
    /// Volontairement, il n'y a AUCUNE méthode de suppression : une salle
    /// se désactive, elle ne disparaît jamais de la base.
    /// Toutes les requêtes passent par des SqlParameter.
    /// </summary>
    public class SalleRepository
    {
        /// <summary>
        /// Liste des salles, triées par nom. Avec inclureInactives = false on
        /// ne garde que les salles actives (cas des écrans étudiants).
        /// </summary>
        public List<Salle> Lister(bool inclureInactives)
        {
            const string sql = @"
                SELECT id, nom, etage, capacite, active
                FROM   dbo.SALLE
                WHERE  (@toutes = 1 OR active = 1)
                ORDER BY nom";

            var salles = new List<Salle>();

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@toutes", SqlDbType.Bit).Value = inclureInactives;
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                        salles.Add(Mapper(dr));
                }
            }
            return salles;
        }

        /// <summary>Charge une salle par son id (null si elle n'existe pas).</summary>
        public Salle ChercherParId(int id)
        {
            const string sql = @"
                SELECT id, nom, etage, capacite, active
                FROM   dbo.SALLE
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

        /// <summary>Ajoute une salle et renvoie son nouvel id.</summary>
        public int Inserer(Salle salle)
        {
            const string sql = @"
                INSERT INTO dbo.SALLE (nom, etage, capacite, active)
                VALUES (@nom, @etage, @capacite, @active);
                SELECT SCOPE_IDENTITY();";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                AjouterParametres(cmd, salle);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>Met à jour nom, étage et capacité (l'état actif a sa propre méthode).</summary>
        public void Modifier(Salle salle)
        {
            const string sql = @"
                UPDATE dbo.SALLE
                SET    nom = @nom, etage = @etage, capacite = @capacite
                WHERE  id = @id";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                AjouterParametres(cmd, salle);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = salle.Id;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Active ou désactive une salle. On ne touche pas aux places : une place
        /// d'une salle désactivée n'est déjà plus proposée (filtre dans les requêtes),
        /// et si on réactive la salle, ses places reviennent telles qu'elles étaient.
        /// </summary>
        public void ChangerActivation(int id, bool active)
        {
            const string sql = @"
                UPDATE dbo.SALLE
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
        //  Helpers
        // ----------------------------------------------------------------

        private static void AjouterParametres(SqlCommand cmd, Salle salle)
        {
            cmd.Parameters.Add("@nom",      SqlDbType.NVarChar, 100).Value = salle.Nom;
            cmd.Parameters.Add("@etage",    SqlDbType.Int).Value           = salle.Etage;
            cmd.Parameters.Add("@capacite", SqlDbType.Int).Value           = salle.Capacite;
            cmd.Parameters.Add("@active",   SqlDbType.Bit).Value           = salle.Active;
        }

        private static Salle Mapper(IDataRecord dr)
        {
            return new Salle
            {
                Id       = dr.GetInt32(0),
                Nom      = dr.GetString(1),
                Etage    = dr.GetInt32(2),
                Capacite = dr.GetInt32(3),
                Active   = dr.GetBoolean(4)
            };
        }
    }
}
