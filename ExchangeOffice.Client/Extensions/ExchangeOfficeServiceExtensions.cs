using System;
using System.Threading.Tasks;
using ExchangeOffice.Contracts.Common;
using ExchangeOffice.Contracts.Interfaces;
using ExchangeOffice.Contracts.Dtos;

namespace ExchangeOffice.Client.Extensions
{
    public static class ExchangeOfficeServiceExtensions
    {
        public static Task<string> GetTestMessageAsync(this IExchangeOfficeService service)
        {
            return Task.Run(() => service.GetTestMessage());
        }

        public static Task<ServiceResult<RegisterUserResponse>> RegisterUserAsync(this IExchangeOfficeService service, RegisterUserRequest request)
        {
            return Task.Run(() => service.RegisterUser(request));
        }

        public static Task<ServiceResult<UserDto>> GetUserAsync(this IExchangeOfficeService service, int userId)
        {
            return Task.Run(() => service.GetUser(userId));
        }

        public static Task<ServiceResult<UserDto[]>> GetAllUsersAsync(this IExchangeOfficeService service)
        {
            return Task.Run(() => service.GetAllUsers());
        }

        public static Task<ServiceResult<BalanceDto[]>> GetBalancesAsync(this IExchangeOfficeService service, int userId)
        {
            return Task.Run(() => service.GetBalances(userId));
        }

        public static Task<ServiceResult<TopUpResponse>> TopUpBalanceAsync(this IExchangeOfficeService service, TopUpRequest request)
        {
            return Task.Run(() => service.TopUpBalance(request));
        }

        public static Task<ServiceResult<ExchangeRateDto>> GetCurrentRateAsync(this IExchangeOfficeService service, string currencyCode)
        {
            return Task.Run(() => service.GetCurrentRate(currencyCode));
        }

        public static Task<ServiceResult<ExchangeRateDto[]>> GetCurrentRatesAsync(this IExchangeOfficeService service)
        {
            return Task.Run(() => service.GetCurrentRates());
        }

        public static Task<ServiceResult<HistoricalRateDto>> GetHistoricalRateAsync(this IExchangeOfficeService service, string currencyCode, DateTime date)
        {
            return Task.Run(() => service.GetHistoricalRate(currencyCode, date));
        }

        public static Task<ServiceResult<HistoricalRateDto[]>> GetHistoricalRatesAsync(this IExchangeOfficeService service, string currencyCode, DateTime fromDate, DateTime toDate)
        {
            return Task.Run(() => service.GetHistoricalRates(currencyCode, fromDate, toDate));
        }

        public static Task<ServiceResult<ExchangeResultDto>> BuyCurrencyAsync(this IExchangeOfficeService service, BuyCurrencyRequest request)
        {
            return Task.Run(() => service.BuyCurrency(request));
        }

        public static Task<ServiceResult<ExchangeResultDto>> SellCurrencyAsync(this IExchangeOfficeService service, SellCurrencyRequest request)
        {
            return Task.Run(() => service.SellCurrency(request));
        }

        public static Task<ServiceResult<TransactionDto[]>> GetTransactionsAsync(this IExchangeOfficeService service, int userId)
        {
            return Task.Run(() => service.GetTransactions(userId));
        }

        public static Task<ServiceResult<TransactionDto[]>> GetTransactionsByDateRangeAsync(this IExchangeOfficeService service, int userId, DateTime fromDate, DateTime toDate)
        {
            return Task.Run(() => service.GetTransactionsByDateRange(userId, fromDate, toDate));
        }

        public static Task<ServiceResult<TransactionDto[]>> GetAllTransactionsAsync(this IExchangeOfficeService service)
        {
            return Task.Run(() => service.GetAllTransactions());
        }
    }
}
