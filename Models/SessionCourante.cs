using System;
using System.Configuration;

namespace ITStudentLibrary.Models
{
    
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

            UtilisateurId = utilisateur.Id;
            Nom           = utilisateur.Nom;
            Email         = utilisateur.Email;
            Role          = utilisateur.Role;
            HeureDebut    = DateTime.Now;
            EstOuverte    = true;
        }

        
        public bool EstValide()
        {
            return EstOuverte && (DateTime.Now - HeureDebut) < DureeMaximale;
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
