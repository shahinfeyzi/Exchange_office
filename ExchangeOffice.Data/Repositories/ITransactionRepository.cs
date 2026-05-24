using System;
using System.Collections.Generic;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Data.Repositories
{
    public interface ITransactionRepository
    {
        Transaction Create(Transaction transaction);
        Transaction GetById(int id);
        IEnumerable<Transaction> GetByUserId(int userId);
        IEnumerable<Transaction> GetByUserIdAndDateRange(int userId, DateTime fromDate, DateTime toDate);
        IEnumerable<Transaction> GetAll();
    }
}
