-- Clean fake exchange rates from database
-- This removes all existing exchange rate data

DELETE FROM dbo.ExchangeRateSnapshots;
GO

-- Verify the data is deleted
SELECT COUNT(*) AS TotalRates FROM dbo.ExchangeRateSnapshots;
GO

PRINT 'All fake exchange rates have been removed from the database.';
PRINT 'The application will now fetch all rates from NBP API.';
