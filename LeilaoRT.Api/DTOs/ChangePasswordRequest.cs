using System.ComponentModel.DataAnnotations;

namespace LeilaoRT.Api.DTOs
{
    public class ChangePasswordRequest
    {
        [Required, StringLength(64, MinimumLength = 6)]
        public string CurrentPassword { get; set; } = string.Empty;
        
        [Required, StringLength(64, MinimumLength = 6)]
        public string NewPassword { get; set; } = string.Empty;
    }
}
