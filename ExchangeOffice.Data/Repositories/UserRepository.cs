using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using ExchangeOffice.Data.Configuration;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Data.Repositories
{
    public class UserRepository : IUserRepository, IDisposable
    {
        private readonly IDbConnection _connection;
        
        public UserRepository()
        {
            _connection = new SqlConnectionFactory().CreateConnection();
        }
        
        public UserRepository(IDbConnection connection)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        }
        
        public User Create(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));
                
            var sql = @"
                INSERT INTO dbo.Users (Username, CreatedAt)
                OUTPUT INSERTED.Id, INSERTED.Username, INSERTED.CreatedAt
                VALUES (@Username, @CreatedAt)";
                
            return _connection.QuerySingle<User>(sql, user);
        }
        
        public User GetById(int id)
        {
            var sql = "SELECT Id, Username, CreatedAt FROM dbo.Users WHERE Id = @Id";
            return _connection.QuerySingleOrDefault<User>(sql, new { Id = id });
        }
        
        public User GetByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be null or empty", nameof(username));
                
            var sql = "SELECT Id, Username, CreatedAt FROM dbo.Users WHERE Username = @Username";
            return _connection.QuerySingleOrDefault<User>(sql, new { Username = username });
        }
        
        public IEnumerable<User> GetAll()
        {
            var sql = "SELECT Id, Username, CreatedAt FROM dbo.Users ORDER BY CreatedAt DESC";
            return _connection.Query<User>(sql);
        }
        
        public bool ExistsByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be null or empty", nameof(username));
                
            var sql = "SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.Users WHERE Username = @Username) THEN 1 ELSE 0 END";
            return _connection.QuerySingle<bool>(sql, new { Username = username });
        }
        
        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}
