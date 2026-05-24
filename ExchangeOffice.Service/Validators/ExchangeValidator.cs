using System.Collections.Generic;
using System.Linq;
using ExchangeOffice.Contracts.Dtos;

namespace ExchangeOffice.Service.Validators
{
    public static class ExchangeValidator
    {
        public static List<string> ValidateBuyCurrencyRequest(BuyCurrencyRequest request)
        {
            var errors = new List<string>();

            if (request == null)
            {
                errors.Add("Request cannot be null");
                return errors;
            }

            // Validate user ID
            if (request.UserId <= 0)
            {
                errors.Add("Invalid user ID");
            }

            // Validate currency code
            if (string.IsNullOrWhiteSpace(request.CurrencyCode))
            {
                errors.Add("Currency code is required");
            }
            else
            {
                if (request.CurrencyCode.Length != 3)
                {
                    errors.Add("Currency code must be exactly 3 characters");
                }

                if (!request.CurrencyCode.All(char.IsLetter))
                {
                    errors.Add("Currency code must contain only letters");
                }

                if (request.CurrencyCode.ToUpper() == "PLN")
                {
                    errors.Add("Cannot buy PLN with PLN");
                }
            }

            // Validate amount
            if (request.Amount <= 0)
            {
                errors.Add("Amount must be greater than 0");
            }

            if (request.Amount > 1000000)
            {
                errors.Add("Amount cannot exceed 1,000,000");
            }

            return errors;
        }

        public static List<string> ValidateSellCurrencyRequest(SellCurrencyRequest request)
        {
            var errors = new List<string>();

            if (request == null)
            {
                errors.Add("Request cannot be null");
                return errors;
            }

            // Validate user ID
            if (request.UserId <= 0)
            {
                errors.Add("Invalid user ID");
            }

            // Validate currency code
            if (string.IsNullOrWhiteSpace(request.CurrencyCode))
            {
                errors.Add("Currency code is required");
            }
            else
            {
                if (request.CurrencyCode.Length != 3)
                {
                    errors.Add("Currency code must be exactly 3 characters");
                }

                if (!request.CurrencyCode.All(char.IsLetter))
                {
                    errors.Add("Currency code must contain only letters");
                }

                if (request.CurrencyCode.ToUpper() == "PLN")
                {
                    errors.Add("Cannot sell PLN for PLN");
                }
            }

            // Validate amount
            if (request.Amount <= 0)
            {
                errors.Add("Amount must be greater than 0");
            }

            if (request.Amount > 1000000)
            {
                errors.Add("Amount cannot exceed 1,000,000");
            }

            return errors;
        }
    }
}
