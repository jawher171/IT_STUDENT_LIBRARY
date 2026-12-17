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
    /// </summary>
    public partial class FrmMesReservations : Form
    {
        private readonly PlaceController _placeController;
        private List<ReservationPlace>   _reservations = new List<ReservationPlace>();

        public FrmMesReservations()
        {
            InitializeComponent();
            _placeController = new PlaceController();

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
