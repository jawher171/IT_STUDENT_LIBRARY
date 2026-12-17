using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ITStudentLibrary.Controllers;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Forms
{
    /// <summary>
    /// SPRINT4 (BF-61 V + C) : tableau de bord de l'administrateur.
    ///   - occupation des places par salle pour la date choisie (tableau +
    ///     histogramme), avec le taux global ;
    ///   - top 10 des livres les plus empruntés sur la période choisie
    ///     (tableau + graphique en barres).
    /// Graphiques : System.Windows.Forms.DataVisualization (fourni avec .NET
    /// Framework, aucun paquet externe). Données vides : tableaux et graphiques
    /// vides avec un message, jamais d'exception.
    /// </summary>
    public partial class FrmTableauDeBord : Form
    {
        /// <summary>Élément de la liste des périodes.</summary>
        private sealed class ElementPeriode
        {
            public PeriodeEmprunts Valeur  { get; set; }
            public string          Libelle { get; set; }
            public override string ToString() { return Libelle; }
        }

        private const int LongueurTitreGraphique = 30;

        private readonly TableauDeBordController _controller;
        private bool _pret; // évite un calcul pendant l'initialisation des contrôles

        public FrmTableauDeBord()
        {
            InitializeComponent();
            _controller = new TableauDeBordController();

            StyleGrille.Configurer(dgvOccupation);
            StyleGrille.AjouterColonne(dgvOccupation, "colSalle",    "Salle",           150);
            StyleGrille.AjouterColonne(dgvOccupation, "colPlaces",   "Places actives",   90);
            StyleGrille.AjouterColonne(dgvOccupation, "colResa",     "Réservations",     90);
            StyleGrille.AjouterColonne(dgvOccupation, "colTaux",     "Occupation",       80);

            StyleGrille.Configurer(dgvLivres);
            StyleGrille.AjouterColonne(dgvLivres, "colRang",   "#",        30);
            StyleGrille.AjouterColonne(dgvLivres, "colTitre",  "Titre",   200);
            StyleGrille.AjouterColonne(dgvLivres, "colAuteur", "Auteur",  130);
            StyleGrille.AjouterColonne(dgvLivres, "colPrets",  "Prêts",    60);

            cboPeriode.Items.Add(new ElementPeriode { Valeur = PeriodeEmprunts.Derniers30Jours, Libelle = "30 derniers jours" });
            cboPeriode.Items.Add(new ElementPeriode { Valeur = PeriodeEmprunts.Derniers12Mois,  Libelle = "12 derniers mois" });
            cboPeriode.Items.Add(new ElementPeriode { Valeur = PeriodeEmprunts.Toujours,        Libelle = "Depuis toujours" });
            cboPeriode.SelectedIndex = 0;

            dtpDate.Value = DateTime.Today;

            ConfigurerGraphique(chartOccupation, SeriesChartType.Column, "Taux d'occupation (%)");
            chartOccupation.ChartAreas[0].AxisY.Minimum  = 0;
            chartOccupation.ChartAreas[0].AxisY.Maximum  = 100;
            chartOccupation.ChartAreas[0].AxisY.Interval = 20;

            ConfigurerGraphique(chartLivres, SeriesChartType.Bar, "Nombre de prêts");
            chartLivres.ChartAreas[0].AxisY.Minimum = 0;
        }

        private void FrmTableauDeBord_Load(object sender, EventArgs e)
        {
            // SPRINT4 (NF-05) : réservé à l'administrateur.
            if (!GestionnaireSession.VerifierAccesFormulaire(this, MatriceRoles.TableauDeBord))
                return;

            _pret = true;
            Actualiser();
        }

        private void BtnActualiser_Click(object sender, EventArgs e)
        {
            Actualiser();
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            Actualiser();
        }

        // ----------------------------------------------------------------
        //  SPRINT4 (BF-61 C) : calcul et affichage
        // ----------------------------------------------------------------

        private void Actualiser()
        {
            if (!_pret)
                return;

            var periode = cboPeriode.SelectedItem as ElementPeriode;
            Cursor = Cursors.WaitCursor;
            (bool Succes, string Message, TableauDeBord Donnees) resultat;
            try
            {
                resultat = _controller.AfficherTableauDeBord(
                    dtpDate.Value.Date, periode != null ? periode.Valeur : PeriodeEmprunts.Derniers30Jours);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (!resultat.Succes)
            {
                Vider();
                AfficherErreur(resultat.Message);
                return;
            }

            AfficherOccupation(resultat.Donnees);
            AfficherLivres(resultat.Donnees);

            lblMessage.ForeColor = Color.FromArgb(22, 50, 79);
            lblMessage.Text = string.Format("Indicateurs calculés le {0:dd/MM/yyyy à HH:mm}.", DateTime.Now);
        }

        private void AfficherOccupation(TableauDeBord d)
        {
            dgvOccupation.Rows.Clear();
            Series serie = chartOccupation.Series[0];
            serie.Points.Clear();

            foreach (OccupationSalle s in d.Occupation)
            {
                dgvOccupation.Rows.Add(s.NomSalle, s.PlacesActives, s.NbReservations,
                    s.TauxOccupation.ToString("0.#") + " %");

                int i = serie.Points.AddXY(s.NomSalle, (double)s.TauxOccupation);
                serie.Points[i].Label = s.TauxOccupation.ToString("0.#") + " %";
            }
            dgvOccupation.ClearSelection();

            lblTauxGlobal.Text = d.Occupation.Count == 0
                ? "Aucune salle active."
                : string.Format("Occupation globale : {0:0.#} %\n(ouverture {1:hh\\:mm} - {2:hh\\:mm})",
                    d.TauxGlobal, d.HeureOuverture, d.HeureFermeture);

            DefinirTitreVide(chartOccupation, d.Occupation.Count == 0 ? "Aucune salle active" : null);
        }

        private void AfficherLivres(TableauDeBord d)
        {
            dgvLivres.Rows.Clear();
            Series serie = chartLivres.Series[0];
            serie.Points.Clear();

            int rang = 1;
            foreach (LivreEmprunte l in d.LivresPlusEmpruntes)
                dgvLivres.Rows.Add(rang++, l.Titre, l.Auteur, l.NbPrets);
            dgvLivres.ClearSelection();

            // Graphique en barres : le 1er du classement doit apparaître en haut,
            // donc on ajoute les points du dernier au premier.
            foreach (LivreEmprunte l in Enumerable.Reverse(d.LivresPlusEmpruntes))
            {
                int i = serie.Points.AddXY(Raccourcir(l.Titre), l.NbPrets);
                serie.Points[i].ToolTip = l.Titre + " - " + l.Auteur;
                serie.Points[i].Label   = l.NbPrets.ToString();
            }

            DefinirTitreVide(chartLivres,
                d.LivresPlusEmpruntes.Count == 0 ? "Aucun prêt sur cette période" : null);
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private static void ConfigurerGraphique(Chart graphique, SeriesChartType type, string titreAxeY)
        {
            graphique.ChartAreas.Clear();
            graphique.Series.Clear();
            graphique.Legends.Clear();

            var zone = new ChartArea("zone");
            zone.AxisX.Interval                 = 1;
            zone.AxisX.MajorGrid.Enabled        = false;
            zone.AxisX.LabelStyle.Font          = new Font("Segoe UI", 8F);
            zone.AxisY.Title                    = titreAxeY;
            zone.AxisY.MajorGrid.LineColor      = Color.Gainsboro;
            zone.AxisY.LabelStyle.Font          = new Font("Segoe UI", 8F);
            graphique.ChartAreas.Add(zone);

            var serie = new Series("serie")
            {
                ChartType = type,
                ChartArea = "zone",
                Color     = Color.FromArgb(46, 111, 149),
                Font      = new Font("Segoe UI", 8F)
            };
            graphique.Series.Add(serie);
        }

        /// <summary>Message centré quand il n'y a rien à dessiner (null = aucun).</summary>
        private static void DefinirTitreVide(Chart graphique, string message)
        {
            graphique.Titles.Clear();
            if (message != null)
                graphique.Titles.Add(new Title(message, Docking.Top,
                    new Font("Segoe UI", 9.5F, FontStyle.Italic), Color.Gray));
        }

        private static string Raccourcir(string titre)
        {
            return titre.Length <= LongueurTitreGraphique
                ? titre
                : titre.Substring(0, LongueurTitreGraphique - 1) + "…";
        }

        private void Vider()
        {
            dgvOccupation.Rows.Clear();
            dgvLivres.Rows.Clear();
            chartOccupation.Series[0].Points.Clear();
            chartLivres.Series[0].Points.Clear();
            lblTauxGlobal.Text = "";
        }

        private void AfficherErreur(string message)
        {
            if (GestionnaireSession.RedirigerSiSessionExpiree(this))
                return;

            lblMessage.ForeColor = Color.Red;
            lblMessage.Text      = message;
        }
    }
}
