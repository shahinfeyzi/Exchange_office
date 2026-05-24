using System.Collections.Generic;
using System.Linq;
using ExchangeOffice.Contracts.Dtos;

namespace ExchangeOffice.Service.Validators
{
    public static class UserValidator
    {
        public static List<string> ValidateRegisterUserRequest(RegisterUserRequest request)
        {
            var errors = new List<string>();

            if (request == null)
            {
                errors.Add("Request cannot be null");
                return errors;
            }

            if (string.IsNullOrWhiteSpace(request.Username))
            {
                errors.Add("Username is required");
            }
            else
            {
                if (request.Username.Trim().Length < 3)
                {
                    errors.Add("Username must be at least 3 characters long");
                }

                if (request.Username.Trim().Length > 50)
                {
                    errors.Add("Username cannot be longer than 50 characters");
                }

                if (request.Username.Any(c => !char.IsLetterOrDigit(c) && c != '_'))
                {
                    errors.Add("Username can only contain letters, digits, and underscores");
                }
            }

            return errors;
        }

        public static List<string> ValidateUserId(int userId)
        {
            var errors = new List<string>();

            if (userId <= 0)
            {
                errors.Add("Invalid user ID");
            }

            return errors;
        }
    }
}
