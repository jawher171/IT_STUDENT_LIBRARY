-- =============================================================================
-- IT Student Library - SPRINT3
-- Catalogue des livres et exemplaires (BF-37), recherche (BF-30), fiche d'un
-- livre (BF-31), prêts et retours (BF-34).
-- BF-23 (modifier / annuler une réservation de place) n'a besoin d'aucun objet
-- nouveau : le statut 'Annulée' existe déjà dans RESERVATION_PLACE (Sprint 2).
-- =============================================================================
-- SPRINT3 : on part de la base du Sprint 2, on ne casse rien.
-- Le script est idempotent : on peut le relancer autant de fois qu'on veut,
-- chaque bloc vérifie d'abord si l'objet existe déjà.
--
-- Rappel des choix :
--   * Pas de table de disponibilité : le nombre d'exemplaires disponibles d'un
--     livre est calculé à partir de EXEMPLAIRE.statut.
--   * Pas de table de recherche : de simples index sur les colonnes cherchées.
--   * ISBN n'est PAS unique (deux éditions / deux fiches peuvent le partager).
--   * L'historique des prêts est conservé : un retour renseigne dateRetour,
--     la ligne de PRET n'est jamais supprimée.
-- =============================================================================

USE ITStudentLibrary;
GO

-- SPRINT3 : obligatoire pour créer l'index unique FILTRÉ sur PRET (et pour y
-- écrire). SSMS et ADO.NET l'activent par défaut, mais pas l'ancien sqlcmd :
-- on le fixe ici pour que le script marche quel que soit l'outil.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ------------------------------------------------------------
-- SPRINT3 (BF-37) : livres du catalogue
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.LIVRE', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.LIVRE
    (
        id              INT             IDENTITY(1,1)   NOT NULL,
        titre           NVARCHAR(300)                   NOT NULL,
        auteur          NVARCHAR(200)                   NOT NULL,
        ISBN            NVARCHAR(20)                    NULL,
        categorie       NVARCHAR(100)                   NOT NULL,
        resume          NVARCHAR(MAX)                   NULL,
        localisation    NVARCHAR(100)                   NOT NULL,

        CONSTRAINT PK_LIVRE PRIMARY KEY (id)
    );
END
GO

-- SPRINT3 (BF-30) : index non uniques sur les colonnes de recherche.
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'dbo.LIVRE') AND name = N'IX_LIVRE_titre')
    CREATE NONCLUSTERED INDEX IX_LIVRE_titre ON dbo.LIVRE (titre);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'dbo.LIVRE') AND name = N'IX_LIVRE_auteur')
    CREATE NONCLUSTERED INDEX IX_LIVRE_auteur ON dbo.LIVRE (auteur);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'dbo.LIVRE') AND name = N'IX_LIVRE_categorie')
    CREATE NONCLUSTERED INDEX IX_LIVRE_categorie ON dbo.LIVRE (categorie);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'dbo.LIVRE') AND name = N'IX_LIVRE_ISBN')
    CREATE NONCLUSTERED INDEX IX_LIVRE_ISBN ON dbo.LIVRE (ISBN);
GO

-- ------------------------------------------------------------
-- SPRINT3 (BF-37) : exemplaires physiques d'un livre
-- Le code identifie l'exemplaire au comptoir de prêt (BF-34) : il est unique.
-- Pas de ON DELETE CASCADE : on ne supprime jamais un livre par accident,
-- l'application supprime d'abord ses exemplaires après ses contrôles.
-- Sprint 4 pourra modifier CK_EXEMPLAIRE_statut s'il faut un autre statut.
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.EXEMPLAIRE', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.EXEMPLAIRE
    (
        id          INT             IDENTITY(1,1)   NOT NULL,
        livreId     INT                             NOT NULL,
        code        NVARCHAR(30)                    NOT NULL,
        statut      NVARCHAR(20)                    NOT NULL
            CONSTRAINT DF_EXEMPLAIRE_statut DEFAULT N'Disponible',

        CONSTRAINT PK_EXEMPLAIRE        PRIMARY KEY (id),
        CONSTRAINT FK_EXEMPLAIRE_LIVRE  FOREIGN KEY (livreId)
            REFERENCES dbo.LIVRE(id),
        CONSTRAINT UQ_EXEMPLAIRE_code   UNIQUE (code),
        CONSTRAINT CK_EXEMPLAIRE_statut CHECK (statut IN (N'Disponible', N'Emprunté'))
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'dbo.EXEMPLAIRE') AND name = N'IX_EXEMPLAIRE_livreId')
    CREATE NONCLUSTERED INDEX IX_EXEMPLAIRE_livreId
        ON dbo.EXEMPLAIRE (livreId) INCLUDE (statut);
