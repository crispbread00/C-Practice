IF DB_ID(N'GameLibrary') IS NULL
BEGIN
    CREATE DATABASE GameLibrary;
END;
GO

USE GameLibrary;
GO

CREATE TABLE Developers
(
    DeveloperId INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Developers PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Country NVARCHAR(50) NOT NULL,
    FoundedAt DATE NOT NULL
);

CREATE TABLE Genres
(
    GenreId INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Genres PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);

CREATE TABLE Games
(
    GameId UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT PK_Games PRIMARY KEY
        CONSTRAINT DF_Games_GameId DEFAULT NEWID(),
    Title NVARCHAR(150) NOT NULL,
    DeveloperId INT NOT NULL
        CONSTRAINT FK_Games_Developers
        REFERENCES Developers (DeveloperId),
    Price DECIMAL(10, 2) NOT NULL
        CONSTRAINT CK_Games_Price CHECK (Price >= 0),
    ReleasedAt DATETIME2(0) NOT NULL,
    IsMultiplayer BIT NOT NULL
        CONSTRAINT DF_Games_IsMultiplayer DEFAULT 0
);

-- Связь N:N между играми и жанрами.
CREATE TABLE GameGenres
(
    GameId UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT FK_GameGenres_Games
        REFERENCES Games (GameId),
    GenreId INT NOT NULL
        CONSTRAINT FK_GameGenres_Genres
        REFERENCES Genres (GenreId),
    CONSTRAINT PK_GameGenres PRIMARY KEY (GameId, GenreId)
);

CREATE TABLE Players
(
    PlayerId INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Players PRIMARY KEY,
    Nickname NVARCHAR(50) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    RegisteredAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Players_RegisteredAt DEFAULT SYSDATETIME(),
    IsActive BIT NOT NULL
        CONSTRAINT DF_Players_IsActive DEFAULT 1
);

-- Связь N:N между игроками и играми (с атрибутами покупки).
CREATE TABLE Purchases
(
    PurchaseId INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_Purchases PRIMARY KEY,
    PlayerId INT NOT NULL
        CONSTRAINT FK_Purchases_Players
        REFERENCES Players (PlayerId),
    GameId UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT FK_Purchases_Games
        REFERENCES Games (GameId),
    PurchasedAt DATETIME2(0) NOT NULL
        CONSTRAINT DF_Purchases_PurchasedAt DEFAULT SYSDATETIME(),
    PricePaid DECIMAL(10, 2) NOT NULL
        CONSTRAINT CK_Purchases_PricePaid CHECK (PricePaid >= 0),
    -- Одну игру нельзя купить дважды.
    CONSTRAINT UQ_Purchases_PlayerGame UNIQUE (PlayerId, GameId)
);
GO

-- Уникальный индекс: два игрока не могут иметь одну почту.
CREATE UNIQUE INDEX UX_Players_Email
    ON Players (Email);
GO