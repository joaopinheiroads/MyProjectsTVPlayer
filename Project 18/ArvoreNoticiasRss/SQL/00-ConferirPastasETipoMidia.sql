USE [Video];
GO

SELECT o.name AS NomeDaProcedure
FROM   sys.sql_modules m
JOIN   sys.objects o ON o.object_id = m.object_id
WHERE  m.definition LIKE '%F_1700%' OR m.definition LIKE '%F_1678%';

SELECT OBJECT_DEFINITION(OBJECT_ID('dbo.SPGetProgramacaoPluginFolder')) AS SPGetProgramacaoPluginFolder;

SELECT TipoMidiaID, COUNT(*) AS Quantidade
FROM   ProgramacaoVideos
WHERE  VideoID IN (585, 586, 587, 589, 2098, 2102, 2119)
GROUP BY TipoMidiaID;
GO
