namespace ITStudentLibrary.Forms
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1            = new System.Windows.Forms.MenuStrip();
            this.tsmiComptes           = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiCreerCompte       = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSeparateur1       = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiDeconnexion       = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiQuitter           = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiBibliotheque      = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiGererLivres       = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiGererEmplacement  = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiEmprunts          = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiGererEmprunts     = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiGererReservations = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiAdmin             = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTableauBord       = new System.Windows.Forms.ToolStripMenuItem();
            this.lblBienvenue          = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();

            // menuStrip1
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiComptes, this.tsmiBibliotheque,
                this.tsmiEmprunts, this.tsmiAdmin
            });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name     = "menuStrip1";
            this.menuStrip1.Size     = new System.Drawing.Size(800, 24);
            this.menuStrip1.Text     = "menuStrip1";

            // ---- Menu Comptes ----
            this.tsmiComptes.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiCreerCompte, this.tsmiSeparateur1,
                this.tsmiDeconnexion, this.tsmiQuitter
            });
            this.tsmiComptes.Text = "Comptes";

            this.tsmiCreerCompte.Text   = "Créer un compte...";
            this.tsmiCreerCompte.Click += new System.EventHandler(this.tsmiCreerCompte_Click);

            this.tsmiDeconnexion.Text   = "Déconnexion";
            this.tsmiDeconnexion.Click += new System.EventHandler(this.tsmiDeconnexion_Click);

            this.tsmiQuitter.Text   = "Quitter";
            this.tsmiQuitter.Click += new System.EventHandler(this.tsmiQuitter_Click);

            // ---- Menu Bibliothèque (Sprint 2+, désactivé) ----
            this.tsmiBibliotheque.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiGererLivres, this.tsmiGererEmplacement
            });
            this.tsmiBibliotheque.Text    = "Bibliothèque";
            this.tsmiBibliotheque.Enabled = false;

            this.tsmiGererLivres.Text      = "Gérer les livres [Sprint 2]";
            this.tsmiGererLivres.Click    += new System.EventHandler(this.tsmiGererLivres_Click);

            this.tsmiGererEmplacement.Text   = "Gérer les emplacements [Sprint 3]";
            this.tsmiGererEmplacement.Click += new System.EventHandler(this.tsmiGererEmplacement_Click);

            // ---- Menu Emprunts/Réservations (Sprint 3+, désactivé) ----
            this.tsmiEmprunts.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiGererEmprunts, this.tsmiGererReservations
            });
            this.tsmiEmprunts.Text    = "Emprunts & Réservations";
            this.tsmiEmprunts.Enabled = false;

            this.tsmiGererEmprunts.Text      = "Gérer les emprunts [Sprint 3]";
            this.tsmiGererEmprunts.Click    += new System.EventHandler(this.tsmiGererEmprunts_Click);

            this.tsmiGererReservations.Text   = "Gérer les réservations [Sprint 4]";
            this.tsmiGererReservations.Click += new System.EventHandler(this.tsmiGererReservations_Click);

            // ---- Menu Administration (Sprint 4+, désactivé) ----
            this.tsmiAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiTableauBord
            });
            this.tsmiAdmin.Text    = "Administration";
            this.tsmiAdmin.Enabled = false;

            this.tsmiTableauBord.Text   = "Tableau de bord [Sprint 4]";
            this.tsmiTableauBord.Click += new System.EventHandler(this.tsmiTableauBord_Click);

            // lblBienvenue
            this.lblBienvenue.AutoSize  = false;
            this.lblBienvenue.Dock      = System.Windows.Forms.DockStyle.Top;
            this.lblBienvenue.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBienvenue.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblBienvenue.Location  = new System.Drawing.Point(0, 24);
            this.lblBienvenue.Padding   = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.lblBienvenue.Size      = new System.Drawing.Size(800, 60);
            this.lblBienvenue.Text      = "Bienvenue";
            this.lblBienvenue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // FrmPrincipal
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.lblBienvenue);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip   = this.menuStrip1;
            this.Name            = "FrmPrincipal";
            this.Text            = "IT Student Library";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load           += new System.EventHandler(this.FrmPrincipal_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip            menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem    tsmiComptes;
        private System.Windows.Forms.ToolStripMenuItem    tsmiCreerCompte;
        private System.Windows.Forms.ToolStripSeparator   tsmiSeparateur1;
        private System.Windows.Forms.ToolStripMenuItem    tsmiDeconnexion;
        private System.Windows.Forms.ToolStripMenuItem    tsmiQuitter;
        private System.Windows.Forms.ToolStripMenuItem    tsmiBibliotheque;
        private System.Windows.Forms.ToolStripMenuItem    tsmiGererLivres;
        private System.Windows.Forms.ToolStripMenuItem    tsmiGererEmplacement;
        private System.Windows.Forms.ToolStripMenuItem    tsmiEmprunts;
        private System.Windows.Forms.ToolStripMenuItem    tsmiGererEmprunts;
        private System.Windows.Forms.ToolStripMenuItem    tsmiGererReservations;
        private System.Windows.Forms.ToolStripMenuItem    tsmiAdmin;
        private System.Windows.Forms.ToolStripMenuItem    tsmiTableauBord;
        private System.Windows.Forms.Label                lblBienvenue;
    }
}
