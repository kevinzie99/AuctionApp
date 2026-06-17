using Auction.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Data.Interfaces
{
    public interface IBidRepository
    {
        Task<IEnumerable<Bid>> GetByAuctionId(int auctionId);
        Task<Bid> GetHighestBid(int id);
        Task Create(Bid bid);
    }
}
