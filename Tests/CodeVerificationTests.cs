using System;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;
using Xunit;

namespace ITStudentLibrary.Tests
{
    /// <summary>
    /// Tests unitaires pour les règles de vérification du code 2FA (A-2).
    /// Teste l'entité CodeVerification (EstExpire, EstValide) et
    /// la génération du code (ServiceAuthentification.GenererCode6Chiffres).
    /// </summary>
    public class CodeVerificationTests
    {
        // ----------------------------------------------------------------
        //  CodeVerification.EstExpire
        // ----------------------------------------------------------------

        [Fact]
        public void EstExpire_DateDansLePasse_RetourneVrai()
        {
            var cv = new CodeVerification
            {
                DateExpiration = DateTime.UtcNow.AddMinutes(-1),
                Essais = 0,
                Utilise = false
            };
            Assert.True(cv.EstExpire());
        }

        [Fact]
        public void EstExpire_DateDansLeFutur_RetourneFaux()
        {
            var cv = new CodeVerification
            {
                DateExpiration = DateTime.UtcNow.AddMinutes(5),
                Essais = 0,
                Utilise = false
            };
            Assert.False(cv.EstExpire());
        }

        // ----------------------------------------------------------------
        //  CodeVerification.EstValide
        // ----------------------------------------------------------------

        [Fact]
        public void EstValide_CodeFraisNonUtilise_RetourneVrai()
        {
            var cv = new CodeVerification
            {
                DateExpiration = DateTime.UtcNow.AddMinutes(5),
                Essais = 0,
                Utilise = false
            };
            Assert.True(cv.EstValide());
        }

        [Fact]
        public void EstValide_CodeExpire_RetourneFaux()
        {
            var cv = new CodeVerification
            {
                DateExpiration = DateTime.UtcNow.AddSeconds(-1),
                Essais = 0,
                Utilise = false
            };
            Assert.False(cv.EstValide());
        }

        [Fact]
        public void EstValide_CodeDejaUtilise_RetourneFaux()
        {
            var cv = new CodeVerification
            {
                DateExpiration = DateTime.UtcNow.AddMinutes(5),
                Essais = 0,
                Utilise = true
            };
            Assert.False(cv.EstValide());
        }

        [Fact]
        public void EstValide_TropDEssais_RetourneFaux()
        {
            var cv = new CodeVerification
            {
                DateExpiration = DateTime.UtcNow.AddMinutes(5),
                Essais = 5,
                Utilise = false
            };
            Assert.False(cv.EstValide());
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(4)]
        public void EstValide_MoinsDeMaxEssais_RetourneVrai(int essais)
        {
            var cv = new CodeVerification
            {
                DateExpiration = DateTime.UtcNow.AddMinutes(5),
                Essais = essais,
                Utilise = false
            };
            Assert.True(cv.EstValide());
        }

        // ----------------------------------------------------------------
        //  ServiceAuthentification.GenererCode6Chiffres
        // ----------------------------------------------------------------

        [Fact]
        public void GenererCode6Chiffres_ExactementSixCaracteres()
        {
            for (int i = 0; i < 50; i++)
            {
                string code = ServiceAuthentification.GenererCode6Chiffres();
                Assert.Equal(6, code.Length);
            }
        }

        [Fact]
        public void GenererCode6Chiffres_ContientUniquementDesChiffres()
        {
            for (int i = 0; i < 50; i++)
            {
                string code = ServiceAuthentification.GenererCode6Chiffres();
                foreach (char c in code)
                    Assert.True(char.IsDigit(c), $"Caractère non numérique '{c}' dans '{code}'");
            }
        }

        [Fact]
        public void GenererCode6Chiffres_FormatD6_CommenceParZeroPossible()
        {
            // Le format D6 doit pouvoir produire "000000"
            // On vérifie simplement que le parsing int est valide pour tous les codes
            for (int i = 0; i < 100; i++)
            {
                string code = ServiceAuthentification.GenererCode6Chiffres();
                Assert.True(int.TryParse(code, out _), $"Code non parseable : {code}");
            }
        }

        // ----------------------------------------------------------------
        //  Vérification du hash du code (intégration PasswordHasher)
        // ----------------------------------------------------------------

        [Fact]
        public void CodeHash_VerifieCorrectement()
        {
            string codeClair = ServiceAuthentification.GenererCode6Chiffres();
            string codeHash  = PasswordHasher.Hacher(codeClair);
            Assert.True(PasswordHasher.Verifier(codeClair, codeHash));
        }

        [Fact]
        public void CodeHash_MauvaisCodeEchoue()
        {
            string codeClair = "123456";
            string codeHash  = PasswordHasher.Hacher(codeClair);
            Assert.False(PasswordHasher.Verifier("654321", codeHash));
        }
    }
}
