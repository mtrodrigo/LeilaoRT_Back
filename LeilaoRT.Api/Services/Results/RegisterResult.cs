using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;

namespace LeilaoRT.Api.Services.Results
{
    public class RegisterResult
    {
        public bool Success { get; private set; }
        public User? User { get; private set; }
        public RegisterError Error { get; private set; }

        public static RegisterResult CreateSuccess(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            return new RegisterResult
            {
                Success = true,
                User = user,
                Error = RegisterError.None
            };
        }

        public static RegisterResult CreateFailure(RegisterError error)
        {
            if (error == RegisterError.None)
            {
                throw new ArgumentException(nameof(error));
            }

            return new RegisterResult
            {
                Success = false,
                User = null,
                Error = error
            };
        }
    }
}
