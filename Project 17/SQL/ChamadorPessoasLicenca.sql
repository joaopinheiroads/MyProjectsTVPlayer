IF OBJECT_ID('dbo.ChamadorPessoasLicencaTerminal', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChamadorPessoasLicencaTerminal
    (
        TerminalID int NOT NULL,
        LicencasPermitidas int NOT NULL CONSTRAINT DF_ChamadorPessoasLicencaTerminal_LicencasPermitidas DEFAULT (0),
        CONSTRAINT PK_ChamadorPessoasLicencaTerminal PRIMARY KEY CLUSTERED (TerminalID),
        CONSTRAINT FK_ChamadorPessoasLicencaTerminal_Terminal FOREIGN KEY (TerminalID) REFERENCES dbo.Terminal (ID),
        CONSTRAINT CK_ChamadorPessoasLicencaTerminal_LicencasPermitidas CHECK (LicencasPermitidas >= 0)
    );
END
GO

IF OBJECT_ID('dbo.ChamadorPessoasLicenca', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChamadorPessoasLicenca
    (
        ID int IDENTITY(1,1) NOT NULL,
        TerminalID int NOT NULL,
        Chave varchar(20) NOT NULL,
        GeradaEm datetime NOT NULL CONSTRAINT DF_ChamadorPessoasLicenca_GeradaEm DEFAULT (GETDATE()),
        GeradaPorUsuarioID int NOT NULL,
        MaquinaId varchar(64) NULL,
        AtivadaEm datetime NULL,
        ValidaAte datetime NULL,
        Revogada bit NOT NULL CONSTRAINT DF_ChamadorPessoasLicenca_Revogada DEFAULT (0),
        CONSTRAINT PK_ChamadorPessoasLicenca PRIMARY KEY CLUSTERED (ID),
        CONSTRAINT FK_ChamadorPessoasLicenca_Terminal FOREIGN KEY (TerminalID) REFERENCES dbo.Terminal (ID),
        CONSTRAINT FK_ChamadorPessoasLicenca_Usuario FOREIGN KEY (GeradaPorUsuarioID) REFERENCES dbo.Usuario (ID)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_ChamadorPessoasLicenca_Chave' AND object_id = OBJECT_ID('dbo.ChamadorPessoasLicenca'))
    CREATE UNIQUE NONCLUSTERED INDEX UX_ChamadorPessoasLicenca_Chave ON dbo.ChamadorPessoasLicenca (Chave);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ChamadorPessoasLicenca_TerminalID' AND object_id = OBJECT_ID('dbo.ChamadorPessoasLicenca'))
    CREATE NONCLUSTERED INDEX IX_ChamadorPessoasLicenca_TerminalID ON dbo.ChamadorPessoasLicenca (TerminalID) INCLUDE (Revogada, MaquinaId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_ChamadorPessoasLicenca_Terminal_Maquina' AND object_id = OBJECT_ID('dbo.ChamadorPessoasLicenca'))
    CREATE UNIQUE NONCLUSTERED INDEX UX_ChamadorPessoasLicenca_Terminal_Maquina ON dbo.ChamadorPessoasLicenca (TerminalID, MaquinaId) WHERE MaquinaId IS NOT NULL AND Revogada = 0;
GO

SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME IN ('ChamadorPessoasLicencaTerminal', 'ChamadorPessoasLicenca')
ORDER BY TABLE_NAME, ORDINAL_POSITION;
GO
