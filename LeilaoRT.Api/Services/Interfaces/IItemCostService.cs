using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Services.Results;
using LeilaoRT.Domain.Entities;

namespace LeilaoRT.Api.Services.Interfaces
{
    public interface IItemCostService
    {
        Task<CreateItemCostsResult> Create(int itemId, CreateItemCostRequest request);
        Task<ItemCost?> GetById(int id);
        Task<GetItemCostsResult> GetByItemId(int itemId);
        Task<bool> Delete(int id);
    }
}
