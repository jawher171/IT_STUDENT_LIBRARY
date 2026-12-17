using System;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT3 (BF-31 V + C) : fiche d'un livre (résumé, localisation et nombre
    /// d'exemplaires disponibles). Les données sont relues en base à chaque
    /// ouverture : la disponibilité reflète les derniers prêts et retours.
    /// SPRINT4 (BF-32 V + C) : bouton "Réserver" pour l'étudiant, et état de sa
    /// réservation ("attribuée" ou "en attente, position X"). Le bouton est
    /// grisé si l'étudiant a déjà une réservation active de ce livre ; le
    /// contrôleur et la base le refusent de toute façon (double clic compris).
    /// </summary>
    public partial class FrmFicheLivre : Form
    {
        private readonly LivreController       _livreController;
        private readonly ReservationController _reservationController;   // SPRINT4
        private readonly int                   _livreId;

        public FrmFicheLivre(int livreId)
        {
            InitializeComponent();
            _livreController       = new LivreController();
            _reservationController = new ReservationController();
            _livreId               = livreId;
        }

        private void FrmFicheLivre_Load(object sender, EventArgs e)
        {
            // SPRINT3 (NF-05) : session valide + rôle autorisé.
            if (!GestionnaireSession.VerifierAccesFormulaire(this, MatriceRoles.Catalogue))
                return;

            if (!ChargerFiche())
                return;

            // SPRINT4 (BF-32) : la réservation n'est proposée qu'à l'étudiant.
            btnReserver.Visible = MatriceRoles.Autorise(
                SessionCourante.Instance.Role, MatriceRoles.ReservationLivres);
            if (btnReserver.Visible)
                ChargerMaReservation();
        }

        /// <summary>Relit le livre en base et l'affiche. Faux si la fenêtre se ferme.</summary>
        private bool ChargerFiche()
        {
            var resultat = _livreController.ChargerFicheLivre(_livreId);
            if (!resultat.Succes)
            {
                // Session expirée : retour à la connexion. Sinon (livre supprimé
                // entre-temps, base injoignable...) : message puis fermeture.
                if (!GestionnaireSession.RedirigerSiSessionExpiree(this))
                {
                    MessageBox.Show(resultat.Message, "Fiche du livre",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BeginInvoke(new Action(Close));
                }
                return false;
            }

            Afficher(resultat.Livre);
            return true;
        }

        private void Afficher(Livre livre)
        {
            Text                 = "Fiche du livre - " + livre.Titre;
            lblTitreLivre.Text   = livre.Titre;
            lblAuteur.Text       = livre.Auteur;
            lblIsbn.Text         = string.IsNullOrEmpty(livre.ISBN) ? "(non renseigné)" : livre.ISBN;
            lblCategorie.Text    = livre.Categorie;
            lblLocalisation.Text = livre.Localisation;
            txtResume.Text       = string.IsNullOrEmpty(livre.Resume) ? "(Aucun résumé.)" : livre.Resume;

            // SPRINT3 (BF-31) : disponibilité calculée à partir des exemplaires.
            // SPRINT4 (D2) : un exemplaire "Réservé" n'est pas compté comme disponible.
            int disponibles = livre.NbExemplairesDisponibles();
            int total       = livre.NbExemplaires();

            lblDisponibilite.Text = total == 0
                ? "Aucun exemplaire n'est enregistré pour ce livre."
                : string.Format("{0} exemplaire(s) disponible(s) sur {1}", disponibles, total);

            bool dispo = disponibles > 0;
            lblDisponibilite.BackColor = dispo ? StyleGrille.FondLibre  : StyleGrille.FondOccupe;
            lblDisponibilite.ForeColor = dispo ? StyleGrille.TexteLibre : StyleGrille.TexteOccupe;
        }

        // ----------------------------------------------------------------
        //  SPRINT4 (BF-32) : réserver le livre
        // ----------------------------------------------------------------

        /// <summary>Affiche la réservation active de l'étudiant et règle le bouton.</summary>
        private void ChargerMaReservation()
        {
            var resultat = _reservationController.ChargerMaReservationActive(_livreId);
            if (!resultat.Succes)
            {
                btnReserver.Enabled = false;
                AfficherErreur(resultat.Message);
                return;
            }

            if (resultat.Reservation != null)
            {
                btnReserver.Enabled = false;
                AfficherInfo("Votre réservation : " + resultat.Reservation.LibelleEtat() + ".");
            }
            else
            {
                btnReserver.Enabled = true;
                lblReservation.Text = "";
            }
        }

        private void BtnReserver_Click(object sender, EventArgs e)
        {
            btnReserver.Enabled = false;   // évite le double clic pendant l'appel
            Cursor = Cursors.WaitCursor;
            (bool Succes, string Message, ReservationLivre Reservation) resultat;
            try
            {
                resultat = _reservationController.ReserverLivre(_livreId);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (!resultat.Succes)
            {
                AfficherErreur(resultat.Message);
                // Remet le bouton dans le bon état (grisé si une réservation existe).
                if (!IsDisposed && SessionCourante.Instance.EstValide())
                    btnReserver.Enabled = _reservationController.ChargerMaReservationActive(_livreId).Reservation == null;
                return;
            }

            // La disponibilité a changé (un exemplaire est peut-être "Réservé").
            if (!ChargerFiche())
                return;

            btnReserver.Enabled = false;
            AfficherSucces(resultat.Reservation.EstAttribuee
                ? "Réservation attribuée : un exemplaire est mis de côté pour vous."
                : string.Format("En attente, position {0} dans la file.", resultat.Reservation.PositionFile));
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private void AfficherInfo(string message)
        {
            lblReservation.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            lblReservation.Text      = message;
        }

        private void AfficherSucces(string message)
        {
            lblReservation.ForeColor = StyleGrille.TexteLibre;
            lblReservation.Text      = message;
        }

        private void AfficherErreur(string message)
        {
            if (GestionnaireSession.RedirigerSiSessionExpiree(this))
                return;

            lblReservation.ForeColor = System.Drawing.Color.Red;
            lblReservation.Text      = message;
        }
    }
}
