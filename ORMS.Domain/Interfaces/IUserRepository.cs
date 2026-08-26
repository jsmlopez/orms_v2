using System;
using System.Collections.Generic;
using System.Text;
using ORMS.Domain.Entities;

namespace ORMS.Domain.Interfaces
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
        User GetByUsername(string username);
        User GetById(long userId);
        bool ValidateCredentials(string username, string password);

        long Add(User user, string plainPassword);
        void Update(User user, string newPlainPassword);
        void Delete(long userId);
    }
}