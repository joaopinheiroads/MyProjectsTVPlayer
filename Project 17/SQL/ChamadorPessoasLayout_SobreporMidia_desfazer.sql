IF OBJECT_ID('dbo.DF_ChamadorPessoasLayout_SobreporMidia', 'D') IS NOT NULL
    ALTER TABLE dbo.ChamadorPessoasLayout DROP CONSTRAINT DF_ChamadorPessoasLayout_SobreporMidia;
GO

IF COL_LENGTH('dbo.ChamadorPessoasLayout', 'SobreporMidia') IS NOT NULL
    ALTER TABLE dbo.ChamadorPessoasLayout DROP COLUMN SobreporMidia;
GO
