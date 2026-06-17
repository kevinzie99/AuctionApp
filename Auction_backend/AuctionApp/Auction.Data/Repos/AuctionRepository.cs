using Auction.Data.Context;
using Auction.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace Auction.Data.Repos
{
    public class AuctionRepository : IAuctionRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public AuctionRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task Create(Domain.Entities.Auction auction)
        {
            await _dbContext.Auctions.AddAsync(auction);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var auction = await _dbContext.Auctions.FirstOrDefaultAsync(a => a.Id == id);
            _dbContext.Auctions.Remove(auction);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Domain.Entities.Auction>> GetAll()
        {
            return await _dbContext.Auctions.ToListAsync();
        }

        public async Task<Domain.Entities.Auction> GetById(int id)
        {
            return await _dbContext.Auctions.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Domain.Entities.Auction>> GetByTitle(string title)
        {
            return await _dbContext.Auctions
            .Where(a => a.Title.Contains(title) && a.EndDate > DateTime.Now)
            .ToListAsync();
        }

        public async Task Update(Domain.Entities.Auction auction)
        {
            _dbContext.Auctions.Update(auction);
            await _dbContext.SaveChangesAsync();
        }
    }
}
