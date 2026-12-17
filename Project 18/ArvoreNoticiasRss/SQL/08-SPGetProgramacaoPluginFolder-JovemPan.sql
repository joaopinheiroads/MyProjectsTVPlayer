USE [Video];
GO

DECLARE @def nvarchar(max) = OBJECT_DEFINITION(OBJECT_ID('dbo.SPGetProgramacaoPluginFolder'));
DECLARE @marca nvarchar(100) = N'''18_'' + CONVERT(VARCHAR(10), PluginsTVPlayer.ID) AS ID,';
DECLARE @alvo nvarchar(20) = N'''F_1678''';
DECLARE @novo nvarchar(200) = N'CASE WHEN PluginsTVPlayer.ID = 18 THEN ''F_1700'' ELSE ''F_1678'' END';

DECLARE @ocorrencias int = (LEN(@def) - LEN(REPLACE(@def, @marca, N''))) / LEN(@marca);
DECLARE @pos int = CHARINDEX(@marca, @def);
DECLARE @pos2 int = CHARINDEX(@alvo, @def, @pos);

IF @def IS NULL OR @ocorrencias <> 1 OR @pos2 = 0 OR @pos2 - @pos > 120 OR CHARINDEX(N'PluginsTVPlayer.ID = 18 THEN', @def) > 0
    THROW 50031, 'O texto da procedure nao e o esperado. Nada foi alterado.', 1;

SET @def = STUFF(@def, @pos2, LEN(@alvo), @novo);
SET @def = STUFF(@def, 1, CHARINDEX(N'PROCEDURE', @def) - 1, N'ALTER ');

EXEC sp_executesql @def;

SELECT CASE WHEN OBJECT_DEFINITION(OBJECT_ID('dbo.SPGetProgramacaoPluginFolder')) LIKE N'%THEN ''F_1700''%' THEN 'Jovem Pan movida' ELSE 'NAO aplicou' END AS Resultado;
GO
