using LeilaoRT.Api.Services.Interfaces;
using System.Security.Claims;

namespace LeilaoRT.Api.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _contextAccessor;
        public CurrentUserService(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }
        public int? UserId
        {
            get
            {
                string? userId = _contextAccessor
                    .HttpContext?
                    .User
                    .FindFirstValue(ClaimTypes.NameIdentifier);

                if (int.TryParse(userId, out int id))
                    return id;

                return null;
             }
        }
    }
}
