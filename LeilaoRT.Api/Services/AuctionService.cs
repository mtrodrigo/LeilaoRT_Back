using LeilaoRT.Api.Data;
using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Services.Interfaces;
using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace LeilaoRT.Api.Services
{
    public class AuctionService : IAuctionService
    {
        private readonly AppDbContext _context;

        public AuctionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Auction>> GetAll()
        {
            return await _context.Auctions
                .Include(a => a.Location)
                .Include(a => a.Items)
                    .ThenInclude(a => a.Category)
                .Include(a => a.Items)
                    .ThenInclude(a => a.Location)
                .Include(a => a.Items)
                    .ThenInclude(a => a.Costs)
                .ToListAsync();
        }

        public async Task<Auction?> GetById(int id)
        {
            return await _context.Auctions
                .Include(a => a.Location)
                .Include(a => a.Items)
                    .ThenInclude (a => a.Category)
                .Include(a => a.Items)
                    .ThenInclude(a => a.Location)
                .Include(a => a.Items)
                    .ThenInclude(a => a.Costs)
                .FirstOrDefaultAsync(auction =>  auction.Id == id);
        }

        public async Task<Auction> Create(CreateAuctionRequest request)
        {
            Location location = new Location(request.StateCode, request.CityName);

            Auction auction = new Auction(request.Title,
                                          request.Organizer,
                                          request.AuctionDate,
                                          location);
            _context.Auctions.Add(auction);
            await _context.SaveChangesAsync();

            return auction;
        }

        public async Task<Auction?> Update(int id, UpdateAuctionRequest request)
        {
            Auction? auction = await _context.Auctions
                .FirstOrDefaultAsync(auction => auction.Id == id);
            if (auction == null)
            {
                return null;
            }
            auction.Title = request.Title;
            auction.Organizer = request.Organizer;
            auction.AuctionDate = request.AuctionDate;
            auction.Location = new Location(request.StateCode,
                                            request.CityName);

            await _context.SaveChangesAsync();
            return auction;
        }

        public async Task<bool> Delete(int id)
        {
            Auction? auction = await _context.Auctions
                .FirstOrDefaultAsync(auction => auction.Id == id);
            if (auction == null)
            {
                return false;
            }
            _context.Auctions.Remove(auction);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
