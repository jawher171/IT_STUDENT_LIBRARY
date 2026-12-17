using System;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT3 (BF-30 V + C) : recherche d'un livre par titre, auteur, catégorie
    /// ou ISBN, avec résultats paginés. Un double-clic ou "Voir la fiche" ouvre
    /// la fiche du livre (BF-31).
    /// Rôles : MatriceRoles.Catalogue.
    /// </summary>
    public partial class FrmCatalogue : Form
    {
        private readonly LivreController _livreController;

        // Critères de la DERNIÈRE recherche réussie : Précédent / Suivant les
        // réutilisent, même si l'utilisateur a retouché les champs depuis
        // sans relancer la recherche (même principe que FrmPlaces).
        private string _titre, _auteur, _categorie, _isbn;
        private int    _page    = 1;
        private int    _nbPages = 1;

        public FrmCatalogue()
        {
            InitializeComponent();
            _livreController = new LivreController();

            StyleGrille.Configurer(dgvLivres);
            StyleGrille.AjouterColonne(dgvLivres, "colTitre",        "Titre",        260);
            StyleGrille.AjouterColonne(dgvLivres, "colAuteur",       "Auteur",       160);
            StyleGrille.AjouterColonne(dgvLivres, "colCategorie",    "Catégorie",    120);
            StyleGrille.AjouterColonne(dgvLivres, "colIsbn",         "ISBN",         110);
            StyleGrille.AjouterColonne(dgvLivres, "colLocalisation", "Localisation", 110);
            dgvLivres.SelectionChanged += (s, e) => btnVoirFiche.Enabled = LivreSelectionne() != null;
        }

        // ----------------------------------------------------------------
        //  Chargement
        // ----------------------------------------------------------------

        private void FrmCatalogue_Load(object sender, EventArgs e)
        {
            // SPRINT3 (NF-05) : session valide + rôle autorisé, sinon on ferme.
            if (!GestionnaireSession.VerifierAccesFormulaire(this, MatriceRoles.Catalogue))
                return;

            // Sans critère : on affiche la première page du catalogue.
            Rechercher(null, null, null, null, 1);
        }

        // ----------------------------------------------------------------
        //  SPRINT3 (BF-30 C) : recherche et pagination
        // ----------------------------------------------------------------

        /// <summary>
        /// Nouvelle recherche : on repart toujours de la page 1. Le nettoyage
        /// (trim), les longueurs max et l'ISBN sont contrôlés par le contrôleur.
        /// </summary>
        private void BtnRechercher_Click(object sender, EventArgs e)
        {
            Rechercher(txtTitre.Text, txtAuteur.Text, txtCategorie.Text, txtIsbn.Text, 1);
        }

        private void BtnEffacer_Click(object sender, EventArgs e)
        {
            txtTitre.Clear();
            txtAuteur.Clear();
            txtCategorie.Clear();
            txtIsbn.Clear();
            Rechercher(null, null, null, null, 1);
            txtTitre.Focus();
        }

        private void BtnPrecedent_Click(object sender, EventArgs e)
        {
            if (_page > 1)
                Rechercher(_titre, _auteur, _categorie, _isbn, _page - 1);
        }

        private void BtnSuivant_Click(object sender, EventArgs e)
        {
            if (_page < _nbPages)
                Rechercher(_titre, _auteur, _categorie, _isbn, _page + 1);
        }

        private void Rechercher(string titre, string auteur, string categorie, string isbn, int page)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var resultat = _livreController.RechercherLivres(titre, auteur, categorie, isbn, page);
                if (!resultat.Succes)
                {
                    // Critère refusé ou erreur : on garde l'affichage précédent.
                    AfficherErreur(resultat.Message);
                    return;
                }

                _titre = titre; _auteur = auteur; _categorie = categorie; _isbn = isbn;
                PageLivres res = resultat.Resultat;
                _page    = res.Page;
                _nbPages = res.NbPages;

                dgvLivres.Rows.Clear();
                foreach (Livre l in res.Livres)
                {
                    int i = dgvLivres.Rows.Add(l.Titre, l.Auteur, l.Categorie, l.ISBN ?? "", l.Localisation);
                    dgvLivres.Rows[i].Tag = l;
                }

                AfficherInfo(res.Total == 0
                    ? "Aucun livre ne correspond à votre recherche. Essayez avec moins de critères ou un mot plus court."
                    : string.Format("{0} livre(s) trouvé(s). Double-cliquez sur un livre pour voir sa fiche.", res.Total));
            }
            finally
            {
                Cursor = Cursors.Default;
                MettreAJourPagination();
            }
        }

        private void MettreAJourPagination()
        {
            lblPage.Text          = string.Format("Page {0} / {1}", _page, _nbPages);
            btnPrecedent.Enabled  = _page > 1;
            btnSuivant.Enabled    = _page < _nbPages;
            btnVoirFiche.Enabled  = LivreSelectionne() != null;
        }

        // ----------------------------------------------------------------
        //  SPRINT3 (BF-31) : ouverture de la fiche
        // ----------------------------------------------------------------

        private void BtnVoirFiche_Click(object sender, EventArgs e)
        {
            Livre livre = LivreSelectionne();
            if (livre == null)
            {
                AfficherErreur("Sélectionnez d'abord un livre dans la liste.");
                return;
            }

            using (var frm = new FrmFicheLivre(livre.Id))
                frm.ShowDialog(this);
        }

        private void dgvLivres_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                BtnVoirFiche_Click(sender, EventArgs.Empty);
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private Livre LivreSelectionne()
        {
            return dgvLivres.SelectedRows.Count > 0
                ? dgvLivres.SelectedRows[0].Tag as Livre
                : null;
        }

        private void AfficherInfo(string message)
        {
            lblInfo.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            lblInfo.Text      = message;
        }

        private void AfficherErreur(string message)
        {
            if (GestionnaireSession.RedirigerSiSessionExpiree(this))
                return;

            lblInfo.ForeColor = System.Drawing.Color.Red;
            lblInfo.Text      = message;
        }
    }
}
