using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Controllers
{
    /// <summary>
    /// SPRINT2 (BF-11) : tout ce qui touche à la fin de session côté interface.
    ///   - installer / retirer le filtre d'activité ;
    ///   - déconnexion volontaire ou expiration : fermer toutes les fenêtres
    ///     et revenir à l'écran de connexion ;
    ///   - garde commune à chaque formulaire : pas de session valide ou pas le
    ///     bon rôle, on ne laisse pas la fenêtre fonctionner (NF-05).
    /// </summary>
    public static class GestionnaireSession
    {
        public const string MessageSessionExpiree =
            "Session expirée. Veuillez vous reconnecter.";

        public const string MessageAccesRefuse =
            "Accès refusé : vous n'avez pas les droits nécessaires.";

        private static FiltreActivite _filtre;

        /// <summary>
        /// Vrai pendant qu'on ferme les fenêtres pour revenir à la connexion.
        /// FrmPrincipal s'en sert pour savoir s'il doit quitter l'appli
        /// (fermeture par la croix) ou simplement se laisser fermer.
        /// </summary>
        public static bool RetourEnCours { get; private set; }

        
        //  Filtre d'activité
        

        /// <summary>Installe le filtre souris/clavier (une seule fois).</summary>
        public static void DemarrerSurveillance()
        {
            if (_filtre != null) return;
            _filtre = new FiltreActivite();
            Application.AddMessageFilter(_filtre);
        }

        /// <summary>
        /// Retire le filtre. Important à la déconnexion : sinon, à chaque
        /// nouvelle connexion on empilerait un filtre de plus (fuite mémoire).
        /// </summary>
        public static void ArreterSurveillance()
        {
            if (_filtre == null) return;
            Application.RemoveMessageFilter(_filtre);
            _filtre = null;
        }

    
        //  Retour à l'écran de connexion
    

        /// <summary>
        /// Ferme la session, ferme toutes les fenêtres ouvertes (sauf la
        /// connexion) puis réaffiche FrmConnexion avec le message donné.
        /// Sert à la fois pour "Se déconnecter" et pour l'expiration.
        /// </summary>
        public static void RetourConnexion(string message)
        {
            if (RetourEnCours) return;
            RetourEnCours = true;

            try
            {
                SessionCourante.Instance.Fermer();
                ArreterSurveillance();

                // On copie la liste avant de fermer : fermer une fenêtre modifie
                // Application.OpenForms pendant qu'on la parcourt.
                // On ferme dans l'ordre inverse d'ouverture : d'abord les boîtes
                // de dialogue du dessus, ensuite la fenêtre principale.
                List<Form> aFermer = Application.OpenForms
                    .Cast<Form>()
                    .Where(f => !(f is Forms.FrmConnexion))
                    .Reverse()
                    .ToList();

                foreach (Form f in aFermer)
                {
                    if (!f.IsDisposed)
                        f.Close();
                }

                // La fenêtre de connexion d'origine est juste cachée depuis la
                // connexion réussie : on la réutilise plutôt que d'en recréer une.
                Forms.FrmConnexion connexion = Application.OpenForms
                    .OfType<Forms.FrmConnexion>()
                    .FirstOrDefault(f => !f.IsDisposed);

                if (connexion == null)
                    connexion = new Forms.FrmConnexion();

                connexion.PreparerNouvelleConnexion(message);
            }
            finally
            {
                RetourEnCours = false;
            }
        }

        // ----------------------------------------------------------------
        //  Garde commune aux formulaires (NF-05, défense en profondeur)
        // ----------------------------------------------------------------

        /// <summary>
        /// À appeler dans le Load de chaque formulaire du Sprint 2.
        /// Même si le menu cache déjà l'entrée, on revérifie ici : une fenêtre
        /// ne doit jamais marcher sans session valide ni avec le mauvais rôle.
        /// Renvoie false si la fenêtre doit se fermer (c'est déjà programmé).
        /// </summary>
        public static bool VerifierAccesFormulaire(Form formulaire, params Role[] rolesAutorises)
        {
            if (!SessionCourante.Instance.EstValide())
            {
                // BeginInvoke : on laisse le Load se terminer proprement avant
                // de tout fermer, sinon on fermerait la fenêtre en pleine création.
                formulaire.BeginInvoke(new Action(() => RetourConnexion(MessageSessionExpiree)));
                return false;
            }

            if (!rolesAutorises.Contains(SessionCourante.Instance.Role))
            {
                MessageBox.Show(MessageAccesRefuse, "Accès refusé",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                formulaire.BeginInvoke(new Action(formulaire.Close));
                return false;
            }

            return true;
        }

        /// <summary>
        /// Affiche un refus venant d'un contrôleur. Si le refus vient en fait
        /// d'une session expirée entre deux ticks du timer, on renvoie
        /// directement à la connexion au lieu d'afficher un simple message.
        /// Renvoie vrai si on est reparti vers la connexion.
        /// </summary>
        public static bool RedirigerSiSessionExpiree(Form formulaire)
        {
            if (SessionCourante.Instance.EstValide())
                return false;

            formulaire.BeginInvoke(new Action(() => RetourConnexion(MessageSessionExpiree)));
            return true;
        }
    }
}
