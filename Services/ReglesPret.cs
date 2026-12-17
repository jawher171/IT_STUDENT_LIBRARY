using System;
using System.Configuration;

namespace ITStudentLibrary.Services
{
    /// <summary>
    /// SPRINT3 (BF-34) : règles d'un prêt.
    /// Durée du prêt paramétrable dans App.config (clé DureePretJours, 14 par
    /// défaut, comme le dit le backlog). Pas de pénalité de retard : hors périmètre.
    /// </summary>
    public static class ReglesPret
    {
        private const int DureeParDefautJours = 14;
        private const int DureeMaxJours       = 365;

        /// <summary>Durée d'un prêt en jours (valeur absente ou incorrecte : 14).</summary>
        public static int DureePretJours
        {
            get
            {
                string val = ConfigurationManager.AppSettings["DureePretJours"];
                if (int.TryParse(val, out int jours) && jours > 0 && jours <= DureeMaxJours)
                    return jours;
                return DureeParDefautJours;
            }
        }

        /// <summary>Date de retour prévue = date d'emprunt + durée du prêt.</summary>
        public static DateTime CalculerDateRetourPrevue(DateTime dateEmprunt)
        {
            return dateEmprunt.Date.AddDays(DureePretJours);
        }
    }
}
