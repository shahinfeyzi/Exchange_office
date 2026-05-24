using System.Collections.Generic;
using System.Linq;
using ExchangeOffice.Contracts.Dtos;
using ExchangeOffice.Contracts.Enums;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Service.Mapping
{
    public static class TransactionDtoMapper
    {
        public static TransactionDto ToDto(Transaction entity)
        {
            if (entity == null)
                return null;

            return new TransactionDto
            {
                Id = entity.Id,
                UserId = entity.UserId,
                Type = GetTransactionTypeName(entity.Type),
                SourceCurrency = entity.SourceCurrency,
                TargetCurrency = entity.TargetCurrency,
                SourceAmount = entity.SourceAmount,
                TargetAmount = entity.TargetAmount,
                ExchangeRate = entity.ExchangeRate,
                CreatedAt = entity.CreatedAt,
                Description = entity.Description
            };
        }

        public static TransactionDto[] ToDtoArray(IEnumerable<Transaction> entities)
        {
            if (entities == null)
                return new TransactionDto[0];

            return entities.Select(ToDto).ToArray();
        }

        private static string GetTransactionTypeName(int type)
        {
            switch ((TransactionType)type)
            {
                case TransactionType.TopUp:
                    return "TopUp";
                case TransactionType.Buy:
                    return "Buy";
                case TransactionType.Sell:
                    return "Sell";
                default:
                    return "Unknown";
            }
        }
    }
}
