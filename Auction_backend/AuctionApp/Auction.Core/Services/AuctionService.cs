using Auction.Core.Interfaces;
using Auction.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Core.Services
{
    public class AuctionService : IAuctionService
    {
        private readonly IAuctionRepository _auctionRepository;
        public AuctionService(IAuctionRepository auctionRepository)
        {
            _auctionRepository = auctionRepository;
        }
        public async Task Create(Domain.Entities.Auction auction)
        {
            await _auctionRepository.Create(auction);
        }

        public async Task Delete(int id)
        {
            await _auctionRepository.Delete(id);
        }

        public async Task<IEnumerable<Domain.Entities.Auction>> GetAll()
        {
            return await _auctionRepository.GetAll();
        }

        public async Task<Domain.Entities.Auction> GetById(int id)
        {
            return await _auctionRepository.GetById(id);
        }

        public async Task<IEnumerable<Domain.Entities.Auction>> GetByTitle(string title)
        {
            return await _auctionRepository.GetByTitle(title);
        }

        public async Task Update(Domain.Entities.Auction auction)
        {
            await _auctionRepository.Update(auction);
        }
    }
}
