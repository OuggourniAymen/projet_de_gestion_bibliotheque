/* =====================================================================
   Projet C# GI2 - Application de gestion de bibliothèque
   Script de création de la base + jeu de données de test
   À exécuter dans SQL Server Management Studio (SSMS) : bouton "Exécuter" (F5)
   ===================================================================== */

USE master;
GO

-- Si la base existe déjà, on la supprime pour repartir de zéro
IF DB_ID('BibliothequeGI2') IS NOT NULL
BEGIN
    ALTER DATABASE BibliothequeGI2 SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BibliothequeGI2;
END
GO

CREATE DATABASE BibliothequeGI2;
GO

USE BibliothequeGI2;
GO

/* ---------------------------------------------------------------------
   1. TABLES (modèle imposé par le cahier des charges)
   --------------------------------------------------------------------- */

CREATE TABLE Membres
(
    id_membre        INT IDENTITY(1,1) NOT NULL,
    nom              NVARCHAR(50)  NOT NULL,
    prenom           NVARCHAR(50)  NOT NULL,
    email            NVARCHAR(100) NOT NULL,
    date_inscription DATE          NOT NULL CONSTRAINT DF_Membres_Date DEFAULT (CAST(GETDATE() AS DATE)),
    CONSTRAINT PK_Membres PRIMARY KEY (id_membre),
    CONSTRAINT UQ_Membres_Email UNIQUE (email)
);

CREATE TABLE Auteurs
(
    id_auteur   INT IDENTITY(1,1) NOT NULL,
    nom         NVARCHAR(50) NOT NULL,
    prenom      NVARCHAR(50) NOT NULL,
    nationalite NVARCHAR(50) NULL,
    CONSTRAINT PK_Auteurs PRIMARY KEY (id_auteur)
);

CREATE TABLE Categories
(
    id_categorie INT IDENTITY(1,1) NOT NULL,
    libelle      NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (id_categorie),
    CONSTRAINT UQ_Categories_Libelle UNIQUE (libelle)
);

CREATE TABLE Livres
(
    id_livre          INT IDENTITY(1,1) NOT NULL,
    titre             NVARCHAR(150) NOT NULL,
    id_auteur         INT NOT NULL,
    id_categorie      INT NOT NULL,
    annee_publication INT NULL,
    prix              DECIMAL(10,2) NOT NULL,
    nb_exemplaires    INT NOT NULL,
    CONSTRAINT PK_Livres PRIMARY KEY (id_livre),
    CONSTRAINT FK_Livres_Auteurs    FOREIGN KEY (id_auteur)    REFERENCES Auteurs(id_auteur),
    CONSTRAINT FK_Livres_Categories FOREIGN KEY (id_categorie) REFERENCES Categories(id_categorie),
    CONSTRAINT CK_Livres_Prix       CHECK (prix >= 0),
    CONSTRAINT CK_Livres_Exemplaires CHECK (nb_exemplaires >= 0)
);

CREATE TABLE Emprunts
(
    id_emprunt            INT IDENTITY(1,1) NOT NULL,
    id_livre              INT  NOT NULL,
    id_membre             INT  NOT NULL,
    date_emprunt          DATE NOT NULL,
    date_retour_prevue    DATE NOT NULL,
    date_retour_effective DATE NULL,   -- reste NULL tant que le livre n'est pas rendu
    CONSTRAINT PK_Emprunts PRIMARY KEY (id_emprunt),
    CONSTRAINT FK_Emprunts_Livres  FOREIGN KEY (id_livre)  REFERENCES Livres(id_livre),
    CONSTRAINT FK_Emprunts_Membres FOREIGN KEY (id_membre) REFERENCES Membres(id_membre),
    CONSTRAINT CK_Emprunts_Dates   CHECK (date_retour_prevue >= date_emprunt),
    CONSTRAINT CK_Emprunts_Retour  CHECK (date_retour_effective IS NULL OR date_retour_effective >= date_emprunt)
);

/* HYPOTHÈSE : le cahier des charges ne prévoit pas de table pour la connexion (F1).
   On ajoute une 6e table, Utilisateurs, qui contient les comptes des bibliothécaires.
   Le mot de passe n'est jamais stocké en clair : on stocke son empreinte SHA-256
   (64 caractères hexadécimaux), calculée de la même façon dans le code C#. */
CREATE TABLE Utilisateurs
(
    id_utilisateur    INT IDENTITY(1,1) NOT NULL,
    login             NVARCHAR(50)  NOT NULL,
    mot_de_passe_hash VARCHAR(64)   NOT NULL,
    nom_complet       NVARCHAR(100) NULL,
    CONSTRAINT PK_Utilisateurs PRIMARY KEY (id_utilisateur),
    CONSTRAINT UQ_Utilisateurs_Login UNIQUE (login)
);
GO

