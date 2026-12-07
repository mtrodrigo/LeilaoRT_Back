using LeilaoRT.Domain.Enums;

namespace LeilaoRT.Api.Services.Results
{
    public class ResetPasswordResult
    {
        public bool Success { get; private set; }
        public string? TemporaryPassword { get; private set; }
        public ResetPasswordError Error { get; private set; }

        public static ResetPasswordResult CreateSuccess(string temporaryPassword)
        {
            if (string.IsNullOrWhiteSpace(temporaryPassword))
                throw new ArgumentException(nameof(temporaryPassword));

            return new ResetPasswordResult
            {
                Success = true,
                TemporaryPassword = temporaryPassword,
                Error = ResetPasswordError.None
            };
        }
        public static ResetPasswordResult CreateFailure(ResetPasswordError error)
        {
            if (error == ResetPasswordError.None) throw new ArgumentException(nameof(error));

            return new ResetPasswordResult
            {
                Success = false,
                TemporaryPassword = null,
                Error = error
            };
        }
    }
}
