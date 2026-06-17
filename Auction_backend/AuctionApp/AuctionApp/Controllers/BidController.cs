using Auction.Api.DTOs;
using Auction.Core.Services;
using Auction.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Auction.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BidController : ControllerBase
    {
        private readonly BidService _bidService;
        public BidController(BidService bidService)
        {
            _bidService = bidService;
        }

        [HttpGet("{auctionId}")]
        public async Task<IActionResult> GetByAuctionId(int auctionId)
        {
            var bids = await _bidService.GetByAuctionId(auctionId);
            return Ok(bids);
        }

        [HttpGet("highest/{auctionId}")]
        public async Task<IActionResult> GetHighestBid(int auctionId)
        {
            var bid = await _bidService.GetHighestBid(auctionId);
            return Ok(bid);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBidDto dto)
        {
            try
            {
                var bid = new Bid
                {
                    Amount = dto.Amount,
                    UserId = dto.UserId,
                    AuctionId = dto.AuctionId,
                    Date = DateTime.Now
                };
                await _bidService.Create(bid);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
