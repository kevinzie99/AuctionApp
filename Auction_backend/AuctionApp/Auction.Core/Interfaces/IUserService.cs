using Auction.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Core.Interfaces
{
    internal interface IUserService
    {
        Task Register(User user);
        Task<string> Login(User user);
        Task<User> GetByEmail(string email);
    }
}
