using LeilaoRT.Api.Data;
using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Services.Results;
using LeilaoRT.Api.Services.Interfaces;
using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.ValueObjects;
using LeilaoRT.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace LeilaoRT.Api.Services
{
    public class ItemService : IItemService
    {
        private readonly AppDbContext _context;

        public ItemService(AppDbContext context)
        {
            _context = context;
        }

        private static bool IsDuplicateLotViolation(DbUpdateException ex)
        {
            if (ex.InnerException is SqlException sqlException)
            {
                bool isUniqueViolation =
                    sqlException.Number == 2601 ||
                    sqlException.Number == 2627;
                bool isDuplicateLotIndex =
                sqlException.Message.Contains("IX_Item_AuctionId_LotNumber");

                return isUniqueViolation && isDuplicateLotIndex;
            }
            return false;
        }

        public async Task<CreateItemResult> Create(CreateItemRequest request)
        {
            Auction? auction = await _context.Auctions
                .FirstOrDefaultAsync(auction => auction.Id == request.AuctionId);
            if (auction == null)
            {
                return CreateItemResult.CreateFailure(CreateItemError.AuctionNotFound);
            }
            Category? category = await _context.Categories
                .FirstOrDefaultAsync(category => category.Id == request.CategoryId);
            if (category == null)
            {
                return CreateItemResult.CreateFailure(CreateItemError.CategoryNotFound);
            }
            bool lotAlreadyExists = await _context.Items
                .AnyAsync(item => item.AuctionId == request.AuctionId && item.LotNumber == request.LotNumber);
            if (lotAlreadyExists)
            {
                return CreateItemResult.CreateFailure(CreateItemError.DuplicateLot);
            }

            Location location = new Location(request.StateCode,
                                             request.CityName);

            Item item = new Item(request.LotNumber,
                                 request.Title,
                                 request.ReferenceValue,
                                 request.EstimatedSaleValue,
                                 request.PurchaseValue,
                                 category,
                                 location,
                                 auction);
            
            try
            {
                _context.Items.Add(item);
                await _context.SaveChangesAsync();
            }
            catch(DbUpdateException ex)
            {
                if (IsDuplicateLotViolation(ex))
                {
                    return CreateItemResult.CreateFailure(CreateItemError.DuplicateLot);
                }
                throw;
            }
            
            return CreateItemResult.CreateSuccess(item);
        }

        public async Task<Item?> GetById(int id)
        {
            return await _context.Items
                .Include(a => a.Auction)
                .Include(a => a.Category)
                .Include(a => a.Location)
                .Include(a => a.Costs)
                .FirstOrDefaultAsync(item => item.Id == id);
        }

        public async Task<List<Item>> GetAll()
        {
            return await _context.Items
                .Include(a => a.Auction)
                .Include(a => a.Category)
                .Include(a => a.Location)
                .Include(a => a.Costs)
                .ToListAsync();
        }

        public async Task<UpdateItemResult> Update(int id, UpdateItemRequest request)
        {
            Item? item = await GetById(id);
            if (item == null)
            {
                return UpdateItemResult.CreateFailure(UpdateItemError.ItemNotFound);
            }
            Auction? auction = await _context.Auctions
                .FirstOrDefaultAsync(auction => auction.Id == request.AuctionId);
            if (auction == null)
            {
                return UpdateItemResult.CreateFailure(UpdateItemError.AuctionNotFound);
            }
            Category? category = await _context.Categories
                .FirstOrDefaultAsync(category => category.Id == request.CategoryId);
            if (category == null)
            {
                return UpdateItemResult.CreateFailure(UpdateItemError.CategoryNotFound);
            }
            bool lotAlreadyExists = await _context.Items
                .AnyAsync(item => item.Id != id &&
                     item.AuctionId == request.AuctionId &&
                     item.LotNumber == request.LotNumber);
            if (lotAlreadyExists)
            {
                return UpdateItemResult.CreateFailure(UpdateItemError.DuplicateLot);
            }
            Location location = new Location(request.StateCode, request.CityName);

            item.LotNumber = request.LotNumber;
            item.Title = request.Title;
            item.ReferenceValue = request.ReferenceValue;
            item.EstimatedSaleValue = request.EstimatedSaleValue;
            item.PurchaseValue = request.PurchaseValue;
            item.Category = category;
            item.Auction = auction;
            item.AuctionId = request.AuctionId;
            item.Location = location;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (IsDuplicateLotViolation(ex))
                {
                    return UpdateItemResult.CreateFailure(UpdateItemError.DuplicateLot);
                }
                throw;
            }

            return UpdateItemResult.CreateSuccess(item);
        }

        public async Task<bool> Delete(int id)
        {
            Item? item = await _context.Items
                .FirstOrDefaultAsync(item => item.Id == id);
            if (item == null)
            {
                return false;
            }
            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
