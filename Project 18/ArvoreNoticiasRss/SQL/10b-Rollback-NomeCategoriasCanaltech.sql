USE [Video];
GO

DECLARE @def nvarchar(max) = OBJECT_DEFINITION(OBJECT_ID('dbo.SPGetProgramacaoPluginFolder'));
DECLARE @atual nvarchar(300) = N'CASE WHEN CategoriaRSSCanais.Nome LIKE ''Canaltech%'' THEN CategoriaRSSCanais.Nome ELSE ''Canaltech '' + CategoriaRSSCanais.Nome END AS Nome,';

IF @def IS NULL OR CHARINDEX(@atual, @def) = 0
    THROW 50092, 'A troca de nome nao esta na procedure. Nada foi alterado.', 1;

SET @def = REPLACE(@def, @atual, N'CategoriaRSSCanais.Nome,');
SET @def = STUFF(@def, 1, CHARINDEX(N'PROCEDURE', @def) - 1, N'ALTER ');

EXEC sp_executesql @def;
SELECT 'Nome das categorias do Canaltech de volta' AS Resultado;
GO
