USE [Video];
GO

DECLARE @def nvarchar(max) = OBJECT_DEFINITION(OBJECT_ID('dbo.SPGetProgramacaoPluginFolder'));
DECLARE @atual nvarchar(100) = N'PluginsTVPlayer.ID = 18 THEN ''F_1700''';
DECLARE @novo nvarchar(100) = N'PluginsTVPlayer.ID IN (14, 18) THEN ''F_1700''';

DECLARE @ocorrencias int = (LEN(@def) - LEN(REPLACE(@def, @atual, N''))) / LEN(@atual);

IF @def IS NULL OR @ocorrencias <> 1
    THROW 50081, 'O texto da procedure nao e o esperado (a Jovem Pan ja foi movida?). Nada foi alterado.', 1;

SET @def = REPLACE(@def, @atual, @novo);
SET @def = STUFF(@def, 1, CHARINDEX(N'PROCEDURE', @def) - 1, N'ALTER ');

EXEC sp_executesql @def;

SELECT CASE WHEN OBJECT_DEFINITION(OBJECT_ID('dbo.SPGetProgramacaoPluginFolder')) LIKE N'%ID IN (14, 18) THEN ''F_1700''%' THEN 'Canaltech movido' ELSE 'NAO aplicou' END AS Resultado;
GO
