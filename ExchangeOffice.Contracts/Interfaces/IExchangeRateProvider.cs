using System;
using System.Collections.Generic;
using ExchangeOffice.Contracts.Dtos;
using ExchangeOffice.Contracts.Common;

namespace ExchangeOffice.Contracts.Interfaces
{
    public interface IExchangeRateProvider
    {
        ServiceResult<ExchangeRateDto> GetCurrentRate(string currencyCode);
        ServiceResult<ExchangeRateDto[]> GetCurrentRates();
        ServiceResult<HistoricalRateDto> GetHistoricalRate(string currencyCode, DateTime date);
        ServiceResult<HistoricalRateDto[]> GetHistoricalRates(string currencyCode, DateTime fromDate, DateTime toDate);
    }
}
