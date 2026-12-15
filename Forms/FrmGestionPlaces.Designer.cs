namespace ITStudentLibrary.Forms
{
    // SPRINT2 (BF-28) : designer de l'écran d'administration des salles et des places.
    // Un seul formulaire avec deux onglets, plus simple à naviguer pour l'admin.
    partial class FrmGestionPlaces
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabGestion          = new System.Windows.Forms.TabControl();
            this.tabSalles           = new System.Windows.Forms.TabPage();
            this.tabPlaces           = new System.Windows.Forms.TabPage();

            this.chkSallesInactives  = new System.Windows.Forms.CheckBox();
            this.dgvSalles           = new System.Windows.Forms.DataGridView();
            this.grpSalle            = new System.Windows.Forms.GroupBox();
            this.lblNomSalle         = new System.Windows.Forms.Label();
            this.txtNomSalle         = new System.Windows.Forms.TextBox();
            this.lblEtage            = new System.Windows.Forms.Label();
            this.nudEtage            = new System.Windows.Forms.NumericUpDown();
            this.lblCapacite         = new System.Windows.Forms.Label();
            this.nudCapacite         = new System.Windows.Forms.NumericUpDown();
            this.btnNouvelleSalle    = new System.Windows.Forms.Button();
            this.btnEnregistrerSalle = new System.Windows.Forms.Button();
            this.btnActiverSalle     = new System.Windows.Forms.Button();
            this.lblMessageSalle     = new System.Windows.Forms.Label();

            this.lblFiltreSalle      = new System.Windows.Forms.Label();
            this.cboFiltreSalle      = new System.Windows.Forms.ComboBox();
            this.chkPlacesInactives  = new System.Windows.Forms.CheckBox();
            this.dgvPlaces           = new System.Windows.Forms.DataGridView();
            this.grpPlace            = new System.Windows.Forms.GroupBox();
            this.lblNumeroPlace      = new System.Windows.Forms.Label();
            this.txtNumeroPlace      = new System.Windows.Forms.TextBox();
            this.lblSallePlace       = new System.Windows.Forms.Label();
            this.cboSallePlace       = new System.Windows.Forms.ComboBox();
            this.btnNouvellePlace    = new System.Windows.Forms.Button();
            this.btnEnregistrerPlace = new System.Windows.Forms.Button();
            this.btnActiverPlace     = new System.Windows.Forms.Button();
            this.lblMessagePlace     = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvSalles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlaces)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEtage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacite)).BeginInit();
            this.tabGestion.SuspendLayout();
            this.tabSalles.SuspendLayout();
            this.tabPlaces.SuspendLayout();
            this.grpSalle.SuspendLayout();
            this.grpPlace.SuspendLayout();
            this.SuspendLayout();

            var police = new System.Drawing.Font("Segoe UI", 9.5F);

            // ---- tabGestion ----
            this.tabGestion.Controls.Add(this.tabSalles);
            this.tabGestion.Controls.Add(this.tabPlaces);
            this.tabGestion.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.tabGestion.Font     = police;
            this.tabGestion.SelectedIndexChanged += new System.EventHandler(this.tabGestion_SelectedIndexChanged);

            // =================== Onglet Salles ===================
            this.tabSalles.Text    = "Salles";
            this.tabSalles.Padding = new System.Windows.Forms.Padding(8);

            this.chkSallesInactives.AutoSize = true;
            this.chkSallesInactives.Location = new System.Drawing.Point(12, 12);
            this.chkSallesInactives.Text     = "Afficher les salles désactivées";
            this.chkSallesInactives.CheckedChanged += new System.EventHandler(this.chkSallesInactives_CheckedChanged);

            this.dgvSalles.Location = new System.Drawing.Point(12, 42);
            this.dgvSalles.Size     = new System.Drawing.Size(540, 440);
            this.dgvSalles.SelectionChanged += new System.EventHandler(this.dgvSalles_SelectionChanged);

            this.grpSalle.Text     = "Salle sélectionnée";
            this.grpSalle.Location = new System.Drawing.Point(570, 36);
            this.grpSalle.Size     = new System.Drawing.Size(300, 330);
            this.grpSalle.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblNomSalle, this.txtNomSalle, this.lblEtage, this.nudEtage,
                this.lblCapacite, this.nudCapacite, this.btnNouvelleSalle,
                this.btnEnregistrerSalle, this.btnActiverSalle
            });

            this.lblNomSalle.AutoSize = true;
            this.lblNomSalle.Location = new System.Drawing.Point(15, 30);
            this.lblNomSalle.Text     = "Nom *";

            this.txtNomSalle.Location  = new System.Drawing.Point(15, 52);
            this.txtNomSalle.Size      = new System.Drawing.Size(270, 25);
            this.txtNomSalle.MaxLength = 100;

            this.lblEtage.AutoSize = true;
            this.lblEtage.Location = new System.Drawing.Point(15, 90);
            this.lblEtage.Text     = "Étage";

            this.nudEtage.Location = new System.Drawing.Point(15, 112);
            this.nudEtage.Size     = new System.Drawing.Size(100, 25);
            this.nudEtage.Minimum  = -5;
            this.nudEtage.Maximum  = 50;

            this.lblCapacite.AutoSize = true;
            this.lblCapacite.Location = new System.Drawing.Point(15, 150);
            this.lblCapacite.Text     = "Capacité * (> 0)";

            this.nudCapacite.Location = new System.Drawing.Point(15, 172);
            this.nudCapacite.Size     = new System.Drawing.Size(100, 25);
            this.nudCapacite.Minimum  = 1;
            this.nudCapacite.Maximum  = 1000;
            this.nudCapacite.Value    = 1;

            this.btnNouvelleSalle.Location = new System.Drawing.Point(15, 220);
            this.btnNouvelleSalle.Size     = new System.Drawing.Size(130, 32);
            this.btnNouvelleSalle.Text     = "Nouvelle salle";
            this.btnNouvelleSalle.Click   += new System.EventHandler(this.btnNouvelleSalle_Click);

            this.btnEnregistrerSalle.Location = new System.Drawing.Point(155, 220);
            this.btnEnregistrerSalle.Size     = new System.Drawing.Size(130, 32);
            this.btnEnregistrerSalle.Text     = "Enregistrer";
            this.btnEnregistrerSalle.Click   += new System.EventHandler(this.btnEnregistrerSalle_Click);

            this.btnActiverSalle.Location = new System.Drawing.Point(15, 265);
            this.btnActiverSalle.Size     = new System.Drawing.Size(270, 32);
            this.btnActiverSalle.Text     = "Désactiver la salle";
            this.btnActiverSalle.Click   += new System.EventHandler(this.btnActiverSalle_Click);

            this.lblMessageSalle.AutoSize = false;
            this.lblMessageSalle.Location = new System.Drawing.Point(570, 380);
            this.lblMessageSalle.Size     = new System.Drawing.Size(300, 60);
            this.lblMessageSalle.Text     = "";

            this.tabSalles.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.chkSallesInactives, this.dgvSalles, this.grpSalle, this.lblMessageSalle
            });

            // =================== Onglet Places ===================
            this.tabPlaces.Text    = "Places";
            this.tabPlaces.Padding = new System.Windows.Forms.Padding(8);

            this.lblFiltreSalle.AutoSize = true;
            this.lblFiltreSalle.Location = new System.Drawing.Point(12, 14);
            this.lblFiltreSalle.Text     = "Salle :";

            this.cboFiltreSalle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFiltreSalle.Location      = new System.Drawing.Point(62, 10);
            this.cboFiltreSalle.Size          = new System.Drawing.Size(240, 25);
            this.cboFiltreSalle.SelectedIndexChanged += new System.EventHandler(this.cboFiltreSalle_SelectedIndexChanged);

            this.chkPlacesInactives.AutoSize = true;
            this.chkPlacesInactives.Location = new System.Drawing.Point(320, 12);
            this.chkPlacesInactives.Text     = "Afficher les places désactivées";
            this.chkPlacesInactives.CheckedChanged += new System.EventHandler(this.chkPlacesInactives_CheckedChanged);

            this.dgvPlaces.Location = new System.Drawing.Point(12, 42);
            this.dgvPlaces.Size     = new System.Drawing.Size(540, 440);
            this.dgvPlaces.SelectionChanged += new System.EventHandler(this.dgvPlaces_SelectionChanged);

            this.grpPlace.Text     = "Place sélectionnée";
            this.grpPlace.Location = new System.Drawing.Point(570, 36);
            this.grpPlace.Size     = new System.Drawing.Size(300, 270);
            this.grpPlace.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblNumeroPlace, this.txtNumeroPlace, this.lblSallePlace, this.cboSallePlace,
                this.btnNouvellePlace, this.btnEnregistrerPlace, this.btnActiverPlace
            });

            this.lblNumeroPlace.AutoSize = true;
            this.lblNumeroPlace.Location = new System.Drawing.Point(15, 30);
            this.lblNumeroPlace.Text     = "Numéro *";

            this.txtNumeroPlace.Location  = new System.Drawing.Point(15, 52);
            this.txtNumeroPlace.Size      = new System.Drawing.Size(150, 25);
            this.txtNumeroPlace.MaxLength = 20;

            this.lblSallePlace.AutoSize = true;
            this.lblSallePlace.Location = new System.Drawing.Point(15, 90);
            this.lblSallePlace.Text     = "Salle *";

            this.cboSallePlace.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSallePlace.Location      = new System.Drawing.Point(15, 112);
            this.cboSallePlace.Size          = new System.Drawing.Size(270, 25);

            this.btnNouvellePlace.Location = new System.Drawing.Point(15, 160);
            this.btnNouvellePlace.Size     = new System.Drawing.Size(130, 32);
            this.btnNouvellePlace.Text     = "Nouvelle place";
            this.btnNouvellePlace.Click   += new System.EventHandler(this.btnNouvellePlace_Click);

            this.btnEnregistrerPlace.Location = new System.Drawing.Point(155, 160);
            this.btnEnregistrerPlace.Size     = new System.Drawing.Size(130, 32);
            this.btnEnregistrerPlace.Text     = "Enregistrer";
            this.btnEnregistrerPlace.Click   += new System.EventHandler(this.btnEnregistrerPlace_Click);

            this.btnActiverPlace.Location = new System.Drawing.Point(15, 205);
            this.btnActiverPlace.Size     = new System.Drawing.Size(270, 32);
            this.btnActiverPlace.Text     = "Désactiver la place";
            this.btnActiverPlace.Click   += new System.EventHandler(this.btnActiverPlace_Click);

            this.lblMessagePlace.AutoSize = false;
            this.lblMessagePlace.Location = new System.Drawing.Point(570, 320);
            this.lblMessagePlace.Size     = new System.Drawing.Size(300, 60);
            this.lblMessagePlace.Text     = "";

            this.tabPlaces.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblFiltreSalle, this.cboFiltreSalle, this.chkPlacesInactives,
                this.dgvPlaces, this.grpPlace, this.lblMessagePlace
            });

            // ---- FrmGestionPlaces ----
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.tabGestion);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.Name                = "FrmGestionPlaces";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text                = "Gérer les salles et les places";
            this.Load               += new System.EventHandler(this.FrmGestionPlaces_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvSalles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlaces)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEtage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacite)).EndInit();
            this.grpSalle.ResumeLayout(false);
            this.grpSalle.PerformLayout();
            this.grpPlace.ResumeLayout(false);
            this.grpPlace.PerformLayout();
            this.tabSalles.ResumeLayout(false);
            this.tabSalles.PerformLayout();
            this.tabPlaces.ResumeLayout(false);
            this.tabPlaces.PerformLayout();
            this.tabGestion.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl     tabGestion;
        private System.Windows.Forms.TabPage        tabSalles;
        private System.Windows.Forms.TabPage        tabPlaces;

        private System.Windows.Forms.CheckBox       chkSallesInactives;
        private System.Windows.Forms.DataGridView   dgvSalles;
        private System.Windows.Forms.GroupBox       grpSalle;
        private System.Windows.Forms.Label          lblNomSalle;
        private System.Windows.Forms.TextBox        txtNomSalle;
        private System.Windows.Forms.Label          lblEtage;
        private System.Windows.Forms.NumericUpDown  nudEtage;
        private System.Windows.Forms.Label          lblCapacite;
        private System.Windows.Forms.NumericUpDown  nudCapacite;
        private System.Windows.Forms.Button         btnNouvelleSalle;
        private System.Windows.Forms.Button         btnEnregistrerSalle;
        private System.Windows.Forms.Button         btnActiverSalle;
        private System.Windows.Forms.Label          lblMessageSalle;

        private System.Windows.Forms.Label          lblFiltreSalle;
        private System.Windows.Forms.ComboBox       cboFiltreSalle;
        private System.Windows.Forms.CheckBox       chkPlacesInactives;
        private System.Windows.Forms.DataGridView   dgvPlaces;
        private System.Windows.Forms.GroupBox       grpPlace;
        private System.Windows.Forms.Label          lblNumeroPlace;
        private System.Windows.Forms.TextBox        txtNumeroPlace;
        private System.Windows.Forms.Label          lblSallePlace;
        private System.Windows.Forms.ComboBox       cboSallePlace;
        private System.Windows.Forms.Button         btnNouvellePlace;
        private System.Windows.Forms.Button         btnEnregistrerPlace;
        private System.Windows.Forms.Button         btnActiverPlace;
        private System.Windows.Forms.Label          lblMessagePlace;
    }
}
