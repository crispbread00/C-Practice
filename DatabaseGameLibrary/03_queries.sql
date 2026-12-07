USE GameLibrary;
GO

-- 1. Выборка с фильтрацией и сортировкой.

-- Игры дороже 1500, от дорогих к дешевым.
SELECT Title, Price, ReleasedAt
FROM Games
WHERE Price > 1500
ORDER BY Price DESC, Title ASC;

-- Многопользовательские игры, вышедшие после 2015 года.
SELECT Title, ReleasedAt
FROM Games
WHERE IsMultiplayer = 1
    AND ReleasedAt >= '2016-01-01T00:00:00'
ORDER BY ReleasedAt DESC;

-- Поиск игр по части названия.
SELECT Title, Price
FROM Games
WHERE Title LIKE N'%Souls%' OR Title LIKE N'%Craft%';

-- 2. Изменение и удаление данных.

-- Скидка 20% на игры, вышедшие до 2017 года (кроме бесплатных).
UPDATE Games
SET Price = ROUND(Price * 0.8, 2)
WHERE ReleasedAt < '2017-01-01T00:00:00'
    AND Price > 0;

-- Игроки без покупок помечаются как неактивные.
UPDATE Players
SET IsActive = 0
WHERE NOT EXISTS
(
    SELECT 1
    FROM Purchases
    WHERE Purchases.PlayerId = Players.PlayerId
);

-- Удаление покупки бесплатной игры.
DELETE FROM Purchases
WHERE PricePaid = 0;

-- Проверка результатов.
SELECT Title, Price FROM Games ORDER BY Title;
SELECT Nickname, IsActive FROM Players ORDER BY Nickname;

-- 3. Выборка с группировкой.

-- Количество игр и средняя цена по разработчикам.
SELECT
    d.Name AS Developer,
    COUNT(g.GameId) AS GamesCount,
    AVG(g.Price) AS AvgPrice
FROM Developers AS d
LEFT JOIN Games AS g
    ON g.DeveloperId = d.DeveloperId
GROUP BY d.Name
ORDER BY GamesCount DESC, d.Name;

-- Игроки, потратившие больше 3000.
SELECT
    pl.Nickname,
    COUNT(*) AS GamesBought,
    SUM(p.PricePaid) AS TotalSpent
FROM Purchases AS p
INNER JOIN Players AS pl
    ON pl.PlayerId = p.PlayerId
GROUP BY pl.Nickname
HAVING SUM(p.PricePaid) > 3000
ORDER BY TotalSpent DESC;

-- 4. Выборка из нескольких связанных таблиц.

-- Пересечение (INNER JOIN): кто что купил.
SELECT
    pl.Nickname,
    g.Title,
    d.Name AS Developer,
    p.PricePaid,
    p.PurchasedAt
FROM Purchases AS p
INNER JOIN Players AS pl
    ON pl.PlayerId = p.PlayerId
INNER JOIN Games AS g
    ON g.GameId = p.GameId
INNER JOIN Developers AS d
    ON d.DeveloperId = g.DeveloperId
ORDER BY pl.Nickname, p.PurchasedAt;

-- Левое соединение: все разработчики, даже без игр.
SELECT d.Name AS Developer, g.Title
FROM Developers AS d
LEFT JOIN Games AS g
    ON g.DeveloperId = d.DeveloperId
ORDER BY d.Name, g.Title;

-- Левое соединение с фильтром: разработчики без игр.
SELECT d.Name AS Developer
FROM Developers AS d
LEFT JOIN Games AS g
    ON g.DeveloperId = d.DeveloperId
WHERE g.GameId IS NULL;

-- Правое соединение: все жанры, даже без игр.
SELECT gn.Name AS Genre, gg.GameId
FROM GameGenres AS gg
RIGHT JOIN Genres AS gn
    ON gn.GenreId = gg.GenreId
ORDER BY gn.Name;

-- Связь N:N: игры и список их жанров.
SELECT
    g.Title,
    STRING_AGG(gn.Name, N', ') AS Genres
FROM Games AS g
INNER JOIN GameGenres AS gg
    ON gg.GameId = g.GameId
INNER JOIN Genres AS gn
    ON gn.GenreId = gg.GenreId
GROUP BY g.Title
ORDER BY g.Title;
GO