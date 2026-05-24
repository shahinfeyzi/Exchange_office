-- Create ExchangeOffice database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ExchangeOffice')
BEGIN
    CREATE DATABASE ExchangeOffice;
END
GO

USE ExchangeOffice;
GO

-- Create Users table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' and xtype='U')
BEGIN
    CREATE TABLE dbo.Users
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Create CurrencyBalances table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CurrencyBalances' and xtype='U')
BEGIN
    CREATE TABLE dbo.CurrencyBalances
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        CurrencyCode NVARCHAR(3) NOT NULL,
        Amount DECIMAL(18, 2) NOT NULL DEFAULT 0,
        CONSTRAINT UQ_UserCurrency UNIQUE (UserId, CurrencyCode),
        CONSTRAINT FK_CurrencyBalances_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE
    );
END
GO

-- Create Transactions table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Transactions' and xtype='U')
BEGIN
    CREATE TABLE dbo.Transactions
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Type INT NOT NULL, -- 1=TopUp, 2=Buy, 3=Sell
        SourceCurrency NVARCHAR(3) NULL,
        TargetCurrency NVARCHAR(3) NULL,
        SourceAmount DECIMAL(18, 2) NOT NULL DEFAULT 0,
        TargetAmount DECIMAL(18, 2) NOT NULL DEFAULT 0,
        ExchangeRate DECIMAL(10, 6) NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
        Description NVARCHAR(500) NULL,
        CONSTRAINT FK_Transactions_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE
    );
END
GO

-- Create ExchangeRateSnapshots table
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ExchangeRateSnapshots' and xtype='U')
BEGIN
    CREATE TABLE dbo.ExchangeRateSnapshots
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CurrencyCode NVARCHAR(3) NOT NULL,
        Rate DECIMAL(10, 6) NOT NULL,
        EffectiveDate DATE NOT NULL,
        CONSTRAINT UQ_CurrencyDate UNIQUE (CurrencyCode, EffectiveDate)
    );
END
GO

-- Create indexes for better performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Transactions_UserId' AND object_id = OBJECT_ID('Transactions'))
BEGIN
    CREATE INDEX IX_Transactions_UserId ON dbo.Transactions(UserId);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Transactions_CreatedAt' AND object_id = OBJECT_ID('Transactions'))
BEGIN
    CREATE INDEX IX_Transactions_CreatedAt ON dbo.Transactions(CreatedAt);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_CurrencyBalances_UserId' AND object_id = OBJECT_ID('CurrencyBalances'))
BEGIN
    CREATE INDEX IX_CurrencyBalances_UserId ON dbo.CurrencyBalances(UserId);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ExchangeRateSnapshots_CurrencyDate' AND object_id = OBJECT_ID('ExchangeRateSnapshots'))
BEGIN
    CREATE INDEX IX_ExchangeRateSnapshots_CurrencyDate ON dbo.ExchangeRateSnapshots(CurrencyCode, EffectiveDate);
END
GO

PRINT 'Database schema created successfully.';