GO

-- ------------------------------------------------------------
-- SPRINT3 (BF-34) : prêts (historique conservé)
-- Prêt actif = dateRetour IS NULL.
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.PRET', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PRET
    (
        id                  INT     IDENTITY(1,1)   NOT NULL,
        exemplaireId        INT                     NOT NULL,
        utilisateurId       INT                     NOT NULL,
        dateEmprunt         DATE                    NOT NULL,
        dateRetourPrevue    DATE                    NOT NULL,
        dateRetour          DATE                    NULL,

        CONSTRAINT PK_PRET              PRIMARY KEY (id),
        CONSTRAINT FK_PRET_EXEMPLAIRE   FOREIGN KEY (exemplaireId)
            REFERENCES dbo.EXEMPLAIRE(id),
        CONSTRAINT FK_PRET_UTILISATEUR  FOREIGN KEY (utilisateurId)
            REFERENCES dbo.UTILISATEUR(id),
        CONSTRAINT CK_PRET_dates        CHECK (dateRetourPrevue >= dateEmprunt)
    );
END
GO

-- SPRINT3 (BF-34) : un exemplaire ne peut JAMAIS avoir deux prêts actifs,
-- même si deux bibliothécaires valident au même instant. C'est le dernier
-- filet de sécurité derrière le verrou posé par l'application.
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'dbo.PRET') AND name = N'UX_PRET_EXEMPLAIRE_ACTIF')
    CREATE UNIQUE NONCLUSTERED INDEX UX_PRET_EXEMPLAIRE_ACTIF
        ON dbo.PRET (exemplaireId)
        WHERE dateRetour IS NULL;
GO

-- Sert aussi au contrôle "ce livre a-t-il un historique de prêts ?" (BF-37).
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'dbo.PRET') AND name = N'IX_PRET_exemplaireId')
    CREATE NONCLUSTERED INDEX IX_PRET_exemplaireId ON dbo.PRET (exemplaireId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'dbo.PRET') AND name = N'IX_PRET_utilisateurId')
    CREATE NONCLUSTERED INDEX IX_PRET_utilisateurId ON dbo.PRET (utilisateurId);
GO

-- =============================================================================
-- SPRINT3 - DONNÉES DE TEST (facultatif)
-- Décommenter ce bloc pour avoir 30 livres (de quoi tester la pagination)
-- avec 2 exemplaires chacun. À NE PAS lancer en production.
-- =============================================================================
/*
IF NOT EXISTS (SELECT 1 FROM dbo.LIVRE WHERE titre LIKE N'Livre de test %')
BEGIN
    DECLARE @i INT = 1;
    WHILE @i <= 30
    BEGIN
        INSERT INTO dbo.LIVRE (titre, auteur, ISBN, categorie, resume, localisation)
        VALUES (
            N'Livre de test ' + RIGHT(N'00' + CAST(@i AS NVARCHAR(3)), 2),
            CASE WHEN @i % 3 = 0 THEN N'Auteur Dupont' ELSE N'Auteur Martin' END,
            N'978000000' + RIGHT(N'0000' + CAST(@i AS NVARCHAR(4)), 4),
            CASE WHEN @i % 2 = 0 THEN N'Programmation' ELSE N'Réseaux' END,
            N'Résumé du livre de test numéro ' + CAST(@i AS NVARCHAR(3)) + N'.',
            N'Rayon ' + CAST(1 + @i % 5 AS NVARCHAR(2)));

        DECLARE @livreId INT = SCOPE_IDENTITY();
        INSERT INTO dbo.EXEMPLAIRE (livreId, code, statut) VALUES
            (@livreId, N'TEST-' + CAST(@i AS NVARCHAR(3)) + N'-A', N'Disponible'),
            (@livreId, N'TEST-' + CAST(@i AS NVARCHAR(3)) + N'-B', N'Disponible');

        SET @i += 1;
    END

    -- Cas particuliers pour la recherche : caractères spéciaux dans le titre.
    INSERT INTO dbo.LIVRE (titre, auteur, ISBN, categorie, resume, localisation)
    VALUES (N'100% C# : le_guide [complet] d''Ada', N'O''Brien', N'2070368228',
            N'Programmation', N'Titre volontairement piégeux.', N'Rayon 9');
END
GO
*/

PRINT 'SPRINT3 : LIVRE, EXEMPLAIRE et PRET prêts.';
GO
