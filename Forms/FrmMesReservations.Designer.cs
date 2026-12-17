namespace ITStudentLibrary.Forms
{
    // SPRINT3 (BF-23) : designer de l'écran "Mes réservations" (places de révision).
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).BeginInit();
            this.SuspendLayout();

            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitre.Location  = new System.Drawing.Point(20, 15);
            this.lblTitre.Size      = new System.Drawing.Size(500, 30);
            this.lblTitre.Text      = "Mes réservations de places";

            this.chkHistorique.AutoSize = true;
            this.chkHistorique.Location = new System.Drawing.Point(20, 55);
            this.chkHistorique.Text     = "Afficher aussi les réservations passées et annulées";
            this.chkHistorique.CheckedChanged += new System.EventHandler(this.chkHistorique_CheckedChanged);

            this.dgvReservations.Location = new System.Drawing.Point(20, 85);
            this.dgvReservations.Size     = new System.Drawing.Size(720, 300);
            this.dgvReservations.SelectionChanged += new System.EventHandler(this.dgvReservations_SelectionChanged);

            this.btnModifier.Location = new System.Drawing.Point(300, 398);
            this.btnModifier.Size     = new System.Drawing.Size(115, 32);
            this.btnModifier.Text     = "Modifier...";
            this.btnModifier.Click   += new System.EventHandler(this.BtnModifier_Click);

            this.btnAnnuler.Location = new System.Drawing.Point(425, 398);
            this.btnAnnuler.Size     = new System.Drawing.Size(195, 32);
            this.btnAnnuler.Text     = "Annuler la réservation";
            this.btnAnnuler.Click   += new System.EventHandler(this.BtnAnnuler_Click);

            this.btnFermer.Location     = new System.Drawing.Point(630, 398);
            this.btnFermer.Size         = new System.Drawing.Size(110, 32);
            this.btnFermer.Text         = "Fermer";
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.lblInfo.AutoSize = false;
            this.lblInfo.Location = new System.Drawing.Point(20, 440);
            this.lblInfo.Size     = new System.Drawing.Size(720, 40);
            this.lblInfo.Text     = "";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(760, 490);
            this.Font                = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre, this.chkHistorique, this.dgvReservations,
                this.btnModifier, this.btnAnnuler, this.btnFermer, this.lblInfo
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
    }
}
