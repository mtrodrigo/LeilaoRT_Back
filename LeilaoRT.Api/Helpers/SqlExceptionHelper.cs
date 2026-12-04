using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LeilaoRT.Api.Helpers
{
    public static class SqlExceptionHelper
    {
        public static bool IsUniqueConstraintViolation(DbUpdateException ex, string constraintName)
        {
            if (ex.InnerException is SqlException sqlException)
            {
                bool isUniqueConstraintViolation =
                    sqlException.Number == 2601 ||
                    sqlException.Number == 2627;
                bool isTargetConstraint =
                sqlException.Message.Contains(constraintName);

                return isUniqueConstraintViolation && isTargetConstraint;
            }
            return false;
        }
    }
}
