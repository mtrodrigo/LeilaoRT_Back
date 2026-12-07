using System.ComponentModel.DataAnnotations;

namespace LeilaoRT.Api.DTOs
{
    public class ResetPasswordRequest
    {
        [Required, EmailAddress, StringLength(180)]
        public string Email { get; set; } = string.Empty;
    }
}
