using System;
using System.Collections.Generic;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Data.Repositories
{
    public interface IExchangeRateSnapshotRepository
    {
        ExchangeRateSnapshot Create(ExchangeRateSnapshot snapshot);
        ExchangeRateSnapshot GetByCurrencyAndDate(string currencyCode, DateTime date);
        IEnumerable<ExchangeRateSnapshot> GetByCurrencyAndDateRange(string currencyCode, DateTime fromDate, DateTime toDate);
        IEnumerable<ExchangeRateSnapshot> GetCurrentRates();
        IEnumerable<ExchangeRateSnapshot> GetByDate(DateTime date);
    }
}
