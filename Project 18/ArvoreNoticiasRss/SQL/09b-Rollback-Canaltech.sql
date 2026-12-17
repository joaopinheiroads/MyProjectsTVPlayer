USE [Video];
GO

DECLARE @def nvarchar(max) = OBJECT_DEFINITION(OBJECT_ID('dbo.SPGetProgramacaoPluginFolder'));
DECLARE @atual nvarchar(100) = N'PluginsTVPlayer.ID IN (14, 18) THEN ''F_1700''';
DECLARE @antes nvarchar(100) = N'PluginsTVPlayer.ID = 18 THEN ''F_1700''';

IF @def IS NULL OR CHARINDEX(@atual, @def) = 0
    THROW 50082, 'A troca do Canaltech nao esta na procedure. Nada foi alterado.', 1;

SET @def = REPLACE(@def, @atual, @antes);
SET @def = STUFF(@def, 1, CHARINDEX(N'PROCEDURE', @def) - 1, N'ALTER ');

EXEC sp_executesql @def;
SELECT 'Canaltech de volta em Plugins' AS Resultado;
GO
