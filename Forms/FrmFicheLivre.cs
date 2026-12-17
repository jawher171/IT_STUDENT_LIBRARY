using System;
using System.Windows.Forms;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT3 (BF-31 V + C) : fiche d'un livre (résumé, localisation et nombre
    /// d'exemplaires disponibles). Lecture seule. Les données sont relues en
    /// base à chaque ouverture : la disponibilité reflète les derniers prêts
    /// et retours.
    /// </summary>
    public partial class FrmFicheLivre : Form
    {
        private readonly LivreController _livreController;
        private readonly int             _livreId;

        public FrmFicheLivre(int livreId)
        {
            InitializeComponent();
            _livreController = new LivreController();
            _livreId         = livreId;
        }

        private void FrmFicheLivre_Load(object sender, EventArgs e)
        {
            // SPRINT3 (NF-05) : session valide + rôle autorisé.
            if (!GestionnaireSession.VerifierAccesFormulaire(this, MatriceRoles.Catalogue))
                return;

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
                return;
            }

            Afficher(resultat.Livre);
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
            int disponibles = livre.NbExemplairesDisponibles();
            int total       = livre.NbExemplaires();

            lblDisponibilite.Text = total == 0
                ? "Aucun exemplaire n'est enregistré pour ce livre."
                : string.Format("{0} exemplaire(s) disponible(s) sur {1}", disponibles, total);

            bool dispo = disponibles > 0;
            lblDisponibilite.BackColor = dispo ? StyleGrille.FondLibre  : StyleGrille.FondOccupe;
            lblDisponibilite.ForeColor = dispo ? StyleGrille.TexteLibre : StyleGrille.TexteOccupe;
        }
    }
}
