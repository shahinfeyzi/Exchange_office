using System.Collections.Generic;
using System.Linq;
using ExchangeOffice.Contracts.Dtos;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Service.Mapping
{
    public static class BalanceMapper
    {
        public static BalanceDto ToDto(CurrencyBalance entity)
        {
            if (entity == null)
                return null;

            return new BalanceDto
            {
                CurrencyCode = entity.CurrencyCode,
                Amount = entity.Amount
            };
        }

        public static CurrencyBalance ToEntity(TopUpRequest request)
        {
            if (request == null)
                return null;

            return new CurrencyBalance
            {
                UserId = request.UserId,
                CurrencyCode = request.CurrencyCode.ToUpper().Trim(),
                Amount = request.Amount
            };
        }

        public static BalanceDto[] ToDtoArray(IEnumerable<CurrencyBalance> entities)
        {
            if (entities == null)
                return new BalanceDto[0];

            return entities.Select(ToDto).ToArray();
        }

        public static TopUpResponse ToTopUpResponse(CurrencyBalance balance)
        {
            if (balance == null)
                return null;

            return new TopUpResponse
            {
                UserId = balance.UserId,
                CurrencyCode = balance.CurrencyCode,
                NewBalance = balance.Amount
            };
        }
    }
}
