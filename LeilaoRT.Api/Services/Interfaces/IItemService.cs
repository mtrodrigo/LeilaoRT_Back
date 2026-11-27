using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Services.Results;
using LeilaoRT.Domain.Entities;

namespace LeilaoRT.Api.Services.Interfaces
{
    public interface IItemService
    {
        Task<CreateItemResult> Create(CreateItemRequest request);
        Task<Item?> GetById(int id);
        Task<List<Item>> GetAll();
        Task<UpdateItemResult> Update(int id, UpdateItemRequest request);
        Task<bool> Delete(int id);
    }
}
