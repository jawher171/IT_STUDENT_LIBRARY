namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT3 (BF-37, BF-34) : exemplaire physique d'un livre (table EXEMPLAIRE).
    /// Le code (étiquette collée sur le livre) est unique dans toute la
    /// bibliothèque : c'est lui que le bibliothécaire saisit au prêt et au retour.
    /// Deux statuts au Sprint 3 : "Disponible" et "Emprunté" (CHECK en base).
    /// SPRINT4 (BF-32) : troisième statut "Réservé" = mis de côté pour un
    /// étudiant dont la réservation est "Attribuée". Il n'est PAS disponible
    /// pour les autres (la fiche du livre ne le compte pas comme disponible).
    /// </summary>
    public class Exemplaire
    {
        public const string StatutDisponible = "Disponible";
        public const string StatutEmprunte   = "Emprunté";
        public const string StatutReserve    = "Réservé";   // SPRINT4 (BF-32)

        public int    Id      { get; set; }
        public int    LivreId { get; set; }
        public string Code    { get; set; }
        public string Statut  { get; set; } = StatutDisponible;

        public bool EstDisponible
        {
            get { return Statut == StatutDisponible; }
        }

        /// <summary>SPRINT4 (BF-32) : mis de côté pour un étudiant.</summary>
        public bool EstReserve
        {
            get { return Statut == StatutReserve; }
        }

        /// <summary>SPRINT4 (BF-37) : prêté en ce moment.</summary>
        public bool EstEmprunte
        {
            get { return Statut == StatutEmprunte; }
        }

        /// <summary>SPRINT4 (BF-32) : l'exemplaire est mis de côté pour un étudiant.</summary>
        public void MarquerReserve()
        {
            Statut = StatutReserve;
        }

        /// <summary>SPRINT3 (BF-34) : l'exemplaire part chez un lecteur.</summary>
        public void MarquerEmprunte()
        {
            Statut = StatutEmprunte;
        }

        /// <summary>SPRINT3 (BF-34) : l'exemplaire est revenu en rayon.</summary>
        public void MarquerDisponible()
        {
            Statut = StatutDisponible;
        }
    }
}
