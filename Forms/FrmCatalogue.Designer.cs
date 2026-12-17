namespace ITStudentLibrary.Forms
{
    // SPRINT3 (BF-30) : designer de l'écran de recherche dans le catalogue.
    partial class FrmCatalogue
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre       = new System.Windows.Forms.Label();
            this.lblCritTitre   = new System.Windows.Forms.Label();
            this.txtTitre       = new System.Windows.Forms.TextBox();
            this.lblCritAuteur  = new System.Windows.Forms.Label();
            this.txtAuteur      = new System.Windows.Forms.TextBox();
            this.lblCritCategorie = new System.Windows.Forms.Label();
            this.txtCategorie   = new System.Windows.Forms.TextBox();
            this.lblCritIsbn    = new System.Windows.Forms.Label();
            this.txtIsbn        = new System.Windows.Forms.TextBox();
            this.btnRechercher  = new System.Windows.Forms.Button();
            this.btnEffacer     = new System.Windows.Forms.Button();
            this.dgvLivres      = new System.Windows.Forms.DataGridView();
            this.btnPrecedent   = new System.Windows.Forms.Button();
            this.lblPage        = new System.Windows.Forms.Label();
            this.btnSuivant     = new System.Windows.Forms.Button();
            this.btnVoirFiche   = new System.Windows.Forms.Button();
            this.btnFermer      = new System.Windows.Forms.Button();
            this.lblInfo        = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivres)).BeginInit();
            this.SuspendLayout();

            // lblTitre
            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitre.Location  = new System.Drawing.Point(20, 15);
            this.lblTitre.Size      = new System.Drawing.Size(600, 30);
            this.lblTitre.Text      = "Rechercher un livre";

            // ---- Critères (tous facultatifs, combinés avec ET) ----
            this.lblCritTitre.AutoSize = true;
            this.lblCritTitre.Location = new System.Drawing.Point(20, 55);
            this.lblCritTitre.Text     = "Titre";

            this.txtTitre.Location  = new System.Drawing.Point(20, 77);
            this.txtTitre.Size      = new System.Drawing.Size(230, 25);
            this.txtTitre.MaxLength = 300;

            this.lblCritAuteur.AutoSize = true;
            this.lblCritAuteur.Location = new System.Drawing.Point(260, 55);
            this.lblCritAuteur.Text     = "Auteur";

            this.txtAuteur.Location  = new System.Drawing.Point(260, 77);
            this.txtAuteur.Size      = new System.Drawing.Size(180, 25);
            this.txtAuteur.MaxLength = 200;

            this.lblCritCategorie.AutoSize = true;
            this.lblCritCategorie.Location = new System.Drawing.Point(450, 55);
            this.lblCritCategorie.Text     = "Catégorie";

            this.txtCategorie.Location  = new System.Drawing.Point(450, 77);
            this.txtCategorie.Size      = new System.Drawing.Size(150, 25);
            this.txtCategorie.MaxLength = 100;

            this.lblCritIsbn.AutoSize = true;
            this.lblCritIsbn.Location = new System.Drawing.Point(610, 55);
            this.lblCritIsbn.Text     = "ISBN";

            this.txtIsbn.Location  = new System.Drawing.Point(610, 77);
            this.txtIsbn.Size      = new System.Drawing.Size(120, 25);
            this.txtIsbn.MaxLength = 20;

            this.btnRechercher.Location = new System.Drawing.Point(740, 75);
            this.btnRechercher.Size     = new System.Drawing.Size(100, 29);
            this.btnRechercher.Text     = "Rechercher";
            this.btnRechercher.Click   += new System.EventHandler(this.BtnRechercher_Click);

            this.btnEffacer.Location = new System.Drawing.Point(740, 110);
            this.btnEffacer.Size     = new System.Drawing.Size(100, 29);
            this.btnEffacer.Text     = "Effacer";
            this.btnEffacer.Click   += new System.EventHandler(this.BtnEffacer_Click);

            // ---- Résultats paginés ----
            this.dgvLivres.Location = new System.Drawing.Point(20, 148);
            this.dgvLivres.Size     = new System.Drawing.Size(820, 320);
            this.dgvLivres.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLivres_CellDoubleClick);

            this.btnPrecedent.Location = new System.Drawing.Point(20, 478);
            this.btnPrecedent.Size     = new System.Drawing.Size(110, 30);
            this.btnPrecedent.Text     = "< Précédent";
            this.btnPrecedent.Click   += new System.EventHandler(this.BtnPrecedent_Click);

            this.lblPage.AutoSize  = false;
            this.lblPage.Location  = new System.Drawing.Point(135, 478);
            this.lblPage.Size      = new System.Drawing.Size(110, 30);
            this.lblPage.Text      = "Page 1 / 1";
            this.lblPage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnSuivant.Location = new System.Drawing.Point(250, 478);
            this.btnSuivant.Size     = new System.Drawing.Size(110, 30);
            this.btnSuivant.Text     = "Suivant >";
            this.btnSuivant.Click   += new System.EventHandler(this.BtnSuivant_Click);

            this.btnVoirFiche.Location = new System.Drawing.Point(600, 478);
            this.btnVoirFiche.Size     = new System.Drawing.Size(115, 30);
            this.btnVoirFiche.Text     = "Voir la fiche";
            this.btnVoirFiche.Click   += new System.EventHandler(this.BtnVoirFiche_Click);

            this.btnFermer.Location     = new System.Drawing.Point(725, 478);
            this.btnFermer.Size         = new System.Drawing.Size(115, 30);
            this.btnFermer.Text         = "Fermer";
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // lblInfo : nombre de résultats ou message d'erreur
            this.lblInfo.AutoSize  = false;
            this.lblInfo.Location  = new System.Drawing.Point(20, 518);
            this.lblInfo.Size      = new System.Drawing.Size(820, 36);
            this.lblInfo.Text      = "";

            // FrmCatalogue
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(860, 565);
            this.Font                = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre, this.lblCritTitre, this.txtTitre, this.lblCritAuteur, this.txtAuteur,
                this.lblCritCategorie, this.txtCategorie, this.lblCritIsbn, this.txtIsbn,
                this.btnRechercher, this.btnEffacer, this.dgvLivres, this.btnPrecedent,
                this.lblPage, this.btnSuivant, this.btnVoirFiche, this.btnFermer, this.lblInfo
            });
            this.AcceptButton    = this.btnRechercher;
            this.CancelButton    = this.btnFermer;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "FrmCatalogue";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Catalogue";
            this.Load           += new System.EventHandler(this.FrmCatalogue_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivres)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label        lblTitre;
        private System.Windows.Forms.Label        lblCritTitre;
        private System.Windows.Forms.TextBox      txtTitre;
        private System.Windows.Forms.Label        lblCritAuteur;
        private System.Windows.Forms.TextBox      txtAuteur;
        private System.Windows.Forms.Label        lblCritCategorie;
        private System.Windows.Forms.TextBox      txtCategorie;
        private System.Windows.Forms.Label        lblCritIsbn;
        private System.Windows.Forms.TextBox      txtIsbn;
        private System.Windows.Forms.Button       btnRechercher;
        private System.Windows.Forms.Button       btnEffacer;
        private System.Windows.Forms.DataGridView dgvLivres;
        private System.Windows.Forms.Button       btnPrecedent;
        private System.Windows.Forms.Label        lblPage;
        private System.Windows.Forms.Button       btnSuivant;
        private System.Windows.Forms.Button       btnVoirFiche;
        private System.Windows.Forms.Button       btnFermer;
        private System.Windows.Forms.Label        lblInfo;
    }
}
