using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using ExchangeOffice.Data.Configuration;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Data.Repositories
{
    public class TransactionRepository : ITransactionRepository, IDisposable
    {
        private readonly IDbConnection _connection;
        
        public TransactionRepository()
        {
            _connection = new SqlConnectionFactory().CreateConnection();
        }
        
        public TransactionRepository(IDbConnection connection)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }
        
        public Transaction Create(Transaction transaction)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));
                
            var sql = @"
                INSERT INTO dbo.Transactions (UserId, Type, SourceCurrency, TargetCurrency, SourceAmount, TargetAmount, ExchangeRate, CreatedAt, Description)
                OUTPUT INSERTED.Id, INSERTED.UserId, INSERTED.Type, INSERTED.SourceCurrency, INSERTED.TargetCurrency, 
                       INSERTED.SourceAmount, INSERTED.TargetAmount, INSERTED.ExchangeRate, INSERTED.CreatedAt, INSERTED.Description
                VALUES (@UserId, @Type, @SourceCurrency, @TargetCurrency, @SourceAmount, @TargetAmount, @ExchangeRate, @CreatedAt, @Description)";
                
            return _connection.QuerySingle<Transaction>(sql, transaction);
        }
        
        public Transaction GetById(int id)
        {
            var sql = @"
                SELECT Id, UserId, Type, SourceCurrency, TargetCurrency, SourceAmount, TargetAmount, ExchangeRate, CreatedAt, Description
                FROM dbo.Transactions 
                WHERE Id = @Id";
                
            return _connection.QuerySingleOrDefault<Transaction>(sql, new { Id = id });
        }
        
        public IEnumerable<Transaction> GetByUserId(int userId)
        {
            var sql = @"
                SELECT Id, UserId, Type, SourceCurrency, TargetCurrency, SourceAmount, TargetAmount, ExchangeRate, CreatedAt, Description
                FROM dbo.Transactions 
                WHERE UserId = @UserId
                ORDER BY CreatedAt DESC";
                
            return _connection.Query<Transaction>(sql, new { UserId = userId });
        }
        
        public IEnumerable<Transaction> GetByUserIdAndDateRange(int userId, DateTime fromDate, DateTime toDate)
        {
            var sql = @"
                SELECT Id, UserId, Type, SourceCurrency, TargetCurrency, SourceAmount, TargetAmount, ExchangeRate, CreatedAt, Description
                FROM dbo.Transactions 
                WHERE UserId = @UserId AND CreatedAt >= @FromDate AND CreatedAt <= @ToDate
                ORDER BY CreatedAt DESC";
                
            return _connection.Query<Transaction>(sql, new { UserId = userId, FromDate = fromDate, ToDate = toDate });
        }
        
        public IEnumerable<Transaction> GetAll()
        {
            var sql = @"
                SELECT Id, UserId, Type, SourceCurrency, TargetCurrency, SourceAmount, TargetAmount, ExchangeRate, CreatedAt, Description
                FROM dbo.Transactions 
                ORDER BY CreatedAt DESC";
                
            return _connection.Query<Transaction>(sql);
        }
        
        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}
