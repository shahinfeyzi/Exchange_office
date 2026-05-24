using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using ExchangeOffice.Data.Configuration;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Data.Repositories
{
    public class ExchangeRateSnapshotRepository : IExchangeRateSnapshotRepository, IDisposable
    {
        private readonly IDbConnection _connection;
        
        public ExchangeRateSnapshotRepository()
        {
            _connection = new SqlConnectionFactory().CreateConnection();
        }
        
        public ExchangeRateSnapshotRepository(IDbConnection connection)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }
        
        public ExchangeRateSnapshot Create(ExchangeRateSnapshot snapshot)
        {
            if (snapshot == null)
                throw new ArgumentNullException(nameof(snapshot));
                
            var sql = @"
                INSERT INTO dbo.ExchangeRateSnapshots (CurrencyCode, Rate, EffectiveDate)
                OUTPUT INSERTED.Id, INSERTED.CurrencyCode, INSERTED.Rate, INSERTED.EffectiveDate
                VALUES (@CurrencyCode, @Rate, @EffectiveDate)";
                
            return _connection.QuerySingle<ExchangeRateSnapshot>(sql, snapshot);
        }
        
        public ExchangeRateSnapshot GetByCurrencyAndDate(string currencyCode, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
                throw new ArgumentException("Currency code cannot be null or empty", nameof(currencyCode));
                
            var sql = @"
                SELECT Id, CurrencyCode, Rate, EffectiveDate
                FROM dbo.ExchangeRateSnapshots 
                WHERE CurrencyCode = @CurrencyCode AND EffectiveDate = @Date";
                
            return _connection.QuerySingleOrDefault<ExchangeRateSnapshot>(sql, new { CurrencyCode = currencyCode, Date = date.Date });
        }
        
        public IEnumerable<ExchangeRateSnapshot> GetByCurrencyAndDateRange(string currencyCode, DateTime fromDate, DateTime toDate)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
                throw new ArgumentException("Currency code cannot be null or empty", nameof(currencyCode));
                
            var sql = @"
                SELECT Id, CurrencyCode, Rate, EffectiveDate
                FROM dbo.ExchangeRateSnapshots 
                WHERE CurrencyCode = @CurrencyCode AND EffectiveDate >= @FromDate AND EffectiveDate <= @ToDate
                ORDER BY EffectiveDate DESC";
                
            return _connection.Query<ExchangeRateSnapshot>(sql, new { 
                CurrencyCode = currencyCode, 
                FromDate = fromDate.Date, 
                ToDate = toDate.Date 
            });
        }
        
        public IEnumerable<ExchangeRateSnapshot> GetCurrentRates()
        {
            var sql = @"
                SELECT s.Id, s.CurrencyCode, s.Rate, s.EffectiveDate
                FROM dbo.ExchangeRateSnapshots s
                INNER JOIN (
                    SELECT CurrencyCode, MAX(EffectiveDate) as MaxDate
                    FROM dbo.ExchangeRateSnapshots
                    GROUP BY CurrencyCode
                ) latest ON s.CurrencyCode = latest.CurrencyCode AND s.EffectiveDate = latest.MaxDate
                ORDER BY s.CurrencyCode";
                
            return _connection.Query<ExchangeRateSnapshot>(sql);
        }
        
        public IEnumerable<ExchangeRateSnapshot> GetByDate(DateTime date)
        {
            var sql = @"
                SELECT Id, CurrencyCode, Rate, EffectiveDate
                FROM dbo.ExchangeRateSnapshots 
                WHERE EffectiveDate = @Date
                ORDER BY CurrencyCode";
                
            return _connection.Query<ExchangeRateSnapshot>(sql, new { Date = date.Date });
        }
        
        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}
