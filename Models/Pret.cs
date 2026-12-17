using System;

namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT3 (BF-34) : prêt d'un exemplaire à un utilisateur (table PRET).
    /// Un prêt est "actif" tant que dateRetour est vide. Au retour on remplit
    /// dateRetour : la ligne reste en base, c'est l'historique des prêts.
    /// </summary>
    public class Pret
    {
        public int       Id               { get; set; }
        public int       ExemplaireId     { get; set; }
        public int       UtilisateurId    { get; set; }
        public DateTime  DateEmprunt      { get; set; }
        public DateTime  DateRetourPrevue { get; set; }
        public DateTime? DateRetour       { get; set; }

        // Infos d'affichage remplies par la liste des prêts en cours
        // (jointures), pas des colonnes de PRET.
        public string CodeExemplaire       { get; set; }
        public string TitreLivre           { get; set; }
        public string MatriculeUtilisateur { get; set; }
        public string NomUtilisateur       { get; set; }

        public bool EstActif
        {
            get { return !DateRetour.HasValue; }
        }

        /// <summary>Prêt actif dont la date de retour prévue est dépassée.</summary>
        public bool EstEnRetard(DateTime aujourdhui)
        {
            return EstActif && DateRetourPrevue.Date < aujourdhui.Date;
        }

        /// <summary>SPRINT3 (BF-34) : clôture le prêt (méthode du diagramme de classes).</summary>
        public void EnregistrerRetour(DateTime dateRetour)
        {
            DateRetour = dateRetour.Date;
        }
    }
}
