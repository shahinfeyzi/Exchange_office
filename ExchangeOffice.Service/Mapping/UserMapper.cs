using System.Collections.Generic;
using System.Linq;
using ExchangeOffice.Contracts.Dtos;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Service.Mapping
{
    public static class UserMapper
    {
        public static UserDto ToDto(User entity)
        {
            if (entity == null)
                return null;

            return new UserDto
            {
                Id = entity.Id,
                Username = entity.Username,
                CreatedAt = entity.CreatedAt
            };
        }

        public static User ToEntity(RegisterUserRequest request)
        {
            if (request == null)
                return null;

            return new User
            {
                Username = request.Username.Trim(),
                CreatedAt = System.DateTime.Now
            };
        }

        public static UserDto[] ToDtoArray(IEnumerable<User> entities)
        {
            if (entities == null)
                return new UserDto[0];

            return entities.Select(ToDto).ToArray();
        }
    }
}
