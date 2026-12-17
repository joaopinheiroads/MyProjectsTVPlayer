USE [Video];
GO

BEGIN TRANSACTION;

UPDATE RepositorioFileSystem
SET    FolderName = 'Notícias/RSS'
WHERE  ID = 1700 AND (FolderName LIKE 'RSS Padr%' OR FolderName LIKE 'Not%cias%');

IF @@ROWCOUNT <> 1
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50021, 'A pasta 1700 nao foi encontrada. Nada foi alterado.', 1;
END;

COMMIT TRANSACTION;

SELECT ID, FolderName FROM RepositorioFileSystem WHERE ID = 1700;
GO
