namespace LeilaoRT.Domain.Enums
{
    public enum UpdateUserRoleError
    {
        None,
        UserNotFound,
        InvalidRole,
        CannotChangeOwnAdminRole
    }
}
