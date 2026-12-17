using System.Configuration;
using System.Text;
using ITStudentLibrary.Models;

namespace ITStudentLibrary.Services
{
    /// <summary>
    /// SPRINT3 (BF-37, BF-30) : règles métier du catalogue, indépendantes des
    /// formulaires (donc réutilisables et testables) :
    ///   - longueurs maximales (alignées sur les colonnes SQL) ;
    ///   - normalisation et contrôle de l'ISBN ;
    ///   - échappement des caractères spéciaux du LIKE pour la recherche ;
    ///   - taille d'une page de résultats (App.config : TaillePageRecherche).
    /// </summary>
    public static class ReglesLivre
    {
        // Longueurs des colonnes de 03_Sprint3.sql.
        public const int LongueurTitre        = 300;
        public const int LongueurAuteur       = 200;
        public const int LongueurCategorie    = 100;
        public const int LongueurLocalisation = 100;
        public const int LongueurIsbnSaisie   = 20;
        public const int LongueurCodeExemplaire = 30;

        private const int TaillePageParDefaut = 10;
        private const int TaillePageMax       = 200;

        /// <summary>
        /// Nombre de livres par page de recherche (clé TaillePageRecherche).
        /// Valeur absente ou incorrecte : 10.
        /// </summary>
        public static int TaillePageRecherche
        {
            get
            {
                string val = ConfigurationManager.AppSettings["TaillePageRecherche"];
                if (int.TryParse(val, out int n) && n > 0 && n <= TaillePageMax)
                    return n;
                return TaillePageParDefaut;
            }
        }

        // ----------------------------------------------------------------
        //  ISBN
        // ----------------------------------------------------------------

        /// <summary>
        /// Retire tirets et espaces et met le "x" final en majuscule :
        /// "978-2-07-036822-8" devient "9782070368228".
        /// Renvoie null si la saisie est vide.
        /// </summary>
        public static string NormaliserIsbn(string saisie)
        {
            if (string.IsNullOrWhiteSpace(saisie))
                return null;

            var sb = new StringBuilder(saisie.Length);
            foreach (char c in saisie)
            {
                if (c == '-' || char.IsWhiteSpace(c))
                    continue;
                sb.Append(char.ToUpperInvariant(c));
            }
            return sb.Length == 0 ? null : sb.ToString();
        }

        /// <summary>
        /// ISBN déjà normalisé : 10 caractères (9 chiffres + chiffre ou X)
        /// ou 13 chiffres. Pas de contrôle de la clé : le backlog ne le demande pas.
        /// Renvoie null si l'ISBN est valide (ou absent), sinon le message.
        /// </summary>
        public static string ValiderIsbn(string isbnNormalise)
        {
            if (isbnNormalise == null)
                return null; // facultatif

            if (isbnNormalise.Length != 10 && isbnNormalise.Length != 13)
                return "L'ISBN doit contenir 10 ou 13 caractères (sans tirets ni espaces).";

            for (int i = 0; i < isbnNormalise.Length; i++)
            {
                char c = isbnNormalise[i];
                bool xFinalIsbn10 = isbnNormalise.Length == 10 && i == 9 && c == 'X';
                if (!char.IsDigit(c) && !xFinalIsbn10)
                    return "L'ISBN ne doit contenir que des chiffres (le dernier caractère d'un ISBN à 10 caractères peut être X).";
            }
            return null;
        }

        /// <summary>
        /// Contrôle d'un critère ISBN de recherche (peut être partiel) :
        /// uniquement des chiffres et X. Renvoie null si correct.
        /// </summary>
        public static string ValiderIsbnRecherche(string isbnNormalise)
        {
            if (isbnNormalise == null)
                return null;

            foreach (char c in isbnNormalise)
            {
                if (!char.IsDigit(c) && c != 'X')
                    return "L'ISBN recherché ne doit contenir que des chiffres (et éventuellement X).";
            }
            return null;
        }

        // ----------------------------------------------------------------
        //  Livre et exemplaires
        // ----------------------------------------------------------------

        /// <summary>
        /// SPRINT3 (BF-37) : contrôle des champs d'un livre déjà nettoyé (trim,
        /// ISBN normalisé). Renvoie null si tout est correct.
        /// </summary>
        public static string ValiderLivre(Livre livre)
        {
            if (string.IsNullOrEmpty(livre.Titre))
                return "Le titre est obligatoire.";
            if (livre.Titre.Length > LongueurTitre)
                return string.Format("Le titre ne doit pas dépasser {0} caractères.", LongueurTitre);

            if (string.IsNullOrEmpty(livre.Auteur))
                return "L'auteur est obligatoire.";
            if (livre.Auteur.Length > LongueurAuteur)
                return string.Format("L'auteur ne doit pas dépasser {0} caractères.", LongueurAuteur);

            if (string.IsNullOrEmpty(livre.Categorie))
                return "La catégorie est obligatoire.";
            if (livre.Categorie.Length > LongueurCategorie)
                return string.Format("La catégorie ne doit pas dépasser {0} caractères.", LongueurCategorie);

            if (string.IsNullOrEmpty(livre.Localisation))
                return "La localisation est obligatoire.";
            if (livre.Localisation.Length > LongueurLocalisation)
                return string.Format("La localisation ne doit pas dépasser {0} caractères.", LongueurLocalisation);

            return ValiderIsbn(livre.ISBN);
        }

        /// <summary>SPRINT3 (BF-37) : code d'exemplaire déjà "trimé". Null si correct.</summary>
        public static string ValiderCodeExemplaire(string code)
        {
            if (string.IsNullOrEmpty(code))
                return "Le code de l'exemplaire est obligatoire.";
            if (code.Length > LongueurCodeExemplaire)
                return string.Format("Le code de l'exemplaire ne doit pas dépasser {0} caractères.", LongueurCodeExemplaire);
            return null;
        }

        /// <summary>Trim + chaîne vide transformée en null.</summary>
        public static string Nettoyer(string saisie)
        {
            if (saisie == null) return null;
            string s = saisie.Trim();
            return s.Length == 0 ? null : s;
        }

        // ----------------------------------------------------------------
        //  SPRINT3 (BF-30) : motif LIKE sûr
        // ----------------------------------------------------------------

        /// <summary>Caractère d'échappement utilisé avec "LIKE ... ESCAPE N'\'".</summary>
        public const char CaractereEchappement = '\\';

        /// <summary>
        /// Transforme une saisie en motif "contient" pour LIKE : %saisie%.
        /// Les caractères qui ont un sens pour LIKE (%, _, [ et le caractère
        /// d'échappement lui-même) sont échappés : taper "100%" cherche bien
        /// le texte "100%" et ne renvoie pas tout le catalogue.
        /// La valeur part ensuite dans un SqlParameter (jamais concaténée au SQL).
        /// </summary>
        public static string MotifContient(string saisie)
        {
            var sb = new StringBuilder(saisie.Length * 2 + 2);
            sb.Append('%');
            foreach (char c in saisie)
            {
                if (c == '%' || c == '_' || c == '[' || c == CaractereEchappement)
                    sb.Append(CaractereEchappement);
                sb.Append(c);
            }
            sb.Append('%');
            return sb.ToString();
        }
    }
}
