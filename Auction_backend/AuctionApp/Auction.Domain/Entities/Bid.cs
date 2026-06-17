using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Domain.Entities
{
    public class Bid
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public int UserId { get; set; }
        public int AuctionId { get; set; }
        public User User { get; set; }
        public Auction Auction { get; set; }
    }
}
