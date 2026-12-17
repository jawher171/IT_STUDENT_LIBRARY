-- =============================================================================
-- IT Student Library - SPRINT4
-- Réservation de livres avec file d'attente (BF-32), annulation (BF-33),
-- gestion des utilisateurs et des rôles (BF-60), tableau de bord (BF-61).
-- =============================================================================
-- SPRINT4 : on part de la base du Sprint 3, on ne casse rien.
-- Le script est idempotent : on peut le relancer autant de fois qu'on veut.
--
-- Rappel des choix (décisions D1 à D5 du Sprint 4) :
--   * RESERVATION_LIVRE.statut : EnAttente, Attribuée, Terminée, Annulée.
--     "Active" = EnAttente ou Attribuée.
--   * positionFile : 1..n pour les EnAttente d'un livre, 0 pour les autres.
--   * Pas de colonne exemplaireId : le lien est un comptage
--     (exemplaires 'Réservé' d'un livre = réservations 'Attribuée' du livre).
--   * Nouveau statut d'exemplaire 'Réservé' (mis de côté pour un étudiant).
--   * Pas d'expiration automatique de la mise de côté (aucune colonne de date limite).
--   * BF-60 et BF-61 : aucune table (UTILISATEUR modifié, indicateurs calculés).
-- =============================================================================

USE ITStudentLibrary;
GO

-- Obligatoire pour l'index unique FILTRÉ (voir 03_Sprint3.sql).
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ------------------------------------------------------------
-- SPRINT4 (BF-32, BF-33) : réservations de livres et file d'attente
-- Historique conservé : une réservation n'est jamais supprimée, elle passe
-- à Terminée (prêt) ou Annulée.
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.RESERVATION_LIVRE', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RESERVATION_LIVRE
    (
        id              INT             IDENTITY(1,1)   NOT NULL,
        livreId         INT                             NOT NULL,
        utilisateurId   INT                             NOT NULL,
        dateDemande     DATETIME2                       NOT NULL
            CONSTRAINT DF_RESLIVRE_dateDemande DEFAULT SYSDATETIME(),
        statut          NVARCHAR(20)                    NOT NULL
            CONSTRAINT DF_RESLIVRE_statut DEFAULT N'EnAttente',
        positionFile    INT                             NOT NULL
            CONSTRAINT DF_RESLIVRE_position DEFAULT 0,

        CONSTRAINT PK_RESERVATION_LIVRE  PRIMARY KEY (id),
        CONSTRAINT FK_RESLIVRE_LIVRE     FOREIGN KEY (livreId)
            REFERENCES dbo.LIVRE(id),
        CONSTRAINT FK_RESLIVRE_UTIL      FOREIGN KEY (utilisateurId)
            REFERENCES dbo.UTILISATEUR(id),
        CONSTRAINT CK_RESLIVRE_statut    CHECK (statut IN (N'EnAttente', N'Attribuée', N'Terminée', N'Annulée')),
        CONSTRAINT CK_RESLIVRE_position  CHECK (positionFile >= 0)
    );
END
GO

-- File d'attente d'un livre, lue dans l'ordre de positionFile.
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'dbo.RESERVATION_LIVRE') AND name = N'IX_RESLIVRE_livre_position')
    CREATE NONCLUSTERED INDEX IX_RESLIVRE_livre_position
        ON dbo.RESERVATION_LIVRE (livreId, positionFile)
        INCLUDE (statut, utilisateurId);
GO

-- "Mes réservations" de l'étudiant connecté.
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'dbo.RESERVATION_LIVRE') AND name = N'IX_RESLIVRE_utilisateurId')
    CREATE NONCLUSTERED INDEX IX_RESLIVRE_utilisateurId
        ON dbo.RESERVATION_LIVRE (utilisateurId);
GO

-- SPRINT4 (BF-32) : pas de doublon ACTIF pour le même étudiant et le même
-- livre, même avec un double clic ou deux postes en même temps. C'est le
-- dernier filet de sécurité derrière le verrou posé par l'application.
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID(N'dbo.RESERVATION_LIVRE') AND name = N'UX_RESLIVRE_ACTIF')
    CREATE UNIQUE NONCLUSTERED INDEX UX_RESLIVRE_ACTIF
        ON dbo.RESERVATION_LIVRE (livreId, utilisateurId)
        WHERE statut IN (N'EnAttente', N'Attribuée');
