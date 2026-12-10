using System;
using System.Net.Mail;
using ITStudentLibrary.Data;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Controllers
{
    /// <summary>
    /// Contrôleur gérant la création des comptes utilisateurs par un administrateur.
    /// </summary>
    public class CompteController
    {
        // NEW MODIFICATION : Injection de ServiceEmail pour l'envoi des identifiants à la création
        private readonly UtilisateurRepository _utilisateurRepo;
        private readonly AuthController        _authController;
        private readonly ServiceEmail          _serviceEmail;

        public CompteController()
        {
            _utilisateurRepo = new UtilisateurRepository();
            _authController  = new AuthController();
            _serviceEmail    = new ServiceEmail();
        }

        public CompteController(
            UtilisateurRepository utilisateurRepo,
            AuthController        authController,
            ServiceEmail          serviceEmail = null)
        {
            _utilisateurRepo = utilisateurRepo;
            _authController  = authController;
            _serviceEmail    = serviceEmail ?? new ServiceEmail();
        }

        /// <summary>
        /// Crée un nouvel utilisateur après validation des champs et de l'unicité,
        /// puis envoie ses identifiants par e-mail.
        /// Si l'envoi échoue, la création est annulée en base.
        /// </summary>
        // NEW MODIFICATION : CreerCompte remplace Creer, envoie les identifiants par e-mail et annule en base en cas d'échec
        public (bool Succes, string Message) CreerCompte(
            string nom,
            string email,
            string matricule,
            string roleStr)
        {
            // Vérification des droits : réservé aux administrateurs
            var acces = _authController.VerifierAcces(Role.Administrateur);
            if (!acces.Autorise)
                return (false, acces.Message);

            // Validation des champs obligatoires
            if (string.IsNullOrWhiteSpace(nom))
                return (false, "Le nom est obligatoire.");

            if (string.IsNullOrWhiteSpace(email))
                return (false, "L'adresse e-mail est obligatoire.");

            string emailNormalise = email.Trim().ToLowerInvariant();
            if (!EstEmailValide(emailNormalise))
                return (false, "L'adresse e-mail semble invalide.");

            if (string.IsNullOrWhiteSpace(matricule))
                return (false, "Le matricule est obligatoire.");

            string matriculePropre = matricule.Trim();

            Role role;
            try
            {
                role = (Role)Enum.Parse(typeof(Role), roleStr, ignoreCase: true);
            }
            catch
            {
                return (false, "Le rôle sélectionné est invalide.");
            }

            // Vérification de l'unicité de l'email et du matricule
            if (_utilisateurRepo.EmailExiste(emailNormalise))
                return (false,
                    string.Format("L'adresse e-mail '{0}' est déjà utilisée par un autre compte.",
                        emailNormalise));

            if (_utilisateurRepo.MatriculeExiste(matriculePropre))
                return (false,
                    string.Format("Le matricule '{0}' est déjà utilisé par un autre compte.",
                        matriculePropre));

            // Génération et hachage du mot de passe temporaire (jamais stocké ni journalisé en clair)
            string mdpTemporaire = ServiceAuthentification.GenererMotDePasseTemporaire();
            string mdpHash       = ServiceAuthentification.HacherMotDePasse(mdpTemporaire);

            var nouvelUtilisateur = new Utilisateur
            {
                Nom            = nom.Trim(),
                Email          = emailNormalise,
                Matricule      = matriculePropre,
                MotDePasseHash = mdpHash,
                Role           = role,
                Actif          = true,
                DateCreation   = DateTime.UtcNow
            };

            int nouvelId;
            try
            {
                nouvelId = _utilisateurRepo.Inserer(nouvelUtilisateur);
                nouvelUtilisateur.Id = nouvelId;
            }
            catch (Exception)
            {
                return (false,
                    "Une erreur est survenue lors de la création du compte. " +
                    "Veuillez vérifier l'unicité de l'email et du matricule.");
            }

            // NEW MODIFICATION : Envoi des identifiants par e-mail ; suppression compensatoire si l'envoi échoue
            try
            {
                _serviceEmail.EnvoyerIdentifiants(nouvelUtilisateur.Email, mdpTemporaire);
            }
            catch (Exception)
            {
                try
                {
                    _utilisateurRepo.Supprimer(nouvelId);
                }
                catch (Exception)
                {
                    // La suppression compensatoire a échoué ; le message d'erreur reste affiché à l'admin
                }

                return (false, "Échec de l'envoi de l'email : le compte n'a pas été créé");
            }

            return (true, "Compte créé, identifiants envoyés par email");
        }

        private static bool EstEmailValide(string email)
        {
            if (!email.Contains("@") || !email.Contains("."))
                return false;

            try
            {
                var addr = new MailAddress(email);
                return string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
    }
}
