using System.Drawing;
using System.Windows.Forms;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT2 : petite boîte à outils pour que toutes les grilles du sprint
    /// aient le même look (lecture seule, sélection d'une ligne entière...).
    /// Ça évite de répéter les mêmes 10 lignes dans chaque formulaire.
    /// </summary>
    internal static class StyleGrille
    {
        // Couleurs partagées par les écrans du Sprint 2.
        public static readonly Color FondInactif  = Color.FromArgb(235, 235, 235);
        public static readonly Color TexteInactif = Color.Gray;
        public static readonly Color FondLibre    = Color.FromArgb(198, 239, 206);
        public static readonly Color TexteLibre   = Color.FromArgb(0, 97, 0);
        public static readonly Color FondOccupe   = Color.FromArgb(255, 199, 206);
        public static readonly Color TexteOccupe  = Color.FromArgb(156, 0, 6);

        /// <summary>Réglages de base : lecture seule, une seule ligne sélectionnée.</summary>
        public static void Configurer(DataGridView grille)
        {
            grille.ReadOnly                 = true;
            grille.AllowUserToAddRows       = false;
            grille.AllowUserToDeleteRows    = false;
            grille.AllowUserToResizeRows    = false;
            grille.MultiSelect              = false;
            grille.SelectionMode            = DataGridViewSelectionMode.FullRowSelect;
            grille.RowHeadersVisible        = false;
            grille.AutoSizeColumnsMode      = DataGridViewAutoSizeColumnsMode.Fill;
            grille.BackgroundColor          = Color.White;
            grille.AutoGenerateColumns      = false;
        }

        /// <summary>Ajoute une colonne texte simple.</summary>
        public static void AjouterColonne(DataGridView grille, string nom, string titre, float poids = 100)
        {
            grille.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = nom,
                HeaderText = titre,
                FillWeight = poids,
                SortMode   = DataGridViewColumnSortMode.NotSortable
            });
        }

        /// <summary>
        /// Grise une ligne : c'est comme ça qu'on montre à l'admin qu'une salle
        /// ou une place est désactivée (elle reste visible mais "éteinte").
        /// </summary>
        public static void GriserLigne(DataGridViewRow ligne)
        {
            ligne.DefaultCellStyle.BackColor = FondInactif;
            ligne.DefaultCellStyle.ForeColor = TexteInactif;
        }
    }
}
