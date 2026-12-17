using System;
using System.Security.Cryptography;
using ITStudentLibrary.Data;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Services
{
    /// <summary>
    /// Service gérant la logique d'authentification en deux étapes (2FA) :
    /// vérification du mot de passe puis émission et contrôle du code envoyé par email.
    /// </summary>
    public class ServiceAuthentification
    {
        private readonly UtilisateurRepository       _utilisateurRepo;
        private readonly CodeVerificationRepository  _codeRepo;
        private readonly ServiceEmail                _serviceEmail;

        // SPRINT2 (BF-09) : règles du blocage. Les valeurs viennent du backlog
        // (5 échecs consécutifs, 15 minutes), on les garde en constantes ici.
        public const int    SeuilEchecs          = 5;
        public const int    DureeBlocageMinutes  = 15;
        public const string MessageCompteBloque  =
            "Compte temporairement bloqué. Réessayez plus tard.";

        public ServiceAuthentification()
        {
            _utilisateurRepo = new UtilisateurRepository();
            _codeRepo        = new CodeVerificationRepository();
            _serviceEmail    = new ServiceEmail();
        }

        public ServiceAuthentification(
            UtilisateurRepository       utilisateurRepo,
            CodeVerificationRepository  codeRepo,
            ServiceEmail                serviceEmail)
        {
            _utilisateurRepo = utilisateurRepo;
            _codeRepo        = codeRepo;
            _serviceEmail    = serviceEmail;
        }

        
        // Étape 1 : Vérification de l'identifiant et du mot de passe
    
        /// <summary>
        /// Vérifie le couple identifiant (email ou matricule) et mot de passe.
        /// Retourne un message générique en cas d'erreur pour éviter l'énumération des comptes.
        /// </summary>
        public (bool Succes, string Message, int UtilisateurId) VerifierIdentifiants(
            string identifiant, string motDePasse)
        {
            const string messageGenerique =
                "Identifiant ou mot de passe incorrect.";

            try
            {
                Utilisateur utilisateur = _utilisateurRepo
                    .ChercherParIdentifiant(identifiant?.Trim());

                if (utilisateur == null || !utilisateur.Actif)
                    return (false, messageGenerique, 0);

                // SPRINT2 (BF-09) : compte bloqué -> on ne regarde même pas le mot de passe.
                // Sinon quelqu'un pourrait continuer à tester des mots de passe pendant
                // le blocage et savoir lequel est bon grâce à un message différent.
                if (utilisateur.EstBloque())
                    return (false, MessageCompteBloque, 0);

                if (!PasswordHasher.Verifier(motDePasse, utilisateur.MotDePasseHash))
                {
                    // SPRINT2 (BF-09) : on compte l'échec côté base (UPDATE atomique).
                    // Le message reste le même que pour un mauvais identifiant :
                    // on ne veut pas révéler que le compte existe. Le 5e échec
                    // affiche encore le message générique, c'est la tentative
                    // suivante qui tombera sur "compte temporairement bloqué".
                    _utilisateurRepo.EnregistrerEchec(
                        utilisateur.Id, SeuilEchecs, DureeBlocageMinutes);
                    return (false, messageGenerique, 0);
                }

                // SPRINT2 (BF-09) : bon mot de passe -> on efface l'historique d'échecs
                // avant de passer à l'étape du code (qui, elle, a ses propres essais).
                _utilisateurRepo.ReinitialiserEchecs(utilisateur.Id);

                GenererEtEnvoyerCode(utilisateur);

                return (true, null, utilisateur.Id);
            }
            catch (Exception)
            {
                return (false, "Une erreur inattendue s'est produite. Veuillez réessayer.", 0);
            }
        }

       
        // Étape 2 : Gestion et validation du code 2FA
        

        /// <summary>
        /// Génère un code aléatoire à 6 chiffres, stocke son hash avec une expiration à 5 min,
        /// puis le transmet par e-mail au destinataire.
        /// </summary>
        public void GenererEtEnvoyerCode(Utilisateur utilisateur)
        {
            if (utilisateur == null) throw new ArgumentNullException("utilisateur");

            string codeClair = GenererCode6Chiffres();
            string codeHash  = PasswordHasher.Hacher(codeClair);

            var cv = new CodeVerification
            {
                UtilisateurId  = utilisateur.Id,
                CodeHash       = codeHash,
                DateExpiration = DateTime.UtcNow.AddMinutes(5),
                Essais         = 0,
                Utilise        = false
            };

            _codeRepo.Inserer(cv);
            _serviceEmail.EnvoyerCode(utilisateur.Email, utilisateur.Nom, codeClair);
        }

        /// <summary>
        /// Vérifie le code saisi par l'utilisateur.
        /// Incrémente essais à chaque tentative incorrecte et invalide le code si expiré ou épuisé.
        /// En cas de succès : marque le code comme utilisé et ouvre la session.
        /// </summary>
        public (bool Succes, string Message) ValiderCode(int utilisateurId, string codeSaisi)
        {
            try
            {
                CodeVerification cv = _codeRepo.ChercherActif(utilisateurId);

                if (cv == null)
                    return (false, "Aucun code valide en attente. Veuillez vous reconnecter.");

                if (cv.EstExpire())
                {
                    _codeRepo.MarquerUtilise(cv.Id);
                    return (false, "Le code a expiré. Veuillez demander un nouveau code.");
                }

                if (cv.Essais >= 5)
                {
                    _codeRepo.MarquerUtilise(cv.Id);
                    return (false, "Trop de tentatives. Veuillez demander un nouveau code.");
                }

                if (!PasswordHasher.Verifier(codeSaisi?.Trim(), cv.CodeHash))
                {
                    _codeRepo.IncrementerEssais(cv.Id);

                    int essaisRestants = 5 - (cv.Essais + 1);
                    if (essaisRestants <= 0)
                    {
                        _codeRepo.MarquerUtilise(cv.Id);
                        return (false, "Trop de tentatives. Veuillez demander un nouveau code.");
                    }

                    return (false, string.Format(
                        "Code incorrect. Il vous reste {0} essai(s).", essaisRestants));
                }

                _codeRepo.MarquerUtilise(cv.Id);

                Utilisateur utilisateur = _utilisateurRepo.ChercherParId(utilisateurId);
                if (utilisateur == null)
                    return (false, "Erreur interne : utilisateur introuvable.");

                // SPRINT4 (BF-60) : compte désactivé par l'administrateur entre la
                // saisie du mot de passe et celle du code : pas de session.
                if (!utilisateur.Actif)
                    return (false, "Aucun code valide en attente. Veuillez vous reconnecter.");

                SessionCourante.Instance.Ouvrir(utilisateur);

                return (true, null);
            }
            catch (Exception)
            {
                return (false, "Une erreur inattendue s'est produite. Veuillez réessayer.");
            }
        }

        /// <summary>
        /// Invalide tous les codes actifs de l'utilisateur, en génère un nouveau
        /// et l'envoie par e-mail.
        /// </summary>
        public (bool Succes, string Message) RenvoyerCode(int utilisateurId)
        {
            try
            {
                _codeRepo.InvaliderTousActifs(utilisateurId);

                Utilisateur utilisateur = _utilisateurRepo.ChercherParId(utilisateurId);
                if (utilisateur == null)
                    return (false, "Utilisateur introuvable.");

                GenererEtEnvoyerCode(utilisateur);
                return (true, "Un nouveau code a été envoyé à votre adresse e-mail.");
            }
            catch (Exception)
            {
                return (false, "Impossible d'envoyer le code. Vérifiez votre connexion réseau.");
            }
        }

        // NEW MODIFICATION : Exposition des méthodes de génération et de hachage pour la création de compte
        /// <summary>
        /// Génère un mot de passe temporaire aléatoire conforme à la politique (RNGCryptoServiceProvider).
        /// </summary>
        public static string GenererMotDePasseTemporaire()
        {
            return PasswordPolicy.GenererMotDePasseTemporaire();
        }

        /// <summary>
        /// Hache un mot de passe avec PBKDF2-SHA256 et un sel aléatoire.
        /// </summary>
        public static string HacherMotDePasse(string motDePasse)
        {
            return PasswordHasher.Hacher(motDePasse);
        }

        /// <summary>
        /// Génère un code à 6 chiffres cryptographiquement sûr.
        /// </summary>
        public static string GenererCode6Chiffres()
        {
            byte[] buf = new byte[4];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(buf);

            uint valeur = BitConverter.ToUInt32(buf, 0) % 1_000_000u;
            return valeur.ToString("D6");
        }
    }
}
