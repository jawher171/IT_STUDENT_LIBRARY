namespace ITStudentLibrary.Forms
{
    // SPRINT2 (BF-21) : designer de la fenêtre de réservation d'une place.
    partial class FrmReservation
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre     = new System.Windows.Forms.Label();
            this.lblPlace     = new System.Windows.Forms.Label();
            this.cboPlace     = new System.Windows.Forms.ComboBox();
            this.lblDate      = new System.Windows.Forms.Label();
            this.dtpDate      = new System.Windows.Forms.DateTimePicker();
            this.lblDebut     = new System.Windows.Forms.Label();
            this.dtpDebut     = new System.Windows.Forms.DateTimePicker();
            this.lblFin       = new System.Windows.Forms.Label();
            this.dtpFin       = new System.Windows.Forms.DateTimePicker();
            this.lblRegles    = new System.Windows.Forms.Label();
            this.lblMessage   = new System.Windows.Forms.Label();
            this.btnReserver  = new System.Windows.Forms.Button();
            this.btnFermer    = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitre
            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitre.Location  = new System.Drawing.Point(20, 15);
            this.lblTitre.Size      = new System.Drawing.Size(380, 30);
            this.lblTitre.Text      = "Réserver une place";

            // Place
            this.lblPlace.AutoSize = true;
            this.lblPlace.Location = new System.Drawing.Point(20, 60);
            this.lblPlace.Text     = "Place";

            this.cboPlace.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPlace.Location      = new System.Drawing.Point(20, 82);
            this.cboPlace.Size          = new System.Drawing.Size(380, 25);

            // Date
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(20, 120);
            this.lblDate.Text     = "Date";

            this.dtpDate.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(20, 142);
            this.dtpDate.Size     = new System.Drawing.Size(130, 25);

            // Début
            this.lblDebut.AutoSize = true;
            this.lblDebut.Location = new System.Drawing.Point(170, 120);
            this.lblDebut.Text     = "Heure de début";

            this.dtpDebut.Format       = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDebut.CustomFormat = "HH:mm";
            this.dtpDebut.ShowUpDown   = true;
            this.dtpDebut.Location     = new System.Drawing.Point(170, 142);
            this.dtpDebut.Size         = new System.Drawing.Size(100, 25);

            // Fin
            this.lblFin.AutoSize = true;
            this.lblFin.Location = new System.Drawing.Point(290, 120);
            this.lblFin.Text     = "Heure de fin";

            this.dtpFin.Format       = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFin.CustomFormat = "HH:mm";
            this.dtpFin.ShowUpDown   = true;
            this.dtpFin.Location     = new System.Drawing.Point(290, 142);
            this.dtpFin.Size         = new System.Drawing.Size(110, 25);

            // lblRegles : horaires d'ouverture et durée max, remplis au chargement
            this.lblRegles.AutoSize  = false;
            this.lblRegles.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblRegles.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblRegles.Location  = new System.Drawing.Point(20, 180);
            this.lblRegles.Size      = new System.Drawing.Size(380, 36);
            this.lblRegles.Text      = "";

            // lblMessage
            this.lblMessage.AutoSize  = false;
            this.lblMessage.ForeColor = System.Drawing.Color.Red;
            this.lblMessage.Location  = new System.Drawing.Point(20, 220);
            this.lblMessage.Size      = new System.Drawing.Size(380, 44);
            this.lblMessage.Text      = "";

            // Boutons
            this.btnReserver.Location = new System.Drawing.Point(160, 275);
            this.btnReserver.Size     = new System.Drawing.Size(115, 32);
            this.btnReserver.Text     = "Réserver";
            this.btnReserver.Click   += new System.EventHandler(this.BtnReserver_Click);

            this.btnFermer.Location     = new System.Drawing.Point(285, 275);
            this.btnFermer.Size         = new System.Drawing.Size(115, 32);
            this.btnFermer.Text         = "Fermer";
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // FrmReservation
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(420, 325);
            this.Font                = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre, this.lblPlace, this.cboPlace, this.lblDate, this.dtpDate,
                this.lblDebut, this.dtpDebut, this.lblFin, this.dtpFin,
                this.lblRegles, this.lblMessage, this.btnReserver, this.btnFermer
            });
            this.AcceptButton    = this.btnReserver;
            this.CancelButton    = this.btnFermer;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "FrmReservation";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Réservation d'une place";
            this.Load           += new System.EventHandler(this.FrmReservation_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label          lblTitre;
        private System.Windows.Forms.Label          lblPlace;
        private System.Windows.Forms.ComboBox       cboPlace;
        private System.Windows.Forms.Label          lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label          lblDebut;
        private System.Windows.Forms.DateTimePicker dtpDebut;
        private System.Windows.Forms.Label          lblFin;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.Label          lblRegles;
        private System.Windows.Forms.Label          lblMessage;
        private System.Windows.Forms.Button         btnReserver;
        private System.Windows.Forms.Button         btnFermer;
    }
}
