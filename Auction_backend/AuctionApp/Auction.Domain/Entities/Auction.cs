using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Domain.Entities
{
    public class Auction
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal StartingPrice { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public ICollection<Bid> Bids { get; set; } = new List<Bid>();

    }
}
