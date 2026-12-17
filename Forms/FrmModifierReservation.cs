using System;
using System.Globalization;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT3 (BF-23 V + C) : changer la date et les heures d'une réservation
    /// (même place). Pré-remplie avec le créneau actuel.
    /// DialogResult.OK = modification enregistrée.
    /// Seul l'id de la réservation part d'ici : l'utilisateur est lu dans la
    /// session par le contrôleur, et le service vérifie qu'il en est le propriétaire.
    /// </summary>
    public partial class FrmModifierReservation : Form
    {
        private readonly PlaceController  _placeController;
        private readonly ReservationPlace _reservation;

        public FrmModifierReservation(ReservationPlace reservation)
        {
            InitializeComponent();
            _placeController = new PlaceController();
            _reservation     = reservation ?? throw new ArgumentNullException("reservation");
        }

        private void FrmModifierReservation_Load(object sender, EventArgs e)
        {
            if (!GestionnaireSession.VerifierAccesFormulaire(this, MatriceRoles.MesReservations))
                return;

            lblPlace.Text = string.Format(
                "{0} - place {1}{2}Créneau actuel : le {3:dd/MM/yyyy} de {4:hh\\:mm} à {5:hh\\:mm}",
                _reservation.NomSalle, _reservation.NumeroPlace, Environment.NewLine,
                _reservation.Date, _reservation.HeureDebut, _reservation.HeureFin);

            lblRegles.Text = string.Format(
                "Ouverture : {0:hh\\:mm} - {1:hh\\:mm}  ·  Durée maximale : {2} h.",
                ReglesReservation.HeureOuverture,
                ReglesReservation.HeureFermeture,
                ReglesReservation.DureeMaximale.TotalHours.ToString("0.##", CultureInfo.CurrentCulture));

            dtpDate.MinDate = DateTime.Today;
            dtpDate.Value   = _reservation.Date < DateTime.Today ? DateTime.Today : _reservation.Date;
            dtpDebut.Value  = DateTime.Today + _reservation.HeureDebut;
            dtpFin.Value    = DateTime.Today + _reservation.HeureFin;
        }

        /// <summary>
        /// Le contrôleur revalide le créneau (horaires, durée, date) puis le service
        /// refait le contrôle de chevauchement en ignorant cette réservation.
        /// </summary>
        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            btnEnregistrer.Enabled = false;
            Cursor = Cursors.WaitCursor;
            (bool Succes, bool Conflit, string Message) resultat;
            try
            {
                resultat = _placeController.ModifierReservation(
                    _reservation.Id,
                    dtpDate.Value.Date,
                    dtpDebut.Value.TimeOfDay,
                    dtpFin.Value.TimeOfDay);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnEnregistrer.Enabled = true;
            }

            if (resultat.Succes)
            {
                MessageBox.Show(resultat.Message, "Réservation modifiée",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            if (GestionnaireSession.RedirigerSiSessionExpiree(this))
                return;

            // Conflit (BF-22) : même message clair qu'au Sprint 2, l'étudiant
            // peut choisir un autre créneau sans fermer la fenêtre.
            lblMessage.Text = resultat.Conflit
                ? resultat.Message + " Choisissez un autre créneau."
                : resultat.Message;
        }
    }
}
