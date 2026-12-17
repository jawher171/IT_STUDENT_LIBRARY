using System;
using Xunit;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Tests
{
    /// <summary>
    /// SPRINT3 : tests unitaires des règles sans base de données
    /// (ISBN, motif LIKE, disponibilité, règle "avant le début du créneau").
    /// </summary>
    public class ReglesSprint3Tests
    {
        // ----------------------------------------------------------------
        //  ISBN (BF-37, BF-30)
        // ----------------------------------------------------------------

        [Theory]
        [InlineData("978-2-07-036822-8", "9782070368228")]
        [InlineData(" 2 07 036822 8 ",   "2070368228")]
        [InlineData("2-07-036822-x",     "207036822X")]
        public void NormaliserIsbn_RetireTiretsEtEspaces(string saisie, string attendu)
        {
            Assert.Equal(attendu, ReglesLivre.NormaliserIsbn(saisie));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("   ")]
        [InlineData("- -")]
        public void NormaliserIsbn_Vide_RetourneNull(string saisie)
        {
            Assert.Null(ReglesLivre.NormaliserIsbn(saisie));
        }

        [Theory]
        [InlineData("9782070368228")]
        [InlineData("2070368228")]
        [InlineData("207036822X")]
        [InlineData(null)]               // facultatif
        public void ValiderIsbn_Correct(string isbn)
        {
            Assert.Null(ReglesLivre.ValiderIsbn(isbn));
        }

        [Theory]
        [InlineData("12345")]            // ni 10 ni 13
        [InlineData("97820703682289")]   // 14
        [InlineData("20703682X8")]       // X pas en dernière position
        [InlineData("978207036822X")]    // X interdit dans un ISBN-13
        public void ValiderIsbn_Incorrect(string isbn)
        {
            Assert.NotNull(ReglesLivre.ValiderIsbn(isbn));
        }

        // ----------------------------------------------------------------
        //  Motif LIKE (BF-30)
        // ----------------------------------------------------------------

        [Theory]
        [InlineData("java",   "%java%")]
        [InlineData("100%",   "%100\\%%")]
        [InlineData("le_c",   "%le\\_c%")]
        [InlineData("[x]",    "%\\[x]%")]
        [InlineData("a\\b",   "%a\\\\b%")]
        [InlineData("d'Ada",  "%d'Ada%")]   // l'apostrophe ne pose pas de souci : SqlParameter
        public void MotifContient_EchappeLesJokers(string saisie, string attendu)
        {
            Assert.Equal(attendu, ReglesLivre.MotifContient(saisie));
        }

        // ----------------------------------------------------------------
        //  Disponibilité (BF-31)
        // ----------------------------------------------------------------

        [Fact]
        public void NbExemplairesDisponibles_CompteLesDisponibles()
        {
            var livre = new Livre();
            livre.Exemplaires.Add(new Exemplaire { Statut = Exemplaire.StatutDisponible });
            livre.Exemplaires.Add(new Exemplaire { Statut = Exemplaire.StatutEmprunte });
            livre.Exemplaires.Add(new Exemplaire { Statut = Exemplaire.StatutDisponible });

            Assert.Equal(2, livre.NbExemplairesDisponibles());
            Assert.Equal(3, livre.NbExemplaires());
        }

        // ----------------------------------------------------------------
        //  BF-23 : modifiable seulement avant le début du créneau
        // ----------------------------------------------------------------

        private static readonly DateTime Maintenant = new DateTime(2026, 12, 17, 10, 0, 0);

        [Fact]
        public void VerifierAvantDebut_CreneauFutur_Autorise()
        {
            Assert.Null(ReglesReservation.VerifierAvantDebut(Maintenant.Date, new TimeSpan(10, 1, 0), Maintenant));
        }

        [Theory]
        [InlineData(10, 0)]   // commence pile maintenant
        [InlineData(9, 0)]    // déjà commencé
        public void VerifierAvantDebut_CreneauCommence_Refuse(int h, int m)
        {
            Assert.NotNull(ReglesReservation.VerifierAvantDebut(Maintenant.Date, new TimeSpan(h, m, 0), Maintenant));
        }

        [Fact]
        public void EstModifiable_ReservationAnnulee_Faux()
        {
            var r = new ReservationPlace
            {
                Statut = ReservationPlace.StatutAnnulee,
                Date = Maintenant.Date.AddDays(1), HeureDebut = new TimeSpan(10, 0, 0), HeureFin = new TimeSpan(11, 0, 0)
            };
            Assert.False(r.EstModifiable(Maintenant));
        }

        [Fact]
        public void Pret_EnRetard_SeulementSiActifEtDateDepassee()
        {
            var pret = new Pret { DateRetourPrevue = Maintenant.Date.AddDays(-1) };
            Assert.True(pret.EstEnRetard(Maintenant));

            pret.EnregistrerRetour(Maintenant);
            Assert.False(pret.EstEnRetard(Maintenant));
        }
    }
}
