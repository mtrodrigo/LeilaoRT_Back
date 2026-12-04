using System.ComponentModel.DataAnnotations;

namespace LeilaoRT.Api.DTOs
{
    public class RegisterRequest
    {
        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(180)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(64, MinimumLength = 6)]
        public string Password {  get; set; } = string.Empty;
    }
}
