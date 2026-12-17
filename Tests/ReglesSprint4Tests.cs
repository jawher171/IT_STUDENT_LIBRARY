using System;
using Xunit;
using ITStudentLibrary.Models;
using ITStudentLibrary.Services;

namespace ITStudentLibrary.Tests
{
    /// <summary>
    /// SPRINT4 : tests unitaires des règles sans base de données
    /// (statuts de réservation et d'exemplaire, calculs du tableau de bord).
    /// </summary>
    public class ReglesSprint4Tests
    {
        // ----------------------------------------------------------------
        //  Réservation de livres (BF-32, BF-33)
        // ----------------------------------------------------------------

        [Theory]
        [InlineData(ReservationLivre.StatutEnAttente, true)]
        [InlineData(ReservationLivre.StatutAttribuee, true)]
        [InlineData(ReservationLivre.StatutTerminee,  false)]
        [InlineData(ReservationLivre.StatutAnnulee,   false)]
        public void ReservationLivre_EstActive(string statut, bool attendu)
        {
            Assert.Equal(attendu, new ReservationLivre { Statut = statut }.EstActive);
        }

        [Fact]
        public void ReservationLivre_Annuler_PositionRemiseAZero()
        {
            var r = new ReservationLivre { Statut = ReservationLivre.StatutEnAttente, PositionFile = 3 };
            r.Annuler();
            Assert.Equal(ReservationLivre.StatutAnnulee, r.Statut);
            Assert.Equal(0, r.PositionFile);
        }

        [Fact]
        public void ReservationLivre_LibelleEnAttente_DonneLaPosition()
        {
            var r = new ReservationLivre { Statut = ReservationLivre.StatutEnAttente, PositionFile = 2 };
            Assert.Equal("En attente, position 2 dans la file", r.LibelleEtat());
        }

        [Fact]
        public void Exemplaire_Reserve_NestPasDisponible()
        {
            var ex = new Exemplaire();
            ex.MarquerReserve();
            Assert.True(ex.EstReserve);
            Assert.False(ex.EstDisponible);
            Assert.False(ex.EstEmprunte);
        }

        [Fact]
        public void Livre_NbDisponibles_NeCompteQueDisponible()
        {
            var livre = new Livre();
            livre.Exemplaires.Add(new Exemplaire { Statut = Exemplaire.StatutDisponible });
            livre.Exemplaires.Add(new Exemplaire { Statut = Exemplaire.StatutReserve });
            livre.Exemplaires.Add(new Exemplaire { Statut = Exemplaire.StatutEmprunte });
            Assert.Equal(1, livre.NbExemplairesDisponibles());
            Assert.Equal(3, livre.NbExemplaires());
        }

        // ----------------------------------------------------------------
        //  Tableau de bord (BF-61)
        // ----------------------------------------------------------------

        [Theory]
        [InlineData(240,   2, 720, 16.7)]   // 240 / (2 × 720)
        [InlineData(1440,  2, 720, 100.0)]  // salle pleine
        [InlineData(99999, 1, 720, 100.0)]  // plafonné à 100 %
        [InlineData(0,     5, 720, 0.0)]
        [InlineData(120,   0, 720, 0.0)]    // aucune place active
        [InlineData(120,   2, 0,   0.0)]    // horaires incohérents
        public void CalculerTaux(int minutes, int places, int ouverture, double attendu)
        {
            Assert.Equal((decimal)attendu, ServiceTableauDeBord.CalculerTaux(minutes, places, ouverture));
        }

        [Fact]
        public void DebutPeriode()
        {
            var jour = new DateTime(2026, 12, 17, 15, 30, 0);
            Assert.Equal(new DateTime(2026, 11, 17), ServiceTableauDeBord.DebutPeriode(PeriodeEmprunts.Derniers30Jours, jour));
            Assert.Equal(new DateTime(2025, 12, 17), ServiceTableauDeBord.DebutPeriode(PeriodeEmprunts.Derniers12Mois, jour));
            Assert.Null(ServiceTableauDeBord.DebutPeriode(PeriodeEmprunts.Toujours, jour));
        }
    }
}
