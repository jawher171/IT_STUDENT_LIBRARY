namespace ITStudentLibrary.Forms
{
    // SPRINT4 (BF-60) : designer de l'écran "Gérer les utilisateurs et les rôles".
    partial class FrmUtilisateurs
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre         = new System.Windows.Forms.Label();
            this.lblRecherche     = new System.Windows.Forms.Label();
            this.txtRecherche     = new System.Windows.Forms.TextBox();
            this.cboFiltreRole    = new System.Windows.Forms.ComboBox();
            this.btnRechercher    = new System.Windows.Forms.Button();
            this.dgvUtilisateurs  = new System.Windows.Forms.DataGridView();
            this.grpAction        = new System.Windows.Forms.GroupBox();
            this.lblNouveauRole   = new System.Windows.Forms.Label();
            this.cboNouveauRole   = new System.Windows.Forms.ComboBox();
            this.btnChangerRole   = new System.Windows.Forms.Button();
            this.btnActiver       = new System.Windows.Forms.Button();
            this.btnDesactiver    = new System.Windows.Forms.Button();
            this.btnDebloquer     = new System.Windows.Forms.Button();
            this.lblMessage       = new System.Windows.Forms.Label();
            this.btnFermer        = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUtilisateurs)).BeginInit();
            this.grpAction.SuspendLayout();
            this.SuspendLayout();

            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitre.Location  = new System.Drawing.Point(20, 15);
            this.lblTitre.Size      = new System.Drawing.Size(600, 30);
            this.lblTitre.Text      = "Gestion des utilisateurs et des rôles";

            // ---- Recherche ----
            this.lblRecherche.Location = new System.Drawing.Point(20, 58);
            this.lblRecherche.Size     = new System.Drawing.Size(90, 22);
            this.lblRecherche.Text     = "Rechercher";

            this.txtRecherche.Location  = new System.Drawing.Point(110, 55);
            this.txtRecherche.Size      = new System.Drawing.Size(280, 25);
            this.txtRecherche.MaxLength = 100;
            this.txtRecherche.KeyDown  += new System.Windows.Forms.KeyEventHandler(this.txtRecherche_KeyDown);

            this.cboFiltreRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFiltreRole.Location      = new System.Drawing.Point(400, 55);
            this.cboFiltreRole.Size          = new System.Drawing.Size(170, 25);
            this.cboFiltreRole.SelectionChangeCommitted += new System.EventHandler(this.BtnRechercher_Click);

            this.btnRechercher.Location = new System.Drawing.Point(580, 53);
            this.btnRechercher.Size     = new System.Drawing.Size(110, 30);
            this.btnRechercher.Text     = "Rechercher";
            this.btnRechercher.Click   += new System.EventHandler(this.BtnRechercher_Click);

            // ---- Liste ----
            this.dgvUtilisateurs.Location = new System.Drawing.Point(20, 92);
            this.dgvUtilisateurs.Size     = new System.Drawing.Size(860, 300);
            this.dgvUtilisateurs.SelectionChanged += new System.EventHandler(this.dgvUtilisateurs_SelectionChanged);

            // ---- Actions sur l'utilisateur sélectionné ----
            this.grpAction.Location = new System.Drawing.Point(20, 402);
            this.grpAction.Size     = new System.Drawing.Size(860, 70);
            this.grpAction.Text     = "Utilisateur sélectionné";
            this.grpAction.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblNouveauRole, this.cboNouveauRole, this.btnChangerRole,
                this.btnActiver, this.btnDesactiver, this.btnDebloquer
            });

            this.lblNouveauRole.Location = new System.Drawing.Point(12, 30);
            this.lblNouveauRole.Size     = new System.Drawing.Size(85, 22);
            this.lblNouveauRole.Text     = "Nouveau rôle";

            this.cboNouveauRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNouveauRole.Location      = new System.Drawing.Point(100, 27);
            this.cboNouveauRole.Size          = new System.Drawing.Size(160, 25);

            this.btnChangerRole.Location = new System.Drawing.Point(270, 25);
            this.btnChangerRole.Size     = new System.Drawing.Size(150, 30);
            this.btnChangerRole.Text     = "Changer le rôle";
            this.btnChangerRole.Click   += new System.EventHandler(this.BtnChangerRole_Click);

            this.btnActiver.Location = new System.Drawing.Point(440, 25);
            this.btnActiver.Size     = new System.Drawing.Size(120, 30);
            this.btnActiver.Text     = "Activer";
            this.btnActiver.Click   += new System.EventHandler(this.BtnActiver_Click);

            this.btnDesactiver.Location = new System.Drawing.Point(570, 25);
            this.btnDesactiver.Size     = new System.Drawing.Size(120, 30);
            this.btnDesactiver.Text     = "Désactiver";
            this.btnDesactiver.Click   += new System.EventHandler(this.BtnDesactiver_Click);

            this.btnDebloquer.Location = new System.Drawing.Point(700, 25);
            this.btnDebloquer.Size     = new System.Drawing.Size(145, 30);
            this.btnDebloquer.Text     = "Débloquer";
            this.btnDebloquer.Click   += new System.EventHandler(this.BtnDebloquer_Click);

            // ---- Bas de fenêtre ----
            this.lblMessage.AutoSize = false;
            this.lblMessage.Location = new System.Drawing.Point(20, 480);
            this.lblMessage.Size     = new System.Drawing.Size(730, 44);
            this.lblMessage.Text     = "";

            this.btnFermer.Location     = new System.Drawing.Point(770, 486);
            this.btnFermer.Size         = new System.Drawing.Size(110, 32);
            this.btnFermer.Text         = "Fermer";
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(900, 535);
            this.Font                = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre, this.lblRecherche, this.txtRecherche, this.cboFiltreRole,
                this.btnRechercher, this.dgvUtilisateurs, this.grpAction,
                this.lblMessage, this.btnFermer
            });
            this.CancelButton    = this.btnFermer;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "FrmUtilisateurs";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Gérer les utilisateurs";
            this.Load           += new System.EventHandler(this.FrmUtilisateurs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUtilisateurs)).EndInit();
            this.grpAction.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label        lblTitre;
        private System.Windows.Forms.Label        lblRecherche;
        private System.Windows.Forms.TextBox      txtRecherche;
        private System.Windows.Forms.ComboBox     cboFiltreRole;
        private System.Windows.Forms.Button       btnRechercher;
        private System.Windows.Forms.DataGridView dgvUtilisateurs;
        private System.Windows.Forms.GroupBox     grpAction;
        private System.Windows.Forms.Label        lblNouveauRole;
        private System.Windows.Forms.ComboBox     cboNouveauRole;
        private System.Windows.Forms.Button       btnChangerRole;
        private System.Windows.Forms.Button       btnActiver;
        private System.Windows.Forms.Button       btnDesactiver;
        private System.Windows.Forms.Button       btnDebloquer;
        private System.Windows.Forms.Label        lblMessage;
        private System.Windows.Forms.Button       btnFermer;
    }
}
