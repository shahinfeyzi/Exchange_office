# Exchange Office Application

A complete currency exchange management system built with WCF, WPF, and SQL Server. This project demonstrates a layered architecture with proper separation of concerns, implementing a full-stack solution for managing currency exchanges, user accounts, and transaction history.

## Features

- **User Management**: Register and manage user accounts
- **Balance Management**: View balances and top-up accounts with different currencies
- **Currency Exchange**: Buy and sell currencies with **real-time NBP exchange rates**
- **Transaction History**: Track all transactions with filtering capabilities
- **Live Exchange Rates**: Direct integration with National Bank of Poland (NBP) API
- **Modern UI**: Clean WPF interface with MVVM pattern

## Architecture

The application follows a layered architecture:

```
ExchangeOffice.Client (WPF UI)
    ↓
ExchangeOffice.Service (WCF Service)
    ↓
ExchangeOffice.Data (Data Access)
    ↓
SQL Server Database
```

### Projects Structure

- **ExchangeOffice.Contracts**: Shared contracts and DTOs
- **ExchangeOffice.Data**: Data access layer with Dapper ORM
- **ExchangeOffice.Service**: WCF service implementation
- **ExchangeOffice.Client**: WPF client application

## Technologies Used

- **.NET Framework 4.7.2**
- **WCF (Windows Communication Foundation)**
- **WPF (Windows Presentation Foundation)**
- **SQL Server / SQL Express / LocalDB**
- **Dapper ORM**
- **MVVM Pattern**

## Prerequisites

- Visual Studio 2017 or later
- SQL Server (Express or LocalDB)
- .NET Framework 4.7.2 Developer Pack

## Setup Instructions

### 1. Database Setup

1. Open SQL Server Management Studio
2. Connect to your SQL Server instance
3. Execute the SQL scripts in order:
   - `ExchangeOffice.Data/Sql/01_CreateSchema.sql`
   - `ExchangeOffice.Data/Sql/02_InsertSampleData.sql`

### 2. Install Dependencies

1. Open the solution in Visual Studio
2. Right-click on the **ExchangeOffice.Data** project
3. Select "Manage NuGet Packages"
4. Search and install **Dapper** (version 2.0+)

### 3. Configure Connection String

The connection string is configured in `ExchangeOffice.Data/App.config`. Update it if needed:

```xml
<connectionStrings>
    <add name="ExchangeOfficeDb"
         connectionString="Server=YOUR_SERVER_NAME;Database=ExchangeOffice;Trusted_Connection=True;"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 4. Running the Application

1. **Start the WCF Service**:
   - Set **ExchangeOffice.Service** as startup project
   - Press F5 to run
   - The service will start at `http://localhost:8733/ExchangeOffice/Service/`

2. **Start the WPF Client**:
   - Set **ExchangeOffice.Client** as startup project
   - Press F5 to run
   - The client application will open

## Usage Guide

### User Management
1. Click on the "Users" tab
2. Enter a username and click "Register User"
3. Click "Load Users" to see all registered users

### Balance Management
1. Click on the "Balances" tab
2. Select a user from the dropdown
3. Click "Load Balances" to view current balances
4. Use the top-up section to add funds to any currency

### Currency Exchange
1. Click on the "Exchange" tab
2. Select a user
3. Choose "Buy" or "Sell"
4. Enter the amount and currency code
5. Click "Load Rates" to see current exchange rates
6. Click "Execute" to perform the exchange

### Transaction History
1. Click on the "History" tab
2. Select a user
3. Use date filters to narrow down transactions
4. Click "Load All" or "Filter by Date" to view transactions

## Sample Data

The database is pre-populated with:
- 2 sample users (john_doe, jane_smith)
- Initial PLN balances (10,000 PLN each)
- **No exchange rates** - fetched directly from NBP API in real-time

## API Endpoints

The WCF service exposes the following operations:

- `GetTestMessage()` - Test connectivity
- `RegisterUser(RegisterUserRequest)` - Register new user
- `GetUser(int userId)` - Get user details
- `GetAllUsers()` - Get all users
- `GetBalances(int userId)` - Get user balances
- `TopUpBalance(TopUpRequest)` - Top-up account
- `GetCurrentRate(string currencyCode)` - Get current rate
- `GetCurrentRates()` - Get all current rates
- `GetHistoricalRate(string currencyCode, DateTime date)` - Get historical rate
- `GetHistoricalRates(string currencyCode, DateTime fromDate, DateTime toDate)` - Get historical rates range
- `BuyCurrency(BuyCurrencyRequest)` - Buy currency
- `SellCurrency(SellCurrencyRequest)` - Sell currency
- `GetTransactions(int userId)` - Get user transactions
- `GetTransactionsByDateRange(int userId, DateTime fromDate, DateTime toDate)` - Get transactions by date range

## Testing with WCF Test Client

To test individual service methods:

1. Run the ExchangeOffice.Service project
2. WCF Test Client will automatically open
3. Double-click any method to test
4. Enter parameters in JSON format (for complex types)

## Troubleshooting

### Common Issues

1. **"Service not found" error**
   - Ensure the WCF service is running
   - Check the endpoint URL in the client configuration

2. **Database connection errors**
   - Verify SQL Server is running
   - Check the connection string in App.config
   - Ensure the database exists

3. **Dapper not found**
   - Install Dapper NuGet package in ExchangeOffice.Data project

4. **Blank white screen in client**
   - Check for binding errors in the Output window
   - Ensure all view models and views are properly configured

## Future Enhancements

- Integration with NBP (National Bank of Poland) API for real rates
- User authentication and authorization
- Transaction reports and analytics
- Support for more currencies
- Web-based client application

## Contributing

This is a university project demonstrating enterprise application development patterns. Feel free to use it as a reference for your own projects.

## License

This project is for educational purposes only.
