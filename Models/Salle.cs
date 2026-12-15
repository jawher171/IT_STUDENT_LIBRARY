namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT2 (BF-28) : une salle de révision (table SALLE).
    /// On ne supprime jamais une salle : on la désactive (Active = false),
    /// pour garder l'historique des réservations qui pointent dessus.
    /// </summary>
    public class Salle
    {
        public int    Id       { get; set; }
        public string Nom      { get; set; }
        public int    Etage    { get; set; }
        public int    Capacite { get; set; }
        public bool   Active   { get; set; }

        /// <summary>Texte affiché dans les listes déroulantes.</summary>
        public override string ToString()
        {
            return string.Format("{0} (étage {1})", Nom, Etage);
        }
    }
}
