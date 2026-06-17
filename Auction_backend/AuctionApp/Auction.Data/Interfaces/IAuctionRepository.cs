using System;
using System.Collections.Generic;
using System.Text;


namespace Auction.Data.Interfaces
{
    public interface IAuctionRepository
    {
        Task<Domain.Entities.Auction> GetById(int id);
        Task<IEnumerable<Domain.Entities.Auction>> GetByTitle(string title);
        Task<IEnumerable<Domain.Entities.Auction>> GetAll();
        Task Create(Domain.Entities.Auction auction);
        Task Update(Domain.Entities.Auction auction);
        Task Delete(int id);
    }
}
