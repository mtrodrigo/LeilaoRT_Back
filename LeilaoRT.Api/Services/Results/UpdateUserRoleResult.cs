using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;

namespace LeilaoRT.Api.Services.Results
{
    public class UpdateUserRoleResult
    {
        public bool Success { get; private set; }
        public User? User { get; private set; }
        public UpdateUserRoleError Error { get; private set; }

        public static UpdateUserRoleResult CreateSuccess(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            return new UpdateUserRoleResult
            {
                Success = true,
                User = user,
                Error = UpdateUserRoleError.None
            };
        }
        public static UpdateUserRoleResult CreateFailure(UpdateUserRoleError error)
        {
            if (error == UpdateUserRoleError.None) throw new ArgumentException(nameof(error));

            return new UpdateUserRoleResult
            {
                Success = false,
                User = null,
                Error = error
            };
        }
    }
}
