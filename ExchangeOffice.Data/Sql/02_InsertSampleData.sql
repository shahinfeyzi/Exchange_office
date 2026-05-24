-- Insert sample users
IF NOT EXISTS (SELECT * FROM dbo.Users WHERE Username = 'john_doe')
BEGIN
    INSERT INTO dbo.Users (Username) VALUES ('john_doe');
END
GO

IF NOT EXISTS (SELECT * FROM dbo.Users WHERE Username = 'jane_smith')
BEGIN
    INSERT INTO dbo.Users (Username) VALUES ('jane_smith');
END
GO

-- Insert sample exchange rates (for demo purposes)
DECLARE @Today DATE = CAST(GETDATE() AS DATE);
DECLARE @Yesterday DATE = DATEADD(DAY, -1, @Today);
DECLARE @TwoDaysAgo DATE = DATEADD(DAY, -2, @Today);

-- EUR rates
IF NOT EXISTS (SELECT * FROM dbo.ExchangeRateSnapshots WHERE CurrencyCode = 'EUR' AND EffectiveDate = @Today)
BEGIN
    INSERT INTO dbo.ExchangeRateSnapshots (CurrencyCode, Rate, EffectiveDate) 
    VALUES ('EUR', 4.5234, @Today);
END

IF NOT EXISTS (SELECT * FROM dbo.ExchangeRateSnapshots WHERE CurrencyCode = 'EUR' AND EffectiveDate = @Yesterday)
BEGIN
    INSERT INTO dbo.ExchangeRateSnapshots (CurrencyCode, Rate, EffectiveDate) 
    VALUES ('EUR', 4.5123, @Yesterday);
END

-- USD rates
IF NOT EXISTS (SELECT * FROM dbo.ExchangeRateSnapshots WHERE CurrencyCode = 'USD' AND EffectiveDate = @Today)
BEGIN
    INSERT INTO dbo.ExchangeRateSnapshots (CurrencyCode, Rate, EffectiveDate) 
    VALUES ('USD', 4.1234, @Today);
END

IF NOT EXISTS (SELECT * FROM dbo.ExchangeRateSnapshots WHERE CurrencyCode = 'USD' AND EffectiveDate = @Yesterday)
BEGIN
    INSERT INTO dbo.ExchangeRateSnapshots (CurrencyCode, Rate, EffectiveDate) 
    VALUES ('USD', 4.1123, @Yesterday);
END

-- GBP rates
IF NOT EXISTS (SELECT * FROM dbo.ExchangeRateSnapshots WHERE CurrencyCode = 'GBP' AND EffectiveDate = @Today)
BEGIN
    INSERT INTO dbo.ExchangeRateSnapshots (CurrencyCode, Rate, EffectiveDate) 
    VALUES ('GBP', 5.2345, @Today);
END

IF NOT EXISTS (SELECT * FROM dbo.ExchangeRateSnapshots WHERE CurrencyCode = 'GBP' AND EffectiveDate = @Yesterday)
BEGIN
    INSERT INTO dbo.ExchangeRateSnapshots (CurrencyCode, Rate, EffectiveDate) 
    VALUES ('GBP', 5.2234, @Yesterday);
END

-- CHF rates
IF NOT EXISTS (SELECT * FROM dbo.ExchangeRateSnapshots WHERE CurrencyCode = 'CHF' AND EffectiveDate = @Today)
BEGIN
    INSERT INTO dbo.ExchangeRateSnapshots (CurrencyCode, Rate, EffectiveDate) 
    VALUES ('CHF', 4.6789, @Today);
END

IF NOT EXISTS (SELECT * FROM dbo.ExchangeRateSnapshots WHERE CurrencyCode = 'CHF' AND EffectiveDate = @Yesterday)
BEGIN
    INSERT INTO dbo.ExchangeRateSnapshots (CurrencyCode, Rate, EffectiveDate) 
    VALUES ('CHF', 4.6678, @Yesterday);
END

-- Initialize PLN balances for users
DECLARE @UserId1 INT = (SELECT Id FROM dbo.Users WHERE Username = 'john_doe');
DECLARE @UserId2 INT = (SELECT Id FROM dbo.Users WHERE Username = 'jane_smith');

IF @UserId1 IS NOT NULL AND NOT EXISTS (SELECT * FROM dbo.CurrencyBalances WHERE UserId = @UserId1 AND CurrencyCode = 'PLN')
BEGIN
    INSERT INTO dbo.CurrencyBalances (UserId, CurrencyCode, Amount) 
    VALUES (@UserId1, 'PLN', 10000.00);
END

IF @UserId2 IS NOT NULL AND NOT EXISTS (SELECT * FROM dbo.CurrencyBalances WHERE UserId = @UserId2 AND CurrencyCode = 'PLN')
BEGIN
    INSERT INTO dbo.CurrencyBalances (UserId, CurrencyCode, Amount) 
    VALUES (@UserId2, 'PLN', 5000.00);
END

-- Insert sample transactions
IF @UserId1 IS NOT NULL AND NOT EXISTS (SELECT * FROM dbo.Transactions WHERE UserId = @UserId1)
BEGIN
    INSERT INTO dbo.Transactions (UserId, Type, SourceCurrency, TargetCurrency, SourceAmount, TargetAmount, ExchangeRate, Description)
    VALUES 
        (@UserId1, 1, 'PLN', 'PLN', 10000.00, 10000.00, 1.0, 'Initial balance top-up'),
        (@UserId1, 2, 'PLN', 'EUR', 1000.00, 221.18, 4.5234, 'Bought EUR'),
        (@UserId1, 3, 'USD', 'PLN', 500.00, 2061.70, 4.1234, 'Sold USD');
END

PRINT 'Sample data inserted successfully.';
