namespace ITStudentLibrary.Forms
{
    // SPRINT3 (BF-37) : designer de l'écran de gestion des livres et exemplaires.
    // À gauche la liste des livres, à droite le livre sélectionné et ses exemplaires.
    partial class FrmLivres
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre            = new System.Windows.Forms.Label();
            this.lblFiltre           = new System.Windows.Forms.Label();
            this.txtFiltre           = new System.Windows.Forms.TextBox();
            this.dgvLivres           = new System.Windows.Forms.DataGridView();

            this.grpLivre            = new System.Windows.Forms.GroupBox();
            this.lblTitreLivre       = new System.Windows.Forms.Label();
            this.txtTitreLivre       = new System.Windows.Forms.TextBox();
            this.lblAuteur           = new System.Windows.Forms.Label();
            this.txtAuteur           = new System.Windows.Forms.TextBox();
            this.lblIsbn             = new System.Windows.Forms.Label();
            this.txtIsbn             = new System.Windows.Forms.TextBox();
            this.lblCategorie        = new System.Windows.Forms.Label();
            this.txtCategorie        = new System.Windows.Forms.TextBox();
            this.lblLocalisation     = new System.Windows.Forms.Label();
            this.txtLocalisation     = new System.Windows.Forms.TextBox();
            this.lblResume           = new System.Windows.Forms.Label();
            this.txtResume           = new System.Windows.Forms.TextBox();

            this.grpExemplaires      = new System.Windows.Forms.GroupBox();
            this.dgvExemplaires      = new System.Windows.Forms.DataGridView();
            this.lblCodeExemplaire   = new System.Windows.Forms.Label();
            this.txtCodeExemplaire   = new System.Windows.Forms.TextBox();
            this.btnAjouterExemplaire = new System.Windows.Forms.Button();
            this.btnRetirerExemplaire = new System.Windows.Forms.Button();
            this.lblAideExemplaires  = new System.Windows.Forms.Label();

