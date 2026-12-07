using LeilaoRT.Domain.Enums;

namespace LeilaoRT.Api.Services.Results
{
    public class ChangePasswordResult
    {
        public bool Success { get; private set; }
        public ChangePasswordError Error { get; private set; }

        public static ChangePasswordResult CreateSuccess()
        {
            return new ChangePasswordResult
            {
                Success = true,
                Error = ChangePasswordError.None
            };
        }
        public static ChangePasswordResult CreateFailure(ChangePasswordError error)
        {
            if (error == ChangePasswordError.None) 
                throw new ArgumentException(nameof(error));

            return new ChangePasswordResult
            {
                Success = false,
                Error = error
            };
        }
    }
}
