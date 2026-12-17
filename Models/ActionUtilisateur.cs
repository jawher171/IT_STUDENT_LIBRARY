namespace ITStudentLibrary.Models
{
    /// <summary>
    /// SPRINT4 (BF-60) : actions de l'administrateur sur un compte.
    /// Aucune suppression : un compte se désactive (décision du Sprint 4).
    /// </summary>
    public enum ActionUtilisateur
    {
        ChangerRole,
        Activer,
        Desactiver,
        Debloquer
    }
}
