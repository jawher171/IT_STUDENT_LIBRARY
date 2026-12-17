namespace ITStudentLibrary.Forms
{
    // SPRINT4 (BF-61) : designer du tableau de bord (administrateur).
    // Les zones et séries des graphiques sont créées dans le constructeur.
    partial class FrmTableauDeBord
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitre        = new System.Windows.Forms.Label();
            this.btnActualiser   = new System.Windows.Forms.Button();
            this.btnFermer       = new System.Windows.Forms.Button();
            this.grpOccupation   = new System.Windows.Forms.GroupBox();
            this.lblDate         = new System.Windows.Forms.Label();
            this.dtpDate         = new System.Windows.Forms.DateTimePicker();
            this.lblTauxGlobal   = new System.Windows.Forms.Label();
            this.dgvOccupation   = new System.Windows.Forms.DataGridView();
            this.chartOccupation = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.grpLivres       = new System.Windows.Forms.GroupBox();
            this.lblPeriode      = new System.Windows.Forms.Label();
            this.cboPeriode      = new System.Windows.Forms.ComboBox();
            this.dgvLivres       = new System.Windows.Forms.DataGridView();
            this.chartLivres     = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblMessage      = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOccupation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartOccupation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivres)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLivres)).BeginInit();
            this.grpOccupation.SuspendLayout();
            this.grpLivres.SuspendLayout();
            this.SuspendLayout();

            this.lblTitre.AutoSize  = false;
            this.lblTitre.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(22, 50, 79);
            this.lblTitre.Location  = new System.Drawing.Point(20, 15);
            this.lblTitre.Size      = new System.Drawing.Size(600, 30);
            this.lblTitre.Text      = "Tableau de bord";

            this.btnActualiser.Location = new System.Drawing.Point(850, 15);
            this.btnActualiser.Size     = new System.Drawing.Size(110, 32);
            this.btnActualiser.Text     = "Actualiser";
            this.btnActualiser.Click   += new System.EventHandler(this.BtnActualiser_Click);

            this.btnFermer.Location     = new System.Drawing.Point(970, 15);
            this.btnFermer.Size         = new System.Drawing.Size(110, 32);
            this.btnFermer.Text         = "Fermer";
            this.btnFermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // ---- Occupation des places ----
            this.grpOccupation.Location = new System.Drawing.Point(20, 55);
            this.grpOccupation.Size     = new System.Drawing.Size(525, 600);
            this.grpOccupation.Text     = "Occupation des places de révision";
            this.grpOccupation.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblDate, this.dtpDate, this.lblTauxGlobal, this.dgvOccupation, this.chartOccupation
            });

            this.lblDate.Location = new System.Drawing.Point(12, 30);
            this.lblDate.Size     = new System.Drawing.Size(45, 22);
            this.lblDate.Text     = "Date";

            this.dtpDate.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(60, 27);
            this.dtpDate.Size     = new System.Drawing.Size(130, 25);
            this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);

            this.lblTauxGlobal.AutoSize = false;
            this.lblTauxGlobal.Font     = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTauxGlobal.Location = new System.Drawing.Point(200, 30);
            this.lblTauxGlobal.Size     = new System.Drawing.Size(315, 44);
            this.lblTauxGlobal.Text     = "";

            this.dgvOccupation.Location = new System.Drawing.Point(12, 80);
            this.dgvOccupation.Size     = new System.Drawing.Size(500, 180);

            this.chartOccupation.Location = new System.Drawing.Point(12, 270);
            this.chartOccupation.Size     = new System.Drawing.Size(500, 318);

            // ---- Livres les plus empruntés ----
            this.grpLivres.Location = new System.Drawing.Point(555, 55);
            this.grpLivres.Size     = new System.Drawing.Size(525, 600);
            this.grpLivres.Text     = "Livres les plus empruntés (top 10)";
            this.grpLivres.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPeriode, this.cboPeriode, this.dgvLivres, this.chartLivres
            });

            this.lblPeriode.Location = new System.Drawing.Point(12, 30);
            this.lblPeriode.Size     = new System.Drawing.Size(60, 22);
            this.lblPeriode.Text     = "Période";

            this.cboPeriode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPeriode.Location      = new System.Drawing.Point(75, 27);
            this.cboPeriode.Size          = new System.Drawing.Size(180, 25);
            this.cboPeriode.SelectionChangeCommitted += new System.EventHandler(this.BtnActualiser_Click);

            this.dgvLivres.Location = new System.Drawing.Point(12, 80);
            this.dgvLivres.Size     = new System.Drawing.Size(500, 180);

            this.chartLivres.Location = new System.Drawing.Point(12, 270);
            this.chartLivres.Size     = new System.Drawing.Size(500, 318);

            this.lblMessage.AutoSize = false;
            this.lblMessage.Location = new System.Drawing.Point(20, 662);
            this.lblMessage.Size     = new System.Drawing.Size(1060, 24);
            this.lblMessage.Text     = "";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(1100, 695);
            this.Font                = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitre, this.btnActualiser, this.btnFermer,
                this.grpOccupation, this.grpLivres, this.lblMessage
            });
            this.CancelButton    = this.btnFermer;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.Name            = "FrmTableauDeBord";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text            = "Tableau de bord";
            this.Load           += new System.EventHandler(this.FrmTableauDeBord_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOccupation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartOccupation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivres)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartLivres)).EndInit();
            this.grpOccupation.ResumeLayout(false);
            this.grpLivres.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label          lblTitre;
        private System.Windows.Forms.Button         btnActualiser;
        private System.Windows.Forms.Button         btnFermer;
        private System.Windows.Forms.GroupBox       grpOccupation;
        private System.Windows.Forms.Label          lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label          lblTauxGlobal;
        private System.Windows.Forms.DataGridView   dgvOccupation;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOccupation;
        private System.Windows.Forms.GroupBox       grpLivres;
        private System.Windows.Forms.Label          lblPeriode;
        private System.Windows.Forms.ComboBox       cboPeriode;
        private System.Windows.Forms.DataGridView   dgvLivres;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLivres;
        private System.Windows.Forms.Label          lblMessage;
    }
}
