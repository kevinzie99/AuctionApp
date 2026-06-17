using Auction.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Core.Interfaces
{
    internal interface IBidService
    {
        Task<IEnumerable<Bid>> GetByAuctionId(int auctionId);
        Task<Bid> GetHighestBid(int id);
        Task Create(Bid bid);
    }
}
