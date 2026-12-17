using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT3 (BF-37 V + C) : ajout, modification et suppression d'un livre et
    /// de ses exemplaires (Bibliothécaire).
    /// Les ajouts / retraits d'exemplaires sont d'abord faits "en brouillon" dans
    /// l'écran, puis enregistrés AVEC le livre en une seule transaction quand on
    /// clique sur Enregistrer (séquence "enregistrerLivreEtExemplaires").
    /// </summary>
    public partial class FrmLivres : Form
    {
        private const string LibelleNouveau = "Nouveau (à enregistrer)";

        private readonly LivreController _livreController;

        private List<Livre>      _livres      = new List<Livre>();
        private int              _livreId;                              // 0 = nouveau livre
        private List<Exemplaire> _exemplaires = new List<Exemplaire>(); // affichés (Id = 0 : à créer)
        private List<int>        _aRetirer    = new List<int>();        // ids existants à supprimer
        private bool             _remplissageEnCours;

        public FrmLivres()
        {
            InitializeComponent();
            _livreController = new LivreController();

            StyleGrille.Configurer(dgvLivres);
            StyleGrille.AjouterColonne(dgvLivres, "colTitre",     "Titre",     220);
            StyleGrille.AjouterColonne(dgvLivres, "colAuteur",    "Auteur",    130);
            StyleGrille.AjouterColonne(dgvLivres, "colCategorie", "Catégorie", 100);

            StyleGrille.Configurer(dgvExemplaires);
            StyleGrille.AjouterColonne(dgvExemplaires, "colCode",   "Code",   120);
            StyleGrille.AjouterColonne(dgvExemplaires, "colStatut", "Statut", 140);
        }

        // ----------------------------------------------------------------
        //  Chargement
        // ----------------------------------------------------------------

        private void FrmLivres_Load(object sender, EventArgs e)
        {
            // SPRINT3 (NF-05) : écran réservé au bibliothécaire ("Accès refusé" sinon).
            if (!GestionnaireSession.VerifierAccesFormulaire(this, MatriceRoles.GestionLivres))
                return;

            ChargerLivres(0);
            NouveauLivre();
        }

        /// <summary>Recharge la liste et resélectionne le livre "aSelectionner" (0 = aucun).</summary>
        private void ChargerLivres(int aSelectionner)
        {
            var resultat = _livreController.ListerLivres();
            if (!resultat.Succes)
            {
                AfficherErreur(resultat.Message);
                return;
            }
            _livres = resultat.Livres;
            RemplirGrilleLivres(aSelectionner);
        }

        /// <summary>Applique le filtre texte (côté écran, sans requête) et remplit la grille.</summary>
        private void RemplirGrilleLivres(int aSelectionner)
        {
            string filtre = txtFiltre.Text.Trim();

            _remplissageEnCours = true;
            try
            {
                dgvLivres.Rows.Clear();
                foreach (Livre l in _livres.Where(l => Correspond(l, filtre)))
                {
                    int i = dgvLivres.Rows.Add(l.Titre, l.Auteur, l.Categorie);
                    dgvLivres.Rows[i].Tag = l;
                }
                dgvLivres.ClearSelection();

                foreach (DataGridViewRow ligne in dgvLivres.Rows)
                {
                    if (((Livre)ligne.Tag).Id == aSelectionner && aSelectionner != 0)
                    {
                        ligne.Selected = true;
                        dgvLivres.FirstDisplayedScrollingRowIndex = ligne.Index;
                        break;
                    }
                }
            }
            finally
            {
                _remplissageEnCours = false;
            }
        }

        private static bool Correspond(Livre l, string filtre)
        {
            if (filtre.Length == 0) return true;
            return Contient(l.Titre, filtre) || Contient(l.Auteur, filtre) || Contient(l.Categorie, filtre);
        }

        private static bool Contient(string texte, string morceau)
        {
            return texte != null && texte.IndexOf(morceau, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private void txtFiltre_TextChanged(object sender, EventArgs e)
        {
            RemplirGrilleLivres(_livreId);
        }

        /// <summary>Clic sur un livre : on charge sa fiche et ses exemplaires.</summary>
        private void dgvLivres_SelectionChanged(object sender, EventArgs e)
        {
            if (_remplissageEnCours || dgvLivres.SelectedRows.Count == 0)
                return;

            var livre = dgvLivres.SelectedRows[0].Tag as Livre;
            if (livre == null || livre.Id == _livreId)
                return;

            ChargerLivre(livre.Id);
        }

        private void ChargerLivre(int livreId)
        {
            MasquerMessage();
            var resultat = _livreController.ChargerLivrePourGestion(livreId);
            if (!resultat.Succes)
            {
                AfficherErreur(resultat.Message);
                return;
            }

            Livre l = resultat.Livre;
            _livreId              = l.Id;
            txtTitreLivre.Text    = l.Titre;
            txtAuteur.Text        = l.Auteur;
            txtIsbn.Text          = l.ISBN ?? "";
            txtCategorie.Text     = l.Categorie;
            txtLocalisation.Text  = l.Localisation;
            txtResume.Text        = l.Resume ?? "";
            _exemplaires          = l.Exemplaires;
            _aRetirer             = new List<int>();
            grpLivre.Text         = "Livre sélectionné";
            btnSupprimer.Enabled  = true;
            RemplirGrilleExemplaires();
        }

        // ----------------------------------------------------------------
        //  SPRINT3 (BF-37 C) : exemplaires (brouillon, enregistrés avec le livre)
        // ----------------------------------------------------------------

        private void BtnAjouterExemplaire_Click(object sender, EventArgs e)
        {
            MasquerMessage();
            string code = txtCodeExemplaire.Text.Trim();

            string erreur = ReglesLivre.ValiderCodeExemplaire(code);
            if (erreur != null)
            {
                AfficherErreur(erreur);
                return;
            }
            if (_exemplaires.Any(x => string.Equals(x.Code, code, StringComparison.OrdinalIgnoreCase)))
            {
                AfficherErreur(string.Format("Le code « {0} » est déjà dans la liste.", code));
                return;
            }

            // L'unicité dans toute la bibliothèque est vérifiée à l'enregistrement.
            _exemplaires.Add(new Exemplaire { Id = 0, LivreId = _livreId, Code = code });
            RemplirGrilleExemplaires();
            txtCodeExemplaire.Clear();
            txtCodeExemplaire.Focus();
            AfficherInfo("Exemplaire ajouté à la liste. Cliquez sur Enregistrer pour valider.");
        }

        /// <summary>Entrée dans le champ code = Ajouter (pratique avec une douchette).</summary>
        private void txtCodeExemplaire_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnAjouterExemplaire_Click(sender, EventArgs.Empty);
            }
        }

        private void BtnRetirerExemplaire_Click(object sender, EventArgs e)
        {
            MasquerMessage();
            if (dgvExemplaires.SelectedRows.Count == 0)
            {
                AfficherErreur("Sélectionnez d'abord un exemplaire.");
                return;
            }

            var ex = (Exemplaire)dgvExemplaires.SelectedRows[0].Tag;
            if (ex.Id > 0 && !ex.EstDisponible)
            {
                // SPRINT4 (BF-32) : un exemplaire "Réservé" est mis de côté pour un étudiant.
                AfficherErreur(string.Format(ex.EstReserve
                        ? "L'exemplaire « {0} » est réservé pour un étudiant : impossible de le retirer."
                        : "L'exemplaire « {0} » est emprunté : impossible de le retirer.", ex.Code));
                return;
            }

            // Un exemplaire déjà en base sera supprimé à l'enregistrement (le
            // service refusera s'il a un historique de prêts).
            if (ex.Id > 0)
                _aRetirer.Add(ex.Id);

            _exemplaires.Remove(ex);
            RemplirGrilleExemplaires();
            AfficherInfo("Exemplaire retiré de la liste. Cliquez sur Enregistrer pour valider.");
        }

        private void RemplirGrilleExemplaires()
        {
            dgvExemplaires.Rows.Clear();
            foreach (Exemplaire ex in _exemplaires)
            {
                int i = dgvExemplaires.Rows.Add(ex.Code, ex.Id == 0 ? LibelleNouveau : ex.Statut);
                DataGridViewRow ligne = dgvExemplaires.Rows[i];
                ligne.Tag = ex;

                DataGridViewCell cell = ligne.Cells["colStatut"];
                if (ex.Id > 0)
                {
                    cell.Style.BackColor = ex.EstDisponible ? StyleGrille.FondLibre  : StyleGrille.FondOccupe;
                    cell.Style.ForeColor = ex.EstDisponible ? StyleGrille.TexteLibre : StyleGrille.TexteOccupe;
                }
            }
            dgvExemplaires.ClearSelection();

            int dispo = _exemplaires.Count(x => x.Id > 0 && x.EstDisponible);
            int nouveaux = _exemplaires.Count(x => x.Id == 0);
            grpExemplaires.Text = string.Format("Exemplaires ({0} enregistré(s), {1} disponible(s){2})",
                _exemplaires.Count - nouveaux, dispo,
                nouveaux > 0 ? string.Format(", {0} à ajouter", nouveaux) : "");
        }

        // ----------------------------------------------------------------
        //  SPRINT3 (BF-37 C) : livre
        // ----------------------------------------------------------------

        private void BtnNouveau_Click(object sender, EventArgs e)
        {
            NouveauLivre();
            dgvLivres.ClearSelection();
        }

        private void NouveauLivre()
        {
            _livreId     = 0;
            _exemplaires = new List<Exemplaire>();
            _aRetirer    = new List<int>();
            txtTitreLivre.Clear();
            txtAuteur.Clear();
            txtIsbn.Clear();
            txtCategorie.Clear();
            txtLocalisation.Clear();
            txtResume.Clear();
            txtCodeExemplaire.Clear();
            grpLivre.Text        = "Nouveau livre";
            btnSupprimer.Enabled = false;
            RemplirGrilleExemplaires();
            MasquerMessage();
            txtTitreLivre.Focus();
        }

        /// <summary>
        /// Envoie le livre + les exemplaires ajoutés / retirés au contrôleur, qui
        /// revalide tout (champs obligatoires, ISBN, codes) puis enregistre en
        /// une seule transaction.
        /// </summary>
        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            MasquerMessage();

            List<string> codesAAjouter = _exemplaires.Where(x => x.Id == 0).Select(x => x.Code).ToList();

            btnEnregistrer.Enabled = false;
            Cursor = Cursors.WaitCursor;
            (bool Succes, string Message, int LivreId) resultat;
            try
            {
                resultat = _livreController.EnregistrerLivre(
                    _livreId, txtTitreLivre.Text, txtAuteur.Text, txtIsbn.Text,
                    txtCategorie.Text, txtResume.Text, txtLocalisation.Text,
                    codesAAjouter, _aRetirer);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnEnregistrer.Enabled = true;
            }

            if (!resultat.Succes)
            {
                // Rien n'a été enregistré (transaction annulée) : le brouillon reste à l'écran.
                AfficherErreur(resultat.Message);
                return;
            }

            ChargerLivres(resultat.LivreId);
            _livreId = 0; // force le rechargement depuis la base (statuts, ids des nouveaux exemplaires)
            ChargerLivre(resultat.LivreId);
            AfficherSucces(resultat.Message);
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            MasquerMessage();
            if (_livreId == 0)
            {
                AfficherErreur("Sélectionnez d'abord un livre dans la liste.");
                return;
            }

            var choix = MessageBox.Show(
                string.Format("Supprimer définitivement le livre « {0} » et tous ses exemplaires ?", txtTitreLivre.Text.Trim()),
                "Supprimer le livre", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (choix != DialogResult.Yes)
                return;

            var resultat = _livreController.SupprimerLivre(_livreId);
            if (!resultat.Succes)
            {
                AfficherErreur(resultat.Message);
                return;
            }

            ChargerLivres(0);
            NouveauLivre();
            AfficherSucces(resultat.Message);
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private void AfficherInfo(string message)
        {
            lblMessage.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            lblMessage.Text      = message;
        }

        private void AfficherSucces(string message)
        {
            lblMessage.ForeColor = StyleGrille.TexteLibre;
            lblMessage.Text      = message;
        }

        private void AfficherErreur(string message)
        {
            if (GestionnaireSession.RedirigerSiSessionExpiree(this))
                return;

            lblMessage.ForeColor = System.Drawing.Color.Red;
            lblMessage.Text      = message;
        }

        private void MasquerMessage()
        {
            lblMessage.Text = "";
        }
    }
}
