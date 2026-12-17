using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT3 (BF-23 V + C) : réservations de places de l'étudiant connecté,
    /// avec "Modifier" et "Annuler". Seules les réservations actives dont le
    /// créneau n'a pas commencé sont modifiables. Les autres (passées, en cours,
    /// annulées) restent visibles en gris si on coche la case, sans action.
    /// Le contrôleur et le service revérifient tout (propriétaire = utilisateur
    /// de la session, statut, créneau pas commencé).
    /// SPRINT4 (BF-33 V + C) : onglet "Livres" avec les réservations de livres
    /// (titre, statut, position dans la file) et un bouton "Annuler", actif
    /// seulement pour une réservation active (EnAttente ou Attribuée).
    /// </summary>
    public partial class FrmMesReservations : Form
    {
        private readonly PlaceController       _placeController;
        private readonly ReservationController _reservationController;          // SPRINT4
        private List<ReservationPlace>         _reservations = new List<ReservationPlace>();
        private List<ReservationLivre>         _reservationsLivres = new List<ReservationLivre>(); // SPRINT4

        public FrmMesReservations()
        {
            InitializeComponent();
            _placeController       = new PlaceController();
            _reservationController = new ReservationController();

            // SPRINT4 (BF-33) : grille des réservations de livres.
            StyleGrille.Configurer(dgvLivres);
            StyleGrille.AjouterColonne(dgvLivres, "colTitre",    "Titre",               260);
            StyleGrille.AjouterColonne(dgvLivres, "colDemande",  "Demandée le",          110);
            StyleGrille.AjouterColonne(dgvLivres, "colStatutL",  "Statut",               110);
            StyleGrille.AjouterColonne(dgvLivres, "colPosition", "Position dans la file", 120);

            StyleGrille.Configurer(dgvReservations);
            StyleGrille.AjouterColonne(dgvReservations, "colDate",   "Date",   90);
            StyleGrille.AjouterColonne(dgvReservations, "colSalle",  "Salle", 180);
            StyleGrille.AjouterColonne(dgvReservations, "colPlace",  "Place",  70);
            StyleGrille.AjouterColonne(dgvReservations, "colDebut",  "Début",  70);
            StyleGrille.AjouterColonne(dgvReservations, "colFin",    "Fin",    70);
            StyleGrille.AjouterColonne(dgvReservations, "colStatut", "Statut", 110);
        }

        private void FrmMesReservations_Load(object sender, EventArgs e)
        {
            // SPRINT3 (NF-05) : réservé à l'étudiant.
            if (!GestionnaireSession.VerifierAccesFormulaire(this, MatriceRoles.MesReservations))
                return;

            ChargerReservations();
            ChargerReservationsLivres();   // SPRINT4 (BF-33)
        }

        /// <summary>SPRINT4 : le message du bas suit l'onglet affiché.</summary>
        private void tabReservations_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabReservations.SelectedTab == tabLivres)
                RemplirGrilleLivres();
            else
                RemplirGrille();
        }

        // ----------------------------------------------------------------
        //  Liste
        // ----------------------------------------------------------------

        private void ChargerReservations()
        {
            var resultat = _placeController.ListerMesReservations();
            if (!resultat.Succes)
            {
                AfficherErreur(resultat.Message);
                _reservations = new List<ReservationPlace>();
            }
            else
            {
                _reservations = resultat.Reservations;
            }
            RemplirGrille();
        }

        /// <summary>
        /// Les réservations modifiables d'abord (de la plus proche à la plus
        /// lointaine), puis l'historique (de la plus récente à la plus ancienne).
        /// </summary>
        private void RemplirGrille()
        {
            DateTime maintenant = DateTime.Now;

            var modifiables = _reservations
                .Where(r => r.EstModifiable(maintenant))
                .OrderBy(r => r.Date).ThenBy(r => r.HeureDebut);

            var historique = chkHistorique.Checked
                ? _reservations.Where(r => !r.EstModifiable(maintenant))
                               .OrderByDescending(r => r.Date).ThenByDescending(r => r.HeureDebut)
                : Enumerable.Empty<ReservationPlace>();

            dgvReservations.Rows.Clear();
            foreach (ReservationPlace r in modifiables.Concat(historique))
            {
                int i = dgvReservations.Rows.Add(
                    r.Date.ToString("dd/MM/yyyy"), r.NomSalle, r.NumeroPlace,
                    r.HeureDebut.ToString(@"hh\:mm"), r.HeureFin.ToString(@"hh\:mm"),
                    LibelleStatut(r, maintenant));
                DataGridViewRow ligne = dgvReservations.Rows[i];
                ligne.Tag = r;

                if (!r.EstModifiable(maintenant))
                    StyleGrille.GriserLigne(ligne);
            }
            dgvReservations.ClearSelection();
            MettreAJourBoutons();

            // SPRINT4 : le message du bas ne concerne que l'onglet affiché.
            if (tabReservations.SelectedTab != tabPlaces)
                return;

            int nb = _reservations.Count(r => r.EstModifiable(maintenant));
            if (nb == 0)
                AfficherInfo("Vous n'avez aucune réservation à venir.");
            else
                AfficherInfo(string.Format("{0} réservation(s) à venir. Sélectionnez-en une pour la modifier ou l'annuler.", nb));
        }

        private static string LibelleStatut(ReservationPlace r, DateTime maintenant)
        {
            if (r.Statut != ReservationPlace.StatutActive)
                return r.Statut;                      // "Annulée"
            if (r.Date.Date + r.HeureFin <= maintenant)
                return "Passée";
            if (r.Date.Date + r.HeureDebut <= maintenant)
                return "En cours";
            return "À venir";
        }

        private void chkHistorique_CheckedChanged(object sender, EventArgs e)
        {
            RemplirGrille();
        }

        private void dgvReservations_SelectionChanged(object sender, EventArgs e)
        {
            MettreAJourBoutons();
        }

        private void MettreAJourBoutons()
        {
            ReservationPlace r = ReservationSelectionnee();
            bool possible = r != null && r.EstModifiable(DateTime.Now);
            btnModifier.Enabled = possible;
            btnAnnuler.Enabled  = possible;
        }

        // ----------------------------------------------------------------
        //  SPRINT3 (BF-23 C) : modifier / annuler
        // ----------------------------------------------------------------

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            ReservationPlace r = ReservationSelectionnee();
            if (r == null)
            {
                AfficherErreur("Sélectionnez d'abord une réservation.");
                return;
            }

            DialogResult retour;
            using (var frm = new FrmModifierReservation(r))
                retour = frm.ShowDialog(this);

            // La session a pu expirer pendant que la fenêtre était ouverte.
            if (IsDisposed || !SessionCourante.Instance.EstValide())
                return;

            if (retour == DialogResult.OK)
                ChargerReservations();
        }

        private void BtnAnnuler_Click(object sender, EventArgs e)
        {
            ReservationPlace r = ReservationSelectionnee();
            if (r == null)
            {
                AfficherErreur("Sélectionnez d'abord une réservation.");
                return;
            }

            var choix = MessageBox.Show(
                string.Format("Annuler votre réservation du {0:dd/MM/yyyy} de {1:hh\\:mm} à {2:hh\\:mm} ({3}, place {4}) ?",
                    r.Date, r.HeureDebut, r.HeureFin, r.NomSalle, r.NumeroPlace),
                "Annuler la réservation", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (choix != DialogResult.Yes)
                return;

            var resultat = _placeController.AnnulerReservation(r.Id);
            ChargerReservations();

            if (resultat.Succes)
                AfficherSucces(resultat.Message);
            else
                AfficherErreur(resultat.Message);
        }

        // ----------------------------------------------------------------
        //  SPRINT4 (BF-33) : réservations de livres
        // ----------------------------------------------------------------

        private void ChargerReservationsLivres()
        {
            var resultat = _reservationController.ListerMesReservationsLivres();
            if (!resultat.Succes)
            {
                AfficherErreur(resultat.Message);
                _reservationsLivres = new List<ReservationLivre>();
            }
            else
            {
                _reservationsLivres = resultat.Reservations;
            }
            RemplirGrilleLivres();
        }

        /// <summary>
        /// Les réservations actives d'abord (le service les renvoie déjà dans
        /// cet ordre), puis l'historique si la case est cochée (en gris).
        /// </summary>
        private void RemplirGrilleLivres()
        {
            dgvLivres.Rows.Clear();
            foreach (ReservationLivre r in _reservationsLivres)
            {
                if (!r.EstActive && !chkHistoriqueLivres.Checked)
                    continue;

                int i = dgvLivres.Rows.Add(
                    r.TitreLivre,
                    r.DateDemande.ToString("dd/MM/yyyy HH:mm"),
                    r.Statut,
                    r.EstEnAttente ? r.PositionFile.ToString() : "-");
                DataGridViewRow ligne = dgvLivres.Rows[i];
                ligne.Tag = r;

                if (!r.EstActive)
                {
                    StyleGrille.GriserLigne(ligne);
                }
                else if (r.EstAttribuee)
                {
                    ligne.Cells["colStatutL"].Style.BackColor = StyleGrille.FondLibre;
                    ligne.Cells["colStatutL"].Style.ForeColor = StyleGrille.TexteLibre;
                }
            }
            dgvLivres.ClearSelection();
            MettreAJourBoutonLivre();

            if (tabReservations.SelectedTab != tabLivres)
                return;

            int nbActives = _reservationsLivres.Count(r => r.EstActive);
            int nbAttribuees = _reservationsLivres.Count(r => r.EstAttribuee);
            if (nbActives == 0)
                AfficherInfo("Vous n'avez aucune réservation de livre en cours.");
            else
                AfficherInfo(string.Format(
                    "{0} réservation(s) de livre en cours, dont {1} attribuée(s) : l'exemplaire vous attend au comptoir de prêt.",
                    nbActives, nbAttribuees));
        }

        private void chkHistoriqueLivres_CheckedChanged(object sender, EventArgs e)
        {
            RemplirGrilleLivres();
        }

        private void dgvLivres_SelectionChanged(object sender, EventArgs e)
        {
            MettreAJourBoutonLivre();
        }

        private void MettreAJourBoutonLivre()
        {
            ReservationLivre r = ReservationLivreSelectionnee();
            btnAnnulerLivre.Enabled = r != null && r.EstActive;
        }

        private void BtnAnnulerLivre_Click(object sender, EventArgs e)
        {
            ReservationLivre r = ReservationLivreSelectionnee();
            if (r == null || !r.EstActive)
            {
                AfficherErreur("Sélectionnez d'abord une réservation en cours.");
                return;
            }

            var choix = MessageBox.Show(
                string.Format("Annuler votre réservation du livre « {0} » ?{1}", r.TitreLivre,
                    r.EstAttribuee ? "\nL'exemplaire mis de côté pour vous sera donné au suivant de la file." : ""),
                "Annuler la réservation", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (choix != DialogResult.Yes)
                return;

            btnAnnulerLivre.Enabled = false;
            var resultat = _reservationController.AnnulerReservationLivre(r.Id);
            ChargerReservationsLivres();

            if (resultat.Succes)
                AfficherSucces(resultat.Message);
            else
                AfficherErreur(resultat.Message);
        }

        private ReservationLivre ReservationLivreSelectionnee()
        {
            return dgvLivres.SelectedRows.Count > 0
                ? dgvLivres.SelectedRows[0].Tag as ReservationLivre
                : null;
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private ReservationPlace ReservationSelectionnee()
        {
            return dgvReservations.SelectedRows.Count > 0
                ? dgvReservations.SelectedRows[0].Tag as ReservationPlace
                : null;
        }

        private void AfficherInfo(string message)
        {
            lblInfo.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            lblInfo.Text      = message;
        }

        private void AfficherSucces(string message)
        {
            lblInfo.ForeColor = StyleGrille.TexteLibre;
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
