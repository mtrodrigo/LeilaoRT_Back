using LeilaoRT.Api.Data;
using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Services.Interfaces;
using LeilaoRT.Api.Services.Results;
using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LeilaoRT.Api.Services
{
    public class ItemCostService : IItemCostService
    {
        private readonly AppDbContext _context;
        public ItemCostService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CreateItemCostsResult> Create(int itemId, CreateItemCostRequest request)
        {
            Item? item = await _context.Items
                .FirstOrDefaultAsync(i => i.Id == itemId);
            if (item == null)
            {
                return CreateItemCostsResult.CreateFailure(CreateItemCostError.ItemNotFound);
            }
            ItemCost itemCost = new ItemCost(request.Description,
                                             request.Amount,
                                             request.Nature,
                                             item);
            _context.Costs.Add(itemCost);
            await _context.SaveChangesAsync();
           
            return CreateItemCostsResult.CreateSuccess(itemCost);
        }

        public async Task<ItemCost?> GetById(int id)
        {
            return await _context.Costs
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<GetItemCostsResult> GetByItemId(int itemId)
        {
            bool itemExists = await _context.Items
                .AnyAsync(i => i.Id == itemId);
            if(!itemExists)
            {
                return GetItemCostsResult.CreateFailure(GetItemCostsError.ItemNotFound);
            }
            List<ItemCost> costs = await _context.Costs
                .Where(c => c.ItemId == itemId)
                .ToListAsync();
            return GetItemCostsResult.CreateSuccess(costs);
        }

        public async Task<bool> Delete(int id)
        {
            ItemCost? itemCost = await _context.Costs
                .FirstOrDefaultAsync(i => i.Id == id);
            if (itemCost == null)
            {
                return false;
            }
            _context.Costs.Remove(itemCost);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