/* ---------------------------------------------------------------------
   2. JEU DE DONNÉES DE TEST
   --------------------------------------------------------------------- */

-- Compte bibliothécaire : login = admin / mot de passe = admin123
INSERT INTO Utilisateurs (login, mot_de_passe_hash, nom_complet)
VALUES ('admin', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2), N'Bibliothécaire principal');

-- 6 catégories (au moins 5 demandées)
INSERT INTO Categories (libelle) VALUES
(N'Roman'), (N'Informatique'), (N'Sciences'), (N'Histoire'), (N'Philosophie'), (N'Poésie');

-- 10 auteurs
INSERT INTO Auteurs (nom, prenom, nationalite) VALUES
(N'Hugo',       N'Victor',     N'Française'),
(N'Camus',      N'Albert',     N'Française'),
(N'Chraïbi',    N'Driss',      N'Marocaine'),
(N'Ben Jelloun',N'Tahar',      N'Marocaine'),
(N'Mahfouz',    N'Naguib',     N'Égyptienne'),
(N'Knuth',      N'Donald',     N'Américaine'),
(N'Tanenbaum',  N'Andrew',     N'Américaine'),
(N'Hawking',    N'Stephen',    N'Britannique'),
(N'Ibn Khaldoun', N'Abd al-Rahman', N'Tunisienne'),
(N'Orwell',     N'George',     N'Britannique');

-- 30 livres (quelques-uns avec 0 exemplaire pour tester le filtre "disponibles")
INSERT INTO Livres (titre, id_auteur, id_categorie, annee_publication, prix, nb_exemplaires) VALUES
(N'Les Misérables',                       1, 1, 1862, 120.00, 4),
(N'Notre-Dame de Paris',                  1, 1, 1831,  95.00, 3),
(N'Les Contemplations',                   1, 6, 1856,  70.00, 2),
(N'L''Étranger',                          2, 1, 1942,  60.00, 5),
(N'La Peste',                             2, 1, 1947,  75.00, 3),
(N'Le Mythe de Sisyphe',                  2, 5, 1942,  65.00, 2),
(N'Le Passé simple',                      3, 1, 1954,  55.00, 3),
(N'La Civilisation, ma Mère !...',        3, 1, 1972,  58.00, 0),
(N'L''Enfant de sable',                   4, 1, 1985,  62.00, 2),
(N'La Nuit sacrée',                       4, 1, 1987,  64.00, 3),
(N'Le Racisme expliqué à ma fille',       4, 5, 1998,  40.00, 4),
(N'Impasse des deux palais',              5, 1, 1956,  80.00, 2),
(N'Le Palais du désir',                   5, 1, 1957,  80.00, 1),
(N'Le Jardin du passé',                   5, 1, 1957,  80.00, 0),
(N'The Art of Computer Programming Vol.1',6, 2, 1968, 650.00, 2),
(N'The Art of Computer Programming Vol.2',6, 2, 1969, 650.00, 1),
(N'Concrete Mathematics',                 6, 3, 1989, 420.00, 2),
(N'Réseaux',                              7, 2, 1981, 380.00, 5),
(N'Systèmes d''exploitation',             7, 2, 1987, 390.00, 4),
(N'Architecture de l''ordinateur',        7, 2, 1976, 350.00, 3),
(N'Systèmes distribués',                  7, 2, 2002, 400.00, 0),
(N'Une brève histoire du temps',          8, 3, 1988, 110.00, 4),
(N'L''Univers dans une coquille de noix', 8, 3, 2001, 130.00, 2),
(N'Y a-t-il un grand architecte ?',       8, 3, 2018, 150.00, 3),
(N'Al-Muqaddima',                         9, 4, 1377, 200.00, 2),
(N'Le Livre des exemples',                9, 4, 1377, 220.00, 1),
(N'Voyages et histoire du Maghreb',       9, 4, 1380, 180.00, 2),
(N'1984',                                10, 1, 1949,  70.00, 6),
(N'La Ferme des animaux',                10, 1, 1945,  50.00, 5),
(N'Hommage à la Catalogne',              10, 4, 1938,  85.00, 2);

