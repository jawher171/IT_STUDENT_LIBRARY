using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT2 (BF-28 V + C) : écran de l'administrateur pour tenir à jour les
    /// salles et les places de révision. Deux onglets : Salles / Places.
    /// On peut ajouter, modifier, désactiver ou réactiver, mais jamais supprimer.
    /// Les éléments désactivés sont masqués par défaut ; une case permet de les
    /// afficher, et ils apparaissent alors en gris.
    /// Toute la logique (droits, validations) est dans PlaceController.
    /// </summary>
    public partial class FrmGestionPlaces : Form
    {
        private const string LibelleToutesSalles = "(Toutes les salles)";

        private readonly PlaceController _placeController;

        // Élément actuellement sélectionné dans chaque grille (null = nouvelle saisie).
        private Salle _salleSelectionnee;
        private Place _placeSelectionnee;

        // Pendant qu'on recharge une grille, SelectionChanged se déclenche tout seul :
        // ce drapeau évite de traiter ces sélections "parasites".
        private bool _chargementEnCours;

        public FrmGestionPlaces()
        {
            InitializeComponent();
            _placeController = new PlaceController();

            StyleGrille.Configurer(dgvSalles);
            StyleGrille.AjouterColonne(dgvSalles, "colNom",      "Nom",      200);
            StyleGrille.AjouterColonne(dgvSalles, "colEtage",    "Étage",     60);
            StyleGrille.AjouterColonne(dgvSalles, "colCapacite", "Capacité",  70);
            StyleGrille.AjouterColonne(dgvSalles, "colEtat",     "État",      80);

            StyleGrille.Configurer(dgvPlaces);
            StyleGrille.AjouterColonne(dgvPlaces, "colSalle",  "Salle",  200);
            StyleGrille.AjouterColonne(dgvPlaces, "colNumero", "Numéro",  80);
            StyleGrille.AjouterColonne(dgvPlaces, "colEtat",   "État",   120);
        }

        // ----------------------------------------------------------------
        //  Chargement
        // ----------------------------------------------------------------

        private void FrmGestionPlaces_Load(object sender, EventArgs e)
        {
            // SPRINT2 (NF-05) : même si le menu cache déjà l'entrée aux autres rôles,
            // on revérifie ici que c'est bien un administrateur avec une session valide.
            if (!GestionnaireSession.VerifierAccesFormulaire(this, Role.Administrateur))
                return;

            ChargerSalles();
            ViderSaisieSalle();
        }

        /// <summary>Quand on passe sur l'onglet Places, on rafraîchit les listes de salles.</summary>
        private void tabGestion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabGestion.SelectedTab == tabPlaces)
            {
                ChargerListesSalles();
                ChargerPlaces();
                ViderSaisiePlace();
            }
            else
            {
                ChargerSalles();
            }
        }

        // ================================================================
        //  Onglet Salles
        // ================================================================

        private void ChargerSalles(int? idAReselectionner = null)
        {
            var resultat = _placeController.ListerSalles(chkSallesInactives.Checked);
            if (!resultat.Succes)
            {
                AfficherRefus(lblMessageSalle, resultat.Message);
                return;
            }

            _chargementEnCours = true;
            try
            {
                dgvSalles.Rows.Clear();
                foreach (Salle s in resultat.Salles)
                {
                    int i = dgvSalles.Rows.Add(s.Nom, s.Etage, s.Capacite,
                        s.Active ? "Active" : "Désactivée");
                    DataGridViewRow ligne = dgvSalles.Rows[i];
                    ligne.Tag = s;
                    if (!s.Active)
                        StyleGrille.GriserLigne(ligne);
                }
                dgvSalles.ClearSelection();
            }
            finally
            {
                _chargementEnCours = false;
            }

            // Après un enregistrement, on remet la sélection sur la salle qu'on
            // vient de toucher pour que l'admin garde ses repères.
            if (idAReselectionner.HasValue)
                SelectionnerLigne(dgvSalles, idAReselectionner.Value, o => ((Salle)o).Id);
        }

        private void dgvSalles_SelectionChanged(object sender, EventArgs e)
        {
            if (_chargementEnCours) return;

            _salleSelectionnee = dgvSalles.SelectedRows.Count > 0
                ? dgvSalles.SelectedRows[0].Tag as Salle
                : null;

            if (_salleSelectionnee == null)
            {
                ViderSaisieSalle();
                return;
            }

            txtNomSalle.Text  = _salleSelectionnee.Nom;
            nudEtage.Value    = Borner(nudEtage, _salleSelectionnee.Etage);
            nudCapacite.Value = Borner(nudCapacite, _salleSelectionnee.Capacite);
            btnActiverSalle.Enabled = true;
            btnActiverSalle.Text    = _salleSelectionnee.Active
                ? "Désactiver la salle"
                : "Réactiver la salle";
        }

        private void chkSallesInactives_CheckedChanged(object sender, EventArgs e)
        {
            ChargerSalles();
            ViderSaisieSalle();
        }

        private void btnNouvelleSalle_Click(object sender, EventArgs e)
        {
            dgvSalles.ClearSelection();
            ViderSaisieSalle();
            txtNomSalle.Focus();
        }

        /// <summary>Ajout si aucune salle n'est sélectionnée, modification sinon.</summary>
        private void btnEnregistrerSalle_Click(object sender, EventArgs e)
        {
            int id = _salleSelectionnee?.Id ?? 0;

            var resultat = _placeController.EnregistrerSalle(
                id, txtNomSalle.Text, (int)nudEtage.Value, (int)nudCapacite.Value);

            if (!resultat.Succes)
            {
                AfficherRefus(lblMessageSalle, resultat.Message);
                return;
            }

            AfficherSucces(lblMessageSalle, resultat.Message);
            if (id == 0)
            {
                ChargerSalles();
                ViderSaisieSalle();
            }
            else
            {
                ChargerSalles(id);
            }
        }

        /// <summary>Désactive ou réactive la salle sélectionnée (aucune suppression).</summary>
        private void btnActiverSalle_Click(object sender, EventArgs e)
        {
            if (_salleSelectionnee == null) return;

            bool nouvelEtat = !_salleSelectionnee.Active;

            // Petite confirmation avant de désactiver : toutes les places de la
            // salle disparaissent d'un coup des écrans de réservation.
            if (!nouvelEtat && MessageBox.Show(
                    "Désactiver cette salle ? Ses places ne seront plus proposées aux étudiants.",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id = _salleSelectionnee.Id;
            var resultat = _placeController.ChangerActivationSalle(id, nouvelEtat);
            if (!resultat.Succes)
            {
                AfficherRefus(lblMessageSalle, resultat.Message);
                return;
            }

            AfficherSucces(lblMessageSalle, resultat.Message);
            ChargerSalles(id);
            if (dgvSalles.SelectedRows.Count == 0)
                ViderSaisieSalle(); // la salle a disparu de la liste (filtre actif seulement)
        }

        private void ViderSaisieSalle()
        {
            _salleSelectionnee      = null;
            txtNomSalle.Clear();
            nudEtage.Value          = 0;
            nudCapacite.Value       = 1;
            btnActiverSalle.Enabled = false;
            btnActiverSalle.Text    = "Désactiver la salle";
        }

        // ================================================================
        //  Onglet Places
        // ================================================================

        /// <summary>
        /// Remplit le filtre (avec "Toutes les salles") et la liste de choix de
        /// la salle d'une place. On y met toutes les salles, même désactivées,
        /// pour pouvoir préparer les places d'une salle avant de l'ouvrir.
        /// </summary>
        private void ChargerListesSalles()
        {
            var resultat = _placeController.ListerSalles(true);
            if (!resultat.Succes)
            {
                AfficherRefus(lblMessagePlace, resultat.Message);
                return;
            }

            int? filtreActuel = (cboFiltreSalle.SelectedItem as Salle)?.Id;

            _chargementEnCours = true;
            try
            {
                cboFiltreSalle.Items.Clear();
                cboFiltreSalle.Items.Add(LibelleToutesSalles);
                cboSallePlace.Items.Clear();

                foreach (Salle s in resultat.Salles)
                {
                    cboFiltreSalle.Items.Add(s);
                    cboSallePlace.Items.Add(s);
                }

                // On garde le filtre choisi si la salle existe toujours.
                Salle aGarder = resultat.Salles.FirstOrDefault(s => s.Id == filtreActuel);
                if (aGarder != null)
                    cboFiltreSalle.SelectedItem = aGarder;
                else
                    cboFiltreSalle.SelectedIndex = 0;
            }
            finally
            {
                _chargementEnCours = false;
            }
        }

        private void ChargerPlaces(int? idAReselectionner = null)
        {
            int? salleId = (cboFiltreSalle.SelectedItem as Salle)?.Id;

            var resultat = _placeController.ListerPlaces(salleId, chkPlacesInactives.Checked);
            if (!resultat.Succes)
            {
                AfficherRefus(lblMessagePlace, resultat.Message);
                return;
            }

            _chargementEnCours = true;
            try
            {
                dgvPlaces.Rows.Clear();
                foreach (Place p in resultat.Places)
                {
                    // Une place active dans une salle désactivée n'est pas réservable :
                    // on l'indique clairement et on la grise aussi.
                    string etat = !p.Active      ? "Désactivée"
                                : !p.SalleActive ? "Salle désactivée"
                                :                  "Active";

                    int i = dgvPlaces.Rows.Add(p.NomSalle, p.Numero, etat);
                    DataGridViewRow ligne = dgvPlaces.Rows[i];
                    ligne.Tag = p;
                    if (!p.EstReservable)
                        StyleGrille.GriserLigne(ligne);
                }
                dgvPlaces.ClearSelection();
            }
            finally
            {
                _chargementEnCours = false;
            }

            if (idAReselectionner.HasValue)
                SelectionnerLigne(dgvPlaces, idAReselectionner.Value, o => ((Place)o).Id);
        }

        private void cboFiltreSalle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_chargementEnCours) return;
            ChargerPlaces();
            ViderSaisiePlace();
        }

        private void chkPlacesInactives_CheckedChanged(object sender, EventArgs e)
        {
            ChargerPlaces();
            ViderSaisiePlace();
        }

        private void dgvPlaces_SelectionChanged(object sender, EventArgs e)
        {
            if (_chargementEnCours) return;

            _placeSelectionnee = dgvPlaces.SelectedRows.Count > 0
                ? dgvPlaces.SelectedRows[0].Tag as Place
                : null;

            if (_placeSelectionnee == null)
            {
                ViderSaisiePlace();
                return;
            }

            txtNumeroPlace.Text = _placeSelectionnee.Numero;
            cboSallePlace.SelectedItem = cboSallePlace.Items
                .OfType<Salle>()
                .FirstOrDefault(s => s.Id == _placeSelectionnee.SalleId);

            btnActiverPlace.Enabled = true;
            btnActiverPlace.Text    = _placeSelectionnee.Active
                ? "Désactiver la place"
                : "Réactiver la place";
        }

        private void btnNouvellePlace_Click(object sender, EventArgs e)
        {
            dgvPlaces.ClearSelection();
            ViderSaisiePlace();
            txtNumeroPlace.Focus();
        }

        private void btnEnregistrerPlace_Click(object sender, EventArgs e)
        {
            var salle = cboSallePlace.SelectedItem as Salle;
            if (salle == null)
            {
                AfficherRefus(lblMessagePlace, "Veuillez choisir une salle.");
                return;
            }

            int id = _placeSelectionnee?.Id ?? 0;
            var resultat = _placeController.EnregistrerPlace(id, txtNumeroPlace.Text, salle.Id);

            if (!resultat.Succes)
            {
                AfficherRefus(lblMessagePlace, resultat.Message);
                return;
            }

            AfficherSucces(lblMessagePlace, resultat.Message);
            if (id == 0)
            {
                ChargerPlaces();
                ViderSaisiePlace();
                // Pratique pour saisir plusieurs places d'affilée dans la même salle.
                cboSallePlace.SelectedItem = salle;
                txtNumeroPlace.Focus();
            }
            else
            {
                ChargerPlaces(id);
            }
        }

        private void btnActiverPlace_Click(object sender, EventArgs e)
        {
            if (_placeSelectionnee == null) return;

            int  id         = _placeSelectionnee.Id;
            bool nouvelEtat = !_placeSelectionnee.Active;

            var resultat = _placeController.ChangerActivationPlace(id, nouvelEtat);
            if (!resultat.Succes)
            {
                AfficherRefus(lblMessagePlace, resultat.Message);
                return;
            }

            AfficherSucces(lblMessagePlace, resultat.Message);
            ChargerPlaces(id);
            if (dgvPlaces.SelectedRows.Count == 0)
                ViderSaisiePlace();
        }

        private void ViderSaisiePlace()
        {
            _placeSelectionnee      = null;
            txtNumeroPlace.Clear();
            // Par défaut, la salle de la nouvelle place = celle du filtre.
            cboSallePlace.SelectedItem = cboFiltreSalle.SelectedItem as Salle;
            btnActiverPlace.Enabled = false;
            btnActiverPlace.Text    = "Désactiver la place";
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private void AfficherSucces(Label label, string message)
        {
            label.ForeColor = System.Drawing.Color.DarkGreen;
            label.Text      = message;
        }

        /// <summary>
        /// Affiche une erreur. Si elle vient en fait d'une session expirée,
        /// on retourne directement à l'écran de connexion (BF-11).
        /// </summary>
        private void AfficherRefus(Label label, string message)
        {
            if (GestionnaireSession.RedirigerSiSessionExpiree(this))
                return;

            label.ForeColor = System.Drawing.Color.Red;
            label.Text      = message;
        }

        /// <summary>Resélectionne la ligne dont l'objet a l'id donné.</summary>
        private static void SelectionnerLigne(DataGridView grille, int id, Func<object, int> lireId)
        {
            foreach (DataGridViewRow ligne in grille.Rows)
            {
                if (ligne.Tag != null && lireId(ligne.Tag) == id)
                {
                    ligne.Selected = true;
                    grille.CurrentCell = ligne.Cells[0];
                    return;
                }
            }
        }

        /// <summary>Évite une exception si une valeur en base sort des bornes du contrôle.</summary>
        private static decimal Borner(NumericUpDown nud, int valeur)
        {
            return Math.Max(nud.Minimum, Math.Min(nud.Maximum, valeur));
        }
    }
}
