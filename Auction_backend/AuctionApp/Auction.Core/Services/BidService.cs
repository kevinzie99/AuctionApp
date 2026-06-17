using Auction.Core.Interfaces;
using Auction.Data.Interfaces;
using Auction.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Core.Services
{
    public class BidService : IBidService
    {
        private readonly IBidRepository _bidRepository;
        private readonly IAuctionRepository _auctionRepository;

        public BidService(IBidRepository bidRepository, IAuctionRepository auctionRepository)
        {
            _bidRepository = bidRepository;
            _auctionRepository = auctionRepository;
        }

        public async Task Create(Bid bid)
        {
            var auction = await _auctionRepository.GetById(bid.AuctionId);

            if (auction.UserId == bid.UserId)
            {
                throw new Exception("Du kan inte lägga bud på din egen auktion");
            }

            if (auction.EndDate <= DateTime.Now)
            {
                throw new Exception("Auktionen är stängd");
            }

            var highestBid = await _bidRepository.GetHighestBid(bid.AuctionId);
            decimal minimumAmount = highestBid != null ? highestBid.Amount : auction.StartingPrice;

            if (bid.Amount <= minimumAmount)
            {
                throw new Exception("Budet är för lågt");
            }

            await _bidRepository.Create(bid);
        }

        public async Task<IEnumerable<Bid>> GetByAuctionId(int auctionId)
        {
            return await _bidRepository.GetByAuctionId(auctionId);
        }

        public async Task<Bid> GetHighestBid(int id)
        {
            return await _bidRepository.GetHighestBid(id);
        }
    }
}