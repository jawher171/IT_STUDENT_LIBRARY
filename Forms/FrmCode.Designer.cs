namespace ITStudentLibrary.Forms
{
    partial class FrmCode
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
            this.lblInstruction = new System.Windows.Forms.Label();
            this.txtCode        = new System.Windows.Forms.TextBox();
            this.btnValider     = new System.Windows.Forms.Button();
            this.btnRenvoyer    = new System.Windows.Forms.Button();
            this.lblErreur      = new System.Windows.Forms.Label();
            this.lblInfoRenvoi  = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitre
            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitre.Location  = new System.Drawing.Point(30, 20);
            this.lblTitre.Size      = new System.Drawing.Size(340, 36);
            this.lblTitre.Text      = "Vérification en deux étapes";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblInstruction
            this.lblInstruction.AutoSize  = false;
            this.lblInstruction.Font      = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInstruction.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblInstruction.Location  = new System.Drawing.Point(30, 68);
            this.lblInstruction.Size      = new System.Drawing.Size(340, 44);
            this.lblInstruction.Text      = "Un code à 6 chiffres a été envoyé à votre adresse e-mail.\nSaisissez-le ci-dessous (valable 5 min).";
            this.lblInstruction.TextAlign = System.Drawing.ContentAlignment.TopCenter;

            // txtCode
            this.txtCode.Font        = new System.Drawing.Font("Consolas", 22F, System.Drawing.FontStyle.Bold);
            this.txtCode.Location    = new System.Drawing.Point(80, 126);
            this.txtCode.MaxLength   = 6;
            this.txtCode.Size        = new System.Drawing.Size(240, 46);
            this.txtCode.TextAlign   = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCode.KeyPress   += new System.Windows.Forms.KeyPressEventHandler(this.txtCode_KeyPress);

            // btnValider
            this.btnValider.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnValider.BackColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.btnValider.ForeColor = System.Drawing.Color.White;
            this.btnValider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnValider.Location  = new System.Drawing.Point(30, 192);
            this.btnValider.Size      = new System.Drawing.Size(340, 38);
            this.btnValider.Text      = "Valider le code";
            this.btnValider.Click    += new System.EventHandler(this.btnValider_Click);

            // btnRenvoyer (A-3 V)
            this.btnRenvoyer.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRenvoyer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRenvoyer.Location  = new System.Drawing.Point(30, 242);
            this.btnRenvoyer.Size      = new System.Drawing.Size(340, 32);
            this.btnRenvoyer.Text      = "Renvoyer le code";
            this.btnRenvoyer.Click    += new System.EventHandler(this.btnRenvoyer_Click);

            // lblErreur
            this.lblErreur.AutoSize  = false;
            this.lblErreur.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblErreur.ForeColor = System.Drawing.Color.Red;
            this.lblErreur.Location  = new System.Drawing.Point(30, 286);
            this.lblErreur.Size      = new System.Drawing.Size(340, 40);
            this.lblErreur.Text      = "";
            this.lblErreur.Visible   = false;

            // lblInfoRenvoi
            this.lblInfoRenvoi.AutoSize  = false;
            this.lblInfoRenvoi.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInfoRenvoi.ForeColor = System.Drawing.Color.Green;
            this.lblInfoRenvoi.Location  = new System.Drawing.Point(30, 286);
            this.lblInfoRenvoi.Size      = new System.Drawing.Size(340, 30);
            this.lblInfoRenvoi.Text      = "";
            this.lblInfoRenvoi.Visible   = false;

            // FrmCode
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(400, 338);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre, this.lblInstruction, this.txtCode,
                this.btnValider, this.btnRenvoyer, this.lblErreur, this.lblInfoRenvoi
            });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Name            = "FrmCode";
            this.Text            = "Saisie du code — IT Student Library";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load           += new System.EventHandler(this.FrmCode_Load);
            this.FormClosed     += new System.Windows.Forms.FormClosedEventHandler(this.FrmCode_FormClosed);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label   lblTitre;
        private System.Windows.Forms.Label   lblInstruction;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Button  btnValider;
        private System.Windows.Forms.Button  btnRenvoyer;
        private System.Windows.Forms.Label   lblErreur;
        private System.Windows.Forms.Label   lblInfoRenvoi;
    }
}
