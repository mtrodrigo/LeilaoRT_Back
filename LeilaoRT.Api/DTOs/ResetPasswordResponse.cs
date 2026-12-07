namespace LeilaoRT.Api.DTOs
{
    public class ResetPasswordResponse
    {
        public string TemporaryPassword { get; set; } = string.Empty;
        public bool MustChangePassword { get; set; }
    }
}
