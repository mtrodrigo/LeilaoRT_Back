using LeilaoRT.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace LeilaoRT.Api.DTOs
{
    public class UpdateUserRoleRequest
    {
        [Required, EnumDataType(typeof(UserRole))]
        public UserRole? Role { get; set; } 
    }
}
