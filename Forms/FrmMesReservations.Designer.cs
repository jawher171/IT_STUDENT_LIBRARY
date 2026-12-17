namespace ITStudentLibrary.Forms
{
    // SPRINT3 (BF-23) : designer de l'écran "Mes réservations" (places de révision).
    // SPRINT4 (BF-33) : deux onglets, "Places de révision" (contenu du Sprint 3,
    // inchangé) et "Livres" (réservations de livres avec bouton Annuler).
    partial class FrmMesReservations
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
            this.chkHistorique  = new System.Windows.Forms.CheckBox();
            this.dgvReservations = new System.Windows.Forms.DataGridView();
            this.btnModifier    = new System.Windows.Forms.Button();
            this.btnAnnuler     = new System.Windows.Forms.Button();
            this.btnFermer      = new System.Windows.Forms.Button();
            this.lblInfo        = new System.Windows.Forms.Label();

            // SPRINT4 (BF-33)
            this.tabReservations      = new System.Windows.Forms.TabControl();
            this.tabPlaces            = new System.Windows.Forms.TabPage();
            this.tabLivres            = new System.Windows.Forms.TabPage();
            this.chkHistoriqueLivres  = new System.Windows.Forms.CheckBox();
            this.dgvLivres            = new System.Windows.Forms.DataGridView();
            this.btnAnnulerLivre      = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivres)).BeginInit();
            this.tabReservations.SuspendLayout();
            this.tabPlaces.SuspendLayout();
            this.tabLivres.SuspendLayout();
            this.SuspendLayout();

            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitre.Location  = new System.Drawing.Point(20, 15);
            this.lblTitre.Size      = new System.Drawing.Size(500, 30);
            this.lblTitre.Text      = "Mes réservations";

            // ---- Onglets ----
            this.tabReservations.Location = new System.Drawing.Point(20, 50);
            this.tabReservations.Size     = new System.Drawing.Size(720, 385);
            this.tabReservations.Controls.Add(this.tabPlaces);
            this.tabReservations.Controls.Add(this.tabLivres);
            this.tabReservations.SelectedIndexChanged += new System.EventHandler(this.tabReservations_SelectedIndexChanged);

            // ---- Onglet "Places de révision" (Sprint 3) ----
            this.tabPlaces.Text    = "Places de révision";
            this.tabPlaces.Padding = new System.Windows.Forms.Padding(3);
            this.tabPlaces.UseVisualStyleBackColor = true;
            this.tabPlaces.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.chkHistorique, this.dgvReservations, this.btnModifier, this.btnAnnuler
            });

            this.chkHistorique.AutoSize = true;
            this.chkHistorique.Location = new System.Drawing.Point(8, 10);
            this.chkHistorique.Text     = "Afficher aussi les réservations passées et annulées";
            this.chkHistorique.CheckedChanged += new System.EventHandler(this.chkHistorique_CheckedChanged);

            this.dgvReservations.Location = new System.Drawing.Point(8, 38);
            this.dgvReservations.Size     = new System.Drawing.Size(696, 270);
            this.dgvReservations.SelectionChanged += new System.EventHandler(this.dgvReservations_SelectionChanged);

            this.btnModifier.Location = new System.Drawing.Point(384, 318);
            this.btnModifier.Size     = new System.Drawing.Size(115, 32);
            this.btnModifier.Text     = "Modifier...";
            this.btnModifier.Click   += new System.EventHandler(this.BtnModifier_Click);

            this.btnAnnuler.Location = new System.Drawing.Point(509, 318);
            this.btnAnnuler.Size     = new System.Drawing.Size(195, 32);
            this.btnAnnuler.Text     = "Annuler la réservation";
            this.btnAnnuler.Click   += new System.EventHandler(this.BtnAnnuler_Click);

            // ---- SPRINT4 (BF-33) : onglet "Livres" ----
            this.tabLivres.Text    = "Livres";
            this.tabLivres.Padding = new System.Windows.Forms.Padding(3);
            this.tabLivres.UseVisualStyleBackColor = true;
            this.tabLivres.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.chkHistoriqueLivres, this.dgvLivres, this.btnAnnulerLivre
            });

            this.chkHistoriqueLivres.AutoSize = true;
            this.chkHistoriqueLivres.Location = new System.Drawing.Point(8, 10);
            this.chkHistoriqueLivres.Text     = "Afficher aussi les réservations terminées et annulées";
            this.chkHistoriqueLivres.CheckedChanged += new System.EventHandler(this.chkHistoriqueLivres_CheckedChanged);

            this.dgvLivres.Location = new System.Drawing.Point(8, 38);
            this.dgvLivres.Size     = new System.Drawing.Size(696, 270);
            this.dgvLivres.SelectionChanged += new System.EventHandler(this.dgvLivres_SelectionChanged);

            this.btnAnnulerLivre.Location = new System.Drawing.Point(509, 318);
            this.btnAnnulerLivre.Size     = new System.Drawing.Size(195, 32);
            this.btnAnnulerLivre.Text     = "Annuler la réservation";
            this.btnAnnulerLivre.Click   += new System.EventHandler(this.BtnAnnulerLivre_Click);

            // ---- Bas de fenêtre (commun aux deux onglets) ----
            this.btnFermer.Location     = new System.Drawing.Point(630, 445);
            this.btnFermer.Size         = new System.Drawing.Size(110, 32);
            this.btnFermer.Text         = "Fermer";
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.lblInfo.AutoSize = false;
            this.lblInfo.Location = new System.Drawing.Point(20, 441);
            this.lblInfo.Size     = new System.Drawing.Size(600, 44);
            this.lblInfo.Text     = "";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(760, 495);
            this.Font                = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre, this.tabReservations, this.btnFermer, this.lblInfo
            });
            this.CancelButton    = this.btnFermer;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "FrmMesReservations";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Mes réservations";
            this.Load           += new System.EventHandler(this.FrmMesReservations_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivres)).EndInit();
            this.tabPlaces.ResumeLayout(false);
            this.tabPlaces.PerformLayout();
            this.tabLivres.ResumeLayout(false);
            this.tabLivres.PerformLayout();
            this.tabReservations.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label        lblTitre;
        private System.Windows.Forms.CheckBox     chkHistorique;
        private System.Windows.Forms.DataGridView dgvReservations;
        private System.Windows.Forms.Button       btnModifier;
        private System.Windows.Forms.Button       btnAnnuler;
        private System.Windows.Forms.Button       btnFermer;
        private System.Windows.Forms.Label        lblInfo;

        // SPRINT4 (BF-33)
        private System.Windows.Forms.TabControl   tabReservations;
        private System.Windows.Forms.TabPage      tabPlaces;
        private System.Windows.Forms.TabPage      tabLivres;
        private System.Windows.Forms.CheckBox     chkHistoriqueLivres;
        private System.Windows.Forms.DataGridView dgvLivres;
        private System.Windows.Forms.Button       btnAnnulerLivre;
    }
}
