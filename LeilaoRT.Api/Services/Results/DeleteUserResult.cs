using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;

namespace LeilaoRT.Api.Services.Results
{
    public class DeleteUserResult
    {
        public bool Success { get; private set; }
        public DeleteUserError Error { get; private set; }

        public static DeleteUserResult CreateSuccess()
        {
            return new DeleteUserResult
            {
                Success = true,
                Error = DeleteUserError.None
            };
        }
        public static DeleteUserResult CreateFailure(DeleteUserError error)
        {
            if (error == DeleteUserError.None) throw new ArgumentException(nameof(error));

            return new DeleteUserResult
            {
                Success = false,
                Error = error
            };
        }
    }
}
