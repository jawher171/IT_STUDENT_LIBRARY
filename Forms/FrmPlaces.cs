using System;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT2 (BF-20 V + C) : liste des places avec leur état Libre / Occupée
    /// pour une date et un créneau donnés, avec un filtre optionnel par salle.
    /// Ouvert à tous les rôles en lecture ; seul l'étudiant voit le bouton
    /// "Réserver", qui ouvre FrmReservation sur la place choisie (BF-21).
    /// </summary>
    public partial class FrmPlaces : Form
    {
        private const string LibelleToutesSalles = "(Toutes les salles)";

        private readonly PlaceController _placeController;

        // On retient les critères de la DERNIÈRE recherche lancée : c'est eux
        // qu'on passe à la réservation, pas ce que l'utilisateur a pu retoucher
        // dans les filtres sans relancer la recherche.
        private DateTime _dateRecherche;
        private TimeSpan _debutRecherche;
        private TimeSpan _finRecherche;

        public FrmPlaces()
        {
            InitializeComponent();
            _placeController = new PlaceController();

            StyleGrille.Configurer(dgvPlaces);
            StyleGrille.AjouterColonne(dgvPlaces, "colSalle",  "Salle",  220);
            StyleGrille.AjouterColonne(dgvPlaces, "colEtage",  "Étage",   60);
            StyleGrille.AjouterColonne(dgvPlaces, "colNumero", "Place",   80);
            StyleGrille.AjouterColonne(dgvPlaces, "colEtat",   "État",   100);
            dgvPlaces.SelectionChanged += (s, e) => MettreAJourBoutonReserver();
        }

        // ----------------------------------------------------------------
        //  Chargement
        // ----------------------------------------------------------------

        private void FrmPlaces_Load(object sender, EventArgs e)
        {
            // SPRINT2 (NF-05) : consultation ouverte aux trois rôles, mais il faut
            // quand même une session valide.
            if (!GestionnaireSession.VerifierAccesFormulaire(this,
                    Role.Etudiant, Role.Bibliothecaire, Role.Administrateur))
                return;

            // Le bouton Réserver n'a de sens que pour un étudiant (BF-21).
            btnReserver.Visible = SessionCourante.Instance.Role == Role.Etudiant;

            dtpDate.MinDate = DateTime.Today;
            ProposerCreneauParDefaut();
            ChargerSalles();

            // On lance directement une première recherche, ça évite un écran vide.
            BtnRechercher_Click(this, EventArgs.Empty);
        }

        /// <summary>
        /// Propose un créneau d'une heure qui commence à la prochaine heure pile,
        /// en restant dans les horaires d'ouverture. Si la bibliothèque est déjà
        /// fermée pour aujourd'hui, on passe au lendemain matin.
        /// </summary>
        private void ProposerCreneauParDefaut()
        {
            DateTime maintenant = DateTime.Now;
            TimeSpan ouverture  = ReglesReservation.HeureOuverture;
            TimeSpan fermeture  = ReglesReservation.HeureFermeture;

            DateTime date  = maintenant.Date;
            TimeSpan debut = TimeSpan.FromHours(maintenant.Hour + 1);

            if (debut < ouverture)
                debut = ouverture;

            if (debut + TimeSpan.FromHours(1) > fermeture)
            {
                date  = date.AddDays(1);
                debut = ouverture;
            }

            dtpDate.Value  = date;
            dtpDebut.Value = DateTime.Today + debut;
            dtpFin.Value   = DateTime.Today + debut + TimeSpan.FromHours(1);
        }

        private void ChargerSalles()
        {
            cboSalle.Items.Clear();
            cboSalle.Items.Add(LibelleToutesSalles);

            var resultat = _placeController.ListerSallesActives();
            if (resultat.Succes)
            {
                foreach (Salle s in resultat.Salles)
                    cboSalle.Items.Add(s);
            }
            else
            {
                AfficherErreur(resultat.Message);
            }

            cboSalle.SelectedIndex = 0;
        }

        // ----------------------------------------------------------------
        //  SPRINT2 (BF-20 C) : recherche
        // ----------------------------------------------------------------

        /// <summary>
        /// Lit les filtres, demande les disponibilités au contrôleur et remplit
        /// la grille. Les vérifications (date passée, fin avant début) sont faites
        /// dans le contrôleur, l'écran se contente d'afficher le message.
        /// </summary>
        private void BtnRechercher_Click(object sender, EventArgs e)
        {
            DateTime date    = dtpDate.Value.Date;
            TimeSpan debut   = ReglesReservation.ArrondirMinute(dtpDebut.Value.TimeOfDay);
            TimeSpan fin     = ReglesReservation.ArrondirMinute(dtpFin.Value.TimeOfDay);
            int?     salleId = (cboSalle.SelectedItem as Salle)?.Id;

            Cursor = Cursors.WaitCursor;
            try
            {
                var resultat = _placeController.RechercherDisponibilites(date, debut, fin, salleId);

                dgvPlaces.Rows.Clear();

                if (!resultat.Succes)
                {
                    AfficherErreur(resultat.Message);
                    return;
                }

                _dateRecherche  = date;
                _debutRecherche = debut;
                _finRecherche   = fin;

                int nbLibres = 0;
                foreach (DisponibilitePlace d in resultat.Places)
                {
                    int i = dgvPlaces.Rows.Add(d.NomSalle, d.Etage, d.Numero, d.Etat);
                    DataGridViewRow ligne = dgvPlaces.Rows[i];
                    ligne.Tag = d;

                    // Vert = libre, rouge = occupée : on colore la cellule État
                    // pour que ça saute aux yeux sans gêner la lecture du reste.
                    DataGridViewCell cellEtat = ligne.Cells["colEtat"];
                    cellEtat.Style.BackColor = d.Occupee ? StyleGrille.FondOccupe  : StyleGrille.FondLibre;
                    cellEtat.Style.ForeColor = d.Occupee ? StyleGrille.TexteOccupe : StyleGrille.TexteLibre;

                    if (!d.Occupee) nbLibres++;
                }
                dgvPlaces.ClearSelection();

                AfficherInfo(resultat.Places.Count == 0
                    ? "Aucune place disponible à la réservation pour ces critères."
                    : string.Format("{0} place(s) libre(s) sur {1} le {2:dd/MM/yyyy} de {3:hh\\:mm} à {4:hh\\:mm}.",
                        nbLibres, resultat.Places.Count, date, debut, fin));
            }
            finally
            {
                Cursor = Cursors.Default;
                MettreAJourBoutonReserver();
            }
        }

        // ----------------------------------------------------------------
        //  SPRINT2 (BF-21) : ouverture de la réservation
        // ----------------------------------------------------------------

        private void BtnReserver_Click(object sender, EventArgs e)
        {
            var place = PlaceSelectionnee();
            if (place == null)
            {
                AfficherErreur("Sélectionnez d'abord une place dans la liste.");
                return;
            }
            if (place.Occupee)
            {
                AfficherErreur("Cette place est occupée sur ce créneau, choisissez une place libre.");
                return;
            }

            DialogResult retour;
            using (var frm = new FrmReservation(place.PlaceId, _dateRecherche, _debutRecherche, _finRecherche))
                retour = frm.ShowDialog(this);

            // La session a pu expirer pendant que la fenêtre était ouverte :
            // dans ce cas tout est déjà fermé, on ne touche plus à rien.
            if (IsDisposed || !SessionCourante.Instance.EstValide())
                return;

            // Réservation faite, ou conflit avec retour demandé à la liste :
            // dans les deux cas on rafraîchit pour montrer l'état réel.
            if (retour == DialogResult.OK || retour == DialogResult.Retry)
                BtnRechercher_Click(this, EventArgs.Empty);
        }

        /// <summary>Double-clic sur une place libre = raccourci vers "Réserver".</summary>
        private void dgvPlaces_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && btnReserver.Visible && btnReserver.Enabled)
                BtnReserver_Click(sender, EventArgs.Empty);
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private DisponibilitePlace PlaceSelectionnee()
        {
            return dgvPlaces.SelectedRows.Count > 0
                ? dgvPlaces.SelectedRows[0].Tag as DisponibilitePlace
                : null;
        }

        private void MettreAJourBoutonReserver()
        {
            var place = PlaceSelectionnee();
            btnReserver.Enabled = place != null && !place.Occupee;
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