-- 15 membres
INSERT INTO Membres (nom, prenom, email, date_inscription) VALUES
(N'El Amrani',  N'Yassine', N'yassine.elamrani@etu.univ.ma', '2025-09-15'),
(N'Bennani',    N'Salma',   N'salma.bennani@etu.univ.ma',    '2025-09-16'),
(N'Alaoui',     N'Omar',    N'omar.alaoui@etu.univ.ma',      '2025-09-20'),
(N'Tazi',       N'Imane',   N'imane.tazi@etu.univ.ma',       '2025-10-01'),
(N'Idrissi',    N'Hamza',   N'hamza.idrissi@etu.univ.ma',    '2025-10-03'),
(N'Berrada',    N'Kenza',   N'kenza.berrada@etu.univ.ma',    '2025-10-10'),
(N'Chakir',     N'Mehdi',   N'mehdi.chakir@etu.univ.ma',     '2025-10-12'),
(N'Fassi',      N'Nour',    N'nour.fassi@etu.univ.ma',       '2025-11-02'),
(N'Haddad',     N'Rayan',   N'rayan.haddad@etu.univ.ma',     '2025-11-05'),
(N'Lahlou',     N'Aya',     N'aya.lahlou@etu.univ.ma',       '2025-11-20'),
(N'Mansouri',   N'Adam',    N'adam.mansouri@etu.univ.ma',    '2026-01-08'),
(N'Naciri',     N'Lina',    N'lina.naciri@etu.univ.ma',      '2026-01-15'),
(N'Ouazzani',   N'Ilyas',   N'ilyas.ouazzani@etu.univ.ma',   '2026-02-02'),
(N'Rami',       N'Sara',    N'sara.rami@etu.univ.ma',        '2026-02-19'),
(N'Squalli',    N'Anas',    N'anas.squalli@etu.univ.ma',     '2026-03-04');

-- 40 emprunts, dates calculées par rapport à aujourd'hui pour qu'il y ait
-- toujours des emprunts en cours ET des emprunts en retard, quel que soit le jour d'exécution.
-- 28 rendus (dont certains rendus en retard), 7 en cours, 5 en retard.
DECLARE @aujourdhui DATE = CAST(GETDATE() AS DATE);

