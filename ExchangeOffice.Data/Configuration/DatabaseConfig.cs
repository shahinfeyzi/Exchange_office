using System.Configuration;

namespace ExchangeOffice.Data.Configuration
{
    public static class DatabaseConfig
    {
        public static string GetConnectionString()
        {
            // Try to get from App.config first
            string connectionString = ConfigurationManager.ConnectionStrings["ExchangeOfficeDb"]?.ConnectionString;
            
            if (!string.IsNullOrEmpty(connectionString))
            {
                return connectionString;
            }
            
            // Fallback to LocalDB default connection string
            return @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=ExchangeOffice;Integrated Security=True;MultipleActiveResultSets=True";
        }
    }
}
