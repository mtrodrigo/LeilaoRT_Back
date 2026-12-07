using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Services.Results;
using LeilaoRT.Domain.Entities;

namespace LeilaoRT.Api.Services.Interfaces
{
    public interface IUserService
    {
        Task<UpdateUserRoleResult> UpdateRole(int id, UpdateUserRoleRequest request);
        Task<List<User>> GetAll();
        Task<User?> GetById(int id);
        Task<DeleteUserResult> Delete(int id);
        Task<ResetPasswordResult> ResetPassword(int id, ResetPasswordRequest request);
        Task<ChangePasswordResult> ChangePassword(ChangePasswordRequest request); 
    }
}
