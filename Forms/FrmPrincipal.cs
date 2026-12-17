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
    /// SPRINT2 : ajout du menu "Places de révision", de "Se déconnecter" et du
    /// timer qui surveille l'inactivité (BF-11).
    /// SPRINT3 : catalogue, gestion des livres, prêts et "Mes réservations",
    /// selon MatriceRoles.
    /// SPRINT4 : menu Administration (gérer les utilisateurs, tableau de bord) ;
    /// "Mes réservations" couvre les places et les livres.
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
            // SPRINT2 : sans session valide on renvoie vers la connexion
            // (avant, la fenêtre se fermait et l'appli restait cachée en arrière-plan).
            if (!GestionnaireSession.VerifierAccesFormulaire(this,
                    Role.Etudiant, Role.Bibliothecaire, Role.Administrateur))
                return;

            AdapterMenuAuRole();
            lblBienvenue.Text = string.Format(
                "Bienvenue, {0}  ({1})",
                SessionCourante.Instance.Nom,
                SessionCourante.Instance.Role);

            // SPRINT2 (BF-11) : on commence à écouter souris + clavier pour toute
            // l'appli, et on vérifie toutes les 30 s si la session a expiré.
            GestionnaireSession.DemarrerSurveillance();
            timerInactivite.Start();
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

            // SPRINT2 : places de révision.
            // Consulter : tout le monde peut regarder les disponibilités.
            // Réserver  : uniquement l'étudiant (BF-21).
            // Gérer     : uniquement l'administrateur (BF-28).
            // Les fenêtres revérifient le rôle de leur côté : cacher l'entrée
            // n'est qu'un confort, pas une sécurité.
            tsmiConsulterPlaces.Visible   = true;
            tsmiReserverPlace.Visible     = (role == Role.Etudiant);
            tsmiGererSallesPlaces.Visible = (role == Role.Administrateur);
            tsmiSeparateurPlaces.Visible  = (role == Role.Administrateur);

            // SPRINT3 : les droits viennent tous de MatriceRoles (un seul endroit
            // à modifier). Cacher l'entrée n'est qu'un confort : chaque fenêtre et
            // chaque méthode de contrôleur revérifie le rôle (NF-05).
            bool catalogue       = MatriceRoles.Autorise(role, MatriceRoles.Catalogue);
            bool gestionLivres   = MatriceRoles.Autorise(role, MatriceRoles.GestionLivres);
            bool pretsRetours    = MatriceRoles.Autorise(role, MatriceRoles.PretsRetours);
            bool mesReservations = MatriceRoles.Autorise(role, MatriceRoles.MesReservations);

            tsmiCatalogue.Visible       = catalogue;
            tsmiGererLivres.Visible     = gestionLivres;
            tsmiBibliotheque.Visible    = catalogue || gestionLivres;
            tsmiMesReservations.Visible = mesReservations;
            tsmiGererEmprunts.Visible   = pretsRetours;
            tsmiEmprunts.Visible        = pretsRetours;

            // SPRINT4 : administration (BF-60, BF-61), selon MatriceRoles.
            bool gestionUtilisateurs = MatriceRoles.Autorise(role, MatriceRoles.GestionUtilisateurs);
            bool tableauDeBord       = MatriceRoles.Autorise(role, MatriceRoles.TableauDeBord);

            tsmiGererUtilisateurs.Visible = gestionUtilisateurs;
            tsmiTableauBord.Visible       = tableauDeBord;
            tsmiAdmin.Visible             = gestionUtilisateurs || tableauDeBord;
        }

        // ----------------------------------------------------------------
        //  Événements de menu
        // ----------------------------------------------------------------

        private void tsmiCreerCompte_Click(object sender, EventArgs e)
        {
            // Vérification de rôle avant d'ouvrir le formulaire (NF-05 C)
            if (!VerifierAvantOuverture(Role.Administrateur))
                return;

            using (var frm = new FrmCreationCompte())
                frm.ShowDialog(this);
        }

        /// <summary>SPRINT2 (BF-20) : consultation des places, ouverte à tous les rôles.</summary>
        private void tsmiConsulterPlaces_Click(object sender, EventArgs e)
        {
            if (!VerifierAvantOuverture(Role.Etudiant, Role.Bibliothecaire, Role.Administrateur))
                return;

            using (var frm = new FrmPlaces())
                frm.ShowDialog(this);
        }

        /// <summary>
        /// SPRINT2 (BF-21) : réservation directe depuis le menu (étudiant seulement).
        /// Si la place est déjà prise et que l'étudiant veut revoir la liste,
        /// on lui ouvre l'écran de consultation.
        /// </summary>
        private void tsmiReserverPlace_Click(object sender, EventArgs e)
        {
            if (!VerifierAvantOuverture(Role.Etudiant))
                return;

            DialogResult retour;
            using (var frm = new FrmReservation())
                retour = frm.ShowDialog(this);

            if (retour == DialogResult.Retry && !IsDisposed && SessionCourante.Instance.EstValide())
            {
                using (var frm = new FrmPlaces())
                    frm.ShowDialog(this);
            }
        }

        /// <summary>SPRINT2 (BF-28) : gestion des salles et places, administrateur seulement.</summary>
        private void tsmiGererSallesPlaces_Click(object sender, EventArgs e)
        {
            if (!VerifierAvantOuverture(Role.Administrateur))
                return;

            using (var frm = new FrmGestionPlaces())
                frm.ShowDialog(this);
        }

        /// <summary>
        /// SPRINT2 (BF-11) : "Se déconnecter". On vide la session, on ferme toutes
        /// les fenêtres et on revient à l'écran de connexion.
        /// </summary>
        private void tsmiDeconnexion_Click(object sender, EventArgs e)
        {
            timerInactivite.Stop();
            GestionnaireSession.RetourConnexion("Vous avez été déconnecté.");
        }

        private void tsmiQuitter_Click(object sender, EventArgs e)
        {
            timerInactivite.Stop();
            GestionnaireSession.ArreterSurveillance();
            SessionCourante.Instance.Fermer();
            Application.Exit();
        }

        // ----------------------------------------------------------------
        //  SPRINT2 (BF-11) : expiration après 15 minutes sans activité
        // ----------------------------------------------------------------

        /// <summary>
        /// Toutes les 30 secondes : si personne n'a touché la souris ni le clavier
        /// depuis 15 minutes, la session n'est plus valide et on renvoie tout le
        /// monde à l'écran de connexion avec le message "Session expirée".
        /// Ce timer continue de tourner même quand une fenêtre modale est ouverte
        /// (la boucle de messages de la modale le fait avancer).
        /// </summary>
        private void timerInactivite_Tick(object sender, EventArgs e)
        {
            if (SessionCourante.Instance.EstValide())
                return;

            timerInactivite.Stop();
            GestionnaireSession.RetourConnexion(GestionnaireSession.MessageSessionExpiree);
        }

        /// <summary>
        /// SPRINT2 : nettoyage à la fermeture. On arrête toujours le timer et le
        /// filtre (pas de fuite). Si c'est l'utilisateur qui ferme la fenêtre avec
        /// la croix (et pas une déconnexion), on quitte l'application, sinon elle
        /// resterait ouverte en arrière-plan avec l'écran de connexion caché.
        /// </summary>
        private void FrmPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            timerInactivite.Stop();

            if (GestionnaireSession.RetourEnCours || e.CloseReason == CloseReason.ApplicationExitCall)
                return;

            GestionnaireSession.ArreterSurveillance();
            SessionCourante.Instance.Fermer();
            Application.Exit();
        }

        // ----------------------------------------------------------------
        //  SPRINT3 : catalogue, livres, prêts, mes réservations
        // ----------------------------------------------------------------

        /// <summary>SPRINT3 (BF-30 / BF-31) : recherche dans le catalogue.</summary>
        private void tsmiCatalogue_Click(object sender, EventArgs e)
        {
            if (!VerifierAvantOuverture(MatriceRoles.Catalogue))
                return;

            using (var frm = new FrmCatalogue())
                frm.ShowDialog(this);
        }

        /// <summary>SPRINT3 (BF-37) : gestion des livres et exemplaires.</summary>
        private void tsmiGererLivres_Click(object sender, EventArgs e)
        {
            if (!VerifierAvantOuverture(MatriceRoles.GestionLivres))
                return;

            using (var frm = new FrmLivres())
                frm.ShowDialog(this);
        }

        /// <summary>SPRINT3 (BF-34) : prêts et retours.</summary>
        private void tsmiGererEmprunts_Click(object sender, EventArgs e)
        {
            if (!VerifierAvantOuverture(MatriceRoles.PretsRetours))
                return;

            using (var frm = new FrmPrets())
                frm.ShowDialog(this);
        }

        /// <summary>SPRINT3 (BF-23) : modifier / annuler mes réservations de place.</summary>
        private void tsmiMesReservations_Click(object sender, EventArgs e)
        {
            if (!VerifierAvantOuverture(MatriceRoles.MesReservations))
                return;

            using (var frm = new FrmMesReservations())
                frm.ShowDialog(this);
        }

        // ----------------------------------------------------------------
        //  SPRINT4 : administration
        // ----------------------------------------------------------------

        /// <summary>SPRINT4 (BF-60) : gestion des utilisateurs et des rôles.</summary>
        private void tsmiGererUtilisateurs_Click(object sender, EventArgs e)
        {
            if (!VerifierAvantOuverture(MatriceRoles.GestionUtilisateurs))
                return;

            using (var frm = new FrmUtilisateurs())
                frm.ShowDialog(this);
        }

        /// <summary>SPRINT4 (BF-61) : tableau de bord.</summary>
        private void tsmiTableauBord_Click(object sender, EventArgs e)
        {
            if (!VerifierAvantOuverture(MatriceRoles.TableauDeBord))
                return;

            using (var frm = new FrmTableauDeBord())
                frm.ShowDialog(this);
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        /// <summary>
        /// SPRINT2 (NF-05) : contrôle commun avant d'ouvrir une fenêtre.
        /// Session expirée = retour à la connexion ; mauvais rôle = "Accès refusé".
        /// </summary>
        private bool VerifierAvantOuverture(params Role[] rolesAutorises)
        {
            var acces = _authController.VerifierAcces(rolesAutorises);
            if (acces.Autorise)
                return true;

            if (!GestionnaireSession.RedirigerSiSessionExpiree(this))
            {
                MessageBox.Show(acces.Message, "Accès refusé",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return false;
        }
    }
}
