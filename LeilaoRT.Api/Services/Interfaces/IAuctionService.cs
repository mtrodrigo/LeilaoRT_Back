using LeilaoRT.Api.DTOs;
using LeilaoRT.Domain.Entities;

namespace LeilaoRT.Api.Services.Interfaces
{
    public interface IAuctionService
    {
        Task <List<Auction>> GetAll();
        Task <Auction?> GetById(int id);
        Task<Auction> Create(CreateAuctionRequest request);
        Task<Auction?> Update(int id, UpdateAuctionRequest request);
        Task<bool> Delete(int id);
    }
}
