using Auction.Data.Interfaces;
using Auction.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Auction.Data.Context;

namespace Auction.Data.Repos
{
    public class BidRepository : IBidRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public BidRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task Create(Bid bid)
        {
            await _dbContext.Bids.AddAsync(bid);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Bid>> GetByAuctionId(int auctionId)
        {
            return await _dbContext.Bids.Where(b => b.AuctionId == auctionId).ToListAsync();
        }

        public async Task<Bid> GetHighestBid(int id)
        {
            return await _dbContext.Bids.Where(b => b.AuctionId == id).OrderByDescending(b => b.Amount).FirstOrDefaultAsync();
        }
    }
}
