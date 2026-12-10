-- =============================================================================
-- IT Student Library - Sprint 1
-- Script d'initialisation : tables UTILISATEUR et CODE_VERIFICATION
-- =============================================================================
-- Compte admin par défaut pour le premier lancement :
--   Email        : dhouihrijawher898@gmail.com
--   Mot de passe : Admin#2024!
--   (Hash PBKDF2-SHA256 avec 100 000 itérations)
--
-- Une fois connecté, créer un compte admin dédié et désactiver ce compte de test.
-- =============================================================================

USE master;
GO

-- Création de la base de données si nécessaire
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'ITStudentLibrary')
BEGIN
    CREATE DATABASE ITStudentLibrary
        COLLATE French_CI_AI;
END
GO

USE ITStudentLibrary;
GO

-- ------------------------------------------------------------
-- Table des utilisateurs (étudiants, bibliothécaires, admins)
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.UTILISATEUR', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UTILISATEUR
    (
        id              INT             IDENTITY(1,1)   NOT NULL,
        nom             NVARCHAR(100)                   NOT NULL,
        email           NVARCHAR(256)                   NOT NULL,
        matricule       NVARCHAR(30)                    NOT NULL,
        motDePasseHash  NVARCHAR(256)                   NOT NULL,
        role            NVARCHAR(20)                    NOT NULL,
        actif           BIT                             NOT NULL,
        dateCreation    DATETIME2                       NOT NULL,

        CONSTRAINT PK_UTILISATEUR   PRIMARY KEY (id),
        CONSTRAINT UQ_UTIL_email    UNIQUE      (email),
        CONSTRAINT UQ_UTIL_matricule UNIQUE     (matricule),
        CONSTRAINT CK_UTIL_role     CHECK       (role IN (N'Etudiant', N'Bibliothecaire', N'Administrateur'))
    );
END
GO

-- ------------------------------------------------------------
-- Table des codes de vérification envoyés par e-mail (2FA)
-- ------------------------------------------------------------
IF OBJECT_ID(N'dbo.CODE_VERIFICATION', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CODE_VERIFICATION
    (
        id              INT             IDENTITY(1,1)   NOT NULL,
        utilisateurId   INT                             NOT NULL,
        codeHash        NVARCHAR(256)                   NOT NULL,
        dateExpiration  DATETIME2                       NOT NULL,
        essais          INT                             NOT NULL,
        utilise         BIT                             NOT NULL,

        CONSTRAINT PK_CODE_VERIF        PRIMARY KEY (id),
        CONSTRAINT FK_CODE_UTILISATEUR  FOREIGN KEY (utilisateurId)
            REFERENCES dbo.UTILISATEUR(id),
        CONSTRAINT CK_CODE_essais       CHECK (essais BETWEEN 0 AND 5)
    );
END
GO

-- Index pour optimiser la recherche du code actif par utilisateur
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.CODE_VERIFICATION')
      AND name = N'IX_CODE_VERIF_lookup'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_CODE_VERIF_lookup
        ON dbo.CODE_VERIFICATION (utilisateurId, utilise, dateExpiration);
END
GO

-- ------------------------------------------------------------
-- Insertion de l'administrateur initial pour les tests
-- ------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.UTILISATEUR WHERE email = N'admin@library.local')
BEGIN
    INSERT INTO dbo.UTILISATEUR
        (nom, email, matricule, motDePasseHash, role, actif, dateCreation)
    VALUES
    (
        N'Administrateur',
        N'admin@library.local',
        N'ADM-001',
        N'100000:ais8TV5vcIGSo7TF1uf4CQ==:n3vkUW64UmFljfpcEFbpg5rELwjNBEMVnUdZOeJKQic=',
        N'Administrateur',
        1,
        SYSUTCDATETIME()
    );
END
GO

PRINT 'Sprint 1 : tables et administrateur initial initialisés avec succès.';
GO
