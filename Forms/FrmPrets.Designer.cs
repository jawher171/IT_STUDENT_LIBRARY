namespace ITStudentLibrary.Forms
{
    // SPRINT3 (BF-34) : designer de l'écran du bibliothécaire pour les prêts et retours.
    partial class FrmPrets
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
            this.grpPret        = new System.Windows.Forms.GroupBox();
            this.lblMatricule   = new System.Windows.Forms.Label();
            this.txtMatricule   = new System.Windows.Forms.TextBox();
            this.lblCodePret    = new System.Windows.Forms.Label();
            this.txtCodePret    = new System.Windows.Forms.TextBox();
            this.btnPreter      = new System.Windows.Forms.Button();
            this.lblDureePret   = new System.Windows.Forms.Label();
            this.grpRetour      = new System.Windows.Forms.GroupBox();
            this.lblCodeRetour  = new System.Windows.Forms.Label();
            this.txtCodeRetour  = new System.Windows.Forms.TextBox();
            this.btnRetour      = new System.Windows.Forms.Button();
            this.lblAideRetour  = new System.Windows.Forms.Label();
            this.lblMessage     = new System.Windows.Forms.Label();
            this.lblEnCours     = new System.Windows.Forms.Label();
            this.btnActualiser  = new System.Windows.Forms.Button();
            this.dgvPrets       = new System.Windows.Forms.DataGridView();
            this.btnFermer      = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrets)).BeginInit();
            this.grpPret.SuspendLayout();
            this.grpRetour.SuspendLayout();
            this.SuspendLayout();

            var italique = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            var gris     = System.Drawing.Color.FromArgb(90, 90, 90);

            // lblTitre
            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitre.Location  = new System.Drawing.Point(20, 12);
            this.lblTitre.Size      = new System.Drawing.Size(600, 30);
            this.lblTitre.Text      = "Prêts et retours";

            // ---- Zone Prêt ----
            this.grpPret.Text     = "Enregistrer un prêt";
            this.grpPret.Location = new System.Drawing.Point(20, 50);
            this.grpPret.Size     = new System.Drawing.Size(420, 150);
            this.grpPret.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblMatricule, this.txtMatricule, this.lblCodePret, this.txtCodePret,
                this.btnPreter, this.lblDureePret
            });

            this.lblMatricule.AutoSize = true;
            this.lblMatricule.Location = new System.Drawing.Point(15, 27);
            this.lblMatricule.Text     = "Matricule de l'emprunteur";
            this.txtMatricule.Location  = new System.Drawing.Point(15, 49);
            this.txtMatricule.Size      = new System.Drawing.Size(190, 25);
            this.txtMatricule.MaxLength = 30;

            this.lblCodePret.AutoSize = true;
            this.lblCodePret.Location = new System.Drawing.Point(215, 27);
            this.lblCodePret.Text     = "Code de l'exemplaire";
            this.txtCodePret.Location  = new System.Drawing.Point(215, 49);
            this.txtCodePret.Size      = new System.Drawing.Size(190, 25);
            this.txtCodePret.MaxLength = 30;
            this.txtCodePret.KeyDown  += new System.Windows.Forms.KeyEventHandler(this.txtCodePret_KeyDown);

            this.btnPreter.Location = new System.Drawing.Point(15, 88);
            this.btnPreter.Size     = new System.Drawing.Size(190, 32);
            this.btnPreter.Text     = "Prêter";
            this.btnPreter.Click   += new System.EventHandler(this.BtnPreter_Click);

            this.lblDureePret.AutoSize  = false;
            this.lblDureePret.Font      = italique;
            this.lblDureePret.ForeColor = gris;
            this.lblDureePret.Location  = new System.Drawing.Point(215, 85);
            this.lblDureePret.Size      = new System.Drawing.Size(195, 50);
            this.lblDureePret.Text      = "";

            // ---- Zone Retour ----
            this.grpRetour.Text     = "Enregistrer un retour";
            this.grpRetour.Location = new System.Drawing.Point(460, 50);
            this.grpRetour.Size     = new System.Drawing.Size(420, 150);
            this.grpRetour.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblCodeRetour, this.txtCodeRetour, this.btnRetour, this.lblAideRetour
            });

            this.lblCodeRetour.AutoSize = true;
            this.lblCodeRetour.Location = new System.Drawing.Point(15, 27);
            this.lblCodeRetour.Text     = "Code de l'exemplaire rendu";
            this.txtCodeRetour.Location  = new System.Drawing.Point(15, 49);
            this.txtCodeRetour.Size      = new System.Drawing.Size(190, 25);
            this.txtCodeRetour.MaxLength = 30;
            this.txtCodeRetour.KeyDown  += new System.Windows.Forms.KeyEventHandler(this.txtCodeRetour_KeyDown);

            this.btnRetour.Location = new System.Drawing.Point(15, 88);
            this.btnRetour.Size     = new System.Drawing.Size(190, 32);
            this.btnRetour.Text     = "Retour";
            this.btnRetour.Click   += new System.EventHandler(this.BtnRetour_Click);

            this.lblAideRetour.AutoSize  = false;
            this.lblAideRetour.Font      = italique;
            this.lblAideRetour.ForeColor = gris;
            this.lblAideRetour.Location  = new System.Drawing.Point(215, 49);
            this.lblAideRetour.Size      = new System.Drawing.Size(195, 80);
            this.lblAideRetour.Text      = "Astuce : double-cliquez sur un prêt en cours pour remplir ce code.";

            // ---- Message de résultat ----
            this.lblMessage.AutoSize = false;
            this.lblMessage.Font     = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMessage.Location = new System.Drawing.Point(20, 208);
            this.lblMessage.Size     = new System.Drawing.Size(860, 40);
            this.lblMessage.Text     = "";

            // ---- Prêts en cours ----
            this.lblEnCours.AutoSize = false;
            this.lblEnCours.Font     = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEnCours.Location = new System.Drawing.Point(20, 258);
            this.lblEnCours.Size     = new System.Drawing.Size(600, 25);
            this.lblEnCours.Text     = "Prêts en cours";

            this.btnActualiser.Location = new System.Drawing.Point(760, 254);
            this.btnActualiser.Size     = new System.Drawing.Size(120, 29);
            this.btnActualiser.Text     = "Actualiser";
            this.btnActualiser.Click   += new System.EventHandler(this.BtnActualiser_Click);

            this.dgvPrets.Location = new System.Drawing.Point(20, 290);
            this.dgvPrets.Size     = new System.Drawing.Size(860, 255);
            this.dgvPrets.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPrets_CellDoubleClick);

            this.btnFermer.Location     = new System.Drawing.Point(760, 555);
            this.btnFermer.Size         = new System.Drawing.Size(120, 32);
            this.btnFermer.Text         = "Fermer";
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // FrmPrets
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(900, 600);
            this.Font                = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre, this.grpPret, this.grpRetour, this.lblMessage,
                this.lblEnCours, this.btnActualiser, this.dgvPrets, this.btnFermer
            });
            this.CancelButton    = this.btnFermer;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "FrmPrets";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Prêts et retours";
            this.Load           += new System.EventHandler(this.FrmPrets_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrets)).EndInit();
            this.grpPret.ResumeLayout(false);
            this.grpPret.PerformLayout();
            this.grpRetour.ResumeLayout(false);
            this.grpRetour.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label        lblTitre;
        private System.Windows.Forms.GroupBox     grpPret;
        private System.Windows.Forms.Label        lblMatricule;
        private System.Windows.Forms.TextBox      txtMatricule;
        private System.Windows.Forms.Label        lblCodePret;
        private System.Windows.Forms.TextBox      txtCodePret;
        private System.Windows.Forms.Button       btnPreter;
        private System.Windows.Forms.Label        lblDureePret;
        private System.Windows.Forms.GroupBox     grpRetour;
        private System.Windows.Forms.Label        lblCodeRetour;
        private System.Windows.Forms.TextBox      txtCodeRetour;
        private System.Windows.Forms.Button       btnRetour;
        private System.Windows.Forms.Label        lblAideRetour;
        private System.Windows.Forms.Label        lblMessage;
        private System.Windows.Forms.Label        lblEnCours;
        private System.Windows.Forms.Button       btnActualiser;
        private System.Windows.Forms.DataGridView dgvPrets;
        private System.Windows.Forms.Button       btnFermer;
    }
}
