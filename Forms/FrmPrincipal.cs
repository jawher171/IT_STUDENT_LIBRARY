using System;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// Formulaire principal affiché après authentification réussie (NF-05 V).
    /// Le menu s'adapte au rôle de l'utilisateur connecté.
    /// Les entrées des sprints suivants sont présentes mais désactivées.
    /// </summary>
    public partial class FrmPrincipal : Form
    {
        private readonly AuthController _authController;

        public FrmPrincipal()
        {
            InitializeComponent();
            _authController = new AuthController();
        }

        // ----------------------------------------------------------------
        //  Chargement
        // ----------------------------------------------------------------

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            if (!SessionCourante.Instance.EstValide())
            {
                MessageBox.Show("Session invalide. Veuillez vous reconnecter.",
                    "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            AdapterMenuAuRole();
            lblBienvenue.Text = string.Format(
                "Bienvenue, {0}  ({1})",
                SessionCourante.Instance.Nom,
                SessionCourante.Instance.Role);
        }

        // ----------------------------------------------------------------
        //  NF-05 V : adaptation du menu au rôle
        // ----------------------------------------------------------------

        private void AdapterMenuAuRole()
        {
            Role role = SessionCourante.Instance.Role;

            // Créer un compte : Administrateur uniquement
            tsmiCreerCompte.Visible = (role == Role.Administrateur);
            tsmiCreerCompte.Enabled = (role == Role.Administrateur);

            // Entrées Sprint 2+ : toujours désactivées (placeholders)
            tsmiGererLivres.Enabled       = false;
            tsmiGererEmplacement.Enabled  = false;
            tsmiGererEmprunts.Enabled     = false;
            tsmiGererReservations.Enabled = false;
            tsmiTableauBord.Enabled       = false;
        }

        // ----------------------------------------------------------------
        //  Événements de menu
        // ----------------------------------------------------------------

        private void tsmiCreerCompte_Click(object sender, EventArgs e)
        {
            // Vérification de rôle avant d'ouvrir le formulaire (NF-05 C)
            var acces = _authController.VerifierAcces(Role.Administrateur);
            if (!acces.Autorise)
            {
                MessageBox.Show(acces.Message, "Accès refusé",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new FrmCreationCompte())
                frm.ShowDialog(this);
        }

        private void tsmiDeconnexion_Click(object sender, EventArgs e)
        {
            SessionCourante.Instance.Fermer();
            var frmConnexion = new FrmConnexion();
            frmConnexion.Show();
            this.Close();
        }

        private void tsmiQuitter_Click(object sender, EventArgs e)
        {
            SessionCourante.Instance.Fermer();
            Application.Exit();
        }

        // Entrées désactivées Sprint 2+ (ne rien faire)
        private void tsmiGererLivres_Click(object sender, EventArgs e) { }
        private void tsmiGererEmplacement_Click(object sender, EventArgs e) { }
        private void tsmiGererEmprunts_Click(object sender, EventArgs e) { }
        private void tsmiGererReservations_Click(object sender, EventArgs e) { }
        private void tsmiTableauBord_Click(object sender, EventArgs e) { }
    }
}
