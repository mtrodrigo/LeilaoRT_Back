using LeilaoRT.Api.Data;
using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Services.Interfaces;
using LeilaoRT.Api.Services.Results;
using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LeilaoRT.Api.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        public UserService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<UpdateUserRoleResult> UpdateRole(int id, UpdateUserRoleRequest request)
        {
            User? user = await _context.Users
                .FirstOrDefaultAsync(u =>  u.Id == id);
            if (user == null)
                return UpdateUserRoleResult.CreateFailure(UpdateUserRoleError.UserNotFound);
            if (request.Role == null)
                return UpdateUserRoleResult.CreateFailure(UpdateUserRoleError.InvalidRole);
            bool roleIsValid = Enum.IsDefined(typeof(UserRole), request.Role.Value);
            if (!roleIsValid)
                return UpdateUserRoleResult.CreateFailure(UpdateUserRoleError.InvalidRole);

            user.Role = request.Role.Value;

            await _context.SaveChangesAsync();

            return UpdateUserRoleResult.CreateSuccess(user);

        }
    }
}
