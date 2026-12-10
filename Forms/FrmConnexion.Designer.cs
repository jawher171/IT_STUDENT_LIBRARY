namespace ITStudentLibrary.Forms
{
    partial class FrmConnexion
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre          = new System.Windows.Forms.Label();
            this.lblIdentifiant    = new System.Windows.Forms.Label();
            this.txtIdentifiant    = new System.Windows.Forms.TextBox();
            this.lblMotDePasse     = new System.Windows.Forms.Label();
            this.txtMotDePasse     = new System.Windows.Forms.TextBox();
            this.lblRegles         = new System.Windows.Forms.Label();
            this.lblRegle8         = new System.Windows.Forms.Label();
            this.lblRegleMaj       = new System.Windows.Forms.Label();
            this.lblRegleChiffre   = new System.Windows.Forms.Label();
            this.btnConnecter      = new System.Windows.Forms.Button();
            this.lblErreur         = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitre
            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitre.Location  = new System.Drawing.Point(30, 20);
            this.lblTitre.Size      = new System.Drawing.Size(360, 40);
            this.lblTitre.Text      = "IT Student Library";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblIdentifiant
            this.lblIdentifiant.AutoSize  = true;
            this.lblIdentifiant.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIdentifiant.Location  = new System.Drawing.Point(30, 80);
            this.lblIdentifiant.Text      = "Identifiant (email ou matricule)";

            // txtIdentifiant
            this.txtIdentifiant.Font     = new System.Drawing.Font("Segoe UI", 10F);
            this.txtIdentifiant.Location = new System.Drawing.Point(30, 102);
            this.txtIdentifiant.Size     = new System.Drawing.Size(360, 26);
            this.txtIdentifiant.MaxLength = 256;

            // lblMotDePasse
            this.lblMotDePasse.AutoSize = true;
            this.lblMotDePasse.Font     = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMotDePasse.Location = new System.Drawing.Point(30, 148);
            this.lblMotDePasse.Text     = "Mot de passe";

            // txtMotDePasse
            this.txtMotDePasse.Font           = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMotDePasse.Location       = new System.Drawing.Point(30, 170);
            this.txtMotDePasse.Size           = new System.Drawing.Size(360, 26);
            this.txtMotDePasse.PasswordChar   = '●';
            this.txtMotDePasse.MaxLength      = 256;
            this.txtMotDePasse.TextChanged   += new System.EventHandler(this.txtMotDePasse_TextChanged);

            // lblRegles (BF-03 V : titre des règles)
            this.lblRegles.AutoSize  = true;
            this.lblRegles.Font      = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblRegles.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);
            this.lblRegles.Location  = new System.Drawing.Point(30, 204);
            this.lblRegles.Text      = "Règles du mot de passe :";

            // lblRegle8
            this.lblRegle8.AutoSize  = true;
            this.lblRegle8.Font      = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRegle8.ForeColor = System.Drawing.Color.Gray;
            this.lblRegle8.Location  = new System.Drawing.Point(40, 222);
            this.lblRegle8.Text      = "✔ 8 caractères minimum";

            // lblRegleMaj
            this.lblRegleMaj.AutoSize  = true;
            this.lblRegleMaj.Font      = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRegleMaj.ForeColor = System.Drawing.Color.Gray;
            this.lblRegleMaj.Location  = new System.Drawing.Point(40, 240);
            this.lblRegleMaj.Text      = "✔ Au moins une lettre majuscule";

            // lblRegleChiffre
            this.lblRegleChiffre.AutoSize  = true;
            this.lblRegleChiffre.Font      = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRegleChiffre.ForeColor = System.Drawing.Color.Gray;
            this.lblRegleChiffre.Location  = new System.Drawing.Point(40, 258);
            this.lblRegleChiffre.Text      = "✔ Au moins un chiffre";

            // btnConnecter
            this.btnConnecter.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConnecter.BackColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.btnConnecter.ForeColor = System.Drawing.Color.White;
            this.btnConnecter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnecter.Location  = new System.Drawing.Point(30, 290);
            this.btnConnecter.Size      = new System.Drawing.Size(360, 38);
            this.btnConnecter.Text      = "Se connecter";
            this.btnConnecter.Click    += new System.EventHandler(this.btnConnecter_Click);

            // lblErreur
            this.lblErreur.AutoSize  = false;
            this.lblErreur.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblErreur.ForeColor = System.Drawing.Color.Red;
            this.lblErreur.Location  = new System.Drawing.Point(30, 338);
            this.lblErreur.Size      = new System.Drawing.Size(360, 40);
            this.lblErreur.Text      = "";
            this.lblErreur.Visible   = false;

            // FrmConnexion
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(420, 390);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre, this.lblIdentifiant, this.txtIdentifiant,
                this.lblMotDePasse, this.txtMotDePasse,
                this.lblRegles, this.lblRegle8, this.lblRegleMaj, this.lblRegleChiffre,
                this.btnConnecter, this.lblErreur
            });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "FrmConnexion";
            this.Text            = "Connexion — IT Student Library";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load           += new System.EventHandler(this.FrmConnexion_Load);
            this.FormClosed     += new System.Windows.Forms.FormClosedEventHandler(this.FrmConnexion_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label   lblTitre;
        private System.Windows.Forms.Label   lblIdentifiant;
        private System.Windows.Forms.TextBox txtIdentifiant;
        private System.Windows.Forms.Label   lblMotDePasse;
        private System.Windows.Forms.TextBox txtMotDePasse;
        private System.Windows.Forms.Label   lblRegles;
        private System.Windows.Forms.Label   lblRegle8;
        private System.Windows.Forms.Label   lblRegleMaj;
        private System.Windows.Forms.Label   lblRegleChiffre;
        private System.Windows.Forms.Button  btnConnecter;
        private System.Windows.Forms.Label   lblErreur;
    }
}
