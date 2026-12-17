using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Data
{
    /// <summary>
    /// SPRINT3 (BF-37, BF-30, BF-31) : accès aux données de la table LIVRE.
    /// Lectures : chaque méthode ouvre sa propre connexion.
    /// Écritures : elles reçoivent la connexion et la transaction de l'appelant
    /// (ServiceLivre), parce qu'un livre et ses exemplaires s'enregistrent ou
    /// se suppriment ensemble, en une seule transaction.
    /// </summary>
    public class LivreRepository
    {
        private const string Colonnes =
            "id, titre, auteur, ISBN, categorie, resume, localisation";

        // SPRINT3 (BF-30) : critères facultatifs combinés avec ET.
        // Un paramètre NULL = critère ignoré. Les motifs LIKE sont déjà
        // échappés (ReglesLivre.MotifContient) et passent en SqlParameter :
        // aucune saisie n'est jamais concaténée dans le texte SQL.
        // L'ISBN est comparé sans tirets ni espaces, même pour d'anciennes
        // données saisies autrement.
        private const string FiltreRecherche = @"
                WHERE (@titre     IS NULL OR titre     LIKE @titre     ESCAPE N'\')
                  AND (@auteur    IS NULL OR auteur    LIKE @auteur    ESCAPE N'\')
                  AND (@categorie IS NULL OR categorie LIKE @categorie ESCAPE N'\')
                  AND (@isbn      IS NULL OR REPLACE(REPLACE(ISBN, N'-', N''), N' ', N'') LIKE @isbn ESCAPE N'\')";

        // Taille des paramètres de motif : une saisie échappée peut doubler de
        // longueur (+ les deux %).
        private const int TailleMotif = 1000;

        // ----------------------------------------------------------------
        //  Lectures
        // ----------------------------------------------------------------

        /// <summary>SPRINT3 (BF-37) : tous les livres, pour l'écran du bibliothécaire.</summary>
        public List<Livre> ListerTous()
        {
            string sql = "SELECT " + Colonnes + " FROM dbo.LIVRE ORDER BY titre, id";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                return LireListe(cmd);
            }
        }

        /// <summary>Charge un livre par son id (sans ses exemplaires). Null s'il n'existe pas.</summary>
        public Livre ChercherParId(int id)
        {
            string sql = "SELECT " + Colonnes + " FROM dbo.LIVRE WHERE id = @id";

            using (var cx = DatabaseHelper.CreerConnexion())
            using (var cmd = new SqlCommand(sql, cx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                List<Livre> res = LireListe(cmd);
                return res.Count > 0 ? res[0] : null;
            }
        }

        /// <summary>
        /// SPRINT3 (BF-30) : une page de résultats + le nombre total de livres
        /// trouvés (pour "page X / Y"). Tri stable par titre puis id, sinon
        /// un livre pourrait apparaître sur deux pages.
        /// La page demandée est ramenée dans les bornes (dernière page au plus).
        /// </summary>
        public PageLivres Rechercher(CriteresRechercheLivre criteres, int page, int taillePage)
        {
            var resultat = new PageLivres { TaillePage = taillePage };

            using (var cx = DatabaseHelper.CreerConnexion())
            {
                using (var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.LIVRE" + FiltreRecherche, cx))
                {
                    AjouterCriteres(cmd, criteres);
                    resultat.Total = (int)cmd.ExecuteScalar();
                }

                resultat.Page = Math.Max(1, Math.Min(page, resultat.NbPages));
                int offset = (resultat.Page - 1) * taillePage;

                string sql = "SELECT " + Colonnes + " FROM dbo.LIVRE" + FiltreRecherche + @"
                    ORDER BY titre, id
                    OFFSET @offset ROWS FETCH NEXT @taille ROWS ONLY";

                using (var cmd = new SqlCommand(sql, cx))
                {
                    AjouterCriteres(cmd, criteres);
                    cmd.Parameters.Add("@offset", SqlDbType.Int).Value = offset;
                    cmd.Parameters.Add("@taille", SqlDbType.Int).Value = taillePage;
                    resultat.Livres = LireListe(cmd);
                }
            }
            return resultat;
        }

        // ----------------------------------------------------------------
        //  Écritures (dans la transaction de l'appelant)
        // ----------------------------------------------------------------

        /// <summary>
        /// Verrouille la ligne du livre jusqu'à la fin de la transaction.
        /// Renvoie false si le livre n'existe plus.
        /// </summary>
        public bool Verrouiller(SqlConnection cx, SqlTransaction tx, int id)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.LIVRE WITH (UPDLOCK, HOLDLOCK) WHERE id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        /// <summary>Ajoute un livre et renvoie son id.</summary>
        public int Inserer(SqlConnection cx, SqlTransaction tx, Livre livre)
        {
            const string sql = @"
                INSERT INTO dbo.LIVRE (titre, auteur, ISBN, categorie, resume, localisation)
                VALUES (@titre, @auteur, @isbn, @categorie, @resume, @localisation);
                SELECT SCOPE_IDENTITY();";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                AjouterChamps(cmd, livre);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>Met à jour les champs d'un livre.</summary>
        public void Modifier(SqlConnection cx, SqlTransaction tx, Livre livre)
        {
            const string sql = @"
                UPDATE dbo.LIVRE
                SET    titre = @titre, auteur = @auteur, ISBN = @isbn, categorie = @categorie,
                       resume = @resume, localisation = @localisation
                WHERE  id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                AjouterChamps(cmd, livre);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = livre.Id;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Supprime le livre (ses exemplaires doivent déjà être supprimés).</summary>
        public void Supprimer(SqlConnection cx, SqlTransaction tx, int id)
        {
            const string sql = "DELETE FROM dbo.LIVRE WHERE id = @id";

            using (var cmd = new SqlCommand(sql, cx, tx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.ExecuteNonQuery();
            }
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private static void AjouterCriteres(SqlCommand cmd, CriteresRechercheLivre c)
        {
            cmd.Parameters.Add("@titre",     SqlDbType.NVarChar, TailleMotif).Value = Motif(c.Titre);
            cmd.Parameters.Add("@auteur",    SqlDbType.NVarChar, TailleMotif).Value = Motif(c.Auteur);
            cmd.Parameters.Add("@categorie", SqlDbType.NVarChar, TailleMotif).Value = Motif(c.Categorie);
            cmd.Parameters.Add("@isbn",      SqlDbType.NVarChar, TailleMotif).Value = Motif(c.ISBN);
        }

        private static object Motif(string saisie)
        {
            return saisie == null ? (object)DBNull.Value : ReglesLivre.MotifContient(saisie);
        }

        private static void AjouterChamps(SqlCommand cmd, Livre l)
        {
            cmd.Parameters.Add("@titre",        SqlDbType.NVarChar, 300).Value = l.Titre;
            cmd.Parameters.Add("@auteur",       SqlDbType.NVarChar, 200).Value = l.Auteur;
            cmd.Parameters.Add("@isbn",         SqlDbType.NVarChar, 20).Value  = (object)l.ISBN ?? DBNull.Value;
            cmd.Parameters.Add("@categorie",    SqlDbType.NVarChar, 100).Value = l.Categorie;
            cmd.Parameters.Add("@resume",       SqlDbType.NVarChar, -1).Value  = (object)l.Resume ?? DBNull.Value;
            cmd.Parameters.Add("@localisation", SqlDbType.NVarChar, 100).Value = l.Localisation;
        }

        private static List<Livre> LireListe(SqlCommand cmd)
        {
            var livres = new List<Livre>();
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    livres.Add(new Livre
                    {
                        Id           = dr.GetInt32(0),
                        Titre        = dr.GetString(1),
                        Auteur       = dr.GetString(2),
                        ISBN         = dr.IsDBNull(3) ? null : dr.GetString(3),
                        Categorie    = dr.GetString(4),
                        Resume       = dr.IsDBNull(5) ? null : dr.GetString(5),
                        Localisation = dr.GetString(6)
                    });
                }
            }
            return livres;
        }
    }
}
