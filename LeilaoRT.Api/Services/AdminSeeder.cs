using LeilaoRT.Api.Data;
using LeilaoRT.Api.Helpers;
using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LeilaoRT.Api.Services
{
    public class AdminSeeder
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AdminSeeder(AppDbContext context, PasswordHasher<User> passwordHasher, IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task SeedAsync()
        {
            bool adminExists = await _context.Users
                .AnyAsync(a => a.Role == UserRole.Admin);
            if (adminExists)
                return;

            string? name = _configuration["InitialAdmin:Name"];
            string? email = _configuration["InitialAdmin:Email"];
            string? password = _configuration["InitialAdmin:Password"];
            if (string.IsNullOrWhiteSpace(name) || 
                string.IsNullOrWhiteSpace(email) || 
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("Initial admin configuration is missing.");
            }

            string emailNormalized = EmailHelper.Normalize(email);
            bool emailExists = await _context.Users
                .AnyAsync(e => e.Email == emailNormalized);
            if (emailExists)
                throw new InvalidOperationException("Initial admin email is already in use.");

            User user = new User(name, emailNormalized);

            user.ChangeRole(UserRole.Admin);

            string passwordHash = _passwordHasher.HashPassword(user, password);
            user.SetPasswordHash(passwordHash);
            user.RequirePasswordChange();

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
    }
}
