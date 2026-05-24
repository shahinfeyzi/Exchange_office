using System;
using ExchangeOffice.Contracts.Dtos;
using ExchangeOffice.Contracts.Enums;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Service.Mapping
{
    public static class TransactionMapper
    {
        public static Transaction CreateBuyTransaction(int userId, string currencyCode, decimal amount, decimal exchangeRate, decimal amountInPLN)
        {
            return new Transaction
            {
                UserId = userId,
                Type = (int)TransactionType.Buy,
                SourceCurrency = "PLN",
                TargetCurrency = currencyCode.ToUpper().Trim(),
                SourceAmount = amountInPLN,
                TargetAmount = amount,
                ExchangeRate = exchangeRate,
                CreatedAt = DateTime.Now,
                Description = $"Bought {amount} {currencyCode} at rate {exchangeRate}"
            };
        }

        public static Transaction CreateSellTransaction(int userId, string currencyCode, decimal amount, decimal exchangeRate, decimal amountInPLN)
        {
            return new Transaction
            {
                UserId = userId,
                Type = (int)TransactionType.Sell,
                SourceCurrency = currencyCode.ToUpper().Trim(),
                TargetCurrency = "PLN",
                SourceAmount = amount,
                TargetAmount = amountInPLN,
                ExchangeRate = exchangeRate,
                CreatedAt = DateTime.Now,
                Description = $"Sold {amount} {currencyCode} at rate {exchangeRate}"
            };
        }

        public static Transaction CreateTopUpTransaction(int userId, string currencyCode, decimal amount)
        {
            return new Transaction
            {
                UserId = userId,
                Type = (int)TransactionType.TopUp,
                SourceCurrency = currencyCode.ToUpper().Trim(),
                TargetCurrency = currencyCode.ToUpper().Trim(),
                SourceAmount = amount,
                TargetAmount = amount,
                ExchangeRate = 1.0m,
                CreatedAt = DateTime.Now,
                Description = $"Top-up {amount} {currencyCode}"
            };
        }

        public static ExchangeResultDto ToExchangeResult(Transaction transaction, string transactionType)
        {
            return new ExchangeResultDto
            {
                UserId = transaction.UserId,
                CurrencyCode = transaction.TargetCurrency,
                Amount = transaction.TargetAmount,
                ExchangeRate = transaction.ExchangeRate,
                AmountInPLN = transaction.Type == (int)TransactionType.Buy ? transaction.SourceAmount : transaction.TargetAmount,
                TransactionDate = transaction.CreatedAt,
                TransactionType = transactionType
            };
        }
    }
}
