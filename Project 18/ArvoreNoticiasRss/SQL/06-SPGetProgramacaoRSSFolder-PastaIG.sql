USE [Video];
GO

ALTER PROCEDURE [dbo].[SPGetProgramacaoRSSFolder]
    @usuarioID INTEGER = 0
AS

BEGIN

    SET NOCOUNT ON;

    DECLARE @ADMINISTRADOR INTEGER = 1;

    SELECT
        CONVERT(varchar(10), Video.ID) AS ID,
        'F_1700' AS ParentID,
        Video.Nome AS Nome,
        Video.Duracao AS Duracao,
        NULL AS Param1,
        2 AS Tipo,
        'fas fa-rss-square' AS Icone
    FROM
        Video
    WHERE
        Video.Ativo = 1 AND
        Video.IsSistema = 1 AND
        (Video.ID = 19556
        OR Video.ID = 19557
        OR Video.ID = 19558)

    UNION ALL

    SELECT
        'F_UOL' AS ID,
        'F_1700' AS ParentID,
        'UOL' AS Nome,
        NULL AS Duracao,
        NULL AS Param1,
        2 AS Tipo,
        'fas fa-rss-square' AS Icone

    UNION ALL

    SELECT
        'F_CNN' AS ID,
        'F_1700' AS ParentID,
        'CNN' AS Nome,
        NULL AS Duracao,
        NULL AS Param1,
        2 AS Tipo,
        'fas fa-rss-square' AS Icone
    WHERE @usuarioID = @ADMINISTRADOR

    UNION ALL

    SELECT
        'F_Metro' AS ID,
        'F_1700' AS ParentID,
        'Metrópoles' AS Nome,
        NULL AS Duracao,
        NULL AS Param1,
        2 AS Tipo,
        'fas fa-rss-square' AS Icone
    WHERE @usuarioID = @ADMINISTRADOR

    UNION ALL

    SELECT
        'F_IG' AS ID,
        'F_1700' AS ParentID,
        'IG' AS Nome,
        NULL AS Duracao,
        NULL AS Param1,
        2 AS Tipo,
        'fas fa-rss-square' AS Icone
    WHERE @usuarioID = @ADMINISTRADOR

    UNION ALL

    SELECT DISTINCT
        CASE WHEN RSSUsuario.VideoID BETWEEN 2102 AND 2128 THEN '27_' ELSE '1_' END + CONVERT(varchar(10), RSSUsuario.VideoID) AS ID,
        CASE WHEN RSSUsuario.VideoID IN (585,586,587,588,589,590,591,592,593,603)
            THEN 'F_UOL'
            WHEN RSSUsuario.VideoID BETWEEN 2102 AND 2118
            THEN 'F_CNN'
            WHEN RSSUsuario.VideoID BETWEEN 2119 AND 2128
            THEN 'F_Metro'
            WHEN RSSUsuario.VideoID BETWEEN 2098 AND 2101
            THEN 'F_IG'
            ELSE 'F_1700'
            END AS ParentID,
        RSSUsuario.Nome AS Nome,
        15 AS Duracao,
        NULL AS Param1,
        CASE WHEN RSSUsuario.VideoID BETWEEN 2102 AND 2128 THEN 27 ELSE 2 END AS Tipo,
        'fas fa-rss-square' AS Icone
    FROM
        RSSUsuario
    WHERE
        RSSUsuario.UsuarioID = 1
        AND    RSSUsuario.Ativo = 1
        AND    TipoRSSUsuarioID = 1
        AND (RSSUsuario.VideoID NOT IN (594,595))
        AND (RSSUsuario.VideoID NOT IN (2098,2099,2100,2101) OR @usuarioID = @ADMINISTRADOR)
        AND (RSSUsuario.VideoID NOT BETWEEN 2102 AND 2128 OR @usuarioID = @ADMINISTRADOR)
    ORDER BY
        Nome

END
GO
