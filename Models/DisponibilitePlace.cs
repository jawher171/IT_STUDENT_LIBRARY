namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT2 (BF-20) : une ligne de la grille "places libres / occupées".
    /// Ce n'est pas une table : l'état est calculé à la volée à partir des
    /// réservations actives qui chevauchent le créneau demandé.
    /// </summary>
    public class DisponibilitePlace
    {
        public int    PlaceId  { get; set; }
        public int    SalleId  { get; set; }
        public string NomSalle { get; set; }
        public int    Etage    { get; set; }
        public string Numero   { get; set; }
        public bool   Occupee  { get; set; }

        /// <summary>Texte affiché dans la colonne "État".</summary>
        public string Etat
        {
            get { return Occupee ? "Occupée" : "Libre"; }
        }
    }
}
