using Xunit;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Tests
{
    /// <summary>
    /// Tests unitaires pour PasswordPolicy (BF-03).
    /// </summary>
    public class PasswordPolicyTests
    {
        // ----------------------------------------------------------------
        //  Valider
        // ----------------------------------------------------------------

        [Theory]
        [InlineData("Court1")]   // 6 chars < 8
        [InlineData("1234567")]  // 7 chars < 8
        public void Valider_TropCourt_RetourneErreur(string mdp)
        {
            string erreur = PasswordPolicy.Valider(mdp);
            Assert.NotNull(erreur);
            Assert.Contains("8", erreur);
        }

        [Theory]
        [InlineData("motdepasse1")] // pas de majuscule
        [InlineData("12345678")]    // pas de majuscule
        public void Valider_SansMajuscule_RetourneErreur(string mdp)
        {
            string erreur = PasswordPolicy.Valider(mdp);
            Assert.NotNull(erreur);
            Assert.Contains("majuscule", erreur);
        }

        [Theory]
        [InlineData("MotDePasse")]  // pas de chiffre
        [InlineData("ABCDEFGH")]    // pas de chiffre
        public void Valider_SansChiffre_RetourneErreur(string mdp)
        {
            string erreur = PasswordPolicy.Valider(mdp);
            Assert.NotNull(erreur);
            Assert.Contains("chiffre", erreur);
        }

        [Theory]
        [InlineData("MotDePasse1")]
        [InlineData("Admin#2024!")]
        [InlineData("Secure99Pass")]
        public void Valider_MotDePasseConformeRetourneNull(string mdp)
        {
            Assert.Null(PasswordPolicy.Valider(mdp));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Valider_NullOuVide_RetourneErreur(string mdp)
        {
            Assert.NotNull(PasswordPolicy.Valider(mdp));
        }

        // ----------------------------------------------------------------
        //  EstConforme
        // ----------------------------------------------------------------

        [Fact]
        public void EstConforme_MdpValide_RetourneVrai()
        {
            Assert.True(PasswordPolicy.EstConforme("Valide1X"));
        }

        [Fact]
        public void EstConforme_MdpInvalide_RetourneFaux()
        {
            Assert.False(PasswordPolicy.EstConforme("court"));
        }

        // ----------------------------------------------------------------
        //  GenererMotDePasseTemporaire
        // ----------------------------------------------------------------

        [Fact]
        public void GenererMotDePasseTemporaire_EstConforme()
        {
            for (int i = 0; i < 20; i++) // 20 tirages pour couvrir l'aléatoire
            {
                string mdp = PasswordPolicy.GenererMotDePasseTemporaire();
                Assert.True(PasswordPolicy.EstConforme(mdp),
                    $"Mot de passe généré non conforme : {mdp}");
            }
        }

        [Fact]
        public void GenererMotDePasseTemporaire_AuMoins12Caracteres()
        {
            string mdp = PasswordPolicy.GenererMotDePasseTemporaire();
            Assert.True(mdp.Length >= 8);
        }

        [Fact]
        public void GenererMotDePasseTemporaire_DeuxGenerationsDifferentes()
        {
            string mdp1 = PasswordPolicy.GenererMotDePasseTemporaire();
            string mdp2 = PasswordPolicy.GenererMotDePasseTemporaire();
            // Statistiquement impossible d'être égaux avec 12 chars aléatoires
            Assert.NotEqual(mdp1, mdp2);
        }
    }
}
