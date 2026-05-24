using System;
using System.Data;
using System.Data.SqlClient;

namespace ExchangeOffice.Data.Configuration
{
    public class SqlConnectionFactory : IDisposable
    {
        private readonly string _connectionString;
        
        public SqlConnectionFactory()
        {
            _connectionString = DatabaseConfig.GetConnectionString();
        }
        
        public SqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }
        
        public IDbConnection CreateConnection()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }
        
        public void Dispose()
        {
            // Connection factory doesn't hold onto connections, so nothing to dispose
        }
    }
}
