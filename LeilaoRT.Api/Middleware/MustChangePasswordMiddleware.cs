using LeilaoRT.Api.Data;
using LeilaoRT.Api.DTOs;
using LeilaoRT.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LeilaoRT.Api.Middleware
{
    public class MustChangePasswordMiddleware
    {
        private readonly RequestDelegate _next;
        public MustChangePasswordMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync (HttpContext context, AppDbContext dbContext)
        {
            bool isAuthenticated = context.User.Identity?.IsAuthenticated == true;

            if (!isAuthenticated)
            {
                await _next(context);
                return;
            }

            string? userIdValue = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdValue, out int userId))
            {
                await _next(context);
                return;
            }

            User? user = await dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                await _next(context);
                return;
            }

            bool isChangePasswordRoute =
                context.Request.Path.StartsWithSegments("/api/User/change-password");
            if (user.MustChangePassword && !isChangePasswordRoute)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";

                ErrorResponse response = new ErrorResponse
                {
                    StatusCode = StatusCodes.Status403Forbidden,
                    Message = "Password change is required before accessing this resource."
                };
                
                await context.Response.WriteAsJsonAsync(response);
                return;
            }

            await _next(context);
        }
    }
}
