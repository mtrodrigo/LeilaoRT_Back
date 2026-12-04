using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Services.Results;

namespace LeilaoRT.Api.Services.Interfaces
{
    public interface IUserService
    {
        Task<UpdateUserRoleResult> UpdateRole(int id, UpdateUserRoleRequest request);
    }
}
