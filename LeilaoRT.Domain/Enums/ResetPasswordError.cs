namespace LeilaoRT.Domain.Enums
{
    public enum ResetPasswordError
    {
        None,
        UserNotFound,
        UserDataMismatch,
        CannotResetOwnPassword
    }
}
