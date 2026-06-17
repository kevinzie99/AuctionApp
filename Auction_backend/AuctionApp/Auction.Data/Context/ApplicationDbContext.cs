
using Auction.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auction.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Auction.Domain.Entities.Auction> Auctions { get; set; }
        public DbSet<Bid> Bids { get; set; }

        private readonly IConfiguration _configuration;
        public ApplicationDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(u =>
            {
                u.HasKey(x => x.Id);
                u.HasData(
                    new User() { Id = 1, Name = "Anna Kristiansson", Email = "annatest@gmail.com", Password = "password123" },
                    new User() { Id = 2, Name = "Patrik Svensson", Email = "patriktest@gmail.com", Password = "pass123" },
                    new User() { Id = 3, Name = "Sara Nilsson", Email = "saratest@gmail.com", Password = "password321" }
                );
            });

            modelBuilder.Entity<Auction.Domain.Entities.Auction>(a =>
            {
                a.HasKey(x => x.Id);
                a.HasData(
                    new Domain.Entities.Auction() 
                    { 
                        Id = 1, 
                        Title = "Sked", 
                        Description = "En vanlig sked från Ikea",
                        StartingPrice = 5.99m, 
                        StartDate = new DateTime(2026,06,10), 
                        EndDate = new DateTime(2026, 06, 15),
                        UserId = 1,
                    },
                    new Domain.Entities.Auction()
                    {
                        Id = 2,
                        Title = "Tavla",
                        Description = "En vanlig gammal tavla",
                        StartingPrice = 599.99m,
                        StartDate = new DateTime(2026, 06, 12),
                        EndDate = new DateTime(2026, 06, 20),
                        UserId = 2,
                    }
                    );
            });

            modelBuilder.Entity<Bid>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasOne(b => b.User)
                    .WithMany(u => u.Bids)
                    .HasForeignKey(b => b.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
                b.HasData(
                    new Bid()
                    {
                        Id = 1,
                        Amount = 3.99m,
                        Date = new DateTime(2026,06,10),
                        UserId = 3,
                        AuctionId = 1,
                    },
                    new Bid()
                    {
                        Id = 2,
                        Amount = 400.00m,
                        Date = new DateTime(2026, 06, 13),
                        UserId = 3,
                        AuctionId = 2,
                    }
                    );
            });
        }
    }
}
