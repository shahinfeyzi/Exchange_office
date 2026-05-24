using System.Collections.Generic;
using ExchangeOffice.Data.Entities;

namespace ExchangeOffice.Data.Repositories
{
    public interface IUserRepository
    {
        User Create(User user);
        User GetById(int id);
        User GetByUsername(string username);
        IEnumerable<User> GetAll();
        bool ExistsByUsername(string username);
    }
}
