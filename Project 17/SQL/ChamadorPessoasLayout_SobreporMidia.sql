IF COL_LENGTH('dbo.ChamadorPessoasLayout', 'SobreporMidia') IS NULL
    ALTER TABLE dbo.ChamadorPessoasLayout ADD SobreporMidia bit NOT NULL
        CONSTRAINT DF_ChamadorPessoasLayout_SobreporMidia DEFAULT (0);
GO

SELECT ID, Nome, SobreporMidia FROM dbo.ChamadorPessoasLayout ORDER BY ID;
GO
