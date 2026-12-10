namespace ITStudentLibrary.Forms
{
    partial class FrmCreationCompte
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre    = new System.Windows.Forms.Label();
            this.lblNom      = new System.Windows.Forms.Label();
            this.txtNom      = new System.Windows.Forms.TextBox();
            this.lblEmail    = new System.Windows.Forms.Label();
            this.txtEmail    = new System.Windows.Forms.TextBox();
            this.lblMatricule = new System.Windows.Forms.Label();
            this.txtMatricule = new System.Windows.Forms.TextBox();
            this.lblRole     = new System.Windows.Forms.Label();
            this.cboRole     = new System.Windows.Forms.ComboBox();
            this.btnCreer    = new System.Windows.Forms.Button();
            this.btnAnnuler  = new System.Windows.Forms.Button();
            this.lblErreur   = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitre
            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitre.Location  = new System.Drawing.Point(20, 15);
            this.lblTitre.Size      = new System.Drawing.Size(400, 36);
            this.lblTitre.Text      = "Créer un compte";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblNom
            this.lblNom.AutoSize = true;
            this.lblNom.Font     = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNom.Location = new System.Drawing.Point(20, 65);
            this.lblNom.Text     = "Nom complet *";

            // txtNom
            this.txtNom.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNom.Location  = new System.Drawing.Point(20, 87);
            this.txtNom.MaxLength = 100;
            this.txtNom.Size      = new System.Drawing.Size(400, 26);

            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font     = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmail.Location = new System.Drawing.Point(20, 128);
            this.lblEmail.Text     = "Adresse e-mail *";

            // txtEmail
            this.txtEmail.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location  = new System.Drawing.Point(20, 150);
            this.txtEmail.MaxLength = 256;
            this.txtEmail.Size      = new System.Drawing.Size(400, 26);

            // lblMatricule
            this.lblMatricule.AutoSize = true;
            this.lblMatricule.Font     = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMatricule.Location = new System.Drawing.Point(20, 192);
            this.lblMatricule.Text     = "Matricule *";

            // txtMatricule
            this.txtMatricule.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMatricule.Location  = new System.Drawing.Point(20, 214);
            this.txtMatricule.MaxLength = 30;
            this.txtMatricule.Size      = new System.Drawing.Size(400, 26);

            // lblRole
            this.lblRole.AutoSize = true;
            this.lblRole.Font     = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRole.Location = new System.Drawing.Point(20, 256);
            this.lblRole.Text     = "Rôle *";

            // cboRole
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.Font          = new System.Drawing.Font("Segoe UI", 10F);
            this.cboRole.Location      = new System.Drawing.Point(20, 278);
            this.cboRole.Size          = new System.Drawing.Size(400, 26);

            // btnCreer
            this.btnCreer.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreer.BackColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.btnCreer.ForeColor = System.Drawing.Color.White;
            this.btnCreer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreer.Location  = new System.Drawing.Point(20, 322);
            this.btnCreer.Size      = new System.Drawing.Size(192, 38);
            this.btnCreer.Text      = "Créer le compte";
            this.btnCreer.Click    += new System.EventHandler(this.btnCreer_Click);

            // btnAnnuler
            this.btnAnnuler.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAnnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnnuler.Location  = new System.Drawing.Point(228, 322);
            this.btnAnnuler.Size      = new System.Drawing.Size(192, 38);
            this.btnAnnuler.Text      = "Annuler";
            this.btnAnnuler.Click    += new System.EventHandler(this.btnAnnuler_Click);

            // lblErreur
            this.lblErreur.AutoSize  = false;
            this.lblErreur.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblErreur.ForeColor = System.Drawing.Color.Red;
            this.lblErreur.Location  = new System.Drawing.Point(20, 372);
            this.lblErreur.Size      = new System.Drawing.Size(400, 40);
            this.lblErreur.Text      = "";
            this.lblErreur.Visible   = false;

            // FrmCreationCompte
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(440, 428);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre,
                this.lblNom, this.txtNom,
                this.lblEmail, this.txtEmail,
                this.lblMatricule, this.txtMatricule,
                this.lblRole, this.cboRole,
                this.btnCreer, this.btnAnnuler,
                this.lblErreur
            });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "FrmCreationCompte";
            this.Text            = "Créer un compte — IT Student Library";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load           += new System.EventHandler(this.FrmCreationCompte_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label    lblTitre;
        private System.Windows.Forms.Label    lblNom;
        private System.Windows.Forms.TextBox  txtNom;
        private System.Windows.Forms.Label    lblEmail;
        private System.Windows.Forms.TextBox  txtEmail;
        private System.Windows.Forms.Label    lblMatricule;
        private System.Windows.Forms.TextBox  txtMatricule;
        private System.Windows.Forms.Label    lblRole;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Button   btnCreer;
        private System.Windows.Forms.Button   btnAnnuler;
        private System.Windows.Forms.Label    lblErreur;
    }
}
