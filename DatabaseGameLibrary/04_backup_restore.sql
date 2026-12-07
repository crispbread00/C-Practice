USE master;
GO

-- Полная резервная копия.
BACKUP DATABASE GameLibrary
TO DISK = N'C:\Backups\GameLibrary.bak'
WITH FORMAT, INIT, NAME = N'GameLibrary full backup';
GO

-- Логические имена файлов копии.
RESTORE FILELISTONLY
FROM DISK = N'C:\Backups\GameLibrary.bak';
GO

-- Восстановление в новую базу (имена файлов подставьте из
-- результата FILELISTONLY и укажите свои пути).
RESTORE DATABASE GameLibrary_Restored
FROM DISK = N'C:\Backups\GameLibrary.bak'
WITH
    MOVE N'GameLibrary' TO N'C:\Backups\GameLibrary_Restored.mdf',
    MOVE N'GameLibrary_log' TO N'C:\Backups\GameLibrary_Restored.ldf';
GO