GO

-- ------------------------------------------------------------
-- SPRINT4 (BF-32) : nouveau statut d'exemplaire 'Réservé'.
-- On retrouve le CHECK existant sur EXEMPLAIRE.statut par le catalogue
-- système (son nom peut varier d'une base à l'autre), on le supprime s'il
-- ne connaît pas encore 'Réservé', puis on recrée CK_EXEMPLAIRE_statut.
-- Relancé une 2e fois : le CHECK contient déjà 'Réservé', rien ne bouge.
-- ------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1
    FROM   sys.check_constraints cc
    JOIN   sys.columns c ON c.object_id = cc.parent_object_id
                        AND c.column_id = cc.parent_column_id
    WHERE  cc.parent_object_id = OBJECT_ID(N'dbo.EXEMPLAIRE')
      AND  c.name = N'statut'
      AND  cc.definition LIKE N'%Réservé%'
)
BEGIN
    DECLARE @nom SYSNAME, @sql NVARCHAR(400);

    -- Tous les CHECK portant sur la colonne statut (en principe un seul).
    DECLARE curseur CURSOR LOCAL FAST_FORWARD FOR
        SELECT cc.name
        FROM   sys.check_constraints cc
        JOIN   sys.columns c ON c.object_id = cc.parent_object_id
                            AND c.column_id = cc.parent_column_id
        WHERE  cc.parent_object_id = OBJECT_ID(N'dbo.EXEMPLAIRE')
          AND  c.name = N'statut';

    OPEN curseur;
    FETCH NEXT FROM curseur INTO @nom;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @sql = N'ALTER TABLE dbo.EXEMPLAIRE DROP CONSTRAINT ' + QUOTENAME(@nom) + N';';
        EXEC sys.sp_executesql @sql;
        FETCH NEXT FROM curseur INTO @nom;
    END
    CLOSE curseur;
    DEALLOCATE curseur;

    ALTER TABLE dbo.EXEMPLAIRE WITH CHECK
        ADD CONSTRAINT CK_EXEMPLAIRE_statut
        CHECK (statut IN (N'Disponible', N'Emprunté', N'Réservé'));
END
GO

-- =============================================================================
-- SPRINT4 - DONNÉES DE TEST (facultatif)
-- Décommenter pour créer un livre "File d'attente" avec UN seul exemplaire :
-- pratique pour tester la file (1er étudiant = Attribuée, suivants = EnAttente).
-- Les étudiants de test doivent déjà exister (créés par l'administrateur).
-- À NE PAS lancer en production.
-- =============================================================================
/*
IF NOT EXISTS (SELECT 1 FROM dbo.LIVRE WHERE titre = N'Livre de test - file d''attente')
BEGIN
    INSERT INTO dbo.LIVRE (titre, auteur, ISBN, categorie, resume, localisation)
    VALUES (N'Livre de test - file d''attente', N'Auteur Test', NULL, N'Test',
            N'Un seul exemplaire : sert à tester la file d''attente.', N'Rayon T');

    INSERT INTO dbo.EXEMPLAIRE (livreId, code, statut)
    VALUES (SCOPE_IDENTITY(), N'FILE-1', N'Disponible');
END
GO

-- Quelques prêts rendus pour alimenter "livres les plus empruntés" (BF-61).
-- Remplacer 1 par l'id d'un utilisateur existant.
-- INSERT INTO dbo.PRET (exemplaireId, utilisateurId, dateEmprunt, dateRetourPrevue, dateRetour)
-- SELECT TOP (5) e.id, 1, DATEADD(DAY, -20, CAST(SYSDATETIME() AS DATE)),
--        DATEADD(DAY, -6, CAST(SYSDATETIME() AS DATE)), DATEADD(DAY, -7, CAST(SYSDATETIME() AS DATE))
-- FROM dbo.EXEMPLAIRE e WHERE e.statut = N'Disponible';
*/

PRINT 'SPRINT4 : RESERVATION_LIVRE et statut Réservé prêts.';
GO
