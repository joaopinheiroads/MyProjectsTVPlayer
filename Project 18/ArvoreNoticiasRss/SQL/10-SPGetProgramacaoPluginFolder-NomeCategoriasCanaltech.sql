USE [Video];
GO

DECLARE @def nvarchar(max) = OBJECT_DEFINITION(OBJECT_ID('dbo.SPGetProgramacaoPluginFolder'));
DECLARE @marca nvarchar(100) = N'''18_14_'' + CONVERT(VARCHAR(10), CategoriaRSSCanais.ID) AS ID,';
DECLARE @alvo nvarchar(40) = N'CategoriaRSSCanais.Nome,';
DECLARE @novo nvarchar(300) = N'CASE WHEN CategoriaRSSCanais.Nome LIKE ''Canaltech%'' THEN CategoriaRSSCanais.Nome ELSE ''Canaltech '' + CategoriaRSSCanais.Nome END AS Nome,';

DECLARE @ocorrencias int = (LEN(@def) - LEN(REPLACE(@def, @marca, N''))) / LEN(@marca);
DECLARE @pos int = CHARINDEX(@marca, @def);
DECLARE @pos2 int = CHARINDEX(@alvo, @def, @pos);

IF @def IS NULL OR @ocorrencias <> 1 OR @pos2 = 0 OR @pos2 - @pos > 150 OR CHARINDEX(N'ELSE ''Canaltech '' +', @def) > 0
    THROW 50091, 'O texto da procedure nao e o esperado. Nada foi alterado.', 1;

SET @def = STUFF(@def, @pos2, LEN(@alvo), @novo);
SET @def = STUFF(@def, 1, CHARINDEX(N'PROCEDURE', @def) - 1, N'ALTER ');

EXEC sp_executesql @def;

SELECT CASE WHEN OBJECT_DEFINITION(OBJECT_ID('dbo.SPGetProgramacaoPluginFolder')) LIKE N'%ELSE ''Canaltech '' +%' THEN 'Categorias com Canaltech na frente' ELSE 'NAO aplicou' END AS Resultado;
GO
