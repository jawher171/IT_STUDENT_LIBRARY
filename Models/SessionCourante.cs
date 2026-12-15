using System;
using System.Configuration;

namespace ITStudentLibrary.Models
{
    /// <summary>
    /// Session de l'utilisateur connecté, gardée en mémoire (appli de bureau).
    /// SPRINT2 (BF-11) : la session n'expire plus 15 minutes après la connexion,
    /// mais après 15 minutes SANS activité (souris ou clavier). L'activité est
    /// signalée par FiltreActivite via EnregistrerActivite().
    /// Pas de table SESSION_UTILISATEUR : tout reste dans ce singleton.
    /// </summary>
    public sealed class SessionCourante
    {

        private static SessionCourante _instance;
        private static readonly object _verrou = new object();

        public static SessionCourante Instance
        {
            get
            {
                lock (_verrou)
                {
                    if (_instance == null)
                        _instance = new SessionCourante();
                    return _instance;
                }
            }
        }

        private SessionCourante() { }


        public int      UtilisateurId  { get; private set; }
        public string   Nom            { get; private set; }
        public string   Email          { get; private set; }
        public Role     Role           { get; private set; }
        public DateTime HeureDebut     { get; private set; }
        public bool     EstOuverte     { get; private set; }

        // SPRINT2 (BF-11) : dernier clic ou dernière touche détectés dans l'appli.
        // DateTime.Now suffit ici : tout se passe sur le même poste.
        public DateTime DerniereActivite { get; private set; }

        // SPRINT2 (BF-11) : durée d'inactivité tolérée (clé déjà présente au Sprint 1).
        private TimeSpan DureeMaximale
        {
            get
            {
                string val = ConfigurationManager.AppSettings["Session.DureeMinutes"];
                if (int.TryParse(val, out int minutes) && minutes > 0)
                    return TimeSpan.FromMinutes(minutes);
                return TimeSpan.FromMinutes(15);
            }
        }


        public void Ouvrir(Utilisateur utilisateur)
        {
            if (utilisateur == null) throw new ArgumentNullException("utilisateur");

            UtilisateurId    = utilisateur.Id;
            Nom              = utilisateur.Nom;
            Email            = utilisateur.Email;
            Role             = utilisateur.Role;
            HeureDebut       = DateTime.Now;
            DerniereActivite = HeureDebut; // SPRINT2 : la connexion compte comme une activité
            EstOuverte       = true;
        }

        /// <summary>
        /// SPRINT2 (BF-11) : la session est valide si elle est ouverte et que
        /// l'utilisateur a bougé la souris ou tapé au clavier récemment.
        /// </summary>
        public bool EstValide()
        {
            return EstOuverte && (DateTime.Now - DerniereActivite) < DureeMaximale;
        }

        /// <summary>
        /// SPRINT2 (BF-11) : appelé par le filtre de messages à chaque action.
        /// Attention : une session déjà expirée ne doit PAS être relancée par un
        /// simple mouvement de souris, sinon le timer de 30 s pourrait la rater.
        /// </summary>
        public void EnregistrerActivite()
        {
            if (EstValide())
                DerniereActivite = DateTime.Now;
        }


        public void Fermer()
        {
            EstOuverte    = false;
            UtilisateurId = 0;
            Nom           = null;
            Email         = null;
            Role          = default(Role);
        }
    }
}