            this.btnNouveau          = new System.Windows.Forms.Button();
            this.btnEnregistrer      = new System.Windows.Forms.Button();
            this.btnSupprimer        = new System.Windows.Forms.Button();
            this.btnFermer           = new System.Windows.Forms.Button();
            this.lblMessage          = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvLivres)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExemplaires)).BeginInit();
            this.grpLivre.SuspendLayout();
            this.grpExemplaires.SuspendLayout();
            this.SuspendLayout();

            // lblTitre
            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitre.Location  = new System.Drawing.Point(20, 12);
            this.lblTitre.Size      = new System.Drawing.Size(440, 30);
            this.lblTitre.Text      = "Gérer les livres";

            // ---- Liste des livres (gauche) ----
            this.lblFiltre.AutoSize = true;
            this.lblFiltre.Location = new System.Drawing.Point(20, 52);
            this.lblFiltre.Text     = "Filtrer (titre, auteur, catégorie)";

            this.txtFiltre.Location     = new System.Drawing.Point(20, 74);
            this.txtFiltre.Size         = new System.Drawing.Size(440, 25);
            this.txtFiltre.TextChanged += new System.EventHandler(this.txtFiltre_TextChanged);

            this.dgvLivres.Location = new System.Drawing.Point(20, 108);
            this.dgvLivres.Size     = new System.Drawing.Size(440, 485);
            this.dgvLivres.SelectionChanged += new System.EventHandler(this.dgvLivres_SelectionChanged);

            // ---- Livre sélectionné (droite, en haut) ----
            this.grpLivre.Text     = "Livre";
            this.grpLivre.Location = new System.Drawing.Point(480, 12);
            this.grpLivre.Size     = new System.Drawing.Size(500, 305);
            this.grpLivre.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitreLivre, this.txtTitreLivre, this.lblAuteur, this.txtAuteur,
                this.lblIsbn, this.txtIsbn, this.lblCategorie, this.txtCategorie,
                this.lblLocalisation, this.txtLocalisation, this.lblResume, this.txtResume
            });

            this.lblTitreLivre.AutoSize = true;
            this.lblTitreLivre.Location = new System.Drawing.Point(15, 25);
            this.lblTitreLivre.Text     = "Titre *";
            this.txtTitreLivre.Location  = new System.Drawing.Point(15, 46);
            this.txtTitreLivre.Size      = new System.Drawing.Size(470, 25);
            this.txtTitreLivre.MaxLength = 300;

            this.lblAuteur.AutoSize = true;
            this.lblAuteur.Location = new System.Drawing.Point(15, 78);
            this.lblAuteur.Text     = "Auteur *";
            this.txtAuteur.Location  = new System.Drawing.Point(15, 99);
            this.txtAuteur.Size      = new System.Drawing.Size(230, 25);
            this.txtAuteur.MaxLength = 200;

            this.lblIsbn.AutoSize = true;
            this.lblIsbn.Location = new System.Drawing.Point(255, 78);
            this.lblIsbn.Text     = "ISBN (10 ou 13 caractères, facultatif)";
            this.txtIsbn.Location  = new System.Drawing.Point(255, 99);
            this.txtIsbn.Size      = new System.Drawing.Size(230, 25);
            this.txtIsbn.MaxLength = 20;

            this.lblCategorie.AutoSize = true;
            this.lblCategorie.Location = new System.Drawing.Point(15, 131);
            this.lblCategorie.Text     = "Catégorie *";
            this.txtCategorie.Location  = new System.Drawing.Point(15, 152);
            this.txtCategorie.Size      = new System.Drawing.Size(230, 25);
            this.txtCategorie.MaxLength = 100;

            this.lblLocalisation.AutoSize = true;
            this.lblLocalisation.Location = new System.Drawing.Point(255, 131);
            this.lblLocalisation.Text     = "Localisation * (rayon...)";
            this.txtLocalisation.Location  = new System.Drawing.Point(255, 152);
            this.txtLocalisation.Size      = new System.Drawing.Size(230, 25);
            this.txtLocalisation.MaxLength = 100;

            this.lblResume.AutoSize = true;
            this.lblResume.Location = new System.Drawing.Point(15, 184);
            this.lblResume.Text     = "Résumé";
            this.txtResume.Location   = new System.Drawing.Point(15, 205);
            this.txtResume.Size       = new System.Drawing.Size(470, 88);
            this.txtResume.Multiline  = true;
            this.txtResume.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResume.MaxLength  = 8000;

            // ---- Exemplaires du livre (droite, en bas) ----
            this.grpExemplaires.Text     = "Exemplaires";
            this.grpExemplaires.Location = new System.Drawing.Point(480, 325);
            this.grpExemplaires.Size     = new System.Drawing.Size(500, 225);
            this.grpExemplaires.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.dgvExemplaires, this.lblCodeExemplaire, this.txtCodeExemplaire,
                this.btnAjouterExemplaire, this.btnRetirerExemplaire, this.lblAideExemplaires
            });

            this.dgvExemplaires.Location = new System.Drawing.Point(15, 25);
            this.dgvExemplaires.Size     = new System.Drawing.Size(300, 185);

            this.lblCodeExemplaire.AutoSize = true;
            this.lblCodeExemplaire.Location = new System.Drawing.Point(330, 25);
            this.lblCodeExemplaire.Text     = "Code du nouvel exemplaire";
            this.txtCodeExemplaire.Location  = new System.Drawing.Point(330, 46);
            this.txtCodeExemplaire.Size      = new System.Drawing.Size(155, 25);
            this.txtCodeExemplaire.MaxLength = 30;
            this.txtCodeExemplaire.KeyDown  += new System.Windows.Forms.KeyEventHandler(this.txtCodeExemplaire_KeyDown);

            this.btnAjouterExemplaire.Location = new System.Drawing.Point(330, 78);
            this.btnAjouterExemplaire.Size     = new System.Drawing.Size(155, 30);
            this.btnAjouterExemplaire.Text     = "Ajouter l'exemplaire";
            this.btnAjouterExemplaire.Click   += new System.EventHandler(this.BtnAjouterExemplaire_Click);

            this.btnRetirerExemplaire.Location = new System.Drawing.Point(330, 114);
            this.btnRetirerExemplaire.Size     = new System.Drawing.Size(155, 30);
            this.btnRetirerExemplaire.Text     = "Retirer l'exemplaire";
            this.btnRetirerExemplaire.Click   += new System.EventHandler(this.BtnRetirerExemplaire_Click);

            this.lblAideExemplaires.AutoSize  = false;
            this.lblAideExemplaires.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblAideExemplaires.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblAideExemplaires.Location  = new System.Drawing.Point(330, 150);
            this.lblAideExemplaires.Size      = new System.Drawing.Size(160, 64);
            this.lblAideExemplaires.Text      = "Ajouts et retraits sont enregistrés avec le livre (bouton Enregistrer).";

            // ---- Boutons ----
            this.btnNouveau.Location = new System.Drawing.Point(480, 560);
            this.btnNouveau.Size     = new System.Drawing.Size(118, 33);
            this.btnNouveau.Text     = "Nouveau livre";
            this.btnNouveau.Click   += new System.EventHandler(this.BtnNouveau_Click);

            this.btnEnregistrer.Location = new System.Drawing.Point(607, 560);
            this.btnEnregistrer.Size     = new System.Drawing.Size(118, 33);
            this.btnEnregistrer.Text     = "Enregistrer";
            this.btnEnregistrer.Click   += new System.EventHandler(this.BtnEnregistrer_Click);

            this.btnSupprimer.Location = new System.Drawing.Point(734, 560);
            this.btnSupprimer.Size     = new System.Drawing.Size(118, 33);
            this.btnSupprimer.Text     = "Supprimer le livre";
            this.btnSupprimer.Click   += new System.EventHandler(this.BtnSupprimer_Click);

            this.btnFermer.Location     = new System.Drawing.Point(862, 560);
            this.btnFermer.Size         = new System.Drawing.Size(118, 33);
            this.btnFermer.Text         = "Fermer";
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.lblMessage.AutoSize = false;
            this.lblMessage.Location = new System.Drawing.Point(20, 603);
            this.lblMessage.Size     = new System.Drawing.Size(960, 36);
            this.lblMessage.Text     = "";

            // FrmLivres
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(1000, 648);
            this.Font                = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre, this.lblFiltre, this.txtFiltre, this.dgvLivres,
                this.grpLivre, this.grpExemplaires,
                this.btnNouveau, this.btnEnregistrer, this.btnSupprimer, this.btnFermer, this.lblMessage
            });
            this.CancelButton    = this.btnFermer;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "FrmLivres";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Gestion des livres et des exemplaires";
            this.Load           += new System.EventHandler(this.FrmLivres_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivres)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExemplaires)).EndInit();
            this.grpLivre.ResumeLayout(false);
            this.grpLivre.PerformLayout();
            this.grpExemplaires.ResumeLayout(false);
            this.grpExemplaires.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label        lblTitre;
        private System.Windows.Forms.Label        lblFiltre;
        private System.Windows.Forms.TextBox      txtFiltre;
        private System.Windows.Forms.DataGridView dgvLivres;
        private System.Windows.Forms.GroupBox     grpLivre;
        private System.Windows.Forms.Label        lblTitreLivre;
        private System.Windows.Forms.TextBox      txtTitreLivre;
        private System.Windows.Forms.Label        lblAuteur;
        private System.Windows.Forms.TextBox      txtAuteur;
        private System.Windows.Forms.Label        lblIsbn;
        private System.Windows.Forms.TextBox      txtIsbn;
        private System.Windows.Forms.Label        lblCategorie;
        private System.Windows.Forms.TextBox      txtCategorie;
        private System.Windows.Forms.Label        lblLocalisation;
        private System.Windows.Forms.TextBox      txtLocalisation;
        private System.Windows.Forms.Label        lblResume;
        private System.Windows.Forms.TextBox      txtResume;
        private System.Windows.Forms.GroupBox     grpExemplaires;
        private System.Windows.Forms.DataGridView dgvExemplaires;
        private System.Windows.Forms.Label        lblCodeExemplaire;
        private System.Windows.Forms.TextBox      txtCodeExemplaire;
        private System.Windows.Forms.Button       btnAjouterExemplaire;
        private System.Windows.Forms.Button       btnRetirerExemplaire;
        private System.Windows.Forms.Label        lblAideExemplaires;
        private System.Windows.Forms.Button       btnNouveau;
        private System.Windows.Forms.Button       btnEnregistrer;
        private System.Windows.Forms.Button       btnSupprimer;
        private System.Windows.Forms.Button       btnFermer;
        private System.Windows.Forms.Label        lblMessage;
    }
}