INSERT INTO Emprunts (id_livre, id_membre, date_emprunt, date_retour_prevue, date_retour_effective) VALUES
(1, 1, DATEADD(DAY, -112, @aujourdhui), DATEADD(DAY, -98, @aujourdhui), DATEADD(DAY, -94, @aujourdhui)),
(8, 5, DATEADD(DAY, -131, @aujourdhui), DATEADD(DAY, -117, @aujourdhui), DATEADD(DAY, -118, @aujourdhui)),
(15, 9, DATEADD(DAY, -42, @aujourdhui), DATEADD(DAY, -28, @aujourdhui), DATEADD(DAY, -38, @aujourdhui)),
(22, 13, DATEADD(DAY, -167, @aujourdhui), DATEADD(DAY, -153, @aujourdhui), DATEADD(DAY, -163, @aujourdhui)),
(29, 2, DATEADD(DAY, -123, @aujourdhui), DATEADD(DAY, -109, @aujourdhui), DATEADD(DAY, -111, @aujourdhui)),
(6, 6, DATEADD(DAY, -44, @aujourdhui), DATEADD(DAY, -30, @aujourdhui), DATEADD(DAY, -33, @aujourdhui)),
(13, 10, DATEADD(DAY, -84, @aujourdhui), DATEADD(DAY, -70, @aujourdhui), DATEADD(DAY, -68, @aujourdhui)),
(20, 14, DATEADD(DAY, -52, @aujourdhui), DATEADD(DAY, -38, @aujourdhui), DATEADD(DAY, -43, @aujourdhui)),
(27, 3, DATEADD(DAY, -137, @aujourdhui), DATEADD(DAY, -123, @aujourdhui), DATEADD(DAY, -133, @aujourdhui)),
(4, 7, DATEADD(DAY, -91, @aujourdhui), DATEADD(DAY, -77, @aujourdhui), DATEADD(DAY, -87, @aujourdhui)),
(11, 11, DATEADD(DAY, -171, @aujourdhui), DATEADD(DAY, -157, @aujourdhui), DATEADD(DAY, -162, @aujourdhui)),
(18, 15, DATEADD(DAY, -45, @aujourdhui), DATEADD(DAY, -31, @aujourdhui), DATEADD(DAY, -33, @aujourdhui)),
(25, 4, DATEADD(DAY, -61, @aujourdhui), DATEADD(DAY, -47, @aujourdhui), DATEADD(DAY, -42, @aujourdhui)),
(2, 8, DATEADD(DAY, -191, @aujourdhui), DATEADD(DAY, -177, @aujourdhui), DATEADD(DAY, -178, @aujourdhui)),
(9, 12, DATEADD(DAY, -179, @aujourdhui), DATEADD(DAY, -165, @aujourdhui), DATEADD(DAY, -176, @aujourdhui)),
(16, 1, DATEADD(DAY, -177, @aujourdhui), DATEADD(DAY, -163, @aujourdhui), DATEADD(DAY, -165, @aujourdhui)),
(23, 5, DATEADD(DAY, -131, @aujourdhui), DATEADD(DAY, -117, @aujourdhui), DATEADD(DAY, -128, @aujourdhui)),
(30, 9, DATEADD(DAY, -86, @aujourdhui), DATEADD(DAY, -72, @aujourdhui), DATEADD(DAY, -83, @aujourdhui)),
(7, 13, DATEADD(DAY, -172, @aujourdhui), DATEADD(DAY, -158, @aujourdhui), DATEADD(DAY, -154, @aujourdhui)),
(14, 2, DATEADD(DAY, -104, @aujourdhui), DATEADD(DAY, -90, @aujourdhui), DATEADD(DAY, -95, @aujourdhui)),
(21, 6, DATEADD(DAY, -66, @aujourdhui), DATEADD(DAY, -52, @aujourdhui), DATEADD(DAY, -55, @aujourdhui)),
(28, 10, DATEADD(DAY, -60, @aujourdhui), DATEADD(DAY, -46, @aujourdhui), DATEADD(DAY, -48, @aujourdhui)),
(5, 14, DATEADD(DAY, -108, @aujourdhui), DATEADD(DAY, -94, @aujourdhui), DATEADD(DAY, -97, @aujourdhui)),
(12, 3, DATEADD(DAY, -76, @aujourdhui), DATEADD(DAY, -62, @aujourdhui), DATEADD(DAY, -72, @aujourdhui)),
(19, 7, DATEADD(DAY, -178, @aujourdhui), DATEADD(DAY, -164, @aujourdhui), DATEADD(DAY, -153, @aujourdhui)),
(26, 11, DATEADD(DAY, -193, @aujourdhui), DATEADD(DAY, -179, @aujourdhui), DATEADD(DAY, -187, @aujourdhui)),
(3, 15, DATEADD(DAY, -125, @aujourdhui), DATEADD(DAY, -111, @aujourdhui), DATEADD(DAY, -121, @aujourdhui)),
(10, 4, DATEADD(DAY, -170, @aujourdhui), DATEADD(DAY, -156, @aujourdhui), DATEADD(DAY, -156, @aujourdhui)),
(4, 1, DATEADD(DAY, -2, @aujourdhui), DATEADD(DAY, 12, @aujourdhui), NULL),
(9, 2, DATEADD(DAY, -10, @aujourdhui), DATEADD(DAY, 4, @aujourdhui), NULL),
(14, 3, DATEADD(DAY, -1, @aujourdhui), DATEADD(DAY, 13, @aujourdhui), NULL),
(19, 4, DATEADD(DAY, -10, @aujourdhui), DATEADD(DAY, 4, @aujourdhui), NULL),
(24, 5, DATEADD(DAY, -4, @aujourdhui), DATEADD(DAY, 10, @aujourdhui), NULL),
(29, 6, DATEADD(DAY, -8, @aujourdhui), DATEADD(DAY, 6, @aujourdhui), NULL),
(4, 1, DATEADD(DAY, -11, @aujourdhui), DATEADD(DAY, 3, @aujourdhui), NULL),
(3, 8, DATEADD(DAY, -35, @aujourdhui), DATEADD(DAY, -21, @aujourdhui), NULL),
(9, 9, DATEADD(DAY, -31, @aujourdhui), DATEADD(DAY, -17, @aujourdhui), NULL),
(15, 10, DATEADD(DAY, -42, @aujourdhui), DATEADD(DAY, -28, @aujourdhui), NULL),
(21, 11, DATEADD(DAY, -28, @aujourdhui), DATEADD(DAY, -14, @aujourdhui), NULL),
(27, 12, DATEADD(DAY, -32, @aujourdhui), DATEADD(DAY, -18, @aujourdhui), NULL);
GO

/* ---------------------------------------------------------------------
   3. VÉRIFICATION
   --------------------------------------------------------------------- */
SELECT 'Categories' AS table_, COUNT(*) AS nb FROM Categories
UNION ALL SELECT 'Auteurs',  COUNT(*) FROM Auteurs
UNION ALL SELECT 'Livres',   COUNT(*) FROM Livres
UNION ALL SELECT 'Membres',  COUNT(*) FROM Membres
UNION ALL SELECT 'Emprunts', COUNT(*) FROM Emprunts
UNION ALL SELECT 'Emprunts en retard', COUNT(*) FROM Emprunts
          WHERE date_retour_effective IS NULL AND date_retour_prevue < CAST(GETDATE() AS DATE);
GO
