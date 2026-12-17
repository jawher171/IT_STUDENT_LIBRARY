using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT4 (BF-60 V + C) : gestion des utilisateurs et des rôles
    /// (administrateur). Liste filtrable (nom, email, matricule, rôle) et
    /// actions sur l'utilisateur sélectionné : changer le rôle, activer,
    /// désactiver, débloquer. Jamais de suppression.
    /// Chaque action est confirmée (Oui / Non) puis la liste est rechargée.
    /// Les règles (pas soi-même, dernier administrateur actif) sont revérifiées
    /// par le contrôleur et le service, dans une transaction.
    /// </summary>
    public partial class FrmUtilisateurs : Form
    {
        /// <summary>Élément de liste déroulante : un rôle (ou "tous") et son libellé.</summary>
        private sealed class ElementRole
        {
            public Role?  Valeur  { get; set; }
            public string Libelle { get; set; }
            public override string ToString() { return Libelle; }
        }

        private readonly UtilisateurController _utilisateurController;

        public FrmUtilisateurs()
        {
            InitializeComponent();
            _utilisateurController = new UtilisateurController();

            StyleGrille.Configurer(dgvUtilisateurs);
            StyleGrille.AjouterColonne(dgvUtilisateurs, "colNom",       "Nom",             160);
            StyleGrille.AjouterColonne(dgvUtilisateurs, "colEmail",     "Email",           200);
            StyleGrille.AjouterColonne(dgvUtilisateurs, "colMatricule", "Matricule",        90);
            StyleGrille.AjouterColonne(dgvUtilisateurs, "colRole",      "Rôle",            110);
            StyleGrille.AjouterColonne(dgvUtilisateurs, "colActif",     "Actif",            55);
            StyleGrille.AjouterColonne(dgvUtilisateurs, "colBloque",    "Bloqué jusqu'à",  120);

            cboFiltreRole.Items.Add(new ElementRole { Valeur = null, Libelle = "Tous les rôles" });
            foreach (Role r in Enum.GetValues(typeof(Role)))
            {
                cboFiltreRole.Items.Add(new ElementRole { Valeur = r, Libelle = LibelleRole(r) });
                cboNouveauRole.Items.Add(new ElementRole { Valeur = r, Libelle = LibelleRole(r) });
            }
            cboFiltreRole.SelectedIndex  = 0;
            cboNouveauRole.SelectedIndex = 0;
        }

        private void FrmUtilisateurs_Load(object sender, EventArgs e)
        {
            // SPRINT4 (NF-05) : réservé à l'administrateur.
            if (!GestionnaireSession.VerifierAccesFormulaire(this, MatriceRoles.GestionUtilisateurs))
                return;

            ChargerUtilisateurs(0);
        }

        // ----------------------------------------------------------------
        //  Liste et recherche
        // ----------------------------------------------------------------

        private void BtnRechercher_Click(object sender, EventArgs e)
        {
            MasquerMessage();
            ChargerUtilisateurs(0);
        }

        private void txtRecherche_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnRechercher_Click(sender, EventArgs.Empty);
            }
        }

        /// <summary>Recharge la liste et resélectionne l'utilisateur "idASelectionner".</summary>
        private void ChargerUtilisateurs(int idASelectionner)
        {
            var filtre = cboFiltreRole.SelectedItem as ElementRole;
            var resultat = _utilisateurController.ListerUtilisateurs(
                txtRecherche.Text, filtre != null ? filtre.Valeur : null);

            dgvUtilisateurs.Rows.Clear();
            if (!resultat.Succes)
            {
                AfficherErreur(resultat.Message);
                MettreAJourBoutons();
                return;
            }

            int moi = SessionCourante.Instance.UtilisateurId;
            foreach (Utilisateur u in resultat.Utilisateurs)
            {
                // dateFinBlocage est en UTC (SYSUTCDATETIME, Sprint 2) : affichée en heure locale.
                string bloque = u.EstBloque()
                    ? DateTime.SpecifyKind(u.DateFinBlocage.Value, DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yyyy HH:mm")
                    : "";

                int i = dgvUtilisateurs.Rows.Add(
                    u.Id == moi ? u.Nom + " (vous)" : u.Nom,
                    u.Email, u.Matricule, LibelleRole(u.Role),
                    u.Actif ? "Oui" : "Non", bloque);
                DataGridViewRow ligne = dgvUtilisateurs.Rows[i];
                ligne.Tag = u;

                if (!u.Actif)
                    StyleGrille.GriserLigne(ligne);
                if (bloque.Length > 0)
                {
                    ligne.Cells["colBloque"].Style.BackColor = StyleGrille.FondOccupe;
                    ligne.Cells["colBloque"].Style.ForeColor = StyleGrille.TexteOccupe;
                }
            }

            dgvUtilisateurs.ClearSelection();
            DataGridViewRow aSelectionner = dgvUtilisateurs.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(l => ((Utilisateur)l.Tag).Id == idASelectionner);
            if (aSelectionner != null)
                aSelectionner.Selected = true;

            MettreAJourBoutons();
            if (lblMessage.Text.Length == 0)
                AfficherInfo(string.Format("{0} utilisateur(s).", resultat.Utilisateurs.Count));
        }

        private void dgvUtilisateurs_SelectionChanged(object sender, EventArgs e)
        {
            MettreAJourBoutons();
        }

        /// <summary>
        /// Boutons utiles seulement : le service refuse de toute façon les
        /// actions interdites, mais autant ne pas les proposer.
        /// </summary>
        private void MettreAJourBoutons()
        {
            Utilisateur u = UtilisateurSelectionne();
            bool soiMeme = u != null && u.Id == SessionCourante.Instance.UtilisateurId;

            grpAction.Text = u == null ? "Utilisateur sélectionné : aucun" : "Utilisateur sélectionné : " + u.Nom;
            cboNouveauRole.Enabled = u != null && !soiMeme;
            btnChangerRole.Enabled = u != null && !soiMeme;
            btnActiver.Enabled     = u != null && !u.Actif;
            btnDesactiver.Enabled  = u != null && u.Actif && !soiMeme;
            btnDebloquer.Enabled   = u != null && (u.EstBloque() || u.NombreEchecs > 0);

            if (u != null)
                cboNouveauRole.SelectedItem = cboNouveauRole.Items.Cast<ElementRole>()
                    .First(r => r.Valeur == u.Role);
        }

        // ----------------------------------------------------------------
        //  SPRINT4 (BF-60 C) : actions
        // ----------------------------------------------------------------

        private void BtnChangerRole_Click(object sender, EventArgs e)
        {
            var nouveau = cboNouveauRole.SelectedItem as ElementRole;
            if (nouveau == null || !nouveau.Valeur.HasValue)
                return;

            Executer(ActionUtilisateur.ChangerRole, nouveau.Valeur.Value,
                u => string.Format("Changer le rôle de {0} : {1} → {2} ?\nLe nouveau rôle s'appliquera à sa prochaine connexion.",
                    u.Nom, LibelleRole(u.Role), nouveau.Libelle));
        }

        private void BtnActiver_Click(object sender, EventArgs e)
        {
            Executer(ActionUtilisateur.Activer, Role.Etudiant,
                u => string.Format("Activer le compte de {0} ?", u.Nom));
        }

        private void BtnDesactiver_Click(object sender, EventArgs e)
        {
            Executer(ActionUtilisateur.Desactiver, Role.Etudiant,
                u => string.Format("Désactiver le compte de {0} ?\nIl ne pourra plus se connecter (le compte n'est pas supprimé).", u.Nom));
        }

        private void BtnDebloquer_Click(object sender, EventArgs e)
        {
            Executer(ActionUtilisateur.Debloquer, Role.Etudiant,
                u => string.Format("Débloquer le compte de {0} (remise à zéro des échecs de connexion) ?", u.Nom));
        }

        /// <summary>Confirmation Oui / Non, appel du contrôleur, puis rechargement de la liste.</summary>
        private void Executer(ActionUtilisateur action, Role nouveauRole, Func<Utilisateur, string> question)
        {
            MasquerMessage();
            Utilisateur u = UtilisateurSelectionne();
            if (u == null)
            {
                AfficherErreur("Sélectionnez d'abord un utilisateur.");
                return;
            }

            var choix = MessageBox.Show(question(u), "Gérer les utilisateurs",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (choix != DialogResult.Yes)
                return;

            Cursor = Cursors.WaitCursor;
            (bool Succes, string Message) resultat;
            try
            {
                resultat = _utilisateurController.AppliquerAction(u.Id, action, nouveauRole);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (resultat.Succes)
                AfficherSucces(resultat.Message);
            else
                AfficherErreur(resultat.Message);

            if (!IsDisposed && SessionCourante.Instance.EstValide())
                ChargerUtilisateurs(u.Id);
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private Utilisateur UtilisateurSelectionne()
        {
            return dgvUtilisateurs.SelectedRows.Count > 0
                ? dgvUtilisateurs.SelectedRows[0].Tag as Utilisateur
                : null;
        }

        /// <summary>Libellé accentué d'un rôle (l'énumération n'a pas d'accents).</summary>
        private static string LibelleRole(Role role)
        {
            switch (role)
            {
                case Role.Etudiant:       return "Étudiant";
                case Role.Bibliothecaire: return "Bibliothécaire";
                default:                  return "Administrateur";
            }
        }

        private void MasquerMessage()
        {
            lblMessage.Text = "";
        }

        private void AfficherInfo(string message)
        {
            lblMessage.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            lblMessage.Text      = message;
        }

        private void AfficherSucces(string message)
        {
            lblMessage.ForeColor = StyleGrille.TexteLibre;
            lblMessage.Text      = message;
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
