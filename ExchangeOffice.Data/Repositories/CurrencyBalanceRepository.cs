using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using ExchangeOffice.Data.Configuration;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Data.Repositories
{
    public class CurrencyBalanceRepository : ICurrencyBalanceRepository, IDisposable
    {
        private readonly IDbConnection _connection;
        
        public CurrencyBalanceRepository()
        {
            _connection = new SqlConnectionFactory().CreateConnection();
        }
        
        public CurrencyBalanceRepository(IDbConnection connection)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }
        
        public CurrencyBalance Create(CurrencyBalance balance)
        {
            if (balance == null)
                throw new ArgumentNullException(nameof(balance));
                
            var sql = @"
                INSERT INTO dbo.CurrencyBalances (UserId, CurrencyCode, Amount)
                OUTPUT INSERTED.Id, INSERTED.UserId, INSERTED.CurrencyCode, INSERTED.Amount
                VALUES (@UserId, @CurrencyCode, @Amount)";
                
            return _connection.QuerySingle<CurrencyBalance>(sql, balance);
        }
        
        public CurrencyBalance GetByUserAndCurrency(int userId, string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
                throw new ArgumentException("Currency code cannot be null or empty", nameof(currencyCode));
                
            var sql = @"
                SELECT Id, UserId, CurrencyCode, Amount 
                FROM dbo.CurrencyBalances 
                WHERE UserId = @UserId AND CurrencyCode = @CurrencyCode";
                
            return _connection.QuerySingleOrDefault<CurrencyBalance>(sql, new { UserId = userId, CurrencyCode = currencyCode });
        }
        
        public IEnumerable<CurrencyBalance> GetByUserId(int userId)
        {
            var sql = @"
                SELECT Id, UserId, CurrencyCode, Amount 
                FROM dbo.CurrencyBalances 
                WHERE UserId = @UserId
                ORDER BY CurrencyCode";
                
            return _connection.Query<CurrencyBalance>(sql, new { UserId = userId });
        }
        
        public CurrencyBalance Update(CurrencyBalance balance)
        {
            if (balance == null)
                throw new ArgumentNullException(nameof(balance));
                
            var sql = @"
                UPDATE dbo.CurrencyBalances 
                SET Amount = @Amount
                OUTPUT INSERTED.Id, INSERTED.UserId, INSERTED.CurrencyCode, INSERTED.Amount
                WHERE Id = @Id";
                
            return _connection.QuerySingleOrDefault<CurrencyBalance>(sql, balance);
        }
        
        public bool Delete(int id)
        {
            var sql = "DELETE FROM dbo.CurrencyBalances WHERE Id = @Id";
            var affectedRows = _connection.Execute(sql, new { Id = id });
            return affectedRows > 0;
        }
        
        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}
