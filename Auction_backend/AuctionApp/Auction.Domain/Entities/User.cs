using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public ICollection <Auction> Auctions {  get; set; } = new List<Auction>();
        public ICollection <Bid> Bids { get; set; } = new List<Bid>();

    }
}
