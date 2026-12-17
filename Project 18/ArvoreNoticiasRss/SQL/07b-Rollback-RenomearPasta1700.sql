USE [Video];
GO

UPDATE RepositorioFileSystem SET FolderName = 'RSS Padrão' WHERE ID = 1700;

SELECT ID, FolderName FROM RepositorioFileSystem WHERE ID = 1700;
GO
