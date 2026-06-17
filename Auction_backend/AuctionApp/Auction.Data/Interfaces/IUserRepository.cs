using Auction.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Data.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetById(int id);
        Task<User> GetByEmail(string email);
        Task<bool> Login(User user);
        Task Create(User user);
        Task Update(User user);
        Task Delete(int id);
    }
}
