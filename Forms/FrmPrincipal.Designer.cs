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
            this.tsmiEmprunts          = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiGererEmprunts     = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiAdmin             = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTableauBord       = new System.Windows.Forms.ToolStripMenuItem();
            this.lblBienvenue          = new System.Windows.Forms.Label();

            // SPRINT2 : nouveaux éléments du menu (places de révision + déconnexion)
            // et timer d'inactivité (BF-11).
            this.components             = new System.ComponentModel.Container();
            this.tsmiPlaces             = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiConsulterPlaces    = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiReserverPlace      = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSeparateurPlaces   = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiGererSallesPlaces  = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSeDeconnecter      = new System.Windows.Forms.ToolStripMenuItem();
            this.timerInactivite        = new System.Windows.Forms.Timer(this.components);

            // SPRINT3 : catalogue (BF-30/31) et mes réservations (BF-23).
            this.tsmiCatalogue          = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiMesReservations    = new System.Windows.Forms.ToolStripMenuItem();

            // SPRINT4 : gestion des utilisateurs (BF-60).
            this.tsmiGererUtilisateurs  = new System.Windows.Forms.ToolStripMenuItem();

            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();

            // menuStrip1
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiComptes, this.tsmiPlaces, this.tsmiBibliotheque,
                this.tsmiEmprunts, this.tsmiAdmin, this.tsmiSeDeconnecter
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

            // SPRINT2 (BF-11) : libellé aligné sur le backlog
            this.tsmiDeconnexion.Text   = "Se déconnecter";
            this.tsmiDeconnexion.Click += new System.EventHandler(this.tsmiDeconnexion_Click);

            // ---- SPRINT2 : menu Places de révision (BF-20, BF-21, BF-28) ----
            this.tsmiPlaces.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiConsulterPlaces, this.tsmiReserverPlace, this.tsmiMesReservations,
                this.tsmiSeparateurPlaces, this.tsmiGererSallesPlaces
            });
            this.tsmiPlaces.Text = "Places de révision";

            this.tsmiConsulterPlaces.Text   = "Consulter les places...";
            this.tsmiConsulterPlaces.Click += new System.EventHandler(this.tsmiConsulterPlaces_Click);

            this.tsmiReserverPlace.Text   = "Réserver une place...";
            this.tsmiReserverPlace.Click += new System.EventHandler(this.tsmiReserverPlace_Click);

            // SPRINT3 (BF-23) ; SPRINT4 (BF-33) : places ET livres
            this.tsmiMesReservations.Text   = "Mes réservations (places et livres)...";
            this.tsmiMesReservations.Click += new System.EventHandler(this.tsmiMesReservations_Click);

            this.tsmiGererSallesPlaces.Text   = "Gérer les salles et les places...";
            this.tsmiGererSallesPlaces.Click += new System.EventHandler(this.tsmiGererSallesPlaces_Click);

            // ---- SPRINT2 (BF-11) : "Se déconnecter" toujours visible, à droite ----
            this.tsmiSeDeconnecter.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsmiSeDeconnecter.Text      = "Se déconnecter";
            this.tsmiSeDeconnecter.Click    += new System.EventHandler(this.tsmiDeconnexion_Click);

            // ---- SPRINT2 (BF-11) : contrôle d'inactivité toutes les 30 secondes ----
            this.timerInactivite.Interval = 30000;
            this.timerInactivite.Tick    += new System.EventHandler(this.timerInactivite_Tick);

            this.tsmiQuitter.Text   = "Quitter";
            this.tsmiQuitter.Click += new System.EventHandler(this.tsmiQuitter_Click);

            // ---- SPRINT3 : menu Bibliothèque (BF-30, BF-31, BF-37) ----
            // (l'ancien placeholder "Gérer les emplacements" est retiré : la
            // localisation est un simple attribut de LIVRE, pas un écran.)
            this.tsmiBibliotheque.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiCatalogue, this.tsmiGererLivres
            });
            this.tsmiBibliotheque.Text = "Bibliothèque";

            this.tsmiCatalogue.Text   = "Catalogue (recherche)...";
            this.tsmiCatalogue.Click += new System.EventHandler(this.tsmiCatalogue_Click);

            this.tsmiGererLivres.Text   = "Gérer les livres...";
            this.tsmiGererLivres.Click += new System.EventHandler(this.tsmiGererLivres_Click);

            // ---- SPRINT3 : menu Emprunts (BF-34) ----
            // SPRINT4 : l'ancien placeholder "Gérer les réservations" est retiré :
            // aucune user story ne donne d'écran de réservations au bibliothécaire.
            // Le résultat de la file d'attente s'affiche dans l'écran des prêts.
            this.tsmiEmprunts.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiGererEmprunts
            });
            this.tsmiEmprunts.Text = "Emprunts & Réservations";

            this.tsmiGererEmprunts.Text      = "Prêts et retours...";
            this.tsmiGererEmprunts.Click    += new System.EventHandler(this.tsmiGererEmprunts_Click);

            // ---- SPRINT4 : menu Administration (BF-60, BF-61) ----
            this.tsmiAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiGererUtilisateurs, this.tsmiTableauBord
            });
            this.tsmiAdmin.Text = "Administration";

            this.tsmiGererUtilisateurs.Text   = "Gérer les utilisateurs...";
            this.tsmiGererUtilisateurs.Click += new System.EventHandler(this.tsmiGererUtilisateurs_Click);

            this.tsmiTableauBord.Text   = "Tableau de bord...";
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
            this.FormClosed     += new System.Windows.Forms.FormClosedEventHandler(this.FrmPrincipal_FormClosed);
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
        private System.Windows.Forms.ToolStripMenuItem    tsmiEmprunts;
        private System.Windows.Forms.ToolStripMenuItem    tsmiGererEmprunts;
        private System.Windows.Forms.ToolStripMenuItem    tsmiAdmin;
        private System.Windows.Forms.ToolStripMenuItem    tsmiTableauBord;
        private System.Windows.Forms.Label                lblBienvenue;

        // SPRINT2
        private System.Windows.Forms.ToolStripMenuItem    tsmiPlaces;
        private System.Windows.Forms.ToolStripMenuItem    tsmiConsulterPlaces;
        private System.Windows.Forms.ToolStripMenuItem    tsmiReserverPlace;
        private System.Windows.Forms.ToolStripSeparator   tsmiSeparateurPlaces;
        private System.Windows.Forms.ToolStripMenuItem    tsmiGererSallesPlaces;
        private System.Windows.Forms.ToolStripMenuItem    tsmiSeDeconnecter;
        private System.Windows.Forms.Timer                timerInactivite;

        // SPRINT3
        private System.Windows.Forms.ToolStripMenuItem    tsmiCatalogue;
        private System.Windows.Forms.ToolStripMenuItem    tsmiMesReservations;

        // SPRINT4
        private System.Windows.Forms.ToolStripMenuItem    tsmiGererUtilisateurs;
    }
}
