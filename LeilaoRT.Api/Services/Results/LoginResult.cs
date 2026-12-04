using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;

namespace LeilaoRT.Api.Services.Results
{
    public class LoginResult
    {
        public bool Success { get; private set; }
        public User? User { get; private set; }
        public LoginError Error { get; private set; }

        public static LoginResult CreateSuccess(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            return new LoginResult
            {
                Success = true,
                User = user,
                Error = LoginError.None
            };
        }

        public static LoginResult CreateFailure(LoginError error)
        {
            if (error == LoginError.None) throw new ArgumentException(nameof(error));

            return new LoginResult
            {
                Success = false,
                User = null,
                Error = error
            };
        }
    }
}
