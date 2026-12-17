using System;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Controllers
{
    /// <summary>
    /// SPRINT4 (BF-61) : contrôleur du tableau de bord (Administrateur).
    /// Séquence "Consulter le tableau de bord" : FrmTableauDeBord →
    /// TableauDeBordController → ServiceTableauDeBord → RESERVATION_PLACE / PRET.
    /// Utilisateur non administrateur : "Accès refusé" (comme dans la séquence).
    /// </summary>
    public class TableauDeBordController
    {
        private readonly AuthController       _authController;
        private readonly ServiceTableauDeBord _serviceTableauDeBord;

        public TableauDeBordController()
        {
            _authController       = new AuthController();
            _serviceTableauDeBord = new ServiceTableauDeBord();
        }

        /// <summary>
        /// SPRINT4 (BF-61) : "afficherTableauDeBord()". Occupation des places pour
        /// la date choisie et top 10 des livres empruntés sur la période choisie.
        /// Données vides = listes vides (jamais d'exception vers l'écran).
        /// </summary>
        public (bool Succes, string Message, TableauDeBord Donnees) AfficherTableauDeBord(
            DateTime dateOccupation, PeriodeEmprunts periode)
        {
            var acces = _authController.VerifierAcces(MatriceRoles.TableauDeBord);
            if (!acces.Autorise)
                return (false, acces.Message, null);

            if (!Enum.IsDefined(typeof(PeriodeEmprunts), periode))
                return (false, "Période invalide.", null);

            try
            {
                var donnees = new TableauDeBord
                {
                    DateOccupation = dateOccupation.Date,
                    HeureOuverture = ReglesReservation.HeureOuverture,
                    HeureFermeture = ReglesReservation.HeureFermeture,
                    Periode        = periode
                };

                donnees.Occupation = _serviceTableauDeBord.CalculerOccupationPlaces(dateOccupation.Date);
                donnees.TauxGlobal = _serviceTableauDeBord.CalculerTauxGlobal(donnees.Occupation);
                donnees.LivresPlusEmpruntes = _serviceTableauDeBord.LivresLesPlusEmpruntes(
                    ServiceTableauDeBord.NombreLivresClassement, periode, DateTime.Today);

                return (true, null, donnees);
            }
            catch (Exception)
            {
                return (false, "Impossible de calculer les indicateurs. Vérifiez la connexion à la base.", null);
            }
        }
    }
}
