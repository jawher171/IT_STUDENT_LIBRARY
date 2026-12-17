using System;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT3 (BF-34 V + C) : écran du bibliothécaire.
    ///   - Prêt : matricule + code de l'exemplaire, bouton "Prêter" ;
    ///   - Retour : code de l'exemplaire, bouton "Retour" ;
    ///   - grille des prêts en cours (les retards en rouge).
    /// Entrée dans un champ code = valider (pratique avec une douchette).
    /// </summary>
    public partial class FrmPrets : Form
    {
        private readonly PretController _pretController;

        public FrmPrets()
        {
            InitializeComponent();
            _pretController = new PretController();

            StyleGrille.Configurer(dgvPrets);
            StyleGrille.AjouterColonne(dgvPrets, "colCode",       "Exemplaire",   90);
            StyleGrille.AjouterColonne(dgvPrets, "colTitre",      "Titre",       220);
            StyleGrille.AjouterColonne(dgvPrets, "colMatricule",  "Matricule",    90);
            StyleGrille.AjouterColonne(dgvPrets, "colNom",        "Emprunteur",  140);
            StyleGrille.AjouterColonne(dgvPrets, "colEmprunt",    "Emprunté le",  90);
            StyleGrille.AjouterColonne(dgvPrets, "colRetour",     "Retour prévu", 90);
        }

        private void FrmPrets_Load(object sender, EventArgs e)
        {
            // SPRINT3 (NF-05) : écran réservé au bibliothécaire.
            if (!GestionnaireSession.VerifierAccesFormulaire(this, MatriceRoles.PretsRetours))
                return;

            lblDureePret.Text = string.Format(
                "Durée du prêt : {0} jours (retour prévu le {1:dd/MM/yyyy}).",
                ReglesPret.DureePretJours, ReglesPret.CalculerDateRetourPrevue(DateTime.Today));

            ChargerPretsActifs();
            txtMatricule.Focus();
        }

        // ----------------------------------------------------------------
        //  SPRINT3 (BF-34 C) : prêt
        // ----------------------------------------------------------------

        /// <summary>
        /// Le contrôleur revérifie tout : rôle, matricule (existe, compte actif),
        /// code (existe, exemplaire disponible) ; prêt + statut en une transaction.
        /// </summary>
        private void BtnPreter_Click(object sender, EventArgs e)
        {
            var resultat = Executer(btnPreter,
                () => _pretController.EnregistrerPret(txtMatricule.Text, txtCodePret.Text));

            AfficherResultat(resultat);
            if (resultat.Succes)
            {
                txtCodePret.Clear();
                ChargerPretsActifs();
                txtCodePret.Focus(); // même emprunteur, livre suivant
            }
        }

        private void txtCodePret_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnPreter_Click(sender, EventArgs.Empty);
            }
        }

        // ----------------------------------------------------------------
        //  SPRINT3 (BF-34 C) : retour
        // ----------------------------------------------------------------

        private void BtnRetour_Click(object sender, EventArgs e)
        {
            var resultat = Executer(btnRetour,
                () => _pretController.EnregistrerRetour(txtCodeRetour.Text));

            AfficherResultat(resultat);
            if (resultat.Succes)
            {
                txtCodeRetour.Clear();
                ChargerPretsActifs();
                txtCodeRetour.Focus();
            }
        }

        private void txtCodeRetour_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnRetour_Click(sender, EventArgs.Empty);
            }
        }

        /// <summary>Double-clic sur un prêt en cours : son code passe dans la zone Retour.</summary>
        private void dgvPrets_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var pret = dgvPrets.Rows[e.RowIndex].Tag as Pret;
            if (pret == null) return;

            txtCodeRetour.Text = pret.CodeExemplaire;
            txtCodeRetour.Focus();
        }

        // ----------------------------------------------------------------
        //  Prêts en cours
        // ----------------------------------------------------------------

        private void BtnActualiser_Click(object sender, EventArgs e)
        {
            ChargerPretsActifs();
        }

        private void ChargerPretsActifs()
        {
            var resultat = _pretController.ListerPretsActifs();
            dgvPrets.Rows.Clear();

            if (!resultat.Succes)
            {
                AfficherErreur(resultat.Message);
                return;
            }

            int enRetard = 0;
            foreach (Pret p in resultat.Prets)
            {
                int i = dgvPrets.Rows.Add(p.CodeExemplaire, p.TitreLivre, p.MatriculeUtilisateur,
                    p.NomUtilisateur, p.DateEmprunt.ToString("dd/MM/yyyy"), p.DateRetourPrevue.ToString("dd/MM/yyyy"));
                DataGridViewRow ligne = dgvPrets.Rows[i];
                ligne.Tag = p;

                if (p.EstEnRetard(DateTime.Today))
                {
                    enRetard++;
                    ligne.Cells["colRetour"].Style.BackColor = StyleGrille.FondOccupe;
                    ligne.Cells["colRetour"].Style.ForeColor = StyleGrille.TexteOccupe;
                }
            }
            dgvPrets.ClearSelection();

            lblEnCours.Text = string.Format("Prêts en cours : {0}{1}", resultat.Prets.Count,
                enRetard > 0 ? string.Format(" (dont {0} en retard)", enRetard) : "");
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        /// <summary>Désactive le bouton et met le curseur d'attente pendant l'appel.</summary>
        private (bool Succes, string Message) Executer(Button bouton, Func<(bool Succes, string Message)> action)
        {
            bouton.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                return action();
            }
            finally
            {
                Cursor = Cursors.Default;
                bouton.Enabled = true;
            }
        }

        private void AfficherResultat((bool Succes, string Message) resultat)
        {
            if (resultat.Succes)
            {
                lblMessage.ForeColor = StyleGrille.TexteLibre;
                lblMessage.Text      = resultat.Message;
            }
            else
            {
                AfficherErreur(resultat.Message);
            }
        }

        private void AfficherErreur(string message)
        {
            if (GestionnaireSession.RedirigerSiSessionExpiree(this))
                return;

            lblMessage.ForeColor = System.Drawing.Color.Red;
            lblMessage.Text      = message;
        }
    }
}
