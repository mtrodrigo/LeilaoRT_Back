using LeilaoRT.Api.DTOs;
using LeilaoRT.Domain.Entities;

namespace LeilaoRT.Api.Mappers
{
    public static class UserMapper
    {
        public static UserResponse ToResponse(User user)
        {
            return new UserResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role.ToString(),
                MustChangePassword = user.MustChangePassword
            };
        }
    }
}
