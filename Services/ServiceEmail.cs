using System;
using System.Configuration;
using System.Net;
using System.Net.Sockets;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace ITStudentLibrary.Services
{
    /// <summary>
    /// Service d'envoi d'e-mails via MailKit sur TLS.
    /// La configuration SMTP est lue depuis App.config.
    /// </summary>
    public class ServiceEmail
    {
        private readonly string _hote;
        private readonly int    _port;
        private readonly string _utilisateur;
        private readonly string _motDePasse;
        private readonly string _nomAffiche;

        public ServiceEmail()
        {
            _hote        = Lire("Smtp.Hote");
            _port        = int.Parse(Lire("Smtp.Port"));
            _utilisateur = Lire("Smtp.Utilisateur");
            _motDePasse  = Lire("Smtp.MotDePasse");
            _nomAffiche  = ConfigurationManager.AppSettings["Smtp.NomAffiche"]
                            ?? "IT Student Library";
        }

        /// <summary>
        /// Envoie un code de vérification à 6 chiffres par e-mail (signature UML).
        /// </summary>
        public void EnvoyerCode(string email, string code)
        {
            EnvoyerCode(email, null, code);
        }

        /// <summary>
        /// Envoie un code de vérification à 6 chiffres par e-mail avec nom affiché.
        /// </summary>
        public void EnvoyerCode(string destinataireEmail, string destinataireNom, string code)
        {
            if (string.IsNullOrWhiteSpace(destinataireEmail))
                throw new ArgumentNullException("destinataireEmail");
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentNullException("code");

            var destinataire = ValiderEtCreerAdresse(destinataireEmail, destinataireNom);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_nomAffiche, _utilisateur));
            message.To.Add(destinataire);
            message.Subject = "IT Student Library — Votre code de vérification";

            message.Body = new TextPart("html")
            {
                Text = CreerCorpsEmail(destinataireNom ?? "Utilisateur", code)
            };

            EnvoyerMessage(message);
        }
        /// Lève une exception explicite en cas d'échec (adresse invalide, connexion, authentification).
        // NEW MODIFICATION : Envoi des identifiants initiaux par e-mail lors de la création de compte
        public void EnvoyerIdentifiants(string email, string motDePasseTemporaire)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("L'adresse e-mail du destinataire est obligatoire.", "email");
            if (string.IsNullOrWhiteSpace(motDePasseTemporaire))
                throw new ArgumentException("Le mot de passe temporaire est obligatoire.", "motDePasseTemporaire");

            var destinataire = ValiderEtCreerAdresse(email, null);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_nomAffiche, _utilisateur));
            message.To.Add(destinataire);
            message.Subject = "Votre compte IT Student Library a été créé";

            message.Body = new TextPart("html")
            {
                Text = CreerCorpsEmailIdentifiants(email.Trim(), motDePasseTemporaire)
            };

            EnvoyerMessage(message);
        }

        // NEW MODIFICATION : Méthode commune d'envoi SMTP TLS (StartTls ou SslOnConnect selon le port)
        private void EnvoyerMessage(MimeMessage message)
        {
            SecureSocketOptions optionsTls = _port == 465
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;

            try
            {
                using (var client = new SmtpClient())
                {
                    client.Connect(_hote, _port, optionsTls);
                    client.Authenticate(_utilisateur, _motDePasse);
                    client.Send(message);
                    client.Disconnect(quit: true);
                }
            }
            catch (AuthenticationException ex)
            {
                throw new InvalidOperationException(
                    "Échec de l'authentification auprès du serveur SMTP.", ex);
            }
            catch (SmtpCommandException ex)
            {
                throw new InvalidOperationException(
                    "Le serveur SMTP a refusé l'envoi du message.", ex);
            }
            catch (SmtpProtocolException ex)
            {
                throw new InvalidOperationException(
                    "Erreur de protocole lors de l'échange avec le serveur SMTP.", ex);
            }
            catch (SocketException ex)
            {
                throw new InvalidOperationException(
                    "Impossible de joindre le serveur SMTP.", ex);
            }
        }

        private static MailboxAddress ValiderEtCreerAdresse(string email, string nomAffiche)
        {
            string propre = email.Trim();
            if (!MailboxAddress.TryParse(propre, out MailboxAddress adresse))
                throw new ArgumentException(
                    "L'adresse e-mail du destinataire est invalide.", "email");

            if (!string.IsNullOrWhiteSpace(nomAffiche))
                return new MailboxAddress(nomAffiche.Trim(), adresse.Address);

            return adresse;
        }

        private static string CreerCorpsEmail(string nom, string code)
        {
            return string.Format(@"
<!DOCTYPE html>
<html lang=""fr"">
<head><meta charset=""utf-8""></head>
<body style=""font-family:Arial,sans-serif;background:#f4f6f9;padding:30px;"">
  <div style=""max-width:480px;margin:auto;background:#ffffff;border-radius:8px;
               padding:32px;box-shadow:0 2px 8px rgba(0,0,0,.12);"">
    <h2 style=""color:#16324F;margin-top:0;"">IT Student Library</h2>
    <p style=""color:#374151;"">Bonjour <strong>{0}</strong>,</p>
    <p style=""color:#374151;"">
      Votre code de vérification est&nbsp;:
    </p>
    <div style=""font-size:36px;font-weight:bold;letter-spacing:12px;color:#16324F;
                text-align:center;margin:24px 0;padding:16px;
                background:#EAF3F8;border-radius:6px;"">
      {1}
    </div>
    <p style=""color:#6B7280;font-size:13px;"">
      Ce code est valable <strong>5 minutes</strong> et ne peut être utilisé qu'une seule fois.<br>
      Si vous n'avez pas demandé cette connexion, ignorez ce message.
    </p>
    <hr style=""border:none;border-top:1px solid #E5E7EB;margin:24px 0;"">
    <p style=""color:#9CA3AF;font-size:11px;text-align:center;"">
      IT Student Library — système automatique, ne pas répondre
    </p>
  </div>
</body>
</html>", WebUtility.HtmlEncode(nom), WebUtility.HtmlEncode(code));
        }

        // NEW MODIFICATION : Modèle d'e-mail contenant l'identifiant et le mot de passe temporaire
        private static string CreerCorpsEmailIdentifiants(string email, string motDePasseTemporaire)
        {
            return string.Format(@"
<!DOCTYPE html>
<html lang=""fr"">
<head><meta charset=""utf-8""></head>
<body style=""font-family:Arial,sans-serif;background:#f4f6f9;padding:30px;"">
  <div style=""max-width:480px;margin:auto;background:#ffffff;border-radius:8px;
               padding:32px;box-shadow:0 2px 8px rgba(0,0,0,.12);"">
    <h2 style=""color:#16324F;margin-top:0;"">IT Student Library</h2>
    <p style=""color:#374151;"">Bonjour,</p>
    <p style=""color:#374151;"">
      Votre compte IT Student Library a été créé par un administrateur.
      Voici vos identifiants de connexion&nbsp;:
    </p>
    <div style=""background:#EAF3F8;border-radius:6px;padding:16px;margin:20px 0;color:#16324F;"">
      <p style=""margin:0 0 8px 0;""><strong>Identifiant (e-mail)&nbsp;:</strong> {0}</p>
      <p style=""margin:0;""><strong>Mot de passe temporaire&nbsp;:</strong> {1}</p>
    </div>
    <p style=""color:#6B7280;font-size:13px;"">
      Utilisez ces identifiants dans l'application de bureau pour vous connecter,
      puis saisissez le code à 6 chiffres qui vous sera envoyé par e-mail.
    </p>
    <hr style=""border:none;border-top:1px solid #E5E7EB;margin:24px 0;"">
    <p style=""color:#9CA3AF;font-size:11px;text-align:center;"">
      IT Student Library — système automatique, ne pas répondre
    </p>
  </div>
</body>
</html>", WebUtility.HtmlEncode(email), WebUtility.HtmlEncode(motDePasseTemporaire));
        }

        private static string Lire(string cle)
        {
            string val = ConfigurationManager.AppSettings[cle];
            if (string.IsNullOrWhiteSpace(val))
                throw new InvalidOperationException(
                    string.Format("La clé App.config '{0}' est absente ou vide.", cle));
            return val;
        }
    }
}
