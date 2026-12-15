namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT2 (BF-28) : une place de révision dans une salle (table PLACE).
    /// Le numéro est unique à l'intérieur d'une même salle seulement :
    /// on peut très bien avoir une place "1" dans la salle A et dans la salle B.
    /// </summary>
    public class Place
    {
        public int    Id      { get; set; }
        public string Numero  { get; set; }
        public int    SalleId { get; set; }
        public bool   Active  { get; set; }

        // Infos de la salle, remplies par les requêtes avec jointure.
        // Pratique pour l'affichage, pas des colonnes de PLACE.
        public string NomSalle    { get; set; }
        public bool   SalleActive { get; set; }

        /// <summary>
        /// SPRINT2 : une place n'est proposée à la réservation que si elle est
        /// active ET que sa salle l'est aussi (désactiver une salle "éteint"
        /// toutes ses places sans avoir à les modifier une par une).
        /// </summary>
        public bool EstReservable
        {
            get { return Active && SalleActive; }
        }

        public override string ToString()
        {
            return string.Format("{0} - place {1}", NomSalle, Numero);
        }
    }
}
