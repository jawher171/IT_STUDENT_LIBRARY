using System;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// Formulaire de saisie du code de vérification 2FA (A-2 V, A-3 V).
    /// Le délai de 30 s entre deux envois est géré par un Timer dans ce formulaire,
    /// sans colonne supplémentaire en base (hypothèse A-RESEND-DELAY).
    /// </summary>
    public partial class FrmCode : Form
    {
        private readonly AuthController _authController;
        private readonly int            _utilisateurId;
        private readonly Timer          _timerRenvoi;
        private int                     _secondesRestantes;
        private const int               DelaiRenvoi = 30; // secondes

        public FrmCode(int utilisateurId)
        {
            InitializeComponent();
            _utilisateurId = utilisateurId;
            _authController = new AuthController();

            _timerRenvoi          = new Timer();
            _timerRenvoi.Interval = 1000; // 1 seconde
            _timerRenvoi.Tick    += TimerRenvoi_Tick;
        }

        // ----------------------------------------------------------------
        //  Événements de formulaire
        // ----------------------------------------------------------------

        private void FrmCode_Load(object sender, EventArgs e)
        {
            txtCode.Focus();
            DemarrerDelaiRenvoi();
        }

        private void FrmCode_FormClosed(object sender, FormClosedEventArgs e)
        {
            _timerRenvoi.Stop();
            _timerRenvoi.Dispose();
        }

        // ----------------------------------------------------------------
        //  A-2 : validation du code
        // ----------------------------------------------------------------

        private void btnValider_Click(object sender, EventArgs e)
        {
            MasquerErreur();

            var resultat = _authController.ValiderCode(_utilisateurId, txtCode.Text);

            if (!resultat.Succes)
            {
                AfficherErreur(resultat.Message);
                txtCode.Clear();
                txtCode.Focus();
                return;
            }

            // Session ouverte — fermer ce formulaire ; FrmConnexion ouvrira FrmPrincipal
            _timerRenvoi.Stop();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // ----------------------------------------------------------------
        //  A-3 : renvoi du code
        // ----------------------------------------------------------------

        private void btnRenvoyer_Click(object sender, EventArgs e)
        {
            MasquerErreur();
            btnRenvoyer.Enabled = false;

            var resultat = _authController.RenvoyerCode(_utilisateurId);

            if (!resultat.Succes)
            {
                AfficherErreur(resultat.Message);
                btnRenvoyer.Enabled = true;
                return;
            }

            lblInfoRenvoi.Text    = resultat.Message;
            lblInfoRenvoi.Visible = true;
            txtCode.Clear();
            txtCode.Focus();

            DemarrerDelaiRenvoi();
        }

        // ----------------------------------------------------------------
        //  Timer : délai entre deux renvois (30 s, A-3 V)
        // ----------------------------------------------------------------

        private void DemarrerDelaiRenvoi()
        {
            _secondesRestantes  = DelaiRenvoi;
            btnRenvoyer.Enabled = false;
            MettreAJourBoutonRenvoi();
            _timerRenvoi.Start();
        }

        private void TimerRenvoi_Tick(object sender, EventArgs e)
        {
            _secondesRestantes--;
            MettreAJourBoutonRenvoi();

            if (_secondesRestantes <= 0)
            {
                _timerRenvoi.Stop();
                btnRenvoyer.Enabled = true;
                btnRenvoyer.Text    = "Renvoyer le code";
            }
        }

        private void MettreAJourBoutonRenvoi()
        {
            if (_secondesRestantes > 0)
                btnRenvoyer.Text = string.Format("Renvoyer le code ({0} s)", _secondesRestantes);
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private void AfficherErreur(string message)
        {
            lblErreur.Text    = message;
            lblErreur.Visible = true;
        }

        private void MasquerErreur()
        {
            lblErreur.Visible    = false;
            lblInfoRenvoi.Visible = false;
        }

        /// <summary>Autoriser uniquement les chiffres dans le champ code.</summary>
        private void txtCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }
    }
}
