using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT2 (BF-21 V + C, BF-22) : réservation d'une place par un étudiant.
    /// Deux façons d'arriver ici :
    ///   - depuis FrmPlaces : la place et le créneau sont déjà remplis ;
    ///   - depuis le menu "Réserver une place" : l'étudiant choisit tout lui-même.
    /// Résultats possibles (DialogResult) :
    ///   OK     = réservation enregistrée ;
    ///   Retry  = conflit, l'étudiant veut revenir à la liste des places ;
    ///   Cancel = fermé sans réserver.
    /// </summary>
    public partial class FrmReservation : Form
    {
        private readonly PlaceController _placeController;

        // Valeurs de départ quand on vient de la liste des places (sinon null).
        private readonly int?      _placeIdInitiale;
        private readonly DateTime? _dateInitiale;
        private readonly TimeSpan? _debutInitial;
        private readonly TimeSpan? _finInitiale;

        /// <summary>Ouverture depuis le menu : rien n'est pré-rempli.</summary>
        public FrmReservation()
        {
            InitializeComponent();
            _placeController = new PlaceController();
        }

        /// <summary>Ouverture depuis FrmPlaces : place et créneau pré-remplis.</summary>
        public FrmReservation(int placeId, DateTime date, TimeSpan debut, TimeSpan fin)
            : this()
        {
            _placeIdInitiale = placeId;
            _dateInitiale    = date;
            _debutInitial    = debut;
            _finInitiale     = fin;
        }

        // ----------------------------------------------------------------
        //  Chargement
        // ----------------------------------------------------------------

        private void FrmReservation_Load(object sender, EventArgs e)
        {
            // SPRINT2 (NF-05) : seul un étudiant réserve une place.
            if (!GestionnaireSession.VerifierAccesFormulaire(this, Role.Etudiant))
                return;

            // On affiche les règles en clair pour que l'étudiant ne soit pas surpris.
            lblRegles.Text = string.Format(
                "Ouverture : {0:hh\\:mm} - {1:hh\\:mm}  ·  Durée maximale : {2} h.",
                ReglesReservation.HeureOuverture,
                ReglesReservation.HeureFermeture,
                ReglesReservation.DureeMaximale.TotalHours.ToString("0.##", CultureInfo.CurrentCulture));

            dtpDate.MinDate = DateTime.Today;

            ChargerPlaces();
            RemplirCreneau();
        }

        /// <summary>Remplit la liste avec les places réservables (place + salle actives).</summary>
        private void ChargerPlaces()
        {
            var resultat = _placeController.ListerPlacesReservables();
            if (!resultat.Succes)
            {
                AfficherErreur(resultat.Message);
                btnReserver.Enabled = false;
                return;
            }

            cboPlace.Items.Clear();
            foreach (Place p in resultat.Places)
                cboPlace.Items.Add(p);

            if (cboPlace.Items.Count == 0)
            {
                AfficherErreur("Aucune place n'est disponible à la réservation pour le moment.");
                btnReserver.Enabled = false;
                return;
            }

            // Place choisie dans la liste précédente, sinon la première.
            Place aSelectionner = _placeIdInitiale.HasValue
                ? cboPlace.Items.OfType<Place>().FirstOrDefault(p => p.Id == _placeIdInitiale.Value)
                : null;

            if (aSelectionner != null)
                cboPlace.SelectedItem = aSelectionner;
            else
                cboPlace.SelectedIndex = 0;
        }

        private void RemplirCreneau()
        {
            DateTime date  = _dateInitiale ?? DateTime.Today;
            TimeSpan debut = _debutInitial ?? ReglesReservation.HeureOuverture;
            TimeSpan fin   = _finInitiale  ?? debut + TimeSpan.FromHours(1);

            // La date minimale du contrôle est aujourd'hui : on ne force pas une
            // date passée dedans (ça lèverait une exception).
            dtpDate.Value  = date < DateTime.Today ? DateTime.Today : date;
            dtpDebut.Value = DateTime.Today + debut;
            dtpFin.Value   = DateTime.Today + fin;
        }

        // ----------------------------------------------------------------
        //  SPRINT2 (BF-21 / BF-22 C) : bouton Réserver
        // ----------------------------------------------------------------

        /// <summary>
        /// Envoie la demande au contrôleur. C'est lui qui valide le créneau
        /// (horaires, durée, date) et qui prend l'id de l'utilisateur dans la
        /// session : le formulaire ne transmet jamais d'id utilisateur.
        /// </summary>
        private void BtnReserver_Click(object sender, EventArgs e)
        {
            MasquerErreur();

            var place = cboPlace.SelectedItem as Place;
            if (place == null)
            {
                AfficherErreur("Veuillez choisir une place.");
                return;
            }

            btnReserver.Enabled = false;
            Cursor = Cursors.WaitCursor;
            (bool Succes, bool Conflit, string Message) resultat;
            try
            {
                resultat = _placeController.ReserverPlace(
                    place.Id,
                    dtpDate.Value.Date,
                    dtpDebut.Value.TimeOfDay,
                    dtpFin.Value.TimeOfDay);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnReserver.Enabled = true;
            }

            if (resultat.Succes)
            {
                MessageBox.Show(resultat.Message, "Réservation confirmée",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            if (resultat.Conflit)
            {
                // SPRINT2 (BF-22) : quelqu'un a été plus rapide. On le dit clairement
                // et on propose de revenir à la liste pour choisir une autre place.
                var choix = MessageBox.Show(
                    resultat.Message + Environment.NewLine + Environment.NewLine +
                    "Voulez-vous revenir à la liste des places disponibles ?",
                    "Place déjà réservée",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (choix == DialogResult.Yes)
                {
                    DialogResult = DialogResult.Retry;
                    Close();
                    return;
                }
            }

            AfficherErreur(resultat.Message);
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private void AfficherErreur(string message)
        {
            // Si l'erreur vient d'une session expirée, retour direct à la connexion.
            if (GestionnaireSession.RedirigerSiSessionExpiree(this))
                return;

            lblMessage.Text = message;
        }

        private void MasquerErreur()
        {
            lblMessage.Text = "";
        }
    }
}
