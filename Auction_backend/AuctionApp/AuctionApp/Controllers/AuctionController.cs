using Auction.Api.DTOs;
using Auction.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Auction.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuctionController : ControllerBase
    {
        private readonly AuctionService _auctionService;
        public AuctionController(AuctionService auctionService)
        {
            _auctionService = auctionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var auctions = await _auctionService.GetAll();
            return Ok(auctions);
        }

        [HttpGet("title/{title}")]
        public async Task<IActionResult> GetByTitle(string title)
        {
            var auctions = await _auctionService.GetByTitle(title);
            return Ok(auctions);
        }

        [HttpGet("id/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var auction = await _auctionService.GetById(id);
            return Ok(auction);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAuctionDto dto)
        {
            var auction = new Domain.Entities.Auction
            {
                Title = dto.Title,
                Description = dto.Description,
                StartingPrice = dto.StartingPrice,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                UserId = dto.UserId
            };
            await _auctionService.Create(auction);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Domain.Entities.Auction auction)
        {
            await _auctionService.Update(auction);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _auctionService.Delete(id);
            return Ok();
        }
    }
}
