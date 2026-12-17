USE [Video];
GO

DECLARE @def nvarchar(max) = OBJECT_DEFINITION(OBJECT_ID('dbo.SPSelectProgramacaoVideosByProgramacaoID'));
DECLARE @bloco nvarchar(max) = N'UNION ALL SELECT ProgramacaoVideos.ID AS DataBaseID, ProgramacaoVideos.VideoID AS VideoId, RSSUsuario.Nome AS Nome, 27 AS Tipo, ProgramacaoVideos.Ordem AS Ordem, 15 AS Duracao, NULL AS DuracaoVideo, NULL AS DuracaoImagem, ProgramacaoVideos.Param1 AS Param1, ProgramacaoVideos.Configuracao AS Configuracao, ''fas fa-rss-square'' AS Icone, ProgramacaoVideos.DataInicio AS DataInicio, ProgramacaoVideos.DataFim AS DataFim, NULL AS Largura, NULL AS Altura, NULL AS Tamanho FROM ProgramacaoVideos INNER JOIN RSSUsuario ON RSSUsuario.VideoID = ProgramacaoVideos.VideoID AND RSSUsuario.UsuarioID = 1 AND RSSUsuario.TipoRSSUsuarioID = 1 AND RSSUsuario.Ativo = 1 WHERE ProgramacaoVideos.ProgramacaoID = @ProgramacaoID AND ProgramacaoVideos.Ativo = 1 AND ProgramacaoVideos.TipoMidiaID = 27 ';

IF @def IS NULL OR CHARINDEX(@bloco, @def) = 0
    THROW 50042, 'O bloco do tipo 27 nao esta na procedure. Nada foi alterado.', 1;

SET @def = REPLACE(@def, @bloco, N'');
SET @def = STUFF(@def, 1, CHARINDEX(N'PROCEDURE', @def) - 1, N'ALTER ');

EXEC sp_executesql @def;

SELECT CASE WHEN OBJECT_DEFINITION(OBJECT_ID('dbo.SPSelectProgramacaoVideosByProgramacaoID')) LIKE N'%TipoMidiaID = 27%' THEN 'AINDA com o tipo 27' ELSE 'Tipo 27 removido' END AS Resultado;
GO
