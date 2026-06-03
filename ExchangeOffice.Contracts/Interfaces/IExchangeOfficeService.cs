using System.ServiceModel;
using ExchangeOffice.Contracts.Dtos;
using ExchangeOffice.Contracts.Common;

namespace ExchangeOffice.Contracts.Interfaces
{
    [ServiceContract]
    public interface IExchangeOfficeService
    {
        [OperationContract]
        string GetTestMessage();

        [OperationContract]
        ServiceResult<RegisterUserResponse> RegisterUser(RegisterUserRequest request);

        [OperationContract]
        ServiceResult<UserDto> GetUser(int userId);

        [OperationContract]
        ServiceResult<UserDto[]> GetAllUsers();

        [OperationContract]
        ServiceResult<BalanceDto[]> GetBalances(int userId);

        [OperationContract]
        ServiceResult<TopUpResponse> TopUpBalance(TopUpRequest request);

        [OperationContract]
        ServiceResult<ExchangeRateDto> GetCurrentRate(string currencyCode);

        [OperationContract]
        ServiceResult<ExchangeRateDto[]> GetCurrentRates();

        [OperationContract]
        ServiceResult<HistoricalRateDto> GetHistoricalRate(string currencyCode, System.DateTime date);

        [OperationContract]
        ServiceResult<HistoricalRateDto[]> GetHistoricalRates(string currencyCode, System.DateTime fromDate, System.DateTime toDate);

        [OperationContract]
        ServiceResult<ExchangeResultDto> BuyCurrency(BuyCurrencyRequest request);

        [OperationContract]
        ServiceResult<ExchangeResultDto> SellCurrency(SellCurrencyRequest request);

        [OperationContract]
        ServiceResult<TransactionDto[]> GetTransactions(int userId);

        [OperationContract]
        ServiceResult<TransactionDto[]> GetTransactionsByDateRange(int userId, System.DateTime fromDate, System.DateTime toDate);

        [OperationContract]
        ServiceResult<TransactionDto[]> GetAllTransactions();
    }
}