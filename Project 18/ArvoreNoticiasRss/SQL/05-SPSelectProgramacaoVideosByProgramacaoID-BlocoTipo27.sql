USE [Video];
GO

DECLARE @def nvarchar(max) = OBJECT_DEFINITION(OBJECT_ID('dbo.SPSelectProgramacaoVideosByProgramacaoID'));
DECLARE @fim nvarchar(30) = N'ORDER BY Ordem';
DECLARE @bloco nvarchar(max) = N'UNION ALL SELECT ProgramacaoVideos.ID AS DataBaseID, ProgramacaoVideos.VideoID AS VideoId, RSSUsuario.Nome AS Nome, 27 AS Tipo, ProgramacaoVideos.Ordem AS Ordem, 15 AS Duracao, NULL AS DuracaoVideo, NULL AS DuracaoImagem, ProgramacaoVideos.Param1 AS Param1, ProgramacaoVideos.Configuracao AS Configuracao, ''fas fa-rss-square'' AS Icone, ProgramacaoVideos.DataInicio AS DataInicio, ProgramacaoVideos.DataFim AS DataFim, NULL AS Largura, NULL AS Altura, NULL AS Tamanho FROM ProgramacaoVideos INNER JOIN RSSUsuario ON RSSUsuario.VideoID = ProgramacaoVideos.VideoID AND RSSUsuario.UsuarioID = 1 AND RSSUsuario.TipoRSSUsuarioID = 1 AND RSSUsuario.Ativo = 1 WHERE ProgramacaoVideos.ProgramacaoID = @ProgramacaoID AND ProgramacaoVideos.Ativo = 1 AND ProgramacaoVideos.TipoMidiaID = 27 ';

DECLARE @ocorrencias int = (LEN(@def) - LEN(REPLACE(@def, @fim, N''))) / LEN(@fim);

IF @def IS NULL OR @ocorrencias <> 1 OR CHARINDEX(N'TipoMidiaID = 27', @def) > 0
    THROW 50041, 'O texto da procedure nao e o esperado ou o tipo 27 ja existe. Nada foi alterado.', 1;

SET @def = REPLACE(@def, @fim, @bloco + @fim);
SET @def = STUFF(@def, 1, CHARINDEX(N'PROCEDURE', @def) - 1, N'ALTER ');

EXEC sp_executesql @def;

SELECT CASE WHEN OBJECT_DEFINITION(OBJECT_ID('dbo.SPSelectProgramacaoVideosByProgramacaoID')) LIKE N'%TipoMidiaID = 27%' THEN 'Tipo 27 carregando' ELSE 'NAO aplicou' END AS Resultado;
GO
