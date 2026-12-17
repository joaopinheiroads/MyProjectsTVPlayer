USE [Video];
GO

DECLARE @def nvarchar(max) = OBJECT_DEFINITION(OBJECT_ID('dbo.SPGetProgramacaoPluginFolder'));
DECLARE @atual nvarchar(200) = N'CASE WHEN PluginsTVPlayer.ID = 18 THEN ''F_1700'' ELSE ''F_1678'' END';

IF @def IS NULL OR CHARINDEX(@atual, @def) = 0
    THROW 50032, 'A troca da Jovem Pan nao esta na procedure. Nada foi alterado.', 1;

SET @def = REPLACE(@def, @atual, N'''F_1678''');
SET @def = STUFF(@def, 1, CHARINDEX(N'PROCEDURE', @def) - 1, N'ALTER ');

EXEC sp_executesql @def;

SELECT CASE WHEN OBJECT_DEFINITION(OBJECT_ID('dbo.SPGetProgramacaoPluginFolder')) LIKE N'%THEN ''F_1700''%' THEN 'AINDA com a troca' ELSE 'Jovem Pan de volta em Plugins' END AS Resultado;
GO
