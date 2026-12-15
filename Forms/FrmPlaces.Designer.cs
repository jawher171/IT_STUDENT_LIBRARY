namespace ITStudentLibrary.Forms
{
    // SPRINT2 (BF-20) : designer de l'écran "Consulter les places".
    // En haut les filtres (date, créneau, salle), au milieu la grille, en bas
    // la légende et le bouton Réserver.
    partial class FrmPlaces
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblDate        = new System.Windows.Forms.Label();
            this.dtpDate        = new System.Windows.Forms.DateTimePicker();
            this.lblDebut       = new System.Windows.Forms.Label();
            this.dtpDebut       = new System.Windows.Forms.DateTimePicker();
            this.lblFin         = new System.Windows.Forms.Label();
            this.dtpFin         = new System.Windows.Forms.DateTimePicker();
            this.lblSalle       = new System.Windows.Forms.Label();
            this.cboSalle       = new System.Windows.Forms.ComboBox();
            this.btnRechercher  = new System.Windows.Forms.Button();
            this.dgvPlaces      = new System.Windows.Forms.DataGridView();
            this.lblInfo        = new System.Windows.Forms.Label();
            this.btnReserver    = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvPlaces)).BeginInit();
            this.SuspendLayout();

            var police = new System.Drawing.Font("Segoe UI", 9.5F);

            // ---- Filtres ----
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(15, 15);
            this.lblDate.Text     = "Date";

            this.dtpDate.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(15, 37);
            this.dtpDate.Size     = new System.Drawing.Size(130, 25);

            this.lblDebut.AutoSize = true;
            this.lblDebut.Location = new System.Drawing.Point(160, 15);
            this.lblDebut.Text     = "Début";

            this.dtpDebut.Format       = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDebut.CustomFormat = "HH:mm";
            this.dtpDebut.ShowUpDown   = true;
            this.dtpDebut.Location     = new System.Drawing.Point(160, 37);
            this.dtpDebut.Size         = new System.Drawing.Size(80, 25);

            this.lblFin.AutoSize = true;
            this.lblFin.Location = new System.Drawing.Point(255, 15);
            this.lblFin.Text     = "Fin";

            this.dtpFin.Format       = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFin.CustomFormat = "HH:mm";
            this.dtpFin.ShowUpDown   = true;
            this.dtpFin.Location     = new System.Drawing.Point(255, 37);
            this.dtpFin.Size         = new System.Drawing.Size(80, 25);

            this.lblSalle.AutoSize = true;
            this.lblSalle.Location = new System.Drawing.Point(350, 15);
            this.lblSalle.Text     = "Salle";

            this.cboSalle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSalle.Location      = new System.Drawing.Point(350, 37);
            this.cboSalle.Size          = new System.Drawing.Size(230, 25);

            this.btnRechercher.Location = new System.Drawing.Point(600, 34);
            this.btnRechercher.Size     = new System.Drawing.Size(140, 30);
            this.btnRechercher.Text     = "Rechercher";
            this.btnRechercher.Click   += new System.EventHandler(this.BtnRechercher_Click);

            // ---- Grille ----
            this.dgvPlaces.Location = new System.Drawing.Point(15, 80);
            this.dgvPlaces.Size     = new System.Drawing.Size(725, 370);
            this.dgvPlaces.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPlaces_CellDoubleClick);

            // ---- Bas de l'écran ----
            this.lblInfo.AutoSize = false;
            this.lblInfo.Location = new System.Drawing.Point(15, 460);
            this.lblInfo.Size     = new System.Drawing.Size(560, 40);
            this.lblInfo.Text     = "";

            this.btnReserver.Location = new System.Drawing.Point(600, 462);
            this.btnReserver.Size     = new System.Drawing.Size(140, 32);
            this.btnReserver.Text     = "Réserver";
            this.btnReserver.Enabled  = false;
            this.btnReserver.Click   += new System.EventHandler(this.BtnReserver_Click);

            // ---- FrmPlaces ----
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(760, 510);
            this.Font                = police;
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblDate, this.dtpDate, this.lblDebut, this.dtpDebut,
                this.lblFin, this.dtpFin, this.lblSalle, this.cboSalle,
                this.btnRechercher, this.dgvPlaces, this.lblInfo, this.btnReserver
            });
            this.AcceptButton        = this.btnRechercher;
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.Name                = "FrmPlaces";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text                = "Consulter les places";
            this.Load               += new System.EventHandler(this.FrmPlaces_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvPlaces)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label          lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label          lblDebut;
        private System.Windows.Forms.DateTimePicker dtpDebut;
        private System.Windows.Forms.Label          lblFin;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.Label          lblSalle;
        private System.Windows.Forms.ComboBox       cboSalle;
        private System.Windows.Forms.Button         btnRechercher;
        private System.Windows.Forms.DataGridView   dgvPlaces;
        private System.Windows.Forms.Label          lblInfo;
        private System.Windows.Forms.Button         btnReserver;
    }
}
