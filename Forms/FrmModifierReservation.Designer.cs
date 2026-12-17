namespace ITStudentLibrary.Forms
{
    // SPRINT3 (BF-23) : designer de la petite fenêtre "Modifier ma réservation".
    // Même disposition que FrmReservation (Sprint 2), sans le choix de la place.
    partial class FrmModifierReservation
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
            this.lblPlace       = new System.Windows.Forms.Label();
            this.lblDate        = new System.Windows.Forms.Label();
            this.dtpDate        = new System.Windows.Forms.DateTimePicker();
            this.lblDebut       = new System.Windows.Forms.Label();
            this.dtpDebut       = new System.Windows.Forms.DateTimePicker();
            this.lblFin         = new System.Windows.Forms.Label();
            this.dtpFin         = new System.Windows.Forms.DateTimePicker();
            this.lblRegles      = new System.Windows.Forms.Label();
            this.lblMessage     = new System.Windows.Forms.Label();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.btnFermer      = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitre.Location  = new System.Drawing.Point(20, 15);
            this.lblTitre.Size      = new System.Drawing.Size(380, 30);
            this.lblTitre.Text      = "Modifier ma réservation";

            // Place : affichée, non modifiable (on ne change que le créneau)
            this.lblPlace.AutoSize = false;
            this.lblPlace.Font     = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPlace.Location = new System.Drawing.Point(20, 55);
            this.lblPlace.Size     = new System.Drawing.Size(380, 45);
            this.lblPlace.Text     = "";

            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(20, 105);
            this.lblDate.Text     = "Nouvelle date";

            this.dtpDate.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(20, 127);
            this.dtpDate.Size     = new System.Drawing.Size(130, 25);

            this.lblDebut.AutoSize = true;
            this.lblDebut.Location = new System.Drawing.Point(170, 105);
            this.lblDebut.Text     = "Heure de début";

            this.dtpDebut.Format       = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDebut.CustomFormat = "HH:mm";
            this.dtpDebut.ShowUpDown   = true;
            this.dtpDebut.Location     = new System.Drawing.Point(170, 127);
            this.dtpDebut.Size         = new System.Drawing.Size(100, 25);

            this.lblFin.AutoSize = true;
            this.lblFin.Location = new System.Drawing.Point(290, 105);
            this.lblFin.Text     = "Heure de fin";

            this.dtpFin.Format       = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFin.CustomFormat = "HH:mm";
            this.dtpFin.ShowUpDown   = true;
            this.dtpFin.Location     = new System.Drawing.Point(290, 127);
            this.dtpFin.Size         = new System.Drawing.Size(110, 25);

            this.lblRegles.AutoSize  = false;
            this.lblRegles.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblRegles.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
            this.lblRegles.Location  = new System.Drawing.Point(20, 165);
            this.lblRegles.Size      = new System.Drawing.Size(380, 36);
            this.lblRegles.Text      = "";

            this.lblMessage.AutoSize  = false;
            this.lblMessage.ForeColor = System.Drawing.Color.Red;
            this.lblMessage.Location  = new System.Drawing.Point(20, 205);
            this.lblMessage.Size      = new System.Drawing.Size(380, 50);
            this.lblMessage.Text      = "";

            this.btnEnregistrer.Location = new System.Drawing.Point(160, 262);
            this.btnEnregistrer.Size     = new System.Drawing.Size(115, 32);
            this.btnEnregistrer.Text     = "Enregistrer";
            this.btnEnregistrer.Click   += new System.EventHandler(this.BtnEnregistrer_Click);

            this.btnFermer.Location     = new System.Drawing.Point(285, 262);
            this.btnFermer.Size         = new System.Drawing.Size(115, 32);
            this.btnFermer.Text         = "Fermer";
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(420, 310);
            this.Font                = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre, this.lblPlace, this.lblDate, this.dtpDate,
                this.lblDebut, this.dtpDebut, this.lblFin, this.dtpFin,
                this.lblRegles, this.lblMessage, this.btnEnregistrer, this.btnFermer
            });
            this.AcceptButton    = this.btnEnregistrer;
            this.CancelButton    = this.btnFermer;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "FrmModifierReservation";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Modifier une réservation";
            this.Load           += new System.EventHandler(this.FrmModifierReservation_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label          lblTitre;
        private System.Windows.Forms.Label          lblPlace;
        private System.Windows.Forms.Label          lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label          lblDebut;
        private System.Windows.Forms.DateTimePicker dtpDebut;
        private System.Windows.Forms.Label          lblFin;
        private System.Windows.Forms.DateTimePicker dtpFin;
        private System.Windows.Forms.Label          lblRegles;
        private System.Windows.Forms.Label          lblMessage;
        private System.Windows.Forms.Button         btnEnregistrer;
        private System.Windows.Forms.Button         btnFermer;
    }
}
