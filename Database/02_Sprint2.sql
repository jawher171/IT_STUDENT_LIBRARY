-- =============================================================================
-- IT Student Library - SPRINT2
-- Blocage du compte (BF-09), salles / places (BF-28) et réservations de places
-- (BF-20, BF-21, BF-22).
-- =============================================================================
-- SPRINT2 : on part de la base du Sprint 1, on ne casse rien.
-- Le script est idempotent : on peut le relancer autant de fois qu'on veut,
-- chaque bloc vérifie d'abord si l'objet existe déjà.
--
-- Rappel des choix :
--   * Pas de table SESSION_UTILISATEUR : dans une appli de bureau la session
--     vit en mémoire (classe SessionCourante), c'est suffisant pour BF-11.
--   * Pas de table de disponibilité : une place est libre ou occupée selon
--     les réservations actives qui chevauchent le créneau demandé (calcul).
-- =============================================================================

USE ITStudentLibrary;
GO

-- ------------------------------------------------------------
-- SPRINT2 (BF-09) : compteur d'échecs et fin de blocage
-- ------------------------------------------------------------
IF COL_LENGTH(N'dbo.UTILISATEUR', N'nombreEchecs') IS NULL
BEGIN
    ALTER TABLE dbo.UTILISATEUR
        ADD nombreEchecs INT NOT NULL
            CONSTRAINT DF_UTILISATEUR_nombreEchecs DEFAULT 0;
END
GO

IF COL_LENGTH(N'dbo.UTILISATEUR', N'dateFinBlocage') IS NULL
BEGIN
    -- Stockée en UTC (SYSUTCDATETIME), comme le reste des dates de l'appli.
    ALTER TABLE dbo.UTILISATEUR
        ADD dateFinBlocage DATETIME2 NULL;
END
GO

-- ------------------------------------------------------------
-- SPRINT2 (BF-28) : salles de révision
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.SALLE', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SALLE
    (
        id          INT             IDENTITY(1,1)   NOT NULL,
        nom         NVARCHAR(100)                   NOT NULL,
        etage       INT                             NOT NULL,
        capacite    INT                             NOT NULL,
        active      BIT                             NOT NULL
            CONSTRAINT DF_SALLE_active DEFAULT 1,

        CONSTRAINT PK_SALLE          PRIMARY KEY (id),
        CONSTRAINT CK_SALLE_capacite CHECK (capacite > 0)
    );
END
GO

-- ------------------------------------------------------------
-- SPRINT2 (BF-28) : places d'une salle
-- Un numéro de place ne peut apparaître qu'une fois dans la même salle.
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.PLACE', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PLACE
    (
        id          INT             IDENTITY(1,1)   NOT NULL,
        numero      NVARCHAR(20)                    NOT NULL,
        salleId     INT                             NOT NULL,
        active      BIT                             NOT NULL
            CONSTRAINT DF_PLACE_active DEFAULT 1,

        CONSTRAINT PK_PLACE              PRIMARY KEY (id),
        CONSTRAINT FK_PLACE_SALLE        FOREIGN KEY (salleId)
            REFERENCES dbo.SALLE(id),
        CONSTRAINT UQ_PLACE_salle_numero UNIQUE (salleId, numero)
    );
END
GO

-- ------------------------------------------------------------
-- SPRINT2 (BF-21 / BF-22) : réservations de places
-- Le chevauchement ne peut pas s'exprimer avec un UNIQUE : il est contrôlé
-- par l'application dans une transaction SERIALIZABLE (voir
-- ServiceReservationPlace). Ici on garde juste les garde-fous simples.
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.RESERVATION_PLACE', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RESERVATION_PLACE
    (
        id              INT             IDENTITY(1,1)   NOT NULL,
        utilisateurId   INT                             NOT NULL,
        placeId         INT                             NOT NULL,
        [date]          DATE                            NOT NULL,
        heureDebut      TIME                            NOT NULL,
        heureFin        TIME                            NOT NULL,
        statut          NVARCHAR(20)                    NOT NULL
            CONSTRAINT DF_RESPLACE_statut DEFAULT N'Active',

        CONSTRAINT PK_RESERVATION_PLACE  PRIMARY KEY (id),
        CONSTRAINT FK_RESPLACE_UTIL      FOREIGN KEY (utilisateurId)
            REFERENCES dbo.UTILISATEUR(id),
        CONSTRAINT FK_RESPLACE_PLACE     FOREIGN KEY (placeId)
            REFERENCES dbo.PLACE(id),
        CONSTRAINT CK_RESPLACE_heures    CHECK (heureFin > heureDebut),
        CONSTRAINT CK_RESPLACE_statut    CHECK (statut IN (N'Active', N'Annulée'))
    );
END
GO

-- Index utilisé par la recherche de chevauchement et par la consultation
-- des disponibilités (toujours filtrées par place et par date).
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.RESERVATION_PLACE')
      AND name = N'IX_RESPLACE_place_date'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_RESPLACE_place_date
        ON dbo.RESERVATION_PLACE (placeId, [date])
        INCLUDE (heureDebut, heureFin, statut);
END
GO

-- =============================================================================
-- SPRINT2 - DONNÉES DE TEST (facultatif)
-- Décommenter ce bloc pour avoir deux salles et quelques places à tester.
-- À NE PAS lancer en production.
-- =============================================================================
/*
IF NOT EXISTS (SELECT 1 FROM dbo.SALLE WHERE nom = N'Salle A - Test')
BEGIN
    INSERT INTO dbo.SALLE (nom, etage, capacite, active) VALUES (N'Salle A - Test', 0, 4, 1);
    INSERT INTO dbo.SALLE (nom, etage, capacite, active) VALUES (N'Salle B - Test', 1, 3, 1);

    DECLARE @a INT = (SELECT id FROM dbo.SALLE WHERE nom = N'Salle A - Test');
    DECLARE @b INT = (SELECT id FROM dbo.SALLE WHERE nom = N'Salle B - Test');

    INSERT INTO dbo.PLACE (numero, salleId, active) VALUES
        (N'A1', @a, 1), (N'A2', @a, 1), (N'A3', @a, 1), (N'A4', @a, 0),
        (N'B1', @b, 1), (N'B2', @b, 1), (N'B3', @b, 1);
END
GO
*/

PRINT 'SPRINT2 : colonnes de blocage, SALLE, PLACE et RESERVATION_PLACE prêtes.';
GO
