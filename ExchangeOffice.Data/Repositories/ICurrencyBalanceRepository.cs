using System.Collections.Generic;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Data.Repositories
{
    public interface ICurrencyBalanceRepository
    {
        CurrencyBalance Create(CurrencyBalance balance);
        CurrencyBalance GetByUserAndCurrency(int userId, string currencyCode);
        IEnumerable<CurrencyBalance> GetByUserId(int userId);
        CurrencyBalance Update(CurrencyBalance balance);
        bool Delete(int id);
    }
}
