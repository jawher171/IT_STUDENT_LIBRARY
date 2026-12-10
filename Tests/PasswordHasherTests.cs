using System;
using Xunit;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Tests
{
    /// <summary>
    /// Tests unitaires pour PasswordHasher (BF-03).
    /// Compatible xUnit 2.4.2 / .NET Framework 4.8.
    /// </summary>
    public class PasswordHasherTests
    {
        // ----------------------------------------------------------------
        //  Hacher
        // ----------------------------------------------------------------

        [Fact]
        public void Hacher_RetourneFormatTroisParties()
        {
            string hash = PasswordHasher.Hacher("MotDePasse#1");
            string[] parties = hash.Split(':');
            Assert.Equal(3, parties.Length);
        }

        [Fact]
        public void Hacher_PremierElementEstIterations()
        {
            string hash = PasswordHasher.Hacher("MotDePasse#1");
            string[] parties = hash.Split(':');
            Assert.True(int.TryParse(parties[0], out int iterations));
            Assert.True(iterations >= 100_000);
        }

        [Fact]
        public void Hacher_DeuxHashsDuMemeMdpSontDifferents()
        {
            // Sel aléatoire → deux hashes différents
            string hash1 = PasswordHasher.Hacher("MotDePasse#1");
            string hash2 = PasswordHasher.Hacher("MotDePasse#1");
            Assert.NotEqual(hash1, hash2);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Hacher_LanceSiMotDePasseVide(string mdp)
        {
            Assert.Throws<ArgumentNullException>(() => PasswordHasher.Hacher(mdp));
        }

        // ----------------------------------------------------------------
        //  Verifier
        // ----------------------------------------------------------------

        [Fact]
        public void Verifier_MotDePasseCorrectRetourneVrai()
        {
            const string mdp = "MotDePasse#1";
            string hash = PasswordHasher.Hacher(mdp);
            Assert.True(PasswordHasher.Verifier(mdp, hash));
        }

        [Fact]
        public void Verifier_MotDePasseIncorrectRetourneFaux()
        {
            string hash = PasswordHasher.Hacher("MotDePasse#1");
            Assert.False(PasswordHasher.Verifier("MotDePasseFaux#1", hash));
        }

        [Fact]
        public void Verifier_HashMalFormeRetourneFaux()
        {
            Assert.False(PasswordHasher.Verifier("mdp", "hashInvalide"));
        }

        [Theory]
        [InlineData(null, "hash")]
        [InlineData("mdp", null)]
        [InlineData("", "hash")]
        [InlineData("mdp", "")]
        public void Verifier_ArgumentsVidesRetourneFaux(string mdp, string hash)
        {
            Assert.False(PasswordHasher.Verifier(mdp, hash));
        }

        [Fact]
        public void Verifier_HashSeedAdminEstValide()
        {
            // Vérifie la cohérence du hash seedé dans 01_Sprint1.sql
            const string mdpAdmin  = "Admin#2024!";
            const string hashAdmin =
                "100000:ais8TV5vcIGSo7TF1uf4CQ==:n3vkUW64UmFljfpcEFbpg5rELwjNBEMVnUdZOeJKQic=";

            Assert.True(PasswordHasher.Verifier(mdpAdmin, hashAdmin));
        }
    }
}
