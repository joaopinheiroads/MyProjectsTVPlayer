USE [Video];
GO

SELECT OBJECT_DEFINITION(OBJECT_ID('dbo.SPGetProgramacaoRSSFolder')) AS TextoAtual;

SELECT Ativo, COUNT(*) AS Quantidade
FROM   RSSUsuario
WHERE  UsuarioID = 1 AND TipoRSSUsuarioID = 1 AND VideoID BETWEEN 2102 AND 2128
GROUP BY Ativo;

SELECT COUNT(*) AS Agendados FROM ProgramacaoVideos WHERE VideoID BETWEEN 2102 AND 2128;
GO
