using System;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// Formulaire de connexion : saisie de l'identifiant et du mot de passe (BF-02 V).
    /// Les règles de mot de passe sont affichées sous le champ (BF-03 V).
    /// La logique métier est exclusivement dans AuthController.
    /// </summary>
    public partial class FrmConnexion : Form
    {
        private readonly AuthController _authController;

        public FrmConnexion()
        {
            InitializeComponent();
            _authController = new AuthController();
        }

    
        //  Événements
        

        private void FrmConnexion_Load(object sender, EventArgs e)
        {
            txtIdentifiant.Focus();
        }

        /// <summary>
        /// Bouton « Se connecter » : valide les identifiants et, en cas de succès,
        /// ouvre FrmCode pour la saisie du code 2FA.
        /// </summary>
        private void btnConnecter_Click(object sender, EventArgs e)
        {
            MasquerErreur();

            var resultat = _authController.SeConnecter(
                txtIdentifiant.Text,
                txtMotDePasse.Text);

            if (!resultat.Succes)
            {
                AfficherErreur(resultat.Message);
                return;
            }

            // Ouvrir le formulaire de saisie du code 2FA
            using (var frmCode = new FrmCode(resultat.UtilisateurId))
            {
                frmCode.ShowDialog(this);

                // Si la session est ouverte après la saisie du code
                if (Models.SessionCourante.Instance.EstValide())
                {
                    // SPRINT2 : on nettoie l'écran avant de le cacher, pour qu'au
                    // retour (déconnexion) il ne reste ni mot de passe ni ancien message.
                    txtMotDePasse.Clear();
                    MasquerErreur();

                    var frmPrincipal = new FrmPrincipal();
                    frmPrincipal.Show();
                    this.Hide();
                }
            }
        }

        /// <summary>Ferme l'application si l'utilisateur quitte la connexion.</summary>
        private void FrmConnexion_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!Models.SessionCourante.Instance.EstValide())
                Application.Exit();
        }

    
        //  Affichage des règles du mot de passe sous le champ (BF-03 V)
    

        private void txtMotDePasse_TextChanged(object sender, EventArgs e)
        {
            string mdp = txtMotDePasse.Text;
            bool ok8   = Services.PasswordPolicy.ContientAuMoins8Caracteres(mdp);
            bool okMaj = Services.PasswordPolicy.ContientMajuscule(mdp);
            bool okNum = Services.PasswordPolicy.ContientChiffre(mdp);

            lblRegle8.ForeColor       = ok8   ? System.Drawing.Color.Green : System.Drawing.Color.Gray;
            lblRegleMaj.ForeColor     = okMaj ? System.Drawing.Color.Green : System.Drawing.Color.Gray;
            lblRegleChiffre.ForeColor = okNum ? System.Drawing.Color.Green : System.Drawing.Color.Gray;
        }

    
        //  SPRINT2 (BF-11) : retour après déconnexion ou expiration
    

        /// <summary>
        /// SPRINT2 (BF-11) : remet l'écran de connexion à zéro et l'affiche,
        /// avec un petit message pour expliquer pourquoi on est revenu ici
        /// ("Session expirée", "Vous êtes déconnecté"...).
        /// On vide aussi le mot de passe : il ne doit jamais rester à l'écran.
        /// </summary>
        public void PreparerNouvelleConnexion(string message)
        {
            txtMotDePasse.Clear();
            txtIdentifiant.Clear();

            if (string.IsNullOrWhiteSpace(message))
                MasquerErreur();
            else
                AfficherErreur(message);

            Show();
            Activate();
            txtIdentifiant.Focus();
        }

    
        //  Helpers
        

        private void AfficherErreur(string message)
        {
            lblErreur.Text    = message;
            lblErreur.Visible = true;
        }

        private void MasquerErreur()
        {
            lblErreur.Visible = false;
        }
    }
}
