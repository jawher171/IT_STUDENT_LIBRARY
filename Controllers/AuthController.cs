using System;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Controllers
{
    /// <summary>
    /// Contrôleur dédié à l'authentification et à la gestion des accès.
    // Traite les flux de connexion en deux étapes (mot de passe puis code e-mail)
    /// et vérifie les permissions selon le rôle de l'utilisateur.
    /// </summary>
    public class AuthController
    {
        private readonly ServiceAuthentification _serviceAuthentification;

        public AuthController()
        {
            _serviceAuthentification = new ServiceAuthentification();
        }

        public AuthController(ServiceAuthentification serviceAuthentification)
        {
            _serviceAuthentification = serviceAuthentification;
        }

        //  validation des identifiants (email/matricule + mot de passe)
        

        /// <summary>
        /// Valide les identifiants saisis et déclenche l'envoi du code si tout est correct.
        /// </summary>
        public (bool Succes, string Message, int UtilisateurId) SeConnecter(
            string identifiant, string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(identifiant))
                return (false, "Veuillez saisir votre identifiant.", 0);

            if (string.IsNullOrWhiteSpace(motDePasse))
                return (false, "Veuillez saisir votre mot de passe.", 0);

            return _serviceAuthentification.VerifierIdentifiants(identifiant.Trim(), motDePasse);
        }

        
        //validation du code de vérification reçu par e-mail
        

        /// <summary>
        /// Vérifie le code à 6 chiffres saisi et ouvre la session en cas de succès.
        /// </summary>
        public (bool Succes, string Message) ValiderCode(int utilisateurId, string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Trim().Length != 6)
                return (false, "Le code doit contenir exactement 6 chiffres.");

            return _serviceAuthentification.ValiderCode(utilisateurId, code.Trim());
        }

        
        // Renvoi d'un nouveau code
        

        /// <summary>
        /// Invalide le code en cours et génère un nouveau code envoyé par mail.
        /// </summary>
        public (bool Succes, string Message) RenvoyerCode(int utilisateurId)
        {
            if (utilisateurId <= 0)
                return (false, "Identifiant utilisateur invalide.");

            return _serviceAuthentification.RenvoyerCode(utilisateurId);
        }

      
        // Contrôle des autorisations d'accès
    

        /// <summary>
        /// Vérifie que la session active est valide et possède le rôle requis.
        /// </summary>
        /// <param name="roleRequis">Rôle minimum requis.</param>
        /// <returns>(autorisé, messageErreur)</returns>
        public (bool Autorise, string Message) VerifierAcces(Role roleRequis)
        {
            SessionCourante session = SessionCourante.Instance;

            if (!session.EstValide())
                return (false, "Votre session a expiré. Veuillez vous reconnecter.");

            if (session.Role != roleRequis)
                return (false, "Accès refusé : vous n'avez pas les droits nécessaires.");

            return (true, null);
        }

        /// <summary>
        /// Surcharge acceptant plusieurs rôles autorisés.
        /// </summary>
        public (bool Autorise, string Message) VerifierAcces(params Role[] rolesAutorises)
        {
            SessionCourante session = SessionCourante.Instance;

            if (!session.EstValide())
                return (false, "Votre session a expiré. Veuillez vous reconnecter.");

            foreach (Role r in rolesAutorises)
            {
                if (session.Role == r)
                    return (true, null);
            }

            return (false, "Accès refusé : vous n'avez pas les droits nécessaires.");
        }
    }
}
