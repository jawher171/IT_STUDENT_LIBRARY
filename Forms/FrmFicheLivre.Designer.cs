namespace ITStudentLibrary.Forms
{
    // SPRINT3 (BF-31) : designer de la fiche d'un livre (lecture seule).
    // SPRINT4 (BF-32) : bouton "Réserver" (étudiant) et état de sa réservation.
    partial class FrmFicheLivre
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitreLivre       = new System.Windows.Forms.Label();
            this.lblAuteurLibelle    = new System.Windows.Forms.Label();
            this.lblAuteur           = new System.Windows.Forms.Label();
            this.lblIsbnLibelle      = new System.Windows.Forms.Label();
            this.lblIsbn             = new System.Windows.Forms.Label();
            this.lblCategorieLibelle = new System.Windows.Forms.Label();
            this.lblCategorie        = new System.Windows.Forms.Label();
            this.lblLocalisationLibelle = new System.Windows.Forms.Label();
            this.lblLocalisation     = new System.Windows.Forms.Label();
            this.lblDisponibilite    = new System.Windows.Forms.Label();
            this.lblResumeLibelle    = new System.Windows.Forms.Label();
            this.txtResume           = new System.Windows.Forms.TextBox();
            this.btnFermer           = new System.Windows.Forms.Button();
            this.btnReserver         = new System.Windows.Forms.Button();   // SPRINT4
            this.lblReservation      = new System.Windows.Forms.Label();    // SPRINT4
            this.SuspendLayout();

            var gras = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

            // Titre du livre (peut être long : sur deux lignes)
            this.lblTitreLivre.AutoSize  = false;
            this.lblTitreLivre.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitreLivre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitreLivre.Location  = new System.Drawing.Point(20, 15);
            this.lblTitreLivre.Size      = new System.Drawing.Size(480, 55);
            this.lblTitreLivre.Text      = "";

            // Lignes libellé / valeur
            this.lblAuteurLibelle.Font     = gras;
            this.lblAuteurLibelle.Location = new System.Drawing.Point(20, 80);
            this.lblAuteurLibelle.Size     = new System.Drawing.Size(110, 22);
            this.lblAuteurLibelle.Text     = "Auteur";
            this.lblAuteur.Location        = new System.Drawing.Point(135, 80);
            this.lblAuteur.Size            = new System.Drawing.Size(365, 22);

            this.lblIsbnLibelle.Font     = gras;
            this.lblIsbnLibelle.Location = new System.Drawing.Point(20, 106);
            this.lblIsbnLibelle.Size     = new System.Drawing.Size(110, 22);
            this.lblIsbnLibelle.Text     = "ISBN";
            this.lblIsbn.Location        = new System.Drawing.Point(135, 106);
            this.lblIsbn.Size            = new System.Drawing.Size(365, 22);

            this.lblCategorieLibelle.Font     = gras;
            this.lblCategorieLibelle.Location = new System.Drawing.Point(20, 132);
            this.lblCategorieLibelle.Size     = new System.Drawing.Size(110, 22);
            this.lblCategorieLibelle.Text     = "Catégorie";
            this.lblCategorie.Location        = new System.Drawing.Point(135, 132);
            this.lblCategorie.Size            = new System.Drawing.Size(365, 22);

            this.lblLocalisationLibelle.Font     = gras;
            this.lblLocalisationLibelle.Location = new System.Drawing.Point(20, 158);
            this.lblLocalisationLibelle.Size     = new System.Drawing.Size(110, 22);
            this.lblLocalisationLibelle.Text     = "Localisation";
            this.lblLocalisation.Location        = new System.Drawing.Point(135, 158);
            this.lblLocalisation.Size            = new System.Drawing.Size(365, 22);

            // Disponibilité : "X exemplaire(s) disponible(s) sur Y", en couleur
            this.lblDisponibilite.AutoSize  = false;
            this.lblDisponibilite.Font      = gras;
            this.lblDisponibilite.Location  = new System.Drawing.Point(20, 190);
            this.lblDisponibilite.Size      = new System.Drawing.Size(480, 30);
            this.lblDisponibilite.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDisponibilite.Padding   = new System.Windows.Forms.Padding(6, 0, 0, 0);

            // Résumé
            this.lblResumeLibelle.Font     = gras;
            this.lblResumeLibelle.Location = new System.Drawing.Point(20, 230);
            this.lblResumeLibelle.Size     = new System.Drawing.Size(110, 22);
            this.lblResumeLibelle.Text     = "Résumé";

            this.txtResume.Location   = new System.Drawing.Point(20, 254);
            this.txtResume.Size       = new System.Drawing.Size(480, 150);
            this.txtResume.Multiline  = true;
            this.txtResume.ReadOnly   = true;
            this.txtResume.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResume.BackColor  = System.Drawing.Color.White;

            // SPRINT4 (BF-32) : état de la réservation de l'étudiant (vide sinon).
            this.lblReservation.AutoSize  = false;
            this.lblReservation.Font      = gras;
            this.lblReservation.Location  = new System.Drawing.Point(20, 412);
            this.lblReservation.Size      = new System.Drawing.Size(480, 40);
            this.lblReservation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblReservation.Text      = "";

            // SPRINT4 (BF-32) : visible pour l'étudiant seulement (réglé au Load).
            this.btnReserver.Location = new System.Drawing.Point(20, 460);
            this.btnReserver.Size     = new System.Drawing.Size(150, 32);
            this.btnReserver.Text     = "Réserver";
            this.btnReserver.Visible  = false;
            this.btnReserver.Click   += new System.EventHandler(this.BtnReserver_Click);

            this.btnFermer.Location     = new System.Drawing.Point(385, 460);
            this.btnFermer.Size         = new System.Drawing.Size(115, 32);
            this.btnFermer.Text         = "Fermer";
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // FrmFicheLivre
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(520, 507);
            this.Font                = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitreLivre, this.lblAuteurLibelle, this.lblAuteur,
                this.lblIsbnLibelle, this.lblIsbn, this.lblCategorieLibelle, this.lblCategorie,
                this.lblLocalisationLibelle, this.lblLocalisation, this.lblDisponibilite,
                this.lblResumeLibelle, this.txtResume, this.lblReservation,
                this.btnReserver, this.btnFermer
            });
            this.AcceptButton    = this.btnFermer;
            this.CancelButton    = this.btnFermer;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "FrmFicheLivre";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Fiche du livre";
            this.Load           += new System.EventHandler(this.FrmFicheLivre_Load);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label   lblTitreLivre;
        private System.Windows.Forms.Label   lblAuteurLibelle;
        private System.Windows.Forms.Label   lblAuteur;
        private System.Windows.Forms.Label   lblIsbnLibelle;
        private System.Windows.Forms.Label   lblIsbn;
        private System.Windows.Forms.Label   lblCategorieLibelle;
        private System.Windows.Forms.Label   lblCategorie;
        private System.Windows.Forms.Label   lblLocalisationLibelle;
        private System.Windows.Forms.Label   lblLocalisation;
        private System.Windows.Forms.Label   lblDisponibilite;
        private System.Windows.Forms.Label   lblResumeLibelle;
        private System.Windows.Forms.TextBox txtResume;
        private System.Windows.Forms.Button  btnFermer;
        private System.Windows.Forms.Button  btnReserver;     // SPRINT4
        private System.Windows.Forms.Label   lblReservation;  // SPRINT4
    }
}
