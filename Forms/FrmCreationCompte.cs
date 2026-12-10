using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// Formulaire de création de compte (BF-01 V).
    /// Réservé à l'Administrateur. Les identifiants sont envoyés par e-mail
    /// à l'utilisateur et ne sont jamais affichés à l'écran.
    /// </summary>
    public partial class FrmCreationCompte : Form
    {
        private readonly CompteController _compteController;

        public FrmCreationCompte()
        {
            InitializeComponent();
            _compteController = new CompteController();
        }

        // ----------------------------------------------------------------
        //  Événements
        // ----------------------------------------------------------------

        private void FrmCreationCompte_Load(object sender, EventArgs e)
        {
            // Pré-remplir la liste des rôles
            cboRole.Items.Clear();
            cboRole.Items.Add("Etudiant");
            cboRole.Items.Add("Bibliothecaire");
            cboRole.Items.Add("Administrateur");
            cboRole.SelectedIndex = 0;

            txtNom.Focus();
        }

        // NEW MODIFICATION : Appel asynchrone à CreerCompte, désactivation du bouton pendant l'envoi et suppression de l'affichage du mot de passe
        private async void btnCreer_Click(object sender, EventArgs e)
        {
            MasquerErreur();

            string nom       = txtNom.Text;
            string email     = txtEmail.Text;
            string matricule = txtMatricule.Text;
            string roleStr   = cboRole.SelectedItem?.ToString();

            btnCreer.Enabled = false;
            this.UseWaitCursor = true;

            try
            {
                var resultat = await Task.Run(() =>
                    _compteController.CreerCompte(nom, email, matricule, roleStr));

                if (!resultat.Succes)
                {
                    AfficherErreur(resultat.Message);
                    return;
                }

                MessageBox.Show(
                    resultat.Message,
                    "Compte créé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ViderFormulaire();
            }
            finally
            {
                this.UseWaitCursor = false;
                btnCreer.Enabled = true;
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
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
            lblErreur.Visible = false;
        }

        private void ViderFormulaire()
        {
            txtNom.Clear();
            txtEmail.Clear();
            txtMatricule.Clear();
            cboRole.SelectedIndex = 0;
            MasquerErreur();
            txtNom.Focus();
        }
    }
}
